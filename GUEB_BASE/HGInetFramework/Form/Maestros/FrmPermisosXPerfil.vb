Imports FworkHgi
Public Class FrmPermisosXPerfil
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Public cmd As Cl_EjecutarSQL
    Public CmdTransacciones As Cl_EjecutarSQL
    Public CmdTiposDoc As Cl_EjecutarSQL
    Public CmdTiposTercero As Cl_EjecutarSQL
    Public CmdBodegas As Cl_EjecutarSQL
    Public CmdLineas As Cl_EjecutarSQL
    Public CmdConceptoPago As Cl_EjecutarSQL
    Public CmdActividades As Cl_EjecutarSQL
    Public CmdEstados As Cl_EjecutarSQL
    Public CmdTipoEventos As Cl_EjecutarSQL
    Public CmdEmpresas As Cl_EjecutarSQL
    Public CmdTransaccionesActivarDoc As Cl_EjecutarSQL
    Dim ControlesActivar(0) As Cl_Versiones.ControlesHgi
    Dim dt As DataTable
    Dim Strsql As String = ""

    ''' <summary>
    ''' Load del formulario
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub FrmPermisosXPerfil_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmd = New Cl_EjecutarSQL
        CmdTransacciones = New Cl_EjecutarSQL
        CmdTiposDoc = New Cl_EjecutarSQL
        CmdTiposTercero = New Cl_EjecutarSQL
        CmdBodegas = New Cl_EjecutarSQL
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
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10522")
            Case 2
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20522")
            Case 3
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "30522")
            Case 4
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40522")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10522")

        End Select


        cmd.da.UpdateCommand = cmd.SqlUpdate
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Opcion", SqlDbType.NVarChar, 50, "Opcion"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Perfil", SqlDbType.NVarChar, 50, "Perfil"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Activado", SqlDbType.Bit, 8, "Activado"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Editar", SqlDbType.Bit, 8, "Editar"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Ingresar", SqlDbType.Bit, 8, "Ingresar"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Eliminar", SqlDbType.Bit, 8, "Eliminar"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Anular", SqlDbType.Bit, 8, "Anular"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Imprimir", SqlDbType.Bit, 8, "Imprimir"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Gestion", SqlDbType.Bit, 8, "Gestion"))
        cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Servicios", SqlDbType.Bit, 8, "Servicios"))
        cmd.SqlUpdate.CommandText = "Update TblOpcXPerfil " & vbCrLf
        cmd.SqlUpdate.CommandText += "set Activado=@Activado" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Ingresar=@Ingresar" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Editar=@Editar" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Eliminar=@Eliminar" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Anular=@Anular" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Imprimir=@Imprimir" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Gestion=@Gestion" & vbCrLf
        cmd.SqlUpdate.CommandText += ",Servicios=@Servicios" & vbCrLf
        cmd.SqlUpdate.CommandText += "Where Opcion=@Opcion and Perfil=@Perfil" & vbCrLf
        'Me.TabExtrasAdm.PageVisible = False

        'Select Case Cl_VariablesGlobales.IdAplicativo
        '    Case 1, 4
        '        Me.TabExtrasAdm.PageVisible = True
        'End Select
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    ''' <summary>
    ''' Cargar los usuarios para este perfil
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarOpcionesXPerfil()

        Strsql = ""
        Strsql += "Select TblOpcXPerfil.Opcion,TblOpcXPerfil.Perfil"
        Strsql += ",TblOpciones.Descripcion" & vbCrLf
        Strsql += ",TblOpciones.OpcionPadre" & vbCrLf
        Strsql += ",TblOpciones.IdImagen" & vbCrLf
        Strsql += ",TblOpcXPerfil.Activado as Activado" & vbCrLf
        Strsql += ",TblOpcXPerfil.Editar" & vbCrLf
        Strsql += ",TblOpcXPerfil.Ingresar" & vbCrLf
        Strsql += ",TblOpcXPerfil.Eliminar" & vbCrLf
        Strsql += ",TblOpcXPerfil.Anular" & vbCrLf
        Strsql += ",TblOpcXPerfil.Imprimir" & vbCrLf
        Strsql += ",TblOpcXPerfil.Gestion" & vbCrLf
        Strsql += ",TblOpcXPerfil.Servicios" & vbCrLf
        Strsql += "From TblOpcXPerfil" & vbCrLf
        Strsql += "Inner Join TblOpciones on tblopciones.IdOpcion = TblOpcXPerfil.Opcion  and TblOpciones.Aplicacion = TblOpcXPerfil.Aplicacion" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And TblOpciones.Edicion in(" & Cl_Versiones.OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")"
        Strsql += "And Edicion in(" & Cl_Versiones.OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
        Strsql += "And TblOpciones.Aplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
        'Strsql += "And Edicion = 1" & vbCrLf
        Strsql += "Order by opcion" & vbCrLf

        Try
            ArbolOpciones.DataSource = Nothing
            ArbolOpciones.DataSource = cmd.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

            If cmd.ds.Tables(0).Rows.Count > 0 Then
                'Formato de las columnas

                ArbolOpciones.Columns("Perfil").Visible = False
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

                CargarTransaccionesXPerfil(1)
                CargarTiposTerceroXPerfil(2)
                CargarBodegasXPerfil(3)
                CargarTiposDocXPerfil(4)
                CargarlineasXPerfil(5)
                CargarConceptosPagoXPerfil(6)
                CargarActividadesXPerfil(7)
                CargarEstado(8)
                CargarTipoEventos(9)
                CargarEmpresas()
                CargarTransaccionesActivarDoc(11)

                ArbolOpciones.Focus()
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub CargarTransaccionesXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntEstadoDoc as Estado" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Activado as Consultar" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Editar" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Ingresar" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Eliminar" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Anular" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Imprimir" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Gestion" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Seguimiento" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo =" & PTipo

        DgrTransacciones.DataSource = Nothing
        DgrTransacciones.DataSource = CmdTransacciones.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        CmdTransacciones.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdTransacciones.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdTransacciones.ds.Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
        CmdTransacciones.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrTransacciones
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTransacciones"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTransacciones", 2)
            .GridView1.Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadoDocumento", 2)
            .GridView1.Columns("StrValor").Width = 270
            .GridView1.Columns("StrValor").Caption = "Transacción"
            'DgrTransacciones.AltoAnchoGrid(900, 900, 5)
        End With

        'HgiGridTransacciones.GridView1.BestFitColumns()

    End Sub
    Private Sub CargarTiposDocXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        ' Strsql += ",TblOpcExtrasXPerfil.Activado as Consultar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Editar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Ingresar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Eliminar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Anular" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Imprimir" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Gestion" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrTiposDoc.DataSource = Nothing
        DgrTiposDoc.DataSource = CmdTiposDoc.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        CmdTiposDoc.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdTiposDoc.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdTiposDoc.ds.Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
        CmdTiposDoc.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrTiposDoc
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTiposDoc"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposDoc", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Tipo"
            DgrTiposDoc.AltoAnchoGrid(600, 600, 4)
        End With

    End Sub

    Private Sub CargarTiposTerceroXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrTiposTercero.DataSource = Nothing
        DgrTiposTercero.DataSource = CmdTiposTercero.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        CmdTiposTercero.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdTiposTercero.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdTiposTercero.ds.Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
        CmdTiposTercero.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrTiposTercero
            .Width = 270
            .Width = 280

            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTiposTercero"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposTercero", 2)
            .GridView1.Columns("StrValor").Caption = "Tipo Tercero"
            .GridView1.Columns("StrValor").Width = .Width - 55
            DgrTiposTercero.AltoAnchoGrid(600, 600, 4)
        End With

        'HgiGridTiposTercero.GridView1.BestFitColumns()

    End Sub

    Private Sub CargarBodegasXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Activado as Consultar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Editar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Ingresar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Eliminar" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Anular" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Imprimir" & vbCrLf
        'Strsql += ",TblOpcExtrasXPerfil.Gestion" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrBodegas.DataSource = Nothing
        DgrBodegas.DataSource = CmdBodegas.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        CmdBodegas.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdBodegas.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdBodegas.ds.Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
        CmdBodegas.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrBodegas
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblBodegas"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblBodegas", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Bodega"
            DgrBodegas.AltoAnchoGrid(600, 600, 4)
        End With

        'HgiGridTransacciones.GridView1.BestFitColumns()

    End Sub

    Private Sub CargarlineasXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrLineas.DataSource = Nothing
        DgrLineas.DataSource = CmdLineas.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        CmdLineas.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdLineas.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdLineas.ds.Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
        CmdLineas.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrLineas
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblLineas"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblLineas", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Líneas"
            DgrLineas.AltoAnchoGrid(600, 600, 4)
        End With


    End Sub
    Private Sub CargarConceptosPagoXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrConceptoPago.DataSource = Nothing
        DgrConceptoPago.DataSource = CmdConceptoPago.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        CmdConceptoPago.ds.Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CmdConceptoPago.ds.Tables(0).Columns("IntTipo").DefaultValue = PTipo
        CmdConceptoPago.ds.Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
        CmdConceptoPago.ds.Tables(0).Columns("IntValor").DefaultValue = 0

        With DgrConceptoPago
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblConceptosPago"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblConceptosPago", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Conceptos Pago"
            DgrConceptoPago.AltoAnchoGrid(600, 600, 4)
        End With


    End Sub

    Private Sub CargarActividadesXPerfil(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrActividades.DataSource = Nothing
        DgrActividades.DataSource = CmdActividades.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        With CmdActividades.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrActividades
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblActividades"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblActividades", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Actividades"
            DgrActividades.AltoAnchoGrid(600, 600, 4)
        End With

    End Sub

    Private Sub CargarEstado(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrEstados.DataSource = Nothing
        DgrEstados.DataSource = CmdEstados.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        With CmdEstados.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrEstados
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblEstado"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEstado", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Estados"
            DgrEstados.AltoAnchoGrid(600, 600, 4)
        End With
    End Sub

    Private Sub CargarTipoEventos(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrTipoEvento.DataSource = Nothing
        DgrTipoEvento.DataSource = CmdTipoEventos.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        With CmdTipoEventos.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrTipoEvento
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTiposEvento"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposEvento", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Tipo Evento"
            DgrTipoEvento.AltoAnchoGrid(600, 600, 4)
        End With
    End Sub

    Private Sub CargarTransaccionesActivarDoc(PTipo As Integer)
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
        Strsql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
        Strsql += "From TblOpcExtrasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipo=" & PTipo

        DgrTransaccionesActivarDoc.DataSource = Nothing
        DgrTransaccionesActivarDoc.DataSource = CmdTransaccionesActivarDoc.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        With CmdTransaccionesActivarDoc.ds
            .Tables(0).Columns("IntEmpresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            .Tables(0).Columns("IntTipo").DefaultValue = PTipo
            .Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text
            .Tables(0).Columns("IntValor").DefaultValue = 0
        End With

        With DgrTransaccionesActivarDoc
            .GridView1.Columns("IntEmpresa").Visible = False
            .GridView1.Columns("IntTipo").Visible = False
            .GridView1.Columns("IntValor").Visible = False
            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("StrValor").Tag = "TblTransacciones"
            .GridView1.Columns("StrValor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTransacciones", 2)
            .GridView1.Columns("StrValor").Width = .Width - 55
            .GridView1.Columns("StrValor").Caption = "Transacciones"
            'DgrTransaccionesActivarDoc.AltoAnchoGrid(600, 600, 4)
        End With
    End Sub


    Private Sub CargarEmpresas()
        Strsql = ""
        Strsql += "Select" & vbCrLf
        Strsql += "TblEmpresasXPerfil.IntEmpresa as Codigo" & vbCrLf
        Strsql += ",TblEmpresasXPerfil.Perfil" & vbCrLf
        Strsql += " From TblEmpresasXPerfil" & vbCrLf
        Strsql += "Where Perfil='" & HgiCTPerfil.TxtClave.Text & "'" & vbCrLf



        DgrEmpresas.DataSource = Nothing
        DgrEmpresas.DataSource = CmdEmpresas.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

        With CmdEmpresas.ds

            .Tables(0).Columns("Perfil").DefaultValue = HgiCTPerfil.TxtClave.Text

        End With

        With DgrEmpresas


            .GridView1.Columns("Perfil").Visible = False
            .GridView1.Columns("Codigo").Tag = "TblEmpresas"
            '.GridView1.Columns("Codigo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEmpresas", 2)
            '.GridView1.Columns("Empresa").Width = .Width - 55
            '.GridView1.Columns("Codigo").Caption = "Empresas"
            .AltoAnchoGrid(600, 600, 4)
        End With
    End Sub
    ''' <summary>
    ''' Guardar cambios realizados en la opcion
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Guardar()
        cmd.ActualizarDatosVariasTablas()
        CmdTransacciones.GrabarGrid()
        CmdTiposDoc.GrabarGrid()
        CmdTiposTercero.GrabarGrid()
        CmdBodegas.GrabarGrid()
        CmdLineas.GrabarGrid()
        CmdConceptoPago.GrabarGrid()
        CmdActividades.GrabarGrid()
        CmdEstados.GrabarGrid()
        CmdTipoEventos.GrabarGrid()
        CmdEmpresas.GrabarGrid()
        CmdTransaccionesActivarDoc.GrabarGrid()
    End Sub

    ''' <summary>
    ''' Cuando cambian de perfil
    ''' </summary>
    ''' <param name="Sender"></param>
    ''' <remarks></remarks>
    Private Sub HgiCTPerfil_TeclaEnter(ByVal Sender As Object) Handles HgiCTPerfil.TeclaEnter
        CargarOpcionesXPerfil()

        If Trim(HgiCTPerfil.TxtClave.Text) <> String.Empty Then
            BtnDuplicar.Enabled = True
        End If

    End Sub

    ''' <summary>
    ''' Acción de gauardar
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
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
            Try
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
                        Else
                            Exit For
                        End If
                    Next
                End If
            Catch ex As Exception

            End Try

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



        'Verificar el nivel para activar el consultar
        Select Case Nodo.Level
            Case 0
                Valor2 = valor3

            Case 1
                Nodo.ParentNode.SetValue("Activado", Valor2)
            Case 2
                Nodo.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)

            Case 3
                Nodo.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
            Case 4
                Nodo.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
            Case 5
                Nodo.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
                Nodo.ParentNode.ParentNode.ParentNode.ParentNode.ParentNode.SetValue("Activado", Valor2)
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

    Private Sub DgrTiposTercero_SizeChanged(sender As Object, e As EventArgs) Handles DgrTiposTercero.Resize
        DgrBodegas.Left = DgrTiposTercero.Left + DgrTiposTercero.Width + 5
        DgrBodegas.Width = DgrTiposTercero.Width
    End Sub


    Private Sub DgrBodegas_Resize(sender As Object, e As EventArgs) Handles DgrBodegas.Resize
        DgrTiposDoc.Left = DgrBodegas.Left + DgrBodegas.Width + 5
        DgrTiposDoc.Width = DgrBodegas.Width
    End Sub

    Private Sub btnDuplicar_Click(sender As Object, e As EventArgs) Handles BtnDuplicar.Click
        Dim Perfil As String = ""

        If Cl_FuncionesBD.ValidarPerfil(HgiCTPerfil.TxtClave.Text) = False Then
            Cl_FuncionesForms.MensajeCritico("El perfil " & HgiCTPerfil.TxtClave.Text & " no existe. Valide porfavor.")
            HgiCTPerfil.Focus()
            Exit Sub
        End If

        Perfil = InputBox("Ingrese el perfil del cual desea copiar los permisos", "Selección Perfil")

        If Perfil = "" Then
            Exit Sub
        End If

        If Cl_FuncionesBD.ValidarPerfil(Perfil) = False Then
            Cl_FuncionesForms.MensajeCritico("El perfil " & Perfil & " no existe. Valide porfavor.")
            Exit Sub
        End If

        If MsgBox("Esta seguro de duplicar los permisos para este perfil?", vbYesNo, "") = vbYes Then
            Cl_Funciones.IniciarBarrarProgreso("... Copiando Permisos ... ", True, False)
            If Cl_FuncionesBD.DuplicarPermisos(HgiCTPerfil.TxtClave.Text, Perfil, 0) Then
                CargarOpcionesXPerfil()
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeInforma("Permisos duplicados correctamente.")
            Else
                Cl_FuncionesForms.MensajeCritico("No fue posible duplicar los permisos.")
            End If
        End If
    End Sub

    Private Sub HgiCTPerfil_CambiaCodigo(Sender As Object) Handles HgiCTPerfil.CambiaCodigo
        If Trim(HgiCTPerfil.TxtClave.Text) = String.Empty Then
            BtnDuplicar.Enabled = False
        Else
            BtnDuplicar.Enabled = True
        End If
    End Sub
End Class