using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using MineSweeper.Data;
using MineSweeper.Entity;
using MineSweeper.Utility;

using UnityEngine;

using Random = System.Random;

namespace MineSweeper
{
    [DisallowMultipleComponent]
    public sealed class GameSystem : BaseSingleton<GameSystem>, IEnumerable<ITileRenderer>
    {
        private static readonly Coordinate[] s_Offsets =
        {
            new(-1, -1),
            new(0, -1),
            new(1, -1),
            new(-1, 0),
            new(1, 0),
            new(-1, 1),
            new(0, 1),
            new(1, 1)
        };

        private Random m_Random;
        private int m_Dimension;
        private int m_MineCount;
        private ITileRendererProvider m_TileRenderProvider;

        private ITileRenderer[] m_TileRenderers;
        private bool m_GameOver;

        public bool GameOver => m_GameOver;

        public void Initialize(GameOptions options)
        {
            m_Random = new Random();
            m_Dimension = options.Dimension;
            m_MineCount = options.MineCount;
            m_TileRenderProvider = options.TileRendererProvider;
            m_GameOver = false;
            BuildData();
        }

        public bool Show(Coordinate coordinate)
        {
            ITileRenderer tileRenderer = GetTileRenderer(coordinate);
            if (tileRenderer.HasMine)
            {
                tileRenderer.Show();
                m_GameOver = true;
                return false;
            }
            Queue<ITileRenderer> tileRenderers = new();
            tileRenderers.Enqueue(tileRenderer);
            while (tileRenderers.TryDequeue(out ITileRenderer tile))
            {
                if (tile.IsRevealed)
                {
                    continue;
                }
                tile.Show();
                if (tile.MineCount != 0)
                {
                    continue;
                }
                IEnumerable<ITileRenderer> nextTiles = s_Offsets
                    .Select(offset => offset + tile.Position)
                    .Where(IsValidPosition)
                    .Select(GetTileRenderer)
                    .Where(t => !t.IsRevealed);
                foreach (ITileRenderer next in nextTiles)
                {
                    tileRenderers.Enqueue(next);
                }
            }
            return true;
        }

        private void BuildData()
        {
            int size = m_Dimension * m_Dimension;
            bool[] mineDistributions = Shuffle(Enumerable.Range(0, size).Select(i => i < m_MineCount).ToArray());
            m_TileRenderers = mineDistributions
                .Select((hasMine, i) => (Position: new Coordinate(i % m_Dimension, i / m_Dimension), HasMine: hasMine))
                .Select(tuple => m_TileRenderProvider.Provide(tuple.Position, tuple.HasMine))
                .ToArray();
            foreach (ITileRenderer tileRenderer in m_TileRenderers)
            {
                int count = s_Offsets.Select(offset => offset + tileRenderer.Position)
                    .Where(IsValidPosition)
                    .Select(GetTileRenderer)
                    .Where(tileRenderer => tileRenderer.HasMine)
                    .Count();
                tileRenderer.MineCount = count;
            }
        }

        private ITileRenderer GetTileRenderer(Coordinate coordinate)
        {
            if (!IsValidPosition(coordinate))
            {
                throw new ArgumentOutOfRangeException($"Coordinate out of range: {coordinate}");
            }
            int index = coordinate.Y * m_Dimension + coordinate.X;
            return m_TileRenderers[index];
        }

        private bool IsValidPosition(Coordinate coordinate)
        {
            return 0 <= coordinate.X && coordinate.X < m_Dimension
                && 0 <= coordinate.Y && coordinate.Y < m_Dimension;
        }

        public IEnumerator<ITileRenderer> GetEnumerator()
        {
            if (m_TileRenderers == null)
            {
                yield break;
            }
            else
            {
                foreach (ITileRenderer tileRenderer in m_TileRenderers)
                {
                    yield return tileRenderer;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private T[] Shuffle<T>(T[] array)
        {
            int range = array.Length;
            for (int i = 0; i < range; i++)
            {
                int index = m_Random.Next(i, range);
                (array[i], array[index]) = (array[index], array[i]);
            }
            return array;
        }
    }

    public sealed class GameOptions
    {
        private int m_Dimension;
        private int m_MineCount;
        private ITileRendererProvider m_TileRenderProvider;

        public GameOptions() { }

        public GameOptions(GameOptions other)
        {
            m_Dimension = other.Dimension;
            m_MineCount = other.MineCount;
            m_TileRenderProvider = other.TileRendererProvider;
        }

        public int Dimension
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_Dimension;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => m_Dimension = value;
        }

        public int MineCount
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_MineCount;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => m_MineCount = value;
        }

        public ITileRendererProvider TileRendererProvider
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_TileRenderProvider;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => m_TileRenderProvider = value;
        }
    }
}
