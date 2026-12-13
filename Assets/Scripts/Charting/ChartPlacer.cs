using System;
using System.Collections.Generic;
using UnityEngine;

public class ChartPlacer : MonoBehaviour
{
    [SerializeField] private Chart chart;
    
    [Tooltip("Should be the same array as the Position enum")] // before i forget lol
    [SerializeField] private GameObject[] NotePrefabs;
    [SerializeField] private float startingGrace;

    private readonly List<Transform> _spawnedNotes = new();

    private void Start()
    {
        var spawnPos = startingGrace;
        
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
        foreach (var spawnedNote in _spawnedNotes)
        {
            spawnedNote.position -= new Vector3(0, 0, chart.ApproachSpeed * chart.BPM / 60 * Time.deltaTime);
        }
    }
}
