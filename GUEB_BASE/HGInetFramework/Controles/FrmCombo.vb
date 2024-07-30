
Option Explicit On

''' <summary>
''' Clase para consular datos con f4
''' </summary>
''' <remarks>Juan Carlos Cardona 15/04/2009</remarks>

Public Class FrmCombo
    Dim MstrFiltro As String
    ''' <summary>
    ''' Tipo de Búsqueda si por D = Descripcióon o Po C = código
    ''' </summary>
    ''' <remarks></remarks>
    Public Tipo As String = "D"
    Public lector As BindingSource

    Private Sub CboCombo_DblClick()
        Seleccionar()
    End Sub

    Private Sub CboCombo_KeyPress(ByVal KeyAscii As Integer)
        If KeyAscii = 13 Or KeyAscii = 27 Then
            Seleccionar()
        End If
    End Sub

    Private Sub Form_Load()
        Cl_VariablesGlobales.GStrDatoCombo = vbNullString
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    Public Sub Cargar()
        Cl_VariablesGlobales.GStrDatoCombo = vbNullString
        lector = New BindingSource
        Cl_Funciones.LlenarComboW(CboCombo, Cl_VariablesGlobales.GStrTabla, Cl_VariablesGlobales.GStrCampoDes, Nothing)
        lector.DataSource = CboCombo.DataSource
        CboCombo.DataSource = lector.DataSource
    End Sub
    Private Sub Seleccionar()
        Try
            Select Case Cl_VariablesGlobales.GStrTabla
                Case "TblLotes"

                    Cl_VariablesGlobales.GStrDatoCombo = CboCombo.Text
                Case "TblPlanContable"
                    Cl_VariablesGlobales.GStrDatoCombo = Mid(CboCombo.Text, 1, (InStr(CboCombo.Text, " ") - 1))
                Case Else
                    Cl_VariablesGlobales.GStrDatoCombo = Cl_Funciones.ConsultarCodigo(Cl_VariablesGlobales.GStrTabla, CboCombo.Text, Cl_VariablesGlobales.GStrCampoClave1, Cl_VariablesGlobales.GStrCampoClave2, Cl_VariablesGlobales.GStrCampoDes)

            End Select
        Catch ex As Exception
            Cl_VariablesGlobales.GStrDatoCombo = ""
        End Try
        
        Me.Close()
    End Sub

    Private Sub CboCombo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboCombo.KeyDown
        If e.KeyCode = Keys.F4 Then
            If CboCombo.Text <> "" Then
                lector.Filter = Cl_VariablesGlobales.GStrCampoDes & " like '%" & CboCombo.Text & "%'"
            Else
                lector.RemoveFilter()
            End If
        End If
    End Sub

    Private Sub CboCombo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles CboCombo.KeyPress
        Dim KeyAscii As Integer = Asc(e.KeyChar)
        If KeyAscii = 13 Or KeyAscii = 27 Then
            If KeyAscii = 27 Then
                CboCombo.Text = ""
            End If
            Seleccionar()
        End If
    End Sub

    Private Sub FrmCombo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cargar()
    End Sub

    Private Sub FrmCombo_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        CboCombo.Width = Me.Width - 20
        CboCombo.Height = Me.Height - 40
    End Sub

    
End Class