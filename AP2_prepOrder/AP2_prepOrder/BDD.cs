using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

public record UtilisateurConnecte(int Id, string Prenom, string Nom, string Role);

namespace AP2_prepOrder
{
    internal class BDD
    {
        private const string ConnectionString =
        @"Server=localhost;Database=preporder;Trusted_Connection=True;TrustServerCertificate=True;";

        public async Task<UtilisateurConnecte?> Authentification(string identifiant, string motDePasse)
        {
            // Fonction permettant d'authentifier l'utilisateur
            const string sql = @"SELECT Id, prenom, nom, role, motdepasse
                             FROM Utilisateur
                             WHERE identifiant = @identifiant";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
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
            const string sql = @"SELECT count(*) as nbDemandesOuvertes
                             FROM Demande_reapprovisionnement d
                             WHERE d.status != 'Traitée'";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            string nbDemandesOuvertes = "";
            while (await reader.ReadAsync())
            {
                nbDemandesOuvertes = reader.GetInt32(0).ToString();
            }

            return nbDemandesOuvertes;

        }

        public async Task<string> RecupererNbDemandesTraitees()
        {
            // Fonction permettant de récupérer le nombre de demandes traitées
            const string sql = @"SELECT count(*) as nbDemandesTraitees
                             FROM Demande_reapprovisionnement d
                             WHERE d.status = 'Traitée'";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            string nbDemandesTraitees = "";
            while (await reader.ReadAsync())
            {
                nbDemandesTraitees = reader.GetInt32(0).ToString();
            }

            return nbDemandesTraitees;

        }

        public async Task<List<Demande>> RecupererDemandesOuvertes()
        {
            // Fonction permettant de récupérer la liste de demandes ouvertes
            List<Demande> listeDemandes = new List<Demande>();

            const string sql = @"SELECT d.id, d.recue, p.nom, z.libelle, concat(u.nom,' ', u.prenom) as nomcomplet, d.status
                             FROM Demande_reapprovisionnement d
                             INNER JOIN Produit p on d.produit_id = p.id
                             INNER JOIN Utilisateur u on d.preparateur_id = u.id
                             INNER JOIN Zone z on p.zone_id = z.id
                             WHERE d.status != 'Traitée'";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                listeDemandes.Add(new Demande(
                    reader.GetInt32(0).ToString(),
                    reader.GetTimeSpan(1).ToString(@"hh\:mm"),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5)
                    ));
            }

            return listeDemandes;

        }

        public async Task<List<Demande>> RecupererDemandesTraitees()
        {
            // Fonction permettant de récupérer la liste de demandes ouvertes
            List<Demande> listeDemandes = new List<Demande>();

            const string sql = @"SELECT d.id, d.recue, p.nom, z.libelle, concat(u.nom,' ', u.prenom) as nomcomplet, d.status
                             FROM Demande_reapprovisionnement d
                             INNER JOIN Produit p on d.produit_id = p.id
                             INNER JOIN Utilisateur u on d.preparateur_id = u.id
                             INNER JOIN Zone z on p.zone_id = z.id
                             WHERE d.status != 'Traitée'";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                listeDemandes.Add(new Demande(
                    reader.GetInt32(0).ToString(),
                    reader.GetTimeSpan(1).ToString(@"hh\:mm"),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5)
                    ));
            }

            return listeDemandes;

        }

        public async Task<int> DeplacerPalette(int allee_num, int etage_num, int num)
        {

            const string sql = @"UPDATE Emplacement SET quantite = 100 WHERE allee_num = @allee_num AND etage_num = @etage_num and num = @num";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@allee_num", allee_num);
            cmd.Parameters.AddWithValue("@etage_num", etage_num);
            cmd.Parameters.AddWithValue("@num", num);

            int resultat = cmd.ExecuteNonQuery();

            return resultat;

        }

    }
}
