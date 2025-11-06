/* Migration Script 240402155117_t_message.sql */

-- 移除表
IF object_id('t_message') IS NOT NULL DROP TABLE t_message

-- 新增表
CREATE TABLE [dbo].[t_message]
(
	[f_id]			INT	IDENTITY (1, 1)	NOT NULL,
	[f_memId]		INT					NOT NULL,
	[f_artId]		INT					NOT NULL,
	[f_createDate]	DATETIME			NOT NULL,
	[f_lock]		BIT					NOT NULL,
	[f_lockDate]	DATETIME			NULL,
	CONSTRAINT [PK_message] PRIMARY KEY CLUSTERED ([f_id] ASC)
)
GO
