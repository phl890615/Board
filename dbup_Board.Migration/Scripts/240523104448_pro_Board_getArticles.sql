/* Migration Script 240523104448_pro_Board_getArticles.sql */

-- 移除SP
IF object_id('pro_Board_getArticles') IS NOT NULL DROP PROCEDURE pro_Board_getArticles

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticles]    Script Date: 2024/5/22 下午 05:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 文章總覽(移除SQL動態查詢，模糊查詢改用charIndex())
    日期: 2024-05-22
*/
CREATE PROCEDURE [dbo].[pro_Board_getArticles]
(   --傳入值
	@memId		    INT,			-- 會員ID
    @catId          INT,			-- 文章類別ID
    @titleKeyword   NVARCHAR(100),	-- 標題查詢文字
	@pageIndex		INT,		    -- 分頁索引參數
    @pageSize		INT,            -- 分頁大小參數
    @dateNow        DATE            -- 現在時間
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
    SET NOCOUNT ON
	-- 若為第0頁(1-1)*30 會從第0行開始查尋，以此類推第二頁30行開始
    DECLARE @offset INT = (@pageIndex - 1) * @pageSize

    -- 確保temp表不存在
    IF OBJECT_ID('tempdb..#TempArticles', 'U') IS NOT NULL DROP TABLE #TempArticles

    -- 創建temp表，用來存儲篩選的資料
    CREATE TABLE #TempArticles (
        artId INT,
        memId INT,
        catId INT,
        title NVARCHAR(100),
        createDate DATETIME
    )

    -- 判斷條件並插入篩選結果
    IF @memId = 0 AND @catId = 0 AND @titleKeyword = 'TitleKeyword' -- 1.不需要篩選
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK)
        WHERE f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId != 0 AND @catId = 0 AND @titleKeyword = 'TitleKeyword' -- 2.只接收到會員ID
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK) 
        WHERE f_memId = @memId AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId = 0 AND @catId != 0 AND @titleKeyword = 'TitleKeyword' -- 3.只接收到文章類別ID
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK)
        WHERE f_catId = @catId AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId = 0 AND @catId = 0 AND @titleKeyword != 'TitleKeyword' -- 4.只接收到關鍵字
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK)
        WHERE CHARINDEX(@titleKeyword, f_title) > 0 AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId != 0 AND @catId != 0 AND @titleKeyword = 'TitleKeyword' -- 5.會員ID、文章類別ID
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK)
        WHERE f_memId = @memId AND f_catId = @catId AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId != 0 AND @catId = 0 AND @titleKeyword != 'TitleKeyword' -- 6.會員ID、標題查詢
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK)
        WHERE f_memId = @memId AND CHARINDEX(@titleKeyword, f_title) > 0 AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId = 0 AND @catId != 0 AND @titleKeyword != 'TitleKeyword' -- 7.文章類別ID、標題查詢
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH(NOLOCK)
        WHERE f_catId = @catId AND CHARINDEX(@titleKeyword, f_title) > 0 AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END    
    ELSE IF @memId != 0 AND @catId != 0 AND @titleKeyword != 'TitleKeyword' -- 8.三種都有值
    BEGIN
        INSERT INTO #TempArticles (artId, memId, catId, title, createDate)
        SELECT f_id, f_memId, f_catId, f_title, f_createDate FROM t_article WITH (NOLOCK)
        WHERE f_memId = @memId AND f_catId = @catId AND CHARINDEX(@titleKeyword, f_title) > 0 AND f_lockDate < @dateNow
        ORDER BY f_createDate DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    END

    -- 利用temp表，抓取NickName及並利用子查詢計算文章讚數
    SELECT TM.f_nickname AS memNickname, TA.artId AS artId, TA.catId AS catId, TA.title AS title, TA.createDate AS createDate,
        (SELECT COUNT(*) FROM t_likes TL WITH(NOLOCK) WHERE TL.f_artId = TA.artId) AS likeCount
    FROM #TempArticles TA 
        INNER JOIN t_members TM WITH(NOLOCK) ON TA.memId = TM.f_id
    ORDER BY TA.createDate DESC

    -- 清除temp表
    DROP TABLE #TempArticles
    RETURN
END