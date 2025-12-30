using LoginAssignment.DAL;
using LoginAssignment.Models;

namespace LoginAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserDbContext dbContext = new UserDbContext();
            int rowsAffected = 0;

            while (true)
            {
                Console.WriteLine("\n---- LOGIN ASSIGNMENT ----");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Create User");
                Console.WriteLine("3. Forgot Password");
                Console.WriteLine("4. Show All Users");
                Console.WriteLine("5. Exit");
                Console.Write("Enter Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Username: ");
                        string uname = Console.ReadLine();

                        Console.Write("Enter Password: ");
                        string pwd = Console.ReadLine();

                        bool isValid = dbContext.Login(uname, pwd);

                        if (isValid)
                            Console.WriteLine(" Login Successful");
                        else
                            Console.WriteLine(" Invalid Username or Password");
                        break;

                    case 2:
                        User user = new User();

                        Console.Write("Enter Username: ");
                        user.Username = Console.ReadLine();

                        Console.Write("Enter Password: ");
                        user.Password = Console.ReadLine();

                        Console.Write("Enter Email: ");
                        user.Email = Console.ReadLine();

                        rowsAffected = dbContext.InsertUser(user);

                        if (rowsAffected > 0)
                            Console.WriteLine(" User Created Successfully");
                        else
                            Console.WriteLine(" Error while creating user");
                        break;

                    case 3:
                        Console.Write("Enter Username: ");
                        string u = Console.ReadLine();

                        string? password = dbContext.GetPasswordByUsername(u);

                        if (password != null)
                            Console.WriteLine($" Your Password is: {password}");
                        else
                            Console.WriteLine(" User not found");
                        break;

                    case 4:
                        var users = dbContext.GetUsers();

                        if (users.Count == 0)
                        {
                            Console.WriteLine(" No users found");
                        }
                        else
                        {
                            Console.WriteLine("\n--- ADDED USERS ---");
                            foreach (var usr in users)
                            {
                                Console.WriteLine($"ID: {usr.UserId}, Username: {usr.Username}, Email: {usr.Email}");
                            }
                        }
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine(" Invalid Choice");
                        break;
                }

                Console.WriteLine("\nDo you want to continue? y/n");
                if (Console.ReadLine()?.ToLower() == "n")
                    break;
            }
        }
    }
}
