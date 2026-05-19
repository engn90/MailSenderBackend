namespace Identity.WebApi.Models.Responses
{
    public class LoginLdapResponse
    {
        public bool IsAuthenticated { get; set; }
        public LdapUser LdapUser { get; set; }
    }
}
