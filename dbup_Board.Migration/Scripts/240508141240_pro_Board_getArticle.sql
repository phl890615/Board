/* Migration Script 240508141240_pro_Board_getArticle.sql */

-- 移除SP
IF object_id('pro_Board_getArticle') IS NOT NULL DROP PROCEDURE pro_Board_getArticle

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticle]    Script Date: 2024/5/8 下午 02:13:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 單一文章頁面(移除WITH，ISNULL)
    日期: 2024-05-08
*/

CREATE PROCEDURE [dbo].[pro_Board_getArticle]
(   --傳入值
	@id		INT		--文章ID
)	
AS
BEGIN
    -- 查詢文章及相關會員資訊，同時計算點讚數
    SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, 
        COUNT(TL.f_artId) AS likeCount  -- 使用LEFT JOIN計算點讚數，這裡COUNT將自動處理為0如果沒有點讚
    FROM t_article TA WITH (NOLOCK)
        INNER JOIN t_members TM WITH (NOLOCK) ON TA.f_memId = TM.f_id 
        LEFT JOIN t_likes TL WITH (NOLOCK) ON TA.f_id = TL.f_artId
    WHERE TA.f_id = @id
    GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate
    RETURN
END