using System;
using System.Numerics;
using System.Reflection.Metadata;
namespace TWODEngine
{
	class Map
	{
		public string[] data;
		public string solidBlock;
		public string airBlock;
		public int width, height;
		public string GetBlockAt(int x, int y)
		{
			if (data[y][x] == '1') return solidBlock;
			else return airBlock;
		}
		public string GetBlockAt(Vector2i position)
		{
			if (data[position.y][position.x] == '1') return solidBlock;
			else return airBlock;
		}
		public string GetLineAt(int y)
		{
			string result = "";
			int counter = 0;
			foreach (char block in data[y])
			{
				result += GetBlockAt(counter, y);
			}
			return result;
		}
		public string ParseLine(string line)
		{
			string result = "";
			foreach(char blockid in line)
				result += isBlockSolid(blockid) ? solidBlock : airBlock;
			return result;
		}
		public bool isBlockSolidAt(int x, int y)      { return data[y][x] == '1'; }
		public bool isBlockSolidAt(Vector2i position) { return data[position.y][position.x] == '1'; }
		public static bool isBlockSolid(char blockid)
		{
			return blockid == '1';
		}
		public Map(string[] visualRepresentation, string block)
		{
			data = visualRepresentation;
			solidBlock = block; airBlock = "  ";
			width = visualRepresentation[0].Length;
			height = visualRepresentation.Length;
		}
	}
}