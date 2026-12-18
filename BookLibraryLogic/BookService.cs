using System.Text.Json;
using BookLibraryData;
using Book_Logic;

namespace BookServiceLogic
{
    public class BookService
    {
        private readonly BookRepository repo = new BookRepository();
        private readonly BookLogic logic = new BookLogic();

        public bool TestConnection(out string error) => repo.TestConnection(out error);
        public List<Book> GetAllBooks() => repo.GetAll();
        public List<string> GetGenres() => repo.GetGenres();
        public string Validate(Book b) => logic.Validate(b);

        public void AddBook(Book b)
        {
            string error = logic.Validate(b);
            if (error != "") throw new ArgumentException(error);

            logic.Normalize(b);
            repo.Insert(b);
        }

        public void UpdateBook(Book b)
        {
            string error = logic.Validate(b);
            if (error != "") throw new ArgumentException(error);

            logic.Normalize(b);
            repo.Update(b);
        }

        public void DeleteBook(Book b) => repo.Delete(b.Id);

        public List<Book> Filter(List<Book> all, string search, string genre)
            => logic.Filter(all, search, genre);

        public int ImportFromJson(string json)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var imported = new List<Book>();

            if (json.TrimStart().StartsWith("["))
                imported = JsonSerializer.Deserialize<List<Book>>(json, options) ?? new List<Book>();
            else
            {
                var one = JsonSerializer.Deserialize<Book>(json, options);
                if (one != null) imported.Add(one);
            }

            int count = 0;
            foreach (Book b in imported)
            {
                if (logic.Validate(b) != "") continue;
                logic.Normalize(b);
                repo.Insert(b);
                count++;
            }
            return count;
        }
    }
}
