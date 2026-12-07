using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmPrixDepenses : Form
    {
        // Ligne affichée dans la grille. Classe ordinaire, NON suivie par le DataContext :
        // modifier la grille ne modifie donc PAS les prix des années précédentes.
        public class LignePrix
        {
            public int NoTypeAbonnement { get; set; }
            public string Description { get; set; }
            public int AnneeEnVigueur { get; set; }
            public decimal Prix { get; set; }
            public decimal DepensesObligatoires { get; set; }
        }

        private readonly int annee = DateTime.Today.Year;
        private BindingList<LignePrix> lignes;

        public FrmPrixDepenses()
        {
            InitializeComponent();

            // Tous les événements sont branchés ici : ne pas les rebrancher dans le concepteur.
            Load += FrmPrixDepenses_Load;
            btnEnregistrer.Click += btnEnregistrer_Click;
            btnFermer.Click += (s, e) => Close();
            btnFermer.CausesValidation = false;
            dgvPrix.CellValidating += dgvPrix_CellValidating;
            dgvPrix.DataError += (s, e) => { e.ThrowException = false; e.Cancel = true; };
        }

        // ------------------------------------------------------------------ Chargement

        private void FrmPrixDepenses_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurerGrille();
                ChargerDonnees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement :\n" + ex.Message);
                Close();
            }
        }

        private void ConfigurerGrille()
        {
            dgvPrix.AutoGenerateColumns = false;
            dgvPrix.AllowUserToAddRows = false;
            dgvPrix.AllowUserToDeleteRows = false;
            dgvPrix.Columns.Clear();

            dgvPrix.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "NoTypeAbonnement", DataPropertyName = "NoTypeAbonnement", HeaderText = "No", ReadOnly = true });
            dgvPrix.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Description", DataPropertyName = "Description", HeaderText = "Type d'abonnement", ReadOnly = true });
            dgvPrix.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "AnneeEnVigueur", DataPropertyName = "AnneeEnVigueur", HeaderText = "En vigueur depuis", ReadOnly = true });
            dgvPrix.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Prix", DataPropertyName = "Prix", HeaderText = "Prix annuel ($)" });
            dgvPrix.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "DepensesObligatoires", DataPropertyName = "DepensesObligatoires", HeaderText = "Dépenses obligatoires ($)" });

            // N2 et non C2 : avec C2, le « $ » affiché empêcherait la conversion en decimal.
            dgvPrix.Columns["Prix"].DefaultCellStyle.Format = "N2";
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Format = "N2";
            dgvPrix.Columns["Prix"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ChargerDonnees()
        {
            bool dejaModifieCetteAnnee;

            using (GolfDataContext db = Session.NouveauContexte())
            {
                var types = db.TypesAbonnement.OrderBy(t => t.No).ToList();
                var prix = db.PrixDepensesAbonnements.ToList();   // petites tables : on charge tout

                // Pour chaque type : la ligne de prix la plus récente = les prix courants
                lignes = new BindingList<LignePrix>(types.Select(t =>
                {
                    var dernier = prix.Where(p => p.NoTypeAbonnement == t.No)
                                      .OrderByDescending(p => p.Annee)
                                      .FirstOrDefault();
                    return new LignePrix
                    {
                        NoTypeAbonnement = t.No,
                        Description = t.Description,
                        AnneeEnVigueur = dernier == null ? 0 : dernier.Annee,
                        Prix = dernier == null ? 0 : dernier.Prix,
                        DepensesObligatoires = dernier == null ? 0 : dernier.DepensesObligatoires
                    };
                }).ToList());

                dejaModifieCetteAnnee = prix.Any(p => p.Annee >= annee);
            }

            bsPrix.DataSource = lignes;
            dgvPrix.DataSource = bsPrix;

            // Une fois par année seulement
            dgvPrix.Columns["Prix"].ReadOnly = dejaModifieCetteAnnee;
            dgvPrix.Columns["DepensesObligatoires"].ReadOnly = dejaModifieCetteAnnee;
            btnEnregistrer.Enabled = !dejaModifieCetteAnnee;
            lblInfo.Text = dejaModifieCetteAnnee
                ? "Les prix et dépenses ont déjà été fixés pour " + annee +
                  ". Prochaine modification possible en " + (annee + 1) + "."
                : "Modifiez les montants directement dans la grille, puis cliquez sur Enregistrer. " +
                  "Les nouveaux montants s'appliqueront à l'année " + annee + ".";
        }

        // ------------------------------------------------------------------ Validation

        private void dgvPrix_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string col = dgvPrix.Columns[e.ColumnIndex].Name;
            if (col != "Prix" && col != "DepensesObligatoires") return;

            string erreur = null;
            decimal montant;
            if (!decimal.TryParse(Convert.ToString(e.FormattedValue).Replace("$", "").Trim(),
                                  NumberStyles.Number, CultureInfo.CurrentCulture, out montant))
                erreur = "Entrez un montant valide.";
            else if (col == "Prix" && montant <= 0)
                erreur = "Le prix doit être plus grand que 0.";
            else if (col == "DepensesObligatoires" && montant < 0)
                erreur = "Les dépenses obligatoires ne peuvent pas être négatives.";

            dgvPrix.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText = erreur ?? "";
            if (erreur != null) e.Cancel = true;
        }

        // ------------------------------------------------------------------ Enregistrement

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!dgvPrix.EndEdit()) return;  // une cellule est invalide
            bsPrix.EndEdit();

            if (MessageBox.Show("Enregistrer ces prix et dépenses pour " + annee + " ?\n" +
                                "Vous ne pourrez plus les modifier avant " + (annee + 1) + ".",
                                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (GolfDataContext db = Session.NouveauContexte())
                {
                    // Revérifier : un autre utilisateur a peut-être enregistré depuis l'ouverture du formulaire
                    if (db.PrixDepensesAbonnements.Any(p => p.Annee == annee))
                    {
                        MessageBox.Show("Conflit d'accès : un autre utilisateur a déjà enregistré les prix de " + annee + ".");
                        ChargerDonnees();
                        return;
                    }

                    // TOUS les types (modifiés ou non) sont INSÉRÉS pour l'année courante.
                    // On ne fait jamais d'UPDATE : les prix des années passées restent intacts.
                    foreach (LignePrix l in lignes)
                    {
                        db.PrixDepensesAbonnements.InsertOnSubmit(new PrixDepensesAbonnements
                        {
                            NoTypeAbonnement = l.NoTypeAbonnement,
                            Annee = annee,
                            Prix = l.Prix,
                            DepensesObligatoires = l.DepensesObligatoires,
                            Remarque = null
                        });
                    }

                    // Les 6 INSERT dans une seule transaction : tout ou rien
                    db.Connection.Open();
                    using (var transaction = db.Connection.BeginTransaction())
                    {
                        db.Transaction = transaction;
                        db.SubmitChanges();
                        transaction.Commit();
                    }
                }

                MessageBox.Show("Les prix et dépenses de " + annee + " ont été enregistrés.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerDonnees();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                // Clé primaire (NoTypeAbonnement, Annee) déjà existante : quelqu'un a enregistré
                // entre notre vérification et notre INSERT. La transaction a été annulée.
                MessageBox.Show("Conflit d'accès : un autre utilisateur vient d'enregistrer les prix de " + annee +
                                ".\nAucune modification n'a été enregistrée.");
                ChargerDonnees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}