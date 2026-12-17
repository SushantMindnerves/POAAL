using POAALRequests.DAL;
using POAALRequests.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace POAALRequests.Controllers
{
    public class SearchAndExportController : Controller
    {
        RequesterDAL requesterDAL = new RequesterDAL();

        // GET: SearchAndExport
        public ActionResult Index()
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
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            
            ViewBag._TaskAll = requesterDAL.GetAllRequest();
            return View();

        }

        public ActionResult SearchClick(int RequestId=0,string SubjectMatte="",string Name = "", string Keyword = "", string FromDate = "",string ToDate = "")
        {
            ViewBag._TaskAll = requesterDAL.GetAllRequest(RequestId, SubjectMatte, Name, Keyword, FromDate, ToDate);
            return PartialView("PartialAdvsearchTable", ViewBag._TaskAll);
        }

        public FileResult DownloadExcel(int RequestId = 0, string SubjectMatte = "", string Name = "", string Keyword = "", string FromDate = "", string ToDate = "")
        {

            string FileName = "POAAL DUMP_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            var gv = new GridView();
            gv.DataSource = requesterDAL.GetAllRequestforDump(RequestId, SubjectMatte, Name, Keyword, FromDate, ToDate);
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
    }
}