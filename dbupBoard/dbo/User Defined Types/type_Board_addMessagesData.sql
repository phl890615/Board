CREATE TYPE [dbo].[type_Board_addMessagesData] AS TABLE (
    [guidKey]    VARCHAR (200) NOT NULL,
    [memId]      INT           NOT NULL,
    [artId]      INT           NOT NULL,
    [createDate] DATETIME      NOT NULL,
    [lockDate]   DATE          NOT NULL);



