namespace Projet_BiblioGest
{
    public partial class CategoryForm : Form
    {
        private readonly Database _database;

        public CategoryForm(Database database)
        {
            _database = database;
            InitializeComponent();
            Text = "Gestion des catégories";
            Size = new Size(620, 430);

            btnAdd.Click += (_, _) => SaveCategory(null);
            btnUpdate.Click += (_, _) => SaveCategory(GetSelectedCategory());
            btnDelete.Click += (_, _) => DeleteSelectedCategory();
            grid.SelectionChanged += (_, _) => LoadSelection();
            Load += (_, _) => RefreshGrid();
        }

        private void RefreshGrid()
        {
            grid.DataSource = _database.GetCategories();
            grid.Columns["Id"].HeaderText = "N°";
            grid.Columns["Nom"].HeaderText = "Nom";
            txtName.Clear();
        }

        private Category? GetSelectedCategory()
        {
            return grid.CurrentRow?.DataBoundItem as Category;
        }

        private void LoadSelection()
        {
            var category = GetSelectedCategory();
            if (category != null) txtName.Text = category.Nom;
        }

        private void SaveCategory(Category? existing)
        {
            var name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Le nom de la catégorie est obligatoire.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                if (existing == null) _database.AddCategory(name);
                else _database.UpdateCategory(existing.Id, name);
                RefreshGrid();
                MessageBox.Show("Catégorie enregistrée.", "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void DeleteSelectedCategory()
        {
            var category = GetSelectedCategory();
            if (category == null)
            {
                MessageBox.Show("Sélectionnez une catégorie.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Supprimer la catégorie « " + category.Nom + " » ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (_database.DeleteCategory(category.Id))
                {
                    RefreshGrid();
                    MessageBox.Show("Catégorie supprimée.", "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cette catégorie contient des livres et ne peut pas être supprimée.", "Suppression refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private static void ShowError(Exception exception)
        {
            MessageBox.Show(exception.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
