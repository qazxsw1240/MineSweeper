using System.Runtime.CompilerServices;

using MineSweeper.Data;
using MineSweeper.Entity;

using UnityEngine;
using UnityEngine.InputSystem;

namespace MineSweeper
{
    [DisallowMultipleComponent]
    public sealed class Main : MonoBehaviour
    {
        [SerializeField] private TileRenderer m_TileRenderer;
        [SerializeField] private int m_Dimension;
        [SerializeField] private int m_MineCount;

        private Camera m_Camera;
        private GameSystem m_GameSystem;

        public void StartGame()
        {
            foreach (ITileRenderer tileRenderer in m_GameSystem)
            {
                tileRenderer.Destroy();
            }
            m_GameSystem.Initialize(new GameOptions
            {
                Dimension = m_Dimension,
                MineCount = m_MineCount,
                TileRendererProvider = new TileRendererProvider(m_Dimension, m_TileRenderer, transform)
            });
            m_Camera.orthographicSize = (float) m_Dimension / 2 + 1;
        }

        private void Awake()
        {
            m_Camera = Camera.main;
            m_GameSystem = GameSystem.Instance;
        }

        private void Start()
        {
            StartGame();
        }

        private void Update()
        {
            if (m_GameSystem.GameOver)
            {
                return;
            }
            if (IsTileRendererClicked(out ITileRenderer tileRenderer))
            {
                m_GameSystem.Show(tileRenderer.Position);
            }
        }

        private bool IsTileRendererClicked(out ITileRenderer tileRenderer)
        {
            if (!IsClicked(out Vector2 mousePosition))
            {
                tileRenderer = null;
                return false;
            }
            Vector2 screenPosition = m_Camera.ScreenToWorldPoint(mousePosition);
            Collider2D collider = Physics2D.OverlapPoint(screenPosition);
            if (collider == null)
            {
                tileRenderer = null;
                return false;
            }
            GameObject target = collider.gameObject;
            return target.TryGetComponent(out tileRenderer);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsClicked(out Vector2 position)
        {
            Mouse mouse = Mouse.current;
            if (mouse.leftButton.wasPressedThisFrame)
            {
                position = mouse.position.value;
                return true;
            }
            position = default;
            return false;
        }

        private sealed class TileRendererProvider : ITileRendererProvider
        {
            private readonly int m_Dimension;
            private readonly TileRenderer m_TileRendererPrefab;
            private readonly Transform m_Transform;

            public TileRendererProvider(int dimension, TileRenderer tileRendererPrefab, Transform transform)
            {
                m_TileRendererPrefab = tileRendererPrefab;
                m_Transform = transform;
                m_Dimension = dimension;
            }

            public ITileRenderer Provide(Coordinate position, bool hasMine)
            {
                float half = (float) m_Dimension / 2 - 0.5f;
                Vector2 objectPosition = new(position.X - half, position.Y - half);
                TileRenderer tileRenderer = Instantiate(m_TileRendererPrefab, objectPosition, Quaternion.identity, m_Transform);
                tileRenderer.name = $"Tile@{position}";
                tileRenderer.Position = position;
                tileRenderer.HasMine = hasMine;
                return tileRenderer;
            }
        }
    }
}
