/* Migration Script 240402154838_t_article.sql */

-- 移除表
IF object_id('t_article') IS NOT NULL DROP TABLE t_article

-- 新增表
CREATE TABLE [dbo].[t_article]
(
	[f_id]			INT	IDENTITY (1, 1)	NOT NULL,
	[f_memId]		INT					NOT NULL,
	[f_catId]		INT					NOT NULL,
	[f_title]		NVARCHAR(100)		NOT NULL,
	[f_createDate]	DATETIME			NOT NULL,
	[f_lock]		BIT					NOT NULL,
	[f_lockDate]	DATETIME			NULL,
	CONSTRAINT [PK_article] PRIMARY KEY CLUSTERED ([f_id] ASC)
)
GO
