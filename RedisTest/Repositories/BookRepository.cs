using Oracle.ManagedDataAccess.Client;
using RedisTest.Models;

namespace RedisTest.Repositories
{
    public class BookRepository
    {
        private readonly string _connectionString;
        public BookRepository(string connectionString) => _connectionString = connectionString;

        public List<Book> GetAllBooks()
        {
            var books = new List<Book>();
            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            string query = "SELECT * FROM BOOK";
            using var cmd = new OracleCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                books.Add(new Book
                {
                    Id = reader["ID"] != DBNull.Value ? Convert.ToInt32(reader["ID"]) : 0,
                    Name = reader["NAME"] != DBNull.Value ? reader["NAME"].ToString() ?? "" : "",
                    Description = reader["DESCRIPTION"] != DBNull.Value ? reader["DESCRIPTION"].ToString() ?? "" : "",
                    Price = reader["PRICE"] != DBNull.Value ? Convert.ToDouble(reader["PRICE"]) : 0.0,
                    Stock = reader["STOCK"] != DBNull.Value ? Convert.ToInt32(reader["STOCK"]) : 0,
                    Author = reader["AUTHOR"] != DBNull.Value ? reader["AUTHOR"].ToString() ?? "" : "",
                    IsActive = reader["ISACTIVE"] != DBNull.Value ? Convert.ToBoolean(reader["ISACTIVE"]) : true,
                    CreatedDate = reader["CREATEDDATE"] != DBNull.Value ? Convert.ToDateTime(reader["CREATEDDATE"]) : DateTime.Now,
                    UpdatedDate = reader["UPDATEDDATE"] != DBNull.Value ? Convert.ToDateTime(reader["UPDATEDDATE"]) : DateTime.Now
                });
            }

            return books;
        }
    }
}
