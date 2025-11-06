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