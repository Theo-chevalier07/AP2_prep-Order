using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

public record UtilisateurConnecte(int Id, string Prenom, string Nom, string Role);

namespace AP2_prepOrder
{
    internal class BDD
    {
        private const string ConnectionString =
        @"Server=localhost;Database=preporder;Trusted_Connection=True;TrustServerCertificate=True;";

        // Crée une commande qui appelle une procédure stockée
        private static SqlCommand CreerCommande(SqlConnection conn, string nomProcedure)
        {
            return new SqlCommand(nomProcedure, conn)
            {
                CommandType = CommandType.StoredProcedure
            };
        }

        public async Task<UtilisateurConnecte?> Authentification(string identifiant, string motDePasse)
        {
            // Fonction permettant d'authentifier l'utilisateur
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_Authentification");
            cmd.Parameters.AddWithValue("@identifiant", identifiant);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null; // identifiant inconnu

            string hash = reader.GetString(reader.GetOrdinal("motdepasse"));
            if (!BCrypt.Net.BCrypt.Verify(motDePasse, hash))
                return null; // mauvais mot de passe

            return new UtilisateurConnecte(
                reader.GetInt32(reader.GetOrdinal("Id")),
                reader.GetString(reader.GetOrdinal("prenom")),
                reader.GetString(reader.GetOrdinal("nom")),
                reader.GetString(reader.GetOrdinal("role")));
        }

        public async Task<string> RecupererNbDemandesOuvertes()
        {
            // Fonction permettant de récupérer le nombre de demandes ouvertes
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_NbDemandesOuvertes");
            object? resultat = await cmd.ExecuteScalarAsync();

            return Convert.ToString(resultat) ?? "";
        }

        public async Task<string> RecupererNbDemandesTraitees()
        {
            // Fonction permettant de récupérer le nombre de demandes traitées aujourd'hui
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_NbDemandesTraitees");
            object? resultat = await cmd.ExecuteScalarAsync();

            return Convert.ToString(resultat) ?? "";
        }

        public async Task<List<Demande>> RecupererDemandesOuvertes()
        {
            // Fonction permettant de récupérer la liste de demandes ouvertes
            return await LireDemandes("usp_DemandesOuvertes");
        }

        public async Task<List<Demande>> RecupererDemandesTraitees()
        {
            // Fonction permettant de récupérer la liste de demandes traitées aujourd'hui
            return await LireDemandes("usp_DemandesTraitees");
        }

        // Exécute une procédure qui renvoie les colonnes
        // id, recue, nom, libelle, status, preparateur, cariste, et construit la liste de Demande
        private async Task<List<Demande>> LireDemandes(string nomProcedure)
        {
            List<Demande> listeDemandes = new List<Demande>();

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, nomProcedure);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                listeDemandes.Add(new Demande(
                    reader.GetInt32(0).ToString(),
                    reader.GetTimeSpan(1).ToString(@"hh\:mm"),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetString(6)
                    ));
            }

            return listeDemandes;
        }

        public async Task<int> RendreDemande(int id)
        {
            // Fonction permettant de remettre le cariste de la demande à null
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_RendreDemande");
            cmd.Parameters.AddWithValue("@id", id);

            int nbLignesModifiees = await cmd.ExecuteNonQueryAsync();

            return nbLignesModifiees;
        }

        public async Task<int> DeplacerPalette(int allee_num, int etage_num, int num)
        {
            // Fonction permettant de remettre la quantité d'un emplacement à 100 (procédure usp_DeplacerPalette)
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_DeplacerPalette");
            cmd.Parameters.AddWithValue("@allee_num", allee_num);
            cmd.Parameters.AddWithValue("@etage_num", etage_num);
            cmd.Parameters.AddWithValue("@num", num);

            int resultat = await cmd.ExecuteNonQueryAsync();

            return resultat;
        }

        public record EmplacementsDemande(
            int? HautAllee, int? HautEtage, int? HautNum, int? HautQuantite,
            int? PickAllee, int? PickEtage, int? PickNum, int Colis);

        private static int? EntierOuNull(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetInt32(i);

        public async Task<int> PrendreEnChargeDemande(int idDemande, int idCariste)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_PrendreEnChargeDemande");
            cmd.Parameters.AddWithValue("@id", idDemande);
            cmd.Parameters.AddWithValue("@cariste_id", idCariste);

            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<EmplacementsDemande?> RecupererEmplacementsDemande(int idDemande)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_EmplacementsDemande");
            cmd.Parameters.AddWithValue("@id", idDemande);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new EmplacementsDemande(
                EntierOuNull(reader, 0), EntierOuNull(reader, 1), EntierOuNull(reader, 2), EntierOuNull(reader, 3),
                EntierOuNull(reader, 4), EntierOuNull(reader, 5), EntierOuNull(reader, 6),
                reader.GetInt32(7));
        }

        public async Task ConfirmerDeplacement(int idDemande, int idCariste,
            int hautAllee, int hautEtage, int hautNum,
            int pickAllee, int pickEtage, int pickNum, int colis)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_ConfirmerDeplacement");
            cmd.Parameters.AddWithValue("@demande_id", idDemande);
            cmd.Parameters.AddWithValue("@cariste_id", idCariste);
            cmd.Parameters.AddWithValue("@haut_allee", hautAllee);
            cmd.Parameters.AddWithValue("@haut_etage", hautEtage);
            cmd.Parameters.AddWithValue("@haut_num", hautNum);
            cmd.Parameters.AddWithValue("@pick_allee", pickAllee);
            cmd.Parameters.AddWithValue("@pick_etage", pickEtage);
            cmd.Parameters.AddWithValue("@pick_num", pickNum);
            cmd.Parameters.AddWithValue("@colis", colis);

            await cmd.ExecuteNonQueryAsync();
        }

    }
}