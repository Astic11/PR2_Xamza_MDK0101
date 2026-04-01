// ПР2_Махмудов_Коллекции_МДК0101

using System;
using System.Collections.Generic;
using System.Linq;

namespace ПР2_Махмудов_Коллекции_МДК0101
{
    
    public class Game
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }

        public Game(string title, string genre, double rating)
        {
            Title = title;
            Genre = genre;
            Rating = rating;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"🎮 {Title} | {Genre} | Рейтинг: {Rating:F1}/10");
        }
    }

    class Program
    {
        static List<Game> games = new List<Game>();

        static void Main(string[] args)
        {
            // Загружаем тестовые игры
            LoadSampleGames();

            Console.WriteLine("========================================");
            Console.WriteLine("        КОЛЛЕКЦИЯ ИГР");
            Console.WriteLine("========================================");

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllGames();
                        break;
                    case "2":
                        FilterByGenre();
                        break;
                    case "3":
                        SearchByRating();
                        break;
                    case "4":
                        SearchByTitleWord();
                        break;
                    case "5":
                        AddNewGame();
                        break;
                    case "6":
                        ShowStats();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Выход из программы. До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("        КОЛЛЕКЦИЯ ИГР");
            Console.WriteLine("========================================");
            Console.WriteLine($"Всего игр в коллекции: {games.Count}");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Показать все игры");
            Console.WriteLine("2. Фильтрация по жанру");
            Console.WriteLine("3. Поиск игр с рейтингом выше заданного");
            Console.WriteLine("4. Поиск игр по слову в названии");
            Console.WriteLine("5. Добавить новую игру");
            Console.WriteLine("6. Статистика коллекции");
            Console.WriteLine("0. Выход");
            Console.WriteLine("========================================");
            Console.Write("Выберите действие: ");
        }

        static void ShowAllGames()
        {
            Console.WriteLine("\n=== ВСЕ ИГРЫ В КОЛЛЕКЦИИ ===");

            if (games.Count == 0)
            {
                Console.WriteLine("Коллекция пуста");
                return;
            }

            for (int i = 0; i < games.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                games[i].PrintInfo();
            }
        }

        static void FilterByGenre()
        {
            Console.WriteLine("\n=== ФИЛЬТРАЦИЯ ПО ЖАНРУ ===");

            // Показываем все доступные жанры
            var genres = games.Select(g => g.Genre).Distinct().ToList();

            if (genres.Count == 0)
            {
                Console.WriteLine("Нет игр в коллекции");
                return;
            }

            Console.WriteLine("Доступные жанры:");
            for (int i = 0; i < genres.Count; i++)
            {
                int count = games.Count(g => g.Genre == genres[i]);
                Console.WriteLine($"{i + 1}. {genres[i]} ({count} игр)");
            }

            Console.Write("\nВведите название жанра: ");
            string genre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(genre))
            {
                Console.WriteLine("Жанр не может быть пустым");
                return;
            }

            var filtered = games.Where(g => g.Genre.ToLower() == genre.ToLower()).ToList();

            if (filtered.Count == 0)
            {
                Console.WriteLine($"Игры в жанре '{genre}' не найдены");
                return;
            }

            Console.WriteLine($"\nИгры в жанре '{genre}':");
            foreach (var game in filtered)
            {
                game.PrintInfo();
            }
        }

        static void SearchByRating()
        {
            Console.WriteLine("\n=== ПОИСК ПО РЕЙТИНГУ ===");

            Console.Write("Введите минимальный рейтинг (от 0 до 10): ");
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double minRating))
            {
                Console.WriteLine("Ошибка: введите число");
                return;
            }

            if (minRating < 0 || minRating > 10)
            {
                Console.WriteLine("Рейтинг должен быть от 0 до 10");
                return;
            }

            var filtered = games.Where(g => g.Rating >= minRating)
                                .OrderByDescending(g => g.Rating)
                                .ToList();

            if (filtered.Count == 0)
            {
                Console.WriteLine($"Игр с рейтингом выше {minRating} не найдено");
                return;
            }

            Console.WriteLine($"\nИгры с рейтингом выше {minRating}:");
            foreach (var game in filtered)
            {
                game.PrintInfo();
            }
        }

        static void SearchByTitleWord()
        {
            Console.WriteLine("\n=== ПОИСК ПО СЛОВУ В НАЗВАНИИ ===");

            Console.Write("Введите слово для поиска: ");
            string word = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(word))
            {
                Console.WriteLine("Слово не может быть пустым");
                return;
            }

            // Простой поиск без StringComparison
            var found = new List<Game>();
            foreach (var game in games)
            {
                if (game.Title.ToLower().Contains(word.ToLower()))
                {
                    found.Add(game);
                }
            }

            if (found.Count == 0)
            {
                Console.WriteLine($"Игры со словом '{word}' в названии не найдены");
                return;
            }

            Console.WriteLine($"\nНайдено игр: {found.Count}");
            foreach (var game in found)
            {
                game.PrintInfo();

                // Показываем где именно найдено слово
                int index = game.Title.ToLower().IndexOf(word.ToLower());
                if (index >= 0)
                {
                    Console.WriteLine($"   (слово найдено на позиции {index + 1})");
                }
            }
        }

        static void AddNewGame()
        {
            Console.WriteLine("\n=== ДОБАВЛЕНИЕ НОВОЙ ИГРЫ ===");

            Console.Write("Введите название игры: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Название не может быть пустым");
                return;
            }

            Console.Write("Введите жанр: ");
            string genre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(genre))
            {
                Console.WriteLine("Жанр не может быть пустым");
                return;
            }

            Console.Write("Введите рейтинг (от 0 до 10): ");
            if (!double.TryParse(Console.ReadLine(), out double rating))
            {
                Console.WriteLine("Ошибка: введите число");
                return;
            }

            if (rating < 0 || rating > 10)
            {
                Console.WriteLine("Рейтинг должен быть от 0 до 10");
                return;
            }

            Game newGame = new Game(title, genre, rating);
            games.Add(newGame);

            Console.WriteLine($"\n✓ Игра '{title}' добавлена в коллекцию!");
        }

        static void ShowStats()
        {
            Console.WriteLine("\n=== СТАТИСТИКА КОЛЛЕКЦИИ ===");

            if (games.Count == 0)
            {
                Console.WriteLine("Коллекция пуста");
                return;
            }

            // Общая статистика
            double avgRating = 0;
            foreach (var g in games)
            {
                avgRating += g.Rating;
            }
            avgRating /= games.Count;

            Console.WriteLine($"Всего игр: {games.Count}");
            Console.WriteLine($"Средний рейтинг: {avgRating:F2}/10");

            // Лучшая и худшая игра
            Game bestGame = games[0];
            Game worstGame = games[0];

            foreach (var g in games)
            {
                if (g.Rating > bestGame.Rating) bestGame = g;
                if (g.Rating < worstGame.Rating) worstGame = g;
            }

            Console.WriteLine($"\nЛучшая игра: {bestGame.Title} ({bestGame.Rating}/10)");
            Console.WriteLine($"Худшая игра: {worstGame.Title} ({worstGame.Rating}/10)");

            // Статистика по жанрам
            Console.WriteLine("\nСтатистика по жанрам:");

            var genreList = new List<string>();
            foreach (var g in games)
            {
                if (!genreList.Contains(g.Genre))
                    genreList.Add(g.Genre);
            }

            foreach (var genre in genreList)
            {
                int count = 0;
                double sumRating = 0;

                foreach (var g in games)
                {
                    if (g.Genre == genre)
                    {
                        count++;
                        sumRating += g.Rating;
                    }
                }

                double avg = count > 0 ? sumRating / count : 0;
                Console.WriteLine($"  {genre}: {count} игр (ср.рейтинг: {avg:F1})");
            }

            // Рейтинговые категории
            Console.WriteLine("\nРейтинговые категории:");
            int excellent = 0, good = 0, average = 0, bad = 0;

            foreach (var g in games)
            {
                if (g.Rating >= 8) excellent++;
                else if (g.Rating >= 6) good++;
                else if (g.Rating >= 4) average++;
                else bad++;
            }

            Console.WriteLine($"  Отлично (8+): {excellent} игр");
            Console.WriteLine($"  Хорошо (6-7.9): {good} игр");
            Console.WriteLine($"  Средне (4-5.9): {average} игр");
            Console.WriteLine($"  Плохо (менее 4): {bad} игр");
        }

        static void LoadSampleGames()
        {
            games.Add(new Game("The Witcher 3", "RPG", 9.5));
            games.Add(new Game("Cyberpunk 2077", "RPG", 8.0));
            games.Add(new Game("CS:GO", "Шутер", 8.5));
            games.Add(new Game("Dota 2", "MOBA", 8.0));
            games.Add(new Game("Minecraft", "Песочница", 9.0));
            games.Add(new Game("Red Dead Redemption 2", "Экшн", 9.8));
            games.Add(new Game("Stardew Valley", "Симулятор", 8.5));
            games.Add(new Game("Dark Souls 3", "Экшн", 9.0));
            games.Add(new Game("Portal 2", "Головоломка", 9.5));
            games.Add(new Game("Hollow Knight", "Платформер", 9.0));
            games.Add(new Game("Among Us", "Мультиплеер", 7.0));
            games.Add(new Game("The Sims 4", "Симулятор", 6.5));
        }
    }
}