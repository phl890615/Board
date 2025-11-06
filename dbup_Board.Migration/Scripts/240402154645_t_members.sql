/* Migration Script 240402154645_t_members.sql */

-- 移除表
IF object_id('t_members') IS NOT NULL DROP TABLE t_members

-- 新增表
CREATE TABLE [dbo].[t_members]
(
	[f_id]			INT	IDENTITY (1, 1)	NOT NULL,
	[f_email]		VARCHAR(80)			NOT NULL,
	[f_password]	CHAR(64)            NOT NULL,
	[f_nickname]	NVARCHAR(20)		NOT NULL,
	[f_phone]		CHAR(10)			NOT NULL,
	[f_gender]		BIT					NOT NULL,
	[f_birth]		DATE				NOT NULL,
	[f_reportNum]	TINYINT				NOT NULL,
	[f_lock]		BIT					NOT NULL,
	[f_banNum]		TINYINT				NOT NULL,
	[f_unbanDate]	DATETIME			NULL,
	[f_sId]			VARCHAR(32)			NULL,
	CONSTRAINT [PK_members] PRIMARY KEY CLUSTERED ([f_id] ASC),
	CONSTRAINT [UQ_members_email] UNIQUE ([f_email])
)
GO