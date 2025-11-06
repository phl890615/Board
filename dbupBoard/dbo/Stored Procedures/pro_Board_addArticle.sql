/*
    描述: 新增文章
    日期: 2024-04-30
*/

CREATE PROCEDURE [dbo].[pro_Board_addArticle]
(   --傳入值
	@memId		INT,			--會員ID
	@catId		INT,			--文章類別ID
    @title		NVARCHAR(100),  --文章標題
	@createDate	DATETIME		--文章發表時間
)	
AS
BEGIN
	-- 檢查會員ID是否存在
    IF NOT EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = @memId)
    BEGIN
        RETURN
    END

	-- 新增文章
	INSERT INTO t_article(f_memId, f_catId, f_title, f_createDate, f_lockDate)
	OUTPUT inserted.f_id AS artId
	VALUES (@memId, @catId, @title, @createDate, '1980-01-01')

	RETURN -- ExecuteScalar 獲取artId
END