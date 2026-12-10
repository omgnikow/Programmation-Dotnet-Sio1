namespace ConsoleAppPuissance4
{
    internal class Program
    {
        private const int Columns = 7;
        private const int Rows = 6;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool replay;
            do
            {
                PlayGame();
                Console.Write("Voulez-vous rejouer ? (o/n) : ");
                replay = Console.ReadLine()?.Trim().ToLowerInvariant() is "o" or "oui";
            } while (replay);

            Console.WriteLine("Merci d'avoir joué !");
        }

        private static void PlayGame()
        {
            char[,] board = CreateBoard();
            int currentPlayer = 1;
            int turns = 0;

            while (true)
            {
                Console.Clear();
                DisplayBoard(board);
                Console.WriteLine($"Joueur {currentPlayer} ({GetToken(currentPlayer)}), choisissez une colonne de 1 à {Columns}.");
                Console.Write("Votre choix (q pour quitter) : ");

                string? input = Console.ReadLine()?.Trim();
                if (input?.Equals("q", StringComparison.OrdinalIgnoreCase) == true)
                {
                    Console.WriteLine("Partie abandonnée.");
                    return;
                }

                if (!int.TryParse(input, out int column) || column < 1 || column > Columns)
                {
                    DisplayMessage("Choix invalide. Entrez un nombre entre 1 et 7.");
                    continue;
                }

                int row = DropToken(board, column - 1, GetToken(currentPlayer));
                if (row == -1)
                {
                    DisplayMessage("Cette colonne est pleine.");
                    continue;
                }

                turns++;
                if (HasWon(board, row, column - 1))
                {
                    Console.Clear();
                    DisplayBoard(board);
                    Console.WriteLine($"Bravo ! Le joueur {currentPlayer} remporte la partie !");
                    return;
                }

                if (turns == Rows * Columns)
                {
                    Console.Clear();
                    DisplayBoard(board);
                    Console.WriteLine("Match nul : la grille est pleine.");
                    return;
                }

                currentPlayer = currentPlayer == 1 ? 2 : 1;
            }
        }

        private static char[,] CreateBoard()
        {
            char[,] board = new char[Rows, Columns];
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    board[row, column] = '.';
                }
            }

            return board;
        }

        private static void DisplayBoard(char[,] board)
        {
            Console.WriteLine("\n      PUISSANCE 4\n");
            Console.WriteLine("  1   2   3   4   5   6   7");
            Console.WriteLine("+---+---+---+---+---+---+---+");

            for (int row = 0; row < Rows; row++)
            {
                Console.Write("| ");
                for (int column = 0; column < Columns; column++)
                {
                    Console.Write($"{board[row, column]} | ");
                }

                Console.WriteLine();
                Console.WriteLine("+---+---+---+---+---+---+---+");
            }

            Console.WriteLine();
        }

        private static int DropToken(char[,] board, int column, char token)
        {
            for (int row = Rows - 1; row >= 0; row--)
            {
                if (board[row, column] == '.')
                {
                    board[row, column] = token;
                    return row;
                }
            }

            return -1;
        }

        private static bool HasWon(char[,] board, int row, int column)
        {
            char token = board[row, column];
            int[,] directions =
            {
                { 0, 1 },
                { 1, 0 },
                { 1, 1 },
                { 1, -1 }
            };

            for (int direction = 0; direction < directions.GetLength(0); direction++)
            {
                int count = 1;
                count += CountTokens(board, row, column, directions[direction, 0], directions[direction, 1], token);
                count += CountTokens(board, row, column, -directions[direction, 0], -directions[direction, 1], token);

                if (count >= 4)
                {
                    return true;
                }
            }

            return false;
        }

        private static int CountTokens(char[,] board, int row, int column, int rowStep, int columnStep, char token)
        {
            int count = 0;
            int nextRow = row + rowStep;
            int nextColumn = column + columnStep;

            while (nextRow >= 0 && nextRow < Rows && nextColumn >= 0 && nextColumn < Columns
                   && board[nextRow, nextColumn] == token)
            {
                count++;
                nextRow += rowStep;
                nextColumn += columnStep;
            }

            return count;
        }

        private static char GetToken(int player)
        {
            return player == 1 ? 'X' : 'O';
        }

        private static void DisplayMessage(string message)
        {

        }
    }
}
