using UnityEngine;

namespace CharonsCorner.Runtime
{
    /// <summary>
    /// Checks if the game has reached chapter 8 on start.
    /// If so, enables a sunglasses GameObject and applies a specific material to two mesh renderers.
    /// </summary>
    public class PostGameBowlieMode : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _targetChapter = 8;

        [Header("References")]
        [SerializeField] private GameObject _sunglasses;
        [SerializeField] private Material _bowlieMaterial;
        [SerializeField] private SkinnedMeshRenderer _renderer1;
        [SerializeField] private SkinnedMeshRenderer _renderer2;

        private void Start()
        {
            if (CheckChapterCondition())
            {
                ApplyBowlieMode();
            }
        }

        private bool CheckChapterCondition()
        {
            // Assuming Chapter 8 and above is considered "reached chapter 8"
            return FlagManager.Get(ProgressFlag.CurrentChapterIndex) >= _targetChapter;
        }

        private void ApplyBowlieMode()
        {
            if (_sunglasses != null)
            {
                _sunglasses.SetActive(true);
            }

            if (_bowlieMaterial != null)
            {
                if (_renderer1 != null)
                {
                    _renderer1.material = _bowlieMaterial;
                }

                if (_renderer2 != null)
                {
                    _renderer2.material = _bowlieMaterial;
                }
            }
        }
    }
}
