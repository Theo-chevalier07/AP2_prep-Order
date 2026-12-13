using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace AP2_prepOrder
{
    internal class PreparationRepository
    {
        private readonly BDD _bdd = new BDD();

        public List<Preparation> GetPreparations(int preparateurId)
        {
            List<Preparation> liste = new List<Preparation>();

            using var conn = _bdd.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("prc_Preparateur_GetPreparations", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@PreparateurId", SqlDbType.Int).Value = preparateurId;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Preparation prep = new Preparation();
                prep.SetId(reader.GetInt32(reader.GetOrdinal("Id")));
                prep.SetNumero(reader.GetString(reader.GetOrdinal("Numero")));
                prep.SetCommande(reader.GetString(reader.GetOrdinal("Commande")));
                prep.SetMagasin(reader.GetString(reader.GetOrdinal("Magasin")));
                prep.SetZone(reader.GetString(reader.GetOrdinal("Zone")));
                prep.SetStatut(reader.GetString(reader.GetOrdinal("Statut")));
                prep.SetTotalLignes(reader.GetInt32(reader.GetOrdinal("TotalLignes")));
                prep.SetLignesTerminees(reader.GetInt32(reader.GetOrdinal("LignesTerminees")));

                liste.Add(prep);
            }

            reader.Close();

            return liste;
        }
        public List<LigneCommande> GetLignesPreparation(int preparationId)
        {
            List<LigneCommande> lignes = new List<LigneCommande>();

            using var conn = _bdd.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("prc_Preparateur_GetLignesPreparation", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@PreparationId", SqlDbType.Int).Value = preparationId;

            int ordrePicking = 1;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                LigneCommande ligne = new LigneCommande();
                ligne.SetPreparationId(reader.GetInt32(reader.GetOrdinal("PreparationId")));
                ligne.SetProduitId(reader.GetInt32(reader.GetOrdinal("ProduitId")));
                ligne.SetOrdrePicking(ordrePicking);
                ligne.SetProduit(reader.GetString(reader.GetOrdinal("Produit")));
                ligne.SetEmplacement(reader.GetString(reader.GetOrdinal("Emplacement")));
                ligne.SetQuantiteAPrelever(reader.GetInt32(reader.GetOrdinal("QuantiteAPrelever")));
                ligne.SetQuantitePrelevee(reader.GetInt32(reader.GetOrdinal("QuantitePreleve")));
                ligne.SetStockPickingRestant(reader.GetInt32(reader.GetOrdinal("StockPickingRestant")));
                ligne.SetEtat(reader.GetString(reader.GetOrdinal("Etat")));

                lignes.Add(ligne);
                ordrePicking = ordrePicking + 1;
            }

            reader.Close();

            return lignes;
        }
        public string DemarrerPreparation(int preparationId, int preparateurId)
        {
            try
            {
                using var conn = _bdd.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand("prc_DemarrerPreparation", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@PreparationId", SqlDbType.Int).Value = preparationId;
                cmd.Parameters.Add("@PreparateurId", SqlDbType.Int).Value = preparateurId;

                object resultat = cmd.ExecuteScalar();
                if (resultat != null)
                {
                    return resultat.ToString() ?? string.Empty;
                }

                return "Préparation démarrée.";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public string ValiderPrelevementLigne(int preparationId, int produitId, int quantitePrelevee)
        {
            try
            {
                using var conn = _bdd.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand("prc_ValiderPrelevementLigne", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@qtePrelevee", SqlDbType.Int).Value = quantitePrelevee;
                cmd.Parameters.Add("@PreparationId", SqlDbType.Int).Value = preparationId;
                cmd.Parameters.Add("@ProduitId", SqlDbType.Int).Value = produitId;

                object resultat = cmd.ExecuteScalar();
                if (resultat != null)
                {
                    return resultat.ToString() ?? string.Empty;
                }

                return "Prélèvement validé.";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public string SignalerProblemePicking(int prepId, int produitId, string motif)
        {
            try
            {
                using var conn = _bdd.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand("prc_SignalerProblemePicking", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@PrepId", SqlDbType.Int).Value = prepId;
                cmd.Parameters.Add("@ProduitId", SqlDbType.Int).Value = produitId;
                cmd.Parameters.Add("@Motif", SqlDbType.VarChar, 255).Value = motif ?? string.Empty;

                object resultat = cmd.ExecuteScalar();
                if (resultat != null)
                {
                    return resultat.ToString() ?? string.Empty;
                }

                return "Problème signalé.";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public string TerminerPreparation(int preparationId)
        {
            try
            {
                using var conn = _bdd.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand("prc_TerminerPreparation", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@PreparationId", SqlDbType.Int).Value = preparationId;

                object resultat = cmd.ExecuteScalar();
                if (resultat != null)
                {
                    return resultat.ToString() ?? string.Empty;
                }

                return "Préparation terminée.";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public string SignalerProblemePicking(int preparationId, int produitId, int preparateurId)
        {
            try
            {
                using var conn = _bdd.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand("prc_SignalerProblemePicking", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@PreparationId", SqlDbType.Int).Value = preparationId;
                cmd.Parameters.Add("@ProduitId", SqlDbType.Int).Value = produitId;
                cmd.Parameters.Add("@PreparateurId", SqlDbType.Int).Value = preparateurId;

                object resultat = cmd.ExecuteScalar();
                if (resultat != null)
                {
                    return resultat.ToString() ?? string.Empty;
                }

                return "Problème de picking signalé.";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }
    }
}