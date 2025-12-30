using LoginAssignment.Models;
using Microsoft.Data.SqlClient;

namespace LoginAssignment.DAL
{
    public class UserDbContext
    {
        string connectionString =
            "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=LoginDB;Integrated Security=True";

        // GET ALL USERS
        public List<User> GetUsers()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT * FROM Users", conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            List<User> users = new List<User>();

            while (reader.Read())
            {
                users.Add(new User()
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    Username = reader["Username"].ToString(),
                    Password = reader["Password"].ToString(),
                    Email = reader["Email"].ToString()
                });
            }

            conn.Close();
            return users;
        }

        // INSERT USER
        public int InsertUser(User user)
        {
            SqlConnection conn = new SqlConnection(connectionString);

            string insertQuery =
                $"INSERT INTO Users(Username,Password,Email) VALUES('{user.Username}','{user.Password}','{user.Email}')";

            SqlCommand cmd = new SqlCommand(insertQuery, conn);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();

            return rows;
        }

        // LOGIN CHECK
        public bool Login(string username, string password)
        {
            var users = GetUsers();

            var result = users
                .Where(u => u.Username == username && u.Password == password)
                .FirstOrDefault();

            return result != null;
        }

        // FORGOT PASSWORD
        public string? GetPasswordByUsername(string username)
        {
            var users = GetUsers();

            var user = users
                .Where(u => u.Username == username)
                .FirstOrDefault();

            return user?.Password;
        }
    }
}
