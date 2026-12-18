SELECT b.BookId, b.Title, b.Author, g.Name AS Genre
FROM Books b
LEFT JOIN Genres g ON g.GenreId = b.GenreId;


