-- =====================================================================
--  RentaCar – Script de base de datos (SQLite)
--  Crea la estructura y carga los datos iniciales.
--
--  Uso (desde backend/RentaVehiculos.Api):
--      sqlite3 renta_vehiculos.db < ../../database/script.sql
--  También puede ejecutarse en "DB Browser for SQLite" (pestaña Ejecutar SQL).
--
--  NOTA: la API crea esta misma estructura automáticamente al iniciar
--  (EnsureCreated), por lo que este script es opcional y sirve como
--  documentación / entrega de la base de datos.
-- =====================================================================

PRAGMA foreign_keys = ON;

-- ---------------------------- ESTRUCTURA ------------------------------

CREATE TABLE IF NOT EXISTS "Usuarios" (
    "Id"             INTEGER NOT NULL CONSTRAINT "PK_Usuarios" PRIMARY KEY AUTOINCREMENT,
    "NombreCompleto" TEXT    NOT NULL,
    "Email"          TEXT    NOT NULL,
    "PasswordHash"   TEXT    NOT NULL,
    "Rol"            TEXT    NOT NULL,
    "Activo"         INTEGER NOT NULL,
    "FechaCreacion"  TEXT    NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Usuarios_Email" ON "Usuarios" ("Email");

CREATE TABLE IF NOT EXISTS "Categorias" (
    "Id"          INTEGER NOT NULL CONSTRAINT "PK_Categorias" PRIMARY KEY AUTOINCREMENT,
    "Nombre"      TEXT    NOT NULL,
    "Descripcion" TEXT    NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Categorias_Nombre" ON "Categorias" ("Nombre");

CREATE TABLE IF NOT EXISTS "Clientes" (
    "Id"               INTEGER NOT NULL CONSTRAINT "PK_Clientes" PRIMARY KEY AUTOINCREMENT,
    "NombreCompleto"   TEXT    NOT NULL,
    "Cedula"           TEXT    NOT NULL,
    "Telefono"         TEXT    NOT NULL,
    "Email"            TEXT    NOT NULL,
    "LicenciaConducir" TEXT    NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Clientes_Cedula" ON "Clientes" ("Cedula");

CREATE TABLE IF NOT EXISTS "Vehiculos" (
    "Id"           INTEGER NOT NULL CONSTRAINT "PK_Vehiculos" PRIMARY KEY AUTOINCREMENT,
    "Marca"        TEXT    NOT NULL,
    "Modelo"       TEXT    NOT NULL,
    "Anio"         INTEGER NOT NULL,
    "Placa"        TEXT    NOT NULL,
    "Color"        TEXT    NOT NULL,
    "PrecioPorDia" TEXT    NOT NULL,
    "Estado"       TEXT    NOT NULL,
    "CategoriaId"  INTEGER NOT NULL,
    CONSTRAINT "FK_Vehiculos_Categorias_CategoriaId" FOREIGN KEY ("CategoriaId")
        REFERENCES "Categorias" ("Id") ON DELETE RESTRICT
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Vehiculos_Placa" ON "Vehiculos" ("Placa");
CREATE INDEX IF NOT EXISTS "IX_Vehiculos_CategoriaId" ON "Vehiculos" ("CategoriaId");

CREATE TABLE IF NOT EXISTS "Reservas" (
    "Id"            INTEGER NOT NULL CONSTRAINT "PK_Reservas" PRIMARY KEY AUTOINCREMENT,
    "FechaInicio"   TEXT    NOT NULL,
    "FechaFin"      TEXT    NOT NULL,
    "PrecioPorDia"  TEXT    NOT NULL,
    "Total"         TEXT    NOT NULL,
    "Estado"        TEXT    NOT NULL,
    "FechaCreacion" TEXT    NOT NULL,
    "ClienteId"     INTEGER NOT NULL,
    "VehiculoId"    INTEGER NOT NULL,
    CONSTRAINT "FK_Reservas_Clientes_ClienteId" FOREIGN KEY ("ClienteId")
        REFERENCES "Clientes" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Reservas_Vehiculos_VehiculoId" FOREIGN KEY ("VehiculoId")
        REFERENCES "Vehiculos" ("Id") ON DELETE RESTRICT
);
CREATE INDEX IF NOT EXISTS "IX_Reservas_ClienteId"  ON "Reservas" ("ClienteId");
CREATE INDEX IF NOT EXISTS "IX_Reservas_VehiculoId" ON "Reservas" ("VehiculoId");

-- ---------------------------- DATOS INICIALES -------------------------
-- Contraseñas (hash BCrypt):  admin@rentacar.com = Admin123*   |   empleado@rentacar.com = Empleado123*

INSERT INTO "Usuarios" ("NombreCompleto","Email","PasswordHash","Rol","Activo","FechaCreacion") VALUES
('Administrador','admin@rentacar.com','$2b$11$E23/PC/UpwiAcdPx1txLxufNshk0KOcR5cyS1zInZI/wEcaIjdk0m','Admin',1,'2026-12-21 00:00:00'),
('Empleado Demo','empleado@rentacar.com','$2b$11$yFLuJGB4h2wVsL6kZaJ3iu9Ltkdy/GmU6Dci/U.KIHoAAEDkXaSZy','Empleado',1,'2026-12-21 00:00:00');

INSERT INTO "Categorias" ("Nombre","Descripcion") VALUES
('Económico','Vehículos compactos y de bajo consumo'),
('SUV','Camionetas amplias para familia o terreno difícil'),
('Lujo','Vehículos premium para ocasiones especiales');

INSERT INTO "Vehiculos" ("Marca","Modelo","Anio","Placa","Color","PrecioPorDia","Estado","CategoriaId") VALUES
('Toyota','Corolla',2022,'A123456','Blanco','2500.00','Disponible',1),
('Hyundai','Accent',2021,'A234567','Gris','2200.00','Disponible',1),
('Toyota','RAV4',2023,'G345678','Negro','4500.00','Disponible',2),
('Kia','Sportage',2022,'G456789','Rojo','4200.00','Disponible',2),
('Mercedes-Benz','C200',2023,'A567890','Plata','8500.00','Mantenimiento',3);

INSERT INTO "Clientes" ("NombreCompleto","Cedula","Telefono","Email","LicenciaConducir") VALUES
('Juan Pérez','001-1234567-8','809-555-0101','juan.perez@email.com','LIC-100234'),
('María Gómez','402-7654321-0','829-555-0102','maria.gomez@email.com','LIC-100235'),
('Carlos Ramírez','031-1112223-4','849-555-0103','carlos.ramirez@email.com','LIC-100236');

INSERT INTO "Reservas" ("FechaInicio","FechaFin","PrecioPorDia","Total","Estado","FechaCreacion","ClienteId","VehiculoId") VALUES
('2027-01-10 00:00:00','2027-01-13 00:00:00','2500.00','7500.00','Activa','2026-12-21 00:00:00',1,1),
('2027-01-15 00:00:00','2027-01-20 00:00:00','4500.00','22500.00','Activa','2026-12-21 00:00:00',2,3);
