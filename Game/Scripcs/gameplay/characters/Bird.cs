using Game.Core;
using Godot;
using System;

namespace Game.Gameplay
{
	public partial class Bird : Area2D
	{
		public override void _Ready()
		{
			 BodyEntered += OnBodyEntered2;
		}

		public override void _Process(double delta)
		{
			
		}

		public void OnBodyEntered2(Node entered_body)
		{
			if(entered_body is Player)
			{
				GameStateManager.Instance.AddPoints();
				QueueFree();
			}
		}
	   

	}

}
