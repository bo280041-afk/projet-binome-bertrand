using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace Projet_BiblioGest
{
    public sealed class Database
    {
        private const string ServerConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=true;Connect Timeout=30";
        private const string DatabaseConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=BiblioGest;Integrated Security=true;TrustServerCertificate=true;Encrypt=true;Connect Timeout=30";

        public string ConnectionString { get; }

        public Database()
        {
            ConnectionString = DatabaseConnectionString;
        }

        private static SqlConnection OpenConnection(string connectionString)
        {
            Exception? lastException = null;

            for (var attempt = 1; attempt <= 3; attempt++)
            {
                var connection = new SqlConnection(connectionString);
                try
                {
                    connection.Open();
                    return connection;
                }
                catch (SqlException exception)
                {
                    connection.Dispose();
                    lastException = exception;

                    if (attempt == 1)
                    {
                        try
                        {
                            using var localDb = Process.Start(new ProcessStartInfo
                            {
                                FileName = "SqlLocalDB.exe",
                                Arguments = "start MSSQLLocalDB",
                                UseShellExecute = false,
                                CreateNoWindow = true
                            });
                            localDb?.WaitForExit(10000);
                        }
                        catch (System.ComponentModel.Win32Exception)
                        {
                        }
                        catch (InvalidOperationException)
                        {
                        }
                    }

                    if (attempt < 3)
                        Thread.Sleep(500 * attempt);
                }
            }

            throw new InvalidOperationException(
                "Impossible de se connecter à SQL Server LocalDB (MSSQLLocalDB). Vérifiez que LocalDB est installé et exécutez « SqlLocalDB start MSSQLLocalDB » dans une invite de commandes.",
                lastException);
        }

        private static SqlConnection OpenConnection() => OpenConnection(DatabaseConnectionString);

        public void Initialize()
        {
            using var serverConnection = OpenConnection(ServerConnectionString);

            using (var command = serverConnection.CreateCommand())
            {
                command.CommandText = "IF DB_ID(N'BiblioGest') IS NULL CREATE DATABASE [BiblioGest];";
                command.ExecuteNonQuery();
            }

            using var connection = OpenConnection();

            using var createTables = connection.CreateCommand();
            createTables.CommandText = """
                IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
                CREATE TABLE dbo.Categories (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Nom NVARCHAR(100) NOT NULL UNIQUE,
                    CONSTRAINT CK_Categories_Nom CHECK (LEN(Nom) > 0)
                );

                IF OBJECT_ID(N'dbo.Livres', N'U') IS NULL
                CREATE TABLE dbo.Livres (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ISBN NVARCHAR(20) NOT NULL UNIQUE,
                    Titre NVARCHAR(200) NOT NULL,
                    Auteur NVARCHAR(150) NOT NULL,
                    CategoryId INT NOT NULL,
                    Annee INT NOT NULL,
                    NombreExemplaires INT NOT NULL,
                    ExemplairesDisponibles INT NOT NULL,
                    CONSTRAINT FK_Livres_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id),
                    CONSTRAINT CK_Livres_Annee CHECK (Annee BETWEEN 1000 AND 2100),
                    CONSTRAINT CK_Livres_Nombre CHECK (NombreExemplaires >= 0),
                    CONSTRAINT CK_Livres_Disponibles CHECK (ExemplairesDisponibles >= 0 AND ExemplairesDisponibles <= NombreExemplaires)
                );

                IF OBJECT_ID(N'dbo.Adherents', N'U') IS NULL
                CREATE TABLE dbo.Adherents (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Matricule NVARCHAR(30) NOT NULL UNIQUE,
                    Nom NVARCHAR(100) NOT NULL,
                    Prenom NVARCHAR(100) NOT NULL,
                    Contact NVARCHAR(255) NOT NULL,
                    DateInscription DATE NOT NULL,
                    Actif BIT NOT NULL DEFAULT 1
                );

                IF OBJECT_ID(N'dbo.Emprunts', N'U') IS NULL
                CREATE TABLE dbo.Emprunts (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    LivreId INT NOT NULL,
                    AdherentId INT NOT NULL,
                    DateEmprunt DATE NOT NULL,
                    DateRetourPrevue DATE NOT NULL,
                    DateRetourReelle DATE NULL,
                    CONSTRAINT FK_Emprunts_Livres FOREIGN KEY (LivreId) REFERENCES dbo.Livres(Id),
                    CONSTRAINT FK_Emprunts_Adherents FOREIGN KEY (AdherentId) REFERENCES dbo.Adherents(Id)
                );

                IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
                BEGIN
                    INSERT dbo.Categories(Nom) VALUES (N'Roman'), (N'Informatique'), (N'Histoire'), (N'Science');
                END;

                DECLARE @RomanId INT = (SELECT Id FROM dbo.Categories WHERE Nom = N'Roman');

                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782070368228')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782070368228', N'L''Étranger', N'Albert Camus', @RomanId, 1942, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782070408505')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782070408505', N'Le Petit Prince', N'Antoine de Saint-Exupéry', @RomanId, 1943, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782253006329')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782253006329', N'Les Misérables', N'Victor Hugo', @RomanId, 1862, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782070413110')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782070413110', N'L''Alchimiste', N'Paulo Coelho', @RomanId, 1988, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782266282970')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782266282970', N'L''Avare', N'Molière', @RomanId, 1668, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782070612750')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782070612750', N'Harry Potter à l''école des sorciers', N'J.K. Rowling', @RomanId, 1997, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782253004226')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782253004226', N'Germinal', N'Émile Zola', @RomanId, 1885, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782290349223')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782290349223', N'Une si longue lettre', N'Mariama Bâ', @RomanId, 1988, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782708708152')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782708708152', N'L''Enfant noir', N'Camara Laye', @RomanId, 1953, 3, 3);
                IF NOT EXISTS (SELECT 1 FROM dbo.Livres WHERE ISBN = N'9782708708671')
                    INSERT dbo.Livres (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles) VALUES (N'9782708708671', N'Le Monde s''effondre', N'Chinua Achebe', @RomanId, 1958, 3, 3);
                """;
            createTables.ExecuteNonQuery();
        }

        public int GetBookCount()
        {
            using var connection = OpenConnection();
            using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Livres", connection);
            return (int)command.ExecuteScalar();
        }

        public int GetCategoryCount()
        {
            using var connection = OpenConnection();
            using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Categories", connection);
            return (int)command.ExecuteScalar();
        }

        public List<Category> GetCategories()
        {
            var categories = new List<Category>();
            using var connection = OpenConnection();
            using var command = new SqlCommand("SELECT Id, Nom FROM dbo.Categories ORDER BY Nom", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
                categories.Add(new Category { Id = reader.GetInt32(0), Nom = reader.GetString(1) });
            return categories;
        }

        public void AddCategory(string name)
        {
            using var connection = OpenConnection();
            using var command = new SqlCommand("INSERT dbo.Categories(Nom) VALUES (@name)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.ExecuteNonQuery();
        }

        public void UpdateCategory(int id, string name)
        {
            using var connection = OpenConnection();
            using var command = new SqlCommand("UPDATE dbo.Categories SET Nom=@name WHERE Id=@id", connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public bool DeleteCategory(int id)
        {
            using var connection = OpenConnection();
            using var inUse = new SqlCommand("SELECT COUNT(*) FROM dbo.Livres WHERE CategoryId=@id", connection);
            inUse.Parameters.AddWithValue("@id", id);
            if ((int)inUse.ExecuteScalar() > 0)
                return false;

            using var command = new SqlCommand("DELETE FROM dbo.Categories WHERE Id=@id", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            return true;
        }

        public List<Book> GetBooks(string? titre = null, string? auteur = null, int? categoryId = null, bool? availableOnly = null)
        {
            var books = new List<Book>();
            using var connection = OpenConnection();
            using var command = new SqlCommand("""
                SELECT l.Id, l.ISBN, l.Titre, l.Auteur, l.CategoryId, c.Nom,
                       l.Annee, l.NombreExemplaires, l.ExemplairesDisponibles
                FROM dbo.Livres l
                INNER JOIN dbo.Categories c ON c.Id=l.CategoryId
                WHERE (@titre='' OR l.Titre LIKE '%' + @titre + '%')
                  AND (@auteur='' OR l.Auteur LIKE '%' + @auteur + '%')
                  AND (@categoryId=0 OR l.CategoryId=@categoryId)
                  AND (@availableOnly=0 OR l.ExemplairesDisponibles>0)
                ORDER BY l.Titre
                """, connection);
            command.Parameters.AddWithValue("@titre", titre ?? string.Empty);
            command.Parameters.AddWithValue("@auteur", auteur ?? string.Empty);
            command.Parameters.AddWithValue("@categoryId", categoryId ?? 0);
            command.Parameters.AddWithValue("@availableOnly", availableOnly == true ? 1 : 0);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                books.Add(new Book
                {
                    Id = reader.GetInt32(0),
                    Isbn = reader.GetString(1),
                    Titre = reader.GetString(2),
                    Auteur = reader.GetString(3),
                    CategoryId = reader.GetInt32(4),
                    Categorie = reader.GetString(5),
                    Annee = reader.GetInt32(6),
                    NombreExemplaires = reader.GetInt32(7),
                    ExemplairesDisponibles = reader.GetInt32(8)
                });
            }
            return books;
        }

        public void SaveBook(Book book)
        {
            using var connection = OpenConnection();
            SqlCommand command;
            if (book.Id == 0)
            {
                command = new SqlCommand("INSERT dbo.Livres(ISBN,Titre,Auteur,CategoryId,Annee,NombreExemplaires,ExemplairesDisponibles) VALUES(@isbn,@titre,@auteur,@categoryId,@annee,@total,@available)", connection);
            }
            else
            {
                command = new SqlCommand("UPDATE dbo.Livres SET ISBN=@isbn,Titre=@titre,Auteur=@auteur,CategoryId=@categoryId,Annee=@annee,NombreExemplaires=@total,ExemplairesDisponibles=@available WHERE Id=@id", connection);
                command.Parameters.AddWithValue("@id", book.Id);
            }
            command.Parameters.AddWithValue("@isbn", book.Isbn);
            command.Parameters.AddWithValue("@titre", book.Titre);
            command.Parameters.AddWithValue("@auteur", book.Auteur);
            command.Parameters.AddWithValue("@categoryId", book.CategoryId);
            command.Parameters.AddWithValue("@annee", book.Annee);
            command.Parameters.AddWithValue("@total", book.NombreExemplaires);
            command.Parameters.AddWithValue("@available", book.ExemplairesDisponibles);
            command.ExecuteNonQuery();
        }

        public bool DeleteBook(int id)
        {
            using var connection = OpenConnection();
            using var loanCheck = new SqlCommand("SELECT COUNT(*) FROM dbo.Emprunts WHERE LivreId=@id", connection);
            loanCheck.Parameters.AddWithValue("@id", id);
            if ((int)loanCheck.ExecuteScalar() > 0)
                return false;

            using var command = new SqlCommand("DELETE FROM dbo.Livres WHERE Id=@id", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            return true;
        }
    }
}
