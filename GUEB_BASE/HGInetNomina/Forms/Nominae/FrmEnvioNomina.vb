Option Explicit On
Imports FworkHgi
Imports HGInetFeAPI
Imports System.Threading
Imports LibreriaGlobalHGInet.RegistroLog


Public Class FrmEnvioNomina
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL()
    Dim cmdEnviados As New Cl_EjecutarSQL
    Dim PorTercero As Byte
    Public Transaccion As String
    Dim Ambiente As Integer = 1
    Dim SerialFE As String = ""
    ''Public UrlFacturaE As String
    Private CtrlForma As Ctrl_FrmEnvioNomina
    Dim PstrCampo As String = String.Empty
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnxml As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnAud As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Public Permisos As CL_Permisos = New CL_Permisos()
    Public conceptos_validados As Boolean = True
	Public Sub New(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			InitializeComponent()
			CtrlForma = New Ctrl_FrmEnvioNomina(Me)


			Cl_Versiones.EstablecerConfiguracionRegional()
			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As String = Cl_VariablesGlobales.AgnoActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual


			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				MesActual = obj_variables_globales.MesActual
				AgnoActual = obj_variables_globales.AgnoActual
			End If

			Dim StrMsg As String
			StrMsg = "Los Siguientes Conceptos liquidados no tienen asignado un codigo de la DIAN" & vbCrLf & vbCrLf
			StrMsg += "Favor revisar, realizar las correcciones del caso y después de esto retomar el proceso nuevamente" & vbCrLf
			If (Cl_FuncionesForms.MensajedeInconsistencia(Ctrl_FrmEnvioNomina.ObternerConceptosLiquidadosNull(obj_variables_globales), StrMsg, True, obj_variables_globales)) = False Then
				conceptos_validados = False
			End If

			Dim PDatFechaF As Date = CDate(AgnoActual & "-" & MesActual & "-" & Cl_FuncionesFecha.DiasMes(MesActual))
			PDatFechaF = CDate(PDatFechaF.ToString("yyyy-MM-dd"))

			Dim aplic_externo As Boolean = False
			If IdAplicativo >= 23 And IdAplicativo < 30 Then
				aplic_externo = True
			End If

			CL_FuncionesNomina.GeneraConsolidadoPrestaciones(PDatFechaF, aplic_externo, True, obj_variables_globales)

			'se consultan los permisos sobre la opcion
			Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "3021811", obj_variables_globales)
			'se valida si tiene permiso de eliminar
			If CBool(Permisos.Eliminar.Tag) = True Then
				BtnEliminar.Enabled = True
			Else
				BtnEliminar.Enabled = False
			End If


		Catch ex As Exception
			'Cl_FuncionesForms.MensajeCritico(ex.Message)
			Throw ex
		End Try


	End Sub

	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
        FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
        FormatoBtn.Buttons.Add(Boton1)
        FormatoBtn.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        FormatoBtn.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
        FormatoBtn.Buttons.Item(0).ToolTip = "Visualizar Archivo"
        FormatoBtn.Buttons.Item(0).Visible = True

        FormatoBtnxml = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
        FormatoBtnxml.Buttons.Add(Boton1)
        FormatoBtnxml.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        FormatoBtnxml.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
        FormatoBtnxml.Buttons.Item(0).ToolTip = "Visualizar Archivo"
        FormatoBtnxml.Buttons.Item(0).Visible = True

        FormatoBtnAud = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
        FormatoBtnAud.Buttons.Add(Boton1)
        FormatoBtnAud.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        FormatoBtnAud.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
        FormatoBtnAud.Buttons.Item(0).ToolTip = "Visualizar Archivo"
        FormatoBtnAud.Buttons.Item(0).Visible = True

		Dim ambiente_nom As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntAmbienteFENomina")

        Try

            With CboTipoDoc
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 0
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoDocumentoElectronicoNominaAjuste")
                .Inicializa1()
            End With
            CboTipoDoc.ItemIndex = 0

            Select Case ambiente_nom
                Case 0
                    HgiLabel1.Text = "Ambiente : Ninguno"
                    Ambiente = 0
                    If Not Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then
                        Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurado ambiente DIAN")
                        Exit Sub

                    End If
                Case 1
                    HgiLabel1.Text = "Ambiente : Producción"
                    TxtIdSetDian.Visible = False
                    LblIdsetDian.Visible = False
                    Ambiente = 1
                Case 2
                    HgiLabel1.Text = "Ambiente : Habilitación"
                    TxtIdSetDian.Visible = True
                    LblIdsetDian.Visible = True
                    Ambiente = 2
               

            End Select

            LeerPendientes()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        GestionarDocumentos()
        DocumentosGestionados()
        'se valida si la empresa esta en produccion o habilitacion
        If ambiente_nom > 0 Then
            Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(2, Ambiente)
            LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
        End If

		Dim tt as new ToolTip()
		tt.SetToolTip(PictureBox1, "Desplace a la derecha la barra del grid para que pueda ver la información de las prestaciones") 

    End Sub


    Private Sub CmdConsulta_Click(sender As Object, e As EventArgs)

    End Sub


    Private Sub GestionarDocumentos()

        'DgrGestion.DataSource = cmd.SelectSqlDataSet(Ctrl_FacturaE.SqlConsultaDocAdquiriente(CboTipoDoc1.EditValue, DatFechaI.EditValue, DatFechaF.EditValue, 1), "TB1").Tables(0)

        'With DgrGestion.GridView1
        '    .Columns("Empresa").Visible = False
        '    .Columns("ProcesoCod").Visible = False
        '    .Columns("IdDocumento").Visible = False
        '    .Columns("Tipo").Visible = False
        '    .Columns("Estado").Visible = False
        '    .Columns("Transaccion").Visible = False
        '    .Columns("Documento").Visible = False
        '    .Columns("RutaAcuse").Visible = False

        'End With
        'DgrGestion.GridView1.Columns("Proceso").Width = 150
        'DgrGestion.GridView1.Columns("Mensaje").Width = 200

    End Sub
    Private Sub DocumentosGestionados()
        'Dim cmd2 As New Cl_EjecutarSQL
        'DgrGestionados.DataSource = cmd2.SelectSqlDataSet(Ctrl_FacturaE.SqlConsultaDocAdquiriente(CboTipoDoc.EditValue, DatFechaI.EditValue, DatFechaF.EditValue, 2), "TB1").Tables(0)

        'With DgrGestionados.GridView1
        '    .Columns("Empresa").Visible = False
        '    .Columns("ProcesoCod").Visible = False
        '    .Columns("IdDocumento").Visible = False
        '    .Columns("Tipo").Visible = False
        '    .Columns("Estado").Visible = False
        '    .Columns("Gestion").Visible = False
        '    .Columns("RutaAcuse").Visible = False

        'End With
        'DgrGestionados.GridView1.Columns("Proceso").Width = 150
        'DgrGestionados.GridView1.Columns("Mensaje").Width = 200

    End Sub
    Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
        Dim Archivo As String
        Try
            With DgrEnviados.GridView1
                Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaPDF")
            End With
        Catch ex As Exception
            Archivo = ""
        End Try
        Try
            Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Buscarxml(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnxml.ButtonClick
        Dim Archivo As String
        Try
            With DgrEnviados.GridView1
                Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaXML")
            End With
        Catch ex As Exception
            Archivo = ""
        End Try
        Try
            Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BuscarAud(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnAud.ButtonClick
        Dim Archivo As String
        Try
            With DgrEnviados.GridView1
                Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaAuditoria")
            End With
        Catch ex As Exception
            Archivo = ""
        End Try
        Try
            Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
        Dim i As Integer = 0
        Try
            If ChkSeleccionar.Checked = True Then
                ChkSeleccionar.Text = "Desmarcar Todos"
                For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                    cmd.ds.Tables("TB1").Rows(i)("Enviar") = True
                Next
            Else
                ChkSeleccionar.Text = "Marcar Todos"
                For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                    cmd.ds.Tables("TB1").Rows(i)("Enviar") = False
                Next
            End If
        Catch ex As Exception
            'Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub




    Private Sub CboTipoDoc1_EditValueChanged(sender As Object, e As EventArgs)
        GestionarDocumentos()
    End Sub

    Private Sub CboAmbiente_EditValueChanged(sender As Object, e As EventArgs) Handles CboAmbiente.EditValueChanged
        Ambiente = CInt(CboAmbiente.EditValue)
        'se valida si el estado es habilitacion
        If CInt(CboAmbiente.EditValue) = 2 Then
            TxtIdSetDian.Visible = True
            LblIdsetDian.Visible = True
        Else
            TxtIdSetDian.Visible = False
            LblIdsetDian.Visible = False
        End If
        If CboTipoDoc.ItemIndex <> 0 Then
            Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(2, Ambiente)
            LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
        End If

    End Sub

    Private Sub CmdConsulta_Click_1(sender As Object, e As EventArgs) Handles CmdConsulta.Click
        Try
			Cl_Funciones.IniciarBarrarProgreso("Cargando Información", True, True)
            'se valida si existen registros en la tabla
            If cmd.ds.Tables("TB1").Rows.Count > 0 Then
               
                'se actualizalos registos actuales
                CtrlForma.LLenarTabla(True, cmd.ds.Tables("TB1"))
            End If

            Dim dt As DataTable = New DataTable
            CtrlForma.LLenarTabla(False, dt)
            CtrlForma.EliminarRegistrosNull()
            CtrlForma.ActualizarConsecutivos()
            CtrlForma.MarcarNovedad()
			Dim cambio_chk As Boolean = False

			If ChkPrestaciones.Checked = True
				ChkPrestaciones.Checked = False
				cambio_chk = True
			End If

			LeerPendientes()

			If cambio_chk = True
				ChkPrestaciones.Checked = True
			End If

			CtrlForma.ActualizaRegsitrosProceso93(cmd.ds.Tables("TB1"))
			LeerPendientes()

			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            
        Catch ex As Exception

        End Try


    End Sub

    Public Sub LeerPendientes()
        Try

            'LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
            DgrDatos.DataSource = cmd.SelectSqlDataSet(CtrlForma.SqlDatos(True), "TB1").Tables(0)
            DgrDatos.Formatogrid(False)
            DgrDatos.GridView1.Columns("Empresa").Visible = False
            DgrDatos.GridView1.Columns("Ano").Visible = False
            DgrDatos.GridView1.Columns("Mes").Visible = False
            DgrDatos.GridView1.Columns("Contrato").Visible = False
            DgrDatos.GridView1.Columns("FechaEnv").Visible = False
            DgrDatos.GridView1.Columns("RutaPDF").Visible = False
            DgrDatos.GridView1.Columns("RutaXML").Visible = False
            DgrDatos.GridView1.Columns("RutaAuditoria").Visible = False
            DgrDatos.GridView1.Columns("VariacionNomina").Visible = False
            DgrDatos.GridView1.Columns("Proceso").Visible = False
            DgrDatos.GridView1.Columns("Enviar").Width = 40
            DgrDatos.GridView1.Columns("Pagos").Width = 80
            DgrDatos.GridView1.Columns("Deducciones").Width = 80
            DgrDatos.GridView1.Columns("NetoPagado").Width = 80
            DgrDatos.GridView1.Columns("Mensaje").Width = 400
			DgrDatos.GridView1.Columns("EmpleadoPre").Visible = True
			DgrDatos.GridView1.Columns("NombrePre").Visible = True
			DgrDatos.GridView1.Columns("Cesantias").Visible = True
			DgrDatos.GridView1.Columns("Intereses").Visible = True
			DgrDatos.GridView1.Columns("Vacaciones").Visible = True
			DgrDatos.GridView1.Columns("Prima").Visible = True
			
            'DgrDatos.AltoAnchoGrid(550, 550, 10)



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub

    Public Sub Leerenviados(ByVal BolMostarEnvio As Boolean)
        Try
            ' LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
            DgrEnviados.DataSource = cmdEnviados.SelectSqlDataSet(CtrlForma.SqlDatos(False), "TB1").Tables(0)
            DgrEnviados.Formatogrid(False)
            DgrEnviados.GridView1.Columns("Empresa").Visible = False
            DgrEnviados.GridView1.Columns("Ano").Visible = False
            DgrEnviados.GridView1.Columns("Mes").Visible = False
            DgrEnviados.GridView1.Columns("Contrato").Visible = False
            DgrEnviados.GridView1.Columns("Proceso").Visible = False
            DgrEnviados.GridView1.Columns("Enviar").Visible = BolMostarEnvio
            DgrEnviados.GridView1.Columns("Enviar").Width = 40
            DgrEnviados.GridView1.Columns("Pagos").Width = 80
            DgrEnviados.GridView1.Columns("Deducciones").Width = 80
            DgrEnviados.GridView1.Columns("NetoPagado").Width = 80
            DgrEnviados.GridView1.Columns("Mensaje").Width = 400
            DgrEnviados.PonerFormatoColumna("RutaPDF", FormatoBtn)
            DgrEnviados.PonerFormatoColumna("RutaXML", FormatoBtnxml)
            DgrEnviados.PonerFormatoColumna("RutaAuditoria", FormatoBtnAud)
			DgrEnviados.GridView1.Columns("EmpleadoPre").Visible = True
			DgrEnviados.GridView1.Columns("NombrePre").Visible = True
			DgrEnviados.GridView1.Columns("Cesantias").Visible = True
			DgrEnviados.GridView1.Columns("Intereses").Visible = True
			DgrEnviados.GridView1.Columns("Vacaciones").Visible = True
			DgrEnviados.GridView1.Columns("Prima").Visible = True
			
            'DgrDatos.AltoAnchoGrid(550, 550, 10)

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try
    End Sub

    Private Sub CmdGenerar_Click(sender As Object, e As EventArgs) Handles CmdGenerar.Click
        Try
            If Not Ambiente > 0 Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurado ambiente DIAN")
                Exit Sub
            End If

            If cmd.ds.Tables("TB1").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Proceso de Nomina Electrónica ... "

                Dim DtDocSeleccionados As DataTable = New DataTable
                Try
                    DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable

                Catch ex As Exception

                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("No se ha seleccionado Ningun Empleado Para el Envio")
                    Exit Sub
                End Try



                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

                If conceptos_validados = True Then
                    If Ctrl_FrmEnvioNomina.Crearlog Then
                        RegistroLog.EscribirLog(New Exception("Se inicia el proceso de envio al controlador"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                    End If
                    Ctrl_FrmEnvioNomina.EnviarNominaE(DtDocSeleccionados, 0, TxtIdSetDian.EditValue)
                    LeerPendientes()
                    Leerenviados(False)
                Else
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("Hay conceptos liquidados que aun no tienen asignado codigos de la DIAN, cierre este formulario y haga la respectiva corrección")
                    Exit Sub
                End If



                ChkSeleccionar.Text = "Desmarcar Todos"
                ChkSeleccionar.Checked = True


                Cl_Funciones.PararBarraProgreso()

                'Cl_FuncionesForms.MensajeSatisfactorio("Se Recibieron Las Nominas de los Empleados Correctamente.")
            Else
                Cl_FuncionesForms.MensajeCritico("No hay documentos para Enviar")
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

    Private Sub CboTipoDoc_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoDoc.EditValueChanged
        'se valida la seleccion de tipo de documento para saber si e va a realizar un ajuste
        If CboTipoDoc.ItemIndex = 0 Then
            ChkSeleccionarAjuste.Visible = False
            BtnEnviarAjuste.Enabled = False
            BtnActualizar.Enabled = False
            Leerenviados(False)
        Else
            ChkSeleccionarAjuste.Visible = True
            BtnEnviarAjuste.Enabled = True
            BtnActualizar.Enabled = True
            Leerenviados(True)

        End If
    End Sub

    Private Sub BtnEnviarAjuste_Click(sender As Object, e As EventArgs) Handles BtnEnviarAjuste.Click
        Try
            If Not Ambiente > 0 Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurado ambiente DIAN")
                Exit Sub
            End If

            If cmdEnviados.ds.Tables("TB1").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Proceso de Ajuste de Nomina Electrónica ... "

                Dim DtDocSeleccionados As DataTable = New DataTable
                Try
                    DtDocSeleccionados = cmdEnviados.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable

                Catch ex As Exception

                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("No se ha seleccionado Ningun Empleado Para el Envio")
                    Exit Sub
                End Try
                'se actualiza la tabla antes de enviar la informacion
                CtrlForma.LLenarTabla(True, DtDocSeleccionados)
                Leerenviados(False)
                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

                If conceptos_validados = True Then
                    Ctrl_FrmEnvioNomina.EnviarNominaE(DtDocSeleccionados, CboTipoDoc.EditValue, TxtIdSetDian.EditValue)
                    Leerenviados(True)
                Else
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("Hay conceptos liquidados que aun no tienen asignado codigos de la DIAN, cierre este formulario y haga la respectiva corrección")
                    Exit Sub
                End If



                ChkSeleccionar.Text = "Desmarcar Todos"
                ChkSeleccionar.Checked = True


                Cl_Funciones.PararBarraProgreso()

                'Cl_FuncionesForms.MensajeSatisfactorio("Se Recibieron Las Nominas de los Empleados Correctamente.")
            Else
                Cl_FuncionesForms.MensajeCritico("No hay documentos para Enviar")
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try
    End Sub

    Private Sub ChkLog_CheckedChanged(sender As Object, e As EventArgs) Handles ChkLog.CheckedChanged

        CtrlForma.ValidaCrearLog()

    End Sub

    Private Sub HgiBoton1_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Try
            CtrlForma.EliminarEnvioHabilitacion()
            Leerenviados(False)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Try
            If Not Ambiente > 0 Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurado ambiente DIAN")
                Exit Sub
            End If
            Cl_Funciones.IniciarBarrarProgreso("iniciando actualizacion", True, False)
            If cmdEnviados.ds.Tables("TB1").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Actualización de los valores ... "

                Dim DtDocSeleccionados As DataTable = New DataTable
                Try
                    DtDocSeleccionados = cmdEnviados.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable

                Catch ex As Exception

                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("No se ha seleccionado Ningun Empleado Para la actualizacion")
                    Exit Sub
                End Try
                'se actualiza la tabla antes de enviar la informacion
                CtrlForma.LLenarTabla(True, DtDocSeleccionados)
                'Leerenviados(False)
                'se actualiza la tabla antes de enviar la informacion
				'Ctrl_FrmEnvioNomina.EnviarNominaE(DtDocSeleccionados, CboTipoDoc.EditValue, TxtIdSetDian.EditValue)
				Leerenviados(True)
                Cl_Funciones.PararBarraProgreso()
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try


    End Sub
    ''' <summary>
    ''' Se actualizan los registros que estan en estado 93 para que les recalcule los totales
    ''' </summary>

    Sub ActualizaRegsitrosProceso93()
        Try

            Dim DtDocproceso93 As DataTable = New DataTable
            Try
                DtDocproceso93 = cmd.ds.Tables("TB1").Select("Proceso = 92 Or Proceso = 93").CopyToDataTable

            Catch ex As Exception

                Exit Sub
            End Try
            'se actualiza la tabla antes de enviar la informacion
            CtrlForma.LLenarTabla(True, DtDocproceso93)
            LeerPendientes()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BtnActualizarDatos_Click(sender As Object, e As EventArgs) 
        Try
            If Not Ambiente > 0 Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurado ambiente DIAN")
                Exit Sub
            End If
            Cl_Funciones.IniciarBarrarProgreso("iniciando actualizacion", True, False)
            If cmd.ds.Tables("TB1").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Actualización de los valores ... "
                'se actualiza la tabla antes de enviar la informacion
                CtrlForma.LLenarTabla(True, cmd.ds.Tables("TB1"))
                LeerPendientes()
                Cl_Funciones.PararBarraProgreso()
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try


    End Sub

    Private Sub ChkSeleccionarAjuste_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarAjuste.CheckedChanged
        Dim i As Integer = 0
        Try
            If ChkSeleccionarAjuste.Checked = True Then
                ChkSeleccionarAjuste.Text = "Desmarcar Todos"
                For i = 0 To cmdEnviados.ds.Tables("TB1").Rows.Count - 1
                    cmdEnviados.ds.Tables("TB1").Rows(i)("Enviar") = True
                Next
            Else
                ChkSeleccionarAjuste.Text = "Marcar Todos"
                For i = 0 To cmdEnviados.ds.Tables("TB1").Rows.Count - 1
                    cmdEnviados.ds.Tables("TB1").Rows(i)("Enviar") = False
                Next
            End If
        Catch ex As Exception
            'Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

End Class