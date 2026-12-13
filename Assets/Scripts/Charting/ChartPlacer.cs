using System;
using System.Collections.Generic;
using UnityEngine;

public class ChartPlacer : MonoBehaviour
{
    [SerializeField] private Chart chart;
    
    [Tooltip("Should be the same array as the Position enum")] // before i forget lol
    [SerializeField] private GameObject[] NotePrefabs;
    [SerializeField] private float startingGrace;
    [SerializeField] private AudioSource source;

    private readonly List<Transform> _spawnedNotes = new();

    private void Start()
    {
        var spawnPos = startingGrace; // for tomorrow, but i think the starting grace is wrong in units, check line 35
        source.clip = chart.Song;
        
        foreach (var note in chart.Notes)
        {
            var notePrefab = Instantiate(NotePrefabs[(int)note.Position]).GetComponent<Transform>();
            _spawnedNotes.Add(notePrefab);
            notePrefab.position = new Vector3(0, 0, spawnPos);

            var zScale = note.Length * chart.ApproachSpeed;
            notePrefab.localScale = new Vector3(1, 1, zScale);
            spawnPos += zScale;
        }
    }

    private void Update()
    {
        if (Time.time - startingGrace / (chart.ApproachSpeed * chart.BPM / 60) >= 0 && !source.isPlaying)
        {
            source.Play();
        }
        
        foreach (var spawnedNote in _spawnedNotes)
        {
            spawnedNote.position -= new Vector3(0, 0, chart.ApproachSpeed * chart.BPM / 60 * Time.deltaTime);
        }
    }
}
