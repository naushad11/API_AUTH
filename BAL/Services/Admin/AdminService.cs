using BAL.Configurations;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MySql.Data.MySqlClient;
using BAL.Model;
using BAL.Authentication;
using System.Data.Common;


using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using MySqlConnection = MySql.Data.MySqlClient.MySqlConnection;
using MySqlCommand = MySql.Data.MySqlClient.MySqlCommand;

//using System.Data.Common;
//using MySql.Data.MySqlClient;

namespace BAL.Services.Admin
{
    public class AdminService : AppDbContext, IAdminService
    {
        public readonly MySqlConnection _mySqlConnection;
        private readonly IConfiguration _configuration;
        public AdminService(IConfiguration configuration)
        {
            _configuration = configuration;
            _mySqlConnection = new MySqlConnection(_configuration["ConnectionStrings:MysqlConnection"]);
        }
        public async Task<object> GetAllBookingDetails()
        {
            try
            {
                OpenContext();
                _sqlCommand.Clear_CommandParameter();
                var query = "select * from booking_details;";
                var allBookingsDT = await _sqlCommand.Select_TableSet(query, CommandType.Text);

                return allBookingsDT;
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CloseContext();
            }
        }
        //[Route("Login")]
        //[AllowAnonymous]
        public string GenerateJwt(string UserId, string Email, string Role ,bool LogOut)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //claim is used to add identity to JWT token
            var claims = new[] {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sid, UserId),
                new Claim(JwtRegisteredClaimNames.Email, Email),
                new Claim(ClaimTypes.Role,Role),
                new Claim("Date", DateTime.Now.ToString()),
            };

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
              _configuration["Jwt:Audiance"],
              claims,    //null original value
              expires: DateTime.Now.AddMinutes(120),

              //notBefore:
              signingCredentials: credentials);

            string Data = new JwtSecurityTokenHandler().WriteToken(token); //return access token 
            return Data;
            if (LogOut == true)
            {
                Data ="";
            }
        }

        public async Task<UserDetails> GetAllTrial()
        {
            //object response=new object();
            UserDetails user = new UserDetails();
            //MyObject myObject = new MyObject();
            try
            {
                if (_mySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    await _mySqlConnection.OpenAsync();
                }

                string SqlQuery = @"SELECT * FROM identity_demo.user_details";
                using (MySqlCommand sqlCommand = new MySqlCommand(SqlQuery, _mySqlConnection))
                {
                    sqlCommand.CommandType = System.Data.CommandType.Text;
                    sqlCommand.CommandTimeout = 180;
                    using (DbDataReader dataReader = await sqlCommand.ExecuteReaderAsync())
                    {
                        if (dataReader.HasRows)
                        {
                            //response.getInformation = new List<GetInformation>();
                            while (await dataReader.ReadAsync())
                            {
                                GetInformation data = new GetInformation();

                                //data.name = dataReader["name"] != DBNull.Value ? Convert.ToString(dataReader["name"]) : string.Empty;
                                //data.email = dataReader["email"] != DBNull.Value ? Convert.ToString(dataReader["email"]) : string.Empty;
                                //data.phone = dataReader["phone"] != DBNull.Value ? Convert.ToString(dataReader["phone"]) : string.Empty;
                                //data.salary = dataReader["salary"] != DBNull.Value ? Convert.ToString(dataReader["salary"]) : string.Empty;
                                //data.gender = dataReader["gender"] != DBNull.Value ? Convert.ToString(dataReader["gender"]) : string.Empty;
                                //data.is_active = dataReader["is_active"] != DBNull.Value ? Convert.ToBoolean(dataReader["is_active"]) : false;

                                //response.getInformation.Add(data);
                            }
                        }
                        //if (dataReader.HasRows)
                        //{
                        //    var response = await _sqlCommand.Select_Table($"select * from user_details",CommandType.Text);

                        //    //response.getInformation = new List<GetInformation>();
                        //    //while (await dataReader.ReadAsync())
                        //    //{
                        //    //    GetInformation data = new GetInformation();

                        //    //    data.name = dataReader["name"] != DBNull.Value ? Convert.ToString(dataReader["name"]) : string.Empty;
                        //    //    data.email = dataReader["email"] != DBNull.Value ? Convert.ToString(dataReader["email"]) : string.Empty;
                        //    //    data.phone = dataReader["phone"] != DBNull.Value ? Convert.ToString(dataReader["phone"]) : string.Empty;
                        //    //    data.salary = dataReader["salary"] != DBNull.Value ? Convert.ToString(dataReader["salary"]) : string.Empty;
                        //    //    data.gender = dataReader["gender"] != DBNull.Value ? Convert.ToString(dataReader["gender"]) : string.Empty;
                        //    //    data.is_active = dataReader["is_active"] != DBNull.Value ? Convert.ToBoolean(dataReader["is_active"]) : false;

                        //    //    response.getInformation.Add(data);
                        //    //}
                        //}
                    }
                }

            }
            catch (Exception ex)
            {
                //response.IsSuccess = false;
                //response.Message = ex.Message;
                throw ex;
            }
            finally
            {
                await _mySqlConnection.CloseAsync();
                await _mySqlConnection.DisposeAsync();
            }

            return user;
        }
    }
}
