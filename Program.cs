using System;
using System.Data.SqlClient;

namespace VegetablesAndFruitsApp
{
    class Program
    {
        // Строка подключения (замените на ваш сервер, если отличается)
        private static string connectionString = @"Server=LAPTOP-B72E3NHP\SQLEXPRESS; Database=VegetablesAndFruits; Integrated Security=True; TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Меню приложения:");
                Console.WriteLine("1. Подключиться к базе данных");
                Console.WriteLine("2. Отобразить всю информацию из таблицы");
                Console.WriteLine("3. Отобразить все названия");
                Console.WriteLine("4. Отобразить все цвета");
                Console.WriteLine("5. Показать максимальную калорийность");
                Console.WriteLine("6. Показать минимальную калорийность");
                Console.WriteLine("7. Показать среднюю калорийность");
                Console.WriteLine("8. Показать количество овощей");
                Console.WriteLine("9. Показать количество фруктов");
                Console.WriteLine("10. Показать количество овощей и фруктов заданного цвета");
                Console.WriteLine("11. Показать количество овощей и фруктов каждого цвета");
                Console.WriteLine("12. Показать овощи и фрукты с калорийностью ниже указанной");
                Console.WriteLine("13. Показать овощи и фрукты с калорийностью выше указанной");
                Console.WriteLine("14. Показать овощи и фрукты с калорийностью в диапазоне");
                Console.WriteLine("15. Показать овощи и фрукты желтого или красного цвета");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ConnectToDatabase();
                        break;
                    case "2":
                        DisplayAllProducts();
                        break;
                    case "3":
                        DisplayAllNames();
                        break;
                    case "4":
                        DisplayAllColors();
                        break;
                    case "5":
                        DisplayMaxCalories();
                        break;
                    case "6":
                        DisplayMinCalories();
                        break;
                    case "7":
                        DisplayAvgCalories();
                        break;
                    case "8":
                        DisplayVegetableCount();
                        break;
                    case "9":
                        DisplayFruitCount();
                        break;
                    case "10":
                        DisplayCountByColor();
                        break;
                    case "11":
                        DisplayCountByEachColor();
                        break;
                    case "12":
                        DisplayBelowCalories();
                        break;
                    case "13":
                        DisplayAboveCalories();
                        break;
                    case "14":
                        DisplayInRangeCalories();
                        break;
                    case "15":
                        DisplayYellowOrRed();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
                Console.WriteLine("Нажмите пробел для продолжения...");
                while (Console.ReadKey(true).KeyChar != ' ') { }


            }
        }

        // Задание 2: Подключение/отключение
        private static void ConnectToDatabase()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("Подключение к базе данных успешно!");
                    // Здесь можно добавить логику отключения, но для простоты просто открываем и закрываем
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка подключения: {ex.Message}");
                }
            }
        }

        // Задание 3: Вся таблица
        private static void DisplayAllProducts()
        {
            ExecuteQuery("SELECT * FROM Products", reader =>
            {
                Console.WriteLine("ID | Название | Тип | Цвет | Калорийность");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]} | {reader["Name"]} | {reader["Type"]} | {reader["Color"]} | {reader["Calories"]}");
                }
            });
        }

        // Задание 3: Названия
        private static void DisplayAllNames()
        {
            ExecuteQuery("SELECT Name FROM Products", reader =>
            {
                Console.WriteLine("Названия:");
                while (reader.Read())
                {
                    Console.WriteLine(reader["Name"]);
                }
            });
        }

        // Задание 3: Цвета
        private static void DisplayAllColors()
        {
            ExecuteQuery("SELECT DISTINCT Color FROM Products", reader =>
            {
                Console.WriteLine("Цвета:");
                while (reader.Read())
                {
                    Console.WriteLine(reader["Color"]);
                }
            });
        }

        // Задание 3: Макс калорийность
        private static void DisplayMaxCalories()
        {
            ExecuteQuery("SELECT MAX(Calories) AS MaxCalories FROM Products", reader =>
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Максимальная калорийность: {reader["MaxCalories"]}");
                }
            });
        }

        // Задание 3: Мин калорийность
        private static void DisplayMinCalories()
        {
            ExecuteQuery("SELECT MIN(Calories) AS MinCalories FROM Products", reader =>
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Минимальная калорийность: {reader["MinCalories"]}");
                }
            });
        }

        // Задание 3: Средняя калорийность
        private static void DisplayAvgCalories()
        {
            ExecuteQuery("SELECT AVG(Calories) AS AvgCalories FROM Products", reader =>
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Средняя калорийность: {Math.Round((double)reader["AvgCalories"], 2)}");
                }
            });
        }

        // Задание 4: Количество овощей
        private static void DisplayVegetableCount()
        {
            ExecuteQuery("SELECT COUNT(*) AS Count FROM Products WHERE Type = 'Овощ'", reader =>
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Количество овощей: {reader["Count"]}");
                }
            });
        }

        // Задание 4: Количество фруктов
        private static void DisplayFruitCount()
        {
            ExecuteQuery("SELECT COUNT(*) AS Count FROM Products WHERE Type = 'Фрукт'", reader =>
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Количество фруктов: {reader["Count"]}");
                }
            });
        }

        // Задание 4: Количество по заданному цвету
        private static void DisplayCountByColor()
        {
            Console.Write("Введите цвет: ");
            string color = Console.ReadLine();
            ExecuteQuery($"SELECT COUNT(*) AS Count FROM Products WHERE Color = '{color}'", reader =>
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Количество овощей и фруктов цвета '{color}': {reader["Count"]}");
                }
            });
        }

        // Задание 4: Количество каждого цвета
        private static void DisplayCountByEachColor()
        {
            ExecuteQuery("SELECT Color, COUNT(*) AS Count FROM Products GROUP BY Color", reader =>
            {
                Console.WriteLine("Цвет | Количество");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Color"]} | {reader["Count"]}");
                }
            });
        }

        // Задание 4: Калорийность ниже указанной
        private static void DisplayBelowCalories()
        {
            Console.Write("Введите калорийность: ");
            int calories = int.Parse(Console.ReadLine());
            ExecuteQuery($"SELECT * FROM Products WHERE Calories < {calories}", reader =>
            {
                Console.WriteLine("Название | Тип | Цвет | Калорийность");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Name"]} | {reader["Type"]} | {reader["Color"]} | {reader["Calories"]}");
                }
            });
        }

        // Задание 4: Калорийность выше указанной
        private static void DisplayAboveCalories()
        {
            Console.Write("Введите калорийность: ");
            int calories = int.Parse(Console.ReadLine());
            ExecuteQuery($"SELECT * FROM Products WHERE Calories > {calories}", reader =>
            {
                Console.WriteLine("Название | Тип | Цвет | Калорийность");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Name"]} | {reader["Type"]} | {reader["Color"]} | {reader["Calories"]}");
                }
            });
        }

        // Задание 4: Калорийность в диапазоне
        private static void DisplayInRangeCalories()
        {
            Console.Write("Введите минимальную калорийность: ");
            int min = int.Parse(Console.ReadLine());
            Console.Write("Введите максимальную калорийность: ");
            int max = int.Parse(Console.ReadLine());
            ExecuteQuery($"SELECT * FROM Products WHERE Calories BETWEEN {min} AND {max}", reader =>
            {
                Console.WriteLine("Название | Тип | Цвет | Калорийность");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Name"]} | {reader["Type"]} | {reader["Color"]} | {reader["Calories"]}");
                }
            });
        }

        // Задание 4: Желтые или красные
        private static void DisplayYellowOrRed()
        {
            ExecuteQuery("SELECT * FROM Products WHERE Color IN ('Желтый', 'Красный')", reader =>
            {
                Console.WriteLine("Название | Тип | Цвет | Калорийность");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Name"]} | {reader["Type"]} | {reader["Color"]} | {reader["Calories"]}");
                }
            });
        }

        // Вспомогательный метод для выполнения запросов
        private static void ExecuteQuery(string query, Action<SqlDataReader> processReader)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            processReader(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка выполнения запроса: {ex.Message}");
                }
            }
        }
    }
}
