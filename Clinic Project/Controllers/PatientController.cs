
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public PatientController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString("DefaultConnection")!;

        // GET: api/Patient/getdata
        [HttpGet("getdata")]
        public IActionResult GetData()
            {
            List<object> patients = new List<object>();

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT
                            PatientId,
                            FullName,
                            Phone,
                            Email,
                            Gender,
                            Age,
                            Address,
                            CreatedAt
                        FROM dbo.PatientTbl
                        ORDER BY PatientId DESC";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                patients.Add(new
                                {
                                    patientId = reader["PatientId"],
                                    fullName = reader["FullName"],
                                    phone = reader["Phone"] == DBNull.Value
                                        ? null : reader["Phone"].ToString(),
                                    email = reader["Email"] == DBNull.Value
                                        ? null : reader["Email"].ToString(),
                                    gender = reader["Gender"] == DBNull.Value
                                        ? null : reader["Gender"].ToString(),
                                    age = reader["Age"] == DBNull.Value
                                        ? (int?)null
                                        : Convert.ToInt32(reader["Age"]),
                                    address = reader["Address"] == DBNull.Value
                                        ? null : reader["Address"].ToString(),
                                    createdAt = reader["CreatedAt"] == DBNull.Value
                                        ? null : reader["CreatedAt"]
                                });
                            }
                        }
                    }
                }

                return Ok(patients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to fetch patients",
                    error = ex.Message
                });
            }
        }

        // GET: api/Patient/1
        [HttpGet("{id:int}")]
        public IActionResult GetPatientById(int id)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT *
                        FROM dbo.PatientTbl
                        WHERE PatientId = @PatientId";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@PatientId",
                            SqlDbType.Int).Value = id;

                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                return NotFound(new
                                {
                                    message = "Patient not found"
                                });
                            }

                            return Ok(new
                            {
                                patientId = reader["PatientId"],
                                fullName = reader["FullName"],
                                phone = reader["Phone"],
                                email = reader["Email"],
                                gender = reader["Gender"],
                                age = reader["Age"],
                                address = reader["Address"],
                                createdAt = reader["CreatedAt"]
                            });
                        }
                    }
                }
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
}
