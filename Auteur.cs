using System;
using System.Collections.Generic;
using System.Text;

namespace ExoLivrev3
{
    class Auteur
    {
        private int idA;
        private string nomA, prenomA;

        public int IdA { get => idA; set => idA = value; }
        public string NomA { get => nomA; set => nomA = value; }
        public string PrenomA { get => prenomA; set => prenomA = value; }
        public Auteur(int idA, string nomA, string prenomA)
        {
            this.IdA = idA;
            this.NomA = nomA;
            this.PrenomA = prenomA;
        }
        public Auteur()
        {

        }

        public string GetAfficheA()
        {
            return " \n L'Auteur \n L'identifiant de l'Auteur: " + this.IdA + " \n Le Nom de l'Auteur :" + this.NomA + " \n Le Prénom de l'Auteur: " + this.PrenomA + "\n";
        }
    }
}
