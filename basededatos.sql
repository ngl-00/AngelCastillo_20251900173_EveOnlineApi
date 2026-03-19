CREATE DATABASE EveOnlineDb;
GO

USE EveOnlineDb;
GO

CREATE TABLE Categorias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Naves (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(300) NOT NULL,
    CategoriaId INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Naves_Categorias FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id)
);
GO

INSERT INTO Categorias (Nombre, Activo) VALUES
('Frigate', 1),
('Destroyer', 1),
('Cruiser', 1),
('Battlecruiser', 1),
('Battleship', 1);
GO

INSERT INTO Naves (Nombre, Descripcion, CategoriaId, Activo) VALUES
('Rifter', 'Minmatar combat frigate.', 1, 1),
('Cormorant', 'Caldari tactical destroyer.', 2, 1),
('Caracal', 'Caldari missile cruiser.', 3, 1);
GO
