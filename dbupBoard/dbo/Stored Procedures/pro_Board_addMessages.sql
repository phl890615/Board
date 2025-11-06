/*
    描述: 批量新增留言(移除Temp表#TempMsgs，直接利用 OUTPUT inserted 回傳所需資料)
    日期: 2024-06-28
*/

CREATE PROCEDURE [dbo].[pro_Board_addMessages]
(
    @msgData dbo.type_Board_addMessagesData READONLY
)
AS
BEGIN
    SET NOCOUNT ON

    -- 新增資料並將需成功新增的資料回傳
    INSERT INTO t_message (f_memId, f_artId, f_createDate, f_lockDate, f_guidKey)
    OUTPUT inserted.f_id AS msgId, inserted.f_guidKey AS guidKey
    SELECT TMD.memId, TMD.artId, TMD.createDate, TMD.lockDate, TMD.guidKey FROM @msgData TMD
    WHERE EXISTS (SELECT 1 FROM t_article WITH(NOLOCK) WHERE f_id = TMD.artId) -- 檢查文章ID是否存在
    AND EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = TMD.memId) -- 檢查會員ID是否存在
    
    RETURN
END