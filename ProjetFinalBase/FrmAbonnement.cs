using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Data;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;



namespace GolfClubs
{
    public partial class FrmAbonnement : Form
    {
        private GolfDataContext db = new GolfDataContext();
        private int typeNo = 0;   // numéro du type d'abonnement 

        public FrmAbonnement()
        {
            InitializeComponent();
        }

        private void FrmAbonnement_Load(object sender, EventArgs e)
        {
            DateTime min = new DateTime(1900, 1, 1);
            dtpNaissance.MinDate = min;
            dtpNaissance.MaxDate = DateTime.Today;
            dtpNaissance.Value = DateTime.Today.AddYears(-30);
            dtpCNaissance.MinDate = min;
            dtpCNaissance.MaxDate = DateTime.Today;
            dtpCNaissance.Value = DateTime.Today.AddYears(-30);

            cboProvince.DisplayMember = "Nom";
            cboProvince.ValueMember = "Id";
            cboProvince.DataSource = db.Provinces.OrderBy(p => p.Nom).ToList();
            cboProvince.SelectedValue = "QC";

            cboType.DisplayMember = "Description";
            cboType.ValueMember = "No";
            cboType.DataSource = db.TypesAbonnement.OrderBy(t => t.No).ToList();
            AppliquerType();
        }

        //  type dabonnement

        private void cboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            AppliquerType();
        }

        private void AppliquerType()
        {
            TypesAbonnement t = cboType.SelectedItem as TypesAbonnement;
            if (t == null) return;

            typeNo = t.No;
            grpConjoint.Visible = typeNo >= 3;
            grpEnfants.Visible = typeNo >= 4;

            if (typeNo == 4) { nudEnfants.Minimum = 1; nudEnfants.Value = 1; nudEnfants.Enabled = false; }
            else if (typeNo == 5) { nudEnfants.Minimum = 1; nudEnfants.Value = 2; nudEnfants.Enabled = false; }
            else if (typeNo == 6) { nudEnfants.Minimum = 3; nudEnfants.Enabled = true; }

            AjusterLignesEnfants();
        }

        private void nudEnfants_ValueChanged(object sender, EventArgs e)
        {
            AjusterLignesEnfants();
        }

        private void AjusterLignesEnfants()
        {
            int n = typeNo >= 4 ? (int)nudEnfants.Value : 0;
            while (dgvEnfants.Rows.Count > n)
                dgvEnfants.Rows.RemoveAt(dgvEnfants.Rows.Count - 1);
            while (dgvEnfants.Rows.Count < n)
            {
                int i = dgvEnfants.Rows.Add();
                dgvEnfants.Rows[i].Cells["colENom"].Value = txtNom.Text.Trim();
            }
        }

        private void txtNom_Leave(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dgvEnfants.Rows)
                if (Texte(r.Cells["colENom"].Value) == "")
                    r.Cells["colENom"].Value = txtNom.Text.Trim();
        }

        //outils

        private static string Texte(object v)
        {
            return v == null ? "" : v.ToString().Trim();
        }

        private static string NullSiVide(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        private static int Age(DateTime naissance)
        {
            DateTime auj = DateTime.Today;
            int age = auj.Year - naissance.Year;
            if (naissance.Date > auj.AddYears(-age)) age--;
            return age;
        }

        private static bool TryDate(object v, out DateTime d)
        {
            return DateTime.TryParseExact(Texte(v), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out d);
        }

        private bool Erreur(string message, Control c)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (c != null) c.Focus();
            return false;
        }

        //validation

        private bool Valider()
        {
            if (cboType.SelectedItem == null)
                return Erreur("Choisissez un type d'abonnement.", cboType);
            if (txtNom.Text.Trim() == "")
                return Erreur("Le nom est obligatoire.", txtNom);
            if (txtPrenom.Text.Trim() == "")
                return Erreur("Le prénom est obligatoire.", txtPrenom);
            if (cboSexe.SelectedIndex < 0)
                return Erreur("Choisissez le sexe.", cboSexe);

            int ageMin = typeNo == 2 ? 60 : 18;
            if (Age(dtpNaissance.Value) < ageMin)
                return Erreur("L'abonné principal doit avoir au moins " + ageMin + " ans.", dtpNaissance);

            if (txtRue.Text.Trim() == "")
                return Erreur("La rue est obligatoire.", txtRue);
            if (txtVille.Text.Trim() == "")
                return Erreur("La ville est obligatoire.", txtVille);
            if (cboProvince.SelectedValue == null)
                return Erreur("Choisissez la province.", cboProvince);
            if (!mtbCodePostal.MaskCompleted)
                return Erreur("Le code postal est incomplet (ex. : J7V 2B2).", mtbCodePostal);
            if (!mtbTelephone.MaskCompleted)
                return Erreur("Le numéro de téléphone est incomplet.", mtbTelephone);
            if (mtbCellulaire.Text.Length > 0 && !mtbCellulaire.MaskCompleted)
                return Erreur("Le numéro de cellulaire est incomplet.", mtbCellulaire);
            if (!Regex.IsMatch(txtCourriel.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return Erreur("Le courriel n'est pas valide.", txtCourriel);

            if (typeNo >= 3)
            {
                if (txtCNom.Text.Trim() == "")
                    return Erreur("Le nom du conjoint est obligatoire.", txtCNom);
                if (txtCPrenom.Text.Trim() == "")
                    return Erreur("Le prénom du conjoint est obligatoire.", txtCPrenom);
                if (cboCSexe.SelectedIndex < 0)
                    return Erreur("Choisissez le sexe du conjoint.", cboCSexe);
                if (Age(dtpCNaissance.Value) < 18)
                    return Erreur("Le conjoint doit avoir au moins 18 ans.", dtpCNaissance);
            }

            if (typeNo >= 4)
            {
                dgvEnfants.EndEdit();
                for (int i = 0; i < dgvEnfants.Rows.Count; i++)
                {
                    DataGridViewRow r = dgvEnfants.Rows[i];
                    string no = "Enfant " + (i + 1) + " : ";

                    if (Texte(r.Cells["colENom"].Value) == "")
                        return ErreurEnfant(no + "le nom est obligatoire.", r, "colENom");
                    if (Texte(r.Cells["colEPrenom"].Value) == "")
                        return ErreurEnfant(no + "le prénom est obligatoire.", r, "colEPrenom");
                    if (Texte(r.Cells["colESexe"].Value) == "")
                        return ErreurEnfant(no + "choisissez le sexe.", r, "colESexe");

                    DateTime naissance;
                    if (!TryDate(r.Cells["colENaissance"].Value, out naissance))
                        return ErreurEnfant(no + "la date de naissance doit être au format aaaa-mm-jj.", r, "colENaissance");
                    int age = Age(naissance);
                    if (naissance > DateTime.Today || age < 1 || age >= 18)
                        return ErreurEnfant(no + "l'enfant doit avoir plus de 0 an et moins de 18 ans.", r, "colENaissance");
                }
            }
            return true;
        }

        private bool ErreurEnfant(string message, DataGridViewRow r, string colonne)
        {
            dgvEnfants.CurrentCell = r.Cells[colonne];
            return Erreur(message, dgvEnfants);
        }

        // Numéro séquentiel

        private int ProchainLien()
        {
            int max = 0;
            foreach (string id in db.Abonnements.Select(a => a.Id).ToList())
            {
                Match m = Regex.Match(id, @"(\d+)P$");
                int n;
                if (m.Success && int.TryParse(m.Groups[1].Value, out n) && n > max)
                    max = n;
            }
            return max + 1;
        }

        // enregistrements
        private string Enregistrer()
        {
            int lien = ProchainLien();
            string nom = txtNom.Text.Trim();
            string prefixe = Regex.Replace(nom, @"\s+", "") + lien;
            string idAbo = prefixe + "P";

            db.Connection.Open();

            using (db.Transaction = db.Connection.BeginTransaction())
            {
                try
                {
                    // abonne principal
                    Abonnements abo = new Abonnements();
                    abo.Id = idAbo;
                    abo.DateAbonnement = DateTime.Today;
                    abo.Nom = nom;
                    abo.Prenom = txtPrenom.Text.Trim();
                    abo.Sexe = cboSexe.SelectedIndex == 0 ? 'H' : 'F';
                    abo.DateNaissance = dtpNaissance.Value.Date;
                    abo.NoCivique = (int)nudNoCivique.Value;
                    abo.Rue = txtRue.Text.Trim();
                    abo.Ville = txtVille.Text.Trim();
                    abo.IdProvince = (string)cboProvince.SelectedValue;
                    abo.CodePostal = mtbCodePostal.Text.ToUpper();
                    abo.Telephone = mtbTelephone.Text;
                    abo.Cellulaire = mtbCellulaire.Text.Length == 0 ? null : mtbCellulaire.Text;
                    abo.Courriel = txtCourriel.Text.Trim();
                    abo.NoTypeAbonnement = typeNo;
                    abo.Remarque = NullSiVide(txtRemarque.Text);

                    db.Abonnements.InsertOnSubmit(abo);

                    // conjoint
                    if (typeNo >= 3)
                    {
                        char sexeC = cboCSexe.SelectedIndex == 0 ? 'H' : 'F';

                        Dependants conjoint = new Dependants();
                        conjoint.Id = prefixe + sexeC + "0";
                        conjoint.Nom = txtCNom.Text.Trim();
                        conjoint.Prenom = txtCPrenom.Text.Trim();
                        conjoint.Sexe = sexeC;
                        conjoint.DateNaissance = dtpCNaissance.Value.Date;
                        conjoint.IdAbonnement = idAbo;
                        conjoint.Remarque = NullSiVide(txtCRemarque.Text);

                        db.Dependants.InsertOnSubmit(conjoint);
                    }

                    // enfants
                    if (typeNo >= 4)
                    {
                        for (int i = 0; i < dgvEnfants.Rows.Count; i++)
                        {
                            DataGridViewRow r = dgvEnfants.Rows[i];

                            DateTime naissance;
                            TryDate(r.Cells["colENaissance"].Value, out naissance);

                            Dependants enfant = new Dependants();
                            enfant.Id = prefixe + "E" + (i + 1);
                            enfant.Nom = Texte(r.Cells["colENom"].Value);
                            enfant.Prenom = Texte(r.Cells["colEPrenom"].Value);
                            enfant.Sexe = Texte(r.Cells["colESexe"].Value) == "Homme" ? 'H' : 'F';
                            enfant.DateNaissance = naissance.Date;
                            enfant.IdAbonnement = idAbo;
                            enfant.Remarque = NullSiVide(Texte(r.Cells["colERemarque"].Value));

                            db.Dependants.InsertOnSubmit(enfant);
                        }
                    }

                    db.SubmitChanges();

                    db.Transaction.Commit();

                    return idAbo;
                }
                catch
                {
                    db.Transaction.Rollback();
                    throw;
                }
            }
        }



        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!Valider()) return;

            for (int essai = 1; essai <= 3; essai++)
            {
                try
                {
                    db = new GolfDataContext();
                    string idAbo = Enregistrer();

                    MessageBox.Show("L'abonnement a été enregistré avec succès.\nNuméro d'abonnement : " + idAbo,
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reinitialiser();
                    return;
                }
                catch (SqlException ex)
                {
                    // clé en double 
                    if ((ex.Number == 2627 || ex.Number == 2601) && essai < 3) continue;
                    MessageBox.Show("Erreur d'accès à la base de données :\n" + ex.Message, "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                catch (DuplicateKeyException)
                {
                    if (essai < 3) continue;
                    MessageBox.Show("Conflit d'accès : réessayez dans un instant.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void Reinitialiser()
        {
            txtNom.Clear(); txtPrenom.Clear(); txtRue.Clear(); txtVille.Clear();
            txtCourriel.Clear(); txtRemarque.Clear();
            mtbCodePostal.Clear(); mtbTelephone.Clear(); mtbCellulaire.Clear();
            cboSexe.SelectedIndex = -1;
            nudNoCivique.Value = 1;
            dtpNaissance.Value = DateTime.Today.AddYears(-30);
            cboProvince.SelectedValue = "QC";

            txtCNom.Clear(); txtCPrenom.Clear(); txtCRemarque.Clear();
            cboCSexe.SelectedIndex = -1;
            dtpCNaissance.Value = DateTime.Today.AddYears(-30);

            dgvEnfants.Rows.Clear();
            cboType.SelectedIndex = 0;
            AppliquerType();
            txtNom.Focus();
        }
    }
}