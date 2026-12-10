# Guía de estilos: del diseñador “pelado” al navegador

Esta guía responde a una duda muy concreta:

> En el diseñador de Visual Studio los controles se ven sin estilo. ¿Dónde está el estilo y cómo lo reviso?

La respuesta corta: **el diseñador te muestra la estructura, no el diseño final**. El estilo real está en `WebPanel/Content/site.css` y se aplica cuando la página se ejecuta en el navegador.

---

## 1. La idea central

En Web Forms hay dos capas separadas:

| Capa | Archivo | Qué define |
| --- | --- | --- |
| Estructura | `Inicio.aspx`, `Propuestas.aspx`, etc. | Qué controles hay y qué clase CSS lleva cada uno (`CssClass`) |
| Presentación | `Content/site.css` | Cómo se ven esas clases: colores, tamaños, márgenes, tablas, botones |
| Layout común | `Site.master` | Topbar, navegación, contenedor y pie que envuelven todas las páginas |

El `.aspx` no “tiene” el estilo: solo dice `CssClass="input"`. El CSS dice qué significa `.input`.

```aspx
<!-- En el ASPX -->
<asp:TextBox ID="txtTexto" runat="server" CssClass="input" />
```

```html
<!-- En el navegador se convierte en esto -->
<input type="text" class="input" />
```

```css
/* En site.css */
.input {
    width: 100%;
    padding: .6rem .75rem;
    border: 1px solid var(--line);
    border-radius: 10px;
}

.input:focus {
    border-color: var(--brand-2);
    box-shadow: 0 0 0 3px rgba(99, 102, 241, .18);
}
```

El diseñador de Visual Studio **no aplica** ese `.input`; el navegador sí. Por eso se ve “puro”.

---

## 2. Por qué el diseñador se ve sin estilos

No es un error del proyecto. Es una limitación conocida del diseñador de Web Forms:

- No carga `Content/site.css` en la vista **Diseño**.
- No resuelve bien la página maestra (`MasterPageFile`).
- `CssClass` solo agrega un atributo `class` al HTML final; no cambia el control en el diseñador.
- `GridView`, `Repeater` y `TemplateField` son plantillas: el diseñador muestra placeholders, no las filas reales.
- Los validadores (`RequiredFieldValidator`, etc.) y los `Panel` tampoco tienen una representación visual real.
- El diseñador no ejecuta el code-behind, así que no ve datos ni clases generadas en `RowDataBound`.

> Regla práctica: usa el diseñador para ubicar controles y revisar la estructura. Usa el **navegador** para revisar el estilo.

---

## 3. El viaje de una página

```text
Site.master
  ├── <head> → carga Content/site.css
  ├── topbar / nav / footer
  └── <asp:ContentPlaceHolder ID="Contenido">
          ↑
     Inicio.aspx (solo el contenido)
          ↓
     navegador: HTML + CSS
```

`Inicio.aspx` no tiene `<html>`, `<head>` ni `<body>`: eso lo pone `Site.master`.

```aspx
<%@ Page Title="Inicio" MasterPageFile="~/Site.master" ... %>

<asp:Content ContentPlaceHolderID="Contenido" runat="server">
    <div class="page-head">
        ...
    </div>
</asp:Content>
```

Por eso, si agregas una página nueva, **debes marcar la página maestra**. Si no, no tendrás ni el CSS ni la navegación.

---

## 4. Ejemplo guiado: `Inicio.aspx`

Vamos a seguir tres bloques reales de la página.

### 4.1 Encabezado de la página

```aspx
<div class="page-head">
    <div>
        <p class="eyebrow">Resumen operativo</p>
        <h1>Bandeja de propuestas</h1>
        <p class="lede">Vista general del flujo de propuestas de inversión...</p>
    </div>
    <div class="page-actions">
        <a class="btn btn-ghost" href="Propuestas.aspx">Ver bandeja</a>
        <a class="btn btn-primary" href="PropuestaNueva.aspx">+ Nueva propuesta</a>
    </div>
</div>
```

Clases que intervienen:

| Clase | Dónde está en `site.css` | Qué hace |
| --- | --- | --- |
| `.page-head` | sección “layout” | Flex, separa título de acciones, margen inferior |
| `.eyebrow` | sección “layout” | Texto pequeño, mayúsculas, color de marca |
| `.lede` | sección “layout” | Texto secundario gris |
| `.page-actions` | sección “layout” | Agrupa botones a la derecha |
| `.btn`, `.btn-ghost`, `.btn-primary` | sección “botones” | Forma base y variantes de botón |

Si quieres cambiar el espacio del encabezado, buscas `.page-head` en `site.css`. Si quieres cambiar el botón, buscas `.btn-primary`. No tocas el diseñador.

### 4.2 Tarjetas KPI

```aspx
<div class="kpis">
    <article class="kpi">
        <span class="kpi-label">Propuestas totales</span>
        <strong class="kpi-value"><asp:Label ID="lblTotal" runat="server" /></strong>
        <span class="kpi-foot">Histórico completo</span>
    </article>
    ...
</div>
```

- `.kpis` crea la grilla de 4 columnas.
- `.kpi` es la tarjeta blanca con borde superior.
- `.kpi-warn` y `.kpi-ok` cambian el color del borde superior.
- `.kpi-value` es el número grande.

El `asp:Label` no necesita clase: hereda el estilo de `.kpi-value` porque está dentro de ese `<strong>`.

### 4.3 Tabla de últimas solicitudes

```aspx
<table class="tabla tabla-compacta">
    <thead>
        <tr>
            <th>Solicitud</th>
            <th>Cliente</th>
            <th class="num">Monto</th>
            <th>Estado</th>
        </tr>
    </thead>
    <tbody>
        <asp:Repeater ID="rptUltimas" runat="server">
            <ItemTemplate>
                <tr>
                    <td>...</td>
                    <td><%#: Eval("nombreCliente") %></td>
                    <td class="num"><%# Eval("montoTexto") %></td>
                    <td><span class='badge <%# Eval("clase") %>'><%#: Eval("estado") %></span></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
```

- `.tabla` estiliza `th`, `td`, hover y bordes.
- `.tabla-compacta` reduce el padding.
- `.num` alinea números a la derecha.
- `.badge` es la píldora de estado.
- `clase` se calcula en el code-behind con `Formato.BadgeEstado(...)`, que devuelve `badge-pendiente`, `badge-aprobada`, etc.

Ese es el puente entre **datos** y **estilo**:

```vb
' Inicio.aspx.vb
fila("clase") = Formato.BadgeEstado(fila("codigoEstado"))
```

```vb
' Formato.vb
Public Function BadgeEstado(codigo As Object) As String
    Select Case Convert.ToString(codigo).Trim().ToUpperInvariant()
        Case "PEND" : Return "badge-pendiente"
        Case "APRO" : Return "badge-aprobada"
        ...
    End Select
End Function
```

En el HTML final queda:

```html
<span class="badge badge-aprobada">Aprobada</span>
```

Y el CSS decide los colores de `.badge-aprobada`.

---

## 5. Control de Web Forms → HTML → clase CSS

| Control | HTML que genera | Ejemplo de clase |
| --- | --- | --- |
| `<asp:TextBox CssClass="input" />` | `<input class="input">` | `.input` |
| `<asp:DropDownList CssClass="input" />` | `<select class="input">` | `.input` |
| `<asp:Button CssClass="btn btn-primary" />` | `<input type="submit" class="btn btn-primary">` | `.btn`, `.btn-primary` |
| `<asp:Label CssClass="badge" />` | `<span class="badge">` | `.badge` |
| `<asp:Panel CssClass="card" />` | `<div class="card">` | `.card` |
| `<asp:GridView CssClass="tabla grilla" />` | `<table class="tabla grilla">` | `.tabla`, `.grilla` |
| `<asp:Repeater>` | No genera wrapper; repite el template | Las clases van en el template |
| `<asp:RequiredFieldValidator CssClass="error-campo" />` | `<span class="error-campo">` | `.error-campo` |
| `<asp:HyperLinkField>` | `<a href="...">` | Se estiliza con `.tabla a` o `.link` |
| `<a class="btn ...">` | Enlace normal | `.btn` |

> `CssClass` es la propiedad de los controles de servidor. En HTML puro se usa `class`. Son lo mismo al final.

---

## 6. Mapa de clases de `site.css`

No necesitas memorizar todo. Este es el mapa por secciones del archivo:

| Sección | Clases principales | Para qué |
| --- | --- | --- |
| Variables | `:root` | Colores, radios, sombras: cambia aquí la paleta completa |
| Topbar | `.topbar`, `.brand`, `.nav` | Barra superior y navegación |
| Layout | `.container`, `.page-head`, `.card`, `.grid-2` | Estructura general |
| KPIs | `.kpis`, `.kpi`, `.kpi-value` | Tarjetas del inicio |
| Tablas | `.tabla`, `.grilla`, `.pager` | Grids y tablas |
| Badges | `.badge`, `.badge-aprobada`, `.badge-pendiente` | Estados |
| Botones | `.btn`, `.btn-primary`, `.btn-ghost`, `.btn-ok`, `.btn-danger` | Acciones |
| Formularios | `.filtros`, `.campo`, `.input`, `.ayuda`, `.error-campo` | Inputs y filtros |
| Alertas | `.alerta`, `.alerta-error`, `.alerta-exito` | Mensajes |
| Detalle | `.datos`, `.destacado`, `.observacion` | Ficha de propuesta |
| Timeline | `.timeline`, `.timeline-dot` | Historial de auditoría |
| Responsive | `@media (max-width: 1000px)` y `680px` | Adaptación a móvil |

### Cambiar la paleta completa

Todo sale de variables:

```css
:root {
    --brand: #4338ca;
    --brand-2: #6366f1;
    --ok: #15803d;
    --danger: #b91c1c;
    ...
}
```

Si cambias `--brand` y `--brand-2`, cambian los botones principales, los enlaces, los focos y parte de las tarjetas. Es el primer lugar donde mirar si quieres personalizar.

---

## 7. Cómo estilizar un control nuevo (paso a paso)

### Paso 1: agregar el control con una clase

```aspx
<div class="campo">
    <label>Correo de contacto</label>
    <asp:TextBox ID="txtCorreo" runat="server" CssClass="input" TextMode="Email" />
    <span class="ayuda">Se usa para enviar el estado de la propuesta.</span>
</div>
```

- `.campo` ya existe: columna con etiqueta arriba.
- `.input` ya existe: caja de texto.
- `.ayuda` ya existe: texto pequeño gris.

### Paso 2: si necesitas algo propio, agrega una clase

```aspx
<asp:TextBox ID="txtCorreo" runat="server" CssClass="input input-correo" />
```

```css
/* al final de site.css, en una sección nueva */
.input-correo {
    text-transform: lowercase;
    letter-spacing: .01em;
}
```

No toques `site.css` en cualquier parte: agrega la clase en una sección con un comentario, para que después se encuentre.

### Paso 3: ejecutar y mirar en el navegador

1. **F5** en Visual Studio (o `.\run.ps1`).
2. **F12** → pestaña **Elements**.
3. Selecciona el control con el inspector.
4. Mira:
   - `class="input input-correo"` en el HTML.
   - Pestaña **Styles**: qué reglas se aplican y cuáles están tachadas.
   - Pestaña **Computed**: tamaño, color, padding final.
5. Si cambias algo en DevTools, es temporal. Cuando te guste, cópialo a `site.css`.
6. **Ctrl+F5** para recargar sin caché.

### Paso 4: revisar responsive

En DevTools activa el icono de dispositivo (o `Ctrl+Shift+M`) y prueba anchos de 1000 px y 680 px. Ahí actúan los `@media` del final de `site.css`.

---

## 8. Caso especial: `GridView`

`GridView` no es un control simple: genera una tabla con encabezado, filas, celdas y paginador. Se estiliza en varios niveles.

```aspx
<asp:GridView ID="gvPropuestas" runat="server"
    CssClass="tabla grilla"
    GridLines="None"
    AllowPaging="True"
    PageSize="12">
    <PagerSettings Mode="NumericFirstLast" />
    <PagerStyle CssClass="pager" />
    <Columns>
        <asp:BoundField DataField="monto" ItemStyle-CssClass="num" />
        <asp:TemplateField HeaderText="Estado">
            <ItemTemplate>
                <asp:Label ID="lblEstado" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
```

- `CssClass="tabla grilla"` va al `<table>`.
- `PagerStyle-CssClass="pager"` va al paginador.
- `ItemStyle-CssClass="num"` va a la celda de esa columna.
- El `TemplateField` permite poner HTML propio: ahí aparece el `<span class="badge">`.
- El badge se pinta en `RowDataBound`, porque depende del dato de cada fila.

```vb
Protected Sub gvPropuestas_RowDataBound(sender As Object, e As GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Return

    Dim vista As DataRowView = TryCast(e.Row.DataItem, DataRowView)
    Dim lbl As Label = TryCast(e.Row.FindControl("lblEstado"), Label)

    lbl.Text = Convert.ToString(vista("estado"))
    lbl.CssClass = "badge " & Formato.BadgeEstado(vista("codigoEstado"))
End Sub
```

### Un detalle que nos pasó en este proyecto

`GridView` no siempre genera `<thead>`. Por eso el CSS usa:

```css
.tabla th { ... }
```

y no:

```css
.tabla thead th { ... }   /* no siempre coincide */
```

Si un estilo de encabezado no aplica, revisa primero el HTML real en DevTools, no el diseñador.

---

## 9. `CssClass` vs estilos inline vs propiedades antiguas

En Web Forms antiguo era común esto:

```aspx
<asp:TextBox BackColor="White" Font-Bold="True" ForeColor="#333333" />
```

Eso genera `style="..."` en el HTML y **puede pisar** el CSS. En este proyecto se evita: todo va por `CssClass`.

| Forma | Ejemplo | Recomendación |
| --- | --- | --- |
| Clase CSS | `CssClass="input"` | ✅ Preferida |
| Inline | `Style="color:red"` | Solo para algo puntual |
| Propiedades | `BackColor`, `Font-Bold` | ❌ Evitarlas; mezclan diseño con markup |
| Tema (`App_Themes`) | Skin por control | Opcional, más legado |

---

## 10. Página maestra y rutas

La hoja de estilos se carga una sola vez, en `Site.master`:

```aspx
<link rel="stylesheet" href="<%= ResolveUrl("~/Content/site.css") %>" />
```

- `~` significa “raíz del sitio”.
- `ResolveUrl` funciona sin importar en qué carpeta esté la página.
- Si usas `href="../Content/site.css"` a mano, se rompe cuando la página cambia de nivel.

Si una página no tiene estilos, revisa en este orden:

1. ¿Tiene `MasterPageFile="~/Site.master"`?
2. ¿La consola/Network muestra `site.css` con 200 o 404?
3. ¿La clase está escrita igual en el ASPX y en el CSS?
4. ¿Hay caché? `Ctrl+F5`.
5. ¿Otra regla más específica la está pisando? Revisa **Styles** en DevTools.

---

## 11. Checklist para una página nueva

- [ ] Agregar **Web Form con página maestra** (`Site.master`).
- [ ] Usar `.container` (lo pone el master) y `.page-head` para el título.
- [ ] Envolver bloques en `.card` con `.card-head`.
- [ ] Poner `CssClass` a los controles (`input`, `btn btn-primary`, etc.).
- [ ] Si es una grilla: `CssClass="tabla grilla"` y `PagerStyle CssClass="pager"`.
- [ ] Si hay estados: usar `.badge` + `Formato.BadgeEstado`.
- [ ] Si hay mensajes: `.alerta alerta-exito` o `.alerta alerta-error`.
- [ ] Probar en el navegador con **F12**.
- [ ] Probar a 1000 px y 680 px.
- [ ] `Ctrl+F5` antes de concluir que “no funciona”.

---

## 12. Ejercicio práctico (10 minutos)

Para perderle el miedo al CSS:

1. Abre `Content/site.css`.
2. Cambia `--brand: #4338ca;` por otro color, por ejemplo `#0f766e`.
3. Guarda y recarga con `Ctrl+F5`.
4. Mira cómo cambian botones, enlaces y focos sin tocar ningún `.aspx`.
5. Agrega una clase nueva al final:

```css
.kpi-destacado {
    border-top-color: #0ea5e9;
    background: linear-gradient(180deg, #f0f9ff, #ffffff);
}
```

6. En `Inicio.aspx`, aplica `class="kpi kpi-destacado"` a una tarjeta.
7. Recarga y compárala con las demás.

Eso es todo el modelo mental: **clase en el ASPX → regla en el CSS → resultado en el navegador**.

---

## 13. Resumen para llevarlo en la cabeza

```text
¿Dónde está el estilo?      → Content/site.css
¿Cómo lo engancho?          → CssClass="..." en el control
¿Dónde lo veo?              → navegador (F5 / F12), no en el diseñador
¿Cómo lo cambio?            → edito la clase en site.css
¿Cómo lo adapto a móvil?    → @media al final de site.css
¿Por qué el diseñador miente? → no carga el CSS ni ejecuta la página
```

Si internalizas esas seis líneas, el diseñador deja de ser un problema: pasa a ser solo un borrador estructural.
