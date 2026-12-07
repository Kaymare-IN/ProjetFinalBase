using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmPrixDepenses : Form
    {
        public class LignePrix
        {
            public int NoTypeAbonnement { get; set; }
            public string Description { get; set; }
            public int AnneeEnVigueur { get; set; }
            public decimal Prix { get; set; }
            public decimal DepensesObligatoires { get; set; }

            // Valeurs d'origine (pour savoir si la ligne a été modifiée) et verrou par type
            public decimal PrixOrigine { get; set; }
            public decimal DepensesOrigine { get; set; }
            public bool Verrouille { get; set; }

            public bool EstModifiee
            {
                get { return Prix != PrixOrigine || DepensesObligatoires != DepensesOrigine; }
            }
        }

        private readonly int annee = DateTime.Today.Year;
        private BindingList<LignePrix> lignes;

        public FrmPrixDepenses()
        {
            InitializeComponent();

            Load += FrmPrixDepenses_Load;
            btnEnregistrer.Click += btnEnregistrer_Click;
            btnFermer.Click += (s, e) => Close();
            btnFermer.CausesValidation = false;
            dgvPrix.CellValidating += dgvPrix_CellValidating;
            dgvPrix.DataError += (s, e) => { e.ThrowException = false; e.Cancel = true; };
        }

        private void FrmPrixDepenses_Load(object sender, EventArgs e)
        {
            // Droits : administrateur, direction ou propriétaire d'un club
            if (!Session.EstConnecte || !Session.PeutModifierPrix)
            {
                MessageBox.Show("Vous n'avez pas le droit de modifier les prix et les dépenses obligatoires.",
                                "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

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

            dgvPrix.Columns["Prix"].DefaultCellStyle.Format = "N2";
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Format = "N2";
            dgvPrix.Columns["Prix"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ChargerDonnees()
        {
            using (GolfDataContext db = Session.NouveauContexte())
            {
                var types = db.TypesAbonnement.OrderBy(t => t.No).ToList();
                var prix = db.PrixDepensesAbonnements.ToList();

                lignes = new BindingList<LignePrix>(types.Select(t =>
                {
                    // Dernier prix connu de CE type
                    var dernier = prix.Where(p => p.NoTypeAbonnement == t.No)
                                      .OrderByDescending(p => p.Annee)
                                      .FirstOrDefault();

                    decimal p0 = dernier == null ? 0 : dernier.Prix;
                    decimal d0 = dernier == null ? 0 : dernier.DepensesObligatoires;

                    return new LignePrix
                    {
                        NoTypeAbonnement = t.No,
                        Description = t.Description,
                        AnneeEnVigueur = dernier == null ? 0 : dernier.Annee,
                        Prix = p0,
                        DepensesObligatoires = d0,
                        PrixOrigine = p0,
                        DepensesOrigine = d0,
                        // Une modification par type par année : verrouillé si CE type a déjà été fixé cette année (ou plus)
                        Verrouille = dernier != null && dernier.Annee >= annee
                    };
                }).ToList());
            }

            bsPrix.DataSource = lignes;
            dgvPrix.DataSource = bsPrix;

            // Griser et verrouiller seulement les types déjà modifiés cette année
            foreach (DataGridViewRow row in dgvPrix.Rows)
            {
                LignePrix l = (LignePrix)row.DataBoundItem;
                row.Cells["Prix"].ReadOnly = l.Verrouille;
                row.Cells["DepensesObligatoires"].ReadOnly = l.Verrouille;
                if (l.Verrouille)
                {
                    row.Cells["Prix"].Style.BackColor = Color.LightGray;
                    row.Cells["DepensesObligatoires"].Style.BackColor = Color.LightGray;
                }
            }

            bool resteAModifier = lignes.Any(l => !l.Verrouille);
            btnEnregistrer.Enabled = resteAModifier;
            lblInfo.Text = resteAModifier
                ? "Modifiez les types voulus directement dans la grille, puis cliquez sur Enregistrer. " +
                  "Les types en gris ont déjà été modifiés en " + annee + "."
                : "Tous les types ont déjà été modifiés en " + annee +
                  ". Prochaine modification possible en " + (annee + 1) + ".";
        }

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

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!Session.PeutModifierPrix) return;

            if (!dgvPrix.EndEdit()) return;
            bsPrix.EndEdit();

            // Seulement les types non verrouillés ET réellement modifiés
            var aInserer = lignes.Where(l => !l.Verrouille && l.EstModifiee).ToList();

            if (aInserer.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            if (aInserer.Any(l => l.Prix <= 0))
            {
                MessageBox.Show("Le prix doit être plus grand que 0.");
                return;
            }

            string noms = string.Join(", ", aInserer.Select(l => l.Description));
            if (MessageBox.Show("Enregistrer les modifications de " + annee + " pour :\n" + noms + "\n\n" +
                                "Ces types ne pourront plus être modifiés avant " + (annee + 1) + ".",
                                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (GolfDataContext db = Session.NouveauContexte())
                {
                    // Conflit : un autre utilisateur a déjà enregistré un de ces types cette année
                    var dejaFaits = db.PrixDepensesAbonnements
                                      .Where(p => p.Annee >= annee)
                                      .Select(p => p.NoTypeAbonnement)
                                      .ToList();

                    if (aInserer.Any(l => dejaFaits.Contains(l.NoTypeAbonnement)))
                    {
                        MessageBox.Show("Conflit d'accès : un autre utilisateur a déjà modifié un de ces types pour " + annee + ".");
                        ChargerDonnees();
                        return;
                    }

                    foreach (LignePrix l in aInserer)
                    {
                        db.PrixDepensesAbonnements.InsertOnSubmit(new PrixDepensesAbonnements
                        {
                            NoTypeAbonnement = l.NoTypeAbonnement,
                            Annee = annee,
                            Prix = Math.Round(l.Prix, 2),
                            DepensesObligatoires = Math.Round(l.DepensesObligatoires, 2),
                            Remarque = null
                        });
                    }

                    // Une seule transaction pour l'ensemble des modifications
                    db.Connection.Open();
                    using (var transaction = db.Connection.BeginTransaction())
                    {
                        db.Transaction = transaction;
                        try
                        {
                            db.SubmitChanges();
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Les modifications de " + annee + " ont été enregistrées.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerDonnees();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Conflit d'accès : un autre utilisateur vient de modifier un de ces types pour " + annee +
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