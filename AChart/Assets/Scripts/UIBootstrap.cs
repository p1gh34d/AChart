using UnityEngine;
using UnityEngine.UI;

namespace AChart
{
    public class UIBootstrap : MonoBehaviour
    {
        public Canvas canvas;
        public RectTransform lanes;
        public RectTransform notesContainer;
        public RectTransform hitLine;
        public RectTransform notePrefab;
        public AudioClip testClip;

        void Start()
        {
            var player = gameObject.AddComponent<ChartPlayer>();
            player.lanesRoot = lanes;
            player.notesContainer = notesContainer;
            player.hitLine = hitLine;
            player.notePrefab = notePrefab;
            player.LoadDummyChart();
            if (testClip != null)
            {
                player.StartPlayback(testClip);
            }
        }
    }
}
