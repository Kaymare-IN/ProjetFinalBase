using Golf.dbmlClubs;
using System;
using System.Windows.Forms;

namespace GolfClubs
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool continuer = true;
            while (continuer)
            {
                using (FrmConnexion connexion = new FrmConnexion())
                {
                    if (connexion.ShowDialog() != DialogResult.OK)
                        return;   
                }

                using (FrmPrincipal menu = new FrmPrincipal())
                {
                    menu.ShowDialog();
                    continuer = menu.Deconnexion;   
                }

                Session.Deconnecter();
            }
        }
    }
}