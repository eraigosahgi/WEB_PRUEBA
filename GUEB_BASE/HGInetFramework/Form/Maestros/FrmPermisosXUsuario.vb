Imports DevExpress.XtraEditors

Public Class FrmPermisosXUsuario
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Public Cmd As Cl_EjecutarSQL
	Public CmdTransacciones As Cl_EjecutarSQL
	Public CmdTiposTercero As Cl_EjecutarSQL
	Public CmdBodegas1 As Cl_EjecutarSQL
	Public CmdTiposDoc As Cl_EjecutarSQL
	Public CmdLineas As Cl_EjecutarSQL
    Public CmdConceptoPago As Cl_EjecutarSQL
    Public CmdActividades As Cl_EjecutarSQL
    Public CmdEstados As Cl_EjecutarSQL
    Public CmdTipoEventos As Cl_EjecutarSQL
    Public CmdEmpresas As Cl_EjecutarSQL
    Public CmdTransaccionesActivarDoc As Cl_EjecutarSQL
    Dim ControlesActivar(0) As Cl_Versiones.ControlesHgi

	Dim dt As DataTable
	Dim sql As String = ""

	Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Dim Strsql As String
		Cmd = New Cl_EjecutarSQL
		CmdTransacciones = New Cl_EjecutarSQL
		CmdBodegas1 = New Cl_EjecutarSQL
		CmdTiposDoc = New Cl_EjecutarSQL
		CmdTiposTercero = New Cl_EjecutarSQL
		CmdLineas = New Cl_EjecutarSQL
		CmdConceptoPago = New Cl_EjecutarSQL
        CmdActividades = New Cl_EjecutarSQL
        CmdEstados = New Cl_EjecutarSQL
        CmdTipoEventos = New Cl_EjecutarSQL
        CmdEmpresas = New Cl_EjecutarSQL
        CmdTransaccionesActivarDoc = New Cl_EjecutarSQL
        ControlesActivar(0).pcontrol = Me.BtnGuardar
		ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar


		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 1
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10512")
			Case 2
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20512")
			Case 3
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "30512")
			Case 4
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40512")
			Case Else
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10512")

		End Select

		Cmd.da.UpdateCommand = Cmd.SqlUpdate
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Opcion", SqlDbType.NVarChar, 50, "Opcion"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Usuario", SqlDbType.NVarChar, 50, "Usuario"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@activado", SqlDbType.Bit, 8, "Activado"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Editar", SqlDbType.Bit, 8, "Editar"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Ingresar", SqlDbType.Bit, 8, "Ingresar"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Eliminar", SqlDbType.Bit, 8, "Eliminar"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Anular", SqlDbType.Bit, 8, "Anular"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Imprimir", SqlDbType.Bit, 8, "Imprimir"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Gestion", SqlDbType.Bit, 8, "Gestion"))
		Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Servicios", SqlDbType.Bit, 8, "Servicios"))
		Strsql = "Update TblOpcXUsuario" & vbCrLf
		Strsql += "Set Activado=@Activado" & vbCrLf
		Strsql += ",Ingresar=@Ingresar" & vbCrLf
		Strsql += ",Editar=@Editar" & vbCrLf
		Strsql += ",Eliminar=@Eliminar" & vbCrLf
		Strsql += ",Anular=@Anular" & vbCrLf
		Strsql += ",Imprimir=@Imprimir" & vbCrLf
		Strsql += ",Gestion=@Gestion" & vbCrLf
		Strsql += ",Servicios=@Servicios" & vbCrLf
		Strsql += "Where Opcion=@Opcion" & vbCrLf
		Strsql += "and Usuario=@Usuario" & vbCrLf

		Cmd.SqlUpdate.CommandText = Strsql
        'Me.TabExtrasAdm.PageVisible = False
        'Select Case Cl_VariablesGlobales.IdAplicativo
        '	Case 1, 4
        '		Me.TabExtrasAdm.PageVisible = True
        'End Select


        Cl_FuncionesForms.CentrarForma(Me)
	End Sub

	''' <summary>
	''' Cargar los usuarios para este perfil
	''' </summary>
	''' <remarks></remarks>
	Private Sub CargarOpcionesXUsuario()
		Try

			sql = ""
            sql = "Select TblOpcXUsuario.Opcion,TblOpcXUsuario.Usuario" & vbCrLf
            sql += ",TblOpciones.Descripcion" & vbCrLf
			sql += ",TblOpciones.OpcionPadre" & vbCrLf
			sql += ",TblOpciones.IdImagen" & vbCrLf
			sql += ",TblOpcXUsuario.Activado as Activado"
			sql += ",TblOpcXUsuario.Editar" & vbCrLf
			sql += ",TblOpcXUsuario.Ingresar"
			sql += ",TblOpcXUsuario.Eliminar" & vbCrLf
			sql += ",TblOpcXUsuario.Anular"
			sql += ",TblOpcXUsuario.Imprimir" & vbCrLf
			sql += ",TblOpcXUsuario.Gestion" & vbCrLf
			sql += ",TblOpcXUsuario.Servicios" & vbCrLf
			sql += "From TblOpcXUsuario" & vbCrLf
            sql += "Inner Join TblOpciones on tblopciones.IdOpcion = TblOpcXUsuario.Opcion  and TblOpciones.Aplicacion = TblOpcXUsuario.Aplicacion" & vbCrLf
            sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
			sql += "And TblOpciones.Edicion in(" & Cl_Versiones.OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
			sql += "And TblOpciones.Aplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
			sql += "Order by opcion"

			'Formato de las columnas
			ArbolOpciones.DataSource = Nothing
			ArbolOpciones.DataSource = Cmd.SelectSqlDataSet(sql, "tb1").Tables("tb1")

			If Cmd.ds.Tables(0).Rows.Count > 0 Then

				'Formato de las columnas
				ArbolOpciones.Columns("Usuario").Visible = False
				ArbolOpciones.Columns("Descripcion").OptionsColumn.AllowEdit = False

				ArbolOpciones.Columns("Activado").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Editar").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Ingresar").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Eliminar").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Anular").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Imprimir").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Gestion").ColumnEdit = RepositoryItemCheckEdit1
				ArbolOpciones.Columns("Servicios").ColumnEdit = RepositoryItemCheckEdit1

				ArbolOpciones.Columns("Descripcion").Caption = "Opción"
				ArbolOpciones.Columns("Ingresar").Caption = "Crear"
				ArbolOpciones.Columns("Editar").Caption = "Modificar"
				ArbolOpciones.Columns("Activado").Caption = "Consultar"
				ArbolOpciones.Nodes.Item(0).Expanded = True
				ArbolOpciones.BestFitColumns()
				CargarTiposXUsuario()

				ArbolOpciones.Focus()
			Else
				Dim usuario As String = Cl_FuncionesBD.GetUsuarioCampoString(HgiCTUsuario.TxtClave.Text, "StrIdUsuario")

				If usuario <> Nothing Then
					Cl_Funciones.IniciarBarrarProgreso("... Creando Opciones del usuario ... ", True, False)
					Cl_Versiones.IngresarOpcionesXUsuario(HgiCTUsuario.TxtClave.Text)
					Cl_Funciones.PararBarraProgreso()
					CargarOpcionesXUsuario()
				Else
					Cl_FuncionesForms.MensajeCritico("No existe el usuario ingresado.")
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Private Sub CargarTiposXUsuario()
		CargarTransaccionesXUsuario1(1)
		CargarTiposTerceroXUsuario1(2)
		CargarBodegasXUsuario1(3)
		CargarTiposDocXUsuario1(4)
		CargarlineasXUsuario(5)
        CargarConceptosPagoXUsuario(6)
        CargarActividadesXUsuario(7)
        CargarEstadosXUsuario(8)
        CargarTipoEventosXUsuario(9)
        CargarTransaccionesActivarDoc(11)
        CargarEmpresasXUsurio()
    End Sub

	Private Sub CargarTransaccionesXUsuario1(PTipo As Integer)
		sql = ""
		sql += "Select" & vbCrLf
		sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.StrValor as Transaccion" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntEstadoDoc as Estado" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.Activado as Consultar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Editar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Ingresar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Eliminar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Anular" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Imprimir" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Gestion" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Seguimiento" & vbCrLf
		sql += "From TblOpcExtrasXUsuario" & vbCrLf
		sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
		sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo

		DgrTransacciones.DataSource = Nothing
		DgrTransacciones.DataSource = CmdTransacciones.SelectSqlDataSet(sql, "tb1").Tables("tb1")

		CmdTransacciones.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CmdTransacciones.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
		CmdTransacciones.ds.Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
		CmdTransacciones.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrTransacciones
			.GridView1.Columns("IntEmpresa").Visible = False
			.GridView1.Columns("IntTipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("Usuario").Visible = False
			.GridView1.Columns("Transaccion").Tag = "TblTransacciones"
			.GridView1.Columns("Transaccion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTransacciones", 2)
            .GridView1.Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadoDocumento", 2)
            '.GridView1.Columns("StrValor").Caption = "Transacción"
            .GridView1.Columns("Transaccion").Width = 270
            'DgrTransacciones.AltoAnchoGrid(900, 700, 4)
        End With

		'HgiGridTransacciones.GridView1.BestFitColumns()

	End Sub
	Private Sub CargarTiposTerceroXUsuario1(PTipo As Integer)
		sql = ""
		sql += "Select" & vbCrLf
		sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
		sql += "From TblOpcExtrasXUsuario" & vbCrLf
		sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
		sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo

		DgrTiposTercero.DataSource = Nothing
		DgrTiposTercero.DataSource = CmdTiposTercero.SelectSqlDataSet(sql, "tb1").Tables("tb1")

		CmdTiposTercero.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CmdTiposTercero.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
		CmdTiposTercero.ds.Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
		CmdTiposTercero.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrTiposTercero
			.GridView1.Columns("IntEmpresa").Visible = False
			.GridView1.Columns("IntTipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("Usuario").Visible = False
			.GridView1.Columns("StrValor").Tag = "TblTiposTercero"
			.GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposTercero", 2)
			.GridView1.Columns("StrValor").Caption = "Tipo Tercero"
			.GridView1.Columns("StrValor").Width = .Width - 55
            DgrTiposTercero.AltoAnchoGrid(600, 600, 4)
        End With

		'HgiGridTiposTercero.GridView1.BestFitColumns()

	End Sub
	Private Sub CargarBodegasXUsuario1(PTipo As Integer)
		sql = ""
		sql += "Select" & vbCrLf
		sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.StrValor as Bodega" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Activado as Consultar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Editar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Ingresar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Eliminar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Anular" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Imprimir" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Gestion" & vbCrLf
		sql += "From TblOpcExtrasXUsuario" & vbCrLf
		sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
		sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo

		DgrBodegas.DataSource = Nothing
		DgrBodegas.DataSource = CmdBodegas1.SelectSqlDataSet(sql, "tb1").Tables("tb1")

		CmdBodegas1.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CmdBodegas1.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
		CmdBodegas1.ds.Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
		CmdBodegas1.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrBodegas
			.GridView1.Columns("IntEmpresa").Visible = False
			.GridView1.Columns("IntTipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("Usuario").Visible = False
			.GridView1.Columns("Bodega").Tag = "TblBodegas"
			.GridView1.Columns("Bodega").ColumnEdit = Cl_Funciones.GetHgiLookup("TblBodegas", 2)
			'.GridView1.Columns("StrValor").Caption = "Transacción"
			.GridView1.Columns("Bodega").Width = .Width - 55
            DgrBodegas.AltoAnchoGrid(600, 600, 4)
        End With

		'HgiGridTransacciones.GridView1.BestFitColumns()

	End Sub
	Private Sub CargarTiposDocXUsuario1(PTipo As Integer)
		sql = ""
		sql += "Select" & vbCrLf
		sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Activado as Consultar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Editar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Ingresar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Eliminar" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Anular" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Imprimir" & vbCrLf
		'sql += ",TblOpcExtrasXUsuario.Gestion" & vbCrLf
		sql += "From TblOpcExtrasXUsuario" & vbCrLf
		sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
		sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo

		DgrTiposDoc.DataSource = Nothing
		DgrTiposDoc.DataSource = CmdTiposDoc.SelectSqlDataSet(sql, "tb1").Tables("tb1")

		CmdTiposDoc.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CmdTiposDoc.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
		CmdTiposDoc.ds.Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
		CmdTiposDoc.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrTiposDoc

			.GridView1.Columns("IntEmpresa").Visible = False
			.GridView1.Columns("IntTipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("Usuario").Visible = False
			.GridView1.Columns("StrValor").Tag = "TblTiposDoc"
			.GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposDoc", 2)
			.GridView1.Columns("StrValor").Width = .Width - 55
			.GridView1.Columns("StrValor").Caption = "Tipo"
            DgrTiposDoc.AltoAnchoGrid(600, 600, 4)




        End With

	End Sub
	Private Sub CargarlineasXUsuario(PTipo As Integer)
		sql = ""
		sql += "Select" & vbCrLf
		sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
		sql += "From TblOpcExtrasXUsuario" & vbCrLf
		sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
		sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo

		DgrLineas.DataSource = Nothing
		DgrLineas.DataSource = CmdLineas.SelectSqlDataSet(sql, "tb1").Tables("tb1")

		CmdLineas.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CmdLineas.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
		CmdLineas.ds.Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
		CmdLineas.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrLineas
			.GridView1.Columns("IntEmpresa").Visible = False
			.GridView1.Columns("IntTipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("Usuario").Visible = False
			.GridView1.Columns("StrValor").Tag = "TblLineas"
			.GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblLineas", 2)
			.GridView1.Columns("StrValor").Width = .Width - 55
			.GridView1.Columns("StrValor").Caption = "Líneas"
            DgrLineas.AltoAnchoGrid(600, 600, 4)
        End With


	End Sub
    Private Sub CargarConceptosPagoXUsuario(PTipo As Integer)
        sql = ""
        sql += "Select" & vbCrLf
        sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
        sql += "From TblOpcExtrasXUsuario" & vbCrLf
        sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
        sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        sql += "And IntTipo=" & PTipo

        DgrConceptoPago.DataSource = Nothing
        DgrConceptoPago.DataSource = CmdConceptoPago.SelectSqlDataSet(sql, "tb1").Tables("tb1")

        CmdConceptoPago.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdConceptoPago.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdConceptoPago.ds.Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
        CmdConceptoPago.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrConceptoPago
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Usuario").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblConceptosPago"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblConceptosPago", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Conceptos Pago"
            DgrConceptoPago.AltoAnchoGrid(600, 600, 4)
        End With


    End Sub

    Private Sub CargarActividadesXUsuario(PTipo As Integer)
        sql = ""
        sql += "Select" & vbCrLf
        sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
        sql += "From TblOpcExtrasXUsuario" & vbCrLf
        sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
        sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        sql += "And IntTipo=" & PTipo

        DgrActividades.DataSource = Nothing
        DgrActividades.DataSource = CmdActividades.SelectSqlDataSet(sql, "tb1").Tables("tb1")
        With CmdActividades.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrActividades
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Usuario").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblActividades"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblActividades", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Actividades"
            DgrActividades.AltoAnchoGrid(600, 600, 4)
        End With


    End Sub

    Private Sub CargarEstadosXUsuario(PTipo As Integer)
        sql = ""
        sql += "Select" & vbCrLf
        sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
        sql += "From TblOpcExtrasXUsuario" & vbCrLf
        sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
        sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        sql += "And IntTipo=" & PTipo

        DgrEstados.DataSource = Nothing
        DgrEstados.DataSource = CmdEstados.SelectSqlDataSet(sql, "tb1").Tables("tb1")
        With CmdEstados.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrEstados
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Usuario").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblEstado"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEstado", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Estados"
            DgrEstados.AltoAnchoGrid(600, 600, 4)
        End With


    End Sub


    Private Sub CargarTipoEventosXUsuario(PTipo As Integer)
        sql = ""
        sql += "Select" & vbCrLf
        sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
        sql += "From TblOpcExtrasXUsuario" & vbCrLf
        sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
        sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        sql += "And IntTipo=" & PTipo


        DgrTipoEvento.DataSource = Nothing
        DgrTipoEvento.DataSource = CmdTipoEventos.SelectSqlDataSet(sql, "tb1").Tables("tb1")
        With CmdTipoEventos.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrTipoEvento
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Usuario").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTiposEvento"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposEvento", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "TblTipos Evento"
            DgrTipoEvento.AltoAnchoGrid(600, 600, 4)
        End With

    End Sub

    Private Sub CargarTransaccionesActivarDoc(PTipo As Integer)
        sql = ""
        sql += "Select" & vbCrLf
        sql += "TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.StrValor" & vbCrLf
        sql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
        sql += "From TblOpcExtrasXUsuario" & vbCrLf
        sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
        sql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        sql += "And IntTipo=" & PTipo


        DgrTransaccionesActivarDoc.DataSource = Nothing
        DgrTransaccionesActivarDoc.DataSource = CmdTransaccionesActivarDoc.SelectSqlDataSet(sql, "tb1").Tables("tb1")
        With CmdTransaccionesActivarDoc.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrTransaccionesActivarDoc
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Usuario").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTransacciones"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTransacciones", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Transacciones"
            DgrTransaccionesActivarDoc.AltoAnchoGrid(600, 600, 4)
        End With

    End Sub


    Private Sub CargarEmpresasXUsurio()
        sql = ""
        sql += "Select" & vbCrLf
        sql += "TblEmpresasXUsuario.IntEmpresa as Codigo" & vbCrLf
        sql += ",TblEmpresasXUsuario.Usuario" & vbCrLf
        sql += "from TblEmpresasXUsuario" & vbCrLf
        sql += "Where Usuario='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf



        DgrEmpresas.DataSource = Nothing
        DgrEmpresas.DataSource = CmdEmpresas.SelectSqlDataSet(sql, "tb1").Tables("tb1")
        With CmdEmpresas.ds
            .Tables(0).Columns("Usuario").DefaultValue = HgiCTUsuario.TxtClave.Text
        End With

        With DgrEmpresas

            .GridView1.Columns("Usuario").Visible = False
            .GridView1.Columns("Codigo").Tag = "TblEmpresas"
            '.GridView1.Columns("Codigo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEmpresas", 2)
            '.GridView1.Columns("Codigo").Width = .Width - 55
            '.GridView1.Columns("Codigo").Caption = "Empresas"
            DgrEmpresas.AltoAnchoGrid(600, 600, 4)
        End With

    End Sub

    ''' <summary>
    ''' Guardar cambios realizados en la opcion
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Guardar()
		Cmd.ActualizarDatosVariasTablas()
		CmdTransacciones.GrabarGrid()
		CmdBodegas1.GrabarGrid()
		CmdTiposTercero.GrabarGrid()
		CmdTiposDoc.GrabarGrid()
		CmdLineas.GrabarGrid()
        CmdConceptoPago.GrabarGrid()
        CmdActividades.GrabarGrid()
        CmdEstados.GrabarGrid()
        CmdTipoEventos.GrabarGrid()
        CmdEmpresas.GrabarGrid()
        CmdTransaccionesActivarDoc.GrabarGrid()
    End Sub

	Private Sub HgiCTUsuario_TeclaEnter(ByVal Sender As Object) Handles HgiCTUsuario.TeclaEnter
        CargarOpcionesXUsuario()

        If Trim(HgiCTUsuario.TxtClave.Text) <> String.Empty Then
            BtnDuplicar.Enabled = True
        End If
    End Sub

	Private Sub BtnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGuardar.Click
		Guardar()
        Cl_FuncionesForms.MensajeSatisfactorio("El registro se actualizó correctamente")
	End Sub

	''' <summary>
	''' Cuando cambian el valor de una celda
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub ArbolOpciones_CellValueChanged(ByVal sender As Object, ByVal e As DevExpress.XtraTreeList.CellValueChangedEventArgs) Handles ArbolOpciones.CellValueChanged
		ActivarOpciones(e.Node, e.Column.FieldName)
	End Sub

	''' <summary>
	''' Activa las diferentes opciones dependiendo del nivel
	''' </summary>
	''' <param name="Nodo"></param>
	''' <param name="Columna"></param>
	''' <remarks></remarks>
	Private Sub ActivarOpciones(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode, ByVal Columna As String)
		Dim i As Integer = 0
		If Nodo.Nodes.Count > 0 Then
			Cl_Funciones.IniciarBarrarProgreso(" ... Modificando Opciones ... ", True, False)
			For i = 0 To Nodo.Nodes.Count - 1
				Nodo.Nodes.Item(i).SetValue(Columna, Nodo.GetValue(Columna))
				ActivarNodos(Nodo.Nodes.Item(i), Columna)
			Next
			If Columna <> "Activado" Then
				ActivarNodoPadre(Nodo, Columna)
			End If
		Else
			If Columna <> "Activado" Then
				ActivarNodoPadre(Nodo, Columna)
			End If
		End If
		Cl_Funciones.PararBarraProgreso()
	End Sub

	''' <summary>
	''' Activa cada nodo en particular
	''' </summary>
	''' <param name="Nodo"></param>
	''' <param name="Columna"></param>
	''' <remarks></remarks>
	Private Sub ActivarNodos(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode, ByVal Columna As String)
		Dim i As Integer = 0
		If Nodo.Nodes.Count > 0 Then
			Nodo.SetValue(Columna, Nodo.ParentNode.GetValue(Columna))
			If Nodo.ParentNode.GetValue(Columna) Then
				Nodo.SetValue("Activado", True)
			End If
			For i = 0 To Nodo.Nodes.Count - 1
				ActivarNodos(Nodo.Nodes.Item(i), Columna)
			Next
		Else
			Nodo.SetValue(Columna, Nodo.ParentNode.GetValue(Columna))
			If Nodo.ParentNode.GetValue(Columna) Then
				Nodo.SetValue("Activado", True)
			End If
		End If
	End Sub

	''' <summary>
	''' Activas los hijos del nodo padre
	''' </summary>
	''' <param name="Nodo"></param>
	''' <param name="Columna"></param>
	''' <remarks></remarks>
	Private Sub ActivarNodoPadre(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode, ByVal Columna As String)
		Dim i As Integer = 0
		Dim j As Integer = 0
		Dim Valor2 As Boolean 'Si almenos hay una opcion activada
		Dim valor3 As Boolean

		'Verificar si los nodos tienen almenos una opcion activada

		If Nodo.Nodes.Count > 0 Then
			For j = 0 To Nodo.Nodes.Count - 1
				Valor2 = Nodo.Nodes.Item(j).GetValue("Editar")
				If Not Valor2 Then
					Valor2 = Nodo.Nodes.Item(j).GetValue("Ingresar")
					If Not Valor2 Then
						Valor2 = Nodo.Nodes.Item(j).GetValue("Eliminar")
						If Not Valor2 Then
							Valor2 = Nodo.Nodes.Item(j).GetValue("Anular")
							If Not Valor2 Then
								Valor2 = Nodo.Nodes.Item(j).GetValue("Imprimir")
								If Not Valor2 Then
									Valor2 = Nodo.Nodes.Item(j).GetValue("Gestion")
									If Not Valor2 Then
										Valor2 = Nodo.Nodes.Item(j).GetValue("Servicios")
									Else
										Exit For
									End If
								Else
									Exit For
								End If
							Else
								Exit For
							End If
						Else
							Exit For
						End If
					Else
						Exit For
					End If
				Else
					Exit For
				End If
			Next
		Else

			If Nodo.ParentNode.Nodes.Count > 0 Then
				For j = 0 To Nodo.ParentNode.Nodes.Count - 1
					Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Editar")
					If Not Valor2 Then
						Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Ingresar")
						If Not Valor2 Then
							Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Eliminar")
							If Not Valor2 Then
								Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Anular")
								If Not Valor2 Then
									Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Imprimir")
									If Not Valor2 Then
										Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Gestion")
										If Not Valor2 Then
											Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Activado")
											If Not Valor2 Then
												Valor2 = Nodo.ParentNode.Nodes.Item(j).GetValue("Servicios")
											Else
												Exit For
											End If
										Else
											Exit For
										End If
									Else
										Exit For
									End If
								Else
									Exit For
								End If
							Else
								Exit For
							End If
						Else
							Exit For
						End If
					Else
						Exit For
					End If
				Next
			End If
		End If


		'Estado del nodo 
		valor3 = Nodo.GetValue("Editar")
		If Not valor3 Then
			valor3 = Nodo.GetValue("Ingresar")
			If Not valor3 Then
				valor3 = Nodo.GetValue("Eliminar")
				If Not valor3 Then
					valor3 = Nodo.GetValue("Anular")
					If Not valor3 Then
						valor3 = Nodo.GetValue("Imprimir")
						If Not valor3 Then
							valor3 = Nodo.GetValue("Gestion")
							If Not valor3 Then
								valor3 = Nodo.GetValue("Servicios")
							End If
						End If
					End If
				End If
			End If
		End If



		'Verificar el nivel para cativar el consultar
		Select Case Nodo.Level
			Case 0
				Valor2 = valor3

			Case 2
				Nodo.ParentNode.SetValue("Activado", Valor2)
			Case 3
				Nodo.ParentNode.SetValue("Activado", Valor2)
				Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)
			Case 4
				Nodo.ParentNode.SetValue("Activado", Valor2)
				Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)
				Nodo.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
			Case 5
				Nodo.ParentNode.SetValue("Activado", Valor2)
				Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)
				Nodo.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
				Nodo.ParentNode.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
		End Select

		Dim img As Integer
		img = Nodo.GetValue("IdImagen")

		If img = 0 Then
			Nodo.SetValue("Activado", Valor2)
		Else
			Nodo.SetValue("Activado", valor3)
		End If

		If Valor2 = False Then
			If Nodo.Nodes.Count > 0 Then
				For i = 0 To Nodo.Nodes.Count - 1
					ActivarNodosPadres(Nodo.Nodes.Item(i))
				Next
			End If
		End If

		If Nodo.GetValue("Activado") = False And Valor2 = False Then
			Nodo.SetValue("Ingresar", False)
			Nodo.SetValue("Eliminar", False)
			Nodo.SetValue("Anular", False)
			Nodo.SetValue("Imprimir", False)
			Nodo.SetValue("Gestion", False)
			Nodo.SetValue("Servicios", False)
		End If
	End Sub

	''' <summary>
	''' Activa los nodos padres de los otros nodos
	''' </summary>
	''' <param name="Nodo"></param>
	''' <remarks></remarks>
	Private Sub ActivarNodosPadres(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode)
		Dim i As Integer = 0
		Nodo.SetValue("Activado", False)
		If Nodo.Nodes.Count > 0 Then
			For i = 0 To Nodo.Nodes.Count - 1
				ActivarNodosPadres(Nodo.Nodes.Item(i))
			Next
		Else
			Nodo.SetValue("Activado", False)
		End If
	End Sub

	''' <summary>
	''' Cuando cambia el chequed de cada item
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub RepositoryItemCheckEdit1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RepositoryItemCheckEdit1.CheckedChanged
		ArbolOpciones.MoveNext()
		ArbolOpciones.MovePrev()
	End Sub

    Private Sub BtnDuplicar_Click(sender As Object, e As EventArgs) Handles BtnDuplicar.Click
        Dim Usuario As String = ""

        If Cl_FuncionesBD.ValidarUsuario(HgiCTUsuario.TxtClave.Text) = False Then
            Cl_FuncionesForms.MensajeCritico("El usuario " & HgiCTUsuario.TxtClave.Text & " no existe. Valide porfavor.")
            HgiCTUsuario.Focus()
            Exit Sub
        End If

        Usuario = InputBox("Ingrese el usuario del cual desea copiar los permisos", "Selección Usuario")

        If Usuario = "" Then
            Exit Sub
        End If

        If Cl_FuncionesBD.ValidarUsuario(Usuario) = False Then
            Cl_FuncionesForms.MensajeCritico("El usuario " & Usuario & " no existe. Valide porfavor.")
            Exit Sub
        End If

        If MsgBox("Esta seguro de duplicar los permisos para este Usuario?", vbYesNo, "") = vbYes Then
            Cl_Funciones.IniciarBarrarProgreso("... Copiando Permisos ... ", True, False)
            If Cl_FuncionesBD.DuplicarPermisos(HgiCTUsuario.TxtClave.Text, Usuario, 1) Then
                CargarOpcionesXUsuario()
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeInforma("Permisos duplicados correctamente.")
            Else
                Cl_FuncionesForms.MensajeCritico("No fue posible duplicar los permisos.")
            End If
        End If
    End Sub

    Private Sub HgiCTUsuario_CambiaCodigo(Sender As Object) Handles HgiCTUsuario.CambiaCodigo
        If Trim(HgiCTUsuario.TxtClave.Text) = String.Empty Then
            BtnDuplicar.Enabled = False
        Else
            BtnDuplicar.Enabled = True
        End If
    End Sub
End Class