/* Migration Script 240510133412_pro_Board_getArticles.sql */

-- 移除SP
IF object_id('pro_Board_getArticles') IS NOT NULL DROP PROCEDURE pro_Board_getArticles

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticles]    Script Date: 2024/5/8 下午 05:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 文章總覽
    日期: 2024-05-08
*/

CREATE PROCEDURE [dbo].[pro_Board_getArticles]
(   --傳入值
	@memId		    INT,	        --會員ID
    @catId          INT,            --文章類別ID
    @titleKeyword   NVARCHAR(100)   --標題查詢文字
)	
AS
BEGIN
    /*
	在C#若沒輸入值會傳送預設值，分別為@memId:0 @catId:0 @titleKeyword: "TitleKeyword"
	有八種可能
	1.三種都等於預設值 = SELECT 全部不需要篩選
	2.會員ID
	3.文章類別ID
	4.標題查詢文字
	5.會員ID 文章類別ID
	6.會員ID 標題查詢文字	
	7.文章類別ID 標題查詢文字
	8.會員ID 文章類別ID 標題查詢文字
	*/

    -- 1.不需要篩選
    IF @memId = 0 AND @catId = 0 AND @titleKeyword = 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
	-- 2. 只接收到會員ID
    ELSE IF @memId != 0 AND @catId = 0 AND @titleKeyword = 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_memId = @memId
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
    -- 3. 只接收到文章類別ID
    ELSE IF @memId = 0 AND @catId != 0 AND @titleKeyword = 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_catId = @catId
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
    -- 4. 只接收到關鍵字
    ELSE IF @memId = 0 AND @catId = 0 AND @titleKeyword != 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_title LIKE '%' + @titleKeyword + '%'
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
    
    -- 5. 會員ID、文章類別ID
    ELSE IF @memId != 0 AND @catId != 0 AND @titleKeyword = 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_memId = @memId AND TA.f_catId = @catId
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END    
    -- 6. 會員ID、標題查詢
    ELSE IF @memId != 0 AND @catId = 0 AND @titleKeyword != 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_memId = @memId AND TA.f_title LIKE '%' + @titleKeyword + '%'
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
	-- 7. 文章類別ID、標題查詢
    ELSE IF @memId = 0 AND @catId != 0 AND @titleKeyword != 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_catId = @catId AND TA.f_title LIKE '%' + @titleKeyword + '%'
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
	-- 8. 三種都有值
    ELSE IF @memId != 0 AND @catId != 0 AND @titleKeyword != 'TitleKeyword'
    BEGIN
        SELECT TM.f_nickname AS memNickname, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, TA.f_lockDate AS lockDate, COUNT(TL.f_artId) AS likeCount
        FROM t_article TA
			INNER JOIN t_members TM ON TA.f_memId = TM.f_id
			LEFT JOIN t_likes TL ON TA.f_id = TL.f_artId
        WHERE TA.f_memId = @memId AND TA.f_catId = @catId AND TA.f_title LIKE '%' + @titleKeyword + '%'
        GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_lockDate, TA.f_id
		RETURN
    END
    RETURN
END