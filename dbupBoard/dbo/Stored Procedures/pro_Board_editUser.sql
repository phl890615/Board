/*
    描述: 會員修改
    日期: 2024-04-02
*/

CREATE PROCEDURE [dbo].[pro_Board_editUser]
(   --傳入值
	@id			INT,			--會員ID
    @nickname	NVARCHAR(20),	--會員名稱
	@phone		CHAR(10),		--會員電話
	@gender		BIT,			--判斷男女 0:女 1:男
	@birth		DATETIME		--會員生日
)	
AS
BEGIN
	-- 檢查帳號是否存在
	IF EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = @id)
	BEGIN
		-- 修改會員資料
		UPDATE t_members WITH(ROWLOCK) SET f_nickname = @nickname, f_phone = @phone, f_gender = @gender, f_birth = @birth WHERE f_id = @id
		RETURN -- ExecuteNonQuery會回傳1
	END
	ELSE
	BEGIN
		RETURN -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
	END
END