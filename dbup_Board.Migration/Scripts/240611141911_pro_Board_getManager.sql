/* Migration Script 240611141911_pro_Board_getManager.sql */

-- 移除SP
IF object_id('pro_Board_getManager') IS NOT NULL DROP PROCEDURE pro_Board_getManager

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getManager]    Script Date: 2024/6/11 下午 02:25:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 檢視管理員
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getManager]
(   --傳入值
	@id		INT		-- 管理員ID
)	
AS
BEGIN
    SET NOCOUNT ON
    -- 檢查管理員ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_managers WITH(NOLOCK) WHERE f_id = @id)
    BEGIN
        RETURN
    END

	--回傳單一管理員資料
	SELECT f_account, f_nickname, f_level FROM t_managers WITH(NOLOCK) WHERE f_id = @id
	RETURN
END