Option Strict On
Option Explicit On

Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Punto unico de acceso a SQL Server.
''' La cadena de conexion vive en Web.config (name="Panel").
''' No se instancia: todos los miembros son Shared.
''' </summary>
Public NotInheritable Class Conexion

    Private Sub New()
    End Sub

    ''' <summary>Cadena de conexion leida de Web.config.</summary>
    Public Shared ReadOnly Property Cadena As String
        Get
            Dim cs As ConnectionStringSettings = ConfigurationManager.ConnectionStrings("Panel")
            If cs Is Nothing OrElse String.IsNullOrWhiteSpace(cs.ConnectionString) Then
                Throw New InvalidOperationException("Falta la cadena de conexion 'Panel' en Web.config.")
            End If
            Return cs.ConnectionString
        End Get
    End Property

    ''' <summary>Abre una conexion nueva. El que la crea es responsable de cerrarla (Using).</summary>
    Public Shared Function Abrir() As SqlConnection
        Dim cn As New SqlConnection(Cadena)
        cn.Open()
        Return cn
    End Function

    ''' <summary>Crea un parametro convirtiendo Nothing en DBNull.</summary>
    Public Shared Function Parametro(nombre As String, valor As Object) As SqlParameter
        Dim valorFinal As Object = If(valor Is Nothing, CObj(DBNull.Value), valor)
        Return New SqlParameter(nombre, valorFinal)
    End Function

End Class
