using Golf.dbmlClubs;
using System;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmPrincipal : Form
    {
        
        public bool Deconnexion { get; private set; }

        public FrmPrincipal()
        {
            InitializeComponent();
            Deconnexion = false;

            lblBienvenue.Text = "Bienvenue " + Session.EmployeConnecte.Prenom + " "
                 + "\n" + DescriptionType(Session.Type);

            // bouton cacher pour certain employer
            btnEmployes.Visible = Session.PeutGererEmployes;
            btnAbonnement.Visible = Session.PeutGererAbonnes;
            btnReabonnement.Visible = Session.PeutGererAbonnes;
            btnMiseAJour.Visible = Session.PeutGererAbonnes;
            btnPrix.Visible = Session.PeutModifierPrix;
            btnPartie.Visible = Session.PeutInscrirePartie;
            btnDepense.Visible = Session.PeutInscrireDepense;
            btnRapports.Visible = Session.PeutVoirRapportsStats;
            btnStatistiques.Visible = Session.PeutVoirRapportsStats;
            // Déconnexion et Quitter : toujours visibles
        }

        private static string DescriptionType(int type)
        {
            switch (type)
            {
                case Session.Administrateur: return "Administrateur";
                case Session.Direction: return "Direction";
                case Session.Proprietaire: return "Propriétaire d'un club";
                case Session.EmployeClub: return "Employé d'un club";
                case Session.ProShop: return "Employé Pro-Shop";
                case Session.Restaurant: return "Employé d'un restaurant";
                case Session.Professeur: return "Professeur de golf";
                default: return "";
            }
        }



        private void btnEmployes_Click(object sender, EventArgs e)
        {
            new FrmEmployes().ShowDialog();
        }

        private void btnAbonnement_Click(object sender, EventArgs e)
        {
            new FrmAbonnement().ShowDialog();
        }

        private void btnReabonnement_Click(object sender, EventArgs e)
        {
            new FrmReabonnement().ShowDialog();
        }

        private void btnMiseAJour_Click(object sender, EventArgs e)
        {
            // new FrmMiseAJourAbonnes().ShowDialog();
        }

        private void btnPrix_Click(object sender, EventArgs e)
        {
            // new FrmPrix().ShowDialog();
        }

        private void btnPartie_Click(object sender, EventArgs e)
        {
             new FrmInscriptionPartie().ShowDialog();
        }

        private void btnDepense_Click(object sender, EventArgs e)
        {
            new FrmInscriptionDepense().ShowDialog();
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            // new FrmRapports().ShowDialog();
        }

        private void btnStatistiques_Click(object sender, EventArgs e)
        {
            // new FrmStatistiques().ShowDialog();
        }

        

        // ---------- Déconnexion et sortie (accessibles à tous) ----------

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            Deconnexion = true;
            Close();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Deconnexion = false;
            Close();
        }
    }
}
