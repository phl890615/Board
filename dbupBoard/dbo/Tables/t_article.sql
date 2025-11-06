CREATE TABLE [dbo].[t_article] (
    [f_id]         INT            IDENTITY (1, 1) NOT NULL,
    [f_memId]      INT            NOT NULL,
    [f_catId]      INT            NOT NULL,
    [f_title]      NVARCHAR (100) NOT NULL,
    [f_createDate] DATETIME       NOT NULL,
    [f_lockDate]   DATE           NOT NULL,
    CONSTRAINT [PK_article] PRIMARY KEY CLUSTERED ([f_id] ASC)
);



