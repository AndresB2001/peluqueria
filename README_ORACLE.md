# 🚀 INICIO RÁPIDO - Conexión Oracle

## ⚡ 3 Pasos para Conectar tu Proyecto a Oracle

### 📝 Paso 1: Configurar Contraseña
Editar: `PeluqueriaPlus.DAL/ConexionOracle.cs`

Línea 14, cambiar:
```csharp
"User Id=admin;Password=******;";
```
Por tu contraseña real:
```csharp
"User Id=admin;Password=TU_CONTRASEÑA;";
```

### 📊 Paso 2: Crear las Tablas
Ejecutar en Oracle SQL Developer o SQL*Plus:
```
crear_tablas_oracle.sql
```

### ▶️ Paso 3: Ejecutar y Probar
1. Abrir solución en Visual Studio
2. Presionar F5 para ejecutar
3. Hacer clic en "🔌 Probar Conexión"
4. Si sale ✅ = ¡Listo!

---

## 🔧 Archivos Importantes Creados

### Capa DAL (Acceso a Datos):
- ✅ `ConexionOracle.cs` - Maneja la conexión
- ✅ `OracleClienteRepository.cs` - CRUD de clientes
- ✅ `OracleServicioRepository.cs` - CRUD de servicios  
- ✅ `OracleCitaRepository.cs` - CRUD de citas

### Capa UI (Interfaz):
- ✅ `RepositoryConfig.cs` - Cambiar entre Oracle/TXT
- ✅ `FrmPruebaConexion.cs` - Formulario para probar conexión

### Scripts SQL:
- ✅ `crear_tablas_oracle.sql` - Crea todas las tablas

---

## 📋 ¿Qué hace cada repositorio?

### OracleClienteRepository
```csharp
GetAll()    → Lee todos los clientes
GetById()   → Busca cliente por ID
Add()       → Inserta nuevo cliente
Update()    → Actualiza cliente existente
Delete()    → Elimina cliente
```

### OracleServicioRepository
```csharp
GetAll()    → Lee todos los servicios
GetById()   → Busca servicio por ID
Add()       → Inserta nuevo servicio
Update()    → Actualiza servicio
Delete()    → Elimina servicio
```

### OracleCitaRepository
```csharp
GetAll()    → Lee todas las citas (con cliente y servicio)
GetById()   → Busca cita por ID
Add()       → Crea nueva cita
Update()    → Actualiza cita
Delete()    → Elimina cita
```

---

## 🔄 Cómo Funciona la Conexión

```
Tu Programa (C#)
     ↓
ConexionOracle.cs (Conecta a BD)
     ↓
OracleXXXRepository.cs (Hace operaciones)
     ↓
Oracle Database (Guarda datos)
```

---

## ✨ Lo que ya funciona automáticamente

✅ Cuando agregas un cliente → Se guarda en Oracle
✅ Cuando editas un servicio → Se actualiza en Oracle
✅ Cuando creas una cita → Se registra en Oracle
✅ Cuando eliminas algo → Se borra de Oracle
✅ Cuando abres un formulario → Carga datos de Oracle

**¡Todo automático! No necesitas hacer nada más.** 🎉

---

## ❓ ¿Problemas?

Ver guía completa en: `GUIA_INSTALACION_ORACLE.md`

---

## 📱 Estructura de la Base de Datos

```
CLIENTES
├── ID_USUARIO (PK)
├── NOMBRE
├── APELLIDO
├── CORREO
├── TELEFONO
└── SALDO_PENDIENTE

SERVICIOS
├── ID_SERVICIO (PK)
├── NOMBRE
├── DESCRIPCION
├── DURACION_MINUTOS
└── PRECIO

CITAS
├── ID_CITA (PK)
├── FECHA
├── HORA
├── ESTADO
├── OBSERVACIONES
├── ID_CLIENTE (FK)
└── ID_SERVICIO (FK)
```

---

## 🎯 Datos de Conexión

Según tu captura de pantalla:
- 🖥️ **Host**: localhost
- 🔌 **Puerto**: 1521
- 📦 **Servicio**: XEPDB1
- 👤 **Usuario**: admin
- 🔑 **Contraseña**: [la que configuraste]

---

**¿Listo para probar? ¡Ejecuta el proyecto! 🚀**
