using System;
using System.Drawing;
using System.Windows.Forms;

namespace GolfClubs
{
    partial class FrmEmployes
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvEmployes;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnActualiser;
        private Button btnFermer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvEmployes = new DataGridView();
            this.btnAjouter = new Button();
            this.btnModifier = new Button();
            this.btnSupprimer = new Button();
            this.btnActualiser = new Button();
            this.btnFermer = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).BeginInit();
            this.SuspendLayout();
            this.dgvEmployes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvEmployes.Location = new Point(12, 12); this.dgvEmployes.Name = "dgvEmployes";
            this.dgvEmployes.Size = new Size(1060, 480); this.dgvEmployes.ReadOnly = true;
            this.dgvEmployes.AllowUserToAddRows = false; this.dgvEmployes.AllowUserToDeleteRows = false;
            this.dgvEmployes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployes.MultiSelect = false; this.dgvEmployes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.dgvEmployes.RowHeadersVisible = false;
            this.btnAjouter.Location = new Point(12, 510); this.btnAjouter.Size = new Size(125, 38); this.btnAjouter.Text = "Ajouter"; this.btnAjouter.Click += new EventHandler(this.btnAjouter_Click);
            this.btnModifier.Location = new Point(150, 510); this.btnModifier.Size = new Size(125, 38); this.btnModifier.Text = "Modifier"; this.btnModifier.Click += new EventHandler(this.btnModifier_Click);
            this.btnSupprimer.Location = new Point(288, 510); this.btnSupprimer.Size = new Size(125, 38); this.btnSupprimer.Text = "Supprimer"; this.btnSupprimer.Click += new EventHandler(this.btnSupprimer_Click);
            this.btnActualiser.Location = new Point(426, 510); this.btnActualiser.Size = new Size(125, 38); this.btnActualiser.Text = "Actualiser"; this.btnActualiser.Click += new EventHandler(this.btnActualiser_Click);
            this.btnFermer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; this.btnFermer.Location = new Point(947, 510); this.btnFermer.Size = new Size(125, 38); this.btnFermer.Text = "Fermer"; this.btnFermer.Click += new EventHandler(this.btnFermer_Click);
            this.AutoScaleDimensions = new SizeF(8F, 16F); this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1084, 565); this.MinimumSize = new Size(900, 450);
            this.Controls.Add(this.dgvEmployes); this.Controls.Add(this.btnAjouter); this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnSupprimer); this.Controls.Add(this.btnActualiser); this.Controls.Add(this.btnFermer);
            this.Name = "FrmEmployes"; this.StartPosition = FormStartPosition.CenterParent; this.Text = "Gestion des employés";
            this.Load += new EventHandler(this.FrmEmployes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).EndInit(); this.ResumeLayout(false);
        }
    }
}
