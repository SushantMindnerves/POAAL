using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Security;
using System.Net;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Data;
using POAALRequests.Models;
using System.Text;

namespace POAALRequests.DAL
{
    public class MailConfiguration
    {
        RequesterDAL requesterDAL = new RequesterDAL();

        public void sendMailInitiator(RequestDetails requestDetails, UserInfo userInfo, string Type)
        {
            MailModel mailModel = new MailModel();
            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            //mailModel.DCI_Type = requestDetails.requester.MDCIType == CommonConstants.DCIType.NORMAL ? "Normal" : "Simple";
            //mailModel.WTG_Model = requestDetails.requester.TurbineType;
            if (Type == "SELF")
            {
                mailModel.Subject = " Request Raised successfully";
                mailModel.Message = "You have been Raised POA/AL request successfully";
            }
            else if (Type == "HOD")
            {
                mailModel.Subject = "Request Approved by HOD successfully";
                mailModel.Message = "Your Raised POA/AL request has been Approved by HOD successfully And Sent To LegalTeam";
            }
            else if (Type == "RETURNHOD")
            {
                mailModel.Subject = "Request Returned to You by HOD ";
                mailModel.Message = "Your raised POA/AL request has been returned by the HOD,Kindly check the HOD Comment.";
            }
            else if (Type == "LEGALTEAM")
            {
                if(requestDetails.Status==10)
                {
                    mailModel.Subject = "Request Returned to You by LEGAL TEAM ";
                    mailModel.Message = "Your raised POA/AL request has been returned by the LEGAL TEAM,Kindly take the necessary action.";

                }
                else if(requestDetails.Status == 24)
                {
                    mailModel.Subject = "Request Returned to You by LEGAL TEAM ";
                    mailModel.Message = "Your raised POA/AL request has been returned by the LEGAL TEAM,Kindly check the Comment.";

                }
                else
                {
                    mailModel.Subject = "Request Approved by LEGALTEAM successfully";
                    mailModel.Message = "Your Raised POA/AL request has been Approved by LEGALTEAM successfully And Sent To LEGALTEAMHOD";
                }

            }

            else if (Type == "LEGALTEAMHOD")
            {
                if (requestDetails.Status == CommonConstants.STATUS_BY.QUERY_TO_LEGALTEAM)
                {
                    mailModel.Subject = "Request Returned to You by LEGAL HOD ";
                    mailModel.Message = "Your Raised POA/AL request has been Returned to You by LEGAL HOD to Legal Team";
                }
                else
                {
                    mailModel.Subject = "Request Approved by LEGALTEAMHOD successfully";
                    mailModel.Message = "Your Raised POA/AL request has been Approved by LEGALTEAMHOD successfully And Sent To LegalTeam";
                }
            
            }
            else if (Type == "LEGALTEAMClosed")
            {
                mailModel.Subject = "Request Closed by LEGALTEAM successfully";
                mailModel.Message = "Your Raised POA/AL request has been Closed by LEGALTEAM successfully";
            }
            
            else if (Type == "FinalLEGALTEAMClosed")
            {
                mailModel.Subject = "Requested Document Surrendered by LEGALTEAM successfully";
                mailModel.Message = "Your Raised POA/AL requests Document Surrendered by LEGALTEAM successfully";
            }
            else if (Type == "RETURNLEGALTEAM")
            {
                mailModel.Subject = "Request Raised BY LEGAL TEAM For Review";
                mailModel.Message = "You have been assigned a POA/AL request for Verification. Kindly take the necessary action.";
            }
            else if (Type == "RETURN_TO_REQUESTER")
            {
                mailModel.Subject = "The request raised by the Legal Team for your review has been reviewed";
                mailModel.Message = "You have been successfully Revwied a POA/AL request Sent to AUTHORISED SIGNATORY Successfully.";
            }
            else if (Type == "Legal_team_app")
            {
                mailModel.Subject = "Request Sent to AUTHORISED SIGNATORY ";
                mailModel.Message = "Your raised POA/AL request has been successfully sent to the AUTHORISED SIGNATORY.";
            }
            else if (Type == "DEPT_HEAD")
            {
                if (requestDetails.Status == 13)
                {
                    mailModel.Subject = "Request Returned to  LEGAL TEAM by  Authorised Signatory";
                    mailModel.Message = "Your raised POA/AL request has been returned by the Authorised Signatory,Kindly take the necessary action.";

                }
                else
                {
                    mailModel.Subject = "Documents have been uploaded for the request raised by you to the Department Head.";
                    mailModel.Message = "Your raised POA/AL request has been successfully sent to the Legal Team for closure.";
                }
            }

            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.ToMail = requestDetails.REQUESTER_EMAIL_ID;
            mailModel.CCMail = userInfo.EmailId;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }


        public void sendMailReject(RequestDetails requestDetails, UserInfo userInfo)
        {
            MailModel mailModel = new MailModel();
            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            mailModel.Subject = "Request Reject by LEGAL TEAM ";
            mailModel.Message = "Your raised POA/AL request has been rejected by the LEGAL TEAM,Kindly check the Comment.";            
           

            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.ToMail = requestDetails.REQUESTER_EMAIL_ID;
            mailModel.CCMail = userInfo.EmailId;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }



        public void sendMailsToHoD(RequestDetails requestDetails, UserInfo userInfo)
        {
            MailModel mailModel = new MailModel();
            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            //mailModel.WTG_Model = requestDetails.requester.TurbineType;
            mailModel.Subject = "Request Assigned to You for Approval";
            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + "Action/Notification";
            mailModel.Message = "You have been assigned a POA/AL request for approval. Kindly take the necessary action.";
            mailModel.ToMail = requestDetails.HODMailId;
            mailModel.CCMail = requestDetails.REQUESTER_EMAIL_ID;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }

        public void sendMailToLegal(RequestDetails requestDetails, UserInfo userInfo)
        {
            var ToEmails = requesterDAL.GetEmails("LEGAL");
            MailModel mailModel = new MailModel();
            string TG_PROJECTMailId = Convert.ToString(ConfigurationManager.AppSettings["TG_PROJECT"]);

            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            //mailModel.WTG_Model = requestDetails.requester.TurbineType;
            if(requestDetails.Status==13)
            {
                mailModel.Subject = "Request Return to You for Modifications";
                mailModel.Message = "You have been assigned a POA/AL request for Modification. Kindly take the necessary action.";
            }
            else
            {
                mailModel.Subject = "Request Assigned to You for Approval";
                mailModel.Message = "You have been assigned a POA/AL request for approval. Kindly take the necessary action.";

            }
            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.ToMail = ToEmails;
            mailModel.CCMail = requestDetails.REQUESTER_EMAIL_ID;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }

        public void sendMailToLegalforQuery(RequestDetails requestDetails, UserInfo userInfo)
        {
            var ToEmails = requesterDAL.GetEmails("LEGAL");
            MailModel mailModel = new MailModel();
            string TG_PROJECTMailId = Convert.ToString(ConfigurationManager.AppSettings["TG_PROJECT"]);

            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            //mailModel.WTG_Model = requestDetails.requester.TurbineType;

            if (requestDetails.Status == 15)
            {
                mailModel.Subject = "Request Return to You for Modifications";
                mailModel.Message = "You have been assigned a POA/AL request for Modification. Kindly take the necessary action.";
            }
            else
            {
                mailModel.Subject = "Request Assigned to You for Approval";
                mailModel.Message = "You have been assigned a POA/AL request for approval. Kindly take the necessary action.";

            }

            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.ToMail = requestDetails.LEGAL_MailId;
            mailModel.CCMail = requestDetails.REQUESTER_EMAIL_ID;

            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }

            SendMail(mailModel);
        }

        public void sendMailToLegalForClosure(RequestDetails requestDetails, UserInfo userInfo)
        {
            var ToEmails = requesterDAL.GetEmails("LEGAL");
            MailModel mailModel = new MailModel();
            string TG_PROJECTMailId = Convert.ToString(ConfigurationManager.AppSettings["TG_PROJECT"]);

            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            //mailModel.WTG_Model = requestDetails.requester.TurbineType;
            mailModel.Subject = "Request Assigned to You for Closure";
            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.Message = "You have been assigned a POA/AL request for Closure. Kindly take the necessary action.";
            mailModel.ToMail = ToEmails;
            mailModel.CCMail = requestDetails.REQUESTER_EMAIL_ID;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }

        public void sendMailToLegalHOD(RequestDetails requestDetails, UserInfo userInfo)
        {
            var ToEmails = requesterDAL.GetEmails("LEGAL HOD");
            MailModel mailModel = new MailModel();
            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            mailModel.Subject = "Request Assigned to You for Approval";
            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.Message = "You have been assigned a POA/AL request for approval. Kindly take the necessary action.";
            mailModel.ToMail = requestDetails.LEGALHOD_MailId;
            mailModel.CCMail = requestDetails.REQUESTER_EMAIL_ID;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }

        public void sendMailToRequester(RequestDetails requestDetails, UserInfo userInfo)
        {
            MailModel mailModel = new MailModel();
            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            mailModel.Subject = "Request Assigned to You for Verify the documents";
            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.Message = "You have been assigned a POA/AL request for Verification. Kindly take the necessary action.";
            mailModel.ToMail = requestDetails.REQUESTER_EMAIL_ID;
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            mailModel.CCMail = requestDetails.LEGAL_MailId;
            SendMail(mailModel);
        }

        public void sendMailToDEPT_Head(RequestDetails requestDetails, UserInfo userInfo)
        {
           //var ToEmails = requesterDAL.GetEmails("DeptHead");
            
            MailModel mailModel = new MailModel();
            mailModel.REQUEST_NO = "POA/AL-" + requestDetails.RequestId;
            mailModel.REQUEST_Type = requestDetails.POAType == "1" ? "POA" : "AL";
            mailModel.Status = requestDetails.STATUS_NAME;
            mailModel.Subject = "Request Assigned to You for upload documents";
            mailModel.SubjectHeader = "POA/AL-" + requestDetails.RequestId + " Action/Notification";
            mailModel.Message = "You have been assigned a POA/AL request for upload  documents. Kindly take the necessary action.";
            mailModel.ToMail = requestDetails.AuthorisedSignatoryEmailId;
            mailModel.CCMail = requestDetails.REQUESTER_EMAIL_ID;
            if (!string.Equals(requestDetails.AuthorisedSignatoryEmailId, requestDetails.AuthorisedSignatoryPAEmailId, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.ToMail = string.IsNullOrEmpty(mailModel.ToMail) ? requestDetails.AuthorisedSignatoryPAEmailId : mailModel.ToMail + ", " + requestDetails.AuthorisedSignatoryPAEmailId;
            }
            if (!string.Equals(requestDetails.REQUESTER_EMAIL_ID, requestDetails.BEHALF_REQUESTER_EMAILID, StringComparison.OrdinalIgnoreCase))
            {
                mailModel.CCMail = string.IsNullOrEmpty(mailModel.CCMail) ? requestDetails.BEHALF_REQUESTER_EMAILID : mailModel.CCMail + ", " + requestDetails.BEHALF_REQUESTER_EMAILID;
            }
            SendMail(mailModel);
        }

        public void SendMail(MailModel mailModel)
        {
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>POA/AL - Request Initiation</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                           "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='2'>POA/AL No</td>" +
                           "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>POA/AL Type</td>" +
                           "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Status</td>" +
                           "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='2'>" + mailModel.REQUEST_NO + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + mailModel.REQUEST_Type + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='4'>" + mailModel.Status + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                           "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='10'>Subject</td>" +
                           "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + "POA/AL-" + mailModel.Subject + "</td>" +
                            "</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + mailModel.Message + "</td>" +
                            "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the POA/AL Portal is : <a href='https://ses.suzlon.com/POAAL/Home' target='_blank'>https://ses.suzlon.com/POAAL</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");

            //BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
            //                "<p style='margin-top:-10px;color:#003b72;'>POAAL - Design Change Initiation</p>");

            BodyHtml.Append("</div>");
            SendMail(mailModel.SubjectHeader, BodyHtml.ToString(), mailModel.ToMail, mailModel.CCMail);
        }

        public bool SendMail(string subject, string body, string mailTO, string mailCC, List<string> attachments = null)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), Convert.ToString(ConfigurationManager.AppSettings["AppAlertName"]));
                bool isUAT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUATActive"]);
                // TO
                if (isUAT)
                {
                    mailTO = Convert.ToString(ConfigurationManager.AppSettings["ToMail"]);
                    if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                    {
                        string[] mailTo = mailTO.Split(',');
                        for (int i = 0; i < mailTo.Length; i++)
                        {
                            if (!String.IsNullOrEmpty(mailTo[i]))
                                msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                        }
                    }
                    else if (!String.IsNullOrEmpty(mailTO))
                    {
                        msg.To.Add(Convert.ToString(mailTO));
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(mailTO))
                    {
                        mailTO = mailTO.Replace(";", ",");
                    }

                    if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                    {
                        string[] mailTo = mailTO.Split(',');
                        for (int i = 0; i < mailTo.Length; i++)
                        {
                            if (!String.IsNullOrEmpty(mailTo[i]))
                                msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                        }
                    }
                    else if (!String.IsNullOrEmpty(mailTO))
                    {
                        msg.To.Add(Convert.ToString(mailTO));
                    }
                }

                // CC
                if (isUAT)
                {
                    //msg.CC.Add(Convert.ToString(ConfigurationManager.AppSettings["CCMail"]));
                    mailCC = Convert.ToString(ConfigurationManager.AppSettings["CCMail"]);
                    if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                    {
                        string[] mailCc = mailCC.Split(',');
                        for (int i = 0; i < mailCc.Length; i++)
                        {
                            if (!String.IsNullOrEmpty(mailCc[i]))
                                msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                        }
                    }
                    else if (!String.IsNullOrEmpty(mailCC))
                    {
                        msg.CC.Add(Convert.ToString(mailCC));
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(mailCC))
                    {
                        mailCC = mailCC.Replace(";", ",");
                    }

                    if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                    {
                        string[] mailCc = mailCC.Split(',');
                        for (int i = 0; i < mailCc.Length; i++)
                        {
                            if (!String.IsNullOrEmpty(mailCc[i]))
                                msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                        }
                    }
                    else if (!String.IsNullOrEmpty(mailCC))
                    {
                        msg.CC.Add(Convert.ToString(mailCC));
                    }
                }

                // BCC
                string mailBCC = Convert.ToString(ConfigurationManager.AppSettings["BCCMail"]);
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailbcc = mailBCC.Split(',');
                    for (int i = 0; i < mailbcc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailbcc[i]))
                            msg.Bcc.Add(Convert.ToString(mailbcc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }

                if (attachments != null)
                {
                    foreach (var attachmentPath in attachments)
                    {
                        if (File.Exists(attachmentPath))
                        {
                            Attachment attachment = new Attachment(attachmentPath);
                            msg.Attachments.Add(attachment);
                        }
                    }
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}