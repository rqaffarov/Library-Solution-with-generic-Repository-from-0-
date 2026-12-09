using System;

namespace LibraryApp.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // JOIN nəticələri üçün köməkçi sahələr
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
    }
}