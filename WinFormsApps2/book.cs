using System.Text.Json;

namespace WinFormsApps2
{
    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Year { get; set; }
        public string Description { get; set; } = "";
        public string CoverPath { get; set; } = "";
        public string Content { get; set; } = "";    
        public string BookUrl { get; set; } = "";
        public string LocalPdfPath { get; set; } = "";
        public int CurrentPdfPage { get; set; } = 1;
    }

    public class BookFile
    {
        public List<Book> Books { get; set; } = new List<Book>();
    }

    public static class BookStorage
    {
        private static string FilePath =>
            Path.Combine(AppContext.BaseDirectory, "books.json");

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public static List<Book> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Book>();

            string json = File.ReadAllText(FilePath);
            BookFile? data = JsonSerializer.Deserialize<BookFile>(json, Options);
            return data?.Books ?? new List<Book>();
        }

        public static void Save(List<Book> books)
        {
            string json = JsonSerializer.Serialize(new BookFile { Books = books }, Options);
            File.WriteAllText(FilePath, json);
        }
    }
}