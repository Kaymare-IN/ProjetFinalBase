using Golf.dbmlClubs;
using System;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmConnexion : Form
    {
        public FrmConnexion()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string mdp = txtMdp.Text;

            

            try
            {
                if (Session.Connecter((int)nudNo.Value, mdp))
                {
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Numéro d'employé ou mot de passe incorrect.",
                        "Échec de la connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMdp.Clear();
                    txtMdp.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de joindre la base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}