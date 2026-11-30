using UnityEngine;
using MoreMountains.Feedbacks;

namespace CharonsCorner.Runtime
{
    public class MoveObject_E : MonoBehaviour
    {
        [SerializeField] GameObject TargetObject;

        [Header("Spawned Object Settings")]
        [Tooltip("Where object moves to")]
        [SerializeField] Transform TargetPosition;
        [Tooltip("Speed of object")]
        [SerializeField] float ObjectSpeed = 25f;

        [SerializeField] MMF_Player EndOfMovementFeedback;

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                //TargetObject[i].transform.position = Vector3.MoveTowards(transform.position, new Vector3(TargetObject[i].transform.position.x, Target_Y_Value, TargetObject[i].transform.position.z), Speed * Time.deltaTime);
                TrackTarget_E trackTarget = TargetObject.GetComponent<TrackTarget_E>();
                trackTarget.enabled = true;
                //Give script the target position to move towards (the player)
                trackTarget.TargetObject = TargetPosition;
                //Set speed of object
                trackTarget.Speed = ObjectSpeed;

                trackTarget.OnTargetReached -= HandleTargetReached;
                trackTarget.OnTargetReached += HandleTargetReached;
            }
        }

        private void HandleTargetReached()
        {
            if (EndOfMovementFeedback != null)
            {
                EndOfMovementFeedback.PlayFeedbacks();
            }

            TargetObject.GetComponent<TrackTarget_E>().OnTargetReached -= HandleTargetReached;
        }

        private void OnDestroy()
        {
            if (TargetObject != null)
            {
                TrackTarget_E trackTarget = TargetObject.GetComponent<TrackTarget_E>();
                if (trackTarget != null)
                {
                    trackTarget.OnTargetReached -= HandleTargetReached;
                }
            }
        }
    }
}
