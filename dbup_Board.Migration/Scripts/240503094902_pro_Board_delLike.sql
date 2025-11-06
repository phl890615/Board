/* Migration Script 240503094902_pro_Board_delLike.sql */

-- 移除SP
IF object_id('pro_Board_delLike') IS NOT NULL DROP PROCEDURE pro_Board_delLike

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delLike]    Script Date: 2024/5/3 上午 09:50:11 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 刪除文章讚數
    日期: 2024-05-03
*/

CREATE PROCEDURE [dbo].[pro_Board_delLike]
(   --傳入值
	@memId		INT,		--會員ID
	@artId		INT			--文章ID
)	
AS
BEGIN
	-- 刪除讚數
	DELETE FROM t_likes WHERE f_memId = @memId AND f_artId = @artId
	RETURN -- ExecuteNonQuery會回傳1

END