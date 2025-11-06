/* Migration Script 240509144608_pro_Board_checkEditMessage.sql */

-- 移除SP
IF object_id('pro_Board_checkEditMessage') IS NOT NULL DROP PROCEDURE pro_Board_checkEditMessage

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_checkEditMessage]    Script Date: 2024/5/9 下午 02:56:19 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 檢查是否有權限修改留言
    日期: 2024-05-09
*/

CREATE PROCEDURE [dbo].[pro_Board_checkEditMessage]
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
	IF EXISTS (SELECT 1 FROM t_message WITH(NOLOCK) WHERE f_id = @id AND f_memId = @memId AND f_artId = @artId)
	BEGIN
		RETURN 1 -- 可進行修改
	END
	ELSE
	BEGIN
		RETURN 0 -- 無權限
	END
END