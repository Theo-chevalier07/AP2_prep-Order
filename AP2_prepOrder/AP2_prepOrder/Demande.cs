using System;
using System.Collections.Generic;
using System.Text;

namespace AP2_prepOrder
{
    internal class Demande
    {

        public string NomProduit { get; set; }
        public int Quantite { get; set; }
        public string Zone { get; set; }
        public string CodeStockage { get; set; }

        public Demande(string leNomProduit, int laQuantite, string laZone, string leCodeStockage)
        {

            this.NomProduit = leNomProduit;
            this.Quantite = laQuantite;
            this.Zone = laZone;
            this.CodeStockage = leCodeStockage;

        }

    }
}
