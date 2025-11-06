/* Migration Script 240503134506_pro_Board_delArticle.sql */

-- 移除SP
IF object_id('pro_Board_delArticle') IS NOT NULL DROP PROCEDURE pro_Board_delArticle

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delArticle]    Script Date: 2024/5/3 下午 02:34:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 刪除文章
    日期: 2024-05-03
*/

CREATE PROCEDURE [dbo].[pro_Board_delArticle]
(   
    --傳入值
    @id      INT,    --文章ID
    @memId   INT     --會員ID
)   
AS
BEGIN
	SET NOCOUNT ON
    -- 宣告變數來儲存每個DELETE操作的影響行數
    DECLARE @likeCounts INT
    DECLARE @msgCounts  INT
    DECLARE @artCounts  INT

	-- 確定文章是否是該會員的
	IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @id AND f_memId = @memId)
	BEGIN
		RETURN 0 -- 沒權限
	END

    -- 刪除該文章相關讚數
    DELETE FROM t_likes WHERE f_artId = @id
    SET @likeCounts = @@ROWCOUNT -- 儲存影響行數
	-- 刪除該文章相關留言
    DELETE FROM t_message WHERE f_artId = @id
    SET @msgCounts = @@ROWCOUNT -- 儲存影響行數
    -- 再刪除文章
    DELETE FROM t_article WHERE f_id = @id AND f_memId = @memId
    SET @artCounts = @@ROWCOUNT -- 儲存影響行數
    
    -- 返回影響行數
    SELECT @likeCounts AS likeCounts, @msgCounts AS msgCounts, @artCounts AS artCounts
    RETURN 1 -- 刪除成功
END