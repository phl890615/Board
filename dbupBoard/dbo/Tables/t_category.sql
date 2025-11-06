CREATE TABLE [dbo].[t_category] (
    [f_id]       INT           IDENTITY (1, 1) NOT NULL,
    [f_nickname] NVARCHAR (30) NOT NULL,
    CONSTRAINT [PK_category] PRIMARY KEY CLUSTERED ([f_id] ASC)
);



