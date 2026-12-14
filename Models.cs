namespace Projet_BiblioGest
{
    public sealed class Category
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;

        public override string ToString() => Nom;
    }

    public sealed class Book
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Titre { get; set; } = string.Empty;
        public string Auteur { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Categorie { get; set; } = string.Empty;
        public int Annee { get; set; }
        public int NombreExemplaires { get; set; }
        public int ExemplairesDisponibles { get; set; }
    }
}
