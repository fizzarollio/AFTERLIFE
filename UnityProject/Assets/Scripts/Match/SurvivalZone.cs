using UnityEngine;

namespace Vexora.Match
{
    public sealed class SurvivalZone : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField, Min(1f)] private float startRadius = 30f;
        [SerializeField, Min(1f)] private float endRadius = 5f;
        [SerializeField, Min(10f)] private float shrinkDuration = 120f;
        [SerializeField] private AnimationCurve shrinkCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        private float elapsed;
        public float CurrentRadius { get; private set; }

        private void Start() { ApplyRadius(startRadius); }

        private void Update()
        {
            elapsed = Mathf.Min(shrinkDuration, elapsed + Time.deltaTime);
            float t = shrinkCurve.Evaluate(elapsed / shrinkDuration);
            ApplyRadius(Mathf.Lerp(startRadius, endRadius, t));
        }

        private void ApplyRadius(float radius)
        {
            CurrentRadius = radius;
            if (visual != null) visual.localScale = new Vector3(radius * 2f, visual.localScale.y, radius * 2f);
        }

        public bool Contains(Vector3 position)
        {
            Vector3 flat = position - transform.position;
            flat.y = 0f;
            return flat.sqrMagnitude <= CurrentRadius * CurrentRadius;
        }
    }
}