namespace LibraryBookSystem
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnAddBook = new System.Windows.Forms.Button();
            this.btnBorrowBook = new System.Windows.Forms.Button();
            this.btnViewBorrowed = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(40, 40);
            this.btnAddBook.Size = new System.Drawing.Size(150, 40);
            this.btnAddBook.Text = "Add Book";
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // btnBorrowBook
            // 
            this.btnBorrowBook.Location = new System.Drawing.Point(40, 100);
            this.btnBorrowBook.Size = new System.Drawing.Size(150, 40);
            this.btnBorrowBook.Text = "Borrow Book";
            this.btnBorrowBook.Click += new System.EventHandler(this.btnBorrowBook_Click);
            // 
            // btnViewBorrowed
            // 
            this.btnViewBorrowed.Location = new System.Drawing.Point(40, 160);
            this.btnViewBorrowed.Size = new System.Drawing.Size(150, 40);
            this.btnViewBorrowed.Text = "View Borrowed Books";
            this.btnViewBorrowed.Click += new System.EventHandler(this.btnViewBorrowed_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(40, 220);
            this.btnExit.Size = new System.Drawing.Size(150, 40);
            this.btnExit.Text = "Exit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // DashboardForm
            // 
            this.ClientSize = new System.Drawing.Size(250, 300);
            this.Controls.Add(this.btnAddBook);
            this.Controls.Add(this.btnBorrowBook);
            this.Controls.Add(this.btnViewBorrowed);
            this.Controls.Add(this.btnExit);
            this.Name = "DashboardForm";
            this.Text = "Library Dashboard";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnBorrowBook;
        private System.Windows.Forms.Button btnViewBorrowed;
        private System.Windows.Forms.Button btnExit;
    }
}
