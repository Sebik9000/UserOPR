namespace User
{
    class Program
    {
        static void Main(string[] args)
        {
            var user1 = new User();
            User user2 = new User("toober.novak", "toober@email.cz");

            Console.WriteLine(user1.GetInfo());
            Console.WriteLine(user2.GetInfo());

            AdminUser admin1 = new AdminUser();
            string[] customPermissions = new string[] { "read", "write" };
            AdminUser admin2 = new AdminUser("goober.admin", "goober@email.cz", customPermissions);

            Console.WriteLine(admin1.GetInfo());
            Console.WriteLine(admin2.GetInfo());

            GuestUser guest1 = new GuestUser();
            DateTime expiration = new DateTime(2025, 12, 31);
            GuestUser guest2 = new GuestUser("emailer", "emailovak@email.cz", expiration);

            Console.WriteLine(guest1.GetInfo());
            Console.WriteLine(guest2.GetInfo());
        }
    }
}
