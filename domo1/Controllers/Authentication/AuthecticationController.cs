using BAL.Authentication;
using BAL.Model;
using BAL.Services.Admin;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Serialization;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;



namespace domo1.Controllers.Authentication
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
    public class AuthecticationController : ControllerBase
    {
        //private readonly UserManager<ApplicationUsers> userManager;
        //private readonly RoleManager<ApplicationUsers> roleManager;
        private readonly IConfiguration _configuration;
        public readonly MySqlConnection _mySqlConnection;
        public readonly IAdminService _adminService;

        //public AuthecticationController(UserManager<ApplicationUsers> userManager, RoleManager<ApplicationUsers> roleManager, IConfiguration configuration)
        public AuthecticationController(IConfiguration configuration, IAdminService adminService)
        {
            //this.userManager = userManager;
            //this.roleManager = roleManager;
            _configuration = configuration;
            _mySqlConnection = new MySqlConnection(_configuration["ConnectionStrings:MysqlConnection"]);
            _adminService = adminService;
        }
        [HttpPost]
        [Route("Register")]
        [AllowAnonymous]
        public async Task<Response> Resister(ResisterModel request)
        {
            Response response = new Response();
            response.Status = true;
            response.Message = "success";
            try
            {

                if (_mySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    await _mySqlConnection.OpenAsync();
                }

                if (request.password != request.ConfirmPassword)
                {
                    response.Status = false;
                    response.Message = "Password Not Match";
                    return response;
                }

                string SqlQuery = @"INSERT INTO identity_demo.user 
                                    (name, email, password, role,user_ids) Values 
                                    (@name, @email, @password, @role, @user_ids);";

                using (MySqlCommand sqlCommand = new MySqlCommand(SqlQuery, _mySqlConnection))
                {
                    request.user_ids = Guid.NewGuid().ToString();
                    sqlCommand.CommandType = System.Data.CommandType.Text;
                    sqlCommand.CommandTimeout = 180;
                    sqlCommand.Parameters.AddWithValue("@name", request.name);
                    sqlCommand.Parameters.AddWithValue("@email", request.email);
                    sqlCommand.Parameters.AddWithValue("@password", request.password);
                    sqlCommand.Parameters.AddWithValue("@role", request.Role);
                    sqlCommand.Parameters.AddWithValue("@user_ids", request.user_ids);
                    int Status = await sqlCommand.ExecuteNonQueryAsync();
                    if (Status <= 0)
                    {
                        response.Status = false;
                        response.Message = "Register Query Not Executed";
                        return response;
                    }
                }

            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            finally
            {
                await _mySqlConnection.CloseAsync();
                await _mySqlConnection.DisposeAsync();
            }

            return response;












            //var userExist = await userManager.FindByNameAsync(model.name);
            //if(userExist != null)
            //{
            //    //return StatusCode(StatusCode.Status500InternalServerError,new Response { Status="Error",Message="User already exist"});
            //    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User already exist" });
            //}
            //ApplicationUsers user = new ApplicationUsers()
            //{
            //    Email=model.email,
            //    SecurityStamp=Guid.NewGuid().ToString(),
            //    UserName=model.name,
            //};
            //var result=await userManager.CreateAsync(user,model.password);
            //if (!result.Succeeded)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User creation failed" });
            //}
            //return Ok(new Response {  Status="success" ,Message="user created successfully"});
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        public async Task<UserLoginResponse> UserLogin(UserLoginRequest userLogin)
        {
        UserLoginResponse response = new UserLoginResponse();
            try
               {
                if (_mySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    await _mySqlConnection.OpenAsync();
                }
                string sqlQuery = @"select user_id, name, email, password, role, created_on, is_active 
                                  from identity_demo.user
                                  where name=@name AND password=@password";
                using (MySqlCommand sqlCommand = new MySqlCommand(sqlQuery, _mySqlConnection))
                {
                    sqlCommand.CommandType = System.Data.CommandType.Text;
                    sqlCommand.CommandTimeout = 180;
                    sqlCommand.Parameters.AddWithValue("@name", userLogin.name);
                    sqlCommand.Parameters.AddWithValue("@password", userLogin.password);
                    using (DbDataReader dataReader = await sqlCommand.ExecuteReaderAsync())
                    {
                        if (dataReader.HasRows)
                        {
                            await dataReader.ReadAsync();
                            response.Message = "Login Successful";
                            response.data = new UserLoginInformation();
                            response.data.user_id = dataReader["user_id"] != DBNull.Value ? Convert.ToString(dataReader["user_id"]) : string.Empty;
                            response.data.name = dataReader["name"] != DBNull.Value ? Convert.ToString(dataReader["name"]) : string.Empty;
                            response.data.role = dataReader["role"] != DBNull.Value ? Convert.ToString(dataReader["role"]) : string.Empty;

                            response.Token = _adminService.GenerateJwt(response.data.user_id, response.data.name, response.data.role, false);

                            //}
                            //else
                            //{
                            //    response.IsSuccess = false;
                            //    response.Message = "Login Unsuccessful";
                            return response;
                        }
                    }

                }
                //response = await _authentication.UserLogin(request);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }

            finally
            {
                await _mySqlConnection.CloseAsync();
                await _mySqlConnection.DisposeAsync();
            }

            return response;
        }
        [HttpGet]
        [Authorize(Roles = "admin, user")]
        public async Task<GetInformationResponse> GetInformation()
        {
            GetInformationResponse response = new GetInformationResponse();
            response.IsSuccess = true;
            response.Message = "SuccessFul";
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
                            response.getInformation = new List<GetInformation>();
                            while (await dataReader.ReadAsync())
                            {
                                GetInformation data = new GetInformation();

                                data.name = dataReader["name"] != DBNull.Value ? Convert.ToString(dataReader["name"]) : string.Empty;
                                data.email = dataReader["email"] != DBNull.Value ? Convert.ToString(dataReader["email"]) : string.Empty;
                                data.phone = dataReader["phone"] != DBNull.Value ? Convert.ToString(dataReader["phone"]) : string.Empty;
                                data.salary = dataReader["salary"] != DBNull.Value ? Convert.ToString(dataReader["salary"]) : string.Empty;
                                data.gender = dataReader["gender"] != DBNull.Value ? Convert.ToString(dataReader["gender"]) : string.Empty;
                                data.is_active = dataReader["is_active"] != DBNull.Value ? Convert.ToBoolean(dataReader["is_active"]) : false;

                                response.getInformation.Add(data);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            finally
            {
                await _mySqlConnection.CloseAsync();
                await _mySqlConnection.DisposeAsync();
            }

            return response;
        }


        [HttpPost]
        [Route("LogOut")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin, user")]
        public async Task<bool> LogOut()
        {
            GetInformationResponse response = new GetInformationResponse();

            response.IsSuccess = true;
            response.Message = "SuccessFul";
            UserLoginRequest userLogin = new UserLoginRequest();
            var name = "";
            var password = "";
            try
            {
                //HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                //var storedCocie = Request.Cookies.Keys;
                //foreach (var key in storedCocie)
                //{
                //    Response.Cookies.Delete(key);
                //}
                //response.token
                //_adminService.GenerateJwt("", "", "", false);
                //this.UserLogin(UserLogOutResponse logOutResponse){

                //}
                await UserLogin(userLogin);
                response.Token = "";

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            finally
            {
                await _mySqlConnection.CloseAsync();
                await _mySqlConnection.DisposeAsync();
            }
            //return response.Token;

            return true;
        }

    }
}
