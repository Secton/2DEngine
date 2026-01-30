using System;
using System.Dynamic;
using TWODEngine;

public struct Vector2i
{
	public int x, y;
	public Vector2i(int x, int y) { this.x = x; this.y = y; }
	public void Set(int x, int y)
    {
        this.x = x;
		this.y = y;
    }
	public void SetX(int number) => this.x = number;
	public void SetY(int number) => this.y = number;
	public void DecX() => x--;
	public void AddX() => x++;
	public void DecY() => y--;
	public void AddY() => y++;
}
public struct Rect2i
{
    public int x, y, width, height;
	public Rect2i(int x, int y, int width, int height) { this.x = x; this.y = y; this.width = width; this.height = height; }
}