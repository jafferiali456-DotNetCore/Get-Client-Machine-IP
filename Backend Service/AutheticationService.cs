using AmrozeService.Classes;
using AmrozeService.Controllers;
using AmrozeService.Models;
using DataAccess;
using MicroserviesWebApplication.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MySqlX.XDevAPI;
using Newtonsoft.Json;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace AmrozeService.Classes
{
    public class AuthenticationService
    {
        private readonly IHttpContextAccessor _httpContextAccessors;
        private readonly IConfiguration _configuration;
        private readonly ActiveDirectoryService _adService;
        private readonly ILogger<AuthenticationService> _logger;
        clsDataAccessLayer objDataAccess = new clsDataAccessLayer();
        public AuthenticationService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ActiveDirectoryService adService, ILogger<AuthenticationService> logger)
        {
             _httpContextAccessors = httpContextAccessor;
            _configuration = configuration;
            _adService = adService;
            _logger = logger;
        }

        // SQL Server Authentication (example)


        public async Task<string> FormFuncion(int Id)
        {
            //  bool bRt = false;
            var jsResult = "";
            try
            {

                DataTable dt = null;
                try
                {
                    string strQry = "[dbo].[FormsAction]";
                    SqlParamData[] objParams = new SqlParamData[2];

                    objParams[0] = new SqlParamData("@Id", Id, SqlDbType.BigInt, 100, ParameterDirection.Input);
                    dt = objDataAccess.ExecuteStoredProcedureAndReturnDataTable(strQry, objParams);
                    jsResult = new clsFunctions().ConvertDataTableToJson(dt);
                    return jsResult;

                }
                catch (Exception exp)
                {
                    //clsLogicErrorHandler objErr = new clsLogicErrorHandler();
                    //objErr.LogErrors(exp);
                    jsResult = "exception";
                }
                finally
                {
                    objDataAccess.CloseDataBase();
                    dt.Dispose();
                }
            }
            catch
            { }
            return "";

            //  return loginid == "sqlUser" && password == "sqlPassword"; // Simulated check
        }
        public async Task<string> SqlLogin(string loginid, string password,string BranchCode,string IPAddress)
        {
            //  bool bRt = false;
            clsDataAccessLayer objDataAccess = null;
            var jsResult = "";

            try
            {
                _logger.LogInformation("Login attempt started | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                objDataAccess = new clsDataAccessLayer();
                bool invalidCount = CountInvalidAttempts(IPAddress);
                if (!invalidCount)
                {
                    _logger.LogWarning("Blocked IP tried login | IP: {IP}", IPAddress);

                    return Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        Status = "Blocked",
                        Message = "Your IP has been temporarily blocked due to multiple invalid login attempts."
                    });
                }

                DataTable dt = null;
                try
                {
                    string strQry = "[dbo].[SP_VerifyLoginCredentials]";
                    SqlParamData[] objParams = new SqlParamData[3];

                    objParams[0] = new SqlParamData("@LoginID", loginid, SqlDbType.VarChar, 100, ParameterDirection.Input);
                    objParams[1] = new SqlParamData("@Password", password, SqlDbType.VarChar, 100, ParameterDirection.Input);
                    objParams[2] = new SqlParamData("@BranchCode", BranchCode, SqlDbType.VarChar, 100, ParameterDirection.Input);

                    _logger.LogInformation("Executing SP: SP_VerifyLoginCredentials | LoginID: {LoginID}", loginid);

                    dt = objDataAccess.ExecuteStoredProcedureAndReturnDataTable(strQry, objParams);
                    if (dt.Rows.Count > 0)
                    {
                        //       deleteinvalidattempts();
                        _logger.LogInformation("Login SUCCESS | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                        InsertIP(loginid,IPAddress);

                        jsResult = new clsFunctions().ConvertDataTableToJson(dt);
                        return jsResult;
                    }
                    else
                    {
                        _logger.LogWarning("Login FAILED | Invalid credentials | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                        InsertInvalidIP(loginid,IPAddress);
                        
                        return Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            Status = "Invalid",
                            //Message = leftAttempts > 0
                            //? $"Invalid credentials. You have {leftAttempts} attempt(s) left."
                            //: "You have reached the maximum number of invalid attempts. Please try again later."
                        });
                    }
                    

                }
                catch (Exception exp)
                {
                    
                    _logger.LogError(exp, "Exception during login | LoginID: {LoginID}", loginid);

                    jsResult = JsonConvert.SerializeObject(new { Status = "Error", Message = exp.Message });
                    jsResult = "exception";
                }
                finally
                {
                    objDataAccess.CloseDataBase();
                    dt.Dispose();

                    _logger.LogInformation("DB connection closed | LoginID: {LoginID}", loginid);

                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Critical error in SqlLogin | LoginID: {LoginID}", loginid);
            }
        
            return "";

            //  return loginid == "sqlUser" && password == "sqlPassword"; // Simulated check
        }


        public async Task<string> GetLoginTypeFromDb(string loginid,string IPAddress)
        {
            //  bool bRt = false;
            var jsResult = "";
            clsDataAccessLayer objDataAccess = null;
            try
            {
                _logger.LogInformation("Login attempt started in clsUser | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                
                DataTable dt = null;
                try
                {

                    objDataAccess = new clsDataAccessLayer();
                    string strQry = "[dbo].[GetUserAuthenticationType]";
                    SqlParamData[] objParams = objParams = new SqlParamData[1];
                    objParams[0] = new SqlParamData("@LoginID", loginid, SqlDbType.VarChar, 100, ParameterDirection.Input);

                    _logger.LogInformation("Executing SP in GetLoginTypeFromDb: SP_VerifyLoginCredentials | LoginID: {LoginID}", loginid);

                    dt = objDataAccess.ExecuteStoredProcedureAndReturnDataTable(strQry, objParams);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        // 🔥 Assume column name = LoginType (SQL / LDAP)
                        var loginType = dt.Rows[0]["AuthenticationType"]?.ToString();

                        _logger.LogInformation("LoginType found: {LoginType}", loginType);

                        return loginType; // ✅ RETURN STRING
                    }
                }
                catch (Exception exp)
                {
                    
                    _logger.LogError(exp, "Exception during login in GetLoginTypeFromDb | LoginID: {LoginID}", loginid);
                    jsResult = JsonConvert.SerializeObject(new { Status = "Error", Message = exp.Message });
                    jsResult = "exception";
                }
                finally
                {
                    objDataAccess.CloseDataBase();
                    dt.Dispose();

                    _logger.LogInformation("DB connection closed in GetLoginTypeFromDb | LoginID: {LoginID}", loginid);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Critical error in clsUser | LoginID: {LoginID}", loginid);
            }
            return "";

            
        }

        public async Task<string> clsUser(string loginid, string BranchCode, string IPAddress,string Password)
        {
            //  bool bRt = false;
            var jsResult = "";
            clsDataAccessLayer objDataAccess = null;
            try
            {
                objDataAccess = new clsDataAccessLayer();
                _logger.LogInformation("Login attempt started in clsUser | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                bool invalidCount = CountInvalidAttempts(IPAddress);
                if (!invalidCount)
                {
                    _logger.LogWarning("Blocked IP tried login in clsUser | IP: {IP}", IPAddress);

                    return Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        Status = "Blocked",
                        Message = "Your IP has been temporarily blocked due to multiple invalid login attempts."
                    });
                }

                DataTable dt = null;
                try
                {

                    string strQry = "";
                    SqlParamData[] objParams = null;
                    if (loginid == "admin")
                    {
                        strQry = "[dbo].[SP_VerifyLoginCredentials]";
                        objParams = new SqlParamData[3];
                        objParams[0] = new SqlParamData("@LoginID", loginid, SqlDbType.VarChar, 100, ParameterDirection.Input);
                        objParams[1] = new SqlParamData("@Password", Password, SqlDbType.VarChar, 100, ParameterDirection.Input);
                        objParams[2] = new SqlParamData("@BranchCode", BranchCode, SqlDbType.VarChar, 100, ParameterDirection.Input);

                    }
                    else
                    {
                        strQry = "[dbo].[SP_VerifyLoginCredentialsANDActiveDirectory]";
                        objParams = new SqlParamData[2];
                        objParams[0] = new SqlParamData("@LoginID", loginid, SqlDbType.VarChar, 100, ParameterDirection.Input);
                        objParams[1] = new SqlParamData("@BranchCode", BranchCode, SqlDbType.VarChar, 100, ParameterDirection.Input);
                    }
                        
                    

                    

                    _logger.LogInformation("Executing SP in clsUser: SP_VerifyLoginCredentials | LoginID: {LoginID}", loginid);

                    dt = objDataAccess.ExecuteStoredProcedureAndReturnDataTable(strQry, objParams);
                    if (dt.Rows.Count > 0)
                    {
                        //       deleteinvalidattempts();
                        _logger.LogInformation("Login SUCCESS in clsUser | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                        InsertIP(loginid, IPAddress);

                        jsResult = new clsFunctions().ConvertDataTableToJson(dt);
                        return jsResult;
                    }
                    else
                    {
                        _logger.LogWarning("Login FAILED in clsUser | Invalid credentials | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                        InsertInvalidIP(loginid, IPAddress);
                        //int leftAttempts = 3 - (invalidCount + 1);
                        return Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            Status = "Invalid",
                            //Message = leftAttempts > 0
                            //? $"Invalid credentials. You have {leftAttempts} attempt(s) left."
                            //: "You have reached the maximum number of invalid attempts. Please try again later."
                        });
                    }


                }
                catch (Exception exp)
                {
                    //clsLogicErrorHandler objErr = new clsLogicErrorHandler();
                    //objErr.LogErrors(exp);
                    _logger.LogError(exp, "Exception during login in clsUser | LoginID: {LoginID}", loginid);


                    jsResult = JsonConvert.SerializeObject(new { Status = "Error", Message = exp.Message });
                    jsResult = "exception";
                }
                finally
                {
                    objDataAccess.CloseDataBase();
                    dt.Dispose();

                    _logger.LogInformation("DB connection closed in clsUser | LoginID: {LoginID}", loginid);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Critical error in clsUser | LoginID: {LoginID}", loginid);
            }
            return "";

            //  return loginid == "sqlUser" && password == "sqlPassword"; // Simulated check
        }

        // LDAP Authentication (example)
        public async Task<string> LdapLogin(string loginid, string password, string BranchCode, string IPAddress)
        {
            clsDataAccessLayer objDataAccess = null;
            try
            {
                _logger.LogInformation("LDAP login attempt started | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                objDataAccess = new clsDataAccessLayer();
                // 🔒 Check IP Block
                bool invalidCount = CountInvalidAttempts(IPAddress);
                if (!invalidCount)
                {
                    _logger.LogWarning("Blocked IP tried LDAP login | IP: {IP}", IPAddress);

                    return JsonConvert.SerializeObject(new
                    {
                        Status = "Blocked",
                        Message = "Your IP has been temporarily blocked due to multiple invalid login attempts."
                    });
                }

                // ============================
                // 🔥 ADMIN → SQL LOGIN
                // ============================
                if (loginid.ToLower() == "admin")
                {
                    _logger.LogInformation("Admin login via SQL (bypass LDAP) | LoginID: {LoginID}", loginid);

                    return await clsUser(loginid, BranchCode, IPAddress, password);
                }

                // ============================
                // 🔥 NORMAL USER → AD LOGIN
                // ============================
                bool isADUser = ADLogin(loginid, password);

                if (isADUser)
                {
                    _logger.LogInformation("AD authentication SUCCESS | LoginID: {LoginID}", loginid);

                    InsertIP(loginid, IPAddress); // ✅ success IP log

                    var jsonResult = await clsUser(loginid, BranchCode, IPAddress, password);

                    return jsonResult;
                }
                else
                {
                    _logger.LogWarning("AD authentication FAILED | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);

                    InsertInvalidIP(loginid, IPAddress); // ❗ track invalid attempt

                    return JsonConvert.SerializeObject(new
                    {
                        Status = "Invalid",
                        Message = "Invalid username or password."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during LDAP login | LoginID: {LoginID}", loginid);

                return JsonConvert.SerializeObject(new
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }


        public bool ADLogin(string loginid, string password)
        {
            try
            {
                _logger.LogInformation("AD authentication started | LoginID: {LoginID}", loginid);

                bool result = _adService.Authenticate(loginid, password);

                if (result)
                {
                    _logger.LogInformation("AD authentication SUCCESS | LoginID: {LoginID}", loginid);
                }
                else
                {
                    _logger.LogWarning("AD authentication FAILED | LoginID: {LoginID}", loginid);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in ADLogin | LoginID: {LoginID}", loginid);
                return false;
            }
        }

        public static class ConfigHelper
        {
            public static IConfiguration? Configuration { get; set; }
        }
        


        public string LocalIPAddress()
        {
            IPHostEntry host;
            string localIP = "";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }
            return localIP;
        }
        public void InsertIP(string loginid,string IPAddress)
        {
            clsDataAccessLayer objDataAccess = null; 

            try
            {
                
                // Insert into IpAddress Table

                string clientIP = IPAddress ?? "UNKNOWN";
                string loginidSafe = loginid ?? "UNKNOWN";


                objDataAccess = new clsDataAccessLayer();

                _logger.LogInformation("InsertIP started | LoginID: {LoginID} | IP: {IP}", loginidSafe, clientIP);

                string strQry = "[dbo].[SP_InsertIP]";
                SqlParamData[] objParams = new SqlParamData[2];
                

                objParams[0] = new SqlParamData("@LoginID", loginidSafe, SqlDbType.VarChar, 100, ParameterDirection.Input);
                objParams[1] = new SqlParamData("@IPAddress", clientIP, SqlDbType.VarChar, 100, ParameterDirection.Input);

                // Execute the stored procedure
                objDataAccess.ExecuteStoredProcedure(strQry, objParams);

                System.Threading.Thread.Sleep(200);

                _logger.LogInformation("InsertIP SUCCESS | LoginID: {LoginID} | IP: {IP}", loginidSafe, clientIP);


            }
            catch (Exception exp)
            {
                _logger.LogError(exp, "InsertIP FAILED | LoginID: {LoginID} | IP: {IP}", loginid, IPAddress);
            }
            finally
            {
                // Safe disposal of data access object
                if (objDataAccess != null)
                {
                    objDataAccess.CloseDataBase();

                    _logger.LogInformation("DB connection closed in InsertIP | LoginID: {LoginID}", loginid);
                }
            }
        }


        //public void InsertIP(string loginid)
        //{
        //    try
        //    {
        //        string strHostName = "";
        //        string IPAddress = "";
        //        strHostName = System.Net.Dns.GetHostName();
        //        //  clsDataAccessLayer objDataAccess = new clsDataAccessLayer();

        //        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        //        IPAddress[] addr = ipEntry.AddressList;
        //        IPAddress = LocalIPAddress();
        //        //Insert into IpAddress Table

        //        string strQry = "[dbo].[SP_InsertIP]";
        //        SqlParamData[] objParams = new SqlParamData[2];

        //        objParams[0] = new SqlParamData("@LoginID", loginid, SqlDbType.VarChar, 100, ParameterDirection.Input);
        //        objParams[1] = new SqlParamData("@IPAddress", addr[1].ToString(), SqlDbType.VarChar, 100, ParameterDirection.Input);
        //        objDataAccess.ExecuteStoredProcedure(strQry, objParams);


        //    }
        //    catch (Exception exp)
        //    {
        //        //clsLogicErrorHandler objErr = new clsLogicErrorHandler();
        //        //objErr.LogErrors(exp);
        //    }
        //    finally
        //    {
        //        objDataAccess.CloseDataBase();
        //    }
        //}

        protected bool CountInvalidAttempts(string IPAddress)
        {
            bool returnvalue = false;
            clsDataAccessLayer objDataAccess = null;
            try
            {
                
                _logger.LogInformation("Checking invalid attempts | IP: {IP}", IPAddress);

                objDataAccess = new clsDataAccessLayer();

                string strQry = "[dbo].[SP_GetCountofInvalidAttempts]";

                SqlParamData[] objParams = new SqlParamData[1];

                objParams[0] = new SqlParamData("@IPAddress", IPAddress !=null ? IPAddress : DBNull.Value, SqlDbType.VarChar, 100, ParameterDirection.Input);
                DataTable lrt = objDataAccess.ExecuteStoredProcedureAndReturnDataTable(strQry, objParams);

                if (lrt.Rows.Count > 0)
                {
                    returnvalue = Convert.ToBoolean(lrt.Rows[0]["counters"].ToString());

                    _logger.LogInformation("Invalid attempt check result | IP: {IP} | Allowed: {Result}", IPAddress, returnvalue);
                }
                else
                {
                    _logger.LogWarning("No data returned for invalid attempt check | IP: {IP}", IPAddress);
                }
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CountInvalidAttempts | IP: {IP}", IPAddress);
            }
            finally
            {
                if (objDataAccess != null)
                {
                    objDataAccess.CloseDataBase();

                    _logger.LogInformation("DB connection closed in CountInvalidAttempts | IP: {IP}", IPAddress);
                }
            }
            return returnvalue;
        }
        protected void deleteinvalidattempts()
        {
            try
            {
                string strHostName = "";
                string IPAddress = "";
                strHostName = System.Net.Dns.GetHostName();

                IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
                IPAddress[] addr = ipEntry.AddressList;
                IPAddress = LocalIPAddress();
                //Insert into IpAddress Table

                //    clsDataAccessLayer objDataAccess = new clsDataAccessLayer();
                string strQry = "[dbo].[SP_UpdateInvalidIP]";
                SqlParamData[] objParams = new SqlParamData[1];

                objParams[0] = new SqlParamData("@IPAddress", addr[2].ToString(), SqlDbType.VarChar, 100, ParameterDirection.Input);
                long lrt = objDataAccess.ExecuteStoredProcedureLongSync(strQry, objParams);
                // objDataAccess.CloseDataBase();

            }
            catch (Exception exp)
            {
                //clsLogicErrorHandler objErr = new clsLogicErrorHandler();
                //objErr.LogErrors(exp);
            }
            finally
            {
                objDataAccess.CloseDataBase();
            }
        }
        //protected void InsertInvalidIP(string LoginID)
        //{
        //    try
        //    {
        //        string strHostName = "";
        //        string IPAddress = "";
        //        strHostName = System.Net.Dns.GetHostName();

        //        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        //        //IPAddress[] addr = ipEntry.AddressList;
        //        IPAddress = LocalIPAddress();
        //        //Insert into IpAddress Table

        //        // clsDataAccessLayer objDataAccess = new clsDataAccessLayer();
        //        string strQry = "[dbo].[SP_InsertInvalidIP]";
        //        SqlParamData[] objParams = new SqlParamData[2];

        //        objParams[0] = new SqlParamData("@IPAddress", IPAddress !=null ? IPAddress : DBNull.Value, SqlDbType.VarChar, 100, ParameterDirection.Input);
        //        objParams[1] = new SqlParamData("@LoginID", LoginID != null ? LoginID : DBNull.Value, SqlDbType.VarChar, 255, ParameterDirection.Input);
        //        objDataAccess.ExecuteStoredProcedure(strQry, objParams);
        //        //  objDataAccess.CloseDataBase();

        //    }
        //    catch (Exception exp)
        //    {
        //        //clsLogicErrorHandler objErr = new clsLogicErrorHandler();
        //        //objErr.LogErrors(exp);
        //    }
        //    finally
        //    {
        //        objDataAccess.CloseDataBase();
        //    }
        //}
        public string GetClientIP()
        {
            var context = _httpContextAccessor.HttpContext;

            // 🔹 Logger without constructor
            var logger = context?.RequestServices.GetService(typeof(ILogger<AuthenticationService>)) as ILogger<AuthenticationService>;

            // 1️⃣ Sab se pehle check karo forwarded header
            var ip = context?.Request?.Headers["X-Forwarded-For"].FirstOrDefault();

            if (!string.IsNullOrEmpty(ip))
            {
                // agar multiple IPs ho to first wala real user hota hai
                ip = ip.Split(',').First().Trim();
                logger?.LogInformation("Client IP from X-Forwarded-For: {IP}", ip);
            }
            else
            {
                // fallback
                ip = context?.Connection?.RemoteIpAddress?.ToString();
                logger?.LogInformation("Client IP from RemoteIpAddress: {IP}", ip);
            }

            return ip;
        }
        private static IHttpContextAccessor _httpContextAccessor;

        // Static method to initialize (ek baar call karna hoga)
        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        protected async Task InsertInvalidIP(string LoginID,string IPAddress)
        {
            clsDataAccessLayer objDataAccess = null;
            try
            {
                // 🔹 Logger without constructor
                var logger = _httpContextAccessor?.HttpContext?
                                .RequestServices
                                .GetService(typeof(ILogger<AuthenticationService>)) as ILogger<AuthenticationService>;

                //string clientIP = GetClientIP();
                string clientIP = IPAddress;

                if (string.IsNullOrEmpty(clientIP))
                {
                    clientIP = "UNKNOWN";
                    logger?.LogWarning("Client IP was null or empty for LoginID: {LoginID}", LoginID);
                }
                else
                {
                    logger?.LogInformation("Client IP for LoginID {LoginID}: {IP}", LoginID, clientIP);
                }

                // Initialize data access
                objDataAccess = new clsDataAccessLayer();

                string strQry = "[dbo].[SP_InsertInvalidIP]";
                SqlParamData[] objParams = new SqlParamData[2];

                objParams[0] = new SqlParamData("@IPAddress", clientIP != null ? clientIP : DBNull.Value, SqlDbType.VarChar, 100, ParameterDirection.Input);
                objParams[1] = new SqlParamData("@LoginID", LoginID != null ? LoginID : DBNull.Value, SqlDbType.VarChar, 255, ParameterDirection.Input);

                objDataAccess.ExecuteStoredProcedure(strQry, objParams);

                // Add debug output to verify execution
                System.Threading.Thread.Sleep(100);

                // Debug/Trace logging
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Invalid IP logged for {LoginID}: {clientIP}");
                logger?.LogInformation("SP_InsertInvalidIP executed for LoginID {LoginID}", LoginID);
            }
            catch (Exception exp)
            {
                

                // Logger
                var logger = _httpContextAccessor?.HttpContext?
                                .RequestServices
                                .GetService(typeof(ILogger<AuthenticationService>)) as ILogger<AuthenticationService>;

                logger?.LogError(exp, "Exception in InsertInvalidIP for LoginID {LoginID}", LoginID);

                // Optional: custom error handler
                // clsLogicErrorHandler objErr = new clsLogicErrorHandler();
                // objErr.LogErrors(exp);
            }
            finally
            {
                objDataAccess?.CloseDataBase();
            }
        }
        //protected void InsertInvalidIP(string LoginID)
        //{
        //    clsDataAccessLayer objDataAccess = null; // Declare locally
        //    try
        //    {

        //        string clientIP = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString();
        //        string clientIP = GetClientIP();

        //        if (string.IsNullOrEmpty(clientIP))
        //        {
        //            clientIP = "UNKNOWN";
        //        }

        //        string strHostName = "";
        //        string IPAddress = "";
        //        strHostName = System.Net.Dns.GetHostName();

        //        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        //        IPAddress = LocalIPAddress();

        //        // Initialize the data access object
        //        objDataAccess = new clsDataAccessLayer();

        //        string strQry = "[dbo].[SP_InsertInvalidIP]";
        //        SqlParamData[] objParams = new SqlParamData[2];

        //        objParams[0] = new SqlParamData("@IPAddress", clientIP != null ? clientIP : DBNull.Value, SqlDbType.VarChar, 100, ParameterDirection.Input);
        //        objParams[1] = new SqlParamData("@LoginID", LoginID != null ? LoginID : DBNull.Value, SqlDbType.VarChar, 255, ParameterDirection.Input);

        //        objDataAccess.ExecuteStoredProcedure(strQry, objParams);

        //        // Add debug output to verify execution
        //        System.Threading.Thread.Sleep(200);
        //        System.Diagnostics.Debug.WriteLine($"Invalid IP logged for {LoginID}: {IPAddress}");
        //    }
        //    catch (Exception exp)
        //    {
        //        // Log the error properly
        //        System.Diagnostics.Debug.WriteLine($"Error in InsertInvalidIP: {exp.Message}");
        //        System.Diagnostics.Trace.TraceError($"InsertInvalidIP Error: {exp.ToString()}");

        //        // If you have error logging, uncomment this:
        //        // clsLogicErrorHandler objErr = new clsLogicErrorHandler();
        //        // objErr.LogErrors(exp);
        //    }
        //    finally
        //    {
        //        // Safe cleanup
        //        objDataAccess?.CloseDataBase();

        //    }
        //}


        clsDataAccessLayer objDataAccess2 = new clsDataAccessLayer();

        private const string SecretKey = "Mazen_Key_123_456_789_0000000000";
        private const string Issuer = "MazenWebApp";
        private const string Audience = "MazenMicroservice";
        private const string username = "mazen.1";
        public string GenerateToken()
        {

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        public async Task<(bool success, string responseContent)> PostApiAsync(string url, string requestJson)
        {
            using var client = new HttpClient();
            var httpContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GenerateToken());
            var response = await client.PostAsync(url, httpContent);
            var responseContent = await response.Content.ReadAsStringAsync();
            return (response.IsSuccessStatusCode, responseContent);
        }
        
    }
}