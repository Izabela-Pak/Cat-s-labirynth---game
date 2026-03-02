using Godot;
using System;

namespace Game.Gameplay
{
	public partial class Player : CharacterBody2D
	{
		
		[Signal]
		public delegate void HitEventHandler();
		[Export]
		public bool isHiding = false;
		//Pobranie listy węzłów
		private Godot.Collections.Array<Node> enemies;
		private const int LAYER_PLAYER = 1;
		private const int LAYER_ENEMY = 2;
		private const int LAYER_HIDDEN = 3;
		public float Speed = 180.0f;
		public float RunningSpeed = 240.0f;
		private bool isDead = false;

		public override void _Ready()
		{
			//Pobranie wszystkich przeciwników
			enemies = GetTree().GetNodesInGroup("Enemy");
		}


		public override void _PhysicsProcess(double delta)
		{

			if (isDead)
			return;

			Vector2 direction = Input.GetVector(
				"move_left",
				"move_right",
				"move_up",
				"move_down"
			);
			
			var sprite = GetNode<Sprite2D>("Sprite");

			if (direction != Vector2.Zero)
			{
				bool isRunning = Input.IsActionPressed("run");

				float currentSpeed = isRunning ? RunningSpeed : Speed;
				Velocity = direction * currentSpeed;

				sprite.Texture = ResourceLoader.Load<Texture2D>(
					isRunning
						? "res://assets/running-cat.png"
						: "res://assets/cat.png"
				);

				sprite.FlipH = direction.X < 0;
			}
			else
			{
				bool isHide = Input.IsActionPressed("hide");
				Velocity = Vector2.Zero;
				if (isHide && !isHiding && direction == Vector2.Zero)
				{
					StartHide();
				}
				else if (isHiding && (!isHide || direction != Vector2.Zero))
				{
					StopHide();
				}
				
			}

			// ruch
			MoveAndSlide();

			// sprawdzanie kolizji
			int collisionCount = GetSlideCollisionCount();
			for (int i = 0; i < collisionCount; i++)
			{
				var collision = GetSlideCollision(i);
				if (collision.GetCollider() is Node collider &&
					collider.IsInGroup("Enemy") && !isHiding)
				{
					Die();
				}
			}

		}

		private void StartHide()
		{
			isHiding = true;

			// gracz przestaje być "Player"
			SetCollisionLayerValue(LAYER_PLAYER, false);
			SetCollisionLayerValue(LAYER_HIDDEN, true);

			// Wyłącza kolizję fizyczną z wrogami
			foreach (var enemy in enemies)
			{
				if (enemy is CharacterBody2D body)
				{
					AddCollisionExceptionWith(body);
				}
			}

			var sprite = GetNode<Sprite2D>("Sprite");
			sprite.Texture = ResourceLoader.Load<Texture2D>("res://assets/hiding-cat.png");
		}

		private void StopHide()
		{
			isHiding = false;

			SetCollisionLayerValue(LAYER_HIDDEN, false);
			SetCollisionLayerValue(LAYER_PLAYER, true);

			// Włącza kolizję fizyczną z wrogami
			foreach (var enemy in enemies)
			{
				if (enemy is CharacterBody2D body)
				{
					RemoveCollisionExceptionWith(body);
				}
			}

			var sprite = GetNode<Sprite2D>("Sprite");
			sprite.Texture = ResourceLoader.Load<Texture2D>("res://assets/standing-cat.png");
		}

		//Funkcja do odświeżania gracza
		public void Start(Vector2 position)
		{
			Position = position;
			Show();
			GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
		}

		private void Die()
		{
			if (isDead)
				return;

			isDead = true;

			Velocity = Vector2.Zero;
			Speed = 0;
			RunningSpeed = 0;

			GetNode<Sprite2D>("Sprite").Texture =
				ResourceLoader.Load<Texture2D>("res://assets/dead-cat2.png");

			Game.Core.GameStateManager.Instance.PlayerDied();
		}


	}

}
