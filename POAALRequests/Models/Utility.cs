using System;

namespace POAALRequests.Models
{
    public static class Utility
    {       
        public static string SanitiseFileName(string fileName)
        {
            //Get collection of invalid characters for a file name
            var invalids = System.IO.Path.GetInvalidFileNameChars();

            //Get rid of all blank spaces
            fileName = fileName.Replace(" ", "_");

            //Get file name without extension
            var origFileNameNoExtn = fileName.Substring(0, fileName.LastIndexOf('.'));

            //Get rid of all invalid chars and extra periods.......
            var newNameNoExtn = origFileNameNoExtn.Replace(".", string.Empty);
            newNameNoExtn = String.Join("_", newNameNoExtn.Split(invalids, StringSplitOptions.RemoveEmptyEntries)).TrimEnd('.');

            //construct the new, sanitised file name
            var newFileName = fileName.Replace(origFileNameNoExtn, newNameNoExtn);

            return newFileName;
        }


        public static string GetHeadingText(int typeID, string roleid1)
        {
            string heading = string.Empty;

            switch (typeID)
            {
                case 0:
                    if (roleid1.Equals("1"))
                        heading = "Generated Request(s)";
                    else
                        heading = "New Request(s)";
                    break;

                case 1:
                    heading = "Request(s) Under Review";
                    break;

                case 2:
                    heading = "Accepted Request(s)";
                    break;

                case 3:
                    heading = "Rejected Request(s)";
                    break;

                case 5:
                    heading = "Generated Request(s)";
                    break;

                case 6:
                    heading = "Rejected Request(s) by SPOC";
                    break;

                case 7:
                    //lblmsg.Visible = false;
                    break;

                case 8:
                    heading = "Request(s) Query from SPOC";
                    break;

                case 10:
                    heading = "Request(s) Query from TPM";
                    break;

                case 11:
                    heading = "Request(s) Under Assessment";
                    break;

                case 12:
                    heading = "Request(s) Assessment Completed";
                    break;

                case 13:
                    heading = "Request(s) Under Chartering";
                    break;

                case 14:
                    heading = "Request(s) Chartering Completed";
                    break;

                case 15:
                    heading = "Request(s) Under Hold";
                    break;

                case 16:
                    heading = "Request(s) Rejected by TPM";
                    break;

                case 17:
                    heading = "Request(s) New & Under Review to SPOC";
                    break;

                case 18:
                    heading = "Request(s) Accepted by SPOC";
                    break;

                case 19:
                    heading = "Request(s) Query from PM";
                    break;

                case 20:
                    heading = "Request(s) Accepted/Forwarded by TPM";
                    break;

                case 60:
                    if (roleid1.Equals("2"))
                        heading = "Query To Initiator";
                    else if (roleid1.Equals("3"))
                        heading = "Query To SPOC";
                    else if (roleid1.Equals("4"))
                        heading = "Query To TPM";
                    break;

                case 70:
                    heading = "Request(s) For Chartering";
                    break;

                case 71:
                    heading = "Request(s) For Assessment";
                    break;

                case 75:
                    heading = "All Requests";
                    break;

                case 80:
                    heading = "Request(s) Under Solution Development";
                    break;

                case 81:
                    heading = "Request(s) For Solution Development";
                    break;

                case 82:
                    heading = "Request(s) For ECN RollOut";
                    break;

                case 83:
                    heading = "Request(s) For TCI RollOut";
                    break;

                case 84:
                    heading = "Solution Development Completed Request(s)";
                    break;

                case 85:
                    heading = "RollOut Completed";
                    break;

                case 95:
                    heading = "Chart Completed";
                    break;

                case 96:
                    heading = "Assessment Completed";
                    break;

                case 97:
                    heading = "Solution Completed";
                    break;

                case 98:
                    heading = "ECN RollOut Completed";
                    break;

                case 99:
                    heading = "TCI RollOut Completed";
                    break;

                case 101:
                    heading = "Requests Killed By Admin";
                    break;

                case 120:
                    heading = "New Charter Approvals";
                    break;

                case 125:
                    heading = "Requests Under Hold By TPM";
                    break;

                case 126:
                    heading = "DCI(s) Stopped By PM";
                    break;

                case 127:
                    heading = "DCI(s) For Release";
                    break;
            }

            return heading;
        }

        public static int GetStatusIDFromTypeAndRole(int typeID, int roleID)
        {
            int statusID;
            if (roleID == 3) // for TPM 
            {
                if (typeID == 0)
                    statusID = 2;
                else if (typeID == 1)
                    statusID = 4;
                else if (typeID == 20)//added by Mita on 24.12.2010 for the changes for DCI-2 task query to user
                    statusID = 5;
                else if (typeID == 3)
                    statusID = 6;
                else if (typeID == 6)
                    statusID = 3;
                else if (typeID == 11)//added by Mita on 24.12.2010 for the changes for DCI-2 task query to SPOC--- Begin
                    statusID = 13;
                else if (typeID == 12)
                    statusID = 14;
                else if (typeID == 13)
                    statusID = 15;
                else if (typeID == 14)
                    statusID = 16;
                else if (typeID == 19)
                    statusID = 12;
                else if (typeID == 16)
                    statusID = 6;
                else if (typeID == 80) ////added by ranjith for solution development tab.
                    statusID = 18;
                else if (typeID == 81)
                    statusID = typeID;
                else
                    statusID = typeID;
            }
            else if (roleID == 1) // for Initiator
            {
                if (typeID == 9)//added by Mita on 24.12.2010 for the changes for DCI-2 task query to user--- Begin
                    statusID = 50;
                else if (typeID == 8)
                    statusID = 10;
                else
                    statusID = typeID;
            }
            else if (roleID == 11) // for Initiator
            {
                if (typeID == 9)//added by Mita on 24.12.2010 for the changes for DCI-2 task query to user--- Begin
                    statusID = 50;
                else if (typeID == 8)
                    statusID = 10;
                else
                    statusID = typeID;
            }
            else if (roleID == 2)//for SPOC 
            {
                if (typeID == 10)
                    statusID = 11;
                else
                    statusID = typeID;
            }
            else if (roleID == 4)  // for CPM
            {
                if (typeID == 0)
                    statusID = 5;
                else if (typeID == 1)
                    statusID = 7;
                else if (typeID == 2)
                    statusID = 8;
                else if (typeID == 3)
                    statusID = 9;
                else if (typeID == 6)
                    statusID = 3;
                else if (typeID == 16)//added by Mita on 24.12.2010 for the changes for DCI-2 task query to TPM--- Begin
                    statusID = 6;
                else if (typeID == 17)
                    statusID = 0;
                else if (typeID == 18)
                    statusID = 2;
                else if (typeID == 15)
                    statusID = 17;
                else if (typeID == 80)
                    statusID = 18;
                else if (typeID == 84)
                    statusID = 19;
                else if (typeID == 85)
                    statusID = 20;
                else
                    statusID = typeID;
            }
            else  // for First Filter
            {
                statusID = typeID;
            }

            return statusID;
        }


    }
}
