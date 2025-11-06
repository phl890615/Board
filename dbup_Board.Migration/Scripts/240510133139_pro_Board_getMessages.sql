/* Migration Script 240510133139_pro_Board_getMessages.sql */

-- 移除SP
IF object_id('pro_Board_getMessages') IS NOT NULL DROP PROCEDURE pro_Board_getMessages

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getMessages]    Script Date: 2024/5/10 下午 02:13:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 留言列表
    日期: 2024-05-10
*/

CREATE PROCEDURE [dbo].[pro_Board_getMessages]
(   --傳入值
	@artId		INT		--文章ID
)	
AS
BEGIN
    SET NOCOUNT ON
	-- 檢查文章ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = @artId)
    BEGIN
        RETURN 0 -- 文章不存在
    END

	-- 回傳該文章的所有留言及留言者姓名
    SELECT TM.f_nickname AS memNickname, TMSG.f_createDate AS createDate, TMSG.f_lockDate AS lockDate
    FROM t_message TMSG WITH (NOLOCK)
        INNER JOIN t_members TM WITH (NOLOCK) ON TMSG.f_memId = TM.f_id 
    WHERE TMSG.f_artId = @artId
    RETURN 1 -- 回傳成功
END