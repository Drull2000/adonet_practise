using System;
using System.Data.SqlClient;

class Program
{
    static string connectionString = "Server=localhost;Database=UserDB;Trusted_Connection=True;";

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. Реєстрація користувача");
            Console.WriteLine("2. Відображення всіх користувачів");
            Console.WriteLine("3. Пошук користувача");
            Console.WriteLine("4. Видалення користувача");
            Console.WriteLine("5. Вихід");
            Console.Write("Оберіть опцію: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterUser();
                    break;
                case "2":
                    DisplayUsers();
                    break;
                case "3":
                    SearchUser();
                    break;
                case "4":
                    DeleteUser();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Невірна опція, спробуйте ще раз.");
                    break;
            }
        }
    }

    // Реєстрація нового користувача
    static void RegisterUser()
    {
        Console.Write("Введіть username: ");
        string username = Console.ReadLine();

        Console.Write("Введіть email: ");
        string email = Console.ReadLine();

        Console.Write("Введіть дату народження (2000-01-01): ");
        DateTime birthDate = DateTime.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "INSERT INTO Users (Username, Email, BirthDate) VALUES (@Username, @Email, @BirthDate)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@BirthDate", birthDate);

            command.ExecuteNonQuery();
        }

        Console.WriteLine("Користувача успішно зареєстровано!");
        Console.ReadKey();
    }

    // отображение этих самых, користувачей крч
    static void DisplayUsers()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "SELECT * FROM Users";
            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"Id: {reader["Id"]}, Username: {reader["Username"]}, Email: {reader["Email"]}, BirthDate: {reader["BirthDate"]}");
            }
        }

        Console.ReadKey();
    }

    // поиск пользователя по емейлу или логину
    static void SearchUser()
    {
        Console.Write("Введіть username або email для пошуку: ");
        string searchTerm = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "SELECT * FROM Users WHERE Username = @SearchTerm OR Email = @SearchTerm";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SearchTerm", searchTerm);

            SqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Console.WriteLine($"Id: {reader["Id"]}, Username: {reader["Username"]}, Email: {reader["Email"]}, BirthDate: {reader["BirthDate"]}");
                }
            }
            else
            {
                Console.WriteLine("Користувача не знайдено.");
            }
        }

        Console.ReadKey();
    }

    // удаление пользователя
    static void DeleteUser()
    {
        Console.Write("Введіть ID користувача для видалення: ");
        int userId = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "DELETE FROM Users WHERE Id = @UserId";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine("Користувача успішно видалено.");
            }
            else
            {
                Console.WriteLine("Користувача з таким ID не знайдено.");
            }
        }

        Console.ReadKey();
    }
}