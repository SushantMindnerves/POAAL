using Newtonsoft.Json;
using POAALRequests.DAL;
using POAALRequests.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace POAALRequests.Controllers
{
    public class HomeController : Controller
    {
        RequesterDAL requesterDAL = new RequesterDAL();
        MailConfiguration mailConfiguration = new MailConfiguration();

        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            //if (!_UserInfo.IsValidate)
            //{
            //    return RedirectToAction("Index", "Login", new { isDiffUser = true });
            //}

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            var domainId = _UserInfo.DomainID;
            ViewBag._ECPMyTask = requesterDAL.GetMyTaskData(_UserInfo, "Completed");
            ViewBag._ECPMyInstance = requesterDAL.GetMyInstanceData(domainId);
            ViewBag._ECPMyTaskAll = requesterDAL.GetAllData(_UserInfo);
            ViewBag.QueryToRequesterRequestes = "";
            if (_UserInfo.IsLEGAL)
            {
                ViewBag.QueryToRequesterRequestes = requesterDAL.GetQueryToRequesterRequestes();
            }
            //FillViewBag();
            return View();
        }


        public ActionResult CreateRequest(long RequestId = 0, int ActionBy = 0)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            //if (!_UserInfo.IsValidate)
            //{
            //    return RedirectToAction("Index", "Login", new { isDiffUser = true });
            //}
            RequestDetails requestDetails = new RequestDetails();
            FillViewBag();

            //Get Activity Logs

            ViewBag.History = requesterDAL.GetActivityLog(RequestId);

            //requestDetails = requesterDAL.GetUserData(requestDetails, _UserInfo.DomainID);
            requestDetails = requesterDAL.GetRequestDetails(requestDetails, RequestId);

            List<EntityModel> entityDetails = new List<EntityModel>();
            //requestDetails = requesterDAL.GetUserData(requestDetails, _UserInfo.DomainID);
            entityDetails = requesterDAL.GetCompanyList();

            // Pass the list to the view using ViewBag
            ViewBag.CompanyList = entityDetails;

            requestDetails.fileDetails = requesterDAL.GetECPFiles(requestDetails.RequestId);

            if (string.IsNullOrEmpty(requestDetails.LEGAL_Name) && requestDetails.ON_STAGE > CommonConstants.ON_STAGE.HOD && (_UserInfo.IsLEGAL))
            {
                requestDetails.LEGAL_Name = _UserInfo.Name;
                requestDetails.LEGAL_DomainId = _UserInfo.DomainID;
                requestDetails.LEGAL_MailId = _UserInfo.EmailId;
                UserInfo user = requesterDAL.GetHODNAMESUserData(_UserInfo.DomainID);
                requestDetails.LEGALHOD_DomainId = user.HODDomainId;
                requestDetails.LEGALHOD_MailId = user.HODMailId;
                requestDetails.LEGALHOD_Name = user.HODName;
            }

            Session["__UserInfo"] = _UserInfo;
            requestDetails.ActionBy = ActionBy;

            return View(requestDetails);

        }

        [HttpPost]
        public ActionResult CreateRequest(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Initiator_Files, IEnumerable<HttpPostedFileBase> Files, IEnumerable<HttpPostedFileBase> Scan_Files, IEnumerable<HttpPostedFileBase> LegalScan_Files, IEnumerable<HttpPostedFileBase> FilesLegalTeam, IEnumerable<HttpPostedFileBase> FilesLegalHOD)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            requestDetails.REQUESTER_DOMAIN_ID = _UserInfo.DomainID;
            requestDetails.REQUESTER_EMAIL_ID = _UserInfo.EmailId;
            requestDetails.Name = _UserInfo.Name;


            if (Request.Form["back"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            else if (Request.Form["save"] != null)
            {
                return SaveRequest(f, requestDetails, Initiator_Files);
            }
            else if (Request.Form["review"] != null)
            {
                return SaveRequestForReturnRequester(f, requestDetails, Files);

            }
            else if (Request.Form["SentToRequester"] != null)
            {
                return RequestSentToRequester(f, requestDetails, Files, Scan_Files);
            }
            else if (Request.Form["SentToDeptHead"] != null)
            {
                return RequestSentToDeptHead(f, requestDetails, Files, Scan_Files);
            }

            else if (Request.Form["sentbacktoRequester"] != null)
            {
                return RequestSentBackToRequester(f, requestDetails, Files, Scan_Files);
            }
            else
            {
                return SubmitRequest(f, requestDetails, Initiator_Files, Files, Scan_Files, LegalScan_Files, FilesLegalTeam, FilesLegalHOD);
            }
        }

        public ActionResult SaveRequest(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Initiator_Files)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            string fileuploadFolderPath = ConfigurationManager.AppSettings["FilePath"].ToString();
            ClsResponse clsResponse = new ClsResponse();
            var domainId = _UserInfo.DomainID;
            var username = _UserInfo.Name;
            long result = 0;
            int Action = 0;

            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;

            try
            {

                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.INITIATOR && requestDetails.ActionBy == CommonConstants.ActionBy.INITIATOR)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.INITIATOR;
                    requestDetails.Status = CommonConstants.STATUS_BY.INITIATOR;
                    result = requesterDAL.InsertRequestDetails(requestDetails, Action, domainId, Initiator_Files, fileuploadFolderPath, username);

                }
                if (result == 0)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not Saved Successfully!!";
                }
                else
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Saved Successfully!!";
                }
            }

            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data Not Saved Successfully!!.";
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Home");
        }

        public ActionResult SaveRequestForReturnRequester(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Files)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            string fileuploadFolderPath = ConfigurationManager.AppSettings["FilePath"].ToString();

            ClsResponse clsResponse = new ClsResponse();

            var domainId = _UserInfo.DomainID;
            var username = _UserInfo.Name;
            long result = 0;
            int Action = 0;

            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;

            try
            {

                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_LEGAL && requestDetails.ActionBy == CommonConstants.ActionBy.RETURN_LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_TO_REQUESTER;
                    requestDetails.Status = CommonConstants.STATUS_BY.RETURN_TO_REQUESTER;
                    result = requesterDAL.ReviewReturnRequest(requestDetails, Action, domainId, Files, fileuploadFolderPath, username);
                    RequestDetails requestDetails5 = new RequestDetails();
                    requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                    mailConfiguration.sendMailInitiator(requestDetails5, _UserInfo, "LEGALTEAMClosed");

                }
                if (result == 0)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not Saved Successfully!!";
                }
                else
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Saved Successfully!!";
                }
            }

            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data Not Saved Successfully!!.";
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Home");
        }

        public ActionResult SubmitRequest(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Initiator_Files, IEnumerable<HttpPostedFileBase> Files, IEnumerable<HttpPostedFileBase> Scan_Files, IEnumerable<HttpPostedFileBase> LegalScan_Files, IEnumerable<HttpPostedFileBase> FilesLegalTeam, IEnumerable<HttpPostedFileBase> FilesLegalHOD)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            ClsResponse clsResponse = new ClsResponse();
            var domainId = _UserInfo.DomainID;
            var username = _UserInfo.Name;
            long result = 0;
            int Action = 1;
            string fileuploadFolderPath = ConfigurationManager.AppSettings["FilePath"].ToString();


            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;

            try
            {

                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.INITIATOR && requestDetails.ActionBy == CommonConstants.ActionBy.INITIATOR)
                {

                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.HOD;
                    requestDetails.Status = CommonConstants.STATUS_BY.HOD;
                    result = requesterDAL.InsertRequestDetails(requestDetails, Action, domainId, Initiator_Files, fileuploadFolderPath, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails1 = new RequestDetails();
                        requestDetails1 = requesterDAL.GetRequestDetails(requestDetails1, result);
                        mailConfiguration.sendMailInitiator(requestDetails1, _UserInfo, "SELF");
                        mailConfiguration.sendMailsToHoD(requestDetails1, _UserInfo);
                    }
                }

                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.HOD && requestDetails.ActionBy == CommonConstants.ActionBy.HOD)
                {
                    if (requestDetails.HODSTATUS == 8)
                    {
                        requestDetails.ON_STAGE = CommonConstants.ON_STAGE.LEGAL;
                        requestDetails.Status = CommonConstants.STATUS_BY.LEGAL;
                        result = requesterDAL.ApproveHODRequestDetails(requestDetails, Action, domainId, username);
                        if (result > 0)
                        {
                            RequestDetails requestDetails2 = new RequestDetails();
                            requestDetails2 = requesterDAL.GetRequestDetails(requestDetails2, result);
                            mailConfiguration.sendMailInitiator(requestDetails2, _UserInfo, "HOD");
                            mailConfiguration.sendMailToLegal(requestDetails2, _UserInfo);
                        }
                    }
                    else
                    {
                        requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_TO_REQUESTER;
                        requestDetails.Status = CommonConstants.STATUS_BY.SendbacktoRequester;
                        result = requesterDAL.RequestSentBackToRequesterbyHOD(requestDetails, Action, domainId, Files, fileuploadFolderPath, username);
                        if (result > 0)
                        {
                            RequestDetails requestDetails5 = new RequestDetails();
                            requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                            mailConfiguration.sendMailInitiator(requestDetails5, _UserInfo, "RETURNHOD");
                            // mailConfiguration.sendMailToLegal(requestDetails5, _UserInfo);
                        }
                    }
                }

                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.LEGAL && requestDetails.ActionBy == CommonConstants.ActionBy.LEGAL)
                {

                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.LEGAL_HOD;
                    requestDetails.Status = CommonConstants.STATUS_BY.LEGAL_HOD;
                    result = requesterDAL.ApproveLegalRequestDetails(requestDetails, Action, domainId, username, FilesLegalTeam, fileuploadFolderPath);
                    if (result > 0)
                    {
                        RequestDetails requestDetails3 = new RequestDetails();
                        requestDetails3 = requesterDAL.GetRequestDetails(requestDetails3, result);
                        mailConfiguration.sendMailInitiator(requestDetails3, _UserInfo, "LEGALTEAM");
                        if (requestDetails3.Status != 10)
                        {
                            mailConfiguration.sendMailToLegalHOD(requestDetails3, _UserInfo);
                        }

                    }

                }

                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.LEGAL_HOD && requestDetails.ActionBy == CommonConstants.ActionBy.LEGAL_HOD)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_LEGAL;
                    requestDetails.Status = CommonConstants.STATUS_BY.RETURN_LEGAL;
                    result = requesterDAL.ApproveLegalHODRequestDetails(requestDetails, Action, domainId, username, FilesLegalHOD, fileuploadFolderPath);

                    if (result > 0)
                    {
                        RequestDetails requestDetails4 = new RequestDetails();
                        requestDetails4 = requesterDAL.GetRequestDetails(requestDetails4, result);

                        if (requestDetails4.Status == CommonConstants.STATUS_BY.QUERY_TO_LEGALTEAM)
                        {
                            mailConfiguration.sendMailInitiator(requestDetails4, _UserInfo, "LEGALTEAMHOD");
                            mailConfiguration.sendMailToLegalforQuery(requestDetails4, _UserInfo);

                        }
                        else
                        {
                            mailConfiguration.sendMailInitiator(requestDetails4, _UserInfo, "LEGALTEAMHOD");
                            mailConfiguration.sendMailToLegal(requestDetails4, _UserInfo);
                        }

                    }

                }
                //else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_LEGAL && requestDetails.ActionBy == CommonConstants.ActionBy.RETURN_LEGAL)
                //{
                //    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_TO_REQUESTER;
                //    requestDetails.Status = CommonConstants.STATUS_BY.RETURN_TO_REQUESTER_FOR_VERIFY;
                //    result = requesterDAL.LegalRequestUpdateData(requestDetails, Action, domainId, Files, fileuploadFolderPath);
                //    if (result > 0)
                //    {
                //        RequestDetails requestDetails5 = new RequestDetails();
                //        requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                //        mailConfiguration.sendMailInitiator(requestDetails5, _UserInfo, "RETURNLEGALTEAM");
                //       // mailConfiguration.sendMailToLegal(requestDetails5, _UserInfo);
                //    }
                //}

                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_TO_REQUESTER && requestDetails.ActionBy == CommonConstants.ActionBy.INITIATOR)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.REQUESTVERIFIREDBYREQUESTER;
                    requestDetails.Status = CommonConstants.STATUS_BY.REQUESTVERIFIREDBYREQUESTER;
                    result = requesterDAL.ApproveReturn_To_RequesterDetails(requestDetails, Action, domainId, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails6 = new RequestDetails();
                        requestDetails6 = requesterDAL.GetRequestDetails(requestDetails6, result);
                        mailConfiguration.sendMailInitiator(requestDetails6, _UserInfo, "Legal_team_app");
                        mailConfiguration.sendMailToLegal(requestDetails6, _UserInfo);
                    }
                }

                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.REQUESTVERIFIREDBYREQUESTER && requestDetails.ActionBy == CommonConstants.ActionBy.LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.DEPT_HEAD;
                    requestDetails.Status = CommonConstants.STATUS_BY.DEPT_HEAD;
                    result = requesterDAL.Sent_request_To_DEPTHEAD(requestDetails, Action, domainId, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails6 = new RequestDetails();
                        requestDetails6 = requesterDAL.GetRequestDetails(requestDetails6, result);
                        mailConfiguration.sendMailInitiator(requestDetails6, _UserInfo, "RETURN_TO_REQUESTER");
                        mailConfiguration.sendMailToDEPT_Head(requestDetails6, _UserInfo);
                    }
                }

                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.DEPT_HEAD && requestDetails.ActionBy == CommonConstants.ActionBy.DEPT_HEAD)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.REQUESTER_AND_LEGAL_TEAM;
                    requestDetails.Status = CommonConstants.STATUS_BY.REQUESTER_AND_LEGAL_TEAM;
                    result = requesterDAL.DeparmentHODRequestUpdateData(requestDetails, Action, domainId, Scan_Files, fileuploadFolderPath, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails7 = new RequestDetails();
                        requestDetails7 = requesterDAL.GetRequestDetails(requestDetails7, result);
                        mailConfiguration.sendMailInitiator(requestDetails7, _UserInfo, "DEPT_HEAD");
                        //if (requestDetails7.Status == 13)
                        //{
                        //    mailConfiguration.sendMailToLegal(requestDetails7, _UserInfo);
                        //}
                        //else
                        //{
                        mailConfiguration.sendMailToLegalForClosure(requestDetails7, _UserInfo);
                        //}

                    }
                }

                //edit for close request 
                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.REQUESTER_AND_LEGAL_TEAM && requestDetails.ActionBy == CommonConstants.ActionBy.LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.CLOSING_STAGE;
                    requestDetails.Status = CommonConstants.STATUS_BY.CLOSING_STAGE;
                    result = requesterDAL.ClosedReturn_To_RequesterDetails(requestDetails, Action, domainId, LegalScan_Files, fileuploadFolderPath, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails8 = new RequestDetails();
                        requestDetails8 = requesterDAL.GetRequestDetails(requestDetails8, result);
                        mailConfiguration.sendMailInitiator(requestDetails8, _UserInfo, "LEGALTEAMClosed");
                    }

                }  
                
                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.CLOSING_STAGE && requestDetails.ActionBy == CommonConstants.ActionBy.LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.FINALCLOSING_STAGE;
                    requestDetails.Status = CommonConstants.STATUS_BY.CLOSING_STAGE;
                    result = requesterDAL.FinalClosedRequestDetails(requestDetails, Action, domainId, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails8 = new RequestDetails();
                        requestDetails8 = requesterDAL.GetRequestDetails(requestDetails8, result);
                        mailConfiguration.sendMailInitiator(requestDetails8, _UserInfo, "FinalLEGALTEAMClosed");
                    }

                }
                
                if (result == 0)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not Saved Successfully!!";
                }
                else
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Saved Successfully!!";
                }
            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data Not Saved Successfully!!.";
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Home");
        }

        public ActionResult RequestSentToRequester(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Files, IEnumerable<HttpPostedFileBase> Scan_Files)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ClsResponse clsResponse = new ClsResponse();
            var domainId = _UserInfo.DomainID;
            var username = _UserInfo.Name;
            long result = 0;
            int Action = 1;
            string fileuploadFolderPath = ConfigurationManager.AppSettings["FilePath"].ToString();


            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;

            try
            {


                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_LEGAL && requestDetails.ActionBy == CommonConstants.ActionBy.RETURN_LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_TO_REQUESTER;
                    requestDetails.Status = CommonConstants.STATUS_BY.RETURN_TO_REQUESTER_FOR_VERIFY;
                    result = requesterDAL.LegalRequestUpdateData(requestDetails, Action, domainId, Files, fileuploadFolderPath, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails5 = new RequestDetails();
                        requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                        mailConfiguration.sendMailInitiator(requestDetails5, _UserInfo, "RETURNLEGALTEAM");
                        // mailConfiguration.sendMailToLegal(requestDetails5, _UserInfo);
                    }
                }
                if (result == 0)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not Saved Successfully!!";
                }
                else
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Saved Successfully!!";
                }
            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data Not Saved Successfully!!.";
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Home");
        }
        public ActionResult RequestSentBackToRequester(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Files, IEnumerable<HttpPostedFileBase> Scan_Files)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ClsResponse clsResponse = new ClsResponse();
            var domainId = _UserInfo.DomainID;
            var username = _UserInfo.Name;
            long result = 0;
            int Action = 1;
            string fileuploadFolderPath = ConfigurationManager.AppSettings["FilePath"].ToString();


            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;

            try
            {


                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_LEGAL && requestDetails.ActionBy == CommonConstants.ActionBy.RETURN_LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_TO_REQUESTER;
                    requestDetails.Status = CommonConstants.STATUS_BY.SendbacktoRequester;
                    result = requesterDAL.LegalRequestSentBackToRequester(requestDetails, Action, domainId, Files, fileuploadFolderPath, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails5 = new RequestDetails();
                        requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                        mailConfiguration.sendMailInitiator(requestDetails5, _UserInfo, "RETURNLEGALTEAM");
                        // mailConfiguration.sendMailToLegal(requestDetails5, _UserInfo);
                    }
                }
                else if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.HOD && requestDetails.ActionBy == CommonConstants.ActionBy.HOD)
                {

                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.RETURN_TO_REQUESTER;
                    requestDetails.Status = CommonConstants.STATUS_BY.SendbacktoRequester;
                    result = requesterDAL.RequestSentBackToRequesterbyHOD(requestDetails, Action, domainId, Files, fileuploadFolderPath, username);
                    if (result > 0)
                    {
                        RequestDetails requestDetails5 = new RequestDetails();
                        requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                        mailConfiguration.sendMailInitiator(requestDetails5, _UserInfo, "RETURNHOD");
                        // mailConfiguration.sendMailToLegal(requestDetails5, _UserInfo);
                    }
                }
                if (result == 0)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not Saved Successfully!!";
                }
                else
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Saved Successfully!!";
                }
            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data Not Saved Successfully!!.";
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Home");
        }


        

        public ActionResult RequestSentToDeptHead(FormCollection f, RequestDetails requestDetails, IEnumerable<HttpPostedFileBase> Files, IEnumerable<HttpPostedFileBase> Scan_Files)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!_UserInfo.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            ClsResponse clsResponse = new ClsResponse();
            var domainId = _UserInfo.DomainID;
            var username = _UserInfo.Name;
            long result = 0;
            int Action = 1;
            string fileuploadFolderPath = ConfigurationManager.AppSettings["FilePath"].ToString();

            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;

            try
            {


                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_LEGAL && requestDetails.ActionBy == CommonConstants.ActionBy.RETURN_LEGAL)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.DEPT_HEAD;
                    requestDetails.Status = CommonConstants.STATUS_BY.DEPT_HEAD;
                    result = requesterDAL.SentRequestDirectToDEPTHEADData(requestDetails, Action, domainId, Files, fileuploadFolderPath, username);

                    if (result > 0)
                    {
                        RequestDetails requestDetails6 = new RequestDetails();
                        requestDetails6 = requesterDAL.GetRequestDetails(requestDetails6, result);
                        mailConfiguration.sendMailInitiator(requestDetails6, _UserInfo, "RETURN_TO_REQUESTER");
                        mailConfiguration.sendMailToDEPT_Head(requestDetails6, _UserInfo);
                    }
                }
                if (result == 0)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not Saved Successfully!!";
                }
                else
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Saved Successfully!!";
                }
            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data Not Saved Successfully!!.";
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Home");
        }

        public ActionResult GetReportingManagerDetails(string EmployeeName)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__UserInfo"];
            SAPDAL sAPDAL = new SAPDAL();
            if (usr != null)
            {
                ClsResponse _Rsp = new ClsResponse();
                try
                {
                    var result = sAPDAL.GetReportingManagerDetails(EmployeeName);
                    string JSONString = string.Empty;
                    if (result != null)
                        JSONString = JsonConvert.SerializeObject(result);

                    _Rsp.sData = JSONString;
                    _Rsp.IsSuccess = true;
                    _Rsp.Msg = "success";

                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    _Rsp.sData = null;
                    _Rsp.IsSuccess = false;
                    _Rsp.Msg = ex.Message.ToString();
                    //Logger.LogException(ex);
                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }



        public void FillViewBag()
        {

            ViewBag.SpecificOrGenerals = requesterDAL.GetSpecificOrGeneralsList();
            ViewBag.POATypes = requesterDAL.GetPOATypesList();
            ViewBag.HODAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.HOD);
            ViewBag.LEGALAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.LEGAL);
            ViewBag.LEGALHODAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.LEGAL_HOD);
            ViewBag.DEPTHEADAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.DEPT_HEAD);

        }

        [HttpPost]
        public ActionResult DeleteFile(int id, string fileName, long RequestId)
        {
            try
            {
                long result = requesterDAL.DeleteFiles(id, RequestId);

                // string path = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["FilePath"].ToString()), fileName);
                string path = ConfigurationManager.AppSettings["FilePath"].ToString() + "/" + fileName;

                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = true, message = "File not found." });
                }
            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        [HttpPost]
        public JsonResult RejectRequest(long RequestId, string rejectReason)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                UserInfo usr = (UserInfo)HttpContext.Session["__UserInfo"];

                if (usr != null)
                {

                    long result = requesterDAL.RejectRequest(RequestId, rejectReason, usr);
                   
                    if (result > 0)
                    {
                        clsResponse.IsSuccess = true;
                        clsResponse.Msg = "Data Saved Successfully!!";
                        TempData["ResultMessage"] = clsResponse;

                        RequestDetails requestDetails5 = new RequestDetails();
                        requestDetails5 = requesterDAL.GetRequestDetails(requestDetails5, result);
                        mailConfiguration.sendMailReject(requestDetails5, usr);
                        return Json(new { success = true });
                    }
                    else
                    {
                        clsResponse.IsWarn = true;
                        clsResponse.Msg = "Data not Saved Successfully!!";
                        TempData["ResultMessage"] = clsResponse;
                        return Json(new { success = true, message = "Something went wrong" });
                    }
                }
                else
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Session Expired!";
                    TempData["ResultMessage"] = clsResponse;
                    return Json(new { success = true, message = "Session Expired!" });

                }

            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Data not Saved Successfully!!";
                TempData["ResultMessage"] = clsResponse;
                return Json(new { success = false, message = ex.Message });
            }
        }

        public FileResult DownloadFile(string filename)
        {
            string filepath = ConfigurationManager.AppSettings["FilePath"].ToString();
            string combinePath = Path.Combine(filepath, filename);
            var stream = new FileStream(combinePath, FileMode.Open);
            return File(stream, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
    }
}