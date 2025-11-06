/* Migration Script 240429115536_t_category.sql */

-- 移除表
IF object_id('t_category') IS NOT NULL DROP TABLE t_category

-- 新增表
CREATE TABLE [dbo].[t_category]
(
	[f_id]			INT	IDENTITY (1, 1)		NOT NULL,
	[f_nickname]	NVARCHAR(30)			NOT NULL,
	CONSTRAINT [PK_category] PRIMARY KEY CLUSTERED ([f_id] ASC)
)
GO
