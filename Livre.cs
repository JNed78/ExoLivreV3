using System;
using System.Collections.Generic;
using System.Text;

namespace ExoLivrev3
{
    class Livre
    {
        private string titre, annee;
        private int nPage, prix;
        private Fournisseurs fournisseurs;
        private Auteur auteur;


        public int NPage { get => nPage; set => nPage = value; }
        public int Prix { get => prix; set => prix = value; }
        public string Titre { get => titre; set => titre = value; }
        public string Annee { get => annee; set => annee = value; }
        public Fournisseurs FFournisseurs { get => fournisseurs; set => fournisseurs = value; }
        public Auteur AAuteur { get => auteur; set => auteur = value; }
        public Livre(int nPage, int prix, string titre, string annee)
        {
            this.NPage = nPage;
            this.Prix = prix;
            this.Titre = titre;
            this.Annee = annee;
        }
        public Livre(int nPage, int prix, string titre, string annee, Fournisseurs fournisseurs, Auteur auteur)
        {
            this.NPage = nPage;
            this.Prix = prix;
            this.Titre = titre;
            this.Annee = annee;
            this.FFournisseurs = fournisseurs;
            this.AAuteur = auteur;
        }

        public string Affiche()
        {
            
            if (this.FFournisseurs != null && this.AAuteur != null)
            {
                return
               " Livre: \n Le Titre : " + this.Titre + " \n L'Année de parution: " + this.Annee +
           " \n Le nombre de Page: " + this.NPage + " \n Le prix : " + this.Prix + "\n" + this.FFournisseurs.GetAfficheF() + this.AAuteur.GetAfficheA();


            }
            else
            {
                return
                " Livre: \n Le Titre : " + this.Titre + " \n L'Année de parution: " + this.Annee +
            " \n Le nombre de Page: " + this.NPage + " \n Le prix : " + this.Prix + "\n";


            }


        }
    }
}
