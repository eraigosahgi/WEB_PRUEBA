Public Class HgiMemoText
    Inherits DevExpress.XtraEditors.MemoEdit
    Private objhginavegar As HgiNavegar
    Private objDefecto As Byte = 0
    Public Property P_HgiNavegar() As HgiNavegar
        Get
            Return objhginavegar
        End Get
        Set(ByVal Value As HgiNavegar)
            objhginavegar = Value
        End Set
    End Property
    Public Property P_Defecto() As Byte
        Get
            Return ObjDefecto
        End Get
        Set(ByVal Value As Byte)
            ObjDefecto = Value
            Mdefecto()
        End Set
    End Property
    Sub New()
        
    End Sub
    Private Sub HgiMemoText_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F3 Then
            Try
                Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                objhginavegar.Lector.RemoveFilter()
                objhginavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = ?"
                objhginavegar.formBuscar.FilterControl1.Select()
                objhginavegar.Buscar()
            Catch ex As Exception

            End Try
        End If
    End Sub
    Public Sub Mdefecto()
        Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorFActivo
        Me.Properties.Appearance.ForeColor = Cl_VariablesGlobales.ColorTActivo
        Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
        Me.Properties.AppearanceReadOnly.ForeColor = Cl_VariablesGlobales.ColorTSoloLectura
        Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFFoco
        Me.Properties.AppearanceFocused.ForeColor = Cl_VariablesGlobales.ColorTFoco
        Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorFInactivo
        Me.Properties.AppearanceDisabled.ForeColor = Cl_VariablesGlobales.ColorTInactivo
        Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.EnterMoveNextControl = False
        Me.Properties.AcceptsReturn = True
        Me.Properties.LinesCount = 6
    End Sub
End Class
