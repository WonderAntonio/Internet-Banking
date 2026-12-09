use InternetBankingDb

select * from Clientes
select * from Cuentas
select * from Transacciones

BEGIN TRANSACTION;

-- 1. Borrar tablas dependientes primero
DELETE FROM dbo.Transacciones;
DELETE FROM dbo.Cuentas;
DELETE FROM dbo.Clientes;

-- 2. Reiniciar contadores IDENTITY (el próximo ID insertado será 1)
DBCC CHECKIDENT ('dbo.Transacciones', RESEED, 0);
DBCC CHECKIDENT ('dbo.Cuentas', RESEED, 0);
DBCC CHECKIDENT ('dbo.Clientes', RESEED, 0);

COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;

-- Clientes (IDs 1 a 8)
INSERT INTO dbo.Clientes (NombreCompleto, Correo, Telefono) VALUES
(N'Carlos Martínez Peña',    N'carlos.martinez@correo.com', N'809-555-0141'),
(N'Laura Rodríguez Gómez',   N'laura.rodriguez@correo.com', N'809-555-0142'),
(N'Miguel Ángel Santos',     N'miguel.santos@correo.com',   N'829-555-0143'),
(N'Sofía Ramírez Díaz',      N'sofia.ramirez@correo.com',   N'849-555-0144'),
(N'José Luis Hernández',     N'jose.hernandez@correo.com',  N'809-555-0145'),
(N'Valeria Mejía Cruz',      N'valeria.mejia@correo.com',   N'829-555-0146'),
(N'Andrés Felipe Castillo',  N'andres.castillo@correo.com', N'849-555-0147'),
(N'Paola Guzmán Reyes',      N'paola.guzman@correo.com',    N'809-555-0148');

-- Cuentas (IDs 1 a 10; TipoCuenta: 0 = Ahorro, 1 = Corriente)
INSERT INTO dbo.Cuentas (ClienteId, NumeroCuenta, Saldo, TipoCuenta) VALUES
(1, N'010-00101-8',  45200.00, 0),
(1, N'020-00102-1', 125000.00, 1),
(2, N'010-00201-5',  83450.50, 0),
(3, N'010-00301-9',  19800.00, 0),
(3, N'020-00302-7',  64000.00, 1),
(4, N'010-00401-3', 152300.75, 0),
(5, N'010-00501-1',  31200.00, 0),
(6, N'020-00601-4',  94500.25, 1),
(7, N'010-00701-8',  12750.00, 0),
(8, N'010-00801-6',  73890.00, 0);

COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;

INSERT INTO dbo.Transacciones (CuentaOrigenId, CuentaDestinoId, TipoTransaccion, Monto, Fecha) VALUES
(NULL, 1,    0, 10000.00, '2026-11-05 09:10:00'),
(NULL, 3,    0, 15000.00, '2026-11-07 10:25:00'),
(NULL, 6,    0, 25000.00, '2026-11-09 14:00:00'),
(1,    NULL, 1,  2500.00, '2026-11-11 16:15:00'),
(2,    NULL, 1,  8000.00, '2026-11-12 11:40:00'),
(4,    NULL, 1,  1500.00, '2026-11-14 08:50:00'),
(1,    3,    2,  3500.00, '2026-11-16 09:30:00'),
(2,    6,    2, 12000.00, '2026-11-18 15:10:00'),
(3,    1,    2,  1850.50, '2026-11-20 13:20:00'),
(5,    8,    2,  5600.00, '2026-11-22 10:05:00'),
(6,    7,    2,  4100.00, '2026-11-24 17:45:00'),
(7,    9,    2,   950.00, '2026-11-26 12:30:00'),
(8,    10,   2,  7250.25, '2026-11-28 09:00:00'),
(9,    1,    2,  1200.00, '2026-11-30 16:55:00'),
(10,   2,    2,  8900.00, '2026-12-02 14:15:00');

COMMIT TRANSACTION;
GO


SELECT
    r.session_id,
    r.status,
    r.blocking_session_id,
    r.wait_type,
    r.wait_time,
    t.text AS query_text
FROM sys.dm_exec_requests r
CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) t
WHERE r.database_id = DB_ID('InternetBankingDb');