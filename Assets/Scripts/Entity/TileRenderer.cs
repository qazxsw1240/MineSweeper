using System.Runtime.CompilerServices;

using MineSweeper.Data;

using TMPro;

using UnityEngine;

namespace MineSweeper.Entity
{
    [DisallowMultipleComponent]
    public sealed class TileRenderer : MonoBehaviour, ITileRenderer
    {
        [SerializeField] private Sprite m_TileCoverSprite;
        [SerializeField] private Sprite m_MineTileSprite;
        [SerializeField] private Sprite m_TileSprite;

        private TextMeshPro m_Text;
        private SpriteRenderer m_Renderer;

        private Coordinate m_Position;
        private bool m_IsRevealed = false;
        private bool m_HasMine = false;
        private int m_MineCount = 0;

        public Coordinate Position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_Position;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => m_Position = value;
        }

        public bool IsRevealed
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_IsRevealed;
        }

        public bool HasMine
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_HasMine;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => m_HasMine = value;
        }

        public int MineCount
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_MineCount;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                m_MineCount = value;
                m_Text.text = m_MineCount == 0 ? string.Empty : m_MineCount.ToString();
            }
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_Text.text;
        }

        public void Show()
        {
            m_IsRevealed = true;
            m_Renderer.sprite = m_HasMine ? m_MineTileSprite : m_TileSprite;
            if (!m_HasMine)
            {
                m_Text.gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            m_IsRevealed = false;
            m_Renderer.sprite = m_TileCoverSprite;
            m_Text.gameObject.SetActive(false);
        }

        private void Awake()
        {
            m_Text = GetComponentInChildren<TextMeshPro>();
            m_Renderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            Hide();
        }

        public void Destroy()
        {
            Destroy(gameObject);
        }
    }
}
