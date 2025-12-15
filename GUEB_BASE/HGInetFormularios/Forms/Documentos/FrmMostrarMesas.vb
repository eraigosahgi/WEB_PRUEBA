Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports System.Drawing
Imports HGInetControladores

Public Class FrmMostrarMesas
	Inherits DevExpress.XtraEditors.XtraForm
	Public FuncionesPos As New CL_FuncionesPOS(Me)
	Public WithEvents FuncionesHardware As New Cl_FuncionesHardware(Cl_VariablesGlobales.PuertoBalanza)
	Dim StrCaja As String = String.Empty
	Dim StrTransaccion As String = String.Empty
	Dim StrEstablecimiento As String = String.Empty
	Dim StrUsuarioCaja As String = String.Empty
	Dim Intturno As Integer = 0
	Public ListaMesa1(200) As HgiMesas
	Public i As Integer = 0
	Dim picture1 As HgiMesas
	Dim dt As DataTable = New DataTable
	Dim UnirMesa As Boolean = False
	Dim DesUnirMesa As Boolean = False
	Dim dtUnidos As DataTable = New DataTable


	Public Sub New(ByVal PStrcaja As String, ByVal PIntTurno As Integer, ByVal PStrTransaccion As String, ByVal PStrEstablecimiento As String, ByVal PStrUsuario As String)
		InitializeComponent()
		StrCaja = PStrcaja
		Intturno = PIntTurno
		StrTransaccion = PStrTransaccion
		StrEstablecimiento = PStrEstablecimiento
		StrUsuarioCaja = PStrUsuario

	End Sub

	Private Sub FrmCaja_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

		FuncionesHardware.AbrirPuertoSerial()
		Dim CMD1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

		dt = CMD1.SelectSqlDataSet(Cl_FuncionesBD.GetSqlParametrosMesas(StrEstablecimiento), "TB1").Tables("TB1")

		Dim DtMesaUsuario As DataTable = New DataTable

		Dim CMD2 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

		Try
			Dim usuario_activo = Cl_VariablesGlobales.Usuario.Usuario
			If Not StrUsuarioCaja.Equals(Cl_VariablesGlobales.Usuario.Usuario) Then
				usuario_activo = StrUsuarioCaja
			End If

			DtMesaUsuario = CMD2.SelectSqlDataSet(Cl_FuncionesBD.GetSqlParametrosUsuarioMesas(StrEstablecimiento, usuario_activo), "TB1").Tables("TB1")
		Catch ex As Exception

		End Try

		'Si no tiene Mesas asignadas el usuario muestra todas
		If (DtMesaUsuario.Rows.Count > 0) Then
			CargarMesa(DtMesaUsuario)
		Else
			CargarMesa(dt)
		End If




	End Sub

#Region "Eventos Botones"
	Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click
		Salir()
		Me.Close()

	End Sub
	Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
		LblFecha.Text = Now
	End Sub

#End Region
	''' <summary>
	''' Carga las mesajas que tiene en la base de datos
	''' </summary>
	''' <param name="Tabla">Listado de mesas.</param>
	Public Sub CargarMesa(ByVal Tabla As DataTable)
		Dim j As Integer = 0
		Try
			'se limpia el salon para adicionar nuevamente las mesas
			PanelSalon.Controls.Clear()
			ReDim ListaMesa1(Tabla.Rows.Count)
			For j = 0 To Tabla.Rows.Count - 1

				i = j

				If Tabla.Rows(j)("Mesa").ToString().Contains("Piso") Then
					PanelSalon.BackgroundImage = Cl_FuncionesBD.Bytes_Imagen(Tabla.Rows(j)("Imagen"))
				Else
					ListaMesa1(i) = New HgiMesas
					If Tabla.Rows(j)("Mesa").ToString().Contains("Barra") Then
						ListaMesa1(i).NombreEncabezado("")
						ListaMesa1(i).LblMarca.Visible = False
					Else
						'Si el campo StrNombre esta Null, se carga el nombre que este en StrMesa.
						If IsDBNull(Tabla.Rows(j)("Nombre")) Then
							ListaMesa1(i).NombreEncabezado(Tabla.Rows(j)("Mesa"))
						Else
							ListaMesa1(i).NombreEncabezado(Tabla.Rows(j)("Nombre"))
						End If

					End If
					ListaMesa1(i).BackColor = Color.Transparent
					ListaMesa1(i).PicFoto.Name = Tabla.Rows(j)("Mesa")
					ListaMesa1(i).Location = New Point(Tabla.Rows(j)("PosicionX"), Tabla.Rows(j)("PosicionY"))
					If Tabla.Rows(j)("Mesa").ToString().Contains("Mesa") Then
						Dim consecutivo = Tabla.Rows(j)("Mesa").ToString().Substring(4, Tabla.Rows(j)("Mesa").ToString().Length - 4)
						If Cl_FuncionesBD.GetDetalledocumentosRegistros(StrTransaccion, consecutivo, "") > 0 Then
							ListaMesa1(i).IndicadorMesa(Color.Red)
							ListaMesa1(i).LblMarca.Text = "Ocupada"
						Else
							ListaMesa1(i).IndicadorMesa(Color.Green)
							ListaMesa1(i).LblMarca.Text = "Libre"
						End If

						If Tabla.Rows(j)("Unido") > 0 Then
							ListaMesa1(i).IndicadorMesa(Color.Yellow)
							ListaMesa1(i).LblMarca.Text = "Unida"
							ListaMesa1(i).NombreEncabezado(Tabla.Rows(j)("MesaUnida"))
							ListaMesa1(i).PicFoto.Name = Tabla.Rows(j)("MesaUnida")
						End If

					End If
					AddHandler ListaMesa1(i).PicFoto.Click, AddressOf picture_click
					ListaMesa1(i).Size = New Size(Tabla.Rows(j)("Ancho"), (Tabla.Rows(j)("Alto")) + 30)
					ListaMesa1(i).PicFoto.Size = New Size(Tabla.Rows(j)("Ancho"), Tabla.Rows(j)("Alto"))
					ListaMesa1(i).LblMarca.Size = New Size(10, 10)
					ListaMesa1(i).Visible = True
					ListaMesa1(i).PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(Tabla.Rows(j)("Imagen"))
					ListaMesa1(i).PicFoto.Properties.SizeMode = PictureBoxSizeMode.StretchImage
					PanelSalon.Controls.Add(ListaMesa1(i))


				End If

			Next

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Public Sub picture_click(ByVal sender As Object, ByVal e As MouseEventArgs)
		Dim consecutivo As Integer = 0
		Dim j As Integer = 0
		Dim NumMesa As Integer = 0
		Try
			Me.Cursor = New Cursor(Cursor.Current.Handle)
			Dim customerRow As Data.DataRow

			customerRow = dt.Select("Mesa ='" & CType(sender, PictureEdit).Name & "'").FirstOrDefault

			If DesUnirMesa Then
				CType(sender, PictureEdit).BackColor = Color.Red
				Cl_FuncionesBD.QuitarMesasUnidas(customerRow("Mesa").ToString(), StrEstablecimiento)
				Exit Sub
			End If


			If UnirMesa = False Then
				consecutivo = customerRow("Mesa").ToString().Substring(4, customerRow("Mesa").ToString().Length - 4)

				Dim forma As FrmDocPosTatil = New FrmDocPosTatil(StrCaja, Intturno, StrTransaccion, consecutivo)

				Dim DtMesaUsuario As DataTable = New DataTable

				Dim CMD2 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

				Try
					Dim usuario_activo = Cl_VariablesGlobales.Usuario.Usuario
					If Not StrUsuarioCaja.Equals(Cl_VariablesGlobales.Usuario.Usuario) Then
						usuario_activo = StrUsuarioCaja
					End If

					DtMesaUsuario = CMD2.SelectSqlDataSet(Cl_FuncionesBD.GetSqlParametrosUsuarioMesas(StrEstablecimiento, usuario_activo), "TB1").Tables("TB1")
				Catch ex As Exception

				End Try

				'Si no tiene Mesas asignadas el usuario muestra todas
				If (DtMesaUsuario.Rows.Count > 0) Then
					Dim M As Integer
					For M = 0 To DtMesaUsuario.Rows.Count - 1
						If String.IsNullOrEmpty(forma.MesasUsuarioAsig) Then
							forma.MesasUsuarioAsig = DtMesaUsuario.Rows(M)("Mesa").ToString().Substring(4, DtMesaUsuario.Rows(M)("Mesa").ToString().Length - 4)
						Else
							forma.MesasUsuarioAsig = String.Format("{0},{1}", forma.MesasUsuarioAsig, DtMesaUsuario.Rows(M)("Mesa").ToString().Substring(4, DtMesaUsuario.Rows(M)("Mesa").ToString().Length - 4))
						End If
					Next

				End If

				' Cl_VariablesGlobales.FormaModal = forma
				forma.ShowDialog()
				ActualizarMesa()
				'FrmCaja_Load(sender, e)
			Else

				CType(sender, PictureEdit).BackColor = Color.Yellow

				Dim row As DataRow = dtUnidos.NewRow
				row("Empresa") = customerRow("Empresa")
				row("Mesa") = customerRow("Mesa")
				row("PosicionX") = customerRow("PosicionX")
				row("PosicionY") = customerRow("PosicionY")
				row("Ancho") = customerRow("Ancho")
				row("Alto") = customerRow("Alto")
				row("Imagen") = customerRow("Imagen")
				row("Unido") = 1

				dtUnidos.Rows.Add(row)
				If dtUnidos.Rows.Count > 1 Then

					For j = 0 To dtUnidos.Rows.Count - 1
						consecutivo = dtUnidos.Rows(j)("Mesa").ToString().Substring(4, dtUnidos.Rows(j)("Mesa").ToString().Length - 4)
						'Valida si alguna las mesas seleccionadas ya esta ocupada.
						If Cl_FuncionesBD.GetDetalledocumentosRegistros(StrTransaccion, consecutivo, "") > 0 Then
							'Valida si hay mas de una mesa ocupada
							If NumMesa > 0 Then
								Cl_FuncionesForms.MensajeCritico("No se pueden unir mas de una mesa ocupada")
								CType(sender, PictureEdit).BackColor = Color.Transparent
								dtUnidos.Rows(j).Delete()
								Exit For
							Else
								NumMesa = consecutivo
							End If
						End If
					Next

					'Si no se esta uniendo alguna mesa ocupada
					If NumMesa = 0 Then
						NumMesa = dtUnidos.Rows(0)("Mesa").ToString().Substring(4, dtUnidos.Rows(0)("Mesa").ToString().Length - 4)
					End If

					'Agrega la mesa a la cual se estan uniendo las otras mesas
					For j = 0 To dtUnidos.Rows.Count - 1
						dtUnidos.Rows(j)("MesaUnida") = "Mesa " & NumMesa
						Cl_FuncionesBD.ActualizaMesasUnidas(1, dtUnidos.Rows(j)("MesaUnida"), dtUnidos.Rows(j)("Mesa"), StrEstablecimiento)
					Next

					'CargarMesa(dtUnidos)
				End If
			End If


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	Private Sub Salir()
		Try
			FuncionesHardware.CerrarPuertoSerial()
			FuncionesHardware = Nothing
		Catch ex As Exception

		End Try

		FuncionesPos.RegistrarOperacionSalidaCaja(StrCaja, Intturno)

	End Sub

	Private Sub CmdUnir_Click(sender As Object, e As EventArgs) Handles CmdUnir.Click
		Try
			If UnirMesa = False Then
				UnirMesa = True
				dtUnidos = dt.Clone()
				CmdUnir.Text = "Terminar"
				CmdDesUnir.Enabled = False
			Else
				CmdDesUnir.Enabled = True
				CmdUnir.Text = "Unir"
				UnirMesa = False

				ActualizarMesa()
			End If
		Catch ex As Exception

		End Try


	End Sub

	Private Sub CmdDesUnir_Click(sender As Object, e As EventArgs) Handles CmdDesUnir.Click
		Try
			If DesUnirMesa = False Then
				DesUnirMesa = True
				CmdDesUnir.Text = "Terminar"
				CmdUnir.Enabled = False
			Else
				CmdUnir.Enabled = True
				CmdDesUnir.Text = "DesUnir"
				DesUnirMesa = False

				ActualizarMesa()
			End If
		Catch ex As Exception

		End Try
	End Sub


	Public Sub ActualizarMesa()

		Dim CMD1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

		Dim Tabla As DataTable = CMD1.SelectSqlDataSet(Cl_FuncionesBD.GetSqlParametrosMesas(StrEstablecimiento), "TB1").Tables("TB1")

		Dim DtMesaUsuario As DataTable = New DataTable

		Dim CMD2 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

		Try
			Dim usuario_activo = Cl_VariablesGlobales.Usuario.Usuario
			If Not StrUsuarioCaja.Equals(Cl_VariablesGlobales.Usuario.Usuario) Then
				usuario_activo = StrUsuarioCaja
			End If

			DtMesaUsuario = CMD2.SelectSqlDataSet(Cl_FuncionesBD.GetSqlParametrosUsuarioMesas(StrEstablecimiento, usuario_activo), "TB1").Tables("TB1")

		Catch ex As Exception

		End Try

		'Si no tiene Mesas asignadas el usuario muestra todas
		If (DtMesaUsuario.Rows.Count > 0) Then
			Tabla.Clear()
			Tabla = DtMesaUsuario.Copy
			'Else
			'	CargarMesa(dt)
		End If

		Dim j As Integer = 0
		Try

			For j = 0 To Tabla.Rows.Count - 1

				i = j

				If Tabla.Rows(j)("Mesa").ToString().Contains("Piso") Then

				Else


					If Tabla.Rows(j)("Mesa").ToString().Contains("Barra") Then
						ListaMesa1(i).NombreEncabezado("")
						ListaMesa1(i).LblMarca.Visible = False
					Else
						If IsDBNull(Tabla.Rows(j)("Nombre")) Then
							ListaMesa1(i).NombreEncabezado(Tabla.Rows(j)("Mesa"))
							ListaMesa1(i).Text = Tabla.Rows(j)("Mesa")
						Else
							ListaMesa1(i).NombreEncabezado(Tabla.Rows(j)("Nombre"))
							ListaMesa1(i).Text = Tabla.Rows(j)("Nombre")
						End If
					End If
					ListaMesa1(i).BackColor = Color.Transparent
					ListaMesa1(i).PicFoto.Name = Tabla.Rows(j)("Mesa")
					ListaMesa1(i).Location = New Point(Tabla.Rows(j)("PosicionX"), Tabla.Rows(j)("PosicionY"))
					If Tabla.Rows(j)("Mesa").ToString().Contains("Mesa") Then
						Dim consecutivo = Tabla.Rows(j)("Mesa").ToString().Substring(4, Tabla.Rows(j)("Mesa").ToString().Length - 4)
						If Cl_FuncionesBD.GetDetalledocumentosRegistros(StrTransaccion, consecutivo, "") > 0 Then
							ListaMesa1(i).IndicadorMesa(Color.Red)
							ListaMesa1(i).LblMarca.Text = "Ocupada"
						Else
							ListaMesa1(i).IndicadorMesa(Color.Green)
							ListaMesa1(i).LblMarca.Text = "Libre"
						End If

						If Tabla.Rows(j)("Unido") > 0 Then
							ListaMesa1(i).IndicadorMesa(Color.Yellow)
							ListaMesa1(i).LblMarca.Text = "Unida"
							ListaMesa1(i).NombreEncabezado(Tabla.Rows(j)("MesaUnida"))
							ListaMesa1(i).PicFoto.Name = Tabla.Rows(j)("MesaUnida")
						End If
						ListaMesa1(i).PicFoto.BackColor = Color.Transparent
					End If
				End If
			Next

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
End Class