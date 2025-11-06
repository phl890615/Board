using System;

namespace Board.Domain.Models.Enum
{
    [Flags]
    public enum EnumPermissions
    {
        /// <summary>
        /// 無權限
        /// </summary>
        None = 0,                   // 000000000
        /// <summary>
        /// 管理者帳戶:刪除
        /// </summary>
        DelManager = 256,         // 100000000
        /// <summary>
        /// 管理者帳戶:修改
        /// </summary>
        EditManager = 128,           // 010000000
        /// <summary>
        /// 管理者帳戶:新增
        /// </summary>
        AddManager = 64,          // 001000000
        /// <summary>
        /// 管理者帳戶:檢視
        /// </summary>
        GetManager = 32,             // 000100000
        /// <summary>
        /// 會員管理:狀態修改
        /// </summary>
        EditMemberStatus = 16,      // 000010000
        /// <summary>
        /// 檢舉管理:刪除
        /// </summary>
        DelReport = 8,           // 000001000
        /// <summary>
        /// 文章類別:刪除
        /// </summary>
        DelCatgory = 4,  // 000000100
        /// <summary>
        /// 文章類別:修改
        /// </summary>
        EditCatgory = 2,    // 000000010
        /// <summary>
        /// 文章類別:新增
        /// </summary>
        AddCatgory = 1   // 000000001
    }
}
