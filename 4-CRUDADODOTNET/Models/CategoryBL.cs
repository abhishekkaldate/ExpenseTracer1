namespace _4_CRUDADODOTNET.Models
{
    public class CategoryBL
    {
        IConfiguration _configuration;

        public CategoryBL(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public List<Category> GetAll()
        {
            CategoryDB db = new CategoryDB(_configuration);
            return db.GetAll();
        }
    }
}
