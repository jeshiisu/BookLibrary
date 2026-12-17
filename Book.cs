using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibraryData
{
    public class Book
    {
        public string BookID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string YearPublished { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}