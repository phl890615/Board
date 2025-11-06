/* Migration Script 240503131630_pro_Board_getArticle.sql */

-- 移除SP
IF object_id('pro_Board_getArticle') IS NOT NULL DROP PROCEDURE pro_Board_getArticle

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticle]    Script Date: 2024/5/2 下午 04:05:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 單一文章頁面
    日期: 2024-05-02
*/

CREATE PROCEDURE [dbo].[pro_Board_getArticle]
(   --傳入值
	@id		INT		--文章ID
)	
AS
BEGIN
	-- 使用CTE來計算讚數
    WITH t_likeCount AS (SELECT f_artId, COUNT(*) AS likeCount FROM t_likes WITH(NOLOCK) WHERE f_artId = @id GROUP BY f_artId)
    -- 使用CTE結果來進行查詢
    SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, 
	ISNULL(TLC.likeCount, 0) AS likeCount FROM t_article AS TA WITH(NOLOCK) JOIN t_members AS TM WITH(NOLOCK) ON TA.f_memId = TM.f_id 
	LEFT JOIN t_likeCount AS TLC WITH(NOLOCK) ON TA.f_id = TLC.f_artId WHERE TA.f_id = @id
	RETURN
END