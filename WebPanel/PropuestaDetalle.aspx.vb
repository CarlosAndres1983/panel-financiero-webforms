Option Strict On
Option Explicit On

Imports System.Data
Imports System.Globalization

''' <summary>
''' Detalle de una propuesta: datos, cliente, observacion, acciones de
''' aprobar/rechazar y el historial de auditoria.
''' </summary>
Partial Public Class PropuestaDetalle
    Inherits System.Web.UI.Page

    Private _id As Integer

    Private ReadOnly Property Datos As PropuestasDatos
        Get
            Return ContextoApp.Datos
        End Get
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not Integer.TryParse(Request.QueryString("id"), _id) OrElse _id <= 0 Then
            pnlDetalle.Visible = False
            pnlNoExiste.Visible = True
            Return
        End If

        If Not IsPostBack Then
            CargarDetalle()
            MostrarMensaje()
        End If
    End Sub

    ' ------------------------------------------------------------------ carga

    Private Sub CargarDetalle()
        Dim fila As DataRow = Datos.Obtener(_id)
        If fila Is Nothing Then
            pnlDetalle.Visible = False
            pnlNoExiste.Visible = True
            Return
        End If

        pnlNoExiste.Visible = False
        pnlDetalle.Visible = True

        Dim cultura As CultureInfo = CultureInfo.GetCultureInfo("es-CL")
        Dim codigoEstado As String = Convert.ToString(fila("codigoEstado"))

        lblId.Text = _id.ToString()
        lblCliente.Text = Server.HtmlEncode(Convert.ToString(fila("nombreCliente")))
        lblProducto.Text = Server.HtmlEncode(Convert.ToString(fila("tipoProducto")).Replace("_", " "))
        lblCuenta.Text = Server.HtmlEncode(Convert.ToString(fila("numeroCuenta")))

        lblEstado.Text = Convert.ToString(fila("estado"))
        lblEstado.CssClass = "badge badge-lg " & Formato.BadgeEstado(codigoEstado)

        lblMonto.Text = Formato.Monto(fila("monto"), fila("moneda"))
        lblMontoClp.Text = Formato.Clp(fila("montoClp"))
        lblPlazo.Text = Convert.ToInt32(fila("plazoDias")).ToString("N0", cultura) & " días"
        lblTasa.Text = Convert.ToDecimal(fila("tasaAnual")).ToString("N3", cultura) & " %"
        lblAsesor.Text = Server.HtmlEncode(Convert.ToString(fila("asesor")))
        lblFechaSolicitud.Text = Formato.FechaHora(fila("fechaSolicitud"))
        lblFechaResolucion.Text = If(Convert.IsDBNull(fila("fechaResolucion")),
                                     "Pendiente",
                                     Formato.FechaHora(fila("fechaResolucion")))
        lblUsuarioResolucion.Text = If(Convert.IsDBNull(fila("usuarioResolucion")),
                                       "—",
                                       Server.HtmlEncode(Convert.ToString(fila("usuarioResolucion"))))

        lblNombreCliente.Text = Server.HtmlEncode(Convert.ToString(fila("nombreCliente")))
        lblRut.Text = Server.HtmlEncode(Convert.ToString(fila("rutCliente")))
        lblSegmento.Text = Server.HtmlEncode(Convert.ToString(fila("segmento")))
        lblEjecutivo.Text = Server.HtmlEncode(Convert.ToString(fila("ejecutivo")))
        lblEmail.Text = Server.HtmlEncode(Convert.ToString(fila("emailCliente")))
        lblNumeroCuenta.Text = Server.HtmlEncode(Convert.ToString(fila("numeroCuenta")))
        lblTipoCuenta.Text = Server.HtmlEncode(Convert.ToString(fila("tipoCuenta")) & " · " & Convert.ToString(fila("moneda")))
        lblSaldo.Text = Formato.Monto(fila("saldoCuenta"), fila("moneda"))

        lblObservacion.Text = If(Convert.IsDBNull(fila("observacion")),
                                 "Sin observación.",
                                 Server.HtmlEncode(Convert.ToString(fila("observacion"))))

        ' Solo se puede resolver si sigue pendiente o en revision.
        pnlResolucion.Visible = EsResoluble(codigoEstado)

        CargarAuditoria()
    End Sub

    Private Sub CargarAuditoria()
        Dim tabla As DataTable = Datos.Auditoria(_id)

        tabla.Columns.Add("fechaTexto", GetType(String))
        tabla.Columns.Add("claseAnterior", GetType(String))
        tabla.Columns.Add("claseNuevo", GetType(String))

        For Each fila As DataRow In tabla.Rows
            fila("fechaTexto") = Formato.FechaHora(fila("fecha"))
            fila("claseAnterior") = Formato.BadgeEstadoPorNombre(fila("estadoAnterior"))
            fila("claseNuevo") = Formato.BadgeEstadoPorNombre(fila("estadoNuevo"))
        Next

        rptAuditoria.DataSource = tabla
        rptAuditoria.DataBind()
        lblSinAuditoria.Visible = tabla.Rows.Count = 0
    End Sub

    Private Shared Function EsResoluble(codigoEstado As String) As Boolean
        Return String.Equals(codigoEstado, "PEND", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(codigoEstado, "REVI", StringComparison.OrdinalIgnoreCase)
    End Function

    ' ------------------------------------------------------------------ acciones

    Protected Sub btnAprobar_Click(sender As Object, e As EventArgs)
        CambiarEstado(2, "aprobada", False)
    End Sub

    Protected Sub btnRechazar_Click(sender As Object, e As EventArgs)
        CambiarEstado(3, "rechazada", True)
    End Sub

    Private Sub CambiarEstado(idNuevo As Integer, resultado As String, exigeComentario As Boolean)
        Try
            If exigeComentario AndAlso String.IsNullOrWhiteSpace(txtComentario.Text) Then
                pnlError.Visible = True
                lblError.Text = "Para rechazar debes escribir un comentario."
                Return
            End If

            Dim cambiado As Boolean = Datos.CambiarEstado(_id, idNuevo, ContextoApp.UsuarioActual, txtComentario.Text.Trim())

            Dim destino As String = "PropuestaDetalle.aspx?id=" & _id.ToString()
            If cambiado Then
                destino &= "&msj=" & resultado
            Else
                destino &= "&msj=sincambio"
            End If

            Response.Redirect(destino, False)
            Context.ApplicationInstance.CompleteRequest()

        Catch ex As Exception
            pnlError.Visible = True
            lblError.Text = Server.HtmlEncode("No se pudo actualizar: " & ex.Message)
        End Try
    End Sub

    ' ------------------------------------------------------------------ mensajes

    Private Sub MostrarMensaje()
        Dim ok As String = Request.QueryString("ok")
        Dim msj As String = Request.QueryString("msj")

        Select Case True
            Case ok = "1"
                pnlOk.Visible = True
                lblOk.Text = "Propuesta creada correctamente."
            Case msj = "aprobada"
                pnlOk.Visible = True
                lblOk.Text = "Propuesta aprobada. El cambio quedó en la auditoría."
            Case msj = "rechazada"
                pnlOk.Visible = True
                lblOk.Text = "Propuesta rechazada. El cambio quedó en la auditoría."
            Case msj = "sincambio"
                pnlError.Visible = True
                lblError.Text = "La propuesta ya estaba en ese estado."
        End Select
    End Sub

End Class
