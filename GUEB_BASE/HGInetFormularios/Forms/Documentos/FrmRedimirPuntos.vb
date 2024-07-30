Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports HgiCrmPuntos.PuntosColombia
Imports LibreriaGlobalHGInet.Funciones
Imports HgiCrmPuntos.Enumerables
Imports System.ComponentModel

Public Class FrmRedimirPuntos

    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesPos As New CL_FuncionesPOS(Me)

#Region "Variables Básicas"

    Public PuntosRedim As Boolean = False
    Public tercero As String
    Public Transaccion As String
    Public Doc As Integer

#End Region

#Region "Variables para Puntos Colombia"
    Public StrSqlPC As String = ""
    Public DtPC As DataTable = New DataTable()
    Public cmdPC As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
#End Region

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="ptercero"></param>
    ''' <remarks></remarks>
    Public Sub New(ByVal ptransaccion As String, ByVal pdoc As Integer, ByVal ptercero As String)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        Transaccion = ptransaccion
        Doc = pdoc
        tercero = ptercero

    End Sub

    ''' <summary>
    ''' Load del formulario
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub FrmPagoDoc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesBD.GeneraPuntos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, tercero, False)
        Cl_FuncionesBD.ActualizaPuntosRedimidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, tercero)
        Cl_FuncionesBD.ActualizaPuntosVencidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, tercero)
        Cl_FuncionesBD.ActualizaSaldoFinalPuntos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, tercero)
        TxtPuntosDis.Text = CType(CInt(Cl_FuncionesBD.PuntosDisponibles(tercero)), String)
        'Si el tipo de pago es con puntos, habilito las opciones de puntos colombia
        If Cl_VariablesGlobales.TipoPuntos = 2 Then
            ' Puntos Colombia            
            DtPC = Cl_FuncionesBD.ObtenerConfigPC(Transaccion)
            TxtPuntosDis.Text = Ctrl_Documentos.PuntosColombiaDisponible.ToString()
            TxtPuntosDis.Visible = False
            txtClaveRedimir.Visible = False
            hgiGroupRedencion.Visible = True
            cmdEnviar.Visible = False
            lblDisponibles.Text = "Tipo de Notificación"
            HgiPuntosPlata.Visible = True
            HgiPuntosPlata.EditValue = 0 'Coloco el metodo de pago de Puntos colombia en (Puntos), porque tambien se puede colocar en plata.
        Else
            HgiPuntosPlata.Visible = False
            HgiPuntosPlata.EditValue = 0

        End If
    End Sub
    Public Function GetEnumDescription(ByVal EnumConstant As [Enum]) As String
        Dim attr() As DescriptionAttribute = DirectCast(EnumConstant.GetType().GetField(EnumConstant.ToString()).GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())
        Return If(attr.Length > 0, attr(0).Description, EnumConstant.ToString)
    End Function

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click

        ValidaSaldos()
        If PuntosRedim Then
            'se valida si es puntos colombia
            If Cl_VariablesGlobales.TipoPuntos = 2 Then
                If txtClaveRedimir.Text = String.Empty Then
                    Cl_FuncionesForms.MensajeAdvierte("Debe introducir el código de redención de Puntos Colombia")
                Else

                    If TxtCambioPuntos.Text <> "" And CInt(TxtPuntosDis.Text) > 0 Then
                        Ctrl_Documentos.PinRedimirPuntosColombia = CInt(txtClaveRedimir.Text)
                        ValorPorPuntos()
                        PuntosRedim = True
                        Me.Close()
                    End If
                End If
            Else
                ValorPorPuntos()
                PuntosRedim = True
                Me.Close()
            End If



        End If

    End Sub

    Private Sub HgiBtnCancelar_Click(sender As Object, e As EventArgs) Handles HgiBtnCancelar.Click
        Me.Close()
        PuntosRedim = False
    End Sub

    Private Sub TxtCambioPuntos_TeclaEnter(Sender As Object) Handles TxtCambioPuntos.TeclaEnter
        ValidaSaldos()
    End Sub
    Private Sub ValidaSaldos()
        If TxtCambioPuntos.Text = "" Or CInt(TxtPuntosDis.Text) = 0 Then
            Cl_FuncionesForms.MensajeCritico("No tiene puntos disponibles o no ingreso los puntos a redimir.")
            PuntosRedim = False
            Exit Sub
        End If

        Select Case HgiPuntosPlata.EditValue.ToString()
                Case "0"
                    If CInt(TxtCambioPuntos.Text) > CInt(TxtPuntosDis.Text) Then
                        Cl_FuncionesForms.MensajeCritico("Ha sobrepasado el número de puntos disponibles")
                        TxtCambioPuntos.Focus()
                        PuntosRedim = False
                        Exit Sub
                    Else
                        PuntosRedim = True
                    End If
                Case "1"
                    If CInt(TxtCambioPuntos.Text) > Ctrl_Documentos.PlataDisponiblePuntosColombia Then
                        Cl_FuncionesForms.MensajeCritico("Ha sobrepasado la cantidad de plata en puntos disponibles")
                        TxtCambioPuntos.Focus()
                        PuntosRedim = False
                        Exit Sub
                    Else
                        PuntosRedim = True
                    End If
            End Select


    End Sub


    Private Sub ValorPorPuntos()
        Dim StrSql As String = ""
        Dim Dt As DataTable = New DataTable()
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim PPuntos As Double
        Dim PVrPuntos As Double
        Dim VrPago As Double
        Dim FPago As Integer


        Try

            Dim PuntosaPagar As Double
            Select Case Cl_VariablesGlobales.TipoPuntos
                Case 1
                    StrSql = "SELECT IntFormaPago as FormaPago " & vbCrLf
                    StrSql += ",IntValorTotal as ValorTotal " & vbCrLf
                    StrSql += ",IntPuntos as Puntos " & vbCrLf
                    StrSql += " FROM TblPuntosXFPago" & vbCrLf
                    StrSql += " WHERE IntTipo=1" & vbCrLf
                    Dt = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                    If Dt.Rows.Count > 0 Then
                        PVrPuntos = CDbl(Dt.Rows(0)("ValorTotal"))
                        PPuntos = CDbl(Dt.Rows(0)("Puntos"))
                        FPago = CInt(Dt.Rows(0)("FormaPago"))
                    End If
                    VrPago = (CDbl(TxtCambioPuntos.Text) * PVrPuntos) / PPuntos
                    PuntosaPagar = CDbl(TxtCambioPuntos.Text)
                Case 2
                    StrSql = "SELECT top(1) IntIdFormaPago as FormaPago " & vbCrLf
                    StrSql += "FROM TblFormasdePago" & vbCrLf
                    StrSql += "  WHERE IntFpPuntosColombia = 9 " & vbCrLf
                    Dt = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                    If Dt.Rows.Count > 0 Then
                        FPago = CInt(Dt.Rows(0)("FormaPago"))
                    End If
                    'Puntos Colombia
                    If HgiPuntosPlata.EditValue.ToString() = "0" Then
                        VrPago = (CDbl(TxtCambioPuntos.Text)) * Ctrl_Documentos.ValorPuntosColombia
                        PuntosaPagar = CDbl(TxtCambioPuntos.Text)
                    Else
                        VrPago = (CDbl(TxtCambioPuntos.Text))
                        PuntosaPagar = (CDbl(TxtCambioPuntos.Text) / Ctrl_Documentos.ValorPuntosColombia)
                        PuntosaPagar = Convert.ToInt32(Math.Ceiling((Convert.ToDouble(PuntosaPagar) / 1)) * 1)
                        ' PuntosaPagar = Math.Round(PuntosaPagar, 0)
                    End If

            End Select

            StrSql = "insert into TblDocumentosPago(IntEmpresa,IntTransaccion,IntDocumento,IntForPago,StrDocref,IntPuntos,IntValor)" & vbCrLf
            StrSql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += ",'" & Transaccion & "'" & vbCrLf
            StrSql += "," & Doc & vbCrLf
            StrSql += "," & FPago & vbCrLf
            StrSql += ",0" & vbCrLf
            StrSql += "," & PuntosaPagar & vbCrLf
            StrSql += "," & VrPago & vbCrLf

            Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub hgiGroupRedencion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles hgiGroupRedencion.SelectedIndexChanged
        ''Se activa el boton de enviar codigo de redención al cliente
        cmdEnviar.Visible = True
    End Sub

    Private Sub cmdEnviar_Click(sender As Object, e As EventArgs) Handles cmdEnviar.Click
        EnviarCodigoCliente()
    End Sub
    Public Sub EnviarCodigoCliente()
        Dim tipoNotificacion As String
        'Se envia solicitud de codigo de activacion al cliente
        If hgiGroupRedencion.EditValue.ToString = "0" Then
            tipoNotificacion = "sms"
        Else
            tipoNotificacion = "email"
        End If
        'Se suma un intento de petición
        Ctrl_Documentos.NintentosPuntosColombia = Ctrl_Documentos.NintentosPuntosColombia + 1
        'Si lleva mas de tres intentos de petición, no le permite continuar
        If Ctrl_Documentos.NintentosPuntosColombia > 3 Then
            Cl_FuncionesForms.MensajeAdvierte("Supero el numero de intentos, de redención para puntos colombia.(3), por favor intente mas tarde.")
            Exit Sub
        End If
        Dim controlador As New Ctrl_PuntosColombia
        Dim PCError As New PCErrorEnviaCodigo
        Dim Envio As Boolean
        'Aqui se hace la petición a Puntos Colombia


        Dim Datos As New Beginidentityvalidation
        Dim Actions As New otpActions
        Datos.documentNumber = Ctrl_Documentos.TerceroPuntosColombia
        Datos.documentType = Ctrl_Documentos.TipoDocumentoPuntosColombia
        Datos.method = tipoNotificacion

        Actions.redeem = True
        Actions.validate = Validate()
        Datos.otpActions = Actions


        Envio = controlador.EnviarCodigo(Datos, DtPC.Rows(0)("UrlPuntosColombia").ToString(), tipoNotificacion, DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), Ctrl_Documentos.TokenPuntosColombia, PCError)
        If Envio Then
            'Oculto panel de tipo de notificación y activo el txt para ingresar codigo de redención
            txtClaveRedimir.Visible = True
            hgiGroupRedencion.Visible = False
            cmdEnviar.Visible = False
            lblDisponibles.Text = "Cód. Redención"
            Cl_Funciones.GuardarTransaccionPC(Datos, True, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, Ctrl_Documentos.TransaccionActual, Ctrl_Documentos.DocumentoConsecutivoActual, Fecha.GetFecha, String.Format("{0}_{1}_{2}", Ctrl_Documentos.DocumentoConsecutivoActual, Ctrl_Documentos.TerceroPuntosColombia, Fecha.GetFecha.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.EnvioIdCliente.GetHashCode(), 0, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 1, "IpLocal", Cl_VariablesGlobales.NroEstacion)
        Else
            'En caso de fallar por un error 403, se solicita nuevamente un token y se usa recursividad para enviar nuevamente la petición del Codigo OTP
            If PCError.resultCode.Contains("403") Then
                Dim ptTkErr As New TokenErr()
                Dim ptTkout As New TokenOut()
                If controlador.GenerarToken(DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("ClientID").ToString(), DtPC.Rows(0)("ClientSecret").ToString(), ptTkout, ptTkErr) Then
                    EnviarCodigoCliente()
                End If

            End If
            Try
                Cl_FuncionesForms.MensajeError(String.Format("Error: {0} {1}Codigo: {2}", PCError.resultMsg, vbCrLf, Enumeracion.GetDescription(PCError.resultCode)))
            Catch ex As Exception
                Cl_FuncionesForms.MensajeError(String.Format("Error: {0} {1}Codigo: {2}", PCError.resultMsg, vbCrLf, PCError.resultMsg))
            End Try
            Cl_Funciones.GuardarTransaccionPC(Datos, PCError, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, Ctrl_Documentos.TransaccionActual, Ctrl_Documentos.DocumentoConsecutivoActual, Fecha.GetFecha, String.Format("{0}_{1}_{2}", Ctrl_Documentos.DocumentoConsecutivoActual, Ctrl_Documentos.TerceroPuntosColombia, Fecha.GetFecha.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.EnvioIdCliente.GetHashCode(), 0, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 0, "IpLocal", Cl_VariablesGlobales.NroEstacion)
        End If

    End Sub

    Private Sub txtClaveRedimir_Enter(sender As Object, e As EventArgs) Handles txtClaveRedimir.Enter

    End Sub

    Private Sub txtClaveRedimir_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtClaveRedimir.KeyPress
        If Asc(e.KeyChar) = 13 Then
            TxtCambioPuntos.Focus()
        End If
    End Sub

    Private Sub txtClaveRedimir_LostFocus(sender As Object, e As EventArgs) Handles txtClaveRedimir.LostFocus
        TxtCambioPuntos.Focus()
    End Sub

    Private Sub HgiPuntosPlata_SelectedIndexChanged(sender As Object, e As EventArgs) Handles HgiPuntosPlata.SelectedIndexChanged
        Select Case HgiPuntosPlata.EditValue.ToString()
            Case "0"
                HgiDescripcionPago.Text = "PUNTOS"
                TxtCambioPuntos.Focus()
            Case "1"
                HgiDescripcionPago.Text = "PLATA"
                TxtCambioPuntos.Focus()
        End Select
    End Sub
End Class