-- Возвращает тестовые учётные записи в исходное состояние перед повторным тестированием
USE Litera;
GO
UPDATE Users SET IsBlocked=0, FailedAttempts=0, LastLogin=GETDATE() WHERE Login=N'admin';
UPDATE Users SET IsBlocked=0, FailedAttempts=0, LastLogin=DATEADD(DAY,-3,GETDATE())  WHERE Login=N'ivanova';
UPDATE Users SET IsBlocked=0, FailedAttempts=2, LastLogin=DATEADD(DAY,-1,GETDATE())  WHERE Login=N'kozlov';
UPDATE Users SET IsBlocked=0, FailedAttempts=0, LastLogin=DATEADD(DAY,-45,GETDATE()) WHERE Login=N'petrov';
UPDATE Users SET IsBlocked=1, FailedAttempts=0, LastLogin=DATEADD(DAY,-10,GETDATE()) WHERE Login=N'sidorova';
UPDATE Users SET IsBlocked=0, FailedAttempts=0, LastLogin=DATEADD(DAY,-90,GETDATE()) WHERE Login=N'archive';
DELETE FROM Users WHERE Login NOT IN (N'admin',N'ivanova',N'kozlov',N'petrov',N'sidorova',N'archive');
GO
