using BookLibraryData;

namespace Book_Logic
{
    public class BookLogic
    {
        public string Validate(Book b)
        {
            if (string.IsNullOrWhiteSpace(b.Title))
                return "Please enter the book title.";
            if (string.IsNullOrWhiteSpace(b.Author))
                return "Please enter the author.";
            if (b.Title.Length > 255 || b.Author.Length > 255)
                return "Title and author must be 255 characters or fewer.";
            if (string.IsNullOrWhiteSpace(b.Genre) || b.Genre == "Select Genre...")
                return "Please select a genre.";
            if (b.CurrentPdfPage < 1)
                return "Invalid page number.";
            return "";
        }

        public void Normalize(Book b)
        {
            b.Title = b.Title.Trim();
            b.Author = b.Author.Trim();
            b.Description = (b.Description ?? "").Trim();
        }

        public List<Book> Filter(List<Book> all, string search, string genre)
        {
            search = (search ?? "").Trim();

            return all.Where(b =>
                (search == "" ||
                 (b.Title ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                 (b.Author ?? "").Contains(search, StringComparison.OrdinalIgnoreCase))
                &&
                (genre == "All" ||
                 string.Equals(b.Genre, genre, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }
    }
}
