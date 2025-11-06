/* Migration Script 240606150517_t_report.sql */

-- 移除表
IF object_id('t_report') IS NOT NULL DROP TABLE t_report

-- 新增表
CREATE TABLE [dbo].[t_report]
(
	[f_id]			INT	IDENTITY (1, 1)	NOT NULL,
	[f_memId]		INT					NOT NULL,
	[f_artmsgId]	INT					NOT NULL,
	[f_decide]		BIT					NOT NULL,
	[f_subject]		NVARCHAR(100)		NOT NULL,
	[f_isProcessed]	BIT					NOT NULL,
	CONSTRAINT [PK_report] PRIMARY KEY CLUSTERED ([f_id] ASC)
)
GO
