Imports FworkHgi

Public Class Ctrl_Terceros
	Private Forma As FrmTerceros
	Dim StrSQL As String = String.Empty
	Dim Dt As DataTable = New DataTable()
	Public Sub New(ByVal form As FrmTerceros)
		Forma = form
	End Sub

	Public Function Datos() As String
		Return Cl_FuncionesBD.SqlTercero()

	End Function
	Public Sub GetMovimiento()
		Dim CmdDet As New Cl_EjecutarSQL()
		Try
			'StrSql = "Select Inttransaccion as Transaccion "
			'StrSql += ",TblTransacciones.StrDescripcion as Descripcion" & vbCrLf
			'StrSql += ",IntDocumento as Documento"
			'StrSql += ",IntDocRef as DocRef"
			'StrSql += ",DatFecha as Fecha"
			'StrSql += ",IntSubtotal as Valor"
			'StrSql += ",TblDocumentos.IntIva as Iva"
			'StrSql += ",IntTotal as Total"
			'StrSql += " From TblDocumentos"
			'StrSql += " INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
			'StrSql += " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			'StrSql += " And StrTercero = '" & Forma.HgiText1.Text & "'"
			'StrSql += " Order By DatFecha Desc"
			Forma.DgrDetalle.DataSource = Cl_FuncionesBD.GetMovimiento(Forma.HgiText1.Text)   'CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			Forma.DgrDetalle.Formatogrid(False)
			Forma.DgrDetalle.GridView1.Columns("Documento").DisplayFormat.FormatString = "#"
			Forma.DgrDetalle.AltoAnchoGrid(600, 600, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		GetMovimientoDet()

	End Sub
	Public Sub GetMovimientoDet()

		Dim PTransaccion As String
		Dim PDocumento As Long
		With Forma.DgrDetalle.GridView1
			PTransaccion = CType(.GetRowCellValue(.FocusedRowHandle, "Transaccion"), String)
			PDocumento = CType(.GetRowCellValue(.FocusedRowHandle, "Documento"), Long)

		End With
		GetProductos(PTransaccion, PDocumento)
		GetPagos(PTransaccion, PDocumento)

	End Sub
	Public Sub GetProductos(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim CmdDet As New Cl_EjecutarSQL()
		Dim Dgr As HgiGrid = Forma.DgrProductos1

		Try

			StrSQL = Cl_FuncionesBD.GetSqlTblDetalleDocumentosXProductos(PTransaccion, PDocumento)


			Dgr.DataSource = CmdDet.SelectSqlDataSet(StrSQL, "TB1").Tables(0)
			Dgr.GridView1.Columns("Costo").Visible = Forma.TxtCosto.P_Muestra
			Dgr.GridView1.OptionsMenu.EnableColumnMenu = Forma.TxtCosto.P_Muestra

			Dgr.Formatogrid(False)
			Dgr.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
			Dgr.AltoAnchoGrid(700, 700, 4)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub GetPagos(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim StrSql As String
		Dim CmdDet As New Cl_EjecutarSQL()
		Dim Dgr As HgiGrid = Forma.DgrPagos

		Try
			StrSql = Cl_FuncionesBD.GetSqlTblDetallePagos(PTransaccion, PDocumento)


			Dgr.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			Dgr.Formatogrid(False)
			Dgr.GridView1.Columns("Documento").DisplayFormat.FormatString = "#"
			Dgr.AltoAnchoGrid(600, 600, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	''' <summary>
	''' Carga la imagen asociadas al tercero
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetImagenesEncabezado()
		Dim Sql As String = ""
		Forma.CmdImgEncabezado = New Cl_EjecutarSQL()
		Try

			If Forma.HgiText1.Text <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(Forma.HgiText1.Text, 0, "TblTerceros")

				Forma.dtImagen = Forma.CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				If Forma.dtImagen.Rows.Count > 0 Then
					If Forma.dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
						Forma.HgiFoto.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(Forma.dtImagen.Rows(0)("Imagen"), Byte()))
					Else
						Forma.HgiFoto.PicFoto.Image = Nothing
					End If
				Else
					Forma.HgiFoto.PicFoto.Image = Nothing
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	''' <summary>
	''' Graba la imagen asociadas al tercero.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CreaImagen()

		If Forma.dtImagen.Rows.Count = 0 Then
			Dim drG As DataRow = Forma.dtImagen.NewRow
			' Le Asignamos un valor a la columna
			drG.Item("Empresa") = Cl_VariablesGlobales.EmpresaActual
			drG.Item("Tabla") = "TblTerceros"
			drG.Item("CodigoProducto") = Forma.HgiText1.Text
			drG.Item("Descripcion") = "Encabezado"
			drG.Item("Orden") = 0
			drG.Item("Archivo") = ""
			drG.Item("Imagen") = Cl_FuncionesBD.Imagen_Bytes(Forma.HgiFoto.PicFoto.Image)
			drG.Item("FechaAct") = Date.Now
			' Añadimos la fila al objeto DataTable
			Forma.dtImagen.Rows.Add(drG)
		Else
			Forma.dtImagen.Rows(0)("Imagen") = Cl_FuncionesBD.Imagen_Bytes(Forma.HgiFoto.PicFoto.Image)
			Forma.dtImagen.Rows(0)("FechaAct") = Date.Now
		End If
		'Se realiza la validación que no tenga imagen para que no grabe nulos
		'440490
		'tambien se valda si se presiona el boton eliminar para grabar sin tener en cuenta la validación de la imagen nula.
		If Forma.HgiFoto.PicFoto.Image IsNot Nothing Or Forma.HgiFoto.EliminarImagen = True Then
			Forma.CmdImgEncabezado.GrabarGrid()
			Forma.HgiFoto.EliminarImagen = False
		End If


	End Sub
	Public Sub GetDependencias()
		Dim StrSql As String
		Dim Dgr As HgiGrid
		Dgr = Forma.DgrDependencias
		Forma.CmdDependencias = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",IntIdVinculado as Codigo" & vbCrLf
			StrSql += ",StrNombre as Descripcion" & vbCrLf
			StrSql += ",StrDireccion as Direccion" & vbCrLf
			StrSql += ",StrMail as Correo" & vbCrLf
			StrSql += ",StrContacto as Contacto" & vbCrLf
			StrSql += ",StrTelefono as Telefono" & vbCrLf
			StrSql += ",StrBodega as Bodega" & vbCrLf
			StrSql += ",StrZona as Ciudad" & vbCrLf
			StrSql += ",StrSector as Sector" & vbCrLf
			StrSql += ",StrBarrio as Barrio" & vbCrLf
			StrSql += ",StrVendedor as Vendedor" & vbCrLf
			StrSql += ",StrEan as Ean" & vbCrLf
			StrSql += ",IntCupo as Cupo" & vbCrLf
			StrSql += ",IntTipoTercero as TipoTercero " & vbCrLf
			StrSql += ",IntEstado as Estado" & vbCrLf
			StrSql += "From TblVinculados" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "Order By IntIdVinculado Desc" & vbCrLf
			With Forma.CmdDependencias


				Dgr.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				.ds.Tables("TB1").Columns("Tercero").DefaultValue = Forma.HgiText1.Text
				.ds.Tables("TB1").Columns("Bodega").DefaultValue = "0"
				.ds.Tables("TB1").Columns("Ciudad").DefaultValue = Cl_FuncionesBD.GetTerceroCampoString(Forma.HgiText1.Text, "StrCiudad")
				.ds.Tables("TB1").Columns("Barrio").DefaultValue = Cl_FuncionesBD.GetTerceroCampoString(Forma.HgiText1.Text, "StrBarrio")
				.ds.Tables("TB1").Columns("Sector").DefaultValue = Cl_FuncionesBD.GetTerceroCampoString(Forma.HgiText1.Text, "StrSector")
				.ds.Tables("TB1").Columns("Vendedor").DefaultValue = Cl_FuncionesBD.GetTerceroCampoString(Forma.HgiText1.Text, "StrVendedor")
				.ds.Tables("TB1").Columns("TipoTercero").DefaultValue = Cl_FuncionesBD.GetTerceroCampoString(Forma.HgiText1.Text, "IntTipoTercero")

			End With
			With Dgr.GridView1
				.Columns("Tercero").Visible = False
				.Columns("Bodega").Tag = "TblBodegas"
				.Columns("Ciudad").Tag = "TblCiudades"
				.Columns("Sector").Tag = "TblSectores"
				.Columns("Barrio").Tag = "TblBarrios"
				.Columns("Vendedor").Tag = "TblVendedores"
				.Columns("TipoTercero").Tag = "TblTiposTercero"
				.Columns("Estado").Tag = "TblEstados"
				.Columns("Cupo").OptionsColumn.AllowFocus = Forma.TxtCupoCredito.Enabled
				Dgr.Formatogrid(False)
				Dgr.AltoAnchoGrid(700, 700, 5)
				.Columns("Cupo").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoIValor
			End With

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub GetTelefonos()
		Dim StrSql As String
		Dim Dgr As HgiGrid
		Dgr = Forma.DgrTelefonos
		Forma.CmdTelefonos = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",StrTelefono as Telefono" & vbCrLf
			StrSql += "From TblTelefonos" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "Order By StrTelefono Desc" & vbCrLf
			With Forma.CmdTelefonos


				Dgr.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				.ds.Tables("TB1").Columns("Tercero").DefaultValue = Forma.HgiText1.Text

			End With

			Dgr.GridView1.Columns("Tercero").Visible = False

			Dgr.Formatogrid(False)
			Dgr.AltoAnchoGrid(700, 700, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Public Sub GetEmpresasXTercero()
		Dim StrSql As String
		Dim Dgr2 As HgiGrid
		Dgr2 = Forma.DgrEmpresas
		Forma.CmdTerceroXEmpresa = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select  IntEmpresa As Empresa" & vbCrLf
			StrSql += ",StrTercero As Tercero" & vbCrLf

			StrSql += "From TblTercerosXEmpresa" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "Order By IntEmpresa Desc" & vbCrLf

			With Forma.CmdTerceroXEmpresa

				Dgr2.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				.ds.Tables("TB1").Columns("Tercero").DefaultValue = Forma.HgiText1.Text

			End With

			Dgr2.GridView1.Columns("Tercero").Visible = False
			Dgr2.GridView1.Columns("Empresa").Tag = "TblEmpresas"
			Dgr2.Formatogrid(False)
			Dgr2.AltoAnchoGrid(700, 700, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	'se cargan las acatividades economicas del tercero.
	Public Sub GetActividadesEonomicas()
		Dim StrSql As String
		Dim Dgr As HgiGrid
		Dgr = Forma.DgrActividadesEco
		Forma.CmdActividadesEco = New Cl_EjecutarSQL(1)
		Try
			'se va por el sql de actividades economicas
			StrSql = Cl_FuncionesBD.ActividadesEonomicasTercero(Forma.HgiText1.Text)
			With Forma.CmdActividadesEco


				Dgr.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				.ds.Tables("TB1").Columns("Tercero").DefaultValue = Forma.HgiText1.Text

			End With

			Dgr.GridView1.Columns("Tercero").Visible = False
			Dgr.GridView1.Columns("Actividad").Tag = "TblActividadEco"

			Dgr.Formatogrid(False)
			Dgr.GridView1.Columns("Actividad").Width = 120
			Dgr.AltoAnchoGrid(800, 800, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	'se cargan las responsabilidades del tercero.
	Public Sub GetResponsabilidades()
		Dim StrSql As String
		Dim Dgr As HgiGrid
		Dgr = Forma.DgrResponsabilidades
		Forma.CmdResponsabilidades = New Cl_EjecutarSQL(1)
		Try
			StrSql = Cl_FuncionesBD.ResponsabilidadesTercero(Forma.HgiText1.Text)
			With Forma.CmdResponsabilidades


				Dgr.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				.ds.Tables("TB1").Columns("Tercero").DefaultValue = Forma.HgiText1.Text
				Dgr.GridView1.Columns("Responsabilidad").Tag = "TblResponsabilidadesDIAN"

			End With

			Dgr.GridView1.Columns("Tercero").Visible = False

			Dgr.Formatogrid(False)
			Dgr.GridView1.Columns("Responsabilidad").Width = 100
			Dgr.AltoAnchoGrid(800, 800, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub GetPrecios()
		Dim StrSql As String
		Forma.CmdPrecios = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",StrLinea as Linea" & vbCrLf
			StrSql += ",StrGrupo as Grupo" & vbCrLf
			StrSql += ",StrProducto as Producto" & vbCrLf
			StrSql += ",IntPrecio as Precio" & vbCrLf
			StrSql += ",IntLista as Lista" & vbCrLf
			StrSql += ",IntDescuento as Porcentaje" & vbCrLf
			StrSql += ",StrVinculado as Dependencia" & vbCrLf
			StrSql += ",StrRefTercero as RefTercero" & vbCrLf
			StrSql += "From TblProductosTercero" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "Order By StrProducto Desc" & vbCrLf
			With Forma.DgrPrecios

				.DataSource = Forma.CmdPrecios.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				Forma.CmdPrecios.ds.Tables(0).Columns("Tercero").DefaultValue = Forma.HgiText1.Text
				Forma.CmdPrecios.ds.Tables("TB1").Columns("Dependencia").DefaultValue = "0"
				Forma.CmdPrecios.ds.Tables("TB1").Columns("RefTercero").DefaultValue = "0"
				Forma.DgrPrecios.Formatogrid(False)
				.GridView1.Columns("Tercero").Visible = False
				.GridView1.Columns("RefTercero").Visible = False
				.GridView1.Columns("Producto").Tag = "TblProductos"
				.GridView1.Columns("Linea").Tag = "TblLineas"
				.GridView1.Columns("Dependencia").Tag = "TblVinculados"
				'Dgr.GridView1.Columns("Linea").ColumnEdit = Cl_Funciones.GetHgiLookup("TblLineas", 2)
				.GridView1.Columns("Grupo").Tag = "TblGrupos"
				Forma.DgrPrecios.AltoAnchoGrid(600, 600, 5)
				.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje2)
			End With
			' DgrPreciosTer1.Visible = False


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub GetContactos()
		Dim StrSql As String
		Dim Dgr As HgiGrid = Forma.DgrContactos
		Forma.CmdContactos = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",StrIdContacto as Contacto" & vbCrLf
			StrSql += ",StrApellidos as Apellidos" & vbCrLf
			StrSql += ",StrNombres as Nombres" & vbCrLf
			StrSql += ",DatFechaNac as FechaNac" & vbCrLf
			'StrSql += ",StrCargo as Cargo" & vbCrLf
			StrSql += ",StrProfesion as Profesion" & vbCrLf
			StrSql += ",StrParentesco as Parentesco" & vbCrLf
			StrSql += ",StrDireccion as Direccion" & vbCrLf
			StrSql += ",StrCiudad as Ciudad" & vbCrLf
			StrSql += ",StrTelefono as Telefono" & vbCrLf
			StrSql += ",StrCelular as Celular" & vbCrLf
			StrSql += ",StrMail as Mail" & vbCrLf
			StrSql += ",IntPerfil as Perfil" & vbCrLf
			StrSql += ",DatFechaAct as FechaAct" & vbCrLf
			StrSql += "From TblContactos" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "Order By StrIdContacto" & vbCrLf
			With Dgr.GridView1

				Dgr.DataSource = Forma.CmdContactos.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				Forma.CmdContactos.ds.Tables(0).Columns("Tercero").DefaultValue = Forma.HgiText1.Text
				Forma.CmdContactos.ds.Tables(0).Columns("Perfil").DefaultValue = 0
				Forma.CmdContactos.ds.Tables(0).Columns("Ciudad").DefaultValue = Cl_FuncionesBD.GetTerceroCampoString(Forma.HgiText1.Text, "StrCiudad")
				'CmdContactos.ds.Tables(0).Columns("Cargo").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCargos")
				'CmdContactos.ds.Tables(0).Columns("Profesion").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblProfesiones")
				Dgr.Formatogrid(False)
				.Columns("Tercero").Visible = False
				.Columns("FechaAct").Visible = False
				'   .Columns("Cargo").Tag = "TblCargos"
				'   .Columns("Cargo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblCargos", 2)
				.Columns("Profesion").Tag = "TblProfesiones"
				.Columns("Profesion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblProfesiones", 2)
				.Columns("Ciudad").Tag = "TblCiudades"
				.Columns("Parentesco").Tag = "TblParentesco"
				.Columns("Parentesco").ColumnEdit = Cl_Funciones.GetHgiLookup("TblParentesco", 2)

				.Columns("Mail").Width = 100
				.BestFitColumns()

				'Dgr.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.FormatoPorcentaje2)
			End With

			MostrarContacto()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Public Sub GetCargos(PContacto As String)
		Dim StrSql As String
		Dim Dgr As HgiGrid
		Dgr = Forma.DgrCargos
		Forma.CmdCargos = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",StrContacto as Contacto" & vbCrLf
			StrSql += ",StrCargo as Cargo" & vbCrLf
			StrSql += "From TblContactosCargo" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "And StrContacto = '" & PContacto & "'" & vbCrLf
			StrSql += "Order By StrCargo" & vbCrLf
			With Dgr.GridView1

				Dgr.DataSource = Forma.CmdCargos.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				Forma.CmdCargos.ds.Tables(0).Columns("Tercero").DefaultValue = Forma.HgiText1.Text
				Forma.CmdCargos.ds.Tables(0).Columns("Contacto").DefaultValue = PContacto
				'CmdContactos.ds.Tables(0).Columns("Cargo").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCargos")
				'CmdContactos.ds.Tables(0).Columns("Profesion").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblProfesiones")
				Dgr.Formatogrid(False)
				.Columns("Tercero").Visible = False
				.Columns("Contacto").Visible = False
				.Columns("Cargo").Tag = "TblCargos"
				.Columns("Cargo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblCargos", 2)
				.Columns("Cargo").Width = 200
				Dgr.AltoAnchoGrid(800, 800, 5)

				'.BestFitColumns()
				'Dgr.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.FormatoPorcentaje2)
			End With


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub GetReferencias(PContacto As String)
		Dim StrSql As String
		Dim Dgr As HgiGrid = Forma.DgrReferencias
		Forma.CmdReferencias = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",StrContacto as Contacto" & vbCrLf
			StrSql += ",StrReferencia as Referencia" & vbCrLf
			StrSql += ",IntChequeo1 as Cap" & vbCrLf
			'StrSql += ",IntValor1 as Cant" & vbCrLf
			StrSql += ",DatFecha1 as FechaC" & vbCrLf
			StrSql += ",IntChequeo2 as Perfil" & vbCrLf
			StrSql += ",DatFecha2 as Fecha" & vbCrLf
			StrSql += "From TblContactosReferencia" & vbCrLf
			StrSql += "Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "And StrContacto = '" & PContacto & "'" & vbCrLf
			StrSql += "Order By StrReferencia" & vbCrLf
			With Dgr.GridView1

				Dgr.DataSource = Forma.CmdReferencias.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				Forma.CmdReferencias.ds.Tables(0).Columns("Tercero").DefaultValue = Forma.HgiText1.Text
				Forma.CmdReferencias.ds.Tables(0).Columns("Contacto").DefaultValue = PContacto
				'CmdContactos.ds.Tables(0).Columns("Cargo").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCargos")
				'CmdContactos.ds.Tables(0).Columns("Profesion").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblProfesiones")
				Dgr.Formatogrid(False)
				.Columns("Tercero").Visible = False
				.Columns("Contacto").Visible = False
				.Columns("Referencia").Tag = "TblReferencias"
				.Columns("Referencia").ColumnEdit = Cl_Funciones.GetHgiLookup("TblReferencias", 2)
				.Columns("Referencia").Width = 100
				.Columns("Cap").Width = 50
				.Columns("Perfil").Width = 50
				.Columns("Perfil").ColumnEdit = Cl_Funciones.GetHgiLookup("DP", 2)
				'.Columns("Cap").ColumnEdit = RepositoryItemCheckEdit1a

				Dgr.AltoAnchoGrid(450, 450, 5)

				'.BestFitColumns()
				'Dgr.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.FormatoPorcentaje2)
			End With


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub MostrarContacto()
		Dim Contacto As String
		With Forma.DgrContactos.GridView1
			Contacto = CStr(.GetRowCellValue(.FocusedRowHandle, "Contacto"))

		End With

		GetCargos(Contacto)
		GetReferencias(Contacto)
	End Sub
	Public Sub GetPuntosAcumulados()
		Dim StrSql As String
		Dim CmdDet As New Cl_EjecutarSQL()
		Try
			StrSql = "Select Inttransaccion as Transaccion " & vbCrLf
			StrSql += ",IntDocumento as Documento" & vbCrLf
			StrSql += ",DatFecha as Fecha" & vbCrLf
			StrSql += ",IntPuntos as Puntos" & vbCrLf
			StrSql += " From TblDocumentos" & vbCrLf
			StrSql += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			StrSql += " And StrTercero = '" & Forma.HgiText1.Text & "'"
			StrSql += " And IntPuntos  <> 0" & vbCrLf
			StrSql += " Order By DatFecha Desc" & vbCrLf
			Forma.DgrPuntosAcumulados.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			Forma.DgrPuntosAcumulados.Formatogrid(False)
			Forma.DgrPuntosAcumulados.GridView1.Columns("Documento").DisplayFormat.FormatString = "#"
			Forma.DgrPuntosAcumulados.AltoAnchoGrid(600, 600, 5)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	Public Sub GetTotalPuntos()
		Dim StrSql As String
		Dim CmdDet As New Cl_EjecutarSQL()
		Dim Dt As DataTable = New DataTable()
		Try
			StrSql = "Select IntPuntos as Puntos "
			StrSql += " From QryPuntos"
			StrSql += " Where StrTercero = '" & Forma.HgiText1.Text & "'"
			StrSql += " And IntPuntos  > 0"

			Dt = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			If Dt.Rows.Count > 0 Then
				Forma.TotalPuntos = CInt(Dt.Rows(0)("Puntos"))
				Forma.LblPuntos.Text = " Total Puntos : " & Forma.TotalPuntos
			Else
				Forma.LblPuntos.Text = "Total Puntos: 0"
			End If

			Forma.LblPuntosDisponibles.Text = "Puntos Disponibles : " & Cl_FuncionesBD.PuntosDisponibles(Forma.HgiText1.Text)
			Forma.LblPuntosVencidos.Text = "Puntos Vencidos : " & Cl_FuncionesBD.PuntosVencidos(Forma.HgiText1.Text)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub



	Public Sub GetPuntosRedimidos()
		Dim StrSql As String
		Dim CmdDet As New Cl_EjecutarSQL()
		Try
			StrSql = "Select TblDocumentosPago.IntTransaccion as Transaccion  " & vbCrLf
			StrSql += ",TblDocumentosPago.IntDocumento as Documento" & vbCrLf
			StrSql += ", TblDocumentos.DatFecha As Fecha"
			StrSql += ",TblDocumentosPago.IntPuntos As Puntos" & vbCrLf
			StrSql += " From TblDocumentosPago" & vbCrLf
			StrSql += " INNER JOIN TblDocumentos ON TblDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa AND TblDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
			StrSql += "AND  TblDocumentosPago.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			StrSql += " Where StrTercero = '" & Forma.HgiText1.Text & "'"
			StrSql += " And TblDocumentosPago.IntPuntos  <> 0"

			Forma.DgrPuntosRedimidos.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			Forma.DgrPuntosRedimidos.Formatogrid(False)
			Forma.DgrPuntosRedimidos.GridView1.Columns("Documento").DisplayFormat.FormatString = "#"
			Forma.DgrPuntosRedimidos.AltoAnchoGrid(600, 600, 5)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Public Sub GetTotalPuntosRedimidos()
		Dim StrSql As String
		Dim CmdDet As New Cl_EjecutarSQL()
		Dim Dt As DataTable = New DataTable()
		Dim TotalPuntosRedimidos As Integer
		Try
			Cl_FuncionesBD.GeneraPuntos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, Forma.HgiText1.Text, False)
			Cl_FuncionesBD.ActualizaPuntosRedimidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.HgiText1.Text)
			Cl_FuncionesBD.ActualizaPuntosVencidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.HgiText1.Text)
			Cl_FuncionesBD.ActualizaSaldoFinalPuntos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.HgiText1.Text)

			StrSql = "SELECT StrTercero,SUM(IntPuntosRedimidos) AS PuntosRed" & vbCrLf
			StrSql += " FROM  QrySaldosPuntos" & vbCrLf
			StrSql += " Where StrTercero = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "  GROUP BY StrTercero " & vbCrLf
			StrSql += "  HAVING (SUM(IntPuntosRedimidos) <> 0) " & vbCrLf

			Dt = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			If Dt.Rows.Count > 0 Then
				TotalPuntosRedimidos = CInt(Dt.Rows(0)("PuntosRed"))
				Forma.LblTotalPuntosRedimidos.Text = " Total Puntos Redimidos : " & TotalPuntosRedimidos
			Else
				Forma.LblTotalPuntosRedimidos.Text = "Total Puntos Redimidos: 0"
			End If


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub
	Public Sub ActualizaFechaCambiaEstado()
		Dim strsql As String = ""
		strsql = "Update TblTerceros" & vbCrLf
		strsql += "Set DatFechaActEstado = '" & Date.Now & "'" & vbCrLf
		strsql += "Where StrIdTercero= '" & Forma.HgiText1.Text & "'" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(strsql, 1)
	End Sub


	''' <summary>
	''' Carga las lineas de los productos
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetLineasProducto()
		Dim sql As String

		Try
			If Forma.HgiText1.Text <> "" Then
				sql = "SELECT" & vbCrLf
				sql += "StrIdLinea as Linea," & vbCrLf
				sql += "StrIdLinea + '  ' + StrDescripcion as Descripcion" & vbCrLf
				sql += "From TblLineas" & vbCrLf
				sql += "Where StrIdLinea not in(" & vbCrLf
				sql += "Select StrLinea From TblLineasXTercero" & vbCrLf
				sql += "Where StrTercero='" & Forma.HgiText1.Text & "')" & vbCrLf
				'validacion si consulta por linea
				Dim PLineas As String
				PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)
				If PLineas <> "NO" Then
					sql += "And StrIdLinea IN(" & PLineas & ")" & vbCrLf
				End If

				sql += "Order By StrIdLinea " & vbCrLf
				Forma.LstBoxOrigen.DataSource = Nothing
				Forma.LstBoxOrigen.DataSource = Forma.CMDLineas.SelectSqlDataSet(sql, "TB1").Tables("TB1")
				Forma.LstBoxOrigen.DisplayMember = "Descripcion"
				Forma.LstBoxOrigen.ValueMember = "Linea"
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try

	End Sub
	''' <summary>
	''' retorna las lineas de productos relacionadas al tercero
	''' </summary>
	Public Sub GetLineasXTercero()
		Dim Sql As String

		Try
			If Forma.HgiText1.Text <> "" Then
				Sql = "Select" & vbCrLf
				Sql += "StrLinea as Linea," & vbCrLf
				Sql += "StrTercero as Tercero," & vbCrLf
				Sql += "StrLinea + '  ' + StrDescripcion as Descripcion" & vbCrLf
				Sql += "From TblLineasXTercero" & vbCrLf
				Sql += "Inner Join TblLineas" & vbCrLf
				Sql += "on TblLineas.StrIdLinea = TblLineasXTercero.StrLinea" & vbCrLf
				Sql += "WHERE StrTercero ='" & Forma.HgiText1.Text & "'" & vbCrLf
				Sql += "Order by  StrIdLinea " & vbCrLf
				Forma.LstBoxDestino.DataSource = Nothing
				Forma.LstBoxDestino.DataSource = Forma.CMDLineasXTercero.SelectSqlDataSet(Sql, "TB2").Tables("TB2")
				Forma.LstBoxDestino.DisplayMember = "Descripcion"
				Forma.LstBoxDestino.ValueMember = "LineaTercero"
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try
	End Sub
	Public Sub ActualizaVendedorDependencias()
		Dim Sql As String = ""
		Try
			Sql = "Update TblVinculados" & vbCrLf
			Sql += "SET StrVendedor = '" & Forma.TblVendedor.TxtClave.Text & "'" & vbCrLf
			Sql += "WHERE StrTercero ='" & Forma.HgiText1.Text & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Sql, 1)
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Sub CrearUsuarioCRM()
		Dim Sql As String = ""
		Try
			'se crea el usuario con los datos del tercero
			Sql = "INSERT INTO dbo.TblUsuarios  (StrIdUsuario, StrNombre ,StrMail  ,StrTerceroSmart,IntUsuarioExterno )"
			Sql += "select '" & Forma.HgiText1.Text & "'" & vbCrLf
			Sql += ", '" & Forma.TxtNombre.Text & "'" & vbCrLf
			Sql += ", '" & Forma.TxtEmail.Text & "'" & vbCrLf
			Sql += ", '" & Forma.HgiText1.Text & "'" & vbCrLf
			Sql += ",1"
			'si se ejecuto correctamente la creacion se agrega el usuario al perfil del usuario crm parametrizado.
			If Cl_Funciones.EjecutaInstruccion(Sql, 1) = "OK" Then
				Sql = "INSERT INTO TblUsuariosXPerfil (Perfil, Usuario, Activado)"
				Sql += "Select '" & Forma.EmpresaG.StrPerfilCrmUsuarioExterno & "'" & vbCrLf
				Sql += ", '" & Forma.HgiText1.Text & "'" & vbCrLf
				Sql += ",1"
				Cl_Funciones.EjecutaInstruccion(Sql, 1)


				Sql = "INSERT INTO TblUsuarioTerceros (Usuario, StrTercero)"
				Sql += "Select '" & Forma.HgiText1.Text & "'" & vbCrLf
				Sql += ", '" & Forma.HgiText1.Text & "'" & vbCrLf

				Cl_Funciones.EjecutaInstruccion(Sql, 1)

			End If


		Catch ex As Exception
			Throw ex
		End Try

	End Sub

    Sub EnviarCorreo()
        Dim EPCuenta As String = ""
        Dim EPDeDir As String = ""
        Dim EPDeNombre As String = ""
        Dim EPPwd As String = ""
        Dim EPSSL As Byte
        Dim EPHostEnvio As String = ""
        Dim EPCC As String = ""
        Dim EPPuerto As Integer
        Dim CamposMail As New Cl_VariablesGlobales.CamposMail
        Dim Envio As Integer = Cl_FuncionesBD.GetCorreoEnvio
        Try
            Dt = Cl_FuncionesBD.GetParametrosCorreo("1")
            If Dt.Rows.Count > 0 Then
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
            Else
                Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")

            End If
            With CamposMail
                .Envio = 1
                .Cuenta = Forma.TxtEmail.Text
                .Asunto = "¡Bienvenido al Portal CRM!"
                .Cuerpo = "<Html>" & vbCrLf
                .Cuerpo += " <head>" & vbCrLf
                .Cuerpo += "</head>" & vbCrLf
                .Cuerpo += "<Body>" & vbCrLf

                .Cuerpo += "<p>Señor(a): " & "<br>" & vbCrLf
                .Cuerpo += Forma.TxtNombre.Text & vbCrLf & "</p>" & vbCrLf
                .Cuerpo += "<p>Se acaba de crear un usuario en el portal CRM<br>" & vbCrLf
                .Cuerpo += "Por favor ingrese a la siguiente url y restablezca su contraseña con los siguientes datos:</p>" & vbCrLf
                .Cuerpo += vbCrLf
                .Cuerpo += "URL:                 " & Forma.EmpresaG.StrUrlCrm & "<br>" & vbCrLf
                .Cuerpo += "Usuario:                   " & Forma.HgiText1.Text & "<br>" & vbCrLf
                .Cuerpo += "Email:                     " & Forma.TxtEmail.Text & "<br>" & vbCrLf

                .Cuerpo += vbCrLf
                .Cuerpo += vbCrLf
                .Cuerpo += "<p>Cordialmente: " & "<br>" & vbCrLf
                .Cuerpo += Forma.EmpresaG.StrEmpresa & vbCrLf


                mail.enviar(CamposMail, True, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0")

            End With


        Catch ex As Exception

        End Try

    End Sub

    Sub CrearLineasTercero()
        Try
            Dim Strsqllinea As String = ""
            Strsqllinea = "Insert Into TblLineasXTercero (StrLinea, StrTercero)"
            Strsqllinea += "Select Strlinea, '" & Forma.HgiText1.Text & "'"
            Strsqllinea += "FROM TblLineasXTercero "
            Strsqllinea += "WHERE StrTercero = '" & Forma.StrTerceroAnterior & "'"

            Cl_Funciones.EjecutaInstruccion(Strsqllinea, 0)

        Catch ex As Exception

        End Try
    End Sub
End Class
