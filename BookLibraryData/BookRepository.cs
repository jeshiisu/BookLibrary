using Microsoft.Data.SqlClient;

namespace BookLibraryData
{
    public class BookRepository
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=BookLibraryDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        public bool TestConnection(out string error)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();
                error = "";
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public List<Book> GetAll()
        {
            var list = new List<Book>();

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                SELECT b.BookId, b.Title, b.Author, ISNULL(g.Name, '') AS Genre,
                       ISNULL(b.BookYear, 0) AS BookYear,
                       ISNULL(b.Description, '') AS Description,
                       ISNULL(b.CoverPath, '') AS CoverPath,
                       ISNULL(b.Content, '') AS Content,
                       ISNULL(b.BookUrl, '') AS BookUrl,
                       ISNULL(b.LocalPdfPath, '') AS LocalPdfPath,
                       ISNULL(b.CurrentPdfPage, 1) AS CurrentPdfPage
                FROM Books b
                LEFT JOIN Genres g ON g.GenreId = b.GenreId
                ORDER BY b.BookId;", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Book
                {
                    Id = r.GetInt32(r.GetOrdinal("BookId")),
                    Title = r.GetString(r.GetOrdinal("Title")),
                    Author = r.GetString(r.GetOrdinal("Author")),
                    Genre = r.GetString(r.GetOrdinal("Genre")),
                    Year = r.GetInt32(r.GetOrdinal("BookYear")),
                    Description = r.GetString(r.GetOrdinal("Description")),
                    CoverPath = r.GetString(r.GetOrdinal("CoverPath")),
                    Content = r.GetString(r.GetOrdinal("Content")),
                    BookUrl = r.GetString(r.GetOrdinal("BookUrl")),
                    LocalPdfPath = r.GetString(r.GetOrdinal("LocalPdfPath")),
                    CurrentPdfPage = r.GetInt32(r.GetOrdinal("CurrentPdfPage"))
                });
            }
            return list;
        }

        public List<string> GetGenres()
        {
            var list = new List<string>();

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand("SELECT Name FROM Genres ORDER BY GenreId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(r.GetString(0));

            return list;
        }

        public void Insert(Book b)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                INSERT INTO Books
                  (Title, Author, GenreId, BookYear, Description, CoverPath,
                   Content, BookUrl, LocalPdfPath, CurrentPdfPage)
                VALUES
                  (@title, @author, (SELECT TOP 1 GenreId FROM Genres WHERE Name = @genre),
                   @year, @desc, @cover, @content, @url, @pdf, @page);
                SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

            AddParams(cmd, b);
            b.Id = (int)cmd.ExecuteScalar()!;
        }

        public void Update(Book b)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                UPDATE Books SET
                  Title=@title, Author=@author,
                  GenreId=(SELECT TOP 1 GenreId FROM Genres WHERE Name = @genre),
                  BookYear=@year, Description=@desc, CoverPath=@cover,
                  Content=@content, BookUrl=@url, LocalPdfPath=@pdf,
                  CurrentPdfPage=@page
                WHERE BookId=@id;", conn);

            AddParams(cmd, b);
            cmd.Parameters.AddWithValue("@id", b.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand("DELETE FROM Books WHERE BookId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void AddParams(SqlCommand cmd, Book b)
        {
            cmd.Parameters.AddWithValue("@title", b.Title ?? "");
            cmd.Parameters.AddWithValue("@author", b.Author ?? "");
            cmd.Parameters.AddWithValue("@genre", b.Genre ?? "");
            cmd.Parameters.AddWithValue("@year", b.Year);
            cmd.Parameters.AddWithValue("@desc", b.Description ?? "");
            cmd.Parameters.AddWithValue("@cover", b.CoverPath ?? "");
            cmd.Parameters.AddWithValue("@content", b.Content ?? "");
            cmd.Parameters.AddWithValue("@url", b.BookUrl ?? "");
            cmd.Parameters.AddWithValue("@pdf", b.LocalPdfPath ?? "");
            cmd.Parameters.AddWithValue("@page", b.CurrentPdfPage);
        }
    }
}
