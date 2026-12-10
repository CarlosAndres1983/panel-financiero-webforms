Option Strict On
Option Explicit On

''' <summary>
''' Clase intermedia "compartida".
'''
''' Es exactamente el patron que resuelve el error clasico de la prueba:
''' la pagina no hace "New ClsDatos()" en cada evento; pide la instancia a este
''' modulo, que la crea UNA sola vez para todo el sitio.
'''
''' En VB.NET un Module ya es Shared por definicion: no se instancia y sus
''' miembros viven en el dominio de la aplicacion.
'''
''' REGLA IMPORTANTE: compartir es seguro solo si el objeto es SIN ESTADO.
''' PropuestasDatos abre y cierra su propia conexion en cada metodo, por lo que
''' no guarda nada entre llamadas. Si tuvieras que guardar datos de un usuario
''' (carrito, filtros, etc.) NO uses un Module: usa Session.
''' </summary>
Public Module ContextoApp

    Private _datos As PropuestasDatos

    ''' <summary>Instancia compartida de la capa de datos.</summary>
    Public ReadOnly Property Datos As PropuestasDatos
        Get
            If _datos Is Nothing Then
                _datos = New PropuestasDatos()
            End If
            Return _datos
        End Get
    End Property

    ''' <summary>
    ''' Usuario de la sesion actual. En la prueba real saldria del login;
    ''' aqui queda fijo para poder probar la auditoria.
    ''' </summary>
    Public ReadOnly Property UsuarioActual As String
        Get
            Dim usuario As Object = HttpContext.Current.Session("usuario")
            If usuario Is Nothing Then Return "analista.demo"
            Return Convert.ToString(usuario)
        End Get
    End Property

End Module
