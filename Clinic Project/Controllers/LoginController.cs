
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.Data.SqlClient;
////using Microsoft.IdentityModel.Tokens;
////using System.IdentityModel.Tokens.Jwt;
////using System.Security.Claims;
////using System.Text;

////namespace Clinic_Project.Controllers
////{
////    [Route("api/[controller]")]
////    [ApiController]
////    public class LoginController : ControllerBase
////    {
////        private readonly IConfiguration _configuration;

////        private readonly string connectionString =
////            "Data Source=DESKTOP-JE09TUR;Initial Catalog=Clinic Project;Integrated Security=True;Trust Server Certificate=True";

////        public LoginController(IConfiguration configuration)
////        {
////            _configuration = configuration;
////        }

////        [HttpPost("logindata")]
////        public IActionResult LoginData([FromBody] LoginModel model)
////        {
////            using (SqlConnection connection =
////                new SqlConnection(connectionString))
////            {
////                string query = @"
////                    SELECT username, role
////                    FROM Logintbl
////                    WHERE username = @username
////                    AND password = @password";

////                SqlCommand command = new SqlCommand(query, connection);

////                command.Parameters.AddWithValue(
////                    "@username", model.Username);

////                command.Parameters.AddWithValue(
////                    "@password", model.Password);

////                connection.Open();

////                using (SqlDataReader reader = command.ExecuteReader())
////                {
////                    if (reader.Read())
////                    {
////                        string username =
////                            reader["username"].ToString()!;

////                        string role =
////                            reader["role"] == DBNull.Value
////                            ? ""
////                            : reader["role"].ToString()!.Trim();

////                        if (role.Equals("Admin",
////                            StringComparison.OrdinalIgnoreCase))
////                        {
////                            role = "Admin";
////                        }
////                        else if (role.Equals("Customer",
////                            StringComparison.OrdinalIgnoreCase))
////                        {
////                            role = "Customer";
////                        }
////                        else
////                        {
////                            return BadRequest(new
////                            {
////                                success = false,
////                                message = "Invalid User Role"
////                            });
////                        }

////                        // Create JWT Token
////                        var claims = new[]
////                        {
////                            new Claim(ClaimTypes.Name, username),
////                            new Claim(ClaimTypes.Role, role)
////                        };

////                        var key = new SymmetricSecurityKey(
////                            Encoding.UTF8.GetBytes(
////                                _configuration["Jwt:Key"]!)
////                        );

////                        var credentials = new SigningCredentials(
////                            key,
////                            SecurityAlgorithms.HmacSha256
////                        );

////                        var token = new JwtSecurityToken(
////                            issuer: _configuration["Jwt:Issuer"],
////                            audience: _configuration["Jwt:Audience"],
////                            claims: claims,
////                            expires: DateTime.UtcNow.AddMinutes(
////                                Convert.ToDouble(
////                                    _configuration["Jwt:ExpiryMinutes"]
////                                )
////                            ),
////                            signingCredentials: credentials
////                        );

////                        string jwtToken =
////                            new JwtSecurityTokenHandler()
////                            .WriteToken(token);

////                        return Ok(new
////                        {
////                            success = true,
////                            username = username,
////                            role = role,
////                            token = jwtToken,
////                            message = "Login Successful"
////                        });
////                    }
////                }

////                return Unauthorized(new
////                {
////                    success = false,
////                    message = "Invalid Username or Password"
////                });
////            }
////        }
////    }

////    public class LoginModel
////    {
////        public string Username { get; set; } = "";
////        public string Password { get; set; } = "";
////    }
////}




//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//namespace Clinic_Project.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class LoginController : ControllerBase
//    {
//        private readonly IConfiguration _configuration;

//        private readonly string connectionString =
//            "Data Source=DESKTOP-JE09TUR;Initial Catalog=Clinic Project;Integrated Security=True;TrustServerCertificate=True";

//        public LoginController(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        [HttpPost("logindata")]
//        public IActionResult LoginData([FromBody] LoginModel model)
//        {
//            string username = "";
//            string role = "";
//            int? patientId = null;

//            using SqlConnection connection =
//                new SqlConnection(connectionString);

//            connection.Open();

//            // 1. Verify Login
//            string query = @"
//                SELECT username, role
//                FROM Logintbl
//                WHERE username = @username
//                AND password = @password";

//            using (SqlCommand command =
//                new SqlCommand(query, connection))
//            {
//                command.Parameters.AddWithValue(
//                    "@username", model.Username.Trim());

//                command.Parameters.AddWithValue(
//                    "@password", model.Password);

//                using SqlDataReader reader = command.ExecuteReader();

//                if (!reader.Read())
//                {
//                    return Unauthorized(new
//                    {
//                        success = false,
//                        message = "Invalid Username or Password"
//                    });
//                }

//                username = reader["username"].ToString() ?? "";

//                role = reader["role"] == DBNull.Value
//                    ? ""
//                    : reader["role"].ToString()!.Trim();
//            }

//            // 2. Normalize role
//            if (role.Equals("Admin",
//                StringComparison.OrdinalIgnoreCase))
//            {
//                role = "Admin";
//            }
//            else if (role.Equals("Customer",
//                StringComparison.OrdinalIgnoreCase))
//            {
//                role = "Customer";
//            }
//            else
//            {
//                return BadRequest(new
//                {
//                    success = false,
//                    message = "Invalid User Role"
//                });
//            }

//            // 3. Get PatientId for logged-in customer
//            if (role == "Customer")
//            {
//                using SqlCommand patientCommand =
//                    new SqlCommand(
//                        @"SELECT PatientId
//                          FROM PatientTbl
//                          WHERE Username = @username",
//                        connection
//                    );

//                patientCommand.Parameters.AddWithValue(
//                    "@username", username);

//                object result = patientCommand.ExecuteScalar();

//                if (result == null || result == DBNull.Value)
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "Patient record not found."
//                    });
//                }

//                patientId = Convert.ToInt32(result);
//            }

//            // 4. Create Claims
//            List<Claim> claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.Name, username),
//                new Claim(ClaimTypes.Role, role)
//            };

//            if (patientId.HasValue)
//            {
//                claims.Add(
//                    new Claim(
//                        "PatientId",
//                        patientId.Value.ToString()
//                    )
//                );
//            }

//            // 5. JWT
//            var key = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(
//                    _configuration["Jwt:Key"]!
//                )
//            );

//            var credentials = new SigningCredentials(
//                key,
//                SecurityAlgorithms.HmacSha256
//            );

//            var token = new JwtSecurityToken(
//                issuer: _configuration["Jwt:Issuer"],
//                audience: _configuration["Jwt:Audience"],
//                claims: claims,
//                expires: DateTime.UtcNow.AddMinutes(
//                    Convert.ToDouble(
//                        _configuration["Jwt:ExpiryMinutes"]
//                    )
//                ),
//                signingCredentials: credentials
//            );

//            string jwtToken =
//                new JwtSecurityTokenHandler()
//                .WriteToken(token);

//            // 6. Response
//            return Ok(new
//            {
//                success = true,
//                username = username,
//                role = role,
//                patientId = patientId,
//                token = jwtToken,
//                message = "Login Successful"
//            });
//        }
//    }

//    public class LoginModel
//    {
//        public string Username { get; set; } = "";
//        public string Password { get; set; } = "";
//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        private readonly string connectionString =
            "Data Source=DESKTOP-JE09TUR;Initial Catalog=Clinic Project;Integrated Security=True;TrustServerCertificate=True";

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("logindata")]
        public IActionResult LoginData([FromBody] LoginModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Username) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Username and Password are required."
                });
            }

            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query = @"
                SELECT
                    L.username,
                    L.role,
                    P.PatientId,
                    P.FullName
                FROM LoginTbl L
                LEFT JOIN PatientTbl P
                    ON L.username = P.Username
                WHERE L.username = @username
                  AND L.password = @password";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@username", model.Username.Trim());

            command.Parameters.AddWithValue(
                "@password", model.Password);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid Username or Password"
                });
            }

            string username =
                reader["username"].ToString() ?? "";

            string role =
                reader["role"] == DBNull.Value
                ? ""
                : reader["role"].ToString()!.Trim();

            int? patientId = null;
            string fullName = "";

            if (role.Equals("Customer",
                StringComparison.OrdinalIgnoreCase))
            {
                role = "Customer";

                if (reader["PatientId"] == DBNull.Value)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Patient account is not linked with PatientTbl."
                    });
                }

                patientId = Convert.ToInt32(
                    reader["PatientId"]);

                fullName =
                    reader["FullName"] == DBNull.Value
                    ? username
                    : reader["FullName"].ToString()!;
            }
            else if (role.Equals("Admin",
                StringComparison.OrdinalIgnoreCase))
            {
                role = "Admin";
            }
            else
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid User Role"
                });
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            // PatientId is added only for customers.
            if (role == "Customer" && patientId.HasValue)
            {
                claims.Add(
                    new Claim("PatientId",
                    patientId.Value.ToString()));

                claims.Add(
                    new Claim("FullName", fullName));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(
                        _configuration["Jwt:ExpiryMinutes"])),
                signingCredentials: credentials
            );

            string jwtToken =
                new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                success = true,
                username = username,
                role = role,
                patientId = patientId,
                fullName = fullName,
                token = jwtToken,
                message = "Login Successful"
            });
        }
    }

    public class LoginModel
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
