using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace BookLibraryData
{
    public class BookDataService
    {

        static string filePath = "books.json";

        static List<Book> books = new List<Book>();

        public BookDataService()
        {
            LoadBooks();
        }

        void LoadBooks()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                books = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
            }
            else
            {
                books = GetDefaultBooks();
                SaveBooks();
            }
        }

        void SaveBooks()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(books, options);
            File.WriteAllText(filePath, json);
        }

        public List<Book> GetAllBooks()
        {
            return books;
        }

        public List<Book> GetBooksByGenre(string genre)
        {
            var booksByGenre = new List<Book>();

            foreach (Book book in books)
            {
                if (book.Genre == genre)
                {
                    booksByGenre.Add(book);
                }
            }

            return booksByGenre;
        }

        public bool CreateBook(Book book)
        {
            int highestID = 0;

            foreach (Book existing in books)
            {
                if (int.TryParse(existing.BookID, out int id) && id > highestID)
                {
                    highestID = id;
                }
            }

            book.BookID = (highestID + 1).ToString();
            books.Add(book);
            SaveBooks();

            return true;
        }

        public bool RemoveBook(Book book)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].BookID == book.BookID)
                {
                    books.RemoveAt(i);
                    SaveBooks();
                    return true;
                }
            }

            return false;
        }

        public bool UpdateBook(Book book)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].BookID == book.BookID)
                {
                    books[i] = book;
                    SaveBooks();
                    return true;
                }
            }

            return false;
        }

        List<Book> GetDefaultBooks()
        {
            return new List<Book>()
            {
                // Fantasy
                new Book { BookID = "1", Title = "Fantastic Beasts and Where to Find Them", Author = "J.K. Rowling", Genre = "Fantasy", YearPublished = "2001", Description = "Leading by Newt Scamander, a guide to the magical creatures in the Harry Potter universe." },
                new Book { BookID = "2", Title = "City of Bones", Author = "Cassandra Clare", Genre = "Fantasy", YearPublished = "2007", Description = "The first book in The Mortal Instruments series, following Clary Fray as she discovers the world of Shadowhunters." },
                new Book { BookID = "3", Title = "The Hobbit", Author = "J.R.R. Tolkein", Genre = "Fantasy", YearPublished = "1937", Description = "The adventures of Bilbo Baggins, a hobbit who is swept into an epic quest by the wizard Gandalf." },
                new Book { BookID = "4", Title = "Inkheart", Author = "Cornelia Funke", Genre = "Fantasy", YearPublished = "2003", Description = "A young girl discovers that her father has the ability to bring characters from books to life." },

                // Science Fiction
                new Book { BookID = "5", Title = "Dune", Author = "Frank Herbert", Genre = "Science Fiction", YearPublished = "1965", Description = "Set in the distant future amidst a huge interstellar empire, where a young nobleman becomes embroiled in a complex struggle over a vital spice." },
                new Book { BookID = "6", Title = "Ender's Game", Author = "Orson Scott Card", Genre = "Science Fiction", YearPublished = "1985", Description = "A young boy is trained to become a military leader in a future where Earth is under threat from an alien species." },
                new Book { BookID = "7", Title = "The Martian", Author = "Andy Weir", Genre = "Science Fiction", YearPublished = "2011", Description = "An astronaut becomes stranded on Mars and must rely on his ingenuity to survive." },
                new Book { BookID = "8", Title = "Ready Player One", Author = "Ernest Cline", Genre = "Science Fiction", YearPublished = "2011", Description = "In a future where the real world is in decline, players immerse themselves in a virtual reality game called the OASIS." },

                // Romance
                new Book { BookID = "9", Title = "Pride and Prejudice", Author = "Jane Austen", Genre = "Romance", YearPublished = "1813", Description = "A classic novel that explores the themes of love, reputation, and class in early 19th century England." },
                new Book { BookID = "10", Title = "The Notebook", Author = "Nicholas Sparks", Genre = "Romance", YearPublished = "1996", Description = "A romantic drama that tells the story of a young couple who fall in love during the early years of World War II." },
                new Book { BookID = "11", Title = "Me Before You", Author = "Jojo Moyes", Genre = "Romance", YearPublished = "2012", Description = "A heart-wrenching story about a young woman who becomes a caregiver for a man left paralyzed after an accident." },
                new Book { BookID = "12", Title = "Outlander", Author = "Diana Gabaldon", Genre = "Romance", YearPublished = "1991", Description = "A historical romance that follows a World War II nurse who is transported back in time to 18th century Scotland." },

                // Biography
                new Book { BookID = "13", Title = "The Diary of a Young Girl", Author = "Anne Frank", Genre = "Biography", YearPublished = "1947", Description = "A firsthand account of the Holocaust through the eyes of a young Jewish girl hiding from the Nazis." },
                new Book { BookID = "14", Title = "Long Walk to Freedom", Author = "Nelson Mandela", Genre = "Biography", YearPublished = "1994", Description = "A memoir of Nelson Mandela's life, detailing his struggle against apartheid and his journey to becoming South Africa's first Black president." },
                new Book { BookID = "15", Title = "Steve Jobs", Author = "Walter Isaacson", Genre = "Biography", YearPublished = "2011", Description = "A comprehensive biography of Steve Jobs, detailing his life and impact on the technology industry." },
                new Book { BookID = "16", Title = "Nelson Mandela", Author = "Richard Stengel", Genre = "Biography", YearPublished = "2013", Description = "A detailed account of Nelson Mandela's life, focusing on his role in the fight against apartheid and his presidency." }
            };
        }

    }
}