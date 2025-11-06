/* Migration Script 240605180705_type_Board_addMessagesData.sql */
-- 移除表
IF TYPE_ID('type_Board_addMessagesData') IS NOT NULL DROP TYPE type_Board_addMessagesData

-- 新增表
CREATE TYPE [dbo].[type_Board_addMessagesData] AS TABLE
(
    guidKey     VARCHAR(200)     NOT NULL,   -- 字典KEY
    memId       INT             NOT NULL,   -- 會員ID
    artId       INT             NOT NULL,   -- 文章ID
    createDate  DATETIME        NOT NULL,   -- 留言時間
    lockDate    DATE            NOT NULL    -- 封鎖時間
)
GO