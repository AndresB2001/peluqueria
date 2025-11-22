# PeluqueriaPlus - Sistema de Gestión de Peluquería

## ✅ PROYECTO ARREGLADO Y LISTO PARA USAR

Este proyecto ha sido completamente arreglado y ahora incluye:

### 🔧 Correcciones Realizadas

1. **Script SQL Completo**:
   - ✅ Tabla USUARIOS con sistema de autenticación
   - ✅ Tabla CLIENTES vinculada a usuarios
   - ✅ Tabla EMPLEADOS vinculada a usuarios
   - ✅ Stored Procedures para registro y login
   - ✅ Datos de prueba con usuarios de todos los roles

2. **Sistema de Registro de Usuarios**:
   - ✅ Soporte para 3 tipos de usuario:
     - **Cliente**: Usuarios regulares del sistema
     - **Empleado**: Personal de la peluquería
     - **Administrador**: Gestión completa del sistema
   
3. **Base de Datos**:
   - ✅ Todas las tablas necesarias
   - ✅ Relaciones correctas entre tablas
   - ✅ Índices para optimización
   - ✅ Datos de ejemplo para pruebas

## 📋 Instrucciones de Instalación

### Paso 1: Configurar Oracle
1. Asegúrate de tener Oracle instalado y funcionando
2. Abre **Oracle SQL Developer**
3. Conéctate a tu base de datos

### Paso 2: Ejecutar el Script SQL
1. Abre el archivo `crear_tablas_oracle.sql` en SQL Developer
2. Selecciona todo el contenido (Ctrl+A)
3. Ejecuta el script (F5 o botón "Ejecutar Script")
4. Espera a que termine (verás mensajes de confirmación)

### Paso 3: Verificar la Instalación
El script mostrará al final:
- Lista de usuarios creados
- Lista de clientes
- Lista de empleados
- Lista de servicios
- Lista de citas

### Paso 4: Configurar la Aplicación
1. Abre el proyecto en Visual Studio
2. Verifica la cadena de conexión en `ConexionOracle.cs`
3. Asegúrate de que apunte a tu base de datos Oracle
4. Compila y ejecuta el proyecto

## 👥 Usuarios de Prueba

El sistema viene con los siguientes usuarios pre-creados:

### Administrador
- **Usuario**: `admin`
- **Contraseña**: `admin123`
- **Rol**: Administrador

### Empleados
- **Usuario**: `carlos.m`
- **Contraseña**: `carlos123`
- **Rol**: Empleado
- **Especialidad**: Estilista Senior

- **Usuario**: `laura.s`
- **Contraseña**: `laura123`
- **Rol**: Empleado
- **Especialidad**: Colorista

### Clientes
- **Usuario**: `maria.g`
- **Contraseña**: `maria123`
- **Rol**: Cliente

- **Usuario**: `juan.p`
- **Contraseña**: `juan123`
- **Rol**: Cliente

- **Usuario**: `ana.r`
- **Contraseña**: `ana123`
- **Rol**: Cliente

## 🎯 Características del Sistema

### Sistema de Autenticación
- Login seguro con validación de credenciales
- Bloqueo automático después de 5 intentos fallidos
- Registro de último acceso
- Gestión de roles y permisos

### Gestión de Usuarios
- Registro con validación de datos
- Selección de rol: Cliente, Empleado o Administrador
- Los clientes se registran automáticamente en la tabla CLIENTES
- Los empleados y administradores se registran en la tabla EMPLEADOS

### Gestión de Citas
- Programación de citas
- Asignación de servicios
- Asignación de empleados
- Estados: Pendiente, Confirmada, Completada, Cancelada

### Gestión de Servicios
- Catálogo de servicios
- Precios y duración
- Activación/desactivación

### Gestión de Pagos
- Registro de pagos por cita
- Métodos: Efectivo, Tarjeta, Transferencia
- Estados: Pendiente, Pagado, Reembolsado

## 🗄️ Estructura de la Base de Datos

```
USUARIOS (Base para todos los usuarios)
├── CLIENTES (Hereda de USUARIOS con ROL='Cliente')
└── EMPLEADOS (Hereda de USUARIOS con ROL='Empleado' o 'Administrador')

SERVICIOS

CITAS
├── FK a CLIENTES
├── FK a SERVICIOS
└── FK a EMPLEADOS

PAGOS
└── FK a CITAS
```

## 🔐 Seguridad

- Contraseñas almacenadas (en producción usar hash)
- Validación de roles antes de cada operación
- Control de intentos fallidos de login
- Bloqueo automático de usuarios

## 📞 Soporte

Si tienes problemas:
1. Verifica que Oracle esté ejecutándose
2. Verifica la cadena de conexión
3. Asegúrate de que el script SQL se ejecutó completamente
4. Revisa los logs de errores en SQL Developer

## 📝 Notas Importantes

1. **Primer Uso**: Ejecuta el script SQL completo antes de usar la aplicación
2. **Roles**: Al registrar usuarios, selecciona el rol apropiado
3. **Bloqueos**: Si un usuario se bloquea, un administrador debe desbloquearlo
4. **Datos de Prueba**: Los usuarios de prueba pueden eliminarse después de las pruebas

## ✨ Mejoras Implementadas

- ✅ Script SQL completo y funcional
- ✅ Sistema de roles corregido (Cliente, Empleado, Administrador)
- ✅ Stored Procedures para operaciones seguras
- ✅ Datos de prueba para cada rol
- ✅ Relaciones correctas entre tablas
- ✅ Índices para optimización
- ✅ Validaciones en base de datos y aplicación

---

**Proyecto listo para usar** ✅

Para cualquier duda o problema, revisa la documentación o los comentarios en el código.
