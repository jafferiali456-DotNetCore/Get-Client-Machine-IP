using AmrozeWebApp.CheckCif;
using AmrozeWebApp.DAO;
using AmrozeWebApp.Entity;
using AmrozeWebApp.Models;
using AmrozeWebApp.Services;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MessagePack;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient.Server;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing.Imaging;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Xml.Linq;
using System.Xml.Serialization;
using Verifalia.Api;
using static System.Formats.Asn1.AsnWriter;


namespace AmrozeWebApp.Controllers
{
    public class HomeController : Controller
    {
        private static string reqType = "";
        public ClsAuthentication common = new ClsAuthentication();

        private readonly IVerifaliaApiCheck _verifaliaApiCheck;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IAccountService _accountService;
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDataService _appService;
        public IConfiguration _configuration { get; }
        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, IVerifaliaApiCheck verifaliaApiCheck, IWebHostEnvironment webHostEnvironment, IAccountService accountService, ApplicationDataService appService)
        {
            _logger = logger;
            _configuration = configuration;
            _verifaliaApiCheck = verifaliaApiCheck;
            this.webHostEnvironment = webHostEnvironment;
            _accountService = accountService;
            _appService = appService;
        }

        public JsonResult YourValidationAction()
        {
            var results = new List<object>
            {
                new { field = "Nadra", isValid = true, message = "Nadra verified successfully." },
                new { field = "Email", isValid = false, message = "Email is invalid." }
            };

            return Json(results);
        }


        public IActionResult Create()
        {
            DPAO_AccountOpeningMaster master = new DPAO_AccountOpeningMaster();
            return View(master);
        }
        public IActionResult Admin()
        {
            DPAO_AccountOpeningMaster master = new DPAO_AccountOpeningMaster();
            return View(master);
        }

        public IActionResult ServiceLog()
        {
            DPAO_AccountOpeningMaster master = new DPAO_AccountOpeningMaster();
            return View(master);
        }




        [HttpPost]
        public IActionResult AccountOpeningReport([FromBody] AccountOpeingMaster model)
        {

            HttpContext.Session.SetString("AccountOpenings", System.Text.Json.JsonSerializer.Serialize(model.AccountOpenings));
            return Ok();
        }


        [HttpGet]
        public IActionResult AccountOpeningReport()
        {
            var formCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "");
            var BranchCode = (HttpContext?.Session?.GetString("BranchCode") ?? "");
            var accountsJson = (HttpContext?.Session?.GetString("AccountOpenings") ?? "");


            var accounts = string.IsNullOrEmpty(accountsJson)
                ? new List<AccountOpening>()
                : System.Text.Json.JsonSerializer.Deserialize<List<AccountOpening>>(accountsJson);

            return View(new AccountOpeingMaster
            {
                FormCode = formCode,
                Branch = BranchCode,
                Date = DateTime.Now,
                AccountOpenings = accounts
            });
        }
        //        [HttpGet]
        //public IActionResult AccountOpeningReport()
        //{

        //    var formCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "");
        //    var BranchCode = (HttpContext?.Session?.GetString("BranchCode") ?? "");
        //    var accountsJson = (HttpContext?.Session?.GetString("AccountOpenings") ?? "");

        //        var accounts = string.IsNullOrEmpty(accountsJson)
        //            ? new List<AccountOpening>()
        //            : System.Text.Json.JsonSerializer.Deserialize<List<AccountOpening>>(accountsJson);
        //    // =========================
        //    // Primary Account Holder
        //    // =========================
        //    var acc1 = new AccountOpening
        //    {
        //        FullName = "Ali Raza",
        //        CNIC = "44103-0128558-9",
        //        Nationality = "Pakistani",
        //        Gender = "Male",
        //        DateOfBirth = "12-05-1994",
        //        Father_SpouseName = "Muhammad Yousaf",
        //        MotherMaidenName = "Fatima Bibi",
        //        PlaceOfBirth = "Lahore",
        //        ResidentalStatus = "Resident Pakistani",
        //        DateOfIssuance = "11-05-2020",
        //        ExpiryData = "11-05-2030",
        //        EmailAddress = "ali.raza@example.com",

        //        // Account Info
        //        Currency = "PKR",
        //        CustomerType = "Individual",
        //        AccountType = "Savings Account",
        //        Holding = "Joint",
        //        ProductName = "Basic Banking Account",

        //        // Contact
        //        PrimaryContact = "0301-1234567",
        //        AlternateContact = "042-35781234",
        //        MailingAddress = "House No. 45-B, Street 12, Block C, Johar Town, Lahore, Punjab, Pakistan",

        //        // Services
        //        ATMProduct = "PayPak Debit Card",
        //        ChequeLeaves = "25 Leaves",
        //        SMSAlert = "Yes",
        //        StatementType = "E-Statement",
        //        StatementFrequency = "Monthly",

        //        // CDD / Profession
        //        Occupation = "Private Job",
        //        EmployerName = "ABC (Pvt) Ltd",
        //        Designation = "Software Engineer",
        //        EmployerAddress = "Model Town, Lahore",
        //        NatureOfWork = "IT / Software Development",

        //        // Expected Behaviour
        //        PurposeOfAccount = "Salary & Personal Savings",
        //        MonthlyIncome = "150,000 PKR",
        //        ExpectedDebitTransactions = "10–15",
        //        ExpectedDebitAmount = "300,000 PKR",
        //        ExpectedCreditTransactions = "3–5",
        //        ExpectedCreditAmount = "180,000 PKR"
        //    };

        //    // =========================
        //    // Secondary / Joint Holder
        //    // =========================
        //    var acc2 = new AccountOpening
        //    {
        //        FullName = "Ayesha Raza",
        //        CNIC = "44103-9876543-2",
        //        Nationality = "Pakistani",
        //        Gender = "Female",
        //        DateOfBirth = "18-08-1996",
        //        Father_SpouseName = "Ali Raza",
        //        MotherMaidenName = "Nadia Yousaf",
        //        PlaceOfBirth = "Lahore",
        //        ResidentalStatus = "Resident Pakistani",
        //        DateOfIssuance = "15-06-2021",
        //        ExpiryData = "15-06-2031",
        //        EmailAddress = "ayesha.raza@example.com",

        //        // Account Info
        //        Currency = "PKR",
        //        CustomerType = "Individual",
        //        AccountType = "Savings Account",
        //        Holding = "Joint",
        //        ProductName = "Basic Banking Account",

        //        // Contact
        //        PrimaryContact = "0321-7654321",
        //        AlternateContact = "042-35991122",
        //        MailingAddress = "House No. 45-B, Street 12, Block C, Johar Town, Lahore, Punjab, Pakistan",

        //        // Services
        //        ATMProduct = "PayPak Debit Card",
        //        ChequeLeaves = "25 Leaves",
        //        SMSAlert = "Yes",
        //        StatementType = "E-Statement",
        //        StatementFrequency = "Monthly",

        //        // CDD / Profession
        //        Occupation = "House Wife",
        //        EmployerName = "N/A",
        //        Designation = "N/A",
        //        EmployerAddress = "N/A",
        //        NatureOfWork = "Household Management",

        //        // Expected Behaviour
        //        PurposeOfAccount = "Household Expenses & Savings",
        //        MonthlyIncome = "N/A",
        //        ExpectedDebitTransactions = "5–8",
        //        ExpectedDebitAmount = "150,000 PKR",
        //        ExpectedCreditTransactions = "2–3",
        //        ExpectedCreditAmount = "120,000 PKR"
        //    };

        //    // =========================
        //    // Master Model
        //    // =========================
        //    var model = new AccountOpeingMaster
        //    {
        //        FormCode = "AO-2026-0001",
        //        Branch = "Main Branch Lahore",
        //        Date = DateTime.Now,

        //        AccountOpenings = new List<AccountOpening>
        //        {
        //            acc1,
        //            acc2
        //        }
        //    };

        //    return View(model);
        //}


        public IActionResult _PersonTabPartial()
        {
            DPAO_AccountOpeningMaster master = new DPAO_AccountOpeningMaster();
            return View(master);
        }

        private async Task<ActionResult> SaveApiResponseRequest(string? ServiceCode, string StatusCode, int? score, string? Email, string? CNIC, string? MobileNo, string? ComplianceName, string? BlackListName, string? Request, string? Response, string? SpecyManName, string? LogType)
        {
            try
            {
                DPAO_ServiceLog serviceLog = new DPAO_ServiceLog();
                if (ServiceCode != null && score != null && Email != null && Response != null && Request != null)
                {
                    serviceLog.ServiceCode = ServiceCode;
                    serviceLog.StatusCode = StatusCode;
                    serviceLog.Score = score;
                    serviceLog.RefText1 = Email;
                    serviceLog.Response = Response;
                    serviceLog.Request = Request;
                    serviceLog.LogType = LogType;

                }
                else if (ServiceCode != null && score != null && CNIC != null && MobileNo != null && Response != null && Request != null)
                {
                    serviceLog.ServiceCode = ServiceCode;
                    serviceLog.RefText5 = CNIC;
                    serviceLog.StatusCode = StatusCode;
                    serviceLog.Score = score;
                    serviceLog.RefText2 = MobileNo;
                    serviceLog.Response = Response;
                    serviceLog.Request = Request;
                    serviceLog.LogType = LogType;

                }
                else if (ServiceCode != null && score != null && CNIC != null && BlackListName != null && Response != null && Request != null)
                {
                    serviceLog.ServiceCode = ServiceCode;
                    serviceLog.Score = score;
                    serviceLog.StatusCode = StatusCode;
                    serviceLog.RefText5 = CNIC;
                    serviceLog.RefText3 = BlackListName;
                    serviceLog.Response = Response;
                    serviceLog.Request = Request;
                    serviceLog.LogType = LogType;

                }
                else if (ServiceCode != null && score != null && CNIC != null && ComplianceName != null && Response != null && Request != null)
                {
                    serviceLog.ServiceCode = ServiceCode;
                    serviceLog.StatusCode = StatusCode;
                    serviceLog.Score = score;
                    serviceLog.RefText5 = CNIC;
                    serviceLog.RefText4 = ComplianceName;
                    serviceLog.Response = Response;
                    serviceLog.Request = Request;
                    serviceLog.LogType = LogType;

                }
                else if (ServiceCode != null && score != null && CNIC != null && SpecyManName != null && Response != null && Request != null)
                {
                    serviceLog.ServiceCode = ServiceCode;
                    serviceLog.Score = score;
                    serviceLog.StatusCode = StatusCode;
                    serviceLog.RefText5 = CNIC;
                    serviceLog.RefText6 = SpecyManName;
                    serviceLog.Response = Response;
                    serviceLog.Request = Request;
                    serviceLog.LogType = LogType;

                }
                else if (ServiceCode != null && score != null && CNIC != null && Response != null && Request != null)
                {
                    serviceLog.ServiceCode = ServiceCode;
                    serviceLog.Score = score;
                    serviceLog.StatusCode = StatusCode;
                    serviceLog.RefText5 = CNIC;
                    serviceLog.Response = Response;
                    serviceLog.Request = Request;
                    serviceLog.LogType = LogType;

                }

                string endpoint = _configuration.GetSection("CreateServiceLog").Value;
                string Result = await common.APIMethodPost(endpoint, "", serviceLog, "POST", common.GenerateToken());

                if (Result == "Success")
                {
                    return Json(new { Success = true });
                }
                else
                {
                    return Json(new { Success = false });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }



        private async Task<VerifyApiDataClass?> CheckApiDataFromDB(string? ServiceCode, string? Email, string? CNIC, string? MobileNo, string? Name, string? LogType)
        {
            try
            {
                // 🔹 Prepare request object
                var master = new VerifyApiDataClass
                {
                    MobileNumber = MobileNo,
                    CNIC = CNIC, // clean CNIC
                    Email = Email,
                    ServiceCode = ServiceCode,
                    LogType = LogType,
                    Name = Name
                };

                // 🔹 Get API endpoint from config
                string endpoint = _configuration.GetSection("CheckingApisData").Value;

                // 🔹 Make API call
                var response = await common.APIMethodPostReturnResponse(
                    endpoint, "", master, "POST", common.GenerateToken()
                );

                // 🔹 Read and sanitize response content
                var responseContent = await response.Content.ReadAsStringAsync();
                responseContent = responseContent.Replace("{}", "null");

                // 🔹 Deserialize if success
                if (response.IsSuccessStatusCode)
                {
                    var apiData = JsonConvert.DeserializeObject<VerifyApiDataClass>(responseContent);

                    if (apiData != null)
                    {
                        return apiData;
                    }
                }

                // 🔹 Return null if response failed or no data
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CheckApiDataFromDB: {ex.Message} | StackTrace: {ex.StackTrace}");
                return null;
            }
        }


        private async Task<List<FormPageMapping>> GetFormCodeFromDB(string? NatureOfAccount, string? SubAccountType, string? NoOfApplicant, string? JointType)
        {
            try
            {


                string endpoint = _configuration.GetSection("GetActionId").Value;
                if (JointType == null)
                    endpoint = endpoint + "/MappingFormValue?NatureOfAccount=" + SubAccountType + "&SubAccountType=" + NatureOfAccount + "&NoOfApplicant=" + NoOfApplicant;
                else if (JointType != null)
                    endpoint = endpoint + "/MappingFormValue?NatureOfAccount=" + SubAccountType + "&SubAccountType=" + NatureOfAccount + "&NoOfApplicant=" + NoOfApplicant + "&JointType=" + JointType;
                //else if(SubAccountType != null && NoOfApplicant != null)
                //{
                //    endpoint = endpoint + "/MappingFormValue?NatureOfAccount=" + SubAccountType + "&NoOfApplicant=" + NoOfApplicant;
                //}

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        if (res.IsSuccessStatusCode)
                        {
                            var data = await res.Content.ReadAsStringAsync();
                            data = data.Replace("{}", "null");

                            var obj = JsonConvert.DeserializeObject<List<FormPageMapping>>(data);
                            return obj ?? new List<FormPageMapping>();
                        }
                        else
                        {
                            ViewBag.ErrorMessage = "Error fetching data from the server";
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: GetFormCodeFromDB controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                return null;
            }
        }

        [HttpPost]
        public IActionResult SaveFields(string CNIC, string Email, string Mobile)
        {

            if (string.IsNullOrEmpty(CNIC) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Mobile))
            {
                return BadRequest("All fields are required.");
            }

            Console.WriteLine($"CNIC: {CNIC}, Email: {Email}, Mobile: {Mobile}");

            return Json(new { success = true, message = "Saved successfully" });
        }


        [HttpPost]
        public async Task<IActionResult> ValidateCNIC(string cnic)
        {
            try
            {
                // ✅ Prepare HttpClient
                HttpClient httpClient = new HttpClient();
                string endpoint = _configuration.GetSection("MyApi:Endpoint").Value;

                // ✅ Prepare request content
                var jsonContent = JsonConvert.SerializeObject(cnic);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // ✅ External API call
                var response = await httpClient.PostAsync("https://example.com/api/endpoint", content);
                var responseString = await response.Content.ReadAsStringAsync();

                // ✅ Deserialize response
                var apiResponse = JsonConvert.DeserializeObject<DPAO_MyApiResponse>(responseString);

                // ✅ Prepare service log object
                var serviceLog = new DPAO_ServiceLog
                {
                    RefText1 = cnic,
                    ServiceCode = HttpContext.Session.GetString("SysGenCode"),
                    Response = responseString,
                    Request = jsonContent,
                    Score = apiResponse.Score,
                    RecAddBy = Convert.ToInt32(HttpContext.Session.GetString("UserID"))
                };

                // ✅ Create list
                List<DPAO_ServiceLog> serviceList = new List<DPAO_ServiceLog> { serviceLog };

                // ✅ Call your internal API for saving logs
                string result = await common.APIMethodPost(endpoint, "", serviceList, "POST", common.GenerateToken());

                if (result == "Success")
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in ValidateCNIC | UserID: " + HttpContext.Session.GetString("UserID") + " | Exception: " + ex.Message + " | Trace: " + ex.StackTrace);
                return BadRequest();
            }
        }


        [HttpPost]
        public async Task<IActionResult> ValidateMobile(string mobile)
        {
            //var isValid = await _verifaliaApiCheck.CheckEmailAsync(email);
            var model = new EmailValidationResultModel { Email = mobile };
            var log = new DPAO_ServiceLog
            {
                RefText2 = mobile,
                Request = JsonConvert.SerializeObject(new { Email = mobile }),
                RecAddBy = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "0"),
                ServiceCode = HttpContext.Session.GetString("SysGenCode")
            };
            try
            {
                if (mobile != null)
                {
                    var result = "Success";//await _verifaliaApiCheck.CheckEmailAsync(mobile);

                    if (result != null)
                    {
                        log.Response = JsonConvert.SerializeObject(result);
                        //     log.Score = Convert.ToDecimal(GetScoreFromResult(result));  

                        if (log.Response.Contains("Success"))
                        {
                            log.Score = 100;
                        }
                        else
                        {
                            log.Score = 0;
                        }
                        log.Status = "Success";
                        model.Classification = result.ToString();
                        model.Success = true;

                    }
                    else
                    {
                        log.Response = null;
                        log.Status = "Unknown";
                        log.Status = "Success";
                        model.Success = false;
                        model.Classification = "Unknown";

                    }

                    List<DPAO_ServiceLog> serviceList = new List<DPAO_ServiceLog> { log };

                    string endpoint = _configuration.GetSection("CreateServiceLog").Value;
                    string Result = await common.APIMethodPost(endpoint, "", serviceList, "POST", common.GenerateToken());

                    if (Result == "Success")
                    {
                        return Json(new { success = true });

                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Service log failed.",
                            status = "Failed",
                            classification = "Unknown",
                            score = 0
                        });
                        //return BadRequest();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Response = ex.Message;
                model.Classification = "Error";
                log.Status = "Error";
                model.Success = false;

            }

            //_emailLogs.Add(log);

            return Json(new
            {
                success = model.Success,
                message = model.Success ? "mobileno verified successfully." : log.Response,
                status = log.Status,
                classification = model.Classification,
                score = log.Score
            });

        }


        [HttpPost]
        public async Task<IActionResult> VerifyEmail1(EmailValidationResultModel request)
        {
            var email = request?.Email;
            var model = new EmailValidationResultModel { Email = email };
            var log = new DPAO_ServiceLog
            {
                RefText1 = email,
                Request = JsonConvert.SerializeObject(new { Email = email }),
                RecAddBy = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "0"),
                ServiceCode = HttpContext.Session.GetString("SysGenCode")
            };

            try
            {
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var result = await _verifaliaApiCheck.CheckEmailAsync(email);

                    if (result != null)
                    {
                        log.Response = JsonConvert.SerializeObject(result);

                        if (log.Response.Contains("Success"))
                        {
                            log.Score = 100;
                            log.StatusCode = "60001";
                            log.LogType = LogType.E.ToString();
                            model.Success = true;
                        }
                        else
                        {
                            log.Score = 0;
                            log.StatusCode = "60502";
                            log.LogType = LogType.E.ToString();
                            model.Success = false;
                        }

                        log.Status = model.Success ? "Success" : "Failed";
                        model.Classification = result.ToString();
                    }
                    else
                    {
                        log.Response = null;
                        log.Status = "Unknown";
                        log.Score = 0;
                        model.Success = false;
                        model.Classification = "Unknown";
                    }

                    var serviceList = new List<DPAO_ServiceLog> { log };
                    string endpoint = _configuration.GetSection("CreateServiceLog").Value;

                    string apiResult = await common.APIMethodPost(endpoint, "", serviceList, "POST", common.GenerateToken());

                    if (apiResult == "Success")
                    {
                        return Json(new
                        {
                            success = model.Success,
                            message = model.Success ? "Email verified successfully." : "Email verification failed.",
                            status = log.Status,
                            classification = model.Classification,
                            score = log.Score
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Service log failed.",
                            status = "Failed",
                            classification = "Unknown",
                            score = 0
                        });
                    }
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "Email is required.",
                        status = "Failed",
                        classification = "Invalid",
                        score = 0
                    });
                }
            }
            catch (Exception ex)
            {
                log.Response = ex.Message;
                log.Status = "Error";
                log.Score = 0;
                model.Success = false;
                model.Classification = "Error";

                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    status = "Error",
                    classification = "Error",
                    score = 0
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ValidateCIF(string CNIC)
        {
            try
            {

                var cifresponse = await _accountService.GetAccountAsync(CNIC);
                Console.Write($"{cifresponse} cifresoponse ");
                // ✅ Prepare HttpClient
                HttpClient httpClient = new HttpClient();
                string endpoint = _configuration.GetSection("MyApi:Endpoint").Value;

                // ✅ Prepare request content
                var jsonContent = JsonConvert.SerializeObject(CNIC);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // ✅ External API call
                var response = await httpClient.PostAsync("https://example.com/api/endpoint", content);
                var responseString = await response.Content.ReadAsStringAsync();

                // ✅ Deserialize response
                var apiResponse = JsonConvert.DeserializeObject<DPAO_MyApiResponse>(responseString);

                // ✅ Prepare service log object
                var serviceLog = new DPAO_ServiceLog
                {
                    RefText1 = CNIC,
                    ServiceCode = HttpContext.Session.GetString("SysGenCode"),
                    Response = responseString,
                    Request = jsonContent,
                    Score = apiResponse.Score,
                    RecAddBy = Convert.ToInt32(HttpContext.Session.GetString("UserID"))
                };

                // ✅ Create list
                List<DPAO_ServiceLog> serviceList = new List<DPAO_ServiceLog> { serviceLog };

                // ✅ Call your internal API for saving logs
                string result = await common.APIMethodPost(endpoint, "", serviceList, "POST", common.GenerateToken());

                if (result == "Success")
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in ValidateCNIC | UserID: " + HttpContext.Session.GetString("UserID") + " | Exception: " + ex.Message + " | Trace: " + ex.StackTrace);
                return BadRequest();
            }
        }


        private async Task<List<DPAO_AccountOpeningDetail>> VerificationData(string email, string ServiceCode, string cnic, string mobilenumber)
        {
            var details = new List<DPAO_AccountOpeningDetail>();
            //string endpoint = _configuration.GetSection("GetByIdDetail").Value + "/" + Id + "?spName=DPAO_GetAccountDetailData";
            string endpoint = _configuration.GetSection("GetActionId").Value + "/CheckingFromDBSetup?email=" + email + "?ServiceCode=" + ServiceCode + "?cnic=" + cnic + "?mobilenumber=" + mobilenumber;


            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var res = await client.GetAsync(endpoint);
                if (res.IsSuccessStatusCode)
                {
                    var data = await res.Content.ReadAsStringAsync();
                    data = data.Replace("{}", "null");
                    details = JsonConvert.DeserializeObject<List<DPAO_AccountOpeningDetail>>(data);
                }
            }

            return details;


        }

        //[HttpPost]
        //public async Task<IActionResult> OnPostUpload(IFormCollection form, string fieldName, int index)
        //{
        //    try
        //    {
        //        // 🔹 Get FormCode from Session (or fallback)
        //        string formCode = HttpContext.Session.GetString("FormCode") ?? "1001";

        //        // 🔹 Upload folder path
        //        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        //        if (!Directory.Exists(uploadsFolder))
        //            Directory.CreateDirectory(uploadsFolder);

        //        // 🔹 Loop through all uploaded files
        //        foreach (var file in form.Files)
        //        {
        //            if (file == null || file.Length == 0)
        //                continue;

        //            string originalName = Path.GetFileName(file.FileName);
        //            string uniqueFileName = $"{formCode}_{index}_{fieldName}_{originalName}";
        //            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        //            using (var stream = new FileStream(filePath, FileMode.Create))
        //            {
        //                await file.CopyToAsync(stream);
        //            }
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            fileName = $"{formCode}_{index}_{fieldName}_{Path.GetFileName(form.Files.First().FileName)}"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}
        private bool FileExists(string fileName)
        {
            try
            {
                var uploadsFolder = _configuration["FileUploadPath"];
                if (string.IsNullOrEmpty(uploadsFolder))
                    uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                string fullPath = Path.Combine(uploadsFolder, fileName);
                return System.IO.File.Exists(fullPath);
            }
            catch
            {
                return false;
            }
        }


        [HttpPost]
        public async Task<IActionResult> OnPostUpload(IFormCollection form, string fieldName, int index)
        {
            try
            {
                // 🔹 Get FormCode from Session (fallback agar null ho)
                string formCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();
                // 🔹 Get upload folder from appsettings.json
                //string uploadsFolder = _configuration["FileUploadPath"]; // <-- yahan se read karega
                string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath,_configuration["FileUploadPath"]);
                if (string.IsNullOrEmpty(uploadsFolder))
                    uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                // 🔹 Ensure directory exists
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                // 🔹 Loop through uploaded files
                foreach (var file in form.Files)
                {
                    if (file == null || file.Length == 0)
                        continue;

                    string originalName = Path.GetFileName(file.FileName);
                    //string uniqueFileName = $"{formCode}_{index}_{fieldName}_{originalName}";
                    string uniqueFileName = $"{formCode}_{index}_{originalName}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // ✅ Return success with file name
                    return Json(new
                    {
                        success = true,
                        fileName = uniqueFileName,
                        originalName = originalName

                    });
                }

                return Json(new { success = false, message = "No file received" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public async Task<IActionResult> OnPostRemove(IFormCollection form, string fieldName, int index)
        {
            try
            {
                string key = $"AccountDetail[{index}].{fieldName}_FileName";
                string fileName = form[key];

                if (!string.IsNullOrEmpty(fileName))
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        //public IActionResult OnPostRemove(string[] fileNames)
        //{
        //    var uploads = _configuration.GetValue<string>("FileUploadPath");

        //    if (string.IsNullOrEmpty(uploads))
        //    {
        //        uploads = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
        //    }

        //    foreach (var fileName in fileNames)
        //    {
        //        var filePath = Path.Combine(uploads, Path.GetFileName(fileName));

        //        if (System.IO.File.Exists(filePath))
        //        {
        //            System.IO.File.Delete(filePath);
        //        }
        //    }

        //    // Kendo ko empty string return karna hota hai remove pe
        //    return new JsonResult(new { message = "File(s) deleted successfully" });
        //}


        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> AccountData(PopUpUserModel popUpUserModel) //string AccountType, string CifNo,string NatureOfAccount,string JoinTyp,int id, string showPartial, string token, bool showMenu, string empCode)
        {

            PopUpUserModel model = new PopUpUserModel();
            // HttpContext.Session.SetString("ApprovalToken", token);
            try
            {
                //TempData["Income"] = SourceOfIncomeOrOtherField;
                //TempData["Statement"] = SFStatementDeliveryOptions;
                //// etc...

                //// Redirect to new page with params
                //return RedirectToAction("CreateAccount", new
                //{
                //    SourceOfIncomeOrOtherField,
                //    SFStatementDeliveryOptions,
                //    id,
                //    showPartial,
                //    token,
                //    showMenu,
                //    empCode
                //});
                //return PartialView("CreateAccount", new { url = Url.Action("CreateAccount", "Home") });
                if (ModelState.IsValid)
                {
                    //sourceofincomeortherfield
                    HttpContext.Session.SetString("AccountType", popUpUserModel.AccountType); //= popUpUserModel.AccountType;
                    HttpContext.Session.SetString("CIfNo", popUpUserModel.CifNo);
                    HttpContext.Session.SetString("NatureOFAccount", popUpUserModel.NatureOfAccount);
                    if (popUpUserModel.JoinTyp != null)
                    {
                        HttpContext.Session.SetString("JoinType", popUpUserModel.JoinTyp);
                    }

                    TempData["AccountType"] = popUpUserModel.AccountType;
                    //natureofaccounnt
                    TempData["CifNo"] = popUpUserModel.CifNo;
                    //SFStatementDeliveryOptions
                    TempData["NatureOfAccount"] = popUpUserModel.NatureOfAccount;
                    //JoinTyp
                    TempData["JoinTyp"] = popUpUserModel.JoinTyp;
                    string redirectUrl = Url.Action("CreateAccount", "Home");
                    return Content($"<script>window.top.location.replace('{redirectUrl}');</script>", "text/html");
                }
                //if (ModelState.IsValid)
                //{
                //    //TempData["AccountType"] = popUpUserModel.AccountType;
                //    //TempData["CifNo"] = popUpUserModel.CifNo;
                //    //TempData["NatureOfAccount"] = popUpUserModel.NatureOfAccount;
                //    //TempData["JoinTyp"] = popUpUserModel.JoinTyp;

                //    //// Redirect without exposing query params
                //    //return RedirectToAction("CreateAccount", "Home");
                //    string redirectUrl = Url.Action("CreateAccount", "Home", new
                //    {
                //        //NoContent of applicant
                //        SourceOfIncomeOrOtherField = popUpUserModel.AccountType,
                //        //nature of account
                //        SFStatementDeliveryOptions = popUpUserModel.NatureOfAccount,
                //        //subaccount type
                //        NatureOfAccount = popUpUserModel.CifNo,
                //        JoinTyp = popUpUserModel.JoinTyp,
                //    });

                //    // ✅ Redirect full browser window (not iframe)
                //    return Content("<script>window.top.location.href='/Home/CreateAccount?SourceOfIncomeOrOtherField="
                //        + System.Web.HttpUtility.UrlEncode(popUpUserModel.AccountType)
                //        + "&SFStatementDeliveryOptions="
                //        + System.Web.HttpUtility.UrlEncode(popUpUserModel.CifNo)
                //        + "&NatureOfAccount="
                //        + System.Web.HttpUtility.UrlEncode(popUpUserModel.NatureOfAccount)
                //        + "&JointType="
                //        + System.Web.HttpUtility.UrlEncode(popUpUserModel.JoinTyp) + "';</script>", "text/html");
                //}
                //return View(popUpUserModel);

            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: AccountData controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
            }
            return PartialView("PopUpUser", popUpUserModel);
        }

        public async Task<JsonResult> GetComment(string DropDownParametre)
        {
            #region Get All DropDownValue

            //string DropDownParametre = "GNL_Currency";
            IEnumerable<Comments> dropd = null;
            string endpoint = _configuration.GetSection("GetComment").Value;

            using (var client = new HttpClient())
            {



                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                //var responseTask = client.GetAsync(endpoint);+ (HttpContext?.Session?.GetString("UserID") ?? "")
                var responseTask = client.GetAsync(endpoint + "&RecAddBy=" + (HttpContext?.Session?.GetString("UserID") ?? "").Trim() + "&RequestType=" + DropDownParametre);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<Comments>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }


            if (dropd == null)
            {
                return Json(new Comments());
            }

            #endregion

            return Json(dropd.ToList());
        }

        [HttpPost]
        public IActionResult SetViewModeId(int id)
        {
            HttpContext.Session.SetInt32("ViewModeUserId", id);
            return Ok();
        }


        [HttpGet]
        public async Task<ActionResult> ViewMode(string showPartial, string token, bool showMenu, string empCode)
        {
            DPAO_AccountOpeningMaster wf = new DPAO_AccountOpeningMaster();

            try
            {
                var id = HttpContext?.Session?.GetInt32("ViewModeUserId") ?? 0;
                if (HttpContext.Session.GetString("UserID") == null)
                {
                    return RedirectToAction("Login", "LoginModel");
                }

                //if (HttpContext.Session.GetString("ActionValues") != null)
                //{
                //    var serializedData = HttpContext.Session.GetString("ActionValues");
                //    var urlToFind = "/Home/Index";

                //    var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);

                //    // ✅ STEP 1: Sirf is page ka data lo
                //    var filteredItems = allItems
                //        .Where(item => item.Navigate == urlToFind)
                //        .ToList();

                //    // ❌ agar is page ka koi record hi nahi → NO ACCESS
                //    if (allItems == null || allItems.Count == 0)
                //    {
                //        return RedirectToAction("Index", "Home");
                //    }

                //    // ✅ STEP 2: Check VIEW access only for THIS PAGE
                //    bool hasViewAccess = filteredItems.Any(x => x.Text.ToUpper() == "VIEW");

                //    if (!hasViewAccess)
                //    {
                //        var lastPage = HttpContext.Session.GetString("LastVisitedPage");

                //        if (!string.IsNullOrEmpty(lastPage))
                //        {
                //            var parts = lastPage.TrimStart('/').Split('/');
                //            string controller = parts.Length > 0 ? parts[0] : "Home";
                //            string action = parts.Length > 1 ? parts[1] : "Index";

                //            return RedirectToAction(action, controller);
                //        }

                //        return RedirectToAction("Index", "Home");
                //    }

                //    // ✅ STEP 3: Rights set karo
                    

                //    bool bAdd = false, bUpdate = false, bDelete = false, bView = false;

                //    foreach (PageAction pa in filteredItems)
                //    {
                //        var action = pa.Text.ToUpper();

                //        if (action == "ADD") bAdd = true;
                //        else if (action == "VIEW") bView = true;
                //        else if (action == "UPDATE") bUpdate = true;
                //        else if (action == "DELETE") bDelete = true;
                //    }

                //    ViewBag.ADD = bAdd;
                //    ViewBag.UPDATE = bUpdate;
                //    ViewBag.DELETE = bDelete;
                //    ViewBag.VIEW = bView;
                //}


                var uploadsFolder = _configuration["FileUploadPath"];
                ViewBag.UploadsFolder = uploadsFolder;
                //if (HttpContext.Session.GetString("ActionValues") != null)
                //{
                //    var serializedData = HttpContext.Session.GetString("ActionValues");
                //    var urlToFind = "/Home/Index";

                //    var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);
                //    //var hasAccess = allItems.Any(item => item.Navigate == urlToFind);
                //    var allowedActions = new List<string> { "View" };
                //    var hasAccess = allItems.Any(item => allowedActions.Contains(item.Text));

                //    var FilteredItems = allItems
                //        .Where(item => item.Navigate == urlToFind)
                //        .ToList();

                //    if (FilteredItems.Count <= 0)
                //    {
                //        if (!hasAccess)
                //        {
                //            var lastPage = HttpContext.Session.GetString("LastVisitedPage");
                //            if (!string.IsNullOrEmpty(lastPage))
                //            {
                //                var parts = lastPage.TrimStart('/').Split('/');
                //                string controller = parts.Length > 0 ? parts[0] : "Home";
                //                string action = parts.Length > 1 ? parts[1] : "Index";

                //                return RedirectToAction(action, controller);
                //            }

                //            return RedirectToAction("Index", "Home");

                //        }
                //    }
                //    else
                //    {
                //        var LastVisitedPage = "/Home/Index";
                //        HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);
                //    }
                //}

                List<AccountRequestStatus> accountRequests = await GetDataAccountRequest(id);
                DPAO_ServiceLog detilCNIC = new DPAO_ServiceLog();
                DPAO_ServiceLog detilSpecyman = new DPAO_ServiceLog();
                DPAO_ServiceLog detilEmail = new DPAO_ServiceLog();
                DPAO_ServiceLog detilnumber = new DPAO_ServiceLog();
                DPAO_ServiceLog detilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog detilblacklist = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilblacklist = new DPAO_ServiceLog();

                ViewData["CommentBox"] = "false";
                ViewData["Reviewer"] = "false";
                ViewBag.viewmode = false;
                ViewBag.isEnabled = true;
                // HttpContext.Session.SetString("ApprovalToken", token);
                bool? shouldShowPartial = null;
                bool? Commentbox = null;
                string FormCode = "";
                string StatusCode = "";
                if (accountRequests != null && accountRequests.Count > 0)
                {
                    foreach (var item in accountRequests)
                    {
                        if (item.AssignedTo == (HttpContext?.Session?.GetString("RoleID").ToString() ?? "") && item.StatusCode == "M")
                        {
                            FormCode = item.FormCode;
                            StatusCode = item.StatusCode;
                            shouldShowPartial = true;
                            Commentbox = true;
                        }
                        else if ((HttpContext?.Session?.GetString("RoleID") ?? "") == "5" && item.AssignedTo == (HttpContext?.Session?.GetString("UserID") ?? ""))
                        {
                            FormCode = item.FormCode;
                            StatusCode = item.StatusCode;
                            shouldShowPartial = true;
                            ViewData["CommentBox"] = "true";
                            ViewData["Reviewer"] = "true";
                            Commentbox = true;
                        }
                        else if (item.AssignedTo == (HttpContext?.Session?.GetString("UserID") ?? ""))
                        {
                            //shouldShowPartial = !string.IsNullOrEmpty(showPartial) && showPartial.Equals("true", StringComparison.OrdinalIgnoreCase);

                            FormCode = item.FormCode;
                            StatusCode = item.StatusCode;
                            shouldShowPartial = true;
                            ViewData["CommentBox"] = "true";
                            Commentbox = true;
                        }
                        else
                        {
                            shouldShowPartial = false; //!string.IsNullOrEmpty(showPartial) && showPartial.Equals("false", StringComparison.OrdinalIgnoreCase);
                        }
                    }
                }
                else
                {
                    shouldShowPartial = false;
                }



                //if (HttpContext.Session.GetString("UserID") != null && ((shouldShowPartial == false) || HttpContext.Session.GetString("UserID").ToString().Trim() == empCode))
                if (HttpContext.Session.GetString("UserID") != null && (shouldShowPartial != null))
                {
                    // User is already logged in, redirect to approval page
                    ViewBag.ShouldShowPartial = shouldShowPartial;
                    ViewBag.ShowMenu = showMenu;
                    ViewBag.Commentbox = Commentbox;
                    //ViewBag.token = !string.IsNullOrEmpty(token);
                    //WFApprovalModel modelAp = new WFApprovalModel { RequestKeyId = id, Token = token };
                    //ViewBag.WFAppModel = modelAp;
                    //var dataFromMainPage = ViewBag.MainPageData as string ?? string.Empty;
                    //var RequestTypeCodeFromMainPage = ViewBag.RequestTypeCode as string ?? string.Empty;
                    //var TokenFromMainPage = ViewBag.TokenFromMainPage as string ?? string.Empty;
                    var wfAppModel = new DPAO_AccountOpeningMaster
                    {
                        Id = id,
                        FormCode = FormCode,
                        StatusCode = StatusCode,


                    };
                    ViewBag.WFAppModel = wfAppModel;



                    string endpoint = _configuration.GetSection("GetByIdMaster").Value + "/" + id + "?spName=DPAO_GetAccountMasterData";

                    using (var client = new HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(30);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                        using (HttpResponseMessage res = await client.GetAsync(endpoint))
                        {
                            if (res.IsSuccessStatusCode)
                            {

                                var data = await res.Content.ReadAsStringAsync();
                                string email = "";
                                string nic = "";
                                string mobilnumber = "";
                                string applicantname = "";
                                // Replace empty objects (`{}`) with `null`
                                data = data.Replace("{}", "null");
                                var obj = JsonConvert.DeserializeObject<List<DPAO_AccountOpeningMaster>>(data);
                                var singleItem = obj.FirstOrDefault();
                                if (singleItem != null)
                                {
                                    TempData["PageMappings"] = null;
                                    TempData.Keep("PageMappings");

                                    List<FormPageMapping> mapping = await GetFormCodeFromDB(singleItem.CifNo, singleItem.AccountType, singleItem.NatureOfAccount, null);
                                    TempData["PageMappings"] = JsonConvert.SerializeObject(mapping);
                                    TempData.Keep("PageMappings");
                                    ViewBag.PageMappings = mapping;
                                    singleItem.AccountDetail = await GetDetailsAsync(singleItem.Id);
                                    foreach (var item in singleItem.AccountDetail)
                                    {
                                        email = item.EmailAddressParticipate;
                                        nic = item.NIC;
                                        mobilnumber = item.MobileNumberPaticipate;
                                        applicantname = item.FullName;

                                    }

                                    detilCNIC = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.NIC.ToString());
                                    detilEmail = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.E.ToString());
                                    detilnumber = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.PMD.ToString());
                                    detilSpecyman = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.SM.ToString());
                                    detilblacklist = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.BL.ToString());
                                    detilcompliance = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.CL.ToString());
                                    NOKdetilblacklist = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.NOKBL.ToString());
                                    NOKdetilcompliance = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.NOKCL.ToString());

                                    ViewData["NOKComplianceData"] = (NOKdetilcompliance?.Score == 100) ? "Success" : "Failed";
                                    ViewData["NOKComplianceMessage"] = NOKdetilcompliance?.RefText3;


                                    ViewData["NOKBlacklistData"] = (NOKdetilblacklist?.Score == 100) ? "Success" : "Failed";
                                    ViewData["NOKBlacklistMessage"] = NOKdetilblacklist?.RefText3;


                                    ViewData["NICData"] = (detilCNIC?.Score == 100) ? "Success" : "Failed";
                                    ViewData["NICMessage"] = detilCNIC?.RefText3;

                                    ViewData["EmailData"] = (detilEmail?.Score == 100) ? "Success" : "Failed";
                                    ViewData["EmailMessage"] = detilEmail?.RefText3;

                                    ViewData["NumberData"] = (detilnumber?.Score == 100) ? "Success" : "Failed";
                                    ViewData["NumberMessage"] = detilnumber?.RefText3;

                                    ViewData["ComplianceData"] = (detilcompliance?.Score == 100) ? "Success" : "Failed";
                                    ViewData["ComplianceMessage"] = detilcompliance?.RefText3;


                                    ViewData["BlacklistData"] = (detilblacklist?.Score == 100) ? "Success" : "Failed";
                                    ViewData["BlacklistMessage"] = detilblacklist?.RefText3;

                                    ViewData["SpeciMan"] = (detilSpecyman?.Score == 100) ? "Success" : "Failed";
                                    ViewData["SpeciManMessage"] = detilSpecyman?.RefText3;
                                    return View(singleItem);
                                }
                            }
                            else
                            {

                                ViewBag.ErrorMessage = "Error fetching data from the server";
                                return View(wf);
                            }
                        }
                    }
                }
                else
                {
                    // User needs to login first
                    return RedirectToAction("Login", "LoginModel", new { returnUrl = "/Home/ViewMode?id=" + id + "&showPartial=" + showPartial + "&token=" + token + "&showMenu=" + showMenu + "&empCode=" + empCode });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: ViewMode controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
            }
            return View();
        }





        [HttpPost]
        public async Task<ActionResult> DiscardRecord(int id)
        {
            try
            {
                // Get record by ID and discard or mark as discarded
                DPAO_AccountOpeningMaster masdet = new DPAO_AccountOpeningMaster();
                masdet.Id = id;
                masdet.AccountDetail = new List<DPAO_AccountOpeningDetail>(); // or fetch actual data if needed

                string endpoint = _configuration.GetSection("DiscardAccount").Value;
                string result = await common.APIMethodPost(endpoint, "", masdet, "POST", common.GenerateToken());

                if (result == "Success")
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Discard failed. " + result);
                    return View(masdet);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error on GET DiscardRecord: " + ex.Message);
                return View();
            }
        }



        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> AccountMasterData([DataSourceRequest] DataSourceRequest request, SearchGridElement searchGridElement, string? statusMode, string? AccountNumber, string naturevalue, string SearchTypeID)
        {
            try
            {
                if (HttpContext.Session.GetString("UserID") == null)
                {
                    return RedirectToAction("Login", "LoginModel");
                }
                IEnumerable<DPAO_AccountOpeningMaster> ledgers = null;
                searchGridElement.UserID = Convert.ToInt32(HttpContext?.Session?.GetString("UserID") ?? "");
                searchGridElement.BranchCode = HttpContext.Session.GetString("BranchCode");

                if (searchGridElement.statusMode == null)
                    searchGridElement.statusMode = "completed";
                string endpoint = _configuration.GetSection("SearchGridData").Value;//+ "/SerachGridData";

                //if (statusMode !=null && AccountNumber !=null && naturevalue !=null && SearchTypeID !=null)
                //{
                //    endpoint = _configuration.GetSection("GetActionId").Value + "/SerachGridData?statusMode=" + statusMode + "&AccountNumber=" + AccountNumber + "&NatureOfAccount=" + naturevalue + "&SearchType=" + SearchTypeID;
                //}
                //else
                //{
                //    endpoint = _configuration.GetSection("GetActionId").Value + "/SerachGridData?statusMode=" + statusMode + "&EmpCode=" + HttpContext.Session.GetString("UserID");
                //}



                // endpoint = _configuration.GetSection("GetActionId").Value + "/SerachGridData";



                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    //var response = await client.GetAsync(endpoint + "&RecAddBy=" + HttpContext.Session.GetString("UserID")?.Trim() + "&RequestType=" + "104500200600309");
                    var response = await client.PostAsJsonAsync(endpoint, searchGridElement);


                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        json = json.Replace("{}", "null");
                        ledgers = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_AccountOpeningMaster>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                }

                if (ledgers == null)
                {
                    ledgers = Enumerable.Empty<DPAO_AccountOpeningMaster>();
                }

                //TempData["ProgressData"] = false;
                //TempData.Clear("ProgressData");
                //if (statusMode == "inprogress")
                //{
                //    TempData["ProgressData"] = true;
                //    TempData.Keep("ProgressData");
                //}
                //TempData["ProgressData"] = false;

                //if (statusMode == "inprogress")
                //{
                //    TempData["ProgressData"] = true;   // sirf inprogress pe true
                //    TempData.Keep("ProgressData");     // next request tak persist karega
                //}
                //else
                //{

                //    TempData["ProgressData"] = false;  // baqi sab me false
                //}

                return Json(ledgers.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message} || Trace: {ex.StackTrace}");
                return Json(new DataSourceResult());
            }
        }
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ScrutinyView([DataSourceRequest] DataSourceRequest request, string? AccountNumber, string naturevalue, string SearchTypeID)
        {
            try
            {
                IEnumerable<DPAO_AccountOpeningMaster> ledgers = null;
                string endpoint = _configuration.GetSection("GetActionId").Value + "/SeachSecrutinyData?EmpCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

                if (AccountNumber != null && SearchTypeID != null)
                {
                    endpoint = _configuration.GetSection("GetActionId").Value + "/SeachSecrutinyData?AccountNumber=" + AccountNumber + "&EmpCode=" + (HttpContext?.Session?.GetString("UserID") ?? "") + "&SearchType=" + SearchTypeID;
                }




                var urlToFind = "Home/ScrutinyView";



                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    //var response = await client.GetAsync(endpoint + "&RecAddBy=" + HttpContext.Session.GetString("UserID")?.Trim() + "&RequestType=" + "104500200600309");
                    var response = await client.GetAsync(endpoint);


                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        json = json.Replace("{}", "null");
                        ledgers = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_AccountOpeningMaster>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                }

                if (ledgers == null)
                {
                    ledgers = Enumerable.Empty<DPAO_AccountOpeningMaster>();
                }
                HttpContext.Session.SetString("LastVisitedPage", urlToFind);


                return Json(ledgers.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message} || Trace: {ex.StackTrace}");
                return Json(new DataSourceResult());
            }
        }

        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewerView([DataSourceRequest] DataSourceRequest request, string? AccountNumber, string naturevalue, string SearchTypeID)
        {
            try
            {
                IEnumerable<DPAO_AccountOpeningMaster> ledgers = null;
                string endpoint = _configuration.GetSection("GetActionId").Value + "/SeachReviewerData?EmpCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

                if (AccountNumber != null && SearchTypeID != null)
                {
                    endpoint = _configuration.GetSection("GetActionId").Value + "/SeachReviewerData?AccountNumber=" + AccountNumber + "&EmpCode=" + (HttpContext?.Session?.GetString("UserID") ?? "") + "&SearchType=" + SearchTypeID;
                }




                



                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    //var response = await client.GetAsync(endpoint + "&RecAddBy=" + HttpContext.Session.GetString("UserID")?.Trim() + "&RequestType=" + "104500200600309");
                    var response = await client.GetAsync(endpoint);


                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        json = json.Replace("{}", "null");
                        ledgers = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_AccountOpeningMaster>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                }

                if (ledgers == null)
                {
                    ledgers = Enumerable.Empty<DPAO_AccountOpeningMaster>();
                }
                

                return Json(ledgers.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message} || Trace: {ex.StackTrace}");
                return Json(new DataSourceResult());
            }
        }


        public async Task<JsonResult> GetAllReviewer()
        {
            #region Get All DropDownValue
            IEnumerable<AddUser> dropd = null;
            string endpoint = _configuration.GetSection("GetAllReviewer").Value;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(endpoint);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<AddUser>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            if (dropd == null)
            {
                return Json(new AddUser());
            }
            #endregion
            return Json(dropd.ToList());
        }

        public IActionResult ViewProfile()
        {
            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }
            return View();
        }
        public async Task<IActionResult> BranchManagerView([DataSourceRequest] DataSourceRequest request, SearchGridElement searchGridElement, string? statusMode, string? AccountNumber, string naturevalue, string SearchTypeID)
        {
            try
            {
                if (HttpContext.Session.GetString("UserID") == null)
                {
                    return RedirectToAction("Login", "LoginModel");
                }
                IEnumerable<DPAO_AccountOpeningMaster> ledgers = null;
                searchGridElement.UserID = Convert.ToInt32(HttpContext?.Session?.GetString("UserID") ?? "");
                searchGridElement.BranchCode = HttpContext.Session.GetString("BranchCode");

                if (searchGridElement.statusMode == null)
                    searchGridElement.statusMode = "completed";
                string endpoint = _configuration.GetSection("GetBranchManagerData").Value;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    var response = await client.PostAsJsonAsync(endpoint, searchGridElement);


                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        json = json.Replace("{}", "null");
                        ledgers = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_AccountOpeningMaster>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                }

                if (ledgers == null)
                {
                    ledgers = Enumerable.Empty<DPAO_AccountOpeningMaster>();
                }

                return Json(ledgers.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message} || Trace: {ex.StackTrace}");
                return Json(new DataSourceResult());
            }
        }

        [HttpPost]
        public IActionResult SetEditId(int id)
        {
            HttpContext.Session.SetInt32("EditUserId", id);
            return Ok();
        }


        public async Task<ActionResult> Edit()
        {
            try
            {
                var Id = HttpContext.Session.GetInt32("EditUserId");
                ViewBag.viewmode = true;

                if (HttpContext.Session.GetString("UserID") == null)
                {
                    return RedirectToAction("Login", "LoginModel");
                }

                if (HttpContext.Session.GetString("ActionValues") != null)
                {
                    var serializedData = HttpContext.Session.GetString("ActionValues");
                    var urlToFind = "/Home/Index";

                    var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);

                    // ✅ STEP 1: Sirf is page ka data lo
                    var filteredItems = allItems
                        .Where(item => item.Navigate == urlToFind)
                        .ToList();

                    // ❌ agar is page ka koi record hi nahi → NO ACCESS
                    if (filteredItems == null || filteredItems.Count == 0)
                    {
                        return RedirectToAction("Index", "Home");
                    }

                    // ✅ STEP 2: Check VIEW access only for THIS PAGE
                    bool hasViewAccess = filteredItems.Any(x => x.Text.ToUpper() == "UPDATE");

                    if (!hasViewAccess)
                    {
                        var lastPage = HttpContext.Session.GetString("LastVisitedPage");

                        if (!string.IsNullOrEmpty(lastPage))
                        {
                            var parts = lastPage.TrimStart('/').Split('/');
                            string controller = parts.Length > 0 ? parts[0] : "Home";
                            string action = parts.Length > 1 ? parts[1] : "Index";

                            return RedirectToAction(action, controller);
                        }

                        return RedirectToAction("Index", "Home");
                    }

                    // ✅ STEP 3: Rights set karo
                    var LastVisitedPage = urlToFind;
                    HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);

                    bool bAdd = false, bUpdate = false, bDelete = false, bView = false;

                    foreach (PageAction pa in filteredItems)
                    {
                        var action = pa.Text.ToUpper();

                        if (action == "ADD") bAdd = true;
                        else if (action == "VIEW") bView = true;
                        else if (action == "UPDATE") bUpdate = true;
                        else if (action == "DELETE") bDelete = true;
                    }

                    ViewBag.ADD = bAdd;
                    ViewBag.UPDATE = bUpdate;
                    ViewBag.DELETE = bDelete;
                    ViewBag.VIEW = bView;
                }

                var uploadsFolder = _configuration["FileUploadPath"];
                ViewBag.UploadsFolder = uploadsFolder;
                ViewBag.viewmode = true;
                ViewBag.isEnabled = false;
                DPAO_AccountOpeningMaster master = new DPAO_AccountOpeningMaster();

                DPAO_ServiceLog detilCNIC = new DPAO_ServiceLog();
                DPAO_ServiceLog detilSpecyman = new DPAO_ServiceLog();
                DPAO_ServiceLog detilEmail = new DPAO_ServiceLog();
                DPAO_ServiceLog detilnumber = new DPAO_ServiceLog();
                DPAO_ServiceLog detilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog detilblacklist = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilblacklist = new DPAO_ServiceLog();

                string endpoint = _configuration.GetSection("GetByIdMaster").Value + "/" + Id + "?spName=DPAO_GetAccountMasterData";
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        if (res.IsSuccessStatusCode)
                        {

                            var data = await res.Content.ReadAsStringAsync();
                            data = data.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<DPAO_AccountOpeningMaster>>(data);
                            var singleItem = obj.FirstOrDefault();
                            //singleItem.FormCode



                            if (singleItem != null)
                            {
                                TempData["PageMappings"] = null;
                                TempData.Keep("PageMappings");
                                List<FormPageMapping> mapping = await GetFormCodeFromDB("1", "26", "210217", null);
                                string email = "";
                                string nic = "";
                                string mobilnumber = "";
                                string applicantname = "";
                                TempData["PageMappings"] = JsonConvert.SerializeObject(mapping);
                                TempData.Keep("PageMappings");
                                ViewBag.PageMappings = mapping;
                                singleItem.AccountDetail = await GetDetailsAsync(singleItem.Id);
                                foreach (var item in singleItem.AccountDetail)
                                {
                                    email = item.EmailAddressParticipate;
                                    nic = item.NIC;
                                    mobilnumber = item.MobileNumberPaticipate;
                                    applicantname = item.FullName;

                                }
                                HttpContext.Session.SetString("SysGenCode", singleItem.FormCode.Trim());

                                //detilEmail = await CheckApiDataFromDB(singleItem.FormCode, email, null, null, null, null);
                                //detilCNIC = await CheckApiDataFromDB(singleItem.FormCode, null, nic, null, null, null);
                                //detilnumber = await CheckApiDataFromDB(singleItem.FormCode, null, null, mobilnumber, null, null);
                                //detilcompliance = await CheckApiDataFromDB(singleItem.FormCode, null, null, null, applicantname, null);
                                //detilblacklist = await CheckApiDataFromDB(singleItem.FormCode, null, null, null, null, applicantname);
                                detilCNIC = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.NIC.ToString());
                                detilEmail = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.E.ToString());
                                detilnumber = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.PMD.ToString());
                                detilSpecyman = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.SM.ToString());
                                detilblacklist = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.BL.ToString());
                                detilcompliance = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.CL.ToString());
                                NOKdetilblacklist = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.NOKBL.ToString());
                                NOKdetilcompliance = await CheckAPIsServiceStatus(singleItem.FormCode, LogType.NOKCL.ToString());


                                ViewData["NICData"] = (detilCNIC?.Score == 100) ? "Success" : "Failed";
                                ViewData["NICMessage"] = detilCNIC?.RefText3;

                                ViewData["EmailData"] = (detilEmail?.Score == 100) ? "Success" : "Failed";
                                ViewData["EmailMessage"] = detilEmail?.RefText3;

                                ViewData["NumberData"] = (detilnumber?.Score == 100) ? "Success" : "Failed";
                                ViewData["NumberMessage"] = detilnumber?.RefText3;

                                ViewData["ComplianceData"] = (detilcompliance?.Score == 100) ? "Success" : "Failed";
                                ViewData["ComplianceMessage"] = detilcompliance?.RefText3;

                                ViewData["NOKComplianceData"] = (NOKdetilcompliance?.Score == 100) ? "Success" : "Failed";
                                ViewData["NOKComplianceMessage"] = NOKdetilcompliance?.RefText3;


                                ViewData["NOKBlacklistData"] = (NOKdetilblacklist?.Score == 100) ? "Success" : "Failed";
                                ViewData["NOKBlacklistMessage"] = NOKdetilblacklist?.RefText3;



                                ViewData["BlacklistData"] = (detilblacklist?.Score == 100) ? "Success" : "Failed";
                                ViewData["BlacklistMessage"] = detilblacklist?.RefText3;

                                ViewData["SpeciMan"] = (detilSpecyman?.Score == 100) ? "Success" : "Failed";
                                ViewData["SpeciManMessage"] = detilSpecyman?.RefText3;




                                return View(singleItem);
                            }
                            return View(singleItem);

                        }
                        else
                        {

                            ViewBag.ErrorMessage = "Error fetching data from the server";
                            return View(master);
                        }
                    }


                }
                //}

            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: Edit(int Id) controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                return BadRequest();

            }
        }
        private async Task<List<DPAO_AccountOpeningDetail>> GetDetailsAsync(int Id)
        {
            var details = new List<DPAO_AccountOpeningDetail>();
            string endpoint = _configuration.GetSection("GetByIdDetail").Value + "/" + Id + "?spName=DPAO_GetAccountDetailData";

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var res = await client.GetAsync(endpoint);
                if (res.IsSuccessStatusCode)
                {
                    var data = await res.Content.ReadAsStringAsync();
                    data = data.Replace("{}", "null");
                    details = JsonConvert.DeserializeObject<List<DPAO_AccountOpeningDetail>>(data);
                }
            }

            return details;


        }


        private async Task<List<AccountRequestStatus>> GetDataAccountRequest(int Id)
        {
            var details = new List<AccountRequestStatus>();
            string endpoint = _configuration.GetSection("GetByIdDataAccountRequest").Value + "/" + Id + "?spName=SP_GetAccountRequest";

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var res = await client.GetAsync(endpoint);
                if (res.IsSuccessStatusCode)
                {
                    var data = await res.Content.ReadAsStringAsync();
                    data = data.Replace("{}", "null");
                    details = JsonConvert.DeserializeObject<List<AccountRequestStatus>>(data);
                }
            }

            return details;


        }



        public async Task<ActionResult> StatusView([DataSourceRequest] DataSourceRequest request, string FormCode)
        {
            try
            {
                IEnumerable<AccountRequestStatus> room = null;

                #region Jwt Token

                //string endpoint_token = _configuration.GetSection("GatewayRoomAuthUrl").Value;

                //string token = await common.getAuthenticationToken(endpoint_token);

                #endregion
                //Get All Products

                //if (!string.IsNullOrEmpty(token))
                //{
                //string AccountNumber = "35204-4567890-4";
                string endpoint = _configuration.GetSection("GetActionId").Value + "/SerachAccountRequestStatus?FormCode=" + FormCode;


                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    //var responseTask = client.GetAsync(endpoint + "&RecAddBy=" + HttpContext.Session.GetString("UserID").Trim() + "&RequestType=" + AccountNumber);
                    var responseTask = client.GetAsync(endpoint);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var json = await result.Content.ReadAsStringAsync();

                        // Replace empty objects (`{}`) with `null`
                        json = json.Replace("{}", "null");

                        room = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<AccountRequestStatus>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });


                    }
                }
                //}

                if (room == null)
                {
                    room = Enumerable.Empty<AccountRequestStatus>();
                    ModelState.AddModelError(string.Empty, "Server error. Kindly check again later.");
                }
                return Json(room.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: View controller: StatusViewController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                ModelState.AddModelError(string.Empty, "Server error. Kindly check again later.");
                return View();
            }
        }


        public async Task<ActionResult> ComplianceBlacklistView([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                IEnumerable<DPAO_ServiceLog> logs = null;
                string endpoint = _configuration.GetSection("GetBLCLServiceLog").Value;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

                    var result = await client.GetAsync(endpoint);
                    if (result.IsSuccessStatusCode)
                    {
                        var json = await result.Content.ReadAsStringAsync();
                        json = json.Replace("{}", "null");

                        logs = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_ServiceLog>>(json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                }

                logs ??= Enumerable.Empty<DPAO_ServiceLog>();
                return Json(logs.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in ComplianceBlacklistView: {ex}");
                return Json(new DataSourceResult { Errors = "Unable to load master data. Please try again." });
            }
        }



        public async Task<ActionResult> ComplianceBlacklistDetailLogView(int Id, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                IEnumerable<DPAO_ServiceLog> details = null;
                string endpoint = _configuration.GetSection("GetBLCLServiceLogDetail").Value + "/" + Id + "?spName=SP_GetServiceLog_loging";

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

                    var result = await client.GetAsync(endpoint);
                    if (result.IsSuccessStatusCode)
                    {
                        var json = await result.Content.ReadAsStringAsync();
                        json = json.Replace("{}", "null");

                        details = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_ServiceLog>>(json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                }

                details ??= Enumerable.Empty<DPAO_ServiceLog>();
                return Json(details.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in ComplianceBlacklistDetailLogView: {ex}");
                return Json(new DataSourceResult { Errors = "Unable to load detail log data. Please try again." });
            }
        }


        public async Task<ActionResult> View([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                IEnumerable<DPAO_AccountOpeningMaster> room = null;

                #region Jwt Token

                //string endpoint_token = _configuration.GetSection("GatewayRoomAuthUrl").Value;

                //string token = await common.getAuthenticationToken(endpoint_token);

                #endregion
                //Get All Products

                //if (!string.IsNullOrEmpty(token))
                //{
                //string AccountNumber = "35204-4567890-4";
                string endpoint = _configuration.GetSection("GetAccountMaster").Value;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    //var responseTask = client.GetAsync(endpoint + "&RecAddBy=" + HttpContext.Session.GetString("UserID").Trim() + "&RequestType=" + AccountNumber);
                    var responseTask = client.GetAsync(endpoint);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var json = await result.Content.ReadAsStringAsync();

                        // Replace empty objects (`{}`) with `null`
                        json = json.Replace("{}", "null");

                        room = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_AccountOpeningMaster>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });


                    }
                }
                //}

                if (room == null)
                {
                    room = Enumerable.Empty<DPAO_AccountOpeningMaster>();
                    ModelState.AddModelError(string.Empty, "Server error. Kindly check again later.");
                }
                return Json(room.ToDataSourceResult(request));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: View controller: ServiceChargesController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                ModelState.AddModelError(string.Empty, "Server error. Kindly check again later.");
                return View();
            }
        }
        public async Task<JsonResult> GetDropdown(string text)
        {
            #region Get All DropDownValue

            IEnumerable<DPAO_ValueSetDetail> dropd = null;



            string endpoint = _configuration.GetSection("GetSearchtype").Value;

            using (var client = new HttpClient())
            {

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(endpoint);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_ValueSetDetail>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }


            if (dropd == null)
            {
                return Json(new DPAO_ValueSetDetail());
            }

            #endregion

            return Json(dropd.ToList());
        }

        [HttpPost]
        public async Task<ActionResult> UpdateGrid(List<DPAO_AccountOpeningMaster> grid)
        {
            try
            {
                string endpoint = _configuration.GetSection("UpdateYheDataCustomerProfile").Value;
                foreach (var item in grid)
                {
                    if (item.Id == null || item.Id == 0)
                    {
                        item.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"));
                    }
                    else
                    {
                        item.rec_modified_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"));
                    }
                }

                string Result = await common.APIMethodPost(endpoint, "", grid, "POST", common.GenerateToken());
                if (Result == "Success")
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Insertion failed. " + Result);
                    return View(grid);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: Edit controller: SMSChargesController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                ModelState.AddModelError(string.Empty, ex.Message);
                return BadRequest();
            }


        }
        public async Task<List<DPAO_SysGenCode>> GetActionsFromApi(string channel)
        {
            List<DPAO_SysGenCode> actions = new List<DPAO_SysGenCode>();

            try
            {
                // Construct the API endpoint
                string endpoint = _configuration.GetSection("GetActionId").Value + "/SysGenCode?channel=" + channel;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        if (res.IsSuccessStatusCode)
                        {
                            var data = await res.Content.ReadAsStringAsync();
                            data = data.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<DPAO_SysGenCode>>(data);
                            var singleItem = obj.FirstOrDefault();
                            string item = singleItem.SysGenCode;
                            actions = JsonConvert.DeserializeObject<List<DPAO_SysGenCode>>(data);
                        }
                        else
                        {
                            throw new Exception("Error fetching data from the server.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching actions for ID {channel}: {ex.Message}");
                throw; // Rethrow the exception to be handled by the calling function
            }

            return actions; // Return the actions
        }

        public class CNICRequestModel
        {
            public string Cnic { get; set; }
        }

        //[HttpPost]
        //public async Task<IActionResult> VerifyEmail(EmailVerififcationRequest emailVerififcationRequest)
        //{

        //    try
        //    {
        //        {
        //            string endpoint = _configuration.GetSection("EmailVerification").Value;
        //            emailVerififcationRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();
        //            emailVerififcationRequest.ChannelID = 1;
        //            var response = await common.APIMethodPostReturnResponse(endpoint, "", emailVerififcationRequest, "POST", common.GenerateToken());
        //            var responseContent = await response.Content.ReadAsStringAsync();

        //            if (response.IsSuccessStatusCode)
        //            {
        //                // ✅ Deserializing as single object (not list)
        //                var singleItem = JsonConvert.DeserializeObject<EmailVerififcationResponse>(responseContent);

        //                if (singleItem != null)
        //                {
        //                    if(singleItem.Status.Contains("Success"))
        //                    {
        //                        return Json(new
        //                        {
        //                            success = true,
        //                            message = "Email Verified Successfully"

        //                        });
        //                    }
        //                    else
        //                    {
        //                        return Json(new
        //                        {
        //                            success = false,
        //                            message = "Invalid Email Address"

        //                        });
        //                    }


        //                }

        //                return Ok(new { success = false, message = "Email not found." });
        //            }
        //            else
        //            {

        //                return BadRequest(new { success = false, message = "API error" });
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error in Controller : Home && Methode : VerifyEmail : {ex.Message}");
        //        return StatusCode(500, new { message = "Data No Found" });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> VerifyEmail(EmailVerififcationRequest emailVerififcationRequest)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(emailVerififcationRequest.Email))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Email must be required."
                    });
                }
                string endpoint = _configuration.GetSection("EmailVerification").Value;
                emailVerififcationRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim();
                emailVerififcationRequest.ChannelID = 1;

                var response = await common.APIMethodPostReturnResponse(
                    endpoint, "", emailVerififcationRequest, "POST", common.GenerateToken()
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var singleItem = JsonConvert.DeserializeObject<EmailVerififcationResponse>(responseContent);

                    if (singleItem != null)
                    {
                        if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                        {
                            return Ok(new
                            {
                                success = true,
                                message = singleItem.Message
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                success = false,
                                message = singleItem.Message,
                            });
                        }
                    }
                }
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to verify email. Try again later."
                });

            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError($"HTTP Error in VerifyEmail: {httpEx.Message}");
                return StatusCode(502, new
                {
                    success = false,
                    message = "Unable to connect to email service."
                });
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError($"Email verification timeout: {ex.Message}");
                return StatusCode(504, new
                {
                    success = false,
                    message = "Email verification request timedout."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error in VerifyEmail: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Email verification failed due to an unexpected error."
                });
            }
        }

        
        [HttpPost]
        public async Task<IActionResult> GetVerificationDataForCnic(NadraVerificationRequest nadraVerificationRequest)
        {
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            string actionName = ControllerContext.ActionDescriptor.ActionName;

            _logger.LogInformation("Controller: {Controller}, Action: {Action} started at {Time}",
                controllerName, actionName, DateTime.Now);

            try
            {
                if (string.IsNullOrWhiteSpace(nadraVerificationRequest.CNICNo))
                {
                    _logger.LogWarning("CNIC is missing in request.");

                    return BadRequest(new
                    {
                        success = false,
                        message = "CNIC must be required."
                    });
                }

                string endpoint = _configuration.GetSection("NadraVerificationData").Value;

                nadraVerificationRequest.ServiceCode =
                    (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim();

                nadraVerificationRequest.ChannelID = 1;

                _logger.LogInformation("Calling NADRA API. Endpoint: {Endpoint}, CNIC: {CNIC}",
                    endpoint, nadraVerificationRequest.CNICNo);

                var response = await common.APIMethodPostReturnResponse(
                    endpoint,
                    "",
                    nadraVerificationRequest,
                    "POST",
                    common.GenerateToken()
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("NADRA API Response StatusCode: {StatusCode}",
                    response.StatusCode);

                _logger.LogDebug("NADRA API Raw Response: {Response}", responseContent);

                if (response.IsSuccessStatusCode)
                {
                    var singleItem = JsonConvert.DeserializeObject<NadraVerification>(responseContent);

                    if (singleItem != null)
                    {
                        _logger.LogInformation("NADRA response deserialized successfully.");

                        if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogInformation("CNIC verification successful for CNIC: {CNIC}",
                                nadraVerificationRequest.CNICNo);

                            DateTime expiryDate;
                            DateTime.TryParse(singleItem.DateOfExpiry, new CultureInfo("en-US"),
                                              DateTimeStyles.None, out expiryDate);

                            return Json(new
                            {
                                success = true,
                                message = singleItem.Message,
                                data = new
                                {
                                    FullName = singleItem.FullName,
                                    FatherName = singleItem.FatherName,
                                    PlaceOfBirth = singleItem.PlaceOfBirth,
                                    CountryOfResidence = singleItem.CountryOfResidence,
                                    PresentAddress = singleItem.PresentAddress,
                                    PermanentAddress = singleItem.PermanentAddress,
                                    ContactNumber = singleItem.ContactNumber,
                                    Gender = singleItem.Gender,
                                    DateOfExpiry = expiryDate == DateTime.MinValue
                                   ? ""
                                   : expiryDate.ToString("dd-MM-yyyy"),
                                }
                            });

                            //return Json(new
                            //{
                            //    success = true,
                            //    message = singleItem.Message,
                            //    data = new
                            //    {
                            //        FullName = singleItem.FullName,
                            //        FatherName = singleItem.FatherName,
                            //        PlaceOfBirth = singleItem.PlaceOfBirth,
                            //        CountryOfResidence = singleItem.CountryOfResidence,
                            //        PresentAddress = singleItem.PresentAddress,
                            //        PermanentAddress = singleItem.PermanentAddress,
                            //        ContactNumber = singleItem.ContactNumber,
                            //        Gender = singleItem.Gender,
                            //        DateOfExpiry = DateTime.Parse(singleItem.DateOfExpiry)
                            //                            .ToString("dd-MM-yyyy"),
                            //    }
                            //});
                        }
                        else
                        {
                            _logger.LogWarning("CNIC verification failed. Message: {Message}",
                                singleItem.Message);

                            return Ok(new
                            {
                                success = false,
                                message = singleItem.Message
                            });
                        }
                    }

                    _logger.LogError("NADRA API returned empty or null object.");
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Unable to verify email. Try again later."
                    });
                }

                _logger.LogError("NADRA API call failed. StatusCode: {StatusCode}",
                    response.StatusCode);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to verify email. Try again later."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Exception in Controller: {Controller}, Action: {Action}",
                    controllerName, actionName);

                return StatusCode(500, new
                {
                    message = "Invalid CNIC Number"
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> GetVerificationDataForCnic1(string CNIC)
        {
            try
            {
                NadraVerification nadra = new NadraVerification();
                string serviceCode = HttpContext.Session.GetString("SysGenCode");
                DPAO_ServiceLog log = new DPAO_ServiceLog();

                // ⚠️ If data not found in DB, then call external API
                string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/NadraData?CNIC=" + CNIC;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        int score = 0;
                        string StatusCode = "";
                        string LogTyp = LogType.NIC.ToString();
                        string responseContent = await res.Content.ReadAsStringAsync();

                        if (res.IsSuccessStatusCode)
                        {
                            responseContent = responseContent.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<NadraVerification>>(responseContent);
                            var singleItem = obj?.FirstOrDefault();

                            if (singleItem != null)
                            {
                                score = 100;
                                StatusCode = "10001";
                                // Save API Response to DB
                                await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, null, null, null, endpoint, responseContent, null, LogTyp);

                                return Json(new
                                {
                                    success = true,
                                    data = new
                                    {
                                        FullName = singleItem.FullName,
                                        FatherName = singleItem.FatherName,
                                        MotherName = singleItem.MotherName,
                                        DateOfBirth = DateTime.Parse(singleItem.DateOfBirth).ToString("yyyy-MM-dd"),
                                        PlaceOfBirth = singleItem.PlaceOfBirth,
                                        Nationality = singleItem.Nationality,
                                        Religion = singleItem.Religion,
                                        CountryOfResidence = singleItem.CountryOfResidence,
                                        Gender = singleItem.Gender,
                                        ExpiryDate = DateTime.Parse(singleItem.DateOfExpiry).ToString("yyyy-MM-dd"),
                                        DateOfIssue = DateTime.Parse(singleItem.DateOfIssue).ToString("yyyy-MM-dd"),
                                    }
                                });
                            }
                            else
                            {
                                // Save if no data found
                                StatusCode = "10502";
                                await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, null, null, null, endpoint, responseContent, null, LogTyp);
                                return Json(new { success = false, message = "No data found for this CNIC" });
                            }
                        }
                        else
                        {
                            // Save if API failed
                            StatusCode = "10503";
                            await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, null, null, null, endpoint, responseContent, null, LogTyp);
                            return Json(new { success = false, message = "Error fetching data from API" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error verifying CNIC {CNIC}: {ex.Message}");
                return Json(new { success = false, message = "Internal server error while verifying CNIC" });
            }
        }


        public class CompliaceModel
        {
            public string? CNIC { get; set; }
            public string? name { get; set; }
            public int Score { get; set; }
            public string? Rank { get; set; }

        }


        public async Task<JsonResult> GetCIFByCNIC2(string CNIC)
        {
            try
            {
                // CNIC cleanup
                CNIC = CNIC.Replace("-", "").Trim();

                string endpoint = _configuration.GetSection("GetCIF").Value + "/CIf?CNIC=" + CNIC;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", common.GenerateToken());

                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        string responseContent = await res.Content.ReadAsStringAsync();

                        if (res.IsSuccessStatusCode)
                        {
                            responseContent = responseContent.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<CIF>>(responseContent);

                            if (obj != null && obj.Any())
                            {
                                // Sirf dropdown list banake return kar rahe hain
                                var resultList = obj.Select(x => new
                                {
                                    CIFNo = x.CIFNo,
                                    Value = x.AccountNumber
                                }).ToList();

                                return Json(resultList); // <-- direct array
                            }
                        }
                    }
                }

                // Agar kuch nahi mila
                return Json(new List<object>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading CIF for CNIC {CNIC}: {ex.Message}");
                return Json(new List<object>());
            }
        }


        public class AccountCheckResponse
        {
            public string Result { get; set; }
            public string CIFNO { get; set; }
        }
        public async Task<IActionResult> GetVerifyMobileNumber(string CNIC, string MobileNumber)
        {
            string serviceCode = HttpContext.Session.GetString("SysGenCode");
            try
            {
                // Construct the API endpoint
                MobileNumber = MobileNumber.Replace("-", "");

                string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/NumberVerify?CNIC=" + CNIC + "&MobileNumber=" + MobileNumber;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        int score = 0;
                        string StatusCode = "";
                        string LogTyp = LogType.PMD.ToString();
                        string responseContent = await res.Content.ReadAsStringAsync();

                        if (res.IsSuccessStatusCode)
                        {
                            var data = responseContent.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<MobileNumber>>(data);
                            var singleItem = obj?.FirstOrDefault();

                            if (singleItem != null)
                            {
                                score = 100;
                                StatusCode = "20001";
                                await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, MobileNumber, null, null, endpoint, responseContent, null, LogTyp);

                                return Json(new
                                {
                                    success = true,
                                    data = singleItem
                                });
                            }
                            else
                            {
                                return Json(new { success = false, message = "No data found." });
                            }
                        }
                        else
                        {
                            StatusCode = "20503";
                            await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, MobileNumber, null, null, endpoint, responseContent, null, LogTyp);
                            return Json(new { success = false, message = "API responded with error." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error verifying mobile number for CNIC {CNIC}: {ex.Message}");
                return Json(new { success = false, message = "Internal server error." });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CheckCNICExists([FromBody] CNICRequest model)
        {
            try
            {
                if(model.CNIC == null || model.CNIC.Contains("_"))
                {
                    return null;
                }

                // ✅ Proceed only if valid
                string endpoint = _configuration.GetSection("CheckCNIC").Value;
                
                var response = await common.APIMethodPostReturnResponse(
                    endpoint, "", model, "POST", common.GenerateToken()
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {

                    var items = JsonConvert.DeserializeObject<List<CNICRequest>>(responseContent);
                    var singleItem = items.FirstOrDefault();


                    if (singleItem != null)
                    {
                        if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                        {
                            return Ok(new
                            {
                                success = true,
                                message = singleItem.Message
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                success = false,
                                message = singleItem.Message,
                            });
                        }
                    }
                }
                return StatusCode(502, new
                {
                    success = false,
                    message = "CNIC checking server error. Please enter again"
                });

            }
            catch (HttpRequestException)
            {
                _logger.LogError("HTTP Error while CNIC checking");
                return StatusCode(502, new
                {
                    success = false,
                    message = "Unable to connect to CNIC checking server."
                });
            }
            catch (TaskCanceledException)
            {
                _logger.LogError("CNIC checking request timeout");
                return StatusCode(504, new
                {
                    success = false,
                    message = "CNIC checking request timed out."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error in CheckCompliance: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went wrong during CNIC checking check."
                });
            }
        }

        public class CNICRequest
        {
            public int Id { get; set; }
            public string CNIC { get; set; }
            public string? Status { get; set; }
            public string? TrackingID { get; set; }
            public string? Message { get; set; }
        }
        [HttpPost]
        public async Task<IActionResult> CheckCompliance(ComplianceRequest complianceRequest)
        {
            try
            {
                string endpoint = "";
                // ✅ Basic validation before API call
                if (string.IsNullOrWhiteSpace(complianceRequest.Cnic) || string.IsNullOrWhiteSpace(complianceRequest.name))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Compliance check failed — CNIC and Name required"
                    });
                }

                // ✅ Proceed only if valid
                if(complianceRequest.LogType == "NOKCL")
                     endpoint = _configuration.GetSection("NOKSafeWatch").Value;
                else
                    endpoint = _configuration.GetSection("SafeWatch").Value;
                complianceRequest.ChannelID = 1;
                complianceRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim();

                var response = await common.APIMethodPostReturnResponse(
                    endpoint, "", complianceRequest, "POST", common.GenerateToken()
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var singleItem = JsonConvert.DeserializeObject<ComplianceResponse>(responseContent);



                    if (singleItem != null)
                    {
                        if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                        {
                            return Ok(new
                            {
                                success = true,
                                message = singleItem.Message
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                success = false,
                                message = singleItem.Message,
                            });
                        }
                    }
                }
                return StatusCode(502, new
                {
                    success = false,
                    message = "Compliance server error. Please try again."
                });

            }
            catch (HttpRequestException)
            {
                _logger.LogError("HTTP Error while checking compliance");
                return StatusCode(502, new
                {
                    success = false,
                    message = "Unable to connect to compliance server."
                });
            }
            catch (TaskCanceledException)
            {
                _logger.LogError("Compliance request timeout");
                return StatusCode(504, new
                {
                    success = false,
                    message = "Compliance request timed out."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error in CheckCompliance: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went wrong during compliance check."
                });
            }
        }


        //[HttpPost]
        //public async Task<IActionResult> CheckInBlackList(BlackListRequest blackListRequest)
        //{

        //    try
        //    {




        //        {
        //            // 🔹 METHOD 2: GetVerifyCompliance API
        //            string endpoint = _configuration.GetSection("BlackListManagement").Value;
        //            blackListRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();
        //            blackListRequest.ChannelID = 1;
        //            var response = await common.APIMethodPostReturnResponse(endpoint, "", blackListRequest, "POST", common.GenerateToken());
        //            var responseContent = await response.Content.ReadAsStringAsync();

        //            if (response.IsSuccessStatusCode)
        //            {
        //                // ✅ Deserializing as single object (not list)
        //                var singleItem = JsonConvert.DeserializeObject<BlackListResponse>(responseContent);

        //                if (singleItem != null)
        //                {
        //                    var sco = Convert.ToInt32(singleItem.Response_Code);

        //                    return Ok(new
        //                    {
        //                        success = true,
        //                        data = singleItem
        //                    });
        //                }

        //                return Ok(new { success = false, message = "No data found." });
        //            }
        //            else
        //            {

        //                //await SaveApiResponseRequest(serviceCode, statusCode, score, null, safeWatchRequest.Cnic, null, safeWatchRequest.name, null, endpoint, responseContent, null, logType);
        //                return BadRequest(new { success = false, message = "API error" });
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error in CheckInBlackList: {ex.Message}");
        //        return StatusCode(500, new { message = "Invalid for blacklist" });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> CheckInBlackList(BlackListRequest blackListRequest)
        {
            try
            {
                // 🔹 Prepare API details
                string endpoint = "";
                if (string.IsNullOrWhiteSpace(blackListRequest.CNIC) || string.IsNullOrWhiteSpace(blackListRequest.MobileNumber))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "CNIC and Number must be required"
                    });
                }

                if(blackListRequest.LogType == "NOKBL")
                    endpoint = _configuration.GetSection("BlackListManagementNOK").Value;
                else
                    endpoint = _configuration.GetSection("BlackListManagement").Value;

                blackListRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim();
                blackListRequest.ChannelID = 1;

                // 🔹 Call API
                var response = await common.APIMethodPostReturnResponse(
                    endpoint, "", blackListRequest, "POST", common.GenerateToken()
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var singleItem = JsonConvert.DeserializeObject<BlackListResponse>(responseContent);

                    if (singleItem != null)
                    {
                        if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                        {
                            return Ok(new
                            {
                                success = true,
                                message = singleItem.Message
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                success = false,
                                message = singleItem.Message,
                            });
                        }
                    }
                }

                return StatusCode(502, new
                {
                    success = false,

                    message = "Unable to verify Blacklist."
                });
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError($"HTTP error in CheckInBlackList: {httpEx.Message}");
                return StatusCode(502, new
                {
                    success = false,
                    message = "Unable to connect to blacklist service."
                });
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError($"Blacklist verification timeout: {ex.Message}");
                return StatusCode(504, new
                {
                    success = false,
                    message = "BlacklistVerfication request time out."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error in CheckInBlackList: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error,during blacklist verification"
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> IsAccountOpened([FromBody] AccountOpenRequest accountOpenRequest)
        {

            try
            {




                {

                    accountOpenRequest.ChannelID = 1;
                    string endpoint = _configuration.GetSection("IsAccountOpened").Value;
                    accountOpenRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();
                    var response = await common.APIMethodPostReturnResponse(endpoint, "", accountOpenRequest, "POST", common.GenerateToken());
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var singleItem = JsonConvert.DeserializeObject<AccountOpenResponse>(responseContent);

                        if (singleItem != null)
                        {


                            return Ok(new
                            {
                                success = true,
                                data = singleItem
                            });
                        }

                        return Ok(new { success = false, message = "No data found." });
                    }
                    else
                    {

                        //await SaveApiResponseRequest(serviceCode, statusCode, score, null, safeWatchRequest.Cnic, null, safeWatchRequest.name, null, endpoint, responseContent, null, logType);
                        return BadRequest(new { success = false, message = "API error" });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CheckInBlackList: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> PMDVerifications(PMDRequest pMDRequest)
        //{
        //    try
        //    {
        //        {
        //            // 🔹 METHOD 2: GetVerifyCompliance API
        //            pMDRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();
        //            pMDRequest.ChannelID = 1;
        //            string endpoint = _configuration.GetSection("PMDVerification").Value;

        //            var response = await common.APIMethodPostReturnResponse(endpoint, "", pMDRequest, "POST", common.GenerateToken());
        //            var responseContent = await response.Content.ReadAsStringAsync();

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var singleItem = JsonConvert.DeserializeObject<PMDResponse>(responseContent);

        //                if (singleItem != null)
        //                {


        //                    return Ok(new
        //                    {
        //                        success = true,
        //                        data = singleItem
        //                    });
        //                }

        //                return Ok(new { success = false, message = "No data found." });
        //            }
        //            else
        //            {

        //                //await SaveApiResponseRequest(serviceCode, statusCode, score, null, safeWatchRequest.Cnic, null, safeWatchRequest.name, null, endpoint, responseContent, null, logType);
        //                return BadRequest(new { success = false, message = "API error" });
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error in PMDVerofcation: {ex.Message}");
        //        return StatusCode(500, new { message = "Invalid Number" });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> PMDVerifications(PMDRequest pMDRequest)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(pMDRequest.CNIC) || string.IsNullOrWhiteSpace(pMDRequest.MobileNumber))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "CNIC and Number must required."
                    });
                }

                pMDRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim();
                pMDRequest.ChannelID = 1;

                string endpoint = _configuration.GetSection("PMDVerification").Value;

                var response = await common.APIMethodPostReturnResponse(endpoint, "", pMDRequest, "POST", common.GenerateToken());
                var responseContent = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    var singleItem = JsonConvert.DeserializeObject<PMDResponse>(responseContent);

                    if (singleItem != null)
                    {

                        if (singleItem != null)
                        {
                            if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                            {
                                return Ok(new
                                {
                                    success = true,
                                    message = singleItem.Message
                                });
                            }
                            else
                            {
                                return Ok(new
                                {
                                    success = false,
                                    message = singleItem.Message,
                                });
                            }
                        }
                    }

                }
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to verify PMD."
                });

            }
            catch (TaskCanceledException)
            {
                // ✅ Handle timeout separately
                return StatusCode(504, new
                {
                    success = false,
                    message = "PMD verification request timed out."
                });
            }
            catch (HttpRequestException)
            {
                // ✅ Handle API connectivity issues
                return StatusCode(503, new
                {
                    success = false,
                    message = "PMD service unreachable."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in PMDVerification: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "PMD verification failed due to unexpect error."
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> VerifyCitizenNumber(CitizenNumberRequest citizenNumberRequest)
        {
            try
            {
                {
                    citizenNumberRequest.ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();
                    citizenNumberRequest.ChannelID = 1;
                    // 🔹 METHOD 2: GetVerifyCompliance API
                    string endpoint = _configuration.GetSection("VerifyCitizenNumber").Value;

                    var response = await common.APIMethodPostReturnResponse(endpoint, "", citizenNumberRequest, "POST", common.GenerateToken());
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var singleItem = JsonConvert.DeserializeObject<CitizenNumberResponse>(responseContent);

                        if (singleItem != null)
                        {


                            return Ok(new
                            {
                                success = true,
                                data = singleItem
                            });
                        }

                        return Ok(new { success = false, message = "No data found." });
                    }
                    else
                    {

                        //await SaveApiResponseRequest(serviceCode, statusCode, score, null, safeWatchRequest.Cnic, null, safeWatchRequest.name, null, endpoint, responseContent, null, logType);
                        return BadRequest(new { success = false, message = "API error" });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CheckInBlackList: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CIFCreation([FromBody] CifRequest cifRequest)
        {
            try
            {
                {
                    string endpoint = _configuration.GetSection("CIFCreationXML").Value;

                    var response = await common.APIMethodPostReturnResponse(endpoint, "", cifRequest, "POST", common.GenerateToken());
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = JsonConvert.DeserializeObject<List<CifRequest>>(responseContent);
                        var singleItem = obj?.FirstOrDefault();

                        if (singleItem != null)
                        {

                            return Ok(new
                            {
                                success = true,
                                data = singleItem
                            });


                        }

                        return Ok(new { success = false, message = "No data found." });
                    }
                    else
                    {
                        return BadRequest(new { success = false, message = "API error" });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CIFCreation: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> AccountCreation([FromBody] CreateAccountRequest createAccountRequest)
        {
            try
            {
                {
                    string endpoint = _configuration.GetSection("CIFCreationXML").Value;

                    var response = await common.APIMethodPostReturnResponse(endpoint, "", createAccountRequest, "POST", common.GenerateToken());
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = JsonConvert.DeserializeObject<List<CreateAccountRequest>>(responseContent);
                        var singleItem = obj?.FirstOrDefault();

                        if (singleItem != null)
                        {

                            return Ok(new
                            {
                                success = true,
                                data = singleItem
                            });


                        }

                        return Ok(new { success = false, message = "No data found." });
                    }
                    else
                    {
                        return BadRequest(new { success = false, message = "API error" });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AccountCreation: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }




        //mssining error number
        [HttpPost]
        public async Task<IActionResult> AKSATranslate([FromBody] AksaTranslateRequest aksaTranslateRequest)
        {
            string serviceCode = HttpContext?.Session?.GetString("SysGenCode") ?? "";
            string logType = LogType.PMD.ToString();
            int score = 0;
            string statusCode;

            try
            {
                bool isProduction = _configuration.GetValue<bool>("EnvironmentSettings:Production");

                if (isProduction)
                {
                    // 🔹 METHOD 1: BlackListManagement API
                    string apiUrl = _configuration.GetSection("AKSA").Value;
                    string requestJson = JsonConvert.SerializeObject(aksaTranslateRequest);

                    var (success, responseContent) = await PostApiAsync(apiUrl, requestJson);

                    if (success)
                    {
                        score = 100;
                        statusCode = "20001";

                        var apiResponse = JsonConvert.DeserializeObject<AksaTranslateResponse>(responseContent);

                        //await SaveApiResponseRequest(serviceCode, statusCode, score, null, verifyCitizenNumberRequest.CITIZEN_NUMBER, requestJson, null, null, apiUrl, responseContent, null, logType);
                        return Ok(apiResponse);
                    }
                    else
                    {
                        statusCode = "20503";
                        //await SaveApiResponseRequest(serviceCode, statusCode, score, null, verifyCitizenNumberRequest.CITIZEN_NUMBER, requestJson, null, null, apiUrl, responseContent, null, logType);
                        return BadRequest(new { message = "API call failed" });
                    }
                }
                else
                {
                    // 🔹 METHOD 2: GetVerifyCompliance API
                    string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/NumberVerify";
                    //string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/NumberVerify?CNIC=" + CNIC + "&MobileNumber=" + MobileNumber;
                    string requestJson = JsonConvert.SerializeObject(aksaTranslateRequest);

                    var response = await common.APIMethodPostReturnResponse(endpoint, "", aksaTranslateRequest, "POST", common.GenerateToken());
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = JsonConvert.DeserializeObject<List<AksaTranslateResponse>>(responseContent);
                        var singleItem = obj?.FirstOrDefault();

                        if (singleItem != null)
                        {


                            score = 100;
                            statusCode = "30001";
                            //        await SaveApiResponseRequest(serviceCode, statusCode, score, null, verifyCitizenNumberRequest.CITIZEN_NUMBER, requestJson, null, null, endpoint, responseContent, null, logType);

                            return Ok(new
                            {
                                success = true,
                                data = singleItem
                            });

                        }
                        else
                        {
                            statusCode = "30502";
                            //         await SaveApiResponseRequest(serviceCode, statusCode, score, null, verifyCitizenNumberRequest.CITIZEN_NUMBER, requestJson, null, null, endpoint, responseContent, null, logType);

                            return Ok(new
                            {
                                success = false,
                                message = "No data found."
                            });
                        }


                    }
                    else
                    {
                        statusCode = "30503";
                        //   await SaveApiResponseRequest(serviceCode, statusCode, score, null, verifyCitizenNumberRequest.CITIZEN_NUMBER, requestJson, null, null, endpoint, responseContent, null, logType);
                        return BadRequest(new { success = false, message = "API error" });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: AKSA controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        //mssining error number


        private async Task<(bool success, string responseContent)> PostApiAsync(string url, string requestJson)
        {
            using var client = new HttpClient();
            var httpContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
            var response = await client.PostAsync(url, httpContent);
            var responseContent = await response.Content.ReadAsStringAsync();
            return (response.IsSuccessStatusCode, responseContent);
        }

        // 🔹 Helper to call GET API
        private async Task<(bool success, string responseContent)> GetApiAsync(string url)
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

            var response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();
            return (response.IsSuccessStatusCode, responseContent);
        }



        //public async Task<IActionResult> CheckSpeciyMan(string CNIC, string Name)
        //{
        //    string serviceCode = HttpContext.Session.GetString("SysGenCode");
        //    try
        //    {
        //        // Construct the API endpoint
        //        string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/CheckSpaciyMan?CNIC=" + CNIC + "&Name=" + Name;

        //        using (var client = new HttpClient())
        //        {
        //            client.Timeout = TimeSpan.FromSeconds(30);
        //            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

        //            using (HttpResponseMessage res = await client.GetAsync(endpoint))
        //            {
        //                int score = 0;
        //                string StatusCode = "";
        //                string LogTyp = LogType.SM.ToString();
        //                string responseContent = await res.Content.ReadAsStringAsync();

        //                if (res.IsSuccessStatusCode)
        //                {
        //                    var data = responseContent.Replace("{}", "null");
        //                    var obj = JsonConvert.DeserializeObject<List<MobileNumber>>(data);
        //                    var singleItem = obj?.FirstOrDefault();

        //                    if (singleItem != null)
        //                    {
        //                        var sco = singleItem.Score;

        //                        if (sco >= 60 && sco <= 100)
        //                        {
        //                            score = 100;
        //                            StatusCode = "50001";
        //                            await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, null, null, null, endpoint, responseContent, Name, LogTyp);

        //                            return Json(new
        //                            {
        //                                success = true,
        //                                data = singleItem
        //                            });
        //                        }
        //                        else
        //                        {

        //                            StatusCode = "50502";
        //                            await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, null, null, null, endpoint, responseContent, Name, LogTyp);

        //                            return Json(new
        //                            {
        //                                success = false,
        //                                message = "specimen is not verified."
        //                            });
        //                        }

        //                    }
        //                    else
        //                    {
        //                        return Json(new { success = false, message = "No data found." });
        //                    }
        //                }
        //                else
        //                {
        //                    StatusCode = "50503";
        //                    await SaveApiResponseRequest(serviceCode, StatusCode, score, null, CNIC, null, null, null, endpoint, responseContent, Name, LogTyp);
        //                    return Json(new { success = false, message = "Invalid specimen." });
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error verifying mobile number for CNIC {CNIC}: {ex.Message}");
        //        return Json(new { success = false, message = "Internal server error." });
        //    }
        //}
        public async Task<IActionResult> CheckSpeciyMan(string CNIC, string Name)
        {
            string serviceCode = HttpContext.Session.GetString("SysGenCode");
            try
            {
                string endpoint = _configuration.GetSection("GetApiDataNic").Value
                                  + "/CheckSpaciyMan?CNIC=" + CNIC + "&Name=" + Name;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        string StatusCode = "";
                        string LogTyp = LogType.SM.ToString();
                        string responseContent = await res.Content.ReadAsStringAsync();

                        if (res.IsSuccessStatusCode)
                        {
                            var data = responseContent.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<MobileNumber>>(data);
                            var singleItem = obj?.FirstOrDefault();

                            if (singleItem != null)
                            {

                                StatusCode = "50001";
                                await SaveApiResponseRequest(serviceCode, StatusCode, null, null, CNIC, null, null, null, endpoint, responseContent, Name, LogTyp);

                                return Json(new
                                {
                                    success = true,
                                    message = "Specimen verified successfully.",
                                    data = singleItem
                                });


                            }
                            else
                            {
                                StatusCode = "50504";
                                await SaveApiResponseRequest(serviceCode, StatusCode, null, null, CNIC, null, null, null, endpoint, responseContent, Name, LogTyp);

                                return Json(new
                                {
                                    success = false,
                                    message = "Invalid specimen data found."
                                });
                            }
                        }
                        else
                        {
                            StatusCode = "50503";
                            await SaveApiResponseRequest(serviceCode, StatusCode, null, null, CNIC, null, null, null, endpoint, responseContent, Name, LogTyp);

                            return Json(new
                            {
                                success = false,
                                message = $"specimen request failed"
                            });
                        }
                    }
                }
            }
            catch (TaskCanceledException)
            {
                _logger.LogError($"Timeout verifying specimen");
                return Json(new { success = false, message = "specimen Request timed out." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error verifying specimen");
                return Json(new { success = false, message = "specimen unexpected error occurred." });
            }
        }

        public async Task<JsonResult> GetCIFByCNIC4(string cnic)
        {
            #region Get All DropDownValue

            //string DropDownParametre = "GNL_Currency4
            IEnumerable<CIF> dropd = null;
            string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/GetCIF?CNIC=" + cnic;


            using (var client = new HttpClient())
            {



                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(endpoint);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<CIF>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }


            if (dropd == null)
            {
                return Json(new CIF());
            }
            var resultList = dropd.Select(x => new
            {
                DisplayText = x.CIFNo + " - " + x.AccountNumber + " - " + x.AccountTitle,
                Value = x.AccountNumber
            });

            #endregion

            return Json(resultList.ToList());
        }


        [HttpPost]
        public async Task<IActionResult> GetCIF(string cnic)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cnic))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "CIF check failed — Required CNIC"
                    });
                }

                string endpoint = _configuration.GetSection("GetCustomerCIF").Value;

                var customerCIFRequest = new CustomerCIFRequest
                {
                    CNIC = cnic,
                    ChannelID = 1,
                    ServiceCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim()
                };

                var response = await common.APIMethodPostReturnResponse(
                    endpoint, "", customerCIFRequest, "POST", common.GenerateToken()
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var singleItem = JsonConvert.DeserializeObject<CustomerCIFResponse>(responseContent);

                    if (singleItem != null)
                    {
                        if (singleItem.Status.Contains("Success", StringComparison.OrdinalIgnoreCase))
                        {
                            // ✅ Deserialize a single CIF object from the API response
                            var singleCIF = System.Text.Json.JsonSerializer.Deserialize<CIF>(
                                responseContent,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                            );

                            // ✅ Prepare dropdown list (even if it has only one item)
                            var resultList = new List<object>();

                            if (singleCIF != null)
                            {
                                resultList.Add(new
                                {
                                    DisplayText = $"{singleCIF.CIFNo}",
                                    Value = singleCIF.AccountNumber
                                });
                            }

                            // ✅ Return success response
                            return Ok(new
                            {
                                success = true,
                                message = singleItem.Message ?? "CIF Found Successfully",
                                dropdown = resultList
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                success = false,
                                message = singleItem.Message
                            });
                        }
                    }
                }

                return StatusCode(502, new
                {
                    success = false,
                    message = "CIF server error. Please try again."
                });
            }
            catch (HttpRequestException)
            {
                _logger.LogError("HTTP Error while checking CIF");
                return StatusCode(502, new
                {
                    success = false,
                    message = "Unable to connect to CIF server."
                });
            }
            catch (TaskCanceledException)
            {
                _logger.LogError("CIF request timeout");
                return StatusCode(504, new
                {
                    success = false,
                    message = "CIF request timed out."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error in CIF: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went wrong during CIF check."
                });
            }
        }


        private async Task<List<CifCreationRequest>> GetCIFCreationDataFromDB()
        {
            int Id = 0;
            var details = new List<CifCreationRequest>();

            string endpoint = _configuration.GetSection("GetCIFCraetionData").Value + "/" + Id + "?spName=[GetCIfCreationData]";
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var res = await client.GetAsync(endpoint);
                if (res.IsSuccessStatusCode)
                {
                    var data = await res.Content.ReadAsStringAsync();
                    data = data.Replace("{}", "null");
                    details = JsonConvert.DeserializeObject<List<CifCreationRequest>>(data);

                }
            }
            return details;
        }





        //[HttpPost]
        //public async Task<IActionResult> GetVerificationDataForCnic(string CNIC)
        //{
        //    try
        //    {
        //        NadraVerification nadra = new NadraVerification();

        //        await CheckApiDataFromDB(HttpContext.Session.GetString("SysGenCode").ToString(), null, CNIC, null, null, null);

        //        string endpoint = _configuration.GetSection("GetApiDataNic").Value + "/NadraData?CNIC=" + CNIC;

        //        using (var client = new HttpClient())
        //        {
        //            client.Timeout = TimeSpan.FromSeconds(30);
        //            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());

        //            using (HttpResponseMessage res = await client.GetAsync(endpoint))
        //            {
        //                int score = 0;
        //                string responseContent = await res.Content.ReadAsStringAsync();

        //                if (res.IsSuccessStatusCode)
        //                {
        //                    responseContent = responseContent.Replace("{}", "null");
        //                    var obj = JsonConvert.DeserializeObject<List<NadraVerification>>(responseContent);
        //                    var singleItem = obj?.FirstOrDefault();

        //                    if (singleItem != null)
        //                    {
        //                        score = 100;

        //                        // ✅ Save request/response *after* determining score

        //                        await SaveApiResponseRequest(HttpContext.Session.GetString("SysGenCode").ToString(), score, null, CNIC, null, null, null, endpoint, responseContent);

        //                        return Json(new
        //                        {
        //                            success = true,
        //                            data = new
        //                            {
        //                                FullName = singleItem.FullName,
        //                                FatherName = singleItem.FatherName,
        //                                MotherName = singleItem.MotherName,
        //                                DateOfBirth = singleItem.DateOfBirth.ToString("yyyy-MM-dd"),
        //                                PlaceOfBirth = singleItem.PlaceOfBirth,
        //                                Nationality = singleItem.Nationality,
        //                                Religion = singleItem.Religion,
        //                                CountryOfResidence = singleItem.CountryOfResidence,
        //                                Gender = singleItem.Gender,
        //                                DateOfExpiry = singleItem.DateOfExpiry.ToString("yyyy-MM-dd"),
        //                                DateOfIssue = singleItem.DateOfIssue.ToString("yyyy-MM-dd"),
        //                            }
        //                        });
        //                    }
        //                    else
        //                    {
        //                        // ✅ Save request/response even if data not found
        //                        await SaveApiResponseRequest(HttpContext.Session.GetString("SysGenCode").ToString(), score, null, CNIC, null, null, null, endpoint, responseContent);

        //                        return Json(new { success = false, message = "No data found for this CNIC" });
        //                    }
        //                }
        //                else
        //                {
        //                    // ✅ Save on error
        //                    await SaveApiResponseRequest(HttpContext.Session.GetString("SysGenCode").ToString(), score, null, CNIC, null, null, null, endpoint, responseContent);

        //                    return Json(new { success = false, message = "Error fetching data from API" });
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error verifying CNIC {CNIC}: {ex.Message}");
        //        return Json(new { success = false, message = "Internal server error while verifying CNIC" });
        //    }
        //}



        public async Task<ActionResult> GetSysGenCode(string channel)
        {
            DPAO_SysGenCode genCode = new DPAO_SysGenCode();

            string endpoint = _configuration.GetSection("GetActionId").Value + "/SysGenCode?channel=" + channel;


            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                using (HttpResponseMessage res = await client.GetAsync(endpoint))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var data = await res.Content.ReadAsStringAsync();
                        data = data.Replace("{}", "null");

                        var obj = JsonConvert.DeserializeObject<List<DPAO_SysGenCode>>(data);
                        var singleItem = obj.FirstOrDefault();
                        var item = singleItem.SysGenCode;
                        return View(item);
                    }
                    else
                    {
                        //ViewBag.ErrorMessage = "Error fetching data from the server";
                        return View(genCode);
                    }
                }
            }
        }


        //public async Task<ActionResult> CreateAccount(DPAO_AccountOpeningMaster masterdata,string SourceOfIncomeOrOtherField,string SFStatementDeliveryOptions)
        //{
        //    DPAO_AccountOpeningMaster master =  new DPAO_AccountOpeningMaster();
        //    string chennelcode = "BRN";
        //    master.FormCode = GetActionsFromApi(chennelcode).ToString();
        //    return View(master);
        //}
        [HttpPost]
        public IActionResult SpecimenCard([FromBody] SpecimenCardModel model)
        {
            var BranchCode = HttpContext.Session.GetString("BranchCode");
            model.Accounts.ForEach(e => e.BranchCode = BranchCode);
            HttpContext.Session.SetString("Accounts", System.Text.Json.JsonSerializer.Serialize(model.Accounts));
            return Ok();
        }


        [HttpGet]
        public IActionResult SpecimenCard()
        {
            var formCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "");
            var accountsJson = (HttpContext?.Session?.GetString("Accounts") ?? "");

            var accounts = string.IsNullOrEmpty(accountsJson)
                ? new List<AccountInfo>()
                : System.Text.Json.JsonSerializer.Deserialize<List<AccountInfo>>(accountsJson);

            return View(new SpecimenCardModel
            {
                FormCode = formCode,
                Accounts = accounts
            });
        }

        //public IActionResult SpecimenCard()
        // {
        //    return View();
        // }
        public async Task<IActionResult> CreateAccount(string SourceOfIncomeOrOtherField, string SFStatementDeliveryOptions, string NatureOfAccount, string? JointType)
        {
            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }
            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/Index";

                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);

                // ✅ STEP 1: Sirf is page ka data lo
                var filteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                // ❌ agar is page ka koi record hi nahi → NO ACCESS
                if (filteredItems == null || filteredItems.Count == 0)
                {
                    return RedirectToAction("Index", "Home");
                }

                // ✅ STEP 2: Check VIEW access only for THIS PAGE
                bool hasViewAccess = filteredItems.Any(x => x.Text.ToUpper() == "ADD");

                if (!hasViewAccess)
                {
                    var lastPage = HttpContext.Session.GetString("LastVisitedPage");

                    if (!string.IsNullOrEmpty(lastPage))
                    {
                        var parts = lastPage.TrimStart('/').Split('/');
                        string controller = parts.Length > 0 ? parts[0] : "Home";
                        string action = parts.Length > 1 ? parts[1] : "Index";

                        return RedirectToAction(action, controller);
                    }

                    return RedirectToAction("Index", "Home");
                }

                // ✅ STEP 3: Rights set karo
                var LastVisitedPage = urlToFind;
                HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);

                bool bAdd = false, bUpdate = false, bDelete = false, bView = false;

                foreach (PageAction pa in filteredItems)
                {
                    var action = pa.Text.ToUpper();

                    if (action == "ADD") bAdd = true;
                    else if (action == "VIEW") bView = true;
                    else if (action == "UPDATE") bUpdate = true;
                    else if (action == "DELETE") bDelete = true;
                }

                ViewBag.ADD = bAdd;
                ViewBag.UPDATE = bUpdate;
                ViewBag.DELETE = bDelete;
                ViewBag.VIEW = bView;
            }

            ViewBag.viewmode = true;
            ViewBag.isEnabled = false;
            //bool bAdd = false;
            //foreach (PageAction pa in FilteredItems)
            //{
            //    if (pa.Text == "CreateAccount")
            //        bAdd = true;
            //}

            //ViewBag.ADD = bAdd;

            ViewBag.viewmode = false;
            // ✅ yahan rights hone ke baad hamesha yeh execute hoga
            DPAO_AccountOpeningMaster master = new DPAO_AccountOpeningMaster();
            ViewBag.AccounType = SourceOfIncomeOrOtherField;

            string assign = "";
            //string NoofAccplicant = SourceOfIncomeOrOtherField;
            //string SubAccountantType = NatureOfAccount;
            //string NatureOfAccountant = SFStatementDeliveryOptions;
            //accountOpeningMaster.BranchCode = (HttpContext?.Session?.GetString("BracnhCode//") ?? "").Trim().ToString();
            string NoofAccplicant = (HttpContext?.Session?.GetString("AccountType") ?? "");   //TempData["AccountType"]?.ToString();
            string SubAccountantType = (HttpContext?.Session?.GetString("CIfNo") ?? "");  //TempData["CifNo"]?.ToString();
            string NatureOfAccountant = (HttpContext.Session.GetString("NatureOFAccount") ?? "");  //TempData["NatureOfAccount"]?.ToString();
            string JoinType = (HttpContext?.Session?.GetString("JoinType") ?? ""); //TempData["JoinTyp"]?.ToString();

            if (NoofAccplicant != null && SubAccountantType != null && NatureOfAccountant != null)
            {
                List<FormPageMapping> mapping = await GetFormCodeFromDB(SubAccountantType, NatureOfAccountant, NoofAccplicant, JoinType);
                TempData["PageMappings"] = JsonConvert.SerializeObject(mapping);
                TempData.Keep("PageMappings");
                ViewBag.PageMappings = mapping;
            }

            TempData["Applicant"] = assign;
            TempData["TabName"] = "Hazrat";
            TempData.Keep("Applicant");

            string chennelcode = "BRN";
            var result = await GetActionsFromApi(chennelcode);

            // Extract code
            var singleItem = result.FirstOrDefault();
            if (singleItem != null)
            {
                master.FormCode = singleItem.SysGenCode;
                HttpContext.Session.SetString("SysGenCode", master.FormCode.Trim());
            }
            TempData["NatureOfAccount"] = NatureOfAccount;
            TempData["SubAccountType"] = SourceOfIncomeOrOtherField;
            TempData["CifType"] = SFStatementDeliveryOptions;
            TempData.Keep("CifType");
            TempData.Keep("NatureOfAccount");
            TempData.Keep("SubAccountType");

            ViewData["NatureOfAccount"] = SFStatementDeliveryOptions;

            Console.WriteLine($"AccountType:{master.AccountType}");
            Console.WriteLine($"natureofaccount:{master.NatureOfAccount}");
            Console.WriteLine($"CifNo:{master.CifNo}");
            master.AccountType = (HttpContext.Session.GetString("NatureOFAccount") ?? "");
            master.CifNo = (HttpContext?.Session?.GetString("CIfNo") ?? "");
            master.NatureOfAccount = (HttpContext?.Session?.GetString("AccountType") ?? "");
            master.FormCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "");
            ModelState.Clear();
            return View(master);
        }



        public IActionResult DownloadFile(string fileName)
        {
            var uploads = _configuration.GetValue<string>("FileUploadPath");

            if (string.IsNullOrEmpty(uploads))
            {
                uploads = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
            }

            var filePath = Path.Combine(uploads, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return Content("File not found");
            }

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/octet-stream", fileName);
        }



        public IActionResult IndexSecondUser()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateAccount(DPAO_AccountOpeningMaster accountOpeningMaster, string submitType, bool IsChangeTitleEnabled)
        {
            try
            {

                if (HttpContext.Session.GetString("UserID") == null)
                {
                    return RedirectToAction("Login", "LoginModel");
                }
                ViewBag.viewmode = true;
                ViewBag.isEnabled = false;
                var uploads = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);
                var uploadsFolder = _configuration["FileUploadPath"];
                ViewBag.UploadsFolder = uploadsFolder;
                string CardName = "";
                foreach (var detail in accountOpeningMaster.AccountDetail)
                { 
                    CardName = detail.FullName;
                    accountOpeningMaster.CardName = CardName;
                }

                
                if (IsChangeTitleEnabled)
                {
                    accountOpeningMaster.IsChangeAccountTitle = "1011";                    
                }
                DPAO_ServiceLog detilCNIC = new DPAO_ServiceLog();
                DPAO_ServiceLog detilSpecyman = new DPAO_ServiceLog();
                DPAO_ServiceLog detilEmail = new DPAO_ServiceLog();
                DPAO_ServiceLog detilnumber = new DPAO_ServiceLog();
                DPAO_ServiceLog detilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog detilblacklist = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilblacklist = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilcompliance = new DPAO_ServiceLog();
                string email = "";
                string nic = "";
                string mobilnumber = "";
                string applicantname = "";
                bool allScoresValid = true;
                accountOpeningMaster.BranchCode = (HttpContext?.Session?.GetString("BracnhCode") ?? "").Trim().ToString();
                accountOpeningMaster.FormCode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();

                detilCNIC = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NIC.ToString());
                detilEmail = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.E.ToString());
                detilnumber = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.PMD.ToString());
                detilSpecyman = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.SM.ToString());
                detilblacklist = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.BL.ToString());
                detilcompliance = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.CL.ToString());
                NOKdetilblacklist = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NOKBL.ToString());
                NOKdetilcompliance = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NOKCL.ToString());

                ViewData["NICData"] = (detilCNIC?.Score == 100) ? "Success" : "Failed";
                ViewData["NICMessage"] = detilCNIC?.RefText3;

                ViewData["EmailData"] = (detilEmail?.Score == 100) ? "Success" : "Failed";
                ViewData["EmailMessage"] = detilEmail?.RefText3;

                ViewData["NumberData"] = (detilnumber?.Score == 100) ? "Success" : "Failed";
                ViewData["NumberMessage"] = detilnumber?.RefText3;

                ViewData["ComplianceData"] = (detilcompliance?.Score == 100) ? "Success" : "Failed";
                ViewData["ComplianceMessage"] = detilcompliance?.RefText3;

                ViewData["NOKComplianceData"] = (NOKdetilcompliance?.Score == 100) ? "Success" : "Failed";
                ViewData["NOKComplianceMessage"] = NOKdetilcompliance?.RefText3;


                ViewData["BlacklistData"] = (detilblacklist?.Score == 100) ? "Success" : "Failed";
                ViewData["BlacklistMessage"] = detilblacklist?.RefText3;

                ViewData["NOKBlacklistData"] = (NOKdetilblacklist?.Score == 100) ? "Success" : "Failed";
                ViewData["NOKBlacklistMessage"] = NOKdetilblacklist?.RefText3;

                ViewData["SpeciMan"] = (detilSpecyman?.Score == 100) ? "Success" : "Failed";
                ViewData["SpeciManMessage"] = detilSpecyman?.RefText3;


                if (submitType == "submit")
                {

                    var servicecode = accountOpeningMaster.FormCode;

                    if (ModelState.IsValid)
                    {

                        VerifyApiDataClass detialEmail = new VerifyApiDataClass();
                        VerifyApiDataClass detialCNIC = new VerifyApiDataClass();
                        VerifyApiDataClass detailPMD = new VerifyApiDataClass();
                        VerifyApiDataClass detaiilCompliance = new VerifyApiDataClass();
                        VerifyApiDataClass detailBlackList = new VerifyApiDataClass();
                        string endpoint = _configuration.GetSection("CreateAccount").Value;
                        if (accountOpeningMaster.AccountDetail != null)
                        {
                            accountOpeningMaster.AccountDetail.ForEach(e =>
                                e.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"))
                            );

                            foreach (var item in accountOpeningMaster.AccountDetail)
                            {
                                // 🔹 Check Email if provided
                                if (!string.IsNullOrEmpty(item.EmailAddressParticipate))
                                {
                                    detialEmail = await CheckApiDataFromDB(servicecode, item.EmailAddressParticipate, null, null, null, LogType.E.ToString());

                                    if (detialEmail == null || (detialEmail.Score ?? 0) != 100)
                                    {
                                        allScoresValid = false;
                                        ViewData["EmailVerifyFromDB"] = "Email is not verify";
                                        ModelState.AddModelError("", $"Email verification failed for {item.EmailAddressParticipate} — Score must be 100.");
                                        break;
                                    }
                                }

                                // 🔹 Always validate CNIC — must not be null and must pass verification
                                if (string.IsNullOrWhiteSpace(item.NIC))
                                {
                                    allScoresValid = false;
                                    ModelState.AddModelError("", "CNIC is required but missing.");
                                    break;
                                }
                                else
                                {
                                    detialCNIC = await CheckApiDataFromDB(servicecode, null, item.NIC, null, null, LogType.NIC.ToString());


                                    if (detialCNIC == null || (detialCNIC.Score ?? 0) != 100)
                                    {
                                        allScoresValid = false;
                                        ViewData["NICVerifyFromDB"] = "NIC is not verify";
                                        ModelState.AddModelError("", $"CNIC verification failed for {item.NIC} — Score must be 100.");
                                        break;
                                    }
                                }

                                if (string.IsNullOrWhiteSpace(item.MobileNumberPaticipate) && string.IsNullOrWhiteSpace(item.NIC))
                                {
                                    allScoresValid = false;
                                    ModelState.AddModelError("", "BlackList : CNIC AND Number is required but missing.");
                                    break;
                                }
                                else
                                {
                                    detailBlackList = await CheckApiDataFromDB(servicecode, null, item.NIC, item.MobileNumberPaticipate, null, LogType.BL.ToString());

                                    if (detailBlackList == null || (detailBlackList.Score ?? 0) != 100)
                                    {
                                        allScoresValid = false;
                                        ViewData["BLMVerifyFromDB"] = "BLM is not verify";
                                        ModelState.AddModelError("", $"CNIC verification failed for {item.NIC} — Score must be 100.");
                                        break;
                                    }
                                }

                                if (string.IsNullOrWhiteSpace(item.FullName) && string.IsNullOrWhiteSpace(item.NIC))
                                {
                                    allScoresValid = false;
                                    ModelState.AddModelError("", "CNIC AND Name for Compliance is required but missing.");
                                    break;
                                }
                                else
                                {
                                    detaiilCompliance = await CheckApiDataFromDB(servicecode, null, item.NIC, null, item.FullName, LogType.CL.ToString());

                                    if (detaiilCompliance == null || (detaiilCompliance.Score ?? 0) != 100)
                                    {
                                        allScoresValid = false;
                                        ViewData["CLVerifyFromDB"] = "Compliance is not verify";
                                        ModelState.AddModelError("", $"Compliance verification failed for {item.NIC} — Score must be 100.");
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            accountOpeningMaster.AccountDetail = new List<DPAO_AccountOpeningDetail>();
                        }

                        if (!allScoresValid)
                        {
                            ViewBag.ShowDialog = true;
                            ViewBag.DialogType = "error";
                            //ViewBag.DialogMessage = $"{ViewData["EmailVerifyFromDB"]} + {ViewData["NICVerifyFromDB"]} + {ViewData["BLMVerifyFromDB"]} +  {ViewData["CLVerifyFromDB"]} Ensure Your all Verification Success.";
                            ViewBag.DialogMessage = $" Ensure Your all Verification Success.";

                            return View(accountOpeningMaster);
                        }

                        List<DPAO_AccountOpeningDetail> details = new List<DPAO_AccountOpeningDetail>();
                        foreach (var item in details)
                        {
                            if (item.Result == false)
                            {

                            }
                        }

                        //accountOpeningMaster.StatusCode = "1002";
                        accountOpeningMaster.StatusCode = ((char)Status.BranchManager).ToString();
                        accountOpeningMaster.BranchCode = HttpContext.Session.GetString("BranchCode").ToString();
                        accountOpeningMaster.ChannelCode = "1";
                        //accountOpeningMaster.FormCode = HttpContext.Session.GetString("SysGenCode").ToString();
                        accountOpeningMaster.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"));
                        string Result = await common.APIMethodPost(endpoint, "", accountOpeningMaster, "POST", common.GenerateToken());

                        if (Result == "Success")
                        {

                            TempData["ShowDialog"] = true;
                            TempData["DialogType"] = "success";
                            TempData["DialogMessage"] = "🎉 Account create request successfully completed.";
                            TempData["DialogCode"] = accountOpeningMaster.FormCode;

                            TempData["Title"] = "Your application has been submitted successfully.";
                            TempData["MainHeading"] = "🎉 Account Created Successfully!";
                            TempData["ShowPopup"] = true;
                            TempData["TrackingID"] = accountOpeningMaster.FormCode;
                            TempData["AccountTitle"] = accountOpeningMaster.AccountTitle;



                            return RedirectToAction("Index");

                            //return Json(new
                            //{
                            //    Errors = "Queue load karte waqt problem aayi.dobara try karein request ."
                            //});
                        }
                        else
                        {
                            ViewBag.ShowDialog = true; // ✅ same name as used in JS
                            ViewBag.DialogType = "error";
                            ViewBag.DialogMessage = "Please Ensure Your All verificaton Succes AND Full filled All mandatory fields.";
                            ModelState.AddModelError(string.Empty, "Insertion failed. " + Result);


                            //ViewData["ShowDialog"] = true;
                            //ViewData["DialogType"] = "error";
                            //ViewData["DialogMessage"] = "Please full filled all requirement.";
                            ModelState.AddModelError(string.Empty, "Insertion failed. " + Result);
                            return View(accountOpeningMaster);
                        }
                    }
                    else
                    {
                        //TempData["ShowDialog"] = true;
                        //TempData["DialogType"] = "error";
                        //TempData["DialogMessage"] = "Please Filled Requied All Field";


                        ViewBag.ShowDialog = true; // ✅ same name as used in JS
                        ViewBag.DialogType = "error";
                        ViewBag.DialogMessage = "Please Ensure Your All verificaton Succes AND Full filled All mandatory fields.";
                        ModelState.AddModelError(string.Empty, "Insertion failed. ");
                        return View(accountOpeningMaster);
                    }
                }
                else if (submitType == "draft")
                {

                    if (!ModelState.IsValid)
                    {

                        var servicecode = (HttpContext?.Session?.GetString("SysGenCode") ?? "").Trim().ToString();

                        VerifyApiDataClass detialEmail = new VerifyApiDataClass();
                        VerifyApiDataClass detialCNIC = new VerifyApiDataClass();

                        string endpoint = _configuration.GetSection("CreateAccount").Value;
                        if (accountOpeningMaster.AccountDetail != null)
                        {
                            accountOpeningMaster.AccountDetail.ForEach(e =>
                                e.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"))
                            );

                            foreach (var item in accountOpeningMaster.AccountDetail)
                            {
                                // 🔹 Check Email if provided
                                if (!string.IsNullOrEmpty(item.EmailAddressParticipate))
                                {
                                    detialEmail = await CheckApiDataFromDB(servicecode, item.EmailAddressParticipate, null, null, null, LogType.E.ToString());

                                    if (detialEmail == null || (detialEmail.Score ?? 0) != 100)
                                    {
                                        allScoresValid = false;
                                        ModelState.AddModelError("", $"Email verification failed for {item.EmailAddressParticipate} — Score must be 100.");
                                        break;
                                    }
                                }

                                // 🔹 Always validate CNIC — must not be null and must pass verification
                                if (string.IsNullOrWhiteSpace(item.NIC))
                                {
                                    allScoresValid = false;
                                    ModelState.AddModelError("", "CNIC is required but missing.");
                                    break;
                                }
                                else
                                {
                                    detialCNIC = await CheckApiDataFromDB(servicecode, null, item.NIC, null, null, LogType.NIC.ToString());


                                    if (detialCNIC == null || (detialCNIC.Score ?? 0) != 100)
                                    {
                                        allScoresValid = false;
                                        ModelState.AddModelError("", $"CNIC verification failed for {item.NIC} — Score must be 100.");
                                        break;
                                    }
                                }

                                
                            }
                        }
                        else
                        {
                            accountOpeningMaster.AccountDetail = new List<DPAO_AccountOpeningDetail>();
                        }

                        if (!allScoresValid)
                        {
                            ViewBag.ShowDialog = true;
                            ViewBag.DialogType = "error";
                            ViewBag.DialogMessage = "At least valid and verified CNIC record is required to proceed.";

                            return View(accountOpeningMaster);
                        }


                        List<DPAO_AccountOpeningDetail> details = new List<DPAO_AccountOpeningDetail>();

                        accountOpeningMaster.BranchCode = HttpContext.Session.GetString("BranchCode").ToString();
                        accountOpeningMaster.ChannelCode = "1";
                        accountOpeningMaster.FormCode = HttpContext.Session.GetString("SysGenCode").ToString();
                        accountOpeningMaster.StatusCode = ((char)Status.Draft).ToString();
                        accountOpeningMaster.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"));
                        string Result = await common.APIMethodPost(endpoint, "", accountOpeningMaster, "POST", common.GenerateToken());

                        if (Result == "Success")
                        {
                            TempData["ShowDialog"] = true;
                            TempData["DialogType"] = "success";
                            TempData["DialogMessage"] = "Your Request Submit save as Draft.";
                            TempData["DialogCode"] = accountOpeningMaster.FormCode;


                            TempData["Title"] = "Your Request Submit save as Draft.";
                            TempData["MainHeading"] = "🎉 Account Created Successfully!";
                            TempData["ShowPopup"] = true;
                            TempData["TrackingID"] = accountOpeningMaster.FormCode;
                            TempData["AccountTitle"] = accountOpeningMaster.AccountTitle;

                            return RedirectToAction("Index");
                        }
                        else
                        {
                            ViewBag.ShowDialog = true; // ✅ same name as used in JS
                            ViewBag.DialogType = "error";
                            ViewBag.DialogMessage = "Please Filled at least CNIC Data.";
                            ModelState.AddModelError(string.Empty, "Insertion failed. " + Result);
                            return View(accountOpeningMaster);
                        }
                    }
                    else
                    {
                        ViewBag.ShowDialog = true; // ✅ same name as used in JS
                        ViewBag.DialogType = "error";
                        ViewBag.DialogMessage = "Please Fields At least CNIC Data.";
                        ModelState.AddModelError(string.Empty, "Insertion failed. ");
                        return View(accountOpeningMaster);
                    }

                }
                else if (submitType == "submitWithException")
                {

                    //var servicecode =  HttpContext.Session.GetString("SysGenCode").ToString();
                    var servicecode = accountOpeningMaster.FormCode;
                    detilCNIC = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NIC.ToString());
                    detilEmail = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.E.ToString());
                    detilnumber = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.PMD.ToString());
                    detilSpecyman = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.SM.ToString());
                    detilblacklist = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.BL.ToString());
                    detilcompliance = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.CL.ToString());

                    ViewData["NICData"] = (detilCNIC?.Score == 100) ? "Success" : "Failed";
                    ViewData["NICMessage"] = detilCNIC?.RefText3;

                    ViewData["EmailData"] = (detilEmail?.Score == 100) ? "Success" : "Failed";
                    ViewData["EmailMessage"] = detilEmail?.RefText3;

                    ViewData["NumberData"] = (detilnumber?.Score == 100) ? "Success" : "Failed";
                    ViewData["NumberMessage"] = detilnumber?.RefText3;

                    ViewData["ComplianceData"] = (detilcompliance?.Score == 100) ? "Success" : "Failed";
                    ViewData["ComplianceMessage"] = detilcompliance?.RefText3;


                    ViewData["BlacklistData"] = (detilblacklist?.Score == 100) ? "Success" : "Failed";
                    ViewData["BlacklistMessage"] = detilblacklist?.RefText3;

                    ViewData["SpeciMan"] = (detilSpecyman?.Score == 100) ? "Success" : "Failed";
                    ViewData["SpeciManMessage"] = detilSpecyman?.RefText3;





                    if (ModelState.IsValid)
                    {

                        VerifyApiDataClass detialEmail = new VerifyApiDataClass();
                        VerifyApiDataClass detialCNIC = new VerifyApiDataClass();

                        string endpoint = _configuration.GetSection("CreateAccount").Value;
                        //if (accountOpeningMaster.AccountDetail != null)
                        //{
                        //    accountOpeningMaster.AccountDetail.ForEach(e =>
                        //        e.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"))
                        //    );

                        //    foreach (var item in accountOpeningMaster.AccountDetail)
                        //    {
                        //        // 🔹 Check Email if provided
                        //        if (!string.IsNullOrEmpty(item.EmailAddressParticipate))
                        //        {
                        //            detialEmail = await CheckApiDataFromDB(servicecode, item.EmailAddressParticipate, null, null, null, LogType.E.ToString());

                        //            if (detialEmail == null || detialEmail.Score != 100)
                        //            {
                        //                allScoresValid = false;
                        //                ModelState.AddModelError("", $"Email verification failed for {item.EmailAddressParticipate} — Score must be 100.");
                        //                break;
                        //            }
                        //        }

                        //        // 🔹 Always validate CNIC — must not be null and must pass verification
                        //        if (string.IsNullOrWhiteSpace(item.NIC))
                        //        {
                        //            allScoresValid = false;
                        //            ModelState.AddModelError("", "CNIC is required but missing.");
                        //            break;
                        //        }
                        //        else
                        //        {
                        //            detialCNIC = await CheckApiDataFromDB(servicecode, null, item.NIC, null, null, LogType.NIC.ToString());

                        //            if (detialCNIC == null || detialCNIC.Score != 100)
                        //            {
                        //                allScoresValid = false;
                        //                ModelState.AddModelError("", $"CNIC verification failed for {item.NIC} — Score must be 100.");
                        //                break;
                        //            }
                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    accountOpeningMaster.AccountDetail = new List<DPAO_AccountOpeningDetail>();
                        //}

                        if (!allScoresValid)
                        {
                            ViewBag.ShowDialog = true;
                            ViewBag.DialogType = "error";
                            ViewBag.DialogMessage = "Please Ensure Your All verificaton Succes Except BLacklist AND Compliance AND Full filled All mandatory fields.";

                            return View(accountOpeningMaster);
                        }

                        List<DPAO_AccountOpeningDetail> details = new List<DPAO_AccountOpeningDetail>();
                        foreach (var item in details)
                        {
                            if (item.Result == false)
                            {

                            }
                        }

                        //accountOpeningMaster.StatusCode = "1002";
                        accountOpeningMaster.StatusCode = ((char)Status.BranchManager).ToString();
                        accountOpeningMaster.BranchCode = HttpContext.Session.GetString("BranchCode").ToString();
                        accountOpeningMaster.ChannelCode = "1";
                        //accountOpeningMaster.FormCode = HttpContext.Session.GetString("SysGenCode").ToString();
                        accountOpeningMaster.SubmitWithException = "10101";
                        accountOpeningMaster.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID"));
                        string Result = await common.APIMethodPost(endpoint, "", accountOpeningMaster, "POST", common.GenerateToken());

                        if (Result == "Success")
                        {

                            TempData["ShowDialog"] = true;
                            TempData["DialogType"] = "success";
                            TempData["DialogMessage"] = "🎉 Account create request successfully completed.";
                            TempData["DialogCode"] = accountOpeningMaster.FormCode;


                            TempData["Title"] = "Your application has been submitted successfully.";
                            TempData["MainHeading"] = "🎉 Account Created Successfully!";
                            TempData["ShowPopup"] = true;
                            TempData["TrackingID"] = accountOpeningMaster.FormCode;
                            TempData["AccountTitle"] = accountOpeningMaster.AccountTitle;


                            return RedirectToAction("Index");

                            //return Json(new
                            //{
                            //    Errors = "Queue load karte waqt problem aayi.dobara try karein request ."
                            //});
                        }
                        else
                        {

                            TempData["ShowDialog"] = true;
                            TempData["DialogType"] = "error";
                            TempData["DialogMessage"] = "Queue load karte waqt problem aayi. Dobara try karein.";
                            ModelState.AddModelError(string.Empty, "Insertion failed. " + Result);
                            return View(accountOpeningMaster);
                        }
                    }
                    else
                    {
                        //TempData["ShowDialog"] = true;
                        //TempData["DialogType"] = "error";
                        //TempData["DialogMessage"] = "Please Filled Requied All Field";
                        ViewBag.ShowDialog = true; // ✅ same name as used in JS
                        ViewBag.DialogType = "error";
                        ViewBag.DialogMessage = "Please Ensure Your All verificaton Succes Except BLacklist AND Compliance AND Full filled All mandatory fields.";
                        ModelState.AddModelError(string.Empty, "Insertion failed.");
                        return View(accountOpeningMaster);
                    }

                }
                return View(accountOpeningMaster);
            }
            catch (Exception ex)
            {
                ViewBag.ShowDialog = true; // ✅ same name as used in JS
                ViewBag.DialogType = "error";
                ViewBag.DialogMessage = "Please Filled Required All Fields";
                _logger.LogError("Error on method: Create controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + (accountOpeningMaster.FormCode) + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                return View(accountOpeningMaster);
//                return BadRequest();
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(DPAO_AccountOpeningMaster accountOpeningMaster, bool IsChangeTitleEnabled)
        {
            try
            {
                ViewBag.viewmode = true;
                ViewBag.isEnabled = false;
                var uploadsFolder = _configuration["FileUploadPath"];
                ViewBag.UploadsFolder = uploadsFolder;
                if (TempData["CNIC_Front"] != null && !string.IsNullOrEmpty(TempData["CNIC_Front"].ToString()))
                {
                    //accountOpeningMaster.CNIC_Front = TempData["CNIC_Front"].ToString();
                    TempData["CNIC_Front"] = null;
                }
                else if (TempData["CNIC_Back"] != null && !string.IsNullOrEmpty(TempData["CNIC_Back"].ToString()))
                {
                    //accountOpeningMaster.CNIC_Back = TempData["CNIC_Back"].ToString();
                    //TempData["CNIC_Back"] = null;
                }

                if (IsChangeTitleEnabled)
                {
                    //
                }
                else
                {
                    //
                }
                DPAO_ServiceLog detilCNIC = new DPAO_ServiceLog();
                DPAO_ServiceLog detilSpecyman = new DPAO_ServiceLog();
                DPAO_ServiceLog detilEmail = new DPAO_ServiceLog();
                DPAO_ServiceLog detilnumber = new DPAO_ServiceLog();
                DPAO_ServiceLog detilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilcompliance = new DPAO_ServiceLog();
                DPAO_ServiceLog detilblacklist = new DPAO_ServiceLog();
                DPAO_ServiceLog NOKdetilblacklist = new DPAO_ServiceLog();
                string email = "";
                string nic = "";
                string mobilnumber = "";
                string applicantname = "";

                var servicecode = accountOpeningMaster.FormCode;
                detilCNIC = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NIC.ToString());
                detilEmail = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.E.ToString());
                detilnumber = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.PMD.ToString());
                detilSpecyman = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.SM.ToString());
                detilblacklist = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.BL.ToString());
                detilcompliance = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.CL.ToString());
                NOKdetilblacklist = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NOKBL.ToString());
                NOKdetilcompliance = await CheckAPIsServiceStatus(accountOpeningMaster.FormCode, LogType.NOKCL.ToString());

                ViewData["NOKComplianceData"] = (NOKdetilcompliance?.Score == 100) ? "Success" : "Failed";
                ViewData["NOKComplianceMessage"] = NOKdetilcompliance?.RefText3;


                ViewData["NOKBlacklistData"] = (NOKdetilblacklist?.Score == 100) ? "Success" : "Failed";
                ViewData["NOKBlacklistMessage"] = NOKdetilblacklist?.RefText3;


                ViewData["NICData"] = (detilCNIC?.Score == 100) ? "Success" : "Failed";
                ViewData["NICMessage"] = detilCNIC?.RefText3;

                ViewData["EmailData"] = (detilEmail?.Score == 100) ? "Success" : "Failed";
                ViewData["EmailMessage"] = detilEmail?.RefText3;

                ViewData["NumberData"] = (detilnumber?.Score == 100) ? "Success" : "Failed";
                ViewData["NumberMessage"] = detilnumber?.RefText3;

                ViewData["ComplianceData"] = (detilcompliance?.Score == 100) ? "Success" : "Failed";
                ViewData["ComplianceMessage"] = detilcompliance?.RefText3;


                ViewData["BlacklistData"] = (detilblacklist?.Score == 100) ? "Success" : "Failed";
                ViewData["BlacklistMessage"] = detilblacklist?.RefText3;

                ViewData["SpeciMan"] = (detilSpecyman?.Score == 100) ? "Success" : "Failed";
                ViewData["SpeciManMessage"] = detilSpecyman?.RefText3;


                string endpoint = _configuration.GetSection("UpdateAccount").Value;


                if (ModelState.IsValid)
                {

                    MobileNumber detialEmail = new MobileNumber();
                    MobileNumber detialCNIC = new MobileNumber();
                    //bool allScoresValid = true;

                    //if (accountOpeningMaster.AccountDetail != null)
                    //{
                    //    accountOpeningMaster.AccountDetail.ForEach(e => e.rec_add_by = Convert.ToInt32(HttpContext.Session.GetString("UserID")));
                    //    foreach (var item in accountOpeningMaster.AccountDetail)
                    //    {
                    //        if (!string.IsNullOrEmpty(item.EmailAddressParticipate))
                    //        {
                    //            detialEmail = await CheckApiDataFromDB(servicecode, item.EmailAddressParticipate, null, null, null, null);

                    //            if (detialEmail == null || detialEmail.Score != 100)
                    //            {
                    //                allScoresValid = false;
                    //                ModelState.AddModelError("", $"Email verification failed for {item.EmailAddressParticipate} — Score must be 100.");
                    //                break;
                    //            }
                    //        }
                    //        if (!string.IsNullOrEmpty(item.NIC))
                    //        {
                    //            detialCNIC = await CheckApiDataFromDB(servicecode, null, item.NIC, null, null, null);

                    //            if (detialCNIC == null || detialCNIC.Score != 100)
                    //            {
                    //                allScoresValid = false;
                    //                ModelState.AddModelError("", $"CNIC verification failed for {item.NIC} — Score must be 100.");
                    //                break;
                    //            }
                    //        }

                    //    }
                    //}
                    //else
                    //{
                    //    accountOpeningMaster.AccountDetail = new List<DPAO_AccountOpeningDetail>();
                    //}
                    //if (!allScoresValid)
                    //{
                    //    return View(accountOpeningMaster); // stop and return view with error
                    //}

                    List<DPAO_AccountOpeningDetail> details = new List<DPAO_AccountOpeningDetail>();
                    //foreach (var item in details)
                    //{
                    //    if (item.Result == false)
                    //    {

                    //    }
                    //}

                    //accountOpeningMaster.StatusCode = "1002";
                    //    accountOpeningMaster.StatusCode = ((char)Status.Progress).ToString();
                    accountOpeningMaster.StatusCode = ((char)Status.BranchManager).ToString();
                    accountOpeningMaster.rec_modified_by = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "");
                    string Result = await common.APIMethodPost(endpoint, "", accountOpeningMaster, "POST", common.GenerateToken());

                    if (Result == "Success")
                    {

                        

                        TempData["ShowDialog"] = true;
                        TempData["DialogType"] = "success";
                        TempData["DialogMessage"] = "🎉 Account Update request successfully completed.";
                        TempData["DialogCode"] = accountOpeningMaster.FormCode;

                        TempData["Title"] = "Your application has been submitted successfully.";
                        TempData["MainHeading"] = "🎉 Account Created Successfully!";
                        TempData["ShowPopup"] = true;
                        TempData["TrackingID"] = accountOpeningMaster.FormCode;
                        TempData["AccountTitle"] = accountOpeningMaster.AccountTitle;


                        return RedirectToAction("Index");

                        //return Json(new
                        //{
                        //    Errors = "Queue load karte waqt problem aayi.dobara try karein request ."
                        //});
                    }
                    else
                    {

                        ViewBag.ShowDialog = true; // ✅ same name as used in JS
                        ViewBag.DialogType = "error";
                        ViewBag.DialogMessage = "Please Ensure Your All verificaton Succes AND Full filled All mandatory fields.";
                        ModelState.AddModelError(string.Empty, "Insertion failed. " + Result);
                        return View(accountOpeningMaster);
                    }
                }
                else
                {
                    ViewBag.ShowDialog = true; // ✅ same name as used in JS
                    ViewBag.DialogType = "error";
                    ViewBag.DialogMessage = "Please Ensure Your All verificaton Succes AND Full filled All mandatory fields.";
                    ModelState.AddModelError(string.Empty, "Insertion failed.");
                    return View(accountOpeningMaster);
                }




                //return View(accountOpeningMaster);
            }
            catch (Exception ex)
            {
                ViewBag.ShowDialog = true; // ✅ same name as used in JS
                ViewBag.DialogType = "error";
                ViewBag.DialogMessage = "Please Filled Required All Fields And Complete all Validation :Exception";
                _logger.LogError("Error on method: Edit(Post) controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                //return BadRequest();
                return View(accountOpeningMaster);
            }
        }



        private async Task<DPAO_ServiceLog> CheckAPIsServiceStatus(string ServiceCode, string LogType)
        {
            try
            {
                DPAO_ServiceLog master = new DPAO_ServiceLog();
                string endpoint = _configuration.GetSection("GetActionId").Value + "/CheckAPIsServiceStaus?ServiceCode=" + ServiceCode + "&LogType=" + LogType;

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    using (HttpResponseMessage res = await client.GetAsync(endpoint))
                    {
                        if (res.IsSuccessStatusCode)
                        {

                            var data = await res.Content.ReadAsStringAsync();
                            data = data.Replace("{}", "null");
                            var obj = JsonConvert.DeserializeObject<List<DPAO_ServiceLog>>(data);
                            var singleItem = obj?.FirstOrDefault();
                            return singleItem;

                        }
                        else
                        {

                            ViewBag.ErrorMessage = "Error fetching data from the server";
                            return null;
                        }
                    }

                }


            }
            catch (Exception ex)
            {
                _logger.LogError("Error on method: Edit(int Id) controller: HomeController" + "|| User ID" + HttpContext.Session.GetString("UserID") + " for requestID: " + " Exception is: ||" + ex.Message + " Trace: ||" + ex.StackTrace);
                return null;

            }
        }


        public async Task<IActionResult> Index(string? statusMode)
        {
            DPAO_AccountOpeningMaster detail = new DPAO_AccountOpeningMaster();

            Console.WriteLine(detail.FormCode);

            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }

            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/Index";

                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);

                // ✅ STEP 1: Sirf is page ka data lo
                var filteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                // ❌ agar is page ka koi record hi nahi → NO ACCESS
                if (allItems == null || allItems.Count == 0)
                {
                    return RedirectToAction("Index", "Home");
                }

                // ✅ STEP 2: Check VIEW access only for THIS PAGE
                bool hasViewAccess = filteredItems.Any(x => x.Text.ToUpper() == "VIEW");

                if (!hasViewAccess)
                {
                    var lastPage = HttpContext.Session.GetString("LastVisitedPage");

                    if (!string.IsNullOrEmpty(lastPage))
                    {
                        var parts = lastPage.TrimStart('/').Split('/');
                        string controller = parts.Length > 0 ? parts[0] : "Home";
                        string action = parts.Length > 1 ? parts[1] : "Index";

                        return RedirectToAction(action, controller);
                    }

                    return RedirectToAction("Index", "Home");
                }

                // ✅ STEP 3: Rights set karo
                var LastVisitedPage = urlToFind;
                HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);

                bool bAdd = false, bUpdate = false, bDelete = false, bView = false;

                foreach (PageAction pa in filteredItems)
                {
                    var action = pa.Text.ToUpper();

                    if (action == "ADD") bAdd = true;
                    else if (action == "VIEW") bView = true;
                    else if (action == "UPDATE") bUpdate = true;
                    else if (action == "DELETE") bDelete = true;
                }

                ViewBag.ADD = bAdd;
                ViewBag.UPDATE = bUpdate;
                ViewBag.DELETE = bDelete;
                ViewBag.VIEW = bView;
            }

            await _appService.LoadDownTimeDataOnceAsync();

            ViewBag.AppName = _appService.AppName;
            ViewBag.DownTimeList = _appService.DownTimeList;
            ViewBag.LastLoaded = _appService.LastLoadedTime;

            string secondendpoint = _configuration.GetSection("GetActionId")?.Value + "/GetTotalRequests?empCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(secondendpoint);
                responseTask.Wait();
                //ViewBag.RoleCode = (HttpContext.Session.GetString("RoleCode") != null && HttpContext.Session.GetString("RoleCode").ToString().Equals("ADM001")) ? true : false;
                var resultant = responseTask.Result;
                if (resultant.IsSuccessStatusCode)
                {
                    var content = await resultant.Content.ReadAsStringAsync();
                    var keyValueCollection = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                    foreach (var item in keyValueCollection)
                    {
                        if (item.Key.Equals("RequestsInProgress"))
                            ViewBag.TotApprovedReqs = item.Value;
                        else if (item.Key.Equals("RequestOnHold"))
                            ViewBag.TotPendingReqs = item.Value;
                        else if (item.Key.Equals("RequestCompleted"))
                            ViewBag.TotPendingApprovals = item.Value;
                        else if (item.Key.Equals("EmployeesApprovedRequestsAssigend"))
                            ViewBag.TotApprovedByMe = item.Value;
                    }
                }
            }







            ViewBag.ShowPopup = TempData["ShowPopup"] != null && (bool)TempData["ShowPopup"];
            ViewBag.DialogTitle = TempData["Title"];
            ViewBag.MainHeading = TempData["MainHeading"];
            ViewBag.TrackingID = TempData["TrackingID"];
            ViewBag.AccountTitle = TempData["AccountTitle"];



            return View();


        }
        

        
        public async Task<IActionResult> BranchManager()
        {


            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }

            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/BranchManager";

                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);
                //var hasAccess = allItems.Any(item => item.Navigate == urlToFind);
                var allowedActions = new List<string> { "View" };
                var hasAccess = allItems.Any(item => allowedActions.Contains(item.Text));

                var FilteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                if (FilteredItems.Count <= 0) // agar koi right hi nahi mila
                {
                    if (!hasAccess)
                    {
                        // 🔹 Agar access nahi mila → Last visited page par bhejo
                        var lastPage = HttpContext.Session.GetString("LastVisitedPage");
                        if (!string.IsNullOrEmpty(lastPage))
                        {
                            var parts = lastPage.TrimStart('/').Split('/');
                            string controller = parts.Length > 0 ? parts[0] : "Home";
                            string action = parts.Length > 1 ? parts[1] : "Index";

                            return RedirectToAction(action, controller);
                        }
                        // 🔹 Agar last page bhi nahi mila → Home par bhejo
                        return RedirectToAction("Index", "Home");

                    }
                }
                else
                {
                    // ✅ Yaha par user ko access mil gaya hai → LastVisitedPage set karo
                    var LastVisitedPage = "/Home/BranchManager";
                    HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);
                }
            }
            string secondendpoint = _configuration.GetSection("GetActionId")?.Value + "/GetTotalRequests?empCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(secondendpoint);
                responseTask.Wait();
                //ViewBag.RoleCode = (HttpContext.Session.GetString("RoleCode") != null && HttpContext.Session.GetString("RoleCode").ToString().Equals("ADM001")) ? true : false;
                var resultant = responseTask.Result;
                if (resultant.IsSuccessStatusCode)
                {
                    var content = await resultant.Content.ReadAsStringAsync();
                    var keyValueCollection = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                    foreach (var item in keyValueCollection)
                    {
                        if (item.Key.Equals("RequestsInProgress"))
                            ViewBag.TotApprovedReqs = item.Value;
                        else if (item.Key.Equals("RequestOnHold"))
                            ViewBag.TotPendingReqs = item.Value;
                        else if (item.Key.Equals("RequestCompleted"))
                            ViewBag.TotPendingApprovals = item.Value;
                        else if (item.Key.Equals("EmployeesApprovedRequestsAssigend"))
                            ViewBag.TotApprovedByMe = item.Value;
                    }
                }
            }

            ViewBag.ShowPopup = TempData["ShowPopup"] != null && (bool)TempData["ShowPopup"];
            ViewBag.DialogTitle = TempData["Title"]; //"'The request has been approved by the manager and forwarded to the Reviewer user for further processing.";;
            ViewBag.MainHeading = TempData["MainHeading"];
            ViewBag.TrackingID = TempData["TrackingID"];
            ViewBag.AccountTitle = TempData["AccountTitle"];
            return View();



        }

        

        public async Task<IActionResult> Scrutiny()
        {
            DPAO_AccountOpeningMaster detail = new DPAO_AccountOpeningMaster();

            Console.WriteLine(detail.FormCode);

            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }

            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/Scrutiny";

                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);
                //var hasAccess = allItems.Any(item => item.Navigate == urlToFind);
                var allowedActions = new List<string> { "View" };
                var hasAccess = allItems.Any(item => allowedActions.Contains(item.Text));

                var FilteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                if (FilteredItems.Count <= 0)
                {
                    if (!hasAccess)
                    {
                        var lastPage = HttpContext.Session.GetString("LastVisitedPage");
                        if (!string.IsNullOrEmpty(lastPage))
                        {
                            var parts = lastPage.TrimStart('/').Split('/');
                            string controller = parts.Length > 0 ? parts[0] : "Home";
                            string action = parts.Length > 1 ? parts[1] : "Index";

                            return RedirectToAction(action, controller);
                        }

                        return RedirectToAction("Index", "Home");

                    }
                }
                else
                {
                    var LastVisitedPage = "/Home/Scrutiny";
                    HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);
                }
            }
            string secondendpoint = _configuration.GetSection("GetActionId")?.Value + "/GetTotalRequests?empCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(secondendpoint);
                responseTask.Wait();
                //ViewBag.RoleCode = (HttpContext.Session.GetString("RoleCode") != null && HttpContext.Session.GetString("RoleCode").ToString().Equals("ADM001")) ? true : false;
                var resultant = responseTask.Result;
                if (resultant.IsSuccessStatusCode)
                {
                    var content = await resultant.Content.ReadAsStringAsync();
                    var keyValueCollection = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                    foreach (var item in keyValueCollection)
                    {
                        if (item.Key.Equals("RequestsInProgress"))
                            ViewBag.TotApprovedReqs = item.Value;
                        else if (item.Key.Equals("RequestOnHold"))
                            ViewBag.TotPendingReqs = item.Value;
                        else if (item.Key.Equals("RequestCompleted"))
                            ViewBag.TotPendingApprovals = item.Value;
                        else if (item.Key.Equals("EmployeesApprovedRequestsAssigend"))
                            ViewBag.TotApprovedByMe = item.Value;
                    }
                }
            }

            ViewBag.ShowPopup = TempData["ShowPopup"] != null && (bool)TempData["ShowPopup"];
            ViewBag.DialogTitle = TempData["Title"];
            ViewBag.MainHeading = TempData["MainHeading"];
            ViewBag.TrackingID = TempData["TrackingID"];
            ViewBag.AccountTitle = TempData["AccountTitle"];
            return View();
        }


        public async Task<IActionResult> Reviewer()
        {
            DPAO_AccountOpeningMaster detail = new DPAO_AccountOpeningMaster();

            Console.WriteLine(detail.FormCode);

            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }

            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/Reviewer";

                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);
                //var hasAccess = allItems.Any(item => item.Navigate == urlToFind);
                var allowedActions = new List<string> { "View" };
                var hasAccess = allItems.Any(item => allowedActions.Contains(item.Text));

                var FilteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                if (FilteredItems.Count <= 0)
                {
                    if (!hasAccess)
                    {
                        var lastPage = HttpContext.Session.GetString("LastVisitedPage");
                        if (!string.IsNullOrEmpty(lastPage))
                        {
                            var parts = lastPage.TrimStart('/').Split('/');
                            string controller = parts.Length > 0 ? parts[0] : "Home";
                            string action = parts.Length > 1 ? parts[1] : "Index";

                            return RedirectToAction(action, controller);
                        }

                        return RedirectToAction("Index", "Home");

                    }
                }
                else
                {
                    var LastVisitedPage = "/Home/Reviewer";
                    HttpContext.Session.SetString("LastVisitedPage", LastVisitedPage);
                }
            }
            string secondendpoint = _configuration.GetSection("GetActionId")?.Value + "/GetTotalRequests?empCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                var responseTask = client.GetAsync(secondendpoint);
                responseTask.Wait();
                //ViewBag.RoleCode = (HttpContext.Session.GetString("RoleCode") != null && HttpContext.Session.GetString("RoleCode").ToString().Equals("ADM001")) ? true : false;
                var resultant = responseTask.Result;
                if (resultant.IsSuccessStatusCode)
                {
                    var content = await resultant.Content.ReadAsStringAsync();
                    var keyValueCollection = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                    foreach (var item in keyValueCollection)
                    {
                        if (item.Key.Equals("RequestsInProgress"))
                            ViewBag.TotApprovedReqs = item.Value;
                        else if (item.Key.Equals("RequestOnHold"))
                            ViewBag.TotPendingReqs = item.Value;
                        else if (item.Key.Equals("RequestCompleted"))
                            ViewBag.TotPendingApprovals = item.Value;
                        else if (item.Key.Equals("EmployeesApprovedRequestsAssigend"))
                            ViewBag.TotApprovedByMe = item.Value;
                    }
                }
            }

            ViewBag.ShowPopup = TempData["ShowPopup"] != null && (bool)TempData["ShowPopup"];
            ViewBag.DialogTitle = TempData["Title"]; //"'The request has been approved by the manager and forwarded to the Reviewer user for further processing.";;
            ViewBag.MainHeading = TempData["MainHeading"];
            ViewBag.TrackingID = TempData["TrackingID"];
            ViewBag.AccountTitle = TempData["AccountTitle"];
            return View();


        }


        public async Task<IActionResult> IndexUsers()
        {
            DPAO_AccountOpeningMaster detail = new DPAO_AccountOpeningMaster();

            Console.WriteLine(detail.FormCode);

            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }
            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/IndexUsers";
                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);
                // Filter items by NavigateUrl
                var FilteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                if (FilteredItems.Count <= 0)//no rights
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    Boolean bAdd = false, bUpdate = false, bDelete = false, bView = false, bSubmit = false, bWFHistory = false;
                    foreach (PageAction pa in FilteredItems)
                    {
                        if (pa.Text.ToUpper() == "ADD")
                            bAdd = true;
                        else if (pa.Text.ToUpper() == "UPDATE")
                            bUpdate = true;
                        else if (pa.Text.ToUpper() == "DELETE")
                            bDelete = true;
                        else if (pa.Text.ToUpper() == "VIEW")
                            bView = true;
                        else if (pa.Text.ToUpper() == "SUBMIT")
                            bSubmit = true;
                        else if (pa.Text.ToUpper() == "WFHISTORY")
                            bWFHistory = true;
                    }
                    ViewBag.ADD = bAdd;
                    ViewBag.UPDATE = bUpdate;
                    ViewBag.DELETE = bDelete;
                    ViewBag.View = bView;
                    ViewBag.SUBMIT = bSubmit;
                    ViewBag.WFHISTORY = bWFHistory;
                }

                
                return View();
            }
            //string endpoint = _configuration.GetSection("").Value;
            return View();


        }

        public async Task<IActionResult> SuperUser()
        {
            DPAO_AccountOpeningMaster detail = new DPAO_AccountOpeningMaster();

            Console.WriteLine(detail.FormCode);

            if (HttpContext.Session.GetString("UserID") == null)
            {
                return RedirectToAction("Login", "LoginModel");
            }
            if (HttpContext.Session.GetString("ActionValues") != null)
            {
                var serializedData = HttpContext.Session.GetString("ActionValues");
                var urlToFind = "/Home/SuperUser";
                var allItems = JsonConvert.DeserializeObject<List<PageAction>>(serializedData);
                // Filter items by NavigateUrl
                var FilteredItems = allItems
                    .Where(item => item.Navigate == urlToFind)
                    .ToList();

                if (FilteredItems.Count <= 0)//no rights
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    Boolean bAdd = false, bUpdate = false, bDelete = false, bView = false, bSubmit = false, bWFHistory = false;
                    foreach (PageAction pa in FilteredItems)
                    {
                        if (pa.Text.ToUpper() == "ADD")
                            bAdd = true;
                        else if (pa.Text.ToUpper() == "UPDATE")
                            bUpdate = true;
                        else if (pa.Text.ToUpper() == "DELETE")
                            bDelete = true;
                        else if (pa.Text.ToUpper() == "VIEW")
                            bView = true;
                        else if (pa.Text.ToUpper() == "SUBMIT")
                            bSubmit = true;
                        else if (pa.Text.ToUpper() == "WFHISTORY")
                            bWFHistory = true;
                    }
                    ViewBag.ADD = bAdd;
                    ViewBag.UPDATE = bUpdate;
                    ViewBag.DELETE = bDelete;
                    ViewBag.View = bView;
                    ViewBag.SUBMIT = bSubmit;
                    ViewBag.WFHISTORY = bWFHistory;
                }

                string secondendpoint = _configuration.GetSection("GetActionId")?.Value + "/GetTotalRequests?empCode=" + (HttpContext?.Session?.GetString("UserID") ?? "");

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                    var responseTask = client.GetAsync(secondendpoint);
                    responseTask.Wait();
                    //ViewBag.RoleCode = (HttpContext.Session.GetString("RoleCode") != null && HttpContext.Session.GetString("RoleCode").ToString().Equals("ADM001")) ? true : false;
                    var resultant = responseTask.Result;
                    if (resultant.IsSuccessStatusCode)
                    {
                        var content = await resultant.Content.ReadAsStringAsync();
                        var keyValueCollection = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(content);
                        foreach (var item in keyValueCollection)
                        {
                            if (item.Key.Equals("RequestsInProgress"))
                                ViewBag.TotApprovedReqs = item.Value;
                            else if (item.Key.Equals("RequestOnHold"))
                                ViewBag.TotPendingReqs = item.Value;
                            else if (item.Key.Equals("RequestCompleted"))
                                ViewBag.TotPendingApprovals = item.Value;
                            else if (item.Key.Equals("EmployeesApprovedRequestsAssigend"))
                                ViewBag.TotApprovedByMe = item.Value;
                        }
                    }
                }
                return View();
            }
            //string endpoint = _configuration.GetSection("").Value;
            return View();


        }

        public IActionResult ViewMode(int id)
        {

            return View(id);
        }


        public IActionResult PopUpUser(int id)
        {

            return View();
        }


        public IActionResult MultiAccount(int id)
        {

            return View(id);
        }


        public async Task<JsonResult> GetLoadDropdownValueCifType(string parentId)
        {
            #region Get All DropDownValue
            if (string.IsNullOrWhiteSpace(parentId))
            {
                // ✅ Empty but valid response bhejna
                return Json(Enumerable.Empty<DPAO_ValueSetDetail>());
            }

            //string DropDownParametre = "GNL_Currency";
            IEnumerable<DPAO_ValueSetDetail> dropd = null;
            //(HttpContext?.Session?.GetString("UserID") ?? "")
            string endpoint = _configuration.GetSection("GetOnChangeDropDownCifType").Value;

            using (var client = new HttpClient())
            {



                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                //var responseTask = client.GetAsync(endpoint);
                var responseTask = client.GetAsync(endpoint + "&RecAddBy=" + (HttpContext?.Session?.GetString("UserID") ?? "").Trim() + "&RequestType=" + parentId);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_ValueSetDetail>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }


            if (dropd == null)
            {
                return Json(new DPAO_ValueSetDetail());
            }

            #endregion

            return Json(dropd.ToList());
        }




        public async Task<JsonResult> GetLoadDropdownValue(string parentId)
        {
            #region Get All DropDownValue
            if (string.IsNullOrWhiteSpace(parentId))
            {
                // ✅ Empty but valid response bhejna
                return Json(Enumerable.Empty<DPAO_ValueSetDetail>());
            }

            //string DropDownParametre = "GNL_Currency";
            IEnumerable<DPAO_ValueSetDetail> dropd = null;
            //(HttpContext?.Session?.GetString("UserID") ?? "")
            string endpoint = _configuration.GetSection("GetOnChangeDropDown").Value;

            using (var client = new HttpClient())
            {



                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                //var responseTask = client.GetAsync(endpoint);
                var responseTask = client.GetAsync(endpoint + "&RecAddBy=" + (HttpContext?.Session?.GetString("UserID") ?? "").Trim() + "&RequestType=" + parentId);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_ValueSetDetail>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }


            if (dropd == null)
            {
                return Json(new DPAO_ValueSetDetail());
            }

            #endregion

            return Json(dropd.ToList());
        }



        public async Task<JsonResult> GetAccountType(string DropDownParametre)
        {
            #region Get All DropDownValue
            if (string.IsNullOrWhiteSpace(DropDownParametre))
            {
                // ✅ Empty but valid response bhejna
                return Json(Enumerable.Empty<DPAO_ValueSetDetail>());
            }

            //string DropDownParametre = "GNL_Currency";
            IEnumerable<DPAO_ValueSetMaster> dropd = null;
            string endpoint = _configuration.GetSection("GetAccountType").Value;

            using (var client = new HttpClient())
            {



                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", common.GenerateToken());
                //var responseTask = client.GetAsync(endpoint);
                var responseTask = client.GetAsync(endpoint + "&RecAddBy=" + (HttpContext?.Session?.GetString("UserID") ?? "").Trim() + "&RequestType=" + DropDownParametre);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();

                    json = json.Replace("{}", "null");

                    dropd = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DPAO_ValueSetMaster>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }


            if (dropd == null)
            {
                return Json(new DPAO_ValueSetMaster());
            }

            #endregion

            return Json(dropd.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult GetMenu()
        {
            //var xmlData = HttpContext.Session.GetString("MenuXml");
            var MenuJson = (HttpContext?.Session?.GetString("MenuJson") ?? "");
            //XmlDocument xmlDoc = new XmlDocument();
            //xmlDoc.LoadXml(xmlData);
            var menus = JsonConvert.DeserializeObject<List<MenuItem>>(MenuJson);
            //var jsonData = JsonConvert.SerializeXmlNode(xmlDoc, Newtonsoft.Json.Formatting.None, true);
            //var allItems = JsonConvert.DeserializeObject<List<MenuItem>>(serializedData);
            var items = new List<MenuItem>
            {
                new MenuItem() { MenuID = 1, ParentID = null, Text = "Dashboard", Navigate = "localhost:7034/Home/Index" },
                new MenuItem() { MenuID = 2, ParentID = null, Text = "Requests", Navigate = "#" },
                new MenuItem() { MenuID = 3, ParentID = 2, Text = "Travel Request", Navigate = "/TravelRequest/Index" },
                new MenuItem() { MenuID = 4, ParentID = 2, Text = "Transport Request", Navigate = "/TransportRequest/Index" }
				// Add more as needed
			};

            // return Json(items);
            return Json(menus);// Content(MenuJson, "application/json"); //Json( MenuJson); // Content(jsonData, "application/json");
        }


    }


    public class MenuItem
    {
        public int MenuID { get; set; }

        public int? ParentID { get; set; }

        public string? Text { get; set; }
        public string? Navigate { get; set; }
        public string? Description { get; set; }
    }


}
