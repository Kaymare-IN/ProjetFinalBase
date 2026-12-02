using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Data.Linq;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmEmployes : Form
    {
        public FrmEmployes()
        {
            InitializeComponent();
        }

        private void FrmEmployes_Load(object sender, EventArgs e)
        {
            if (!Session.PeutGererEmployes)
            {
                MessageBox.Show("Vous n'avez pas la permission de gérer les employés.");
                Close();
                return;
            }
            ChargerEmployes();
        }

        private void ChargerEmployes()
        {
            try
            {
                using (GolfDataContext db = Session.NouveauContexte())
                {
                    var liste = (from emp in db.Employes
                                 join type in db.TypeEmploye on emp.NoTypeEmploye equals type.No
                                 join province in db.Provinces on emp.IdProvince equals province.Id
                                 orderby emp.No
                                 select new
                                 {
                                     Numero = emp.No,
                                     Prenom = emp.Prenom,
                                     Nom = emp.Nom,
                                     Sexe = emp.Sexe,
                                     Age = emp.Age,
                                     Adresse = emp.NoCivique + " " + emp.Rue,
                                     Ville = emp.Ville,
                                     Province = province.Nom,
                                     CodePostal = emp.CodePostal,
                                     Telephone = emp.Telephone,
                                     Cellulaire = emp.Cellulaire,
                                     Courriel = emp.Courriel,
                                     SalaireHoraire = emp.SalaireHoraire,
                                     Type = type.Description,
                                     NoType = emp.NoTypeEmploye,
                                     Remarque = emp.Remarque
                                 }).ToList();
                    dgvEmployes.DataSource = liste;
                }
                if (dgvEmployes.Columns["NoType"] != null)
                    dgvEmployes.Columns["NoType"].Visible = false;
                dgvEmployes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des employés :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? NumeroSelectionne()
        {
            if (dgvEmployes.CurrentRow == null || dgvEmployes.CurrentRow.Cells["Numero"].Value == null)
                return null;
            return Convert.ToInt32(dgvEmployes.CurrentRow.Cells["Numero"].Value);
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using (FrmEmployeAjout f = new FrmEmployeAjout())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    ChargerEmployes();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int? no = NumeroSelectionne();
            if (!no.HasValue)
            {
                MessageBox.Show("Sélectionnez un employé à modifier.");
                return;
            }
            using (FrmEmployeModification f = new FrmEmployeModification(no.Value))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    ChargerEmployes();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int? no = NumeroSelectionne();
            if (!no.HasValue)
            {
                MessageBox.Show("Sélectionnez un employé à supprimer.");
                return;
            }
            if (no.Value == 1)
            {
                MessageBox.Show("L'administrateur ne peut pas être supprimé.");
                return;
            }
            if ((Session.Type == Session.Administrateur || Session.Type == Session.Direction) &&
                Session.EmployeConnecte.No == no.Value)
            {
                MessageBox.Show("Vous ne pouvez pas vous supprimer vous-même.");
                return;
            }
            if (MessageBox.Show("Voulez-vous vraiment supprimer l'employé no " + no.Value + " ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (GolfDataContext db = Session.NouveauContexte())
                {
                    Employes emp = db.Employes.SingleOrDefault(x => x.No == no.Value);
                    if (emp == null)
                    {
                        MessageBox.Show("Cet employé n'existe plus.");
                        ChargerEmployes();
                        return;
                    }
                    if (db.Services.Any(s => s.NoEmploye == emp.No))
                    {
                        MessageBox.Show("Cet employé a offert des services et ne peut pas être supprimé.");
                        return;
                    }
                    db.Employes.DeleteOnSubmit(emp);
                    db.SubmitChanges(ConflictMode.FailOnFirstConflict);
                }
                MessageBox.Show("L'employé a été supprimé.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerEmployes();
            }
            catch (ChangeConflictException)
            {
                MessageBox.Show("Conflit d'accès : les données ont été modifiées par un autre utilisateur. Rechargez la liste.");
                ChargerEmployes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de supprimer cet employé :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e) { ChargerEmployes(); }
        private void btnFermer_Click(object sender, EventArgs e) { Close(); }
    }
}
