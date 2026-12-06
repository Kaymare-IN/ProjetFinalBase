using ProjetFinalBase;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    

    public partial class FrmStatistiques : Form
    {
        private string[] mois = { "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
                                  "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre" };

        private Font gras;

        public FrmStatistiques()
        {
            InitializeComponent();

            gras = new Font(Font, FontStyle.Bold);

            // La même mise en forme pour les six grilles
            DataGridView[] grilles = { dgvAbonAnnee, dgvAbonMois, dgvPartiesAnnee, dgvPartiesMois, dgvDepAnnee, dgvDepMois };
            foreach (DataGridView dgv in grilles)
                dgv.CellFormatting += Grille_CellFormatting;
        }

        private void FrmStatistiques_Load(object sender, EventArgs e)
        {
            ChargerStatistiques();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerStatistiques();
        }

        // met en gras le sous-total et le total
        private void Grille_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridView dgv = (DataGridView)sender;
            string categorie = dgv.Rows[e.RowIndex].Cells["Categorie"].Value.ToString();

            if (categorie == "Sous-total" || categorie == "Total général")
                e.CellStyle.Font = gras;
        }

        private void ChargerStatistiques()
        {
            try
            {
                int annee = DateTime.Today.Year;

                using (GolfDataContext db = new GolfDataContext())
                {
                    // 1. abonnement par annee et type d'abonnement
                    var s1 = (from a in db.Abonnements
                              group a by new { Annee = a.DateAbonnement.Year, TypeAbo = a.TypesAbonnement.Description } into g
                              orderby g.Key.Annee, g.Key.TypeAbo
                              select new { g.Key.Annee, g.Key.TypeAbo, Nb = g.Count() }).ToList();

                    Afficher(dgvAbonAnnee,
                        s1.Select(x => new LigneStat { Periode = x.Annee.ToString(), Categorie = x.TypeAbo, Nombre = x.Nb }).ToList(),
                        "Année", "Type d'abonnement", "Nombre d'abonnements", false);

                    // 2. abonnements par mois de l'annee courante et type d'abonnement
                    var s2 = (from a in db.Abonnements
                              where a.DateAbonnement.Year == annee
                              group a by new { Mois = a.DateAbonnement.Month, TypeAbo = a.TypesAbonnement.Description } into g
                              orderby g.Key.Mois, g.Key.TypeAbo
                              select new { g.Key.Mois, g.Key.TypeAbo, Nb = g.Count() }).ToList();

                    Afficher(dgvAbonMois,
                        s2.Select(x => new LigneStat { Periode = mois[x.Mois - 1], Categorie = x.TypeAbo, Nombre = x.Nb }).ToList(),
                        "Mois de " + annee, "Type d'abonnement", "Nombre d'abonnements", false);

                    // 3. parties jouees par annee et terrain
                    var s3 = (from p in db.PartiesJouees
                              group p by new { Annee = p.DatePartie.Year, Terrain = p.Terrains.Nom } into g
                              orderby g.Key.Annee, g.Key.Terrain
                              select new { g.Key.Annee, g.Key.Terrain, Nb = g.Count() }).ToList();

                    Afficher(dgvPartiesAnnee,
                        s3.Select(x => new LigneStat { Periode = x.Annee.ToString(), Categorie = x.Terrain, Nombre = x.Nb }).ToList(),
                        "Année", "Terrain", "Nombre de parties", false);

                    // 4. parties jouees par mois de l'annee courante et terrain
                    var s4 = (from p in db.PartiesJouees
                              where p.DatePartie.Year == annee
                              group p by new { Mois = p.DatePartie.Month, Terrain = p.Terrains.Nom } into g
                              orderby g.Key.Mois, g.Key.Terrain
                              select new { g.Key.Mois, g.Key.Terrain, Nb = g.Count() }).ToList();

                    Afficher(dgvPartiesMois,
                        s4.Select(x => new LigneStat { Periode = mois[x.Mois - 1], Categorie = x.Terrain, Nombre = x.Nb }).ToList(),
                        "Mois de " + annee, "Terrain", "Nombre de parties", false);

                    // 5. depense par annee et abonnement
                    var s5 = (from d in db.Depenses
                              group d by new { Annee = d.DateDepense.Year, d.IdAbonnement, d.Abonnements.Prenom, d.Abonnements.Nom } into g
                              orderby g.Key.Annee, g.Key.Nom, g.Key.Prenom
                              select new { g.Key.Annee, g.Key.Prenom, g.Key.Nom, Nb = g.Count(), Total = g.Sum(x => x.Montant) }).ToList();

                    Afficher(dgvDepAnnee,
                        s5.Select(x => new LigneStat { Periode = x.Annee.ToString(), Categorie = x.Prenom + " " + x.Nom, Nombre = x.Nb, Montant = x.Total }).ToList(),
                        "Année", "Abonné principal", "Nombre de dépenses", true);

                    // 6. depense par mois de l'annee courante et abonnement
                    var s6 = (from d in db.Depenses
                              where d.DateDepense.Year == annee
                              group d by new { Mois = d.DateDepense.Month, d.IdAbonnement, d.Abonnements.Prenom, d.Abonnements.Nom } into g
                              orderby g.Key.Mois, g.Key.Nom, g.Key.Prenom
                              select new { g.Key.Mois, g.Key.Prenom, g.Key.Nom, Nb = g.Count(), Total = g.Sum(x => x.Montant) }).ToList();

                    Afficher(dgvDepMois,
                        s6.Select(x => new LigneStat { Periode = mois[x.Mois - 1], Categorie = x.Prenom + " " + x.Nom, Nombre = x.Nb, Montant = x.Total }).ToList(),
                        "Mois de " + annee, "Abonné principal", "Nombre de dépenses", true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Statistiques", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ajoute les sous-total et total general
        private List<LigneStat> AvecTotaux(List<LigneStat> lignes)
        {
            List<LigneStat> resultat = new List<LigneStat>();

            foreach (var groupe in lignes.GroupBy(l => l.Periode))
            {
                resultat.AddRange(groupe);
                resultat.Add(new LigneStat
                {
                    Periode = groupe.Key,
                    Categorie = "Sous-total",
                    Nombre = groupe.Sum(l => l.Nombre),
                    Montant = groupe.Sum(l => l.Montant)
                });
            }

            resultat.Add(new LigneStat
            {
                Periode = "TOTAL",
                Categorie = "Total général",
                Nombre = lignes.Sum(l => l.Nombre),
                Montant = lignes.Sum(l => l.Montant)
            });

            return resultat;
        }

        private void Afficher(DataGridView dgv, List<LigneStat> lignes, string titrePeriode,
        string titreCategorie, string titreNombre, bool avecMontant)
            {
                dgv.DataSource = AvecTotaux(lignes);

                dgv.Columns["Periode"].HeaderText = titrePeriode;
                dgv.Columns["Categorie"].HeaderText = titreCategorie;
                dgv.Columns["Nombre"].HeaderText = titreNombre;
                dgv.Columns["Montant"].HeaderText = "Montant des dépenses";
                dgv.Columns["Montant"].DefaultCellStyle.Format = "C2";
                dgv.Columns["Montant"].Visible = avecMontant;
            }
    }
    // ligne de statistique
    public class LigneStat
    {
        public string Periode { get; set; }
        public string Categorie { get; set; }
        public int Nombre { get; set; }
        public decimal Montant { get; set; }
    }
}