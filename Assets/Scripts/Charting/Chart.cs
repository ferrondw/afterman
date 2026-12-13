using UnityEngine;

[CreateAssetMenu(fileName = "New Chart", menuName = "Afterman/New Chart")]
public class Chart : ScriptableObject
{
    public float BPM;
    public Note[] Notes;
}

public abstract class Note
{
    public float Length = 1; // in beats
    public Position Position = Position.Center;
}