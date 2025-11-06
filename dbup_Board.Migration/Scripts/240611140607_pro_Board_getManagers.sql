/* Migration Script 240611140607_pro_Board_getManagers.sql */

-- 移除SP
IF object_id('pro_Board_getManagers') IS NOT NULL DROP PROCEDURE pro_Board_getManagers

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getManagers]    Script Date: 2024/6/11 下午 02:20:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 管理員列表
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getManagers]
(   --傳入值
	@pageIndex		INT,    -- 分頁索引參數
    @pageSize		INT     -- 分頁大小參數
)	
AS
BEGIN	
    SET NOCOUNT ON
	-- 若為第0頁(1-1)*30 會從第0行開始查尋，以此類推第二頁30行開始
    DECLARE @offset INT = (@pageIndex - 1) * @pageSize

    SELECT f_id, f_nickname, f_level FROM t_managers WITH(NOLOCK) ORDER BY f_id DESC
    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    RETURN
END