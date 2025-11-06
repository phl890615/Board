/* Migration Script 240530132004_pro_Board_getArticleAndGetMessages.sql */

-- 移除SP
IF object_id('pro_Board_getArticleAndGetMessages') IS NOT NULL DROP PROCEDURE pro_Board_getArticleAndGetMessages

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticleAndGetMessages]    Script Date: 2024/5/30 下午 02:08:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 單一文章頁面與留言列表
    日期: 2024-05-30
*/

CREATE PROCEDURE [dbo].[pro_Board_getArticleAndGetMessages]
(
    @id         INT,        -- 文章ID
    @dateNow    DATE,       -- 現在時間
    @offset     INT,        -- 跳過的留言數量
    @fetch      INT         -- 抓取的留言數量
)
AS
BEGIN
    SET NOCOUNT ON

    -- 檢查文章ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @id)
    BEGIN
        RETURN 0 -- 文章不存在
    END

    -- 宣告變數來儲存讚數
    DECLARE @likeCount INT

    -- 獲取讚數
    SELECT @likeCount = COUNT(*) FROM t_likes WITH (NOLOCK) WHERE f_artId = @id

    -- 查詢文章及相關會員資訊，同時回傳讚數
    SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, @likeCount AS likeCount
    FROM t_article TA WITH (NOLOCK)
        INNER JOIN t_members TM WITH (NOLOCK) ON TA.f_memId = TM.f_id
    WHERE TA.f_id = @id AND TA.f_lockDate < @dateNow

    -- 如果該文章沒有任何留言，直接RETURN
    IF NOT EXISTS (SELECT 1 FROM t_message WITH(NOLOCK) WHERE f_artId = @id)
    BEGIN
        RETURN 1 -- 文章沒有任何留言
    END

    -- 查詢留言及留言者姓名
    SELECT TM.f_nickname AS memNickname, TMSG.f_id AS msgId, TMSG.f_createDate AS createDate 
    FROM t_message TMSG WITH (NOLOCK)
        INNER JOIN t_members TM WITH (NOLOCK) ON TMSG.f_memId = TM.f_id
    WHERE TMSG.f_artId = @id AND TMSG.f_lockDate < @dateNow
    ORDER BY TMSG.f_id DESC
    OFFSET @offset ROWS FETCH NEXT @fetch ROWS ONLY
    RETURN 2 -- 文章有留言
END