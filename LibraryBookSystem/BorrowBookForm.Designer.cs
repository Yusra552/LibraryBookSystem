namespace LibraryBookSystem
{
    partial class BorrowBookForm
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
            this.lstBooks = new System.Windows.Forms.ListBox();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstBooks
            // 
            this.lstBooks.Location = new System.Drawing.Point(30, 50);
            this.lstBooks.Size = new System.Drawing.Size(300, 200);
            // 
            // btnBorrow
            // 
            this.btnBorrow.Location = new System.Drawing.Point(120, 270);
            this.btnBorrow.Size = new System.Drawing.Size(120, 35);
            this.btnBorrow.Text = "Borrow";
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Text = "Available Books:";
            // 
            // BorrowBookForm
            // 
            this.ClientSize = new System.Drawing.Size(370, 340);
            this.Controls.Add(this.lstBooks);
            this.Controls.Add(this.btnBorrow);
            this.Controls.Add(this.lblTitle);
            this.Name = "BorrowBookForm";
            this.Text = "Borrow Book";
            this.Load += new System.EventHandler(this.BorrowBookForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox lstBooks;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Label lblTitle;
    }
}
