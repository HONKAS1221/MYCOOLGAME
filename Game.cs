using System;

class GameSuite
{
	static Random rand = new Random();

	static void Main(string[] args)
	{
		bool running = true;

		while (running)
		{
			// This Draw multi game picker
			Console.WriteLine("|--------------------------------|");
			Console.WriteLine("|--- MULTI-GAME CONSOLE SUITE ---|");
			Console.WriteLine("|--------------------------------|");
			Console.WriteLine("|                                |");
			Console.WriteLine("|  1. Naughts and Crosses (PvP)  |");
			Console.WriteLine("|                                |");
			Console.WriteLine("| 2. Rock, Paper, Scissors (PvC) |");
			Console.WriteLine("|                                |");
			Console.WriteLine("|           3. Exit              |");
			Console.WriteLine("|--------------------------------|");
			Console.Write("\n        Select an option: ");

			string choice = Console.ReadLine();

			//Swicths to the case when vaild number has been picked
			switch (choice)
			{
				case "1":
					PlayNC();
					break;

				case "2":
					PlayRPS();
					break;

				case "3":
					running = false;
					break;

				default:
					Console.WriteLine("Invalid selection. Press any key to try again.");
					Console.ReadKey();
					break;
			}
		}
	}

	static void PlayNC()
	{
		//This is the board numbers
		string[] board = { "1", "2", "3", "4", "5", "6", "7", "8", "9" };
		string currentPlayer = "X";
		int moveCount = 0;

		while (true)
		{
			// This is the Board
			Console.WriteLine("\n");
			Console.WriteLine($" {board[0]} | {board[1]} | {board[2]} ");
			Console.WriteLine("-----------");
			Console.WriteLine($" {board[3]} | {board[4]} | {board[5]} ");
			Console.WriteLine("-----------");
			Console.WriteLine($" {board[6]} | {board[7]} | {board[8]} ");

			Console.Write($"\nPlayer {currentPlayer}, pick a spot (1-9): ");
			string input = Console.ReadLine();

			// Check if input is a valid number and the spot isnt taken
			if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 9 && board[choice - 1] != "X" && board[choice - 1] != "O")
			{
				board[choice - 1] = currentPlayer;
				moveCount++;

				// Win check
				if ((board[0] == currentPlayer && board[1] == currentPlayer && board[2] == currentPlayer) ||
					(board[3] == currentPlayer && board[4] == currentPlayer && board[5] == currentPlayer) ||
					(board[6] == currentPlayer && board[7] == currentPlayer && board[8] == currentPlayer) ||
					(board[0] == currentPlayer && board[3] == currentPlayer && board[6] == currentPlayer) ||
					(board[1] == currentPlayer && board[4] == currentPlayer && board[7] == currentPlayer) ||
					(board[2] == currentPlayer && board[5] == currentPlayer && board[8] == currentPlayer) ||
					(board[0] == currentPlayer && board[4] == currentPlayer && board[8] == currentPlayer) ||
					(board[2] == currentPlayer && board[4] == currentPlayer && board[6] == currentPlayer))
				{
					Console.WriteLine($"\nPlayer {currentPlayer} wins!");
					break;
				}

				if (moveCount == 9)
				{
					Console.WriteLine("\nIt's a draw!");
					break;
				}

				// Switch players 
				if (currentPlayer == "X") currentPlayer = "O";
				else currentPlayer = "X";
			}
			else
			{
				Console.WriteLine("Invalid move, try again.");
			}
		}
		Console.WriteLine("Press any key to return to menu...");
		Console.ReadKey();
	}

	static void PlayRPS()
	{
		while (true)
		{
			int userInput;

			Console.WriteLine("Press 1 for Rock, 2 for Paper, 3 for Scissors");
			Console.WriteLine("Press 4 to return to Menu");

			int.TryParse(Console.ReadLine(), out userInput);

			// This breaks the loop and send it person back to main menu 
			if (userInput == 4)
			{
				break;
			}

			Console.WriteLine($"The player chose {userInput}");

			int computerInput = randomNumberGenerator();
			Console.WriteLine($"The computer chose {computerInput}");

			if (computerInput == userInput)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("It's a draw!");
				Console.WriteLine("-----------");
			}
			else if (computerInput == 1 && userInput == 2)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("Player wins!");
				Console.WriteLine("-----------");
			}
			else if (computerInput == 2 && userInput == 1)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("Player loses!");
				Console.WriteLine("-----------");
			}
			else if (computerInput == 3 && userInput == 1)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("Player loses!");
				Console.WriteLine("-----------");
			}
			else if (computerInput == 1 && userInput == 3)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("Player wins!");
				Console.WriteLine("-----------");
			}
			else if (computerInput == 2 && userInput == 3)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("Player loses!");
				Console.WriteLine("-----------");
			}
			else if (computerInput == 3 && userInput == 2)
			{
				Console.WriteLine("-----------");
				Console.WriteLine("Player wins!");
				Console.WriteLine("-----------");
			}
			else
			{
				Console.WriteLine("Please input a valid number!");
			}
		}
	}

	static int randomNumberGenerator()
	{
		int randomValue = rand.Next(1, 4);
		return randomValue;
	}
}
