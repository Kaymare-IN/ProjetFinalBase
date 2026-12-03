
using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmInscriptionPartie : Form
    {
        public FrmInscriptionPartie()
        {
            InitializeComponent();
        }

        private void FrmInscriptionPartie_Load(object sender, EventArgs e)
        {
            lblDateValeur.Text = DateTime.Today.ToShortDateString();

            ChargerAbonnements();
            ChargerTerrains();
        }

        private void ChargerAbonnements()
        {
            using (GolfDataContext db = new GolfDataContext())
            {
                var abonnements = db.Abonnements
                    .OrderBy(a => a.Nom)
                    .ThenBy(a => a.Prenom)
                    .Select(a => new
                    {
                        a.Id,
                        Affichage = a.Id + " - " + a.Prenom + " " + a.Nom
                    })
                    .ToList();

                cboAbonnement.DataSource = abonnements;
                cboAbonnement.DisplayMember = "Affichage";
                cboAbonnement.ValueMember = "Id";
                cboAbonnement.SelectedIndex = -1;
            }
        }

        private void ChargerTerrains()
        {
            using (GolfDataContext db = new GolfDataContext())
            {
                var terrains = db.Terrains
                    .OrderBy(t => t.Nom)
                    .Select(t => new
                    {
                        t.No,
                        t.Nom
                    })
                    .ToList();

                cboTerrain.DataSource = terrains;
                cboTerrain.DisplayMember = "Nom";
                cboTerrain.ValueMember = "No";
                cboTerrain.SelectedIndex = -1;
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cboAbonnement.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un abonnement.");
                return;
            }

            if (cboTerrain.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un terrain.");
                return;
            }

            string idAbonnement = cboAbonnement.SelectedValue.ToString();
            int noTerrain = Convert.ToInt32(cboTerrain.SelectedValue);
            int pointage = Convert.ToInt32(nudPointage.Value);
            DateTime datePartie = DateTime.Today;

            using (GolfDataContext db = new GolfDataContext())
            {
                // l'abonnement existe?
                var abonnement = db.Abonnements
                    .FirstOrDefault(a => a.Id == idAbonnement);

                if (abonnement == null)
                {
                    MessageBox.Show("L'abonnement sélectionné est introuvable.");
                    return;
                }

                // verifie si l'abonner est inscrit pour cette annee
                int anneeCourante = DateTime.Today.Year;

                bool abonnementActif =
                    abonnement.DateAbonnement.Year == anneeCourante
                    ||
                    db.Reabonnements.Any(r =>
                        r.IdAbonnement == idAbonnement
                        && r.DateRenouvellement.Year == anneeCourante);

                if (!abonnementActif)
                {
                    MessageBox.Show(
                        "Impossible d'inscrire cette partie. " +
                        "L'abonné principal n'est pas réabonné pour l'année " +
                        anneeCourante + ".",
                        "Abonnement non valide",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                //verifie sil a deja une partie a ce terain et ce temps
                bool partieExiste = db.PartiesJouees.Any(p =>
                    p.IdAbonnement == idAbonnement
                    && p.NoTerrain == noTerrain
                    && p.DatePartie == datePartie);

                if (partieExiste)
                {
                    MessageBox.Show(
                        "Une partie est déjà inscrite pour cet abonnement " +
                        "sur ce terrain aujourd'hui.");

                    return;
                }

                // creer la partie jouer
                PartiesJouees partie = new PartiesJouees();

                partie.IdAbonnement = idAbonnement;
                partie.NoTerrain = noTerrain;
                partie.DatePartie = datePartie;
                partie.Pointage = pointage;

                partie.Remarque = string.IsNullOrWhiteSpace(txtRemarque.Text)
                    ? null
                    : txtRemarque.Text.Trim();

                // enregistre dans la BD
                db.PartiesJouees.InsertOnSubmit(partie);
                db.SubmitChanges();

                MessageBox.Show(
                    "La partie de golf a été inscrite avec succès.",
                    "Inscription réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // reinitialiser
                cboAbonnement.SelectedIndex = -1;
                cboTerrain.SelectedIndex = -1;
                nudPointage.Value = 72;
                txtRemarque.Clear();
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
