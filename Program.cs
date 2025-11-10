using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace PersonalDocumentDashboard
{
    public partial class MainForm : Form
    {
        private List<Document> documents;
        private string dataFilePath = "documents.json";
        private Panel mainPanel;
        private TextBox txtSearch;
        private ComboBox cmbCategoryFilter;
        private Button btnAdd, btnRefresh, btnSearch;
        private Label lblTotal;
        private FlowLayoutPanel categoryContainer;

        public MainForm()
        {
            InitializeComponent();
            LoadDocuments();
            InitializeCustomComponents();
            DisplayDocumentsByCategory();
            
            // Handle resize to adjust category container width
            this.Resize += (s, e) => {
                if (categoryContainer != null && mainPanel != null)
                {
                    categoryContainer.Width = mainPanel.ClientSize.Width;
                    foreach (Control ctrl in categoryContainer.Controls)
                    {
                        if (ctrl is Panel categoryPanel)
                        {
                            int availableWidth = mainPanel.ClientSize.Width - 60;
                            categoryPanel.Width = availableWidth;
                        }
                    }
                }
            };
        }

        private void InitializeComponent()
        {
            this.Text = "Personal Document Dashboard";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.AutoScroll = true;
        }

        private void InitializeCustomComponents()
        {
            // Main scrollable panel for categories (add first, will be at bottom of dock stack)
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(240, 240, 245),
                Padding = new Padding(20)
            };

            categoryContainer = new FlowLayoutPanel
            {
                Location = new Point(0, 0),
                Width = mainPanel.ClientSize.Width,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10)
            };

            mainPanel.Controls.Add(categoryContainer);
            this.Controls.Add(mainPanel);

            // Control Panel (add second, will be above main panel)
            Panel controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(20, 15, 20, 15)
            };

            btnAdd = CreateButton("➕ Add Document", 20, 15, 140);
            btnAdd.Click += BtnAdd_Click;

            btnRefresh = CreateButton("🔄 Refresh", 170, 15, 110);
            btnRefresh.Click += BtnRefresh_Click;

            Label lblFilterLabel = new Label
            {
                Text = "Filter:",
                Location = new Point(300, 22),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cmbCategoryFilter = new ComboBox
            {
                Location = new Point(350, 18),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategoryFilter.Items.AddRange(new object[] { "All Categories", "Personal", "Academic", "Work", "Other" });
            cmbCategoryFilter.SelectedIndex = 0;
            cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;

            txtSearch = new TextBox
            {
                Location = new Point(520, 18),
                Size = new Size(250, 30),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Search by document name..."
            };

            btnSearch = CreateButton("🔍 Search", 780, 15, 100);
            btnSearch.Click += BtnSearch_Click;

            controlPanel.Controls.AddRange(new Control[] { 
                btnAdd, btnRefresh, lblFilterLabel, cmbCategoryFilter, txtSearch, btnSearch
            });
            this.Controls.Add(controlPanel);

            // Header Panel (add last, will be at top)
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(41, 128, 185),
                Padding = new Padding(20, 15, 20, 15)
            };

            Label lblTitle = new Label
            {
                Text = "📁 Personal Document Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            lblTotal = new Label
            {
                Text = "Total Documents: 0",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 50)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblTotal);
            this.Controls.Add(headerPanel);
        }

        private Button CreateButton(string text, int x, int y, int width)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 100, 150);
            return btn;
        }

        private void LoadDocuments()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    string json = File.ReadAllText(dataFilePath);
                    documents = JsonSerializer.Deserialize<List<Document>>(json) ?? new List<Document>();
                }
                catch
                {
                    documents = new List<Document>();
                    MessageBox.Show("Error loading documents. Starting with empty list.", "Warning", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                documents = new List<Document>();
            }
        }

        private void SaveDocuments()
        {
            try
            {
                string json = JsonSerializer.Serialize(documents, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving documents: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayDocumentsByCategory(string filterCategory = null, string searchTerm = null)
        {
            categoryContainer.Controls.Clear();

            // Filter documents based on search and category
            var filteredDocs = documents.AsEnumerable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                filteredDocs = filteredDocs.Where(d => d.Name.ToLower().Contains(searchTerm.ToLower()));
            }

            if (!string.IsNullOrEmpty(filterCategory) && filterCategory != "All Categories")
            {
                filteredDocs = filteredDocs.Where(d => d.Category == filterCategory);
            }

            var documentList = filteredDocs.ToList();
            lblTotal.Text = $"Total Documents: {documentList.Count}";

            if (documentList.Count == 0)
            {
                Label noDocsLabel = new Label
                {
                    Text = "📭 No documents found. Click 'Add Document' to get started!",
                    Font = new Font("Segoe UI", 14, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Padding = new Padding(20)
                };
                categoryContainer.Controls.Add(noDocsLabel);
                return;
            }

            // Group by category
            var groupedDocs = documentList.GroupBy(d => d.Category).OrderBy(g => g.Key);

            // Calculate proper width accounting for scrollbar
            int availableWidth = mainPanel.ClientSize.Width - 60;

            foreach (var group in groupedDocs)
            {
                // Category Section Panel
                Panel categoryPanel = new Panel
                {
                    Width = availableWidth,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Padding = new Padding(0),
                    Margin = new Padding(5, 10, 5, 10),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                // Category Header
                Panel headerPanel = new Panel
                {
                    Width = availableWidth - 2,
                    Height = 50,
                    BackColor = GetCategoryColor(group.Key),
                    Location = new Point(0, 0)
                };

                Label categoryLabel = new Label
                {
                    Text = $"{GetCategoryIcon(group.Key)} {group.Key.ToUpper()}",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(15, 15)
                };

                Label countLabel = new Label
                {
                    Text = $"{group.Count()} document(s)",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.White,
                    AutoSize = false,
                    Size = new Size(150, 20),
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(headerPanel.Width - 165, 15)
                };

                headerPanel.Controls.Add(categoryLabel);
                headerPanel.Controls.Add(countLabel);
                categoryPanel.Controls.Add(headerPanel);

                // Documents Grid for this category
                FlowLayoutPanel docsPanel = new FlowLayoutPanel
                {
                    Width = availableWidth - 20,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Location = new Point(10, 55),
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    Padding = new Padding(5)
                };

                foreach (var doc in group.OrderByDescending(d => d.DateAdded))
                {
                    Panel docCard = CreateDocumentCard(doc);
                    docsPanel.Controls.Add(docCard);
                }

                categoryPanel.Controls.Add(docsPanel);
                categoryPanel.Height = docsPanel.Bottom + 10;
                categoryContainer.Controls.Add(categoryPanel);
            }
        }

        private Panel CreateDocumentCard(Document doc)
        {
            Panel card = new Panel
            {
                Width = 280,
                Height = 150,
                Margin = new Padding(8),
                BackColor = Color.FromArgb(250, 250, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            // File type icon
            Label iconLabel = new Label
            {
                Text = GetFileIcon(doc.FileType),
                Font = new Font("Segoe UI", 32),
                AutoSize = true,
                Location = new Point(15, 10)
            };

            // Document name
            Label nameLabel = new Label
            {
                Text = doc.Name.Length > 25 ? doc.Name.Substring(0, 25) + "..." : doc.Name,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(75, 10),
                Size = new Size(190, 25),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // File type
            Label typeLabel = new Label
            {
                Text = $"Type: {doc.FileType}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(75, 40),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            // Date added
            Label dateLabel = new Label
            {
                Text = $"Added: {doc.DateAdded:dd/MM/yyyy}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(75, 60),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            // Action buttons
            Button btnOpen = new Button
            {
                Text = "📂 Open",
                Location = new Point(15, 105),
                Size = new Size(120, 32),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.Click += (s, e) => OpenDocument(doc);

            Button btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Location = new Point(145, 105),
                Size = new Size(120, 32),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += (s, e) => DeleteDocument(doc);

            card.Controls.AddRange(new Control[] { 
                iconLabel, nameLabel, typeLabel, dateLabel, btnOpen, btnDelete 
            });

            // Hover effect
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(235, 245, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(250, 250, 255);

            return card;
        }

        private string GetCategoryIcon(string category)
        {
            return category switch
            {
                "Personal" => "👤",
                "Academic" => "🎓",
                "Work" => "💼",
                "Other" => "📌",
                _ => "📁"
            };
        }

        private Color GetCategoryColor(string category)
        {
            return category switch
            {
                "Personal" => Color.FromArgb(52, 152, 219),
                "Academic" => Color.FromArgb(155, 89, 182),
                "Work" => Color.FromArgb(230, 126, 34),
                "Other" => Color.FromArgb(149, 165, 166),
                _ => Color.FromArgb(52, 73, 94)
            };
        }

        private string GetFileIcon(string fileType)
        {
            return fileType.ToLower() switch
            {
                ".pdf" => "📄",
                ".doc" or ".docx" => "📝",
                ".xls" or ".xlsx" => "📊",
                ".ppt" or ".pptx" => "📊",
                ".txt" => "📃",
                ".jpg" or ".jpeg" or ".png" => "🖼️",
                _ => "📎"
            };
        }

        private void OpenDocument(Document doc)
        {
            if (!File.Exists(doc.FilePath))
            {
                MessageBox.Show("File not found. It may have been moved or deleted.", "File Not Found", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(doc.FilePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteDocument(Document doc)
        {
            var result = MessageBox.Show(
                $"Remove '{doc.Name}' from dashboard?\n\n(The actual file will not be deleted)", 
                "Confirm Delete", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                documents.Remove(doc);
                SaveDocuments();
                DisplayDocumentsByCategory();
                MessageBox.Show("Document removed from dashboard.", "Deleted", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (AddDocumentForm addForm = new AddDocumentForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    documents.Add(addForm.NewDocument);
                    SaveDocuments();
                    DisplayDocumentsByCategory();
                    MessageBox.Show("Document added successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategoryFilter.SelectedIndex = 0;
            LoadDocuments();
            DisplayDocumentsByCategory();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            string category = cmbCategoryFilter.SelectedIndex == 0 ? null : cmbCategoryFilter.SelectedItem.ToString();
            DisplayDocumentsByCategory(category, searchTerm);
        }

        private void CmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cmbCategoryFilter.SelectedIndex == 0 ? null : cmbCategoryFilter.SelectedItem.ToString();
            string searchTerm = txtSearch.Text.Trim();
            DisplayDocumentsByCategory(category, string.IsNullOrEmpty(searchTerm) ? null : searchTerm);
        }
    }

    // Document Model
    public class Document
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public DateTime DateAdded { get; set; }
    }

    // Add Document Form
    public class AddDocumentForm : Form
    {
        private TextBox txtName;
        private ComboBox cmbCategory;
        private TextBox txtFilePath;
        private Button btnBrowse, btnSave, btnCancel;
        public Document NewDocument { get; private set; }

        public AddDocumentForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Add New Document";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            Label lblName = new Label 
            { 
                Text = "Document Name:", 
                Location = new Point(30, 30), 
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10)
            };
            
            txtName = new TextBox 
            { 
                Location = new Point(160, 28), 
                Size = new Size(280, 25),
                Font = new Font("Segoe UI", 10)
            };

            Label lblCategory = new Label 
            { 
                Text = "Category:", 
                Location = new Point(30, 70), 
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10)
            };
            
            cmbCategory = new ComboBox 
            { 
                Location = new Point(160, 68), 
                Size = new Size(280, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbCategory.Items.AddRange(new object[] { "Personal", "Academic", "Work", "Other" });
            cmbCategory.SelectedIndex = 0;

            Label lblFile = new Label 
            { 
                Text = "File Path:", 
                Location = new Point(30, 110), 
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10)
            };
            
            txtFilePath = new TextBox 
            { 
                Location = new Point(160, 108), 
                Size = new Size(200, 25), 
                ReadOnly = true,
                Font = new Font("Segoe UI", 10)
            };
            
            btnBrowse = new Button 
            { 
                Text = "Browse...", 
                Location = new Point(370, 106), 
                Size = new Size(70, 28),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnBrowse.Click += BtnBrowse_Click;

            btnSave = new Button 
            { 
                Text = "💾 Save", 
                Location = new Point(240, 200), 
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button 
            { 
                Text = "❌ Cancel", 
                Location = new Point(350, 200), 
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { 
                lblName, txtName, lblCategory, cmbCategory, 
                lblFile, txtFilePath, btnBrowse, btnSave, btnCancel 
            });
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "All Files (*.*)|*.*|PDF Files (*.pdf)|*.pdf|Word Documents (*.docx;*.doc)|*.docx;*.doc|Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls";
                ofd.Title = "Select a Document";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        txtName.Text = Path.GetFileNameWithoutExtension(ofd.FileName);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a document name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a file.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NewDocument = new Document
            {
                Name = txtName.Text,
                Category = cmbCategory.SelectedItem.ToString(),
                FileType = Path.GetExtension(txtFilePath.Text),
                FilePath = txtFilePath.Text,
                DateAdded = DateTime.Now
            };

            this.DialogResult = DialogResult.OK;
        }
    }

    // Program Entry Point
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}