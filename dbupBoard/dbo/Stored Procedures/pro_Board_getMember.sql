/*
    描述: 檢視會員員
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getMember]
(   --傳入值
	@id		INT		-- 會員ID
)	
AS
BEGIN
    SET NOCOUNT ON

	--回傳單一會員資料
	SELECT f_email, f_nickname, f_phone, f_gender, f_birth, f_reportNum, f_banNum, f_unbanDate FROM t_members WITH(NOLOCK) WHERE f_id = @id
	RETURN
END