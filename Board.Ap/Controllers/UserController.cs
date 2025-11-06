using Autofac.Features.Indexed;
using Board.Ap.IApplibs;
using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Http;

namespace Board.Ap.Controllers
{
    [RoutePrefix("api/User")]
    public class UserController : ApiController
    {
        // 連線SQL
        private readonly IUserRepository _userRepository;
        // jwt
        private readonly IJwtAuthUtil _jwtAuthUtil;
        // 日誌紀錄
        private readonly Logger _log;

        public UserController(IUserRepository userRepository, IJwtAuthUtil jwtAuthUtil, IIndex<string, Logger> loggerIndex)
        {
            _userRepository = userRepository;
            _jwtAuthUtil = jwtAuthUtil;
            _log = loggerIndex["Members"];
        }

        // 加密的方法
        private string Hash(string hashValue)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(hashValue));

                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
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

        // 登入(新)
        [HttpPost]
        [Route("Login")]
        public IHttpActionResult Login([FromBody] LoginReqDTO loginInfo)
        {
            if (loginInfo == null) return Ok("0");

            // 檢查email及密碼是否有值且不能全空格
            if (string.IsNullOrWhiteSpace(loginInfo.Account) || string.IsNullOrWhiteSpace(loginInfo.Password)) return Ok("0");

            // 檢查電子郵件格式
            if (!Regex.IsMatch(loginInfo.Account, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return Ok("0");

            // 執行SQL
            (Exception ex, LoginJwtDTO loginJwt) = _userRepository.LoginInfo(loginInfo.Account, Hash(loginInfo.Password));

            if (ex != null)
            {
                _log.Warn($"Login error: {ex}, email: {loginInfo.Account}");
                return Ok("0");
            }

            if (loginJwt == null)
            {
                _log.Info($"Login 帳號:{loginInfo.Account}或密碼:{loginInfo.Password}錯誤");
                return Ok("0");
            }

            // 產生Token
            string jwtToken = _jwtAuthUtil.GenerateToken(loginJwt.Id, loginJwt.Email, loginJwt.Nickname, loginJwt.UnbanDate);
            return ResponseMessage(CreateJwtResponse(jwtToken, new { Status = true }));
        }

        // 登出
        [HttpPost]
        [Route("Logout")]
        public IHttpActionResult Logout()
        {
            CookieHeaderValue cookie = new CookieHeaderValue("jwtToken", "") // value設為空值
            {
                Expires = DateTimeOffset.UtcNow.AddDays(-1),  // 把過期時間設為過去的時間
                HttpOnly = true,
                Secure = Request.RequestUri.Scheme == Uri.UriSchemeHttps
            };

            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
            response.Headers.AddCookies(new CookieHeaderValue[] { cookie });
            response.Content = new StringContent("{\"Status\":true}", Encoding.UTF8, "application/json");
            _log.Info($"測試一下keyd");

            return ResponseMessage(response);
        }

        // 會員註冊(新)
        [HttpPost]
        [Route("AddUserAndAddQA")]
        public IHttpActionResult AddUserAndAddQA([FromBody] UserAndQA model)
        {
            if (model == null || model.User == null || model.QA == null) return Ok("0");

            // 檢查名稱、密碼、電子郵件、手機是否有值且不能全空格
            if (string.IsNullOrWhiteSpace(model.User.Email) || string.IsNullOrWhiteSpace(model.User.Password) || string.IsNullOrWhiteSpace(model.User.Phone) || string.IsNullOrWhiteSpace(model.User.Nickname)) return Ok("0");

            // 檢查電子郵件格式
            if (!Regex.IsMatch(model.User.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return Ok("0");

            // 檢查手機號碼格式
            if (!Regex.IsMatch(model.User.Phone, @"^09\d{8}$")) return Ok("0");

            // 檢查名稱的長度是否超過20個字符
            if (model.User.Nickname.Length > 20) return Ok("0");

            // 確認生日不是未來的日期
            if (model.User.Birth > DateTime.Now) return Ok("0");

            // 判斷答案是否有值且不能全空格
            if (string.IsNullOrWhiteSpace(model.QA.PwdA1) || string.IsNullOrWhiteSpace(model.QA.PwdA2) || string.IsNullOrWhiteSpace(model.QA.PwdA3)) return Ok("0");

            // 檢查問題是否為null
            if (!model.QA.PwdQ1.HasValue || !model.QA.PwdQ2.HasValue || !model.QA.PwdQ3.HasValue) return Ok("0");

            // 檢查問題編號是否在有效
            if (!Enum.IsDefined(typeof(EnumUserPwdQ), model.QA.PwdQ1.Value) || !Enum.IsDefined(typeof(EnumUserPwdQ), model.QA.PwdQ2.Value) || !Enum.IsDefined(typeof(EnumUserPwdQ), model.QA.PwdQ3.Value)) return Ok("0");

            // 執行SQL
            (Exception ex, bool result) = _userRepository.AddUserAndAddQA(model.User.Email, Hash(model.User.Password), model.User.Nickname, model.User.Phone, model.User.Gender,
                          model.User.Birth, model.QA.PwdQ1.Value, Hash(model.QA.PwdA1), model.QA.PwdQ2.Value, Hash(model.QA.PwdA2), model.QA.PwdQ3.Value, Hash(model.QA.PwdA3));

            if (ex != null)
            {
                _log.Warn($"AddUserAndAddQA error: {ex}, email: {model.User.Email}");
                return Ok("0");
            }

            if (!result)
            {
                _log.Info($"AddUserAndAddQA Email：{model.User.Email}已經註冊過");
                return Ok("0");
            }

            return ResponseMessage(CreateJwtResponse("", new { Status = true }));
        }

        //忘記密碼表單
        [HttpPut]
        [Route("ForgetPwd")]
        public IHttpActionResult ForgetPwd([FromBody] ForgetPwdReqDTO model)
        {
            if (model == null) return Ok("0");

            // 判斷參數是否有值不能全空格，检查PwdQ是否为空
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.NewPwd) || string.IsNullOrWhiteSpace(model.PwdA) || !model.PwdQ.HasValue) return Ok("0");

            // 檢查電子郵件格式
            if (!Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return Ok("0");

            // 判斷問題是否有效
            if (!Enum.IsDefined(typeof(EnumUserPwdQ), model.PwdQ.Value)) return Ok("0");

            // 執行SQL
            (Exception ex, bool result) = _userRepository.ForgetPwd(model.Email, model.PwdQ.Value, Hash(model.PwdA), Hash(model.NewPwd));

            if (ex != null)
            {
                _log.Warn($"ForgetPwd error: {ex}, email: {model.Email}");
                return Ok("0");
            }

            if (!result)
            {
                _log.Info($"ForgetPwd Email: {model.Email}, 問題回答錯誤 PwdQ: {model.PwdQ.Value}, PwdA: {model.PwdA}");
                return Ok("0");
            }

            return ResponseMessage(CreateJwtResponse("", new { Status = true }));
        }

        //修改密碼表單
        [HttpPut]
        [Route("EditPwd")]
        public IHttpActionResult EditPwd([FromBody] EditPwdReqDTO model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            if (model == null) return Ok("0");

            // 判斷參數是否有值，不能都是空格
            if (string.IsNullOrWhiteSpace(model.OldPwd) || string.IsNullOrWhiteSpace(model.NewPwd)) return Ok("0");

            int id = (int)userToken["id"];
            (Exception ex, bool result) = _userRepository.EditPwd(id, Hash(model.OldPwd), Hash(model.NewPwd));

            if (ex != null)
            {
                _log.Warn($"EditPwd error: {ex}, memId: {id}");
                return Ok("0");
            }

            if (!result)
            {
                _log.Info($"EditPwd memId: {id}, 新舊密碼一致或舊密碼不正確");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }

        // 會員檢視
        [HttpGet]
        [Route("GetUser")]
        public IHttpActionResult GetUser()
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            int id = (int)userToken["id"];

            // 執行SQL
            (Exception ex, UserRespReqDTO getUser) = _userRepository.GetUser(id);

            if (ex != null || getUser == null)
            {
                _log.Warn($"GetUser error: {ex}, memId: {id}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, getUser));
        }

        // 會員修改
        [HttpPut]
        [Route("EditUser")]
        public IHttpActionResult EditUser([FromBody] UserRespReqDTO model)
        {
            // 從 Request.Properties 中取得解密後的 Token 內的會員ID值
            if (!Request.Properties.TryGetValue("jwtObject", out object jwtObject)) return Ok("0");

            Dictionary<string, object> userToken = jwtObject as Dictionary<string, object>;

            if (userToken == null) return Ok("0");

            if (model == null) return Ok("0");

            // 檢查名稱、手機是否有值且無空格，Email必須為null
            if (!string.IsNullOrEmpty(model.Email) || string.IsNullOrWhiteSpace(model.Nickname) || string.IsNullOrWhiteSpace(model.Phone)) return Ok("0");

            // 檢查手機號碼格式
            if (!Regex.IsMatch(model.Phone, @"^09\d{8}$")) return Ok("0");

            // 檢查名稱的長度是否超過20個字符
            if (model.Nickname.Length > 20) return Ok("0");

            // 確認生日不是未來的日期
            if (model.Birth > DateTime.Now) return Ok("0");

            int id = (int)userToken["id"];
            (Exception ex, bool result) = _userRepository.EditUser(id, model.Nickname, model.Phone, model.Gender, model.Birth);

            if (ex != null || !result)
            {
                _log.Warn($"EditUser error: {ex}, memId: {id}");
                return Ok("0");
            }

            string newJwtToken = _jwtAuthUtil.ExpRefreshToken(userToken);
            return ResponseMessage(CreateJwtResponse(newJwtToken, new { Status = true }));
        }
    }
}
