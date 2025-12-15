Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmOpcionesCron
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL
	Public CMDParametros As Cl_EjecutarSQL
	Public CMDUsuario As Cl_EjecutarSQL
	Public CMDTercero As Cl_EjecutarSQL
	Public CMDProgramacion As Cl_EjecutarSQL
	Dim dt As DataTable = New DataTable()
	Dim i As Integer = 0
	Public FuncionesTareas As Cl_FuncionesTareasProgramadas = New Cl_FuncionesTareasProgramadas()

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

	''' <summary>
	''' Variable para validar todos los campos
	''' </summary>
	''' <remarks></remarks>
	Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
		Me.Text = "Parametros Generales Cron"
		SQL = "SELECT StrIdTarea as Codigo"
		SQL += ",StrDescripcion as Descripcion "
		SQL += ",StrIDTipoTarea as TipoTarea "
		SQL += ",IntEstado as Estado "
		SQL += ",IntNotificaLog as NotificaLog "
		SQL += ",IntEmpresa as Empresa "
		SQL += ",strUsuario as Usuario "
		SQL += ",IntAplicacion as Aplicativo "
		SQL += ",DatFecha as Fecha "
		SQL += ",DatFechaUltEjec as FechaUltEjec "
		SQL += ",DatFechaProxEjec as FechaProxEjec "
		SQL += ",IntRegistrosPorUsuario as RegistrosPorUsuario "
		SQL += ",IntRegistrosPorTercero as RegistrosPorTercero "
		SQL += ",StrIdFrecuencia as Frecuencia "
		SQL += "FROM TblTareas"
		SQL += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CMD.ds.Tables("TB1").Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
		CMD.ds.Tables("TB1").Columns("Aplicativo").DefaultValue = Cl_VariablesGlobales.IdAplicativo
		CMD.ds.Tables("TB1").Columns("Fecha").DefaultValue = DateTime.Now()
		CMD.ds.Tables("TB1").Columns("FechaUltEjec").DefaultValue = DateTime.Now()
		CMD.ds.Tables("TB1").Columns("FechaProxEjec").DefaultValue = DateTime.Now()
		CMD.ds.Tables("TB1").Columns("RegistrosPorUsuario").DefaultValue = 0
		CMD.ds.Tables("TB1").Columns("RegistrosPorTercero").DefaultValue = 0
		CMD.ds.Tables("TB1").Columns("Estado").DefaultValue = 0
		CMD.ds.Tables("TB1").Columns("NotificaLog").DefaultValue = 0

		'Enlace de datos
		HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
		TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
		TblTareaTipo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoTarea", True))
		ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
		ChkNotificacion.DataBindings.Add(New Binding("Checked", LECTOR, "NotificaLog", True))



		With CboFrecuencia
			.DataBindings.Add("EditValue", LECTOR, "Frecuencia")
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("Frecuencia")
			.Inicializa1()

		End With

		'Enlazar grid
		HgiGrid1.DataSource = LECTOR
		HgiNavegar1.frm = Me
		HgiNavegar1.AsignarForma()
		Cl_FuncionesForms.CentrarForma(Me)

		FormatoGrid()

	End Sub

	Private Sub DatosParametros()
		Dim tipotarea As Byte = 0
		Dim dt As DataTable = New DataTable()
		Try
			CMDParametros = New Cl_EjecutarSQL(1)

			SQL = "select *" & vbCrLf
			SQL += "from TblTareasTiposParametros" & vbCrLf
			SQL += "Where StrIdTipoTarea='" & TblTareaTipo.TxtClave.Text & "'"
			dt = CMDParametros.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

			If dt.Rows.Count > 0 Then
				CMDParametros = New Cl_EjecutarSQL(1)
				SQL = "select StrIdTarea as Tarea" & vbCrLf
				SQL += ",IntIdParametro as Parametro" & vbCrLf
				SQL += ",StrValor as Valor" & vbCrLf
				SQL += "from TblTareasParametros" & vbCrLf
				SQL += "Where StrIdTarea='" & HgiText1.Text & "'"

				With DgrParametros
					.MDefecto()
					.DataSource = Nothing
					.DataSource = CMDParametros.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
					Panel.TabPages(1).PageVisible = True
					CMDParametros.ds.Tables("TB1").Columns("Tarea").DefaultValue = HgiText1.Text

					.GridView1.Columns("Tarea").Visible = False
					.GridView1.Columns("Parametro").Tag = "TblTareasTiposParametros"
					Try
						tipotarea = Convert.ToByte(TblTareaTipo.TxtClave.Text)
					Catch ex As Exception
						tipotarea = 0
					End Try
					.GridView1.Columns("Parametro").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTareasTiposParametros", tipotarea)

					DgrParametros.Formatogrid(False)
					'otorga el ancho de cada columna según el contenido de los datos.
					DgrParametros.GridView1.BestFitColumns()

				End With
			Else
				CMDParametros = New Cl_EjecutarSQL(1)
				Panel.TabPages(1).PageVisible = False
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try

	End Sub
	''' <summary>
	''' Cargar los usuarios 
	''' </summary>
	''' <remarks></remarks>
	Private Sub CargarUsuarios()

		CMDUsuario = New Cl_EjecutarSQL(1)

		SQL = ""
		SQL += "Select StrIdTarea as Tarea" & vbCrLf
		SQL += ",StrIdUsuario as Usuario" & vbCrLf
		SQL += "From TblTareasEmailUsuarios " & vbCrLf
		SQL += "Where StrIdTarea='" & HgiText1.Text & "'"

		DgrUsuario.DataSource = Nothing
		DgrUsuario.DataSource = CMDUsuario.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

		'Formato de las columnas

		CMDUsuario.ds.Tables("TB1").Columns("Tarea").DefaultValue = HgiText1.Text
		DgrUsuario.GridView1.Columns("Tarea").Visible = False
		DgrUsuario.GridView1.Columns("Usuario").Tag = "TblUsuarios"
		DgrUsuario.GridView1.Columns("Usuario").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
		DgrUsuario.GridView1.Columns("Usuario").Width = 400


	End Sub
	''' <summary>
	''' Cargar los Teceros
	''' </summary>
	''' <remarks></remarks>
	Private Sub CargarTeceros()

		CMDTercero = New Cl_EjecutarSQL(1)

		SQL = ""
		SQL += "Select StrIdTarea as Tarea" & vbCrLf
		SQL += ",StrIdTercero as Tercero" & vbCrLf
		SQL += "From TblTareasEmailTerceros " & vbCrLf
		SQL += "Where StrIdTarea='" & HgiText1.Text & "'"

		DgrTercero.DataSource = Nothing
		DgrTercero.DataSource = CMDTercero.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

		'Formato de las columnas

		CMDTercero.ds.Tables("TB1").Columns("Tarea").DefaultValue = HgiText1.Text
		DgrTercero.GridView1.Columns("Tarea").Visible = False
		DgrTercero.GridView1.Columns("Tercero").Tag = "TblTerceros"
		DgrTercero.GridView1.Columns("Tercero").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTerceros", 2)
		DgrTercero.GridView1.Columns("Tercero").Width = 400

	End Sub
	''' <summary>
	''' Cargar los Teceros
	''' </summary>
	''' <remarks></remarks>
	Private Sub CargarProgramacion()
		CMDProgramacion = New Cl_EjecutarSQL(1)


		InhabilitarCampos()

		SQL = ""
		SQL += "Select StrIdTarea as Tarea" & vbCrLf
		SQL += ",IntPeriodicidad as Periodicidad" & vbCrLf
		SQL += ",DatHoraInicial as HoraI" & vbCrLf
		SQL += ",DatHoraFinal as HoraF" & vbCrLf
		SQL += "From TblTareasProgramacion " & vbCrLf
		SQL += "Where StrIdTarea='" & HgiText1.Text & "'"

		dt = CMDProgramacion.SelectSqlDataSet(SQL, "TB1").Tables("TB1")


		If dt.Rows.Count > 0 Then
			For i = 0 To dt.Rows.Count - 1
				Select Case CboFrecuencia.EditValue.ToString
					Case "cron"
						TxtTiempo.Text = dt.Rows(i)("Periodicidad").ToString()
						Desde.EditValue = dt.Rows(i)("HoraI")
						Hasta.EditValue = dt.Rows(i)("HoraF")
					Case "dia"
						Hora.EditValue = dt.Rows(i)("HoraI")
					Case "mes"
						SpnDias.EditValue = dt.Rows(i)("Periodicidad").ToString()
						Hora.EditValue = dt.Rows(i)("HoraI")
					Case "sem"

						Select Case dt.Rows(i)("Periodicidad").ToString()
							Case "1"
								ChkLunes.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
							Case "2"
								ChkMartes.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
							Case "3"
								ChkMiercoles.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
							Case "4"
								ChkJueves.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
							Case "5"
								ChkViernes.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
							Case "6"
								ChkSabado.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
							Case "7"
								ChkDomingo.Checked = True
								Hora.EditValue = dt.Rows(i)("HoraI")
						End Select

				End Select
			Next
		End If
	End Sub
	''' <summary>
	''' Cargar Tipo Tarea
	''' </summary>
	''' <remarks></remarks>
	Private Sub CargarTipoTarea()
		Dim CMDTipoTarea As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim DTtipo As DataTable = New DataTable()

		SQL = ""
		SQL += "Select StrIdTipoTarea as Tarea" & vbCrLf
		SQL += ",IntFormUsuarios as Usuarios" & vbCrLf
		SQL += ",IntFormTerceros  as Terceros" & vbCrLf
		SQL += "From TblTareasTipos " & vbCrLf
		SQL += "Where StrIdTipoTarea='" & TblTareaTipo.TxtClave.Text & "'"

		DTtipo = CMDTipoTarea.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

		If DTtipo.Rows.Count > 0 Then
			Panel.TabPages(3).PageVisible = CBool(DTtipo.Rows(0)("Usuarios"))
			Panel.TabPages(4).PageVisible = CBool(DTtipo.Rows(0)("Terceros"))

		End If


	End Sub

	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		HgiGrid1.Formatogrid(True)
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
	Private Sub HgiText1_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
		DatosParametros()
		CargarUsuarios()
		CargarTeceros()
	End Sub
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub

	Private Sub CboFrecuencia_EditValueChanged(sender As Object, e As EventArgs) Handles CboFrecuencia.EditValueChanged


		Select Case CboFrecuencia.EditValue.ToString
			Case "cron"
				GBHoraFecha.Enabled = True
				GBDias.Enabled = False
				Hora.Enabled = False
				SpnDias.Enabled = False
				TxtTiempo.Enabled = True
				Desde.Enabled = True
				Hasta.Enabled = True
			Case "dia"
				GBHoraFecha.Enabled = True
				GBDias.Enabled = False
				Hora.Enabled = True
				SpnDias.Enabled = False
				TxtTiempo.Enabled = False
				Desde.Enabled = False
				Hasta.Enabled = False
			Case "mes"
				GBHoraFecha.Enabled = True
				GBDias.Enabled = False
				Hora.Enabled = True
				SpnDias.Enabled = True
				TxtTiempo.Enabled = False
				Desde.Enabled = False
				Hasta.Enabled = False
			Case "sem"
				GBDias.Enabled = True
				GBHoraFecha.Enabled = True
				Hora.Enabled = True
				SpnDias.Enabled = False
				TxtTiempo.Enabled = False
				Desde.Enabled = False
				Hasta.Enabled = False
		End Select

		CargarProgramacion()

	End Sub
	Private Sub TblTareaTipo_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblTareaTipo.Validating
		DatosParametros()
		CargarTipoTarea()
	End Sub
    Public Sub Guardar()
        Try
            HgiNavegar1.Guardar(False)
        Catch ex As Exception

        End Try

        GrabarProgramacion()
        CMDParametros.GrabarGrid()
        CMDTercero.GrabarGrid()
        CMDUsuario.GrabarGrid()
        Try
            HgiNavegar1.Guardar(True)
        Catch ex As Exception

        End Try
        FuncionesTareas.ActualizarEjecucion(HgiText1.Text, DateTime.Now, False)

    End Sub
    Public Sub Nuevo()
		ChkEstado.Checked = False
		ChkNotificacion.Checked = False
		HgiNavegar1.Nuevo()
	End Sub
	Public Sub Posicionar()
		DatosParametros()
		CargarTipoTarea()
		CargarProgramacion()
	End Sub

#End Region

	Private Sub InhabilitarCampos()
		Hora.EditValue = 0
		TxtTiempo.Text = ""
		Desde.EditValue = 0
		Hasta.EditValue = 0
		SpnDias.EditValue = 0
		ChkLunes.Checked = False
		ChkMartes.Checked = False
		ChkMiercoles.Checked = False
		ChkJueves.Checked = False
		ChkViernes.Checked = False
		ChkSabado.Checked = False
		ChkDomingo.Checked = False
	End Sub

	Private Sub GrabarProgramacion()
		Dim strSql As String = ""

		strSql = "DELETE FROM TblTareasProgramacion "
		strSql += "WHERE StrIdTarea='" & HgiText1.Text & "'"
		Cl_Funciones.EjecutaInstruccion(strSql, 0)


		Select Case CboFrecuencia.EditValue.ToString
			Case "cron"
				strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, TxtTiempo.Text, Desde.EditValue.ToString, Hasta.EditValue.ToString)
				Cl_Funciones.EjecutaInstruccion(strSql, 0)
			Case "dia"
				strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "0", Hora.EditValue.ToString, "")
                Cl_Funciones.EjecutaInstruccion(strSql, 0)
            Case "mes"
				strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, SpnDias.EditValue.ToString, Hora.EditValue.ToString, "")
				Cl_Funciones.EjecutaInstruccion(strSql, 0)
			Case "sem"

				If ChkLunes.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "1", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If

				If ChkMartes.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "2", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If
				If ChkMiercoles.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "3", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If
				If ChkJueves.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "4", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If
				If ChkViernes.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "5", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If
				If ChkSabado.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "6", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If
				If ChkDomingo.Checked = True Then
					strSql = FuncionesTareas.TblTareasProgramacionInsertar(HgiText1.Text, "7", Hora.EditValue.ToString, "")
					Cl_Funciones.EjecutaInstruccion(strSql, 0)
				End If

		End Select

	End Sub

End Class