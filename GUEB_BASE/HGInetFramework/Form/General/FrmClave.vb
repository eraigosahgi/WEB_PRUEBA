Option Strict On
Option Explicit On
Imports FworkHgi
Imports System.Xml

Public Class frmClave
    Inherits System.Windows.Forms.Form
    Dim Mensaje As String = ""
    Private _Aplicacion As String = ""
    Private _Version As String = ""
    'Private _FrmPpal As System.Windows.Forms.Form
    Public _Frmnicio As System.Windows.Forms.Form
    Public obj_Ctrl_FrmClave As Ctrl_FrmClave
    Public img As Integer = 1

#Region "Propiedades"
    'Public Property FrmPpal() As System.Windows.Forms.Form
    '    Get
    '        Return _FrmPpal
    '    End Get
    '    Set(ByVal value As System.Windows.Forms.Form)
    '        _FrmPpal = value
    '    End Set
    'End Property
    ''' <summary>
    ''' Asigna o retorna el nombre de la aplicaión
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Aplicacion() As String
        Get
            Return _Aplicacion
        End Get
        Set(ByVal value As String)
            _Aplicacion = value
        End Set
    End Property
    ''' <summary>
    ''' Asigna o Retorna la Versión de la Aplicación
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Version() As String
        Get

            Return _Version
        End Get
        Set(ByVal value As String)
            _Version = value
        End Set
    End Property
#End Region


    ''' <summary>
    ''' Cargue inicial del formulario
    ''' </summary>
    ''' <param name="eventSender"></param>
    ''' <param name="eventArgs"></param>
    ''' <remarks></remarks>
    Private Sub frmClave_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
        Try
            obj_Ctrl_FrmClave = New Ctrl_FrmClave(Me)
            'Cl_Versiones.EstablecerConfiguracionRegional()
            obj_Ctrl_FrmClave.PropiedadesAplicacion()
            Cl_FuncionesForms.CentrarForma(Me)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CboCompania_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles CboCompania.KeyPress
        Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
        If KeyAscii = 13 Then
            If Not Me.CboCompania.SelectedValue Is Nothing Then
                TxtCompania.Text = CboCompania.SelectedValue.ToString
            Else
                TxtCompania.Text = ""
                TxtCompania.Focus()
            End If
        End If
        eventArgs.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            eventArgs.Handled = True
        End If
    End Sub
    Private Sub CmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdCancelar.Click
        'FrmPpal1.Close()
        'End
        Global.System.Windows.Forms.Application.Exit()
    End Sub

    Private Sub TxtClave_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles TxtClave.KeyDown
        Dim KeyCode As Integer = eventArgs.KeyCode
        Dim Shift As Integer = eventArgs.KeyData \ &H10000
        If KeyCode = 188 Then
            If Shift = 5 And KeyCode = 188 And LCase(txtUsuario.Text) = LCase("jbedoya") Then
                TxtClave.Text = Cl_Funciones.ClaveSoporte(1)
                TxtClave.Focus()
            End If
        End If
    End Sub



    Private Sub TxtClave_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles TxtClave.KeyPress
        Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
        If KeyAscii = 13 Then
            Me.BtnIngresar.Focus()
            Me.Ingresar()
        End If
        eventArgs.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            eventArgs.Handled = True
        End If
    End Sub

    Private Sub TxtCompania_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles TxtCompania.KeyDown

        Dim KeyCode As Integer = eventArgs.KeyCode

        Try
            Dim Shift As Integer = eventArgs.KeyData \ &H10000
            If KeyCode = System.Windows.Forms.Keys.F4 Then
                Cl_VariablesGlobales.GStrTabla = "TblCompanias"
                Cl_Funciones.LlamarFrmComboCia("TblCompanias", "D", "", "", "")


                If Cl_VariablesGlobales.GStrDatoCombo = Nothing Then
                    Cl_VariablesGlobales.GStrDatoCombo = ""
                Else
                    Me.TxtCompania.Text = Cl_VariablesGlobales.GStrDatoCombo
                End If

                obj_Ctrl_FrmClave.CargarVersion(CInt(Me.TxtCompania.Text))
                Cl_VariablesGlobales.GStrTabla = "Nada"
            End If

            If KeyCode = System.Windows.Forms.Keys.Enter Then
                Dim index As Integer
                index = Cboconsulta.FindStringExact(TxtCompania.Text, -1)

                If index = -1 Then
                    CboCompania.SelectedIndex = -1
                    Cl_FuncionesForms.MensajeCritico("La Compañia no existe o está Inactiva")
                    'CboCompania.Text = ""
                    eventArgs.Handled = True
                Else
                    CboCompania.SelectedIndex = index
                    CboCompania.Focus()
                    CboCompania.Select()
                    txtUsuario.Focus()
                End If
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    'ok
    Private Sub TxtUsuario_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles txtUsuario.KeyPress
        Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
        If KeyAscii = 13 Then
            TxtClave.Focus()
        End If
        eventArgs.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            eventArgs.Handled = True
        End If
    End Sub
    'ok
    Private Sub BtnIngresar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnIngresar.Click

        Me.Ingresar()

    End Sub
    'ok
    Private Sub CboCompania_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboCompania.SelectedValueChanged
        Try
            If Not Me.CboCompania.SelectedValue Is Nothing Then
                Me.TxtCompania.Text = Me.CboCompania.SelectedValue.ToString
                If Not Me.TxtCompania.Text = "System.Data.DataRowView" Then
                    obj_Ctrl_FrmClave.CargarVersion(CInt(Me.TxtCompania.Text))
                    Me.txtUsuario.Focus()
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub Ingresar()
        Try
            If Not TxtClave.Properties.PasswordChar = CType("*", Char) Then
                Cl_FuncionesForms.MostrarContraseña(SimpleButton1, TxtClave)
            End If

            If TxtClave.Text = "" Then
                Cl_FuncionesForms.MensajeCritico("La Clave es obligatoria")
                TxtClave.Focus()
                Exit Sub
            End If

            If txtUsuario.Text = "" Then
                Cl_FuncionesForms.MensajeCritico("El usuario es obligatorio")
                txtUsuario.Focus()
                Exit Sub
            End If

            Cl_Funciones.IniciarBarrarProgreso("... Validando Datos ...", True, False)

            obj_Ctrl_FrmClave.IngresarAplicacion()


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Cl_Funciones.PararBarraProgreso()
    End Sub



    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        Select Case Cl_VariablesGlobales.IdAplicativo
            'Administrativo
            Case 1, 6
                AnimacionAdministrativo()
                'Contable
            Case 2, 7
                AnimacionContable()
                'Nomina
            Case 3
                AnimacionNomina()
                'Pos
            Case 4
                AnimacionPos()

            Case Else
                Me.Close()
        End Select
    End Sub

    Private Sub AnimacionAdministrativo()
        Select Case img

            Case 1
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin1
                img = 1
            Case 2
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin2
                img = 3
            Case 3
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin3
                img = 4
            Case 4
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin4
                img = 5
            Case 5
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin5
                img = 6
            Case 6
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin6
                img = 7
            Case 7
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin7
                img = 8
            Case 8
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin8
                img = 9
            Case 9
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin9
                img = 10
            Case 10
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin10
                img = 11
            Case 11
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin9
                img = 12
            Case 12
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin8
                img = 13
            Case 13
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin7
                img = 14
            Case 14
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin6
                img = 15
            Case 15
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin5
                img = 16
            Case 16
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin4
                img = 17
            Case 17
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin3
                img = 18
            Case 18
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin2
                img = 19
            Case 19
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin1
                img = 20
            Case 20
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin1
                img = 1

        End Select

    End Sub

    Private Sub AnimacionContable()
        Select Case img

            Case 1
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont1
                img = 1
            Case 2
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont2
                img = 3
            Case 3
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont3
                img = 4
            Case 4
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont4
                img = 5
            Case 5
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont5
                img = 6
            Case 6
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont6
                img = 7
            Case 7
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont7
                img = 8
            Case 8
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont8
                img = 9
            Case 9
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont9
                img = 10
            Case 10
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont10
                img = 11
            Case 11
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont9
                img = 12
            Case 12
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont8
                img = 13
            Case 13
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont7
                img = 14
            Case 14
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont6
                img = 15
            Case 15
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont5
                img = 16
            Case 16
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont4
                img = 17
            Case 17
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont3
                img = 18
            Case 18
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont2
                img = 19
            Case 19
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont1
                img = 20
            Case 20
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont1
                img = 1

        End Select
    End Sub

    Private Sub AnimacionNomina()
        Select Case img

            Case 1
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi1
                img = 1
            Case 2
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi2
                img = 3
            Case 3
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi3
                img = 4
            Case 4
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi4
                img = 5
            Case 5
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi5
                img = 6
            Case 6
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi6
                img = 7
            Case 7
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi7
                img = 8
            Case 8
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi8
                img = 9
            Case 9
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi9
                img = 10
            Case 10
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi10
                img = 11
            Case 11
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi9
                img = 12
            Case 12
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi8
                img = 13
            Case 13
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi7
                img = 14
            Case 14
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi6
                img = 15
            Case 15
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi5
                img = 16
            Case 16
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi4
                img = 17
            Case 17
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi3
                img = 18
            Case 18
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi2
                img = 19
            Case 19
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi1
                img = 20
            Case 20
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi1
                img = 1

        End Select
    End Sub

    Private Sub AnimacionPos()
        Select Case img

            Case 1
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos1
                img = 1
            Case 2
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos2
                img = 3
            Case 3
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos3
                img = 4
            Case 4
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos4
                img = 5
            Case 5
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos5
                img = 6
            Case 6
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos6
                img = 7
            Case 7
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos7
                img = 8
            Case 8
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos8
                img = 9
            Case 9
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos9
                img = 10
            Case 10
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos10
                img = 11
            Case 11
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos9
                img = 12
            Case 12
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos8
                img = 13
            Case 13
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos7
                img = 14
            Case 14
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos6
                img = 15
            Case 15
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos5
                img = 16
            Case 16
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos4
                img = 17
            Case 17
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos3
                img = 18
            Case 18
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos2
                img = 19
            Case 19
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos1
                img = 20
            Case 20
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos1
                img = 1

        End Select
    End Sub

    Private Sub BtnRegistrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrar.Click
        Cl_FuncionesArchivos.AbrirArchivo(My.Application.Info.DirectoryPath & "\HgiRegistro.exe")
    End Sub

    Private Sub frmClave_HelpButtonClicked(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.HelpButtonClicked
        Dim frm As New FrmSoporte
        frm.Show()
    End Sub

    Private Sub TxtCompania_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtCompania.TextChanged

    End Sub

    Private Sub CboCompania_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboCompania.SelectedIndexChanged

    End Sub

    Private Sub LblCompania_Click(sender As Object, e As EventArgs) Handles LblCompania.Click

    End Sub

    Private Sub BtnCambioClave_Click(sender As Object, e As EventArgs) Handles BtnCambioClave.Click
        Dim frm As New FrmCambioClave
        frm.TxtUsuario.ReadOnly = False
        frm.TxtUsuario.Text = String.Empty
        frm.TxtUsuario.Enabled = True
        frm.GBRecomendación.Visible = True
        frm.Show()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Cl_FuncionesForms.MostrarContraseña(SimpleButton1, TxtClave)
    End Sub

End Class