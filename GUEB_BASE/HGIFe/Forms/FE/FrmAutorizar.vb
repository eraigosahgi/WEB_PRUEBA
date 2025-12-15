Option Explicit On
Imports FworkHgi
Imports HGInetFeAPI
Imports System.Windows.Forms
Imports HGInetFormularios
Public Class FrmAutorizar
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
    Public ControlesActivar(0) As Cl_Versiones.ControlesHgi
    ''Public UrlFacturaE As String
    Private CtrlForma As Ctrl_Autorizar
    Dim PstrCampo As String = String.Empty
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnxml As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Public Sub New()
        Try
            InitializeComponent()
            CtrlForma = New Ctrl_Autorizar(Me)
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

        Try



            With CboTipoDoc1
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 0
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoDocumentoElectronico")
                .Inicializa1()
            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        GestionarDocumentos()
        ControlesActivar(0).pcontrol = Me.BtnAprobar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Gestion
        ControlesActivar(0).pOculta = True
        Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "102321")

        Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(2, Ambiente)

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
                    Dim Dias As Integer = Cl_FuncionesFecha.DiasEntreFechas(PDatFechaI, PDatFechaF, 1)
                    If Dias > 31 Then
                        Cl_FuncionesForms.MensajeInforma("Las fechas superan el mes permitido para consulta")
                        Exit Sub
                    End If
                    ProcesadoERP = frm.ProcesadoERP
                    If Tipodoc <> Nothing Or Tipodoc <> "" Then
                        'se inica barra de mensaje indicando que se esta consultando los documentos
                        Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Consultando los documentos ... "
                        Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                        'se envia al proceso para que consulte los documentos que se realizaron como adquiriente en plataforma de FE
                        Ctrl_Autorizar.Adquiriente(Tipodoc, PDatFechaI, PDatFechaF, ProcesadoERP)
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

        DgrGestion.DataSource = cmd.SelectSqlDataSet(Ctrl_Autorizar.SqlConsultaDocAdquiriente(CboTipoDoc1.EditValue, Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, 1), "TB1").Tables(0)

        With DgrGestion.GridView1
            .Columns("Empresa").Visible = False
            .Columns("ProcesoCod").Visible = False
            .Columns("IdDocumento").Visible = False
            .Columns("Tipo").Visible = False
            .Columns("Estado").Visible = False
            .Columns("Transaccion").Visible = False
            .Columns("Documento").Visible = False
			.Columns("EstadoEvento").ColumnEdit = Cl_Funciones.GetHgiLookup("AceptacionAdquiriente", 2)


        End With
        DgrGestion.GridView1.Columns("Eliminar").Width = 50
        DgrGestion.GridView1.Columns("Mensaje").Width = 200
        DgrGestion.PonerFormatoColumna("RutaXML", FormatoBtnxml)
        DgrGestion.PonerFormatoColumna("RutaAcuse", FormatoBtn)
    End Sub

    Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs)
        Dim i As Integer = 0

    End Sub


    Private Sub CboTipoDoc1_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoDoc1.EditValueChanged
        GestionarDocumentos()
    End Sub

    Private Sub BtnMArcarProcesado_Click(sender As Object, e As EventArgs) Handles BtnMArcarProcesado.Click
        Try
            Dim DtDocSeleccionados As DataTable = New DataTable
            DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Eliminar = True").CopyToDataTable
            Ctrl_Autorizar.EliminaDocAdquiriente(DtDocSeleccionados)
            GestionarDocumentos()
            Cl_FuncionesForms.MensajeInforma("Los doumentos marcados fueron eliminados de la consulta")
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub BtnAprobar_Click(sender As Object, e As EventArgs) Handles BtnAprobar.Click
        Try
            'se crea un datatable para pasar los registros
            Dim DtDocSeleccionados As DataTable = New DataTable
            'se consultan los registros seleccioandos
            DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Gestion = True").CopyToDataTable
            'se envia al proceso de marcar como autorizados
            Ctrl_Autorizar.AutorizarDocumentos(DtDocSeleccionados)
            'se carga nuevamente la tabla
            GestionarDocumentos()
            Cl_FuncionesForms.MensajeInforma("los Doumentos fueron Autorizados")
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub BtnSolicitarAprobacion_Click(sender As Object, e As EventArgs) Handles BtnSolicitarAprobacion.Click
        Try
            Dim StrUsuario As String = ""
            'se captura el usuario para enviar el correo
            Cl_FuncionesForms.CargarTabla("TblUsuarios", StrUsuario, "CARGAR USUARIO")
            If StrUsuario <> "" Then
                Dim DtDocSeleccionados As DataTable = New DataTable
                'se capturan los documentos seleccionados
                DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Gestion = True").CopyToDataTable
                'se envia al porceso de autorizacion
                Ctrl_Autorizar.SolicitarAutorizacion(DtDocSeleccionados, StrUsuario)
                Cl_FuncionesForms.MensajeInforma("se envió el email al usuario para su aprobación")
            End If


        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub
    Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
        Dim Archivo As String = ""
        Try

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
        Dim Archivo As String
        Try
            With DgrGestion.GridView1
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

	Private Sub ChkSeleccionarConsultados_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarConsultados.CheckedChanged
		Dim i As Integer = 0
        If ChkSeleccionarConsultados.Checked = True Then
            ChkSeleccionarConsultados.Text = "Desmarcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Eliminar") = True
            Next
        Else
            ChkSeleccionarConsultados.Text = "Marcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Eliminar") = False
            Next
        End If
	End Sub
End Class