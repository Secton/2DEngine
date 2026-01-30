using System;
using System.Diagnostics;
using System.Numerics;

namespace TWODEngine {
	
	class Program
	{
		static Map map1 = new(["11111111111111111111",
							   "1                  1",
							   "1 11            11 1",
							   "1 1              1 1",
							   "1                  1",
							   "1 1           1 1  1",
							   "1 11               1",
							   "1             1 1  1",
							   "1111  1111         1",
							   "11       11 1 111 11",
							   "1 1 1 1 111 1 1 1 11",
							   "1        11 1 111 11",
							   "11 1 1 1 1         1",
							   "1        1 1     1 1",
							   "1111111  1 11   11 1",
							   "1        1         1",
							   "11111111111111111111"], "██");
		static void Main(string[] args)
		{
			GEManager.Initialize(map1, 1, 1);
			while (true)
			{
				ConsoleKeyInfo keyPressed = Console.ReadKey();
				GEManager.handleInput(keyPressed.Key);
				GEManager.drawMap();
				GEManager.entitiesLogic();
			}
		}
	}
}