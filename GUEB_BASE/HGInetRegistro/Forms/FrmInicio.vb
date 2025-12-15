Option Strict On
Option Explicit On
Imports FworkHgi
Imports System.Threading
Imports System.Globalization

Public Class FrmInicio
    Inherits System.Windows.Forms.Form
    Dim Mensaje As String = ""
    Public obj_Ctrl_FrmInicio As Ctrl_FrmInicio
    Public img As Integer = 1

    ''' <summary>
    ''' Cargue inicial del formulario
    ''' </summary>
    ''' <param name="eventSender"></param>
    ''' <param name="eventArgs"></param>
    ''' <remarks></remarks>
    Private Sub frmClave_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
        Cl_VariablesGlobales.IdEdicion = 3
        DevExpress.UserSkins.BonusSkins.Register()

        Cl_Versiones.OpcionesdeInicio(False)


        obj_Ctrl_FrmInicio = New Ctrl_FrmInicio(Me)
        obj_Ctrl_FrmInicio.CargarCompanias()
        'Establecer configuracion regional 
        'Thread.CurrentThread.CurrentUICulture = New CultureInfo("en-US", False)
        'Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("es")
        'Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "-"
        'Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortTimePattern = "HH:mm:ss"
        'Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "yyyy-MM-dd"
        'Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator = "."
        'Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyGroupSeparator = ","
        'Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol = "$"
        'Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator = "."
        'Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator = ","
    End Sub
    'ok
    Private Sub CboCompania_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs)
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

    'ok
	Private Sub CmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdCancelar.Click
		End
	End Sub
	Private Sub TxtClave_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles txtClave.KeyDown
		Dim KeyCode As Integer = eventArgs.KeyCode
		Dim Shift As Integer = eventArgs.KeyData \ &H10000

		If KeyCode = System.Windows.Forms.Keys.Enter Then
			BtnIngresar.Focus()
		End If
	End Sub
    'ok
	Private Sub TxtClave_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles txtClave.KeyPress
		Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
		If KeyAscii = 13 Then
			Me.BtnIngresar.Focus()
			obj_Ctrl_FrmInicio.Ingresar(TxtCompania.Text)
		End If
		eventArgs.KeyChar = Chr(KeyAscii)
		If KeyAscii = 0 Then
			eventArgs.Handled = True
		End If
	End Sub

	Private Sub TxtCompania_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles TxtCompania.KeyDown
		Try

			Dim KeyCode As Integer = eventArgs.KeyCode
			Dim Shift As Integer = eventArgs.KeyData \ &H10000

			If KeyCode = System.Windows.Forms.Keys.F4 Then
				Cl_VariablesGlobales.GStrTabla = "TblCompanias2"
				Cl_Funciones.LlamarFrmComboCia("TblCompanias2", "D", "", "", "")

				If Cl_VariablesGlobales.GStrDatoCombo = Nothing Then
					Cl_VariablesGlobales.GStrDatoCombo = ""
				Else
					Me.TxtCompania.Text = Cl_VariablesGlobales.GStrDatoCombo
				End If
				Cl_VariablesGlobales.GStrTabla = "Nada"
			End If


			If KeyCode = System.Windows.Forms.Keys.Enter Then
				Dim index As Integer
				index = Cboconsulta.FindStringExact(TxtCompania.Text, -1)
				If index = -1 Then
					Cl_FuncionesForms.MensajeCritico("La Compañia no existe")
					CboCompania.Text = ""
					eventArgs.Handled = True
				Else
					CboCompania.SelectedIndex = index
					CboCompania.Focus()
					CboCompania.Select()
					txtClave.Focus()
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
    'ok
	Private Sub TxtCompania_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles TxtCompania.KeyPress
		Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
		If KeyAscii = 13 Then
			txtClave.Focus()
		End If
		eventArgs.KeyChar = Chr(KeyAscii)
		If KeyAscii = 0 Then
			eventArgs.Handled = True
		End If
	End Sub
    'ok
    Private Sub TxtUsuario_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs)
        Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
        If KeyAscii = 13 Then
            txtClave.Focus()
        End If
        eventArgs.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            eventArgs.Handled = True
        End If
    End Sub
    'ok
	Private Sub BtnIngresar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnIngresar.Click
		If TxtCompania.Text = "" Then
			Cl_FuncionesForms.MensajeCritico("La compañia es obligatoria")
			TxtCompania.Focus()
		Else
			obj_Ctrl_FrmInicio.Ingresar(TxtCompania.Text)
		End If
	End Sub
    'ok
	Private Sub CboCompania_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboCompania.SelectedIndexChanged
		If Not Me.CboCompania.SelectedValue Is Nothing Then
			Me.TxtCompania.Text = Me.CboCompania.SelectedValue.ToString
			If Not Me.TxtCompania.Text = "System.Data.DataRowView" Then
				Me.txtClave.Focus()
			End If
		End If
	End Sub

	Private Sub BtnNuevaC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevaC.Click
		obj_Ctrl_FrmInicio.Crearcompania()
	End Sub

Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
   Select Case img

            Case 1
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis1
                img = 1
            Case 2
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis2
                img = 3
            Case 3
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis3
                img = 4
            Case 4
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis4
                img = 5
            Case 5
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis5
                img = 6
            Case 6
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis6
                img = 7
            Case 7
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis7
                img = 8
            Case 8
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis8
                img = 9
            Case 9
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis9
                img = 10
            Case 10
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis10
                img = 11
            Case 11
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis9
                img = 12
            Case 12
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis8
                img = 13
            Case 13
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis7
                img = 14
            Case 14
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis6
                img = 15
            Case 15
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis5
                img = 16
            Case 16
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis4
                img = 17
            Case 17
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis3
                img = 18
            Case 18
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis2
                img = 19
            Case 19
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis1
                img = 20
            Case 20
                Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis1
                img = 1

             End Select
End Sub

	Private Sub TxtCompania_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtCompania.EditValueChanged

	End Sub
End Class