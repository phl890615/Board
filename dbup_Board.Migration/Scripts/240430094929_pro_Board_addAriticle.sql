/* Migration Script 240430094929_pro_Board_addAriticle.sql */

-- 移除SP
IF object_id('pro_Board_addAriticle') IS NOT NULL DROP PROCEDURE pro_Board_addAriticle

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_addAriticle]    Script Date: 2024/4/30 上午 09:50:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 新增文章
    日期: 2024-04-30
*/

CREATE PROCEDURE [dbo].[pro_Board_addAriticle]
(   --傳入值
	@memId		INT,			--會員ID
	@catId		INT,			--文章類別ID
    @title		NVARCHAR(100),  --文章標題
	@createDate	DATETIME,		--文章發表時間
	@lockDate	DATE			--文章鎖定時間：* 用來判斷時間到了就真刪除	
)	
AS
BEGIN
	-- 新增文章
	INSERT INTO t_article(f_memId, f_catId, f_title, f_createDate, f_lockDate)
	VALUES (@memId, @catId, @title, @createDate, @lockDate)
		
	IF (@@ROWCOUNT = 1)
	BEGIN
		DECLARE @artId INT -- 文章ID		
		SET @artId = SCOPE_IDENTITY()
		-- 回傳@id
		SELECT @artId
		RETURN -- ExecuteScalar 回傳@id
	END
	ELSE
	BEGIN
		RETURN -- ExecuteScalar 回傳null
	END
END