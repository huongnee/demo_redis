-- Script tạo bảng BOOK cho Oracle Database
-- Phù hợp với model Book trong C#

-- Xóa bảng nếu đã tồn tại (tùy chọn)
-- DROP TABLE BOOK;

-- Tạo bảng BOOK
CREATE TABLE BOOK (
    ID NUMBER(10) PRIMARY KEY,
    NAME NVARCHAR2(255) NOT NULL,
    DESCRIPTION NVARCHAR2(1000),
    PRICE NUMBER(10,2) NOT NULL,
    STOCK NUMBER(10) NOT NULL,
    AUTHOR NVARCHAR2(255) NOT NULL,
    IS_ACTIVE NUMBER(1) DEFAULT 1 CHECK (IS_ACTIVE IN (0,1)),
    CREATED_DATE DATE DEFAULT SYSDATE,
    UPDATED_DATE DATE DEFAULT SYSDATE
);

-- Tạo sequence cho ID
CREATE SEQUENCE BOOK_SEQ
    START WITH 1
    INCREMENT BY 1
    NOCACHE;

-- Tạo trigger để tự động tăng ID
CREATE OR REPLACE TRIGGER BOOK_ID_TRIGGER
    BEFORE INSERT ON BOOK
    FOR EACH ROW
BEGIN
    IF :NEW.ID IS NULL THEN
        :NEW.ID := BOOK_SEQ.NEXTVAL;
    END IF;
END;
/

-- Thêm dữ liệu mẫu
INSERT INTO BOOK (NAME, DESCRIPTION, PRICE, STOCK, AUTHOR, IS_ACTIVE) VALUES 
('Lập trình C# căn bản', 'Sách học lập trình C# từ cơ bản đến nâng cao', 299000, 50, 'Nguyễn Văn A', 1);

INSERT INTO BOOK (NAME, DESCRIPTION, PRICE, STOCK, AUTHOR, IS_ACTIVE) VALUES 
('ASP.NET Core Web API', 'Hướng dẫn xây dựng Web API với ASP.NET Core', 350000, 30, 'Trần Thị B', 1);

INSERT INTO BOOK (NAME, DESCRIPTION, PRICE, STOCK, AUTHOR, IS_ACTIVE) VALUES 
('Redis và Caching', 'Tối ưu hiệu suất ứng dụng với Redis', 280000, 25, 'Lê Văn C', 1);

INSERT INTO BOOK (NAME, DESCRIPTION, PRICE, STOCK, AUTHOR, IS_ACTIVE) VALUES 
('Oracle Database', 'Quản trị cơ sở dữ liệu Oracle chuyên nghiệp', 450000, 20, 'Phạm Thị D', 1);

INSERT INTO BOOK (NAME, DESCRIPTION, PRICE, STOCK, AUTHOR, IS_ACTIVE) VALUES 
('Microservices Architecture', 'Thiết kế hệ thống Microservices hiện đại', 380000, 15, 'Hoàng Văn E', 1);

-- Commit dữ liệu
COMMIT;

-- Kiểm tra dữ liệu đã insert
SELECT * FROM BOOK; 