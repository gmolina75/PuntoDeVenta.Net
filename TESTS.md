# Tests OpenPOS 2027

## 🧪 Suite de Tests Automatizados

### Ejecutar todos los tests

```powershell
# Desde el directorio del proyecto
cd OpenPOS.Tests\bin\Release
.\OpenPOS.Tests.exe
```

### Ejecutar tests de seguridad OWASP

```powershell
.\OpenPOS.Tests.exe --test security
# o
.\OpenPOS.Tests.exe --category Security
```

### Ver resultados detallados

```powershell
.\OpenPOS.Tests.exe --verbose
# o
.\OpenPOS.Tests.exe --log detailed
```

## 📊 Cobertura de Tests

### SecurityTests.cs - OWASP Top 10 Tests

| Test | Categoría | Descripción |
|------|-----------|-------------|
| SQLInjection_Prevention_ParameterizedQueries | A03: Inyección SQL | Verifica consultas parametrizadas |
| XSS_Prevention_InputSanitization | A03: XSS | Valida sanitización de inputs |
| Authentication_StrongPasswordHashing | A07: Identidad | Verifica PBKDF2 con sal única |
| Authorization_RoleBasedAccess | A01: Acceso roto | Valida sistema de roles |
| SensitiveData_EncryptionAtRest | A02: Exposición | Verifica AES-256 |
| SecurityHeaders_ApiResponses | A05: Configuración | Verifica headers de seguridad |
| RateLimiting_ApiEndpoints | A07: DoS | Verifica rate limiting |
| AuditLogging_SensitiveOperations | A12: Registro | Verifica logging estructurado |
| PathTraversal_Prevention | A01: Acceso archivo | Detecta path traversal |
| XXE_Prevention_XmlParsing | A05: XML | Verifica parsing seguro |
| Deserialization_Security | A08: Deserialización | Verifica JSON seguro |

### PerformanceTests.cs

| Test | Métrica | Objetivo |
|------|---------|----------|
| Database_Query_Performance | Tiempo consulta | < 200ms |
| Concurrent_Users_Simulation | Usuarios | 50+ simultáneos |
| Memory_Leak_Detection | Memory | 0 leaks |

## 🔧 Configuración de Tests

### Debug vs Release
```xml
<PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|AnyCPU' ">
  <DebugSymbols>true</DebugSymbols>
  <DebugType>full</DebugType>
  <Optimize>false</Optimize>
</PropertyGroup>

<PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|AnyCPU' ">
  <DebugType>pdbonly</DebugType>
  <Optimize>true</Optimize>
</PropertyGroup>
```

### Referencias necesarias
- Microsoft.VisualStudio.TestTools.UnitTesting (MSTest v3)
- System.Configuration
- System.Data
- System.Security.Cryptography

## 📋 Agregar nuevos tests

### Ejemplo: Test de conectividad
```csharp
[Test]
public void Database_Connection_Valid()
{
    var connectionString = ConfigurationManager.ConnectionStrings["OpenPOS"].ConnectionString;
    using var connection = new SqlConnection(connectionString);
    
    try
    {
        connection.Open();
        Assert.IsTrue(connection.State == ConnectionState.Open);
    }
    catch (SqlException ex)
    {
        Assert.Fail($"Conexión fallida: {ex.Message}");
    }
}
```

### Ejemplo: Test de rendimiento
```csharp
[Test]
public void Query_Optimization_Test()
{
    var stopwatch = Stopwatch.StartNew();
    var repository = new SqlVentasRepository();
    var dt = new DataTable();
    
    repository.MostrarVentasXidcaja(ref dt);
    
    stopwatch.Stop();
    Assert.IsTrue(stopwatch.ElapsedMilliseconds < 200, 
        $"Query tardó {stopwatch.ElapsedMilliseconds}ms (máx: 200ms)");
}
```

## 📊 Resultados esperados

### Sprint 1 - Enero 2027
```
[OK]   Theme aplica la marca sin romper skins
[OK]   InstallConsole registra pasos, log y progreso
[OK]   PasswordHasher genera hash verificable
[OK]   AES cifra y descifra correctamente
[OK]   KEY_PROVIDER expone una clave no vacía
[OK]   SqlScriptRunner.Dividir separa por GO
```

### Sprint 2 - Febrero 2027
```
[OK]   SecurityTests.SQLInjection_Prevention
[OK]   SecurityTests.XSS_Prevention
[OK]   SecurityTests.Authentication_StrongPasswordHashing
[OK]   SecurityTests.SensitiveData_EncryptionAtRest
```

### Sprint 3 - Marzo 2027
```
[OK]   SignalR connection established
[OK]   Dashboard API responds within 100ms
[OK]   PWA Service Worker registered
```

## 🚨 Errores comunes

| Error | Causa | Solución |
|-------|-------|----------|
| List not found | Falta using System.Collections.Generic | Agregar using |
| Task not found | Falta using System.Threading.Tasks | Agregar using |
| Security extension not found | SecurityTests no compilado | Rebuild Solution |

## 📈 Métricas de calidad

### Cobertura de código objetivo
- **Q1**: 40%
- **Q2**: 60%
- **Q3**: 80%
- **Q4**: 90%+

### Tipos de tests
- ✅ Unit tests (40%)
- ✅ Integration tests (30%)
- ✅ Security tests (20%)
- ✅ Performance tests (10%)

---

**OpenPOS 2027 - Suite de Tests Completa**