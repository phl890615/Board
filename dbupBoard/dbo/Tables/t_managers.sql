CREATE TABLE [dbo].[t_managers] (
    [f_id]       INT           IDENTITY (1, 1) NOT NULL,
    [f_account]  VARCHAR (20)  NOT NULL,
    [f_password] CHAR (64)     NOT NULL,
    [f_nickname] NVARCHAR (10) NOT NULL,
    [f_level]    SMALLINT      NOT NULL,
    CONSTRAINT [PK_managers] PRIMARY KEY CLUSTERED ([f_id] ASC),
    UNIQUE NONCLUSTERED ([f_account] ASC)
);



