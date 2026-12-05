
//////using Microsoft.AspNetCore.Mvc;
//////using Microsoft.Data.SqlClient;
//////using System.Data;

//////namespace Clinic_Project.Controllers
//////{
//////    [Route("api/[controller]")]
//////    [ApiController]
//////    public class AppointmentController : ControllerBase
//////    {
//////        private readonly IConfiguration _configuration;

//////        public AppointmentController(IConfiguration configuration)
//////        {
//////            _configuration = configuration;
//////        }

//////        private string ConnectionString =>
//////            _configuration.GetConnectionString("DefaultConnection")!;

//////        // GET: api/Appointment/getdata
//////        [HttpGet("getdata")]
//////        public IActionResult GetData()
//////        {
//////            List<object> appointments = new List<object>();

//////            try
//////            {
//////                using (SqlConnection con =
//////                    new SqlConnection(ConnectionString))
//////                {
//////                    string query = @"
//////                        SELECT
//////                            A.AppointmentId,
//////                            A.PatientId,
//////                            P.FullName AS PatientName,
//////                            A.DoctorId,
//////                            D.doctorname AS DoctorName,
//////                            D.doctordepartment AS Department,
//////                            A.AppointmentDate,
//////                            A.AppointmentTime,
//////                            A.Status,
//////                            A.Reason,
//////                            A.CreatedAt
//////                        FROM dbo.AppointmentTbl A

//////                        INNER JOIN dbo.PatientTbl P
//////                            ON A.PatientId = P.PatientId

//////                        INNER JOIN dbo.doctorTbl D
//////                            ON A.DoctorId = D.doctorid

//////                        ORDER BY A.AppointmentId DESC";

//////                    using (SqlCommand cmd =
//////                        new SqlCommand(query, con))
//////                    {
//////                        con.Open();

//////                        using (SqlDataReader reader =
//////                            cmd.ExecuteReader())
//////                        {
//////                            while (reader.Read())
//////                            {
//////                                appointments.Add(new
//////                                {
//////                                    appointmentId =
//////                                        reader["AppointmentId"],

//////                                    patientId =
//////                                        reader["PatientId"],

//////                                    patientName =
//////                                        reader["PatientName"].ToString(),

//////                                    doctorId =
//////                                        reader["DoctorId"].ToString(),

//////                                    doctorName =
//////                                        reader["DoctorName"].ToString(),

//////                                    department =
//////                                        reader["Department"].ToString(),

//////                                    appointmentDate =
//////                                        Convert.ToDateTime(
//////                                            reader["AppointmentDate"]
//////                                        ).ToString("yyyy-MM-dd"),

//////                                    appointmentTime =
//////                                        reader["AppointmentTime"].ToString(),

//////                                    status =
//////                                        reader["Status"].ToString(),

//////                                    reason =
//////                                        reader["Reason"] == DBNull.Value
//////                                            ? null
//////                                            : reader["Reason"].ToString(),

//////                                    createdAt =
//////                                        reader["CreatedAt"] == DBNull.Value
//////                                            ? null
//////                                            : reader["CreatedAt"]
//////                                });
//////                            }
//////                        }
//////                    }
//////                }

//////                return Ok(appointments);
//////            }
//////            catch (Exception ex)
//////            {
//////                return StatusCode(500, new
//////                {
//////                    message = "Unable to fetch appointments",
//////                    error = ex.Message
//////                });
//////            }
//////        }

//////        // GET: api/Appointment/1
//////        //[HttpGet("{id:int}")]
//////        //public IActionResult GetAppointmentById(int id)
//////        //{
//////        //    try
//////        //    {
//////        //        using (SqlConnection con =
//////        //            new SqlConnection(ConnectionString))
//////        //        {
//////        //            string query = @"
//////        //                SELECT
//////        //                    A.AppointmentId,
//////        //                    A.PatientId,
//////        //                    P.FullName AS PatientName,
//////        //                    A.DoctorId,
//////        //                    D.doctorname AS DoctorName,
//////        //                    D.doctordepartment AS Department,
//////        //                    A.AppointmentDate,
//////        //                    A.AppointmentTime,
//////        //                    A.Status,
//////        //                    A.Reason
//////        //                FROM dbo.AppointmentTbl A
//////        //                INNER JOIN dbo.PatientTbl P
//////        //                    ON A.PatientId = P.PatientId
//////        //                INNER JOIN dbo.doctorTbl D
//////        //                    ON A.DoctorId = D.doctorid
//////        //                WHERE A.AppointmentId = @Id";

//////        //            using (SqlCommand cmd =
//////        //                new SqlCommand(query, con))
//////        //            {
//////        //                cmd.Parameters.Add("@Id",
//////        //                    SqlDbType.Int).Value = id;

//////        //                con.Open();

//////        //                using (SqlDataReader reader =
//////        //                    cmd.ExecuteReader())
//////        //                {
//////        //                    if (!reader.Read())
//////        //                    {
//////        //                        return NotFound(new
//////        //                        {
//////        //                            message = "Appointment not found"
//////        //                        });
//////        //                    }

//////        //                    return Ok(new
//////        //                    {
//////        //                        appointmentId = reader["AppointmentId"],
//////        //                        patientId = reader["PatientId"],
//////        //                        patientName = reader["PatientName"],
//////        //                        doctorId = reader["DoctorId"],
//////        //                        doctorName = reader["DoctorName"],
//////        //                        department = reader["Department"],
//////        //                        appointmentDate = Convert.ToDateTime(
//////        //                            reader["AppointmentDate"]
//////        //                        ).ToString("yyyy-MM-dd"),
//////        //                        appointmentTime = reader["AppointmentTime"].ToString(),
//////        //                        status = reader["Status"],
//////        //                        reason = reader["Reason"]
//////        //                    });
//////        //                }
//////        //            }
//////        //        }
//////        //    }
//////        //    catch (Exception ex)
//////        //    {
//////        //        return StatusCode(500, new
//////        //        {
//////        //            message = ex.Message
//////        //        });
//////        //    }
//////        //}


//////        [HttpGet("patient/{patientId}")]
//////        public IActionResult GetPatientAppointments(int patientId)
//////        {
//////            string connectionString =
//////                "Data Source=DESKTOP-JE09TUR;Initial Catalog=\"Clinic Project\";Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

//////            using SqlConnection con = new SqlConnection(connectionString);

//////            string query = @"
//////        SELECT
//////            a.AppointmentId,
//////            a.PatientId,
//////            p.FullName AS PatientName,
//////            a.DoctorId,
//////            d.doctorname AS DoctorName,
//////            d.doctordepartment AS Department,
//////            a.AppointmentDate,
//////            a.AppointmentTime,
//////            a.Status,
//////            a.Reason
//////        FROM AppointmentTbl a
//////        INNER JOIN PatientTbl p
//////            ON a.PatientId = p.PatientId
//////        INNER JOIN doctortbl d
//////            ON a.DoctorId = d.doctorid
//////        WHERE a.PatientId = @PatientId
//////        ORDER BY a.AppointmentDate DESC, a.AppointmentTime DESC";

//////            using SqlCommand cmd = new SqlCommand(query, con);

//////            cmd.Parameters.AddWithValue("@PatientId", patientId);

//////            SqlDataAdapter adapter = new SqlDataAdapter(cmd);

//////            DataTable dt = new DataTable();

//////            adapter.Fill(dt);

//////            List<object> appointments = new List<object>();

//////            foreach (DataRow row in dt.Rows)
//////            {
//////                appointments.Add(new
//////                {
//////                    appointmentId = row["AppointmentId"],
//////                    patientId = row["PatientId"],
//////                    patientName = row["PatientName"],
//////                    doctorId = row["DoctorId"],
//////                    doctorName = row["DoctorName"],
//////                    department = row["Department"],
//////                    appointmentDate = Convert.ToDateTime(row["AppointmentDate"]).ToString("yyyy-MM-dd"),
//////                    appointmentTime = row["AppointmentTime"].ToString(),
//////                    status = row["Status"].ToString(),
//////                    reason = row["Reason"] == DBNull.Value
//////                        ? ""
//////                        : row["Reason"].ToString()
//////                });
//////            }

//////            return Ok(appointments);
//////        }
//////    }
//////}



////using Microsoft.AspNetCore.Mvc;
////using Microsoft.AspNetCore.Authorization;
////using Microsoft.Data.SqlClient;
////using System.Data;
////using System.Security.Claims;

////namespace Clinic_Project.Controllers
////{
////    [Route("api/[controller]")]
////    [ApiController]
////    [Authorize(Roles = "Customer")]
////    public class AppointmentController : ControllerBase
////    {
////        private readonly string connectionString =
////            "Data Source=DESKTOP-JE09TUR;Initial Catalog=\"Clinic Project\";Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

////        // =========================================
////        // GET: api/Appointment/my
////        // GET ONLY CURRENT CUSTOMER APPOINTMENTS
////        // =========================================

////        [HttpGet("my")]
////        public IActionResult GetMyAppointments()
////        {
////            try
////            {
////                string patientClaim =
////                    User.FindFirst("PatientId")?.Value ?? "";

////                if (!int.TryParse(patientClaim, out int patientId))
////                {
////                    return Unauthorized(new
////                    {
////                        success = false,
////                        message = "PatientId not found in token."
////                    });
////                }

////                using SqlConnection con =
////                    new SqlConnection(connectionString);

////                string query = @"
////                    SELECT
////                        a.AppointmentId,
////                        a.PatientId,
////                        p.FullName AS PatientName,
////                        a.DoctorId,
////                        d.doctorname AS DoctorName,
////                        d.doctordepartment AS Department,
////                        a.AppointmentDate,
////                        a.AppointmentTime,
////                        a.Status,
////                        a.Reason
////                    FROM AppointmentTbl a
////                    INNER JOIN PatientTbl p
////                        ON a.PatientId = p.PatientId
////                    INNER JOIN doctortbl d
////                        ON a.DoctorId = d.doctorid
////                    WHERE a.PatientId = @PatientId
////                    ORDER BY a.AppointmentDate DESC,
////                             a.AppointmentTime DESC";

////                using SqlCommand cmd =
////                    new SqlCommand(query, con);

////                cmd.Parameters.Add(
////                    "@PatientId",
////                    SqlDbType.Int
////                ).Value = patientId;

////                SqlDataAdapter adapter =
////                    new SqlDataAdapter(cmd);

////                DataTable dt = new DataTable();

////                adapter.Fill(dt);

////                List<object> appointments =
////                    new List<object>();

////                foreach (DataRow row in dt.Rows)
////                {
////                    appointments.Add(new
////                    {
////                        appointmentId =
////                            Convert.ToInt32(row["AppointmentId"]),

////                        patientId =
////                            Convert.ToInt32(row["PatientId"]),

////                        patientName =
////                            row["PatientName"].ToString(),

////                        doctorId =
////                            row["DoctorId"].ToString(),

////                        doctorName =
////                            row["DoctorName"].ToString(),

////                        department =
////                            row["Department"].ToString(),

////                        appointmentDate =
////                            Convert.ToDateTime(
////                                row["AppointmentDate"]
////                            ).ToString("yyyy-MM-dd"),

////                        appointmentTime =
////                            row["AppointmentTime"].ToString(),

////                        status =
////                            row["Status"].ToString(),

////                        reason =
////                            row["Reason"] == DBNull.Value
////                                ? ""
////                                : row["Reason"].ToString()
////                    });
////                }

////                return Ok(appointments);
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, new
////                {
////                    success = false,
////                    message = ex.Message
////                });
////            }
////        }


////        // =========================================
////        // POST: api/Appointment/book
////        // BOOK APPOINTMENT FOR CURRENT CUSTOMER
////        // =========================================

////        [HttpPost("book")]
////        public IActionResult BookAppointment(
////            [FromBody] AppointmentModel model)
////        {
////            try
////            {
////                string patientClaim =
////                    User.FindFirst("PatientId")?.Value ?? "";

////                if (!int.TryParse(patientClaim, out int patientId))
////                {
////                    return Unauthorized(new
////                    {
////                        success = false,
////                        message = "PatientId not found in token."
////                    });
////                }

////                if (string.IsNullOrWhiteSpace(model.DoctorId))
////                {
////                    return BadRequest(new
////                    {
////                        success = false,
////                        message = "Doctor is required."
////                    });
////                }

////                if (string.IsNullOrWhiteSpace(model.Reason))
////                {
////                    return BadRequest(new
////                    {
////                        success = false,
////                        message = "Reason is required."
////                    });
////                }

////                using SqlConnection con =
////                    new SqlConnection(connectionString);

////                con.Open();

////                // Verify doctor exists

////                string doctorQuery = @"
////                    SELECT COUNT(*)
////                    FROM doctortbl
////                    WHERE doctorid = @DoctorId";

////                using SqlCommand doctorCmd =
////                    new SqlCommand(doctorQuery, con);

////                doctorCmd.Parameters.Add(
////                    "@DoctorId",
////                    SqlDbType.VarChar,
////                    50
////                ).Value = model.DoctorId;

////                int doctorExists =
////                    Convert.ToInt32(
////                        doctorCmd.ExecuteScalar()
////                    );

////                if (doctorExists == 0)
////                {
////                    return BadRequest(new
////                    {
////                        success = false,
////                        message = "Doctor not found."
////                    });
////                }

////                // Insert appointment

////                string insertQuery = @"
////                    INSERT INTO AppointmentTbl
////                    (
////                        PatientId,
////                        DoctorId,
////                        AppointmentDate,
////                        AppointmentTime,
////                        Status,
////                        Reason
////                    )
////                    VALUES
////                    (
////                        @PatientId,
////                        @DoctorId,
////                        @AppointmentDate,
////                        @AppointmentTime,
////                        'Pending',
////                        @Reason
////                    );

////                    SELECT SCOPE_IDENTITY();";

////                using SqlCommand insertCmd =
////                    new SqlCommand(insertQuery, con);

////                insertCmd.Parameters.Add(
////                    "@PatientId",
////                    SqlDbType.Int
////                ).Value = patientId;

////                insertCmd.Parameters.Add(
////                    "@DoctorId",
////                    SqlDbType.VarChar,
////                    50
////                ).Value = model.DoctorId;

////                insertCmd.Parameters.Add(
////                    "@AppointmentDate",
////                    SqlDbType.Date
////                ).Value = model.AppointmentDate.Date;

////                insertCmd.Parameters.Add(
////                    "@AppointmentTime",
////                    SqlDbType.Time
////                ).Value = model.AppointmentTime;

////                insertCmd.Parameters.Add(
////                    "@Reason",
////                    SqlDbType.NVarChar,
////                    250
////                ).Value = model.Reason;

////                int appointmentId =
////                    Convert.ToInt32(
////                        insertCmd.ExecuteScalar()
////                    );

////                return Ok(new
////                {
////                    success = true,
////                    appointmentId = appointmentId,
////                    patientId = patientId,
////                    message = "Appointment booked successfully."
////                });
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, new
////                {
////                    success = false,
////                    message = ex.Message
////                });
////            }
////        }
////    }


////    // =========================================
////    // REQUEST MODEL
////    // =========================================

////    public class AppointmentModel
////    {
////        public string DoctorId { get; set; } = "";

////        public DateTime AppointmentDate { get; set; }

////        public TimeSpan AppointmentTime { get; set; }

////        public string Reason { get; set; } = "";
////    }
////}



//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using System.Security.Claims;

//namespace Clinic_Project.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize(Roles = "Customer")]
//    public class AppointmentController : ControllerBase
//    {
//        private readonly string connectionString =
//            "Data Source=DESKTOP-JE09TUR;Initial Catalog=Clinic Project;Integrated Security=True;TrustServerCertificate=True";

//        [HttpPost("book")]
//        public IActionResult BookAppointment(
//            [FromBody] AppointmentModel model)
//        {
//            if (model == null)
//            {
//                return BadRequest(new
//                {
//                    message = "Invalid appointment data."
//                });
//            }

//            // Get PatientId from JWT
//            string? patientIdClaim =
//                User.FindFirst("PatientId")?.Value;

//            if (string.IsNullOrEmpty(patientIdClaim) ||
//                !int.TryParse(patientIdClaim, out int patientId))
//            {
//                return Unauthorized(new
//                {
//                    message = "Patient ID not found in token."
//                });
//            }

//            if (string.IsNullOrWhiteSpace(model.DoctorId))
//            {
//                return BadRequest(new
//                {
//                    message = "Doctor is required."
//                });
//            }

//            if (string.IsNullOrWhiteSpace(model.Reason))
//            {
//                return BadRequest(new
//                {
//                    message = "Reason is required."
//                });
//            }

//            if (model.AppointmentDate.Date <
//                DateTime.Today)
//            {
//                return BadRequest(new
//                {
//                    message = "Appointment date cannot be in the past."
//                });
//            }

//            using SqlConnection connection =
//                new SqlConnection(connectionString);

//            string query = @"
//                INSERT INTO AppointmentTbl
//                (
//                    PatientId,
//                    DoctorId,
//                    AppointmentDate,
//                    AppointmentTime,
//                    Status,
//                    Reason,
//                    CreatedAt
//                )
//                VALUES
//                (
//                    @PatientId,
//                    @DoctorId,
//                    @AppointmentDate,
//                    @AppointmentTime,
//                    @Status,
//                    @Reason,
//                    GETDATE()
//                );

//                SELECT CAST(SCOPE_IDENTITY() AS INT);";

//            using SqlCommand command =
//                new SqlCommand(query, connection);

//            command.Parameters.AddWithValue(
//                "@PatientId", patientId);

//            command.Parameters.AddWithValue(
//                "@DoctorId", model.DoctorId);

//            command.Parameters.AddWithValue(
//                "@AppointmentDate", model.AppointmentDate.Date);

//            command.Parameters.AddWithValue(
//                "@AppointmentTime", model.AppointmentTime);

//            command.Parameters.AddWithValue(
//                "@Status", "Pending");

//            command.Parameters.AddWithValue(
//                "@Reason", model.Reason.Trim());

//            connection.Open();

//            int appointmentId =
//                Convert.ToInt32(command.ExecuteScalar());

//            return Ok(new
//            {
//                success = true,
//                appointmentId = appointmentId,
//                patientId = patientId,
//                doctorId = model.DoctorId,
//                appointmentDate = model.AppointmentDate,
//                appointmentTime = model.AppointmentTime,
//                status = "Pending",
//                reason = model.Reason,
//                message = "Appointment booked successfully."
//            });
//        }
//        [HttpGet("my")]
//        public IActionResult GetMyAppointments()
//        {
//            string? patientIdClaim = User.FindFirst("PatientId")?.Value;

//            if (string.IsNullOrEmpty(patientIdClaim) ||
//                !int.TryParse(patientIdClaim, out int patientId))
//            {
//                return Unauthorized(new
//                {
//                    message = "Patient ID not found in token."
//                });
//            }

//            using SqlConnection connection =
//                new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            A.AppointmentId,
//            A.PatientId,
//            A.DoctorId,
//            D.doctorname AS DoctorName,
//            D.doctordepartment AS Department,
//            A.AppointmentDate,
//            A.AppointmentTime,
//            A.Status,
//            A.Reason,
//            A.CreatedAt
//        FROM AppointmentTbl A
//        LEFT JOIN doctortbl D
//            ON A.DoctorId = D.doctorid
//        WHERE A.PatientId = @PatientId
//        ORDER BY A.AppointmentDate DESC, A.AppointmentTime DESC";

//            using SqlCommand command = new SqlCommand(query, connection);

//            command.Parameters.AddWithValue("@PatientId", patientId);

//            connection.Open();

//            using SqlDataReader reader = command.ExecuteReader();

//            List<object> appointments = new List<object>();

//            while (reader.Read())
//            {
//                appointments.Add(new
//                {
//                    appointmentId = reader["AppointmentId"],
//                    patientId = reader["PatientId"],
//                    doctorId = reader["DoctorId"],
//                    doctorName = reader["DoctorName"] == DBNull.Value
//                        ? ""
//                        : reader["DoctorName"].ToString(),
//                    department = reader["Department"] == DBNull.Value
//                        ? ""
//                        : reader["Department"].ToString(),
//                    appointmentDate = reader["AppointmentDate"],
//                    appointmentTime = reader["AppointmentTime"],
//                    status = reader["Status"],
//                    reason = reader["Reason"] == DBNull.Value
//                        ? ""
//                        : reader["Reason"].ToString(),
//                    createdAt = reader["CreatedAt"]
//                });
//            }

//            return Ok(appointments);
//        }
//    }

//    public class AppointmentModel
//    {
//        public string DoctorId { get; set; } = "";

//        public DateTime AppointmentDate { get; set; }

//        public TimeSpan AppointmentTime { get; set; }

//        public string Reason { get; set; } = "";
//    }
//}



using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly string connectionString =
            "Data Source=DESKTOP-JE09TUR;Initial Catalog=Clinic Project;Integrated Security=True;TrustServerCertificate=True";

        // ==========================================
        // ADMIN: GET ALL APPOINTMENTS
        // GET: api/Appointment/getdata
        // ==========================================

        [HttpGet("getdata")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetData()
        {
            try
            {
                List<object> appointments = new List<object>();

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        A.AppointmentId,
                        A.PatientId,
                        P.FullName AS PatientName,
                        A.DoctorId,
                        D.doctorname AS DoctorName,
                        D.doctordepartment AS Department,
                        A.AppointmentDate,
                        A.AppointmentTime,
                        A.Status,
                        A.Reason,
                        A.CreatedAt
                    FROM dbo.AppointmentTbl A
                    INNER JOIN dbo.PatientTbl P
                        ON A.PatientId = P.PatientId
                    INNER JOIN dbo.doctorTbl D
                        ON A.DoctorId = D.doctorid
                    ORDER BY A.AppointmentId DESC";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                con.Open();

                using SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    appointments.Add(new
                    {
                        appointmentId = reader["AppointmentId"],
                        patientId = reader["PatientId"],
                        patientName = reader["PatientName"]?.ToString(),
                        doctorId = reader["DoctorId"]?.ToString(),
                        doctorName = reader["DoctorName"]?.ToString(),
                        department = reader["Department"]?.ToString(),

                        appointmentDate =
                            Convert.ToDateTime(
                                reader["AppointmentDate"]
                            ).ToString("yyyy-MM-dd"),

                        appointmentTime =
                            reader["AppointmentTime"].ToString(),

                        status = reader["Status"]?.ToString(),

                        reason = reader["Reason"] == DBNull.Value
                            ? ""
                            : reader["Reason"].ToString(),

                        createdAt = reader["CreatedAt"] == DBNull.Value
                            ? null
                            : reader["CreatedAt"]
                    });
                }

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch appointments.",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // CUSTOMER: BOOK APPOINTMENT
        // POST: api/Appointment/book
        // ==========================================

        [HttpPost("book")]
        [Authorize(Roles = "Customer")]
        public IActionResult BookAppointment(
            [FromBody] AppointmentModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        message = "Invalid appointment data."
                    });
                }

                string? patientClaim =
                    User.FindFirst("PatientId")?.Value;

                if (!int.TryParse(patientClaim, out int patientId))
                {
                    return Unauthorized(new
                    {
                        message = "Patient ID not found in token."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.DoctorId))
                {
                    return BadRequest(new
                    {
                        message = "Doctor is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.Reason))
                {
                    return BadRequest(new
                    {
                        message = "Reason is required."
                    });
                }

                if (model.AppointmentDate.Date < DateTime.Today)
                {
                    return BadRequest(new
                    {
                        message = "Appointment date cannot be in the past."
                    });
                }

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    INSERT INTO AppointmentTbl
                    (
                        PatientId,
                        DoctorId,
                        AppointmentDate,
                        AppointmentTime,
                        Status,
                        Reason,
                        CreatedAt
                    )
                    VALUES
                    (
                        @PatientId,
                        @DoctorId,
                        @AppointmentDate,
                        @AppointmentTime,
                        @Status,
                        @Reason,
                        GETDATE()
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add("@PatientId", SqlDbType.Int)
                    .Value = patientId;

                cmd.Parameters.AddWithValue(
                    "@DoctorId", model.DoctorId);

                cmd.Parameters.Add("@AppointmentDate", SqlDbType.Date)
                    .Value = model.AppointmentDate.Date;

                cmd.Parameters.Add("@AppointmentTime", SqlDbType.Time)
                    .Value = model.AppointmentTime;

                cmd.Parameters.AddWithValue("@Status", "Pending");

                cmd.Parameters.AddWithValue(
                    "@Reason", model.Reason.Trim());

                con.Open();

                int appointmentId =
                    Convert.ToInt32(cmd.ExecuteScalar());

                return Ok(new
                {
                    success = true,
                    appointmentId = appointmentId,
                    patientId = patientId,
                    doctorId = model.DoctorId,
                    appointmentDate = model.AppointmentDate,
                    appointmentTime = model.AppointmentTime,
                    status = "Pending",
                    reason = model.Reason,
                    message = "Appointment booked successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // ==========================================
        // CUSTOMER: GET ONLY OWN APPOINTMENTS
        // GET: api/Appointment/my
        // ==========================================

        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetMyAppointments()
        {
            try
            {
                string? patientClaim =
                    User.FindFirst("PatientId")?.Value;

                if (!int.TryParse(patientClaim, out int patientId))
                {
                    return Unauthorized(new
                    {
                        message = "Patient ID not found in token."
                    });
                }

                List<object> appointments = new List<object>();

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        A.AppointmentId,
                        A.PatientId,
                        A.DoctorId,
                        D.doctorname AS DoctorName,
                        D.doctordepartment AS Department,
                        A.AppointmentDate,
                        A.AppointmentTime,
                        A.Status,
                        A.Reason,
                        A.CreatedAt
                    FROM AppointmentTbl A
                    LEFT JOIN doctortbl D
                        ON A.DoctorId = D.doctorid
                    WHERE A.PatientId = @PatientId
                    ORDER BY A.AppointmentDate DESC,
                             A.AppointmentTime DESC";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add("@PatientId", SqlDbType.Int)
                    .Value = patientId;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    appointments.Add(new
                    {
                        appointmentId = reader["AppointmentId"],
                        patientId = reader["PatientId"],
                        doctorId = reader["DoctorId"],

                        doctorName = reader["DoctorName"] == DBNull.Value
                            ? ""
                            : reader["DoctorName"].ToString(),

                        department = reader["Department"] == DBNull.Value
                            ? ""
                            : reader["Department"].ToString(),

                        appointmentDate = Convert.ToDateTime(
                            reader["AppointmentDate"]
                        ).ToString("yyyy-MM-dd"),

                        appointmentTime =
                            reader["AppointmentTime"].ToString(),

                        status = reader["Status"]?.ToString(),

                        reason = reader["Reason"] == DBNull.Value
                            ? ""
                            : reader["Reason"].ToString(),

                        createdAt = reader["CreatedAt"]
                    });
                }

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }

    // ==========================================
    // APPOINTMENT MODEL
    // ==========================================

    public class AppointmentModel
    {
        public string DoctorId { get; set; } = "";

        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }

        public string Reason { get; set; } = "";
    }
}
