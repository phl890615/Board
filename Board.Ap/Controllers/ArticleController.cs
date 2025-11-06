using Autofac.Features.Indexed;
using Board.Ap.IApplibs;
using Board.Domain.Helper;
using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace Board.Ap.Controllers
{
    [RoutePrefix("api/Article")]
    public class ArticleController : ApiController
    {
        // 連線SQL
        private readonly IArticleRepository _articleRepository;
        // Txt存儲路徑
        private readonly ITxtRepository _txtRepository;
        // LikeCacheKey
        private readonly IBulkRequestHandler _bulkRequestHandler;
        // jwt
        private readonly IJwtAuthUtil _jwtAuthUtil;
        // 日誌紀錄
        private readonly Logger _log;
        // LZ4壓縮
        private readonly Lz4CompressedHelper _lz4CompressedHelper;

        public ArticleController(IArticleRepository articleRepository, ITxtRepository txtRepository, IIndex<string, Logger> loggerIndex, IJwtAuthUtil jwtAuthUtil, IBulkRequestHandler bulkRequestHandler, Lz4CompressedHelper lz4CompressedHelper)
        {
            _articleRepository = articleRepository;
            _txtRepository = txtRepository;
            _bulkRequestHandler = bulkRequestHandler;
            _jwtAuthUtil = jwtAuthUtil;
            _log = loggerIndex["Members"];
            _lz4CompressedHelper = lz4CompressedHelper;
        }

        // Cookie回傳語句
        private HttpResponseMessage CreateJwtResponse(string jwtToken, object content)
        {
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
            CookieHeaderValue cookie = new CookieHeaderValue("jwtToken", jwtToken)
            {
                Expires = DateTimeOffset.UtcNow.AddDays(1),
                HttpOnly = true,
                Secure = Request.RequestUri.Scheme == Uri.UriSchemeHttps
            };
            response.Headers.AddCookies(new CookieHeaderValue[] { cookie });
            string jsonContent = JsonConvert.SerializeObject(content);
            response.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            return response;
        }

        // 新增文章
        [HttpPost]
        [Route("AddArticle")]
        public IHttpActionResult AddArticle([FromBody] Article model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");
            // 取得現在時間
            DateTime createDate = DateTime.Now;
            // 判斷鎖定就不能新增文章
            if (Convert.ToDateTime(userToken["unbanDate"]) > createDate) return Ok("0");

            if (model == null) return Ok("0");

            // 檢查類別編號是否為null且轉換是否有效
            if (!model.CatId.HasValue || !Enum.IsDefined(typeof(EnumCategory), model.CatId)) return Ok("0");

            // 檢查標題是否有值且不超過100個字符
            if (string.IsNullOrWhiteSpace(model.Title) || model.Title.Length > 100) return Ok("0");

            // 檢查內容是否有值且不是全部為空
            if (string.IsNullOrWhiteSpace(model.Content)) return Ok("0");

            int memId = (int)userToken["id"];

            // 執行SQL新增文章
            (Exception ex, int artId) = _articleRepository.AddArticle(memId, model.CatId.Value, model.Title, createDate);

            if (ex != null || artId == 0)
            {
                _log.Warn($"AddArticle error: {ex}, memId: {memId} CatId: {model.CatId.Value}, Title: {model.Title}");
                return Ok("0");
            }

            // 執行新增.txt檔
            (Exception txtEx, bool txtResult) = _txtRepository.AddTxt(Convert.ToString(artId), Convert.ToString(artId), model.Content, false);

            if (txtEx != null || !txtResult)
            {
                _log.Warn($"AddTxt error: {txtEx}, for folderName: {artId}, txtName: {artId}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }

        // 單一文章頁面
        [HttpGet]
        [Route("GetArticle")]
        public IHttpActionResult GetArticle([FromUri] int id, [FromUri] int offset)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            if (id <= 0 || offset < 0) return Ok("0");

            // 取得現在時間
            DateTime dateNow = DateTime.Now;
            // 每次搜尋的資料數量
            int fetch = 500;

            // 執行SQL檢視文章
            (Exception ex, ArticleDataDTO article) = _articleRepository.GetArticleAndGetMsgs(id, dateNow, offset, fetch);

            if (ex != null)
            {
                _log.Warn($"GetArticle error: {ex}, ArtId:{id}");
                return Ok("0");
            }

            if (article == null)
            {
                _log.Info($"GetArticle: 無此文章ID或此文章被鎖住 {id}.");
                return Ok("0");
            }


            // 執行檢視.txt檔
            (Exception txtEx, string content) = _txtRepository.GetTxt(Convert.ToString(id), Convert.ToString(id), false);

            if (txtEx != null || string.IsNullOrWhiteSpace(content))
            {
                _log.Warn($"GetTxt error: {txtEx}, folderName: {id}, txtName: {id}");
                return Ok("0");
            }

            string compressedMessages = "";

            if (article.Messages.Any())
            {
                // 提取所有留言ID
                string[] txtName = article.Messages.Select(m => $"{id}-{m.Id}").ToArray();

                // 執行檢視多筆.txt檔案
                (Exception exGetMsgTxts, string[] msgTxts) = _txtRepository.GetMsgTxts(Convert.ToString(id), txtName);

                if (exGetMsgTxts != null || msgTxts.Length != txtName.Length)
                {
                    _log.Warn($"GetMsgTxts 有檔案遺失或讀取失敗: {exGetMsgTxts}, expected {txtName.Length}, got {msgTxts.Length}");
                    return Ok("0");
                }

                // 將檔案內容分配對應的留言ID
                List<MessageRespDTO> messageRespDTOs = article.Messages.Zip(msgTxts, (msg, txt) => new MessageRespDTO
                {
                    Id = msg.Id,
                    MemNickname = msg.MemNickname,
                    Content = txt,
                    CreateDate = msg.CreateDate
                }).ToList();

                compressedMessages = Convert.ToBase64String(_lz4CompressedHelper.Compress(messageRespDTOs));
            }

            string catNickname = Enum.GetName(typeof(EnumCategory), article.CatId);
            ArticleRespDTO getArticle = new ArticleRespDTO
            {
                MemNickname = article.MemNickname,
                CatNickname = catNickname,
                Title = article.Title,
                Content = content,
                Like = article.LikeCount,
                CreateDate = article.CreateDate,
                CompressedMessages = compressedMessages
            };

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, getArticle));
        }

        // 編輯文章
        [HttpPut]
        [Route("EditArticle")]
        public IHttpActionResult EditArticle([FromUri] int id, [FromBody] ArticleReqDTO model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            // 判斷鎖定就不能編輯文章
            if (Convert.ToDateTime(userToken["unbanDate"]) > DateTime.Now) return Ok("0");

            if (model == null || id == 0) return Ok("0");

            // 檢查類別編號是否為null且轉換是否有效
            if (!model.CatId.HasValue || !Enum.IsDefined(typeof(EnumCategory), model.CatId)) return Ok("0");

            // 檢查標題是否有值且不超過100個字符
            if (string.IsNullOrWhiteSpace(model.Title) || model.Title.Length > 100) return Ok("0");

            // 檢查內容是否有值且不是全部為空
            if (string.IsNullOrWhiteSpace(model.NewContent)) return Ok("0");

            int memId = (int)userToken["id"];

            // 執行SQL更新文章
            (Exception ex, bool result) = _articleRepository.EditArticle(id, memId, model.CatId.Value, model.Title);

            if (ex != null)
            {
                _log.Warn($"EditArticle error: {ex}, artId:{id}, memId: {memId}");
                return Ok("0");
            }

            if (!result)
            {
                _log.Info($"EditArticle 無權限: artId:{id}, memId: {memId}");
                return Ok("0");
            }

            // 執行更新.txt檔
            (Exception exEditTxt, bool fileResult) = _txtRepository.EditTxt(Convert.ToString(id), Convert.ToString(id), model.NewContent);

            if (exEditTxt != null || !fileResult)
            {
                _log.Warn($"EditTxt error: {exEditTxt}, folderName: {id}, txtName: {id}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }

        // 刪除文章
        [HttpDelete]
        [Route("DelArticle")]
        public IHttpActionResult DelArticle([FromUri] int id)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            if (id == 0) return Ok("0");

            int memId = (int)userToken["id"];

            // 執行SQL刪除文章
            (Exception ex, bool result) = _articleRepository.DelArticle(id, memId);

            if (ex != null || !result)
            {
                _log.Warn($"DelArticle error: {ex}, for id: {id}, memId: {memId}");
                return Ok("0");
            }

            // 執行刪除整個文章資料夾
            (Exception exDelFolder, bool folderResult) = _txtRepository.DelFolder(Convert.ToString(id), false);

            if (exDelFolder != null || !folderResult)
            {
                _log.Warn($"DelFolder error: {exDelFolder}, folderName: {id}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }

        // 文章總覽
        [HttpPost]
        [Route("ViewArticle")]
        public IHttpActionResult ViewArticle([FromBody] ViewArticleReqDTO model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            if (model == null) return Ok("0");

            // 確保預設值
            model.TitleKeyword = string.IsNullOrWhiteSpace(model.TitleKeyword) ? "TitleKeyword" : model.TitleKeyword;

            // 取得現在時間
            DateTime dateNow = DateTime.Now;

            if (model.PageSize != 30) return Ok("0");

            // 執行SQL檢視所有文章
            (Exception ex, List<Article> articles) = _articleRepository.ViewArticle(model.MemId, model.CatId, model.TitleKeyword, model.PageIndex, model.PageSize, dateNow);

            if (ex != null || articles == null)
            {
                _log.Warn($"ViewArticle error: {ex}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);

            if (articles.Any())
            {
                List<ViewArticleRespDTO> articlesData = articles.OrderByDescending(article => article.Like) // 讚數降序排序
                    .Select(article => new ViewArticleRespDTO
                    {
                        Id = article.Id,
                        MemNickname = article.MemNickname,
                        CatNickname = Enum.GetName(typeof(EnumCategory), article.CatId),
                        Title = article.Title,
                        Like = article.Like,
                        CreateDate = article.CreateDate
                    }).ToList();

                return ResponseMessage(CreateJwtResponse(newJwtToken, articlesData));
            }
            else
            {
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
        }

        // 新增按讚
        [HttpPost]
        [Route("{artId:int}/AddLike")]
        public IHttpActionResult AddLike([FromUri] int artId)
        {
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null || artId == 0) return Ok("0");

            int memId = (int)userToken["id"];
            _bulkRequestHandler.AddLikesCache(artId, memId);
            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }

        // 刪除按讚
        [HttpDelete]
        [Route("{artId:int}/DelLike")]
        public IHttpActionResult DelLike([FromUri] int artId)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null || artId == 0) return Ok("0");

            int memId = (int)userToken["id"];

            // 先刪除緩存裡的資料
            if (_bulkRequestHandler.CheckLikesCache(artId, memId))
            {
                _bulkRequestHandler.DelLikesCache(artId, memId);
                string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
            else
            {
                //執行SQL刪除讚數
                (Exception ex, bool result) = _articleRepository.DelLike(memId, artId);

                if (ex != null || !result)
                {
                    _log.Warn($"DelLike error: {ex}, for ArtId: {artId}, MemId: {memId}");
                    return Ok("0");
                }

                string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
        }

        // 新增留言
        [HttpPost]
        [Route("{artId:int}/AddMsg")]
        public IHttpActionResult AddMsg([FromUri] int artId, [FromBody] Message model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            // 取得現在時間
            DateTime createDate = DateTime.Now;

            // 判斷鎖定就不能發表留言
            if (Convert.ToDateTime(userToken["unbanDate"]) > createDate) return Ok("0");

            if (model == null) return Ok("0");

            if (artId == 0 || string.IsNullOrWhiteSpace(model.Content)) return Ok("0");

            int memId = (int)userToken["id"];
            // 設置lockDate預設時間
            DateTime lockDate = new DateTime(1980, 1, 1);
            // 生成唯一GUID
            string guidString = Guid.NewGuid().ToString("N");
            // 將資料新增進ConcurrentDictionary
            _bulkRequestHandler.AddMsgsCache(memId, artId, createDate, model.Content, lockDate, guidString);
            // 回傳需要的資料並刷新Jwt時效
            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true, GuidString = guidString }));
        }

        // 編輯留言
        [HttpPut]
        [Route("{artId:int}/EditMsg")]
        public IHttpActionResult EditMsg([FromUri] int artId, [FromUri] string guidString, [FromBody] MessageReqDTO model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            // 判斷鎖定就不能編輯留言
            if (Convert.ToDateTime(userToken["unbanDate"]) > DateTime.Now) return Ok("0");

            if (model == null) return Ok("0");

            if (artId == 0 || string.IsNullOrWhiteSpace(model.NewContent)) return Ok("0");

            int memId = (int)userToken["id"];

            // 先修改緩存的資料
            if (_bulkRequestHandler.CheckMsgsCache(artId, memId, guidString))
            {
                _bulkRequestHandler.EditMsgsCache(artId, memId, model.NewContent, guidString);
                string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
            else
            {
                // 執行SQL更新文章
                (Exception ex, bool result) = _articleRepository.EditMsg(model.Id, memId, artId);

                if (ex != null || !result)
                {
                    _log.Warn($"EditMsg error: {ex} for MsgId: {model.Id}, ArtId: {artId}, MemId: {memId}");
                    return Ok("0");
                }

                // 檔案名稱為文章ID-留言ID
                string txtName = $"{artId}-{model.Id}";

                // 執行更新.txt檔
                (Exception exEditTxt, bool fileResult) = _txtRepository.EditTxt(Convert.ToString(artId), txtName, model.NewContent);

                if (exEditTxt != null || !fileResult)
                {
                    _log.Warn($"EditTxt error: {exEditTxt}, for folderName: {artId}, txtName: {txtName}");
                    return Ok("0");
                }

                string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
        }

        // 刪除留言
        [HttpDelete]
        [Route("{artId:int}/DelMsg")]
        public IHttpActionResult DelMsg([FromUri] int artId, [FromUri] int id, [FromUri] string guidString)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            if (artId == 0 || id == 0 || string.IsNullOrWhiteSpace(guidString)) return Ok("0");

            int memId = (int)userToken["id"];

            // 先嘗試刪除Cache的資料
            if (_bulkRequestHandler.CheckMsgsCache(artId, memId, guidString))
            {
                _bulkRequestHandler.DelMsgsCache(artId, memId, guidString);
                string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
            else
            {
                // 執行SQL刪除留言
                (Exception ex, bool result) = _articleRepository.DelMsg(id, memId, artId);

                if (ex != null || !result)
                {
                    _log.Warn($"DelMsg error: {ex}, for MsgId: {id}, ArtId: {artId}, MemId: {memId}");
                    return Ok("0");
                }

                // 檔案名稱為文章ID-留言ID
                string txtName = $"{artId}-{id}";
                // 執行刪除留言.txt檔
                (Exception exDelTxt, bool fileResult) = _txtRepository.DelTxt(Convert.ToString(artId), txtName);

                if (exDelTxt != null || !fileResult)
                {
                    _log.Warn($"DelTxt error: {exDelTxt}, for folderName: {artId}, txtName: {txtName}");
                    return Ok("0");
                }

                string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
                return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
            }
        }

        // 文章及留言檢舉功能
        [HttpPost]
        [Route("AddReport")]
        public IHttpActionResult AddReport([FromBody] Report model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            // 判斷鎖定就不能使用檢舉功能
            if (Convert.ToDateTime(userToken["unbanDate"]) > DateTime.Now) return Ok("0");

            if (model == null) return Ok("0");

            if (model.ArtMsgId == 0) return Ok("0");

            // 檢查檢舉主旨及內容是否有值且不是全部為空
            if (string.IsNullOrWhiteSpace(model.Subject) || string.IsNullOrWhiteSpace(model.Content)) return Ok("0");

            // 檢查檢舉主旨長度是否大於100
            if (model.Subject.Length > 100) return Ok("0");

            int memId = (int)userToken["id"];

            // 執行SQL新增檢舉
            (Exception ex, int repId) = _articleRepository.AddReport(memId, model.ArtMsgId, model.Decide, model.Subject);

            if (ex != null || repId == 0)
            {
                _log.Warn($"AddReport error: {ex}, for MemId: {memId}, ArtMsgId: {model.ArtMsgId}, Decide: {model.Decide}, Subject：{model.Subject}");
                return Ok("0");
            }

            // 執行新增.txt檔
            (Exception txtEx, bool txtResult) = _txtRepository.AddTxt(Convert.ToString(repId), Convert.ToString(repId), model.Content, true);

            if (txtEx != null || !txtResult)
            {
                _log.Warn($"AddTxt error: {txtEx}, for folderName: {repId}, txtName: {repId}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }
    }
}
