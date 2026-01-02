using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Data
{
    public class DbUser
    {        
        public string Id { get; set; }

        public string Username { get; set; }

        public string CompanyId { get; set; }

        public string Password { get; set; }

        public TrnAuthenticationKind AuthenticationKind { get; set; }

        public DbUser()
        {
        }

        public DbUser(string userId, string username, string companyId, string password, TrnAuthenticationKind authenticationKind)
        {
            Id = userId;
            Username = username;
            CompanyId = companyId;
            Password = password;
            AuthenticationKind = authenticationKind;
        }
    }
}
