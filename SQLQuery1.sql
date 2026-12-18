CREATE DATABASE BookLibraryDB;
GO

USE BookLibraryDB;
GO

CREATE TABLE Genres (
    GenreId INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(100) NOT NULL UNIQUE
);

INSERT INTO Genres (Name) VALUES
('Fantasy'), ('Science Fiction'), ('Romance'), ('Mystery'), ('Horror'),
('Biography'), ('Adventure'), ('Drama'), ('Non-Fiction');

CREATE TABLE Books (
    BookId         INT IDENTITY(1,1) PRIMARY KEY,
    Title          NVARCHAR(255)  NOT NULL,
    Author         NVARCHAR(255)  NOT NULL,
    GenreId        INT            NULL,
    BookYear       INT            NOT NULL DEFAULT 0,
    Description    NVARCHAR(MAX)  NULL,
    CoverPath      NVARCHAR(500)  NOT NULL DEFAULT '',
    Content        NVARCHAR(MAX)  NULL,
    BookUrl        NVARCHAR(1000) NOT NULL DEFAULT '',
    LocalPdfPath   NVARCHAR(500)  NOT NULL DEFAULT '',
    CurrentPdfPage INT            NOT NULL DEFAULT 1,
    CreatedAt      DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Books_Genres FOREIGN KEY (GenreId) REFERENCES Genres(GenreId),
    CONSTRAINT CK_Books_Page CHECK (CurrentPdfPage >= 1)


);