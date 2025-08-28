using MineSweeper.Data;
using MineSweeper.Entity;

namespace MineSweeper
{
    public interface ITileRendererProvider
    {
        public ITileRenderer Provide(Coordinate position, bool hasMine);
    }
}
