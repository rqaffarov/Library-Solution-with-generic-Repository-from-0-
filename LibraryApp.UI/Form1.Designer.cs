namespace LibraryApp.UI
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabBooks = new System.Windows.Forms.TabPage();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.btnDeleteBook = new System.Windows.Forms.Button();
            this.btnUpdateBook = new System.Windows.Forms.Button();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.cmbAuthors = new System.Windows.Forms.ComboBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.tabLoans = new System.Windows.Forms.TabPage();
            this.lblActiveLoans = new System.Windows.Forms.Label();
            this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.cmbLoanMembers = new System.Windows.Forms.ComboBox();
            this.lblLoanMember = new System.Windows.Forms.Label();
            this.cmbLoanBooks = new System.Windows.Forms.ComboBox();
            this.lblLoanBook = new System.Windows.Forms.Label();
            this.tabMembers = new System.Windows.Forms.TabPage();
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.btnAddMember = new System.Windows.Forms.Button();
            this.txtMemberEmail = new System.Windows.Forms.TextBox();
            this.lblMemberEmail = new System.Windows.Forms.Label();
            this.txtMemberName = new System.Windows.Forms.TextBox();
            this.lblMemberName = new System.Windows.Forms.Label();

            this.tabControl1.SuspendLayout();
            this.tabBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.tabLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
            this.tabMembers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabBooks);
            this.tabControl1.Controls.Add(this.tabLoans);
            this.tabControl1.Controls.Add(this.tabMembers);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(860, 480);
            this.tabControl1.TabIndex = 0;

            // ==================== TAB 1: KİTABLAR ====================
            this.tabBooks.Controls.Add(this.dgvBooks);
            this.tabBooks.Controls.Add(this.btnDeleteBook);
            this.tabBooks.Controls.Add(this.btnUpdateBook);
            this.tabBooks.Controls.Add(this.btnAddBook);
            this.tabBooks.Controls.Add(this.txtYear);
            this.tabBooks.Controls.Add(this.lblYear);
            this.tabBooks.Controls.Add(this.cmbAuthors);
            this.tabBooks.Controls.Add(this.lblAuthor);
            this.tabBooks.Controls.Add(this.txtBookTitle);
            this.tabBooks.Controls.Add(this.lblBookTitle);
            this.tabBooks.Location = new System.Drawing.Point(4, 26);
            this.tabBooks.Name = "tabBooks";
            this.tabBooks.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooks.Size = new System.Drawing.Size(852, 450);
            this.tabBooks.TabIndex = 0;
            this.tabBooks.Text = "Kitablar";
            this.tabBooks.UseVisualStyleBackColor = true;

            this.lblBookTitle.AutoSize = true;
            this.lblBookTitle.Location = new System.Drawing.Point(20, 22);
            this.lblBookTitle.Name = "lblBookTitle";
            this.lblBookTitle.Size = new System.Drawing.Size(70, 17);
            this.lblBookTitle.Text = "Kitabın adı:";

            this.txtBookTitle.Location = new System.Drawing.Point(20, 44);
            this.txtBookTitle.Name = "txtBookTitle";
            this.txtBookTitle.Size = new System.Drawing.Size(240, 25);

            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Location = new System.Drawing.Point(20, 84);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(51, 17);
            this.lblAuthor.Text = "Müəllif:";

            this.cmbAuthors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuthors.FormattingEnabled = true;
            this.cmbAuthors.Location = new System.Drawing.Point(20, 106);
            this.cmbAuthors.Name = "cmbAuthors";
            this.cmbAuthors.Size = new System.Drawing.Size(240, 25);

            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(20, 146);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(56, 17);
            this.lblYear.Text = "Nəşr ili:";

            this.txtYear.Location = new System.Drawing.Point(20, 168);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(240, 25);

            this.btnAddBook.Location = new System.Drawing.Point(20, 215);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(75, 32);
            this.btnAddBook.Text = "Əlavə et";
            this.btnAddBook.UseVisualStyleBackColor = true;

            this.btnUpdateBook.Location = new System.Drawing.Point(102, 215);
            this.btnUpdateBook.Name = "btnUpdateBook";
            this.btnUpdateBook.Size = new System.Drawing.Size(75, 32);
            this.btnUpdateBook.Text = "Yenilə";
            this.btnUpdateBook.UseVisualStyleBackColor = true;

            this.btnDeleteBook.Location = new System.Drawing.Point(185, 215);
            this.btnDeleteBook.Name = "btnDeleteBook";
            this.btnDeleteBook.Size = new System.Drawing.Size(75, 32);
            this.btnDeleteBook.Text = "Sil";
            this.btnDeleteBook.UseVisualStyleBackColor = true;

            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(285, 22);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(545, 405);

            // ==================== TAB 2: İCARƏLƏR ====================
            this.tabLoans.Controls.Add(this.lblActiveLoans);
            this.tabLoans.Controls.Add(this.dgvActiveLoans);
            this.tabLoans.Controls.Add(this.btnReturn);
            this.tabLoans.Controls.Add(this.btnBorrow);
            this.tabLoans.Controls.Add(this.cmbLoanMembers);
            this.tabLoans.Controls.Add(this.lblLoanMember);
            this.tabLoans.Controls.Add(this.cmbLoanBooks);
            this.tabLoans.Controls.Add(this.lblLoanBook);
            this.tabLoans.Location = new System.Drawing.Point(4, 26);
            this.tabLoans.Name = "tabLoans";
            this.tabLoans.Padding = new System.Windows.Forms.Padding(3);
            this.tabLoans.Size = new System.Drawing.Size(852, 450);
            this.tabLoans.TabIndex = 1;
            this.tabLoans.Text = "İcarələr";
            this.tabLoans.UseVisualStyleBackColor = true;

            this.lblLoanBook.AutoSize = true;
            this.lblLoanBook.Location = new System.Drawing.Point(20, 22);
            this.lblLoanBook.Name = "lblLoanBook";
            this.lblLoanBook.Size = new System.Drawing.Size(42, 17);
            this.lblLoanBook.Text = "Kitab:";

            this.cmbLoanBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanBooks.FormattingEnabled = true;
            this.cmbLoanBooks.Location = new System.Drawing.Point(20, 44);
            this.cmbLoanBooks.Name = "cmbLoanBooks";
            this.cmbLoanBooks.Size = new System.Drawing.Size(240, 25);

            this.lblLoanMember.AutoSize = true;
            this.lblLoanMember.Location = new System.Drawing.Point(20, 84);
            this.lblLoanMember.Name = "lblLoanMember";
            this.lblLoanMember.Size = new System.Drawing.Size(37, 17);
            this.lblLoanMember.Text = "Üzv:";

            this.cmbLoanMembers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanMembers.FormattingEnabled = true;
            this.cmbLoanMembers.Location = new System.Drawing.Point(20, 106);
            this.cmbLoanMembers.Name = "cmbLoanMembers";
            this.cmbLoanMembers.Size = new System.Drawing.Size(240, 25);

            this.btnBorrow.Location = new System.Drawing.Point(20, 155);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(115, 34);
            this.btnBorrow.Text = "İcarəyə ver";
            this.btnBorrow.UseVisualStyleBackColor = true;

            this.btnReturn.Location = new System.Drawing.Point(145, 155);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(115, 34);
            this.btnReturn.Text = "Qaytar";
            this.btnReturn.UseVisualStyleBackColor = true;

            this.lblActiveLoans.AutoSize = true;
            this.lblActiveLoans.Location = new System.Drawing.Point(285, 22);
            this.lblActiveLoans.Name = "lblActiveLoans";
            this.lblActiveLoans.Size = new System.Drawing.Size(172, 17);
            this.lblActiveLoans.Text = "Hələ qaytarılmamış kitablar:";

            this.dgvActiveLoans.AllowUserToAddRows = false;
            this.dgvActiveLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActiveLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveLoans.Location = new System.Drawing.Point(285, 44);
            this.dgvActiveLoans.Name = "dgvActiveLoans";
            this.dgvActiveLoans.ReadOnly = true;
            this.dgvActiveLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveLoans.Size = new System.Drawing.Size(545, 383);

            // ==================== TAB 3: ÜZVLƏR ====================
            this.tabMembers.Controls.Add(this.dgvMembers);
            this.tabMembers.Controls.Add(this.btnAddMember);
            this.tabMembers.Controls.Add(this.txtMemberEmail);
            this.tabMembers.Controls.Add(this.lblMemberEmail);
            this.tabMembers.Controls.Add(this.txtMemberName);
            this.tabMembers.Controls.Add(this.lblMemberName);
            this.tabMembers.Location = new System.Drawing.Point(4, 26);
            this.tabMembers.Name = "tabMembers";
            this.tabMembers.Padding = new System.Windows.Forms.Padding(3);
            this.tabMembers.Size = new System.Drawing.Size(852, 450);
            this.tabMembers.TabIndex = 2;
            this.tabMembers.Text = "Üzvlər";
            this.tabMembers.UseVisualStyleBackColor = true;

            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Location = new System.Drawing.Point(20, 22);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(69, 17);
            this.lblMemberName.Text = "Ad Soyad:";

            this.txtMemberName.Location = new System.Drawing.Point(20, 44);
            this.txtMemberName.Name = "txtMemberName";
            this.txtMemberName.Size = new System.Drawing.Size(240, 25);

            this.lblMemberEmail.AutoSize = true;
            this.lblMemberEmail.Location = new System.Drawing.Point(20, 84);
            this.lblMemberEmail.Name = "lblMemberEmail";
            this.lblMemberEmail.Size = new System.Drawing.Size(52, 17);
            this.lblMemberEmail.Text = "E-poçt:";

            this.txtMemberEmail.Location = new System.Drawing.Point(20, 106);
            this.txtMemberEmail.Name = "txtMemberEmail";
            this.txtMemberEmail.Size = new System.Drawing.Size(240, 25);

            this.btnAddMember.Location = new System.Drawing.Point(20, 155);
            this.btnAddMember.Name = "btnAddMember";
            this.btnAddMember.Size = new System.Drawing.Size(240, 34);
            this.btnAddMember.Text = "Üzv əlavə et";
            this.btnAddMember.UseVisualStyleBackColor = true;

            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMembers.Location = new System.Drawing.Point(285, 22);
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.ReadOnly = true;
            this.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.Size = new System.Drawing.Size(545, 405);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 480);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitabxana İdarəetmə Sistemi";

            this.tabControl1.ResumeLayout(false);
            this.tabBooks.ResumeLayout(false);
            this.tabBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.tabLoans.ResumeLayout(false);
            this.tabLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
            this.tabMembers.ResumeLayout(false);
            this.tabMembers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnDeleteBook;
        private System.Windows.Forms.Button btnUpdateBook;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.ComboBox cmbAuthors;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.TabPage tabLoans;
        private System.Windows.Forms.Label lblActiveLoans;
        private System.Windows.Forms.DataGridView dgvActiveLoans;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.ComboBox cmbLoanMembers;
        private System.Windows.Forms.Label lblLoanMember;
        private System.Windows.Forms.ComboBox cmbLoanBooks;
        private System.Windows.Forms.Label lblLoanBook;
        private System.Windows.Forms.TabPage tabMembers;
        private System.Windows.Forms.DataGridView dgvMembers;
        private System.Windows.Forms.Button btnAddMember;
        private System.Windows.Forms.TextBox txtMemberEmail;
        private System.Windows.Forms.Label lblMemberEmail;
        private System.Windows.Forms.TextBox txtMemberName;
        private System.Windows.Forms.Label lblMemberName;
    }
}