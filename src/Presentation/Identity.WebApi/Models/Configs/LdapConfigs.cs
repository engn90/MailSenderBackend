using Novell.Directory.Ldap;

namespace Identity.WebApi.Models.Configs
{
    public class LdapConfigs
    {
        private int _port;
        public string Host { get; set; }
        public string Domain { get; set; }
        public bool Security { get; set; }
        public string SearchBase { get; set; }
        public string AdminDomainName { get; set; }
        public string AdminPassword { get; set; }
        public int Port
        {
            get { return _port; }
            set 
            {
                if(value == 0)
                {
                    _port = LdapConnection.DefaultPort;
                }
                else
                {
                    _port = value;
                }
            }
        }
    }
}
