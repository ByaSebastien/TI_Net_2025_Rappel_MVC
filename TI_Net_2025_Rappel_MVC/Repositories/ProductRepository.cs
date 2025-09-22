using Microsoft.Data.SqlClient;
using TI_Net_2025_Rappel_MVC.Models.Entities;

namespace TI_Net_2025_Rappel_MVC.Repositories
{
    public class ProductRepository
    {
        private readonly string _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=Product_Db;Trusted_Connection=True;";

        public List<Product> GetAll()
        {
            using(SqlConnection connection = new SqlConnection(_connectionString))
            using(SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT * 
                                        FROM PRODUCT";

                connection.Open();

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    List<Product> products = [];

                    while (reader.Read())
                    {
                        Product p = MapProduct(reader);
                        products.Add(p);
                    }

                    return products;
                }
            }
        }

        public Product? GetById(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT * 
                                        FROM PRODUCT
                                        WHERE Id = @id";

                command.Parameters.AddWithValue("@id", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {

                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapProduct(reader);
                }
            }
        }

        public void Insert(Product p)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT INTO Product(Name,Description,Price)
                                        VALUES(@name,@description,@price)";

                command.Parameters.AddWithValue("@name",p.Name);
                command.Parameters.AddWithValue("@description",p.Description is null ? DBNull.Value : p.Description);
                command.Parameters.AddWithValue("@price",p.Price);

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }

        public bool ExistByName(string name)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT COUNT(*)
                                        FROM PRODUCT 
                                        WHERE Name = @name";

                command.Parameters.AddWithValue("@name", name);

                connection.Open();

                int count = (int) command.ExecuteScalar();

                connection.Close();

                return count > 0;
            }
        }

        private Product MapProduct(SqlDataReader reader)
        {
            return new Product()
            {
                Id = (int)reader["Id"],
                Name = (string)reader["Name"],
                Description = reader["Description"] == DBNull.Value ? null : (string)reader["Description"],
                Price = (decimal)reader["Price"],
            };
        }
    }
}
