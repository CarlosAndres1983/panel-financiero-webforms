Option Strict On
Option Explicit On

Imports System.IO

''' <summary>
''' Layout comun: barra superior, navegacion y pie.
''' El code-behind solo marca el link activo segun la pagina actual.
''' </summary>
Partial Public Class SiteMaster
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim actual As String = Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath)

        lnkInicio.Attributes("class") = If(EsPagina(actual, "Inicio.aspx"), "active", "")
        lnkPropuestas.Attributes("class") = If(
            EsPagina(actual, "Propuestas.aspx") OrElse
            EsPagina(actual, "PropuestaNueva.aspx") OrElse
            EsPagina(actual, "PropuestaDetalle.aspx"), "active", "")
    End Sub

    Private Shared Function EsPagina(actual As String, nombre As String) As Boolean
        Return String.Equals(actual, nombre, StringComparison.OrdinalIgnoreCase)
    End Function

End Class
