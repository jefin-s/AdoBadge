using AdoBadge.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Reflection.Metadata;

namespace AdoBadge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IConfiguration _config;
        public ValuesController(IConfiguration configuration)
        {
            _config = configuration;

        }
        [HttpGet]
        public IActionResult getdata()
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");
            List<Students> items = new List<Students>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {

                connection.Open();
                SqlCommand command = new SqlCommand("select *from product", connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Students students = new Students();

                    students.Id = Convert.ToInt32(reader["p_id"]);
                    students.Name = reader["p_name"].ToString();
                    students.quantity = Convert.ToInt32(reader["qty"]);
                    items.Add(students);

                }
                return Ok(items);
            }
        }

        [HttpPost]
        public IActionResult postdata(Students stud)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");
            using (SqlConnection s = new SqlConnection(connectionString))
            {
                s.Open();
                string query = "insert into product (p_id,p_name,qty) values(@Id,@Name,@quantity)";
                using (SqlCommand command = new SqlCommand(query, s))
                {
                    command.Parameters.AddWithValue("@Id", stud.Id);
                    command.Parameters.AddWithValue("@Name", stud.Name);
                    command.Parameters.AddWithValue("@quantity", stud.quantity);
                    command.ExecuteNonQuery();
                }
            }
            return Ok("Inserted Successfully");
        }


        [HttpPut("{id}")]

        public IActionResult update(int id, Students ok)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");
            using (SqlConnection s = new SqlConnection(connectionString))
            {
                s.Open();
                string query = "update product set p_name=@name where p_id=@id";
                using (SqlCommand command = new SqlCommand(query, s))
                {
                    command.Parameters.AddWithValue("@Id", ok.Id);
                    command.Parameters.AddWithValue("@Name", ok.Name);
                    command.Parameters.AddWithValue("@quantity", ok.quantity);
                    command.ExecuteNonQuery();
                }
                return Ok("up");
            }
        }
        [HttpDelete("{id}")]

        public IActionResult dl(int id)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");
            using (SqlConnection s = new SqlConnection(connectionString))
            {
                s.Open();
                string query = "delete from  product  where p_id=@id";
                using (SqlCommand command = new SqlCommand(query, s))
                {
                    command.Parameters.AddWithValue("@Id",id);
                   
                    command.ExecuteNonQuery();
                }
                return Ok("dle");
            }
        }
    }
}
