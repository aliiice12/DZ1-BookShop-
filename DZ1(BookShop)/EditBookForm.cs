using System;
using System.Windows.Forms;

namespace DZ1_BookShop_
{
    public partial class EditBookForm : Form
    {
        private TextBox textBoxTitle;
        private ComboBox comboBoxAuthor;
        private ComboBox comboBoxGenre;
        private CheckBox checkBoxDiscount;
        private Button buttonSave;

        public Book EditedBook { get; set; }

        public EditBookForm()
        {
            InitializeComponent();
            CreateComponents();
        }

        private void CreateComponents()
        {
            textBoxTitle = new TextBox();
            comboBoxAuthor = new ComboBox();
            comboBoxGenre = new ComboBox();
            checkBoxDiscount = new CheckBox();
            buttonSave = new Button();
        }
            
        public EditBookForm(Book existingBook)
        {
            InitializeComponent();
            EditedBook = existingBook;
            textBoxTitle.Text = existingBook.Title;
            comboBoxAuthor.SelectedValue = existingBook.AuthorId.ToString();
            comboBoxGenre.SelectedValue = existingBook.GenreId.ToString();
            checkBoxDiscount.Checked = existingBook.HasDiscount;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxTitle.Text))
            {
                EditedBook.Title = textBoxTitle.Text.Trim();
                EditedBook.AuthorId = Convert.ToInt32(comboBoxAuthor.SelectedValue);
                EditedBook.GenreId = Convert.ToInt32(comboBoxGenre.SelectedValue);
                EditedBook.HasDiscount = checkBoxDiscount.Checked;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Необходимо ввести название книги.");
            }
        }

        private void EditBookForm_Load(object sender, EventArgs e)
        {

        }
    }
}
