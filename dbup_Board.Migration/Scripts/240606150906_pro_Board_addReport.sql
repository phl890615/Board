/* Migration Script 240606150906_pro_Board_addReport.sql */

-- 移除SP
IF object_id('pro_Board_addReport') IS NOT NULL DROP PROCEDURE pro_Board_addReport

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addReport]    Script Date: 2024/6/6 下午 03:12:21 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 新增檢舉(新增欄位判斷是否處理)
    日期: 2024-06-06
*/
CREATE PROCEDURE [dbo].[pro_Board_addReport]
(   --傳入值
	@memId			INT,			-- 會員ID
	@artMsgId		INT,			-- 文章/留言ID
	@decide			BIT,			-- 判斷文章/留言 0:文章, 1:留言
	@subject		NVARCHAR(100)	-- 檢舉主旨
)	
AS
BEGIN
	SET NOCOUNT ON
	
	IF (@decide = 0) -- 文章
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @artMsgId)
		BEGIN
			RETURN 0 -- 文章不存在
		END
	END

	IF (@decide = 1) -- 留言
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM t_message WITH(NOLOCK) WHERE f_id = @artMsgId)
		BEGIN
			RETURN -1 -- 留言不存在
		END
	END	

	-- 新增檢舉
	INSERT INTO t_report(f_memId, f_artmsgId, f_decide, f_subject, f_isProcessed)
	OUTPUT inserted.f_id AS repId -- ExecuteScalar 獲取repId
	VALUES (@memId, @artMsgId, @decide, @subject, 0)	
	RETURN 1 --新增成功
END
