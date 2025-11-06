/* Migration Script 240607174709_pro_Board_getReport.sql */

-- 移除SP
IF object_id('pro_Board_getReport') IS NOT NULL DROP PROCEDURE pro_Board_getReport

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_getReport]    Script Date: 2024/6/7 下午 05:50:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 單一檢舉頁面
    日期: 2024-06-07
*/

CREATE PROCEDURE [dbo].[pro_Board_getReport]
(   --傳入值
	@id		INT		-- 檢舉ID
)	
AS
BEGIN
    SET NOCOUNT ON
    -- 檢查檢舉ID是否真實存在
    IF NOT EXISTS (SELECT 1 FROM t_report WITH(NOLOCK) WHERE f_id = @id)
    BEGIN
        RETURN
    END

	--回傳單一檢舉資料
	SELECT f_artmsgId, f_decide, f_subject, f_isProcessed FROM t_report WITH(NOLOCK) WHERE f_id = @id
	RETURN
END