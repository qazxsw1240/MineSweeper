using System;
using System.Runtime.CompilerServices;

namespace MineSweeper.Data
{
    public readonly struct Coordinate : IEquatable<Coordinate>
    {
        private readonly int m_X;
        private readonly int m_Y;

        public Coordinate(int x, int y)
        {
            m_X = x;
            m_Y = y;
        }

        public readonly void Deconstruct(out int x, out int y)
        {
            x = X;
            y = Y;
        }

        public readonly int X
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_X;
        }

        public readonly int Y
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => m_Y;
        }

        public override readonly bool Equals(object obj)
        {
            return obj is Coordinate coordinate && Equals(coordinate);
        }

        public readonly bool Equals(Coordinate other)
        {
            return X == other.X && Y == other.Y;
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public override readonly string ToString()
        {
            return $"({X}, {Y})";
        }

        public static Coordinate operator +(Coordinate c1, Coordinate c2)
        {
            return new(c1.X + c2.X, c1.Y + c2.Y);
        }

        public static Coordinate operator -(Coordinate c1, Coordinate c2)
        {
            return new(c1.X - c2.X, c1.Y - c2.Y);
        }

        public static Coordinate operator *(Coordinate c, int scalar)
        {
            return new(c.X * scalar, c.Y * scalar);
        }

        public static Coordinate operator *(int scalar, Coordinate c)
        {
            return new(c.X * scalar, c.Y * scalar);
        }

        public static bool operator ==(Coordinate x, Coordinate y)
        {
            return x.Equals(y);
        }

        public static bool operator !=(Coordinate x, Coordinate y)
        {
            return x.Equals(y);
        }
    }
}
