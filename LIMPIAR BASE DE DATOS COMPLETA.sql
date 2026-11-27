USE control_gym_huella;
GO

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Tablas dependientes de nivel profundo
    DELETE FROM detalles_ventas;
    DELETE FROM auditoria_membresias;
    DELETE FROM cuotas;
    DELETE FROM movimientos_caja;
    DELETE FROM finanzas_externas_mensuales;
    DELETE FROM asistencias;
    
    -- 2. Tablas transaccionales principales
    DELETE FROM ventas;
    DELETE FROM sesiones_caja;
    DELETE FROM membresias;
    DELETE FROM huellas_digitales;
    DELETE FROM productos;

    -- 3. Tablas de catálogo, licencias y perfiles (¡Borrando todo sin excepciones!)
    DELETE FROM tipos_productos;
    DELETE FROM tipos_membresias;
    DELETE FROM socios;
    DELETE FROM clientes;
    DELETE FROM Licencias;
    DELETE FROM permisos_rol;
    DELETE FROM perfiles;
    DELETE FROM roles;

    -- =========================================================================
    -- REINICIAR TODOS LOS CONTADORES IDENTITY A 0
    -- =========================================================================
    DBCC CHECKIDENT ('socios', RESEED, 0);
    DBCC CHECKIDENT ('huellas_digitales', RESEED, 0);
    DBCC CHECKIDENT ('roles', RESEED, 0);
    DBCC CHECKIDENT ('permisos_rol', RESEED, 0);
    DBCC CHECKIDENT ('tipos_productos', RESEED, 0);
    DBCC CHECKIDENT ('productos', RESEED, 0);
    DBCC CHECKIDENT ('ventas', RESEED, 0);
    DBCC CHECKIDENT ('tipos_membresias', RESEED, 0);
    DBCC CHECKIDENT ('membresias', RESEED, 0);
    DBCC CHECKIDENT ('auditoria_membresias', RESEED, 0);
    DBCC CHECKIDENT ('Licencias', RESEED, 0);
    DBCC CHECKIDENT ('cuotas', RESEED, 0);
    DBCC CHECKIDENT ('asistencias', RESEED, 0);
    DBCC CHECKIDENT ('sesiones_caja', RESEED, 0);
    DBCC CHECKIDENT ('movimientos_caja', RESEED, 0);
    DBCC CHECKIDENT ('finanzas_externas_mensuales', RESEED, 0);

    COMMIT TRANSACTION;
    PRINT '✅ ¡Base de datos vaciada al 100%. Sin usuarios genéricos ni datos de prueba!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '❌ Error al vaciar la base de datos. Se ejecutó un Rollback completo.';
    THROW;
END CATCH;
GO