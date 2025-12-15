Imports FworkHgi
Public Class FrmSeleccionarCaja
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesPos As New CL_FuncionesPos(Me)
    Public EstadoG As Boolean = False
    Public dtcajas As DataTable

    Dim CMDCajas As Cl_EjecutarSQL
    Dim Origen1 As Byte
    Dim banderaCaja As Boolean
    Public SCaja As String
    Public SUsuario As String
    Public STurno As Integer
    Public STransaccion As String
    Public SEstablecimiento As String



    Public Sub New(ByVal POrigen As Byte)
        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Origen1 = POrigen
    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        EstadoG = False
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        SeleccionarCaja1()
        Me.Close()
    End Sub

    Private Sub FrmSeleccionarCaja_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        IdentificarTipoUsuario()
        TblCaja.TxtClave.Text = Cl_VariablesGlobales.CajaPos
        TblTransaccion.TxtClave.Text = Cl_VariablesGlobales.TransaccionTactil
        TblTransaccion.Visible = Cl_VariablesGlobales.ManejoMesas
        TblEstablecimiento.TxtClave.Text = "0"
        TblCaja.TxtClave.Focus()
    End Sub

    ''' <summary>
    ''' Con este metodo se verificara que tipo de usuario es para activar o desactivar las diferentes opciones
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub IdentificarTipoUsuario()
        'Si el usuario es administrador
        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
            TblCaja.Tabla = "TblCajas"
            TblUsuario.TxtClave.Text = Cl_VariablesGlobales.Usuario.Usuario
            TblUsuario.Enabled = True
        Else
            TblCaja.Tabla = "TblCajasU"
            TblUsuario.TxtClave.Text = Cl_VariablesGlobales.Usuario.Usuario
            TblUsuario.Enabled = False
        End If
    End Sub

    ''' <summary>
    ''' Seleccionar la respectiva caja
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SeleccionarCaja1()
        Dim estado As Integer
        Dim estado2 As Integer
        Dim result As String = ""
        CMDCajas = New Cl_EjecutarSQL(1)

        Try
            If TblCaja.TxtClave.Text <> "" Then

                If Cl_FuncionesBD.GetCajaCampoByte(TblCaja.TxtClave.Text, "IntActiva") = 0 Then
                    Cl_FuncionesForms.MensajeAdvertencia("La caja se encuentra inactiva")
                    Exit Sub
                End If
                dtcajas = Nothing
                dtcajas = FuncionesPos.GetEstadoCaja(TblCaja.TxtClave.Text)

                If dtcajas.Rows.Count > 0 Then
                    With dtcajas
                        Try
                            estado = .Rows(0)("Estado")
                        Catch ex As Exception
                            estado = 0
                        End Try

                        Try
                            estado2 = .Rows(0)("Estado2")
                        Catch ex As Exception
                            estado2 = 0
                        End Try


                        'Validar que este abierta
                        If estado Then
                            If estado2 = 0 Then
                                'Registrar apertura de operación de la caja
                                RegistrarOperacionCaja(.Rows(0)("Turno"))

                                'Esta en operación
                            Else
                                result += "La caja se encuentra en operación por:" & vbCrLf
                                result += "Usuario: " & .Rows(0)("UsuarioO") & vbCrLf
                                result += "Fecha  : " & .Rows(0)("FechaO") & vbCrLf


                                'Si el usuario es administrador
                                If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Or estado = estado Then
                                    result += "Desea cerrar la operación de esta caja?" & vbCrLf
                                    If Cl_FuncionesForms.MensajeInterrogacion(result, False) = DialogResult.Yes Then
                                        RegistrarOperacionCaja(.Rows(0)("Turno"))
                                        Exit Sub
                                    End If
                                Else
                                    Cl_FuncionesForms.MensajeAdvertencia(result)
                                    Exit Sub
                                End If

                            End If
                            'No esta abierta
                        Else
                            result += "La caja no esta abierta, favor ingrese al menu de movientos de caja:" & vbCrLf
                            result += "y realice la respectiva apertura de caja"
                            Cl_FuncionesForms.MensajeAdvertencia(result)
                            Exit Sub
                        End If

                    End With
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Public Sub RegistrarOperacionCaja(ByVal turno As Integer)

        Dim CmdGuardar As New Cl_EjecutarSQL
        Dim sql As String = ""


        'Actualizar el estado de la caja.  a cerrado
        sql = "Update TblCajas Set" & vbCrLf
        sql += "DatFechaO='" & Now & "'" & vbCrLf
        sql += ",StrIdUsuarioO='" & TblUsuario.TxtClave.Text & "'" & vbCrLf
        sql += ",IntEstado2=1" & vbCrLf
        sql += "Where Stridcaja='" & TblCaja.TxtClave.Text & "'" & vbCrLf

        'Ejecutar instrucción
        CmdGuardar.EjecutarSql(sql)
        SCaja = TblCaja.TxtClave.Text
        SUsuario = TblUsuario.TxtClave.Text
        STurno = turno
        STransaccion = TblTransaccion.TxtClave.Text
        SEstablecimiento = TblEstablecimiento.TxtClave.Text



    End Sub

    Private Sub TblTransaccion_TeclaEnter(Sender As Object) Handles TblTransaccion.TeclaEnter
        If banderaCaja = False Then
            If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "intpuntoVenta") = 0 Then
                Cl_FuncionesForms.MensajeCritico("Transaccion No Configurada Para Punto de Venta")
                TblTransaccion.Focus()
                Exit Sub
            End If
        End If
    End Sub

    Private Sub TblTransaccion_Leave(sender As Object, e As EventArgs) Handles TblTransaccion.Leave

        banderaCaja = True

        If BtnCancelar.Focused <> True Then
            If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "intpuntoVenta") = 0 Then
                Cl_FuncionesForms.MensajeCritico("Transaccion No Configurada Para Punto de Venta")
                TblTransaccion.Focus()
                banderaCaja = False
                Exit Sub
            End If
        End If
    End Sub
End Class