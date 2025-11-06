/*
    描述: 刪除文章讚數
    日期: 2024-05-03
*/

CREATE PROCEDURE [dbo].[pro_Board_delLike]
(   --傳入值
	@memId		INT,		--會員ID
	@artId		INT			--文章ID
)	
AS
BEGIN
	-- 刪除讚數
	DELETE FROM t_likes WHERE f_memId = @memId AND f_artId = @artId
	RETURN -- ExecuteNonQuery會回傳1

END