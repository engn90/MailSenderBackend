namespace Identity.WebApi.Models.Responses
{
    public class GetLdapUsersResponse
    {
        public List<LdapUser> LdapUsers { get; set; }
        public int Count { get; set; }
        public string ErrorMsg { get; init; }
        public bool IsError { get; set; }
        public Exception Exception { get; set; }

        public GetLdapUsersResponse()
        {

        }
        public GetLdapUsersResponse(string errMsg)
        {
            ErrorMsg = errMsg;
            IsError = true;
        }
        public GetLdapUsersResponse(string errMsg, Exception exp)
        {
            ErrorMsg = errMsg;
            Exception = exp;
            IsError = true;
        }
    }
}
