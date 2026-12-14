using System.Globalization;

namespace Projet_BiblioGest
{
    public partial class BookForm : Form
    {
        private readonly Database _database;

        public BookForm(Database database)
        {
            _database = database;
            InitializeComponent();
            Text = "Gestion du catalogue";
            Size = new Size(1100, 650);

            btnAdd.Click += (_, _) => SaveBook(false);
            btnModify.Click += (_, _) => SaveBook(true);
            btnDelete.Click += (_, _) => DeleteSelectedBook();
            btnSearch.Click += (_, _) => SearchBooks();
            btnClear.Click += (_, _) => ClearSearch();
            grid.SelectionChanged += (_, _) => LoadSelection();
            Load += (_, _) =>
            {
                LoadCategories();
                SearchBooks();
            };
        }

        private void LoadCategories()
        {
            var categories = _database.GetCategories();
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = nameof(Category.Nom);
            cmbCategory.ValueMember = nameof(Category.Id);

            var searchCategories = new List<Category> { new Category { Id = 0, Nom = "Toutes les catégories" } };
            searchCategories.AddRange(categories);
            cmbSearchCategory.DataSource = searchCategories;
            cmbSearchCategory.DisplayMember = nameof(Category.Nom);
            cmbSearchCategory.ValueMember = nameof(Category.Id);
        }

        private void SearchBooks()
        {
            try
            {
                int? categoryId = (int?)cmbSearchCategory.SelectedValue;
                bool? availableOnly = chkAvailable.Checked ? true : null;
                grid.DataSource = _database.GetBooks(txtSearchTitle.Text.Trim(), txtSearchAuthor.Text.Trim(), categoryId, availableOnly);
                grid.Columns["Id"].Visible = false;
                grid.Columns["CategoryId"].Visible = false;
                grid.Columns["Isbn"].HeaderText = "ISBN";
                grid.Columns["Titre"].HeaderText = "Titre";
                grid.Columns["Auteur"].HeaderText = "Auteur";
                grid.Columns["Categorie"].HeaderText = "Catégorie";
                grid.Columns["Annee"].HeaderText = "Année";
                grid.Columns["NombreExemplaires"].HeaderText = "Exemplaires";
                grid.Columns["ExemplairesDisponibles"].HeaderText = "Disponibles";
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void ClearSearch()
        {
            txtSearchTitle.Clear();
            txtSearchAuthor.Clear();
            if (cmbSearchCategory.Items.Count > 0) cmbSearchCategory.SelectedIndex = 0;
            chkAvailable.Checked = false;
            SearchBooks();
        }

        private void LoadSelection()
        {
            if (grid.CurrentRow?.DataBoundItem is not Book book) return;
            txtId.Text = book.Id.ToString(CultureInfo.InvariantCulture);
            txtIsbn.Text = book.Isbn;
            txtTitle.Text = book.Titre;
            txtAuthor.Text = book.Auteur;
            cmbCategory.SelectedValue = book.CategoryId;
            txtYear.Text = book.Annee.ToString(CultureInfo.InvariantCulture);
            txtTotal.Text = book.NombreExemplaires.ToString(CultureInfo.InvariantCulture);
            txtAvailable.Text = book.ExemplairesDisponibles.ToString(CultureInfo.InvariantCulture);
        }

        private void SaveBook(bool modify)
        {
            if (modify && grid.CurrentRow?.DataBoundItem is not Book)
            {
                MessageBox.Show("Sélectionnez un livre dans la liste avant de modifier.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadBook(out var book, modify)) return;

            try
            {
                _database.SaveBook(book);
                ClearFields();
                SearchBooks();
                MessageBox.Show(modify ? "Livre modifié avec succès." : "Livre ajouté avec succès.", "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private bool TryReadBook(out Book book, bool modify)
        {
            book = new Book();
            if (!int.TryParse(txtId.Text, out var id)) id = 0;
            if (modify && id == 0)
            {
                MessageBox.Show("Sélectionnez un livre dans la liste avant de modifier.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var isbn = txtIsbn.Text.Trim();
            var title = txtTitle.Text.Trim();
            var author = txtAuthor.Text.Trim();

            if (isbn.Length == 0 || title.Length == 0 || author.Length == 0)
            {
                MessageBox.Show("L'ISBN, le titre et l'auteur sont obligatoires.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbCategory.SelectedValue is not int categoryId)
            {
                MessageBox.Show("Sélectionnez une catégorie.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtYear.Text, out var year) || year < 1000 || year > 2100)
            {
                MessageBox.Show("L'année doit être comprise entre 1000 et 2100.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return false;
            }
            if (!int.TryParse(txtTotal.Text, out var total) || total < 0)
            {
                MessageBox.Show("Le nombre total doit être un entier positif ou nul.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotal.Focus();
                return false;
            }
            if (!int.TryParse(txtAvailable.Text, out var available) || available < 0 || available > total)
            {
                MessageBox.Show("Les exemplaires disponibles doivent être compris entre 0 et le nombre total.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAvailable.Focus();
                return false;
            }

            book = new Book
            {
                Id = modify ? id : 0,
                Isbn = isbn,
                Titre = title,
                Auteur = author,
                CategoryId = categoryId,
                Annee = year,
                NombreExemplaires = total,
                ExemplairesDisponibles = available
            };
            return true;
        }

        private void DeleteSelectedBook()
        {
            if (grid.CurrentRow?.DataBoundItem is not Book book)
            {
                MessageBox.Show("Sélectionnez un livre.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Supprimer le livre « " + book.Titre + " » ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (_database.DeleteBook(book.Id))
                {
                    ClearFields();
                    SearchBooks();
                    MessageBox.Show("Livre supprimé.", "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Ce livre a déjà été emprunté et ne peut pas être supprimé.", "Suppression refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtIsbn.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtTotal.Text = "0";
            txtAvailable.Text = "0";
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private static void ShowError(Exception exception)
        {
            MessageBox.Show(exception.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
