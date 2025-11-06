/* Migration Script 240418160417_pro_Board_addUser.sql */

-- 移除SP
IF object_id('pro_Board_addUser') IS NOT NULL DROP PROCEDURE pro_Board_addUser

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addUser]    Script Date: 2024/4/15 下午 16:00:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 會員註冊
    日期: 2024-04-15
*/

CREATE PROCEDURE [dbo].[pro_Board_addUser]
(   --傳入值
	@email VARCHAR(80),			--會員帳號(email)
	@password CHAR(64),			--密碼
    @nickname NVARCHAR(20),     --會員名稱
	@phone CHAR(10),			--會員電話
	@gender BIT,				--判斷男女 0:女 1:男
	@birth DATE,				--會員生日
	@reportNum TINYINT,			--文章或留言鎖定次數
	@lock BIT,					--是否鎖定 0:否 1:是
	@banNum TINYINT,			--封鎖次數
	@unbanDate DATETIME			--解鎖日期
)	
AS
BEGIN
	BEGIN TRY
		-- 檢查帳號是否已存在(不存在才進行Insert)
		IF NOT EXISTS (SELECT 1 FROM [DWBoard].[dbo].[t_members] WITH(NOLOCK) WHERE f_email = @email)
		BEGIN
			-- 新增帳號
			INSERT INTO [DWBoard].[dbo].[t_members]
			(f_email, f_password, f_nickname, f_phone, f_gender, f_birth , f_reportNum, f_lock, f_banNum, f_unbanDate)
			VALUES (@email, @password, @nickname, @phone, @gender, @birth, @reportNum, @lock, @banNum, @unbanDate)
			RETURN; -- ExecuteNonQuery會回傳1
		END
		ELSE
		BEGIN
			RETURN;-- 沒執行任何CRUD，ExecuteNonQuery會回傳0
		END
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END