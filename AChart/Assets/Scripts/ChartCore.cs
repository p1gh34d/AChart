using System;
using System.Collections.Generic;
using UnityEngine;

namespace AChart
{
    [Serializable]
    public class Note
    {
        public float time;   // seconds from song start
        public int lane;     // 0..4 for GH-like 5-lane
    }

    [Serializable]
    public class Chart
    {
        public float bpm = 120f;
        public List<Note> notes = new List<Note>();
    }

    public class ChartPlayer : MonoBehaviour
    {
        public AudioSource audioSource;
        public Chart chart = new Chart();
        public float approachSeconds = 2.0f; // how long before hit line notes appear
        public RectTransform lanesRoot;      // parent for lane visuals
        public RectTransform notePrefab;     // UI prefab for a falling note
        public RectTransform notesContainer; // container for spawned notes
        public RectTransform hitLine;
        public float laneSpacing = 140f;
        public float pixelsPerSecond = 400f; // speed for scrolling notes

        private readonly List<(RectTransform rt, Note n)> _spawned = new();

        void Awake()
        {
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        }

        public void LoadDummyChart()
        {
            chart = new Chart { bpm = 120f };
            chart.notes.Clear();
            // simple test pattern over 4 bars at 120 BPM (0.5s per beat)
            for (int i = 0; i < 16; i++)
            {
                chart.notes.Add(new Note { time = i * 0.5f, lane = i % 5 });
            }
        }

        public void StartPlayback(AudioClip clip)
        {
            foreach (Transform t in notesContainer) Destroy(t.gameObject);
            _spawned.Clear();

            foreach (var n in chart.notes)
            {
                var go = Instantiate(notePrefab.gameObject, notesContainer);
                var rt = go.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(n.lane * laneSpacing, approachSeconds * pixelsPerSecond);
                _spawned.Add((rt, n));
            }

            audioSource.clip = clip;
            audioSource.Play();
        }

        void Update()
        {
            if (audioSource == null || audioSource.clip == null || !audioSource.isPlaying) return;
            float songTime = audioSource.time;
            float yHit = hitLine.anchoredPosition.y;

            for (int i = 0; i < _spawned.Count; i++)
            {
                var (rt, n) = _spawned[i];
                float dt = (n.time - songTime) + approachSeconds; // seconds until hit + approach
                float y = yHit + dt * pixelsPerSecond;
                var pos = rt.anchoredPosition;
                pos.y = y;
                pos.x = n.lane * laneSpacing;
                rt.anchoredPosition = pos;
                rt.gameObject.SetActive(y >= -2000 && y <= 2000);
            }
        }
    }
}
