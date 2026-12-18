using System;

namespace HeartFinder
{
    public readonly struct MInt : IEquatable<MInt>
    {
        public int Value { get; }

        public MInt(int value)
        {
            Value = value;
        }

        public static implicit operator MInt(int value) => new(value);

        public static implicit operator int(MInt m) => m.Value;

        public static MInt operator /(MInt left, MInt right)
        {
            if (right.Value == 0)
                throw new DivideByZeroException();

            double exact = (double)left.Value / right.Value;
            return (int)Math.Floor(exact);
        }

        public static MInt operator /(MInt left, int right) => left / (MInt)right;
        public static MInt operator /(int left, MInt right) => (MInt)left / right;

        public bool Equals(MInt other) => Value == other.Value;
        public override bool Equals(object? obj) => obj is MInt other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value.ToString();

        public static bool operator ==(MInt left, MInt right) => left.Equals(right);
        public static bool operator !=(MInt left, MInt right) => !left.Equals(right);
    }
}