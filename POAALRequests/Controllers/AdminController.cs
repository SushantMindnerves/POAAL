using POAALRequests.DAL;
using POAALRequests.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;


namespace POAALRequests.Controllers
{
    public class AdminController : Controller
    {
        RequesterDAL requesterDAL = new RequesterDAL();

        MailConfiguration mailConfiguration = new MailConfiguration();
        // GET: Admin
        public ActionResult CreateAdminRequest(long RequestId = 0, int ActionBy = 0)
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

            RequestDetails requestDetails = new RequestDetails();

            FillViewBag();

            requestDetails = requesterDAL.GetRequestDetails(requestDetails, RequestId);

            List<EntityModel> entityDetails = new List<EntityModel>();
            entityDetails = requesterDAL.GetCompanyList();

            // Pass the list to the view using ViewBag
            ViewBag.CompanyList = entityDetails;

            requestDetails.fileDetails = requesterDAL.GetECPFiles(requestDetails.RequestId);

            requestDetails.LEGAL_Name = _UserInfo.Name;
            requestDetails.LEGAL_DomainId = _UserInfo.DomainID;
            requestDetails.LEGAL_MailId = _UserInfo.EmailId;
            UserInfo user = requesterDAL.GetHODNAMESUserData(_UserInfo.DomainID);
            requestDetails.LEGALHOD_DomainId = user.HODDomainId;
            requestDetails.LEGALHOD_MailId = user.HODMailId;
            requestDetails.LEGALHOD_Name = user.HODName;

            Session["__UserInfo"] = _UserInfo;
            requestDetails.ActionBy = ActionBy;

            return View(requestDetails);

        }

        [HttpPost]
        public ActionResult CreateRequest(FormCollection f, RequestDetails requestDetails)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            requestDetails.REQUESTER_DOMAIN_ID = _UserInfo.DomainID;
            requestDetails.REQUESTER_EMAIL_ID = _UserInfo.EmailId;
            requestDetails.Name = _UserInfo.Name;

            return SubmitAdminRequest(f, requestDetails);

        }

        public ActionResult SubmitAdminRequest(FormCollection f, RequestDetails requestDetails)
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
            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;
            requestDetails.REQUESTER_DOMAIN_ID = _UserInfo.DomainID;
            requestDetails.REQUESTER_EMAIL_ID = _UserInfo.EmailId;
            requestDetails.Name = _UserInfo.Name;

            try
            {

                if (requestDetails.ON_STAGE == CommonConstants.ON_STAGE.INITIATOR && requestDetails.ActionBy == CommonConstants.ActionBy.INITIATOR)
                {
                    requestDetails.ON_STAGE = CommonConstants.ON_STAGE.LEGAL_HOD;
                    requestDetails.Status = CommonConstants.STATUS_BY.LEGAL_HOD;
                    result = requesterDAL.InsertAdminRequestDetails(requestDetails, Action, domainId);
                    if (result > 0)
                    {
                        RequestDetails requestDetails1 = new RequestDetails();
                        requestDetails1 = requesterDAL.GetRequestDetails(requestDetails1, result);
                        mailConfiguration.sendMailInitiator(requestDetails1, _UserInfo, "SELF");
                        mailConfiguration.sendMailsToHoD(requestDetails1, _UserInfo);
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
        public void FillViewBag()
        {

            ViewBag.SpecificOrGenerals = requesterDAL.GetSpecificOrGeneralsList();
            ViewBag.POATypes = requesterDAL.GetPOATypesList();
            ViewBag.HODAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.HOD);
            ViewBag.LEGALAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.LEGAL);
            ViewBag.LEGALHODAPPSTATUS = requesterDAL.GetStatus(CommonConstants.STATUS_BY.LEGAL_HOD);

        }

        public JsonResult GetChartData()
        {
            var entitySummaryData = new
            {
                labels = requesterDAL.GetCompanydataCount().Select(x => x.CompanyName).ToArray(),

                data = requesterDAL.GetCompanydataCount().Select(x => x.Count).ToArray(),

                colors = new[] { "#4caf50", "#ff9800", "#2196f3", "#e91e63", "#9c27b0" }
            };

            var poaSummaryData = new
            {

                labels = requesterDAL.GetPOAALdataCount().Select(x => x.POAName).ToArray(),

                data = requesterDAL.GetPOAALdataCount().Select(x => x.TypeCount).ToArray(),

                colors = new[] { "#e91e63", "#9c27b0" }
            };

            return Json(new { entitySummary = entitySummaryData, poaSummary = poaSummaryData }, JsonRequestBehavior.AllowGet);
        }
    }
}