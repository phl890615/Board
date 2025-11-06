using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using System;
using System.Collections.Generic;

namespace Board.Domain.Repository.SQL
{
    public interface IManagerRepository
    {
        // 管理員登入
        (Exception ex, int id, EnumPermissions level) LoginInfo(string email, string password);
        // 管理員列表
        (Exception, List<ViewManagerRespDTO>) ViewManager(int pageIndex, int pageSize);
        // 檢視管理員
        (Exception, Manager) GetManager(int id);
        // 新增管理員
        (Exception, bool) AddManager(string account, string password, string nickname, EnumPermissions level);
        // 修改管理員
        (Exception, bool) EditManager(int id, string account, string password, string nickname, EnumPermissions level);
        // 刪除管理員
        (Exception, bool) DelManager(int id);
        // 會員列表
        (Exception, List<ViewMemberRespDTO>) ViewMember(int pageIndex, int pageSize, bool isLock, DateTime dateTimeNow);
        // 檢視會員
        (Exception, Members) GetMember(int id);
        // 修改會員封鎖狀態
        (Exception, bool) EditMemberUnbanData(int id, DateTime unbanDate);
        // 檢舉列表
        (Exception, List<ViewReportRespDTO>) ViewReport(int pageIndex, int pageSize, bool isProcessed);
        // 單一檢舉頁面 
        (Exception, Report) GetReport(int id);
        // 刪除檢舉
        (Exception, int) DelReport(int id, bool isDel, DateTime dateTimeNow);
        // 文章留言刪除
        (Exception ex, int[] artIds, (int artId, int msgId)[] artMsgIds) DelArtMsgByLockDate(DateTime dateNow);
    }
}
