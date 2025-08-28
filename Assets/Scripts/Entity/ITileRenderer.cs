using MineSweeper.Data;

namespace MineSweeper.Entity
{
    public interface ITileRenderer
    {
        public Coordinate Position { get; }

        public bool IsRevealed { get; }

        public bool HasMine { get; }

        public int MineCount { get; set; }

        public string Text { get; }

        public void Show();

        public void Hide();

        public void Destroy();
    }
}
