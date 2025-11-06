/* Migration Script 240402155419_pro_Board_getUser.sql */

-- 移除SP
IF object_id('pro_Board_getUser') IS NOT NULL DROP PROCEDURE pro_Board_getUser

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getUser]    Script Date: 2024/4/2 下午 01:16:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 會員檢視
    日期: 2024-04-02
*/

CREATE PROCEDURE [dbo].[pro_Board_getUser]
(   --傳入值
	@id INT  --會員ID
)	
AS
BEGIN
	BEGIN TRY
		-- 檢查帳號是否存在
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @id)
		BEGIN
			RETURN 0;
		END

		-- 回傳會員檢視資料
		SELECT f_email, f_nickname, f_phone, f_gender, f_birth FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @id
		

	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END