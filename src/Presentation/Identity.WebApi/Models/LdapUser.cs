namespace Identity.WebApi.Models
{
    public class LdapUser
    {
        public string DomainName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string MobilePhone { get; set; }
        public string Department { get; set; }
    }
}
