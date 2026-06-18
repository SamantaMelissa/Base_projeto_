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

-- Criar tabela TipoUsuario
CREATE TABLE TipoUsuario(
    TipoUsuarioID UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    NomeTipo VARCHAR(20) UNIQUE NOT NULL
)
GO

-- Criar tabela Usuario
CREATE TABLE Usuario(
    UsuarioID UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL,
    Email VARCHAR(150) UNIQUE,
    Senha VARBINARY(32),
    TipoUsuarioID UNIQUEIDENTIFIER NOT NULL,

CONSTRAINT Fk_TipoUsuario FOREIGN KEY (TipoUsuarioID)
    REFERENCES TipoUsuario(TipoUsuarioID)
)
GO

-- Criar tabela produto
CREATE TABLE produto (
    id_produto UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    nome VARCHAR(100) NOT NULL UNIQUE,
    quantidade_estoque INT NOT NULL,
    valor_unitario DECIMAL(10,2) NOT NULL,
    data_cadastro DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    data_baixa DATETIME2,
    minimo_estoque INT NOT NULL,
    maximo_estoque INT NOT NULL
);
GO

-- Criar tabela TipoMovimentacao
CREATE TABLE TipoMovimentacao(
    TipoMovimentacaoID UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    NomeTipo VARCHAR(20) UNIQUE NOT NULL
)
GO

-- Criar tabela movimentacao
CREATE TABLE movimentacao (
    id_movimentacao UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    quantidade INT NOT NULL,
    datetime_movimentacao DATETIME NOT NULL DEFAULT GETDATE(),
    usuario_responsavelID UNIQUEIDENTIFIER NOT NULL,
    tipo_movimentacaoID UNIQUEIDENTIFIER NOT NULL,
    produto_ID UNIQUEIDENTIFIER NOT NULL,

CONSTRAINT Fk_UsuarioResponsavel FOREIGN KEY (usuario_responsavelID)
    REFERENCES Usuario(UsuarioID),

CONSTRAINT Fk_TipoMovimentacaoID FOREIGN KEY (tipo_movimentacaoID)
    REFERENCES TipoMovimentacao(TipoMovimentacaoID),

CONSTRAINT Fk_ProdutoID FOREIGN KEY (produto_ID)
    REFERENCES produto(id_produto)
);
GO

INSERT INTO TipoUsuario (NomeTipo) VALUES
('ADMINISTRADOR'),
('OPERADOR');
GO

INSERT INTO TipoMovimentacao (NomeTipo) VALUES
('ENTRADA'),
('SAIDA');
GO