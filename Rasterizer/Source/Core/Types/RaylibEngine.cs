using Raylib_cs;
using System.Numerics;


class RaylibEngine(ViewPort viewport, Scene scene)
{
    public ViewPort viewport = viewport;

    public Scene scene = scene;

    public void RenderScene()
    {
        // Setup the window of the engine the initial texture and its related objects
        Raylib.InitWindow(viewport.width, viewport.height, "Real time perspective cube");
        Texture2D texture = Raylib.LoadTextureFromImage(Raylib.GenImageColor(viewport.width, viewport.height, Color.Black));
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
        Rectangle src = new(0, texture.Height, texture.Width, -texture.Height);
        Rectangle dest = new(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
        Vector2 origin = new(0, 0);

        // Setup for the color buffer to update the texture
        Color[] texColBuffer = new Color[viewport.width * viewport.height * 4]; // RGBA

        while (!Raylib.WindowShouldClose())
        {
            scene.UpdateScene();
            float3[,] image = scene.ProjectSceneToCamera(viewport.width, viewport.height);

            ToFlatByteArray(image, texColBuffer);
            Raylib.UpdateTexture(texture, texColBuffer);

            Raylib.BeginDrawing();
            Raylib.DrawTexturePro(texture, src, dest, origin, 0.0f, Color.White);
            Raylib.DrawFPS(10, 10);
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
        Raylib.UnloadTexture(texture);
    }

    private static void ToFlatByteArray(float3[,] image, Color[] data)
    {
        for (int j = 0; j < image.GetLength(1); j++)
        {
            for (int i = 0; i < image.GetLength(0); i++)
            {
                data[i + (j * 1024)] = new Color(
                    image[i, j].r / 225,
                    image[i, j].g / 225,
                    image[i, j].b / 225,
                    255
                );
            }
        }
    }
}