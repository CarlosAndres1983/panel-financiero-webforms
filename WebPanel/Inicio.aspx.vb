Option Strict On
Option Explicit On

Imports System.Data
Imports System.Globalization

''' <summary>
''' Tablero de inicio. Arma tres bloques con datos de SQL: KPIs, distribucion
''' por estado y ultimas solicitudes.
''' </summary>
Partial Public Class Inicio
    Inherits System.Web.UI.Page

    Private ReadOnly Property Datos As PropuestasDatos
        Get
            Return ContextoApp.Datos
        End Get
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarResumen()
            CargarDistribucion()
            CargarUltimas()
        End If
    End Sub

    Private Sub CargarResumen()
        Dim fila As DataRow = Datos.Resumen()
        If fila Is Nothing Then
            lblTotal.Text = "0"
            lblPendientes.Text = "0"
            lblAprobadas.Text = "0"
            lblMonto.Text = Formato.Clp(0)
            lblMontoAprobado.Text = Formato.Clp(0)
            Return
        End If

        Dim cultura As CultureInfo = CultureInfo.GetCultureInfo("es-CL")
        lblTotal.Text = Entero(fila("total")).ToString("N0", cultura)
        lblPendientes.Text = Entero(fila("pendientes")).ToString("N0", cultura)
        lblAprobadas.Text = Entero(fila("aprobadas")).ToString("N0", cultura)
        lblMonto.Text = Formato.Clp(fila("montoClp"))
        lblMontoAprobado.Text = Formato.Clp(fila("montoAprobadoClp"))
    End Sub

    Private Sub CargarDistribucion()
        Dim tabla As DataTable = Datos.DistribucionEstados()

        Dim total As Integer = 0
        For Each fila As DataRow In tabla.Rows
            total += Entero(fila("cantidad"))
        Next

        tabla.Columns.Add("porcentaje", GetType(Integer))
        tabla.Columns.Add("clase", GetType(String))
        tabla.Columns.Add("claseBarra", GetType(String))
        tabla.Columns.Add("montoTexto", GetType(String))

        For Each fila As DataRow In tabla.Rows
            Dim cantidad As Integer = Entero(fila("cantidad"))
            Dim clase As String = Formato.BadgeEstado(fila("codigo"))

            fila("porcentaje") = Formato.Porcentaje(cantidad, total)
            fila("clase") = clase
            fila("claseBarra") = clase.Replace("badge-", "barra-")
            fila("montoTexto") = Formato.Clp(fila("monto"))
        Next

        rptDistribucion.DataSource = tabla
        rptDistribucion.DataBind()
    End Sub

    Private Sub CargarUltimas()
        Dim tabla As DataTable = Datos.Ultimas(5)

        tabla.Columns.Add("fechaTexto", GetType(String))
        tabla.Columns.Add("montoTexto", GetType(String))
        tabla.Columns.Add("clase", GetType(String))

        For Each fila As DataRow In tabla.Rows
            fila("fechaTexto") = Formato.Fecha(fila("fechaSolicitud"), "dd-MM-yyyy HH:mm")
            fila("montoTexto") = Formato.Monto(fila("monto"), fila("moneda"))
            fila("clase") = Formato.BadgeEstado(fila("codigoEstado"))
        Next

        rptUltimas.DataSource = tabla
        rptUltimas.DataBind()
    End Sub

    Private Shared Function Entero(valor As Object) As Integer
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then Return 0
        Return Convert.ToInt32(valor)
    End Function

End Class
