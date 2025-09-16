


namespace MyFirstDev
{
    public class directions
    {
        public readonly static directions left = new directions(0, -1);
        public readonly static directions right = new directions(0, 1);
        public readonly static directions up = new directions(-1, 0);
        public readonly static directions down = new directions(1, 0);

        public int RowOffset { get; }
        public int ColOffset { get; }
        private directions(int rowOffset, int colOffset)
        {
            RowOffset = rowOffset;
            ColOffset = colOffset;
        }
        public directions Opposite()
        {
            return new directions(-RowOffset, -ColOffset);
        }

        public override bool Equals(object obj)
        {
            return obj is directions directions &&
                   RowOffset == directions.RowOffset &&
                   ColOffset == directions.ColOffset;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RowOffset, ColOffset);
        }

        public static bool operator ==(directions left, directions right)
        {
            return EqualityComparer<directions>.Default.Equals(left, right);
        }

        public static bool operator !=(directions left, directions right)
        {
            return !(left == right);
        }
    }
}
