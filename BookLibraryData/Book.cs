namespace BookLibraryData
{
    public class Book
    {
        public int Id { get; set; }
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
}