namespace Projet_BiblioGest
{
    public partial class Form1 : Form
    {
        private readonly Database _database = new Database();

        public Form1()
        {
            InitializeComponent();
            Text = "BiblioGest - Gestion de bibliothèque";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 520);

            categoriesMenuItem.Click += (_, _) => ShowForm(new CategoryForm(_database));
            booksMenuItem.Click += (_, _) => ShowForm(new BookForm(_database));
            exitMenuItem.Click += (_, _) => Close();
            Load += (_, _) => RefreshDashboard();
        }

        private void ShowForm(Form form)
        {
            form.StartPosition = FormStartPosition.CenterParent;
            form.Owner = this;
            form.ShowDialog();
            RefreshDashboard();
        }

        public void RefreshDashboard()
        {
            try
            {
                _database.Initialize();
                lblBookCount.Text = _database.GetBookCount().ToString();
                lblCategoryCount.Text = _database.GetCategoryCount().ToString();
                lblStatus.Text = "Base de données connectée";
                lblStatus.ForeColor = Color.SeaGreen;
            }
            catch (Exception exception)
            {
                lblStatus.Text = "Erreur de connexion : " + exception.Message;
                lblStatus.ForeColor = Color.Firebrick;
            }
        }
    }
}
