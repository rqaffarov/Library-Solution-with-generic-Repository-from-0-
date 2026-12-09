using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string sql = @"SELECT b.Id, b.Title, b.AuthorId, b.PublishYear, a.FullName AS AuthorName
                               FROM Books b
                               INNER JOIN Authors a ON b.AuthorId = a.Id";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Book
                        {
                            Id = (int)r["Id"],
                            Title = r["Title"].ToString(),
                            AuthorId = (int)r["AuthorId"],
                            PublishYear = (int)r["PublishYear"],
                            AuthorName = r["AuthorName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("SELECT Id, Title, AuthorId, PublishYear FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return new Book
                        {
                            Id = (int)r["Id"],
                            Title = r["Title"].ToString(),
                            AuthorId = (int)r["AuthorId"],
                            PublishYear = (int)r["PublishYear"]
                        };
                }
            }
            return null;
        }

        public void Add(Book entity)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("INSERT INTO Books (Title, AuthorId, PublishYear) VALUES (@Title, @AuthorId, @Year)", conn);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@Year", entity.PublishYear);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("UPDATE Books SET Title=@Title, AuthorId=@AuthorId, PublishYear=@Year WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@Year", entity.PublishYear);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("DELETE FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}