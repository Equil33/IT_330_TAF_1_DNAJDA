// See https://aka.ms/new-console-template for more information



using System;

class TP1
{
    static void Main()
    {
        Console.Write("Entrez votre nom : ");
        String nom = Console.ReadLine();

        Console.Write("Quel est votre Age en années : ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Quelle est votre Profession : ");
        String profes = Console.ReadLine();


        Console.WriteLine($"Votre nom : {nom}");
        Console.WriteLine($"Vous avez {age} ans ");
        Console.WriteLine($"Vous êtes : {profes}");


        Console.Write("En quelle années somme nous :");
        int annéeActuelle = int.Parse(Console.ReadLine());

        Console.Write("Votre anniversaire a t-il déjà eu lieu ? Répondez 'True' si oui et 'False' si non: ");
        bool anniv = bool.Parse(Console.ReadLine());
        if (anniv == true)
            Console.WriteLine($"Vous êtes née en {annéeActuelle - age}");
        else
            Console.WriteLine($"Vous êtes née en {(annéeActuelle + 1) - age}");

        // int anneeActuelle = DateTime.Now.Year
        // int annéeNaissance = annéeActuelle - age;
        // Console.WriteLine($"Vous etes née en {annéeNaissance}");
    }


}

