/* Migration Script 240418161029_pro_Board_editPwd.sql */

-- 移除SP
IF object_id('pro_Board_editPwd') IS NOT NULL DROP PROCEDURE pro_Board_editPwd

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_editPwd]    Script Date: 2024/4/8 上午 10:40:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 修改密碼表單
    日期: 2024-04-08
*/

CREATE PROCEDURE [dbo].[pro_Board_editPwd]
(   --傳入值
	@id			INT,						
    @oldPwd		CHAR(64),					
	@newPwd		CHAR(64)					  
)	
AS
BEGIN
	BEGIN TRY

		-- 檢查帳號是否存在及密碼是否正確
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @id AND f_password = @oldPwd)
		BEGIN
			RETURN; -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
		END

		-- 檢查新密碼是否與舊密碼相同
		IF @newPwd = @oldPwd
		BEGIN
			RETURN; -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
		END
		ELSE
		BEGIN
			-- 修改會員密碼
			UPDATE [DWBoard].[dbo].[t_members] WITH(ROWLOCK) SET f_password = @newPwd WHERE f_id = @id;
			RETURN; -- ExecuteNonQuery會回傳1
		END
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END