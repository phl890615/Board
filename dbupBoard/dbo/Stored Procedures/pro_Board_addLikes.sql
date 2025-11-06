/*
    描述: 批量新增文章讚數
    日期: 2024-05-28
*/

CREATE PROCEDURE [dbo].[pro_Board_addLikes]
(
    @likesData dbo.type_Board_addLikesData READONLY
)
AS
BEGIN
    -- 新增資料
    INSERT INTO t_likes (f_memId, f_artId)
    SELECT TLD.memId, TLD.artId FROM @likesData TLD
    WHERE NOT EXISTS (SELECT 1 FROM t_likes WITH(NOLOCK) WHERE f_memId = TLD.memId AND f_artId = TLD.artId) -- 檢查是否已按讚
    AND EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = TLD.artId) -- 檢查文章ID是否真實存在
	RETURN 
END