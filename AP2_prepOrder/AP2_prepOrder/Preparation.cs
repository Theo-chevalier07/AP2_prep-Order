using System;
using System.Collections.Generic;
using System.Text;


namespace AP2_prepOrder
{
    public class Preparation
    {
        private int id;
        private string numero;
        private string commande;
        private string magasin;
        private string zone;
        private string statut;
        private int lignesTerminees;
        private int totalLignes;
        private List<LigneCommande> lignes;

        public Preparation(
            int id,
            string numero,
            string commande,
            string magasin,
            string zone,
            string statut,
            int lignesTerminees,
            int totalLignes)
        {
            this.id = id;
            this.numero = numero;
            this.commande = commande;
            this.magasin = magasin;
            this.zone = zone;

            if (!string.IsNullOrWhiteSpace(statut))
            {
                this.statut = statut;
            }
            else
            {
                this.statut = "Assignée";
            }

            if (lignesTerminees >= 0)
            {
                this.lignesTerminees = lignesTerminees;
            }
            else
            {
                this.lignesTerminees = 0;
            }

            if (totalLignes >= 0)
            {
                this.totalLignes = totalLignes;
            }
            else
            {
                this.totalLignes = 0;
            }

            this.lignes = new List<LigneCommande>();
        }


        // --- Getters et Setters ---

        public int GetId()
        {
            return this.id;
        }

        public void SetId(int id)
        {
            this.id = id;
        }

        public string GetNumero()
        {
            return this.numero;
        }

        public void SetNumero(string numero)
        {
            if (numero != null)
            {
                this.numero = numero;
            }
        }

        public string GetCommande()
        {
            return this.commande;
        }

        public void SetCommande(string commande)
        {
            if (commande != null)
            {
                this.commande = commande;
            }
        }

        public string GetMagasin()
        {
            return this.magasin;
        }

        public void SetMagasin(string magasin)
        {
            if (magasin != null)
            {
                this.magasin = magasin;
            }
        }

        public string GetZone()
        {
            return this.zone;
        }

        public void SetZone(string zone)
        {
            if (zone != null)
            {
                this.zone = zone;
            }
        }

        public string GetStatut()
        {
            return this.statut;
        }

        public void SetStatut(string statut)
        {
            if (!string.IsNullOrWhiteSpace(statut))
            {
                this.statut = statut;
            }
        }

        public int GetLignesTerminees()
        {
            return this.lignesTerminees;
        }

        public void SetLignesTerminees(int lignesTerminees)
        {
            if (lignesTerminees >= 0)
            {
                this.lignesTerminees = lignesTerminees;
            }
            else
            {
                this.lignesTerminees = 0;
            }
        }

        public int GetTotalLignes()
        {
            return this.totalLignes;
        }

        public void SetTotalLignes(int totalLignes)
        {
            if (totalLignes >= 0)
            {
                this.totalLignes = totalLignes;
            }
            else
            {
                this.totalLignes = 0;
            }
        }

        public List<LigneCommande> GetLignes()
        {
            return this.lignes;
        }

        public void SetLignes(List<LigneCommande> lignes)
        {
            if (lignes != null)
            {
                this.lignes = lignes;
                this.totalLignes = lignes.Count;
            }
        }

        // --- Méthodes métier ---

        public void AjouterLigne(LigneCommande ligne)
        {
            if (ligne != null)
            {
                this.lignes.Add(ligne);
                this.totalLignes = this.lignes.Count;
            }
        }

        public string ResumeAvancement()
        {
            return $"{this.lignesTerminees} lignes sur {this.totalLignes}";
        }

        public bool PeutDemarrer()
        {
            return this.statut == "Assignée";
        }

        public bool PeutTerminer()
        {
            return this.statut == "En cours" && this.totalLignes > 0 && this.lignesTerminees >= this.totalLignes;
        }
    }
}