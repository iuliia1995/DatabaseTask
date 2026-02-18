using System;
using Npgsql;

namespace DatabaseTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Host=46.191.235.28;Port=5432;Database=iuliia_ai;Username=missantipina;Password=123456789u";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                Console.WriteLine("Подключение к БД успешно!");

                CreateTables(conn);

                InsertUsers(conn);
                InsertGames(conn);

                Console.WriteLine("\n Выполнение операций ");

                DeleteGameById(conn, 3);

                DeleteUserById(conn, 5);

                UpdateUser(conn, 2, "jane_updated", "new_strong_password");

                UpdateGameRating(conn, 4, 9);

                Console.WriteLine("\nВсе пользователи:");
                PrintAllUsers(conn);
                Console.WriteLine("\nВсе игры:");
                PrintAllGames(conn);

                Console.WriteLine("\nИгры с рейтингом выше 7:");
                PrintGamesWithHighRating(conn, 7);

                conn.Close();
            }

            Console.WriteLine("\nлюбую клавишу для выхода...");
            Console.ReadKey();
        }

        static void CreateTables(NpgsqlConnection conn)
        {
            string dropUserLibrary = "DROP TABLE IF EXISTS UserLibrary;";
            string dropUserTable = "DROP TABLE IF EXISTS UserTable;";

            string createUserTable = @"
                CREATE TABLE UserTable (
                    id SERIAL PRIMARY KEY,
                    username VARCHAR(50) NOT NULL,
                    email VARCHAR(100) NOT NULL,
                    full_name VARCHAR(100),
                    pass VARCHAR(100),
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                );";

            string createUserLibrary = @"
                CREATE TABLE UserLibrary (
                    id SERIAL PRIMARY KEY,
                    user_id INT NOT NULL,
                    gameTitle VARCHAR(100) NOT NULL,
                    gameDevelopment VARCHAR(100),
                    purchaseDate DATE,
                    rating INT CHECK (rating >= 1 AND rating <= 10),
                    FOREIGN KEY (user_id) REFERENCES UserTable(id) ON DELETE CASCADE
                );";

            using (var cmd = new NpgsqlCommand(dropUserLibrary, conn))
            {
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new NpgsqlCommand(dropUserTable, conn))
            {
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new NpgsqlCommand(createUserTable, conn))
            {
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new NpgsqlCommand(createUserLibrary, conn))
            {
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Таблицы созданы (или пересозданы).");
        }

        static void InsertUsers(NpgsqlConnection conn)
        {
            string insert = @"
                INSERT INTO UserTable (username, email, full_name, pass, created_at)
                VALUES (@username, @email, @full_name, @pass, @created_at);";

            for (int i = 1; i <= 10; i++)
            {
                using (var cmd = new NpgsqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@username", $"user{i}");
                    cmd.Parameters.AddWithValue("@email", $"user{i}@example.com");
                    cmd.Parameters.AddWithValue("@full_name", $"Full Name {i}");
                    cmd.Parameters.AddWithValue("@pass", $"pass{i}");
                    cmd.Parameters.AddWithValue("@created_at", DateTime.Now.AddDays(-i));
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Добавлено 10 пользователей.");
        }

        static void InsertGames(NpgsqlConnection conn)
        {
            string insert = @"
                INSERT INTO UserLibrary (user_id, gameTitle, gameDevelopment, purchaseDate, rating)
                VALUES (@user_id, @gameTitle, @gameDevelopment, @purchaseDate, @rating);";

            for (int i = 1; i <= 10; i++)
            {
                using (var cmd = new NpgsqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@user_id", i);
                    cmd.Parameters.AddWithValue("@gameTitle", $"Game {i}");
                    cmd.Parameters.AddWithValue("@gameDevelopment", $"Developer {i}");
                    cmd.Parameters.AddWithValue("@purchaseDate", DateTime.Now.AddMonths(-i));
                    cmd.Parameters.AddWithValue("@rating", (i % 10) + 1); // рейтинг от 1 до 10
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Добавлено 10 игр.");
        }

        static void DeleteGameById(NpgsqlConnection conn, int gameId)
        {
            string sql = "DELETE FROM UserLibrary WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", gameId);
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"удалено игр с id={gameId}: {rows}");
            }
        }

        static void DeleteUserById(NpgsqlConnection conn, int userId)
        {
            string sql = "DELETE FROM UserTable WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"Удалено пользователей с id={userId}: {rows}");
            }
        }

        static void UpdateUser(NpgsqlConnection conn, int userId, string newUsername, string newPass)
        {
            string sql = "UPDATE UserTable SET username = @username, pass = @pass WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.Parameters.AddWithValue("@username", newUsername);
                cmd.Parameters.AddWithValue("@pass", newPass);
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"оббновлено пользователей с id={userId}: {rows}");
            }
        }

        static void UpdateGameRating(NpgsqlConnection conn, int gameId, int newRating)
        {
            string sql = "UPDATE UserLibrary SET rating = @rating WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", gameId);
                cmd.Parameters.AddWithValue("@rating", newRating);
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"обновлено игр с id={gameId}: {rows}");
            }
        }

        static void PrintAllUsers(NpgsqlConnection conn)
        {
            string sql = "SELECT id, username, email, full_name, pass, created_at FROM UserTable";
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id"]}, Username: {reader["username"]}, Email: {reader["email"]}, FullName: {reader["full_name"]}, Pass: {reader["pass"]}, Created: {reader["created_at"]}");
                }
            }
        }

        static void PrintAllGames(NpgsqlConnection conn)
        {
            string sql = "SELECT id, user_id, gameTitle, gameDevelopment, purchaseDate, rating FROM UserLibrary";
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id"]}, UserID: {reader["user_id"]}, Title: {reader["gameTitle"]}, Dev: {reader["gameDevelopment"]}, Date: {reader["purchaseDate"]}, Rating: {reader["rating"]}");
                }
            }
        }

        static void PrintGamesWithHighRating(NpgsqlConnection conn, int minRating)
        {
            string sql = "SELECT id, user_id, gameTitle, rating FROM UserLibrary WHERE rating > @minRating";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@minRating", minRating);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["id"]}, UserID: {reader["user_id"]}, Title: {reader["gameTitle"]}, Rating: {reader["rating"]}");
                    }
                }
                // Бл*яяяяяя(крик души)
            }
        }
    }
}