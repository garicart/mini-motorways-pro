
namespace RoadSystem.Core;

public class Map
{
    private Block?[,] blocks;

    public int Width { get; }
    public int Height { get; }

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        blocks = new Block?[width, height];
    }

    public Block? GetBlock(int x, int y)
    {
        if (x < 0 || y < 0 ||
            x >= Width || y >= Height)
        {
            return null;
        }

        return blocks[x, y];
    }

    public void SetBlock(int x, int y, Block? block)
    {
        if (x < 0 || y < 0 ||
            x >= Width || y >= Height)
        {
            return;
        }

        blocks[x, y] = block;
    }
}
