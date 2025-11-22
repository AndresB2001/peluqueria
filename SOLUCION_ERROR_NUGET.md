# 🔧 SOLUCIÓN: Error de Restauración de NuGet

## ❌ Error que tienes:
```
No se pudo restaurar el paquete de NuGet
No se pudieron cargar los detalles del proyecto PeluqueriaPlus.Entities
```

---

## ✅ SOLUCIÓN RÁPIDA (3 Pasos)

### **Paso 1: Limpiar la Solución**

En Visual Studio:
1. Menú **Build** → **Clean Solution**
2. Espera a que termine

### **Paso 2: Restaurar NuGet Manualmente**

En Visual Studio:
1. Menú **Tools** → **NuGet Package Manager** → **Package Manager Console**
2. En la consola que se abre abajo, escribe:
```powershell
dotnet restore
```
3. Presiona Enter
4. Espera a que termine (puede tardar 1-2 minutos)

**Alternativa si no funciona:**
```powershell
nuget restore
```

### **Paso 3: Recompilar**

1. Menú **Build** → **Rebuild Solution** (Ctrl + Shift + B)
2. Espera a que compile

---

## 🔍 SOLUCIÓN DETALLADA (Si la rápida no funciona)

### **Opción A: Restaurar por Proyecto**

En **Package Manager Console**, ejecuta uno por uno:

```powershell
cd PeluqueriaPlus.Entities
dotnet restore

cd ..\PeluqueriaPlus.DAL
dotnet restore

cd ..\PeluqueriaPlus.BLL
dotnet restore

cd ..\PeluqueriaPlus.UI.WinForms
dotnet restore
```

### **Opción B: Reinstalar Paquete Oracle**

1. Clic derecho en **PeluqueriaPlus.DAL** en el Solution Explorer
2. **Manage NuGet Packages**
3. Pestaña **Installed**
4. Busca **Oracle.ManagedDataAccess.Core**
5. Clic en **Uninstall**
6. Pestaña **Browse**
7. Busca **Oracle.ManagedDataAccess.Core**
8. Clic en **Install** versión 23.5.1
9. Acepta los términos

### **Opción C: Limpiar Caché de NuGet**

En **Package Manager Console**:
```powershell
dotnet nuget locals all --clear
```

Luego:
```powershell
dotnet restore
```

---

## 🚨 SOLUCIÓN ALTERNATIVA: Crear Proyecto Nuevo

Si nada funciona, sigue estos pasos:

### **1. Crear Nueva Solución**

1. File → New → Project
2. Buscar "Class Library"
3. Seleccionar **.NET 8.0**
4. Nombre: **PeluqueriaPlus.Entities**
5. Location: Donde quieras guardar
6. Create

### **2. Agregar Otros Proyectos**

Repetir para:
- PeluqueriaPlus.DAL (Class Library)
- PeluqueriaPlus.BLL (Class Library)
- PeluqueriaPlus.UI.WinForms (Windows Forms App)

### **3. Configurar Referencias**

**En PeluqueriaPlus.DAL:**
- Clic derecho → Add → Project Reference
- Seleccionar ✅ PeluqueriaPlus.Entities
- OK

**En PeluqueriaPlus.BLL:**
- Agregar referencia a: PeluqueriaPlus.Entities
- Agregar referencia a: PeluqueriaPlus.DAL

**En PeluqueriaPlus.UI.WinForms:**
- Agregar referencia a: PeluqueriaPlus.Entities
- Agregar referencia a: PeluqueriaPlus.DAL
- Agregar referencia a: PeluqueriaPlus.BLL

### **4. Instalar Oracle NuGet**

En **PeluqueriaPlus.DAL**:
1. Clic derecho → Manage NuGet Packages
2. Browse
3. Buscar: **Oracle.ManagedDataAccess.Core**
4. Install versión 23.5.1

### **5. Copiar Archivos**

Copia los archivos .cs del proyecto descargado a los nuevos proyectos:

```
Del ZIP → Al Proyecto Nuevo
─────────────────────────────
PeluqueriaPlus.Entities/*.cs → PeluqueriaPlus.Entities/
PeluqueriaPlus.DAL/*.cs → PeluqueriaPlus.DAL/
PeluqueriaPlus.BLL/*.cs → PeluqueriaPlus.BLL/
PeluqueriaPlus.UI.WinForms/*.cs → PeluqueriaPlus.UI.WinForms/
```

---

## 🎯 MÉTODO MÁS SIMPLE: Instalar Paquete Manualmente

Si solo falta el paquete Oracle:

### **Via Package Manager Console:**
```powershell
Install-Package Oracle.ManagedDataAccess.Core -Version 23.5.1 -ProjectName PeluqueriaPlus.DAL
```

### **Via .NET CLI:**
```bash
dotnet add PeluqueriaPlus.DAL package Oracle.ManagedDataAccess.Core --version 23.5.1
```

---

## 📝 Verificar que Todo Esté Correcto

### **Archivos .csproj deben verse así:**

**PeluqueriaPlus.Entities.csproj:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

**PeluqueriaPlus.DAL.csproj:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\PeluqueriaPlus.Entities\PeluqueriaPlus.Entities.csproj" />
  </ItemGroup>
  <ItemGroup>
    <PackageReference Include="Oracle.ManagedDataAccess.Core" Version="23.5.1" />
  </ItemGroup>
</Project>
```

**PeluqueriaPlus.BLL.csproj:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\PeluqueriaPlus.Entities\PeluqueriaPlus.Entities.csproj" />
    <ProjectReference Include="..\PeluqueriaPlus.DAL\PeluqueriaPlus.DAL.csproj" />
  </ItemGroup>
</Project>
```

**PeluqueriaPlus.UI.WinForms.csproj:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\PeluqueriaPlus.BLL\PeluqueriaPlus.BLL.csproj" />
    <ProjectReference Include="..\PeluqueriaPlus.DAL\PeluqueriaPlus.DAL.csproj" />
    <ProjectReference Include="..\PeluqueriaPlus.Entities\PeluqueriaPlus.Entities.csproj" />
  </ItemGroup>
</Project>
```

---

## 🔄 Orden de Compilación Correcto

Visual Studio debe compilar en este orden:
1. PeluqueriaPlus.Entities (no depende de nada)
2. PeluqueriaPlus.DAL (depende de Entities)
3. PeluqueriaPlus.BLL (depende de Entities y DAL)
4. PeluqueriaPlus.UI.WinForms (depende de todos)

---

## ⚠️ Problemas Comunes

### **Error: "No se encuentra .NET 8.0"**
**Solución:** Descargar e instalar .NET 8.0 SDK desde:
https://dotnet.microsoft.com/download/dotnet/8.0

### **Error: "Oracle.ManagedDataAccess no compatible"**
**Solución:** Asegurarse de instalar la versión **Core**, no la clásica:
- ✅ Correcto: `Oracle.ManagedDataAccess.Core`
- ❌ Incorrecto: `Oracle.ManagedDataAccess`

### **Error: "Could not load file or assembly"**
**Solución:** 
1. Cerrar Visual Studio
2. Eliminar todas las carpetas `bin` y `obj`
3. Abrir Visual Studio
4. Build → Rebuild Solution

---

## 📞 Comando Mágico de Emergencia

Si todo falla, ejecuta esto en **Package Manager Console**:

```powershell
# Limpiar todo
dotnet clean
Remove-Item -Recurse -Force bin,obj

# Restaurar
dotnet restore

# Construir
dotnet build
```

---

## ✅ Verificación Final

Después de restaurar, debes ver en **Solution Explorer**:

```
PeluqueriaPlus (Solution)
├── PeluqueriaPlus.Entities
│   ├── Dependencies ✅
│   └── *.cs files
├── PeluqueriaPlus.DAL
│   ├── Dependencies
│   │   ├── Packages
│   │   │   └── Oracle.ManagedDataAccess.Core (23.5.1) ✅
│   │   └── Projects
│   │       └── PeluqueriaPlus.Entities ✅
│   └── *.cs files
├── PeluqueriaPlus.BLL
│   ├── Dependencies ✅
│   └── *.cs files
└── PeluqueriaPlus.UI.WinForms
    ├── Dependencies ✅
    └── *.cs files
```

---

## 🎯 Resultado Esperado

Cuando todo esté correcto:
- ✅ No hay errores en **Error List**
- ✅ Build Output muestra: **Build succeeded**
- ✅ Puedes ejecutar el proyecto (F5)

---

**Si sigues teniendo problemas después de estos pasos, dime el error exacto que aparece y te ayudo.** 🚀
