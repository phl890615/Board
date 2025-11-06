/* Migration Script 240611104301_pro_Board_getLoginManager.sql */

-- 移除SP
IF object_id('pro_Board_getLoginManager') IS NOT NULL DROP PROCEDURE pro_Board_getLoginManager

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getLoginManager]    Script Date: 2024/6/11 上午 10:48:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 管者員登入
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getLoginManager]
(   --傳入值
	@account		VARCHAR(20),
    @password		CHAR(64)
)   
AS
BEGIN
	-- 檢查帳號及密碼是否正確, 並回傳SessionData所需資料
	SELECT f_id, f_level  FROM t_managers WITH(NOLOCK) WHERE f_account = @account AND f_password = @password
	RETURN    
END