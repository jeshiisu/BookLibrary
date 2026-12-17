namespace WinFormsApps2
{
    partial class Form2
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnSaveBook = new Button();
            btnDeleteBook = new Button();
            btnEditBook = new Button();
            btnAddBook = new Button();
            label1 = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            label4 = new Label();
            txtSearchBooks = new TextBox();
            cmbFilterGenre = new ComboBox();
            panel3 = new Panel();
            flpBooks = new FlowLayoutPanel();
            panel4 = new Panel();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            menuStrip1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Khaki;
            panel1.Controls.Add(btnSaveBook);
            panel1.Controls.Add(btnDeleteBook);
            panel1.Controls.Add(btnEditBook);
            panel1.Controls.Add(btnAddBook);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(198, 465);
            panel1.TabIndex = 0;
            // 
            // btnSaveBook
            // 
            btnSaveBook.Location = new Point(50, 348);
            btnSaveBook.Name = "btnSaveBook";
            btnSaveBook.Size = new Size(110, 29);
            btnSaveBook.TabIndex = 13;
            btnSaveBook.Text = "Save Book";
            btnSaveBook.UseVisualStyleBackColor = true;
            btnSaveBook.Click += btnSaveBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(50, 299);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(110, 29);
            btnDeleteBook.TabIndex = 12;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnEditBook
            // 
            btnEditBook.Location = new Point(48, 246);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(112, 29);
            btnEditBook.TabIndex = 11;
            btnEditBook.Text = "Edit Book";
            btnEditBook.UseVisualStyleBackColor = true;
            btnEditBook.Click += btnEditBook_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(48, 193);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(112, 29);
            btnAddBook.TabIndex = 10;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(27, 133);
            label1.Name = "label1";
            label1.Size = new Size(133, 28);
            label1.TabIndex = 9;
            label1.Text = "Book Library";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Teal;
            label5.Location = new Point(50, 105);
            label5.Name = "label5";
            label5.Size = new Size(92, 28);
            label5.TabIndex = 8;
            label5.Text = "Personal";
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources._12f3f4ecc8d00b48041062625fa9ebed_Photoroom__1_;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(27, -14);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(138, 116);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
           
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(218, 81);
            label3.Name = "label3";
            label3.Size = new Size(388, 25);
            label3.TabIndex = 3;
            label3.Text = "Let's keep reading and explore more books !";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(218, 53);
            label2.Name = "label2";
            label2.Size = new Size(75, 28);
            label2.TabIndex = 2;
            label2.Text = "Hello !";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(menuStrip1);
            panel2.Location = new Point(198, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(997, 31);
            panel2.TabIndex = 1;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveCaption;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, aboutToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(997, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.BackColor = SystemColors.ActiveCaption;
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "&File";
            fileToolStripMenuItem.Click += fileToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(128, 26);
            openToolStripMenuItem.Text = "&Open";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(128, 26);
            saveToolStripMenuItem.Text = "&Save";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(128, 26);
            exitToolStripMenuItem.Text = "&Exit";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.BackColor = SystemColors.ActiveCaption;
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(64, 24);
            aboutToolStripMenuItem.Text = "&About";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.BackColor = SystemColors.ActiveCaption;
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 11);
            label4.Name = "label4";
            label4.Size = new Size(101, 25);
            label4.TabIndex = 5;
            label4.Text = "My Books ";
            label4.Click += label4_Click;
            // 
            // txtSearchBooks
            // 
            txtSearchBooks.BackColor = SystemColors.GradientInactiveCaption;
            txtSearchBooks.BorderStyle = BorderStyle.FixedSingle;
            txtSearchBooks.Location = new Point(209, 11);
            txtSearchBooks.Multiline = true;
            txtSearchBooks.Name = "txtSearchBooks";
            txtSearchBooks.PlaceholderText = "Search books...";
            txtSearchBooks.Size = new Size(475, 34);
            txtSearchBooks.TabIndex = 6;
            txtSearchBooks.TextChanged += textBox1_TextChanged;
            // 
            // cmbFilterGenre
            // 
            cmbFilterGenre.BackColor = SystemColors.ButtonHighlight;
            cmbFilterGenre.ForeColor = SystemColors.InfoText;
            cmbFilterGenre.FormattingEnabled = true;
            cmbFilterGenre.Location = new Point(726, 12);
            cmbFilterGenre.Name = "cmbFilterGenre";
            cmbFilterGenre.Size = new Size(213, 28);
            cmbFilterGenre.TabIndex = 7;
            cmbFilterGenre.Tag = "";
            cmbFilterGenre.Text = "Select";
            cmbFilterGenre.SelectedIndexChanged += cmbFilterGenre_SelectedIndexChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(flpBooks);
            panel3.Controls.Add(cmbFilterGenre);
            panel3.Controls.Add(txtSearchBooks);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(218, 109);
            panel3.Name = "panel3";
            panel3.Size = new Size(964, 280);
            panel3.TabIndex = 4;
            // 
            // flpBooks
            // 
            flpBooks.AutoScroll = true;
            flpBooks.Dock = DockStyle.Bottom;
            flpBooks.Location = new Point(0, 51);
            flpBooks.Name = "flpBooks";
            flpBooks.Padding = new Padding(10);
            flpBooks.Size = new Size(964, 229);
            flpBooks.TabIndex = 8;
            flpBooks.Paint += flpBooks_Paint;
            // 
            // panel4
            // 
            panel4.Controls.Add(toolStrip1);
            panel4.Location = new Point(205, 410);
            panel4.Name = "panel4";
            panel4.Size = new Size(647, 22);
            panel4.TabIndex = 5;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(647, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "lblBookCount";
            toolStrip1.ItemClicked += toolStrip1_ItemClicked_1;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(178, 22);
            toolStripLabel1.Text = "Total No. of Book: 0 Book";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 444);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "Home";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label5;
        private Label label3;
        private Label label2;
        private Panel panel2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private Button btnAddBook;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Button btnEditBook;
        private Button btnDeleteBook;
        private Button btnSaveBook;
        private Label label4;
        private TextBox txtSearchBooks;
        private ComboBox cmbFilterGenre;
        private Panel panel3;
        private Panel panel4;
        private FlowLayoutPanel flpBooks;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
    }
}
