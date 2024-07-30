Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraReports.UI
Imports System.Threading
Imports System.IO
Imports DevExpress.XtraCharts

Imports System.Drawing.Imaging


Public Class FrmPhQuorum
	Public CmdVotaciones As New Cl_EjecutarSQL
	Dim cmdAsistentes As New Cl_EjecutarSQL
	Dim ControlIntervalo As Integer = 30




	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		TimTiempo.Stop()
		DatFecha.EditValue = Now.Date
		ControlIntervalo = Cl_FuncionesBD.GetEmpresaCampoInteger("IntPhTiempoAsamblea")
		TimTiempo.Interval = ControlIntervalo * 1000

		RGModoVotos.EditValue = 0
		RGModoVotos.Visible = False

	End Sub
	Public Sub LeerAsamblea()
		Dim VActivar As Boolean = True
		Try
			TblVotacion.CampoClave1 = DatFecha.EditValue
			If ValidaAsamblea1(DatFecha.EditValue) Then
				MostrarDatos(DatFecha.EditValue)
				MostrarAsistentes(DatFecha.EditValue)



			Else
				Me.TimTiempo.Stop()
				Cl_FuncionesForms.MensajeCritico("Asamblea no generada")
			End If






		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

    Private Sub MostrarDatos(ByVal PFecha As Date)
        TxtAsamblea.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "StrDescripcion")
        TxtQuorumReqP.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "IntQuorum")
        TimHoraAP.EditValue = Cl_FuncionesBD.GetAsambleaCampoDate(PFecha, "DatApertura")
        If Cl_FuncionesBD.GetAsambleaCampoDate(DatFecha.EditValue, "DatCierre") > Cl_FuncionesBD.GetAsambleaCampoDate(DatFecha.EditValue, "DatApertura") Then
            LblHoraActual.Text = "Hora Cierre"
            TxtHoraAc.EditValue = Cl_FuncionesBD.GetAsambleaCampoDate(PFecha, "DatCierre")
        Else
            LblHoraActual.Text = "Hora Actual"
            TxtHoraAc.EditValue = Date.Now

        End If
        TimDif.EditValue = Cl_FuncionesFecha.DiferenciaEntreHoras(TimHoraAP.EditValue, TxtHoraAc.EditValue)

    End Sub


    Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
		Me.TimTiempo.Start()
		LeerAsamblea()
		TblVotacion.TxtClave.Text = String.Empty
		Cl_VariablesGlobales.GStrCampoClave1 = DatFecha.EditValue
	End Sub
	Public Sub MostrarAsistentes(ByVal PFecha As Date)
		Dim PintPorcentaje As Single
		'Dim PdatLlegada As String
		Dim VotosTotales As Integer
		Dim Actual As Integer
		Dim Strsql As String
		Dim Votos As Double



		VotosTotales = 0
		Actual = 0
		VotosTotales = Cl_FuncionesBD.GetLocalesVotos()

		'LstAsistentes.ListItems.Clear()
		Strsql = "SELECT TblLocales.StrIdLocal as Local" & vbCrLf
		Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
		Strsql += ",TblAsambleasDetalle.IntVotos as Votos" & vbCrLf
		Strsql += ",TblAsambleasDetalle.DatLlegada as Llegada" & vbCrLf
		Strsql += "FROM TblAsambleasDetalle" & vbCrLf
		Strsql += "INNER JOIN TblLocales ON  TblAsambleasDetalle.StrLocal = TblLocales.StrIdLocal" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblAsambleasDetalle.StrAsistente = TblTerceros.StrIdTercero" & vbCrLf
		Strsql += "Where TblAsambleasdetalle.datfecha = '" & PFecha & "'" & vbCrLf
		'Strsql += StrOrdenLleg


		cmdAsistentes = New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = cmdAsistentes.SelectSql(Strsql)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Votos = Lector.Rows(J)("Votos")
			Actual = Actual + Votos


		Next J




		PintPorcentaje = (Actual / (VotosTotales + 0.00000001))	' * 100
		TxtTotalVotos.EditValue = VotosTotales
		TxtQActual.EditValue = Actual

		'TxtFaltan.EditValue = (VotosTotales - Actual)
		TxtQActualP.EditValue = PintPorcentaje

		TxtQuorumReqV1.Text = (VotosTotales * Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "IntQuorum")) + 1

		With Barra


			.Properties.ProgressViewStyle = DevExpress.XtraEditors.Controls.ProgressViewStyle.Solid
			.Properties.PercentView = False

			.Properties.ShowTitle = True
			.Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Horizontal
			.ForeColor = Color.Black
			.EditValue = PintPorcentaje * 100
			If TxtQActualP.EditValue >= TxtQuorumReqP.EditValue Then
				.Properties.StartColor = Color.Green
				.Properties.EndColor = Color.Green
			Else
				.Properties.StartColor = Color.Red
				.Properties.EndColor = Color.Red

			End If


			If 1 = 2 Then
				.Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Vertical
				'.Top = DgrDetalle.Top
				'.Left = DgrDetalle.Left + DgrDetalle.Width + 2
				'.MinimumSize = New System.Drawing.Size(20, DgrDetalle.Height)
				.Width = 20
				'.Height = DgrDetalle.Height

			Else
				.Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Horizontal
				'.Top = 60
				'.Left = 80
				'.MinimumSize = New System.Drawing.Size(200, 80)
				'.Width = 200
				'.Height = 80
			End If






		End With



	End Sub
	Public Shared Function ValidaAsamblea1(ByVal PFecha As Date) As Boolean
		Dim Strsql As String
		Dim Registros As Integer

		Strsql = "select Count(*)" & vbCrLf
		Strsql += "from TblAsambleas" & vbCrLf
		Strsql += "where DatIdFecha = '" & PFecha & "'" & vbCrLf


		Try
			Registros = Cl_VariablesGlobales.RetornaSql(Strsql)
			If Registros > 0 Then
				Return True
			Else
				Return False
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function










	Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimTiempo.Tick

		LeerAsamblea()
		LeerVotaciones()


	End Sub



	Private Sub LeerVotaciones()



		Try


			'DgrVotaciones.SoloLectura = BolSoloLectura
			Dim StrSql As String
			Dim StrCondicion As String = ""
			Try



				StrSql = "SELECT" & vbCrLf
				StrSql += "StrRespuesta as Respuesta" & vbCrLf
				StrSql += ",Count(StrRespuesta) as Locales" & vbCrLf
				If RGModoVotos.EditValue = 0 Then
					StrSql += ",Sum(TblAsambleasDetalle.IntVotos) as Votos" & vbCrLf
				Else
					StrSql += ",Sum(TblAsambleasDetalle.IntCoef)   as Coef" & vbCrLf
				End If
				StrSql += "From TblVotacionesDetalle" & vbCrLf
				StrSql += "inner join TblAsambleasDetalle on TblVotacionesDetalle.StrInmueble = TblAsambleasDetalle.strlocal" & vbCrLf
				StrSql += "and TblVotacionesDetalle.DatFecha = TblAsambleasDetalle.DatFecha" & vbCrLf
				StrSql += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "'" & vbCrLf
				StrSql += "And IntIdVotacion = " & CInt(TblVotacion.TxtClave.EditValue) & vbCrLf
				StrSql += "Group by StrRespuesta" & vbCrLf

				DgrVotaciones.DataSource = CmdVotaciones.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				'CmdVotaciones.ds.Tables("TB1").Columns("Fecha").DefaultValue = DatFecha.EditValue
				'CmdVotaciones.ds.Tables("TB1").Columns("Votacion").DefaultValue = TblVotacion.TxtClave.Text

				With DgrVotaciones.GridView1
					'.BestFitColumns()
					'.OptionsView.ShowFooter = True
					'.Columns("Fecha").Visible = False
					'.Columns("Votacion").Visible = False
					'.Columns("Inmueble").Tag = "TblLocales"

					DgrVotaciones.Formatogrid(False)
					.BestFitColumns()
					DgrVotaciones.AltoAnchoGrid(580, 580, 15)

					'DgrVotaciones.PonerTotalGrid("Votos", 1)
				End With

			Catch ex As Exception

			End Try

			Try
				HgiGrafico.DataSource = DgrVotaciones.DataSource

			Catch ex As Exception

			End Try

			HgiGrafico.SeriesDataMember = "Respuesta"
			'HgiGrafico.SeriesTemplate.ArgumentDataMember = "Locales"
            HgiGrafico.SeriesTemplate.ArgumentDataMember = "Respuesta"
            Dim labels As DevExpress.XtraCharts.SeriesLabelBase = HgiGrafico.SeriesTemplate.Label


			If RGModoVotos.EditValue = 0 Then
                HgiGrafico.SeriesTemplate.ValueDataMembers.AddRange(New String() {"Votos"})
                labels.TextPattern = "{V:n" & Cl_VariablesGlobales.FormatoVotos & "}"
			Else
                HgiGrafico.SeriesTemplate.ValueDataMembers.AddRange(New String() {"Coef"})
                labels.TextPattern = "{V:" & Cl_VariablesGlobales.FormatoCantidad & "}"
			End If

			'HgiGrafico.SeriesTemplate.View = New StackedBarSeriesView()

			'HgiGrafico.SeriesTemplate.ChangeView(ViewType.Bar)

			HgiGrafico.SeriesTemplate.ValueScaleType = ScaleType.Numerical
			HgiGrafico.SeriesNameTemplate.BeginText = "Respuesta: "

			HgiGrafico.SeriesTemplate.LabelsVisibility = Cl_Funciones.DefaultBoolean(True)
			HgiGrafico.Legend.Visibility = True




		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try


	End Sub


	Private Sub TblVotacion_TeclaEnter(Sender As Object) Handles TblVotacion.TeclaEnter
		Me.TimTiempo.Start()
		LeerVotaciones()
	End Sub

	Private Sub FrmPhQuorum_Resize(sender As Object, e As EventArgs) Handles Me.Resize
		PanelTitulo.Width = Me.Width - 10
		PanelPpal.Width = PanelTitulo.Width
	End Sub

	Private Sub XtraTabControl1_SelectedPageChanging(sender As Object, e As DevExpress.XtraTab.TabPageChangingEventArgs) Handles XtraTabControl1.SelectedPageChanging
		If e.Page().Text = "Asistencia" Then
			RGModoVotos.Visible = False
		Else
			RGModoVotos.Visible = True
		End If
	End Sub

	Private Sub RGModoVotos_EditValueChanged(sender As Object, e As EventArgs) Handles RGModoVotos.EditValueChanged
		LeerVotaciones()
	End Sub
End Class