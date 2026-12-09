using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        public List<Member> GetAll()
        {
            var list = new List<Member>();
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("SELECT Id, FullName, Email FROM Members", conn);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(new Member { Id = (int)r["Id"], FullName = r["FullName"].ToString(), Email = r["Email"].ToString() });
                }
            }
            return list;
        }

        public Member GetById(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("SELECT Id, FullName, Email FROM Members WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return new Member { Id = (int)r["Id"], FullName = r["FullName"].ToString(), Email = r["Email"].ToString() };
                }
            }
            return null;
        }

        public void Add(Member entity)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("INSERT INTO Members (FullName, Email) VALUES (@FullName, @Email)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", entity.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("UPDATE Members SET FullName=@FullName, Email=@Email WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", entity.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("DELETE FROM Members WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}