/* Migration Script 240416171629_pro_Board_getLogin.sql */

-- 移除SP
IF object_id('pro_Board_getLogin') IS NOT NULL DROP PROCEDURE pro_Board_getLogin

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getLogin]    Script Date: 2024/4/15 下午 15:17:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 會員登入
    日期: 2024-04-15
*/

CREATE PROCEDURE [dbo].[pro_Board_getLogin]
(   --傳入值
	@email      VARCHAR(80),
    @password   CHAR(64)
)   
AS
BEGIN
    BEGIN TRY
		-- 檢查帳號及密碼是否正確
        IF EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WHERE f_email = @email AND f_password = @password)
        BEGIN
            -- 回傳f_id 供JWT使用
            SELECT f_id FROM [DWBoard].[dbo].[t_members] WHERE f_email = @email;
            RETURN 1; -- 登入成功
        END
        ELSE
        BEGIN
            RETURN 0; -- 帳號或密碼錯誤
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END