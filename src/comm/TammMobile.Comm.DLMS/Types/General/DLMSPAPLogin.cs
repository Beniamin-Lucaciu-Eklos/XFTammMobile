namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSPAPLogin
    {
        public DLMSPAPLogin()
        {
        }

        public DLMSPAPLogin(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

        public string Username { get; set; }
        public string Password { get; set; }

        public override string ToString()
        {
            return string.Format("user:{0}, password:{1}", this.Username, this.Password);
        }
    }
}
