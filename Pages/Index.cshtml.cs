using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace learningapp.Pages;

public class IndexModel : PageModel
{
     public List<Course> Courses=new List<Course>();
    private readonly ILogger<IndexModel> _logger;
    private IConfiguration _configuration;
    public IndexModel(ILogger<IndexModel> logger,IConfiguration configuration)
    {
        _logger = logger;
        _configuration=configuration;
    }

   public void OnGet()
{
    string connectionString = _configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING")!;

    Console.WriteLine("Connection String: " + connectionString);

    using (var sqlConnection = new SqlConnection(connectionString))
    {
        sqlConnection.Open();

        using (var sqlCommand = new SqlCommand("SELECT CourseID, CourseName, Rating FROM Course;", sqlConnection))
        using (var reader = sqlCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                Courses.Add(new Course
                {
                    CourseID = Convert.ToInt32(reader["CourseID"]),
                    CourseName = reader["CourseName"].ToString(),
                    Rating = Convert.ToDecimal(reader["Rating"])
                });
            }
        }
    }
}
}
