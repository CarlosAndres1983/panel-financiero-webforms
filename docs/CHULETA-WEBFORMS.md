# Chuleta de ASP.NET Web Forms (VB.NET)

Resumen para repasar y depurar. Está pensado para alguien que viene de **WinForms + SQL Server** y necesita pasar el mismo modelo mental a la web clásica.

---

## 0. El cambio mental: WinForms → Web Forms

| WinForms | Web Forms | Qué cambia |
| --- | --- | --- |
| `Form.Load` | `Page_Load` | Se ejecuta en **cada** request; distingue con `IsPostBack` |
| `Button.Click` | `Button.Click` | Igual, pero cada clic es un **postback** (viaje al servidor) |
| `DataGridView` | `GridView` | Vive en el servidor; se enlaza con `DataSource` + `DataBind` |
| `ComboBox` | `DropDownList` | Se llena en servidor; los ítems viajan en ViewState |
| `TextBox.Text` | `TextBox.Text` | El valor llega en el postback; se lee en el evento |
| `MessageBox.Show` | `Label` / `Panel` de alerta | No hay diálogos nativos en el servidor |
| Variable global del formulario | `Session` (por usuario) | Cada request es un hilo distinto |
| `Application.DoEvents()` | No existe | No bloquees el hilo del request |
| `Form.Show()` | `Response.Redirect` | Navegación entre páginas |

> Regla: en la web **no hay un formulario vivo en memoria**. Cada clic reconstruye la página y el estado viaja en `ViewState`/`Session`.

---

## 1. Ciclo de vida de una página

```
Request
  → Instanciar Page
  → OnInit                (se crean los controles)
  → LoadViewState         (se recupera el estado del postback)
  → ProcessPostData       (llegan los valores de los inputs)
  → Page_Load             (IsPostBack ya es True en un postback)
  → eventos de cambio     (TextChanged, SelectedIndexChanged)
  → evento del postback   (Button.Click)
  → PreRender
  → SaveViewState
  → Render                (se genera el HTML)
  → Unload
```

### `IsPostBack`

```vb
Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
    If Not IsPostBack Then
        CargarCombos()   ' solo la primera vez
        CargarGrilla()   ' primera carga
    End If
End Sub
```

- `False`: primera visita (GET).
- `True`: clic de botón, paginación, orden, cambio de combo (POST).

Si cargas los combos en cada postback, pierdes la selección del usuario.

---

## 2. Dónde vive el estado

| Mecanismo | Alcance | Vida | Uso típico |
| --- | --- | --- | --- |
| `ViewState` | La página | Hasta el próximo postback | Orden de grilla, filtros pequeños |
| `Session` | El usuario | Hasta cerrar sesión/timeout | Usuario logueado, permisos |
| `Application` | Todo el sitio | Hasta reciclar el pool | Contadores globales |
| `Module` / `Shared` | Todo el sitio | Hasta reciclar el pool | Clases **sin estado** (datos, helpers) |
| `QueryString` | URL | Lo que dure el enlace | `?id=601` |
| Cookie | Navegador | Configurable | Preferencias |

```vb
' ViewState
ViewState("orden") = "fechaSolicitud DESC"
Dim orden = Convert.ToString(ViewState("orden"))

' Session
Session("usuario") = "analista.demo"
Dim usuario = Convert.ToString(Session("usuario"))
```

**Nunca** guardes en `ViewState` una grilla de 600 filas: el HTML crece y viaja en cada clic. Enlaza de nuevo desde SQL.

---

## 3. Página → clase → clase shared → SQL

El patrón que te pidieron en la prueba, completo:

```
Propuestas.aspx.vb        (eventos, controles, mensajes)
        ↓
ContextoApp.Datos         (Module shared: una instancia para todo el sitio)
        ↓
PropuestasDatos.Listar()  (métodos sin estado: abren y cierran conexión)
        ↓
SqlConnection + SqlCommand + parámetros
        ↓
dbo.vwPropuestaDetalle / dbo.Propuesta / dbo.AuditoriaPropuesta
```

### La clase intermedia shared

```vb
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

Desde cualquier página:

```vb
Dim tabla As DataTable = ContextoApp.Datos.Listar(texto, idEstado, desde, hasta)
```

- `Module` = `Shared` implícito: no se instancia.
- Seguro **solo** si `PropuestasDatos` no guarda estado entre llamadas.
- Para datos por usuario: `Session`, no `Module`.
- Alternativa dentro de una clase normal: `Public Shared ReadOnly Property Datos ...`.

---

## 4. Recetas de controles

### 4.1 Llenar un `DropDownList` desde SQL

```vb
ddlEstado.DataSource = Datos.ListarEstados()
ddlEstado.DataTextField = "nombre"
ddlEstado.DataValueField = "idEstado"
ddlEstado.DataBind()
ddlEstado.Items.Insert(0, New ListItem("Todos los estados", "0"))
```

Leer la selección:

```vb
Dim id As Integer = 0
Integer.TryParse(ddlEstado.SelectedValue, id)
```

### 4.2 `GridView` con columnas a mano

```aspx
<asp:GridView ID="gvPropuestas" runat="server"
    AutoGenerateColumns="False"
    AllowPaging="True" PageSize="12"
    AllowSorting="True"
    OnPageIndexChanging="gvPropuestas_PageIndexChanging"
    OnSorting="gvPropuestas_Sorting"
    OnRowDataBound="gvPropuestas_RowDataBound">
    <Columns>
        <asp:BoundField DataField="nombreCliente" HeaderText="Cliente" SortExpression="nombreCliente" />
        <asp:BoundField DataField="monto" HeaderText="Monto" DataFormatString="{0:N0}" />
        <asp:TemplateField HeaderText="Estado">
            <ItemTemplate>
                <asp:Label ID="lblEstado" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <EmptyDataTemplate>
        <div class="vacio">Sin resultados</div>
    </EmptyDataTemplate>
</asp:GridView>
```

Enlazar:

```vb
gvPropuestas.DataSource = tabla
gvPropuestas.DataBind()
```

Paginación (si enlazas toda la tabla filtrada):

```vb
Protected Sub gvPropuestas_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
    gvPropuestas.PageIndex = e.NewPageIndex
    CargarGrilla()
End Sub
```

> Para volúmenes grandes se hace paginación en SQL con `OFFSET/FETCH` o `ObjectDataSource`. Con 600 filas, paginar en memoria es correcto y simple.

Formatear una fila:

```vb
Protected Sub gvPropuestas_RowDataBound(sender As Object, e As GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Return

    Dim fila As DataRowView = TryCast(e.Row.DataItem, DataRowView)
    Dim lbl As Label = TryCast(e.Row.FindControl("lblEstado"), Label)

    lbl.Text = Convert.ToString(fila("estado"))
    lbl.CssClass = "badge " & Formato.BadgeEstado(fila("codigoEstado"))
End Sub
```

### 4.3 Botón que consulta

```aspx
<asp:TextBox ID="txtTexto" runat="server" />
<asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
```

```vb
Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
    gvPropuestas.PageIndex = 0
    CargarGrilla()
End Sub
```

### 4.4 Redirección limpia

```vb
Response.Redirect("PropuestaDetalle.aspx?id=" & id.ToString(), False)
Context.ApplicationInstance.CompleteRequest()
```

Evita el `ThreadAbortException` que lanza `Response.Redirect(url)` con `endResponse=True`.

---

## 5. Validación

### En el marcado

```aspx
<asp:TextBox ID="txtMonto" runat="server" TextMode="Number" min="0" step="0.01" />
<asp:RequiredFieldValidator ID="valMonto" runat="server"
    ControlToValidate="txtMonto" ErrorMessage="Ingresa el monto."
    CssClass="error-campo" Display="Dynamic" />
<asp:RegularExpressionValidator ID="regMonto" runat="server"
    ControlToValidate="txtMonto" ValidationExpression="^\d+([.,]\d{1,2})?$"
    ErrorMessage="Monto invalido." CssClass="error-campo" Display="Dynamic" />
```

### En el servidor (siempre)

```vb
If Not Page.IsValid Then Return
Dim monto As Decimal = Formato.DecimalDe(txtMonto.Text)
If monto <= 0D Then
    MostrarError("El monto debe ser mayor que cero.")
    Return
End If
```

El cliente se puede saltar; el servidor no.

---

## 6. ADO.NET parametrizado

### Consulta → `DataTable`

```vb
Public Function Listar(texto As String) As DataTable
    Const sql As String = "
        SELECT idPropuesta, nombreCliente, monto
        FROM dbo.vwPropuestaDetalle
        WHERE (@texto = '' OR nombreCliente LIKE '%' + @texto + '%')"

    Using cn As SqlConnection = Conexion.Abrir()
        Using cmd As New SqlCommand(sql, cn)
            cmd.Parameters.Add(New SqlParameter("@texto", SqlDbType.VarChar, 60) With {.Value = texto})
            Using da As New SqlDataAdapter(cmd)
                Dim t As New DataTable()
                da.Fill(t)
                Return t
            End Using
        End Using
    End Using
End Function
```

### Insertar y obtener el ID

```vb
Const sql As String = "
    INSERT INTO dbo.Propuesta (idCuenta, idEstado, monto, fechaSolicitud)
    VALUES (@idCuenta, @idEstado, @monto, SYSDATETIME());
    SELECT CAST(SCOPE_IDENTITY() AS INT);"

Dim idNuevo As Integer = Convert.ToInt32(cmd.ExecuteScalar())
```

### Transacción

```vb
Using cn As SqlConnection = Conexion.Abrir()
    Using tx As SqlTransaction = cn.BeginTransaction()
        Try
            ' UPDATE ...
            ' INSERT auditoria ...
            tx.Commit()
        Catch
            tx.Rollback()
            Throw
        End Try
    End Using
End Using
```

### Parámetro OUTPUT (procedimientos almacenados)

```vb
Dim p As New SqlParameter("@filas", SqlDbType.Int) With {.Direction = ParameterDirection.Output}
cmd.Parameters.Add(p)
cmd.CommandType = CommandType.StoredProcedure
cmd.CommandText = "dbo.Rcp_Cliente_Eliminar"
cmd.ExecuteNonQuery()
Dim filas As Integer = Convert.ToInt32(p.Value)
```

### `DBNull` no es `Nothing`

```vb
Dim valor As Object = If(esNulo, CObj(DBNull.Value), CObj(dato))
cmd.Parameters.Add(New SqlParameter("@observacion", SqlDbType.VarChar, 300) With {.Value = valor})
```

---

## 7. Errores típicos y su solución

| Síntoma | Causa | Solución |
| --- | --- | --- |
| `UnobtrusiveValidationMode requiere ScriptResourceMapping para 'jquery'` | .NET 4.5+ usa validación con jQuery por defecto | `<appSettings><add key="ValidationSettings:UnobtrusiveValidationMode" value="None"/></appSettings>` |
| El navegador rechaza `4.25` en un `TextMode="Number"` | `step` por defecto es `1` | `step="0.01"` (monto) o `step="0.001"` (tasa) |
| `RangeValidator Type="Double"` marca error con `4.25` | Cultura es-CL: el punto es separador de miles → 425 | Validar en servidor con `Decimal.TryParse` invariante, o usar coma |
| Acentos y `·` salen como `Â·` | El `.aspx` se lee como Windows-1252 | `<globalization fileEncoding="utf-8" requestEncoding="utf-8" responseEncoding="utf-8" />` |
| El CSS del encabezado de `GridView` no aplica | `GridView` no siempre renderiza `<thead>` | Usa selectores `.tabla th`, no `.tabla thead th` |
| `ThreadAbortException` al redirigir | `Response.Redirect(url)` corta el hilo | `Response.Redirect(url, False)` + `CompleteRequest()` |
| `La clase 'DataTable' no se puede indizar` (BC30367) | En VB una función `Tabla` y una variable `tabla` chocan (no distingue mayúsculas) | Renombra la función o la variable |
| `No está definido el tipo 'ComVisible'` | Falta importar el espacio de nombres | `Imports System.Runtime.InteropServices` |
| El control no existe en el code-behind | Falta el `.aspx.designer.vb` en un Web Application | Declara el control con `Protected WithEvents` |
| `Page.IsValid` siempre `False` | Un validador quedó inválido o sin `ControlToValidate` | Revisa los validadores y el valor enviado |
| La selección del combo se pierde | Se rellenó el combo en cada postback | Rellénalo solo con `If Not IsPostBack` |
| `ViewState` gigante | Se enlazó una tabla enorme | Enlaza de nuevo desde SQL; no guardes la grilla |

---

## 8. Depurar en Visual Studio

1. **Breakpoint** en el code-behind (`Page_Load`, `btnGuardar_Click`, `RowDataBound`).
2. **F5** → IIS Express → reproduce el clic.
3. Inspecciona:
   - `IsPostBack`, `Page.IsValid`.
   - `txtMonto.Text`, `ddlEstado.SelectedValue`.
   - `ViewState("orden")`, `Session("usuario")`.
   - La `DataTable`: `tabla.Rows.Count`, `tabla.Rows(0)("nombreCliente")`.
4. Ventanas útiles: **Locals**, **Watch**, **Immediate Window**, **Call Stack**.
5. Para ver el HTML generado: clic derecho en el navegador → *Ver código fuente*; o `Page.Trace` / `trace.axd`.
6. Para SQL: ejecuta la misma consulta en SSMS/`sqlcmd` con los valores que viste en el breakpoint.

Truco: si el error ocurre antes de tu código, activa `customErrors="Off"` (ya está) y mira la **pila de excepción** que muestra ASP.NET.

---

## 9. Seguridad mínima que debes poder explicar

- **SQL injection**: siempre parámetros (`@texto`), nunca concatenar.
- **XSS**: `Server.HtmlEncode` al mostrar texto que viene de la base o del usuario; `<%: Eval(...) %>` ya codifica.
- **Validación doble**: cliente para UX, servidor para seguridad.
- **Errores**: `customErrors="Off"` solo en desarrollo; en producción `RemoteOnly`.
- **Secretos**: la cadena de conexión va en `Web.config`; en producción, cifrada o en un proveedor de secretos.

---

## 10. Cómo agregar una página nueva (lo que te pidieron)

1. **Agregar > Nuevo elemento > Formulario Web** con página maestra.
2. Arrastra los controles: `TextBox`, `Button`, `GridView`.
3. En `Page_Load` (`If Not IsPostBack`), llena combos si hay.
4. En el `Click` del botón, llama a la clase shared y enlaza la grilla:

```vb
Protected Sub btnCargar_Click(sender As Object, e As EventArgs)
    Dim tabla As DataTable = ContextoApp.Datos.Listar(txtTexto.Text.Trim(), 0, Nothing, Nothing)
    gvDatos.DataSource = tabla
    gvDatos.DataBind()
End Sub
```

5. **F5** y prueba con datos reales.

Eso es exactamente el patrón de la prueba: **página → clase → shared → SQL → grilla**.

---

## 11. Preguntas rápidas de entrevista

**¿Qué es un postback?**
El envío del formulario a la misma página; ASP.NET reconstruye la página, carga ViewState, ejecuta el evento del control y vuelve a renderizar.

**¿ViewState vs Session?**
ViewState viaja en la página (cliente); Session vive en el servidor por usuario.

**¿Por qué `Module`/`Shared`?**
Para no instanciar la capa de datos en cada evento y compartir una instancia segura **sin estado** en todo el sitio.

**¿Cómo evitas SQL injection?**
Parámetros (`SqlParameter`), nunca concatenación.

**¿Cómo paginas una grilla?**
`GridView.AllowPaging` + `PageIndexChanging`, o paginación SQL con `OFFSET/FETCH`/`ObjectDataSource`.

**¿Cómo muestras un mensaje al usuario?**
`Label`/`Panel` con clase de alerta; no hay `MessageBox`.

**¿Dónde pones la cadena de conexión?**
`Web.config`, sección `connectionStrings`, y se lee con `ConfigurationManager`.
