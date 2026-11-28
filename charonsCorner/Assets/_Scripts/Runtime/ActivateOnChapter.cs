using UnityEngine;

namespace CharonsCorner.Runtime
{
    /// <summary>
    /// Activates or deactivates this GameObject at the start of the scene 
    /// based on whether the current chapter index falls within a specified range.
    /// </summary>
    public class ActivateOnChapter : MonoBehaviour
    {
        public enum MementoCondition
        {
            None,
            ActivateIfSeen,
            DeactivateIfSeen,
            ActivateIfSecondSeen,
            DeactivateIfSecondSeen
        }

        [Header("Chapter Range")]
        [Tooltip("Inclusive minimum chapter index.")]
        [SerializeField] private int _minChapter;
        
        [Tooltip("Inclusive maximum chapter index.")]
        [SerializeField] private int _maxChapter;

        [Header("Memento Cutscene Condition")]
        [Tooltip("Optional condition based on whether the Memento Cutscene has been seen. Takes precedence over chapter range.")]
        [SerializeField] private MementoCondition _mementoCondition = MementoCondition.None;

        private void Start()
        {
            UpdateActiveState();
        }

        private void UpdateActiveState()
        {
            if (_mementoCondition != MementoCondition.None)
            {
                bool conditionMet = false;

                switch (_mementoCondition)
                {
                    case MementoCondition.ActivateIfSeen:
                        conditionMet = FlagManager.Get(ProgressFlag.SeenMementoCutscene) == 1;
                        if (conditionMet)
                        {
                            gameObject.SetActive(true);
                            return;
                        }
                        break;

                    case MementoCondition.DeactivateIfSeen:
                        conditionMet = FlagManager.Get(ProgressFlag.SeenMementoCutscene) == 1;
                        if (conditionMet)
                        {
                            gameObject.SetActive(false);
                            return;
                        }
                        break;

                    case MementoCondition.ActivateIfSecondSeen:
                        conditionMet = FlagManager.Get(ProgressFlag.SecondMementoCutscene) == 1;
                        if (conditionMet)
                        {
                            gameObject.SetActive(true);
                            return;
                        }
                        break;

                    case MementoCondition.DeactivateIfSecondSeen:
                        conditionMet = FlagManager.Get(ProgressFlag.SecondMementoCutscene) == 1;
                        if (conditionMet)
                        {
                            gameObject.SetActive(false);
                            return;
                        }
                        break;
                }
            }

            int currentChapter = FlagManager.Get(ProgressFlag.CurrentChapterIndex);
            bool isInRange = currentChapter >= _minChapter && currentChapter <= _maxChapter;
            gameObject.SetActive(isInRange);
        }
    }
}
