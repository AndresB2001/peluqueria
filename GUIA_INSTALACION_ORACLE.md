# 🏪 GUÍA DE CONFIGURACIÓN - PELUQUERÍA PLUS
## Sistema de Gestión con Oracle Database

---

## 📋 ÍNDICE
1. Requisitos Previos
2. Configuración de Oracle
3. Creación de la Base de Datos
4. Configuración del Proyecto
5. Ejecución del Sistema
6. Solución de Problemas

---

## 1️⃣ REQUISITOS PREVIOS

### Software Necesario:
- ✅ Oracle Database 18c o superior (Oracle XE recomendado)
- ✅ Visual Studio 2022 o superior
- ✅ .NET 8.0 SDK
- ✅ Oracle SQL Developer (opcional, para administrar la BD)

---

## 2️⃣ CONFIGURACIÓN DE ORACLE

### Paso 1: Verificar que Oracle esté ejecutándose
Abrir CMD como administrador y ejecutar:
```cmd
lsnrctl status
```

Si no está ejecutándose:
```cmd
lsnrctl start
```

### Paso 2: Verificar el servicio XEPDB1
```sql
sqlplus sys/tu_password@localhost:1521/XEPDB1 as sysdba
```

Si el servicio no existe, crear uno nuevo:
```sql
CREATE PLUGGABLE DATABASE XEPDB1 
ADMIN USER admin IDENTIFIED BY tu_password
FILE_NAME_CONVERT = ('pdbseed', 'xepdb1');

ALTER PLUGGABLE DATABASE XEPDB1 OPEN;
ALTER PLUGGABLE DATABASE XEPDB1 SAVE STATE;
```

---

## 3️⃣ CREACIÓN DE LA BASE DE DATOS

### Paso 1: Conectarse a Oracle
Usando SQL*Plus o SQL Developer, conectarse con:
- **Host**: localhost
- **Puerto**: 1521
- **Servicio**: XEPDB1
- **Usuario**: admin
- **Contraseña**: [tu contraseña]

### Paso 2: Ejecutar el script de creación
Ejecutar el archivo: `crear_tablas_oracle.sql`

Este script creará:
- ✅ Tabla CLIENTES
- ✅ Tabla SERVICIOS
- ✅ Tabla EMPLEADOS
- ✅ Tabla CITAS
- ✅ Tabla PAGOS
- ✅ Datos de prueba

### Paso 3: Verificar que las tablas se crearon
```sql
SELECT table_name FROM user_tables;
```

Deberías ver: CLIENTES, SERVICIOS, EMPLEADOS, CITAS, PAGOS

---

## 4️⃣ CONFIGURACIÓN DEL PROYECTO

### Paso 1: Actualizar credenciales de conexión
Editar el archivo: `PeluqueriaPlus.DAL/ConexionOracle.cs`

```csharp
_connectionString = "Data Source=(DESCRIPTION=" +
                   "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
                   "(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));" +
                   "User Id=admin;Password=TU_CONTRASEÑA_AQUI;";
```

**⚠️ IMPORTANTE**: Reemplazar `TU_CONTRASEÑA_AQUI` con tu contraseña real de Oracle.

### Paso 2: Configurar modo de conexión
Editar el archivo: `PeluqueriaPlus.UI.WinForms/RepositoryConfig.cs`

```csharp
// Cambiar a true para usar Oracle, false para usar archivos TXT
public static bool UsarOracle { get; set; } = true;
```

### Paso 3: Restaurar paquetes NuGet
Abrir la solución en Visual Studio y ejecutar:
```
Tools → NuGet Package Manager → Package Manager Console
```

Ejecutar:
```powershell
dotnet restore
```

### Paso 4: Compilar el proyecto
```
Build → Build Solution (Ctrl + Shift + B)
```

---

## 5️⃣ EJECUCIÓN DEL SISTEMA

### Paso 1: Probar la conexión
1. Ejecutar el proyecto (F5)
2. En el menú principal, hacer clic en **"🔌 Probar Conexión"**
3. Hacer clic en el botón **"Probar Conexión"**
4. Verificar que aparezca: ✅ CONEXIÓN EXITOSA

### Paso 2: Usar el sistema
Si la conexión es exitosa, puedes usar:
- **👥 Clientes**: Agregar, editar y eliminar clientes
- **✂️ Servicios**: Administrar servicios de la peluquería
- **📅 Citas**: Programar y gestionar citas

### ✨ Funcionalidad Automática
Cuando usas el sistema en modo Oracle:
- ✅ Al agregar un cliente → Se guarda automáticamente en Oracle
- ✅ Al editar un servicio → Se actualiza en Oracle
- ✅ Al crear una cita → Se registra en Oracle
- ✅ Al eliminar → Se borra de Oracle

**¡Todo se sincroniza automáticamente con la base de datos!**

---

## 6️⃣ SOLUCIÓN DE PROBLEMAS

### ❌ Error: "No se pudo establecer la conexión"

**Solución 1**: Verificar que Oracle esté ejecutándose
```cmd
lsnrctl status
```

**Solución 2**: Verificar credenciales
- Usuario correcto: admin
- Contraseña correcta
- Servicio correcto: XEPDB1

**Solución 3**: Verificar firewall
Asegurarse de que el puerto 1521 no esté bloqueado.

---

### ❌ Error: "ORA-12154: TNS:could not resolve the connect identifier"

**Solución**: El servicio XEPDB1 no existe o no está configurado.
```sql
-- Conectarse como SYSDBA
sqlplus sys as sysdba

-- Ver servicios disponibles
SELECT name FROM v$pdbs;

-- Si XEPDB1 no aparece, crearlo (ver sección 2)
```

---

### ❌ Error: "ORA-01017: invalid username/password"

**Solución**: Contraseña incorrecta en ConexionOracle.cs
1. Abrir: PeluqueriaPlus.DAL/ConexionOracle.cs
2. Actualizar la contraseña en la línea:
   ```csharp
   "User Id=admin;Password=TU_CONTRASEÑA;"
   ```
3. Recompilar el proyecto

---

### ❌ Error: "Table or view does not exist"

**Solución**: Las tablas no se han creado.
1. Ejecutar el script: crear_tablas_oracle.sql
2. Verificar con:
   ```sql
   SELECT table_name FROM user_tables;
   ```

---

### ⚠️ Cambiar entre Oracle y Archivos TXT

**Para usar Oracle**:
```csharp
// En RepositoryConfig.cs
public static bool UsarOracle { get; set; } = true;
```

**Para usar archivos TXT**:
```csharp
// En RepositoryConfig.cs
public static bool UsarOracle { get; set; } = false;
```

---

## 📊 VERIFICACIÓN DE DATOS

### Ver clientes en la base de datos:
```sql
SELECT * FROM CLIENTES;
```

### Ver servicios:
```sql
SELECT * FROM SERVICIOS;
```

### Ver citas con detalles:
```sql
SELECT 
    c.ID_CITA,
    c.FECHA,
    c.HORA,
    c.ESTADO,
    cl.NOMBRE || ' ' || cl.APELLIDO AS CLIENTE,
    s.NOMBRE AS SERVICIO,
    s.PRECIO
FROM CITAS c
LEFT JOIN CLIENTES cl ON c.ID_CLIENTE = cl.ID_USUARIO
LEFT JOIN SERVICIOS s ON c.ID_SERVICIO = s.ID_SERVICIO
ORDER BY c.FECHA DESC;
```

---

## 🎯 CARACTERÍSTICAS IMPLEMENTADAS

✅ **Conexión a Oracle**: Clase ConexionOracle con patrón Singleton
✅ **Repositorios**: Implementaciones completas para Cliente, Servicio y Cita
✅ **Inserción automática**: Al agregar registros en el programa
✅ **Actualización automática**: Al editar registros
✅ **Eliminación**: Con confirmación
✅ **Lectura**: Carga automática de datos
✅ **Relaciones**: Las citas se relacionan con clientes y servicios
✅ **Prueba de conexión**: Formulario para verificar conectividad

---

## 📞 SOPORTE

Si tienes problemas:
1. Revisar esta guía completa
2. Verificar los logs de Oracle
3. Probar la conexión con SQL Developer
4. Verificar que todas las credenciales sean correctas

---

## ✅ CHECKLIST DE INSTALACIÓN

- [ ] Oracle Database instalado y ejecutándose
- [ ] Servicio XEPDB1 creado y abierto
- [ ] Usuario admin creado con contraseña
- [ ] Script crear_tablas_oracle.sql ejecutado
- [ ] Tablas creadas y verificadas
- [ ] ConexionOracle.cs actualizado con credenciales correctas
- [ ] RepositoryConfig.cs configurado en modo Oracle
- [ ] Proyecto compilado sin errores
- [ ] Prueba de conexión exitosa
- [ ] Sistema funcionando correctamente

---

**¡Listo! Tu sistema de peluquería ahora está conectado a Oracle Database! 🎉**
