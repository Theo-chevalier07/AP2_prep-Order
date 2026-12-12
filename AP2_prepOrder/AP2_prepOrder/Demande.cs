using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace AP2_prepOrder
{
    internal class Demande
    {

        public string Numero { get; set; }
        public string Recue { get; set; }
        public string Produit { get; set; }
        public string Zone { get; set; }
        public string CouleurZone { get; set; }
        public string DemandeePar { get; set; }
        public string Statut { get; set; }
        public string CouleurStatut { get; set; }
        public string CouleurBouton { get; set; }
        public string TexteBouton { get; set; }
        public string CouleurTexteBouton { get; set; }

        public Demande(string leNumero, string laRecue, string leProduit, string laZone, string laDemandeePar, string leStatut)
        {

            this.Numero = leNumero;
            this.Recue = laRecue;
            this.Produit = leProduit;
            this.Zone = laZone;
            this.DemandeePar = laDemandeePar;
            this.Statut = leStatut;

            if (this.Zone == "Sec")
            {
                this.CouleurZone = "Red";
            }
            else if (this.Zone == "DPH")
            {
                this.CouleurZone = "RoyalBlue";
            }
            else
            {
                this.CouleurZone = "Gray";
            }

            if (this.Statut == "En attente")
            {
                this.CouleurStatut = "DarkGray";
            }
            else if (this.Statut == "En cours")
            {
                this.CouleurStatut = "DodgerBlue";
            }
            else
            {
                this.CouleurStatut = "Green";
            }

            if (this.Statut == "En attente")
            {
                this.CouleurBouton = "Red";
                this.TexteBouton = "Prendre en charge";
                this.CouleurTexteBouton = "White";
            }
            else
            {
                this.CouleurBouton = "White";
                this.TexteBouton = "Ouvrir";
                this.CouleurTexteBouton = "Black";
            }

        }

    }
}
