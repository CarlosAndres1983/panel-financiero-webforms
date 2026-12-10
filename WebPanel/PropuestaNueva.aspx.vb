Option Strict On
Option Explicit On

''' <summary>
''' Alta de propuesta: combos cargados desde SQL, validacion de cliente y
''' servidor, INSERT parametrizado y redireccion al detalle.
''' </summary>
Partial Public Class PropuestaNueva
    Inherits System.Web.UI.Page

    Private ReadOnly Property Datos As PropuestasDatos
        Get
            Return ContextoApp.Datos
        End Get
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarCatalogos()
        End If
    End Sub

    Private Sub CargarCatalogos()
        ddlCuenta.DataSource = Datos.ListarCuentas()
        ddlCuenta.DataTextField = "etiqueta"
        ddlCuenta.DataValueField = "idCuenta"
        ddlCuenta.DataBind()
        ddlCuenta.Items.Insert(0, New ListItem("-- Selecciona una cuenta --", ""))

        ddlEstado.DataSource = Datos.ListarEstados()
        ddlEstado.DataTextField = "nombre"
        ddlEstado.DataValueField = "idEstado"
        ddlEstado.DataBind()

        ' Deja "Pendiente" seleccionado por defecto.
        Dim pendiente As ListItem = ddlEstado.Items.FindByValue("1")
        If pendiente IsNot Nothing Then
            ddlEstado.ClearSelection()
            pendiente.Selected = True
        End If

        txtPlazo.Text = "30"
        txtTasa.Text = "3.6"
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        If Not Page.IsValid Then Return

        Try
            Dim idCuenta As Integer = Formato.EnteroDe(ddlCuenta.SelectedValue)
            If idCuenta <= 0 Then
                MostrarError("Selecciona una cuenta válida.")
                Return
            End If

            Dim monto As Decimal = Formato.DecimalDe(txtMonto.Text)
            Dim plazo As Integer = Formato.EnteroDe(txtPlazo.Text)
            Dim tasa As Decimal = Formato.DecimalDe(txtTasa.Text)
            Dim asesor As String = txtAsesor.Text.Trim()
            Dim producto As String = ddlProducto.SelectedValue
            Dim idEstado As Integer = Formato.EnteroDe(ddlEstado.SelectedValue)

            If monto <= 0D Then
                MostrarError("El monto debe ser mayor que cero.")
                Return
            End If
            If plazo <= 0 Then
                MostrarError("El plazo debe ser mayor que cero.")
                Return
            End If
            If tasa < 0D OrElse tasa > 100D Then
                MostrarError("La tasa debe estar entre 0 y 100.")
                Return
            End If
            If String.IsNullOrWhiteSpace(asesor) Then
                MostrarError("Ingresa el nombre del asesor.")
                Return
            End If
            If idEstado <= 0 Then
                MostrarError("Selecciona un estado inicial válido.")
                Return
            End If

            Dim idNuevo As Integer = Datos.Insertar(idCuenta, idEstado, producto, monto, plazo, tasa,
                                                    txtObservacion.Text, asesor)

            Response.Redirect("PropuestaDetalle.aspx?id=" & idNuevo.ToString() & "&ok=1", False)
            Context.ApplicationInstance.CompleteRequest()

        Catch ex As Exception
            MostrarError("No se pudo guardar: " & ex.Message)
        End Try
    End Sub

    Private Sub MostrarError(mensaje As String)
        pnlError.Visible = True
        lblError.Text = Server.HtmlEncode(mensaje)
    End Sub

End Class
