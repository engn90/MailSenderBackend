using Identity.WebApi.Models;
using Identity.WebApi.Models.Responses;

namespace Identity.WebApi.Interfaces
{
    public interface ILdapService
    {
        LoginLdapResponse Login(string domainUserName, string password);
        LdapUser GetLdapUserByDomainName(string domainUserName);
        GetLdapUsersResponse GetAllUsers();
    }
}
