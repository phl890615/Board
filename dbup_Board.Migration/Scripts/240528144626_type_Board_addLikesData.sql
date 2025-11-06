/* Migration Script 240528144626_type_Board_addLikesData.sql */

-- 移除表
IF TYPE_ID('type_Board_addLikesData') IS NOT NULL DROP TYPE type_Board_addLikesData

-- 新增表
CREATE TYPE [dbo].[type_Board_addLikesData] AS TABLE
(
    memId INT NOT NULL, -- 會員ID
    artId INT NOT NULL  -- 文章ID
)
GO