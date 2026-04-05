CREATE DATABASE BenThanhMetro_TVM;
GO
USE BenThanhMetro_TVM;
GO

-- 1. BẢNG STATION (Quản lý danh sách các ga tàu) - Đáp ứng FR02
CREATE TABLE Station (
    StationID INT IDENTITY(1,1) PRIMARY KEY,
    StationName NVARCHAR(100) NOT NULL, 
    IsActive BIT DEFAULT 1 -- 1: Đang hoạt động, 0: Tạm ngưng
);

-- 2. BẢNG TICKET_VENDOR_MACHINE (Quản lý các máy TVM) - Đáp ứng NFR04
CREATE TABLE TicketVendorMachine (
    MachineID VARCHAR(20) PRIMARY KEY,
    LocationStationID INT FOREIGN KEY REFERENCES Station(StationID),
    MachineStatus NVARCHAR(50) DEFAULT 'Standby', -- Trạng thái: Standby, Out of Service
    PaperStock INT DEFAULT 1000 -- Số lượng vé giấy còn lại trong máy để xử lý lỗi hết giấy
);

-- 3. BẢNG FARE_RULE (Bảng giá vé các tuyến) - Đáp ứng FR03, DR02 (Tiền VND)
CREATE TABLE FareRule (
    FareID INT IDENTITY(1,1) PRIMARY KEY,
    DepartureStationID INT FOREIGN KEY REFERENCES Station(StationID),
    DestinationStationID INT FOREIGN KEY REFERENCES Station(StationID),
    Price DECIMAL(18,2) NOT NULL, 
    CONSTRAINT CHK_Price CHECK (Price > 0)
);

-- 4. BẢNG TICKET (Quản lý Vé giấy phát hành) - Đáp ứng FR07, DR01
CREATE TABLE Ticket (
    TicketID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    MachineID VARCHAR(20) FOREIGN KEY REFERENCES TicketVendorMachine(MachineID),
    DepartureStationID INT FOREIGN KEY REFERENCES Station(StationID),
    DestinationStationID INT FOREIGN KEY REFERENCES Station(StationID),
    BarcodeData VARCHAR(255) NOT NULL, -- Dữ liệu mã vạch ISO/IEC 18004
    IssueTime DATETIME DEFAULT GETDATE(),
    Price DECIMAL(18,2) NOT NULL,
    TicketStatus NVARCHAR(50) DEFAULT 'Printed' -- Trạng thái vé: Printed (Đã in), Used (Đã dùng qua cửa), Cancelled
);

-- 5. BẢNG PAYMENT_TRANSACTION (Quản lý giao dịch thanh toán) - Đáp ứng NFR02
CREATE TABLE PaymentTransaction (
    TransactionID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TicketID UNIQUEIDENTIFIER FOREIGN KEY REFERENCES Ticket(TicketID),
    PaymentMethod NVARCHAR(50) NOT NULL, -- Momo, VNPay, ZaloPay, CreditCard
    Amount DECIMAL(18,2) NOT NULL,
    ExternalQR_Code VARCHAR(MAX), -- Lưu chuỗi QR động hiển thị trên màn hình (FR06)
    PartnerTransactionRef VARCHAR(100) NULL, -- Mã giao dịch trả về từ hệ thống Ví điện tử
    TransactionTime DATETIME DEFAULT GETDATE(),
    
    -- Trạng thái: Pending, Success, Failed, Timeout (Quá 15s), Refunded (Hoàn tiền do kẹt máy in)
    PaymentStatus NVARCHAR(50) DEFAULT 'Pending', 
    ErrorMessage NVARCHAR(255) NULL
);
GO

-- ===================================================================
-- NẠP DỮ LIỆU MẪU (MOCK DATA) ĐỂ TEST GIAO DIỆN C#
-- ===================================================================

-- Thêm Ga tàu [3]
INSERT INTO Station (StationName) VALUES 
(N'Bến Thành'), 
(N'Nhà hát Thành phố'), 
(N'Ba Son'), 
(N'Thảo Điền'), 
(N'An Phú'), 
(N'Suối Tiên');

-- Thêm Máy bán vé TVM tại ga Bến Thành (ID = 1)
INSERT INTO TicketVendorMachine (MachineID, LocationStationID, MachineStatus, PaperStock) 
VALUES ('TVM_BT_01', 1, 'Standby', 500),
       ('TVM_BT_02', 1, 'Standby', 0); -- Máy này mô phỏng hết giấy in vé

-- Thêm Bảng giá vé (Từ Bến Thành đi các ga khác)
INSERT INTO FareRule (DepartureStationID, DestinationStationID, Price) VALUES 
(1, 2, 7000),   -- Bến Thành -> Nhà hát TP
(1, 3, 9000),   -- Bến Thành -> Ba Son
(1, 4, 12000),  -- Bến Thành -> Thảo Điền
(1, 5, 14000),  -- Bến Thành -> An Phú
(1, 6, 20000);  -- Bến Thành -> Suối Tiên

-- Lấy ID một vé mẫu để tạo dữ liệu giao dịch
DECLARE @TestTicketID UNIQUEIDENTIFIER = NEWID();

-- Thêm 1 giao dịch bán vé mẫu (Bến Thành -> Suối Tiên)
INSERT INTO Ticket (TicketID, MachineID, DepartureStationID, DestinationStationID, BarcodeData, Price, TicketStatus)
VALUES (@TestTicketID, 'TVM_BT_01', 1, 6, 'ISO18004-BTST-0001', 20000, 'Printed');

-- Thêm 1 giao dịch thanh toán thành công qua Momo
INSERT INTO PaymentTransaction (TicketID, PaymentMethod, Amount, ExternalQR_Code, PartnerTransactionRef, PaymentStatus)
VALUES (@TestTicketID, 'Momo', 20000, 'https://momo.vn/pay?id=123', 'MOMO_998877', 'Success');
GO