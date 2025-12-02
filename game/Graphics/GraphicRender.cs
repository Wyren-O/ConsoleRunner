using System;
using GameMap;

namespace Cons.game.Graphcis
{
    public class GraphicRender
    {
        public static void Draw(TheMap map)
        {
            Console.SetCursorPosition(0, 0);

            for (int y = 0; y < TheMap.MapHeight; y++)
            {
                for (int x = 0; x < TheMap.MapWidth; x++)
                {
                    if (x == map.PlayerX && y == map.PlayerY)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("@");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(".");
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
            Console.WriteLine($"X: {map.PlayerX}, Y: {map.PlayerY}   ");
        }
    }
}
