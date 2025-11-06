/* Migration Script 240611153550_pro_Board_getMembers.sql */

-- 移除SP
IF object_id('pro_Board_getMembers') IS NOT NULL DROP PROCEDURE pro_Board_getMembers

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getMembers]    Script Date: 2024/6/11 下午 03:45:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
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