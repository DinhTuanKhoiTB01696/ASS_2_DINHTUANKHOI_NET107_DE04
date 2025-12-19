

CREATE DATABASE ThiDe4_DinhTuanKhoi
go
use ThiDe4_DinhTuanKhoi
go

use master
go

IF DB_ID('ThiDe4_DinhTuanKhoi') IS NOT NULL
BEGIN
    ALTER DATABASE ThiDe4_DinhTuanKhoi SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ThiDe4_DinhTuanKhoi;
END
GO

CREATE TABLE [Order](
Id INT IDENTITY PRIMARY KEY,
OrderDate DATETIME NOT NULL,
CustomerName NVARCHAR(100) NOT NULL,
TotalAmount DECIMAL(18,2) NOT NULL
)


CREATE TABLE OrderDetail(
OrderId INT,
ProductId INT,
Quantity INT,
UnitPrice DECIMAL(18,2),
PRIMARY KEY (OrderId, ProductId)
)

CREATE TABLE [User] (
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    Role NVARCHAR(20) NOT NULL -- User | Admin
)


INSERT INTO [User] (Username, Password, Role)
VALUES ('admin', '123', 'Admin')



SELECT * FROM [Order] WHERE Id = 2

SELECT * FROM [User];

-- Xem tất cả đơn hàng
SELECT * FROM [Order];

-- Xem đơn hàng theo mã đơn
SELECT * FROM [Order] WHERE Id = 1;  -- Thay 1 bằng Id cần tìm

-- Xem đơn hàng của một khách hàng cụ thể
SELECT * FROM [Order] WHERE CustomerName LIKE '%Khoi%';  -- Tìm tên chứa "Khoi"

-- Xem đơn hàng trong một khoảng ngày (ví dụ từ 1/12/2025 đến 31/12/2025)
SELECT * FROM [Order] 
WHERE OrderDate BETWEEN '2025-12-01' AND '2025-12-31 23:59:59';

-- Xem đơn hàng hôm nay (ngày hiện tại: 19/12/2025)
SELECT * FROM [Order] 
WHERE CAST(OrderDate AS DATE) = '2025-12-19';