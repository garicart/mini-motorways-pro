using RoadSystem.Core;

namespace RoadSystem.Systems;

public class Road
{
    private Map map;

    public Road(Map map)
    {
        this.map = map;
    }

    // 取得八方向格子
    public Block? up(int x, int y)
        => map.GetBlock(x, y - 1);

    public Block? upRight(int x, int y)
        => map.GetBlock(x + 1, y - 1);

    public Block? right(int x, int y)
        => map.GetBlock(x + 1, y);

    public Block? downRight(int x, int y)
        => map.GetBlock(x + 1, y + 1);

    public Block? down(int x, int y)
        => map.GetBlock(x, y + 1);

    public Block? downLeft(int x, int y)
        => map.GetBlock(x - 1, y + 1);

    public Block? left(int x, int y)
        => map.GetBlock(x - 1, y);

    public Block? upLeft(int x, int y)
        => map.GetBlock(x - 1, y - 1);

    // 判斷是否符合連接條件
    private bool CanConnect(
        Block? block,
        string roadType,
        string houseType)
    {
        if (block == null)
            return false;

        return
            (block.item == "road" &&
             block.type == roadType)
            ||
            (block.item == "factory-exit" &&
             block.type == roadType)
            ||
            (block.item == "house" &&
             block.type == houseType);
    }

    // 道路連結判斷
    public byte[] BuildRoad(int x, int y)
    {
        byte road1 = 0b_0; // 0° 上
        byte road2 = 0b_0; // 45° 右上
        byte road3 = 0b_0; // 90° 右
        byte road4 = 0b_0; // 135° 右下
        byte road5 = 0b_0; // 180° 下
        byte road6 = 0b_0; // 225° 左下
        byte road7 = 0b_0; // 270° 左
        byte road8 = 0b_0; // 315° 左上

        if (CanConnect(up(x, y), "vertical", "south"))
            road1 = 0b_1;

        if (CanConnect(upRight(x, y), "diagonal-right", "south-west"))
            road2 = 0b_1;

        if (CanConnect(right(x, y), "horizontal", "west"))
            road3 = 0b_1;

        if (CanConnect(downRight(x, y), "diagonal-left", "north-west"))
            road4 = 0b_1;

        if (CanConnect(down(x, y), "vertical", "north"))
            road5 = 0b_1;

        if (CanConnect(downLeft(x, y), "diagonal-right", "north-east"))
            road6 = 0b_1;

        if (CanConnect(left(x, y), "horizontal", "east"))
            road7 = 0b_1;

        if (CanConnect(upLeft(x, y), "diagonal-left", "south-east"))
            road8 = 0b_1;

        return new byte[]
        {
            road1, road2, road3, road4,
            road5, road6, road7, road8
        };
    }
}
