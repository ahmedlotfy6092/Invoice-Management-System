CREATE DATABASE ITRootsDB;
GO




-- جدول المستخدمين
CREATE TABLE Users(
	Id INT PRIMARY KEY IDENTITY(1,1),
	FullName NVARCHAR(100),
	UserName NVARCHAR(50),
	[Password] NVARCHAR(255),
	Email NVARCHAR(100),
	Phone NVARCHAR(20),
	IsVerified BIT
);
GO

-- جدول الفواتير
CREATE TABLE Invoices (
	Id INT PRIMARY KEY IDENTITY(1,1),
	UserId INT NOT NULL,
	TotalAmount DECIMAL(10,2),
	InvoiceDate DATETIME DEFAULT GETDATE(),
	FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO

-- جدول تفاصيل الفواتير
CREATE TABLE InvoiceItems(
	Id INT PRIMARY KEY IDENTITY(1,1),
	InvoiceId INT FOREIGN KEY REFERENCES Invoices(Id) ON DELETE CASCADE, 
	ProductName NVARCHAR(100),
	Quantity INT,
	UnitPrice DECIMAL(10,2)
);
GO

 
ALTER TABLE Invoices
ADD CONSTRAINT FK_Invoices_Users
FOREIGN KEY (UserId) REFERENCES Users(Id)
ON DELETE CASCADE;


--Dummy data
 

-- إدخال مستخدمين تجريبيين
INSERT INTO Users (FullName, UserName, [Password], Email, Phone, IsVerified)
VALUES 
(N'Ahmed Ali', 'ahmed', '123456', 'ahmed@example.com', '01012345678', 1),
(N'Mona Hassan', 'mona', 'abcdef', 'mona@example.com', '01098765432', 0);
GO

-- إدخال فواتير للمستخدم الأول (Ahmed Ali)
INSERT INTO Invoices (UserId, TotalAmount, InvoiceDate)
VALUES 
(1, 250.00, GETDATE()),
(1, 450.50, GETDATE());
GO

-- إدخال فواتير للمستخدم الثاني (Mona Hassan)
INSERT INTO Invoices (UserId, TotalAmount, InvoiceDate)
VALUES 
(2, 120.75, GETDATE());
GO

-- إدخال تفاصيل الفواتير
-- فاتورة 1 (Ahmed Ali)
INSERT INTO InvoiceItems (InvoiceId, ProductName, Quantity, UnitPrice)
VALUES
(1, N'Laptop', 1, 250.00);

-- فاتورة 2 (Ahmed Ali)
INSERT INTO InvoiceItems (InvoiceId, ProductName, Quantity, UnitPrice)
VALUES
(2, N'Mobile Phone', 1, 300.00),
(2, N'Headphones', 1, 150.50);

-- فاتورة 3 (Mona Hassan)
INSERT INTO InvoiceItems (InvoiceId, ProductName, Quantity, UnitPrice)
VALUES
(3, N'Printer', 1, 120.75);
GO

alter table Users
add column varchar(1000) VerificationToken