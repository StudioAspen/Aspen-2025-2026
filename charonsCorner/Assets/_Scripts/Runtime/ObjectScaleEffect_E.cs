using System.Collections;
using UnityEngine;

namespace CharonsCorner.Runtime
{
    public class ObjectScaleEffect_E : MonoBehaviour
    {
        private Vector3 _baseScale;
        private float _spawnLerpDuration;
        private float _despawnLerpDuration;
        private float _lifeTime;

        public void Initialize(float spawnDuration, float despawnDuration, float lifeTime)
        {
            _baseScale = transform.localScale;
            _spawnLerpDuration = spawnDuration;
            _despawnLerpDuration = despawnDuration;
            _lifeTime = lifeTime;

            transform.localScale = Vector3.zero;
            StartCoroutine(ScaleRoutine());
        }

        private IEnumerator ScaleRoutine()
        {
            // Scale up
            float elapsed = 0f;
            while (elapsed < _spawnLerpDuration)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(Vector3.zero, _baseScale, elapsed / _spawnLerpDuration);
                yield return null;
            }
            transform.localScale = _baseScale;

            // Wait for lifetime minus the time it takes to despawn
            // If lifetime is shorter than despawn duration, we might need to handle it, 
            // but usually LifeTime > DespawnDuration.
            float waitTime = _lifeTime - _spawnLerpDuration - _despawnLerpDuration;
            if (waitTime > 0)
            {
                yield return new WaitForSeconds(waitTime);
            }

            // Scale down
            elapsed = 0f;
            while (elapsed < _despawnLerpDuration)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(_baseScale, Vector3.zero, elapsed / _despawnLerpDuration);
                yield return null;
            }
            transform.localScale = Vector3.zero;

            Destroy(gameObject);
        }
    }
}
