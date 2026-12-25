/* =====================================================================
   Database scaffolding script (SQL Server)
   Creates the schema and fills it with seed data.
   Run it against an EMPTY database. It runs as one transaction,
   so if anything fails, nothing is created.
   ===================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

/* ---------------------------------------------------------------------
   OPTIONAL RESET: uncomment to drop the existing tables first.
   WARNING: this permanently deletes all data in them.
   --------------------------------------------------------------------- */
-- DROP TABLE IF EXISTS
--     dbo.Orders,
--     dbo.LecturerActivity,
--     dbo.StudentActivity,
--     dbo.Drinks,
--     dbo.Activities,
--     dbo.Lecturers,
--     dbo.Students,
--     dbo.Rooms;


/* =====================================================================
   1. TABLES (parents before children)
   ===================================================================== */

CREATE TABLE dbo.Rooms
(
    RoomID           INT IDENTITY(1,1)      NOT NULL,
    RoomNumber       INT                    NOT NULL,
    Floor            INT                    NOT NULL,
    Building         NVARCHAR(255)          NOT NULL,
    Capacity         INT                    NOT NULL,
    CONSTRAINT PK_Rooms PRIMARY KEY (RoomID)
);

CREATE TABLE dbo.Students
(
    StudentNumber    INT IDENTITY(1,1)      NOT NULL,
    FirstName        NVARCHAR(255)          NOT NULL,
    LastName         NVARCHAR(255)          NOT NULL,
    TelephoneNumber  NVARCHAR(255)          NOT NULL,
    Class            NVARCHAR(255)          NOT NULL,
    RoomID           INT                    NOT NULL,
    CONSTRAINT PK_Students PRIMARY KEY (StudentNumber),
    CONSTRAINT FK_Students_Rooms FOREIGN KEY (RoomID)
        REFERENCES dbo.Rooms (RoomID)
);

CREATE TABLE dbo.Lecturers
(
    LecturerNumber   INT IDENTITY(1,1)      NOT NULL,
    FirstName        NVARCHAR(255)          NOT NULL,
    LastName         NVARCHAR(255)          NOT NULL,
    TelephoneNumber  NVARCHAR(255)          NOT NULL,
    BirthDate        DATE                   NOT NULL,
    RoomID           INT                    NOT NULL,
    CONSTRAINT PK_Lecturers PRIMARY KEY (LecturerNumber),
    CONSTRAINT FK_Lecturers_Rooms FOREIGN KEY (RoomID)
        REFERENCES dbo.Rooms (RoomID)
);

CREATE TABLE dbo.Activities
(
    ActivityID       INT IDENTITY(1,1)      NOT NULL,
    Title            NVARCHAR(255)          NOT NULL,
    StartTime        DATETIME               NOT NULL,
    CONSTRAINT PK_Activities PRIMARY KEY (ActivityID)
);

CREATE TABLE dbo.Drinks
(
    DrinkID          INT IDENTITY(1,1)      NOT NULL,
    Title            NVARCHAR(255)          NOT NULL,
    Alcoholic        BIT                    NOT NULL,
    Price            MONEY                  NOT NULL,
    StockQuantity    INT                    NOT NULL,
    VAT              INT                    NOT NULL,
    CONSTRAINT PK_Drinks PRIMARY KEY (DrinkID)
);

CREATE TABLE dbo.StudentActivity
(
    StudentNumber    INT                    NOT NULL,
    ActivityID       INT                    NOT NULL,
    CONSTRAINT PK_StudentActivity PRIMARY KEY (StudentNumber, ActivityID),
    CONSTRAINT FK_StudentActivity_Students FOREIGN KEY (StudentNumber)
        REFERENCES dbo.Students (StudentNumber),
    CONSTRAINT FK_StudentActivity_Activities FOREIGN KEY (ActivityID)
        REFERENCES dbo.Activities (ActivityID)
);

CREATE TABLE dbo.LecturerActivity
(
    LecturerNumber   INT                    NOT NULL,
    ActivityID       INT                    NOT NULL,
    CONSTRAINT PK_LecturerActivity PRIMARY KEY (LecturerNumber, ActivityID),
    CONSTRAINT FK_LecturerActivity_Lecturers FOREIGN KEY (LecturerNumber)
        REFERENCES dbo.Lecturers (LecturerNumber),
    CONSTRAINT FK_LecturerActivity_Activities FOREIGN KEY (ActivityID)
        REFERENCES dbo.Activities (ActivityID)
);

CREATE TABLE dbo.Orders
(
    OrderID          INT IDENTITY(1,1)      NOT NULL,
    DrinkID          INT                    NOT NULL,
    sellDate         DATE                   NOT NULL  CONSTRAINT DF_Orders_sellDate DEFAULT (GETDATE()),
    StudentNumber    INT                    NOT NULL  CONSTRAINT DF_Orders_StudentNumber DEFAULT (1),
    CONSTRAINT PK_Orders PRIMARY KEY (OrderID),
    CONSTRAINT FK_Orders_Drinks FOREIGN KEY (DrinkID)
        REFERENCES dbo.Drinks (DrinkID) ON DELETE CASCADE,
    CONSTRAINT FK_Orders_Students FOREIGN KEY (StudentNumber)
        REFERENCES dbo.Students (StudentNumber)
);


/* =====================================================================
   2. SEED DATA
   ===================================================================== */

-- Rooms
SET IDENTITY_INSERT dbo.Rooms ON;

INSERT INTO dbo.Rooms (RoomID, RoomNumber, Floor, Building, Capacity)
VALUES
    (1, 201, 1, N'Building A', 1),
    (2, 202, 1, N'Building A', 2),
    (3, 203, 1, N'Building A', 3),
    (4, 204, 1, N'Building A', 1),
    (5, 205, 1, N'Building A', 3),
    (6, 206, 1, N'Building A', 2),
    (7, 207, 1, N'Building A', 1),
    (8, 208, 1, N'Building A', 3),
    (9, 209, 1, N'Building A', 1),
    (10, 210, 1, N'Building A', 2),
    (11, 211, 2, N'Building A', 2),
    (12, 212, 2, N'Building A', 3),
    (13, 213, 2, N'Building A', 4),
    (14, 214, 2, N'Building A', 2),
    (15, 215, 2, N'Building A', 1),
    (16, 216, 2, N'Building A', 2),
    (17, 217, 2, N'Building B', 3),
    (18, 218, 2, N'Building B', 1),
    (19, 219, 2, N'Building B', 1),
    (20, 220, 2, N'Building B', 2),
    (21, 221, 2, N'Building B', 1),
    (22, 222, 2, N'Building B', 1),
    (23, 222, 2, N'Building B', 2),
    (24, 224, 2, N'Building B', 2),
    (25, 225, 2, N'Building B', 1);

SET IDENTITY_INSERT dbo.Rooms OFF;

-- Students
SET IDENTITY_INSERT dbo.Students ON;

INSERT INTO dbo.Students (StudentNumber, FirstName, LastName, TelephoneNumber, Class, RoomID)
VALUES
    (1, N'Joe', N'Anderson', N'+31637466290', N'1D', 1),
    (2, N'Jack', N'Jones', N'+31552233624', N'1E', 2),
    (3, N'Mark', N'Miller', N'+31537893625', N'1E', 3),
    (4, N'Chris', N'Campbell', N'+31550231671', N'1B', 4);

SET IDENTITY_INSERT dbo.Students OFF;

-- Lecturers
SET IDENTITY_INSERT dbo.Lecturers ON;

INSERT INTO dbo.Lecturers (LecturerNumber, FirstName, LastName, TelephoneNumber, BirthDate, RoomID)
VALUES
    (1, N'John', N'Doe', N'+31637466291', '1991-03-13', 1),
    (2, N'Jane', N'Smith', N'+31637466292', '1985-06-16', 2),
    (3, N'David', N'Lee', N'+31637466293', '1987-08-20', 3),
    (4, N'Amy', N'Chen', N'+31637466294', '1975-10-03', 4);

SET IDENTITY_INSERT dbo.Lecturers OFF;

-- Activities
SET IDENTITY_INSERT dbo.Activities ON;

INSERT INTO dbo.Activities (ActivityID, Title, StartTime)
VALUES
    (1, N'Football', '2022-03-21T16:00:00.000'),
    (2, N'Yoga', '2022-03-22T17:00:00.000'),
    (3, N'Art', '2022-03-22T18:00:00.000'),
    (4, N'Videogames', '2022-03-22T18:00:00.000'),
    (5, N'Basketball', '2022-03-20T15:00:00.000'),
    (6, N'Fitness', '2022-03-14T14:00:00.000'),
    (7, N'Boxing', '2022-03-14T14:00:00.000'),
    (8, N'Swimming', '2022-03-15T09:00:00.000'),
    (9, N'Skiing', '2022-03-16T12:00:00.000'),
    (10, N'Hiking', '2022-03-28T07:00:00.000'),
    (11, N'Climbing', '2022-03-29T10:00:00.000'),
    (12, N'Sightseeing', '2022-04-04T12:00:00.000'),
    (14, N'Handball', '2023-04-06T18:00:23.000'),
    (26, N'cricket', '2023-04-07T10:15:25.697');

SET IDENTITY_INSERT dbo.Activities OFF;

-- Drinks
SET IDENTITY_INSERT dbo.Drinks ON;

INSERT INTO dbo.Drinks (DrinkID, Title, Alcoholic, Price, StockQuantity, VAT)
VALUES
    (1, N'Coca-Cola', 0, 2.7500, 150, 9),
    (12, N'Fanta Lime', 0, 2.5000, 4, 9),
    (13, N'Sprite', 0, 2.0000, 7, 9),
    (15, N'Vodka', 1, 5.0000, 7, 21);

SET IDENTITY_INSERT dbo.Drinks OFF;

-- StudentActivity
INSERT INTO dbo.StudentActivity (StudentNumber, ActivityID)
VALUES
    (1, 1),
    (1, 2),
    (2, 2),
    (2, 4),
    (2, 6),
    (2, 7),
    (3, 6),
    (3, 9),
    (3, 12),
    (4, 1),
    (4, 3);

-- LecturerActivity
INSERT INTO dbo.LecturerActivity (LecturerNumber, ActivityID)
VALUES
    (1, 1),
    (1, 6),
    (1, 7),
    (1, 11),
    (2, 3),
    (2, 6),
    (3, 8),
    (3, 9),
    (4, 11);

-- Orders
SET IDENTITY_INSERT dbo.Orders ON;

INSERT INTO dbo.Orders (OrderID, DrinkID, sellDate, StudentNumber)
VALUES
    (7, 1, '2023-03-22', 1),
    (15, 1, '2023-03-24', 1),
    (16, 1, '2023-03-22', 1),
    (18, 12, '2022-09-05', 1),
    (20, 12, '2023-03-25', 1),
    (21, 12, '2022-02-01', 1),
    (26, 12, '2022-02-27', 1),
    (27, 1, '2022-02-26', 1),
    (28, 12, '2023-03-31', 3),
    (29, 12, '2023-03-31', 2),
    (30, 12, '2023-03-31', 2),
    (31, 13, '2023-03-31', 1),
    (32, 12, '2023-04-01', 4),
    (33, 13, '2023-04-01', 4),
    (34, 12, '2023-04-01', 3),
    (35, 15, '2023-04-01', 2),
    (36, 15, '2023-04-06', 2),
    (37, 13, '2023-04-06', 2);

SET IDENTITY_INSERT dbo.Orders OFF;

COMMIT TRANSACTION;
