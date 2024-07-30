Option Strict On
Option Explicit On
Imports FworkHgi
Imports HgiLibrerias
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports LibreriaGlobalHGInet

Public Class FrmUsuarios
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	Public MiFuncionesForms As New Cl_FuncionesForms(Me)
	Public CMD As Cl_EjecutarSQL
	Public CMDUsuarioTerceros As Cl_EjecutarSQL
	Public CMDUsuarioPerfil As Cl_EjecutarSQL
	Public CMDUsuarioMesa As Cl_EjecutarSQL
	Public CMDUsuarioTemporales As Cl_EjecutarSQL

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
	Dim RepositoryItemTextEdit3 As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
	Dim dtImagen As DataTable = New DataTable()
	Dim CmdImgEncabezado As Cl_EjecutarSQL

#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		PictureFoto.CmdVisualizarImagen.Visible = False
		'Activar opciones de barra
		TxtClave.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
		EnlazarDatos()
		RepositoryItemTextEdit3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		If (Cl_VariablesGlobales.IdAplicativo = 4) Then
			Tab.TabPages(4).PageVisible = True

			If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntTempxUsuario") Then
				Tab.TabPages(5).PageVisible = True
			End If
		End If
		TxtEmailRem.ReadOnly = True
		TxtNombreRem.ReadOnly = True
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Me.Text = "Maestro de Usuarios" & vbCrLf
		SQL = "SELECT StrIdUsuario as Codigo" & vbCrLf
		SQL += ",StrNombre as Nombre" & vbCrLf
		SQL += ",StrClave as Clave" & vbCrLf
		SQL += ",StrArea as Area" & vbCrLf
		SQL += ",StrVendedor as Vendedor" & vbCrLf
		SQL += ",ColorUsuario" & vbCrLf
		SQL += ",StrMail as Mail" & vbCrLf
		SQL += ",IntEstadoUsuario as Estado" & vbCrLf
		SQL += ",ExportarInformes as ExportarInformes" & vbCrLf
		SQL += ",OtrosUsuarios as OtrosUsuarios" & vbCrLf
		SQL += ",IntEnvioEmail as EnvioEmail" & vbCrLf
		SQL += ",StrEmailRemitente as EmailRemitente" & vbCrLf
		SQL += ",StrNombreRemitente as NombreRemitente" & vbCrLf
		SQL += ",IntProcesos as Procesos" & vbCrLf
		SQL += ",IntUsuarioExterno as UsuarioExterno" & vbCrLf
		SQL += ",StrImpresora as Impresora" & vbCrLf
		'SQL += ",ImgUsuario as Foto" & vbCrLf
		SQL += ",IntTiempo as Tiempo" & vbCrLf
		SQL += ",IntClick as Click" & vbCrLf


		SQL += "FROM TblUsuarios"
		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		'Enlace de datos
		HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
		HgiText2.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
		TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Clave", True))
		'PictureFoto.DataBindings.Add(New Binding("EditValue", LECTOR, "Foto", True))
		TblArea.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Area", True))
		TblVendedor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Vendedor", True))
		CboColorUsuario.DataBindings.Add(New Binding("EditValue", LECTOR, "ColorUsuario", True))
		TxtMail.DataBindings.Add(New Binding("EditValue", LECTOR, "Mail", True))
		TxtEmailRem.DataBindings.Add(New Binding("EditValue", LECTOR, "EmailRemitente", True))
		TxtNombreRem.DataBindings.Add(New Binding("EditValue", LECTOR, "NombreRemitente", True))
		ChkEstado1.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
		ChkExportarInformes.DataBindings.Add(New Binding("Checked", LECTOR, "ExportarInformes", True))
		ChkMuestraUsuarios.DataBindings.Add(New Binding("Checked", LECTOR, "OtrosUsuarios", True))
		ChkEnvioEmail.DataBindings.Add(New Binding("Checked", LECTOR, "EnvioEmail", True))
		ChkProcesos.DataBindings.Add(New Binding("Checked", LECTOR, "Procesos", True))
		CboTipoUsuario.DataBindings.Add(New Binding("EditValue", LECTOR, "UsuarioExterno", True))

		With CboTipoUsuario
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoUsuario")
			.Inicializa1()
		End With
		TxtImpresora.DataBindings.Add(New Binding("Text", LECTOR, "Impresora", True))
		TxtTiempo.DataBindings.Add(New Binding("Text", LECTOR, "Tiempo", True))
		TxtClick.DataBindings.Add(New Binding("Text", LECTOR, "Click", True))

		CMD.ds.Tables(0).Columns("Area").DefaultValue = 0
		CMD.ds.Tables(0).Columns("ColorUsuario").DefaultValue = -1
		CMD.ds.Tables(0).Columns("Estado").DefaultValue = 1
		CMD.ds.Tables(0).Columns("Vendedor").DefaultValue = 0
		CMD.ds.Tables(0).Columns("Clave").DefaultValue = Cl_SeguridadLocal.DesEncripta("")

		'Filtro por defecto del buscar
		Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

		'Enlazar grid
		HgiGrid1.DataSource = LECTOR
		HgiGrid1.GridView1.Columns("Clave").ColumnEdit = Me.RepositoryItemTextEdit1

		HgiNavegar1.frm = Me
		HgiNavegar1.AsignarForma()
		Cl_FuncionesForms.CentrarForma(Me)
		'
		FormatoGrid()
		'TxtClave.Text = Cl_FuncionesTexto.DesEncripta(HgiTextClaveR.Text)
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
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub
	Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText2.Validating
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
	End Sub
	Private Sub GetUsuarioTerceros()
		CMDUsuarioTerceros = New Cl_EjecutarSQL(1)
		Try
			If HgiText1.Text <> "" Then
				SQL = "SELECT " & vbCrLf
				SQL += "Usuario  as Usuario" & vbCrLf
				SQL += ",StrTercero  as Tercero" & vbCrLf


				SQL += " From tblUsuarioTerceros" & vbCrLf
				SQL += " WHERE Usuario ='" & HgiText1.Text & "'" & vbCrLf
				With DgrTerceros
					.MDefecto()
					.DataSource = Nothing
					.DataSource = CMDUsuarioTerceros.SelectSqlDataSet(SQL, "TB1").Tables(0)

					CMDUsuarioTerceros.ds.Tables(0).Columns("Usuario").DefaultValue = HgiText1.Text
					.GridView1.Columns("Usuario").Visible = False
					.GridView1.Columns("Tercero").Tag = "TblTerceros"
					.GridView1.Columns("Tercero").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTerceros", 2)
					.GridView1.Columns("Tercero").Caption = "Tercero"
					.GridView1.Columns("Tercero").Width = 400


				End With
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub


	Private Sub GetUsuarioPerfil()
		CMDUsuarioPerfil = New Cl_EjecutarSQL(1)
		Try
			If HgiText1.Text <> "" Then
				SQL = ""
				SQL += "Select TblUsuariosXPerfil.Usuario" & vbCrLf
				SQL += ",TblUsuariosXPerfil.Perfil" & vbCrLf
				SQL += "From TblUsuariosXPerfil" & vbCrLf
				SQL += " WHERE Usuario ='" & HgiText1.Text & "'" & vbCrLf
				With DgrUsuarioPerfil
					.MDefecto()
					.DataSource = Nothing
					.DataSource = CMDUsuarioPerfil.SelectSqlDataSet(SQL, "TB1").Tables(0)

					CMDUsuarioPerfil.ds.Tables(0).Columns("Usuario").DefaultValue = HgiText1.Text
					.GridView1.Columns("Usuario").Visible = False

					.GridView1.Columns("Perfil").Tag = "TblPerfiles"
					.GridView1.Columns("Perfil").ColumnEdit = Cl_Funciones.GetHgiLookup("TblPerfiles", 2)
					.GridView1.Columns("Perfil").Caption = "Perfil"
					.GridView1.Columns("Perfil").Width = 400


				End With
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub
	Private Sub GetUsuarioMesa()
		CMDUsuarioMesa = New Cl_EjecutarSQL(1)
		Try
			If HgiText1.Text <> "" Then
				LeerMesasUsuario()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub

	Public Sub Nuevo()
		HgiNavegar1.Nuevo()
		HgiTextAgno.Text = CStr(Cl_VariablesGlobales.AgnoActual)
		HgiTextPeriodo.Text = CStr(Cl_VariablesGlobales.PeriodoActual)
		HgiTextEmpresa.Text = CStr(Cl_VariablesGlobales.EmpresaActual)
	End Sub

	Public Sub Guardar()
		Dim contraseñaActual As String = Cl_SeguridadLocal.DesEncripta(Cl_FuncionesBD.GetUsuarioCampoString(HgiText1.Text, "StrClave"))

		If contraseñaActual <> TxtClave.Text Then
			If CType(Cl_Funciones.ValidarClave(TxtClave.Text, "", "", TxtClave.Text, HgiText1.Text), Boolean) = False Then
				TxtClave.Focus()
				Exit Sub
			End If
		End If

		If CboTipoUsuario.EditValue.ToString <> Nothing Then
			If ChkClaveAutomatica.Checked = True Then
				TxtClave.Text = LibreriaGlobalHGInet.Formato.Texto.DatosAleatorios(5, 0)
			End If
			TxtClave.Text = Cl_Seguridad.Encripta(TxtClave.Text)
			CreaImagen()

			If HgiNavegar1.Operacion = HgiNavegar.Accion.Nuevo Then
				HgiNavegar1.Guardar()


				SQL = "Update TblUsuarios" & vbCrLf
				SQL += "Set IntEmpresaAd = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				SQL += ",IntAnoAd = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				SQL += ",IntPeriodoAd = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				SQL += ",IntEmpresaCo = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				SQL += ",IntAnoCo = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				SQL += ",IntPeriodoCo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				SQL += ",IntEmpresaNo = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				SQL += ",IntAnoNo = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				SQL += ",IntPeriodoNo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				SQL += ",IntEmpresaPo = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				SQL += ",IntAnoPo = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				SQL += ",IntPeriodoPo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

				SQL += "Where StrIdUsuario  = '" & HgiText1.Text & "'" & vbCrLf

				Cl_Funciones.EjecutaInstruccion(SQL, 1)
			Else
				HgiNavegar1.Guardar()

			End If

			CMDUsuarioTerceros.GrabarGrid()
			CMDUsuarioPerfil.GrabarGrid()
			CMDUsuarioTemporales.GrabarGrid()
			AgregarMesaUsuario()
		Else
			Cl_FuncionesForms.MensajeCriticoOk("Debe seleccionar el tipo de Usuario")
			CboTipoUsuario.Focus()
		End If

		If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntSeguridadContraseñas") = True Then
			If Cl_Seguridad.Encripta(contraseñaActual) <> TxtClave.Text Then
				Cl_FuncionesBD.GuardarContraseña(TxtClave.Text, HgiText1.Text)
			End If
		End If

		If Not TxtClave.Properties.PasswordChar = "*" Then
			Cl_FuncionesForms.MostrarContraseña(SimpleButton1, TxtClave)
		End If
	End Sub
	Public Sub Cancelar()
		If Not TxtClave.Properties.PasswordChar = "*" Then
			Cl_FuncionesForms.MostrarContraseña(SimpleButton1, TxtClave)
		End If
		HgiNavegar1.Cancelar()
	End Sub

	Public Sub Eliminar()

		Dim registro_doc As Integer = 0

		'Documentos
		registro_doc = Cl_FuncionesBD.GetTablaRegistros("TblDocumentos where StrUsuarioGra = '" & HgiText1.Text & "'", False)
		registro_doc += Cl_FuncionesBD.GetTablaRegistros("TblDocPagos where StrUsuarioGra = '" & HgiText1.Text & "'", False)

		If registro_doc > 0 Then
			Cl_FuncionesForms.MensajeCritico("El usuario " & HgiText1.Text & " tiene registrado movimiento y no es posible eliminarlo")
		Else
			HgiNavegar1.Eliminar()
		End If


	End Sub
#End Region

	Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
		GetImagenesEncabezado()
		GetUsuarioTerceros()
		GetUsuarioPerfil()
		GetUsuarioMesa()
		GetUsuarioTemporales()
	End Sub


	Private Sub TxtImpresora_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtImpresora.EditValueChanged

	End Sub

	Private Sub Label5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label5.Click

	End Sub

	Public Sub Editar()
		TxtClave.Text = Cl_SeguridadLocal.DesEncripta(TxtClave.Text)
		HgiNavegar1.Editar()


	End Sub
	''' <summary>
	''' Carga la imagen asociadas al usuario
	''' </summary>
	''' <remarks></remarks>
	Private Sub GetImagenesEncabezado()
		Dim Sql As String = ""
		CmdImgEncabezado = New Cl_EjecutarSQL()
		Try

			If HgiText1.Text <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(HgiText1.Text, 0, "TblUsuarios", 1)

				dtImagen = CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				If dtImagen.Rows.Count > 0 Then
					If dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
						PictureFoto.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(dtImagen.Rows(0)("Imagen"), Byte()))
					Else
						PictureFoto.PicFoto.Image = Nothing
					End If
				Else
					PictureFoto.PicFoto.Image = Nothing
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub
	''' <summary>
	''' Graba la imagen asociadas al usuario.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CreaImagen()

		If dtImagen.Rows.Count = 0 Then
			Dim drG As DataRow = dtImagen.NewRow
			' Le Asignamos un valor a la columna
			drG.Item("Empresa") = Cl_VariablesGlobales.EmpresaActual
			drG.Item("Tabla") = "TblUsuarios"
			drG.Item("CodigoProducto") = HgiText1.Text
			drG.Item("Descripcion") = "Encabezado"
			drG.Item("Orden") = 0
			drG.Item("Archivo") = ""
			drG.Item("Imagen") = Cl_FuncionesBD.Imagen_Bytes(PictureFoto.PicFoto.Image)
			drG.Item("FechaAct") = Date.Now
			' Añadimos la fila al objeto DataTable
			dtImagen.Rows.Add(drG)
		Else
			dtImagen.Rows(0)("Imagen") = Cl_FuncionesBD.Imagen_Bytes(PictureFoto.PicFoto.Image)
			dtImagen.Rows(0)("FechaAct") = Date.Now
		End If

		CmdImgEncabezado.GrabarGrid()



	End Sub

	Private Sub TblEstablacimiento_TeclaEnter(Sender As Object) Handles TblEstablacimiento.TeclaEnter
		Try
			If HgiText1.Text <> "" Then
				LeerMesasUsuario()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try

		'GetUsuarioMesa()
	End Sub

	Public Sub LeerMesasUsuario()
		Try
			CMDUsuarioMesa = New Cl_EjecutarSQL(1)

			If IsNothing(TblEstablacimiento.TxtClave.EditValue) Then
				TblEstablacimiento.TxtClave.EditValue = Cl_FuncionesBD.GetDefectoTabla(TblEstablacimiento.Tabla)
			End If

			DgrMesas.DataSource = CMDUsuarioMesa.SelectSqlDataSet(Cl_FuncionesBD.GetSqlAsignacionMesasUsuario(TblEstablacimiento.TxtClave.EditValue.ToString, HgiText1.Text), "TB1").Tables(0)

			CMDUsuarioMesa.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			DgrMesas.Formatogrid(False)

			DgrMesas.GridView1.Columns("Empresa").Visible = False
			DgrMesas.GridView1.Columns("Establecimiento").Visible = False
			DgrMesas.GridView1.Columns("Mesa").Visible = False
			DgrMesas.GridView1.Columns("Seleccion").Width = 50
			DgrMesas.AltoAnchoGrid(550, 550, 10)

			DgrMesas.Focus()

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try


	End Sub

	Public Sub AgregarMesaUsuario()

		Try
			Dim DtMesaSeleccionados As DataTable = New DataTable

			Try
				DtMesaSeleccionados = CMDUsuarioMesa.ds.Tables("TB1").Select("Seleccion = True").CopyToDataTable
			Catch ex As Exception

			End Try

			'Dim CMDUsuarioMesa1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

			Dim DtMesaUsuario As DataTable = CMDUsuarioMesa.SelectSqlDataSet(Cl_FuncionesBD.GetSqlUsuariosMesas(TblEstablacimiento.TxtClave.EditValue.ToString, HgiText1.Text), "TB1").Tables(0)

			If DtMesaUsuario.Rows.Count > 0 Then

				Dim i As Integer

				For i = 0 To DtMesaUsuario.Rows.Count - 1
					Cl_FuncionesBD.EliminarUsuariosMesas(DtMesaUsuario.Rows(i)("Establecimiento").ToString, DtMesaUsuario.Rows(i)("Mesa").ToString, DtMesaUsuario.Rows(i)("Usuario").ToString)
				Next
			End If

			If DtMesaSeleccionados.Rows.Count > 0 Then
				Dim i As Integer

				For i = 0 To DtMesaSeleccionados.Rows.Count - 1
					Cl_FuncionesBD.InsetarUsuariosMesas(DtMesaSeleccionados.Rows(i)("Establecimiento").ToString, DtMesaSeleccionados.Rows(i)("Mesa").ToString, HgiText1.Text)
				Next

			End If

			LeerMesasUsuario()

		Catch ex As Exception

		End Try

	End Sub

	Private Sub ChkEnvioEmail_CheckedChanged(sender As Object, e As EventArgs) Handles ChkEnvioEmail.CheckedChanged
		If ChkEnvioEmail.Checked = True Then
			gpInfoRemitente.Enabled = True
			TxtEmailRem.ReadOnly = False
			TxtNombreRem.ReadOnly = False
		Else
			gpInfoRemitente.Enabled = False
			TxtEmailRem.ReadOnly = True
			TxtNombreRem.ReadOnly = True
		End If
	End Sub
	Private Sub TxtClave_TeclaEnter(Sender As Object) Handles TxtClave.TeclaEnter
		If CType(Cl_Funciones.ValidarClave(TxtClave.Text, "", "", TxtClave.Text), Boolean) = False Then
			TxtClave.Focus()
			Exit Sub
		End If
	End Sub

	Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
		If TxtClave.ReadOnly = True Then
			Exit Sub
		End If

		Cl_FuncionesForms.MostrarContraseña(SimpleButton1, TxtClave)
	End Sub

	Public Sub GetUsuarioTemporales()
		Try
			CMDUsuarioTemporales = New Cl_EjecutarSQL(1)

			DgrTemporales.DataSource = CMDUsuarioTemporales.SelectSqlDataSet(Cl_FuncionesBD.GetSqlUsuarioTemporales(HgiText1.Text), "TB1").Tables(0)

			CMDUsuarioTemporales.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CMDUsuarioTemporales.ds.Tables(0).Columns("Usuario").DefaultValue = HgiText1.Text
			DgrTemporales.Formatogrid(False)

			With DgrTemporales.GridView1
				.Columns("Empresa").Visible = False
				.Columns("Usuario").Visible = False
				Cl_VariablesGlobales.GStrCampoDes = HgiText1.Text
				.Columns("Temporal").ColumnEdit = Cl_Funciones.GetHgiLookup("TblPendientes", 1)
				Cl_VariablesGlobales.GStrCampoDes = String.Empty
			End With
			DgrTemporales.AltoAnchoGrid(550, 550, 10)

			DgrTemporales.Focus()

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try


	End Sub
End Class