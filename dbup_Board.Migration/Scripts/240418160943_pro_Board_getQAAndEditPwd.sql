/* Migration Script 240418160943_pro_Board_getQAAndEditPwd.sql */

-- 移除SP
IF object_id('pro_Board_getQAAndEditPwd') IS NOT NULL DROP PROCEDURE pro_Board_getQAAndEditPwd

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getQAAndEditPwd]    Script Date: 2024/4/15 上午 11:55:08 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
    描述: 忘記密碼表單
    日期: 2024-04-17
*/

CREATE PROCEDURE [dbo].[pro_Board_getQAAndEditPwd]
(   --傳入值
	@email		VARCHAR(80),			-- 會員帳號(email)
	@pwdQ		TINYINT,				-- 問題
	@pwdA		CHAR(64),				-- 答案
	@newPwd		CHAR(64)				-- 新密碼
)	
AS
BEGIN
DECLARE @memId INT;
DECLARE @pwdQ1 TINYINT;
DECLARE @pwdA1 CHAR(64);
DECLARE @pwdQ2 TINYINT;
DECLARE @pwdA2 CHAR(64);
DECLARE @pwdQ3 TINYINT;
DECLARE @pwdA3 CHAR(64);

/*
1.用Email抓出t_members的f_id (t_question的外鍵f_memId)
2.判斷答案回答是否正確:利用抓出的外鍵f_memId判斷t_question裡的欄位資料，若欄位資料f_pwdQ1 = 傳入值@pwdQ, 判斷f_pwdA1 = @pwdA,
若f_pwdQ2 = @pwdQ, 判斷f_pwdA2 = @pwdA，若f_pwdQ3 = @pwdQ, 判斷 f_pwdA3 = @pwdA
3.若問題回答正確，進行將新密碼更新至資料庫
*/
	BEGIN TRY
		-- 檢查帳號是否存在
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_email = @email)
		BEGIN
			RETURN; -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
		END

		-- 用Email抓出t_members的f_id (t_question的外鍵f_memId)
		SELECT @memId = f_id FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_email = @email;

		-- 檢查問題是否設置
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_question] WITH(NOLOCK) WHERE f_memId = @memId)
		BEGIN
			RETURN; -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
		END
		
		-- 抓出問題與答案
		SELECT @pwdQ1 = f_pwdQ1, @pwdA1 = f_pwdA1,
				@pwdQ2 = f_pwdQ2, @pwdA2 = f_pwdA2,
				 @pwdQ3 = f_pwdQ3, @pwdA3 = f_pwdA3
		FROM [DWBoard].[dbo].[t_question] WITH(NOLOCK)
		WHERE f_memId = @memId;

		-- 判斷配對的回答是否正確
		IF (@pwdQ1 = @pwdQ AND @pwdA1 = @pwdA) OR
		    (@pwdQ2 = @pwdQ AND @pwdA2 = @pwdA) OR
             (@pwdQ3 = @pwdQ AND @pwdA3 = @pwdA)
		BEGIN
			-- 問題回答正確，執行更新密碼
			UPDATE [DWBoard].[dbo].[t_members] WITH(ROWLOCK)
			SET f_password = @newPwd
			WHERE f_id = @memId;
			RETURN; -- 執行成功ExecuteNonQuery會回傳1
		END
		ELSE
		BEGIN
			RETURN; -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
		END

	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END