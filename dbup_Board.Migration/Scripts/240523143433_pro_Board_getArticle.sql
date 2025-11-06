/* Migration Script 240523143433_pro_Board_getArticle.sql */


-- 移除SP
IF object_id('pro_Board_getArticle') IS NOT NULL DROP PROCEDURE pro_Board_getArticle

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticle]    Script Date: 2024/5/22 下午 05:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 單一文章頁面(讚數另外Select Count)
    日期: 2024-05-22
*/

CREATE PROCEDURE [dbo].[pro_Board_getArticle]
(   --傳入值
	@id             INT,        -- 文章ID
    @dateNow        DATE        -- 現在時間
)	
AS
BEGIN
    -- 宣告變數來儲存讚數
    DECLARE @likeCount INT

    -- 獲取讚數
    SELECT @likeCount = COUNT(*) FROM t_likes WITH (NOLOCK) WHERE f_artId = @id

    -- 查詢文章及相關會員資訊，同時回傳讚數
    SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, @likeCount AS likeCount
    FROM t_article TA WITH (NOLOCK)
        INNER JOIN t_members TM WITH (NOLOCK) ON TA.f_memId = TM.f_id 
    WHERE TA.f_id = @id AND TA.f_lockDate < @dateNow
    RETURN
END