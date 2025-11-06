/* Migration Script 240509145854_pro_Board_delMessage.sql */

-- 移除SP
IF object_id('pro_Board_delMessage') IS NOT NULL DROP PROCEDURE pro_Board_delMessage

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delMessage]    Script Date: 2024/5/9 下午 03:04:11 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 刪除留言
    日期: 2024-05-09
*/

CREATE PROCEDURE [dbo].[pro_Board_delMessage]
(   
    --傳入值
    @id			INT,	--留言ID
    @memId		INT,    --會員ID
	@artId		INT		--文章ID
)   
AS
BEGIN
	SET NOCOUNT ON  

	-- 確認留言是否為該會員的
	IF NOT EXISTS (SELECT 1 FROM t_message WITH(NOLOCK) WHERE f_id = @id AND f_memId = @memId AND f_artId = @artId)
	BEGIN
		RETURN 0 -- 沒權限
	END
	ELSE
	BEGIN
		-- 刪除留言
		DELETE FROM t_message WHERE f_id = @id
		RETURN 1 -- 刪除成功
	END
END