using ProjetFinalBase;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmRapports : Form
    {
        private GolfDataContext db;

        public FrmRapports()
        {
            InitializeComponent();
        }

        private void FrmRapports_Load(object sender, EventArgs e)
        {
            ChargerRapports();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerRapports();
        }

        private void ChargerRapports()
        {
            try
            {
                // Le DataContext lit la base de donnee et creer les identites
                db = new GolfDataContext();

                dgvTerrainDetail.DataSource = null;
                dgvAbonnementDetail.DataSource = null;
                dgvAnneeDetail.DataSource = null;

                // 1. parties joues par terrain
                dgvTerrain.DataSource = (from p in db.PartiesJouees
                                         group p by p.Terrains.Nom into g
                                         orderby g.Key
                                         select new
                                         {
                                             Terrain = g.Key,
                                             NbParties = g.Count(),
                                             PointageMoyen = g.Average(x => x.Pointage)
                                         }).ToList();
                FormaterGroupes(dgvTerrain);

                // 2. parties jouees par abonnement
                dgvAbonnement.DataSource = (from p in db.PartiesJouees
                                            group p by new { p.IdAbonnement, p.Abonnements.Prenom, p.Abonnements.Nom } into g
                                            orderby g.Key.Nom, g.Key.Prenom
                                            select new
                                            {
                                                Id = g.Key.IdAbonnement,
                                                Abonne = g.Key.Prenom + " " + g.Key.Nom,
                                                NbParties = g.Count(),
                                                PointageMoyen = g.Average(x => x.Pointage)
                                            }).ToList();
                FormaterGroupes(dgvAbonnement);
                dgvAbonnement.Columns["Id"].HeaderText = "Abonnement";
                dgvAbonnement.Columns["Abonne"].HeaderText = "Abonné principal";

                // 3. parties jouees par annee
                dgvAnnee.DataSource = (from p in db.PartiesJouees
                                       group p by p.DatePartie.Year into g
                                       orderby g.Key
                                       select new
                                       {
                                           Annee = g.Key,
                                           NbParties = g.Count(),
                                           PointageMoyen = g.Average(x => x.Pointage)
                                       }).ToList();
                FormaterGroupes(dgvAnnee);

                // total 
                int nb = db.PartiesJouees.Count();
                if (nb == 0)
                    lblTotal.Text = "Aucune partie jouée.";
                else
                    lblTotal.Text = "Total général : " + nb + " partie(s), pointage moyen "
                        + db.PartiesJouees.Average(p => p.Pointage).ToString("0.0");

                // selectionne initialement la premiere ligne
                SelectionnerPremiereLigne(dgvTerrain);
                SelectionnerPremiereLigne(dgvAbonnement);
                SelectionnerPremiereLigne(dgvAnnee);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Rapports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormaterGroupes(DataGridView dgv)
        {
            dgv.Columns["NbParties"].HeaderText = "Nombre de parties";
            dgv.Columns["PointageMoyen"].HeaderText = "Pointage moyen";
            dgv.Columns["PointageMoyen"].DefaultCellStyle.Format = "0.0";
        }

        private void SelectionnerPremiereLigne(DataGridView dgv)
        {
            if (dgv.Rows.Count > 0)
                dgv.CurrentCell = dgv.Rows[0].Cells[0];
        }

        // detail : les parties du groupes selectionee

        private void dgvTerrain_SelectionChanged(object sender, EventArgs e)
        {
            if (db == null || dgvTerrain.CurrentRow == null)
                return;

            string terrain = dgvTerrain.CurrentRow.Cells["Terrain"].Value.ToString();

            dgvTerrainDetail.DataSource = (from p in db.PartiesJouees
                                           where p.Terrains.Nom == terrain
                                           orderby p.DatePartie
                                           select new
                                           {
                                               Date = p.DatePartie,
                                               Abonne = p.Abonnements.Prenom + " " + p.Abonnements.Nom,
                                               Pointage = p.Pointage
                                           }).ToList();

            dgvTerrainDetail.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dgvTerrainDetail.Columns["Abonne"].HeaderText = "Abonné principal";
        }

        private void dgvAbonnement_SelectionChanged(object sender, EventArgs e)
        {
            if (db == null || dgvAbonnement.CurrentRow == null)
                return;

            string id = dgvAbonnement.CurrentRow.Cells["Id"].Value.ToString();

            dgvAbonnementDetail.DataSource = (from p in db.PartiesJouees
                                              where p.IdAbonnement == id
                                              orderby p.DatePartie
                                              select new
                                              {
                                                  Date = p.DatePartie,
                                                  Terrain = p.Terrains.Nom,
                                                  Pointage = p.Pointage
                                              }).ToList();

            dgvAbonnementDetail.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void dgvAnnee_SelectionChanged(object sender, EventArgs e)
        {
            if (db == null || dgvAnnee.CurrentRow == null)
                return;

            int annee = (int)dgvAnnee.CurrentRow.Cells["Annee"].Value;

            dgvAnneeDetail.DataSource = (from p in db.PartiesJouees
                                         where p.DatePartie.Year == annee
                                         orderby p.DatePartie
                                         select new
                                         {
                                             Date = p.DatePartie,
                                             Abonne = p.Abonnements.Prenom + " " + p.Abonnements.Nom,
                                             Terrain = p.Terrains.Nom,
                                             Pointage = p.Pointage
                                         }).ToList();

            dgvAnneeDetail.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dgvAnneeDetail.Columns["Abonne"].HeaderText = "Abonné principal";
        }
    }
}