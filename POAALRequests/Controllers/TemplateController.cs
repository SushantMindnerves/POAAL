using POAALRequests.DAL;
using POAALRequests.LogHelpers;
using POAALRequests.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace POAALRequests.Controllers
{
    public class TemplateController : Controller
    {
        RequesterDAL requesterDAL = new RequesterDAL();

        // GET: Template
        [HttpPost]
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            // Fetch request details
            RequestDetails requestDetails = new RequestDetails();
            requestDetails = requesterDAL.GetRequestDetails(requestDetails, 28);

            if (requestDetails == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            return View(requestDetails);
              
        }
        
        [HttpPost]     
        public ActionResult SaveDocumentDetails(RequestDetails requestDetails)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            requestDetails.SUBMITTED_BY = _UserInfo.DomainID;
            requestDetails.UPDATED_BY = _UserInfo.DomainID;
            requestDetails.SUBMITTED_ON = DateTime.Now;
            requestDetails.UPDATED_ON = DateTime.Now;
            var domainId=_UserInfo.DomainID;
            var username = _UserInfo.Name;

            long result = requesterDAL.InsertDocumentDetails(requestDetails,domainId,username);

            if (result > 0) 
            {
                requestDetails.RequestId = result;
                            
            }
            return Json(new { success = true, message = "Form submitted successfully" });
        }
        public JsonResult GetDocumentDetails(long request_id)
        {
            var data = requesterDAL.GetDocumentDetails(request_id);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
      
        [HttpGet]
        public ActionResult DownloadDocument(int templateId, int requestId)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return Json(new { redirectUrl = Url.Action("Index", "Login", new { isDiffUser = true }) }, JsonRequestBehavior.AllowGet);
            }

            var requestDetails = requesterDAL.GetRequestDetails(new RequestDetails(), requestId);

            if (requestDetails == null)
            {
                return Json(new { redirectUrl = Url.Action("Index", "Login", new { isDiffUser = true }) }, JsonRequestBehavior.AllowGet);
            }

            TempData["RequestDetails"] = requestDetails; // Use TempData to pass data

            if (templateId == CommonConstants.Template.templateId1)
            {
                return Json(new { redirectUrl = Url.Action("LetterFormat", "Template", new { requestId = requestId, autoPrint = true }) }, JsonRequestBehavior.AllowGet);
            }
            else if (templateId == CommonConstants.Template.templateId2)
            {
                return Json(new { redirectUrl = Url.Action("LetterFormat", "Template", new { requestId = requestId, autoPrint = true }) }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { redirectUrl = Url.Action("LetterFormat", "Template", new { requestId = requestId, autoPrint = true }) }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult ViewDocument(int templateId, int requestId)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return Json(new { redirectUrl = Url.Action("Index", "Login", new { isDiffUser = true }) }, JsonRequestBehavior.AllowGet);
            }

            var requestDetails = requesterDAL.GetRequestDetails(new RequestDetails(), requestId);

            if (requestDetails == null)
            {
                return Json(new { redirectUrl = Url.Action("Index", "Login", new { isDiffUser = true }) }, JsonRequestBehavior.AllowGet);
            }

            TempData["RequestDetails"] = requestDetails; // Use TempData to pass data

            if (templateId == CommonConstants.Template.templateId1)
            {
                return Json(new { redirectUrl = Url.Action("LetterFormat", "Template", new { requestId = requestId, autoPrint = false }) }, JsonRequestBehavior.AllowGet);
            }
            else if (templateId == CommonConstants.Template.templateId2)
            {
                return Json(new { redirectUrl = Url.Action("LetterFormat", "Template", new { requestId = requestId, autoPrint = false }) }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { redirectUrl = Url.Action("LetterFormat", "Template", new { requestId = requestId, autoPrint = false }) }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult LetterFormat(int requestId, bool autoPrint = false)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            // Fetch request details
            RequestDetails requestDetails = requesterDAL.GetRequestDetailsForLetter(new RequestDetails(), requestId);

            if (requestDetails == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.AutoPrint = autoPrint; // Pass autoPrint flag to the view
            return View(requestDetails);
        }

        [HttpGet]
        public JsonResult GetDocumentDetailsForEdit(int RequestId)
        {
            var documentDetails = requesterDAL.GetDocumentDetails(RequestId);
            if (documentDetails != null)
            {
                return Json(new { success = true, details = documentDetails }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult DeleteDocument(long RequestId)
        {         
            try
            {
                // Logic to delete the record from the database
                long isDeleted = requesterDAL.DeleteDocumentById(RequestId);

                if (isDeleted > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete the record." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}