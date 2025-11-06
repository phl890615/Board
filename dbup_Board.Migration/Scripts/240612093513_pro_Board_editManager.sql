/* Migration Script 240612093513_pro_Board_editManager.sql */

-- 移除SP
IF object_id('pro_Board_editManager') IS NOT NULL DROP PROCEDURE pro_Board_editManager

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_editManager]    Script Date: 2024/6/11 下午 02:45:41 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 修改管理員
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_editManager]
(   --傳入值
	@id			INT,			-- 管理員ID
	@account	VARCHAR(20),	-- 管理員帳號
	@password	CHAR(64),		-- 密碼
    @nickname	NVARCHAR(10),   -- 管理員名稱
	@level		SMALLINT		-- 級別(權限)
)	
AS
BEGIN
	SET NOCOUNT ON

	-- 檢查管理者帳號是否存在
    IF NOT EXISTS (SELECT 1 FROM t_managers WITH(NOLOCK) WHERE f_id = @id)
    BEGIN
        RETURN 0
    END

	-- 修改管理員
	UPDATE t_managers WITH(ROWLOCK) SET f_account = @account, f_password = @password, f_nickname = @nickname, f_level = @level WHERE f_id = @id		
	RETURN 1 
END