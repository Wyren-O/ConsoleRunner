using System;

namespace NA
{

    public class Crop
    {
        public int X { get; set; }
        public int Y { get; set; }

        public int Growth { get; set; } = 0;
        public bool Mutated { get; set; } = false;

        public Crop(int x, int y)
        {
            X = x;
            Y = y;
        }

        public char GetSymbol()
        {
            if (Growth == 0) return '.';
            if (Growth == 1) return 'i';
            return Mutated ? '¥' : 'Y';
        }

        public void Grow()
        {
            if (Growth < 2)
            {
                Growth++;
            }
        }
    }
}