using Game.Gameplay;
using Godot;
using System;

//Globalna zmienna
namespace Game.Core
{
	public partial class GameStateManager : Node
	{

		//Deklaracja GameOver
		public GameOver GameOverUI { get; private set; }

		public void RegisterGameOver(GameOver gameOver)
		{
			GameOverUI = gameOver;
		}

		//Tworzenie Singletona
		public static GameStateManager Instance { get; private set; }
		public int deathCount { get; private set; } = 0;

		public const int allBirds = 10;
		public int birdsCollectCount {get; private set;} = 0;

		[ExportCategory("Gameplay")]
		[Export] public int GRID_SIZE = 16;

		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			//Inicjalizacja 
			Instance = this;
			GameOverUI.ChangeDeathLabel($"Ilość śmierci: {deathCount}");
			
		}

		public int GetDeathCounter()
		{
			return deathCount;
		}

		public void PlayerDied()
		{
			deathCount += 1;
			string message = $"Ilość śmierci: {deathCount}";
			GameOverUI.ChangeDeathLabel(message);
		}

		public void AddPoints()
		{
			birdsCollectCount += 1;
			string message = $"Ilość zebranych ptaków: {birdsCollectCount}/10";
			GameOverUI.ChangePointsLabel(message);

			if(birdsCollectCount == allBirds)
			{
				 GetTree().ChangeSceneToFile("res://scenes/winning.tscn");
			}
		}

		public void ResetGame()
		{
			GetTree().Paused = false;
			birdsCollectCount = 0;
			GetTree().ChangeSceneToFile("res://level1.tscn");
		}

	}

}
