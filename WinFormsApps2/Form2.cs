using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using BookLibraryData;
using WinFormsApps2;

namespace WinFormsApps2
{
    public partial class Form2 : Form
    {
        private int selectedBookIndex = -1;
        private Panel selectedBookCard = null;
        private List<Book> books = new List<Book>();

        private string jsonFile = Path.Combine(
            Application.StartupPath, "books.json");

        private static readonly Color Teal = ColorTranslator.FromHtml("#0B6E70");
        private static readonly Color TealLight = ColorTranslator.FromHtml("#E6F5F5");
        private static readonly Color Cream = ColorTranslator.FromHtml("#FFF8E1");
        private static readonly Color CreamHover = ColorTranslator.FromHtml("#FFEFB0");
        private static readonly Color PageBg = ColorTranslator.FromHtml("#F4F6F8");
        private static readonly Color TextDark = ColorTranslator.FromHtml("#1F2937");
        private static readonly Color TextMuted = ColorTranslator.FromHtml("#5B6472");
        private static readonly Color BorderGray = ColorTranslator.FromHtml("#D1D5DB");
        private static readonly Color DangerRed = ColorTranslator.FromHtml("#B42318");

        private Label lblGenreCaption;

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        public Form2()
        {
            InitializeComponent();
            ApplyTheme();

            this.Resize += (s, e) => FitLayout();
            FitLayout();
            this.WindowState = FormWindowState.Maximized;

            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;

            cmbFilterGenre.Visible = true;
            cmbFilterGenre.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbFilterGenre.Items.Clear();

            cmbFilterGenre.Tag = "Select Genre...";

            cmbFilterGenre.Items.AddRange(new object[]
            {
                "All",
                "Fantasy",
                "Science Fiction",
                "Romance",
                "Mystery",
                "Horror",
                "Biography",
                "Adventure",
                "Drama",
                "Non-Fiction"
            });
            cmbFilterGenre.SelectedIndex = 0;   

            LoadBooks();
            DisplayBookCards();
        }

        private void SaveBooks()
        {
            string json = JsonSerializer.Serialize(
                books,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(jsonFile, json);
        }

        private void LoadBooks()
        {
            if (File.Exists(jsonFile))
            {
                string json = File.ReadAllText(jsonFile);

                books = JsonSerializer.Deserialize<List<Book>>(json)
                        ?? new List<Book>();
            }
        }

        private void FitLayout()
        {
            if (WindowState == FormWindowState.Minimized) return;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            panel1.SetBounds(0, 0, 198, h);
            panel2.SetBounds(198, 0, Math.Max(w - 198, 100), 31);
            panel4.SetBounds(198, h - 36, Math.Max(w - 198, 100), 22);
            panel3.SetBounds(218, 109, Math.Max(w - 218 - 20, 100), Math.Max(h - 164, 100));

            flpBooks.Height = Math.Max(panel3.ClientSize.Height - 51, 50);
            cmbFilterGenre.Left = panel3.ClientSize.Width - cmbFilterGenre.Width - 19;

            if (lblGenreCaption != null)
            {
                lblGenreCaption.Left = cmbFilterGenre.Left - lblGenreCaption.Width - 6;
                lblGenreCaption.Top = cmbFilterGenre.Top
                    + (cmbFilterGenre.Height - lblGenreCaption.Height) / 2;
            }
        }

        private void ApplyTheme()
        {
            BackColor = PageBg;
            panel1.BackColor = Cream;
            panel2.BackColor = Color.White;
            panel3.BackColor = PageBg;
            panel4.BackColor = Color.White;

            menuStrip1.BackColor = Color.White;
            menuStrip1.RenderMode = ToolStripRenderMode.System;
            toolStrip1.BackColor = Color.White;
            toolStripLabel1.ForeColor = TextMuted;

            // Sidebar buttons: same width, flat, left-aligned
            StyleSidebarButton(btnAddBook, 215, Teal, Color.White, Color.FromArgb(9, 90, 92), true);
            StyleSidebarButton(btnEditBook, 267, Cream, TextDark, CreamHover, false);
            StyleSidebarButton(btnDeleteBook, 319, Cream, DangerRed, CreamHover, false);
            StyleSidebarButton(btnSaveBook, 371, Cream, TextDark, CreamHover, false);
            btnSaveBook.Text = "Export Book";

            // Search box
            txtSearchBooks.BorderStyle = BorderStyle.FixedSingle;
            txtSearchBooks.BackColor = Color.White;
            txtSearchBooks.ForeColor = TextDark;
            txtSearchBooks.Font = new Font("Segoe UI", 11F);
            txtSearchBooks.PlaceholderText = "Search by title or author...";

            // Genre filter + caption
            cmbFilterGenre.FlatStyle = FlatStyle.Flat;
            cmbFilterGenre.BackColor = Color.White;
            cmbFilterGenre.Font = new Font("Segoe UI", 10F);

            lblGenreCaption = new Label
            {
                Text = "Genre:",
                AutoSize = true,
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.Transparent
            };
            cmbFilterGenre.Parent.Controls.Add(lblGenreCaption);

            flpBooks.BackColor = PageBg;
            flpBooks.AutoScroll = true;
            flpBooks.Padding = new Padding(0, 6, 0, 0);
        }

        private void StyleSidebarButton(Button b, int top, Color back, Color fore, Color hover, bool primary)
        {
            b.SetBounds(14, top, 170, 42);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.UseVisualStyleBackColor = false;
            b.BackColor = back;
            b.ForeColor = fore;
            b.Font = new Font(primary ? "Segoe UI Semibold" : "Segoe UI", 10F);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(14, 0, 0, 0);
            b.Cursor = Cursors.Hand;
        }
        
        private void DisplayBookCards()
        {
            flpBooks.SuspendLayout();

            for (int i = flpBooks.Controls.Count - 1; i >= 0; i--)
            {
                Control old = flpBooks.Controls[i];
                flpBooks.Controls.RemoveAt(i);
                foreach (Control c in old.Controls)
                {
                    if (c is PictureBox pb) pb.Image?.Dispose();
                }
                old.Dispose();
            }
            selectedBookIndex = -1;
            selectedBookCard = null;

            string search = txtSearchBooks.Text.Trim();
            string genre = cmbFilterGenre.SelectedItem?.ToString() ?? "All";

            for (int i = 0; i < books.Count; i++)
            {
                int index = i;
                Book book = books[index];

                if (search != "" &&
                    !(book.Title ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) &&
                    !(book.Author ?? "").Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (genre != "All" &&
                    !string.Equals(book.Genre, genre, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Panel card = new Panel
                {
                    Size = new Size(190, 290),
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 20, 20),
                    Cursor = Cursors.Hand,
                    Tag = index
                };

                PictureBox cover = new PictureBox
                {
                    Size = new Size(166, 200),
                    Location = new Point(12, 12),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.FromArgb(229, 231, 235),
                    Cursor = Cursors.Hand
                };

                if (!string.IsNullOrWhiteSpace(book.CoverPath)
                    && File.Exists(book.CoverPath))
                {
                    using (Image img = Image.FromFile(book.CoverPath))
                    {
                        cover.Image = new Bitmap(img);
                    }
                }

                Label title = new Label
                {
                    Text = book.Title,
                    Location = new Point(8, 220),
                    Size = new Size(174, 40),
                    Font = new Font("Segoe UI Semibold", 10F),
                    ForeColor = TextDark,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoEllipsis = true,
                    Cursor = Cursors.Hand
                };

                Label author = new Label
                {
                    Text = book.Author,
                    Location = new Point(8, 262),
                    Size = new Size(174, 20),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = TextMuted,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoEllipsis = true,
                    Cursor = Cursors.Hand
                };

                card.Paint += (s, e) =>
                {
                    bool selected = ReferenceEquals(card, selectedBookCard);
                    using (Pen pen = new Pen(selected ? Teal : BorderGray, selected ? 2 : 1))
                    {
                        e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 3, card.Height - 3);
                    }
                };

                EventHandler selectBook = (s, e) => SelectCard(card, index);
                EventHandler openReader = (s, e) => OpenReader(index);

                foreach (Control c in new Control[] { card, cover, title, author })
                {
                    c.Click += selectBook;
                    c.DoubleClick += openReader;
                }

                card.Controls.Add(cover);
                card.Controls.Add(title);
                card.Controls.Add(author);

                flpBooks.Controls.Add(card);
            }

            if (flpBooks.Controls.Count == 0)
            {
                flpBooks.Controls.Add(new Label
                {
                    AutoSize = true,
                    ForeColor = TextMuted,
                    Font = new Font("Segoe UI", 11F),
                    Margin = new Padding(8, 20, 0, 0),
                    Text = books.Count == 0
                        ? "Your library is empty. Click \"Add Book\" to get started."
                        : "No books match your search."
                });
            }

            flpBooks.ResumeLayout();

            toolStripLabel1.Text = "Total No. of Books: " +
                (books.Count == 1 ? "1 Book" : books.Count + " Books");
        }

        private void SelectCard(Panel card, int index)
        {
            Panel previous = selectedBookCard;

            selectedBookIndex = index;
            selectedBookCard = card;

            if (previous != null)
            {
                previous.BackColor = Color.White;
                previous.Invalidate();
            }

            card.BackColor = TealLight;
            card.Invalidate();
        }

      
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            BookDetails form = new BookDetails(
                "Fantastic Beasts and Where to Find Them");
            form.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            BookDetails form = new BookDetails("Dune");
            form.ShowDialog();
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            BookDetails form = new BookDetails("Pride and Prejudice");
            form.ShowDialog();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            BookDetails form = new BookDetails("The Diary");
            form.ShowDialog();
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            DisplayBookCards();
        }
        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {

        }
        private void cmbFilterGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayBookCards();
        }
        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void flpBooks_Paint(object sender, PaintEventArgs e)
        {

        }
        private void toolStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnSaveBook_Click(object sender, EventArgs e)
        {
            if (selectedBookIndex < 0 || selectedBookIndex >= books.Count)
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            Book book = books[selectedBookIndex];

            string safeName = string.Concat(book.Title.Split(Path.GetInvalidFileNameChars()));
            bool hasCover = !string.IsNullOrWhiteSpace(book.CoverPath)
                            && File.Exists(book.CoverPath);

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Export Book";
                saveDialog.Filter =
                    "Web Page with Cover (*.html)|*.html|" +
                    "Text File (*.txt)|*.txt|" +
                    "JSON File (*.json)|*.json";
                saveDialog.FileName = safeName;

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    string extension = Path.GetExtension(saveDialog.FileName).ToLower();
                    string content;

                    if (extension == ".html")
                    {
                        string imageTag = "";

                        if (hasCover)
                        {
                            string coverExt = Path.GetExtension(book.CoverPath).ToLower();
                            string mime = coverExt == ".png" ? "image/png"
                                        : coverExt == ".bmp" ? "image/bmp"
                                        : "image/jpeg";

                            string base64 = Convert.ToBase64String(File.ReadAllBytes(book.CoverPath));

                            imageTag = "<img src=\"data:" + mime + ";base64," + base64 +
                                       "\" style=\"max-width:250px;\" /><br><br>";
                        }

                        content =
                            "<html><head><meta charset=\"utf-8\"><title>" +
                            System.Net.WebUtility.HtmlEncode(book.Title) + "</title></head>" +
                            "<body style=\"font-family:Segoe UI, sans-serif; margin:40px;\">" +
                            imageTag +
                            "<h2>" + System.Net.WebUtility.HtmlEncode(book.Title) + "</h2>" +
                            "<p><b>Author:</b> " + System.Net.WebUtility.HtmlEncode(book.Author) + "</p>" +
                            "<p><b>Genre:</b> " + System.Net.WebUtility.HtmlEncode(book.Genre) + "</p>" +
                            "<p><b>Description:</b> " + System.Net.WebUtility.HtmlEncode(book.Description) + "</p>" +
                            "</body></html>";
                    }
                    else
                    {
                        if (extension == ".json")
                        {
                            content = JsonSerializer.Serialize(
                                book,
                                new JsonSerializerOptions { WriteIndented = true });
                        }
                        else
                        {
                            content =
                                "Title: " + book.Title + Environment.NewLine +
                                "Author: " + book.Author + Environment.NewLine +
                                "Genre: " + book.Genre + Environment.NewLine +
                                "Description: " + book.Description;
                        }
                        if (hasCover)
                        {
                            string folder = Path.GetDirectoryName(saveDialog.FileName) ?? "";
                            string coverCopy = Path.Combine(
                                folder,
                                Path.GetFileNameWithoutExtension(saveDialog.FileName)
                                    + "_cover" + Path.GetExtension(book.CoverPath));

                            File.Copy(book.CoverPath, coverCopy, true);
                        }
                    }

                    File.WriteAllText(saveDialog.FileName, content);

                    MessageBox.Show("Book exported successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not export the file: " + ex.Message);
                }
            }
        }

        private void OpenReader(int index)
        {
            if (index < 0 || index >= books.Count)
                return;

            using (ReaderForm reader = new ReaderForm(books[index], SaveBooks))
            {
                reader.ShowDialog();
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            BookDetails addBookForm = new BookDetails();

            if (addBookForm.ShowDialog() == DialogResult.OK)
            {
                books.Add(new Book
                {
                    Title = addBookForm.AddedTitle,
                    Author = addBookForm.AddedAuthor,
                    Genre = addBookForm.AddedGenre,
                    Description = addBookForm.AddedDescription,
                    CoverPath = addBookForm.AddedCoverPath
                });

                SaveBooks();
                DisplayBookCards();
            }
        }

        private void btnEditBook_Click(object sender, EventArgs e)
        {
            if (selectedBookIndex < 0 || selectedBookIndex >= books.Count)
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            Book book = books[selectedBookIndex];

            using (BookDetails editForm = new BookDetails(book))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    book.Title = editForm.AddedTitle;
                    book.Author = editForm.AddedAuthor;
                    book.Genre = editForm.AddedGenre;
                    book.Description = editForm.AddedDescription;
                    book.CoverPath = editForm.AddedCoverPath;

                    SaveBooks();
                    DisplayBookCards();
                }
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (selectedBookIndex < 0 || selectedBookIndex >= books.Count)
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            Book book = books[selectedBookIndex];

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete \"{book.Title}\"?",
                "Delete Book",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                books.RemoveAt(selectedBookIndex);
                SaveBooks();
                DisplayBookCards();
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Title = "Open Book File";
                openDialog.Filter = "JSON File (*.json)|*.json";

                if (openDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    string json = File.ReadAllText(openDialog.FileName);
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    int added = 0;

                    if (json.TrimStart().StartsWith("["))
                    {
                        List<Book> imported =
                            JsonSerializer.Deserialize<List<Book>>(json, options) ?? new List<Book>();
                        books.AddRange(imported);
                        added = imported.Count;
                    }
                    else
                    {
                        Book? imported = JsonSerializer.Deserialize<Book>(json, options);
                        if (imported != null)
                        {
                            books.Add(imported);
                            added = 1;
                        }
                    }

                    SaveBooks();
                    DisplayBookCards();

                    MessageBox.Show(added + " book(s) added to your library.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open the file: " + ex.Message);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSaveBook_Click(sender, e);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Personal Book Library" + Environment.NewLine +
                "Version 1.0" + Environment.NewLine + Environment.NewLine +
                "Keep track of your books: add, edit, delete, search and filter by genre." +
                Environment.NewLine + Environment.NewLine +
                "Developed by: Your Name",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "How to use Personal Book Library:" + Environment.NewLine + Environment.NewLine +
                "Add Book: click it, fill in the details and choose a cover." + Environment.NewLine +
                "Edit Book: click a book, then click Edit Book." + Environment.NewLine +
                "Delete Book: click a book, then click Delete Book." + Environment.NewLine +
                "Export Book: click a book, then click Export Book to save it as a file." + Environment.NewLine +
                "Open a book: double-click it to read." + Environment.NewLine +
                "Search: type a book title or author in the search box." + Environment.NewLine +
                "Genre: choose a genre to show only that kind of book.",
                "Help",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
