using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class EntityModel
    {
        public int CompanyID { get; set; }   // Entity ID field
        public string CompanyName { get; set; }   // Entity Name field
        public int Count { get; set; }   // Entity Name field
    }
    
    public class POA
    {
        public int TypeCount { get; set; }   // Entity ID field
        public string POAName { get; set; }   // Entity Name field
    }

}