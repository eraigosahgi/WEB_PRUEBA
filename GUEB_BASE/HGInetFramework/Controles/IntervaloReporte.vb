Public Class IntervaloReporte
    Dim _MuestraHora As Boolean = False
    Public Overridable Property MuestraHora() As Boolean
        Get
            Return _MuestraHora
        End Get
        Set(ByVal value As Boolean)
            _MuestraHora = value
            If _MuestraHora Then
                'FechaI.Width = 106
                FechaI.Properties.Mask.EditMask = "g"
                FechaI.Properties.VistaEditTime = DevExpress.Utils.DefaultBoolean.True
                


            Else
                'FechaI.Width = 90
                FechaI.Properties.Mask.EditMask = "d"
                FechaI.Properties.VistaEditTime = DevExpress.Utils.DefaultBoolean.False
                
            End If
            FechaI.Properties.DisplayFormat.FormatString = FechaI.Properties.Mask.EditMask
            FechaI.Properties.EditFormat.FormatString = FechaI.Properties.Mask.EditMask

            FechaF.Properties.Mask.EditMask = FechaI.Properties.Mask.EditMask
            FechaF.Properties.DisplayFormat.FormatString = FechaI.Properties.Mask.EditMask
            FechaF.Properties.EditFormat.FormatString = FechaI.Properties.Mask.EditMask
            FechaF.Properties.VistaEditTime = FechaI.Properties.VistaEditTime


        End Set
    End Property

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        OptIntervalo.EditValue = "Periodo"


        OptIntervalo.SelectedIndex = 0
        'GrIntervalo.Height = 40



        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub OptIntervalo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptIntervalo.SelectedIndexChanged
        Select Case OptIntervalo.EditValue
            Case "Periodo"
                GrIntervalo.Height = 40
                FechaI.TabStop = False
                FechaF.TabStop = False
            Case "Rango"
                GrIntervalo.Height = 85
                LblFechaI.Text = "Desde"
                FechaI.TabStop = True
                FechaF.TabStop = True
            Case "Fecha"
                GrIntervalo.Height = 60
                LblFechaI.Text = "Fecha"
                FechaI.EditValue = Now.Date
                FechaF.EditValue = Now.Date
                FechaI.TabStop = True
                FechaF.TabStop = False
        End Select

    End Sub

    
    Private Sub FechaI_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FechaI.EditValueChanged
        If OptIntervalo.EditValue = "Fecha" Then
            FechaF.EditValue = FechaI.EditValue
        End If


    End Sub
    Public Sub DesactivarIntervalos()
        OptIntervalo.Properties.Items(0).Enabled = False
        OptIntervalo.Properties.Items(1).Enabled = False
        OptIntervalo.Properties.Items(2).Enabled = False
    End Sub
    ''' <summary>
    ''' Desactiva el intervalo del reporte
    ''' </summary>
    ''' <param name="PItem">0 Periodo, 1 Rango, 2 Fecha</param>
    ''' <remarks></remarks>
    Public Sub DesactivarIntervalo(ByVal PItem As Byte)
        OptIntervalo.Properties.Items(PItem).Enabled = False
    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PItem">0 Periodo, 1 Rango, 2 Fecha</param>
    ''' <remarks></remarks>
    Public Sub ActivarIntervalo(ByVal PItem As Byte)
        OptIntervalo.Properties.Items(PItem).Enabled = True
        OptIntervalo.SelectedIndex = PItem
    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PItem">0 Periodo, 1 Rango, 2 Fecha</param>
    ''' <remarks></remarks>
    Public Sub SeleccionarIntervalo(ByVal PItem As Byte)
        'OptIntervalo.EditValue = "Fecha"
        OptIntervalo.SelectedIndex = PItem
    End Sub
End Class
