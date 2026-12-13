namespace Projet_BiblioGest
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem catalogueMenuItem;
        private ToolStripMenuItem categoriesMenuItem;
        private ToolStripMenuItem booksMenuItem;
        private ToolStripMenuItem exitMenuItem;
        private Panel bookCard;
        private Panel categoryCard;
        private Label lblBookCount;
        private Label lblCategoryCount;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            exitMenuItem = new ToolStripMenuItem();
            catalogueMenuItem = new ToolStripMenuItem();
            categoriesMenuItem = new ToolStripMenuItem();
            booksMenuItem = new ToolStripMenuItem();
            bookCard = new Panel();
            lblBookCount = new Label();
            lblBooks = new Label();
            categoryCard = new Panel();
            lblCategoryCount = new Label();
            lblCategories = new Label();
            lblStatus = new Label();
            title = new Label();
            menuStrip.SuspendLayout();
            bookCard.SuspendLayout();
            categoryCard.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(24, 24);
            menuStrip.Items.AddRange(new ToolStripItem[] { exitMenuItem, catalogueMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(820, 33);
            menuStrip.TabIndex = 4;
            // 
            // exitMenuItem
            // 
            exitMenuItem.BackColor = Color.Firebrick;
            exitMenuItem.ForeColor = Color.White;
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Size = new Size(83, 29);
            exitMenuItem.Text = "Quitter";
            // 
            // catalogueMenuItem
            // 
            catalogueMenuItem.BackColor = Color.Firebrick;
            catalogueMenuItem.DropDownItems.AddRange(new ToolStripItem[] { categoriesMenuItem, booksMenuItem });
            catalogueMenuItem.ForeColor = Color.White;
            catalogueMenuItem.Name = "catalogueMenuItem";
            catalogueMenuItem.Size = new Size(108, 29);
            catalogueMenuItem.Text = "Catalogue";
            // 
            // categoriesMenuItem
            // 
            categoriesMenuItem.Name = "categoriesMenuItem";
            categoriesMenuItem.Size = new Size(198, 34);
            categoriesMenuItem.Text = "Catégories";
            // 
            // booksMenuItem
            // 
            booksMenuItem.Name = "booksMenuItem";
            booksMenuItem.Size = new Size(198, 34);
            booksMenuItem.Text = "Livres";
            // 
            // bookCard
            // 
            bookCard.BackColor = Color.Firebrick;
            bookCard.BorderStyle = BorderStyle.FixedSingle;
            bookCard.Controls.Add(lblBookCount);
            bookCard.Location = new Point(163, 123);
            bookCard.Name = "bookCard";
            bookCard.Size = new Size(237, 148);
            bookCard.TabIndex = 2;
            // 
            // lblBookCount
            // 
            lblBookCount.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblBookCount.Location = new Point(35, 33);
            lblBookCount.Name = "lblBookCount";
            lblBookCount.Size = new Size(166, 70);
            lblBookCount.TabIndex = 0;
            lblBookCount.Text = "0";
            lblBookCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBooks
            // 
            lblBooks.Location = new Point(21, 121);
            lblBooks.Name = "lblBooks";
            lblBooks.Size = new Size(100, 23);
            lblBooks.TabIndex = 1;
            // 
            // categoryCard
            // 
            categoryCard.BackColor = Color.Firebrick;
            categoryCard.BorderStyle = BorderStyle.FixedSingle;
            categoryCard.Controls.Add(lblCategoryCount);
            categoryCard.Controls.Add(lblCategories);
            categoryCard.Location = new Point(540, 122);
            categoryCard.Name = "categoryCard";
            categoryCard.Size = new Size(240, 149);
            categoryCard.TabIndex = 1;
            // 
            // lblCategoryCount
            // 
            lblCategoryCount.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblCategoryCount.Location = new Point(47, 34);
            lblCategoryCount.Name = "lblCategoryCount";
            lblCategoryCount.Size = new Size(162, 70);
            lblCategoryCount.TabIndex = 0;
            lblCategoryCount.Text = "0";
            lblCategoryCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCategories
            // 
            lblCategories.Location = new Point(0, 0);
            lblCategories.Name = "lblCategories";
            lblCategories.Size = new Size(100, 23);
            lblCategories.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(30, 300);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(750, 25);
            lblStatus.TabIndex = 0;
            // 
            // title
            // 
            title.Location = new Point(12, 98);
            title.Name = "title";
            title.Size = new Size(100, 23);
            title.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 380);
            Controls.Add(lblBooks);
            Controls.Add(lblStatus);
            Controls.Add(categoryCard);
            Controls.Add(bookCard);
            Controls.Add(title);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "Form1";
            Text = "BiblioGest";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            bookCard.ResumeLayout(false);
            categoryCard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblBooks;
        private Label lblCategories;
        private Label title;
    }
}
