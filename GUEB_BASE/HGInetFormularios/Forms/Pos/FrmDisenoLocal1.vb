Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports System.Drawing
Imports HGInetControladores

Public Class FrmDisenoLocal1
	Inherits DevExpress.XtraEditors.XtraForm
	Dim picture As HgiMesas
	Public ListaMesa(80) As HgiMesas
	Dim off As Point
	Public i As Integer = 0
	Dim CMD As Cl_EjecutarSQL
	Dim LECTOR As BindingSource
	Dim StrSql As String = String.Empty
	Dim DocumentosDisponibles As Integer = 0
	Dim NumMesa As Integer = 0
	Dim StrEstablecimiento As String = String.Empty
	Dim pantalla As Screen = Screen.PrimaryScreen
	Dim MesaSeleccionada As String


	Public Sub New(ByVal PStrEstablecimiento As String)
		InitializeComponent()
		StrEstablecimiento = PStrEstablecimiento

	End Sub

	Private Sub FrmCaja_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

		'Se adiciona 10 objetos para el diseñador
		'por que el sistema cuanto todos los elemetos que se agregan al formulario
		DocumentosDisponibles = Cl_FuncionesBD.GetTotalTemporalesPos() + 10
		ReDim ListaMesa(DocumentosDisponibles)
		EnlazarDatos()


	End Sub
	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Me.Text = "Diseñador del Local "


		StrSql = GetSql()
		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CMD.ds.Tables("TB1").Columns("Establecimiento").DefaultValue = StrEstablecimiento

		With CMD
			.da.UpdateCommand = .SqlUpdate
			.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@PosicionY", SqlDbType.Int, 50, "PosicionY"))
			.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@PosicionX", SqlDbType.Int, 50, "PosicionX"))
			.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Ancho", SqlDbType.Int, 50, "Ancho"))
			.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Alto", SqlDbType.Int, 50, "Alto"))
			.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Mesa", SqlDbType.NVarChar, 50, "Mesa"))
		End With

		StrSql = "Update TblParametrosMesas" & vbCrLf
		StrSql += "Set IntPosicionY=@PosicionY" & vbCrLf
		StrSql += ",IntPosicionX=@PosicionX" & vbCrLf
		StrSql += ",IntAncho=@Ancho" & vbCrLf
		StrSql += ",IntAlto=@Alto" & vbCrLf
		StrSql += "Where IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And StrMesa=@Mesa" & vbCrLf
		StrSql += "And StrEstablecimiento='" & StrEstablecimiento & "'" & vbCrLf
		CMD.SqlUpdate.CommandText = StrSql


		If CMD.ds.Tables("TB1").Rows.Count > 0 Then
			CargarMesa(CMD.ds.Tables("TB1"))
		End If



		Cl_FuncionesForms.CentrarForma(Me)

	End Sub

	Private Function GetSql() As String
		Dim sql As String = String.Empty

		sql = "SELECT IntEmpresa as Empresa" & vbCrLf
		sql += ",StrMesa as Mesa " & vbCrLf
		sql += ",IntPosicionY as PosicionY " & vbCrLf
		sql += ",IntPosicionX as PosicionX " & vbCrLf
		sql += ",IntAncho as Ancho " & vbCrLf
		sql += ",IntAlto as Alto " & vbCrLf
		sql += ",Imagen as Imagen " & vbCrLf
		sql += ",StrEstablecimiento as Establecimiento " & vbCrLf
		sql += ",StrNombreMesa as Nombre " & vbCrLf
		sql += " FROM TblParametrosMesas" & vbCrLf
		sql += "Where StrEstablecimiento = '" & StrEstablecimiento & "'" & vbCrLf
		sql += " Order by StrMesa" & vbCrLf

		Return sql

	End Function
	Private Sub scroll_mouse_down(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
		PanelBotones.BackColor = Color.Red
		off.Y = MousePosition.Y - sender.top
		off.X = MousePosition.X - sender.left
	End Sub

	Private Sub picture_click(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
		Try
			picture = CType(sender, HgiMesas)
			TxtAlto.Text = "100"
			TxtAncho.Text = "100"
			Dim j As Integer
			For j = 1 To i
				ListaMesa(j).BorderStyle = BorderStyle.None
			Next
			picture.BorderStyle = BorderStyle.Fixed3D
		Catch ex As Exception

		End Try


	End Sub
	Private Sub scroll_mouse_Move(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

		Try
			'Aqui valido que tenga click sobre la mesa
			If e.Button = MouseButtons.Left Then

				sender.top = MousePosition.Y - off.Y
				sender.left = MousePosition.X - off.X

				Dim p As HgiMesas = CType(sender, HgiMesas)

				p.BringToFront()

			End If
		Catch ex As Exception

		End Try


	End Sub

	Public Sub scroll_mouse_up(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
		Try
			Dim p As HgiMesas = DirectCast(sender, HgiMesas)
			Me.Cursor = New Cursor(Cursor.Current.Handle)
			Dim customerRow As Data.DataRow
			Dim msg As String

			customerRow = CMD.ds.Tables("TB1").Select("Mesa ='" & CType(sender, HgiMesas).Name & "'").FirstOrDefault
			MesaSeleccionada = CType(sender, HgiMesas).Name

			If p.Location.Y <= 0 Or p.Location.X <= 0 Or p.Location.Y > pantalla.Bounds.Height - 100 Or p.Location.X > pantalla.Bounds.Width - 80 Then

				If CType(sender, HgiMesas).Text.Contains("Mesa") Then
					msg = "Esta seguro que desea eliminar la " & CType(sender, HgiMesas).Text
				Else
					msg = "Esta seguro que desea eliminar la Mesa [" & CType(sender, HgiMesas).Text & "]"
				End If

				If Cl_FuncionesForms.MensajeOkCancelar(msg) = DialogResult.OK Then
					customerRow.Delete()
					PanelSalon.Controls.Remove(picture)
					PanelSalon.Controls.Remove(CType(sender, HgiMesas))
					i = i - 1
					MesaSeleccionada = String.Empty
				Else
					p.Location = New Point(customerRow.ItemArray(3), customerRow.ItemArray(2))
					Exit Sub
				End If
			Else
				'Guardo la posicion final de la mesa

				customerRow("PosicionY") = CType(sender, HgiMesas).Location.Y
				customerRow("PosicionX") = CType(sender, HgiMesas).Location.X
				customerRow("Ancho") = picture.PicFoto.Width
				customerRow("Alto") = picture.PicFoto.Height

			End If

			CMD.GrabarGrid()
			PanelBotones.BackColor = Color.Black
			'ImgBorrar.Visible = False

		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Crea las mesas en el formulario
	''' </summary>
	''' <param name="Imagen">Imagen de la mesa</param>
	Public Sub crearMesa(Imagen As Image, ByVal Objeto As String)
		Try
			NumMesa = Cl_FuncionesBD.GetConsecutivoMesas(Objeto, StrEstablecimiento)
			NumMesa = NumMesa + 1
			NumMesa = ValidarConsecutivo(NumMesa, StrEstablecimiento)
			If NumMesa > DocumentosDisponibles Then
				Cl_FuncionesForms.MensajeCritico("Ya no tiene documentos diponibles que equivalen a la mesa")
				Exit Sub
			End If


			Me.Cursor = New Cursor(Cursor.Current.Handle)

			ListaMesa(NumMesa) = New HgiMesas
			ListaMesa(NumMesa).Name = Objeto & Str(NumMesa)
			ListaMesa(NumMesa).Text = Objeto & Str(NumMesa)
			ListaMesa(NumMesa).LblMarca.Visible = False
			ListaMesa(NumMesa).NombreEncabezado(Objeto & Str(NumMesa))

			ListaMesa(NumMesa).BackColor = Color.Transparent
			If Objeto <> "Piso" Then
				AddHandler ListaMesa(NumMesa).MouseDown, AddressOf scroll_mouse_down
				AddHandler ListaMesa(NumMesa).MouseMove, AddressOf scroll_mouse_Move
				AddHandler ListaMesa(NumMesa).MouseUp, AddressOf scroll_mouse_up
				AddHandler ListaMesa(NumMesa).Click, AddressOf picture_click
				If Objeto <> "Barra" Then
					ListaMesa(NumMesa).Size = New Size(60, 90)
					ListaMesa(NumMesa).PicFoto.Size = New Size(60, 60)
					ListaMesa(NumMesa).Location = New Point(290, 100)
				Else
					ListaMesa(NumMesa).Size = New Size(360, 190)
					ListaMesa(NumMesa).PicFoto.Size = New Size(360, 160)
					ListaMesa(NumMesa).Location = New Point(190, 100)
				End If


				ListaMesa(NumMesa).Visible = True

				ListaMesa(NumMesa).PicFoto.Image = Imagen

				ListaMesa(NumMesa).PicFoto.Properties.SizeMode = PictureBoxSizeMode.StretchImage

				PanelSalon.Controls.Add(ListaMesa(NumMesa))
				picture = ListaMesa(NumMesa)
			Else
				PanelSalon.BackgroundImage = Imagen
			End If



			Dim dr As DataRow = CMD.ds.Tables("TB1").NewRow()
			dr("Mesa") = ListaMesa(NumMesa).Name
			dr("posicionx") = ListaMesa(NumMesa).Location.Y
			dr("Posiciony") = ListaMesa(NumMesa).Location.X
			' dr("Unida") = "No"
			dr("ancho") = ListaMesa(NumMesa).PicFoto.Width
			dr("alto") = ListaMesa(NumMesa).PicFoto.Height
			dr("imagen") = Cl_FuncionesBD.Imagen_Bytes(Imagen, 1)
			dr("Establecimiento") = StrEstablecimiento
			CMD.ds.Tables("TB1").Rows.Add(dr)
			CMD.GrabarGrid()

			MesaSeleccionada = ListaMesa(NumMesa).Text
			If Objeto <> "Piso" Then
				ActualizarNombreMesa(NumMesa, True)
			End If
		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' Carga las mesajas que tiene en la base de datos
	''' </summary>
	''' <param name="Tabla">Listado de mesas.</param>
	Public Sub CargarMesa(ByVal Tabla As DataTable)
		Dim j As Integer = 0
		Try

			For j = 0 To Tabla.Rows.Count - 1
				Try
					PanelSalon.Cursor = New Cursor(Cursor.Current.Handle)
				Catch ex As Exception
					Cursor.Current = Cursors.Default
				End Try

				PanelSalon.Cursor = New Cursor(Cursor.Current.Handle)
				If Tabla.Rows(j)("Mesa").ToString().Contains("Piso") Then
					PanelSalon.BackgroundImage = Cl_FuncionesBD.Bytes_Imagen(Tabla.Rows(j)("Imagen"))
				Else
					i = j + 1
					ListaMesa(i) = New HgiMesas
					ListaMesa(i).Name = Tabla.Rows(j)("Mesa")
					ListaMesa(i).LblMarca.Visible = False

					If IsDBNull(Tabla.Rows(j)("Nombre")) Then
						ListaMesa(i).NombreEncabezado(Tabla.Rows(j)("Mesa"))
						ListaMesa(i).Text = Tabla.Rows(j)("Mesa")
					Else
						ListaMesa(i).NombreEncabezado(Tabla.Rows(j)("Nombre"))
						ListaMesa(i).Text = Tabla.Rows(j)("Nombre")
					End If

					ListaMesa(i).Location = New Point(Tabla.Rows(j)("PosicionX"), Tabla.Rows(j)("PosicionY"))

					AddHandler ListaMesa(i).MouseDown, AddressOf scroll_mouse_down
					AddHandler ListaMesa(i).MouseMove, AddressOf scroll_mouse_Move
					AddHandler ListaMesa(i).MouseUp, AddressOf scroll_mouse_up
					AddHandler ListaMesa(i).Click, AddressOf picture_click
					ListaMesa(i).PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(Tabla.Rows(j)("Imagen"))
					ListaMesa(i).BackColor = Color.Transparent
					ListaMesa(i).Size = New Size(Tabla.Rows(j)("Ancho"), Tabla.Rows(j)("Alto") + 30)
					ListaMesa(i).PicFoto.Size = New Size(Tabla.Rows(j)("Ancho"), Tabla.Rows(j)("Alto"))
					ListaMesa(i).Visible = True
					ListaMesa(i).PicFoto.Properties.SizeMode = PictureBoxSizeMode.StretchImage

					PanelSalon.Controls.Add(ListaMesa(i))
					picture = ListaMesa(i)
				End If

			Next
		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' Valida el numero de la mesa para crearlas en el orden correcto.
	''' </summary>
	''' <param name="PCosecutivo">Número de la mesa</param>
	''' <returns></returns>
	Private Function ValidarConsecutivo(ByVal PCosecutivo As Integer, ByVal PStrEstablecimiento As String) As Integer
		Dim consecutivo As Integer = 0
		Dim i As Integer = 0
		Try
			If Cl_FuncionesBD.GetParametrosMesasCampoString("Mesa " & PCosecutivo, "StrMesa", PStrEstablecimiento) = "" Then
				Return PCosecutivo
			Else

				StrSql = GetSql()
				Dim CMD1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
				Dim dt As DataTable = New DataTable
				dt = CMD1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


				For i = 0 To dt.Rows.Count - 1
					'' consecutivo = dt.Rows(i)("Mesa").ToString().Substring(4, dt.Rows(i)("Mesa").ToString().Length - 4)
					consecutivo = i + 1
					Dim customerRow As DataRow = dt.Select("Mesa ='Mesa " & consecutivo & "'").FirstOrDefault

					If IsNothing(customerRow) Then

						Exit For
					End If
				Next
			End If
		Catch ex As Exception

		End Try


		Return consecutivo
	End Function
#Region "Eventos Botones"
	Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click
		Me.Close()

	End Sub

	Private Sub PBmesaP_Click(sender As Object, e As EventArgs) Handles PBmesaP.Click
		i = i + 1
		crearMesa(PBmesaP.Image, "Mesa")
	End Sub

	Private Sub PBBarra_Click(sender As Object, e As EventArgs) Handles PBBarra.Click
		i = i + 1
		crearMesa(PBBarra.Image, "Barra")
	End Sub

	Private Sub BtnCambiaMesaP_Click(sender As Object, e As EventArgs) Handles BtnCambiaMesaP.Click
		Try
			OpenFileDialog1.FileName = ""
			OpenFileDialog1.ShowDialog()
			PBmesaP.Image = Image.FromFile(OpenFileDialog1.FileName)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BtnCambiaBarra_Click(sender As Object, e As EventArgs) Handles BtnCambiaBarra.Click
		Try
			OpenFileDialog1.FileName = ""
			OpenFileDialog1.ShowDialog()
			PBBarra.Image = Image.FromFile(OpenFileDialog1.FileName)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BtnCambiaPiso_Click(sender As Object, e As EventArgs) Handles BtnCambiaPiso.Click
		Try
			OpenFileDialog1.FileName = ""
			OpenFileDialog1.ShowDialog()
			PBPiso.Image = Image.FromFile(OpenFileDialog1.FileName)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub btnActualizarPropiedades_Click(sender As Object, e As EventArgs) Handles btnActualizarPropiedades.Click
		Try
			'picture.PicFoto.Width = TxtAncho.Text
			'picture.PicFoto.Height = TxtAlto.Text

			Dim customerRow As Data.DataRow

			customerRow = CMD.ds.Tables("TB1").Select("Mesa ='" & picture.Name & "'").FirstOrDefault

			picture.PicFoto.Width = customerRow("Ancho") * CDbl(TxtAncho.Text / 100)
			picture.Width = customerRow("Ancho") * CDbl(TxtAncho.Text / 100)


			picture.PicFoto.Height = customerRow("Alto") * CDbl(TxtAlto.Text / 100)
			picture.Height = customerRow("Alto") * CDbl(TxtAlto.Text / 100) + 30



			customerRow("PosicionY") = picture.Location.Y
			customerRow("PosicionX") = picture.Location.X
			customerRow("Ancho") = picture.PicFoto.Width
			customerRow("Alto") = picture.PicFoto.Height

			CMD.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub

	Private Sub PBPiso_Click(sender As Object, e As EventArgs) Handles PBPiso.Click
		Cl_FuncionesBD.EliminarMesas("Piso", StrEstablecimiento)
		crearMesa(PBPiso.Image, "Piso")
	End Sub

#End Region
	Private Sub BtnCambiarNombre_Click(sender As Object, e As EventArgs) Handles BtnCambiaNombreMesa.Click
		Dim numeroMesa As Integer
		Try

			If MesaSeleccionada <> String.Empty Then

				numeroMesa = Integer.Parse(MesaSeleccionada.Replace("Mesa ", ""))

				'Se valida si el numero de la mesa es el mismo en la lista ListaMesa, si no, se busca el número en la lista
				Try
					If Not Equals(ListaMesa(numeroMesa).Name, MesaSeleccionada) Then
						numeroMesa = ValidaNumeroMesa(MesaSeleccionada)
					End If

				Catch ex As Exception
					numeroMesa = ValidaNumeroMesa(MesaSeleccionada)
				End Try

				'Cuando el numero de la mesa es -1, es por que no se encontró en la lista ListaMesa
				If numeroMesa = -1 Then
					Cl_FuncionesForms.MensajeCritico("No se pudo cambiar el nombre de la mesa.")
					Exit Sub
				End If

				ActualizarNombreMesa(numeroMesa, False)
			Else
				Cl_FuncionesForms.MensajeAdvertencia("Debe seleccionar la mesa a la que le quiere cambiar el nombre.")
			End If

		Catch ex As Exception
		End Try
	End Sub

	Private Function ValidaNumeroMesa(MesaSeleccionada As String)
		For i As Integer = 1 To ListaMesa.Length
			If ListaMesa(i).Name.Equals(MesaSeleccionada) Then
				Return i
			End If
		Next
		Return -1
	End Function
	Private Sub ActualizarNombreMesa(numeroMesa As String, MesaNueva As Boolean)
		Dim NombreAnterior As String
		Dim NombreMesa As String

		NombreAnterior = ListaMesa(numeroMesa).Text
		NombreMesa = InputBox("Ingrese el nombre para esta mesa.", "Asignar nombre", ListaMesa(numeroMesa).Text)

		If Not ValidaNombreMesa(LCase(NombreMesa.Trim)) = -1 And LCase(NombreAnterior.Trim) <> LCase(NombreMesa.Trim) Then
			Cl_FuncionesForms.MensajeCritico("Ya existe una mesa con ese nombre.")

			'Cuando la mesa es nueva se asigna el nombre que trae por defecto.
			If MesaNueva Then
				NombreMesa = NombreAnterior
			Else
				Exit Sub
			End If
		End If

		If NombreMesa = String.Empty Then
			NombreMesa = NombreAnterior
		End If


		If NombreMesa <> String.Empty Then
			ListaMesa(numeroMesa).NombreEncabezado(NombreMesa)
			Cl_FuncionesBD.ActualizaNombreMesa(MesaSeleccionada, NombreMesa, StrEstablecimiento)
			ListaMesa(numeroMesa).Text = NombreMesa
		End If
	End Sub

	Private Sub ImgBorrar_Click(sender As Object, e As EventArgs) Handles ImgBorrar.Click
		PanelBotones.BackColor = Color.Red
		Cl_FuncionesForms.MensajeInforma("Tiene que arrastar la mesa que quiere eliminar hasta esta sección.")
		PanelBotones.BackColor = Color.Black
	End Sub
	Private Function ValidaNombreMesa(MesaSeleccionada As String)
		Try
			'ListaMesa
			For i As Integer = 1 To ListaMesa.Length
				If LCase(ListaMesa(i).Text).Equals(MesaSeleccionada) Then
					Return i
				End If
			Next
		Catch ex As Exception
			Return -1
		End Try
		Return -1
	End Function
End Class