using System;
using System.Collections.Generic;
using System.Text;

namespace AP2_prepOrder
{
    public class LigneCommande
    {
        private int preparationId;
        private int produitId;
        private int ordrePicking;
        private string produit;
        private string emplacement;
        private int quantiteAPrelever;
        private int quantitePrelevee;
        private int stockPickingRestant;
        private string etat;
        private string commentaireProbleme;

        public LigneCommande(
            int preparationId,
            int produitId,
            int ordrePicking,
            string produit,
            string emplacement,
            int quantiteAPrelever,
            int quantitePrelevee,
            int stockPickingRestant,
            string etat)
        {
            this.preparationId = preparationId;
            this.produitId = produitId;
            this.produit = produit;
            this.emplacement = emplacement;

            if (ordrePicking >= 0)
            {
                this.ordrePicking = ordrePicking;
            }
            else
            {
                this.ordrePicking = 0;
            }

            if (quantiteAPrelever >= 0)
            {
                this.quantiteAPrelever = quantiteAPrelever;
            }
            else
            {
                this.quantiteAPrelever = 0;
            }

            if (quantitePrelevee >= 0)
            {
                this.quantitePrelevee = quantitePrelevee;
            }
            else
            {
                this.quantitePrelevee = 0;
            }

            if (stockPickingRestant >= 0)
            {
                this.stockPickingRestant = stockPickingRestant;
            }
            else
            {
                this.stockPickingRestant = 0;
            }

            if (!string.IsNullOrWhiteSpace(etat))
            {
                this.etat = etat;
            }
            else
            {
                this.etat = "À prélever";
            }

            this.commentaireProbleme = "";
        }


        // --- Getters & Setters ----

        public int GetPreparationId()
        {
            return this.preparationId;
        }

        public void SetPreparationId(int preparationId)
        {
            this.preparationId = preparationId;
        }

        public int GetProduitId()
        {
            return this.produitId;
        }

        public void SetProduitId(int produitId)
        {
            this.produitId = produitId;
        }

        public int GetOrdrePicking()
        {
            return this.ordrePicking;
        }

        public void SetOrdrePicking(int ordrePicking)
        {
            if (ordrePicking >= 0)
            {
                this.ordrePicking = ordrePicking;
            }
            else
            {
                this.ordrePicking = 0;
            }
        }

        public string GetProduit()
        {
            return this.produit;
        }

        public void SetProduit(string produit)
        {
            if (produit != null)
            {
                this.produit = produit;
            }
        }

        public string GetEmplacement()
        {
            return this.emplacement;
        }

        public void SetEmplacement(string emplacement)
        {
            if (emplacement != null)
            {
                this.emplacement = emplacement;
            }
        }

        public int GetQuantiteAPrelever()
        {
            return this.quantiteAPrelever;
        }

        public void SetQuantiteAPrelever(int quantiteAPrelever)
        {
            if (quantiteAPrelever >= 0)
            {
                this.quantiteAPrelever = quantiteAPrelever;
            }
            else
            {
                this.quantiteAPrelever = 0;
            }
        }

        public int GetQuantitePrelevee()
        {
            return this.quantitePrelevee;
        }

        public void SetQuantitePrelevee(int quantitePrelevee)
        {
            if (quantitePrelevee >= 0)
            {
                this.quantitePrelevee = quantitePrelevee;
            }
            else
            {
                this.quantitePrelevee = 0;
            }
        }

        public int GetStockPickingRestant()
        {
            return this.stockPickingRestant;
        }

        public void SetStockPickingRestant(int stockPickingRestant)
        {
            if (stockPickingRestant >= 0)
            {
                this.stockPickingRestant = stockPickingRestant;
            }
            else
            {
                this.stockPickingRestant = 0;
            }
        }

        public string GetEtat()
        {
            return this.etat;
        }

        public void SetEtat(string etat)
        {
            if (!string.IsNullOrWhiteSpace(etat))
            {
                this.etat = etat;
            }
        }

        public string GetCommentaireProbleme()
        {
            return this.commentaireProbleme;
        }

        public void SetCommentaireProbleme(string commentaireProbleme)
        {
            if (commentaireProbleme != null)
            {
                this.commentaireProbleme = commentaireProbleme;
            }
        }

        // --- Méthodes métier ---

        public bool QuantiteValide(int quantiteSaisie)
        {
            return quantiteSaisie >= 0 && quantiteSaisie <= this.quantiteAPrelever;
        }

        public bool EstPrelevee()
        {
            return this.etat == "Prélevé" || (this.quantiteAPrelever > 0 && this.quantitePrelevee >= this.quantiteAPrelever);
        }

        public bool BesoinReappro()
        {
            return this.stockPickingRestant <= this.quantiteAPrelever;
        }
    }
}
