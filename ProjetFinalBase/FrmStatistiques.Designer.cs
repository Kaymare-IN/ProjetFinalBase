using System;
using System.Drawing;
using System.Windows.Forms;

namespace GolfClubs
{
    partial class FrmStatistiques
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabStats = new TabControl();
            this.tabAbonAnnee = new TabPage();
            this.dgvAbonAnnee = new DataGridView();
            this.tabAbonMois = new TabPage();
            this.dgvAbonMois = new DataGridView();
            this.tabPartiesAnnee = new TabPage();
            this.dgvPartiesAnnee = new DataGridView();
            this.tabPartiesMois = new TabPage();
            this.dgvPartiesMois = new DataGridView();
            this.tabDepAnnee = new TabPage();
            this.dgvDepAnnee = new DataGridView();
            this.tabDepMois = new TabPage();
            this.dgvDepMois = new DataGridView();
            this.btnActualiser = new Button();
            this.btnFermer = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonMois)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartiesAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartiesMois)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepMois)).BeginInit();
            this.tabStats.SuspendLayout(); this.tabAbonAnnee.SuspendLayout(); this.tabAbonMois.SuspendLayout(); this.tabPartiesAnnee.SuspendLayout(); this.tabPartiesMois.SuspendLayout(); this.tabDepAnnee.SuspendLayout(); this.tabDepMois.SuspendLayout(); this.SuspendLayout();
            // tabStats
            this.tabStats.Controls.Add(this.tabAbonAnnee); this.tabStats.Controls.Add(this.tabAbonMois); this.tabStats.Controls.Add(this.tabPartiesAnnee); this.tabStats.Controls.Add(this.tabPartiesMois); this.tabStats.Controls.Add(this.tabDepAnnee); this.tabStats.Controls.Add(this.tabDepMois);
            this.tabStats.Location = new Point(10, 10); this.tabStats.Name = "tabStats"; this.tabStats.Size = new Size(980, 555); this.tabStats.TabIndex = 0;
            this.tabStats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tabStats.SelectedIndex = 0;
            // tabAbonAnnee
            this.tabAbonAnnee.Controls.Add(this.dgvAbonAnnee);
            this.tabAbonAnnee.Location = new Point(4, 24); this.tabAbonAnnee.Name = "tabAbonAnnee"; this.tabAbonAnnee.Size = new Size(972, 527); this.tabAbonAnnee.TabIndex = 1;
            this.tabAbonAnnee.Padding = new Padding(3);
            this.tabAbonAnnee.Text = "Abonnements par année";
            this.tabAbonAnnee.UseVisualStyleBackColor = true;
            // dgvAbonAnnee
            this.dgvAbonAnnee.Location = new Point(3, 3); this.dgvAbonAnnee.Name = "dgvAbonAnnee"; this.dgvAbonAnnee.Size = new Size(966, 521); this.dgvAbonAnnee.TabIndex = 2;
            this.dgvAbonAnnee.AllowUserToAddRows = false;
            this.dgvAbonAnnee.AllowUserToDeleteRows = false;
            this.dgvAbonAnnee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAbonAnnee.Dock = DockStyle.Fill;
            this.dgvAbonAnnee.ReadOnly = true;
            this.dgvAbonAnnee.RowHeadersVisible = false;
            this.dgvAbonAnnee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabAbonMois
            this.tabAbonMois.Controls.Add(this.dgvAbonMois);
            this.tabAbonMois.Location = new Point(4, 24); this.tabAbonMois.Name = "tabAbonMois"; this.tabAbonMois.Size = new Size(972, 527); this.tabAbonMois.TabIndex = 3;
            this.tabAbonMois.Padding = new Padding(3);
            this.tabAbonMois.Text = "Abonnements par mois";
            this.tabAbonMois.UseVisualStyleBackColor = true;
            // dgvAbonMois
            this.dgvAbonMois.Location = new Point(3, 3); this.dgvAbonMois.Name = "dgvAbonMois"; this.dgvAbonMois.Size = new Size(966, 521); this.dgvAbonMois.TabIndex = 4;
            this.dgvAbonMois.AllowUserToAddRows = false;
            this.dgvAbonMois.AllowUserToDeleteRows = false;
            this.dgvAbonMois.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAbonMois.Dock = DockStyle.Fill;
            this.dgvAbonMois.ReadOnly = true;
            this.dgvAbonMois.RowHeadersVisible = false;
            this.dgvAbonMois.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabPartiesAnnee
            this.tabPartiesAnnee.Controls.Add(this.dgvPartiesAnnee);
            this.tabPartiesAnnee.Location = new Point(4, 24); this.tabPartiesAnnee.Name = "tabPartiesAnnee"; this.tabPartiesAnnee.Size = new Size(972, 527); this.tabPartiesAnnee.TabIndex = 5;
            this.tabPartiesAnnee.Padding = new Padding(3);
            this.tabPartiesAnnee.Text = "Parties par année";
            this.tabPartiesAnnee.UseVisualStyleBackColor = true;
            // dgvPartiesAnnee
            this.dgvPartiesAnnee.Location = new Point(3, 3); this.dgvPartiesAnnee.Name = "dgvPartiesAnnee"; this.dgvPartiesAnnee.Size = new Size(966, 521); this.dgvPartiesAnnee.TabIndex = 6;
            this.dgvPartiesAnnee.AllowUserToAddRows = false;
            this.dgvPartiesAnnee.AllowUserToDeleteRows = false;
            this.dgvPartiesAnnee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPartiesAnnee.Dock = DockStyle.Fill;
            this.dgvPartiesAnnee.ReadOnly = true;
            this.dgvPartiesAnnee.RowHeadersVisible = false;
            this.dgvPartiesAnnee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabPartiesMois
            this.tabPartiesMois.Controls.Add(this.dgvPartiesMois);
            this.tabPartiesMois.Location = new Point(4, 24); this.tabPartiesMois.Name = "tabPartiesMois"; this.tabPartiesMois.Size = new Size(972, 527); this.tabPartiesMois.TabIndex = 7;
            this.tabPartiesMois.Padding = new Padding(3);
            this.tabPartiesMois.Text = "Parties par mois";
            this.tabPartiesMois.UseVisualStyleBackColor = true;
            // dgvPartiesMois
            this.dgvPartiesMois.Location = new Point(3, 3); this.dgvPartiesMois.Name = "dgvPartiesMois"; this.dgvPartiesMois.Size = new Size(966, 521); this.dgvPartiesMois.TabIndex = 8;
            this.dgvPartiesMois.AllowUserToAddRows = false;
            this.dgvPartiesMois.AllowUserToDeleteRows = false;
            this.dgvPartiesMois.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPartiesMois.Dock = DockStyle.Fill;
            this.dgvPartiesMois.ReadOnly = true;
            this.dgvPartiesMois.RowHeadersVisible = false;
            this.dgvPartiesMois.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabDepAnnee
            this.tabDepAnnee.Controls.Add(this.dgvDepAnnee);
            this.tabDepAnnee.Location = new Point(4, 24); this.tabDepAnnee.Name = "tabDepAnnee"; this.tabDepAnnee.Size = new Size(972, 527); this.tabDepAnnee.TabIndex = 9;
            this.tabDepAnnee.Padding = new Padding(3);
            this.tabDepAnnee.Text = "Dépenses par année";
            this.tabDepAnnee.UseVisualStyleBackColor = true;
            // dgvDepAnnee
            this.dgvDepAnnee.Location = new Point(3, 3); this.dgvDepAnnee.Name = "dgvDepAnnee"; this.dgvDepAnnee.Size = new Size(966, 521); this.dgvDepAnnee.TabIndex = 10;
            this.dgvDepAnnee.AllowUserToAddRows = false;
            this.dgvDepAnnee.AllowUserToDeleteRows = false;
            this.dgvDepAnnee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDepAnnee.Dock = DockStyle.Fill;
            this.dgvDepAnnee.ReadOnly = true;
            this.dgvDepAnnee.RowHeadersVisible = false;
            this.dgvDepAnnee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // tabDepMois
            this.tabDepMois.Controls.Add(this.dgvDepMois);
            this.tabDepMois.Location = new Point(4, 24); this.tabDepMois.Name = "tabDepMois"; this.tabDepMois.Size = new Size(972, 527); this.tabDepMois.TabIndex = 11;
            this.tabDepMois.Padding = new Padding(3);
            this.tabDepMois.Text = "Dépenses par mois";
            this.tabDepMois.UseVisualStyleBackColor = true;
            // dgvDepMois
            this.dgvDepMois.Location = new Point(3, 3); this.dgvDepMois.Name = "dgvDepMois"; this.dgvDepMois.Size = new Size(966, 521); this.dgvDepMois.TabIndex = 12;
            this.dgvDepMois.AllowUserToAddRows = false;
            this.dgvDepMois.AllowUserToDeleteRows = false;
            this.dgvDepMois.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDepMois.Dock = DockStyle.Fill;
            this.dgvDepMois.ReadOnly = true;
            this.dgvDepMois.RowHeadersVisible = false;
            this.dgvDepMois.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // btnActualiser
            this.btnActualiser.Location = new Point(700, 570); this.btnActualiser.Name = "btnActualiser"; this.btnActualiser.Size = new Size(140, 36); this.btnActualiser.TabIndex = 13;
            this.btnActualiser.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // btnFermer
            this.btnFermer.Location = new Point(850, 570); this.btnFermer.Name = "btnFermer"; this.btnFermer.Size = new Size(140, 36); this.btnFermer.TabIndex = 14;
            this.btnFermer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnFermer.DialogResult = DialogResult.Cancel;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            // FrmStatistiques
            this.AutoScaleDimensions = new SizeF(7F, 15F); this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnFermer; this.ClientSize = new Size(1000, 620);
            this.Controls.Add(this.tabStats); this.Controls.Add(this.btnActualiser); this.Controls.Add(this.btnFermer);
            this.Font = new Font("Segoe UI", 9.75F); this.MinimumSize = new Size(700, 450); this.Name = "FrmStatistiques";
            this.StartPosition = FormStartPosition.CenterParent; this.Text = "Statistiques";
            this.Load += new System.EventHandler(this.FrmStatistiques_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonMois)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartiesAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartiesMois)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepMois)).EndInit();
            this.tabStats.ResumeLayout(false); this.tabAbonAnnee.ResumeLayout(false); this.tabAbonMois.ResumeLayout(false); this.tabPartiesAnnee.ResumeLayout(false); this.tabPartiesMois.ResumeLayout(false); this.tabDepAnnee.ResumeLayout(false); this.tabDepMois.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private TabControl tabStats;
        private TabPage tabAbonAnnee, tabAbonMois, tabPartiesAnnee, tabPartiesMois, tabDepAnnee, tabDepMois;
        private DataGridView dgvAbonAnnee, dgvAbonMois, dgvPartiesAnnee, dgvPartiesMois, dgvDepAnnee, dgvDepMois;
        private Button btnActualiser, btnFermer;
    }
}