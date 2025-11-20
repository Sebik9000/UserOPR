namespace User
{
    public class GuestUser : User
    {
        private DateTime _expirationDate;

        public DateTime ExpirationDate
        {
            get { return _expirationDate; }
            set { _expirationDate = value; }
        }

        public GuestUser() : base()
        {
            _expirationDate = DateTime.Now.AddDays(7);
        }

        public GuestUser(string username, string email, DateTime expirationDate) : base(username, email)
        {
            _expirationDate = expirationDate;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Vyprší: " + ExpirationDate.ToString("dd.MM.yyyy");
        }
    }
}
