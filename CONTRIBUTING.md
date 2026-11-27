# 🤝 Contribuir a OpenPOS 2027

Gracias por tu interés en contribuir a OpenPOS! Esta guía te ayuda a participar en el proyecto.

## 📋 Cómo contribuir

### 1. Fork del repositorio
```bash
# Click en "Fork" en GitHub
# Clonar tu fork
git clone https://github.com/TU_USUARIO/PuntoDeVenta.Net.git
cd PuntoDeVenta.Net
```

### 2. Crear branch feature
```bash
git checkout -b feature/nombre-de-tu-funcionalidad
```

### 3. Hacer cambios
- Código C# 9.0 compatible .NET Framework 4.8
- Nullable reference types habilitado
- Tests incluidos para nuevas funcionalidades
- Documentación actualizada

### 4. Commit y push
```bash
git add .
git commit -m "feat: descripción clara del cambio"
git push origin feature/nombre-de-tu-funcionalidad
```

### 5. Crear Pull Request
- Ir a GitHub y crear PR
- Describir cambios claramente
- Mencionar issues relacionados

## 🧪 Buenas prácticas de código

### Código
```csharp
// ✅ BUENO
public async Task<ServiceResult> GetVentasAsync(DateTime desde)
{
    var result = await AsyncHelper.WithRetry(async () =>
    {
        // Lógica async con retry
    });
    return result;
}

// ❌ MAL - Bloqueo UI
public ServiceResult GetVentas(DateTime desde)
{
    Thread.Sleep(1000); // Bloqueo!
    return ServiceResult.Ok();
}
```

### Naming conventions
- **Clases**: PascalCase (`VentasController`)
- **Métodos**: PascalCase (`ObtenerVentasAsync`)
- **Variables**: camelCase (`ventasList`)
- **Constantes**: PascalCase (`MAX_RESULTS`)
- **Privado**: camelCase con underscore (`_connectionString`)

### Security
- ✋ **NUNCA** hardcodear credenciales
- 🔐 Usar `KeyProvider` para claves
- 🛡️ Usar `AsyncHelper.WithRetry()` para operaciones externas
- 🔒 Validar siempre inputs del usuario

## 📚 Documentación requerida

### Para features nuevas
- [ ] Comentario XML en métodos públicos
- [ ] README actualizado si afecta arquitectura
- [ ] Tests con casos edge
- [ ] Ejemplo de uso en comentarios

### Para bugs
- [ ] Pasos para reproducir
- [ ] Expected vs Actual behavior
- [ ] Ambiente (Windows versión, .NET versión)

## 🧩 Tipos de contribuciones

### Código
| Tipo | Prioridad | Etiqueta |
|------|-----------|----------|
| Bug fixes | ⭐⭐⭐⭐⭐ | `bug` |
| New features | ⭐⭐⭐⭐ | `feature` |
| Tests | ⭐⭐⭐⭐ | `test` |
| Docs | ⭐⭐⭐ | `documentation` |
| Refactoring | ⭐⭐ | `refactor` |
| Performance | ⭐⭐⭐⭐ | `performance` |

### Documentación
- Mejorar README.md
- Agregar diagramas arquitectónicos
- Tutoriales paso a paso
- Video demos

## 🐛 Reportar bugs

Antes de crear issue:
1. Buscar en issues existentes
2. Probar con la última versión
3. Verificar con Build Release actual

Formato del issue:
```
**Descripción**
Breve descripción del bug

**Pasos para reproducir**
1. Paso 1
2. Paso 2
3. Error ocurre

**Expected behavior**
Comportamiento esperado

**Actual behavior** 
Comportamiento actual

**Ambiente**
- Windows: 10/11
- .NET Framework: 4.8
- OpenPOS versión: 2026.1.0

**Logs**
```
[Exception details here]
```
```

## 📊 Métricas de calidad

### Cobertura de tests objetivo
- **Unit Tests**: ≥ 70%
- **Integration Tests**: ≥ 50%
- **Security Tests**: ≥ 100% (OWASP)

### Build requirements
```
✅ MSBuild: Exit=0
✅ 0 errores de compilación
✅ 62 warnings máximo (legacy code)
```

## 🚀 Tabla de forks y contribuciones

| Usuario | Tipo | Descripción | Estado |
|---------|------|-------------|--------|
| gmolina75 | Author | Core development, docs | ✅ |
| [TU_USUARIO] | Contribuyente | [Tu contribución] | ⏳ |

## 🤝 Código de conducta

Al contribuir, aceptas el **Código de Conducta del proyecto**:

- Respeto con todos los colaboradores
- Cumplir estándares de calidad
- No dejar código sin tests
- Documentar cambios significativos

---

## 📞 Contacto

- **GitHub Issues**: para bugs y features
- **GitHub Discussions**: para preguntas generales
- **WhatsApp Group**: soporte comunitario

---

**¡Gracias por contribuir a OpenPOS 2027! ❤️**