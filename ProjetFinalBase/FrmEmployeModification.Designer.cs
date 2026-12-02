using System;
using System.Drawing;
using System.Windows.Forms;

namespace GolfClubs
{
    partial class FrmEmployeModification
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtMotDePasse, txtNom, txtPrenom, txtNoCivique, txtRue, txtVille, txtCourriel, txtRemarque;
        private MaskedTextBox mtbCodePostal, mtbTelephone, mtbCellulaire;
        private ComboBox cboSexe, cboProvince, cboType;
        private NumericUpDown nudAge, nudSalaire;
        private Button btnEnregistrer, btnAnnuler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtMotDePasse = new TextBox(); this.txtNom = new TextBox(); this.txtPrenom = new TextBox();
            this.txtNoCivique = new TextBox(); this.txtRue = new TextBox(); this.txtVille = new TextBox();
            this.txtCourriel = new TextBox(); this.txtRemarque = new TextBox();
            this.mtbCodePostal = new MaskedTextBox(); this.mtbTelephone = new MaskedTextBox(); this.mtbCellulaire = new MaskedTextBox();
            this.cboSexe = new ComboBox(); this.cboProvince = new ComboBox(); this.cboType = new ComboBox();
            this.nudAge = new NumericUpDown(); this.nudSalaire = new NumericUpDown();
            this.btnEnregistrer = new Button(); this.btnAnnuler = new Button();
            this.SuspendLayout();
            int xLabel = 25, xControl = 220, y = 20, h = 27, espace = 38, largeur = 430;
            AjouterLabel("Mot de passe :", xLabel, y); this.txtMotDePasse.Location = new Point(xControl, y); this.txtMotDePasse.Size = new Size(largeur, h); this.txtMotDePasse.PasswordChar = '●'; this.Controls.Add(this.txtMotDePasse); y += espace;
            AjouterLabel("Nom :", xLabel, y); this.txtNom.Location = new Point(xControl, y); this.txtNom.Size = new Size(largeur, h); this.Controls.Add(this.txtNom); y += espace;
            AjouterLabel("Prénom :", xLabel, y); this.txtPrenom.Location = new Point(xControl, y); this.txtPrenom.Size = new Size(largeur, h); this.Controls.Add(this.txtPrenom); y += espace;
            AjouterLabel("Sexe :", xLabel, y); this.cboSexe.Location = new Point(xControl, y); this.cboSexe.Size = new Size(largeur, h); this.cboSexe.DropDownStyle = ComboBoxStyle.DropDownList; this.cboSexe.Items.AddRange(new object[] { "Homme", "Femme" }); this.Controls.Add(this.cboSexe); y += espace;
            AjouterLabel("Âge :", xLabel, y); this.nudAge.Location = new Point(xControl, y); this.nudAge.Size = new Size(largeur, h); this.nudAge.Minimum = 16; this.nudAge.Maximum = 65; this.nudAge.Value = 30; this.Controls.Add(this.nudAge); y += espace;
            AjouterLabel("No civique :", xLabel, y); this.txtNoCivique.Location = new Point(xControl, y); this.txtNoCivique.Size = new Size(largeur, h); this.Controls.Add(this.txtNoCivique); y += espace;
            AjouterLabel("Rue :", xLabel, y); this.txtRue.Location = new Point(xControl, y); this.txtRue.Size = new Size(largeur, h); this.Controls.Add(this.txtRue); y += espace;
            AjouterLabel("Ville :", xLabel, y); this.txtVille.Location = new Point(xControl, y); this.txtVille.Size = new Size(largeur, h); this.Controls.Add(this.txtVille); y += espace;
            AjouterLabel("Province :", xLabel, y); this.cboProvince.Location = new Point(xControl, y); this.cboProvince.Size = new Size(largeur, h); this.cboProvince.DropDownStyle = ComboBoxStyle.DropDownList; this.Controls.Add(this.cboProvince); y += espace;
            AjouterLabel("Code postal :", xLabel, y); this.mtbCodePostal.Location = new Point(xControl, y); this.mtbCodePostal.Size = new Size(largeur, h); this.mtbCodePostal.Mask = "L0L 0L0"; this.mtbCodePostal.TextMaskFormat = MaskFormat.IncludeLiterals; this.Controls.Add(this.mtbCodePostal); y += espace;
            AjouterLabel("Téléphone :", xLabel, y); this.mtbTelephone.Location = new Point(xControl, y); this.mtbTelephone.Size = new Size(largeur, h); this.mtbTelephone.Mask = "(000)000-0000"; this.mtbTelephone.TextMaskFormat = MaskFormat.IncludeLiterals; this.Controls.Add(this.mtbTelephone); y += espace;
            AjouterLabel("Cellulaire (facultatif) :", xLabel, y); this.mtbCellulaire.Location = new Point(xControl, y); this.mtbCellulaire.Size = new Size(largeur, h); this.mtbCellulaire.Mask = "(000)000-0000"; this.mtbCellulaire.TextMaskFormat = MaskFormat.IncludeLiterals; this.Controls.Add(this.mtbCellulaire); y += espace;
            AjouterLabel("Courriel :", xLabel, y); this.txtCourriel.Location = new Point(xControl, y); this.txtCourriel.Size = new Size(largeur, h); this.Controls.Add(this.txtCourriel); y += espace;
            AjouterLabel("Salaire horaire ($) :", xLabel, y); this.nudSalaire.Location = new Point(xControl, y); this.nudSalaire.Size = new Size(largeur, h); this.nudSalaire.Minimum = 17; this.nudSalaire.Maximum = 500; this.nudSalaire.DecimalPlaces = 2; this.nudSalaire.Increment = 0.25M; this.Controls.Add(this.nudSalaire); y += espace;
            AjouterLabel("Type d'employé :", xLabel, y); this.cboType.Location = new Point(xControl, y); this.cboType.Size = new Size(largeur, h); this.cboType.DropDownStyle = ComboBoxStyle.DropDownList; this.Controls.Add(this.cboType); y += espace;
            AjouterLabel("Remarque (facultatif) :", xLabel, y); this.txtRemarque.Location = new Point(xControl, y); this.txtRemarque.Size = new Size(largeur, h); this.Controls.Add(this.txtRemarque);
            this.btnEnregistrer.Location = new Point(385, y + 55); this.btnEnregistrer.Size = new Size(125, 36); this.btnEnregistrer.Text = "Enregistrer"; this.btnEnregistrer.Click += new EventHandler(this.btnEnregistrer_Click);
            this.btnAnnuler.Location = new Point(525, y + 55); this.btnAnnuler.Size = new Size(125, 36); this.btnAnnuler.Text = "Annuler"; this.btnAnnuler.Click += new EventHandler(this.btnAnnuler_Click);
            this.Controls.Add(this.btnEnregistrer); this.Controls.Add(this.btnAnnuler);
            this.AcceptButton = this.btnEnregistrer; this.CancelButton = this.btnAnnuler;
            this.AutoScaleDimensions = new SizeF(8F, 16F); this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(690, y + 115); this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false;
            this.Name = "FrmEmployeModification"; this.StartPosition = FormStartPosition.CenterParent; this.Text = "Modifier un employé";
            this.Load += new EventHandler(this.FrmEmployeModification_Load);
            this.ResumeLayout(false);
        }

        private void AjouterLabel(string texte, int x, int y)
        {
            Label lbl = new Label(); lbl.AutoSize = true; lbl.Location = new Point(x, y + 5); lbl.Text = texte; this.Controls.Add(lbl);
        }
    }
}
