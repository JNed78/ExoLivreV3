using System;
using System.Collections.Generic;
using System.Text;

namespace ExoLivrev3
{
    class Fournisseurs
    {
        private int idF;
        private string nomF, adresseF;

        public int IdF { get => idF; set => idF = value; }
        public string NomF { get => nomF; set => nomF = value; }
        public string AdresseF { get => adresseF; set => adresseF = value; }

        public Fournisseurs(int idF, string nomF, string adresseF)
        {
            this.IdF = idF;
            this.NomF = nomF;
            this.AdresseF = adresseF;
        }
        public Fournisseurs()
        {

        }


        public string GetAfficheF()
        {
            return " \n Le fournisseur  \n Idf: " + this.IdF + " \n Nom du fournisseur: " + this.NomF + " \n L'Adresse: " + this.AdresseF+ "\n";

        }
    }
}
