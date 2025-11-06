/* Migration Script 240607143922_pro_Board_delArtMsgByLockDate.sql */

-- 移除SP
IF object_id('pro_Board_delArtMsgByLockDate') IS NOT NULL DROP PROCEDURE pro_Board_delArtMsgByLockDate

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delArtMsgByLockDate]    Script Date: 2024/6/7 下午 13:37:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 文章及留言刪除時間判斷
    日期: 2024-06-07
*/

CREATE PROCEDURE [dbo].[pro_Board_delArtMsgByLockDate]
(
    @dateNow    DATE     -- 現在時間
)
AS
BEGIN
    SET NOCOUNT ON

	-- 建立Temp表
	CREATE TABLE #DeletedArtId (artId INT)

	-- 將被刪除文章的文章ID存入暫存表
	DELETE FROM t_article OUTPUT deleted.f_id INTO #DeletedArtId(artId) WHERE f_lockDate = @dateNow

	-- 檢查#DeletedArtId是否有資料
	IF EXISTS (SELECT 1 FROM #DeletedArtId)
	BEGIN
		-- 刪除該文章相關的讚數
		DELETE FROM t_likes WHERE f_artId IN (SELECT artId FROM #DeletedArtId)

		-- 刪除該文章相關的留言
		DELETE FROM t_message WHERE f_artId IN (SELECT artId FROM #DeletedArtId)
	END
	
	-- 回傳刪除的artId
	SELECT artId FROM #DeletedArtId
    -- 刪除符合 @dateNow的資料，並回傳artId, msgId
	DELETE FROM t_message OUTPUT deleted.f_artId As artId, deleted.f_id AS msgId WHERE f_lockDate = @dateNow

	DROP TABLE #DeletedArtId
    RETURN
END