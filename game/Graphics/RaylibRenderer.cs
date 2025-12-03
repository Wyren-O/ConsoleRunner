using Raylib_cs;
using GameMap;


namespace Game.Graphics 
{
    public class RaylibRenderer 
    { 
            const int CellSize = 20;

            public static void Init()
            {
                Raylib.InitWindow(GameState.MapWidth * CellSize, GameState.MapHeight * CellSize + 50, "Village");
                Raylib.SetTargetFPS(60);
            }

            public static void Draw(GameState state)
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);

                for (int x = 0; x < GameState.MapWidth; x++)
                {
                    for (int y = 0; y < GameState.MapHeight; y++)
                    {
                        int terrainType = state.Map[x, y];
                        Color color = Color.Black;

                        switch (terrainType)
                        {
                            case 0: color = new Color(0, 121, 241, 255); break;
                            case 1: color = new Color(34, 139, 34, 255); break;
                            case 2: color = new Color(128, 128, 128, 255); break;
                            case 3: color = new Color(139, 69, 19, 255); break;
                        }

                        Raylib.DrawRectangle(x * CellSize, y * CellSize, CellSize, CellSize, color);

                        Raylib.DrawRectangleLines(x * CellSize, y * CellSize, CellSize, CellSize, new Color(0,0,0, 50));
                    }
                }
                Raylib.DrawRectangleLines(state.CursorX * CellSize, state.CursorY * CellSize, CellSize, CellSize, Color.Yellow);

                Raylib.DrawRectangle(0, GameState.MapHeight * CellSize, Raylib.GetScreenWidth(), 40, Color.DarkGray);
                Raylib.DrawText($"Gold: {state.Gold} | [WASD] Move", 10, GameState.MapHeight * CellSize + 10,20,Color.White);

                Raylib.EndDrawing();
            }

            public static bool ShouldClose()
            {
                return Raylib.WindowShouldClose();
            }

        public static void Close()
        {
            Raylib.CloseWindow();
        }
    }
}

