namespace ConsoleAppPuissance4NicolasHarle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];   // tableau de 6 lignes et 7 colonnes
        }// Convertit un numéro de joueur en représentation du pion
        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'O';
            }

            if (player == 2)
            {
                return 'X';
            }

            return ' '; // Joueur invalide ou case vide
                     
            // Convertit un numéro de joueur en représentation du pion
            static char PlayerToChar(int player)
            {
                if (player == 1)
                {
                    return 'O';
                }

                if (player == 2)
                {
                    return 'X';
                }

                return ' '; // Joueur invalide ou case vide
            }

        }

    }
}
