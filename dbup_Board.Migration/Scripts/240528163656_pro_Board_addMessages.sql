/* Migration Script 240528163656_pro_Board_addMessages.sql */

-- 移除SP
IF object_id('pro_Board_addMessages') IS NOT NULL DROP PROCEDURE pro_Board_addMessages

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addMessages]    Script Date: 2024/5/9 下午 04:53:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 批量新增留言
    日期: 2024-05-28
*/

CREATE PROCEDURE [dbo].[pro_Board_addMessages]
(
    @msgData dbo.type_Board_addMessagesData READONLY
)
AS
BEGIN
    SET NOCOUNT ON

    CREATE TABLE #TempMsgs
    (
        msgId INT
    )

    -- 新增資料並將需回傳資料存進Temp表中
    INSERT INTO t_message(f_memId, f_artId, f_createDate, f_lockDate)
    OUTPUT inserted.f_Id INTO #TempMsgs (msgId)
    SELECT TMD.memId, TMD.artId, TMD.createDate, TMD.lockDate FROM @msgData TMD
    WHERE EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = TMD.artId) -- 檢查文章ID是否真實存在
	
	SELECT msgId FROM #TempMsgs -- 回傳資料

    DROP TABLE #TempMsgs
    
    RETURN 
END