/* Migration Script 240402155034_t_likes.sql */

-- 移除表
IF object_id('t_likes') IS NOT NULL DROP TABLE t_likes

-- 新增表
CREATE TABLE [dbo].[t_likes]
(
	[f_memId]		INT				NOT NULL,
	[f_artId]		INT				NOT NULL
)
GO
