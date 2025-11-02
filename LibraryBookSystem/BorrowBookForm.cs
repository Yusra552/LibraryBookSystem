using System;
using System.Linq;
using System.Windows.Forms;

namespace LibraryBookSystem
{
    public partial class BorrowBookForm : Form
    {
        public BorrowBookForm()
        {
            InitializeComponent();
        }

        private void BorrowBookForm_Load(object sender, EventArgs e)
        {
            RefreshBookList();
        }

        private void RefreshBookList()
        {
            lstBooks.Items.Clear();
            foreach (var book in LibraryData.Books.Where(b => b.IsAvailable))
            {
                lstBooks.Items.Add($"{book.Title} by {book.Author}");
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a book to borrow.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedText = lstBooks.SelectedItem.ToString();
            var book = LibraryData.Books.FirstOrDefault(b => $"{b.Title} by {b.Author}" == selectedText);

            if (book != null)
            {
                book.IsAvailable = false;
                MessageBox.Show("Book borrowed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshBookList();
            }
        }
    }
}
