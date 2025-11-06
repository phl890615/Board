/* Migration Script 240402154758_t_question.sql */

-- 移除表
IF object_id('t_question') IS NOT NULL DROP TABLE t_question

-- 新增表
CREATE TABLE [dbo].[t_question]
(
	[f_id]			INT	IDENTITY (1, 1)	NOT NULL,
	[f_memId]		INT					NOT NULL,	
	[f_pwdQ1]		TINYINT				NOT NULL,
	[f_pwdA1]		CHAR(64)			NOT NULL,
	[f_pwdQ2]		TINYINT				NOT NULL,
	[f_pwdA2]		CHAR(64)			NOT NULL,
	[f_pwdQ3]		TINYINT				NOT NULL,
	[f_pwdA3]		CHAR(64)			NOT NULL,
	CONSTRAINT [PK_question] PRIMARY KEY CLUSTERED ([f_id] ASC)
)
GO
