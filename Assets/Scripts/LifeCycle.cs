using UnityEngine;
using UnityEngine.UI;

namespace MineSweeper
{
    [DisallowMultipleComponent]
    public sealed class LifeCycle : MonoBehaviour
    {
        [SerializeField] Button m_Button;

        private Main m_Main;

        private void Awake()
        {
            if (m_Button == null)
            {
                throw new UnassignedReferenceException("Button is missing");
            }
            m_Button.onClick.AddListener(OnClick);
            m_Main = FindFirstObjectByType<Main>(FindObjectsInactive.Include);
        }

        private void OnDisable()
        {
            m_Button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            m_Main.StartGame();
        }
    }
}
