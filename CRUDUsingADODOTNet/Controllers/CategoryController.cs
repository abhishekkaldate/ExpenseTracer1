using CRUDUsingADODOTNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace CRUDUsingADODOTNet.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            List<Category> categories = new List<Category>();
            string connectionString = "server=.\\sqlexpress;database=B27CRUDDB;integrated security=true;TrustServerCertificate=true";

            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            string cmdText = "select id, Name, Description from Categoryy";
            SqlCommand cmd = new SqlCommand(cmdText, connection);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Category category = new Category();
                    category.id = (int)reader["Id"];
                    category.name = (string)reader["Name"];
                    category.description = (string)reader["Description"];

                    categories.Add(category);
                }
            }

            connection.Close();

            return View(categories);
        }

        public ViewResult Details(int id)
        {
            Category category = new Category();

            string connectionString = "server=.\\sqlexpress;database=B27CRUDDB;integrated security=true;TrustServerCertificate=true";

            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string query = $"select id, Name, Description from Categoryy where id = {id}";

            SqlCommand cmd = new SqlCommand(query, connection);

            SqlDataReader reader = cmd.ExecuteReader();

            if(reader.HasRows)
            {
                while(reader.Read())
                {
                    
                    category.id = (int)reader["id"];
                    category.name = reader["name"].ToString();
                    category.description = reader["description"].ToString();

                    break;
                }
            }
            connection.Close();

            return View(category);
        }
    }
}
