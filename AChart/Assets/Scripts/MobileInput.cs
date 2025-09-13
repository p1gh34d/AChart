using UnityEngine;
using UnityEngine.EventSystems;

namespace AChart
{
    public class MobileInput : MonoBehaviour
    {
        public Camera uiCamera;
        public RectTransform content;
        public float zoomMin = 0.5f;
        public float zoomMax = 2.5f;
        public float panSpeed = 1.0f;

        private Vector2 _lastPanPos;
        private bool _isPanning;

        void Update()
        {
            if (Input.touchCount == 1)
            {
                var t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began)
                {
                    _isPanning = true;
                    _lastPanPos = t.position;
                }
                else if (t.phase == TouchPhase.Moved && _isPanning)
                {
                    var delta = t.position - _lastPanPos;
                    _lastPanPos = t.position;
                    content.anchoredPosition += delta * panSpeed;
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    _isPanning = false;
                }
            }
            else if (Input.touchCount == 2)
            {
                var t0 = Input.GetTouch(0);
                var t1 = Input.GetTouch(1);
                var prevDist = (t0.position - t0.deltaPosition) - (t1.position - t1.deltaPosition);
                var curDist = t0.position - t1.position;
                float prevMag = prevDist.magnitude;
                float curMag = curDist.magnitude;
                float delta = curMag - prevMag;

                float scale = Mathf.Clamp(content.localScale.x + (delta / 1000f), zoomMin, zoomMax);
                content.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
}
