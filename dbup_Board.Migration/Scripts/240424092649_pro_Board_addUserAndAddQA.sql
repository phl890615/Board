/* Migration Script 240424092649_pro_Board_addUserAndAddQA.sql */

-- 移除SP
IF object_id('pro_Board_addUserAndAddQA') IS NOT NULL DROP PROCEDURE pro_Board_addUserAndAddQA

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addUserAndAddQA]    Script Date: 2024/4/23 下午 18:27:25 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 會員註冊and新增備援問題
    日期: 2024-04-23
*/

CREATE PROCEDURE [dbo].[pro_Board_addUserAndAddQA]
(   --傳入值
	@email		VARCHAR(80),	--會員帳號(email)
	@password	CHAR(64),		--密碼
    @nickname	NVARCHAR(20),   --會員名稱
	@phone		CHAR(10),		--會員電話
	@gender		BIT,			--判斷男女 0:女 1:男
	@birth		DATE,			--會員生日
	@reportNum  TINYINT,		--文章或留言鎖定次數
	@lock		BIT,			--是否鎖定 0:否 1:是
	@banNum		TINYINT,		--封鎖次數
	@unbanDate  DATETIME,		--解鎖日期
	@pwdQ1		TINYINT,		--問題1
    @pwdA1		CHAR(64),	    --答案1
	@pwdQ2		TINYINT,		--問題2
    @pwdA2		CHAR(64),	    --答案2
	@pwdQ3		TINYINT,		--問題3
    @pwdA3		CHAR(64)	    --答案3
)	
AS
BEGIN
	DECLARE @memId INT -- 會員ID
	-- 檢查帳號是否已存在(不存在才進行Insert)
	IF NOT EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_email = @email)
	BEGIN
		-- 新增帳號
		INSERT INTO t_members(f_email, f_password, f_nickname, f_phone, f_gender, f_birth , f_reportNum, f_lock, f_banNum, f_unbanDate)
		VALUES (@email, @password, @nickname, @phone, @gender, @birth, @reportNum, @lock, @banNum, @unbanDate)
		
		IF (@@ROWCOUNT = 1)
		BEGIN
			SET @memId = SCOPE_IDENTITY()
			-- 利用@memId新增備援問題
			INSERT INTO t_question(f_memId, f_pwdQ1, f_pwdA1, f_pwdQ2, f_pwdA2, f_pwdQ3 , f_pwdA3)
			VALUES (@memId, @pwdQ1, @pwdA1, @pwdQ2, @pwdA2, @pwdQ3, @pwdA3)
			RETURN --分別新增成功兩次，每次都一筆資料，ExecuteNonQuery 總共會回傳2
		END
		ELSE
		BEGIN
			RETURN --沒有執行任何 CRUD，ExecuteNonQuery 會回傳0
		END		

	END
	ELSE
	BEGIN
		RETURN --沒執行任何CRUD，ExecuteNonQuery會回傳0
	END
END