Option Strict On
Option Explicit On
Imports FworkHgi
Imports System.Threading
Imports System.Globalization

Public Class FrmInicio
    Inherits System.Windows.Forms.Form
    Dim Mensaje As String = ""
    'Public obj_Ctrl_FrmInicio As Ctrl_FrmInicio
    Public img As Integer = 1
	Public clave As String = "811021438HGI"

    ''' <summary>
    ''' Cargue inicial del formulario
    ''' </summary>
    ''' <param name="eventSender"></param>
    ''' <param name="eventArgs"></param>
    ''' <remarks></remarks>
    Private Sub frmClave_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load

		Cl_FuncionesForms.CentrarForma(Me)
        
    End Sub

    'Private Sub CmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs)
    '    End
    'End Sub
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
		End If
		eventArgs.KeyChar = Chr(KeyAscii)
		If KeyAscii = 0 Then
			eventArgs.Handled = True
		End If
	End Sub
    'ok
	Private Sub BtnIngresar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnIngresar.Click
		If TxtClave.Text = "" Then
			Cl_FuncionesForms.MensajeCritico("Serial no Ingresado")
			TxtClave.Focus()
		Else
			If TxtClave.Text = clave 
				Me.Dispose()
				Me.Hide()
				Me.Close() 
				FrmRestauraCion.ShowDialog()
			Else
				Cl_FuncionesForms.MensajeCritico("Serial incorrecto")
				txtClave.Focus()
			End If
		End If
		
	End Sub
    'ok

Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) 
   'Select Case img

   '         Case 1
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis1
   '             img = 1
   '         Case 2
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis2
   '             img = 3
   '         Case 3
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis3
   '             img = 4
   '         Case 4
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis4
   '             img = 5
   '         Case 5
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis5
   '             img = 6
   '         Case 6
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis6
   '             img = 7
   '         Case 7
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis7
   '             img = 8
   '         Case 8
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis8
   '             img = 9
   '         Case 9
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis9
   '             img = 10
   '         Case 10
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis10
   '             img = 11
   '         Case 11
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis9
   '             img = 12
   '         Case 12
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis8
   '             img = 13
   '         Case 13
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis7
   '             img = 14
   '         Case 14
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis6
   '             img = 15
   '         Case 15
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis5
   '             img = 16
   '         Case 16
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis4
   '             img = 17
   '         Case 17
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis3
   '             img = 18
   '         Case 18
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis2
   '             img = 19
   '         Case 19
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis1
   '             img = 20
   '         Case 20
   '             Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIregis1
   '             img = 1

   '          End Select
End Sub

End Class