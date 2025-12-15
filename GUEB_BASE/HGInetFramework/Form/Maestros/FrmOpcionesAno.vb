Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.ObjetosComunes.ParametrosHGI
Imports LibreriaGlobalHGInet.RegistroLog

Public Class FrmOpcionesAno
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	Dim Versiones As New Cl_Versiones(Me)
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

	''' <summary>
	''' Variable para validar todos los campos
	''' </summary>
	''' <remarks></remarks>
	Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

	Private Sub FrmOpcionesAno_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
		Versiones.SetParametrosApliacion()
	End Sub

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
		'HgiNavegar1.CmdAnterior.Visible = False
		'HgiNavegar1.CmdNuevo.Visible = False
		'HgiNavegar1.CmdBuscar.Visible = False
		'HgiNavegar1.CmdDesFiltrar.Visible = False
		'HgiNavegar1.CmdEliminar.Visible = False
		'HgiNavegar1.CmdImprimir.Visible = False
		'HgiNavegar1.CmdPrimero.Visible = False
		'HgiNavegar1.CmdUltimo.Visible = False
		'HgiNavegar1.CmdCancelar.Visible = False
		'HgiNavegar1.CmdSiguiente.Visible = False
		'HgiNavegar1.TxtNroRegistro.Visible = False
		'HgiNavegar1.LblRegistro.Visible = False

		'Activar opciones de barra
		'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Me.Text = "Parametros Año"
		SQL = "SELECT IntIdAno as Ano"
		SQL += ",IntPeriodosAdm as PeriodosAdm"
		SQL += ",IntPeriodosCon as PeriodosCon"
		'SQL += ",IntPeriodosNom as PeriodosNom"
		SQL += ",IntSalarioMinimo as SalarioMinimo"
		SQL += ",IntSubTransporte as Transporte"
		SQL += ",IntUvt as Uvt"
		'SQL += ",IntIpc as Ipc"
		SQL += ",IntValPension as Pension"
		SQL += ",IntValSalud as Salud"
		SQL += ",IntValCC as CC"
		SQL += ",IntValIcbf as Icbf"
		SQL += ",IntValSena as Sena"
		SQL += ",IntValEsap as Esap"
		SQL += ",IntValMinE as Mine"
		SQL += ",IntValPensionE as PensionE"
		SQL += ",IntValSaludE as SaludE"

		SQL += " from TblAnos"

		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
		LECTOR.MoveFirst()


		'Enlace de datos
		'Pension.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom
		'Pension.Properties.EditFormat.FormatString = "0.0%"

		'PstrFormato = "{0:0.0%}"
		'    Case "n"
		'PstrFormato = "{0:#,###}"


		HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Ano", True))
		PeriodosAnoA.DataBindings.Add(New Binding("Text", LECTOR, "PeriodosAdm", True))
		PeriodosAnoC.DataBindings.Add(New Binding("Text", LECTOR, "PeriodosCon", True))
		'PeriodosAnoN.DataBindings.Add(New Binding("Text", LECTOR, "PeriodosNom", True))
		TxtSalarioMinimo.DataBindings.Add(New Binding("Text", LECTOR, "SalarioMinimo", True))
		Transporte.DataBindings.Add(New Binding("Text", LECTOR, "Transporte", True))
		UVT.DataBindings.Add(New Binding("EditValue", LECTOR, "Uvt", True))
		'TxtIpc.DataBindings.Add(New Binding("EditValue", LECTOR, "Ipc", True))
		TxtPension.DataBindings.Add(New Binding("EditValue", LECTOR, "Pension", True))
		Salud.DataBindings.Add(New Binding("EditValue", LECTOR, "Salud", True))
		CCF.DataBindings.Add(New Binding("EditValue", LECTOR, "CC", True))
		Icbf.DataBindings.Add(New Binding("EditValue", LECTOR, "Icbf", True))
		Sena.DataBindings.Add(New Binding("EditValue", LECTOR, "Sena", True))
		Esap.DataBindings.Add(New Binding("EditValue", LECTOR, "Esap", True))
		Mine.DataBindings.Add(New Binding("EditValue", LECTOR, "mine", True))
		PensionE.DataBindings.Add(New Binding("EditValue", LECTOR, "PensionE", True))
		SaludE.DataBindings.Add(New Binding("EditValue", LECTOR, "SaludE", True))
		'SaludE.Properties.DisplayFormat.FormatString = "n4"








		'Filtro por Defecto del Buscar
		Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

		'Enlazar grid
		HgiGrid1.DataSource = LECTOR
		FormatoGrid()

		'Enlazar el HgiNavegar
		HgiNavegar1.frm = Me
		HgiNavegar1.AsignarForma()
		Cl_FuncionesForms.CentrarForma(Me)
		'

	End Sub


	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		With HgiGrid1.GridView1
			HgiGrid1.Formatogrid(True)
			HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
		End With
	End Sub

	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte)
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
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub
	Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
	End Sub


#End Region



	Private Sub XtraTabControl1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles XtraTabControl1.Click

	End Sub

	Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

	End Sub

	Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged

	End Sub

	Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

	End Sub

	Private Sub CmdConsulta_Click(sender As Object, e As EventArgs)

	End Sub

	Private Sub CmdConsultaPrm_Click(sender As Object, e As EventArgs) Handles CmdConsultaPrm.Click

		Try
			If HgiText1.Text = "" Then
				HgiText1.ErrorIconAlignment = ErrorIconAlignment.BottomRight
				HgiText1.ErrorText = "El valor del año es obligatorio."
				HgiText1.Focus()
			Else

				Dim valor_anyo As Integer = Convert.ToInt32(HgiText1.Text)

				If valor_anyo >= 2020 Then

					Cl_VariablesGlobales.StrUrlRutaCloudServices = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")

					If Cl_VariablesGlobales.StrUrlRutaCloudServices IsNot "" Then

						Dim clase_parametros As Ctl_ObtenerParametros = New Ctl_ObtenerParametros()
						Dim parametros_anyo As ObjParametrosAnyo = New ObjParametrosAnyo()

						Try
							parametros_anyo = clase_parametros.ObtenerPrmAnyoApi(Cl_VariablesGlobales.StrUrlRutaCloudServices, valor_anyo)
						Catch ex As Exception
							Try
								RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
							Catch ex_log As Exception
							End Try
						End Try

						If parametros_anyo IsNot Nothing Then

							PeriodosAnoA.Text = parametros_anyo.PeriodosAdmin.ToString
							PeriodosAnoC.Text = parametros_anyo.PeriodosCont.ToString
							TxtSalarioMinimo.Text = parametros_anyo.SalarioMinimo.ToString
							Transporte.Text = parametros_anyo.SubsidioTransporte.ToString
							UVT.Text = parametros_anyo.Uvt.ToString
							TxtPension.Text = parametros_anyo.ValPension.ToString
							Salud.Text = parametros_anyo.ValSalud.ToString
							CCF.Text = parametros_anyo.ValCC.ToString
							Icbf.Text = parametros_anyo.ValICBF.ToString
							Sena.Text = parametros_anyo.ValSena.ToString
							Esap.Text = parametros_anyo.ValEsap.ToString
							Mine.Text = parametros_anyo.ValMinE.ToString
							PensionE.Text = parametros_anyo.ValPensionE.ToString
							SaludE.Text = parametros_anyo.ValSaludE.ToString

						End If

					End If

				Else
					Cl_FuncionesForms.MensajeAdvertencia("No se encontró información para el año ingresado.")
				End If

			End If
		Catch ex As Exception
			RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
		End Try



	End Sub


End Class