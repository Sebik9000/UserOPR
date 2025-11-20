namespace User
{
    public class User
    {
        private string _username;
        private string _email;

        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public User()
        {
            _username = "skola";
            _email = "skola@email.cz";
        }

        public User(string username, string email)
        {
            _username = username;
            _email = email;
        }

        public virtual string GetInfo()
        {
            return "Uživatel: " + Username + ", Email: " + Email;
        }
    }
}
    