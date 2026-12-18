using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BookLibraryData;
using Book_Logic;

namespace WinFormsApps2
{
    public partial class BookDetails : Form
    {
        public BookDetails(string bookTitle)
        {
            InitializeComponent();

            lblTitle.Text = bookTitle;

            if (bookTitle == "Fantastic Beasts and Where to Find Them")
            {
                lblAuthor.Text = "J.K. Rowling";
                lblGenre.Text = "Fantasy";
                lblDescription.Text = "A guide to magical creatures in the wizarding world.";
            }
            else if (bookTitle == "Dune")
            {
                lblAuthor.Text = "Frank Herbert";
                lblGenre.Text = "Science Fiction";
                lblDescription.Text = "A story about politics, power, and survival on Arrakis.";
            }
            else if (bookTitle == "Pride and Prejudice")
            {
                lblAuthor.Text = "Jane Austen";
                lblGenre.Text = "Romance";
                lblDescription.Text = "A classic story about love, family, and social expectations.";
            }
            else if (bookTitle == "The Diary")
            {
                lblAuthor.Text = "Anne Frank";
                lblGenre.Text = "Biography / Diary";
                lblDescription.Text = "A diary about a young girl's experiences during World War II.";
            }
        }
        public BookDetails()
        {
            InitializeComponent();

            lblTitle.Text = "Add New Book";

            cmbGenre.Items.Clear();

            cmbGenre.Items.Add("Select Genre...");
            cmbGenre.Items.Add("Fantasy");
            cmbGenre.Items.Add("Science Fiction");
            cmbGenre.Items.Add("Romance");
            cmbGenre.Items.Add("Mystery");
            cmbGenre.Items.Add("Horror");
            cmbGenre.Items.Add("Biography");
            cmbGenre.Items.Add("Adventure");
            cmbGenre.Items.Add("Drama");
            cmbGenre.Items.Add("Non-Fiction");

            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.SelectedIndex = 0;
        }
        public BookDetails(Book book)
        {
            InitializeComponent();

            lblTitle.Text = "Edit Book";

            IsEditMode = true;

            cmbGenre.Items.Clear();

            cmbGenre.Items.Add("Select Genre...");
            cmbGenre.Items.Add("Fantasy");
            cmbGenre.Items.Add("Science Fiction");
            cmbGenre.Items.Add("Romance");
            cmbGenre.Items.Add("Mystery");
            cmbGenre.Items.Add("Horror");
            cmbGenre.Items.Add("Biography");
            cmbGenre.Items.Add("Adventure");
            cmbGenre.Items.Add("Drama");
            cmbGenre.Items.Add("Non-Fiction");

            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;

            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtDescription.Text = book.Description;

            cmbGenre.SelectedItem = book.Genre;

            coverImagePath = book.CoverPath;

            if (!string.IsNullOrWhiteSpace(book.CoverPath)
                && System.IO.File.Exists(book.CoverPath))
            {
                picBookCover.Image = Image.FromFile(book.CoverPath);
                picBookCover.SizeMode = PictureBoxSizeMode.Zoom;
                lblNoCover.Visible = false;
            }

            btnAdd.Text = "Update Book";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Please enter the book title and author.");
                return;
            }

            MessageBox.Show("Book information entered successfully!");
        }

        private void BookDetails_Load(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblBookTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }

        private void lblAuthor_Click(object sender, EventArgs e)
        {

        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string coverImagePath = "";
        public bool IsEditMode = false;
        public string AddedTitle => txtTitle.Text.Trim();
        public string AddedAuthor => txtAuthor.Text.Trim();
        public string AddedGenre => cmbGenre.Text;
        public string AddedDescription => txtDescription.Text.Trim();
        public string AddedCoverPath => coverImagePath;
        private void btnUploadCover_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Title = "Choose a Book Cover";
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                coverImagePath = openFile.FileName;

                picBookCover.Image = Image.FromFile(coverImagePath);
                picBookCover.SizeMode = PictureBoxSizeMode.Zoom;

                lblNoCover.Visible = false;
            }
        }

        private void lblNoCover_Click(object sender, EventArgs e)
        {

        }

        private void picBookCover_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Please enter the book title and author.");
                return;
            }

            if (cmbGenre.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a genre.");
                return;
            }

            if (IsEditMode)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}



