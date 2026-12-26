
using RoadSystem.Core;
using RoadSystem.Systems;

Map map = new Map(5, 5);

// 放置測試道路
map.SetBlock(2, 1, new Block("road", "vertical"));
map.SetBlock(3, 2, new Block("road", "horizontal"));

// 建立道路判斷系統
Road road = new Road(map);

// 測試座標
byte[] result = road.BuildRoad(2, 2);

// 顯示八方向結果
for (int i = 0; i < result.Length; i++)
{
    Console.WriteLine($"road{i + 1}: {result[i]}");
}
