using System;
using System.Numerics;
using TWODEngine;

static class SectonSuperStarImplementation {
	enum DirectionsAvailable { Left, Right, Up, Down }
	struct Branch
	{
		public Vector2i branchPosition;
		public DirectionsAvailable directionsAvailable;
		public Branch(Vector2i position)  => branchPosition = position;
		public Branch(int posX, int posY) => branchPosition = new(posX, posY);
	};
	static private Branch CheckBranchesAt(Vector2i position)
	{
		Branch branch = new(position);
		if (!GEManager.map.isBlockSolidAt(position.x-1, position.y)) branch.directionsAvailable |= DirectionsAvailable.Left;
		if (!GEManager.map.isBlockSolidAt(position.x+1, position.y)) branch.directionsAvailable |= DirectionsAvailable.Right;
		if (!GEManager.map.isBlockSolidAt(position.x, position.y-1)) branch.directionsAvailable |= DirectionsAvailable.Up;
		if (!GEManager.map.isBlockSolidAt(position.x, position.y+1)) branch.directionsAvailable |= DirectionsAvailable.Down;
		return branch;
	}
	static public Vector2i ConstructMovement(Vector2i from, Vector2i to)
	{
		// Before we do anything, check if "from" position has branches.
		Branch[] availableBranches = [CheckBranchesAt(from)];

		// If our "from" position has no branches, then we're stuck - return 0,0.
		if (availableBranches[0].directionsAvailable == 0) return new(0,0);
		
		// First, Let's start with X.
		DirectionsAvailable testDirection = DirectionsAvailable.Left;
		Branch testBranch = new(from);
		while (true) {
			if (testBranch.branchPosition.x > to.x)
			{
				// Check if we can go to the left
				if (!GEManager.map.isBlockSolidAt(testBranch.branchPosition.x-1, testBranch.branchPosition.y)) {
					testBranch = CheckBranchesAt(new(from.x-1, from.y));
					if ((testBranch.directionsAvailable & (DirectionsAvailable.Up|DirectionsAvailable.Down)) != 0)
						availableBranches.Append(testBranch);
				} else {
					// Looks like we hit a dead end - go back to last known good branch!
					
				}
			}
		}
		// Path construction failed - return 0,0.
		return new(0,0);
	}
}

namespace TWODEngine
{
	class Enemy
	{
		public string visualRepresentation = "☹ ";
		public int x, y;
		public Enemy(int posX, int posY)
		{
			x = posX; y = posY;
		}

		public void Think()
		{
			// Let's find way to player. SuperStar*!
			if (x != GEManager.player.pos.x || y != GEManager.player.pos.y)
			{
				
			}
		}
	}
}