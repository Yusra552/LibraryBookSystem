namespace LibraryBookSystem
{
    partial class ViewBorrowedBooksForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvBorrowedBooks = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowedBooks)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvBorrowedBooks
            // 
            this.dgvBorrowedBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBorrowedBooks.Location = new System.Drawing.Point(30, 60);
            this.dgvBorrowedBooks.Size = new System.Drawing.Size(350, 220);
            this.dgvBorrowedBooks.ReadOnly = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Text = "Borrowed Books:";
            // 
            // ViewBorrowedBooksForm
            // 
            this.ClientSize = new System.Drawing.Size(420, 320);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvBorrowedBooks);
            this.Name = "ViewBorrowedBooksForm";
            this.Text = "Borrowed Books List";
            this.Load += new System.EventHandler(this.ViewBorrowedBooksForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowedBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvBorrowedBooks;
        private System.Windows.Forms.Label lblTitle;
    }
}
