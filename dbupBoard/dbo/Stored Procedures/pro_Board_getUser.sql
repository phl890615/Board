/*
    描述: 會員檢視
    日期: 2024-04-02
*/

CREATE PROCEDURE [dbo].[pro_Board_getUser]
(   --傳入值
	@id		INT		--會員ID
)	
AS
BEGIN
	--回傳會員檢視資料
	SELECT f_email, f_nickname, f_phone, f_gender, f_birth FROM t_members WITH(NOLOCK) WHERE f_id = @id
	RETURN
END