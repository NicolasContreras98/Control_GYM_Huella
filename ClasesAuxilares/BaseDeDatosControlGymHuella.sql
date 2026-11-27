-- ============================================
-- CREAR BASE DE DATOS (PRODUCCIÓN)
-- ============================================
CREATE DATABASE control_gym_huella;
GO

ALTER DATABASE control_gym_huella SET AUTO_CLOSE OFF;
GO

USE control_gym_huella;
GO

-- ============================================
-- TABLAS PRINCIPALES Y DE CONFIGURACIÓN
-- ============================================

CREATE TABLE socios (
    id_socio INT IDENTITY(1,1) PRIMARY KEY,
    dni_socio VARCHAR(20) NULL,
    nombre VARCHAR(30) NOT NULL,
    apellido VARCHAR(30) NOT NULL,
    estado BIT NOT NULL DEFAULT 1, -- 1: Activo, 0: Inactivo
    telefono VARCHAR(25) NULL,
    fecha_nac DATETIME,
    domicilio VARCHAR(100),
    email VARCHAR(50),
    foto VARBINARY(MAX) NULL,
    fecha_creacion DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE huellas_digitales (
    id_huella INT IDENTITY(1,1) PRIMARY KEY,
    id_socio INT NOT NULL,
    huella VARBINARY(MAX) NOT NULL,
    fecha_registro DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (id_socio) REFERENCES socios(id_socio)
);
GO

CREATE TABLE roles (
    id_rol INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL UNIQUE,
    estado BIT NOT NULL DEFAULT 1 -- Borrado lógico
);
GO

CREATE TABLE permisos_rol (
    id_permiso INT IDENTITY(1,1) PRIMARY KEY,
    id_rol INT NOT NULL,
    nombre_modulo VARCHAR(50) NOT NULL,
    puede_ver BIT NOT NULL DEFAULT 0,
    puede_crear BIT NOT NULL DEFAULT 0,
    puede_editar BIT NOT NULL DEFAULT 0,
    puede_desactivar BIT NOT NULL DEFAULT 0, 
    puede_especial BIT NOT NULL DEFAULT 0,
    puede_filtro BIT NOT NULL DEFAULT 0, 
    FOREIGN KEY (id_rol) REFERENCES roles(id_rol),
    CONSTRAINT UQ_Rol_Modulo UNIQUE (id_rol, nombre_modulo)
);
GO

CREATE TABLE perfiles (
    dni VARCHAR(20) PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL,
    apellido VARCHAR(30) NOT NULL,
    telefono VARCHAR(25) NULL,
    fecha_nac DATETIME NOT NULL,
    domicilio VARCHAR(100) NOT NULL,
    email VARCHAR(50) NULL,
    contraseña VARCHAR(100) NOT NULL,
    id_rol INT NOT NULL, 
    estado BIT NOT NULL DEFAULT 1, -- Borrado lógico de usuarios
    foto VARBINARY(MAX) NULL,
    FOREIGN KEY (id_rol) REFERENCES roles(id_rol)
);
GO

-- Índice único filtrado para permitir múltiples perfiles sin email (NULL)
CREATE UNIQUE INDEX UQ_Perfiles_Email ON perfiles(email) WHERE email IS NOT NULL;
GO

CREATE TABLE clientes (
    dni_cliente VARCHAR(20) PRIMARY KEY,
    nombre VARCHAR(50),
    apellido VARCHAR(30),
    telefono VARCHAR(25) NULL,
    domicilio VARCHAR(100),
    email VARCHAR(50)
);
GO

-- ============================================
-- PRODUCTOS Y VENTAS
-- ============================================

CREATE TABLE tipos_productos (
    cod_tipo_producto INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(50),
    estado BIT NOT NULL DEFAULT 1 -- Borrado lógico
);
GO

CREATE TABLE productos (
    cod_producto BIGINT IDENTITY(1,1) PRIMARY KEY,
    cod_tipo_producto INT NOT NULL,
    nombre VARCHAR(50),
    fecha_venc DATETIME,
    precio_costo BIGINT NOT NULL,
    precio_venta BIGINT NOT NULL,
    ganancia BIGINT NOT NULL,
    stock INT NOT NULL,
    stock_minimo INT NOT NULL DEFAULT 5,
    estado BIT NOT NULL DEFAULT 1, -- Borrado lógico
    FOREIGN KEY(cod_tipo_producto) REFERENCES tipos_productos(cod_tipo_producto)
);
GO

CREATE TABLE ventas (
    num_venta INT IDENTITY(1,1) PRIMARY KEY,
    dni_cliente VARCHAR(20) NOT NULL,
    dni VARCHAR(20) NOT NULL,
    fecha DATETIME NOT NULL,
    total BIGINT NOT NULL,
    estado BIT NOT NULL DEFAULT 1, -- Borrado lógico
    FOREIGN KEY(dni_cliente) REFERENCES clientes(dni_cliente),
    FOREIGN KEY(dni) REFERENCES perfiles(dni)
);
GO

CREATE TABLE detalles_ventas (
    num_venta INT NOT NULL,
    cod_producto BIGINT NOT NULL,
    subtotal BIGINT NOT NULL,
    cantidad INT NOT NULL,
    descuento INT,
    FOREIGN KEY(num_venta) REFERENCES ventas(num_venta),
    FOREIGN KEY(cod_producto) REFERENCES productos(cod_producto)
);
GO

-- ============================================
-- MEMBRESÍAS Y CAJA
-- ============================================

CREATE TABLE tipos_membresias (
    cod_tipo_membresia INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    precio BIGINT NOT NULL,
    cantidad_dias INT NOT NULL,
    estado BIT NOT NULL DEFAULT 1 -- Borrado lógico
);
GO

CREATE TABLE membresias (
    cod_membresia INT IDENTITY(1,1) PRIMARY KEY,
    cod_tipo_membresia INT NOT NULL,
    id_socio INT NOT NULL,
    fecha_inicio DATETIME NOT NULL,
    fecha_fin DATETIME NOT NULL,
    estado BIT NOT NULL DEFAULT 1, -- 1=Activa, 0=Inactiva
    FOREIGN KEY(cod_tipo_membresia) REFERENCES tipos_membresias(cod_tipo_membresia),
    FOREIGN KEY(id_socio) REFERENCES socios(id_socio)
);
GO

CREATE TABLE auditoria_membresias (
    id_auditoria INT IDENTITY(1,1) PRIMARY KEY,
    cod_membresia INT NOT NULL,
    dni_empleado VARCHAR(20) NOT NULL,
    fecha_edicion DATETIME NOT NULL DEFAULT GETDATE(),
    detalle VARCHAR(255) NOT NULL,
    FOREIGN KEY (cod_membresia) REFERENCES membresias(cod_membresia),
    FOREIGN KEY (dni_empleado) REFERENCES perfiles(dni)
);
GO

CREATE TABLE Licencias (
    IdLicencia INT IDENTITY(1,1) PRIMARY KEY,
    dni VARCHAR(20) NOT NULL,
    PlanNombre VARCHAR(50) NOT NULL,
    ClaveLicencia VARCHAR(MAX) NOT NULL,
    FechaInicio DATETIME NOT NULL,
    FechaExpiracion DATETIME NOT NULL,
    Estado VARCHAR(50) NOT NULL,
    FOREIGN KEY(dni) REFERENCES perfiles(dni)
);
GO

CREATE TABLE cuotas (
    cod_cuota INT IDENTITY(1,1) PRIMARY KEY,
    cod_membresia INT NOT NULL,
    fecha_pago DATETIME NOT NULL,
    monto BIGINT NOT NULL,
    estado BIT NOT NULL DEFAULT 1, -- Borrado lógico
    FOREIGN KEY(cod_membresia) REFERENCES membresias(cod_membresia)
);
GO

CREATE TABLE asistencias (
    id_asistencia INT IDENTITY(1,1) PRIMARY KEY,
    id_socio INT NOT NULL,
    fecha_asistencia DATETIME DEFAULT GETDATE(),
    FOREIGN KEY(id_socio) REFERENCES socios(id_socio)
);
GO

CREATE TABLE sesiones_caja (
    id_sesion INT IDENTITY(1,1) PRIMARY KEY,
    dni VARCHAR(20) NOT NULL,
    fecha_apertura DATETIME NOT NULL,
    monto_inicial BIGINT NOT NULL,
    fecha_cierre DATETIME NULL,
    monto_final_teorico BIGINT NULL, 
    monto_final_real BIGINT NULL,    
    observaciones VARCHAR(550) NULL, 
    estado VARCHAR(20) NOT NULL DEFAULT 'ABIERTA',
    CONSTRAINT fk_perfil_caja FOREIGN KEY (dni) REFERENCES perfiles(dni)
);
GO

CREATE TABLE movimientos_caja (
    id_movimiento INT IDENTITY(1,1) PRIMARY KEY,
    id_sesion INT NOT NULL,
    tipo VARCHAR(20) NOT NULL,          
    concepto VARCHAR(200) NOT NULL,      
    medio_pago VARCHAR(50) NOT NULL,    
    monto BIGINT NOT NULL,
    fecha DATETIME NOT NULL DEFAULT GETDATE(),
    dni VARCHAR(20) NOT NULL,
    estado BIT NOT NULL DEFAULT 1, -- Borrado lógico
    FOREIGN KEY (id_sesion) REFERENCES sesiones_caja(id_sesion),
    FOREIGN KEY (dni) REFERENCES perfiles(dni)
);
GO

CREATE TABLE finanzas_externas_mensuales (
    id_movimiento_ext INT IDENTITY(1,1) PRIMARY KEY,
    tipo VARCHAR(20) NOT NULL,              -- 'Ingreso' o 'Gasto'
    categoria VARCHAR(50) NOT NULL,         -- 'Sueldo Empleado', 'Sueldo / Ingreso Dueño', 'Plan Social', 'Alquiler / Servicios', etc.
    concepto VARCHAR(200) NOT NULL,
    monto BIGINT NOT NULL,
    mes INT NOT NULL,                       -- 1 a 12
    anio INT NOT NULL,                      -- Ej: 2026
    fecha_registro DATETIME NOT NULL DEFAULT GETDATE(),
    dni_usuario VARCHAR(20) NOT NULL,
    estado BIT NOT NULL DEFAULT 1,          -- Borrado lógico
    FOREIGN KEY (dni_usuario) REFERENCES perfiles(dni)
);
GO

-- ============================================
-- TIPO PARA DETALLES DE VENTA
-- ============================================
CREATE TYPE detalles_ventas_type AS TABLE (
    cod_producto BIGINT,
    subtotal BIGINT,
    cantidad INT,
    descuento INT
);
GO

-- ============================================
-- PROCEDIMIENTOS ALMACENADOS
-- ============================================

-- REALIZAR VENTA
CREATE PROCEDURE sp_RealizarVenta
    @dni_cliente VARCHAR(20),
    @dni VARCHAR(20),
    @id_sesion INT,
    @medio_pago VARCHAR(50),
    @descuento INT,
    @detallesVenta DETALLES_VENTAS_TYPE READONLY,
    @total BIGINT,
    @concepto VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @num_venta INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO ventas (dni_cliente, dni, fecha, total)
        VALUES (@dni_cliente, @dni, GETDATE(), @total);

        SET @num_venta = SCOPE_IDENTITY();

        INSERT INTO detalles_ventas (num_venta, cod_producto, subtotal, cantidad, descuento)
        SELECT 
            @num_venta,
            d.cod_producto,
            (p.precio_venta - (p.precio_venta * d.descuento / 100)) * d.cantidad,
            d.cantidad,
            d.descuento
        FROM @detallesVenta d
        INNER JOIN productos p ON d.cod_producto = p.cod_producto;

        UPDATE p
        SET p.stock = p.stock - d.cantidad
        FROM productos p
        INNER JOIN @detallesVenta d ON p.cod_producto = d.cod_producto;

        INSERT INTO movimientos_caja (id_sesion, tipo, concepto, medio_pago, monto, fecha, dni)
        VALUES (@id_sesion, 'Ingreso', @concepto, @medio_pago, @total, GETDATE(), @dni);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH
END
GO

-- GUARDAR SOCIO CON HUELLA
CREATE PROCEDURE sp_GuardarSocioConHuella
    @dni VARCHAR(20),
    @nombre NVARCHAR(100),
    @apellido NVARCHAR(100),
    @estado BIT,
    @fechaNacimiento DATE,
    @telefono NVARCHAR(25),
    @domicilio NVARCHAR(255),
    @email NVARCHAR(100),
    @huella VARBINARY(MAX) = NULL,
    @foto VARBINARY(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO socios (dni_socio, nombre, apellido, estado, fecha_nac, telefono, domicilio, email, fecha_creacion, foto)
        VALUES (@dni, @nombre, @apellido, @estado, @fechaNacimiento, @telefono, @domicilio, @email, GETDATE(), @foto);

        DECLARE @idSocio INT;
        SET @idSocio = SCOPE_IDENTITY();

        IF @huella IS NOT NULL AND DATALENGTH(@huella) > 0
        BEGIN
            INSERT INTO huellas_digitales (id_socio, huella)
            VALUES (@idSocio, @huella);
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH
END
GO

-- DESACTIVAR SOCIO (Borrado Lógico)
CREATE PROCEDURE sp_DesactivarSocio
    @id_socio INT,
    @DesactivarFinanzas BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE socios SET estado = 0 WHERE id_socio = @id_socio;
        DELETE FROM huellas_digitales WHERE id_socio = @id_socio;

        IF @DesactivarFinanzas = 1
        BEGIN
            UPDATE membresias SET estado = 0 WHERE id_socio = @id_socio AND estado = 1;
            
            UPDATE cuotas SET estado = 0 
            WHERE cod_membresia IN (SELECT cod_membresia FROM membresias WHERE id_socio = @id_socio);
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH
END
GO

-- REGISTRAR CUOTA
CREATE PROCEDURE sp_RegistrarCuota
    @cod_membresia INT,
    @id_sesion INT,
    @dni VARCHAR(20),
    @medio_pago VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @monto BIGINT;
    DECLARE @nombreSocio VARCHAR(100);
    DECLARE @nombreMembresia VARCHAR(50);
    DECLARE @cantidadPagosPrevios INT;
    DECLARE @tipoOperacion VARCHAR(30);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @monto = tm.precio, 
               @nombreSocio = CONCAT(s.nombre, ' ', s.apellido),
               @nombreMembresia = tm.nombre
        FROM membresias m
        INNER JOIN tipos_membresias tm ON m.cod_tipo_membresia = tm.cod_tipo_membresia
        INNER JOIN socios s ON m.id_socio = s.id_socio
        WHERE m.cod_membresia = @cod_membresia;

        SELECT @cantidadPagosPrevios = COUNT(*) FROM cuotas WHERE cod_membresia = @cod_membresia;

        IF @cantidadPagosPrevios = 0
            SET @tipoOperacion = 'Nueva Membresía';
        ELSE
            SET @tipoOperacion = 'Renovación';

        INSERT INTO cuotas (cod_membresia, fecha_pago, monto)
        VALUES (@cod_membresia, GETDATE(), @monto);

        INSERT INTO movimientos_caja (id_sesion, tipo, concepto, medio_pago, monto, fecha, dni)
        VALUES (@id_sesion, 'Ingreso', CONCAT(@tipoOperacion, ' (', @nombreMembresia, ') - Socio: ', @nombreSocio), @medio_pago, @monto, GETDATE(), @dni);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH
END
GO

-- ABRIR CAJA
CREATE PROCEDURE sp_AbrirCaja
    @dni VARCHAR(20),
    @monto_inicial BIGINT,
    @observaciones VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Si ya existe una caja abierta, devolver su ID sin duplicar
    DECLARE @idExistente INT = (SELECT TOP 1 id_sesion FROM sesiones_caja WHERE estado = 'ABIERTA' ORDER BY id_sesion DESC);
    IF @idExistente IS NOT NULL
    BEGIN
        SELECT CAST(@idExistente AS INT) AS id_sesion;
        RETURN;
    END

    INSERT INTO sesiones_caja (dni, fecha_apertura, monto_inicial, observaciones, estado)
    VALUES (@dni, GETDATE(), @monto_inicial, @observaciones, 'ABIERTA');
    
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS id_sesion;
END
GO

-- CERRAR CAJA
CREATE PROCEDURE sp_CerrarCaja
    @id_sesion INT,
    @monto_final_teorico BIGINT,
    @monto_final_real BIGINT,
    @observaciones VARCHAR(255)
AS
BEGIN
    DECLARE @obsCierre VARCHAR(255) = NULLIF(LTRIM(RTRIM(@observaciones)), '');

    UPDATE sesiones_caja
    SET fecha_cierre = GETDATE(),
        monto_final_teorico = @monto_final_teorico,
        monto_final_real = @monto_final_real,
        observaciones = LEFT(
            CASE
                WHEN NULLIF(LTRIM(RTRIM(observaciones)), '') IS NOT NULL AND @obsCierre IS NOT NULL
                    THEN 'Apertura: ' + LTRIM(RTRIM(observaciones)) + ' | Cierre: ' + @obsCierre
                WHEN @obsCierre IS NOT NULL
                    THEN @obsCierre
                ELSE observaciones
            END,
            550
        ),
        estado = 'CERRADA'
    WHERE id_sesion = @id_sesion;
END
GO
        
-- OBTENER MONTO TEÓRICO
CREATE PROCEDURE sp_ObtenerMontoTeorico
    @id_sesion INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @monto_inicial BIGINT = 0;
    DECLARE @total_ventas BIGINT = 0;
    DECLARE @total_cuotas BIGINT = 0;
    DECLARE @total_extras BIGINT = 0;
    DECLARE @total_gastos BIGINT = 0;

    SELECT @monto_inicial = ISNULL(monto_inicial, 0)
    FROM sesiones_caja
    WHERE id_sesion = @id_sesion;

    SELECT
        @total_ventas = ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND concepto LIKE '%Venta%' THEN monto ELSE 0 END), 0),
        @total_cuotas = ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND (concepto LIKE '%Membresía%' OR concepto LIKE '%Renovación%') THEN monto ELSE 0 END), 0),
        @total_extras = ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND concepto NOT LIKE '%Venta%' AND concepto NOT LIKE '%Membresía%' AND concepto NOT LIKE '%Renovación%' THEN monto ELSE 0 END), 0),
        @total_gastos = ISNULL(SUM(CASE WHEN tipo = 'Gasto' THEN monto ELSE 0 END), 0)
    FROM movimientos_caja
    WHERE id_sesion = @id_sesion
      AND estado = 1;

    SELECT 
        @monto_inicial AS MontoInicial,
        @total_ventas AS TotalVentas,
        @total_cuotas AS TotalCuotas,
        @total_extras AS TotalExtras,
        @total_gastos AS TotalGastos,
        (@monto_inicial + @total_ventas + @total_cuotas + @total_extras - @total_gastos) AS MontoTeorico;
END
GO

-- OBTENER ÚLTIMO MONTO FINAL
CREATE PROCEDURE sp_ObtenerUltimoMontoFinal
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 ISNULL(monto_final_real, 0) AS UltimoMonto
    FROM sesiones_caja
    WHERE estado = 'CERRADA'
    ORDER BY id_sesion DESC;
END
GO

-- VERIFICAR CAJA ABIERTA
CREATE PROCEDURE sp_VerificarCajaAbierta
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 
        id_sesion,
        dni,
        fecha_apertura,
        monto_inicial,
        estado
    FROM sesiones_caja
    WHERE estado = 'ABIERTA'
    ORDER BY id_sesion DESC;
END
GO

-- ============================================
-- 🌟 DATOS INICIALES DE PRODUCCIÓN (SIN USUARIOS DE PRUEBA)
-- ============================================

-- 1. Insertar roles por defecto
INSERT INTO roles (nombre, estado) VALUES ('Administrador', 1), ('Empleado', 1);
GO

-- 2. Insertar permisos completos para el Administrador (id_rol = 1)
INSERT INTO permisos_rol (id_rol, nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro)
VALUES 
(1, 'Socios', 1, 1, 1, 1, 1, 1),
(1, 'Membresías', 1, 1, 1, 1, 1, 1),
(1, 'Asistencia', 1, 1, 1, 1, 1, 1),
(1, 'Ventas', 1, 1, 1, 1, 1, 1),
(1, 'Caja', 1, 1, 1, 1, 1, 1),
(1, 'Administración', 1, 1, 1, 1, 1, 1),
(1, 'Configuración', 1, 1, 1, 1, 1, 1);
GO

-- 3. Insertar permisos iniciales para el Empleado (id_rol = 2: solo Crear en Socios y Membresías)
INSERT INTO permisos_rol (id_rol, nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro)
VALUES 
(2, 'Socios', 0, 1, 0, 0, 0, 0),
(2, 'Membresías', 0, 1, 0, 0, 0, 0),
(2, 'Asistencia', 0, 0, 0, 0, 0, 0),
(2, 'Ventas', 0, 0, 0, 0, 0, 0),
(2, 'Caja', 0, 0, 0, 0, 0, 0),
(2, 'Administración', 0, 0, 0, 0, 0, 0),
(2, 'Configuración', 0, 0, 0, 0, 0, 0);
GO