/*
    描述: 會員刪除
    日期: 2024-04-02
*/

CREATE PROCEDURE [dbo].[pro_Board_delUser]
(   --傳入值
	@id		INT		--會員ID
)	
AS
BEGIN
	--以會員ID刪除指定資料
	DELETE FROM t_members WHERE f_id = @id	
END