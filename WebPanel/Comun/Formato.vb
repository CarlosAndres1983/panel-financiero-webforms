Option Strict On
Option Explicit On

Imports System.Globalization

''' <summary>
''' Helpers de formato y parseo. Todo lo que se muestra en las paginas pasa por aqui,
''' para que la logica de presentacion no quede regada en el code-behind.
''' </summary>
Public Module Formato

    Private ReadOnly CulturaCl As CultureInfo = New CultureInfo("es-CL")

    ''' <summary>Peso chileno sin decimales. Ej: 1234567 -> $1.234.567</summary>
    Public Function Clp(valor As Object) As String
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then Return "—"
        Return Convert.ToDecimal(valor).ToString("C0", CulturaCl)
    End Function

    ''' <summary>Monto con su moneda real (CLP, USD, ...).</summary>
    Public Function Monto(valor As Object, moneda As Object) As String
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then Return "—"
        Return Convert.ToDecimal(valor).ToString("N2", CulturaCl) & " " & Convert.ToString(moneda)
    End Function

    Public Function Fecha(valor As Object, Optional formato As String = "dd-MM-yyyy") As String
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then Return "—"
        Return Convert.ToDateTime(valor).ToString(formato, CulturaCl)
    End Function

    Public Function FechaHora(valor As Object) As String
        Return Fecha(valor, "dd-MM-yyyy HH:mm")
    End Function

    ''' <summary>Clase CSS del badge segun el codigo del estado (PEND, APRO, ...).</summary>
    Public Function BadgeEstado(codigo As Object) As String
        Select Case Convert.ToString(codigo).Trim().ToUpperInvariant()
            Case "PEND"
                Return "badge-pendiente"
            Case "APRO"
                Return "badge-aprobada"
            Case "RECH"
                Return "badge-rechazada"
            Case "ANUL"
                Return "badge-anulada"
            Case "REVI"
                Return "badge-revision"
            Case Else
                Return "badge-anulada"
        End Select
    End Function

    ''' <summary>La auditoria guarda el NOMBRE del estado, no el codigo.</summary>
    Public Function BadgeEstadoPorNombre(nombre As Object) As String
        Select Case Convert.ToString(nombre).Trim().ToLowerInvariant()
            Case "pendiente"
                Return "badge-pendiente"
            Case "aprobada"
                Return "badge-aprobada"
            Case "rechazada"
                Return "badge-rechazada"
            Case "anulada"
                Return "badge-anulada"
            Case "en revision", "en revisión"
                Return "badge-revision"
            Case Else
                Return "badge-anulada"
        End Select
    End Function

    Public Function Porcentaje(parte As Integer, total As Integer) As Integer
        If total <= 0 Then Return 0
        Return CInt(Math.Round(parte * 100.0 / total))
    End Function

    ''' <summary>
    ''' Convierte texto a Decimal. Acepta "1500000", "1.500.000" y "3,6".
    ''' Para evitar ambiguedades, el formulario usa TextMode="Number" (envia punto decimal).
    ''' </summary>
    Public Function DecimalDe(texto As String) As Decimal
        If String.IsNullOrWhiteSpace(texto) Then Return 0D

        Dim limpio As String = texto.Trim().Replace(" ", "")
        Dim valor As Decimal

        If limpio.Contains(",") Then
            ' Formato chileno: punto de miles, coma decimal.
            If Decimal.TryParse(limpio, NumberStyles.Number, CulturaCl, valor) Then Return valor
        Else
            ' Formato HTML: punto decimal.
            If Decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, valor) Then Return valor
        End If

        If Decimal.TryParse(limpio, NumberStyles.Number, CulturaCl, valor) Then Return valor
        If Decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, valor) Then Return valor
        Return 0D
    End Function

    Public Function EnteroDe(texto As String) As Integer
        Dim valor As Integer
        If Integer.TryParse(texto, valor) Then Return valor
        Return 0
    End Function

    ''' <summary>Convierte el texto de un TextBox con TextMode="Date" (yyyy-MM-dd).</summary>
    Public Function FechaOpcional(texto As String) As Date?
        If String.IsNullOrWhiteSpace(texto) Then Return Nothing

        Dim valor As Date
        If Date.TryParse(texto, CulturaCl, DateTimeStyles.None, valor) Then Return valor
        If Date.TryParse(texto, CultureInfo.InvariantCulture, DateTimeStyles.None, valor) Then Return valor
        Return Nothing
    End Function

End Module
