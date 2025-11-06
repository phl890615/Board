/* Migration Script 240402155533_pro_Board_delUser.sql */

-- 移除SP
IF object_id('pro_Board_delUser') IS NOT NULL DROP PROCEDURE pro_Board_delUser

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delUser]    Script Date: 2024/4/2 下午 01:19:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 會員刪除
    日期: 2024-04-02
*/

CREATE PROCEDURE [dbo].[pro_Board_delUser]
(   --傳入值
	@id	 INT  --會員ID
)	
AS
BEGIN
	BEGIN TRY
		-- 檢查帳號是否存在
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @id)
		BEGIN
			RETURN 0;
		END

		-- 以會員ID刪除指定資料
		DELETE FROM [DWBoard].[dbo].[t_members] WHERE f_id = @id;
		

	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END