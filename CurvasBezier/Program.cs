using System;
using System.Numerics;
using Raylib_cs;

Vector2[] iniciales =
{
    new(140, 460), new(220, 140), new(540, 140), new(620, 460)
};
Vector2[] puntos = (Vector2[])iniciales.Clone();

int seleccionado = -1;
int muestras = 50;
bool mostrarGuias = true;
float progreso = 0f;
float velocidad = 0.30f;

Raylib.InitWindow(800, 580, "Curvas de Bezier");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    Vector2 mouse = Raylib.GetMousePosition();

    if (Raylib.IsKeyPressed(MouseButtonKeyPlus()))
        muestras = Math.Min(200, muestras + 1);

    if (Raylib.IsKeyPressed(KeyboardKey.Minus) ||
        Raylib.IsKeyPressed(KeyboardKey.KpSubtract))
        muestras = Math.Max(4, muestras - 1);

    if (Raylib.IsKeyPressed(KeyboardKey.G))
        mostrarGuias = !mostrarGuias;

    if (Raylib.IsKeyPressed(KeyboardKey.Space))
        velocidad = velocidad == 0f ? 0.30f : 0f;

    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        Array.Copy(iniciales, puntos, puntos.Length);
        seleccionado = -1;
        progreso = 0f;
    }

    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        float distanciaMinima = 12f;
        for (int i = 0; i < puntos.Length; i++)
        {
            float distancia = Vector2.Distance(mouse, puntos[i]);
            if (distancia <= distanciaMinima)
            {
                seleccionado = i;
                distanciaMinima = distancia;
            }
        }
    }

    if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        seleccionado = -1;

    if (seleccionado >= 0 && Raylib.IsMouseButtonDown(MouseButton.Left))
        puntos[seleccionado] = mouse;

    progreso += velocidad * Raylib.GetFrameTime();
    if (progreso > 1f)
        progreso %= 1f;

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);

    if (mostrarGuias)
    {
        for (int i = 1; i < puntos.Length; i++)
            Raylib.DrawLineEx(puntos[i - 1], puntos[i], 1f, Color.Gray);
    }

    Vector2 anterior = puntos[0];
    for (int i = 1; i < muestras; i++)
    {
        float t = i / (float)(muestras - 1);
        Vector2 actual = EvaluarBezier(puntos, t);
        Raylib.DrawLineEx(anterior, actual, 3f, Color.DarkBlue);
        anterior = actual;
    }

    for (int i = 0; i < puntos.Length; i++)
    {
        Vector2 p = puntos[i];
        Raylib.DrawCircleV(p, 7f, i == seleccionado ? Color.Orange : Color.DarkBlue);
        Raylib.DrawText($"P{i}", (int)p.X + 10, (int)p.Y - 10, 18, Color.DarkGray);
    }

    Raylib.DrawCircleV(EvaluarBezier(puntos, progreso), 8f, Color.Red);
    Raylib.DrawText("Arrastra los puntos | G: guias | R: reiniciar", 20, 20, 20, Color.DarkGray);
    Raylib.DrawText("+/-: muestras | Espacio: pausar o continuar", 20, 48, 20, Color.DarkGray);
    Raylib.DrawText($"Muestras: {muestras}   t: {progreso:F2}   Velocidad: {velocidad:F2}",
        20, 76, 20, Color.DarkBlue);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

static Vector2 EvaluarBezier(Vector2[] p, float t)
{
    Vector2 a = Vector2.Lerp(p[0], p[1], t); // A
    Vector2 b = Vector2.Lerp(p[1], p[2], t); // B
    Vector2 c = Vector2.Lerp(p[2], p[3], t); // C
    Vector2 d = Vector2.Lerp(a, b, t);       // D
    Vector2 e = Vector2.Lerp(b, c, t);       // E
    return Vector2.Lerp(d, e, t);           // B(t)
}

static KeyboardKey MouseButtonKeyPlus()
{
    return Raylib.IsKeyPressed(KeyboardKey.KpAdd) ? KeyboardKey.KpAdd : KeyboardKey.Equal;
}
