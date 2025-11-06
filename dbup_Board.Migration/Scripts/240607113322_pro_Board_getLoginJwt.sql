/* Migration Script 240607113322_pro_Board_getLoginJwt.sql */

-- 移除SP
IF object_id('pro_Board_getLoginJwt') IS NOT NULL DROP PROCEDURE pro_Board_getLoginJwt

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getLoginJwt]    Script Date: 2024/4/24 下午 13:17:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 會員登入andJWT回傳值
    日期: 2024-04-24
*/

CREATE PROCEDURE [dbo].[pro_Board_getLoginJwt]
(   --傳入值
	@email      VARCHAR(80),
    @password   CHAR(64)
)   
AS
BEGIN
	-- 檢查帳號及密碼是否正確, 並回傳JWT所需資料
	SELECT f_id, f_email, f_nickname, f_unbanDate FROM t_members WITH(NOLOCK) WHERE f_email = @email AND f_password = @password
	RETURN    
END