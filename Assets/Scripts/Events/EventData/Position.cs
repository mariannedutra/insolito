// Scripts/Events/EventData/Position.cs
// Representa uma posição 2D no mapa.
[System.Serializable] // Permite que seja visualizado e editado no Inspector do Unity
public struct Position
{
    public float x; // Em C#, 'number' geralmente se traduz para float ou double para posições.
    public float y; // Usaremos float por ser comum em Unity para posições 2D.

    public Position(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
}