Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports DevExpress.XtraScheduler

Public Class FrmAreas
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    Public CMD As Cl_EjecutarSQL
    Public CMDClasificacion As Cl_EjecutarSQL
    Public CMDEstados As Cl_EjecutarSQL

    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim StrSql As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource
    Public Colores As New DevExpress.XtraEditors.Repository.RepositoryItemColorEdit
	Dim dtImagen As DataTable = New DataTable()
	Dim CmdImgEncabezado As Cl_EjecutarSQL


#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        With Colores
            .StoreColorAsInteger = True
        End With
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)

        GetEstados()
        GetClasificacion()
    End Sub


    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Areas" & vbCrLf
        StrSql = "SELECT StrIdArea as Codigo" & vbCrLf
        StrSql += ",StrDescripcion as Descripcion" & vbCrLf
        StrSql += ",DatHoraInicio as HoraInicio" & vbCrLf
        StrSql += ",DatHoraFinal as HoraFinal" & vbCrLf
        StrSql += ",IntDiasLaborales as DiasLaborales" & vbCrLf
        StrSql += ",BitRecordarCitas as RecordarCitas" & vbCrLf
        StrSql += ",IntRecordarCitasAntes as Minutos" & vbCrLf
        StrSql += ",BitMostrarFotosAgenda as MostrarFotosAgenda" & vbCrLf
        StrSql += ",BitCargarFestivos as CargarFestivos" & vbCrLf
		'StrSql += ",FotoArea" & vbCrLf
        StrSql += "FROM TblAreas" & vbCrLf
        StrSql += "Order By StrIdArea" & vbCrLf

        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        HInicio.DataBindings.Add(New Binding("EditValue", LECTOR, "HoraInicio", True))
        HFin.DataBindings.Add(New Binding("EditValue", LECTOR, "HoraFinal", True))
        HgiCheckCargarDiasFestivos.DataBindings.Add(New Binding("Checked", LECTOR, "CargarFestivos", True))
        HgiChkRecordarCitas.DataBindings.Add(New Binding("Checked", LECTOR, "RecordarCitas", True))
        HgiTextMinutos.DataBindings.Add(New Binding("Text", LECTOR, "Minutos", True))
        HgiChkMostrarFotos.DataBindings.Add(New Binding("Checked", LECTOR, "MostrarFotosAgenda", True))
		'PictureFoto.DataBindings.Add(New Binding("EditValue", LECTOR, "FotoArea", True))
        DiasLaborales.DataBindings.Add(New Binding("tag", LECTOR, "DiasLaborales", True))

        'Valores por defecto
        CMD.ds.Tables(0).Columns("CargarFestivos").DefaultValue = 0
        CMD.ds.Tables(0).Columns("RecordarCitas").DefaultValue = 0
        CMD.ds.Tables(0).Columns("MostrarFotosAgenda").DefaultValue = 0
        CMD.ds.Tables(0).Columns("Minutos").DefaultValue = 0
        CMD.ds.Tables(0).Columns("DiasLaborales").DefaultValue = 0


        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)
        '
        FormatoGrid()
                Try
           DiasLaborales.WeekDays = CType(DiasLaborales.Tag, WeekDays)
        Catch ex As Exception

        End Try
    End Sub


    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)

        With DgrEstados
            .GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
        End With
        With DgrClasificacion
            .GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
        End With

    End Sub
#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region

Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
		GetImagenesEncabezado()
		GetClasificacion()
        GetEstados()
        Try
           DiasLaborales.WeekDays = CType(DiasLaborales.Tag, WeekDays)
        Catch ex As Exception
        End Try
    End Sub

''' <summary>
    ''' Clasificación de las citas
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetClasificacion()
        CMDClasificacion = New Cl_EjecutarSQL(1)
        Try
            StrSql = "SELECT" & vbCrLf
            StrSql += "StrIdArea as Area" & vbCrLf
            StrSql += ",IntTipo as Tipo" & vbCrLf
            StrSql += ",IntCodigo as Codigo" & vbCrLf
            StrSql += ",StrNombre as Descripcion" & vbCrLf
            StrSql += ",StrValor  as Color" & vbCrLf
            StrSql += "From TblAgendaEstados" & vbCrLf
            StrSql += "WHERE IntTipo=1 and StrIdArea='" & HgiText1.Text & "'" & vbCrLf
            StrSql += "ORDER BY IntCodigo"

            
            

            

            With DgrClasificacion
                .DataSource = Nothing
                .DataSource = CMDClasificacion.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                CMDClasificacion.ds.Tables(0).Columns("Area").DefaultValue = HgiText1.Text
                CMDClasificacion.ds.Tables(0).Columns("Tipo").DefaultValue = 1
                .GridView1.Columns("Area").Visible = False
                .GridView1.Columns("Codigo").OptionsColumn.ReadOnly = True
                .GridView1.Columns("Tipo").Visible = False
                .GridView1.Columns("Color").ColumnEdit = Colores


            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    ''' <summary>
    ''' Estados de las citas
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetEstados()


        Try

            CMDEstados = New Cl_EjecutarSQL(1)
            StrSql = "SELECT" & vbCrLf
            StrSql += "StrIdArea as Area" & vbCrLf
            StrSql += ",IntTipo as Tipo" & vbCrLf
            StrSql += ",IntCodigo as Codigo" & vbCrLf
            StrSql += ",StrNombre as Descripcion" & vbCrLf
            StrSql += ",StrValor as Color" & vbCrLf
            StrSql += "From TblAgendaEstados" & vbCrLf
            StrSql += "WHERE IntTipo =2 and StrIdArea='" & HgiText1.Text & "'" & vbCrLf
            StrSql += "ORDER BY IntCodigo"

            With DgrEstados
                .DataSource = Nothing
                .DataSource = CMDEstados.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                CMDEstados.ds.Tables(0).Columns("Area").DefaultValue = HgiText1.Text
                CMDEstados.ds.Tables(0).Columns("Tipo").DefaultValue = 2
                .GridView1.Columns("Area").Visible = False
                .GridView1.Columns("Tipo").Visible = False
                .GridView1.Columns("Codigo").OptionsColumn.ReadOnly = True
                .GridView1.Columns("Color").ColumnEdit = Colores
            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Private Sub HgiGridEstados_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
        CMDEstados.GrabarGrid()
    End Sub


Private Sub BtnCargarImagen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCargarImagen.Click
   PictureFoto.LoadImage()
End Sub

Private Sub BtnEliminarFoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminarFoto.Click
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar la Imagen?", False) = DialogResult.Yes Then
            PictureFoto.EditValue = Nothing
        End If
    End Sub

    Public Sub Nuevo()

        HgiNavegar1.Nuevo()

        HInicio.Time = CDate("2010-01-01 08:00:00")
        HFin.Time = CDate("2010-01-01 18:00:00")

        With DgrEstados
            .GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None

        End With

        With DgrClasificacion
            .GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None

        End With

    End Sub

    Public Sub Guardar()

        Dim acc As HgiNavegar.Accion
        Dim sql As String = ""
        DiasLaborales.Tag = CInt(DiasLaborales.WeekDays)
		acc = HgiNavegar1.Operacion
		CreaImagen()
        HgiNavegar1.Guardar()
        'Ingresar Estados y clasificaiones
        If acc = HgiNavegar.Accion.Nuevo Then
            Dim cmd As New Cl_EjecutarSQL
            sql = "Insert Into TblAgendaEstados" & vbCrLf

            sql += "(StrIdArea,IntTipo,IntCodigo,StrNombre,StrValor)" & vbCrLf
            sql += "Select " & HgiText1.Text & ",IntTipo,IntCodigo,StrNombre,StrValor From TblAgendaEstados" & vbCrLf
            sql += "Where StrIdArea='0'"
            cmd.EjecutarSql(sql)
            GetEstados()
            GetClasificacion()
        End If
        CMDClasificacion.GrabarGrid()
        CMDEstados.GrabarGrid()
    End Sub

    Public Sub Editar()

        HgiNavegar1.Editar()
        With DgrEstados
            .GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
        End With
        With DgrClasificacion
            .GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            .GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
        End With

    End Sub

Private Sub DiasLaborales_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles DiasLaborales.Click

    End Sub

    

    Private Sub HgiGridClasificacion_Guardar(ByVal sender As Object) Handles DgrClasificacion.Guardar
        CMDClasificacion.GrabarGrid()
    End Sub
    Private Sub HgiGridEstado_Guardar(ByVal sender As Object) Handles DgrEstados.Guardar
        CMDEstados.GrabarGrid()
    End Sub
	''' <summary>
	''' Carga la imagen asociadas al area
	''' </summary>
	''' <remarks></remarks>
	Private Sub GetImagenesEncabezado()
		Dim Sql As String = ""
		CmdImgEncabezado = New Cl_EjecutarSQL()
		Try

			If HgiText1.Text <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(HgiText1.Text, 0, "TblAreas")

				dtImagen = CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				If dtImagen.Rows.Count > 0 Then
					If dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
						PictureFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(dtImagen.Rows(0)("Imagen"), Byte()))
					Else
						PictureFoto.Image = Nothing
					End If
				Else
					PictureFoto.Image = Nothing
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub
	''' <summary>
	''' Graba la imagen asociadas al area.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CreaImagen()

		If dtImagen.Rows.Count = 0 Then
			Dim drG As DataRow = dtImagen.NewRow
			' Le Asignamos un valor a la columna
			drG.Item("Empresa") = Cl_VariablesGlobales.EmpresaActual
			drG.Item("Tabla") = "TblAreas"
			drG.Item("CodigoProducto") = HgiText1.Text
			drG.Item("Descripcion") = "Encabezado"
			drG.Item("Orden") = 0
			drG.Item("Archivo") = ""
			drG.Item("Imagen") = Cl_FuncionesBD.Imagen_Bytes(PictureFoto.Image)
            drG.Item("FechaAct") = Date.Now
			' Añadimos la fila al objeto DataTable
			dtImagen.Rows.Add(drG)
		Else
            dtImagen.Rows(0)("Imagen") = Cl_FuncionesBD.Imagen_Bytes(PictureFoto.Image)
            dtImagen.Rows(0)("FechaAct") = Date.Now
		End If
		If PictureFoto.Image IsNot Nothing Then
			CmdImgEncabezado.GrabarGrid()
		End If


	End Sub
End Class