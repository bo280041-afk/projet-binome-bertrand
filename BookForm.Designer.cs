namespace Projet_BiblioGest
{
    partial class BookForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView grid;
        private TextBox txtId;
        private TextBox txtIsbn;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private ComboBox cmbCategory;
        private TextBox txtYear;
        private TextBox txtTotal;
        private TextBox txtAvailable;
        private TextBox txtSearchTitle;
        private TextBox txtSearchAuthor;
        private ComboBox cmbSearchCategory;
        private CheckBox chkAvailable;
        private Button btnAdd;
        private Button btnModify;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grid = new DataGridView();
            txtId = new TextBox();
            txtIsbn = new TextBox();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            cmbCategory = new ComboBox();
            txtYear = new TextBox();
            txtTotal = new TextBox();
            txtAvailable = new TextBox();
            txtSearchTitle = new TextBox();
            txtSearchAuthor = new TextBox();
            cmbSearchCategory = new ComboBox();
            chkAvailable = new CheckBox();
            btnAdd = new Button();
            btnModify = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();

            var lblTitle = new Label { Text = "Livres", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(20, 10), Size = new Size(300, 35) };

            var panel = new Panel { BorderStyle = BorderStyle.FixedSingle, Location = new Point(20, 50), Size = new Size(330, 500) };
            var leftLabels = new[] { "ISBN", "Titre", "Auteur", "Catégorie", "Année", "Exemplaires", "Disponibles" };
            var leftPositions = new[] { 25, 75, 125, 175, 225, 275, 325 };
            for (var i = 0; i < leftLabels.Length; i++)
            {
                panel.Controls.Add(new Label { Text = leftLabels[i] + " :", Location = new Point(15, leftPositions[i]), Size = new Size(100, 25) });
            }

            txtId.Visible = false;
            txtIsbn.Location = new Point(115, 22); txtIsbn.Size = new Size(190, 27);
            txtTitle.Location = new Point(115, 72); txtTitle.Size = new Size(190, 27);
            txtAuthor.Location = new Point(115, 122); txtAuthor.Size = new Size(190, 27);
            cmbCategory.Location = new Point(115, 172); cmbCategory.Size = new Size(190, 27); cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            txtYear.Location = new Point(115, 222); txtYear.Size = new Size(190, 27);
            txtTotal.Location = new Point(115, 272); txtTotal.Size = new Size(190, 27); txtTotal.Text = "0";
            txtAvailable.Location = new Point(115, 322); txtAvailable.Size = new Size(190, 27); txtAvailable.Text = "0";

            btnAdd.Text = "Ajouter"; btnAdd.Location = new Point(115, 370); btnAdd.Size = new Size(90, 35);
            btnModify.Text = "Modifier"; btnModify.Location = new Point(215, 370); btnModify.Size = new Size(90, 35);
            btnDelete.Text = "Supprimer"; btnDelete.Location = new Point(115, 415); btnDelete.Size = new Size(190, 35);

            panel.Controls.Add(txtIsbn); panel.Controls.Add(txtTitle); panel.Controls.Add(txtAuthor); panel.Controls.Add(cmbCategory);
            panel.Controls.Add(txtYear); panel.Controls.Add(txtTotal); panel.Controls.Add(txtAvailable); panel.Controls.Add(btnAdd); panel.Controls.Add(btnModify); panel.Controls.Add(btnDelete);

            var searchPanel = new Panel { BorderStyle = BorderStyle.FixedSingle, Location = new Point(370, 50), Size = new Size(700, 110) };
            searchPanel.Controls.Add(new Label { Text = "Titre", Location = new Point(15, 15), Size = new Size(50, 25) });
            txtSearchTitle.Location = new Point(65, 12); txtSearchTitle.Size = new Size(140, 27);
            searchPanel.Controls.Add(txtSearchTitle);
            searchPanel.Controls.Add(new Label { Text = "Auteur", Location = new Point(215, 15), Size = new Size(55, 25) });
            txtSearchAuthor.Location = new Point(270, 12); txtSearchAuthor.Size = new Size(140, 27);
            searchPanel.Controls.Add(txtSearchAuthor);
            searchPanel.Controls.Add(new Label { Text = "Catégorie", Location = new Point(420, 15), Size = new Size(65, 25) });
            cmbSearchCategory.Location = new Point(485, 12); cmbSearchCategory.Size = new Size(200, 27); cmbSearchCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            searchPanel.Controls.Add(cmbSearchCategory);
            chkAvailable.Text = "Disponibles seulement"; chkAvailable.Location = new Point(15, 55); chkAvailable.Size = new Size(180, 25);
            searchPanel.Controls.Add(chkAvailable);
            btnSearch.Text = "Rechercher"; btnSearch.Location = new Point(485, 55); btnSearch.Size = new Size(95, 30);
            btnClear.Text = "Effacer"; btnClear.Location = new Point(590, 55); btnClear.Size = new Size(95, 30);
            searchPanel.Controls.Add(btnSearch); searchPanel.Controls.Add(btnClear);

            grid.Location = new Point(370, 170); grid.Size = new Size(700, 380);
            grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(lblTitle); Controls.Add(panel); Controls.Add(searchPanel); Controls.Add(grid);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 570);
            Text = "Livres";
        }
    }
}
