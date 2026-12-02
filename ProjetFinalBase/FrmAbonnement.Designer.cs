using System;
using System.Drawing;
using System.Windows.Forms;

namespace GolfClubs
{
    partial class FrmAbonnement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPrincipal = new GroupBox();
            this.lblType = new Label();
            this.cboType = new ComboBox();
            this.lblNom = new Label();
            this.txtNom = new TextBox();
            this.lblPrenom = new Label();
            this.txtPrenom = new TextBox();
            this.lblSexe = new Label();
            this.cboSexe = new ComboBox();
            this.lblNaissance = new Label();
            this.dtpNaissance = new DateTimePicker();
            this.lblNoCivique = new Label();
            this.nudNoCivique = new NumericUpDown();
            this.lblRue = new Label();
            this.txtRue = new TextBox();
            this.lblVille = new Label();
            this.txtVille = new TextBox();
            this.lblProvince = new Label();
            this.cboProvince = new ComboBox();
            this.lblCP = new Label();
            this.mtbCodePostal = new MaskedTextBox();
            this.lblTel = new Label();
            this.mtbTelephone = new MaskedTextBox();
            this.lblCell = new Label();
            this.mtbCellulaire = new MaskedTextBox();
            this.lblCourriel = new Label();
            this.txtCourriel = new TextBox();
            this.lblRemarque = new Label();
            this.txtRemarque = new TextBox();
            this.grpConjoint = new GroupBox();
            this.lblCNom = new Label();
            this.txtCNom = new TextBox();
            this.lblCPrenom = new Label();
            this.txtCPrenom = new TextBox();
            this.lblCSexe = new Label();
            this.cboCSexe = new ComboBox();
            this.lblCNaissance = new Label();
            this.dtpCNaissance = new DateTimePicker();
            this.lblCRemarque = new Label();
            this.txtCRemarque = new TextBox();
            this.grpEnfants = new GroupBox();
            this.lblNbEnfants = new Label();
            this.nudEnfants = new NumericUpDown();
            this.dgvEnfants = new DataGridView();
            this.btnEnregistrer = new Button();
            this.btnFermer = new Button();
            this.colENom = new DataGridViewTextBoxColumn();
            this.colEPrenom = new DataGridViewTextBoxColumn();
            this.colESexe = new DataGridViewComboBoxColumn();
            this.colENaissance = new DataGridViewTextBoxColumn();
            this.colERemarque = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.nudNoCivique)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnfants)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnfants)).BeginInit();
            this.grpPrincipal.SuspendLayout(); this.grpConjoint.SuspendLayout(); this.grpEnfants.SuspendLayout(); this.SuspendLayout();
            // grpPrincipal
            this.grpPrincipal.Controls.Add(this.lblType); this.grpPrincipal.Controls.Add(this.cboType); this.grpPrincipal.Controls.Add(this.lblNom); this.grpPrincipal.Controls.Add(this.txtNom); this.grpPrincipal.Controls.Add(this.lblPrenom); this.grpPrincipal.Controls.Add(this.txtPrenom); this.grpPrincipal.Controls.Add(this.lblSexe); this.grpPrincipal.Controls.Add(this.cboSexe); this.grpPrincipal.Controls.Add(this.lblNaissance); this.grpPrincipal.Controls.Add(this.dtpNaissance); this.grpPrincipal.Controls.Add(this.lblNoCivique); this.grpPrincipal.Controls.Add(this.nudNoCivique); this.grpPrincipal.Controls.Add(this.lblRue); this.grpPrincipal.Controls.Add(this.txtRue); this.grpPrincipal.Controls.Add(this.lblVille); this.grpPrincipal.Controls.Add(this.txtVille); this.grpPrincipal.Controls.Add(this.lblProvince); this.grpPrincipal.Controls.Add(this.cboProvince); this.grpPrincipal.Controls.Add(this.lblCP); this.grpPrincipal.Controls.Add(this.mtbCodePostal); this.grpPrincipal.Controls.Add(this.lblTel); this.grpPrincipal.Controls.Add(this.mtbTelephone); this.grpPrincipal.Controls.Add(this.lblCell); this.grpPrincipal.Controls.Add(this.mtbCellulaire); this.grpPrincipal.Controls.Add(this.lblCourriel); this.grpPrincipal.Controls.Add(this.txtCourriel); this.grpPrincipal.Controls.Add(this.lblRemarque); this.grpPrincipal.Controls.Add(this.txtRemarque);
            this.grpPrincipal.Location = new Point(10, 10); this.grpPrincipal.Name = "grpPrincipal"; this.grpPrincipal.Size = new Size(470, 510); this.grpPrincipal.TabIndex = 0;
            this.grpPrincipal.Text = "Abonné principal";
            // lblType
            this.lblType.Location = new Point(15, 33); this.lblType.Name = "lblType"; this.lblType.Size = new Size(140, 24); this.lblType.TabIndex = 1;
            this.lblType.AutoSize = false;
            this.lblType.Text = "Type d\'abonnement :";
            this.lblType.TextAlign = ContentAlignment.MiddleLeft;
            // cboType
            this.cboType.Location = new Point(160, 30); this.cboType.Name = "cboType"; this.cboType.Size = new Size(290, 25); this.cboType.TabIndex = 2;
            this.cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboType.FormattingEnabled = true;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.cboType_SelectedIndexChanged);
            // lblNom
            this.lblNom.Location = new Point(15, 66); this.lblNom.Name = "lblNom"; this.lblNom.Size = new Size(140, 24); this.lblNom.TabIndex = 3;
            this.lblNom.AutoSize = false;
            this.lblNom.Text = "Nom :";
            this.lblNom.TextAlign = ContentAlignment.MiddleLeft;
            // txtNom
            this.txtNom.Location = new Point(160, 63); this.txtNom.Name = "txtNom"; this.txtNom.Size = new Size(290, 25); this.txtNom.TabIndex = 4;
            this.txtNom.MaxLength = 40;
            this.txtNom.Leave += new System.EventHandler(this.txtNom_Leave);
            // lblPrenom
            this.lblPrenom.Location = new Point(15, 99); this.lblPrenom.Name = "lblPrenom"; this.lblPrenom.Size = new Size(140, 24); this.lblPrenom.TabIndex = 5;
            this.lblPrenom.AutoSize = false;
            this.lblPrenom.Text = "Prénom :";
            this.lblPrenom.TextAlign = ContentAlignment.MiddleLeft;
            // txtPrenom
            this.txtPrenom.Location = new Point(160, 96); this.txtPrenom.Name = "txtPrenom"; this.txtPrenom.Size = new Size(290, 25); this.txtPrenom.TabIndex = 6;
            this.txtPrenom.MaxLength = 50;
            // lblSexe
            this.lblSexe.Location = new Point(15, 132); this.lblSexe.Name = "lblSexe"; this.lblSexe.Size = new Size(140, 24); this.lblSexe.TabIndex = 7;
            this.lblSexe.AutoSize = false;
            this.lblSexe.Text = "Sexe :";
            this.lblSexe.TextAlign = ContentAlignment.MiddleLeft;
            // cboSexe
            this.cboSexe.Location = new Point(160, 129); this.cboSexe.Name = "cboSexe"; this.cboSexe.Size = new Size(290, 25); this.cboSexe.TabIndex = 8;
            this.cboSexe.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboSexe.FormattingEnabled = true;
            this.cboSexe.Items.AddRange(new object[] { "Homme", "Femme" });
            // lblNaissance
            this.lblNaissance.Location = new Point(15, 165); this.lblNaissance.Name = "lblNaissance"; this.lblNaissance.Size = new Size(140, 24); this.lblNaissance.TabIndex = 9;
            this.lblNaissance.AutoSize = false;
            this.lblNaissance.Text = "Date de naissance :";
            this.lblNaissance.TextAlign = ContentAlignment.MiddleLeft;
            // dtpNaissance
            this.dtpNaissance.Location = new Point(160, 162); this.dtpNaissance.Name = "dtpNaissance"; this.dtpNaissance.Size = new Size(290, 25); this.dtpNaissance.TabIndex = 10;
            this.dtpNaissance.Format = DateTimePickerFormat.Short;
            // lblNoCivique
            this.lblNoCivique.Location = new Point(15, 198); this.lblNoCivique.Name = "lblNoCivique"; this.lblNoCivique.Size = new Size(140, 24); this.lblNoCivique.TabIndex = 11;
            this.lblNoCivique.AutoSize = false;
            this.lblNoCivique.Text = "No civique :";
            this.lblNoCivique.TextAlign = ContentAlignment.MiddleLeft;
            // nudNoCivique
            this.nudNoCivique.Location = new Point(160, 195); this.nudNoCivique.Name = "nudNoCivique"; this.nudNoCivique.Size = new Size(120, 25); this.nudNoCivique.TabIndex = 12;
            this.nudNoCivique.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.nudNoCivique.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNoCivique.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // lblRue
            this.lblRue.Location = new Point(15, 231); this.lblRue.Name = "lblRue"; this.lblRue.Size = new Size(140, 24); this.lblRue.TabIndex = 13;
            this.lblRue.AutoSize = false;
            this.lblRue.Text = "Rue :";
            this.lblRue.TextAlign = ContentAlignment.MiddleLeft;
            // txtRue
            this.txtRue.Location = new Point(160, 228); this.txtRue.Name = "txtRue"; this.txtRue.Size = new Size(290, 25); this.txtRue.TabIndex = 14;
            this.txtRue.MaxLength = 80;
            // lblVille
            this.lblVille.Location = new Point(15, 264); this.lblVille.Name = "lblVille"; this.lblVille.Size = new Size(140, 24); this.lblVille.TabIndex = 15;
            this.lblVille.AutoSize = false;
            this.lblVille.Text = "Ville :";
            this.lblVille.TextAlign = ContentAlignment.MiddleLeft;
            // txtVille
            this.txtVille.Location = new Point(160, 261); this.txtVille.Name = "txtVille"; this.txtVille.Size = new Size(290, 25); this.txtVille.TabIndex = 16;
            this.txtVille.MaxLength = 60;
            // lblProvince
            this.lblProvince.Location = new Point(15, 297); this.lblProvince.Name = "lblProvince"; this.lblProvince.Size = new Size(140, 24); this.lblProvince.TabIndex = 17;
            this.lblProvince.AutoSize = false;
            this.lblProvince.Text = "Province :";
            this.lblProvince.TextAlign = ContentAlignment.MiddleLeft;
            // cboProvince
            this.cboProvince.Location = new Point(160, 294); this.cboProvince.Name = "cboProvince"; this.cboProvince.Size = new Size(290, 25); this.cboProvince.TabIndex = 18;
            this.cboProvince.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProvince.FormattingEnabled = true;
            // lblCP
            this.lblCP.Location = new Point(15, 330); this.lblCP.Name = "lblCP"; this.lblCP.Size = new Size(140, 24); this.lblCP.TabIndex = 19;
            this.lblCP.AutoSize = false;
            this.lblCP.Text = "Code postal :";
            this.lblCP.TextAlign = ContentAlignment.MiddleLeft;
            // mtbCodePostal
            this.mtbCodePostal.Location = new Point(160, 327); this.mtbCodePostal.Name = "mtbCodePostal"; this.mtbCodePostal.Size = new Size(120, 25); this.mtbCodePostal.TabIndex = 20;
            this.mtbCodePostal.Mask = ">L0L 0L0";
            this.mtbCodePostal.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // lblTel
            this.lblTel.Location = new Point(15, 363); this.lblTel.Name = "lblTel"; this.lblTel.Size = new Size(140, 24); this.lblTel.TabIndex = 21;
            this.lblTel.AutoSize = false;
            this.lblTel.Text = "Téléphone :";
            this.lblTel.TextAlign = ContentAlignment.MiddleLeft;
            // mtbTelephone
            this.mtbTelephone.Location = new Point(160, 360); this.mtbTelephone.Name = "mtbTelephone"; this.mtbTelephone.Size = new Size(150, 25); this.mtbTelephone.TabIndex = 22;
            this.mtbTelephone.Mask = "(000) 000-0000";
            this.mtbTelephone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // lblCell
            this.lblCell.Location = new Point(15, 396); this.lblCell.Name = "lblCell"; this.lblCell.Size = new Size(140, 24); this.lblCell.TabIndex = 23;
            this.lblCell.AutoSize = false;
            this.lblCell.Text = "Cellulaire (facultatif) :";
            this.lblCell.TextAlign = ContentAlignment.MiddleLeft;
            // mtbCellulaire
            this.mtbCellulaire.Location = new Point(160, 393); this.mtbCellulaire.Name = "mtbCellulaire"; this.mtbCellulaire.Size = new Size(150, 25); this.mtbCellulaire.TabIndex = 24;
            this.mtbCellulaire.Mask = "(000) 000-0000";
            this.mtbCellulaire.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // lblCourriel
            this.lblCourriel.Location = new Point(15, 429); this.lblCourriel.Name = "lblCourriel"; this.lblCourriel.Size = new Size(140, 24); this.lblCourriel.TabIndex = 25;
            this.lblCourriel.AutoSize = false;
            this.lblCourriel.Text = "Courriel :";
            this.lblCourriel.TextAlign = ContentAlignment.MiddleLeft;
            // txtCourriel
            this.txtCourriel.Location = new Point(160, 426); this.txtCourriel.Name = "txtCourriel"; this.txtCourriel.Size = new Size(290, 25); this.txtCourriel.TabIndex = 26;
            this.txtCourriel.MaxLength = 100;
            // lblRemarque
            this.lblRemarque.Location = new Point(15, 462); this.lblRemarque.Name = "lblRemarque"; this.lblRemarque.Size = new Size(140, 24); this.lblRemarque.TabIndex = 27;
            this.lblRemarque.AutoSize = false;
            this.lblRemarque.Text = "Remarque :";
            this.lblRemarque.TextAlign = ContentAlignment.MiddleLeft;
            // txtRemarque
            this.txtRemarque.Location = new Point(160, 459); this.txtRemarque.Name = "txtRemarque"; this.txtRemarque.Size = new Size(290, 25); this.txtRemarque.TabIndex = 28;
            this.txtRemarque.MaxLength = 200;
            // grpConjoint
            this.grpConjoint.Controls.Add(this.lblCNom); this.grpConjoint.Controls.Add(this.txtCNom); this.grpConjoint.Controls.Add(this.lblCPrenom); this.grpConjoint.Controls.Add(this.txtCPrenom); this.grpConjoint.Controls.Add(this.lblCSexe); this.grpConjoint.Controls.Add(this.cboCSexe); this.grpConjoint.Controls.Add(this.lblCNaissance); this.grpConjoint.Controls.Add(this.dtpCNaissance); this.grpConjoint.Controls.Add(this.lblCRemarque); this.grpConjoint.Controls.Add(this.txtCRemarque);
            this.grpConjoint.Location = new Point(490, 10); this.grpConjoint.Name = "grpConjoint"; this.grpConjoint.Size = new Size(480, 205); this.grpConjoint.TabIndex = 29;
            this.grpConjoint.Text = "Conjoint(e)";
            // lblCNom
            this.lblCNom.Location = new Point(15, 33); this.lblCNom.Name = "lblCNom"; this.lblCNom.Size = new Size(140, 24); this.lblCNom.TabIndex = 30;
            this.lblCNom.AutoSize = false;
            this.lblCNom.Text = "Nom :";
            this.lblCNom.TextAlign = ContentAlignment.MiddleLeft;
            // txtCNom
            this.txtCNom.Location = new Point(160, 30); this.txtCNom.Name = "txtCNom"; this.txtCNom.Size = new Size(300, 25); this.txtCNom.TabIndex = 31;
            this.txtCNom.MaxLength = 50;
            // lblCPrenom
            this.lblCPrenom.Location = new Point(15, 66); this.lblCPrenom.Name = "lblCPrenom"; this.lblCPrenom.Size = new Size(140, 24); this.lblCPrenom.TabIndex = 32;
            this.lblCPrenom.AutoSize = false;
            this.lblCPrenom.Text = "Prénom :";
            this.lblCPrenom.TextAlign = ContentAlignment.MiddleLeft;
            // txtCPrenom
            this.txtCPrenom.Location = new Point(160, 63); this.txtCPrenom.Name = "txtCPrenom"; this.txtCPrenom.Size = new Size(300, 25); this.txtCPrenom.TabIndex = 33;
            this.txtCPrenom.MaxLength = 50;
            // lblCSexe
            this.lblCSexe.Location = new Point(15, 99); this.lblCSexe.Name = "lblCSexe"; this.lblCSexe.Size = new Size(140, 24); this.lblCSexe.TabIndex = 34;
            this.lblCSexe.AutoSize = false;
            this.lblCSexe.Text = "Sexe :";
            this.lblCSexe.TextAlign = ContentAlignment.MiddleLeft;
            // cboCSexe
            this.cboCSexe.Location = new Point(160, 96); this.cboCSexe.Name = "cboCSexe"; this.cboCSexe.Size = new Size(300, 25); this.cboCSexe.TabIndex = 35;
            this.cboCSexe.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCSexe.FormattingEnabled = true;
            this.cboCSexe.Items.AddRange(new object[] { "Homme", "Femme" });
            // lblCNaissance
            this.lblCNaissance.Location = new Point(15, 132); this.lblCNaissance.Name = "lblCNaissance"; this.lblCNaissance.Size = new Size(140, 24); this.lblCNaissance.TabIndex = 36;
            this.lblCNaissance.AutoSize = false;
            this.lblCNaissance.Text = "Date de naissance :";
            this.lblCNaissance.TextAlign = ContentAlignment.MiddleLeft;
            // dtpCNaissance
            this.dtpCNaissance.Location = new Point(160, 129); this.dtpCNaissance.Name = "dtpCNaissance"; this.dtpCNaissance.Size = new Size(300, 25); this.dtpCNaissance.TabIndex = 37;
            this.dtpCNaissance.Format = DateTimePickerFormat.Short;
            // lblCRemarque
            this.lblCRemarque.Location = new Point(15, 165); this.lblCRemarque.Name = "lblCRemarque"; this.lblCRemarque.Size = new Size(140, 24); this.lblCRemarque.TabIndex = 38;
            this.lblCRemarque.AutoSize = false;
            this.lblCRemarque.Text = "Remarque :";
            this.lblCRemarque.TextAlign = ContentAlignment.MiddleLeft;
            // txtCRemarque
            this.txtCRemarque.Location = new Point(160, 162); this.txtCRemarque.Name = "txtCRemarque"; this.txtCRemarque.Size = new Size(300, 25); this.txtCRemarque.TabIndex = 39;
            this.txtCRemarque.MaxLength = 200;
            // grpEnfants
            this.grpEnfants.Controls.Add(this.lblNbEnfants); this.grpEnfants.Controls.Add(this.nudEnfants); this.grpEnfants.Controls.Add(this.dgvEnfants);
            this.grpEnfants.Location = new Point(490, 225); this.grpEnfants.Name = "grpEnfants"; this.grpEnfants.Size = new Size(480, 295); this.grpEnfants.TabIndex = 40;
            this.grpEnfants.Text = "Enfants";
            // lblNbEnfants
            this.lblNbEnfants.Location = new Point(15, 30); this.lblNbEnfants.Name = "lblNbEnfants"; this.lblNbEnfants.Size = new Size(140, 24); this.lblNbEnfants.TabIndex = 41;
            this.lblNbEnfants.AutoSize = false;
            this.lblNbEnfants.Text = "Nombre d\'enfants :";
            this.lblNbEnfants.TextAlign = ContentAlignment.MiddleLeft;
            // nudEnfants
            this.nudEnfants.Location = new Point(160, 27); this.nudEnfants.Name = "nudEnfants"; this.nudEnfants.Size = new Size(80, 25); this.nudEnfants.TabIndex = 42;
            this.nudEnfants.Maximum = new decimal(new int[] { 9, 0, 0, 0 });
            this.nudEnfants.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudEnfants.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudEnfants.ValueChanged += new System.EventHandler(this.nudEnfants_ValueChanged);
            // dgvEnfants
            this.dgvEnfants.Location = new Point(15, 65); this.dgvEnfants.Name = "dgvEnfants"; this.dgvEnfants.Size = new Size(450, 215); this.dgvEnfants.TabIndex = 43;
            this.dgvEnfants.AllowUserToAddRows = false;
            this.dgvEnfants.AllowUserToDeleteRows = false;
            this.dgvEnfants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnfants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnfants.Columns.AddRange(new DataGridViewColumn[] { this.colENom, this.colEPrenom, this.colESexe, this.colENaissance, this.colERemarque });
            this.dgvEnfants.RowHeadersVisible = false;
            // btnEnregistrer
            this.btnEnregistrer.Location = new Point(700, 530); this.btnEnregistrer.Name = "btnEnregistrer"; this.btnEnregistrer.Size = new Size(170, 45); this.btnEnregistrer.TabIndex = 44;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // btnFermer
            this.btnFermer.Location = new Point(880, 530); this.btnFermer.Name = "btnFermer"; this.btnFermer.Size = new Size(95, 45); this.btnFermer.TabIndex = 45;
            this.btnFermer.DialogResult = DialogResult.Cancel;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            // colENom
            this.colENom.HeaderText = "Nom"; this.colENom.Name = "colENom";
            // colEPrenom
            this.colEPrenom.HeaderText = "Prénom"; this.colEPrenom.Name = "colEPrenom";
            // colESexe
            this.colESexe.HeaderText = "Sexe"; this.colESexe.Name = "colESexe"; this.colESexe.Items.AddRange(new object[] { "Homme", "Femme" });
            // colENaissance
            this.colENaissance.HeaderText = "Naissance (aaaa-mm-jj)"; this.colENaissance.Name = "colENaissance";
            // colERemarque
            this.colERemarque.HeaderText = "Remarque"; this.colERemarque.Name = "colERemarque";
            // FrmAbonnement
            this.AutoScaleDimensions = new SizeF(7F, 15F); this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnFermer; this.ClientSize = new Size(985, 590);
            this.Controls.Add(this.grpPrincipal); this.Controls.Add(this.grpConjoint); this.Controls.Add(this.grpEnfants); this.Controls.Add(this.btnEnregistrer); this.Controls.Add(this.btnFermer);
            this.Font = new Font("Segoe UI", 9.75F); this.MaximizeBox = false; this.Name = "FrmAbonnement";
            this.StartPosition = FormStartPosition.CenterParent; this.Text = "Abonnement";
            this.Load += new EventHandler(this.FrmAbonnement_Load);
            this.grpPrincipal.ResumeLayout(false); this.grpPrincipal.PerformLayout();
            this.grpConjoint.ResumeLayout(false); this.grpConjoint.PerformLayout();
            this.grpEnfants.ResumeLayout(false); this.grpEnfants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNoCivique)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnfants)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnfants)).EndInit();
            this.ResumeLayout(false);
        }

        private GroupBox grpPrincipal, grpConjoint, grpEnfants;
        private Label lblType, lblNom, lblPrenom, lblSexe, lblNaissance, lblNoCivique, lblRue, lblVille, lblProvince, lblCP, lblTel, lblCell, lblCourriel, lblRemarque, lblCNom, lblCPrenom, lblCSexe, lblCNaissance, lblCRemarque, lblNbEnfants;
        private ComboBox cboType, cboSexe, cboProvince, cboCSexe;
        private TextBox txtNom, txtPrenom, txtRue, txtVille, txtCourriel, txtRemarque, txtCNom, txtCPrenom, txtCRemarque;
        private DateTimePicker dtpNaissance, dtpCNaissance;
        private NumericUpDown nudNoCivique, nudEnfants;
        private MaskedTextBox mtbCodePostal, mtbTelephone, mtbCellulaire;
        private DataGridView dgvEnfants;
        private Button btnEnregistrer, btnFermer;
        private DataGridViewTextBoxColumn colENom, colEPrenom, colENaissance, colERemarque;
        private DataGridViewComboBoxColumn colESexe;
    }
}