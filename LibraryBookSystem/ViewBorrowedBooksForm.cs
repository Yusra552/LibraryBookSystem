using System;
using System.Linq;
using System.Windows.Forms;

namespace LibraryBookSystem
{
    public partial class ViewBorrowedBooksForm : Form
    {
        public ViewBorrowedBooksForm()
        {
            InitializeComponent();
        }

        private void ViewBorrowedBooksForm_Load(object sender, EventArgs e)
        {
            dgvBorrowedBooks.DataSource = null;
            var borrowedList = LibraryData.Books
                .Where(b => !b.IsAvailable)
                .Select(b => new { b.Title, b.Author })
                .ToList();

            dgvBorrowedBooks.DataSource = borrowedList;
        }
    }
}
