/* Migration Script 240418161135_pro_Board_getUserJwt.sql */

-- 移除SP
IF object_id('pro_Board_getUserJwt') IS NOT NULL DROP PROCEDURE pro_Board_getUserJwt

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getUserJwt]    Script Date: 2024/4/15 下午 03:50:14 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: JWT回傳值
    日期: 2024-04-15
*/

CREATE PROCEDURE [dbo].[pro_Board_getUserJwt]
(   --傳入值
	@id INT  -- 會員ID
)	
AS
BEGIN
	BEGIN TRY
		-- 檢查帳號是否存在
		IF EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @id)
		BEGIN
			-- 回傳JWT所需資料
			SELECT f_id, f_email, f_nickname, f_lock FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @id
			RETURN 1; -- 成功
		END
		ELSE
		BEGIN
			RETURN 0; -- 失敗
		END
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END