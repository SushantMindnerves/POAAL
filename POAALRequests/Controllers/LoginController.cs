using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using POAALRequests.DAL;
using POAALRequests.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace POAALRequests.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index(bool isDiffUser = false, string DomainId = "")
        {
            UserInfo userInfo = new UserInfo();
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            if (!string.IsNullOrEmpty(DomainId))
            {
                //DomainId=Utility.ConvertFromBase64String(DomainId);
                userInfo.DomainID = DomainId;
                userInfo.Password = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                return ValidateUser(userInfo);
            }
            else if (!isDiffUser)
            {
                DomainId = getUser();
                if (!string.IsNullOrEmpty(DomainId))
                {
                    userInfo.DomainID = DomainId;
                    userInfo.Password = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                    return ValidateUser(userInfo);
                }
            }
            return View(userInfo);
        }

        public ActionResult ValidateOTP()
        {
           
            return View();
        }

        public ActionResult LogOut()
        {
            Session["__UserInfo"] = "";
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        public ActionResult ValidateOTPAjax(string otp)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__UserInfo"];
            if (usr != null)
            {
                ClsResponse _Rsp = new ClsResponse();
                try
                {
                    ValidateUserResponse result=validateAPI(otp);
                    if (result.IsValid)
                    {
                        usr.IsValidate=true;
                        Session["__UserInfo"] = usr;
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return RedirectToAction("Index", "Login", new { isDiffUser = true });
                }
            }
            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        public ActionResult ValidateUser(UserInfo userInfo)
        {
            ClsResponse response = new ClsResponse();
            try
            {
                string AdUserName = string.Empty, AdPWD = string.Empty;
                string MasterPWD = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                // string SpocPWD = ConfigurationManager.AppSettings["SpocPWD"].ToString();//SpocPWD

                if (MasterPWD == userInfo.Password)
                {
                    AdUserName = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                    AdPWD = ConfigurationManager.AppSettings["LDAPPassword"].ToString();
                }
                else
                {
                    AdUserName = userInfo.DomainID;
                    AdPWD = userInfo.Password;
                }
                string domainAndUsername = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                DirectoryEntry entry = new DirectoryEntry(domainAndUsername);
                entry.AuthenticationType = AuthenticationTypes.Secure;
                entry.Username = AdUserName;
                entry.Password = AdPWD;

                //Search for account name
                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + userInfo.DomainID;
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);
                SearchResult srSystem = dsSystem.FindOne();
                if (srSystem == null)
                {
                    throw new Exception("Cannot find user in Active Directory.");
                }

                ResultPropertyValueCollection logon = srSystem.Properties["samaccountname"];
                ResultPropertyValueCollection logonemail = srSystem.Properties["mail"];
                ResultPropertyValueCollection logonname = srSystem.Properties["CN"];
                ResultPropertyValueCollection logondept = srSystem.Properties["Department"];
                ResultPropertyValueCollection EmpID = srSystem.Properties["EmployeeID"];
                ResultPropertyValueCollection PhoneNo = srSystem.Properties["telephonenumber"];
                ResultPropertyValueCollection Company = srSystem.Properties["company"];
                ResultPropertyValueCollection Title = srSystem.Properties["title"];


                if (logondept.Count > 0)
                    userInfo.Department = logondept[0].ToString();

                if (logonname.Count > 0)
                    userInfo.Name = logonname[0].ToString();

                if (logonemail.Count > 0)
                    userInfo.EmailId = logonemail[0].ToString();

                if (EmpID.Count > 0)
                    userInfo.EmpCode = EmpID[0].ToString();

                if (PhoneNo.Count > 0)
                    userInfo.Telephone = PhoneNo[0].ToString();

                if (Company.Count > 0)
                    userInfo.Company = Company[0].ToString();

                if (Title.Count > 0)
                    userInfo.Title = Title[0].ToString();

                // Get Employee Role

                UserDAL objUser = new UserDAL();
                string mDomainID = userInfo.DomainID.Trim().ToLower();

                //string roleid = objUser.GetEmpRoleID(mDomainID);
                //string userid = objUser.GetUserID(mDomainID);

                string mRedirctPath = string.Empty;

                //userInfo.RoleId = roleid;
                //userInfo.userId = userid;
                userInfo.Type = "0";

                userInfo.IsLEGAL = objUser.CheckIsLEGAL(mDomainID);
                userInfo.IsDEPT_HEAD = objUser.CheckDEPT_HEAD(mDomainID);
                userInfo.IsValidate = false;
                //userInfo.IsLEGAL = objUser.CheckISLEGAL(mDomainID);
                //userInfo.IsLEGAL_HOD = objUser.CheckIsLEGAL_HOD(mDomainID);

                
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(userInfo.DomainID), new string[0]);
                HttpContext.User = new GenericPrincipal(new GenericIdentity(userInfo.DomainID), new string[0]);

                 //generateOTP(userInfo);

                 Session["__UserInfo"] = userInfo;

                //return RedirectToAction("ValidateOTP", "Login");
                return RedirectToAction("Index", "Home");
            }
            catch (Exception e)
            {                
                response.IsWarn = true;
                response.Msg = "Invalid username or password !!";
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        void generateOTP(UserInfo userInfo)
        {
            string Application = "POA/AL";
            string URI = ConfigurationManager.AppSettings["GenrateOTPAPI"].ToString();
            string myParameters = @"DomainId=" + userInfo.DomainID + "&applicationKey=" + Application;
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            string username = ConfigurationManager.AppSettings["BasicAuthUser"].ToString();
            string password = ConfigurationManager.AppSettings["BasicAuthPass"].ToString();
            string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));

            using (WebClient wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                wc.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;
                string htmlResult = wc.UploadString(URI, myParameters);

                // Defensive: trim BOM/zero-width characters if any
                htmlResult = htmlResult.Trim('\uFEFF', '\u200B', ' ', '\r', '\n', '\t');

                // Optional: validate it's valid JSON before deserializing
                JToken parsed = JToken.Parse(htmlResult);

                // Deserialize to your model
                ValidateUserRequest result = JsonConvert.DeserializeObject<ValidateUserRequest>(htmlResult);
            }
        }

        ValidateUserResponse validateAPI(string otp)
        {
                UserInfo userInfo = (UserInfo)HttpContext.Session["__UserInfo"];
                ValidateUserResponse result;
                string Application = "POA/AL";
                string URI = ConfigurationManager.AppSettings["ValidateOTPAPI"].ToString();
                string myParameters = @"DomainId=" + userInfo.DomainID + "&applicationKey=" + Application + "&otp="+otp;
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                string username = ConfigurationManager.AppSettings["BasicAuthUser"].ToString();
                string password = ConfigurationManager.AppSettings["BasicAuthPass"].ToString();
                string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));

                using (WebClient wc = new WebClient())
                {
                    wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;
                    string htmlResult = wc.UploadString(URI, myParameters);

                    // Defensive: trim BOM/zero-width characters if any
                    htmlResult = htmlResult.Trim('\uFEFF', '\u200B', ' ', '\r', '\n', '\t');

                    // Optional: validate it's valid JSON before deserializing
                    JToken parsed = JToken.Parse(htmlResult);

                // Deserialize to your model
                result = JsonConvert.DeserializeObject<ValidateUserResponse>(htmlResult);

                }
            return result;
        }

        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            try
            {
                var user = HttpContext.User.Identity as WindowsIdentity;
                if (user != null && user.Name != "")
                {
                    var arr = user.Name.Split('\\');
                    if (arr.Length > 0)
                    {
                        DomainID = arr[1];
                    }
                    else
                    {
                        DomainID = arr[0];
                    }
                }
                return DomainID;
            }
            catch (Exception ex)
            {
               
                throw;
            }
        }
    }
}