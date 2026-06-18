USE master;
GO

-- Excluir o banco de dados se ele já existir
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'empresa')
BEGIN
    DROP DATABASE empresa;
END;
GO

-- Criar o banco de dados
CREATE DATABASE empresa;
GO

USE empresa;
GO

-- Excluir tabelas se já existirem (a ordem importa por causa das chaves estrangeiras)
IF OBJECT_ID('dbo.movimentacao', 'U') IS NOT NULL
    DROP TABLE dbo.movimentacao;
GO

IF OBJECT_ID('dbo.produto', 'U') IS NOT NULL
    DROP TABLE dbo.produto;
GO

-- Criar tabela produto
CREATE TABLE produto (
    id_produto INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL UNIQUE,
    quantidade_estoque INT NOT NULL,
    valor_unitario DECIMAL(10,2) NOT NULL,
    data_cadastro DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    minimo_estoque INT NOT NULL,
    maximo_estoque INT NOT NULL
);

-- Criar tabela movimentacao
CREATE TABLE movimentacao (
    iod_mvimentacao INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    tipo VARCHAR(10) NOT NULL,
    quantidade INT NOT NULL,
    id_produto INT NOT NULL,
    datetime_movimentacao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT chk_tipo CHECK (tipo IN ('ENTRADA', 'SAIDA')),
    CONSTRAINT fk_movimentacao_produto FOREIGN KEY (id_produto) REFERENCES produto(id_produto)
);

-- Inserir dados iniciais
INSERT INTO produto (nome, quantidade_estoque, valor_unitario, minimo_estoque, maximo_estoque) VALUES
('Amaciante de roupas', 100, 0.50, 20, 150),
('Detergente', 25, 18.90, 10, 60),
('Sabao em po', 40, 22.50, 15, 70);

INSERT INTO movimentacao (tipo, quantidade, id_produto) VALUES
('ENTRADA', 50, 1),
('SAIDA', 10, 1),
('SAIDA', 5, 2);


CREATE TABLE tipoUsuario (
    tipoUsuarioID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nomeTipo VARCHAR(50) UNIQUE NOT NULL
    );

CREATE TABLE usuario (
    usuarioID INT IDENTITY(1,1) NOT NULL PRIMARY KEY, 
    nome VARCHAR(150) NOT NULL,
    cpf VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    senha VARBINARY(32) NOT NULL,
    tipoUsuarioID INT NOT NULL,

    CONSTRAINT fk_usuario_tipoUsuario 
        FOREIGN KEY (tipoUsuarioID) REFERENCES tipoUsuario(tipoUsuarioID)
);

select * from usuario;

