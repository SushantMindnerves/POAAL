using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class TemplateListModel
    {
        public long TemplateId { get; set; }
        public string Thumbnail { get; set; }
        public string HeaderIamge { get; set; }
        public string FooterImage { get; set; }
        public string TemplateName { get; set; }
        public string ImageBg { get; set; }
        public string FooterColor { get; set; }
        public Boolean IsLandscape { get; set; }

        public Boolean IsActive { get; set; }
        public Boolean IsFullScreenLogo { get; set; }
        public string CommunicationSuz { get; set; }

        public string CommunicationColor { get; set; }
    }
}