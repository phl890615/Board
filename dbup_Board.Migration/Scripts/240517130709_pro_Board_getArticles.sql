/* Migration Script 240517130709_pro_Board_getArticles.sql */

-- 移除SP
IF object_id('pro_Board_getArticles') IS NOT NULL DROP PROCEDURE pro_Board_getArticles

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getArticles]    Script Date: 2024/5/10 下午 04:27:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 文章總覽(直接判斷鎖定時間，利用動態SQL查詢)
    日期: 2024-05-10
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
    -- 建立動態SQL查询
    DECLARE @SQL NVARCHAR(1000)
    SET @SQL = 'SELECT TM.f_nickname AS memNickname, TA.f_id AS artId, TA.f_catId AS catId, TA.f_title AS title, TA.f_createDate AS createDate, COUNT(TL.f_artId) AS likeCount
                FROM t_article TA WITH (NOLOCK)
                    INNER JOIN t_members TM WITH (NOLOCK) ON TA.f_memId = TM.f_id
                    LEFT JOIN t_likes TL WITH (NOLOCK) ON TA.f_id = TL.f_artId
                WHERE TA.f_lockDate < @dateNow ' -- 只抓取未鎖定文章    
    -- 做每種可能的判斷
    IF @memId != 0 OR @catId != 0 OR @titleKeyword != 'TitleKeyword'
    BEGIN
        IF @memId != 0
            SET @SQL += ' AND TA.f_memId = @memId'
        IF @catId != 0
            SET @SQL += ' AND TA.f_catId = @catId'
        IF @titleKeyword != 'TitleKeyword'
            SET @SQL += ' AND TA.f_title LIKE ''%' + @titleKeyword + '%'''
    END
	 -- DESC 降序排列，OFFSET (要跳過的資料行數) ROWS , FETCH NEXT (要抓取的資料行數) ROWS ONLY
    SET @SQL += ' GROUP BY TM.f_nickname, TA.f_catId, TA.f_title, TA.f_createDate, TA.f_id
                  ORDER BY TA.f_createDate DESC
                  OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY'
	/*
	1.@SQL：包含要執行的SQL語句字串。
	2.定義了@SQL中，用到的所有參数的類型，這邊'N'前綴表示隨後的字串符合NVARCHAR類型
	3.第三行：提供了每个參数值。
	*/
    EXEC sp_executesql @SQL, 
        N'@memId INT, @catId INT, @titleKeyword NVARCHAR(100), @pageSize INT, @offset INT, @dateNow DATE',
        @memId, @catId, @titleKeyword, @pageSize, @offset, @dateNow
    RETURN
END