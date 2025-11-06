/* Migration Script 240424093430_pro_Board_getQAAndEditPwd.sql */

-- 移除SP
IF object_id('pro_Board_getQAAndEditPwd') IS NOT NULL DROP PROCEDURE pro_Board_getQAAndEditPwd

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getQAAndEditPwd]    Script Date: 2024/4/17 上午 11:55:08 ******/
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
	@email		VARCHAR(80),	--會員帳號(email)
	@pwdQ		TINYINT,		--問題
	@pwdA		CHAR(64),		--答案
	@newPwd		CHAR(64)		--新密碼
)	
AS
BEGIN
/*
1.宣告變數@memId INT, @pwdQ1 TINYINT, @pwdA1 CHAR(64), @pwdQ2 TINYINT,@pwdA2 CHAR(64),@pwdQ3 TINYINT, DECLARE @pwdA3 CHAR(64)  
2.用傳入值@email抓出t_members的f_id並賦予@memId (t_question的外鍵f_memId)
3.利用變數@mamId抓出t_question的欄位資料並將值賦予變數:
@pwdQ1 = f_pwdQ1, @pwdA1 = f_pwdA1, @pwdQ2 = f_pwdQ2, @pwdA2 = f_pwdA2, @pwdQ3 = f_pwdQ3, @pwdA3 = f_pwdA3
4.判斷答案回答是否正確:
若@pwdQ1 = 傳入值@pwdQ, 判斷@pwdA1 = 傳入值@pwdA,
若@pwdQ2 = 傳入值@pwdQ, 判斷@pwdA2 = 傳入值@pwdA，
若@pwdQ3 = 傳入值@pwdQ, 判斷@pwdA3 = 傳入值@pwdA
5.若問題回答正確，將新密碼更新至資料庫
*/
	DECLARE @memId INT
	DECLARE @pwdQ1 TINYINT
	DECLARE @pwdA1 CHAR(64)
	DECLARE @pwdQ2 TINYINT
	DECLARE @pwdA2 CHAR(64)
	DECLARE @pwdQ3 TINYINT
	DECLARE @pwdA3 CHAR(64)

	--用Email抓出t_members的f_id (t_question的外鍵f_memId)
	SELECT @memId = f_id FROM t_members WITH(NOLOCK) WHERE f_email = @email
	--判斷@memId 是否成功被賦予值
	IF (@memId IS NULL)
	BEGIN 
		RETURN --沒執行任何CRUD，ExecuteNonQuery會回傳0
	END
	--抓出問題與答案
	SELECT @pwdQ1 = f_pwdQ1, @pwdA1 = f_pwdA1, @pwdQ2 = f_pwdQ2, @pwdA2 = f_pwdA2, @pwdQ3 = f_pwdQ3, @pwdA3 = f_pwdA3
	FROM t_question WITH(NOLOCK) WHERE f_memId = @memId

	--判斷配對的回答是否正確
	IF (@pwdQ1 = @pwdQ AND @pwdA1 = @pwdA) OR (@pwdQ2 = @pwdQ AND @pwdA2 = @pwdA) OR (@pwdQ3 = @pwdQ AND @pwdA3 = @pwdA)
	BEGIN
		--問題回答正確，執行更新密碼
		UPDATE t_members WITH(ROWLOCK) SET f_password = @newPwd WHERE f_id = @memId
		RETURN --執行成功ExecuteNonQuery會回傳1
	END
	ELSE
	BEGIN
		RETURN --沒執行任何CRUD，ExecuteNonQuery會回傳0
	END
END