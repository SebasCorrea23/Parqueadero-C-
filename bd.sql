-- Crear base de datos
CREATE DATABASE IF NOT EXISTS ParqueaderoDB;
USE ParqueaderoDB;

-- Crear tabla de usuarios (para login básico con roles)
CREATE TABLE Usuarios (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) NOT NULL UNIQUE,
    Contrasena VARCHAR(100) NOT NULL,
    Rol VARCHAR(20) NOT NULL -- 'Admin' o 'Usuario'
);

-- Insertar dos usuarios de ejemplo
INSERT INTO Usuarios (Nombre, Correo, Contrasena, Rol)
VALUES
('Administrador', 'admin@gmail.com', 'admin1234', 'Admin'),
('Usuario', 'user@gmail.com', 'user1234', 'Usuario');

-- Crear tabla de vehículos
CREATE TABLE Vehiculos (
    Placa VARCHAR(20) NOT NULL,
    Tipo INT NOT NULL, -- 0 = Carro, 1 = Moto (según el enum)
    PRIMARY KEY (Placa)
);

CREATE TABLE Registros (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Placa VARCHAR(20) NOT NULL,
    HoraEntrada DATETIME NOT NULL,
    HoraSalida DATETIME NULL,
    Tarifa INT NOT NULL,
    TotalPagar INT NULL,
    CONSTRAINT FK_Registros_Vehiculos FOREIGN KEY (Placa) REFERENCES Vehiculos(Placa)
);


-- Insertar ejemplos
INSERT INTO Vehiculos (Placa, Tipo, Tarifa) VALUES
('ABC123', 'Carro', 2000.00),
('XYZ987', 'Moto', 1500.00);


drop table vehiculos;

ALTER TABLE Vehiculos 
ADD COLUMN HoraSalida DATETIME NULL,
ADD COLUMN TotalPagar INT NULL;

select*from vehiculos;

