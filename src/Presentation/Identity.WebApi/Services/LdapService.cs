using Identity.WebApi.Interfaces;
using Identity.WebApi.Models;
using Identity.WebApi.Models.Configs;
using Identity.WebApi.Models.Responses;
using MailSender.Application.Interfaces.Logging;
using Microsoft.Extensions.Options;
using Novell.Directory.Ldap;

namespace Identity.WebApi.Services
{
    public class LdapService : ILdapService
    {
        private readonly IAppLogger<LdapService> _logger;
        private readonly LdapConfigs _ldapConfigs;
        public LdapService(IAppLogger<LdapService> logger, IOptions<LdapConfigs> ldapConfigs)
        {
            _logger = logger;
            _ldapConfigs = ldapConfigs.Value;
        }
        public LoginLdapResponse Login(string domainUserName, string password)
        {
            var response = new LoginLdapResponse();
            LdapConnection connection = null;
            try
            {
                connection = GetConnection(domainUserName, password);
                if (connection.Bound)
                {
                    response.IsAuthenticated = true;
                    var searchResults = Search(connection, $"(&(sAMAccountName={domainUserName}))");
                    LdapEntry entry = searchResults.First();
                    response.LdapUser = GetLdapUer(entry);
                    return response;
                }
            }
            catch (LdapException ex)
            {
                _logger.LogError(ex, $"LDAP login failed for user: {domainUserName}");
            }
            finally
            {
                connection?.Dispose();
            }
            return response;
        }
        public LdapUser GetLdapUserByDomainName(string domainUserName)
        {
            LdapConnection connection = null;
            try
            {
                connection = GetConnection(_ldapConfigs.AdminDomainName, _ldapConfigs.AdminPassword);
                if (!connection.Bound)
                    throw new ApplicationException("Connection failed to LDAP service");

                var searchResults = Search(connection, $"(&(sAMAccountName={domainUserName}))");
                LdapEntry entry = searchResults.First();
                return GetLdapUer(entry);
            }
            catch (Exception ex)
            {
                string errMsg = "Unhandled error occurred while getting user from LDAP services";
                _logger.LogError(ex, errMsg);
                return null;
            }
            finally { connection?.Dispose(); }
        }
        public GetLdapUsersResponse GetAllUsers()
        {
            LdapConnection connection = null;
            try
            {
                connection = GetConnection(_ldapConfigs.AdminDomainName, _ldapConfigs.AdminPassword);
                if (!connection.Bound)
                    throw new ApplicationException("Connection failed to LDAP service");

                var searchResults = Search(connection, "(objectClass=user)");
                if (searchResults == null)
                    return new GetLdapUsersResponse("Could not be found any users in LDAP service");

                var response = new GetLdapUsersResponse();
                response.LdapUsers = new List<LdapUser>();

                while (searchResults.HasMore())
                {
                    LdapEntry entry = null;
                    try
                    {
                        entry = searchResults.Next();
                        var ldapUser = GetLdapUer(entry);

                        if (string.IsNullOrEmpty(ldapUser.Email) || string.IsNullOrEmpty(ldapUser.MobilePhone))
                            continue;

                        response.LdapUsers.Add(GetLdapUer(entry));
                    }
                    catch (LdapException e)
                    {
                        continue;
                    }
                }
                response.Count = response.LdapUsers.Count;
                return response;
            }
            catch (Exception ex)
            {
                string errMsg = "Unhandled error occurred while getting all users from LDAP services";
                _logger.LogError(ex, errMsg);
                return new GetLdapUsersResponse(errMsg, ex);
            }
            finally
            {
                connection?.Dispose();
            }
        }
        private ILdapSearchResults Search(LdapConnection connection, string searchFilter)
        {
            if (!connection.Bound)
                throw new ApplicationException("Connection failed to LDAP service");

            LdapSearchConstraints searchConstraints = new LdapSearchConstraints();
            searchConstraints.TimeLimit = 10000; // 10 seconds
            searchConstraints.ReferralFollowing = true;

            var searchResults = connection.Search(
                _ldapConfigs.SearchBase,
                LdapConnection.ScopeSub,
                searchFilter,
                null,
                false,
                searchConstraints);

            return searchResults;
        }
        private LdapUser GetLdapUer(LdapEntry entry)
        {
            LdapAttributeSet attributeSet = entry.GetAttributeSet();
            attributeSet.Any(x => x.Key == "");
            var user = new LdapUser()
            {
                DomainName = attributeSet.Any(x => x.Key == "sAMAccountName") ? entry.GetAttribute("samaccountname").StringValue : String.Empty,
                FirstName = attributeSet.Any(x => x.Key == "givenName") ? entry.GetAttribute("givenname").StringValue : String.Empty,
                LastName = attributeSet.Any(x => x.Key == "sn") ? entry.GetAttribute("sn").StringValue : String.Empty,
                FullName = attributeSet.Any(x => x.Key == "displayName") ? entry.GetAttribute("displayname").StringValue : String.Empty,
                Email = attributeSet.Any(x => x.Key == "mail") ? entry.GetAttribute("mail").StringValue : String.Empty,
                MobilePhone = attributeSet.Any(x => x.Key == "mobile") ? entry.GetAttribute("mobile").StringValue : String.Empty,
                Department = attributeSet.Any(x => x.Key == "department") ? entry.GetAttribute("department").StringValue : String.Empty
            };
            return user;
        }

        private LdapConnection GetConnection(string domainName, string password)
        {
            LdapConnection connection = new LdapConnection() { SecureSocketLayer = _ldapConfigs.Security };

            try
            {
                connection.Connect(_ldapConfigs.Host, LdapConnection.DefaultPort);
                connection.Bind($"{domainName}@{_ldapConfigs.Domain}", password);
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
