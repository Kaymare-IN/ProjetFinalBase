
namespace GolfClubs
{
    partial class FrmInscriptionDepense
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.Label lblTypeService;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cboClient;
        private System.Windows.Forms.NumericUpDown nudMontant;
        private System.Windows.Forms.TextBox txtTypeService;
        private System.Windows.Forms.TextBox txtRemarque;
        private System.Windows.Forms.Label lblDateValeur;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblMontant = new System.Windows.Forms.Label();
            this.lblTypeService = new System.Windows.Forms.Label();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cboClient = new System.Windows.Forms.ComboBox();
            this.nudMontant = new System.Windows.Forms.NumericUpDown();
            this.txtTypeService = new System.Windows.Forms.TextBox();
            this.txtRemarque = new System.Windows.Forms.TextBox();
            this.lblDateValeur = new System.Windows.Forms.Label();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).BeginInit();
            this.SuspendLayout();

            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(30, 20);
            this.lblTitre.Text = "Inscription d'une dépense";

            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(35, 85);
            this.lblClient.Text = "Client :";

            this.cboClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClient.Location = new System.Drawing.Point(180, 82);
            this.cboClient.Size = new System.Drawing.Size(330, 24);

            this.lblMontant.AutoSize = true;
            this.lblMontant.Location = new System.Drawing.Point(35, 130);
            this.lblMontant.Text = "Montant :";

            this.nudMontant.DecimalPlaces = 2;
            this.nudMontant.Increment = 0.50M;
            this.nudMontant.Maximum = 1000M;
            this.nudMontant.Minimum = 0.01M;
            this.nudMontant.Location = new System.Drawing.Point(180, 127);
            this.nudMontant.Size = new System.Drawing.Size(150, 22);

            this.lblTypeService.AutoSize = true;
            this.lblTypeService.Location = new System.Drawing.Point(35, 175);
            this.lblTypeService.Text = "Type de service :";

            this.txtTypeService.Location = new System.Drawing.Point(180, 172);
            this.txtTypeService.Size = new System.Drawing.Size(330, 22);
            this.txtTypeService.MaxLength = 100;

            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Location = new System.Drawing.Point(35, 220);
            this.lblRemarque.Text = "Remarque :";

            this.txtRemarque.Location = new System.Drawing.Point(180, 217);
            this.txtRemarque.Size = new System.Drawing.Size(330, 70);
            this.txtRemarque.Multiline = true;
            this.txtRemarque.MaxLength = 200;

            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(35, 310);
            this.lblDate.Text = "Date :";

            this.lblDateValeur.AutoSize = true;
            this.lblDateValeur.Location = new System.Drawing.Point(180, 310);

            this.btnEnregistrer.Location = new System.Drawing.Point(180, 360);
            this.btnEnregistrer.Size = new System.Drawing.Size(150, 35);
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);

            this.btnAnnuler.Location = new System.Drawing.Point(360, 360);
            this.btnAnnuler.Size = new System.Drawing.Size(150, 35);
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            this.ClientSize = new System.Drawing.Size(550, 430);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.cboClient);
            this.Controls.Add(this.lblMontant);
            this.Controls.Add(this.nudMontant);
            this.Controls.Add(this.lblTypeService);
            this.Controls.Add(this.txtTypeService);
            this.Controls.Add(this.lblRemarque);
            this.Controls.Add(this.txtRemarque);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblDateValeur);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.btnAnnuler);

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inscription d'une dépense";
            this.Load += new System.EventHandler(this.FrmInscriptionDepense_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
