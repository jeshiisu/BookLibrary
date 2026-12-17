namespace WinFormsApps2
{
    partial class BookDetails
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblAuthor = new Label();
            lblGenre = new Label();
            lblDescription = new Label();
            txtAuthor = new TextBox();
            txtDescription = new TextBox();
            txtTitle = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cmbGenre = new ComboBox();
            btnAdd = new Button();
            btnCancel = new Button();
            lblCover = new Label();
            picBookCover = new PictureBox();
            btnUploadCover = new Button();
            lblNoCover = new Label();
            ((System.ComponentModel.ISupportInitialize)picBookCover).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 86);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(97, 23);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Book Title:";
            lblTitle.Click += lblBookTitle_Click;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAuthor.Location = new Point(12, 152);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(72, 23);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "Author:";
            lblAuthor.Click += lblAuthor_Click;
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGenre.Location = new Point(12, 218);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(62, 23);
            lblGenre.TabIndex = 3;
            lblGenre.Text = "Genre:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDescription.Location = new Point(12, 346);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(107, 23);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description:";
            lblDescription.Click += lblDescription_Click;
            // 
            // txtAuthor
            // 
            txtAuthor.BackColor = SystemColors.ButtonHighlight;
            txtAuthor.Location = new Point(12, 178);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.PlaceholderText = "Enter author name...";
            txtAuthor.Size = new Size(347, 27);
            txtAuthor.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = SystemColors.ButtonHighlight;
            txtDescription.Location = new Point(12, 372);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(756, 94);
            txtDescription.TabIndex = 6;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = SystemColors.ButtonHighlight;
            txtTitle.Location = new Point(12, 112);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Enter book title...";
            txtTitle.Size = new Size(347, 27);
            txtTitle.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(153, 28);
            label1.TabIndex = 8;
            label1.Text = "Add New Book";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 37);
            label2.Name = "label2";
            label2.Size = new Size(465, 20);
            label2.TabIndex = 9;
            label2.Text = "Enter the information about the book you want to add to your library";
            // 
            // cmbGenre
            // 
            cmbGenre.BackColor = SystemColors.ButtonHighlight;
            cmbGenre.ForeColor = SystemColors.InfoText;
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Location = new Point(12, 244);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(347, 28);
            cmbGenre.TabIndex = 10;
            cmbGenre.Tag = "";
            cmbGenre.Text = "Select Genre...";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(649, 485);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add Book";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(549, 485);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblCover
            // 
            lblCover.AutoSize = true;
            lblCover.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCover.Location = new Point(419, 86);
            lblCover.Name = "lblCover";
            lblCover.Size = new Size(108, 23);
            lblCover.TabIndex = 13;
            lblCover.Text = "Book Cover:";
            // 
            // picBookCover
            // 
            picBookCover.BackColor = SystemColors.ScrollBar;
            picBookCover.BorderStyle = BorderStyle.FixedSingle;
            picBookCover.Location = new Point(503, 112);
            picBookCover.Name = "picBookCover";
            picBookCover.Size = new Size(222, 210);
            picBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            picBookCover.TabIndex = 14;
            picBookCover.TabStop = false;
            picBookCover.Click += picBookCover_Click;
            // 
            // btnUploadCover
            // 
            btnUploadCover.BackColor = SystemColors.GradientActiveCaption;
            btnUploadCover.Location = new Point(561, 328);
            btnUploadCover.Name = "btnUploadCover";
            btnUploadCover.Size = new Size(111, 29);
            btnUploadCover.TabIndex = 15;
            btnUploadCover.Text = "Upload Cover";
            btnUploadCover.UseVisualStyleBackColor = false;
            btnUploadCover.Click += btnUploadCover_Click;
            // 
            // lblNoCover
            // 
            lblNoCover.AutoSize = true;
            lblNoCover.BackColor = SystemColors.ScrollBar;
            lblNoCover.Location = new Point(551, 206);
            lblNoCover.Name = "lblNoCover";
            lblNoCover.Size = new Size(132, 20);
            lblNoCover.TabIndex = 17;
            lblNoCover.Text = "No Cover Selected";
            lblNoCover.TextAlign = ContentAlignment.MiddleCenter;
            lblNoCover.Click += lblNoCover_Click;
            // 
            // BookDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 539);
            Controls.Add(lblNoCover);
            Controls.Add(btnUploadCover);
            Controls.Add(picBookCover);
            Controls.Add(lblCover);
            Controls.Add(btnCancel);
            Controls.Add(btnAdd);
            Controls.Add(cmbGenre);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTitle);
            Controls.Add(txtDescription);
            Controls.Add(txtAuthor);
            Controls.Add(lblDescription);
            Controls.Add(lblGenre);
            Controls.Add(lblAuthor);
            Controls.Add(lblTitle);
            Name = "BookDetails";
            Text = "BookDetails";
            Load += BookDetails_Load;
            Click += btnAdd_Click;
            ((System.ComponentModel.ISupportInitialize)picBookCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblGenre;
        private Label lblDescription;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private TextBox txtDescription;
        private Label label1;
        private Label label2;
        private ComboBox cmbGenre;
        private Button btnAdd;
        private Button btnCancel;
        private Label lblCover;
        private PictureBox picBookCover;
        private Button btnUploadCover;
        private Label lblNoCover;
    }
}