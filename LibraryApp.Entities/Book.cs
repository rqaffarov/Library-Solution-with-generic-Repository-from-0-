namespace LibraryApp.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int PublishYear { get; set; }
        public string AuthorName { get; set; } // JOIN nəticəsini cədvəldə göstərmək üçün
    }
}