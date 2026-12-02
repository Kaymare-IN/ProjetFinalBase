namespace GolfClubs
{
    partial class FrmReabonnement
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
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblAbonne = new System.Windows.Forms.Label();
            this.cboAbonne = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.txtRemarque = new System.Windows.Forms.TextBox();
            this.btnReabonner = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = false;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(420, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Réabonnement";
            // 
            // lblAbonne
            // 
            this.lblAbonne.AutoSize = false;
            this.lblAbonne.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAbonne.Location = new System.Drawing.Point(20, 70);
            this.lblAbonne.Name = "lblAbonne";
            this.lblAbonne.Size = new System.Drawing.Size(420, 24);
            this.lblAbonne.TabIndex = 1;
            this.lblAbonne.Text = "Abonnement à renouveler :";
            // 
            // cboAbonne
            // 
            this.cboAbonne.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonne.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAbonne.FormattingEnabled = true;
            this.cboAbonne.Location = new System.Drawing.Point(20, 97);
            this.cboAbonne.Name = "cboAbonne";
            this.cboAbonne.Size = new System.Drawing.Size(420, 25);
            this.cboAbonne.TabIndex = 2;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = false;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(20, 135);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(420, 24);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Date du renouvellement :";
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = false;
            this.lblRemarque.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarque.Location = new System.Drawing.Point(20, 170);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(420, 24);
            this.lblRemarque.TabIndex = 4;
            this.lblRemarque.Text = "Remarque (facultatif) :";
            // 
            // txtRemarque
            // 
            this.txtRemarque.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarque.Location = new System.Drawing.Point(20, 197);
            this.txtRemarque.MaxLength = 200;
            this.txtRemarque.Multiline = true;
            this.txtRemarque.Name = "txtRemarque";
            this.txtRemarque.Size = new System.Drawing.Size(420, 60);
            this.txtRemarque.TabIndex = 5;
            // 
            // btnReabonner
            // 
            this.btnReabonner.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReabonner.Location = new System.Drawing.Point(200, 275);
            this.btnReabonner.Name = "btnReabonner";
            this.btnReabonner.Size = new System.Drawing.Size(140, 40);
            this.btnReabonner.TabIndex = 6;
            this.btnReabonner.Text = "Renouveler";
            this.btnReabonner.UseVisualStyleBackColor = true;
            this.btnReabonner.Click += new System.EventHandler(this.btnReabonner_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFermer.Location = new System.Drawing.Point(350, 275);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(90, 40);
            this.btnFermer.TabIndex = 7;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            // 
            // FrmReabonnement
            // 
            this.AcceptButton = this.btnReabonner;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnFermer;
            this.ClientSize = new System.Drawing.Size(460, 335);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnReabonner);
            this.Controls.Add(this.txtRemarque);
            this.Controls.Add(this.lblRemarque);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cboAbonne);
            this.Controls.Add(this.lblAbonne);
            this.Controls.Add(this.lblTitre);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReabonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Réabonnement";
            this.Load += new System.EventHandler(this.FrmReabonnement_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblAbonne;
        private System.Windows.Forms.ComboBox cboAbonne;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.TextBox txtRemarque;
        private System.Windows.Forms.Button btnReabonner;
        private System.Windows.Forms.Button btnFermer;
    }
}