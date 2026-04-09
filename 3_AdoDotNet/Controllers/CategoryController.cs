using _3_AdoDotNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace _3_AdoDotNet.Controllers
{
    public class CategoryController : Controller
    {
        IConfiguration _configuration;
        string _connectionString;

        public CategoryController (IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("B27CRUDDB");
        }

        public IActionResult Index()
        {
            List<Create> creatss = new List<Create>(); 

            //string connectionString = "server=.\\sqlexpress;database=B27CRUDDB;integrated security=true;TrustServerCertificate=true;";
            SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            string cmdText = "select id, name, description from Category";
            SqlCommand cmd = new SqlCommand(cmdText, connection);

            SqlDataReader reader = cmd.ExecuteReader();

            if(reader.HasRows){
                while (reader.Read()) { 
                    Create creats = new Create();
                    creats.Id = (int)reader["Id"];
                    creats.Name = (string)reader["Name"];
                    creats.Description = (string)reader["Description"];

                    creatss.Add(creats);
                }
            }

            connection.Close();

            return View(creatss);
        }

        public ViewResult Details(int id)
        {
            Create creatsss = new Create();

            //string connectionString = "server=.\\sqlexpress;database=B27CRUDDB;integrated security=true;TrustServerCertificate=true;";
            SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            string query = $"select id, name, description from Category where id = {id}";
            SqlCommand cmd = new SqlCommand(query, connection);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows) {
                while (reader.Read()) {
                    Create creats = new Create();
                    creats.Id= (int)reader["Id"];
                    creats.Name= reader["Name"].ToString();
                    creats.Description= reader["Description"].ToString();

                    break;
                }

            }
            connection.Close();

            return View(creatsss);
        }

        public ViewResult Create(Category category)
        {
            Create creatsss = new Create();

            string connectionString = "server=.\\sqlexpress;database=B27CRUDDB;integrated security=true;TrustServerCertificate=true;";
            SqlConnection connection
                = new SqlConnection(_connectionString);

            connection.Open();

            string query = $"insert into Category values ('{category.name}','')";
            return View();
        }
    }
}
