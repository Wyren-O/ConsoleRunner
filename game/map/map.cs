using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Xml.Schema;

namespace GameMap
{
    public class GameState
    {
        public const int MapWidth = 40;
        public const int MapHeight = 30;

        public int[,] Map { get; set; } = new int[MapWidth, MapHeight];

        public int CursorX { get; set; } = MapWidth / 2;
        public int CursorY { get; set; } = MapHeight / 2;

        public int Gold { get; set; } = 1000;

        public GameState()
        {
            GenerateWorld();
        }

        public void GenerateWorld()
        {
            Random rnd = new Random();
            for(int x = 0; x < MapWidth; x++)
            {
                for (int y = 0; y < MapHeight; y++)
                {
                    int roll = rnd.Next(0, 100);
                    if (roll < 20) Map[x, y] = 0;
                    else if (roll < 30) Map[x, y] = 2;
                    else Map[x, y] = 1;
                }
            }
            Map[CursorX, CursorY] = 1;
        }
    }
}