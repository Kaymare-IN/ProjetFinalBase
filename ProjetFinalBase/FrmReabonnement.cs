using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Data.Linq;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmReabonnement : Form
    {
        private GolfDataContext db = new GolfDataContext();

        public FrmReabonnement()
        {
            InitializeComponent();
        }

        private void FrmReabonnement_Load(object sender, EventArgs e)
        {
            lblDate.Text = "Date du renouvellement : " + DateTime.Today.ToString("yyyy-MM-dd");
            ChargerAbonnes();
        }

        // Abonnés dont la dernière date (abonnement ou réabonnement) n'est pas dans l'année en cours
        // Abonnés qui n'ont ni abonnement ni réabonnement dans l'année en cours
        private void ChargerAbonnes()
        {
            int annee = DateTime.Today.Year;

            var liste = (from a in db.Abonnements
                         where a.DateAbonnement.Year < annee
                            && !db.Reabonnements.Any(r => r.IdAbonnement == a.Id
                                                       && r.DateRenouvellement.Year >= annee)
                         orderby a.Nom, a.Prenom
                         select new
                         {
                             a.Id,
                             Libelle = a.Id + " - " + a.Prenom + " " + a.Nom
                         }).ToList();

            cboAbonne.DataSource = null;
            cboAbonne.DisplayMember = "Libelle";
            cboAbonne.ValueMember = "Id";
            cboAbonne.DataSource = liste;

            bool aucun = liste.Count == 0;
            btnReabonner.Enabled = !aucun;
            if (aucun)
                MessageBox.Show("Aucun abonnement à renouveler pour le moment.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReabonner_Click(object sender, EventArgs e)
        {
            if (cboAbonne.SelectedValue == null)
            {
                MessageBox.Show("Sélectionnez un abonnement.", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = (string)cboAbonne.SelectedValue;
            DateTime aujourdhui = DateTime.Today;

            try
            {
                // Revérifier au moment d'enregistrer (quelqu'un d'autre a pu le renouveler)
                bool dejaRenouvele = db.Reabonnements.Any(r => r.IdAbonnement == id
                    && r.DateRenouvellement.Year == aujourdhui.Year);
                if (dejaRenouvele)
                {
                    MessageBox.Show("Cet abonnement a déjà été renouvelé cette année.", "Refusé",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ChargerAbonnes();
                    return;
                }

                Reabonnements reabo = new Reabonnements();
                reabo.IdAbonnement = id;
                reabo.DateRenouvellement = aujourdhui;
                reabo.Remarque = string.IsNullOrWhiteSpace(txtRemarque.Text) ? null : txtRemarque.Text.Trim();

                db.Reabonnements.InsertOnSubmit(reabo);
                db.SubmitChanges();

                MessageBox.Show("Le réabonnement a été enregistré avec succès.", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtRemarque.Clear();
                ChargerAbonnes();
            }
            catch (DuplicateKeyException)
            {
                MessageBox.Show("Ce réabonnement existe déjà.", "Conflit d'accès",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                db = new GolfDataContext();
                ChargerAbonnes();
            }
            catch (ChangeConflictException)
            {
                MessageBox.Show("Les données ont été modifiées par un autre utilisateur. La liste va être rechargée.",
                    "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                db = new GolfDataContext();
                ChargerAbonnes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                db = new GolfDataContext();
            }
        }
    }
}