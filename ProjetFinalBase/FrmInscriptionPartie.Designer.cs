
namespace GolfClubs
{
    partial class FrmInscriptionPartie
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblAbonnement;
        private System.Windows.Forms.Label lblTerrain;
        private System.Windows.Forms.Label lblPointage;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.ComboBox cboTerrain;
        private System.Windows.Forms.NumericUpDown nudPointage;
        private System.Windows.Forms.TextBox txtRemarque;
        private System.Windows.Forms.Label lblDateValeur;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblAbonnement = new System.Windows.Forms.Label();
            this.lblTerrain = new System.Windows.Forms.Label();
            this.lblPointage = new System.Windows.Forms.Label();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.cboTerrain = new System.Windows.Forms.ComboBox();
            this.nudPointage = new System.Windows.Forms.NumericUpDown();
            this.txtRemarque = new System.Windows.Forms.TextBox();
            this.lblDateValeur = new System.Windows.Forms.Label();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudPointage)).BeginInit();
            this.SuspendLayout();

            // Titre
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F,
                System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(35, 20);
            this.lblTitre.Text = "Inscription d'une partie de golf";

            // Abonnement
            this.lblAbonnement.AutoSize = true;
            this.lblAbonnement.Location = new System.Drawing.Point(40, 85);
            this.lblAbonnement.Text = "Abonné principal :";

            this.cboAbonnement.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.Location = new System.Drawing.Point(180, 82);
            this.cboAbonnement.Size = new System.Drawing.Size(300, 24);

            // Terrain
            this.lblTerrain.AutoSize = true;
            this.lblTerrain.Location = new System.Drawing.Point(40, 130);
            this.lblTerrain.Text = "Terrain :";

            this.cboTerrain.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTerrain.Location = new System.Drawing.Point(180, 127);
            this.cboTerrain.Size = new System.Drawing.Size(300, 24);

            // Pointage
            this.lblPointage.AutoSize = true;
            this.lblPointage.Location = new System.Drawing.Point(40, 175);
            this.lblPointage.Text = "Pointage :";

            this.nudPointage.Location = new System.Drawing.Point(180, 172);
            this.nudPointage.Minimum = 1;
            this.nudPointage.Maximum = 200;
            this.nudPointage.Value = 72;
            this.nudPointage.Size = new System.Drawing.Size(100, 22);

            // Remarque
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Location = new System.Drawing.Point(40, 220);
            this.lblRemarque.Text = "Remarque (facultative) :";

            this.txtRemarque.Location = new System.Drawing.Point(180, 217);
            this.txtRemarque.Multiline = true;
            this.txtRemarque.Size = new System.Drawing.Size(300, 80);
            this.txtRemarque.MaxLength = 200;

            // Date
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(40, 320);
            this.lblDate.Text = "Date de la partie :";

            this.lblDateValeur.AutoSize = true;
            this.lblDateValeur.Location = new System.Drawing.Point(180, 320);

            // Bouton Enregistrer
            this.btnEnregistrer.Location = new System.Drawing.Point(180, 370);
            this.btnEnregistrer.Size = new System.Drawing.Size(140, 35);
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.Click +=
                new System.EventHandler(this.btnEnregistrer_Click);

            // Bouton Annuler
            this.btnAnnuler.Location = new System.Drawing.Point(340, 370);
            this.btnAnnuler.Size = new System.Drawing.Size(140, 35);
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click +=
                new System.EventHandler(this.btnAnnuler_Click);

            // Formulaire
            this.ClientSize = new System.Drawing.Size(530, 440);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblAbonnement);
            this.Controls.Add(this.cboAbonnement);
            this.Controls.Add(this.lblTerrain);
            this.Controls.Add(this.cboTerrain);
            this.Controls.Add(this.lblPointage);
            this.Controls.Add(this.nudPointage);
            this.Controls.Add(this.lblRemarque);
            this.Controls.Add(this.txtRemarque);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblDateValeur);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.btnAnnuler);

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inscription d'une partie";
            this.Load +=
                new System.EventHandler(this.FrmInscriptionPartie_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudPointage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
