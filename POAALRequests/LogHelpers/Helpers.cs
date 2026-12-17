using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;

namespace POAALRequests.LogHelpers
{
    public static class Logger
    {
        
            private static readonly string LogDirectory = ConfigurationManager.AppSettings["LogFile"].ToString();

            public static void LogException(Exception ex, [CallerMemberName] string memberName = "")
            {
                try
                {
                string logFilePath = Path.Combine(LogDirectory, $"Log_{DateTime.Now:dd_MMM_yyyy}.txt");

                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                    {
                        writer.WriteLine("Date: " + DateTime.Now.ToString());
                        writer.WriteLine("Function Name: " + memberName);
                        writer.WriteLine("Exception Message: " + ex.Message);
                        //writer.WriteLine("Stack Trace: " + ex.StackTrace);
                        writer.WriteLine("------------------------------------------------------------------------------------------------------------------");
                    }
                }
                catch (Exception e)
                {
                    // Handle any exceptions that might occur during logging
                    Console.WriteLine("Failed to log exception: " + e.Message);
                }
            
        }
    }
}