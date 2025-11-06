/* Migration Script 240604103855_pro_Board_addManager.sql */

-- 移除SP
IF object_id('pro_Board_addManager') IS NOT NULL DROP PROCEDURE pro_Board_addManager

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addManager]    Script Date: 2024/6/4 上午 11:00:21 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 新增管理員
    日期: 2024-06-04
*/

CREATE PROCEDURE [dbo].[pro_Board_addManager]
(   --傳入值
	@account	VARCHAR(20),	--管理員帳號
	@password	CHAR(64),		--密碼
    @nickname	NVARCHAR(10),   --管理員名稱
	@level		SMALLINT		--級別(權限)
)	
AS
BEGIN
	SET NOCOUNT ON
	-- 檢查管理者帳號是否已存在(不存在才進行Insert)
	IF NOT EXISTS (SELECT 1 FROM t_managers WITH(NOLOCK) WHERE f_account = @account)
	BEGIN
		-- 新增帳號
		INSERT INTO t_managers(f_account, f_password, f_nickname, f_level, f_sId)
		VALUES (@account, @password, @nickname, @level, '11111111111111111111111111111111')
		
		IF (@@ROWCOUNT = 1)
		BEGIN			
			RETURN 1 -- 新增成功
		END
		ELSE
		BEGIN
			RETURN 0 -- 新增錯誤
		END
	END
	ELSE
	BEGIN
		RETURN -1 -- 帳號已存在
	END
END