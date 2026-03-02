using Godot;
using System;

namespace Game.Gameplay
{
	public partial class EnemyA : PathFollow2D
	{
		private PathFollow2D _pathFollow;

		[Export]
		public float Speed = 250f;

		public override void _Ready()
		{
			_pathFollow = GetNode<PathFollow2D>("Path2D/PathFollow2D");
		}

		public override void _Process(double delta)
		{
			Progress += Speed * (float)delta;
		}

	}

}
