/*
    描述: 管理員列表
    日期: 2024-06-11
*/

CREATE PROCEDURE [dbo].[pro_Board_getManagers]
(   --傳入值
	@pageIndex		INT,    -- 分頁索引參數
    @pageSize		INT     -- 分頁大小參數
)	
AS
BEGIN	
    SET NOCOUNT ON
	-- 若為第0頁(1-1)*30 會從第0行開始查尋，以此類推第二頁30行開始
    DECLARE @offset INT = (@pageIndex - 1) * @pageSize

    SELECT f_id, f_nickname, f_level FROM t_managers WITH(NOLOCK) ORDER BY f_id DESC
    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    RETURN
END