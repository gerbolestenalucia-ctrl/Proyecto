CREATE DATABASE castillo_sombra;
USE castillo_sombra;

-- PARTIDA

CREATE TABLE partida (
    id_partida INT AUTO_INCREMENT PRIMARY KEY,
    fecha_guardado DATETIME NOT NULL,
    tiempo_jugado INT,
    id_habitacion_actual INT,
    FOREIGN KEY (id_habitacion_actual) REFERENCES habitacion(id_habitacion)
);

-- HABITACION

CREATE TABLE habitacion (
    id_habitacion INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    estado VARCHAR(30)
);

-- INVENTARIO

CREATE TABLE inventario (
    id_inventario INT AUTO_INCREMENT PRIMARY KEY,
    id_partida INT NOT NULL UNIQUE,
    FOREIGN KEY (id_partida) REFERENCES partida(id_partida)
       /*al borrar un registro de una tabla principal, se borran automáticamente los registros relacionados de las tablas hijas.*/
        ON DELETE CASCADE
);

-- OBJETO

CREATE TABLE objeto (
    id_objeto INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    utilidad VARCHAR(100),
    tipo ENUM('objeto','objeto_clave') NOT NULL
);

-- ENEMIGO

CREATE TABLE enemigo (
    id_enemigo INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    tipo VARCHAR(50), 
    vida INT
);

-- PISTA

CREATE TABLE pista (
    id_pista INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    descripcion VARCHAR(200)
);

-- RELACION PARTIDA - HABITACION

CREATE TABLE partida_habitacion (
	PRIMARY KEY(id_partida, id_habitacion),
    id_partida INT,
    id_habitacion INT,
    FOREIGN KEY (id_partida) REFERENCES partida(id_partida) ON DELETE CASCADE,
    FOREIGN KEY (id_habitacion) REFERENCES habitacion(id_habitacion) ON DELETE CASCADE
);

-- RELACION PARTIDA - ENEMIGO

CREATE TABLE partida_enemigo (
	PRIMARY KEY(id_partida, id_enemigo),
    id_partida INT,
    id_enemigo INT, 
    FOREIGN KEY (id_partida) REFERENCES partida(id_partida) ON DELETE CASCADE,
    FOREIGN KEY (id_enemigo) REFERENCES enemigo(id_enemigo) ON DELETE CASCADE
);

-- RELACION PARTIDA - PISTA

CREATE TABLE partida_pista (
	PRIMARY KEY(id_partida, id_pista),
    id_partida INT,
    id_pista INT,
    FOREIGN KEY (id_partida) REFERENCES partida(id_partida) ON DELETE CASCADE,
    FOREIGN KEY (id_pista) REFERENCES pista(id_pista) ON DELETE CASCADE
);

-- RELACION INVENTARIO - OBJETO

CREATE TABLE inventario_objeto (
	PRIMARY KEY(id_inventario, id_objeto),
    id_inventario INT,
    id_objeto INT,
    FOREIGN KEY (id_inventario)  REFERENCES inventario(id_inventario) ON DELETE CASCADE,
    FOREIGN KEY (id_objeto) REFERENCES objeto(id_objeto) ON DELETE CASCADE
);