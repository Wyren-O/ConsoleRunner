using System;
using GameMap;
using Cons.game.Graphcis;

namespace NotImportant
{
    class Program
    {
        static TheMap map = new TheMap();

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(TheMap.MapWidth + 5, TheMap.MapHeight + 5);

            while (true)
            {
                GraphicRender.Draw(map);
                ConsoleKeyInfo key = Console.ReadKey(true);
                HandleInput(key.Key);
            }
        }
        static void HandleInput(ConsoleKey key)
        {
            int newX = map.PlayerX;
            int newY = map.PlayerY;
            switch (key)
            {
                case ConsoleKey.W: newY--; break;
                case ConsoleKey.S: newY++; break;
                case ConsoleKey.D: newX++; break;
                case ConsoleKey.A: newX--; break;
                case ConsoleKey.Escape: Environment.Exit(0); break;
            }
            if (newX >= 0 && newX < TheMap.MapWidth && newY >= 0 && newY < TheMap.MapHeight) 
            { 
                map.PlayerX = newX;
                map.PlayerY = newY;
            }
        }
    }
}