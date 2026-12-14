namespace Projet_BiblioGest
{
    partial class CategoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView grid;
        private TextBox txtName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grid = new DataGridView();
            txtName = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            var lblTitle = new Label { Text = "Catégories", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(20, 15), Size = new Size(300, 35) };
            var lblName = new Label { Text = "Nom :", Location = new Point(20, 58), Size = new Size(70, 25) };

            txtName.Location = new Point(90, 55);
            txtName.Size = new Size(250, 27);

            btnAdd.Text = "Ajouter";
            btnAdd.Location = new Point(350, 53);
            btnAdd.Size = new Size(70, 30);
            btnUpdate.Text = "Modifier";
            btnUpdate.Location = new Point(425, 53);
            btnUpdate.Size = new Size(75, 30);
            btnDelete.Text = "Supprimer";
            btnDelete.Location = new Point(505, 53);
            btnDelete.Size = new Size(85, 30);

            grid.Location = new Point(20, 100);
            grid.Size = new Size(570, 270);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(grid);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(610, 390);
            Text = "Catégories";
        }
    }
}
