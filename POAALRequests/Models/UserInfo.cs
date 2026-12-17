namespace POAALRequests.Models
{
    public class UserInfo
    {
        public string userId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string EmailId { get; set; }
        public string Roles { get; set; }
        public string DomainID { get; set; }
        public string Designation { get; set; }
        public string Manager { get; set; }
        public string Mobile { get; set; }
        public string Department { get; set; }
        public string Grade { get; set; }
        public string EmpCode { get; set; }
        public string Telephone { get; set; }
        public string location { get; set; }
        public string Segment { get; set; }
        public string Company { get; set; }
        public string Title { get; set; }
        public int ManagerCount { get; set; }
        public string Type { get; set; }
        public string RoleId { get; set; }
        public string HODName { get; set; }
        public string HODMailId { get; set; }
        public string HODDomainId { get; set; }
        public bool IsActive { get; set; }
        public bool IsValidate { get; set; }

        public bool IsHOD{ get; set; }
        public bool IsLEGAL{ get; set; }
        public bool IsDEPT_HEAD { get; set; }
        public bool IsLEGAL_HOD{ get; set; }
    }
}