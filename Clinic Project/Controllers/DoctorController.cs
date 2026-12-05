using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly string connectionString =
            "Data Source=DESKTOP-JE09TUR;Initial Catalog=\"Clinic Project\";Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        [HttpGet("getdata")]
        public IActionResult GetData()
        {
            try
            {
                using SqlConnection con = new SqlConnection(connectionString);

                SqlCommand command = new SqlCommand(
                    "SELECT doctorid, doctorname, doctordepartment FROM doctortbl",
                    con
                );

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                List<Details> detailsList = new List<Details>();

                foreach (DataRow row in dt.Rows)
                {
                    detailsList.Add(new Details
                    {
                        id = Convert.ToString(row["doctorid"]) ?? "",
                        name = Convert.ToString(row["doctorname"]) ?? "",
                        department = Convert.ToString(row["doctordepartment"]) ?? ""
                    });
                }

                return Ok(detailsList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message
                });
            }
        }
    }

    public class Details
    {
        public string id { get; set; } = "";
        public string name { get; set; } = "";
        public string department { get; set; } = "";
    }
}