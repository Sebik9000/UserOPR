namespace User
{
    public class AdminUser : User
    {
        private string[] _permissions;

        public string[] Permissions
        {   
            get { return _permissions; }
            set { _permissions = value; }
        }

        public AdminUser() : base()
        {
            _permissions = new string[] { "read", "modify", "delete" };
        }

        public AdminUser(string username, string email, string[] permissions) : base(username, email)
        {
            _permissions = permissions;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Oprávnění: " + string.Join(", ", Permissions);
        }
    }
}
