using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

public record UtilisateurConnecte(int Id, string Prenom, string Nom, string Role);

namespace AP2_prepOrder
{
    // ------------------------------------------------------------------
    // Modèles utilisés par les écrans « Confirmer stockage » et « Stockage hauteur »
    // ------------------------------------------------------------------

    public enum EtatCase { Vide, Bas, Partiel, Plein }

    /// <summary>Un emplacement avec sa quantité et sa capacité.</summary>
    public record EmplacementStock(int AlleeNum, int EtageNum, int Num, int Quantite, int CapaciteMax)
    {
        public string Code => $"A{AlleeNum:00}_E{EtageNum:00}_{Num:00}";
        public string Libelle => $"Allée {AlleeNum} · Étage {EtageNum} · Empl. {Num:00} ({Quantite} colis)";
    }

    public record DetailDemande(int Id, string Status, int ProduitId, string Produit, string Zone,
                                string Preparateur, string Cariste, int? CaristeId);

    /// <summary>Une case de la grille des racks en hauteur.</summary>
    public record CaseHauteur(int AlleeNum, int EtageNum, int Num, int? ProduitId, string? Produit,
                              string? Zone, int Quantite, int CapaciteMax)
    {
        public string Code => $"A{AlleeNum:00}_E{EtageNum:00}_{Num:00}";

        // Plein : >= 90 % | Stock bas : < 30 % | Vide : 0 | Partiel : le reste
        public EtatCase Etat
        {
            get
            {
                if (Quantite <= 0) return EtatCase.Vide;
                if (CapaciteMax > 0 && Quantite >= 0.9 * CapaciteMax) return EtatCase.Plein;
                if (CapaciteMax > 0 && Quantite < 0.3 * CapaciteMax) return EtatCase.Bas;
                return EtatCase.Partiel;
            }
        }
    }

    public record InfosProduitHauteur(int? PickAllee, int? PickEtage, int? PickNum, int? DemandeId)
    {
        public string? PickingCode =>
            PickAllee is null || PickEtage is null || PickNum is null
                ? null
                : $"A{PickAllee:00}_E{PickEtage:00}_{PickNum:00}";
    }

    public record ProduitListe(int Id, string Nom, string Zone)
    {
        public string Libelle => $"{Nom} ({Zone})";
    }

    internal class BDD
    {
        private const string ConnectionString =
        @"Server=localhost;Database=preporder;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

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

        public async Task<int> ImporterDonneesCsv(List<string[]> donnees)
        {
            const string nomProcedure = "dbo.prc_ImporterDonneesCsv";

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

            int lignesTraitees = 0;

            try
            {
                foreach (string[] ligne in donnees)
                {
                    if (ligne.Length < 4)
                        continue;

                    int.TryParse(ligne[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantite);

                    await using var cmd = new SqlCommand(nomProcedure, conn, tx)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@CleProduit", ligne[0].Trim());
                    cmd.Parameters.AddWithValue("@NomProduit", ligne[1].Trim());
                    cmd.Parameters.AddWithValue("@Quantite", quantite);
                    cmd.Parameters.AddWithValue("@Zone", ligne[3].Trim());

                    lignesTraitees += await cmd.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();
                return lignesTraitees;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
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

        private static int? LireEntierNullable(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetInt32(i);
        private static string? LireTexteNullable(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);

        private static EmplacementStock LireEmplacementStock(SqlDataReader r) =>
            new EmplacementStock(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3), r.GetInt32(4));

        // ---------- Confirmer stockage ----------

        public async Task<int?> RecupererIdDemandeEnCours(int idCariste)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_DemandeEnCoursCariste");
            cmd.Parameters.AddWithValue("@cariste_id", idCariste);

            object? resultat = await cmd.ExecuteScalarAsync();
            if (resultat is null || resultat is DBNull)
                return null;

            return Convert.ToInt32(resultat);
        }

        public async Task<DetailDemande?> RecupererDetailDemande(int idDemande)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_DetailDemande");
            cmd.Parameters.AddWithValue("@id", idDemande);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new DetailDemande(
                reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetString(3),
                reader.GetString(4), reader.GetString(5), reader.GetString(6), LireEntierNullable(reader, 7));
        }

        public async Task<List<EmplacementStock>> RecupererEmplacementsHauteurProduit(int idProduit)
        {
            var liste = new List<EmplacementStock>();

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_EmplacementsHauteurProduit");
            cmd.Parameters.AddWithValue("@produit_id", idProduit);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                liste.Add(LireEmplacementStock(reader));

            return liste;
        }

        public async Task<EmplacementStock?> RecupererEmplacementPickingProduit(int idProduit)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_EmplacementPickingProduit");
            cmd.Parameters.AddWithValue("@produit_id", idProduit);

            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? LireEmplacementStock(reader) : null;
        }

        // ---------- Stockage hauteur ----------

        public async Task<List<CaseHauteur>> RecupererStockageHauteur(int numAllee)
        {
            var liste = new List<CaseHauteur>();

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_StockageHauteur");
            cmd.Parameters.AddWithValue("@allee_num", numAllee);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                liste.Add(new CaseHauteur(
                    reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2),
                    LireEntierNullable(reader, 3), LireTexteNullable(reader, 4), LireTexteNullable(reader, 5),
                    reader.GetInt32(6), reader.GetInt32(7)));
            }

            return liste;
        }

        public async Task<InfosProduitHauteur?> RecupererInfosProduitHauteur(int idProduit)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_InfosProduitHauteur");
            cmd.Parameters.AddWithValue("@produit_id", idProduit);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new InfosProduitHauteur(
                LireEntierNullable(reader, 0), LireEntierNullable(reader, 1),
                LireEntierNullable(reader, 2), LireEntierNullable(reader, 3));
        }

        public async Task<List<ProduitListe>> RecupererProduits()
        {
            var liste = new List<ProduitListe>();

            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_ListeProduits");
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                liste.Add(new ProduitListe(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));

            return liste;
        }

        public async Task AjouterEnHauteur(int numAllee, int numEtage, int numEmplacement, int idProduit, int quantite)
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            await using var cmd = CreerCommande(conn, "usp_AjouterEnHauteur");
            cmd.Parameters.AddWithValue("@allee_num", numAllee);
            cmd.Parameters.AddWithValue("@etage_num", numEtage);
            cmd.Parameters.AddWithValue("@num", numEmplacement);
            cmd.Parameters.AddWithValue("@produit_id", idProduit);
            cmd.Parameters.AddWithValue("@quantite", quantite);

            await cmd.ExecuteNonQueryAsync();
        }

    }
}