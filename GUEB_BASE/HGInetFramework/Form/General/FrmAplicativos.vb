Imports FworkHgi
Imports System.Array
Imports System.IO
Imports DevExpress.XtraGrid.Views.Base
Imports HgiLibrerias
Imports HGInetFeAPI
Imports ConexionDatosHGInet
Imports System.Linq
Imports HGInetFormularios
Imports LibreriaGlobalHGInet.Peticiones

Public Class FrmAplicativos
	Dim Strsql As String
	Dim Strsql2 As String
	Dim Strsql3 As String
	Dim CmdAplicativos As Cl_EjecutarSQL
	Dim Cmd2 As Cl_EjecutarSQL
	Dim CmdServidores As Cl_EjecutarSQL
	'Dim editar, ingresar, eliminar, anular, imprimir, gestionar As Boolean
	Public loockAplicativo As New FworkHgi.HgiLoockup
	Public loockReferencia As New FworkHgi.HgiLoockup
	Public loockEdicion As New FworkHgi.HgiLoockup
	Public SumaNroConeciones As Integer
	Public PIN As String
	Public NombreAplicativo As String
	Public NombreEdicion As String
	Public Shared DatosLicApl As New Cl_VariablesGlobales.LicenciaHgiNet
	Public referencia_aplicativo As String

	Private Sub FrmAplicativos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		CmdAplicativos = New Cl_EjecutarSQL
		Cmd2 = New Cl_EjecutarSQL
		CmdServidores = New Cl_EjecutarSQL
		SetPermisosGrid()
		loockAplicativo = Cl_Funciones.GetHgiLookup("TblAplicativos", 2)
		loockReferencia = Cl_Funciones.GetHgiLookup("TblReferencias", 2)
		loockEdicion = Cl_Funciones.GetHgiLookup("TblEdiciones", 2)
		With CboOpcion
			.Properties.Items.Clear()
			.Properties.Items.Add("Todas")
			.Properties.Items.Add("Factura")
			.Properties.Items.Add("Nómina")
		End With
		CboOpcion.Text = "Todas"
	End Sub

	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	''' <summary>
	''' Get Aplicativos
	''' </summary>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub GetAplicativos(ByVal Foco As Boolean)
		Try

			Strsql = "Select IntEmpresa as Empresa " & vbCrLf
			Strsql += ",IntIdAplicativo " & vbCrLf
			Strsql += ",StrCod as Codigo" & vbCrLf
			Strsql += ",StrTercero as Tercero" & vbCrLf
			Strsql += ",IntAplicativo as Aplicativo" & vbCrLf
			Strsql += ",StrReferencia as Referencia" & vbCrLf
			Strsql += ",IntEdicion as Edicion" & vbCrLf
			Strsql += ",IntTipo as Tipo" & vbCrLf
			Strsql += ",IntNroCompanias as Companias" & vbCrLf
			Strsql += ",IntNroEmpresas as Empresas" & vbCrLf
			Strsql += ",IntNroEstaciones as Estaciones" & vbCrLf
			Strsql += ",IntNroAccesos as Accesos" & vbCrLf
			Strsql += ",DatFecha as FechaRegistro" & vbCrLf
			Strsql += ",IntEstacionesComprados as EstComprados" & vbCrLf
			Strsql += ",IntEstado as Estado" & vbCrLf
			Strsql += ",StrObservaciones as Observaciones" & vbCrLf
			Strsql += ",DatFechaFin as FechaRetiro" & vbCrLf
			Strsql += ",IntEtapa as Sesion" & vbCrLf
			Strsql += ",StrIp as Ip" & vbCrLf
			Strsql += ",StrSerial as Serial" & vbCrLf
			Strsql += ",StrObservacionVerificacion as Verificacion" & vbCrLf
			Strsql += ",DatFechaAct as FechaVerificacion" & vbCrLf
			'Strsql += ",StrTerceroDp as DP" & vbCrLf
			'Strsql += ",StrTerceroDpS as DPS" & vbCrLf
			'Strsql += ",StrDp as NDP" & vbCrLf
			'Strsql += ",StrDps as NDPS" & vbCrLf
			Strsql += "From TblAplicativos " & vbCrLf
			Strsql += "Where StrTercero= '" & Tercero.TxtClave.Text & "'" & vbCrLf
			Strsql += "Order by IntAplicativo"
			HgiGridAplicativos.DataSource = CmdAplicativos.SelectSqlDataSet(Strsql, "TB1").Tables(0)

			CmdAplicativos.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CmdAplicativos.ds.Tables(0).Columns("Tercero").DefaultValue = Tercero.TxtClave.Text

			With HgiGridAplicativos.GridView1
				.Columns("Verificacion").OptionsColumn.ReadOnly = True
				.Columns("FechaVerificacion").OptionsColumn.ReadOnly = True
				.Columns("FechaVerificacion").Visible = False
				.Columns("IntIdAplicativo").Visible = False
				.Columns("Empresa").Visible = False
				.Columns("Tercero").Visible = False
				.Columns("Aplicativo").ColumnEdit = loockAplicativo
				.Columns("Referencia").ColumnEdit = loockReferencia
				.Columns("Referencia").Tag = "TblReferencias"
				'loockAplicativo.View.Columns("Valor").Visible = False
				.Columns("Edicion").ColumnEdit = loockEdicion
				.Columns("Observaciones").ColumnEdit = RepositoryItemMemoExEdit1
				'loockEdicion.View.Columns("Valor").Visible = False
				'HgiGridAplicativos.GridView1.BestFitColumns()
				'.Columns("Codigo").Width = 50
				'.Columns("Aplicativo").Width = 100
				'.Columns("Edicion").Width = 100
				'.Columns("Tipo").Width = 40
				'.Columns("Companias").Width = 60
				'.Columns("Empresas").Width = 60
				'.Columns("Estaciones").Width = 60
				'.Columns("Accesos").Width = 50
				'.Columns("FechaRegistro").Width = 80
				'.Columns("EstComprados").Width = 80
				'.Columns("Estado").Width = 50
				'.Columns("Sesion").Width = 40
				.BestFitColumns()
			End With



			'HgiGridAplicativos.GridView1.Columns("DP").Tag = "TblTerceros"
			'HgiGridAplicativos.GridView1.Columns("DPS").Tag = "TblTerceros"

			If Foco = True Then
				HgiGridAplicativos.GridView1.FocusedColumn = HgiGridAplicativos.GridView1.Columns("Codigo")
				If CmdAplicativos.ds.Tables(0).Rows.Count > 0 Then
					HgiGridAplicativos.GridView1.MoveLast()
				End If
				HgiGridAplicativos.Focus()
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Get Estaciones
	''' </summary>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub GetEstaciones(ByVal Foco As Boolean)
		Dim idaplicativo As Object

		idaplicativo = HgiGridAplicativos.GridView1.GetRowCellValue(HgiGridAplicativos.GridView1.FocusedRowHandle, "IntIdAplicativo")

		Try
			If Not IsDBNull(idaplicativo) And IsNumeric(idaplicativo) Then
				Strsql2 = "Select IntIdEstacion as IdEstacion" & vbCrLf
				Strsql2 += ",IntIdAplicativo as AplicativoEst" & vbCrLf
				Strsql2 += ",StrNombre as Nombre" & vbCrLf
				Strsql2 += ",StrPIN as PIN" & vbCrLf
				Strsql2 += ",DatFecha as FechaRegistro" & vbCrLf
				Strsql2 += ",IntEstado as Estado" & vbCrLf
				Strsql2 += ",IntAccesos as Accesos" & vbCrLf
				Strsql2 += ",StrObservacionVerificacion as Verificacion" & vbCrLf
				Strsql2 += ",DatFechaAct as FechaVerificacion" & vbCrLf
				Strsql2 += "From TblEstacionesLic" & vbCrLf
				Strsql2 += "Where IntIdAplicativo =" & idaplicativo & vbCrLf
				Strsql2 += "Order by IntIdEstacion"

				HgiGridEstaciones.DataSource = Cmd2.SelectSqlDataSet(Strsql2, "TB1").Tables(0)
				Cmd2.ds.Tables(0).Columns("AplicativoEst").DefaultValue = idaplicativo
				With HgiGridEstaciones.GridView1
					.Columns("IdEstacion").Visible = False
					.Columns("AplicativoEst").Visible = False
					.Columns("AplicativoEst").ColumnEdit = RepositoryItemTextEdit1
					.Columns("Verificacion").OptionsColumn.ReadOnly = True
					.Columns("FechaVerificacion").OptionsColumn.ReadOnly = True
					.Columns("FechaVerificacion").Visible = False
					.BestFitColumns()
				End With



				Try


					'Variables de trabajo


					With HgiGridEstaciones.GridView1
						PIN = .GetRowCellValue(.FocusedRowHandle, "PIN")
					End With

					HgiTextPIN.Visible = False
					LabelSerial.Visible = False
				Catch ex As Exception

				End Try

				'Validar estaciones
				ValidarEstaciones()

				If Foco = True Then
					HgiGridEstaciones.GridView1.FocusedColumn = HgiGridEstaciones.GridView1.Columns("Nombre")
					If Cmd2.ds.Tables(0).Rows.Count > 0 Then
						HgiGridEstaciones.GridView1.MoveLast()
					End If
					HgiGridEstaciones.Focus()
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' recupera los servidores registardos
	''' </summary>
	''' <param name="Foco"></param>
	Public Sub GetServidores(ByVal Foco As Boolean)
		Dim Codigo As Object

		Codigo = HgiGridAplicativos.GridView1.GetRowCellValue(HgiGridAplicativos.GridView1.FocusedRowHandle, "Codigo")
		If Codigo = "" Then
			Codigo = 1
		End If
		Try


			Strsql3 = "Select StrCodigoLicencia as Codigo" & vbCrLf
			Strsql3 += ",StrIdCompania as Compañia" & vbCrLf
			Strsql3 += ",StrTercero as Tercero" & vbCrLf
			Strsql3 += ",DatFecha as FechaRegistro" & vbCrLf
			Strsql3 += ",StrServidor as Servidor" & vbCrLf
			Strsql3 += ",StrBaseDatos as BaseDatos" & vbCrLf
			Strsql3 += ",IntEmpresaEcommerce as EmpresaEcommerce " & vbCrLf
			Strsql3 += ",IntEstado as Estado" & vbCrLf
			Strsql3 += ",StrDescripcion as Descripcion" & vbCrLf
			Strsql3 += ",StrClaveBd as ClaveBd" & vbCrLf
			Strsql3 += ",StrUsuarioBd as UsuarioBd" & vbCrLf
			Strsql3 += "From TblAplicativosServidores" & vbCrLf
			Strsql3 += "Where StrCodigoLicencia =" & Codigo & vbCrLf
			Strsql3 += "And strtercero= '" & Tercero.TxtClave.Text & "'" & vbCrLf

			HgiGridServidores.DataSource = CmdServidores.SelectSqlDataSet(Strsql3, "TB1").Tables(0)
			CmdServidores.ds.Tables(0).Columns("Codigo").DefaultValue = Codigo
			CmdServidores.ds.Tables(0).Columns("Tercero").DefaultValue = Tercero.TxtClave.Text
			With HgiGridServidores.GridView1
				.Columns("Codigo").Visible = False
				.Columns("Tercero").Visible = False

				.BestFitColumns()
			End With

			'HgiGridServidores.GridView1.CalcColumnBestWidth(HgiGridServidores.GridView1.Columns("Servidor"))


			If Foco = True Then
				HgiGridServidores.GridView1.FocusedColumn = HgiGridServidores.GridView1.Columns("Estado")
				HgiGridServidores.Focus()
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	'Valida el número de estaciones
	Public Sub ValidarEstaciones()
		SumaNroConeciones = Cmd2.ds.Tables(0).Rows.Count
		'Validar que no pueda Ingresar mas si ya estan llenas las estaciones
		If SumaNroConeciones < DatosLicApl.Estaciones Then
			HgiGridEstaciones.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom
		Else
			HgiGridEstaciones.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
		End If
	End Sub

	Private Sub HgiGridAplicativos_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGridAplicativos.CambiaFila
		Dim idapli As Integer
		Try
			If CmdAplicativos.ds.HasChanges Then
				With HgiGridAplicativos.GridView1
					idapli = .GetRowCellValue(.FocusedRowHandle, "IntIdAplicativo")

					Try

						'Si es happgi, debe ir a crear la app en el iis del servidor de happgi y debe limpiar el json de la licencia
						If referencia_aplicativo = "23" Then
							Dim Nit As String
							Nit = Tercero.TxtClave.Text
							Dim StrUrlRutaCloudServices = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")
							'se hace validacion para que despues de  consultar la ruta en el caso que este en blanco o en la base de datos no este el campo se asigna por defecto 
							Select Case StrUrlRutaCloudServices
								Case "", "Error"
									StrUrlRutaCloudServices = "https://cloudservices.hginet.co/"
							End Select
							'Se consultar la url del IIS de Happgi
							Dim Consulta As New ClienteRest(Of String)(String.Format("{0}api/ObtenerUrl?ambiente={1}&version={2}", StrUrlRutaCloudServices, 6, 1), 1, "")
							Dim Datos = Consulta.GET()
							Dim url_happgi As String
							If Consulta.CodHttp = 500 Then
								url_happgi = ""
							Else
								url_happgi = Datos
							End If
							If url_happgi <> "" Then
								'Se crea app de happgi
								Dim srvhappgi As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of String)(String.Format("{0}api/CrearAplicacionWeb?tercero={1}&clave=lopicoco89", url_happgi, Nit), 1, "")
								srvhappgi.POST("")
							End If
						End If
					Catch ex As Exception

					End Try
				End With
				CmdAplicativos.ActualizarDatosDataSet2("TB1")
			End If

		Catch ex As Exception
			idapli = ConsecutivoAplicativos()
			With HgiGridAplicativos.GridView1
				.SetRowCellValue(.FocusedRowHandle, "IntIdAplicativo", idapli)
			End With
			CmdAplicativos.ActualizarDatosDataSet2("TB1")
		End Try
		AsignarDatosLicencia()

		GetEstaciones(True)
		GetServidores(False)
	End Sub

	Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles Tercero.TeclaEnter
		GetAplicativos(True)
	End Sub

	''' <summary>
	''' Permisos sobre las Opciones
	''' </summary>
	''' <remarks></remarks>
	Private Sub SetPermisosGrid()
		Dim DtPermisos As New DataTable
		Dim i, n As Integer
		Dim editar, ingresar, eliminar, anular, imprimir, gestionar As Boolean
		DtPermisos = Cl_Versiones.OpcionesxForm("10691")
		n = DtPermisos.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				editar = DtPermisos.Rows(i).Item("Editar")
				ingresar = DtPermisos.Rows(i).Item("ingresar")
				eliminar = DtPermisos.Rows(i).Item("Eliminar")
				anular = DtPermisos.Rows(i).Item("Anular")
				imprimir = DtPermisos.Rows(i).Item("imprimir")
				gestionar = DtPermisos.Rows(i).Item("Gestion")


				HgiGridAplicativos.SoloLectura = True
				HgiGridAplicativos.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
				HgiGridAplicativos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
				HgiGridEstaciones.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
				HgiGridEstaciones.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False

				If editar Then

					HgiGridAplicativos.SoloLectura = True
					HgiGridEstaciones.SoloLectura = False
					HgiGridAplicativos.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
					HgiGridAplicativos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
					HgiGridEstaciones.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True
					HgiGridEstaciones.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
				End If

				If eliminar Then
					HgiGridAplicativos.SoloLectura = True
					HgiGridEstaciones.SoloLectura = False
					HgiGridAplicativos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
					HgiGridEstaciones.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
				End If


				If gestionar Then
					HgiGridAplicativos.SoloLectura = False
					HgiGridEstaciones.SoloLectura = False
					HgiGridAplicativos.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True
					HgiGridAplicativos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
					HgiGridEstaciones.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True
					HgiGridEstaciones.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
					Exit For
				End If
			Next
		End If
	End Sub

	Private Sub HgiGridEstaciones_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles HgiGridEstaciones.CambiaColumna
		Try
			Dim idEstacion As Integer
			Try
				If Cmd2.ds.HasChanges Then
					With HgiGridEstaciones.GridView1
						idEstacion = .GetRowCellValue(.FocusedRowHandle, "IdEstacion")
					End With
					Cmd2.ActualizarDatosDataSet2("TB1")
				End If

			Catch ex As Exception
				idEstacion = ConsecutivoEstaciones()
				With HgiGridEstaciones.GridView1
					.SetRowCellValue(.FocusedRowHandle, "IdEstacion", idEstacion)
				End With
				Cmd2.ActualizarDatosDataSet2("TB1")

				'Validar estaciones
				ValidarEstaciones()
			End Try

			HgiTextPIN.Visible = False
			LabelSerial.Visible = False
			With HgiGridEstaciones.GridView1
				PIN = .GetRowCellValue(.FocusedRowHandle, "PIN")
			End With


		Catch ex As Exception

		End Try
	End Sub

	Private Sub HgiGridEstaciones_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGridEstaciones.CambiaFila
		Try
			Dim idEstacion As Integer
			Try
				If Cmd2.ds.HasChanges Then
					With HgiGridEstaciones.GridView1
						idEstacion = .GetRowCellValue(.FocusedRowHandle, "IdEstacion")
					End With
					Cmd2.ActualizarDatosDataSet2("TB1")
				End If

			Catch ex As Exception
				idEstacion = ConsecutivoEstaciones()
				With HgiGridEstaciones.GridView1
					.SetRowCellValue(.FocusedRowHandle, "IdEstacion", idEstacion)
				End With
				Cmd2.ActualizarDatosDataSet2("TB1")
				'Validar estaciones
				ValidarEstaciones()
			End Try

			HgiTextPIN.Visible = False
			LabelSerial.Visible = False
			With HgiGridEstaciones.GridView1
				PIN = .GetRowCellValue(.FocusedRowHandle, "PIN")
			End With
		Catch ex As Exception
		End Try
	End Sub

	Private Sub HgiBTnGeneraSerial_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBTnGeneraSerial.Click

		Try
			Cmd2.GrabarGrid()
			If DatosLicApl.Estado <> 1 Then
				Cl_FuncionesForms.MensajeAdvertencia("La Licencia no está activa")
				Exit Sub
			End If
			'serial = Cl_Versiones.SerialPrograma(CodLicencia, Nit, IdAplicativo, IdEdicion, NroCompanias, NroEmpresas, NroEstaciones, NroConexiones)
			HgiTextPIN.Visible = True
			LabelSerial.Visible = True
			'HgiTextPIN.Text = Cl_Versiones.SerialEstacion(PIN)
			With DatosLicApl
				HgiTextPIN.Text = Cl_Versiones.SerialEstacion(PIN, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub HgiBtnGeneraLicencia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnGeneraLicencia.Click
		Try


			AsignarDatosLicencia()


			If ValidacionLicenas() = False Then
				Exit Sub
			End If


			Dim sql As String
			Dim serial As String = ""
			With DatosLicApl
				serial = Cl_Seguridad.SerialPrograma(.Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
				With HgiGridAplicativos.GridView1
					.SetRowCellValue(.FocusedRowHandle, "Serial", serial)


				End With


				sql = "Select StrIdTercero as Nit" & vbCrLf
				sql += ",StrNombre as Nombre" & vbCrLf
				sql += ",StrDireccion as Direccion" & vbCrLf
				sql += ",StrTelefono as Telefono" & vbCrLf
				sql += ",'" & .Licencia & "' as Codigo" & vbCrLf
				sql += ",'" & NombreAplicativo & "' as Aplicativo" & vbCrLf
				sql += ",'" & NombreEdicion & "' as Edicion" & vbCrLf
				sql += ",'" & .FechaRegistro & "' as FechaRegistro" & vbCrLf
				sql += ",'" & NombreAplicativo & "' as Aplicativo" & vbCrLf
				sql += ",'" & .Companias & "' as NroCompanias" & vbCrLf
				sql += ",'" & .Empresas & "' as NroEmpresas" & vbCrLf
				sql += ",'" & .Estaciones & "' as NroEstaciones" & vbCrLf
				sql += ",'" & .Accesos & "'-1 as NroConexiones" & vbCrLf
				sql += ",'" & Mid(serial, 1, 5) & "' as Serie1" & vbCrLf
				sql += ",'" & Mid(serial, 6, 5) & "' as Serie2" & vbCrLf
				sql += ",'" & Mid(serial, 11, 5) & "' as Serie3" & vbCrLf
				sql += ",'" & Mid(serial, 16, 5) & "' as Serie4" & vbCrLf
				sql += ",'" & Mid(serial, 21, 5) & "' as Serie5" & vbCrLf
				sql += "From TblTerceros Where StrIdTercero='" & Tercero.TxtClave.Text & "'" & vbCrLf
			End With
			Dim cmd3 As New Cl_EjecutarSQL
			Dim ControlInf As New Cl_Informes(Me)
			Dim Inf As New InformeLicencia

			Select Case DatosLicApl.Aplicativo
				Case 1
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGIlicenciaAdmin
				Case 2
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGIlicenciaContable
				Case 3
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGIlicenciaNomina
				Case 4
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGIlicenciaPOS
				Case 10
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGILicenciaMovil
				Case 11
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGILicenciaSerweb
				Case 12
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.HGILicenciaSmart
				Case 23
					Inf.ImagenFondo.Image = FworkHgi.My.Resources.Licenciashappgi
				Case Else
					Inf.ImagenFondo.Image = Nothing
			End Select

			Inf.DataSource = cmd3.SelectSql(sql)
			ControlInf.Inf = Inf
			Cl_Funciones.IniciarBarrarProgreso("... Generando Licencia ...", True, False)
			ControlInf.MostrarInformeSimple()
			Cl_Funciones.PararBarraProgreso()

			'Actualiza serial en bd despues de generar la licencia
			Dim StrSql As String = String.Empty
			Dim idapli As Integer

			With HgiGridAplicativos.GridView1
				idapli = .GetRowCellValue(.FocusedRowHandle, "IntIdAplicativo")
			End With

			StrSql = "Update TblAplicativos" & vbCrLf
			StrSql += "Set StrSerial ='" & serial & "'" & vbCrLf
			StrSql += "From TblAplicativos" & vbCrLf
			StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And StrTercero ='" & DatosLicApl.Identificacion & "'" & vbCrLf
			StrSql += "And IntIdAplicativo =" & idapli & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Consecutivo del registro
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ConsecutivoAplicativos() As Integer
		Dim cmdc As New Cl_EjecutarSQL
		Dim sql As String
		Dim dt As DataTable
		Dim idReg As Integer
		sql = "Select Max(IntIdAplicativo) as conse From TblAplicativos"
		dt = cmdc.SelectSql(sql)
		If dt.Rows.Count > 0 Then
			If IsNumeric(dt.Rows(0)(0)) Then
				idReg = CInt((dt.Rows(0)(0))) + 1
			Else
				idReg = 1
			End If
		Else
			idReg = 1
		End If
		Return idReg
	End Function

	''' <summary>
	''' Consecutivo del estaciones
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ConsecutivoEstaciones() As Integer
		Dim cmdc As New Cl_EjecutarSQL
		Dim sql As String
		Dim dt As DataTable
		Dim idReg As Integer
		sql = "Select Max(IntIdEstacion) as conse From TblEstacionesLic"
		dt = cmdc.SelectSql(sql)
		If dt.Rows.Count > 0 Then
			If IsNumeric(dt.Rows(0)(0)) Then
				idReg = CInt((dt.Rows(0)(0))) + 1
			Else
				idReg = 1
			End If
		Else
			idReg = 1
		End If
		Return idReg
	End Function
	Private Sub AsignarDatosLicencia()
		With HgiGridAplicativos.GridView1
			NombreAplicativo = .GetRowCellDisplayText(.FocusedRowHandle, "Aplicativo")
			NombreEdicion = .GetRowCellDisplayText(.FocusedRowHandle, "Edicion")
			DatosLicApl.Licencia = .GetRowCellValue(.FocusedRowHandle, "Codigo")
			DatosLicApl.Identificacion = .GetRowCellValue(.FocusedRowHandle, "Tercero")
			DatosLicApl.Aplicativo = .GetRowCellValue(.FocusedRowHandle, "Aplicativo")
			DatosLicApl.Edicion = .GetRowCellValue(.FocusedRowHandle, "Edicion")
			DatosLicApl.Companias = .GetRowCellValue(.FocusedRowHandle, "Companias")
			DatosLicApl.Empresas = .GetRowCellValue(.FocusedRowHandle, "Empresas")
			DatosLicApl.Estaciones = .GetRowCellValue(.FocusedRowHandle, "Estaciones")
			DatosLicApl.Accesos = .GetRowCellValue(.FocusedRowHandle, "Accesos")
			DatosLicApl.Estado = .GetRowCellValue(.FocusedRowHandle, "Estado")
			DatosLicApl.FechaRegistro = .GetRowCellValue(.FocusedRowHandle, "FechaRegistro")
			Try
				referencia_aplicativo = .GetRowCellValue(.FocusedRowHandle, "Referencia")
			Catch ex As Exception

			End Try
			Try
				DatosLicApl.SerialAplicacion = .GetRowCellValue(.FocusedRowHandle, "Serial")
			Catch ex As Exception
				DatosLicApl.SerialAplicacion = ""
			End Try

		End With
		'DatosLic = Cl_Versiones.DatosLicencia(CodCompania, IdAplicativo)


	End Sub


	Private Sub HgiGridAplicativos_Click(sender As Object, e As EventArgs) Handles HgiGridAplicativos.Click

	End Sub

	Private Sub Tercero_Load(sender As Object, e As EventArgs) Handles Tercero.Load

	End Sub
	'se valida si preciona F2 para grabar la grid
	Private Sub HgiGridEstaciones_KeyDown(sender As Object, e As KeyEventArgs) Handles HgiGridEstaciones.KeyDown
		If e.KeyCode = Keys.F2 Then
			Cmd2.GrabarGrid()
		End If
	End Sub

	Private Sub HgiGridServidores_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGridServidores.CambiaFila
		CmdServidores.GrabarGrid()
	End Sub

	Private Sub BtnSincronizar_Click(sender As Object, e As EventArgs) Handles BtnSincronizar.Click
		Try
			Dim TerceroCrearG As TblTerceros

			Dim ObjetoEmpresaNueva As ServicioEmpresas.Empresa = New ServicioEmpresas.Empresa()
			'se asignan los datos  para las validadciones
			AsignarDatosLicencia()
			'se hacen las validaciones de la licencia
			If ValidacionLicenas() = False Then
				Exit Sub
			End If
			'se valida si el aplicativo es factura electronica
			If DatosLicApl.Aplicativo = 13 Then
				'
				If DatosLicApl.SerialAplicacion = "" Then
					Cl_FuncionesForms.MensajeAdvertencia("Aún no se ha generado el serial para la licencia")
					Exit Sub
				End If

				Dim TerceroCrear As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", Tercero.TxtClave.Text)

				'convierte el DataTable al objeto
				TerceroCrearG = TerceroCrear.DataTableToList(Of TblTerceros)().FirstOrDefault()

				With ObjetoEmpresaNueva
					.EmailAcuse = TerceroCrearG.StrMail
					.EmailAdmin = TerceroCrearG.StrMail
					.EmailEnvio = TerceroCrearG.StrMail
					.EmailPagos = TerceroCrearG.StrMail
					.EmailRecepcion = TerceroCrearG.StrMail
					.EmailRecepcionDian = TerceroCrearG.StrMail
					'se valida que opcion se va a activar en plataforma
					Select Case CboOpcion.Text
						Case "Todas"
							.FacturaE = True
							.NominaE = True
						Case "Factura"
							.FacturaE = True
						Case "Nómina"
							.NominaE = True
					End Select
					.Identificacion = TerceroCrearG.StrIdTercero
					.IdentificacionDv = TerceroCrearG.IntDv
					.TipoIdentificacion = Cl_FuncionesBD.GetTipoDoc(TerceroCrearG.StrTipoId)
					.RazonSocial = TerceroCrearG.StrNombre
					.Telefono = TerceroCrearG.StrTelefono
					.Identificacion_EmpresaEmisor = "811021438"
					.idseguridad_EmpresaEmisor = "eb821fbe-02ba-4cfc-a7a9-248711513591"
					.ManejaAnexo = False
					.PinSoftware = DatosLicApl.SerialAplicacion

				End With

				'se optiene la ruta de habilitacion
				Dim RutaFeHabilitacion As String = Cl_Funciones.ObtenerUrlPS(2, 2)
				'se envia a crear el tercero en habilitacion
				If Ctl_Empresas.CrearEmpresa(RutaFeHabilitacion, ObjetoEmpresaNueva) Then
					'se optiene la ruta de habilitacion
					Dim RutaFerproduccion As String = Cl_Funciones.ObtenerUrlPS(2, 1)
					'se envia a crear el tercero en produccion
					If Ctl_Empresas.CrearEmpresa(RutaFerproduccion, ObjetoEmpresaNueva) Then
						Cl_FuncionesForms.MensajeInforma("Se realizó el proceso de sincronización correctamente")
					Else
						Cl_FuncionesForms.MensajeError("No se realizó el proceso de sinconización")
					End If
				Else
					Cl_FuncionesForms.MensajeError("No se realizó el proceso de sinconización")
				End If
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub
	Function ValidacionLicenas() As Boolean
		Try

			If Not DatosLicApl.Licencia <> 0 Then
				Cl_FuncionesForms.MensajeAdvertencia("El codigo de la licencia no puede estar vacio")
				Return False
			End If

			If Not NombreAplicativo <> "" Then
				Cl_FuncionesForms.MensajeAdvertencia("El aplicativo no puede estar vacio")
				Return False
			End If

			If Not NombreEdicion <> "" Then
				Cl_FuncionesForms.MensajeAdvertencia("La edicion no puede estar vacio")
				Return False
			End If

			If Not DatosLicApl.Identificacion <> "" Then
				Cl_FuncionesForms.MensajeAdvertencia("El Tercero no puede estar vacio")
				Return False
			End If

			If Not DatosLicApl.Estaciones > 0 Then
				Cl_FuncionesForms.MensajeAdvertencia("El Nro de estaciones debe ser >0")
				Return False
			End If

			If Not DatosLicApl.Accesos > 0 Then
				Cl_FuncionesForms.MensajeAdvertencia("El Nro de conexiones debe ser >0")
				Return False
			End If

			If DatosLicApl.Estado <> 1 Then
				Cl_FuncionesForms.MensajeAdvertencia("La Licencia no está activa")
				Return False
			End If

			Return True
		Catch ex As Exception

		End Try
	End Function

	Private Sub Tercero_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles Tercero.MostrarMaestro
		If e.KeyCode = Keys.F11 Then
			CL_FuncionesFormulario.TblTercero_MostrarMaestro(Tercero.TxtClave.Text)
		End If
	End Sub
End Class
