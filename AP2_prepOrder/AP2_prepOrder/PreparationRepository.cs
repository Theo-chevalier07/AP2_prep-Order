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
                Preparation prep = new Preparation(
                    reader.GetInt32(reader.GetOrdinal("Id")),
                    reader.GetString(reader.GetOrdinal("Numero")),
                    reader.GetString(reader.GetOrdinal("Commande")),
                    reader.GetString(reader.GetOrdinal("Magasin")),
                    reader.GetString(reader.GetOrdinal("Zone")),
                    reader.GetString(reader.GetOrdinal("Statut")),
                    reader.GetInt32(reader.GetOrdinal("LignesTerminees")),
                    reader.GetInt32(reader.GetOrdinal("TotalLignes")));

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
                LigneCommande ligne = new LigneCommande(
                    reader.GetInt32(reader.GetOrdinal("PreparationId")),
                    reader.GetInt32(reader.GetOrdinal("ProduitId")),
                    ordrePicking,
                    reader.GetString(reader.GetOrdinal("Produit")),
                    reader.GetString(reader.GetOrdinal("Emplacement")),
                    reader.GetInt32(reader.GetOrdinal("QuantiteAPrelever")),
                    reader.GetInt32(reader.GetOrdinal("QuantitePreleve")),
                    reader.GetInt32(reader.GetOrdinal("StockPickingRestant")),
                    reader.GetString(reader.GetOrdinal("Etat")));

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