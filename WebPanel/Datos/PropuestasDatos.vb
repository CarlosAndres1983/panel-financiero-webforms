Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Acceso a datos del panel.
'''
''' Solo hace SELECT / INSERT / UPDATE sobre objetos que YA existen en la base
''' PanelFinanciero (tablas dbo.* y la vista dbo.vwPropuestaDetalle). No crea ni
''' modifica esquema.
'''
''' Todos los metodos son SIN ESTADO: abren y cierran su propia conexion y no
''' guardan nada entre llamadas. Por eso la instancia compartida de ContextoApp
''' es segura.
''' </summary>
Public Class PropuestasDatos

    ' ================================================================ lecturas

    ''' <summary>Totales para el tablero de inicio.</summary>
    Public Function Resumen() As DataRow
        Const sql As String = "
            SELECT
                COUNT(*)                                                       AS total,
                SUM(CASE WHEN idEstado IN (1, 5) THEN 1 ELSE 0 END)            AS pendientes,
                SUM(CASE WHEN idEstado = 2 THEN 1 ELSE 0 END)                  AS aprobadas,
                SUM(CASE WHEN idEstado = 3 THEN 1 ELSE 0 END)                  AS rechazadas,
                ISNULL(SUM(montoClp), 0)                                       AS montoClp,
                ISNULL(SUM(CASE WHEN idEstado = 2 THEN montoClp END), 0)       AS montoAprobadoClp,
                ISNULL(SUM(CASE WHEN idEstado IN (1, 5) THEN montoClp END), 0) AS montoPendienteClp
            FROM dbo.vwPropuestaDetalle"

        Dim tabla As DataTable = Consultar(sql)
        If tabla.Rows.Count = 0 Then Return Nothing
        Return tabla.Rows(0)
    End Function

    ''' <summary>Cantidad y monto por estado, para las barras del inicio.</summary>
    Public Function DistribucionEstados() As DataTable
        Const sql As String = "
            SELECT
                e.codigo,
                e.nombre,
                COUNT(v.idPropuesta)              AS cantidad,
                ISNULL(SUM(v.montoClp), 0)        AS monto
            FROM dbo.TipoEstado AS e
            LEFT JOIN dbo.vwPropuestaDetalle AS v ON v.idEstado = e.idEstado
            GROUP BY e.idEstado, e.codigo, e.nombre, e.orden
            ORDER BY e.orden"

        Return Consultar(sql)
    End Function

    ''' <summary>Ultimas N propuestas para el resumen del inicio.</summary>
    Public Function Ultimas(cantidad As Integer) As DataTable
        Const sql As String = "
            SELECT TOP (@cantidad)
                idPropuesta, nombreCliente, rutCliente, numeroCuenta, tipoProducto,
                monto, montoClp, moneda, estado, codigoEstado, fechaSolicitud
            FROM dbo.vwPropuestaDetalle
            ORDER BY fechaSolicitud DESC, idPropuesta DESC"

        Return Consultar(sql, New SqlParameter("@cantidad", SqlDbType.Int) With {.Value = cantidad})
    End Function

    ''' <summary>
    ''' Bandeja filtrada. Los filtros viajan a SQL como parametros: nunca se
    ''' concatena texto del usuario dentro de la consulta.
    ''' </summary>
    Public Function Listar(texto As String, idEstado As Integer, desde As Date?, hasta As Date?) As DataTable
        Const sql As String = "
            SELECT
                idPropuesta, idEstado, codigoEstado, estado,
                nombreCliente, rutCliente, numeroCuenta, tipoCuenta, moneda,
                tipoProducto, monto, montoClp, plazoDias, tasaAnual,
                asesor, fechaSolicitud, fechaResolucion
            FROM dbo.vwPropuestaDetalle
            WHERE (@texto = ''
                   OR nombreCliente LIKE '%' + @texto + '%'
                   OR rutCliente    LIKE '%' + @texto + '%'
                   OR numeroCuenta  LIKE '%' + @texto + '%')
              AND (@idEstado = 0 OR idEstado = @idEstado)
              AND (@desde IS NULL OR fechaSolicitud >= @desde)
              AND (@hasta IS NULL OR fechaSolicitud <  DATEADD(DAY, 1, @hasta))
            ORDER BY fechaSolicitud DESC, idPropuesta DESC"

        Dim pTexto As New SqlParameter("@texto", SqlDbType.VarChar, 60) With {.Value = If(String.IsNullOrWhiteSpace(texto), "", texto.Trim())}
        Dim pEstado As New SqlParameter("@idEstado", SqlDbType.Int) With {.Value = idEstado}
        Dim pDesde As New SqlParameter("@desde", SqlDbType.DateTime2) With {.Value = If(desde.HasValue, CObj(desde.Value), CObj(DBNull.Value))}
        Dim pHasta As New SqlParameter("@hasta", SqlDbType.DateTime2) With {.Value = If(hasta.HasValue, CObj(hasta.Value), CObj(DBNull.Value))}

        Return Consultar(sql, pTexto, pEstado, pDesde, pHasta)
    End Function

    ''' <summary>Una propuesta con cliente, cuenta y estado resueltos por la vista.</summary>
    Public Function Obtener(idPropuesta As Integer) As DataRow
        Const sql As String = "
            SELECT
                idPropuesta, idCuenta, idEstado, codigoEstado, estado,
                idCliente, rutCliente, nombreCliente, segmento, ejecutivo, emailCliente, flgPep,
                numeroCuenta, tipoCuenta, moneda, saldoCuenta, estadoCuenta,
                tipoProducto, monto, montoClp, plazoDias, tasaAnual, observacion, asesor,
                fechaSolicitud, fechaResolucion, usuarioResolucion
            FROM dbo.vwPropuestaDetalle
            WHERE idPropuesta = @id"

        Dim tabla As DataTable = Consultar(sql, New SqlParameter("@id", SqlDbType.Int) With {.Value = idPropuesta})
        If tabla.Rows.Count = 0 Then Return Nothing
        Return tabla.Rows(0)
    End Function

    Public Function Auditoria(idPropuesta As Integer) As DataTable
        Const sql As String = "
            SELECT idAuditoria, accion, estadoAnterior, estadoNuevo, usuario, comentario, fecha
            FROM dbo.AuditoriaPropuesta
            WHERE idPropuesta = @id
            ORDER BY fecha DESC, idAuditoria DESC"

        Return Consultar(sql, New SqlParameter("@id", SqlDbType.Int) With {.Value = idPropuesta})
    End Function

    Public Function ListarEstados() As DataTable
        Const sql As String = "SELECT idEstado, codigo, nombre FROM dbo.TipoEstado ORDER BY orden"
        Return Consultar(sql)
    End Function

    ''' <summary>Cuentas activas con nombre de cliente, para el combo del alta.</summary>
    Public Function ListarCuentas() As DataTable
        Const sql As String = "
            SELECT
                cu.idCuenta,
                cu.numeroCuenta + ' - ' + c.nombreCliente + ' (' + cu.moneda + ')' AS etiqueta
            FROM dbo.Cuenta AS cu
            INNER JOIN dbo.Cliente AS c ON c.idCliente = cu.idCliente
            WHERE cu.estado = 'ACTIVA'
            ORDER BY c.nombreCliente, cu.numeroCuenta"

        Return Consultar(sql)
    End Function

    ' ================================================================ escrituras

    ''' <summary>Inserta una propuesta y devuelve el ID generado (SCOPE_IDENTITY).</summary>
    Public Function Insertar(idCuenta As Integer, idEstado As Integer, tipoProducto As String,
                             monto As Decimal, plazoDias As Integer, tasaAnual As Decimal,
                             observacion As String, asesor As String) As Integer
        Const sql As String = "
            INSERT INTO dbo.Propuesta
                (idCuenta, idEstado, tipoProducto, monto, plazoDias, tasaAnual,
                 observacion, asesor, fechaSolicitud)
            VALUES
                (@idCuenta, @idEstado, @tipoProducto, @monto, @plazoDias, @tasaAnual,
                 @observacion, @asesor, SYSDATETIME());
            SELECT CAST(SCOPE_IDENTITY() AS INT);"

        Using cn As SqlConnection = Conexion.Abrir()
            Using cmd As New SqlCommand(sql, cn)
                cmd.Parameters.Add(New SqlParameter("@idCuenta", SqlDbType.Int) With {.Value = idCuenta})
                cmd.Parameters.Add(New SqlParameter("@idEstado", SqlDbType.Int) With {.Value = idEstado})
                cmd.Parameters.Add(New SqlParameter("@tipoProducto", SqlDbType.VarChar, 40) With {.Value = tipoProducto})
                cmd.Parameters.Add(New SqlParameter("@monto", SqlDbType.Decimal) With {.Precision = 18, .Scale = 2, .Value = monto})
                cmd.Parameters.Add(New SqlParameter("@plazoDias", SqlDbType.Int) With {.Value = plazoDias})
                cmd.Parameters.Add(New SqlParameter("@tasaAnual", SqlDbType.Decimal) With {.Precision = 6, .Scale = 3, .Value = tasaAnual})
                cmd.Parameters.Add(New SqlParameter("@observacion", SqlDbType.VarChar, 300) With {.Value = If(String.IsNullOrWhiteSpace(observacion), CObj(DBNull.Value), CObj(observacion.Trim()))})
                cmd.Parameters.Add(New SqlParameter("@asesor", SqlDbType.VarChar, 80) With {.Value = asesor})

                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Aprueba o rechaza una propuesta en UNA transaccion: actualiza el estado y
    ''' deja el registro en AuditoriaPropuesta. Si algo falla, no queda nada a medias.
    ''' </summary>
    Public Function CambiarEstado(idPropuesta As Integer, idEstadoNuevo As Integer,
                                  usuario As String, comentario As String) As Boolean
        Using cn As SqlConnection = Conexion.Abrir()
            Using tx As SqlTransaction = cn.BeginTransaction()
                Try
                    Dim idActual As Integer
                    Dim estadoActual As String = ""

                    Using cmd As New SqlCommand("
                        SELECT p.idEstado, e.nombre
                        FROM dbo.Propuesta AS p
                        INNER JOIN dbo.TipoEstado AS e ON e.idEstado = p.idEstado
                        WHERE p.idPropuesta = @id", cn, tx)
                        cmd.Parameters.Add(New SqlParameter("@id", SqlDbType.Int) With {.Value = idPropuesta})
                        Using lector As SqlDataReader = cmd.ExecuteReader()
                            If Not lector.Read() Then
                                Throw New InvalidOperationException("La propuesta no existe.")
                            End If
                            idActual = lector.GetInt32(0)
                            estadoActual = lector.GetString(1)
                        End Using
                    End Using

                    If idActual = idEstadoNuevo Then
                        tx.Rollback()
                        Return False
                    End If

                    Dim estadoNuevo As String
                    Using cmd As New SqlCommand("SELECT nombre FROM dbo.TipoEstado WHERE idEstado = @id", cn, tx)
                        cmd.Parameters.Add(New SqlParameter("@id", SqlDbType.Int) With {.Value = idEstadoNuevo})
                        estadoNuevo = Convert.ToString(cmd.ExecuteScalar())
                    End Using

                    Using cmd As New SqlCommand("
                        UPDATE dbo.Propuesta
                        SET idEstado = @nuevo,
                            fechaResolucion = SYSDATETIME(),
                            usuarioResolucion = @usuario
                        WHERE idPropuesta = @id", cn, tx)
                        cmd.Parameters.Add(New SqlParameter("@nuevo", SqlDbType.Int) With {.Value = idEstadoNuevo})
                        cmd.Parameters.Add(New SqlParameter("@usuario", SqlDbType.VarChar, 40) With {.Value = usuario})
                        cmd.Parameters.Add(New SqlParameter("@id", SqlDbType.Int) With {.Value = idPropuesta})
                        cmd.ExecuteNonQuery()
                    End Using

                    Dim accion As String = If(idEstadoNuevo = 2, "APROBAR", "RECHAZAR")

                    Using cmd As New SqlCommand("
                        INSERT INTO dbo.AuditoriaPropuesta
                            (idPropuesta, accion, estadoAnterior, estadoNuevo, usuario, comentario)
                        VALUES
                            (@id, @accion, @anterior, @nuevo, @usuario, @comentario)", cn, tx)
                        cmd.Parameters.Add(New SqlParameter("@id", SqlDbType.Int) With {.Value = idPropuesta})
                        cmd.Parameters.Add(New SqlParameter("@accion", SqlDbType.VarChar, 10) With {.Value = accion})
                        cmd.Parameters.Add(New SqlParameter("@anterior", SqlDbType.VarChar, 30) With {.Value = estadoActual})
                        cmd.Parameters.Add(New SqlParameter("@nuevo", SqlDbType.VarChar, 30) With {.Value = estadoNuevo})
                        cmd.Parameters.Add(New SqlParameter("@usuario", SqlDbType.VarChar, 40) With {.Value = usuario})
                        cmd.Parameters.Add(New SqlParameter("@comentario", SqlDbType.VarChar, 300) With {.Value = If(String.IsNullOrWhiteSpace(comentario), CObj(DBNull.Value), CObj(comentario.Trim()))})
                        cmd.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                    Return True

                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    ' ================================================================ helpers

    ''' <summary>
    ''' Ejecuta un SELECT y devuelve DataTable. Usa SqlDataAdapter para que el
    ''' lector se cierre solo, incluso si la consulta falla.
    ''' </summary>
    Private Shared Function Consultar(sql As String, ParamArray parametros As SqlParameter()) As DataTable
        Using cn As SqlConnection = Conexion.Abrir()
            Using cmd As New SqlCommand(sql, cn)
                If parametros IsNot Nothing AndAlso parametros.Length > 0 Then
                    cmd.Parameters.AddRange(parametros)
                End If
                Using adaptador As New SqlDataAdapter(cmd)
                    Dim resultado As New DataTable()
                    adaptador.Fill(resultado)
                    Return resultado
                End Using
            End Using
        End Using
    End Function

End Class
