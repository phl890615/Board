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
		INSERT INTO t_members(f_email, f_password, f_nickname, f_phone, f_gender, f_birth , f_reportNum, f_banNum, f_unbanDate)
		VALUES (@email, @password, @nickname, @phone, @gender, @birth, 0, 0, '1980-01-01 00:00:00.000')
		
		IF (@@ROWCOUNT = 1)
		BEGIN
			SET @memId = SCOPE_IDENTITY()
			-- 利用@memId新增備援問題
			INSERT INTO t_question(f_memId, f_pwdQ1, f_pwdA1, f_pwdQ2, f_pwdA2, f_pwdQ3 , f_pwdA3)
			VALUES (@memId, @pwdQ1, @pwdA1, @pwdQ2, @pwdA2, @pwdQ3, @pwdA3)
			RETURN --分別新增成功兩次，每次都一筆資料，ExecuteNonQuery 總共會回傳2
		END
	END
	ELSE
	BEGIN
		RETURN --沒執行任何CRUD，ExecuteNonQuery會回傳0
	END
END