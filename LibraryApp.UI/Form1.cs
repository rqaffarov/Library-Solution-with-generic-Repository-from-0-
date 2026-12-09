using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.Entities;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private readonly LibraryManager _manager = new LibraryManager();
        private int _selectedBookId = 0;
        private int _selectedLoanId = 0;

        public Form1()
        {
            InitializeComponent();
            this.Load += (s, e) => RefreshAll();

            btnAddBook.Click += BtnAddBook_Click;
            btnUpdateBook.Click += BtnUpdateBook_Click;
            btnDeleteBook.Click += BtnDeleteBook_Click;
            dgvBooks.CellClick += DgvBooks_CellClick;

            btnBorrow.Click += BtnBorrow_Click;
            btnReturn.Click += BtnReturn_Click;
            dgvActiveLoans.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    _selectedLoanId = Convert.ToInt32(dgvActiveLoans.Rows[e.RowIndex].Cells["Id"].Value);
            };

            btnAddMember.Click += BtnAddMember_Click;
        }

        private void RefreshAll()
        {
            var authors = _manager.GetAuthors();
            cmbAuthors.DataSource = authors;
            cmbAuthors.DisplayMember = "FullName";
            cmbAuthors.ValueMember = "Id";

            var books = _manager.GetBooks();
            dgvBooks.DataSource = books;
            if (dgvBooks.Columns["AuthorId"] != null) dgvBooks.Columns["AuthorId"].Visible = false;

            cmbLoanBooks.DataSource = null;
            cmbLoanBooks.DataSource = books;
            cmbLoanBooks.DisplayMember = "Title";
            cmbLoanBooks.ValueMember = "Id";

            var members = _manager.GetMembers();
            dgvMembers.DataSource = members;

            cmbLoanMembers.DataSource = null;
            cmbLoanMembers.DataSource = members;
            cmbLoanMembers.DisplayMember = "FullName";
            cmbLoanMembers.ValueMember = "Id";

            dgvActiveLoans.DataSource = _manager.GetActiveLoans();
            if (dgvActiveLoans.Columns["BookId"] != null) dgvActiveLoans.Columns["BookId"].Visible = false;
            if (dgvActiveLoans.Columns["MemberId"] != null) dgvActiveLoans.Columns["MemberId"].Visible = false;
            if (dgvActiveLoans.Columns["ReturnDate"] != null) dgvActiveLoans.Columns["ReturnDate"].Visible = false;
        }

        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtYear.Text, out int year)) { MessageBox.Show("İli rəqəmlə yazın!"); return; }
                _manager.AddBook(new Book { Title = txtBookTitle.Text, AuthorId = (int)cmbAuthors.SelectedValue, PublishYear = year });
                txtBookTitle.Clear();
                txtYear.Clear();
                RefreshAll();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void DgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvBooks.Rows[e.RowIndex];
            _selectedBookId = Convert.ToInt32(row.Cells["Id"].Value);
            txtBookTitle.Text = row.Cells["Title"].Value.ToString();
            cmbAuthors.SelectedValue = Convert.ToInt32(row.Cells["AuthorId"].Value);
            txtYear.Text = row.Cells["PublishYear"].Value.ToString();
        }

        private void BtnUpdateBook_Click(object sender, EventArgs e)
        {
            if (_selectedBookId == 0) { MessageBox.Show("Cədvəldən kitab seçin!"); return; }
            if (!int.TryParse(txtYear.Text, out int year)) { MessageBox.Show("İli rəqəmlə yazın!"); return; }
            _manager.UpdateBook(new Book { Id = _selectedBookId, Title = txtBookTitle.Text, AuthorId = (int)cmbAuthors.SelectedValue, PublishYear = year });
            _selectedBookId = 0;
            RefreshAll();
        }

        private void BtnDeleteBook_Click(object sender, EventArgs e)
        {
            if (_selectedBookId == 0) { MessageBox.Show("Silmək üçün kitab seçin!"); return; }
            try
            {
                _manager.DeleteBook(_selectedBookId);
                _selectedBookId = 0;
                txtBookTitle.Clear();
                txtYear.Clear();
                RefreshAll();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Bu kitab icarədə olduğu üçün silinə bilməz! (Xəta 547)", "Silmə Xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            _manager.BorrowBook((int)cmbLoanBooks.SelectedValue, (int)cmbLoanMembers.SelectedValue);
            RefreshAll();
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (_selectedLoanId == 0) { MessageBox.Show("Cədvəldən icarə sətri seçin!"); return; }
            _manager.ReturnBook(_selectedLoanId);
            _selectedLoanId = 0;
            RefreshAll();
        }

        private void BtnAddMember_Click(object sender, EventArgs e)
        {
            try
            {
                _manager.AddMember(new Member { FullName = txtMemberName.Text, Email = txtMemberEmail.Text });
                txtMemberName.Clear();
                txtMemberEmail.Clear();
                RefreshAll();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Bu e-poçt artıq mövcuddur!", "Dublikat E-poçt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}