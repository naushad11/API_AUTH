using BAL.Services.Admin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using System.Data;
using System.Threading.Tasks;
using System;
using MySql.Data.MySqlClient;
using BAL.Model;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;

namespace domo1.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        public readonly MySqlConnection _mySqlConnection;
        private readonly IConfiguration _configuration;
        private readonly IAdminService _adminService;
        public AdminController(IConfiguration configuration, IAdminService adminService)
        {
            _configuration = configuration;
            _mySqlConnection = new MySqlConnection(_configuration["ConnectionStrings:MysqlConnection"]);
            _adminService = adminService;
        }
        [HttpGet("GetAllBookingDetails")]
        public IActionResult GetAllBookingDetails()
        {
            return Ok(_adminService.GetAllBookingDetails());
        }
        [HttpGet("getalltrial1")]
        public IActionResult getalltrial()
        {
            return Ok(_adminService.GetAllTrial());
        }
        //[AllowAnonymous]
        //[Authorize(Roles = "admin")]
        [HttpGet("GetAllTrial")]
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
    }
}
