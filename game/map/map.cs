using System;

namespace GameMap
{
    public class TheMap
    {
        public static int MapWidth = 60;
        public static int MapHeight = 20;

        public int PlayerX { get; set; } = 5;
        public int PlayerY { get; set; } = 5;

        public static HttpClient client = new HttpClient();

        public static void Init()
        {
            Console.WriteLine("Загрузка");
        }
    }
}