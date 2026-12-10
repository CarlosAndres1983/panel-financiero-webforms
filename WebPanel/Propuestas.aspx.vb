Option Strict On
Option Explicit On

Imports System.Data
Imports System.Globalization

''' <summary>
''' Bandeja de propuestas: filtros, grilla con paginacion y orden,
''' y acceso al detalle.
''' </summary>
Partial Public Class Propuestas
    Inherits System.Web.UI.Page

    Private ReadOnly Property Datos As PropuestasDatos
        Get
            Return ContextoApp.Datos
        End Get
    End Property

    ''' <summary>Orden actual de la grilla, guardado en ViewState entre postbacks.</summary>
    Private Property Orden As String
        Get
            Dim valor As Object = ViewState("orden")
            If valor Is Nothing Then Return "fechaSolicitud DESC"
            Return Convert.ToString(valor)
        End Get
        Set(value As String)
            ViewState("orden") = value
        End Set
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarEstados()
            CargarGrilla()
        End If
    End Sub

    ' ------------------------------------------------------------------ filtros

    Private Sub CargarEstados()
        ddlEstado.DataSource = Datos.ListarEstados()
        ddlEstado.DataTextField = "nombre"
        ddlEstado.DataValueField = "idEstado"
        ddlEstado.DataBind()
        ddlEstado.Items.Insert(0, New ListItem("Todos los estados", "0"))
    End Sub

    Private Sub CargarGrilla()
        Dim texto As String = txtTexto.Text.Trim()

        Dim idEstado As Integer = 0
        Integer.TryParse(ddlEstado.SelectedValue, idEstado)

        Dim desde As Date? = Formato.FechaOpcional(txtDesde.Text)
        Dim hasta As Date? = Formato.FechaOpcional(txtHasta.Text)

        Dim tabla As DataTable = Datos.Listar(texto, idEstado, desde, hasta)
        Dim vista As New DataView(tabla)
        vista.Sort = Orden

        gvPropuestas.DataSource = vista
        gvPropuestas.DataBind()

        Dim cultura As CultureInfo = CultureInfo.GetCultureInfo("es-CL")
        Dim sufijo As String = If(tabla.Rows.Count = 1, " propuesta", " propuestas")
        lblConteo.Text = tabla.Rows.Count.ToString("N0", cultura) & sufijo
    End Sub

    ' ------------------------------------------------------------------ eventos

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        gvPropuestas.PageIndex = 0
        CargarGrilla()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtTexto.Text = ""
        ddlEstado.SelectedIndex = 0
        txtDesde.Text = ""
        txtHasta.Text = ""
        gvPropuestas.PageIndex = 0
        Orden = "fechaSolicitud DESC"
        CargarGrilla()
    End Sub

    Protected Sub gvPropuestas_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvPropuestas.PageIndex = e.NewPageIndex
        CargarGrilla()
    End Sub

    Protected Sub gvPropuestas_Sorting(sender As Object, e As GridViewSortEventArgs)
        Dim direccion As String = "ASC"
        If Orden.StartsWith(e.SortExpression & " ", StringComparison.OrdinalIgnoreCase) AndAlso
           Orden.EndsWith("ASC", StringComparison.OrdinalIgnoreCase) Then
            direccion = "DESC"
        End If

        Orden = e.SortExpression & " " & direccion
        gvPropuestas.PageIndex = 0
        CargarGrilla()
    End Sub

    ''' <summary>Pinta el badge de estado de cada fila.</summary>
    Protected Sub gvPropuestas_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Return

        Dim vista As DataRowView = TryCast(e.Row.DataItem, DataRowView)
        If vista Is Nothing Then Return

        Dim lbl As Label = TryCast(e.Row.FindControl("lblEstado"), Label)
        If lbl Is Nothing Then Return

        lbl.Text = Convert.ToString(vista("estado"))
        lbl.CssClass = "badge " & Formato.BadgeEstado(vista("codigoEstado"))
    End Sub

End Class
