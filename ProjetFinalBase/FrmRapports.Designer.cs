using System;
using System.Drawing;
using System.Windows.Forms;

namespace GolfClubs
{
    partial class FrmRapports
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabRapports = new TabControl();
            this.tabTerrain = new TabPage();
            this.lblTerrainG = new Label();
            this.dgvTerrain = new DataGridView();
            this.lblTerrainD = new Label();
            this.dgvTerrainDetail = new DataGridView();
            this.tabAbonnement = new TabPage();
            this.lblAbonnementG = new Label();
            this.dgvAbonnement = new DataGridView();
            this.lblAbonnementD = new Label();
            this.dgvAbonnementDetail = new DataGridView();
            this.tabAnnee = new TabPage();
            this.lblAnneeG = new Label();
            this.dgvAnnee = new DataGridView();
            this.lblAnneeD = new Label();
            this.dgvAnneeDetail = new DataGridView();
            this.lblTotal = new Label();
            this.btnActualiser = new Button();
            this.btnFermer = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerrain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerrainDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnement)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnementDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnneeDetail)).BeginInit();
            this.tabRapports.SuspendLayout(); this.tabTerrain.SuspendLayout(); this.tabAbonnement.SuspendLayout(); this.tabAnnee.SuspendLayout(); this.SuspendLayout();
            // tabRapports
            this.tabRapports.Controls.Add(this.tabTerrain); this.tabRapports.Controls.Add(this.tabAbonnement); this.tabRapports.Controls.Add(this.tabAnnee);
            this.tabRapports.Location = new Point(10, 10); this.tabRapports.Name = "tabRapports"; this.tabRapports.Size = new Size(880, 555); this.tabRapports.TabIndex = 0;
            this.tabRapports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tabRapports.SelectedIndex = 0;
            // tabTerrain
            this.tabTerrain.Controls.Add(this.lblTerrainG); this.tabTerrain.Controls.Add(this.dgvTerrain); this.tabTerrain.Controls.Add(this.lblTerrainD); this.tabTerrain.Controls.Add(this.dgvTerrainDetail);
            this.tabTerrain.Location = new Point(4, 24); this.tabTerrain.Name = "tabTerrain"; this.tabTerrain.Size = new Size(872, 527); this.tabTerrain.TabIndex = 1;
            this.tabTerrain.Padding = new Padding(3);
            this.tabTerrain.Text = "Parties par terrain";
            this.tabTerrain.UseVisualStyleBackColor = true;
            // lblTerrainG
            this.lblTerrainG.Location = new Point(8, 8); this.lblTerrainG.Name = "lblTerrainG"; this.lblTerrainG.Size = new Size(850, 20); this.lblTerrainG.TabIndex = 2;
            this.lblTerrainG.AutoSize = false;
            this.lblTerrainG.Text = "Groupes : un terrain par ligne (sélectionnez une ligne pour voir ses parties)";
            this.lblTerrainG.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // dgvTerrain
            this.dgvTerrain.Location = new Point(8, 30); this.dgvTerrain.Name = "dgvTerrain"; this.dgvTerrain.Size = new Size(854, 200); this.dgvTerrain.TabIndex = 3;
            this.dgvTerrain.AllowUserToAddRows = false;
            this.dgvTerrain.AllowUserToDeleteRows = false;
            this.dgvTerrain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvTerrain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTerrain.MultiSelect = false;
            this.dgvTerrain.ReadOnly = true;
            this.dgvTerrain.RowHeadersVisible = false;
            this.dgvTerrain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTerrain.SelectionChanged += new System.EventHandler(this.dgvTerrain_SelectionChanged);
            // lblTerrainD
            this.lblTerrainD.Location = new Point(8, 240); this.lblTerrainD.Name = "lblTerrainD"; this.lblTerrainD.Size = new Size(850, 20); this.lblTerrainD.TabIndex = 4;
            this.lblTerrainD.AutoSize = false;
            this.lblTerrainD.Text = "Détail des parties du groupe sélectionné";
            this.lblTerrainD.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // dgvTerrainDetail
            this.dgvTerrainDetail.Location = new Point(8, 262); this.dgvTerrainDetail.Name = "dgvTerrainDetail"; this.dgvTerrainDetail.Size = new Size(854, 255); this.dgvTerrainDetail.TabIndex = 5;
            this.dgvTerrainDetail.AllowUserToAddRows = false;
            this.dgvTerrainDetail.AllowUserToDeleteRows = false;
            this.dgvTerrainDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvTerrainDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTerrainDetail.MultiSelect = false;
            this.dgvTerrainDetail.ReadOnly = true;
            this.dgvTerrainDetail.RowHeadersVisible = false;
            this.dgvTerrainDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabAbonnement
            this.tabAbonnement.Controls.Add(this.lblAbonnementG); this.tabAbonnement.Controls.Add(this.dgvAbonnement); this.tabAbonnement.Controls.Add(this.lblAbonnementD); this.tabAbonnement.Controls.Add(this.dgvAbonnementDetail);
            this.tabAbonnement.Location = new Point(4, 24); this.tabAbonnement.Name = "tabAbonnement"; this.tabAbonnement.Size = new Size(872, 527); this.tabAbonnement.TabIndex = 6;
            this.tabAbonnement.Padding = new Padding(3);
            this.tabAbonnement.Text = "Parties par abonnement";
            this.tabAbonnement.UseVisualStyleBackColor = true;
            // lblAbonnementG
            this.lblAbonnementG.Location = new Point(8, 8); this.lblAbonnementG.Name = "lblAbonnementG"; this.lblAbonnementG.Size = new Size(850, 20); this.lblAbonnementG.TabIndex = 7;
            this.lblAbonnementG.AutoSize = false;
            this.lblAbonnementG.Text = "Groupes : un abonné principal par ligne (sélectionnez une ligne pour voir ses parties)";
            this.lblAbonnementG.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // dgvAbonnement
            this.dgvAbonnement.Location = new Point(8, 30); this.dgvAbonnement.Name = "dgvAbonnement"; this.dgvAbonnement.Size = new Size(854, 200); this.dgvAbonnement.TabIndex = 8;
            this.dgvAbonnement.AllowUserToAddRows = false;
            this.dgvAbonnement.AllowUserToDeleteRows = false;
            this.dgvAbonnement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvAbonnement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAbonnement.MultiSelect = false;
            this.dgvAbonnement.ReadOnly = true;
            this.dgvAbonnement.RowHeadersVisible = false;
            this.dgvAbonnement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAbonnement.SelectionChanged += new System.EventHandler(this.dgvAbonnement_SelectionChanged);
            // lblAbonnementD
            this.lblAbonnementD.Location = new Point(8, 240); this.lblAbonnementD.Name = "lblAbonnementD"; this.lblAbonnementD.Size = new Size(850, 20); this.lblAbonnementD.TabIndex = 9;
            this.lblAbonnementD.AutoSize = false;
            this.lblAbonnementD.Text = "Détail des parties du groupe sélectionné";
            this.lblAbonnementD.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // dgvAbonnementDetail
            this.dgvAbonnementDetail.Location = new Point(8, 262); this.dgvAbonnementDetail.Name = "dgvAbonnementDetail"; this.dgvAbonnementDetail.Size = new Size(854, 255); this.dgvAbonnementDetail.TabIndex = 10;
            this.dgvAbonnementDetail.AllowUserToAddRows = false;
            this.dgvAbonnementDetail.AllowUserToDeleteRows = false;
            this.dgvAbonnementDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvAbonnementDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAbonnementDetail.MultiSelect = false;
            this.dgvAbonnementDetail.ReadOnly = true;
            this.dgvAbonnementDetail.RowHeadersVisible = false;
            this.dgvAbonnementDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabAnnee
            this.tabAnnee.Controls.Add(this.lblAnneeG); this.tabAnnee.Controls.Add(this.dgvAnnee); this.tabAnnee.Controls.Add(this.lblAnneeD); this.tabAnnee.Controls.Add(this.dgvAnneeDetail);
            this.tabAnnee.Location = new Point(4, 24); this.tabAnnee.Name = "tabAnnee"; this.tabAnnee.Size = new Size(872, 527); this.tabAnnee.TabIndex = 11;
            this.tabAnnee.Padding = new Padding(3);
            this.tabAnnee.Text = "Parties par année";
            this.tabAnnee.UseVisualStyleBackColor = true;
            // lblAnneeG
            this.lblAnneeG.Location = new Point(8, 8); this.lblAnneeG.Name = "lblAnneeG"; this.lblAnneeG.Size = new Size(850, 20); this.lblAnneeG.TabIndex = 12;
            this.lblAnneeG.AutoSize = false;
            this.lblAnneeG.Text = "Groupes : une année par ligne (sélectionnez une ligne pour voir ses parties)";
            this.lblAnneeG.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // dgvAnnee
            this.dgvAnnee.Location = new Point(8, 30); this.dgvAnnee.Name = "dgvAnnee"; this.dgvAnnee.Size = new Size(854, 200); this.dgvAnnee.TabIndex = 13;
            this.dgvAnnee.AllowUserToAddRows = false;
            this.dgvAnnee.AllowUserToDeleteRows = false;
            this.dgvAnnee.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvAnnee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAnnee.MultiSelect = false;
            this.dgvAnnee.ReadOnly = true;
            this.dgvAnnee.RowHeadersVisible = false;
            this.dgvAnnee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAnnee.SelectionChanged += new System.EventHandler(this.dgvAnnee_SelectionChanged);
            // lblAnneeD
            this.lblAnneeD.Location = new Point(8, 240); this.lblAnneeD.Name = "lblAnneeD"; this.lblAnneeD.Size = new Size(850, 20); this.lblAnneeD.TabIndex = 14;
            this.lblAnneeD.AutoSize = false;
            this.lblAnneeD.Text = "Détail des parties du groupe sélectionné";
            this.lblAnneeD.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // dgvAnneeDetail
            this.dgvAnneeDetail.Location = new Point(8, 262); this.dgvAnneeDetail.Name = "dgvAnneeDetail"; this.dgvAnneeDetail.Size = new Size(854, 255); this.dgvAnneeDetail.TabIndex = 15;
            this.dgvAnneeDetail.AllowUserToAddRows = false;
            this.dgvAnneeDetail.AllowUserToDeleteRows = false;
            this.dgvAnneeDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvAnneeDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAnneeDetail.MultiSelect = false;
            this.dgvAnneeDetail.ReadOnly = true;
            this.dgvAnneeDetail.RowHeadersVisible = false;
            this.dgvAnneeDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // lblTotal
            this.lblTotal.Location = new Point(10, 575); this.lblTotal.Name = "lblTotal"; this.lblTotal.Size = new Size(570, 24); this.lblTotal.TabIndex = 16;
            this.lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblTotal.AutoSize = false;
            this.lblTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            this.lblTotal.Text = "Total général";
            this.lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // btnActualiser
            this.btnActualiser.Location = new Point(600, 570); this.btnActualiser.Name = "btnActualiser"; this.btnActualiser.Size = new Size(140, 36); this.btnActualiser.TabIndex = 17;
            this.btnActualiser.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // btnFermer
            this.btnFermer.Location = new Point(750, 570); this.btnFermer.Name = "btnFermer"; this.btnFermer.Size = new Size(140, 36); this.btnFermer.TabIndex = 18;
            this.btnFermer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnFermer.DialogResult = DialogResult.Cancel;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            // FrmRapports
            this.AutoScaleDimensions = new SizeF(7F, 15F); this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnFermer; this.ClientSize = new Size(900, 620);
            this.Controls.Add(this.tabRapports); this.Controls.Add(this.lblTotal); this.Controls.Add(this.btnActualiser); this.Controls.Add(this.btnFermer);
            this.Font = new Font("Segoe UI", 9.75F); this.MinimumSize = new Size(700, 500); this.Name = "FrmRapports";
            this.StartPosition = FormStartPosition.CenterParent; this.Text = "Rapports";
            this.Load += new System.EventHandler(this.FrmRapports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerrain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerrainDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnement)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnementDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnneeDetail)).EndInit();
            this.tabRapports.ResumeLayout(false); this.tabTerrain.ResumeLayout(false); this.tabAbonnement.ResumeLayout(false); this.tabAnnee.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private TabControl tabRapports;
        private TabPage tabTerrain, tabAbonnement, tabAnnee;
        private Label lblTerrainG, lblTerrainD, lblAbonnementG, lblAbonnementD, lblAnneeG, lblAnneeD, lblTotal;
        private DataGridView dgvTerrain, dgvTerrainDetail, dgvAbonnement, dgvAbonnementDetail, dgvAnnee, dgvAnneeDetail;
        private Button btnActualiser, btnFermer;
    }
}