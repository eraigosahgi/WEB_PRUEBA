Public Class HgiFecha
    Inherits DevExpress.XtraEditors.DateEdit
    Event TeclaEnter(ByVal Sender As System.Object)
    Private objhginavegar As HgiNavegar
    Private objDefecto As Byte = 0

    
    Private Sub HgiFecha_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        Try
            If Asc(e.KeyChar) = Keys.Enter Then
                RaiseEvent TeclaEnter(sender)
                'System.Windows.Forms.SendKeys.Send("{tab}")
            End If
        Catch ex As Exception
            RaiseEvent TeclaEnter(sender)
        End Try
        

    End Sub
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
            Return objDefecto
            
        End Get
        Set(ByVal Value As Byte)
            objDefecto = Value
            If objDefecto = 1 Then
                Mdefecto1()

            End If

        End Set
    End Property


    Sub New()
        MdefectoG()
    End Sub
    Private Sub MdefectoG()


        Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorFActivo
        Me.Properties.Appearance.ForeColor = Cl_VariablesGlobales.ColorTActivo
        Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
        Me.Properties.AppearanceReadOnly.ForeColor = Cl_VariablesGlobales.ColorTSoloLectura
        Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFFoco
        Me.Properties.AppearanceFocused.ForeColor = Cl_VariablesGlobales.ColorTFoco
        Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorFInactivo
        Me.Properties.AppearanceDisabled.ForeColor = Cl_VariablesGlobales.ColorTInactivo

        'Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.EnterMoveNextControl = True

        'Me.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True
        Me.Properties.NullDate = CDate("1900-01-01")

        ' Me.Properties.ValidateOnEnterKey = True






    End Sub

    Private Sub Mdefecto1()
        Me.Properties.Appearance.Font = Cl_VariablesGlobales.FuenteGral
        Me.Font = Cl_VariablesGlobales.FuenteGral
        Me.MinimumSize = New System.Drawing.Size(75, 20)
        Me.Height = Cl_VariablesGlobales.Tamano.Height






    End Sub
End Class
