// Assets/Scripts/Rooms/RoomData.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Rooms/RoomData")]
public class RoomData : ScriptableObject
{
    public string sceneName;          // Nome exato da cena no Build Settings
    public Vector2 spawnPosition;     // Onde o player aparece
    public AudioClip backgroundMusic; // Opcional
}
