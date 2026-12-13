using System;
using Microsoft.Xna.Framework;

namespace Aurora.Engine.Camera;

public class Camera2D
{
    public Vector2 Position { get; set; }
    public float Zoom { get; set; } = 1f;
    public float ViewportWidth { get; set; } = 1280f;
    public float ViewportHeight { get; set; } = 720f;

    public Matrix Transform
    {
        get
        {
            float cx = (float)Math.Round(-Position.X * Zoom + ViewportWidth / 2f);
            float cy = (float)Math.Round(-Position.Y * Zoom + ViewportHeight / 2f);
            
            return Matrix.CreateScale(Zoom, Zoom, 1f) * 
                   Matrix.CreateTranslation(cx, cy, 0f);
        }
    }

    public void ConfigureView(int tilesX, int tilesY, int tileSize)
    {
        // Calculamos la escala requerida para ajustar el número deseado de tiles en pantalla
        float scaleX = ViewportWidth / (tilesX * tileSize);
        float scaleY = ViewportHeight / (tilesY * tileSize);
        
        // Elegimos el valor mínimo para asegurar que quepa la rejilla solicitada completa
        Zoom = Math.Min(scaleX, scaleY);
    }
}