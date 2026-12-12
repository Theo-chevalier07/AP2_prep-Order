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

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public async Task<UtilisateurConnecte?> Authentification(string identifiant, string motDePasse)
        {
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


        public async Task<List<Demande>> RecupererDemandes()
        {

            List<Demande> listeDemandes = new List<Demande>();

            const string sql = @"SELECT nom, (capacitemax - quantite) as quantite, z.libelle, concat('A', RIGHT('00' + CAST(allee_num AS VARCHAR(10)), 2), '_E', RIGHT('00' + CAST(etage_num AS VARCHAR(10)), 2), '_', RIGHT('00' + CAST(num AS VARCHAR(10)), 2)) as codestockage
                             FROM Demande_reapprovisionnement d
                             INNER JOIN Produit p on d.produit_id = p.id
                             INNER JOIN Emplacement e on d.produit_id = e.produit_id
                             INNER JOIN Zone z on p.zone_id = z.id";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                listeDemandes.Add(new Demande(
                    reader.GetString(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3)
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
