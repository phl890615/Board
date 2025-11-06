using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using System;
using System.Collections.Generic;

namespace Board.Domain.Repository.SQL
{
    public interface IArticleRepository
    {
        // 發表文章
        (Exception, int) AddArticle(int memId, EnumCategory catId, string title, DateTime createDate);
        // 單一文章頁面
        (Exception, ArticleDataDTO) GetArticleAndGetMsgs(int id, DateTime dateNow, int offset, int fetch);
        // 編輯文章
        (Exception, bool) EditArticle(int id, int memId, EnumCategory catId, string title);
        // 刪除文章
        (Exception, bool) DelArticle(int id, int memId);
        // 文章總覽
        (Exception, List<Article>) ViewArticle(int memId, EnumCategory catId, string titleKeyword, int pageIndex, int pageSize, DateTime dateNow);
        // 批量新增按讚
        (Exception, bool) AddLikes(List<(int memId, int artId)> likeRequests);
        // 刪除按讚
        (Exception, bool) DelLike(int memId, int artId);
        // 批量新增留言
        (Exception ex, (string guidKey, int msgId)[]) AddMsgs(List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> msgRequests);
        // 編輯留言
        (Exception, bool) EditMsg(int id, int memId, int artId);
        // 刪除留言
        (Exception, bool) DelMsg(int id, int memId, int artId);
        // 文章及留言檢舉功能
        (Exception, int) AddReport(int memId, int artMsgId, bool decide, string subject);
    }
}
