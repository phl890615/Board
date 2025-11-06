/*
    描述: 檢視管理員
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getManager]
(   --傳入值
	@id		INT		-- 管理員ID
)	
AS
BEGIN
    SET NOCOUNT ON

	--回傳單一管理員資料
	SELECT f_account, f_nickname, f_level FROM t_managers WITH(NOLOCK) WHERE f_id = @id
	RETURN
END