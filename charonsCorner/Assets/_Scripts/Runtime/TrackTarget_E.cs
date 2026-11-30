using UnityEngine;
using System;

namespace CharonsCorner.Runtime
{
    public class TrackTarget_E : MonoBehaviour
    {
        [HideInInspector] public Transform TargetObject;
        [HideInInspector] public float Speed = 25f;

        public event Action OnTargetReached;

        // Update is called once per frame
        void Update()
        {
            if (TargetObject == null) return;

            transform.position = Vector3.MoveTowards(transform.position, TargetObject.position, Speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, TargetObject.position) < 0.01f)
            {
                OnTargetReached?.Invoke();
                enabled = false;
            }
        }
    }
}
