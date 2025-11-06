/*
    描述: 修改密碼表單
    日期: 2024-04-08
*/

CREATE PROCEDURE [dbo].[pro_Board_editPwd]
(   --傳入值
	@id			INT,		--會員ID				
    @oldPwd		CHAR(64),	--舊密碼				
	@newPwd		CHAR(64)	--新密碼		  
)	
AS
BEGIN
	-- 檢查帳號是否存在及密碼是否正確
	IF NOT EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = @id AND f_password = @oldPwd)
	BEGIN
		RETURN -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
	END

	-- 檢查新密碼是否與舊密碼相同
	IF @newPwd = @oldPwd
	BEGIN
		RETURN -- 沒執行任何CRUD，ExecuteNonQuery會回傳0
	END
	ELSE
	BEGIN
		-- 修改會員密碼
		UPDATE t_members WITH(ROWLOCK) SET f_password = @newPwd WHERE f_id = @id
		RETURN -- ExecuteNonQuery會回傳1
	END	
END