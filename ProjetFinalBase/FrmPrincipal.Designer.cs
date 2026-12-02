namespace GolfClubs
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBienvenue = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEmployes = new System.Windows.Forms.Button();
            this.btnAbonnement = new System.Windows.Forms.Button();
            this.btnReabonnement = new System.Windows.Forms.Button();
            this.btnMiseAJour = new System.Windows.Forms.Button();
            this.btnPrix = new System.Windows.Forms.Button();
            this.btnPartie = new System.Windows.Forms.Button();
            this.btnDepense = new System.Windows.Forms.Button();
            this.btnRapports = new System.Windows.Forms.Button();
            this.btnStatistiques = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBienvenue
            // 
            this.lblBienvenue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBienvenue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenue.Location = new System.Drawing.Point(0, 0);
            this.lblBienvenue.Name = "lblBienvenue";
            this.lblBienvenue.Padding = new System.Windows.Forms.Padding(15, 10, 0, 0);
            this.lblBienvenue.Size = new System.Drawing.Size(380, 60);
            this.lblBienvenue.TabIndex = 1;
            this.lblBienvenue.Text = "Bienvenue";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnEmployes);
            this.flowLayoutPanel1.Controls.Add(this.btnAbonnement);
            this.flowLayoutPanel1.Controls.Add(this.btnReabonnement);
            this.flowLayoutPanel1.Controls.Add(this.btnMiseAJour);
            this.flowLayoutPanel1.Controls.Add(this.btnPrix);
            this.flowLayoutPanel1.Controls.Add(this.btnPartie);
            this.flowLayoutPanel1.Controls.Add(this.btnDepense);
            this.flowLayoutPanel1.Controls.Add(this.btnRapports);
            this.flowLayoutPanel1.Controls.Add(this.btnStatistiques);
            this.flowLayoutPanel1.Controls.Add(this.btnDeconnexion);
            this.flowLayoutPanel1.Controls.Add(this.btnQuitter);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(30, 70, 0, 0);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(380, 620);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // btnEmployes
            // 
            this.btnEmployes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnEmployes.Name = "btnEmployes";
            this.btnEmployes.Size = new System.Drawing.Size(310, 38);
            this.btnEmployes.TabIndex = 0;
            this.btnEmployes.Text = "Gestion des employés";
            this.btnEmployes.UseVisualStyleBackColor = true;
            this.btnEmployes.Click += new System.EventHandler(this.btnEmployes_Click);
            // 
            // btnAbonnement
            // 
            this.btnAbonnement.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnAbonnement.Name = "btnAbonnement";
            this.btnAbonnement.Size = new System.Drawing.Size(310, 38);
            this.btnAbonnement.TabIndex = 1;
            this.btnAbonnement.Text = "Abonnement";
            this.btnAbonnement.UseVisualStyleBackColor = true;
            this.btnAbonnement.Click += new System.EventHandler(this.btnAbonnement_Click);
            // 
            // btnReabonnement
            // 
            this.btnReabonnement.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnReabonnement.Name = "btnReabonnement";
            this.btnReabonnement.Size = new System.Drawing.Size(310, 38);
            this.btnReabonnement.TabIndex = 2;
            this.btnReabonnement.Text = "Réabonnement";
            this.btnReabonnement.UseVisualStyleBackColor = true;
            this.btnReabonnement.Click += new System.EventHandler(this.btnReabonnement_Click);
            // 
            // btnMiseAJour
            // 
            this.btnMiseAJour.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnMiseAJour.Name = "btnMiseAJour";
            this.btnMiseAJour.Size = new System.Drawing.Size(310, 38);
            this.btnMiseAJour.TabIndex = 3;
            this.btnMiseAJour.Text = "Mise à jour des abonnés";
            this.btnMiseAJour.UseVisualStyleBackColor = true;
            this.btnMiseAJour.Click += new System.EventHandler(this.btnMiseAJour_Click);
            // 
            // btnPrix
            // 
            this.btnPrix.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnPrix.Name = "btnPrix";
            this.btnPrix.Size = new System.Drawing.Size(310, 38);
            this.btnPrix.TabIndex = 4;
            this.btnPrix.Text = "Modification des prix et dépenses";
            this.btnPrix.UseVisualStyleBackColor = true;
            this.btnPrix.Click += new System.EventHandler(this.btnPrix_Click);
            // 
            // btnPartie
            // 
            this.btnPartie.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnPartie.Name = "btnPartie";
            this.btnPartie.Size = new System.Drawing.Size(310, 38);
            this.btnPartie.TabIndex = 5;
            this.btnPartie.Text = "Inscription d\'une partie jouée";
            this.btnPartie.UseVisualStyleBackColor = true;
            this.btnPartie.Click += new System.EventHandler(this.btnPartie_Click);
            // 
            // btnDepense
            // 
            this.btnDepense.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnDepense.Name = "btnDepense";
            this.btnDepense.Size = new System.Drawing.Size(310, 38);
            this.btnDepense.TabIndex = 6;
            this.btnDepense.Text = "Inscription d\'une dépense";
            this.btnDepense.UseVisualStyleBackColor = true;
            this.btnDepense.Click += new System.EventHandler(this.btnDepense_Click);
            // 
            // btnRapports
            // 
            this.btnRapports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnRapports.Name = "btnRapports";
            this.btnRapports.Size = new System.Drawing.Size(310, 38);
            this.btnRapports.TabIndex = 7;
            this.btnRapports.Text = "Visualisation des rapports";
            this.btnRapports.UseVisualStyleBackColor = true;
            this.btnRapports.Click += new System.EventHandler(this.btnRapports_Click);
            // 
            // btnStatistiques
            // 
            this.btnStatistiques.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnStatistiques.Name = "btnStatistiques";
            this.btnStatistiques.Size = new System.Drawing.Size(310, 38);
            this.btnStatistiques.TabIndex = 8;
            this.btnStatistiques.Text = "Visualisation des statistiques";
            this.btnStatistiques.UseVisualStyleBackColor = true;
            this.btnStatistiques.Click += new System.EventHandler(this.btnStatistiques_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(310, 38);
            this.btnDeconnexion.TabIndex = 9;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(310, 38);
            this.btnQuitter.TabIndex = 10;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 620);
            this.Controls.Add(this.lblBienvenue);
            this.Controls.Add(this.flowLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion de clubs de golf";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBienvenue;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnEmployes;
        private System.Windows.Forms.Button btnAbonnement;
        private System.Windows.Forms.Button btnReabonnement;
        private System.Windows.Forms.Button btnMiseAJour;
        private System.Windows.Forms.Button btnPrix;
        private System.Windows.Forms.Button btnPartie;
        private System.Windows.Forms.Button btnDepense;
        private System.Windows.Forms.Button btnRapports;
        private System.Windows.Forms.Button btnStatistiques;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.Button btnQuitter;
    }
}
