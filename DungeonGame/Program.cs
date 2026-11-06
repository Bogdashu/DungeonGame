using System;
using System.IO;
using System.Text;
using System.Text.Json;
using DungeonAdventure.Core;

namespace DungeonAdventure.ConsoleApp;
internal static class Program
{
    private const string SavePath = "dungeon_save.json";

    private static void Main()
    {
        // Установка цветов
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Black;
        Console.Clear();

        Console.OutputEncoding = Encoding.UTF8;
        IGameStorage storage = new JsonGameStorage();
        string message = "";

        while (true)
        {
            ClearScreen();
            Console.WriteLine("== ИГРА БРОДИЛКА ПО ПОДЗЕМЕЛЬЮ ==");
            Console.WriteLine("1 — новая игра\n2 — загрузить игру\n0 — выход из программы");
            if (message != "") Console.WriteLine(message);
            Console.Write("Нажмите клавишу меню: ");
            ConsoleKey key = Console.ReadKey(true).Key;
            message = "";

            if (key == ConsoleKey.D0 || key == ConsoleKey.NumPad0) return;
            DungeonGame game;
            if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
            {
                game = new DungeonGame();
            }
            else if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
            {
                try
                {
                    game = DungeonGame.Restore(storage.Load(SavePath));
                    message = "Игра загружена.";
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is JsonException || ex is ArgumentException || ex is InvalidOperationException)
                {
                    message = "Не удалось загрузить игру: " + ex.Message;
                    continue;
                }
            }
            else
            {
                message = "Неизвестный пункт меню.";
                continue;
            }

            message = Play(game, storage, message);
        }
    }

    private static string Play(DungeonGame game, IGameStorage storage, string message)
    {
        bool noAmmunition = false;
        while (true)
        {
            ClearScreen();
            ShowGame(game, noAmmunition: noAmmunition);
            if (message != "" && !noAmmunition) Console.WriteLine(message);
            if (game.IsWon || game.IsLost)
            {
                Console.WriteLine("====================");
                Console.WriteLine(game.IsWon ? "   ВЫ ПОБЕДИЛИ!" : "   ВЫ ПРОИГРАЛИ!");
                Console.WriteLine("====================");
                Console.WriteLine("Нажмите любую клавишу для возврата в главное меню.");
                Console.ReadKey(true);
                return "";
            }

            Console.WriteLine();
            Console.WriteLine("== УПРАВЛЕНИЕ ==");
            Console.WriteLine("W — вверх; A — влево; S — вниз; D — вправо. Можно использовать стрелки.");
            Console.WriteLine("F — выстрел в направлении последнего хода.");
            Console.WriteLine("5 — сохранить; 6 — сохранить и в меню; 0 — в меню без сохранения.");
            Console.Write("Нажмите клавишу: ");

            // Одна нажатая клавиша обрабатывается без ожидания Enter.
            ConsoleKeyInfo input = Console.ReadKey(true);
            noAmmunition = false;
            ConsoleKey key = input.Key;
            char letter = char.ToLowerInvariant(input.KeyChar);
            if (letter == 'ц') key = ConsoleKey.W;
            else if (letter == 'ф') key = ConsoleKey.A;
            else if (letter == 'ы') key = ConsoleKey.S;
            else if (letter == 'в') key = ConsoleKey.D;
            else if (letter == 'а') key = ConsoleKey.F;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    message = game.MovePlayer(0, -1);
                    break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    message = game.MovePlayer(0, 1);
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    message = game.MovePlayer(-1, 0);
                    break;
                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    message = game.MovePlayer(1, 0);
                    break;
                case ConsoleKey.F:
                    noAmmunition = game.Ammunition == 0;
                    if (game.Ammunition > 0 && game.TurnCount < int.MaxValue)
                        AnimateShot(game);
                    message = game.Shoot();
                    break;
                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                    Save(game, storage, out message);
                    break;
                case ConsoleKey.D6:
                case ConsoleKey.NumPad6:
                    if (Save(game, storage, out message)) return message;
                    break;
                case ConsoleKey.D0:
                case ConsoleKey.NumPad0:
                    return "Вы вернулись в главное меню без сохранения.";
                default:
                    message = "Неизвестная клавиша.";
                    break;
            }
        }
    }

    private static bool Save(DungeonGame game, IGameStorage storage, out string message)
    {
        try
        {
            storage.Save(SavePath, game.CaptureState());
            message = "Игра сохранена в файл " + SavePath + ".";
            return true;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
            ex is ArgumentException || ex is InvalidOperationException)
        {
            message = "Не удалось сохранить игру: " + ex.Message;
            return false;
        }
    }

    private static void ClearScreen()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
    }

    // Анимация использует данные модели и не изменяет состояние игры.
    private static void AnimateShot(DungeonGame game)
    {
        int distance = game.GetShotDistance();
        for (int i = 1; i <= distance; i++)
        {
            ClearScreen();
            ShowGame(game, game.PlayerX + i * game.DirectionX, game.PlayerY + i * game.DirectionY);
            Console.WriteLine("Выстрел...");
            System.Threading.Thread.Sleep(70);
        }
    }

    // Символьное представление использует состояние модели, но не меняет его.
    private static void ShowGame(DungeonGame game, int bulletX = -1, int bulletY = -1,
        bool noAmmunition = false)
    {
        Console.WriteLine("== ИГРА БРОДИЛКА ПО ПОДЗЕМЕЛЬЮ ==");
        Console.WriteLine();
        for (int y = 0; y < game.Map.Height; y++)
        {
            for (int x = 0; x < game.Map.Width; x++)
            {
                char symbol = game.Map.IsWalkable(x, y) ? ' ' : '#';
                if (DungeonGame.IsExit(x, y)) symbol = 'В';
                foreach (Treasure treasure in game.Treasures)
                    if (!treasure.IsCollected && treasure.X == x && treasure.Y == y) symbol = 'С';
                foreach (Enemy enemy in game.Enemies)
                    if (enemy.IsAlive && enemy.X == x && enemy.Y == y)
                        symbol = enemy is StationaryEnemy ? 'Н' : 'П';
                if (game.Player.X == x && game.Player.Y == y) symbol = 'И';
                if (bulletX == x && bulletY == y) symbol = '•';
                Console.Write(symbol);
                Console.Write(' ');
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine("== ИНФОРМАЦИОННОЕ МЕНЮ ==");
        Console.WriteLine("И — игрок; С — сокровище; В — выход.");
        Console.WriteLine("Н — неподвижный противник; П — подвижный противник.");
        Console.WriteLine("# — стена; пробел — свободная клетка.");
        Console.WriteLine("Здоровье: " + game.Player.Health + " / " + game.Player.MaxHealth +
            "; сокровища: " + game.CollectedCount + " / " + game.Treasures.Count);
        Console.WriteLine("Выходы: " +
            (game.CollectedCount == game.Treasures.Count ? "открыты" : "закрыты"));
        Console.WriteLine("Патроны: " + game.Ammunition +
            (noAmmunition ? "  ПАТРОНЫ ЗАКОНЧИЛИСЬ" : ""));
        string direction = game.DirectionX == 1 ? "вправо" : game.DirectionX == -1 ? "влево" :
            game.DirectionY == 1 ? "вниз" : "вверх";
        Console.WriteLine("Направление: " + direction);
        Console.WriteLine("Ходы: " + game.TurnCount);
    }
}