using System;

namespace ExoLivrev3
{
    class Program
    {
        static void Main(string[] args)
        {
            Fournisseurs fourni1 = new Fournisseurs(15, "toto", "13 rue de varsovie");
            Auteur auteur1 = new Auteur(12, "Pierre", "Yves");
            Livre livre1 = new Livre(300, 30, "One piece", "2022");
            Livre livre2 = new Livre(300, 12, "One piece", "2022", fourni1, auteur1);
            

                Console.WriteLine( livre1.Affiche());
            Console.ReadLine();
        }
    }
}
