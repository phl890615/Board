/*
    描述: 修改文章
    日期: 2024-05-03
*/

CREATE PROCEDURE [dbo].[pro_Board_editArticle]
(   --傳入值
	@id			INT,			--文章ID
    @memId		INT,			--會員ID
	@catId		INT,			--文章類別ID
	@title		NVARCHAR(100)	--文章標題
)	
AS
BEGIN
	-- 確定文章是否是該會員的
	IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @id AND f_memId = @memId)
	BEGIN
		RETURN -- ExecuteNonQuery會回傳0
	END

	-- 修改會員資料
	UPDATE t_article WITH(ROWLOCK) SET f_catId = @catId, f_title = @title WHERE f_id = @id
	RETURN -- ExecuteNonQuery會回傳1	
END