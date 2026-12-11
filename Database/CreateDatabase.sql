-- ============================================================
-- QuickBuy Online Store - Database Setup Script
-- Database: Test
-- ============================================================

USE Test;
GO

-- ============================================================
-- TABLE: Users
-- ============================================================
CREATE TABLE Users (
    user_id    INT IDENTITY(1,1) PRIMARY KEY,
    name       NVARCHAR(100)  NOT NULL,
    email      NVARCHAR(150)  NOT NULL UNIQUE,
    password   NVARCHAR(256)  NOT NULL,   -- Versioned password verifier
    created_at DATETIME       DEFAULT GETDATE(),
    status     NVARCHAR(20)   DEFAULT 'Active'  -- Active / Locked
);
GO

-- ============================================================
-- TABLE: Admins
-- ============================================================
CREATE TABLE Admins (
    admin_id   INT IDENTITY(1,1) PRIMARY KEY,
    name       NVARCHAR(100) NOT NULL,
    email      NVARCHAR(150) NOT NULL UNIQUE,
    password   NVARCHAR(256) NOT NULL    -- Versioned password verifier
);
GO

-- ============================================================
-- TABLE: Products
-- ============================================================
CREATE TABLE Products (
    product_id     INT IDENTITY(1,1) PRIMARY KEY,
    product_name   NVARCHAR(200) NOT NULL,
    price          DECIMAL(10,2) NOT NULL,
    stock_quantity INT           NOT NULL DEFAULT 0,
    created_at     DATETIME      DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: Cart
-- ============================================================
CREATE TABLE Cart (
    cart_id    INT IDENTITY(1,1) PRIMARY KEY,
    user_id    INT      NOT NULL REFERENCES Users(user_id),
    created_at DATETIME DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: Cart_Items
-- ============================================================
CREATE TABLE Cart_Items (
    cart_item_id INT IDENTITY(1,1) PRIMARY KEY,
    cart_id      INT NOT NULL REFERENCES Cart(cart_id),
    product_id   INT NOT NULL REFERENCES Products(product_id),
    quantity     INT NOT NULL DEFAULT 1
);
GO

-- ============================================================
-- TABLE: Orders
-- ============================================================
CREATE TABLE Orders (
    order_id     INT IDENTITY(1,1) PRIMARY KEY,
    user_id      INT           NOT NULL REFERENCES Users(user_id),
    order_date   DATETIME      DEFAULT GETDATE(),
    total_amount DECIMAL(10,2) NOT NULL,
    status       NVARCHAR(50)  DEFAULT 'Pending'
);
GO

-- ============================================================
-- TABLE: Order_Items
-- ============================================================
CREATE TABLE Order_Items (
    order_item_id INT IDENTITY(1,1) PRIMARY KEY,
    order_id      INT           NOT NULL REFERENCES Orders(order_id),
    product_id    INT           NOT NULL REFERENCES Products(product_id),
    quantity      INT           NOT NULL,
    price         DECIMAL(10,2) NOT NULL
);
GO

-- ============================================================
-- TABLE: Login_Attempts
-- ============================================================
CREATE TABLE Login_Attempts (
    attempt_id   INT IDENTITY(1,1) PRIMARY KEY,
    email        NVARCHAR(150) NOT NULL,
    attempt_time DATETIME      DEFAULT GETDATE(),
    status       NVARCHAR(20)  NOT NULL,   -- Success / Failed
    ip_address   NVARCHAR(50)  NOT NULL
);
GO


-- ============================================================
-- SEED: Sample Products
-- ============================================================
INSERT INTO Products (product_name, price, stock_quantity) VALUES
('Wireless Earbuds',       2500.00, 50),
('USB-C Charging Cable',    350.00, 200),
('Laptop Backpack',        3500.00, 30),
('Mechanical Keyboard',    8500.00, 20),
('HD Webcam 1080p',        4200.00, 15),
('Mouse Pad XL',            650.00, 100),
('Portable Power Bank',    3200.00, 40),
('Phone Stand Holder',      450.00, 80);
GO
