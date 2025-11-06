/* Migration Script 240611153604_pro_Board_getMember.sql */

-- 移除SP
IF object_id('pro_Board_getMember') IS NOT NULL DROP PROCEDURE pro_Board_getMember

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getMember]    Script Date: 2024/6/11 下午 04:25:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 檢視會員員
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getMember]
(   --傳入值
	@id		INT		-- 會員ID
)	
AS
BEGIN
    SET NOCOUNT ON
    -- 檢查會員員ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_members WITH(NOLOCK) WHERE f_id = @id)
    BEGIN
        RETURN
    END

	--回傳單一會員資料
	SELECT f_email, f_nickname, f_phone, f_gender, f_birth, f_reportNum, f_banNum, f_unbanDate FROM t_members WITH(NOLOCK) WHERE f_id = @id
	RETURN
END