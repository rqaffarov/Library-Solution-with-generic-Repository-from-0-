using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LibraryManager
    {
        private readonly IBaseRepository<Author> _authorRepo = new AuthorRepository();
        private readonly IBaseRepository<Book> _bookRepo = new BookRepository();
        private readonly IBaseRepository<Member> _memberRepo = new MemberRepository();
        private readonly LoanRepository _loanRepo = new LoanRepository();

        // Authors
        public List<Author> GetAuthors() => _authorRepo.GetAll();
        public void AddAuthor(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new Exception("Müəllif adı boş ola bilməz!");
            _authorRepo.Add(new Author { FullName = name.Trim() });
        }

        // Books
        public List<Book> GetBooks() => _bookRepo.GetAll();
        public void AddBook(Book b)
        {
            if (string.IsNullOrWhiteSpace(b.Title)) throw new Exception("Kitab adı boş ola bilməz!");
            if (b.PublishYear < 1000 || b.PublishYear > DateTime.Now.Year) throw new Exception("Nəşr ilini düzgün daxil edin!");
            _bookRepo.Add(b);
        }
        public void UpdateBook(Book b) => _bookRepo.Update(b);
        public void DeleteBook(int id) => _bookRepo.Delete(id);

        // Members
        public List<Member> GetMembers() => _memberRepo.GetAll();
        public void AddMember(Member m)
        {
            if (string.IsNullOrWhiteSpace(m.FullName) || string.IsNullOrWhiteSpace(m.Email))
                throw new Exception("Ad və e-poçt boş ola bilməz!");
            _memberRepo.Add(m);
        }

        // Loans
        public List<Loan> GetActiveLoans() => _loanRepo.GetActiveLoans();
        public void BorrowBook(int bookId, int memberId) =>
            _loanRepo.Add(new Loan { BookId = bookId, MemberId = memberId });
        public void ReturnBook(int loanId) =>
            _loanRepo.Update(new Loan { Id = loanId });
    }
}