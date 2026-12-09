using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        public List<Author> GetAll()
        {
            var list = new List<Author>();
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("SELECT Id, FullName FROM Authors", conn);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(new Author { Id = (int)r["Id"], FullName = r["FullName"].ToString() });
                }
            }
            return list;
        }

        public Author GetById(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("SELECT Id, FullName FROM Authors WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return new Author { Id = (int)r["Id"], FullName = r["FullName"].ToString() };
                }
            }
            return null;
        }

        public void Add(Author entity)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("INSERT INTO Authors (FullName) VALUES (@FullName)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("UPDATE Authors SET FullName = @FullName WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("DELETE FROM Authors WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}