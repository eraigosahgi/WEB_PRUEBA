Imports FworkHgi
Imports System.IO
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria
Imports LibreriaGlobalHGInet.HgiNet.Controladores

Public Class FrmEnvioCorreos
	Dim Strsql As String
	Dim PCamposMail As New Cl_VariablesGlobales.CamposMail
	Dim cmdEnvios As New Cl_EjecutarSQL
	Dim cmdBloqueados As New Cl_EjecutarSQL
	Public CMDFORTipo19 As New Cl_EjecutarSQL
	Public SQL As String
	Public Funciones As New Cl_Funciones(Me)
	Dim PProceso As String = "4"
	Dim PTercero As String
	Dim RepEnvioCorreoEstado As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit

	Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		TblCampania.Focus()
		TblCampania.TxtClave.Text = "0"
		LeerEnvios(True)
		LeerBloqueados(False)
		Me.HgiTab1.SelectedTabPage = HgiTab1.TabPages(0)
		TxtCuerpo.Enabled = False
		WebBrowserEmail.DocumentText = TxtCuerpo.Text
		GetCboTipoFormato()
	End Sub

	Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEnviar.Click
		If Cl_FuncionesBD.ValidaEmailEnvio(1) Then
			EnviarCorreos()
			LeerEnvios(True)
			LeerBloqueados(True)
		End If

	End Sub
	Private Sub EnviarCorreos()
		PProceso = TblProceso.TxtClave.Text
		Dim Dt As DataTable = New DataTable()
		Dim EPCuenta As String = ""
		Dim EPDeDir As String = ""
		Dim EPDeNombre As String = ""
		Dim EPPwd As String = ""
        Dim EPSSL As Boolean
        Dim EPHostEnvio As String = ""
		Dim EPCC As String = ""
		Dim EPPuerto As Integer
		Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
		Dim Informe As New Cl_Informes(Me)
		'ReporteW = Reporte

		Dt = Cl_FuncionesBD.GetParametrosCorreo(PProceso)
		If Dt.Rows.Count > 0 Then

			Try
				EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
				EPDeDir = Dt.Rows(0)("StrMailEnvio")
                EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
                Try
                    EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
                Catch ex As Exception

                End Try

                EPSSL = Dt.Rows(0)("BitSSlEnvio")
                Try
                    EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
                Catch ex As Exception
                    EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")
                End Try


            Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico("los parametros de envio de correo estan mal configurados")
				Exit Sub
			End Try
            Try
                EPCC = Dt.Rows(0)("StrMailEnvioCCo")
            Catch ex As Exception
                EPCC = ""
            End Try
            'Si hay error en la captura del puerto toma por defecto el 100 que es para los envios de email de hgi
            Try
                EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
            Catch ex As Exception
                EPPuerto = 100
            End Try



            Dim Cmd1 As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Strsql = "Select StrIdMail as Mail" & vbCrLf
			Strsql += ",StrNombre as Nombre" & vbCrLf
			Strsql += ",StrTercero as Tercero" & vbCrLf
			Strsql += "From TblCorreosEnvio" & vbCrLf
			Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			'Strsql += "Where StrIdMail not in (Select Strmail From TblCorreosBloqueados)" & vbCrLf
			Strsql += "Order By StrIdMail" & vbCrLf


			Cmd1 = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)

			Dim J As Integer
			J = 0
			Cl_Funciones.IniciarBarrarProgreso("Enviando Correos Electrónicos", True, False)

			Dim CantidadXHora1 As Integer = Me.TxtMailsPorHora.EditValue
			Dim Segundos As Integer
			Dim Hora As Date
			Dim HoraAnt As Date

			If CantidadXHora1 > 0 Then
				Segundos = 3600 / CantidadXHora1
				Hora = Date.Now
				HoraAnt = Cl_FuncionesFecha.SumaFecha(Hora, DateInterval.Second, Segundos)

			End If


			For J = 0 To Lector.Rows.Count - 1

				If CantidadXHora1 > 0 Then


					Do Until Hora >= HoraAnt
						Hora = Date.Now
						Cl_VariablesGlobales.BarraProgresoMensaje2 = "Tiempo de espera "
					Loop
					HoraAnt = Cl_FuncionesFecha.SumaFecha(Hora, DateInterval.Second, Segundos)
				End If

				PTercero = Lector.Rows(J)("Tercero")

				If (CboFormatoCaso.EditValue = Nothing And CboTipoEnvio.EditValue <> "Formato") Then

					Enviar(Lector.Rows(J)("Mail"), EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPCC, EPPuerto)

				Else
					Dim Pformato As Byte()

					Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(CboFormatoCaso.EditValue, "ByteFormato")
					Dim Pstrem1 As New MemoryStream(Pformato)
					ReporteW.LoadLayout(Pstrem1)

					Strsql = LlenarFormato(PTercero)

					Informe.ImprimeDocumentoSinSubReporte(CboFormatoCaso.EditValue, Strsql, ReporteW, True, Cl_FuncionesBD.GetCorreoEnvio, 4, PTercero, TblProceso.TxtClave.Text)

				End If

			Next J
			Cl_Funciones.PararBarraProgreso()
		Else
			Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")

		End If



	End Sub
	Private Sub EnviarCorreosPorHora1()

		Dim Dt As DataTable = New DataTable()
		Dim EPCuenta As String = ""
		Dim EPDeDir As String = ""
		Dim EPDeNombre As String = ""
		Dim EPPwd As String = ""
		Dim EPSSL As Byte
		Dim EPHostEnvio As String = ""
		Dim EPCC As String = ""
		Dim EPPuerto As Integer


		Dt = Cl_FuncionesBD.GetParametrosCorreo(PProceso)
		If Dt.Rows.Count > 0 Then
			EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
			EPDeDir = Dt.Rows(0)("StrMailEnvio")
			EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
            EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
            EPDeDir = Dt.Rows(0)("StrMailEnvio")
            EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
            Try
                EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
            Catch ex As Exception
            End Try
            EPSSL = Dt.Rows(0)("BitSSlEnvio")
            Try
                EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
            Catch ex As Exception
                EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")
            End Try
            Try
				EPCC = Dt.Rows(0)("StrMailEnvioCCo")
			Catch ex As Exception
				EPCC = ""
			End Try

            EPPuerto = Dt.Rows(0)("IntPuertoEnvio")

            Dim Cmd1 As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Strsql = "Select StrIdMail as Mail" & vbCrLf
			Strsql += ",StrNombre as Nombre" & vbCrLf
			Strsql += ",StrTercero as Tercero" & vbCrLf
			Strsql += "From TblCorreosEnvio" & vbCrLf

			Cmd1 = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)

			Dim J As Integer
			J = 0
            'Cl_Funciones.IniciarBarrarProgreso("Enviando Correos Electrónicos", True, False)

            Dim Cantidad As Integer = 0
			Dim CantidadXHora1 As Integer = Me.TxtMailsPorHora.EditValue
			Dim Hora As Date
			Dim HoraAnt As Date
			Hora = Date.Now
			HoraAnt = Cl_FuncionesFecha.SumaFecha(Hora, DateInterval.Hour, 1)

			For J = 0 To Lector.Rows.Count - 1
				If Cantidad >= CantidadXHora1 Then

					Do Until Hora >= HoraAnt
						Hora = Date.Now
						Cl_VariablesGlobales.BarraProgresoMensaje2 = "Tiempo de espera "
					Loop
					HoraAnt = Cl_FuncionesFecha.SumaFecha(Hora, DateInterval.Hour, 1)
					Cantidad = 0


				End If

				PTercero = Lector.Rows(J)("Tercero")
				Enviar(Lector.Rows(J)("Mail"), EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPCC, EPPuerto)
				Cantidad = Cantidad + 1


			Next J
            'Cl_Funciones.PararBarraProgreso()


        Else
            'Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")

        End If

	End Sub
	Private Sub Enviar(ByVal PCuenta As String, ByVal EPCuenta As String, ByVal EPDeDir As String, ByVal EPDeNombre As String, ByVal EPPwd As String, ByVal EPSSL As Byte, ByVal EPHostEnvio As String, ByVal EPCC As String, ByVal EPPuerto As Integer)

		Dim Penvio As Integer
		Dim Dt As DataTable = New DataTable()
		Dim TxtHtml As Boolean = False
		If CboTipoEnvio.EditValue = "Html" Then
			TxtHtml = True
		End If

		Try


			With PCamposMail
				.Envio = Penvio
				.Asunto = TxtAsunto.Text
				'.Cuenta = TxtPara.Text
				.Cuenta = PCuenta
				.Tercero = PTercero
				.Cuerpo = TxtCuerpo.Text
				mail.enviar(PCamposMail, TxtHtml, False, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, TblCampania.TxtClave.Text, False)

			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub


	Private Sub HgiArchivo1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub

	Private Sub BtnAnexar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAnexar.Click
		Dim I As Integer
		Dim NumArAnt As Integer
		Dim NumAr As Integer
		Dim j As Integer
		Dim FDAbrir As New OpenFileDialog()
		'Dim StrArchivos As String = "Archivos de Csv (*.Csv)|*.Csv|Todos los archivos (*.*)|*.*"
		Dim StrArchivos As String = "Todos los archivos (*.*)|*.*|Archivos de Csv (*.Csv)|*.Csv"
		Dim ArchivoCsv() As String
		Try


			With FDAbrir
				'.InitialDirectory = Cl_VariablesGlobales.Ruta1
				'.DefaultExt = "*.Csv"
				.DefaultExt = "*.*"
				.Multiselect = True



				.FileName = ""
				.Filter = StrArchivos

				If .ShowDialog() = DialogResult.OK Then
					ArchivoCsv = .FileNames
					' Open the file and use the contents. 
					'System.Diagnostics.Process.Start(filename)
				Else
					Exit Sub
				End If
			End With

			'NumAr = UBound(ArchivoCsv)
			NumAr = ArchivoCsv.Length

			Try
				NumArAnt = PCamposMail.Adjunto.Length
			Catch ex As Exception
				NumArAnt = 0
			End Try

			I = NumArAnt + NumAr - 1
			ReDim Preserve PCamposMail.Adjunto(I)
			'ReDim Preserve PCamposMail.Adjunto(numarc)
			For j = NumArAnt To I
				PCamposMail.Adjunto(j) = ArchivoCsv(j - NumArAnt)
				'PCamposMail.Adjunto = ArchivoCsv
			Next




			TxtAnexos.Text = PCamposMail.Adjunto(0)
			For j = 1 To I
				TxtAnexos.Text = TxtAnexos.Text & "," & PCamposMail.Adjunto(j)
			Next

		Catch ex As Exception

		End Try

	End Sub


	Private Sub Seleccionar()

		Dim frm As New FrmSeleccionCorreos(Strsql, 0)
		'frm.LblTitulo.Text = PTitulo
		Dim resp As DialogResult = frm.ShowDialog

		If resp = DialogResult.OK Then
			Strsql = "Delete From TblCorreosEnvio" & vbCrLf
			Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Dim Msg As String
			Strsql = "select mail"
			Strsql += ",nombre"
			Strsql += ",Apellido"
			Strsql += ",Empresa" & vbCrLf
			Strsql += "From QryMail" & vbCrLf
			Strsql += "Where mail not Like '%@%'" & vbCrLf
			Strsql += "OR MAIL IS NULL" & vbCrLf

			Msg = "Los Siguientes Contactos Presentan una cuenta de correo mal Formada" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
			End If


			Strsql = "Insert into TblCorreosEnvio(StrIdMail,StrCampania, StrNombre,StrApellido,StrEmpresa,StrTercero)" & vbCrLf
			Strsql += "select left(mail,50)" & vbCrLf
			Strsql += ",'" & TblCampania.TxtClave.Text & "'" & vbCrLf
			Strsql += ",Min(left(nombre,50))" & vbCrLf
			Strsql += ",Min(left(Apellido,50))" & vbCrLf
			Strsql += ",Min(left(Empresa,50))" & vbCrLf
			Strsql += ",Min(left(Tercero,50))" & vbCrLf
			Strsql += "From QryMail" & vbCrLf
			Strsql += "Where mail Like '%@%'" & vbCrLf
			Strsql += "Group By  mail " & vbCrLf



			Cl_Funciones.EjecutaInstruccion(Strsql, 1)



			' TxtPara.Text = Strsql
		End If

	End Sub

	Private Sub CmdPara_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPara.Click
		Seleccionar()
		LeerEnvios(True)
	End Sub
	Public Sub LeerEnvios(ByVal Foco As Boolean)

		With RepEnvioCorreoEstado
			.DisplayMember = "Descripcion"
			.ValueMember = "Codigo"
			.DataSource = Cl_Funciones.GetDatosFijos("EnvioCorreoEstado")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try

		End With
		Try
			Strsql = "Select StrDetalle " & vbCrLf
			Strsql += "From TblCorreosCampanias" & vbCrLf
			Strsql += "where StrIdCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			TxtCuerpo.Text = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			TxtCuerpo.Text = ""
		End Try




		Try
			Strsql = "Select StrAsunto " & vbCrLf
			Strsql += "From TblCorreosCampanias" & vbCrLf
			Strsql += "where StrIdCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			TxtAsunto.Text = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			TxtAsunto.Text = ""
		End Try


		Try

			Strsql = "Select StrIdMail as Mail" & vbCrLf
			Strsql += ", StrCampania" & vbCrLf
			Strsql += ",StrTercero as CodTercero" & vbCrLf
			Strsql += ",StrNombre as Nombre" & vbCrLf
			Strsql += ",StrApellido as Apellido" & vbCrLf
			Strsql += ",StrEmpresa as Tercero" & vbCrLf
			Strsql += ",IntResultado as Resultado" & vbCrLf
			Strsql += ",StrResultado as DesResultado" & vbCrLf
			Strsql += ",DatFecha as FechaEnvio" & vbCrLf
			Strsql += ",StrIdServidor as IdServidor" & vbCrLf
			Strsql += "From TblCorreosEnvio" & vbCrLf
			Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			Strsql += "Order by StrIdMail" & vbCrLf
			DgrEnvios.DataSource = cmdEnvios.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			'cmd.ds.Tables("TB1").Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
			'cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
			'cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
			'cmd.ds.Tables("TB1").Columns("Banco").DefaultValue = Banco.TxtClave.Text
			With DgrEnvios.GridView1

				.Columns("CodTercero").Visible = False
				.Columns("StrCampania").Visible = False
				.Columns("IdServidor").Visible = False
				.Columns("Resultado").ColumnEdit = RepEnvioCorreoEstado
				.Columns("Mail").Width = 150
				.Columns("Nombre").Width = 150
				.Columns("Tercero").Width = 150
				'DgrEnvios.AltoAnchoGrid(650, 650, 9)

			End With



			If Foco = True Then
				DgrEnvios.Focus()
			End If



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub
	Public Sub LeerBloqueados(ByVal Foco As Boolean)
		Try

			Strsql = "Select StrTercero as Tercero" & vbCrLf
			Strsql += ",StrMail as Mail" & vbCrLf
			Strsql += ",IntTipo as Tipo" & vbCrLf
			Strsql += ",DatFecha as Fecha" & vbCrLf
			Strsql += ",StrDescripcion as Descripcion" & vbCrLf
			Strsql += "From TblCorreosBloqueados" & vbCrLf
			Strsql += "Order by StrMail" & vbCrLf
			DgrBloqueados.DataSource = cmdBloqueados.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			'cmd.ds.Tables("TB1").Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
			'cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
			'cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
			'cmd.ds.Tables("TB1").Columns("Banco").DefaultValue = Banco.TxtClave.Text
			With DgrBloqueados.GridView1

				'.Columns("Id").Visible = False

				DgrBloqueados.Formatogrid(False)
				'.Columns("Mail").MaxWidth = 800
				.Columns("Tercero").Tag = "TblTerceros"
				.BestFitColumns()
				'.Columns("Entidad").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEntidades", 2)






				DgrBloqueados.AltoAnchoGrid(510, 511, 15)
				'DgrDetalle.PonerTotalGrid("Valor", 1)

			End With


			If Foco = True Then
				DgrBloqueados.Focus()
			End If



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	Private Sub DgrDetalle_Guardar(ByVal sender As Object)
		cmdEnvios.GrabarGrid()
	End Sub
	Private Sub DgrBloqueados_Guardar(ByVal sender As Object) Handles DgrBloqueados.Guardar
		cmdBloqueados.GrabarGrid()
	End Sub

	Private Sub TxtCuerpo_EditValueChanged(sender As Object, e As EventArgs)

	End Sub

	Private Sub CmdCargar_Click(sender As Object, e As EventArgs) Handles CmdCargar.Click
        Funciones.LeerDeExcel("TblCorreosBloqueados", 0, 0, 0, True)
        Strsql = "update TblCorreosBloqueados" & vbCrLf
		Strsql += "Set strtercero = stridtercero" & vbCrLf
		Strsql += "From TblCorreosBloqueados" & vbCrLf
		Strsql += "inner join TblTerceros On TblCorreosBloqueados.strmail = TblTerceros.StrMail" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Strsql = "update TblCorreosBloqueados" & vbCrLf
		Strsql += "Set TblCorreosBloqueados.strtercero = TblContactos.StrTercero" & vbCrLf
		Strsql += "From TblCorreosBloqueados" & vbCrLf
		Strsql += "inner join TblContactos On TblCorreosBloqueados.strmail = TblContactos.StrMail" & vbCrLf
		Strsql += "where TblCorreosBloqueados.StrTercero = '0'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		LeerBloqueados(True)
	End Sub

	Private Sub TblPpal_TeclaEnter(Sender As Object) Handles TblCampania.TeclaEnter

		LeerEnvios(True)
		WebBrowserEmail.DocumentText = TxtCuerpo.Text
	End Sub
	Private Sub VerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerToolStripMenuItem.Click
		Dim StriDServidor As String = ""
		Dim EPHostEnvio As String = ""
		Dim EPCuenta As String = ""
		Dim Msg As String = ""
		Dim Dt As DataTable = New DataTable()
		Dim MensajeEstado As MensajeResumen
		Dim EstadoMensajeSeguimiento As List(Of MensajeSeguimiento)
		Dim registro As Integer
		'se consulta los parametros del correo suministrados por hgi
		Dt = Cl_FuncionesBD.GetParametrosCorreoHGI()
		'se valida si hay registros
		If Dt.Rows.Count > 0 Then
			EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
			EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
		Else
			Cl_FuncionesForms.MensajeInforma("No se encuentró ninguna cuenta configurada")
		End If

		If DgrEnvios.Focused = True Then
			With DgrEnvios.GridView1
				Try
					StriDServidor = CType(.GetRowCellValue(.FocusedRowHandle, "IdServidor"), String)
				Catch ex As Exception
					Cl_FuncionesForms.MensajeInforma("No se tiene el Id del Email para la consulta")
				End Try

			End With
		End If
		If StriDServidor = "" Then
			Cl_FuncionesForms.MensajeInforma("No se tiene el Id del Email para la consulta")
			Exit Sub
		End If
		MensajeEstado = Ctl_CloudMensajeria.Obtener(EPHostEnvio, EPCuenta, Cl_VariablesGlobales.IdNitEmpresa, StriDServidor)
		EstadoMensajeSeguimiento = MensajeEstado.Seguimiento
		registro = EstadoMensajeSeguimiento.Count - 1
		Msg = "Estado del mensaje: " & EstadoMensajeSeguimiento(registro).TipoEvento & vbCrLf
		Msg += "Fecha: " & Convert.ToString(EstadoMensajeSeguimiento(registro).FechaEvento)

		Cl_FuncionesForms.MensajeInforma(Msg)
	End Sub

	Public Sub GetCboTipoFormato()
		SQL = Cl_FuncionesBD.GetFormato(19)
		With CboFormatoCaso
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo19.SelectSql(SQL)
		End With
	End Sub

	Private Sub CboTipoEnvio_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoEnvio.EditValueChanged
		If CboTipoEnvio.EditValue = "Html" Then
			WebBrowserEmail.Visible = True
			WebBrowserEmail.DocumentText = TxtCuerpo.Text
		Else
			WebBrowserEmail.Visible = False
			TxtCuerpo.Visible = True
			TxtCuerpo.Enabled = True
		End If
	End Sub

	Public Shared Function LlenarFormato(ByVal PTercero As String)
		Dim Strsql As String = ""
		Dim StrCondicion As String = ""
		Try


			StrCondicion += "Where TblTerceros.StrIdTercero = '" & PTercero & "'" & vbCrLf
			StrCondicion += "And year(TblReferenciasTercero.DatFechaF) =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And Month (TblReferenciasTercero.DatFechaF) =" & 12 & vbCrLf
			StrCondicion += "And TblReferenciasTercero.StrReferencia <" & 5 & vbCrLf
			StrCondicion += "And TblReferenciasTercero.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Strsql = "Select TblTerceros.StrIdTercero as TerceroCodigo" & vbCrLf
			Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
			Strsql += ",TblReferenciasTercero.StrReferencia as ReferenciaCodigo" & vbCrLf
			Strsql += ",TblReferencias.StrDescripcion as ReferenciaNombre" & vbCrLf
			Strsql += ",TblReferenciasTercero.DatFechaI as FechaIni" & vbCrLf
			Strsql += ",TblReferenciasTercero.DatFechaF as FechaFin" & vbCrLf
			Strsql += ",TblReferenciasTercero.IntRenovacion as Renovacion" & vbCrLf

			Strsql += "FROM TblTerceros" & vbCrLf
			Strsql += "INNER JOIN  TblReferenciasTercero ON TblTerceros.StrIdTercero = TblReferenciasTercero.StrTercero" & vbCrLf
			Strsql += "INNER JOIN     TblReferencias on TblReferenciasTercero.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf


			Strsql += StrCondicion & vbCrLf
			Return Strsql



		Catch ex As Exception
			Return ""
		End Try
	End Function

    Private Sub BtnCargar_Click(sender As Object, e As EventArgs) Handles BtnCargar.Click
        Try

            'se elinima la lista de destinatarios actual
            Strsql = "Delete From TblCorreosEnvio" & vbCrLf
            Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Funciones.LeerDeExcel("TblCorreosEnvio", 0, 0, 0, True)
            LeerEnvios(vbFalse)
        Catch ex As Exception

        End Try

    End Sub
End Class