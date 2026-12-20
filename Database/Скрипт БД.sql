--бд «Литера»
IF DB_ID(N'Litera') IS NOT NULL
BEGIN
    ALTER DATABASE Litera SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Litera;
END
GO

CREATE DATABASE Litera;
GO
USE Litera;
GO

CREATE TABLE Roles (
    RoleId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50)      NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);
GO

CREATE TABLE Users (
    UserId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Login          NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password       NVARCHAR(50)  NOT NULL,
    FullName       NVARCHAR(150) NOT NULL,
    RoleId         INT           NOT NULL CONSTRAINT FK_Users_Roles REFERENCES Roles(RoleId),
    IsBlocked      BIT           NOT NULL CONSTRAINT DF_Users_IsBlocked DEFAULT 0,
    FailedAttempts INT           NOT NULL CONSTRAINT DF_Users_FailedAttempts DEFAULT 0,
    LastLogin      DATETIME      NOT NULL
);
GO

INSERT INTO Roles (RoleName) VALUES (N'Администратор'), (N'Пользователь');
GO

--даты последнего входа задаются примерно дня выполнения скрипта
INSERT INTO Users (Login, Password, FullName, RoleId, IsBlocked, FailedAttempts, LastLogin) VALUES
(N'admin',    N'Lit#Adm26', N'Белова Ирина Сергеевна',     1, 0, 0, GETDATE()),
(N'ivanova',  N'Iva2026',   N'Иванова Ольга Петровна',     2, 0, 0, DATEADD(DAY, -3,  GETDATE())),
(N'kozlov',   N'Koz2026',   N'Козлов Артём Игоревич',      2, 0, 2, DATEADD(DAY, -1,  GETDATE())),
(N'petrov',   N'Pet2026',   N'Петров Глеб Андреевич',      2, 0, 0, DATEADD(DAY, -45, GETDATE())),
(N'sidorova', N'Sid2026',   N'Сидорова Анна Викторовна',   2, 1, 0, DATEADD(DAY, -10, GETDATE())),
(N'archive',  N'Arc#2026',  N'Николаев Павел Олегович',    1, 0, 0, DATEADD(DAY, -90, GETDATE()));
GO

SELECT u.Login, u.FullName, r.RoleName, u.IsBlocked, u.FailedAttempts, u.LastLogin
FROM Users u JOIN Roles r ON r.RoleId = u.RoleId;
GO
