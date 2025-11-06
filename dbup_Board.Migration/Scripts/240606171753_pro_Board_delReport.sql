/* Migration Script 240606171753_pro_Board_delReport.sql */

-- 移除SP
IF object_id('pro_Board_delReport') IS NOT NULL DROP PROCEDURE pro_Board_delReport

-- 新增SP
USE [DWBoard]
GO
/****** Object:  StoredProcedure [dbo].[pro_Board_delReport]    Script Date: 2024/6/6 下午 05:13:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
    描述: 刪除檢舉
    日期: 2024-06-06
*/
CREATE PROCEDURE [dbo].[pro_Board_delReport]
(
    @id            INT,      -- 檢舉ID
    @isDel         BIT,      -- 判斷真假刪除
    @dateTimeNow   DATETIME	 -- 現在時間
)
AS
BEGIN
    SET NOCOUNT ON

	IF NOT EXISTS (SELECT 1 FROM t_report WITH(NOLOCK) WHERE f_id = @id)
	BEGIN
		RETURN 0 -- 檢舉ID不存在
	END

    IF (@isDel = 1) -- 刪除
    BEGIN
        DELETE FROM t_report WHERE f_id = @id

        IF (@@ROWCOUNT = 1)
        BEGIN            
            RETURN 1 -- 刪除成功
        END
        ELSE
        BEGIN
            RETURN 0 -- 錯誤
        END
    END

	DECLARE @artMsgId		INT     -- 文章/留言ID
    DECLARE @decide			BIT		-- 文章或留言鎖定次數
    DECLARE @isProcessed	TINYINT -- 封鎖次數

	SELECT @artMsgId = f_artmsgId, @decide = f_decide, @isProcessed = f_isProcessed FROM t_report WITH (NOLOCK) WHERE f_id = @id

    IF (@isProcessed = 1) -- 判斷是否已經處理
    BEGIN
        RETURN -1 -- 已經處理
    END

    DECLARE @memId      INT     -- 會員ID
    DECLARE @reportNum  TINYINT -- 文章或留言鎖定次數
    DECLARE @banNum     TINYINT -- 封鎖次數

    IF (@decide = 0) -- 文章
    BEGIN
        UPDATE t_article WITH(ROWLOCK) SET f_lockDate = DATEADD(DAY, 30, @dateTimeNow) WHERE f_id = @artMsgId

        SELECT @memId = TM.f_id, @reportNum = TM.f_reportNum, @banNum = TM.f_banNum
        FROM t_members TM WITH (NOLOCK)
        INNER JOIN t_article TA WITH (NOLOCK) ON TM.f_id = TA.f_memId
        WHERE TA.f_id = @artMsgId
    END
    ELSE IF (@decide = 1) -- 留言
    BEGIN
        UPDATE t_message WITH(ROWLOCK) SET f_lockDate = DATEADD(DAY, 30, @dateTimeNow) WHERE f_id = @artMsgId

        SELECT @memId = TM.f_id, @reportNum = TM.f_reportNum, @banNum = TM.f_banNum
        FROM t_members TM WITH (NOLOCK)
        INNER JOIN t_message TMSG WITH (NOLOCK) ON TM.f_id = TMSG.f_memId
        WHERE TMSG.f_id = @artMsgId
    END

    -- 如果文章及留言鎖定次數超過3，做CASE判斷
    IF (@reportNum + 1 > 3)
    BEGIN
        -- 使用CASE判斷，被封鎖次數，所對應的封鎖時間
        UPDATE t_members WITH(ROWLOCK) SET f_reportNum = 0, f_lock = 1, f_banNum = @banNum + 1
            ,f_unbanDate = CASE
                WHEN @banNum + 1 = 1 THEN DATEADD(DAY, 30, @dateTimeNow)	-- 封鎖30天
                WHEN @banNum + 1 = 2 THEN DATEADD(DAY, 90, @dateTimeNow)	-- 封鎖90天
                WHEN @banNum + 1 = 3 THEN DATEADD(DAY, 180, @dateTimeNow)	-- 封鎖180天
                WHEN @banNum + 1 = 4 THEN DATEADD(DAY, 360, @dateTimeNow)	-- 封鎖360天
                WHEN @banNum + 1 = 5 THEN '3000-01-01 00:00:00.000'		    -- 永久封鎖
            END
        WHERE f_id = @memId
    END
    ELSE
    BEGIN
        UPDATE t_members WITH(ROWLOCK) SET f_reportNum = @reportNum + 1 WHERE f_id = @memId
    END

    UPDATE t_report WITH(ROWLOCK) SET f_isProcessed = 1 WHERE f_id = @id
    RETURN 2
END