/* Migration Script 240528144909_pro_Board_addLikes.sql */

-- 移除SP
IF object_id('pro_Board_addLikes') IS NOT NULL DROP PROCEDURE pro_Board_addLikes

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addLikes]    Script Date: 2024/5/28/ 上午 11:20:21 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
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
    SET NOCOUNT ON

    -- 新增資料並統計新增的資料筆數
    INSERT INTO t_likes (f_memId, f_artId)
    SELECT TLD.memId, TLD.artId FROM @likesData TLD
    WHERE NOT EXISTS (SELECT 1 FROM t_likes WITH(NOLOCK) WHERE f_memId = TLD.memId AND f_artId = TLD.artId) -- 檢查是否已按讚
    AND EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = TLD.artId) -- 檢查文章ID是否真實存在

    IF (@@ROWCOUNT > 0)
	BEGIN
		RETURN 1
	END
END