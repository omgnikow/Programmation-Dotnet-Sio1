using System;

static int ExperienceRequise(int niveau)
{
    return 20 * niveau * niveau + 30 * niveau + 50;
}

Console.Write("Entrez un niveau : ");
if (int.TryParse(Console.ReadLine(), out int niveau))
{
    Console.WriteLine($"Pour atteindre le niveau {niveau}, il faut {ExperienceRequise(niveau)} XP.");
}