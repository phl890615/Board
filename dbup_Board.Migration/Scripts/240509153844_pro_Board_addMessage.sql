/* Migration Script 240509153844_pro_Board_addMessage.sql */

-- 移除SP
IF object_id('pro_Board_addMessage') IS NOT NULL DROP PROCEDURE pro_Board_addMessage

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addMessage]    Script Date: 2024/5/9 下午 02:44:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 新增留言
    日期: 2024-05-09
*/

CREATE PROCEDURE [dbo].[pro_Board_addMessage]
(   --傳入值
	@memId		INT,			--會員ID
	@artId		INT,			--文章ID
	@createDate	DATETIME		--留言發表時間
)	
AS
BEGIN
	SET NOCOUNT ON
	-- 檢查文章ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @artId)
    BEGIN
        RETURN 0 -- 文章不存在
    END

	-- 新增留言
	INSERT INTO t_message(f_memId, f_artId, f_createDate, f_lockDate)
	OUTPUT inserted.f_id AS msgId
	VALUES (@memId, @artId, @createDate, '1980-01-01')	
	RETURN 1 -- ExecuteScalar 獲取msgId
END