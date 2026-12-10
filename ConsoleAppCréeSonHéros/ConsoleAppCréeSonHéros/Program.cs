namespace ConsoleAppCréeSonHéros
{
    internal class Program
    {
        static void AfficherBlason(string prenom, string nom)
        {
            Console.WriteLine($"Blason du héros : [{prenom[0]}.{nom[0]}]");
        }

        static string TagJoueur(string pseudo, string classe, string serveur)
        {
            return $"{pseudo}.{classe}@{serveur}";
        }

        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }

        static void Main(string[] args)
        {   
            string pseudo, classe, serveur;
            int niveau;

            Console.Write("Pseudo : ");
            pseudo = Console.ReadLine();

            Console.Write("Classe : ");
            classe = Console.ReadLine();

            Console.Write("Serveur : ");
            serveur = Console.ReadLine();

            Console.Write("Niveau : ");
            niveau = int.Parse(Console.ReadLine());

            Console.WriteLine("==============================");
            Console.WriteLine(" {0}", TagJoueur(pseudo, classe, serveur));
            Console.WriteLine(" Niveau : {0}", niveau);
            Console.WriteLine(" XP pour le niveau suivant : {0}", ExperienceRequise(niveau + 1));
            Console.WriteLine("==============================");
        }

       
    }
}



