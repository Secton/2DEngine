using System;
using System.Numerics;
using System.Reflection;

namespace TWODEngine {
	static class GEManager
	{
		public static Map map;
		public static Player player;
		public static string headerText = "";
		public static Enemy[] enemies = [new(4,3)];
		private static Rect2i[] changes = [];

		static public bool areEntitiesAtLine(int y)
		{
			if (player.pos.y == y) return true;
			foreach (Enemy enemy in enemies)
				if (enemy.y == y) return true;
			return false;
		}
		static public string getEntityAt(int x, int y)
		{
			if (player.pos.x == x && player.pos.y == y) return player.face;
			foreach(Enemy enemy in enemies)
				if (enemy.x == x && enemy.y == y) return enemy.visualRepresentation;
			return null;
		}
		static public void entitiesLogic()
		{
			foreach(Enemy enemy in enemies)
			{
				enemy.Think();
			}
		}
		static public void drawMap()
		{
			Console.Clear();
			// int vertCounter = 0;
			int viewVerticalGap = (Console.WindowHeight - map.height)/2;
			int viewHorizontalGap = (Console.WindowWidth - map.width * map.solidBlock.Length)/2;
			if (headerText != "") Console.WriteLine(headerText);
			else Console.WriteLine();
			if (map.width > Console.WindowHeight)
			{
				// TODO: Implement scroller!
				Console.Error.WriteLine("Error: Map is larger than console view!");
				Environment.Exit(1);
			}
			else if (map.height < Console.WindowHeight) {
				for(int i = 0; i < viewVerticalGap; i++) Console.WriteLine();
				viewVerticalGap++;
			}
			foreach(string line in map.data)
			{
				Console.Write(String.Concat(Enumerable.Repeat(" ", viewHorizontalGap)));
				Console.WriteLine(map.ParseLine(line));
			}
			foreach(var enemy in enemies)
			{
				Console.SetCursorPosition(viewHorizontalGap + enemy.x * map.solidBlock.Length, viewVerticalGap + enemy.y);
				Console.Write(enemy.visualRepresentation);
			}
			Console.SetCursorPosition(viewHorizontalGap + player.pos.x * map.solidBlock.Length, viewVerticalGap + player.pos.y);
			Console.Write(player.face);
			// Console.SetCursorPosition(0, 1);
			// Console.Write(viewVerticalGap + player.pos.y);
		}
		static public void notifyOfChanges(Rect2i changedRegion)
        {
            changes.Append(changedRegion);
        }
		// static public void drawChanges()
        // {
        //     foreach(var rect in changes)
        //     {
        //         for (int y = 0; y < rect.height; y++)
        //         {
        //             for (int x = 0; x < rect.width; x++)
        //             {
        //                 Console.SetCursorPosition
        //             }
        //         }
        //     }
        // }
		static public void handleInput(ConsoleKey key)
		{
			switch (key)
			{
				case ConsoleKey.LeftArrow:
					if (!map.isBlockSolidAt(player.pos.x-1, player.pos.y)) player.position.DecX();
					break;
				case ConsoleKey.RightArrow:
					if (!map.isBlockSolidAt(player.pos.x+1, player.pos.y)) player.position.AddX();
					break;
				case ConsoleKey.UpArrow:
					if (!map.isBlockSolidAt(player.pos.x, player.pos.y-1)) player.position.DecY();
					break;
				case ConsoleKey.DownArrow:
					if (!map.isBlockSolidAt(player.pos.x, player.pos.y+1)) player.position.AddY();
					break;
			}
		}
		static public void Initialize(Map curMap, int playerPosX, int playerPosY)
		{
			map = curMap;
			player = new(playerPosX, playerPosY);
		}
	};
}