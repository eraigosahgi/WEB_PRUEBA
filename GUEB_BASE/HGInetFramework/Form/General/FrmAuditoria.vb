Imports Microsoft.VisualBasic.Strings
Imports FworkHgi


Public Class FrmAuditoria
    Public CMDArbol1 As New Cl_EjecutarSQL(1)
    Public CMD2 As New Cl_EjecutarSQL(1)
    Dim DtTablas As DataTable



    Private Sub FrmAuditoria_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Cl_VariablesGlobales.TerminaBorradoAuditoria = False Then
            'Cl_FuncionesForms.MensajeAdvierte("Se estan Realizando labores de mantenimiento de la auditoria. Por favor permanezca en la aplicacion")
            'e.Cancel = True
            'Cl_FuncionesBD.SetParametroCiaCampoByte("IntValAud", 0)
            'Cl_VariablesGlobales.TerminaBorradoAuditoria = True
        End If
    End Sub

    ''' <summary>
    ''' Load del Formulario
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub FrmAuditoria_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        DatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        DatFechaF.EditValue = Date.Now.Date
        DatFechaI.EditValue = Cl_FuncionesFecha.SumaFecha(DatFechaF.EditValue, DateInterval.Day, -7)
        DtTablas = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
        Dim i As Integer
        'Cl_Versiones.ActivarlaAuditoria1("0", True)
        CargarOpciones()
        'CargarAuditoria()
        Cl_Versiones.SetInformacionSistema(Me, True)
        CargarInformacionSistema()
		SetPermisosAuditoria()

        HgiArchivosInterfaz.tabla = Cl_VariablesGlobales.TablaAU1

        DtTablas = Cmd.SelectSqlDataSet(Cl_Funciones.SqlTablaAutitoria(), "TB1").Tables("TB1")
        With CboTabla
            .Properties.Items.Clear()
            .Properties.Items.Add("Todas")
            For i = 0 To DtTablas.Rows.Count - 1
                .Properties.Items.Add(DtTablas.Rows(i)("Tabla"))
            Next


        End With

    End Sub

    ''' <summary>
    ''' Cargar Opciones
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarOpciones()
        Dim SQL As String = ""
        Try

        
            SQL += "Select IdOpcion,Descripcion as Opcion,OpcionPadre,IdImagen,Auditoria" & vbCrLf
            SQL += "FROM TBLOPCIONES" & vbCrLf
            SQL += "WHERE TblOpciones.Edicion in(" & Cl_Versiones.OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
            SQL += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
            'SQL += "And IdImagen <2" & vbCrLf
            SQL += "And IntHabAuditoria =1" & vbCrLf
            SQL += "Order by IdOpcion" & vbCrLf
            ArbolOpciones.DataSource = CMDArbol1.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
            ArbolOpciones.Columns("Auditoria").ColumnEdit = RepositoryItemCheckEdit1a
            ArbolOpciones.Columns("Opcion").OptionsColumn.AllowEdit = False
            ArbolOpciones.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    ''' <summary>
    ''' Carga la auditoria del sistema
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarAuditoria()
        Dim SQL As String = ""
        Dim Condicion As String
        Condicion = "WHERE Fecha BETWEEN '" & DatFechaI.Text & " 00:00:00" & "' AND '" & DatFechaF.Text & " 23:59:00'" & vbCrLf
        'se valida si solo consulta el aplicativo  en el que se encuentra logueado
        If ChkSoloAplicativo.Checked Then
            Select Case Cl_VariablesGlobales.IdAplicativo
                Case 1, 4
                    Condicion += "AND (APLICACION = 'HgiAdmin' OR APLICACION = 'HgiPospv' OR APLICACION = 'HgiSinCo') " & vbCrLf
                Case 2
                    Condicion += "AND APLICACION = 'HgiConta'" & vbCrLf
                Case 3
                    Condicion += "AND APLICACION = 'HgiNomin'" & vbCrLf
            End Select
        End If

        'se valida se selecciono una tabla
        Select Case CboTabla.SelectedItem
            Case ""
            Case "Todas"
            Case Else
                Condicion += "AND Tabla = 'Tbl" & CboTabla.SelectedItem & "'" & vbCrLf
        End Select
        ' se valida si se busca un campo en especifico
        If TxtCampoClave.Text <> "" Then
            Condicion += "AND ValorClave Like '%" & TxtCampoClave.Text & "%'" & vbCrLf
        End If
        If CMD2.StringConnSQL <> "" Then

            SQL += "Select" & vbCrLf
            SQL += "SUBSTRING([Tabla],4,LEN(tabla)) As Tabla," & vbCrLf
            SQL += "Fecha," & vbCrLf
            SQL += "Fecha As Hora," & vbCrLf
            SQL += "Tipo," & vbCrLf
            SQL += "CampoClave," & vbCrLf
            SQL += "ValorClave," & vbCrLf
            SQL += "Campo," & vbCrLf
            SQL += "VrAnt," & vbCrLf
            SQL += "VrNuevo," & vbCrLf
            SQL += "Usuario," & vbCrLf
            SQL += "Aplicacion," & vbCrLf
            SQL += "Maquina" & vbCrLf
            SQL += "FROM " & Cl_VariablesGlobales.BaseDatosAU & vbCrLf
            SQL += Condicion & vbCrLf
          
            SQL += "ORDER BY Fecha Desc" & vbCrLf
            HgiGrid1.DataSource = Nothing
            HgiGrid1.DataSource = CMD2.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
            If CMD2.ds.Tables(0).Rows.Count > 0 Then
                HgiGrid1.GridView1.Columns("Hora").ColumnEdit = RepositoryItemTimeEdit1
            End If
            HgiGrid1.GridView1.OptionsView.ShowAutoFilterRow = True
            Me.HgiArchivosInterfaz.tabla = "SysAudit"
            Me.HgiArchivosInterfaz.Condicion = Condicion
        End If
    End Sub

    

    ''' <summary>
    ''' Cambian las opciones de la auditoria
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ArbolOpciones_CellValueChanged(ByVal sender As Object, ByVal e As DevExpress.XtraTreeList.CellValueChangedEventArgs) Handles ArbolOpciones.CellValueChanged
        Dim i As Integer = 0
        Dim opc As String = ""
        Dim act As Boolean
        opc = e.Node.GetValue("IdOpcion")
        act = e.Node.GetValue("Auditoria")

        Cl_Versiones.ActivarlaAuditoria(opc, act)

        'Ciclo para activar o desactivar todas las del nodo
        If e.Node.Nodes.Count > 0 Then
            Cl_Funciones.IniciarBarrarProgreso(" ...Actualizando Auditoría... ", True, False)
            For i = 0 To e.Node.Nodes.Count - 1

                Try
                    opc = e.Node.Nodes.Item(i).GetValue("IdOpcion")
                    act = e.Node.Nodes.Item(i).GetValue("Auditoria")
                Catch ex As Exception
                    act = False
                End Try

                e.Node.Nodes.Item(i).SetValue("Auditoria", e.Node.GetValue("Auditoria"))
                ActivarNodos(e.Node.Nodes.Item(i), opc, act)

            Next
        End If
        Cl_Funciones.PararBarraProgreso()

        'CMDArbol1.ActualizarDatosDataSet2("TB1")
        'CargarOpciones()

    End Sub

    Private Sub ActivarNodos(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode, ByVal opc As String, ByVal act As Boolean)
          Dim i As Integer = 0

          If Nodo.Nodes.Count > 0 Then
            Nodo.SetValue("Auditoria", Nodo.ParentNode.GetValue("Auditoria"))
            Cl_Versiones.ActivarlaAuditoria(opc, Nodo.ParentNode.GetValue("Auditoria"))
             If Nodo.ParentNode.GetValue("Auditoria") Then
                Nodo.SetValue("Auditoria", True)
             End If
            For i = 0 To Nodo.Nodes.Count - 1
                'opc = Nodo.GetValue(1)
                opc = Nodo.Nodes.Item(i).GetValue("IdOpcion")
                ActivarNodos(Nodo.Nodes.Item(i), opc, act)
            Next
        Else

            Nodo.SetValue("Auditoria", Nodo.ParentNode.GetValue("Auditoria"))
            'Nodo.SetValue("Auditoria", act)
            'Cl_Versiones.ActivarlaAuditoria(opc, act)
            Cl_Versiones.ActivarlaAuditoria(opc, Nodo.ParentNode.GetValue("Auditoria"))
        End If
    End Sub

    ''' <summary>
    ''' Actualizar auditoria
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BtnAct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAct.Click
        Actualizar()
    End Sub

    ''' <summary>
    ''' Actualizar auditoria
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Actualizar()
        Cl_Funciones.IniciarBarrarProgreso("Cargando Auditoria", True, False)
        CargarAuditoria()
        Cl_Versiones.SetInformacionSistema(Me, True)

        CargarInformacionSistema()
        Cl_Funciones.PararBarraProgreso()

    End Sub

    ''' <summary>
  ''' Exportar Auditoria a excel
  ''' </summary>
  ''' <param name="sender"></param>
  ''' <param name="e"></param>
  ''' <remarks></remarks>
    Private Sub BtnExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnExportar.Click
        Exportar()
        'ValidarRegistrosAuditoria1()
    End Sub
    Private Sub Exportar()
        Try
            Dim dialogo As New SaveFileDialog()
            Dim opcionXls As New DevExpress.XtraPrinting.XlsExportOptions
            opcionXls.ExportMode = DevExpress.XtraPrinting.XlsxExportMode.SingleFile
            opcionXls.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Text
            dialogo.Filter = "Archivos Excel(*.xls)|*.xls"
            dialogo.ShowDialog()
            If dialogo.FileName <> "" Then
                HgiGrid1.GridView1.ExportToXls(dialogo.FileName, opcionXls)
                If Cl_FuncionesForms.MensajeInterrogacion("Los datos se exportaron satisfactoriamente a:" & dialogo.FileName & " desea abrirlo?", False) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(dialogo.FileName)
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Carga la informacion del sistema
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarInformacionSistema()
        With Cl_VariablesGlobales.InformacionSistema
            'Servidor
            LblNombreServidor.Text = .Nservidor
            LblVersionSql.Text = .VersionSql
            LblEdicion.Text = .EdicionSql

            'Fisicas del servidor
            LblNombreEquipo.Text = .Nmaquina
            LblSO.Text = .SistemaOperativo
            LblDDtotal.Text = .TamanototalDD
            LblDDDisp.Text = .TamanoLibreDD
            LblMemoriaTotal.Text = .MemoriaFisicaTotal
            LblMemoriaDisp.Text = .MemoriaFisicaDisponible

            'Base de datos
            LblNombreDB.Text = .NombreBD
            LblTamanoBD.Text = .TamanoBD
            LblTamanoMaxBD.Text = .TmaximoBD
            LblTamanoAuditoria.Text = .TamanoAuditoria
            'LblTotalFilas.Text = .NroRegistrosAuditoria
            LblTotalFilas.Text = Format(Cl_FuncionesBD.RegistrosTabla(Cl_VariablesGlobales.TablaAU1), "#,###")
            LablTotalUsuariosCon.Text = Cl_Versiones.NroUsuariosConectados(LablTotalUsuariosCon)
        End With
    End Sub

    

    
    
    ''' <summary>
    ''' Permisos Sobre la auditoria
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SetPermisosAuditoria()
        Dim dtpermisos As DataTable
        Dim i, j, n, editar, ingresar, eliminar, anular, imprimir As Integer
        dtpermisos = Cl_Versiones.OpcionesxForm("10535")
        n = dtpermisos.Rows.Count
        If n > 0 Then
            For i = 0 To n - 1
                editar = dtpermisos.Rows(i).Item("Editar")
                ingresar = dtpermisos.Rows(i).Item("ingresar")
                eliminar = dtpermisos.Rows(i).Item("Eliminar")
                anular = dtpermisos.Rows(i).Item("Anular")
                imprimir = dtpermisos.Rows(i).Item("imprimir")

                For j = 0 To n - 1
                    Try
                        'Editar
                        If editar = -1 Then
                            ArbolOpciones.OptionsBehavior.Editable = True
                        Else
                            ArbolOpciones.OptionsBehavior.Editable = False
                        End If

                        'Ingresar
                        If ingresar = -1 Then

                        End If

                        'Eliminar
                        If eliminar = -1 Then
                            BtnEliminar.Enabled = True
                        End If

                        'Anular
                        If anular = -1 Then
                        End If

                        'Imprimir
                        If imprimir = -1 Then
                            BtnExportar.Enabled = True
                        End If
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try
                Next
            Next
        End If
    End Sub

    ''' <summary>
    ''' Eliminar Audiroria
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        EliminarRango()
        CargarAuditoria()
    End Sub
    Private Sub EliminarRango()
        If Cl_FuncionesForms.MensajeInterrogacion("Desea Eliminar la auditoría desde: " & DatFechaI.Text & " a " & DatFechaF.Text, False) = DialogResult.Yes Then
            Dim cmd3 As New Cl_EjecutarSQL
            Dim sql As String
            sql = "Delete" & vbCrLf
            'sql += "FROM SysAudit" & vbCrLf
            sql += "FROM " & Cl_VariablesGlobales.BaseDatosAU & vbCrLf

            sql += "Where Fecha BETWEEN '" & DatFechaI.Text & " 00:00:00" & "' AND '" & DatFechaF.Text & " 23:59:00'" & vbCrLf
            cmd3.EjecutarSql(sql)

        End If
    End Sub
    

    ''' <summary>
    ''' Acciones sobre el grid
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HgiGrid1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles HgiGrid1.KeyDown
        If e.KeyCode = Keys.F5 Then
            Actualizar()
        End If
        If e.KeyCode = Keys.F6 Then
            PanelAdmin.Visible = Not PanelAdmin.Visible
        End If

    End Sub

    Private Sub RepositoryItemCheckEdit1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RepositoryItemCheckEdit1a.CheckedChanged, RepositoryItemCheckEdit1.CheckedChanged
        ArbolOpciones.MoveNext()
        ArbolOpciones.MovePrev()
    End Sub

    Private Sub ArbolOpciones_ColumnChanged(sender As Object, e As DevExpress.XtraTreeList.ColumnChangedEventArgs) Handles ArbolOpciones.ColumnChanged

    End Sub

    Private Sub ArbolOpciones_FocusedNodeChanged(ByVal sender As Object, ByVal e As DevExpress.XtraTreeList.FocusedNodeChangedEventArgs) Handles ArbolOpciones.FocusedNodeChanged
        MostrarCodigo(e)
    End Sub


    Private Sub MostrarCodigo(ByVal e As DevExpress.XtraTreeList.FocusedNodeChangedEventArgs)
        'Dim ttt As DevExpress.Utils.ToolTipController
        'ttt.ToolTipType = DevExpress.Utils.ToolTipType.Default
        'ttt.ActiveObjectInfo.Text = "sdfasdfsd"

        Dim opc As String = ""
        Try


            opc = e.Node.GetValue("IdOpcion")
            PanelAdmin.Text = opc

            'MessageBox.Show(opc)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PanelControl1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelControl1.Paint

    End Sub

    Private Sub CmdImportar_Click(sender As Object, e As EventArgs) Handles CmdImportar.Click
        Try
            Dim BDImp As String
            Dim StrSql As String
            BDImp = InputBox("Nombre de la base de datos")

            If BDImp <> "" Then
                StrSql = "Insert into " & Cl_VariablesGlobales.BaseDatosAU & "(Tipo,Tabla,CampoClave,ValorClave,Campo,VrAnt,VrNuevo,Fecha,Usuario,Aplicacion,Maquina)" & vbCrLf
                StrSql += "select Tipo,Tabla,CampoClave,ValorClave,Campo,VrAnt,VrNuevo,Fecha,Usuario,Aplicacion,Maquina" & vbCrLf
                StrSql += "From " & BDImp & ".Dbo.SysAudit" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
End Class