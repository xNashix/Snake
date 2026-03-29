using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.CursorVisible = false;

        Console.SetWindowSize(40, 20);
        Console.SetBufferSize(40, 20);
        Console.Clear();

        Game game = new Game(32, 16);

        while (true)
        {
            Draw(game);
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                game.ChangeDirection(key);
            }

            bool alive = game.Update();

            if (!alive)
                break;

            Thread.Sleep(200);
        }

        Console.SetCursorPosition(5, 8);
        Console.WriteLine("Game Over! Score: " + game.Score);
    }

    static void Draw(Game game)
    {
        Console.Clear();

        // borders
        for (int i = 0; i < game.Width; i++)
        {
            Console.SetCursorPosition(i, 0);
            Console.Write("■");
            Console.SetCursorPosition(i, game.Height - 1);
            Console.Write("■");
        }

        for (int i = 0; i < game.Height; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write("■");
            Console.SetCursorPosition(game.Width - 1, i);
            Console.Write("■");
        }

        // snake head
        Console.SetCursorPosition(game.Head.x, game.Head.y);
        Console.Write("■");

        // body
        foreach (var part in game.Body)
        {
            Console.SetCursorPosition(part.x, part.y);
            Console.Write("■");
        }

        // berry
        Console.SetCursorPosition(game.Berry.x, game.Berry.y);
        Console.Write("●");
    }
}

class Game
{
    public int Width { get; }
    public int Height { get; }

    public int Score { get; private set; }

    public (int x, int y) Head;
    public List<(int x, int y)> Body = new();

    public (int x, int y) Berry;

    private string direction = "RIGHT";
    private Random random = new Random();

    public Game(int width, int height)
    {
        Width = width;
        Height = height;

        Head = (width / 2, height / 2);
        Score = 5;

        SpawnBerry();
    }

    public bool Update()
    {
        Body.Add(Head);

        switch (direction)
        {
            case "UP": Head = (Head.x, Head.y - 1); break;
            case "DOWN": Head = (Head.x, Head.y + 1); break;
            case "LEFT": Head = (Head.x - 1, Head.y); break;
            case "RIGHT": Head = (Head.x + 1, Head.y); break;
        }

        if (Body.Count > Score)
            Body.RemoveAt(0);

        // collision with walls
        if (Head.x <= 0 || Head.x >= Width - 1 ||
            Head.y <= 0 || Head.y >= Height - 1)
            return false;

        // collision with body
        foreach (var part in Body)
            if (part == Head)
                return false;

        // berry
        if (Head == Berry)
        {
            Score++;
            SpawnBerry();
        }

        return true;
    }

    private void SpawnBerry()
    {
        Berry = (random.Next(1, Width - 2), random.Next(1, Height - 2));
    }

    public void ChangeDirection(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (direction != "DOWN") direction = "UP";
                break;
            case ConsoleKey.DownArrow:
                if (direction != "UP") direction = "DOWN";
                break;
            case ConsoleKey.LeftArrow:
                if (direction != "RIGHT") direction = "LEFT";
                break;
            case ConsoleKey.RightArrow:
                if (direction != "LEFT") direction = "RIGHT";
                break;
        }
    }
}
