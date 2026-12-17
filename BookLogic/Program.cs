using BookLibraryData;
using System.Collections.Generic;

namespace BookLibraryBusinessLogic
{
    public class BookLogic
    {
        BookDataService bookDataService;


        List<string> genres = new List<string>()
        {
            "Fantasy",
            "Science Fiction",
            "Romance",
            "Biography"
        };

        public BookLogic()
        {
            bookDataService = new BookDataService();
        }

        public List<string> GetGenres()
        {
            return genres;
        }

        public string GetGenreByChoice(string userinput)
        {
            if (int.TryParse(userinput, out int number) && number >= 1 && number <= genres.Count)
            {
                return genres[number - 1];
            }
            return "";
        }

        public bool IsExitChoice(string userinput, int lastOptionNumber)
        {
            return userinput == lastOptionNumber.ToString();
        }

        public List<Book> GetBooksByGenre(string genre)
        {
            return bookDataService.GetBooksByGenre(genre);
        }

        public Book? GetBookByChoice(List<Book> books, string userinput)
        {
            if (int.TryParse(userinput, out int number) && number >= 1 && number <= books.Count)
            {
                return books[number - 1];
            }
            return null;
        }

        public bool AddBook(Book book)
        {
            if (!IsBookValid(book))
            {
                return false;
            }
            return bookDataService.CreateBook(book);
        }

        public bool UpdateBook(Book book)
        {
            if (!IsBookValid(book))
            {
                return false;
            }
            return bookDataService.UpdateBook(book);
        }

        public bool RemoveBook(Book book)
        {
            return bookDataService.RemoveBook(book);
        }

        bool IsBookValid(Book book)
        {
            return !string.IsNullOrWhiteSpace(book.Title)
                && !string.IsNullOrWhiteSpace(book.Author)
                && genres.Contains(book.Genre);
        }
    }
}