Option Explicit On
Imports FworkHgi
Imports HGInetFeAPI
Imports System.Windows.Forms
Imports HGInetFormularios
Public Class FrmAdquiriente
	Dim FuncionesBd As New Cl_FuncionesBD(Me)
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Dim Strsql As String
	Dim cmd As New Cl_EjecutarSQL
	Dim cmdEnviados As New Cl_EjecutarSQL
	Dim PorTercero As Byte
    Public Transaccion As String
    Dim Ambiente As Integer = 1
    Dim SerialFE As String = ""
    Dim LblRutaFE As String
    ''Public UrlFacturaE As String
    Private CtrlForma As Ctrl_FacturaE
	Dim PstrCampo As String = String.Empty
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnxml As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Public Sub New()
		Try
			InitializeComponent()
			CtrlForma = New Ctrl_FacturaE(Me)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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



        PDatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        PdatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Try



            With CboTipoDoc1
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 0
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoDocumentoElectronico")
                .Inicializa1()
            End With


            'If Cl_VariablesGlobales.IdNitEmpresa = "811021438" Then
            '    CboAmbiente.Visible = True
            '    Ambiente = 2
            'End If

        Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
        End Try

        GestionarDocumentos()
        DocumentosGestionados()
        Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(3, Ambiente)

    End Sub


    Private Sub CmdConsulta_Click(sender As Object, e As EventArgs) Handles CmdConsulta.Click
        'Obtengo la ruta de Facturación Electronica y coloco Versión 2 porque es adquiriente
        Dim Tipodoc As String = ""
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim ProcesadoERP As Integer


        Try

            SerialFE = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE")
            If SerialFE = "" Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
                Exit Sub
            End If
            Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(3, Ambiente)
            LblRutaFE = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
            If String.IsNullOrEmpty(Cl_VariablesGlobales.StrUrlProvFacturaE) Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
                Exit Sub
            Else
                Dim frm As New FrmConsultaDocFE(Tipodoc, PDatFechaI, PDatFechaF, ProcesadoERP, LblRutaFE)
                frm.LblTitulo.Text = "Consulta Doc Adquiriente"
                Dim resp As DialogResult = frm.ShowDialog
                If resp = DialogResult.OK Then
                    Tipodoc = frm.Tipo
                    PDatFechaI = frm.PDatFechaI
                    PDatFechaF = frm.PDatFechaF
                    ProcesadoERP = frm.ProcesadoERP
                    If Tipodoc <> Nothing Or Tipodoc <> "" Then
                        'se inica barra de mensaje indicando que se esta consultando los documentos
                        Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Consultando los documentos ... "
                        Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                        'se envia al proceso para que consulte los documentos que se realizaron como adquiriente en plataforma de FE
                        Ctrl_FacturaE.Adquiriente(Tipodoc, PDatFechaI, PDatFechaF, ProcesadoERP)
                        'se consulta los documentos que ya se gestionaron.
                        GestionarDocumentos()
                        CboTipoDoc1.EditValue = Tipodoc
                        'se para la barra de proceso y se muestra mensaje de  finalizado.
                        Cl_Funciones.PararBarraProgreso()

                    Else
                        Cl_Funciones.PararBarraProgreso()
                        Cl_FuncionesForms.MensajeCritico("Debe seleccionar el Tipo de Documento")


                    End If
                End If


            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub GestionarDocumentos()

        DgrGestion.DataSource = cmd.SelectSqlDataSet(Ctrl_FacturaE.SqlConsultaDocAdquiriente(CboTipoDoc1.EditValue, Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, 1), "TB1").Tables(0)

        With DgrGestion.GridView1
            .Columns("Empresa").Visible = False
            .Columns("ProcesoCod").Visible = False
            .Columns("IdDocumento").Visible = False
            .Columns("Tipo").Visible = False
            .Columns("Estado").Visible = False
            .Columns("Transaccion").Visible = False
            .Columns("Documento").Visible = False


        End With
        ' DgrGestion.GridView1.Columns("Proceso").Width = 150
        DgrGestion.GridView1.Columns("Mensaje").Width = 200
        DgrGestion.PonerFormatoColumna("RutaXML", FormatoBtnxml)
        DgrGestion.PonerFormatoColumna("RutaAcuse", FormatoBtn)
    End Sub
    Private Sub DocumentosGestionados()
        Dim cmd2 As New Cl_EjecutarSQL
        DgrGestionados.DataSource = cmd2.SelectSqlDataSet(Ctrl_FacturaE.SqlConsultaDocAdquiriente(1, PDatFechaI.EditValue, PdatFechaF.EditValue, 2), "TB1").Tables(0)

        With DgrGestionados.GridView1
            .Columns("Empresa").Visible = False
            .Columns("ProcesoCod").Visible = False
            .Columns("IdDocumento").Visible = False
            .Columns("Tipo").Visible = False
            .Columns("Estado").Visible = False
            .Columns("Gestion").Visible = False


        End With
        ' DgrGestionados.GridView1.Columns("Proceso").Width = 150
        DgrGestionados.GridView1.Columns("Mensaje").Width = 200
        DgrGestionados.PonerFormatoColumna("RutaXML", FormatoBtnxml)
        DgrGestionados.PonerFormatoColumna("RutaAcuse", FormatoBtn)
    End Sub
    Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
        Dim Archivo As String = ""
        Try
            If DgrGestionados.Focus Then
                With DgrGestionados.GridView1
                    Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaAcuse")
                End With
            End If
            If DgrGestion.Focus Then
                With DgrGestion.GridView1
                    Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaAcuse")
                End With
            End If

        Catch ex As Exception
            Archivo = ""
        End Try
        Try
            Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Buscarxml(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnxml.ButtonClick
        Dim Archivo As String = ""
        Try
            If DgrGestionados.Focus Then
                With DgrGestionados.GridView1
                    Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaXML")
                End With
            End If
            If DgrGestion.Focus Then
                With DgrGestion.GridView1
                    Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaXML")
                End With
            End If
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
        If ChkSeleccionar.Checked = True Then
            ChkSeleccionar.Text = "Desmarcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Gestion") = True
            Next
        Else
            ChkSeleccionar.Text = "Marcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Gestion") = False
            Next
        End If
    End Sub

    Private Sub CboCrear_Click(sender As Object, e As EventArgs) Handles CboCrear.Click
        Try
            If SerialFE = "" Then
                SerialFE = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE")
                If SerialFE = "" Then
                    Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
                    Exit Sub
                End If
            End If
            Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(3, Ambiente)
            LblRutaFE = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
            If String.IsNullOrEmpty(Cl_VariablesGlobales.StrUrlProvFacturaE) Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
                Exit Sub
            Else
                If TblTransaccion.TxtClave.Text <> "" Then
                    'se inica barra de mensaje indicando que se esta consultando los documentos
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Creando Documentos ... "
                    Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                    Dim DtDocSeleccionados As DataTable = New DataTable
                    Try

                        DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Gestion = True").CopyToDataTable
                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        'se valida si el mensaje es cuando no se han seleccioando datos, sino muestra la excepcion
                        If ex.HResult = -2146233079 Then
                            Cl_FuncionesForms.MensajeInforma("No se selecionó ningun documento")
                        Else
                            Cl_FuncionesForms.MensajeCritico(ex.Message)
                        End If

                        Exit Sub
                    End Try


                    Ctrl_FacturaE.CrearDocumento(DtDocSeleccionados, TblTransaccion.TxtClave.Text)
                    GestionarDocumentos()
                    DocumentosGestionados()
                    'se para la barra de proceso y se muestra mensaje de  finalizado.
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
                Else
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeCritico("Debe seleccionar la transacción")
                    TblTransaccion.Focus()
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try


    End Sub

    Private Sub DgrGestionados_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrGestionados.CambiaColumna
        DgrGestionados.ContextMenuStrip = Nothing
        With DgrGestionados.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Documento"
                        DgrGestionados.ContextMenuStrip = ContextMenuStrip1()
                End Select
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End With
    End Sub

    Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenu.Click
        Dim documento As Long
        Dim TipoTr As Byte
        Try
            'Valida que pestaña esta activa para saber que grid va a utilizar
            If Tab.TabPages(1).CanFocus = True Then
                With DgrGestionados.GridView1
                    Transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
                    documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
                End With
            End If

            TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intCausacion")
            CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, Transaccion, documento)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CboTipoDoc1_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoDoc1.EditValueChanged
        GestionarDocumentos()
    End Sub



    Private Sub BtnMArcarProcesado_Click(sender As Object, e As EventArgs) Handles BtnMArcarProcesado.Click
        Try
            Dim DtDocSeleccionados As DataTable = New DataTable
            DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Gestion = True").CopyToDataTable
            Ctrl_Autorizar.MarcarDocumentosProcesados(DtDocSeleccionados)
            GestionarDocumentos()
            DocumentosGestionados()
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub BtnConsultar_Click(sender As Object, e As EventArgs) Handles BtnConsultar.Click
        DocumentosGestionados()
    End Sub


End Class