/* Migration Script 240612094334_pro_Board_delManager.sql */

-- 移除SP
IF object_id('pro_Board_delManager') IS NOT NULL DROP PROCEDURE pro_Board_delManager

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delManager]    Script Date: 2024/6/12 上午 09:50:41 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 刪除管理員
    日期: 2024-06-12
*/

CREATE PROCEDURE [dbo].[pro_Board_delManager]
(   --傳入值
	@id			INT			-- 管理員ID
)	
AS
BEGIN
	DELETE FROM t_managers WHERE f_id = @id
	RETURN 
END