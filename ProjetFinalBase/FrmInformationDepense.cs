
using System;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmInformationDepense : Form
    {
        public FrmInformationDepense(
            string nomAbonne,
            DateTime dateDepense,
            decimal montant,
            string typeService,
            string nomEmploye,
            decimal totalDepenses,
            decimal depensesObligatoires)
        {
            InitializeComponent();

            decimal montantRestant = Math.Max(
                0m,
                depensesObligatoires - totalDepenses);

            lblAbonne.Text = "Abonné principal : " + nomAbonne;
            lblDate.Text = "Date de la dépense : " + dateDepense.ToShortDateString();
            lblMontant.Text = "Montant de la dépense : " + montant.ToString("C2");
            lblService.Text = "Type de service : " + typeService;
            lblEmploye.Text = "Employé : " + nomEmploye;

            lblTotalDepenses.Text =
                "Dépenses déjà effectuées : " + totalDepenses.ToString("C2");

            lblObligatoires.Text =
                "Dépenses obligatoires : " + depensesObligatoires.ToString("C2");

            lblRestant.Text =
                "Montant restant : " + montantRestant.ToString("C2");
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
