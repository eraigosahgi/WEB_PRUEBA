Option Explicit On
Public Class FrmRango
    Dim MstrFiltro As String
    ''' <summary>
    ''' Tipo de Búsqueda si por D = Descripcióon o Po C = código
    ''' </summary>
    ''' <remarks></remarks>
    Public Tipo As String = "D"
    Public lector As BindingSource
    Dim j As Integer







    Private Sub Form_Load()
        Cl_VariablesGlobales.GStrDatoCombo = vbNullString
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    Public Sub Cargar()
        Cl_VariablesGlobales.GStrDatoCombo = vbNullString
        Cl_VariablesGlobales.GStrDatoCombo2a = vbNullString
        lector = New BindingSource
        TblTablaI.Tabla = Cl_VariablesGlobales.GStrTabla
        TblTablaF.Tabla = Cl_VariablesGlobales.GStrTabla

        'Cl_VariablesGlobales.GStrTabla, Cl_VariablesGlobales.GStrCampoDes
        

    End Sub


    Private Sub FrmRango_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        Dim KeyAscii As Integer = Asc(e.KeyChar)
        If KeyAscii = 13 Or KeyAscii = 27 Then
            Seleccionar()
        End If
    End Sub
    Private Sub Seleccionar()
        If Tipo = "D" Then
            '            Cl_VariablesGlobales.GStrDatoCombo = Cl_Funciones.ConsultarCodigo(Cl_VariablesGlobales.GStrTabla, CboCombo.Text, Cl_VariablesGlobales.GStrCampoDes)
        Else
            '           Cl_VariablesGlobales.GStrDatoCombo = CboCombo.Text
        End If
        Cl_VariablesGlobales.GStrDatoCombo = TblTablaI.TxtClave.Text
        Cl_VariablesGlobales.GStrDatoCombo2a = TblTablaF.TxtClave.Text
        Me.Close()
    End Sub


    Private Sub Inicio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cargar()
    End Sub

    Private Sub Lista_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Dim KeyAscii As Integer = Asc(e.KeyChar)
        If KeyAscii = 13 Or KeyAscii = 27 Then
            'Seleccionar()
        End If
    End Sub




    Private Sub CmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAceptar.Click
        Seleccionar()
    End Sub

    Private Sub CmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCancelar.Click
        Me.Close()
    End Sub
End Class
