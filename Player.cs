using System;
using System.Numerics;
using TWODEngine;
class Player
{
	public string face = "🔾 ";
	public int width = 2, height = 1;
	public Vector2i position;
	public Vector2i pos {set {GEManager.notifyOfChanges(new(pos.x, pos.y, 1, 1)); position = value; } get => position;}

	public Player(int posX, int posY)
	{
		pos = new(posX, posY);
	}
	public Player(Vector2i position)
	{
		pos = position;
	}
	public Player(int posX, int posY, string newFace)
	{
		pos = new(posX, posY);
		face = newFace;
	}
	public Player(Vector2i position, string newFace)
	{
		pos = position;
		face = newFace;
	}
}