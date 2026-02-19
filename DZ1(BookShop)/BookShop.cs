using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace DZ1_BookShop_
{
    public partial class BookShop : Form
    {
        private List<Book> books = new List<Book>();
        private List<Author> authors = new List<Author>();
        private List<Genre> genres = new List<Genre>();

        public BookShop()
        {
            InitializeComponent();
            CreateMenuStrip();
            LoadDataFromFiles();
            SetupDataGridView();
        }

        private void LoadDataFromFiles()
        {
            try
            {
                var authorLines = File.ReadAllLines("Authors.txt");
                foreach (var line in authorLines)
                {
                    var parts = line.Split('.');
                    authors.Add(new Author
                    {
                        Id = int.Parse(parts[0].Trim()),
                        Name = parts[1].Trim()
                    });
                }

                var genreLines = File.ReadAllLines("Genres.txt");
                foreach (var line in genreLines)
                {
                    var parts = line.Split('.');
                    genres.Add(new Genre
                    {
                        Id = int.Parse(parts[0].Trim()),
                        Name = parts[1].Trim()
                    });
                }

                var bookLines = File.ReadAllLines("Books.txt");
                foreach (var line in bookLines)
                {
                    var parts = line.Split(',');
                    var idAndTitle = parts[0].Trim().Split('.');

                    var book = new Book
                    {
                        Id = int.Parse(idAndTitle[0].Trim()),
                        Title = idAndTitle[1].Trim(),
                        AuthorId = int.Parse(parts[1].Trim()),
                        GenreId = int.Parse(parts[2].Trim()),
                        HasDiscount = bool.Parse(parts[3].Trim())
                    };
                    var author = authors.FirstOrDefault(a => a.Id == book.AuthorId);
                    var genre = genres.FirstOrDefault(g => g.Id == book.GenreId);

                    book.AuthorName = author?.Name ?? "Неизвестно";
                    book.GenreName = genre?.Name ?? "Неизвестно";

                    books.Add(book);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке файлов: {ex.Message}");
            }
        }

        private void SetupDataGridView()
        {
            dataGridView1.Columns.Clear();
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.HeaderText = "ID";
            colId.DataPropertyName = "Id";
            colId.Width = 50;
            dataGridView1.Columns.Add(colId);

            DataGridViewTextBoxColumn colTitle = new DataGridViewTextBoxColumn();
            colTitle.HeaderText = "Название";
            colTitle.DataPropertyName = "Title";
            colTitle.Width = 200;
            dataGridView1.Columns.Add(colTitle);

            DataGridViewTextBoxColumn colAuthor = new DataGridViewTextBoxColumn();
            colAuthor.HeaderText = "Автор";
            colAuthor.DataPropertyName = "AuthorName";
            colAuthor.Width = 150;
            dataGridView1.Columns.Add(colAuthor);

            DataGridViewTextBoxColumn colGenre = new DataGridViewTextBoxColumn();
            colGenre.HeaderText = "Жанр";
            colGenre.DataPropertyName = "GenreName";
            colGenre.Width = 150;
            dataGridView1.Columns.Add(colGenre);

            DataGridViewCheckBoxColumn colDiscount = new DataGridViewCheckBoxColumn();
            colDiscount.HeaderText = "Скидка";
            colDiscount.DataPropertyName = "HasDiscount";
            colDiscount.Width = 70;
            dataGridView1.Columns.Add(colDiscount);

            dataGridView1.DataSource = books;
        }
        private MenuStrip menuStripMain;
        private ToolStripMenuItem toolStripMenuItemFile;
        private ToolStripMenuItem toolStripMenuItemNewBook;
        private ToolStripMenuItem toolStripMenuItemEditBook;
        private ToolStripMenuItem toolStripMenuItemRemoveBook;
        private void CreateMenuStrip()
        {
            menuStripMain = new MenuStrip();

            toolStripMenuItemFile = new ToolStripMenuItem("Меню");
            toolStripMenuItemNewBook = new ToolStripMenuItem("Новая книга...");
            toolStripMenuItemEditBook = new ToolStripMenuItem("Редактировать книгу...");
            toolStripMenuItemRemoveBook = new ToolStripMenuItem("Удалить книгу");

            toolStripMenuItemFile.DropDownItems.Add(toolStripMenuItemNewBook);
            toolStripMenuItemFile.DropDownItems.Add(toolStripMenuItemEditBook);
            toolStripMenuItemFile.DropDownItems.Add(toolStripMenuItemRemoveBook);

            menuStripMain.Items.Add(toolStripMenuItemFile);

            Controls.Add(menuStripMain);

            toolStripMenuItemNewBook.Click += NewBook_Click;
            toolStripMenuItemEditBook.Click += EditBook_Click;
            toolStripMenuItemRemoveBook.Click += RemoveBook_Click;
        }

        private void NewBook_Click(object sender, EventArgs e)
        {
            using (var editForm = new EditBookForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(editForm.EditedBook.Title))
                {
                    books.Add(editForm.EditedBook);
                    RefreshDataGridView();
                }
            }
        }

        private void EditBook_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                var index = selectedRow.Index;
                var currentBook = books[index];

                using (var editForm = new EditBookForm(currentBook))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        books[index] = editForm.EditedBook;
                        RefreshDataGridView();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для редактирования.");
            }
        }

        private void RemoveBook_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Вы действительно хотите удалить выбранную книгу?",
                                             "Удаление книги",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var index = dataGridView1.SelectedRows[0].Index;
                    books.RemoveAt(index);
                    RefreshDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления.");
            }
        }

        private void RefreshDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = books;
        }


    }
}

