IF NOT EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE name = 'ChattyDB')
BEGIN
    CREATE DATABASE ChattyDB;
END
GO

USE ChattyDB;
GO

IF OBJECT_ID('Messages', 'U') IS NOT NULL 
    DROP TABLE Messages;

IF OBJECT_ID('Users', 'U') IS NOT NULL 
    DROP TABLE Users;
GO

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Nickname NVARCHAR(50) NOT NULL,
    -- stored as hashed value, security measures
    HashedPassword NVARCHAR(255) NOT NULL,
    FailedLoginAttempts INT NOT NULL DEFAULT 0,
    LockoutUntil DATETIME NULL
);
GO

-- ParentMessageID pointing to MessageID in the same table
CREATE TABLE Messages (
    MessageID INT PRIMARY KEY IDENTITY(1,1),
    SenderID INT NOT NULL,
    ReceiverID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    Timestamp DATETIME DEFAULT GETDATE(),
    ParentMessageID INT NULL,
    FOREIGN KEY (SenderID) REFERENCES Users(UserID),
    FOREIGN KEY (ReceiverID) REFERENCES Users(UserID),
    CONSTRAINT FK_Messages_ParentMessage
    FOREIGN KEY (ParentMessageID) REFERENCES Messages(MessageID)
);
GO

-- Drop existing procedures if they exist, creating new ones

-- stored procedure to signup a new user 'SignupUser'
IF OBJECT_ID('SignupUser') IS NOT NULL DROP PROCEDURE SignupUser;
GO
CREATE PROCEDURE SignupUser
    @Username NVARCHAR(50), @Nickname NVARCHAR(50), @Password NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = @Username)
    BEGIN
        INSERT INTO Users (Username, Nickname, HashedPassword)
        VALUES (@Username, @Nickname, @Password); 
        SELECT 'Success' AS Result;
    END
    ELSE
    BEGIN
        SELECT 'UserExists' AS Result;
    END
END
GO

-- stored procedure to authenticate a user 'GetLoginDetailsForAuth'
IF OBJECT_ID('GetLoginDetailsForAuth') IS NOT NULL DROP PROCEDURE GetLoginDetailsForAuth;
GO
CREATE PROCEDURE GetLoginDetailsForAuth @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserID, Username, Nickname, HashedPassword, FailedLoginAttempts, LockoutUntil FROM Users WHERE Username = @Username;
END
GO

-- stored procedure to update login failure 'UpdateLoginFailure'
IF OBJECT_ID('UpdateLoginFailure') IS NOT NULL DROP PROCEDURE UpdateLoginFailure;
GO
CREATE PROCEDURE UpdateLoginFailure
    @Username NVARCHAR(50), @FailedLoginAttempts INT, @LockoutUntil DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Users SET FailedLoginAttempts = @FailedLoginAttempts, LockoutUntil = @LockoutUntil WHERE Username = @Username;
END
GO

-- stored procedure to get cached messages between two users 'GetCachedMessages'
IF OBJECT_ID('GetCachedMessages') IS NOT NULL DROP PROCEDURE GetCachedMessages;
GO
CREATE PROCEDURE GetCachedMessages @UserA INT, @UserB INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MessageID, SenderID, ReceiverID, Content, [Timestamp], ParentMessageID
    FROM Messages WHERE (SenderID = @UserA AND ReceiverID = @UserB) OR (SenderID = @UserB AND ReceiverID = @UserA)
    ORDER BY [Timestamp] ASC;
END
GO

-- stored procedure to send a message AND RETURN IT 'SendMessage'
IF OBJECT_ID('SendMessage') IS NOT NULL DROP PROCEDURE SendMessage;
GO
CREATE PROCEDURE SendMessage @SenderId INT, @ReceiverId INT, @Content NVARCHAR(MAX), @ParentMessageID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Messages (SenderID, ReceiverID, Content, ParentMessageID) VALUES (@SenderId, @ReceiverId, @Content, @ParentMessageID);
    SELECT MessageID, SenderID, ReceiverID, Content, [Timestamp], ParentMessageID
    FROM Messages 
    WHERE MessageID = SCOPE_IDENTITY();
END
GO

-- stored procedure to get all users 'GetUsers'
IF OBJECT_ID('GetUsers') IS NOT NULL DROP PROCEDURE GetUsers;
GO
CREATE PROCEDURE GetUsers
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserID, Username, Nickname FROM [Users]
END
GO

-- stored procedure to get average message length per hour 'GetAverageMessageLengthPerHour'
IF OBJECT_ID('GetAverageMessageLengthPerHour') IS NOT NULL DROP PROCEDURE GetAverageMessageLengthPerHour;
GO
CREATE PROCEDURE GetAverageMessageLengthPerHour
AS
BEGIN
    SET NOCOUNT ON;
    WITH Hours AS (
        SELECT v.HourOfDay FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13),(14),(15),(16),(17),(18),(19),(20),(21),(22),(23)) v(HourOfDay)
    )
    SELECT h.HourOfDay, ISNULL(ROUND(AVG(CAST(LEN(m.Content) AS FLOAT)), 2), 0) AS AvgMessageLength
    FROM Hours h LEFT JOIN dbo.Messages m ON DATEPART(HOUR, m.[Timestamp]) = h.HourOfDay
    GROUP BY h.HourOfDay ORDER BY h.HourOfDay;
END;
GO