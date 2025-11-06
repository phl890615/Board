/* Migration Script 240503115005_pro_Board_addLike.sql */

-- 移除SP
IF object_id('pro_Board_addLike') IS NOT NULL DROP PROCEDURE pro_Board_addLike

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addLike]    Script Date: 2024/5/3 上午 09:46:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 新增文章讚數
    日期: 2024-05-03
*/

CREATE PROCEDURE [dbo].[pro_Board_addLike]
(   --傳入值
	@memId		INT,		--會員ID
	@artId		INT			--文章ID
)	
AS
BEGIN
	SET NOCOUNT ON
	-- 檢查文章ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @artId)
    BEGIN
        RETURN 0 -- 文章不存在
    END
        
    -- 檢查是否已按讚
    IF EXISTS (SELECT 1 FROM t_likes WITH(NOLOCK) WHERE f_memId = @memId AND f_artId = @artId)
    BEGIN
        RETURN -1 -- 已經按過讚
    END
        
    -- 新增讚數
    INSERT INTO t_likes(f_memId, f_artId) VALUES (@memId, @artId)        
    RETURN 1 -- 成功新增讚數
END