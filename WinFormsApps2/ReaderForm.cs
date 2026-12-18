using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using BookLibraryData;
using Book_Logic;
namespace WinFormsApps2

{
    public class ReaderForm : Form
    {

        [StructLayout(LayoutKind.Sequential)]
        private struct PARAFORMAT2
        {
            public int cbSize;
            public uint dwMask;
            public short wNumbering;
            public short wReserved;
            public int dxStartIndent;
            public int dxRightIndent;
            public int dxOffset;
            public short wAlignment;
            public short cTabCount;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public int[] rgxTabs;
            public int dySpaceBefore;
            public int dySpaceAfter;
            public int dyLineSpacing;
            public short sStyle;
            public byte bLineSpacingRule;
            public byte bOutlineLevel;
            public short wShadingWeight;
            public short wShadingStyle;
            public short wNumberingStart;
            public short wNumberingStyle;
            public short wNumberingTab;
            public short wBorderSpace;
            public short wBorderWidth;
            public short wBorders;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref PARAFORMAT2 lParam);

        private const int EM_SETPARAFORMAT = 0x0447;
        private const uint PFM_LINESPACING = 0x00000100;

        private readonly Book book;
        private readonly Action saveBooks;

        private readonly List<(string Title, string Text)> chapters =
            new List<(string Title, string Text)>();

        private readonly Panel topBar = new Panel();
        private readonly Panel leftArea = new Panel();
        private readonly FlowLayoutPanel rightButtons = new FlowLayoutPanel();
        private readonly Label lblTitle = new Label();
        private readonly Label lblAuthor = new Label();

        private readonly Button btnBack = new Button();
        private readonly Button btnContents = new Button();
        private readonly Button btnSmaller = new Button();
        private readonly Button btnBigger = new Button();
        private readonly Button btnTheme = new Button();
        private readonly Button btnMore = new Button();
        private readonly Button btnDeleteAttachment = new Button();
        private readonly Button btnSaveEdit = new Button();
        private readonly Button btnCancelEdit = new Button();

        private readonly Panel sidebar = new Panel();
        private readonly Label lblContents = new Label();
        private readonly ListBox lstChapters = new ListBox();

        private readonly Panel readerHost = new Panel();
        private readonly RichTextBox rtbText = new RichTextBox();

        private readonly WebView2 pdfViewer = new WebView2();
        private static readonly HttpClient pdfClient = new HttpClient()
        {
            Timeout = TimeSpan.FromMinutes(3)
        };

        private bool pdfMode = false;

        private void SavePdfPageFromUrl()
        {
            if (!pdfMode || pdfViewer.Source == null)
                return;

            string fragment = pdfViewer.Source.Fragment;

            Match match = Regex.Match(fragment, @"page=(\d+)");

            if (match.Success &&
                int.TryParse(match.Groups[1].Value, out int page) &&
                page > 0)
            {
                if (book.CurrentPdfPage != page)
                {
                    book.CurrentPdfPage = page;
                    saveBooks();
                }
            }
        }

        private readonly TableLayoutPanel emptyView = new TableLayoutPanel();
        private readonly Label lblEmptyTitle = new Label();
        private readonly Button btnEmptyOnline = new Button();
        private readonly Button btnEmptyPdf = new Button();
        private readonly Button btnEmptyWrite = new Button();
        private readonly Panel bottomBar = new Panel();
        private readonly Panel progressTrack = new Panel();
        private readonly Panel progressFill = new Panel();
        private readonly Label lblProgress = new Label();
        private readonly Button btnPrev = new Button();
        private readonly Button btnNext = new Button();

        private readonly ContextMenuStrip moreMenu = new ContextMenuStrip();

        private readonly List<Button> flatButtons = new List<Button>();
        private readonly List<Button> secondaryButtons = new List<Button>();

        private float fontSize = 18f;
        private int themeIndex = 0;          
        private bool editing = false;
        private bool loadingChapters = false;
        private int startIndex = 0;

        private Color pageBack = Color.White;
        private Color textFore = Color.Black;
        private Color barBack = Color.White;
        private Color barFore = Color.Black;
        private Color borderColor = Color.Gainsboro;
        private Color sideBack = Color.WhiteSmoke;
        private Color selBack = Color.Gainsboro;
        private Color muted = Color.Gray;
        private Color hoverColor = Color.Gainsboro;

        public ReaderForm(Book book, Action saveBooks, int startChapter = 0)
        {
            this.book = book;
            this.saveBooks = saveBooks;
            startIndex = Math.Max(0, startChapter);

            Text = book.Title;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10F);
            KeyPreview = true;

            BuildTopBar();
            BuildSidebar();
            BuildReadingArea();
            BuildEmptyView();
            BuildBottomBar();

            Controls.Add(readerHost);
            Controls.Add(sidebar);
            Controls.Add(bottomBar);
            Controls.Add(topBar);

            ApplyFont();
            ApplyTheme();

            Load += async (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(book.LocalPdfPath) &&
                    File.Exists(book.LocalPdfPath))
                {
                    await ShowPdfFileAsync(book.LocalPdfPath);
                }
                else if (!string.IsNullOrWhiteSpace(book.BookUrl))
                {
                    await pdfViewer.EnsureCoreWebView2Async();
                    ShowOnlineBookPage(book.BookUrl);
                }
                else
                {
                    BuildChapters();
                    LoadChapterList();
                }
            };

            Shown += (s, e) =>
            {
                if (rtbText.Visible)
                    rtbText.Focus();
            };

            KeyDown += (s, e) =>
            {
                if (editing) return;

                if (e.KeyCode == Keys.Escape)
                {
                    Close();
                }
                else if (e.KeyCode == Keys.Right)
                {
                    MoveChapter(1);
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Left)
                {
                    MoveChapter(-1);
                    e.Handled = true;
                }
            };

            FormClosing += (s, e) =>
            {
                if (!editing) return;

                DialogResult result = MessageBox.Show(
                    "Save your changes to the text?",
                    "Edit Text",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                else if (result == DialogResult.Yes)
                {
                    this.book.Content = rtbText.Text;
                    this.saveBooks();
                }
            };
        }

        private void SetupFlat(Button b, string text, int width)
        {
            b.Text = text;
            b.Size = new Size(width, 36);
            b.Margin = new Padding(3, 0, 3, 0);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 10F);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            flatButtons.Add(b);
        }
        private void SetupAccent(Button b, string text, int width)
        {
            b.Text = text;
            b.Size = new Size(width, 36);
            b.Margin = new Padding(3, 0, 3, 0);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.Teal;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        private void BuildTopBar()
        {
            topBar.Dock = DockStyle.Top;
            topBar.Height = 60;

            leftArea.Dock = DockStyle.Fill;

            SetupFlat(btnBack, "<  Back", 90);
            btnBack.Location = new Point(12, 12);
            btnBack.Click += (s, e) => Close();

            lblTitle.Location = new Point(116, 8);
            lblTitle.Size = new Size(500, 26);
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.AutoEllipsis = true;
            lblTitle.Text = book.Title;

            lblAuthor.Location = new Point(116, 34);
            lblAuthor.Size = new Size(500, 20);
            lblAuthor.Font = new Font("Segoe UI", 9F);
            lblAuthor.AutoEllipsis = true;
            lblAuthor.Text = book.Author;

            leftArea.Controls.Add(btnBack);
            leftArea.Controls.Add(lblTitle);
            leftArea.Controls.Add(lblAuthor);

            leftArea.Resize += (s, e) =>
            {
                lblTitle.Width = Math.Max(120, leftArea.Width - 130);
                lblAuthor.Width = Math.Max(120, leftArea.Width - 130);
            };

            rightButtons.Dock = DockStyle.Right;
            rightButtons.AutoSize = true;
            rightButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rightButtons.WrapContents = false;
            rightButtons.FlowDirection = FlowDirection.LeftToRight;
            rightButtons.Padding = new Padding(0, 12, 12, 0);

            SetupAccent(btnSaveEdit, "Save Text", 110);
            SetupFlat(btnCancelEdit, "Cancel", 80);
            btnSaveEdit.Visible = false;
            btnCancelEdit.Visible = false;

            SetupFlat(btnContents, "Contents", 90);
            SetupFlat(btnSmaller, "A-", 46);
            SetupFlat(btnBigger, "A+", 46);
            SetupFlat(btnTheme, "Theme", 80);
            SetupFlat(btnMore, "More", 70);
            SetupFlat(btnDeleteAttachment, "Delete", 75);

            btnDeleteAttachment.Click += (s, e) => DeleteAttachment();

            btnSaveEdit.Click += (s, e) => SaveEdit();
            btnCancelEdit.Click += (s, e) => CancelEdit();

            btnContents.Click += (s, e) => sidebar.Visible = !sidebar.Visible;

            btnSmaller.Click += (s, e) =>
            {
                fontSize = Math.Max(12f, fontSize - 2f);
                ApplyFont();
            };

            btnBigger.Click += (s, e) =>
            {
                fontSize = Math.Min(32f, fontSize + 2f);
                ApplyFont();
            };

            btnTheme.Click += (s, e) =>
            {
                themeIndex = (themeIndex + 1) % 3;
                ApplyTheme();
            };

            moreMenu.Items.Add("Find free books online...", null, (s, e) => FindOnline());

            moreMenu.Items.Add("Open book link...", null, (s, e) => PromptBookLink());

            moreMenu.Items.Add("Import a PDF file...", null, async (s, e) =>
            {
                await ImportPdfAsync();
            });

            btnMore.Click += (s, e) => moreMenu.Show(btnMore, new Point(0, btnMore.Height));

            rightButtons.Controls.AddRange(new Control[]
            {
                btnSaveEdit, btnCancelEdit, btnContents,
                btnSmaller, btnBigger, btnTheme,
                btnDeleteAttachment, btnMore
            });

            topBar.Controls.Add(leftArea);
            topBar.Controls.Add(rightButtons);

            topBar.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(borderColor))
                {
                    e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
                }
            };
        }
        private void BuildSidebar()
        {
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 290;

            lblContents.Dock = DockStyle.Top;
            lblContents.Height = 54;
            lblContents.Padding = new Padding(20, 0, 0, 0);
            lblContents.TextAlign = ContentAlignment.MiddleLeft;
            lblContents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblContents.Text = "Contents";

            lstChapters.Dock = DockStyle.Fill;
            lstChapters.BorderStyle = BorderStyle.None;
            lstChapters.DrawMode = DrawMode.OwnerDrawFixed;
            lstChapters.ItemHeight = 46;
            lstChapters.IntegralHeight = false;
            lstChapters.DrawItem += DrawChapterItem;
            lstChapters.SelectedIndexChanged += (s, e) =>
            {
                if (!loadingChapters)
                    ShowChapter();
            };

            sidebar.Controls.Add(lstChapters);
            sidebar.Controls.Add(lblContents);

            sidebar.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(borderColor))
                {
                    e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
                }
            };
        }
        private void DrawChapterItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool selected = (e.State & DrawItemState.Selected) != 0;

            using (SolidBrush back = new SolidBrush(selected ? selBack : sideBack))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
            }

            if (selected)
            {
                using (SolidBrush bar = new SolidBrush(Color.Teal))
                {
                    e.Graphics.FillRectangle(bar, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
                }
            }

            string text = lstChapters.Items[e.Index]?.ToString() ?? "";

            using (Font f = new Font("Segoe UI", 10.5F, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    f,
                    new Rectangle(e.Bounds.X + 20, e.Bounds.Y, e.Bounds.Width - 28, e.Bounds.Height),
                    barFore,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private void BuildReadingArea()
        {
            readerHost.Dock = DockStyle.Fill;
            readerHost.Resize += (s, e) =>
            {
                if (!pdfMode)
                    UpdateMargins();
            };

            pdfViewer.Dock = DockStyle.Fill;
            pdfViewer.Visible = false;
            pdfViewer.SourceChanged += (s, e) => SavePdfPageFromUrl();

            rtbText.Dock = DockStyle.Fill;
            rtbText.ReadOnly = true;
            rtbText.BorderStyle = BorderStyle.None;
            rtbText.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbText.DetectUrls = false;
            rtbText.VScroll += (s, e) => UpdateProgress();

            readerHost.Controls.Add(pdfViewer);
            readerHost.Controls.Add(rtbText);
        }
        private void UpdateMargins()
        {
            int side = Math.Max(24, (readerHost.Width - 780) / 2);
            readerHost.Padding = new Padding(side, 36, side, 24);
        }
        private void BuildEmptyView()
        {
            emptyView.Dock = DockStyle.Fill;
            emptyView.ColumnCount = 1;
            emptyView.RowCount = 1;
            emptyView.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            emptyView.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel box = new FlowLayoutPanel();
            box.AutoSize = true;
            box.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            box.FlowDirection = FlowDirection.TopDown;
            box.WrapContents = false;
            box.Anchor = AnchorStyles.None;
            box.BackColor = Color.Transparent;

            lblEmptyTitle.Size = new Size(480, 50);
            lblEmptyTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyTitle.Text = "No story text yet";
            lblEmptyTitle.Margin = new Padding(0, 0, 0, 6);

            SetupBigButton(btnEmptyOnline, "Find the book online", true);
            SetupBigButton(btnEmptyPdf, "Import a PDF file", false);
            SetupBigButton(btnEmptyWrite, "Write or paste the story", false);

            btnEmptyOnline.Click += (s, e) => FindOnline();

            btnEmptyPdf.Click += async (s, e) => await ImportPdfAsync();

            btnEmptyWrite.Click += (s, e) => StartEdit();

            box.Controls.AddRange(new Control[]
            {
                lblEmptyTitle, btnEmptyOnline,  btnEmptyPdf, btnEmptyWrite
            });

            emptyView.Controls.Add(box, 0, 0);
            emptyView.Visible = false;

            readerHost.Controls.Add(emptyView);
        }
        private void SetupBigButton(Button b, string text, bool primary)
        {
            b.Text = text;
            b.Size = new Size(480, 52);
            b.Margin = new Padding(0, 0, 0, 12);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;

            if (primary)
            {
                b.BackColor = Color.Teal;
                b.ForeColor = Color.White;
            }
            else
            {
                secondaryButtons.Add(b);
            }
        }
        private void BuildBottomBar()
        {
            bottomBar.Dock = DockStyle.Bottom;
            bottomBar.Height = 56;

            progressTrack.Dock = DockStyle.Top;
            progressTrack.Height = 4;

            progressFill.Dock = DockStyle.Left;
            progressFill.Width = 0;
            progressFill.BackColor = Color.Teal;
            progressTrack.Controls.Add(progressFill);

            lblProgress.Location = new Point(20, 18);
            lblProgress.Size = new Size(600, 24);
            lblProgress.Font = new Font("Segoe UI", 9.5F);

            SetupFlat(btnPrev, "< Prev", 90);
            SetupFlat(btnNext, "Next >", 90);
            btnPrev.Top = 14;
            btnNext.Top = 14;

            btnPrev.Click += (s, e) => MoveChapter(-1);
            btnNext.Click += (s, e) => MoveChapter(1);

            bottomBar.Controls.Add(lblProgress);
            bottomBar.Controls.Add(btnPrev);
            bottomBar.Controls.Add(btnNext);
            bottomBar.Controls.Add(progressTrack);

            bottomBar.Resize += (s, e) =>
            {
                btnNext.Left = bottomBar.Width - 12 - btnNext.Width;
                btnPrev.Left = btnNext.Left - 6 - btnPrev.Width;
                lblProgress.Width = Math.Max(150, btnPrev.Left - 40);
            };
        }
        private void ApplyFont()
        {
            rtbText.Font = new Font("Georgia", fontSize);

            if (!editing && chapters.Count > 0 && lstChapters.SelectedIndex >= 0)
                RenderChapter();
        }
        private void ApplyTheme()
        {
            switch (themeIndex)
            {
                case 1:  
                    pageBack = Color.FromArgb(244, 236, 216);
                    textFore = Color.FromArgb(91, 70, 54);
                    barBack = Color.FromArgb(235, 225, 200);
                    barFore = Color.FromArgb(70, 52, 40);
                    borderColor = Color.FromArgb(214, 202, 172);
                    sideBack = Color.FromArgb(239, 230, 207);
                    selBack = Color.FromArgb(222, 209, 178);
                    muted = Color.FromArgb(139, 119, 98);
                    hoverColor = Color.FromArgb(222, 210, 182);
                    break;

                case 2:  
                    pageBack = Color.FromArgb(24, 24, 24);
                    textFore = Color.FromArgb(208, 208, 208);
                    barBack = Color.FromArgb(18, 18, 18);
                    barFore = Color.FromArgb(225, 225, 225);
                    borderColor = Color.FromArgb(52, 52, 52);
                    sideBack = Color.FromArgb(30, 30, 30);
                    selBack = Color.FromArgb(44, 62, 62);
                    muted = Color.FromArgb(150, 150, 150);
                    hoverColor = Color.FromArgb(48, 48, 48);
                    break;

                default: 
                    pageBack = Color.White;
                    textFore = Color.FromArgb(34, 34, 34);
                    barBack = Color.FromArgb(250, 250, 250);
                    barFore = Color.FromArgb(34, 34, 34);
                    borderColor = Color.FromArgb(228, 228, 228);
                    sideBack = Color.FromArgb(246, 247, 247);
                    selBack = Color.FromArgb(222, 241, 241);
                    muted = Color.FromArgb(120, 120, 120);
                    hoverColor = Color.FromArgb(234, 234, 234);
                    break;
            }

            BackColor = pageBack;

            topBar.BackColor = barBack;
            leftArea.BackColor = barBack;
            rightButtons.BackColor = barBack;
            lblTitle.ForeColor = barFore;
            lblAuthor.ForeColor = muted;

            foreach (Button b in flatButtons)
            {
                b.BackColor = barBack;
                b.ForeColor = barFore;
                b.FlatAppearance.MouseOverBackColor = hoverColor;
                b.FlatAppearance.MouseDownBackColor = borderColor;
            }

            sidebar.BackColor = sideBack;
            lblContents.BackColor = sideBack;
            lblContents.ForeColor = barFore;
            lstChapters.BackColor = sideBack;
            lstChapters.ForeColor = barFore;

            readerHost.BackColor = pageBack;
            rtbText.BackColor = pageBack;
            rtbText.ForeColor = textFore;

            emptyView.BackColor = pageBack;
            lblEmptyTitle.BackColor = pageBack;
            lblEmptyTitle.ForeColor = textFore;

            foreach (Button b in secondaryButtons)
            {
                b.BackColor = sideBack;
                b.ForeColor = barFore;
                b.FlatAppearance.MouseOverBackColor = hoverColor;
            }

            bottomBar.BackColor = barBack;
            lblProgress.BackColor = barBack;
            lblProgress.ForeColor = muted;
            progressTrack.BackColor = borderColor;

            topBar.Invalidate();
            sidebar.Invalidate();
            lstChapters.Invalidate();
        }

        private void BuildChapters()
        {
            chapters.Clear();
            chapters.AddRange(SplitIntoChapters(book.Content ?? ""));
        }
        private static List<(string Title, string Text)> SplitIntoChapters(string text)
        {
            List<(string Title, string Text)> result = new List<(string Title, string Text)>();

            if (string.IsNullOrWhiteSpace(text))
                return result;

            MatchCollection matches = Regex.Matches(
                text,
                @"^[ \t]*(?:(?:chapter|kabanata|prologue|epilogue)\b|part\s+[0-9]+\b)[^\n]{0,60}$",
                RegexOptions.Multiline | RegexOptions.IgnoreCase);

            if (matches.Count == 0)
            {
                result.Add(("Full Text", text));
                return result;
            }

            if (matches[0].Index > 0)
            {
                string intro = text.Substring(0, matches[0].Index).Trim();

                if (intro != "")
                    result.Add(("Start", intro));
            }

            for (int i = 0; i < matches.Count; i++)
            {
                int start = matches[i].Index;
                int end = (i + 1 < matches.Count) ? matches[i + 1].Index : text.Length;

                string title = matches[i].Value.Trim();
                string body = text.Substring(start, end - start).Trim();

                if (body.Length < 80)
                    continue;

                result.Add((title, body));
            }

            if (result.Count == 0)
                result.Add(("Full Text", text));

            return result;
        }
        private void LoadChapterList()
        {
            loadingChapters = true;
            lstChapters.Items.Clear();

            foreach (var chapter in chapters)
                lstChapters.Items.Add(chapter.Title);

            loadingChapters = false;

            bool hasText = chapters.Count > 0;

            emptyView.Visible = !hasText;
            rtbText.Visible = hasText;
            bottomBar.Visible = hasText;
            btnSmaller.Visible = hasText;
            btnBigger.Visible = hasText;
            btnContents.Visible = chapters.Count > 1;
            sidebar.Visible = chapters.Count > 1;

            if (hasText)
            {
                lstChapters.SelectedIndex = Math.Min(startIndex, chapters.Count - 1);
                startIndex = 0;
            }

            UpdateNavButtons();
            UpdateProgress();
        }
        private void ShowChapter()
        {
            if (editing)
                return;

            RenderChapter();
            UpdateNavButtons();
        }
        private void RenderChapter()
        {
            int i = lstChapters.SelectedIndex;

            if (i < 0 || i >= chapters.Count)
                return;

            rtbText.Text = chapters[i].Text;
            ApplyLineSpacing();

            string t = rtbText.Text;
            int lineBreak = t.IndexOf('\n');
            int firstLength = lineBreak >= 0 ? lineBreak : t.Length;

            if (firstLength > 0 && t.Substring(0, firstLength).Trim() == chapters[i].Title)
            {
                rtbText.Select(0, firstLength);
                rtbText.SelectionFont = new Font("Georgia", fontSize + 8f, FontStyle.Bold);
                rtbText.SelectionAlignment = HorizontalAlignment.Center;
            }

            rtbText.Select(0, 0);
            rtbText.ScrollToCaret();

            UpdateProgress();
        }
        private void ApplyLineSpacing()
        {
            try
            {
                PARAFORMAT2 pf = new PARAFORMAT2();
                pf.cbSize = Marshal.SizeOf(typeof(PARAFORMAT2));
                pf.rgxTabs = new int[32];
                pf.dwMask = PFM_LINESPACING;
                pf.bLineSpacingRule = 5;      
                pf.dyLineSpacing = 34;         

                rtbText.SelectAll();
                SendMessage(rtbText.Handle, EM_SETPARAFORMAT, IntPtr.Zero, ref pf);
                rtbText.Select(0, 0);
            }
            catch
            {
            }
        }
        private void MoveChapter(int delta)
        {
            int n = lstChapters.SelectedIndex + delta;

            if (n >= 0 && n < lstChapters.Items.Count)
                lstChapters.SelectedIndex = n;
        }
        private void UpdateNavButtons()
        {
            int i = lstChapters.SelectedIndex;

            btnPrev.Enabled = !editing && i > 0;
            btnNext.Enabled = !editing && i >= 0 && i < lstChapters.Items.Count - 1;
        }
        private int CurrentPercent()
        {
            int length = rtbText.TextLength;

            if (length == 0)
                return 0;

            int index = rtbText.GetCharIndexFromPosition(new Point(5, rtbText.ClientSize.Height - 5));
            return Math.Max(0, Math.Min(100, (int)(index * 100L / length)));
        }
        private void UpdateProgress()
        {
            if (editing)
            {
                progressFill.Width = 0;
                lblProgress.Text = "Editing...  click Save Text when you are done.";
                return;
            }

            int i = lstChapters.SelectedIndex;

            if (chapters.Count == 0 || i < 0)
            {
                progressFill.Width = 0;
                lblProgress.Text = "";
                return;
            }

            double within = CurrentPercent() / 100.0;
            double overall = (i + within) / chapters.Count;

            progressFill.Width = (int)(progressTrack.Width * overall);

            lblProgress.Text = chapters.Count > 1
                ? "Part " + (i + 1) + " of " + chapters.Count + "     |     " + (int)(overall * 100) + "% of the book"
                : (int)(overall * 100) + "% read";
        }
        private async Task ImportPdfAsync()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select a PDF Book";
                dialog.Filter = "PDF Files (*.pdf)|*.pdf";
                dialog.Multiselect = false;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    string folder = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "PersonalBookLibrary",
                        "Books");

                    Directory.CreateDirectory(folder);

                    string newFileName = Guid.NewGuid().ToString() + ".pdf";
                    string savedPath = Path.Combine(folder, newFileName);

                    File.Copy(dialog.FileName, savedPath, true);

                    book.LocalPdfPath = savedPath;
                    book.BookUrl = "";
                    book.Content = "";

                    saveBooks();

                    await ShowPdfFileAsync(savedPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to import PDF:\n\n" + ex.Message,
                        "PDF Import Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        private void PromptBookLink()
        {
            using (Form prompt = new Form())
            {
                prompt.Text = "Open Book Link";
                prompt.Size = new Size(500, 170);
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label label = new Label();
                label.Text = "Paste the PDF or online book link:";
                label.Location = new Point(15, 15);
                label.Size = new Size(440, 25);

                TextBox txtUrl = new TextBox();
                txtUrl.Location = new Point(15, 45);
                txtUrl.Size = new Size(450, 28);
                txtUrl.Text = book.BookUrl ?? "";

                Button btnOpen = new Button();
                btnOpen.Text = "Open";
                btnOpen.Location = new Point(285, 85);
                btnOpen.Size = new Size(85, 30);
                btnOpen.DialogResult = DialogResult.OK;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Location = new Point(380, 85);
                btnCancel.Size = new Size(85, 30);
                btnCancel.DialogResult = DialogResult.Cancel;

                prompt.Controls.AddRange(new Control[]
       {
            label, txtUrl, btnOpen, btnCancel
       });

                prompt.AcceptButton = btnOpen;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    string url = txtUrl.Text.Trim();

                    if (!string.IsNullOrWhiteSpace(url))
                        _ = OpenBookLinkAsync(url);
                }
            }
        }
        private async Task OpenBookLinkAsync(string url)
        {
            try
            {
                if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) ||
                    (uri.Scheme != "https" && uri.Scheme != "http"))
                {
                    MessageBox.Show("Invalid book link.");
                    return;
                }

                await pdfViewer.EnsureCoreWebView2Async();

                using HttpResponseMessage response = await pdfClient.GetAsync(
                    uri,
                    HttpCompletionOption.ResponseHeadersRead);

                response.EnsureSuccessStatusCode();

                string mediaType = response.Content.Headers.ContentType?.MediaType ?? "";

                bool declaredPdf = mediaType.Equals(
                    "application/pdf",
                    StringComparison.OrdinalIgnoreCase);

                byte[] data = await response.Content.ReadAsByteArrayAsync();

                bool isPdf = data.Length >= 5 &&
                    Encoding.ASCII.GetString(data, 0, 5) == "%PDF-";

                if (isPdf || declaredPdf)
                {
                    if (!isPdf)
                    {
                        MessageBox.Show("The link did not return a valid PDF file.");
                        return;
                    }

                    string folder = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "PersonalBookLibrary",
                        "Books");

                    Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString() + ".pdf";
                    string pdfPath = Path.Combine(folder, fileName);

                    File.WriteAllBytes(pdfPath, data);

                    book.LocalPdfPath = pdfPath;
                    book.BookUrl = url;

                    saveBooks();

                    await ShowPdfFileAsync(pdfPath);
                }
                else
                {
                    book.BookUrl = url;
                    book.LocalPdfPath = "";

                    saveBooks();

                    ShowOnlineBookPage(uri.AbsoluteUri);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open this book.\n\n" + ex.Message,
                    "Book Reader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async Task ShowPdfFileAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("PDF file cannot be found.");
                    return;
                }

                await pdfViewer.EnsureCoreWebView2Async();

                pdfMode = true;

                rtbText.Visible = false;
                emptyView.Visible = false;

                sidebar.Visible = false;
                bottomBar.Visible = false;

                btnContents.Visible = false;
                btnSmaller.Visible = false;
                btnBigger.Visible = false;
                btnTheme.Visible = false;
                btnMore.Visible = false;

                readerHost.Padding = new Padding(0);

                pdfViewer.Visible = true;
                pdfViewer.BringToFront();

                int lastPage = Math.Max(1, book.CurrentPdfPage);

                string pdfUrl = new Uri(Path.GetFullPath(filePath)).AbsoluteUri;

                pdfViewer.CoreWebView2.Navigate(
                    pdfUrl + "#page=" + lastPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to display PDF:\n" + ex.Message,
                    "Book Reader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ShowOnlineBookPage(string url)
        {
            if (pdfViewer.CoreWebView2 == null)
                return;

            pdfMode = true;

            rtbText.Visible = false;
            emptyView.Visible = false;

            sidebar.Visible = false;
            bottomBar.Visible = false;

            btnContents.Visible = false;
            btnSmaller.Visible = false;
            btnBigger.Visible = false;
            btnTheme.Visible = false;
            btnMore.Visible = false;

            readerHost.Padding = new Padding(0);

            pdfViewer.Visible = true;
            pdfViewer.BringToFront();

            pdfViewer.CoreWebView2.Navigate(url);
        }
        private void FindOnline()
        {
            if (!string.IsNullOrWhiteSpace(book.Content))
            {
                DialogResult confirm = MessageBox.Show(
                    "This will replace the current text of this book. Continue?",
                    "Find Online",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;
            }

            using (OnlineBookSearchForm search = new OnlineBookSearchForm(book.Title))
            {
                if (search.ShowDialog(this) == DialogResult.OK
                    && !string.IsNullOrWhiteSpace(search.BookText))
                {
                    book.Content = search.BookText;
                    saveBooks();

                    BuildChapters();
                    LoadChapterList();
                }
            }
        }
        private void ImportText()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Import book text";
                dialog.Filter = "Text Files (*.txt)|*.txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                if (!string.IsNullOrWhiteSpace(book.Content))
                {
                    DialogResult confirm = MessageBox.Show(
                        "This will replace the current text of this book. Continue?",
                        "Import Text",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes)
                        return;
                }

                try
                {
                    book.Content = File.ReadAllText(dialog.FileName);
                    saveBooks();

                    BuildChapters();
                    LoadChapterList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open the file: " + ex.Message);
                }
            }
        }
        private void StartEdit()
        {
            if (editing)
                return;

            editing = true;

            emptyView.Visible = false;
            rtbText.Visible = true;
            bottomBar.Visible = true;
            sidebar.Visible = false;

            rtbText.ReadOnly = false;
            rtbText.Text = book.Content ?? "";
            ApplyLineSpacing();

            btnSaveEdit.Visible = true;
            btnCancelEdit.Visible = true;
            btnContents.Visible = false;
            btnSmaller.Visible = false;
            btnBigger.Visible = false;
            btnMore.Enabled = false;

            UpdateNavButtons();
            UpdateProgress();
            ApplyTheme();
            rtbText.Focus();
        }
        private void EndEdit()
        {
            editing = false;

            rtbText.ReadOnly = true;
            btnSaveEdit.Visible = false;
            btnCancelEdit.Visible = false;
            btnMore.Enabled = true;

            BuildChapters();
            LoadChapterList();
            ApplyTheme();
        }

        private void SaveEdit()
        {
            book.Content = rtbText.Text;
            saveBooks();
            EndEdit();
        }
        private void CancelEdit()
        {
            EndEdit();
        }
    
private void DeleteAttachment()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the attached PDF or story text?",
                "Delete Attachment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            if (!string.IsNullOrWhiteSpace(book.LocalPdfPath))
            {
                string appFolder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "PersonalBookLibrary",
                    "Books");

                string savedPath = Path.GetFullPath(book.LocalPdfPath);
                string expectedFolder = Path.GetFullPath(appFolder)
                    .TrimEnd(Path.DirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;

                if (savedPath.StartsWith(
                    expectedFolder,
                    StringComparison.OrdinalIgnoreCase) &&
                    File.Exists(savedPath))
                {
                    File.Delete(savedPath);
                }
            }
            book.LocalPdfPath = "";
            book.BookUrl = "";
            book.Content = "";
            book.CurrentPdfPage = 1;

            saveBooks();

            pdfViewer.Visible = false;
            pdfMode = false;

            rtbText.Visible = true;
            sidebar.Visible = false;
            bottomBar.Visible = false;

            btnContents.Visible = false;
            btnSmaller.Visible = false;
            btnBigger.Visible = false;

            BuildChapters();
            LoadChapterList();

            MessageBox.Show("Attachment deleted successfully.");
        }
    }
}
    public class OnlineBookSearchForm : Form
    {
        private static readonly HttpClient http = CreateClient();

        private static HttpClient CreateClient()
        {
            HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("PersonalBookLibrary/1.0");
            return client;
        }
        private readonly TextBox txtSearch = new TextBox();
        private readonly Button btnSearch = new Button();
        private readonly ListBox lstResults = new ListBox();
        private readonly Label lblStatus = new Label();
        private readonly Button btnRead = new Button();
        private readonly Button btnCancel = new Button();
        private readonly Button btnEmptyPdf = new Button();
        private readonly Button btnEmptyWrite = new Button();
        private readonly List<(string Display, string TextUrl)> results =
            new List<(string Display, string TextUrl)>();

        public string BookText { get; private set; } = "";

        public OnlineBookSearchForm(string initialQuery)
        {
            Text = "Find Book Online (free books from Project Gutenberg)";
            Size = new Size(720, 540);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Label lblInfo = new Label();
            lblInfo.Text = "Search free books (public domain) by title or author:";
            lblInfo.Left = 15;
            lblInfo.Top = 15;
            lblInfo.Width = 670;
            lblInfo.Height = 24;

            txtSearch.Left = 15;
            txtSearch.Top = 45;
            txtSearch.Width = 500;
            txtSearch.Text = initialQuery;

            btnSearch.Text = "Search";
            btnSearch.Left = 525;
            btnSearch.Top = 43;
            btnSearch.Width = 160;
            btnSearch.Height = 30;

            lstResults.Left = 15;
            lstResults.Top = 90;
            lstResults.Width = 670;
            lstResults.Height = 300;

            lblStatus.Left = 15;
            lblStatus.Top = 400;
            lblStatus.Width = 670;
            lblStatus.Height = 45;
            lblStatus.Text = "Type a title or author and click Search. Only free books can be read here.";

            btnRead.Text = "Download && Read";
            btnRead.Left = 410;
            btnRead.Top = 455;
            btnRead.Width = 180;
            btnRead.Height = 34;

            btnCancel.Text = "Cancel";
            btnCancel.Left = 600;
            btnCancel.Top = 455;
            btnCancel.Width = 85;
            btnCancel.Height = 34;
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[]
            {
                lblInfo, txtSearch, btnSearch, lstResults, lblStatus, btnRead, btnCancel
            });

            AcceptButton = btnSearch;
            CancelButton = btnCancel;

            btnSearch.Click += async (s, e) => await SearchAsync();
            btnRead.Click += async (s, e) => await ReadAsync();
            lstResults.DoubleClick += async (s, e) => await ReadAsync();

            Shown += async (s, e) =>
            {
                if (txtSearch.Text.Trim() != "")
                    await SearchAsync();
            };
        }
        private void SetBusy(bool busy, string? status = null)
        {
            btnSearch.Enabled = !busy;
            btnRead.Enabled = !busy;
            txtSearch.Enabled = !busy;
            lstResults.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            if (status != null)
                lblStatus.Text = status;
        }

        private async Task SearchAsync()
        {
            string query = txtSearch.Text.Trim();

            if (query == "")
            {
                lblStatus.Text = "Type a title or author first.";
                return;
            }

            SetBusy(true, "Searching...");
            lstResults.Items.Clear();
            results.Clear();

            try
            {
                string url = "https://gutendex.com/books?search=" + Uri.EscapeDataString(query);
                string json = await http.GetStringAsync(url);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    foreach (JsonElement item in doc.RootElement.GetProperty("results").EnumerateArray())
                    {
                        string title = item.GetProperty("title").GetString() ?? "";
                        string author = "Unknown author";

                        if (item.TryGetProperty("authors", out JsonElement authors)
                            && authors.GetArrayLength() > 0)
                        {
                            author = authors[0].GetProperty("name").GetString() ?? author;
                        }

                        string? textUrl = FindTextUrl(item);

                        if (textUrl == null)
                            continue;

                        results.Add((title + "  -  " + author, textUrl));
                        lstResults.Items.Add(title + "  -  " + author);
                    }
                }

                if (results.Count == 0)
                {
                    SetBusy(false, "No free books found. Newer books are protected by copyright and can't be read here. " +
                                   "Try another title or author, or use Import Text.");
                }
                else
                {
                    lstResults.SelectedIndex = 0;
                    SetBusy(false, results.Count + " free book(s) found. Choose one and click Download & Read.");
                }
            }
            catch (Exception ex)
            {
                SetBusy(false, "Could not search. Check your internet connection. (" + ex.Message + ")");
            }
        }
        private static string? FindTextUrl(JsonElement book)
        {
            if (!book.TryGetProperty("formats", out JsonElement formats))
                return null;

            string? fallback = null;

            foreach (JsonProperty p in formats.EnumerateObject())
            {
                if (!p.Name.StartsWith("text/plain"))
                    continue;

                string? url = p.Value.GetString();

                if (url == null || url.EndsWith(".zip"))
                    continue;

                if (p.Name.Contains("utf-8"))
                    return url;

                fallback ??= url;
            }

            return fallback;
        }
        private async Task ReadAsync()
        {
            int i = lstResults.SelectedIndex;

            if (i < 0 || i >= results.Count)
            {
                lblStatus.Text = "Click a book in the list first.";
                return;
            }

            SetBusy(true, "Downloading the book... this can take a few seconds.");

            try
            {
                string raw = await http.GetStringAsync(results[i].TextUrl);
                string text = Reflow(CleanGutenberg(raw));

                if (text.Length < 200)
                {
                    SetBusy(false, "The downloaded text looks empty. Try another result.");
                    return;
                }

                BookText = text;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                SetBusy(false, "Could not download the book. (" + ex.Message + ")");
            }
        }
        private static string CleanGutenberg(string text)
        {
            int start = text.IndexOf("*** START OF", StringComparison.OrdinalIgnoreCase);

            if (start >= 0)
            {
                int lineEnd = text.IndexOf('\n', start);

                if (lineEnd >= 0)
                    text = text.Substring(lineEnd + 1);
            }

            int end = text.IndexOf("*** END OF", StringComparison.OrdinalIgnoreCase);

            if (end >= 0)
                text = text.Substring(0, end);

            return text.Trim();
        }
        private static string Reflow(string text)
        {
            text = text.Replace("\r\n", "\n").Replace('\r', '\n');

            string[] paragraphs = Regex.Split(text, @"\n[ \t]*\n+");
            StringBuilder sb = new StringBuilder();

            foreach (string paragraph in paragraphs)
            {
                string line = Regex.Replace(paragraph.Trim(), @"\s*\n\s*", " ");

                if (line.Length == 0)
                    continue;

                sb.Append(line).Append("\r\n\r\n");
            }

            return sb.ToString().Trim();
        }
    }

