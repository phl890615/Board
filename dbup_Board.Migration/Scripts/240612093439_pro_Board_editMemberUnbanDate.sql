/* Migration Script 240612093439_pro_Board_editMemberUnbanDate.sql */

-- 移除SP
IF object_id('pro_Board_editMemberUnbanDate') IS NOT NULL DROP PROCEDURE pro_Board_editMemberUnbanDate

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_editMemberUnbanDate]    Script Date: 2024/6/11 下午 04:10:41 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 修改會員封鎖狀態
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_editMemberUnbanDate]
(   --傳入值
	@id				INT,			-- 會員ID
	@dateTimeNow	DATETIME		-- 現在時間
)	
AS
BEGIN
	SET NOCOUNT ON

	-- 檢查會員ID是否存在
    IF NOT EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = @id)
    BEGIN
        RETURN 0
    END

	-- 修改管理員
	UPDATE t_members WITH(ROWLOCK) SET f_unbanDate = @dateTimeNow WHERE f_id = @id		
	RETURN 1 
END