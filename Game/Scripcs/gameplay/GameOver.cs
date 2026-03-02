using Game.Core;
using Godot;
using System;

namespace Game.Gameplay
{
	public partial class GameOver : Control
	{
		private Button resetButton;
		private Label deathLabel;
		private Label pointsLabel;


		public override void _Ready()
		{
			resetButton = GetNode<Button>("Button");
			deathLabel = GetNode<Label>("Label");
			pointsLabel = GetNode<Label>("Label2");
			resetButton.Pressed += OnResetPressed;
			// Rejestracja w GameStateManager
			GameStateManager.Instance.RegisterGameOver(this);
			deathLabel.Text = $"Ilość śmierci: {GameStateManager.Instance.GetDeathCounter()}";
		}
		
		public void OnResetPressed()
		{
			GameStateManager.Instance.ResetGame();
		}

		public void ChangeDeathLabel(string message)
		{
			deathLabel.Text = message;
		}

		public void ChangePointsLabel(string message)
		{
			pointsLabel.Text = message;
		}
	}



}
