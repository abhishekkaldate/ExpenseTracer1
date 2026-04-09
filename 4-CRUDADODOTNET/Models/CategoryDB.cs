using Microsoft.Data.SqlClient;
using System.Data;

namespace _4_CRUDADODOTNET.Models
{
    public class CategoryDB
    {
        IConfiguration _configuration;
        string _connectionString;

        public CategoryDB(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("B27CRUDDB");
        }
        public List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();

            SqlConnection connection = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("uspGetAll", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if(reader.HasRows)
            {
                while(reader.Read())
                {
                    Category category = new Category()
                    {
                        Id = (int)reader["ID"],
                        Name = (string)reader["Name"],
                        Description = (string)reader["Description"]
                    };
                   categories.Add(category);                    
                }
            }
            connection.Close();
            return categories;
        }

        public Category GetCategoryById(int id)
        {
            Category category = new Category();

            SqlConnection connection = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("uspGetCategoryById", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    category = new Category()
                    {
                        Id = (int)reader["ID"],
                        Name = (string)reader["Name"],
                        Description = (string)reader["Description"]
                    };
                }
            }
            connection.Close();
            return category;
        }

        public bool Create(Category category)
        {
            SqlConnection connection = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("uspCreateCategory", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.Parameters.AddWithValue("@Description", category.Description);

            SqlParameter status = new SqlParameter()
            {
                ParameterName = "@status",
                SqlDbType = SqlDbType.Bit,
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(status);

            connection.Open();

            cmd.ExecuteNonQuery();

            connection.Close();

            return (bool)status.Value;
        }

        public bool Update(Category category)
        {
            SqlConnection connection = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("uspUpdateCategory", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", category.Id);
            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.Parameters.AddWithValue("@Description", category.Description);

            SqlParameter status = new SqlParameter()
            {
                ParameterName = "@status",
                SqlDbType = SqlDbType.Bit,
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(status);

            connection.Open();

            cmd.ExecuteNonQuery();

            connection.Close();

            return (bool)status.Value;
        }

        public bool Delete(int id)
        {
            SqlConnection connection = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("uspDeleteCategory", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            SqlParameter status = new SqlParameter()
            {
                ParameterName = "@status",
                SqlDbType = SqlDbType.Bit,
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(status);

            connection.Open();

            cmd.ExecuteNonQuery();

            connection.Close();

            return (bool)status.Value;
        }
    }
}
