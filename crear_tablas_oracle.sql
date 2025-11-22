-- =========================================
-- Script Completo para Base de Datos de Peluquería
-- Sistema: PeluqueriaPlus
-- Base de Datos: Oracle SQL Developer
-- Incluye: Tablas, Stored Procedures, Datos de Prueba
-- =========================================

-- =========================================
-- PASO 1: ELIMINAR OBJETOS EXISTENTES
-- =========================================

-- Eliminar stored procedures si existen
BEGIN
   EXECUTE IMMEDIATE 'DROP PROCEDURE SP_REGISTRAR_USUARIO';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP PROCEDURE SP_VALIDAR_LOGIN';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP PROCEDURE SP_CAMBIAR_PASSWORD';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP PROCEDURE SP_DESBLOQUEAR_USUARIO';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

-- Eliminar tablas si existen (en orden correcto por dependencias)
BEGIN
   EXECUTE IMMEDIATE 'DROP TABLE PAGOS CASCADE CONSTRAINTS';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP TABLE CITAS CASCADE CONSTRAINTS';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP TABLE SERVICIOS CASCADE CONSTRAINTS';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP TABLE CLIENTES CASCADE CONSTRAINTS';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP TABLE EMPLEADOS CASCADE CONSTRAINTS';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

BEGIN
   EXECUTE IMMEDIATE 'DROP TABLE USUARIOS CASCADE CONSTRAINTS';
EXCEPTION
   WHEN OTHERS THEN NULL;
END;
/

-- =========================================
-- PASO 2: CREAR TABLAS
-- =========================================

-- Tabla de USUARIOS (Base para todos los usuarios del sistema)
CREATE TABLE USUARIOS (
    ID_USUARIO NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    NOMBRE VARCHAR2(100) NOT NULL,
    APELLIDO VARCHAR2(100) NOT NULL,
    CORREO VARCHAR2(150) UNIQUE NOT NULL,
    TELEFONO VARCHAR2(20),
    USUARIO VARCHAR2(50) UNIQUE NOT NULL,
    PASSWORD VARCHAR2(100) NOT NULL,
    ROL VARCHAR2(50) DEFAULT 'Cliente' CHECK (ROL IN ('Cliente', 'Empleado', 'Administrador')),
    ESTADO CHAR(1) DEFAULT '1' CHECK (ESTADO IN ('0', '1')),
    FECHA_REGISTRO DATE DEFAULT SYSDATE,
    ULTIMO_ACCESO DATE,
    INTENTOS_FALLIDOS NUMBER DEFAULT 0,
    BLOQUEADO CHAR(1) DEFAULT '0' CHECK (BLOQUEADO IN ('0', '1'))
);

-- Tabla de CLIENTES (Extiende usuarios con rol Cliente)
CREATE TABLE CLIENTES (
    ID_CLIENTE NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ID_USUARIO NUMBER NOT NULL,
    SALDO_PENDIENTE NUMBER(10,2) DEFAULT 0,
    FECHA_PRIMERA_VISITA DATE DEFAULT SYSDATE,
    NUMERO_VISITAS NUMBER DEFAULT 0,
    PREFERENCIAS VARCHAR2(500),
    CONSTRAINT FK_CLIENTE_USUARIO FOREIGN KEY (ID_USUARIO) REFERENCES USUARIOS(ID_USUARIO) ON DELETE CASCADE
);

-- Tabla de EMPLEADOS (Extiende usuarios con rol Empleado o Administrador)
CREATE TABLE EMPLEADOS (
    ID_EMPLEADO NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ID_USUARIO NUMBER NOT NULL,
    ESPECIALIDAD VARCHAR2(100),
    FECHA_CONTRATACION DATE DEFAULT SYSDATE,
    SALARIO NUMBER(10,2),
    ACTIVO CHAR(1) DEFAULT '1' CHECK (ACTIVO IN ('0', '1')),
    CONSTRAINT FK_EMPLEADO_USUARIO FOREIGN KEY (ID_USUARIO) REFERENCES USUARIOS(ID_USUARIO) ON DELETE CASCADE
);

-- Tabla de SERVICIOS
CREATE TABLE SERVICIOS (
    ID_SERVICIO NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    NOMBRE VARCHAR2(100) NOT NULL,
    DESCRIPCION VARCHAR2(500),
    DURACION_MINUTOS NUMBER NOT NULL,
    PRECIO NUMBER(10,2) NOT NULL,
    ACTIVO CHAR(1) DEFAULT '1' CHECK (ACTIVO IN ('0', '1'))
);

-- Tabla de CITAS
CREATE TABLE CITAS (
    ID_CITA NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    FECHA DATE NOT NULL,
    HORA VARCHAR2(5) NOT NULL,
    ESTADO VARCHAR2(20) DEFAULT 'Pendiente' CHECK (ESTADO IN ('Pendiente', 'Confirmada', 'Completada', 'Cancelada')),
    OBSERVACIONES VARCHAR2(500),
    ID_CLIENTE NUMBER NOT NULL,
    ID_SERVICIO NUMBER NOT NULL,
    ID_EMPLEADO NUMBER,
    FECHA_CREACION DATE DEFAULT SYSDATE,
    CONSTRAINT FK_CITA_CLIENTE FOREIGN KEY (ID_CLIENTE) REFERENCES CLIENTES(ID_CLIENTE) ON DELETE CASCADE,
    CONSTRAINT FK_CITA_SERVICIO FOREIGN KEY (ID_SERVICIO) REFERENCES SERVICIOS(ID_SERVICIO) ON DELETE CASCADE,
    CONSTRAINT FK_CITA_EMPLEADO FOREIGN KEY (ID_EMPLEADO) REFERENCES EMPLEADOS(ID_EMPLEADO) ON DELETE SET NULL
);

-- Tabla de PAGOS
CREATE TABLE PAGOS (
    ID_PAGO NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ID_CITA NUMBER NOT NULL,
    MONTO NUMBER(10,2) NOT NULL,
    METODO_PAGO VARCHAR2(50) NOT NULL CHECK (METODO_PAGO IN ('Efectivo', 'Tarjeta', 'Transferencia')),
    FECHA_PAGO DATE DEFAULT SYSDATE,
    ESTADO_PAGO VARCHAR2(20) DEFAULT 'Pendiente' CHECK (ESTADO_PAGO IN ('Pendiente', 'Pagado', 'Reembolsado')),
    CONSTRAINT FK_PAGO_CITA FOREIGN KEY (ID_CITA) REFERENCES CITAS(ID_CITA) ON DELETE CASCADE
);

-- =========================================
-- PASO 3: CREAR ÍNDICES
-- =========================================

CREATE INDEX IDX_USUARIOS_CORREO ON USUARIOS(CORREO);
CREATE INDEX IDX_USUARIOS_USUARIO ON USUARIOS(USUARIO);
CREATE INDEX IDX_USUARIOS_ROL ON USUARIOS(ROL);
CREATE INDEX IDX_CLIENTES_USUARIO ON CLIENTES(ID_USUARIO);
CREATE INDEX IDX_EMPLEADOS_USUARIO ON EMPLEADOS(ID_USUARIO);
CREATE INDEX IDX_CITAS_FECHA ON CITAS(FECHA);
CREATE INDEX IDX_CITAS_CLIENTE ON CITAS(ID_CLIENTE);
CREATE INDEX IDX_CITAS_ESTADO ON CITAS(ESTADO);
CREATE INDEX IDX_PAGOS_CITA ON PAGOS(ID_CITA);

-- =========================================
-- PASO 4: CREAR STORED PROCEDURES
-- =========================================

-- Procedimiento para registrar usuario
CREATE OR REPLACE PROCEDURE SP_REGISTRAR_USUARIO (
    p_nombre IN VARCHAR2,
    p_apellido IN VARCHAR2,
    p_correo IN VARCHAR2,
    p_telefono IN VARCHAR2,
    p_usuario IN VARCHAR2,
    p_password IN VARCHAR2,
    p_rol IN VARCHAR2,
    p_resultado OUT VARCHAR2,
    p_id_usuario OUT NUMBER
)
AS
    v_count NUMBER;
    v_id_usuario NUMBER;
    v_id_cliente NUMBER;
    v_id_empleado NUMBER;
BEGIN
    -- Validar si el correo ya existe
    SELECT COUNT(*) INTO v_count FROM USUARIOS WHERE CORREO = p_correo;
    IF v_count > 0 THEN
        p_resultado := 'ERROR:El correo electrónico ya está registrado';
        p_id_usuario := -1;
        RETURN;
    END IF;

    -- Validar si el nombre de usuario ya existe
    SELECT COUNT(*) INTO v_count FROM USUARIOS WHERE USUARIO = p_usuario;
    IF v_count > 0 THEN
        p_resultado := 'ERROR:El nombre de usuario ya está en uso';
        p_id_usuario := -1;
        RETURN;
    END IF;

    -- Insertar usuario
    INSERT INTO USUARIOS (NOMBRE, APELLIDO, CORREO, TELEFONO, USUARIO, PASSWORD, ROL, ESTADO)
    VALUES (p_nombre, p_apellido, p_correo, p_telefono, p_usuario, p_password, p_rol, '1')
    RETURNING ID_USUARIO INTO v_id_usuario;

    -- Si es Cliente, crear registro en tabla CLIENTES
    IF p_rol = 'Cliente' THEN
        INSERT INTO CLIENTES (ID_USUARIO, SALDO_PENDIENTE, NUMERO_VISITAS)
        VALUES (v_id_usuario, 0, 0)
        RETURNING ID_CLIENTE INTO v_id_cliente;
    END IF;

    -- Si es Empleado o Administrador, crear registro en tabla EMPLEADOS
    IF p_rol IN ('Empleado', 'Administrador') THEN
        INSERT INTO EMPLEADOS (ID_USUARIO, FECHA_CONTRATACION, ACTIVO)
        VALUES (v_id_usuario, SYSDATE, '1')
        RETURNING ID_EMPLEADO INTO v_id_empleado;
    END IF;

    COMMIT;

    p_resultado := 'OK:Usuario registrado exitosamente';
    p_id_usuario := v_id_usuario;

EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        p_resultado := 'ERROR:' || SQLERRM;
        p_id_usuario := -1;
END SP_REGISTRAR_USUARIO;
/

-- Procedimiento para validar login
CREATE OR REPLACE PROCEDURE SP_VALIDAR_LOGIN (
    p_usuario IN VARCHAR2,
    p_password IN VARCHAR2,
    p_resultado OUT VARCHAR2,
    p_id_usuario OUT NUMBER,
    p_nombre OUT VARCHAR2,
    p_rol OUT VARCHAR2
)
AS
    v_id_usuario NUMBER;
    v_nombre VARCHAR2(100);
    v_apellido VARCHAR2(100);
    v_password VARCHAR2(100);
    v_rol VARCHAR2(50);
    v_estado CHAR(1);
    v_bloqueado CHAR(1);
    v_intentos NUMBER;
BEGIN
    -- Buscar usuario
    SELECT ID_USUARIO, NOMBRE, APELLIDO, PASSWORD, ROL, ESTADO, BLOQUEADO, INTENTOS_FALLIDOS
    INTO v_id_usuario, v_nombre, v_apellido, v_password, v_rol, v_estado, v_bloqueado, v_intentos
    FROM USUARIOS
    WHERE USUARIO = p_usuario;

    -- Verificar si está bloqueado
    IF v_bloqueado = '1' THEN
        p_resultado := 'ERROR:Usuario bloqueado. Contacte al administrador';
        p_id_usuario := -1;
        p_nombre := NULL;
        p_rol := NULL;
        RETURN;
    END IF;

    -- Verificar si está activo
    IF v_estado = '0' THEN
        p_resultado := 'ERROR:Usuario inactivo';
        p_id_usuario := -1;
        p_nombre := NULL;
        p_rol := NULL;
        RETURN;
    END IF;

    -- Validar contraseña
    IF v_password = p_password THEN
        -- Login exitoso
        UPDATE USUARIOS
        SET ULTIMO_ACCESO = SYSDATE, INTENTOS_FALLIDOS = 0
        WHERE ID_USUARIO = v_id_usuario;

        COMMIT;

        p_resultado := 'OK:Login exitoso';
        p_id_usuario := v_id_usuario;
        p_nombre := v_nombre || ' ' || v_apellido;
        p_rol := v_rol;
    ELSE
        -- Contraseña incorrecta
        v_intentos := v_intentos + 1;

        -- Bloquear si alcanza 5 intentos
        IF v_intentos >= 5 THEN
            UPDATE USUARIOS
            SET INTENTOS_FALLIDOS = v_intentos, BLOQUEADO = '1'
            WHERE ID_USUARIO = v_id_usuario;

            COMMIT;

            p_resultado := 'ERROR:Usuario bloqueado por múltiples intentos fallidos';
        ELSE
            UPDATE USUARIOS
            SET INTENTOS_FALLIDOS = v_intentos
            WHERE ID_USUARIO = v_id_usuario;

            COMMIT;

            p_resultado := 'ERROR:Contraseña incorrecta. Intento ' || v_intentos || ' de 5';
        END IF;

        p_id_usuario := -1;
        p_nombre := NULL;
        p_rol := NULL;
    END IF;

EXCEPTION
    WHEN NO_DATA_FOUND THEN
        p_resultado := 'ERROR:Usuario no encontrado';
        p_id_usuario := -1;
        p_nombre := NULL;
        p_rol := NULL;
    WHEN OTHERS THEN
        ROLLBACK;
        p_resultado := 'ERROR:' || SQLERRM;
        p_id_usuario := -1;
        p_nombre := NULL;
        p_rol := NULL;
END SP_VALIDAR_LOGIN;
/

-- Procedimiento para cambiar contraseña
CREATE OR REPLACE PROCEDURE SP_CAMBIAR_PASSWORD (
    p_id_usuario IN NUMBER,
    p_password_actual IN VARCHAR2,
    p_password_nueva IN VARCHAR2,
    p_resultado OUT VARCHAR2
)
AS
    v_password_actual VARCHAR2(100);
BEGIN
    -- Verificar contraseña actual
    SELECT PASSWORD INTO v_password_actual
    FROM USUARIOS
    WHERE ID_USUARIO = p_id_usuario;

    IF v_password_actual != p_password_actual THEN
        p_resultado := 'ERROR:La contraseña actual no es correcta';
        RETURN;
    END IF;

    -- Actualizar contraseña
    UPDATE USUARIOS
    SET PASSWORD = p_password_nueva
    WHERE ID_USUARIO = p_id_usuario;

    COMMIT;

    p_resultado := 'OK:Contraseña actualizada exitosamente';

EXCEPTION
    WHEN NO_DATA_FOUND THEN
        p_resultado := 'ERROR:Usuario no encontrado';
    WHEN OTHERS THEN
        ROLLBACK;
        p_resultado := 'ERROR:' || SQLERRM;
END SP_CAMBIAR_PASSWORD;
/

-- Procedimiento para desbloquear usuario
CREATE OR REPLACE PROCEDURE SP_DESBLOQUEAR_USUARIO (
    p_id_usuario IN NUMBER,
    p_resultado OUT VARCHAR2
)
AS
BEGIN
    UPDATE USUARIOS
    SET BLOQUEADO = '0', INTENTOS_FALLIDOS = 0
    WHERE ID_USUARIO = p_id_usuario;

    IF SQL%ROWCOUNT > 0 THEN
        COMMIT;
        p_resultado := 'OK:Usuario desbloqueado exitosamente';
    ELSE
        p_resultado := 'ERROR:Usuario no encontrado';
    END IF;

EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        p_resultado := 'ERROR:' || SQLERRM;
END SP_DESBLOQUEAR_USUARIO;
/

-- =========================================
-- PASO 5: INSERTAR DATOS DE PRUEBA
-- =========================================

-- Insertar usuarios administrador y empleados
DECLARE
    v_id_usuario NUMBER;
    v_resultado VARCHAR2(500);
BEGIN
    -- Usuario Administrador
    SP_REGISTRAR_USUARIO(
        'Admin',
        'Sistema',
        'admin@peluqueriaplus.com',
        '3001234567',
        'admin',
        'admin123',
        'Administrador',
        v_resultado,
        v_id_usuario
    );

    -- Empleado 1
    SP_REGISTRAR_USUARIO(
        'Carlos',
        'Martínez',
        'carlos.martinez@peluqueriaplus.com',
        '3201112233',
        'carlos.m',
        'carlos123',
        'Empleado',
        v_resultado,
        v_id_usuario
    );

    -- Empleado 2
    SP_REGISTRAR_USUARIO(
        'Laura',
        'Sánchez',
        'laura.sanchez@peluqueriaplus.com',
        '3154445566',
        'laura.s',
        'laura123',
        'Empleado',
        v_resultado,
        v_id_usuario
    );

    -- Cliente 1
    SP_REGISTRAR_USUARIO(
        'María',
        'García',
        'maria.garcia@email.com',
        '3001234567',
        'maria.g',
        'maria123',
        'Cliente',
        v_resultado,
        v_id_usuario
    );

    -- Cliente 2
    SP_REGISTRAR_USUARIO(
        'Juan',
        'Pérez',
        'juan.perez@email.com',
        '3009876543',
        'juan.p',
        'juan123',
        'Cliente',
        v_resultado,
        v_id_usuario
    );

    -- Cliente 3
    SP_REGISTRAR_USUARIO(
        'Ana',
        'Rodríguez',
        'ana.rodriguez@email.com',
        '3105551234',
        'ana.r',
        'ana123',
        'Cliente',
        v_resultado,
        v_id_usuario
    );

    COMMIT;
END;
/

-- Actualizar datos adicionales de empleados
UPDATE EMPLEADOS SET ESPECIALIDAD = 'Estilista Senior', SALARIO = 2500000 
WHERE ID_USUARIO = (SELECT ID_USUARIO FROM USUARIOS WHERE USUARIO = 'carlos.m');

UPDATE EMPLEADOS SET ESPECIALIDAD = 'Colorista', SALARIO = 2200000 
WHERE ID_USUARIO = (SELECT ID_USUARIO FROM USUARIOS WHERE USUARIO = 'laura.s');

-- Insertar servicios de ejemplo
INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Corte de Cabello Hombre', 'Corte de cabello clásico o moderno para hombre', 30, 25000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Corte de Cabello Mujer', 'Corte de cabello con estilo personalizado', 45, 35000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Tinte Completo', 'Coloración completa del cabello con productos premium', 90, 80000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Mechas', 'Mechas californianas o babylights', 120, 95000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Manicure', 'Arreglo de uñas de manos con esmaltado', 45, 30000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Pedicure', 'Arreglo de uñas de pies con esmaltado', 60, 35000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Tratamiento Capilar', 'Hidratación profunda con queratina', 60, 50000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Alisado Permanente', 'Alisado brasileño con queratina', 180, 150000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Peinado para Eventos', 'Peinado elegante para eventos especiales', 60, 45000, '1');

INSERT INTO SERVICIOS (NOMBRE, DESCRIPCION, DURACION_MINUTOS, PRECIO, ACTIVO) VALUES 
('Barba y Bigote', 'Arreglo y diseño de barba', 30, 20000, '1');

-- Insertar citas de ejemplo
INSERT INTO CITAS (FECHA, HORA, ESTADO, OBSERVACIONES, ID_CLIENTE, ID_SERVICIO, ID_EMPLEADO) VALUES 
(SYSDATE + 1, '10:00', 'Confirmada', 'Cliente prefiere estilo moderno', 1, 1, 1);

INSERT INTO CITAS (FECHA, HORA, ESTADO, OBSERVACIONES, ID_CLIENTE, ID_SERVICIO, ID_EMPLEADO) VALUES 
(SYSDATE + 1, '14:30', 'Pendiente', 'Primera vez en el salón', 2, 3, 2);

INSERT INTO CITAS (FECHA, HORA, ESTADO, OBSERVACIONES, ID_CLIENTE, ID_SERVICIO, ID_EMPLEADO) VALUES 
(SYSDATE + 2, '16:00', 'Confirmada', 'Cliente regular', 3, 5, 1);

INSERT INTO CITAS (FECHA, HORA, ESTADO, OBSERVACIONES, ID_CLIENTE, ID_SERVICIO, ID_EMPLEADO) VALUES 
(SYSDATE + 3, '11:00', 'Pendiente', NULL, 1, 2, 2);

-- Confirmar todos los cambios
COMMIT;

-- =========================================
-- PASO 6: MOSTRAR RESUMEN
-- =========================================

-- Mostrar usuarios creados
SELECT 'USUARIOS CREADOS:' AS INFO FROM DUAL;
SELECT U.ID_USUARIO, U.NOMBRE, U.APELLIDO, U.USUARIO, U.ROL, U.ESTADO 
FROM USUARIOS U
ORDER BY U.ROL, U.NOMBRE;

-- Mostrar clientes
SELECT 'CLIENTES:' AS INFO FROM DUAL;
SELECT C.ID_CLIENTE, U.NOMBRE || ' ' || U.APELLIDO AS NOMBRE_COMPLETO, 
       C.SALDO_PENDIENTE, C.NUMERO_VISITAS
FROM CLIENTES C
INNER JOIN USUARIOS U ON C.ID_USUARIO = U.ID_USUARIO
ORDER BY C.ID_CLIENTE;

-- Mostrar empleados
SELECT 'EMPLEADOS:' AS INFO FROM DUAL;
SELECT E.ID_EMPLEADO, U.NOMBRE || ' ' || U.APELLIDO AS NOMBRE_COMPLETO, 
       E.ESPECIALIDAD, U.ROL, E.SALARIO
FROM EMPLEADOS E
INNER JOIN USUARIOS U ON E.ID_USUARIO = U.ID_USUARIO
ORDER BY E.ID_EMPLEADO;

-- Mostrar servicios
SELECT 'SERVICIOS:' AS INFO FROM DUAL;
SELECT ID_SERVICIO, NOMBRE, DURACION_MINUTOS, PRECIO, ACTIVO
FROM SERVICIOS
ORDER BY ID_SERVICIO;

-- Mostrar citas
SELECT 'CITAS:' AS INFO FROM DUAL;
SELECT C.ID_CITA, C.FECHA, C.HORA, 
       U.NOMBRE || ' ' || U.APELLIDO AS CLIENTE,
       S.NOMBRE AS SERVICIO,
       E_USER.NOMBRE || ' ' || E_USER.APELLIDO AS EMPLEADO,
       C.ESTADO
FROM CITAS C
INNER JOIN CLIENTES CL ON C.ID_CLIENTE = CL.ID_CLIENTE
INNER JOIN USUARIOS U ON CL.ID_USUARIO = U.ID_USUARIO
INNER JOIN SERVICIOS S ON C.ID_SERVICIO = S.ID_SERVICIO
LEFT JOIN EMPLEADOS E ON C.ID_EMPLEADO = E.ID_EMPLEADO
LEFT JOIN USUARIOS E_USER ON E.ID_USUARIO = E_USER.ID_USUARIO
ORDER BY C.FECHA, C.HORA;

-- =========================================
-- FIN DEL SCRIPT
-- =========================================

-- Mensaje final
SELECT '=========================================' AS INFO FROM DUAL
UNION ALL
SELECT 'SCRIPT EJECUTADO EXITOSAMENTE' AS INFO FROM DUAL
UNION ALL
SELECT '=========================================' AS INFO FROM DUAL
UNION ALL
SELECT 'CREDENCIALES DE PRUEBA:' AS INFO FROM DUAL
UNION ALL
SELECT 'Administrador: admin / admin123' AS INFO FROM DUAL
UNION ALL
SELECT 'Empleado: carlos.m / carlos123' AS INFO FROM DUAL
UNION ALL
SELECT 'Empleado: laura.s / laura123' AS INFO FROM DUAL
UNION ALL
SELECT 'Cliente: maria.g / maria123' AS INFO FROM DUAL
UNION ALL
SELECT 'Cliente: juan.p / juan123' AS INFO FROM DUAL
UNION ALL
SELECT 'Cliente: ana.r / ana123' AS INFO FROM DUAL
UNION ALL
SELECT '=========================================' AS INFO FROM DUAL;
