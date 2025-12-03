using System;
using Raylib_cs;
using Game.Graphics;
using GameMap;


namespace TheGame
{
    class Program
    {
        static GameState state = new GameState();

        static void Main()
        {
            RaylibRenderer.Init();

            while (!RaylibRenderer.ShouldClose())
            {
                if (Raylib.IsKeyPressed(KeyboardKey.W) && state.CursorY > 0) state.CursorY--;
                if (Raylib.IsKeyPressed(KeyboardKey.S) && state.CursorY < GameState.MapHeight - 1) 
                    if (state.Map[state.PlayerX + 1, state.PlayerY] != 2)
                    {
                        state.PlayerX++;
                    };
                if (Raylib.IsKeyPressed(KeyboardKey.A) && state.CursorX > 0) state.CursorX--;
                if (Raylib.IsKeyPressed(KeyboardKey.D) && state.CursorX < GameState.MapWidth - 1) state.CursorX++;

                if (Raylib.IsKeyPressed(KeyboardKey.Space))
                {
                    if (state.Gold >= 100 && state.Map[state.CursorX, state.CursorY] == 1)
                    {
                        state.Map[state.CursorX, state.CursorY] = 3;
                        state.Gold -= 100;
                    }
                }

                RaylibRenderer.Draw(state);
            }
            RaylibRenderer.Close();
        }
    }
}