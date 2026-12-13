using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Chart", menuName = "Afterman/New Chart")]
public class Chart : ScriptableObject
{
    public AudioClip Song;
    public float BPM = 120;
    public float ApproachSpeed = 1.5f;
    public Note[] Notes;
}

[Serializable]
public class Note
{
    public float Length = 1; // in beats
    public Position Position = Position.Center;
}