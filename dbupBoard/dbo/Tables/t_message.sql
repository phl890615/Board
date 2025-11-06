CREATE TABLE [dbo].[t_message] (
    [f_id]         INT           IDENTITY (1, 1) NOT NULL,
    [f_memId]      INT           NOT NULL,
    [f_artId]      INT           NOT NULL,
    [f_createDate] DATETIME      NOT NULL,
    [f_lockDate]   DATE          NOT NULL,
    [f_guidKey]    VARCHAR (200) NOT NULL,
    CONSTRAINT [PK_message] PRIMARY KEY CLUSTERED ([f_id] ASC)
);





