/* Migration Script 240402161535_pro_Board_addQA.sql */

-- 移除SP
IF object_id('pro_Board_addQA') IS NOT NULL DROP PROCEDURE pro_Board_addQA

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addQA]    Script Date: 2024/4/2 下午 04:16:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 忘記密碼備援問題設置
    日期: 2024-04-02
*/

CREATE PROCEDURE [dbo].[pro_Board_addQA]
(   --傳入值
	@memId		INT,			--使用者代號
	@pwdQ1		TINYINT,		--問題1
    @pwdA1		CHAR(64),	    --答案1
	@pwdQ2		TINYINT,		--問題2
    @pwdA2		CHAR(64),	    --答案2
	@pwdQ3		TINYINT,		--問題3
    @pwdA3		CHAR(64)	    --答案3
)	
AS
BEGIN
	BEGIN TRY
		-- 檢查帳戶是否存在
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_id = @memId)
		BEGIN
			RETURN 0;
		END

		-- 檢查問題是否已設置
		IF EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_question] WITH(NOLOCK) WHERE f_memId = @memId)
		BEGIN
			RETURN 0;
		END

		-- 新增問題
		INSERT INTO [DWBoard].[dbo].[t_question]
		(f_memId, f_pwdQ1, f_pwdA1, f_pwdQ2, f_pwdA2, f_pwdQ3 , f_pwdA3)
		VALUES (@memId, @pwdQ1, @pwdA1, @pwdQ2, @pwdA2, @pwdQ3, @pwdA3)

	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END