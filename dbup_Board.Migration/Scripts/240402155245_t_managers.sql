/* Migration Script 240402155245_t_managers.sql */

-- 移除表
IF object_id('t_managers') IS NOT NULL DROP TABLE t_managers

-- 新增表
CREATE TABLE [dbo].[t_managers]
(
	[f_id]			INT	IDENTITY (1, 1)	NOT NULL,
	[f_account]		VARCHAR(20)			NOT NULL,
	[f_password]	CHAR(64)       		NOT NULL,
	[f_nickname]	NVARCHAR(10)		NOT NULL,
	[f_level]		SMALLINT			NOT NULL,
	[f_sId]			VARCHAR(32)			NULL,
	CONSTRAINT [PK_managers] PRIMARY KEY CLUSTERED ([f_id] ASC),
	CONSTRAINT [UQ_managers_account] UNIQUE ([f_account])
)
GO
