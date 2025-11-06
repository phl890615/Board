/*
    描述: 刪除管理員
    日期: 2024-06-12
*/

CREATE PROCEDURE [dbo].[pro_Board_delManager]
(   --傳入值
	@id			INT			-- 管理員ID
)	
AS
BEGIN
	DELETE FROM t_managers WHERE f_id = @id
	RETURN 
END