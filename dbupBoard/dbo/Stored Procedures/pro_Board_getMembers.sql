/*
    描述: 管理員列表
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getMembers]
(   -- 傳入值
    @pageIndex      INT,        -- 分頁索引參數
    @pageSize       INT,        -- 分頁大小參數
    @isLock         BIT,        -- 搜尋是否鎖定
    @dateTimeNow    DATETIME    -- 現在時間
)	
AS
BEGIN	
    SET NOCOUNT ON

    DECLARE @offset INT = (@pageIndex - 1) * @pageSize

    SELECT f_id, f_nickname, f_email, f_phone, f_unbanDate FROM t_members WITH(NOLOCK) 
    WHERE (@isLock = 1 AND f_unbanDate > @dateTimeNow) OR 
        (@isLock = 0 AND f_unbanDate <= @dateTimeNow)
    ORDER BY f_id DESC OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY

    RETURN
END