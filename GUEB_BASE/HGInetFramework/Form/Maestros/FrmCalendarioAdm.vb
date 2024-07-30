Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmCalendarioAdm
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL

    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim SQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

    Public CMD2 As Cl_EjecutarSQL
    Public CMDDiasIVA As Cl_EjecutarSQL
    Dim IntAno As Integer


#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Calendario " & IntAno
        SQL = "SELECT IntPeriodo as Periodo,IntAno as Ano"
        SQL += ",DatFechaInicial as FechaInicial" & vbCrLf
        SQL += ",DatFechaFinal as FechaFinal" & vbCrLf
        SQL += ",IntTasa as Tasa" & vbCrLf
        SQL += ",IntDias as Dias" & vbCrLf
        SQL += ",IntFestivos as Festivos" & vbCrLf
        SQL += "FROM TblCalendarioAdm" & vbCrLf
        SQL += "WHERE IntAno=" & IntAno

        CMD = New Cl_EjecutarSQL(1)
        CMD2 = New Cl_EjecutarSQL(1)
        CMDDiasIVA = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        CMD.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
        CMD.ds.Tables("TB1").Columns("Tasa").DefaultValue = 0
        LECTOR.MoveFirst()

        'Enlace de datos
        TxtAno.DataBindings.Add(New Binding("Text", LECTOR, "Ano", True))
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Periodo", True))
        DateFechaI.DataBindings.Add(New Binding("Text", LECTOR, "FechaInicial", True))
        DateFechaF.DataBindings.Add(New Binding("Text", LECTOR, "FechaFinal", True))
        TxtTasa.DataBindings.Add(New Binding("EditValue", LECTOR, "Tasa", True))
        Dias.DataBindings.Add(New Binding("Text", LECTOR, "Dias", True))
        Festivos.DataBindings.Add(New Binding("Text", LECTOR, "Festivos", True))

        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = "Periodo"


        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        HgiGrid1.GridView1.Columns(1).Visible = False

        'Enlazar el grid de los días festivos
        DiasFestivos()
        DiasIVA()

        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)
        FormatoGrid()
    End Sub



    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
        HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 6)
        HgiGrid2.GridView1.OptionsView.ShowGroupPanel = False
        HgiGrid2.GridView1.OptionsView.ColumnAutoWidth = True
    End Sub

    ''' <summary>
    ''' Ordenar
    ''' </summary>
    ''' <param name="Campo"></param>
    ''' <param name="Asc"></param>
    ''' <remarks></remarks>
    Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
        Dim PAsc As String
        If Asc = 1 Then
            PAsc = " Asc"
        Else
            PAsc = " Desc"
        End If
        LECTOR.Sort = Campo & PAsc
    End Sub

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        'Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        If Me.DateFechaI.EditValue.ToString <> "" And Me.DateFechaF.EditValue.ToString <> "" Then
            DiasFestivos()
            DiasIVA()
        End If
    End Sub
    ''' <summary>
    ''' Trae los dias festivos de cada periodo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DiasFestivos()
        SQL = "SELECT DatFecha as DiaFestivo,StrDescripcion as Descripcion FROM TblFestivos" & vbCrLf
        SQL += "WHERE DatFecha BETWEEN '" & DateFechaI.EditValue.ToString & "' AND '" & DateFechaF.EditValue.ToString & "'"
        HgiGrid2.DataSource = Nothing
        HgiGrid2.DataSource = CMD2.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
    End Sub


    Private Sub DiasIVA()
        SQL = "SELECT DatFecha as Dia  FROM TblDiasSinIva" & vbCrLf
        SQL += "WHERE DatFecha BETWEEN '" & DateFechaI.EditValue.ToString & "' AND '" & DateFechaF.EditValue.ToString & "'"
        DgrDiasIva.DataSource = Nothing
        DgrDiasIva.DataSource = CMDDiasIVA.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
    End Sub
    Public Sub Guardar()
        CMD2.ActualizarDatosDataSet2("TB1")
        CMDDiasIVA.ActualizarDatosDataSet2("TB1")
        HgiNavegar1.Guardar()
    End Sub
    'Public Sub Nuevo()
    '    HgiNavegar1.Nuevo()
    '    DateFechaI.EditValue = Now
    '    DateFechaF.EditValue = Now
    'End Sub
#End Region

    Private Sub HgiGrid2_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGrid2.CambiaFila
        CMD2.ActualizarDatosDataSet2("TB1")
    End Sub

    Private Sub HgiGrid2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiGrid2.Click

    End Sub

    
    Public Sub New(PAno As Integer)
        intano = PAno

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub DgrDiasIva_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDiasIva.CambiaFila
        CMDDiasIVA.ActualizarDatosDataSet2("TB1")
    End Sub
End Class