
namespace GolfClubs
{
    partial class FrmInformationDepense
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblAbonne;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.Label lblEmploye;
        private System.Windows.Forms.Label lblTotalDepenses;
        private System.Windows.Forms.Label lblObligatoires;
        private System.Windows.Forms.Label lblRestant;
        private System.Windows.Forms.Button btnFermer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblAbonne = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblMontant = new System.Windows.Forms.Label();
            this.lblService = new System.Windows.Forms.Label();
            this.lblEmploye = new System.Windows.Forms.Label();
            this.lblTotalDepenses = new System.Windows.Forms.Label();
            this.lblObligatoires = new System.Windows.Forms.Label();
            this.lblRestant = new System.Windows.Forms.Label();
            this.btnFermer = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(30, 20);
            this.lblTitre.Text = "Information sur la dépense";

            this.lblAbonne.AutoSize = true;
            this.lblAbonne.Location = new System.Drawing.Point(35, 85);

            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(35, 120);

            this.lblMontant.AutoSize = true;
            this.lblMontant.Location = new System.Drawing.Point(35, 155);

            this.lblService.AutoSize = true;
            this.lblService.Location = new System.Drawing.Point(35, 190);

            this.lblEmploye.AutoSize = true;
            this.lblEmploye.Location = new System.Drawing.Point(35, 225);

            this.lblTotalDepenses.AutoSize = true;
            this.lblTotalDepenses.Location = new System.Drawing.Point(35, 280);

            this.lblObligatoires.AutoSize = true;
            this.lblObligatoires.Location = new System.Drawing.Point(35, 315);

            this.lblRestant.AutoSize = true;
            this.lblRestant.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblRestant.Location = new System.Drawing.Point(35, 350);

            this.btnFermer.Location = new System.Drawing.Point(180, 405);
            this.btnFermer.Size = new System.Drawing.Size(150, 35);
            this.btnFermer.Text = "Fermer";
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);

            this.ClientSize = new System.Drawing.Size(520, 470);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblAbonne);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblMontant);
            this.Controls.Add(this.lblService);
            this.Controls.Add(this.lblEmploye);
            this.Controls.Add(this.lblTotalDepenses);
            this.Controls.Add(this.lblObligatoires);
            this.Controls.Add(this.lblRestant);
            this.Controls.Add(this.btnFermer);

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Information sur la dépense";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
