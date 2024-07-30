Imports FworkHgi
Imports HGInetControladores
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria

Public Class FrmEnvioSms
	Dim Strsql As String
	Dim PCamposMail As New Cl_VariablesGlobales.CamposMail
	Dim cmdEnvios As New Cl_EjecutarSQL
	Dim cmdBloqueados As New Cl_EjecutarSQL
	Public Funciones As New Cl_Funciones(Me)

	Dim PTercero As String
	Dim Pcelular As String
	Dim RepEnvioCorreoEstado As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit

	Private Sub FrmEnvioSMS_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		TblCampania.Focus()
		TblCampania.TxtClave.Text = "0"
		LeerEnvios(True)

		TxtCuerpo.Properties.MaxLength = 160
		Me.HgiTab1.SelectedTabPage = HgiTab1.TabPages(0)
	End Sub

	Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEnviar.Click
		EnviarSMS()
		LeerEnvios(True)

	End Sub
	Private Sub EnviarSMS()
		Dim Dt As DataTable = New DataTable()
		Dim Serial As String = ""
		Dim HostEnvio As String = ""
		Dim mensajesms As MensajeContenidoSms = New MensajeContenidoSms
		Dt = Cl_FuncionesBD.GetParametrosSMS()
		If Dt.Rows.Count > 0 Then
			Try
				Serial = Dt.Rows(0)("StrSerial")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvertencia("No se tiene configurado el serial para el envio de SMS")
				Exit Sub
			End Try
			Try
				HostEnvio = Dt.Rows(0)("StrHostEnvio")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvertencia("No se tiene configurado el Host para el envio de SMS")
				Exit Sub
			End Try



			Dim Cmd1 As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Strsql = "Select StrCelular as celular" & vbCrLf
			Strsql += ",StrNombre as Nombre" & vbCrLf
			Strsql += ",StrTercero as Tercero" & vbCrLf
			Strsql += "From TblSMSEnvio" & vbCrLf
			Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			'Strsql += "Where StrIdMail not in (Select Strmail From TblCorreosBloqueados)" & vbCrLf
			Strsql += "Order By StrCelular" & vbCrLf


			Cmd1 = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)

			Dim J As Integer
			J = 0
			Cl_Funciones.IniciarBarrarProgreso("Enviando mensaje Electrónicos", True, False)

			For J = 0 To Lector.Rows.Count - 1
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Enviando mensaje a " & Lector.Rows(J)("Nombre") & " mensaje" & J + 1 & " De " & Lector.Rows.Count & " Registros"
				PTercero = Lector.Rows(J)("Tercero")
				Pcelular = Lector.Rows(J)("celular")

				mensajesms.Contenido = TxtCuerpo.Text.Replace(vbCrLf, " ")
				mensajesms.Id = J
				mensajesms.NumerosCelulares = New List(Of String)
				mensajesms.NumerosCelulares.Add(Pcelular)
				Cl_Sms.enviarSMS(HostEnvio, Serial, Cl_VariablesGlobales.IdNitEmpresa, mensajesms, TblCampania.TxtClave.Text, PTercero)
			Next





			Cl_Funciones.PararBarraProgreso()

		Else
			Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")

		End If



	End Sub


	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub


	Private Sub HgiArchivo1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub


	Private Sub Seleccionar()

		Dim frm As New FrmSeleccionCorreos(Strsql, 1)
		'frm.LblTitulo.Text = PTitulo
		Dim resp As DialogResult = frm.ShowDialog

		If resp = DialogResult.OK Then
			Strsql = "Delete From TblSmsEnvio" & vbCrLf
			Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Dim Msg As String
			Strsql = "select Celular"
			Strsql += ",nombre"
			Strsql += ",Apellido"
			Strsql += ",Empresa" & vbCrLf
			Strsql += "From QryCelular" & vbCrLf
			Strsql += "Where ISNUMERIC(Celular) <> 1" & vbCrLf


			Msg = "Los Siguientes Contactos Presentan un numero de celular incorrecto" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
			End If


			Strsql = "Insert into TblSMSEnvio(StrCelular,StrCampania, StrNombre,StrApellido,StrEmpresa,StrTercero, IntResultado)" & vbCrLf
			Strsql += "select left(Celular,15)" & vbCrLf
			Strsql += ",'" & TblCampania.TxtClave.Text & "'" & vbCrLf
			Strsql += ",Min(left(nombre,50))" & vbCrLf
			Strsql += ",Min(left(Apellido,50))" & vbCrLf
			Strsql += ",Min(left(Empresa,50))" & vbCrLf
			Strsql += ",Min(left(Tercero,50))" & vbCrLf
			Strsql += ",3" & vbCrLf
			Strsql += "From QryCelular" & vbCrLf
			Strsql += "Where ISNUMERIC(Celular) <> 0" & vbCrLf
			Strsql += "Group By  celular " & vbCrLf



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
			.DataSource = Cl_Funciones.GetDatosFijos("EnvioSMSEstado")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try

		End With
		Try
			Strsql = "Select StrDetalle " & vbCrLf
			Strsql += "From TblSMSCampanias" & vbCrLf
			Strsql += "where StrIdCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			TxtCuerpo.Text = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			TxtCuerpo.Text = ""
		End Try


		Try

			Strsql = "Select StrCelular as Celular" & vbCrLf
			Strsql += ", StrCampania" & vbCrLf
			Strsql += ",StrTercero as CodTercero" & vbCrLf
			Strsql += ",StrNombre as Nombre" & vbCrLf
			Strsql += ",StrApellido as Apellido" & vbCrLf
			Strsql += ",StrEmpresa as Tercero" & vbCrLf
			Strsql += ",IntResultado as Resultado" & vbCrLf
			Strsql += ",DatFecha as FechaEnvio" & vbCrLf
			Strsql += ",StrIdServidor as IdServidor" & vbCrLf
			Strsql += "From TblSmsEnvio" & vbCrLf
			Strsql += "where StrCampania ='" & TblCampania.TxtClave.Text & "'" & vbCrLf
			Strsql += "Order by StrCelular" & vbCrLf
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
				.Columns("Celular").Width = 150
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


	Private Sub DgrDetalle_Guardar(ByVal sender As Object)
		cmdEnvios.GrabarGrid()
	End Sub
	Private Sub DgrBloqueados_Guardar(ByVal sender As Object)
		cmdBloqueados.GrabarGrid()
	End Sub

	Private Sub TxtCuerpo_EditValueChanged(sender As Object, e As EventArgs)

	End Sub

	Private Sub CmdCargar_Click(sender As Object, e As EventArgs)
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



	End Sub

	Private Sub TblPpal_TeclaEnter(Sender As Object) Handles TblCampania.TeclaEnter

		LeerEnvios(True)

	End Sub


End Class