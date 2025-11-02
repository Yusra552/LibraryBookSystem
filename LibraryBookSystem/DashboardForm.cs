using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryBookSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            btnAddBook.BackColor = Color.CornflowerBlue;
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddBookForm addForm = new AddBookForm();
            addForm.ShowDialog();
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            BorrowBookForm borrowForm = new BorrowBookForm();
            borrowForm.ShowDialog();
        }

        private void btnViewBorrowed_Click(object sender, EventArgs e)
        {
            ViewBorrowedBooksForm viewForm = new ViewBorrowedBooksForm();
            viewForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
