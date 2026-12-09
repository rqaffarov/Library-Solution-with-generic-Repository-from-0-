using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string sql = @"SELECT l.Id, l.BookId, l.MemberId, l.LoanDate, l.ReturnDate,
                                      b.Title AS BookTitle, m.FullName AS MemberName
                               FROM Loans l
                               INNER JOIN Books b ON l.BookId = b.Id
                               INNER JOIN Members m ON l.MemberId = m.Id";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Loan
                        {
                            Id = (int)r["Id"],
                            BookId = (int)r["BookId"],
                            MemberId = (int)r["MemberId"],
                            LoanDate = (DateTime)r["LoanDate"],
                            ReturnDate = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : (DateTime)r["ReturnDate"],
                            BookTitle = r["BookTitle"].ToString(),
                            MemberName = r["MemberName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Qaytarılmamış kitablar (ReturnDate IS NULL)
        public List<Loan> GetActiveLoans()
        {
            var list = new List<Loan>();
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string sql = @"SELECT l.Id, l.BookId, l.MemberId, l.LoanDate,
                                      b.Title AS BookTitle, m.FullName AS MemberName
                               FROM Loans l
                               INNER JOIN Books b ON l.BookId = b.Id
                               INNER JOIN Members m ON l.MemberId = m.Id
                               WHERE l.ReturnDate IS NULL";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Loan
                        {
                            Id = (int)r["Id"],
                            BookId = (int)r["BookId"],
                            MemberId = (int)r["MemberId"],
                            LoanDate = (DateTime)r["LoanDate"],
                            BookTitle = r["BookTitle"].ToString(),
                            MemberName = r["MemberName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM Loans WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return new Loan
                        {
                            Id = (int)r["Id"],
                            BookId = (int)r["BookId"],
                            MemberId = (int)r["MemberId"],
                            LoanDate = (DateTime)r["LoanDate"],
                            ReturnDate = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : (DateTime)r["ReturnDate"]
                        };
                }
            }
            return null;
        }

        public void Add(Loan entity) // İcarəyə ver (LoanDate = GETDATE())
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("INSERT INTO Loans (BookId, MemberId, LoanDate) VALUES (@BookId, @MemberId, GETDATE())", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity) // Qaytar (ReturnDate = GETDATE())
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("UPDATE Loans SET ReturnDate = GETDATE() WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(DbHelper.ConnectionString))
            {
                var cmd = new SqlCommand("DELETE FROM Loans WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}