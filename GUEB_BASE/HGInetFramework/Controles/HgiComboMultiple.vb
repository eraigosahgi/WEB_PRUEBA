Public Class HgiComboMultiple
    Inherits DevExpress.XtraEditors.LookUpEdit
    Event TeclaEnter(ByVal Sender As System.Object)
    Private objhginavegar As HgiNavegar
    Private ObjDefecto As Byte = 0
    Private ObjOcultarColumna0 As Boolean = True
    Private ObjOcultarColumna2 As Boolean = True
    Private _Edicion As Integer = 1
    Public Property P_Edicion() As Integer
        Get
            Return _Edicion
        End Get
        Set(ByVal Value As Integer)
            _Edicion = Value
            EvaluarEdicion()

        End Set
    End Property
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
    ''' <summary>
    ''' Parametro para ocultar columnas por defecto
    ''' </summary>
    ''' <value>true or false</value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property P_OcultarColumna0() As Boolean
        Get
            Return ObjOcultarColumna0
        End Get
        Set(ByVal Value As Boolean)
            ObjOcultarColumna0 = Value
        End Set

    End Property
    Public Property P_OcultarColumna2() As Boolean
        Get
            Return ObjOcultarColumna2
        End Get
        Set(ByVal Value As Boolean)
            ObjOcultarColumna2 = Value
        End Set

    End Property



    Public Sub New()
        MDefecto()



    End Sub

    

    

    'Private Sub HgiComboMultiple_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Enter
    '   Ocultar()
    'End Sub
    Private Sub Ocultar()
        Try
            If ObjOcultarColumna0 Then
                Me.Properties.Columns(0).Visible = False
            End If
            If ObjOcultarColumna2 Then
                Me.Properties.Columns(2).Visible = False
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub HgiComboMultiple_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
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

    Public Sub MDefecto()
        Dim Tamano As System.Drawing.Size = New System.Drawing.Size(0, 300)

        Me.Properties.Appearance.Font = Cl_VariablesGlobales.FuenteGral
        Me.Font = Cl_VariablesGlobales.FuenteGral
        Me.MinimumSize = Cl_VariablesGlobales.Tamano

        Me.Height = Cl_VariablesGlobales.Tamano.Height
        'Me.Height = 200
        'Me.Width = 200

        Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorFActivo
        Me.Properties.Appearance.ForeColor = Cl_VariablesGlobales.ColorTActivo
        Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
        Me.Properties.AppearanceReadOnly.ForeColor = Cl_VariablesGlobales.ColorTSoloLectura
        Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFFoco
        Me.Properties.AppearanceFocused.ForeColor = Cl_VariablesGlobales.ColorTFoco
        Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorFInactivo
        Me.Properties.AppearanceDisabled.ForeColor = Cl_VariablesGlobales.ColorTInactivo
        Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        'Me.Properties.DropDownRows = 5
        Me.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.Properties.BestFit()
        Me.Name = Me.Name

        Me.EnterMoveNextControl = True


    End Sub
    Private Sub HgiText_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If Asc(e.KeyChar) = Keys.Enter Then
            If Len(Me.ErrorText) = 0 Then
                RaiseEvent TeclaEnter(sender)
            End If

        End If
    End Sub

    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub

    Public Sub Inicializa1()
        Me.Properties.ForceInitialize()
        Me.Properties.PopulateColumns()
        Ocultar()
        
    End Sub
End Class
