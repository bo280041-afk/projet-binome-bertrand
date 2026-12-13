-- Execute this script with SQL Server Management Studio if LocalDB is unavailable.
IF DB_ID(N'BiblioGest') IS NULL
	CREATE DATABASE [BiblioGest];
GO

USE [BiblioGest];
GO

CREATE TABLE dbo.Categories (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Nom NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.Livres (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	ISBN NVARCHAR(20) NOT NULL UNIQUE,
	Titre NVARCHAR(200) NOT NULL,
	Auteur NVARCHAR(150) NOT NULL,
	CategoryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Categories(Id),
	Annee INT NOT NULL,
	NombreExemplaires INT NOT NULL,
	ExemplairesDisponibles INT NOT NULL,
	CONSTRAINT CK_Livres CHECK (Annee BETWEEN 1000 AND 2100 AND NombreExemplaires >= 0 AND ExemplairesDisponibles >= 0 AND ExemplairesDisponibles <= NombreExemplaires)
);

CREATE TABLE dbo.Adherents (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Matricule NVARCHAR(30) NOT NULL UNIQUE,
	Nom NVARCHAR(100) NOT NULL,
	Prenom NVARCHAR(100) NOT NULL,
	Contact NVARCHAR(255) NOT NULL,
	DateInscription DATE NOT NULL,
	Actif BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Emprunts (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	LivreId INT NOT NULL FOREIGN KEY REFERENCES dbo.Livres(Id),
	AdherentId INT NOT NULL FOREIGN KEY REFERENCES dbo.Adherents(Id),
	DateEmprunt DATE NOT NULL,
	DateRetourPrevue DATE NOT NULL,
	DateRetourReelle DATE NULL
);

INSERT dbo.Categories(Nom) VALUES (N'Roman'), (N'Informatique'), (N'Histoire'), (N'Science');
