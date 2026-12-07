using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmMiseAJourAbonnes : Form
    {
        private GolfDataContext db;

        private class SexeItem
        {
            public char Code { get; set; }
            public string Texte { get; set; }
        }

        public FrmMiseAJourAbonnes()
        {
            InitializeComponent();

            Load += FrmMiseAJourAbonnes_Load;
            FormClosing += FrmMiseAJourAbonnes_FormClosing;
            btnEnregistrer.Click += btnEnregistrer_Click;
            btnFermer.Click += (s, e) => Close();
            btnFermer.CausesValidation = false; 

            foreach (DataGridView dgv in new[] { dvgAbonnes, dvgDependants })
            {
                dgv.CellFormatting += Grille_CellFormatting;
                dgv.CellParsing += Grille_CellParsing;
                dgv.CellValidating += Grille_CellValidating;
                dgv.DataError += Grille_DataError;
            }
        }


        private void FrmMiseAJourAbonnes_Load(object sender, EventArgs e)
        {
            try
            {
                db = Session.NouveauContexte();
                ConfigurerGrilleAbonnes();
                ConfigurerGrilleDependants();

                bsAbonnes.DataSource = db.Abonnements.OrderBy(a => a.Id);
                bsDependants.DataSource = bsAbonnes;
                bsDependants.DataMember = "Dependants";

                dvgAbonnes.DataSource = bsAbonnes;
                dvgDependants.DataSource = bsDependants;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement :\n" + ex.Message);
                Close();
            }
        }

        private static List<SexeItem> ListeSexes()
        {
            return new List<SexeItem>
            {
                new SexeItem { Code = 'H', Texte = "Homme" },
                new SexeItem { Code = 'F', Texte = "Femme" }
            };
        }

        private static DataGridViewTextBoxColumn Texte(string propriete, string entete, bool lectureSeule = false)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = propriete,
                DataPropertyName = propriete,
                HeaderText = entete,
                ReadOnly = lectureSeule
            };
        }

        private static DataGridViewComboBoxColumn Combo(string propriete, string entete, object source,
                                                        string valeur, string affichage, bool lectureSeule = false)
        {
            return new DataGridViewComboBoxColumn
            {
                Name = propriete,
                DataPropertyName = propriete,
                HeaderText = entete,
                DataSource = source,
                ValueMember = valeur,
                DisplayMember = affichage,
                ReadOnly = lectureSeule,
                DisplayStyle = lectureSeule ? DataGridViewComboBoxDisplayStyle.Nothing: DataGridViewComboBoxDisplayStyle.DropDownButton
            };
        }

        private void ConfigurerGrilleAbonnes()
        {
            dvgAbonnes.AutoGenerateColumns = false;
            dvgAbonnes.AllowUserToAddRows = false;   
            dvgAbonnes.AllowUserToDeleteRows = false;  
            dvgAbonnes.MultiSelect = false;
            dvgAbonnes.Columns.Clear();
            dvgAbonnes.Columns.AddRange(
                Texte("Id", "Id", true),
                Texte("DateAbonnement", "Date d'abonnement", true),
                Texte("Nom", "Nom", true),
                Texte("Prenom", "Prénom"),
                Combo("Sexe", "Sexe", ListeSexes(), "Code", "Texte"),
                Texte("DateNaissance", "Date de naissance", true),
                Texte("NoCivique", "No civique"),
                Texte("Rue", "Rue"),
                Texte("Ville", "Ville"),
                Combo("IdProvince", "Province", db.Provinces.OrderBy(p => p.Nom).ToList(), "Id", "Nom"),
                Texte("CodePostal", "Code postal"),
                Texte("Telephone", "Téléphone"),
                Texte("Cellulaire", "Cellulaire"),
                Texte("Courriel", "Courriel"),
                Combo("NoTypeAbonnement", "Type d'abonnement", db.TypesAbonnement.OrderBy(t => t.No).ToList(), "No", "Description", true),
                Texte("Remarque", "Remarque"));

            dvgAbonnes.Columns["DateAbonnement"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dvgAbonnes.Columns["DateNaissance"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dvgAbonnes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void ConfigurerGrilleDependants()
        {
            dvgDependants.AutoGenerateColumns = false;
            dvgDependants.AllowUserToAddRows = false;
            dvgDependants.AllowUserToDeleteRows = false;
            dvgDependants.Columns.Clear();
            dvgDependants.Columns.AddRange(
                Texte("Id", "Id", true),
                Texte("IdAbonnement", "Id abonnement", true),
                Texte("Nom", "Nom"),                    
                Texte("Prenom", "Prénom"),
                Combo("Sexe", "Sexe", ListeSexes(), "Code", "Texte"),
                Texte("DateNaissance", "Date de naissance", true),
                Texte("Remarque", "Remarque"));

            dvgDependants.Columns["DateNaissance"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dvgDependants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }


        private static string NomColonne(object sender, int index)
        {
            return ((DataGridView)sender).Columns[index].Name;
        }

        private void Grille_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string valeur = e.Value as string;
            if (valeur == null) return;
            string col = NomColonne(sender, e.ColumnIndex);

            if ((col == "Telephone" || col == "Cellulaire") && valeur.Length == 10)
            {
                e.Value = "(" + valeur.Substring(0, 3) + ")" + valeur.Substring(3, 3) + "-" + valeur.Substring(6, 4);
                e.FormattingApplied = true;
            }
            else if (col == "CodePostal" && valeur.Length == 6)
            {
                e.Value = valeur.Substring(0, 3) + " " + valeur.Substring(3, 3);
                e.FormattingApplied = true;
            }
        }

        private void Grille_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (!(e.Value is string)) return;
            string texte = ((string)e.Value).Trim();
            string col = NomColonne(sender, e.ColumnIndex);

            switch (col)
            {
                case "Telephone":
                    e.Value = Regex.Replace(texte, @"\D", "");
                    break;
                case "Cellulaire":
                    string cell = Regex.Replace(texte, @"\D", "");
                    e.Value = cell.Length == 0 ? null : cell;        
                    break;
                case "CodePostal":
                    e.Value = Regex.Replace(texte, @"\s", "").ToUpperInvariant();
                    break;
                case "Remarque":
                    e.Value = texte.Length == 0 ? null : texte;     
                    break;
                case "Nom":
                case "Prenom":
                case "Rue":
                case "Ville":
                case "Courriel":
                    e.Value = texte;
                    break;
                default:
                    return; 
            }
            e.ParsingApplied = true;
        }

        private void Grille_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            if (dgv.Columns[e.ColumnIndex].ReadOnly) return;

            string erreur = ValiderCellule(dgv.Columns[e.ColumnIndex].Name,
                                           Convert.ToString(e.FormattedValue).Trim());
            dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText = erreur ?? "";

            if (erreur != null)
            {
                e.Cancel = true; 
                MessageBox.Show(erreur, "Donnée invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string ValiderCellule(string colonne, string texte)
        {
            if (colonne == "Nom" || colonne == "Prenom" || colonne == "Rue" || colonne == "Ville")
                return texte.Length == 0 ? "Ce champ est obligatoire." : null;

            if (colonne == "NoCivique")
            {
                int no;
                return int.TryParse(texte, out no) && no > 0 ? null : "Le numéro civique doit être un entier positif.";
            }
            if (colonne == "CodePostal")
            {
                string cp = Regex.Replace(texte, @"\s", "").ToUpperInvariant();
                return Regex.IsMatch(cp, @"^[A-Z]\d[A-Z]\d[A-Z]\d$") ? null : "Le code postal doit être au format A1A 1A1.";
            }
            if (colonne == "Telephone")
                return Regex.Replace(texte, @"\D", "").Length == 10 ? null : "Le téléphone doit contenir 10 chiffres.";

            if (colonne == "Cellulaire")
            {
                int longueur = Regex.Replace(texte, @"\D", "").Length;
                return longueur == 0 || longueur == 10 ? null : "Le cellulaire doit être vide ou contenir 10 chiffres.";
            }
            if (colonne == "Courriel")
                return Regex.IsMatch(texte, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? null : "Entrez une adresse courriel valide.";

            return null;
        }

        private void Grille_DataError(object sender, DataGridViewDataErrorEventArgs err)
        {
            err.ThrowException = false;
            err.Cancel = true;
            MessageBox.Show("Valeur invalide : " + err.Exception.Message, "Donnée invalide",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!dvgAbonnes.EndEdit() || !dvgDependants.EndEdit()) return; 
            bsAbonnes.EndEdit();
            bsDependants.EndEdit();

            if (db.GetChangeSet().Updates.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                Sauvegarder();
                MessageBox.Show("Modifications enregistrées avec succès.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ChangeConflictException)
            {
                GererConflits();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Sauvegarder()
        {
            db.Connection.Open();
            try
            {
                using (var transaction = db.Connection.BeginTransaction())
                {
                    db.Transaction = transaction;
                    db.SubmitChanges(ConflictMode.ContinueOnConflict); 
                    transaction.Commit();
                } 
            }
            finally
            {
                db.Transaction = null;
                db.Connection.Close();
            }
        }

        private void GererConflits()
        {
            DialogResult choix = MessageBox.Show(
                "Conflit d'accès : " + db.ChangeConflicts.Count +
                " enregistrement(s) ont été modifiés par un autre utilisateur depuis leur affichage.\n\n" +
                "Oui : conserver vos modifications (elles remplaceront celles de l'autre utilisateur).\n" +
                "Non : abandonner vos modifications sur ces enregistrements et afficher les données actuelles.",
                "Conflit d'accès", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            try
            {
                if (choix == DialogResult.Yes)
                {
                    db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
                    Sauvegarder();
                    MessageBox.Show("Modifications enregistrées avec succès.");
                }
                else
                {
                    db.ChangeConflicts.ResolveAll(RefreshMode.OverwriteCurrentValues);
                    MessageBox.Show("Les données en conflit ont été rechargées.\n" +
                                    "Vos autres modifications sont toujours en attente : cliquez sur Enregistrer pour les sauvegarder.");
                }
            }
            catch (ChangeConflictException)
            {
                GererConflits(); // nouveau conflit pendant la résolution : on recommence
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message);
            }

            bsAbonnes.ResetBindings(false);
            bsDependants.ResetBindings(false);
        }


        private void FrmMiseAJourAbonnes_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (db == null) return;

            dvgAbonnes.CancelEdit();
            dvgDependants.CancelEdit();
            e.Cancel = false;

            if (db.GetChangeSet().Updates.Count > 0 &&
                MessageBox.Show("Des modifications n'ont pas été enregistrées. Quitter quand même ?",
                                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
            db.Dispose();
            db = null;
        }
    }
}