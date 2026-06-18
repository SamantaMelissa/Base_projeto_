USE master;
GO

-- Excluir o banco de dados se ele já existir
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'empresa')
BEGIN
    DROP DATABASE empresa;
END;
GO

-- Criar o banco de dados
CREATE DATABASE empresaSAEP;
GO

--Scaffold-DbContext "Server=localhost;Database=VH_Burguer;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Domains -ContextDir Contexts -UseDatabaseNames -NoPluralize

USE empresaSAEP;
GO

-- Excluir tabelas se já existirem (a ordem importa por causa das chaves estrangeiras)
IF OBJECT_ID('dbo.movimentacao', 'U') IS NOT NULL
    DROP TABLE dbo.movimentacao;
GO

IF OBJECT_ID('dbo.produto', 'U') IS NOT NULL
    DROP TABLE dbo.produto;
GO

CREATE TABLE TipoUsuario(
Id_TipoUsuario INT PRIMARY KEY IDENTITY(1,1),
TipoDeUsuario VARCHAR(40) NOT NULL
)

GO

CREATE TABLE Cargo(
Id_Cargo INT PRIMARY KEY IDENTITY(1,1),
TipoCargo VARCHAR(50) NOT NULL
)

GO

DROP TABLE Cargo, TipoUsuario

ALTER TABLE Usuario
DROP CONSTRAINT FK_Id_Cargo
GO
Alter Table Usuario
ADD TipoUsuario VARCHAR(20) NOT NULL
GO
ALTER TABLE Usuario
ADD Cargo VARCHAR(30) NOT NULL

go

CREATE TABLE Usuario(
Id_Usuario INT PRIMARY KEY IDENTITY(1,1),
Nome VARCHAR(70) NOT NULL,
Senha VARCHAR(30) NOT NULL,
Id_TipoUsuario INT NOT NULL,
Id_Cargo INT NOT NULL,
)

GO

CREATE TABLE Estoque
(
Id_Estoque INT PRIMARY KEY IDENTITY(1,1),
Minimo_Estoque INT NOT NULL,
Maximo_Estoque INT NOT NULL
)

CREATE TABLE produto (
    id_produto INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL UNIQUE,
    quantidade_estoque INT NOT NULL,
    valor_unitario DECIMAL(10,2) NOT NULL,
    data_cadastro DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    --minimo_estoque INT NOT NULL,
    --maximo_estoque INT NOT NULL
    id_estoque INT NOT NULL,
    CONSTRAINT FK_IdEstoque_Produto FOREIGN KEY(id_estoque) REFERENCES Estoque(Id_Estoque)
);
GO
-- Criar tabela movimentacao
CREATE TABLE movimentacao (
    id_movimentacao INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    tipo VARCHAR(10) NOT NULL,
    quantidade INT NOT NULL,
    id_produto INT NOT NULL,
    datetime_movimentacao DATETIME NOT NULL DEFAULT GETDATE(),
    Id_Usuario_Responsavel INT NOT NULL,
    CONSTRAINT chk_tipo CHECK (tipo IN ('ENTRADA', 'SAIDA')),
    CONSTRAINT fk_movimentacao_produto FOREIGN KEY (id_produto) REFERENCES produto(id_produto),
    CONSTRAINT FK_Id_Usuario_Responsavel FOREIGN KEY(Id_Usuario_Responsavel) REFERENCES Usuario(Id_Usuario)
);



go


-- Inserir dados iniciais
INSERT INTO produto (nome, quantidade_estoque, valor_unitario, minimo_estoque, maximo_estoque) VALUES
('Amaciante de roupas', 100, 0.50, 20, 150),
('Detergente', 25, 18.90, 10, 60),
('Sabao em po', 40, 22.50, 15, 70);

INSERT INTO movimentacao (tipo, quantidade, id_produto) VALUES
('ENTRADA', 50, 1),
('SAIDA', 10, 1),
('SAIDA', 5, 2);

/*
Scaffold-DbContext "Server=(localdb)\\MSSQLLocalDB;Database=empresaSAEP;Trusted_Connection=True;"Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Context -Context AppDbContext -ContextNamespace Context -NoPluralize
*/


GO


CREATE TRIGGER trg_exclusaoUsuario
ON Usuario
INSTEAD OF DELETE 
AS 
BEGIN
    UPDATE u SET StatusUsuario = 0
    FROM Usuario u
    INNER JOIN deleted d
        ON d.Id_Usuario = u.Id_Usuario
        END
        GO