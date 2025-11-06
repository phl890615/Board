/* Migration Script 240605180722_pro_Board_addMessages.sql */

-- 移除SP
IF object_id('pro_Board_addMessages') IS NOT NULL DROP PROCEDURE pro_Board_addMessages

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addMessages]    Script Date: 2024/6/5 下午 04:13:11 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 批量新增留言(新增guidKey做匹配)
    日期: 2024-06-05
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
        msgId INT,
        memId INT,
        artId INT,
        createDate DATETIME,
        lockDate DATE
    )

    -- 新增資料並將需成功新增的資料存進Temp表中
    INSERT INTO t_message (f_memId, f_artId, f_createDate, f_lockDate)
    OUTPUT inserted.f_id, inserted.f_memId, inserted.f_artId, inserted.f_createDate, inserted.f_lockDate
    INTO #TempMsgs (msgId, memId, artId, createDate, lockDate)
    SELECT TMD.memId, TMD.artId, TMD.createDate, TMD.lockDate FROM @msgData TMD
    WHERE EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = TMD.artId) -- 檢查文章ID是否存在
    AND EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = TMD.memId) -- 檢查會員ID是否存在

    -- 把匹配的guidKey與msgId 回傳
    SELECT TMD.guidKey AS guidKey, TM.msgId AS msgId FROM @msgData TMD
    INNER JOIN #TempMsgs TM
    ON TMD.memId = TM.memId AND TMD.artId = TM.artId AND TMD.createDate = TM.createDate AND TMD.lockDate = TM.lockDate

    DROP TABLE #TempMsgs
    
    RETURN
END