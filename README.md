# Panel Financiero · Web Forms (ASPX + VB.NET)

Proyecto de estudio de **ASP.NET Web Forms clásico**: páginas `.aspx` con code-behind en **VB.NET** sobre **.NET Framework 4.8**, con estilos propios y datos reales de práctica.

Reutiliza la base **`PanelFinanciero`** que ya existe en tu SQL Server Express (la del repo `panel-financiero`). **No crea ni modifica objetos**: solo hace `SELECT`, `INSERT` y `UPDATE` sobre sus tablas y vistas.

Este repositorio es **independiente**: no toca el proyecto Angular ni la API .NET del otro repositorio. Vive en su propia carpeta y su propio git.

![Bandeja de propuestas](docs/img/propuestas.png)

## ¿Por qué este proyecto?

En la prueba presencial te encontraste con una página ASPX "simple" con un TextBox y botones que ya consultaba a la base, y te pidieron **agregar otra página con un botón y una grilla** que llenara datos. Aquí está ese mismo patrón, pero completo, ordenado y con diseño:

| En la prueba te tocó... | Aquí está en... |
| --- | --- |
| Página con TextBox y botones que consultan | `Propuestas.aspx` (filtros + grilla) |
| Página nueva con botón y grilla | `Propuestas.aspx` con `GridView` y `btnBuscar` |
| Clase de conexión + instanciar otra clase | `Comun/Conexion.vb` → `Datos/PropuestasDatos.vb` |
| "Había una clase intermedia *shared*" | `Comun/ContextoApp.vb` (ver más abajo) |
| Insertar desde un formulario | `PropuestaNueva.aspx` + `PropuestasDatos.Insertar` |
| Grilla con estilos y estados | `GridView` + `RowDataBound` + badges CSS |

## Qué demuestra

- **PostBack y ciclo de vida**: `Page_Load`, `IsPostBack`, eventos de botones (`btnBuscar_Click`, `btnGuardar_Click`, `btnAprobar_Click`).
- **Estado**: `ViewState` (orden de la grilla), `Session` (`ContextoApp.UsuarioActual`), `QueryString` (`?id=601`).
- **GridView**: columnas definidas a mano, paginación, orden por encabezado, `RowDataBound` y `EmptyDataTemplate`.
- **Controles**: `TextBox`, `DropDownList` (enlazado y manual), `Button`, `Label`, `Panel`, `Repeater`, `HyperLinkField`.
- **Validación doble**: `RequiredFieldValidator`, `RegularExpressionValidator`, `RangeValidator` + validación en servidor.
- **ADO.NET parametrizado**: `Using`, `SqlCommand`, `SqlDataAdapter`, `ExecuteScalar`, `SCOPE_IDENTITY`.
- **Transacción**: aprobar/rechazar actualiza `Propuesta` y escribe `AuditoriaPropuesta` en una sola transacción.
- **Seguridad básica**: todo va con parámetros (nada de concatenar SQL) y los textos se codifican con `Server.HtmlEncode`.
- **Diseño**: hoja de estilos propia, sin Bootstrap ni CDN (funciona sin internet).

## La clase intermedia "shared" (el tip de la prueba)

El problema típico: desde cada página haces `New ClsDatos()` y el compilador (o el runtime) se queja, o terminas creando una instancia por evento. La solución clásica es una **clase intermedia compartida** que cree la instancia una sola vez.

En VB.NET un `Module` ya es `Shared` por definición:

```vb
' Comun/ContextoApp.vb
Public Module ContextoApp

    Private _datos As PropuestasDatos

    Public ReadOnly Property Datos As PropuestasDatos
        Get
            If _datos Is Nothing Then _datos = New PropuestasDatos()
            Return _datos
        End Get
    End Property

End Module
```

Y la página ya no instancia nada:

```vb
' Inicio.aspx.vb
Private ReadOnly Property Datos As PropuestasDatos
    Get
        Return ContextoApp.Datos
    End Get
End Property

Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
    Dim fila As DataRow = Datos.Resumen()
End Sub
```

> **Regla de oro:** compartir una instancia es seguro solo si el objeto es **sin estado**. `PropuestasDatos` abre y cierra su propia conexión en cada método, así que no guarda nada entre llamadas. Si tuvieras que guardar datos de un usuario (filtros, carrito, etc.), eso va en `Session`, no en un `Module`.

## Estructura

```
PanelWebForms.sln
WebPanel/
  Site.master / Site.master.vb      Layout, navegación y pie
  Inicio.aspx                       Tablero: KPIs, distribución y últimas solicitudes
  Propuestas.aspx                   Bandeja: filtros, grilla, paginación y orden
  PropuestaNueva.aspx               Alta con validaciones
  PropuestaDetalle.aspx             Detalle + aprobar/rechazar + historial
  Datos/PropuestasDatos.vb          Consultas e inserts parametrizados
  Comun/Conexion.vb                 Cadena de conexión y apertura
  Comun/ContextoApp.vb              Clase intermedia shared
  Comun/Formato.vb                  Formato CLP/fechas y parseo
  Content/site.css                  Diseño completo (sin frameworks)
  Web.config                        Conexión, cultura es-CL, UTF-8
docs/
  CHULETA-WEBFORMS.md               Resumen para repasar y depurar
  GUIA-ESTILOS.md                   Cómo se estilan los controles (diseñador vs CSS)
  img/                              Capturas
run.ps1                             Levanta IIS Express y abre el navegador
```

## Requisitos

- Visual Studio 2022 con la carga de trabajo **Desarrollo de ASP.NET y web**.
- **.NET Framework 4.8** (viene con Windows 10/11).
- SQL Server Express en `.\SQLEXPRESS` con la base `PanelFinanciero` ya creada.
- IIS Express (lo instala Visual Studio) para ejecutar sin abrir VS.

Comprueba la base:

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -d PanelFinanciero -Q "SELECT COUNT(*) FROM dbo.Propuesta"
```

Si no tienes la base, créala desde el otro repo:

```powershell
cd C:\panel-financiero
sqlcmd -S .\SQLEXPRESS -E -C -b -f 65001 -i sql\001_esquema.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -f 65001 -i sql\002_datos_prueba.sql
```

## Cómo ejecutarlo

### Opción A: Visual Studio (recomendada para depurar)

1. Abre `PanelWebForms.sln`.
2. Presiona **F5**. Se abre IIS Express en `http://localhost:52143/`.

### Opción B: IIS Express desde PowerShell

```powershell
.\run.ps1
```

Abre `http://localhost:8099/`. Para detenerlo:

```powershell
Get-Process iisexpress | Stop-Process
```

### Cambiar la cadena de conexión

Está en `WebPanel/Web.config`, nombre `Panel`:

```xml
<add name="Panel"
     connectionString="Server=.\SQLEXPRESS;Database=PanelFinanciero;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
     providerName="System.Data.SqlClient" />
```

## El flujo, paso a paso

1. **Inicio**: tres consultas a `dbo.vwPropuestaDetalle` (totales, distribución por estado y últimas 5).
2. **Propuestas**: los filtros viajan a SQL como parámetros; `GridView` pagina y ordena; cada fila lleva al detalle.
3. **Nueva**: los combos se cargan desde SQL; el formulario valida en cliente y servidor; `INSERT` devuelve el `SCOPE_IDENTITY` y redirige al detalle.
4. **Detalle**: se lee la propuesta, se muestra el cliente y el historial; **Aprobar/Rechazar** actualiza el estado y escribe la auditoría en una transacción.

![Alta de propuesta](docs/img/nueva.png)

![Detalle con acciones](docs/img/detalle.png)

## Puntos que conviene saber de memoria

- El diseñador de Web Forms muestra los controles **sin CSS**; el estilo real se ve con **F5 + F12** en el navegador.
- `IsPostBack`: `False` en la primera carga, `True` en cada clic. Carga combos solo cuando es `False`.
- `ViewState`: viaja al cliente y vuelve; úsalo para cosas pequeñas de la página (el orden de la grilla), no para datos sensibles.
- `Session`: por usuario; `Application`/`Module`: por proceso (shared).
- `Response.Redirect(url, False)` + `CompleteRequest()` evita el `ThreadAbortException`.
- Todo SQL con `Parameters.Add(...)`. Nunca `"WHERE nombre = '" & txt.Text & "'"`.
- En Web Forms no hay `MessageBox`: se usa un `Label`/`Panel` de alerta o `Response.Write`.

La chuleta completa, con el ciclo de vida, los eventos del `GridView`, errores típicos y cómo depurar, está en **[`docs/CHULETA-WEBFORMS.md`](docs/CHULETA-WEBFORMS.md)**.

Si tu duda es el estilo —por qué el diseñador se ve “pelado”, dónde está el CSS de cada control y cómo inspeccionarlo— empieza por **[`docs/GUIA-ESTILOS.md`](docs/GUIA-ESTILOS.md)**. Incluye el recorrido completo de `Inicio.aspx`, el mapa de clases de `site.css` y un ejercicio de 10 minutos.

## Notas

- Datos 100% ficticios, igual que el panel original.
- El proyecto no modifica el esquema de la base. Las pruebas de alta/borrado se hicieron y se revirtieron.
- Si agregas un `input type="number"` recuerda el `step`; si agregas validadores en .NET 4.5+ revisa `ValidationSettings:UnobtrusiveValidationMode` (ya está resuelto en `Web.config`).
