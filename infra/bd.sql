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

create table tipo_usuario(
    id_tipo_usuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nome_tipo_usuario NVARCHAR(100) NOT NULL UNIQUE,
);

CREATE TABLE usuario (
    id_usuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nome NVARCHAR(100) NOT NULL UNIQUE,
    senha NVARCHAR(100) NOT NULL,
    id_tipo_usuario		INT NOT NULL, 

    CONSTRAINT fk_usuario_tipo_usuario FOREIGN KEY (id_tipo_usuario) REFERENCES tipo_usuario(id_tipo_usuario)
);

-- Criar tabela movimentacao
CREATE TABLE movimentacao (
    id_movimentacao INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    tipo VARCHAR(10) NOT NULL,
    quantidade INT NOT NULL,
    id_produto INT NOT NULL,
    id_usuario INT NOT NULL,
    datetime_movimentacao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT chk_tipo CHECK (tipo IN ('ENTRADA', 'SAIDA')),
    CONSTRAINT fk_movimentacao_produto FOREIGN KEY (id_produto) REFERENCES produto(id_produto),
    CONSTRAINT fk_movimentacao_usuario FOREIGN KEY (id_usuario) REFERENCES usuario(id_usuario)
);

-- Inserir dados iniciais
INSERT INTO produto (nome, quantidade_estoque, valor_unitario, minimo_estoque, maximo_estoque) VALUES
('Amaciante de roupas', 100, 0.50, 20, 150),
('Detergente', 25, 18.90, 10, 60),
('Sabao em po', 40, 22.50, 15, 70);

INSERT INTO usuario (nome, senha, id_tipo_usuario) VALUES
('Eduardo', 'edu123', 1);


INSERT INTO movimentacao (tipo, quantidade, id_produto, id_usuario) VALUES
('ENTRADA', 50, 1, 1),
('SAIDA', 10, 1, 1),
('SAIDA', 5, 2, 1);


INSERT INTO tipo_usuario (nome_tipo_usuario) VALUES
('Administrador'),
('Operador');

select * from movimentacao


