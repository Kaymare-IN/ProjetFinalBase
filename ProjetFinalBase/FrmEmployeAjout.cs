using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmEmployeAjout : Form
    {


        public FrmEmployeAjout()
        {
            InitializeComponent();
        }

        private void FrmEmployeAjout_Load(object sender, EventArgs e)
        {
            try
            {
                using (GolfDataContext db = Session.NouveauContexte())
                {
                    cboProvince.DisplayMember = "Nom";
                    cboProvince.ValueMember = "Id";
                    cboProvince.DataSource = db.Provinces.OrderBy(p => p.Nom).ToList();
                    cboType.DisplayMember = "Description";
                    cboType.ValueMember = "No";
                    cboType.DataSource = db.TypeEmploye.Where(t => t.No != Session.Administrateur).OrderBy(t => t.No).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement :\n" + ex.Message);
                Close();
            }
        }

        private static string FormaterTelephone(string valeur)
        {
            if (string.IsNullOrWhiteSpace(valeur) || valeur.Length != 10) return "";
            return "(" + valeur.Substring(0, 3) + ")" + valeur.Substring(3, 3) + "-" + valeur.Substring(6, 4);
        }

        private static string FormaterCodePostal(string valeur)
        {
            if (string.IsNullOrWhiteSpace(valeur) || valeur.Length != 6) return "";
            return valeur.Substring(0, 3) + " " + valeur.Substring(3, 3);
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValiderChamps()) return;
            int type = Convert.ToInt32(cboType.SelectedValue);
            if (type == Session.Administrateur)
            {
                MessageBox.Show("Il est interdit d'ajouter un deuxième administrateur.");
                return;
            }
            try
            {
                using (GolfDataContext db = Session.NouveauContexte())
                {
                    Employes emp;
                    int prochainNo = db.Employes.Any() ? db.Employes.Max(x => x.No) + 1 : 2;
                    if (prochainNo == 1) prochainNo = 2; // Le numéro 1 est réservé à l'administrateur.
                    emp = new Employes();
                    emp.No = prochainNo;
                    emp.NoTypeEmploye = type;
                    db.Employes.InsertOnSubmit(emp);
                    AffecterValeurs(emp);
                    db.SubmitChanges(ConflictMode.FailOnFirstConflict);
                }
                MessageBox.Show("Employé ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ChangeConflictException)
            {
                MessageBox.Show("Conflit d'accès : les données ont été modifiées par un autre utilisateur. Veuillez recommencer.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtMotDePasse.Text) || !Session.MotDePasseValide(txtMotDePasse.Text))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères, une lettre, un chiffre et un caractère spécial.");
                txtMotDePasse.Focus(); return false;
            }
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                cboSexe.SelectedIndex < 0 || string.IsNullOrWhiteSpace(txtNoCivique.Text) ||
                string.IsNullOrWhiteSpace(txtRue.Text) || string.IsNullOrWhiteSpace(txtVille.Text) ||
                cboProvince.SelectedValue == null || cboType.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtCourriel.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires."); return false;
            }
            int noCivique;
            if (!int.TryParse(txtNoCivique.Text.Trim(), out noCivique) || noCivique <= 0)
            {
                MessageBox.Show("Le numéro civique doit être un entier positif."); txtNoCivique.Focus(); return false;
            }
            string codePostal = Regex.Replace(mtbCodePostal.Text, @"\s", "").ToUpperInvariant();
            if (codePostal.Length != 6 || !Regex.IsMatch(codePostal, @"^[A-Z]\d[A-Z]\d[A-Z]\d$"))
            {
                MessageBox.Show("Le code postal doit être au format A1A 1A1."); mtbCodePostal.Focus(); return false;
            }
            string telephone = Regex.Replace(mtbTelephone.Text, @"\D", "");
            string cellulaire = Regex.Replace(mtbCellulaire.Text, @"\D", "");
            if (telephone.Length != 10 || (cellulaire.Length != 0 && cellulaire.Length != 10))
            {
                MessageBox.Show("Le téléphone doit contenir 10 chiffres. Le cellulaire, s'il est fourni, doit aussi en contenir 10."); return false;
            }
            if (!Regex.IsMatch(txtCourriel.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Entrez une adresse courriel valide."); txtCourriel.Focus(); return false;
            }
            return true;
        }

        private void AffecterValeurs(Employes emp)
        {
            emp.MotDePasse = txtMotDePasse.Text;
            emp.Nom = txtNom.Text.Trim();
            emp.Prenom = txtPrenom.Text.Trim();
            emp.Sexe = cboSexe.SelectedIndex == 0 ? 'H' : 'F';
            emp.Age = (int)nudAge.Value;
            emp.NoCivique = int.Parse(txtNoCivique.Text.Trim());
            emp.Rue = txtRue.Text.Trim();
            emp.Ville = txtVille.Text.Trim();
            emp.IdProvince = cboProvince.SelectedValue.ToString();
            emp.CodePostal = Regex.Replace(mtbCodePostal.Text, @"\s", "").ToUpperInvariant();
            emp.Telephone = Regex.Replace(mtbTelephone.Text, @"\D", "");
            string cellulaire = Regex.Replace(mtbCellulaire.Text, @"\D", "");
            emp.Cellulaire = cellulaire.Length == 0 ? null : cellulaire;
            emp.Courriel = txtCourriel.Text.Trim();
            emp.SalaireHoraire = nudSalaire.Value;
            emp.Remarque = string.IsNullOrWhiteSpace(txtRemarque.Text) ? null : txtRemarque.Text.Trim();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
