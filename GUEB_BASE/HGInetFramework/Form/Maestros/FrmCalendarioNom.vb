Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmCalendarioNom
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
    Dim StrSQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

    Public CMD2 As Cl_EjecutarSQL
    Public CMDTiempo As Cl_EjecutarSQL
    Dim IntAno As Integer


#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
        StrSQL = "SELECT IntEmpresa As Empresa" & vbCrLf
        StrSQL += ",IntAno as Ano" & vbCrLf
        StrSQL += ",IntPeriodo as Periodo" & vbCrLf
        StrSQL += ",DatFechaInicial as FechaInicial" & vbCrLf
        StrSQL += ",DatFechaFinal as FechaFinal" & vbCrLf
        StrSQL += ",IntDias as Dias" & vbCrLf
        StrSQL += ",IntHoras as Horas" & vbCrLf
        StrSQL += ",IntMes as Mes" & vbCrLf
        StrSQL += ",IntEvento as Numero" & vbCrLf
        StrSQL += ",IntFestivos as Festivos" & vbCrLf
        StrSQL += ",IntHorasBaseTl as HorasTl" & vbCrLf
        StrSQL += ",IntFestivosTl as FestivosTl" & vbCrLf
        StrSQL += ",StrTexto1 as Descripcion" & vbCrLf
        StrSQL += ",IntNovedadesP as NovedadP" & vbCrLf
        StrSQL += "FROM TblCalendarioNom" & vbCrLf
        StrSQL += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSQL += "And IntAno=" & IntAno & vbCrLf
        StrSQL += "ORDER BY intano,intperiodo" & vbCrLf

        CMD = New Cl_EjecutarSQL(1)
        CMD2 = New Cl_EjecutarSQL(1)
        CMDTiempo = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
        CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CMD.ds.Tables("TB1").Columns("Festivos").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("FestivosTL").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("HorasTL").DefaultValue = 0
        LECTOR.MoveFirst()

        'Enlace de datos
        TxtAgno.DataBindings.Add(New Binding("Text", LECTOR, "Ano", True))
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Periodo", True))
        DateFechaI.DataBindings.Add(New Binding("Text", LECTOR, "FechaInicial", True))
        DateFechaF.DataBindings.Add(New Binding("Text", LECTOR, "FechaFinal", True))
        TxtDias.DataBindings.Add(New Binding("Text", LECTOR, "Dias", True))
        TxtHoras.DataBindings.Add(New Binding("Text", LECTOR, "Horas", True))
        TxtMes.DataBindings.Add(New Binding("Text", LECTOR, "Mes", True))
        TxtNumero.DataBindings.Add(New Binding("Text", LECTOR, "Numero", True))
        TxtFestivos.DataBindings.Add(New Binding("Text", LECTOR, "Festivos", True))
        TxtHorasTl.DataBindings.Add(New Binding("Text", LECTOR, "HorasTL", True))
        ChkFestivosTL.DataBindings.Add(New Binding("Checked", LECTOR, "FestivosTl", True))
        TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        ChkNovedadesP.DataBindings.Add(New Binding("Checked", LECTOR, "NovedadP", True))

        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = "Periodo"


        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        HgiGrid1.GridView1.Columns(1).Visible = False

        'Enlazar el grid de los días festivos
        DiasFestivos()

        'Enlazar el grid del tiempo por periodo
        TiempoXPeriodo()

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
        HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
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
            TiempoXPeriodo()
        End If
    End Sub
    ''' <summary>
    ''' Trae los dias festivos de cada periodo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DiasFestivos()
        StrSQL = "SELECT DatFecha as DiaFestivo FROM TblFestivos" & vbCrLf
        StrSQL += "WHERE DatFecha BETWEEN '" & DateFechaI.EditValue.ToString & "' AND '" & DateFechaF.EditValue.ToString & "'"
        HgiGrid2.DataSource = Nothing
        HgiGrid2.DataSource = CMD2.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
    End Sub

    Public Sub Guardar()
        CMD2.ActualizarDatosDataSet2("TB1")
        CMDTiempo.GrabarGrid()
        HgiNavegar1.Guardar()
    End Sub
    Public Sub New(ByVal PAno As Integer)
        IntAno = PAno
        InitializeComponent()


    End Sub
    Public Sub Nuevo()
        HgiNavegar1.Nuevo()
        'TxtAgno.Text = CStr(Cl_VariablesGlobales.AgnoActual)
        TxtAgno.Text = CStr(IntAno)
        'DateFechaI.EditValue = Now
        'DateFechaF.EditValue = Now
        DiasFestivos()
        TiempoXPeriodo()
    End Sub
#End Region

    Private Sub HgiGrid2_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGrid2.CambiaFila
        CMD2.ActualizarDatosDataSet2("TB1")
    End Sub

    ''' <summary>
    ''' Trae los dias festivos de cada periodo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub TiempoXPeriodo()
        If HgiText1.Text <> "" Then
            StrSQL = "SELECT DatFechaInicial as FechaInicial, DatFechaFinal as FechaFinal " & vbCrLf
            StrSQL += ",IntEmpresa As Empresa" & vbCrLf
            StrSQL += ",IntAno as Ano" & vbCrLf
            StrSQL += ",IntPeriodo as Periodo" & vbCrLf
            StrSQL += ",IntFestivos as Festivos" & vbCrLf
            StrSQL += "FROM TblTiempoXPeriodo" & vbCrLf
            StrSQL += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSQL += "And IntAno=" & IntAno & vbCrLf
            StrSQL += "And IntPeriodo=" & HgiText1.Text & vbCrLf
            DgrTiempo.DataSource = Nothing
            DgrTiempo.DataSource = CMDTiempo.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
            CMDTiempo.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            CMDTiempo.ds.Tables("TB1").Columns("Periodo").DefaultValue = HgiText1.Text
            CMDTiempo.ds.Tables("TB1").Columns("Ano").DefaultValue = TxtAgno.Text
            With DgrTiempo.GridView1
                .Columns("Empresa").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Ano").Visible = False
            End With
        End If

    End Sub
End Class