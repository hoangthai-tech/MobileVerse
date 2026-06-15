-- 1. TẠO DATABASE
CREATE DATABASE MobileVerseDB;
GO
USE MobileVerseDB;
GO

-- ==========================================
-- PHẦN 1: QUẢN LÝ NGƯỜI DÙNG & HỆ THỐNG
-- ==========================================

-- Bảng ROLE [cite: 111]
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL
);

-- Bảng USER [cite: 112]
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL, -- Sẽ lưu mã băm BCrypt theo yêu cầu bảo mật [cite: 69]
    Phone VARCHAR(15),
    Address NVARCHAR(255),
    Avatar VARCHAR(255),
    IsActive BIT DEFAULT 1, -- Trạng thái tài khoản (1: Hoạt động, 0: Bị khóa)
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

-- ==========================================
-- PHẦN 2: QUẢN LÝ SẢN PHẨM (ÁP DỤNG SOFT DELETE)
-- ==========================================

-- Bảng BRAND [cite: 113]
CREATE TABLE Brands (
    BrandId INT IDENTITY(1,1) PRIMARY KEY,
    BrandName NVARCHAR(100) NOT NULL,
    LogoUrl VARCHAR(255),
    IsDeleted BIT DEFAULT 0 -- 0: Đang kinh doanh, 1: Ngừng kinh doanh (Soft Delete)
);

-- Bảng CATEGORY [cite: 114]
CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    IsDeleted BIT DEFAULT 0
);

-- Bảng PRODUCT [cite: 115]
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    BrandId INT NOT NULL,
    CategoryId INT NOT NULL,
    ProductName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Thumbnail VARCHAR(255),
    IsDeleted BIT DEFAULT 0, -- Cải tiến: Thay vì xóa hẳn, ta dùng cờ IsDeleted
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Products_Brands FOREIGN KEY (BrandId) REFERENCES Brands(BrandId),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

-- Bảng PRODUCT_VARIANT [cite: 116]
CREATE TABLE ProductVariants (
    VariantId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    Color NVARCHAR(50),
    Ram NVARCHAR(20),
    Rom NVARCHAR(20),
    Price DECIMAL(18,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    SKU VARCHAR(50) UNIQUE NOT NULL,
    Image VARCHAR(255),
    IsDeleted BIT DEFAULT 0,
    CONSTRAINT FK_Variants_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- ==========================================
-- PHẦN 3: BÁN HÀNG & PHI CHUẨN HÓA (DENORMALIZATION)
-- ==========================================

-- Bảng VOUCHER [cite: 123]
CREATE TABLE Vouchers (
    VoucherId INT IDENTITY(1,1) PRIMARY KEY,
    Code VARCHAR(50) UNIQUE NOT NULL,
    DiscountType VARCHAR(20) NOT NULL, -- Ví dụ: 'PERCENT' hoặc 'FIXED'
    DiscountValue DECIMAL(18,2) NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    Quantity INT NOT NULL,
    MinOrderValue DECIMAL(18,2),
    Status BIT DEFAULT 1
);

-- Bảng ORDER [cite: 120]
CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    VoucherId INT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    ShippingAddress NVARCHAR(255) NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL, -- COD, VNPay...
    OrderStatus VARCHAR(50) DEFAULT 'Pending', -- Pending, Processing, Shipped, Delivered, Cancelled
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Orders_Vouchers FOREIGN KEY (VoucherId) REFERENCES Vouchers(VoucherId)
);

-- Bảng ORDER_DETAIL  - NƠI ÁP DỤNG PHI CHUẨN HÓA
CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    VariantId INT NULL, -- Để NULL để dùng ON DELETE SET NULL
    
    -- CÁC CỘT PHI CHUẨN HÓA (Lưu lại lịch sử tại thời điểm mua)
    ProductName_AtPurchase NVARCHAR(200) NOT NULL,
    VariantColor_AtPurchase NVARCHAR(50) NOT NULL,
    VariantRamRom_AtPurchase NVARCHAR(50) NOT NULL,
    UnitPrice_AtPurchase DECIMAL(18,2) NOT NULL,
    
    Quantity INT NOT NULL,
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    CONSTRAINT FK_OrderDetails_Variants FOREIGN KEY (VariantId) REFERENCES ProductVariants(VariantId) ON DELETE SET NULL
);

-- ==========================================
-- PHẦN 4: LỊCH SỬ VÀ KIỂM TOÁN (DÙNG CHO TRIGGER)
-- ==========================================

-- Bảng INVENTORY_LOG [cite: 125]
CREATE TABLE InventoryLogs (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    VariantId INT NOT NULL,
    ChangeQuantity INT NOT NULL,
    Type VARCHAR(50) NOT NULL, -- 'IMPORT', 'EXPORT'
    Note NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE(),
    -- Lưu ý: Không đặt khóa ngoại chặt chẽ ở đây để giữ log kể cả khi sản phẩm bị xóa vật lý (nếu có)
);

-- Bảng MỚI: THEO DÕI LỊCH SỬ ĐỔI GIÁ (AUDIT LOG)
CREATE TABLE PriceAuditLogs (
    AuditId INT IDENTITY(1,1) PRIMARY KEY,
    VariantId INT NOT NULL,
    OldPrice DECIMAL(18,2),
    NewPrice DECIMAL(18,2),
    ModifiedAt DATETIME DEFAULT GETDATE()
);
GO
CREATE TRIGGER TRG_AuditPriceChange
ON ProductVariants
AFTER UPDATE
AS
BEGIN
    -- Chỉ thực thi nếu cột Price bị cập nhật
    IF UPDATE(Price)
    BEGIN
        INSERT INTO PriceAuditLogs (VariantId, OldPrice, NewPrice, ModifiedAt)
        SELECT 
            i.VariantId, 
            d.Price, -- Giá cũ từ bảng deleted
            i.Price, -- Giá mới từ bảng inserted
            GETDATE()
        FROM inserted i
        INNER JOIN deleted d ON i.VariantId = d.VariantId
        WHERE i.Price <> d.Price; -- Chỉ ghi log nếu giá thực sự khác biệt
    END
END;
GO
CREATE TRIGGER TRG_AutoDeductStock
ON OrderDetails
AFTER INSERT
AS
BEGIN
    DECLARE @VariantId INT, @Quantity INT;
    
    -- Lấy thông tin từ dòng dữ liệu vừa được chèn vào OrderDetails
    SELECT @VariantId = VariantId, @Quantity = Quantity FROM inserted;

    -- 1. Trừ số lượng tồn kho trong bảng ProductVariants
    UPDATE ProductVariants
    SET StockQuantity = StockQuantity - @Quantity
    WHERE VariantId = @VariantId;

    -- 2. Tự động ghi vào bảng InventoryLogs
    INSERT INTO InventoryLogs (VariantId, ChangeQuantity, Type, Note, CreatedAt)
    VALUES (@VariantId, @Quantity, 'EXPORT', N'Xuất kho do đơn hàng mới', GETDATE());
END;
GO
