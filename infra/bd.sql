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



CREATE TABLE tipoUsuario(
id_tipo_usuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
nomeTipo VARCHAR(30)
);


CREATE TABLE usuario(
    id_usuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nome VARCHAR(100),
    email VARCHAR(100),
    senha VARCHAR(100),
    id_tipo_do_usuario INT NOT NULL,
    CONSTRAINT id_tipo_usuario FOREIGN KEY (id_tipo_do_usuario) REFERENCES tipoUsuario(id_tipo_usuario)
);


-- Criar tabela movimentacao
CREATE TABLE movimentacao (
    id_movimentacao INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    tipo VARCHAR(10) NOT NULL,
    quantidade INT NOT NULL,
    id_produto INT NOT NULL,
    id_responsavel INT NOT NULL,
    datetime_movimentacao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT chk_tipo CHECK (tipo IN ('ENTRADA', 'SAIDA')),
    CONSTRAINT fk_responsavel FOREIGN KEY (id_responsavel) REFERENCES usuario(id_usuario),
    CONSTRAINT fk_movimentacao_produto FOREIGN KEY (id_produto) REFERENCES produto(id_produto)
);
GO

CREATE TABLE log_movimentacao(
    id_log INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    data_alteracao DATETIME,
    id_movimentacao INT NOT NULL,
    id_responsavel INT NOT NULL,
    CONSTRAINT id_movimentacao FOREIGN KEY (id_movimentacao) REFERENCES movimentacao(id_movimentacao),
    CONSTRAINT id_usuario_responsavel FOREIGN KEY (id_responsavel) REFERENCES usuario(id_usuario)
);
GO


-- Inserir dados iniciais
INSERT INTO produto (nome, quantidade_estoque, valor_unitario, minimo_estoque, maximo_estoque) VALUES
('Amaciante de roupas', 100, 0.50, 20, 150),
('Detergente', 25, 18.90, 10, 60),
('Sabao em po', 40, 22.50, 15, 70);

INSERT INTO tipoUsuario(nomeTipo)
VALUES
('Operador de Almoxarifado'),
('Administrador do Sistema')

INSERT INTO usuario( nome, email, senha, id_tipo_do_usuario)
VALUES
('Roberto','teste@gmail.com', '123', 1);
GO

INSERT INTO movimentacao (tipo, quantidade, id_produto, id_responsavel) VALUES
('ENTRADA', 50, 1, 1),
('SAIDA', 10, 1,1),
('SAIDA', 5, 2,1);
GO



CREATE TRIGGER trg_movimentacao
    ON movimentacao
	AFTER INSERT
	AS
	BEGIN
		INSERT INTO log_movimentacao(data_alteracao, id_movimentacao , id_responsavel)
		SELECT GETDATE(), id_movimentacao, id_responsavel FROM inserted
	END
GO
    
    
