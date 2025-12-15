Imports FworkHgi
Imports HGInetFormularios
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.IO
Imports DevExpress.XtraGrid.Views.Grid
Imports LibreriaGlobalHGInet

Public Class FrmGestionCaso
    'Dim LECTOR As BindingSource
    Public cmd As New Cl_EjecutarSQL
    'Dim LECTORD As BindingSource
    Public cmdD As New Cl_EjecutarSQL
    Public cmdCasos As New Cl_EjecutarSQL
    Public Reporte As XtraReport
    Public Destino As Integer
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    Public IntTipoFormato As Integer
    Dim BolCerrado As Boolean
    Public Caso As Long
    Public CtrlForma As New CtrlGestionCaso(Me)
    Public ControlesActivar(0) As Cl_Versiones.ControlesHgi
    Dim CmdGestion1 As FworkHgi.HgiBoton = New FworkHgi.HgiBoton()
    Public Lector As BindingSource
    Public StrOpcion As String
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit

    Public Sub New(ByVal PintCaso As Long)
        Caso = PintCaso
        InitializeComponent()
    End Sub
    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cl_FuncionesForms.CentrarForma(Me)

        ControlesActivar(0).pcontrol = Me.CmdGestion1
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Gestion
        ControlesActivar(0).pOculta = True

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10713")
        End Select
        StrOpcion = "10713"

        Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
        FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
        FormatoBtn.Buttons.Add(Boton1)
        FormatoBtn.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.SpinUp
        FormatoBtn.Buttons.Item(0).ToolTip = "Cargar Archivo"
        FormatoBtn.Buttons.Item(0).Visible = False
        'FormatoBtn.Buttons.Item(0).Image = Global.FworkHgi.My.Resources.Resources.Impresora
        'FormatoBtn.Buttons.Item(0).ImageLocation = DevExpress.XtraEditors.ImageLocation.BottomCenter
        FormatoBtn.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat

        FormatoBtn.Buttons.Item(1).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
        FormatoBtn.Buttons.Item(1).ToolTip = "Visualizar Archivo"
        FormatoBtn.Buttons.Item(1).Visible = False

        CtrlForma.EstablecerFormato()
        'se valida si permite modificar las fechas
        If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntModFechas") Then
            DatFecha1.Enabled = False
            DatFecha2.Enabled = False
            DatFecha3.Enabled = False
            DatFecha4.Enabled = False
        End If
        Try
            LblFecha1.Text = Cl_VariablesGlobales.CrmDesFecha1
        Catch ex As Exception
            LblFecha1.Text = "Fecha1"
        End Try
        Try
            LblFecha2.Text = Cl_VariablesGlobales.CrmDesFecha2
        Catch ex As Exception
            LblFecha1.Text = "Fecha2"
        End Try

        Try
            LblFecha3.Text = Cl_VariablesGlobales.CrmDesFecha3
        Catch ex As Exception
            LblFecha3.Text = "Fecha3"
        End Try
        Try
            LblFecha4.Text = Cl_VariablesGlobales.CrmDesFecha4
        Catch ex As Exception
            LblFecha4.Text = "Fecha4"
        End Try
        TblCrmParametro4.titulo = Cl_VariablesGlobales.CRMParametro4
        TxtCaso.Text = Caso
        'LblNumCaso.Text = "Caso Número: " & Caso
        CtrlForma.LeerEvento(True, 0)
        MostrarCaso(Caso)
        CtrlForma.GetDocumentosCasos(False)
        CtrlForma.GetCasosRelacionados()
        If Cl_VariablesGlobales.IdNitEmpresa = "811021438" Then
            Referencia.Tabla = "TblReferenciasTercero"
            Referencia.CampoClave1 = Tercero.TxtClave.Text
        Else
            Referencia.Tabla = "TblReferencias"
        End If


        'Obtener los permisos del formulario para el usuario
        Dim permisosFrm As DataTable = Cl_Versiones.OpcionesxForm(StrOpcion)

        For i As Int32 = 0 To permisosFrm.Rows.Count - 1

            If permisosFrm.Rows(i)("Imprimir") Then
                FormatoBtn.Buttons.Item(1).Visible = True

            End If

            If permisosFrm.Rows(i)("Editar") Then
                FormatoBtn.Buttons.Item(0).Visible = True
            End If

            If permisosFrm.Rows(i)("Imprimir") And permisosFrm.Rows(i)("Consultar") And (permisosFrm.Rows(i)("Editar") Or permisosFrm.Rows(i)("Ingresar") Or permisosFrm.Rows(i)("Eliminar") Or permisosFrm.Rows(i)("Anular") Or permisosFrm.Rows(i)("Gestion")) Then

            ElseIf permisosFrm.Rows(i)("Imprimir") And permisosFrm.Rows(i)("Consultar") Then
                DgrDocumentosCasos.SoloLectura = True
            End If
        Next
    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub Tercero_TeclaEnter(ByVal Sender As Object)

    End Sub


    Private Sub MostrarCaso(ByVal PIntcaso As Integer)
        Try

            If PIntcaso = 0 Then
                Exit Sub

            End If

            TblEnviar.TxtClave.Text = ""


            BolCerrado = False
            If Cl_FuncionesBD.GetEstadoCampoString(TblEstadoC.TxtClave.Text, "IntEditar") = "0" Then
                BolCerrado = True
            End If


            Tercero.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrTercero")
            TxtSolicita.ToolTip = "Tel." & Cl_FuncionesBD.GetTerceroCampoString(Tercero.TxtClave.Text, "StrTelefono")

            ' Referencia.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoByte(PIntcaso, "StrReferencia")

            MostrarDirectoresDeProyecto()

            If TblUsuarioAsignado.TxtClave.Text = "" Then
                TblUsuarioAsignado.TxtClave.Text = "admin"
            End If

            CmdNuevo.Enabled = Not BolCerrado
            CmdActualizar.Enabled = Not BolCerrado

            CtrlForma.LeerDetEvento(False, PIntcaso)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub CmdActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdActualizar.Click
        ' se valida la referencia del tercero  para permitir crear caso
        If ValidaReferenciaTercero() = False Then
            Exit Sub

        End If
        ' se valida si el caso esta cerrado para continuar con el porceso.
        If Cl_FuncionesBD.GetEstadoCampoString(Cl_FuncionesBD.GetEventoCampoInteger(Caso, "IntEstado"), "IntEditar") = "0" Then
            Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
            Exit Sub
        End If

        Try
            If Cl_FuncionesBD.GetDetalleEventosSinCerrar(Caso) > 0 Then
                CtrlForma.FinalizaActividad(Caso)
                If BolCerrado Then
                    Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
                Else
                    CtrlForma.ActualizaCaso1(Caso, 0)
                    CtrlForma.LeerEvento(True, 0)
                End If
            Else
                CtrlForma.ActualizaCaso1(Caso, 1)
                CtrlForma.LeerDetEvento(True, Caso)
                MostrarCaso(Caso)
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try



        CmdNuevo.Focus()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdNuevo.Click
        If BolCerrado Then
            Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
        Else

            CtrlForma.IniciaActividad(Caso)
        End If
    End Sub


    Private Sub DgrDet_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDet.CambiaFila
        With DgrDet.GridView1
            TblActividad.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Act")
            Detalle.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Detalle")
        End With

    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.ImprimirCaso(Caso)
    End Sub
    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.LeerEvento(True, 2)
    End Sub

    Private Sub CmdConsultasolucion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.LeerEvento(True, 3)
    End Sub


    Private Sub CboTipo_EditValueChanged(sender As Object, e As EventArgs) Handles CboPerfil.EditValueChanged
        Dim fila As DataRowView
        fila = CboPerfil.GetSelectedDataRow
        TxtSolicita.Text = fila.Item(1).ToString
    End Sub


    Private Sub Referencia_CambiaCodigo(Sender As Object)


    End Sub

    Private Sub BtnCrearCaso_Click(sender As Object, e As EventArgs) Handles BtnCrearCaso.Click
        If MsgBox("Desea crear un caso relacionado ? ", vbYesNo + vbDefaultButton2) = vbYes Then
            Cl_FuncionesBD.CreaCaso(Detalle.Text, Tercero.TxtClave.Text, TblTipoC.TxtClave.Text, Referencia.TxtClave.Text, TxtSolicita.Text, "0", 0, 0, "", Nothing, Caso, True)
        End If

        CtrlForma.LeerEvento(True, 0)
    End Sub

    Public Sub MostrarDirectoresDeProyecto()
        Dim CMDFOR As New Cl_EjecutarSQL
        With CboPerfil
            .Properties.DisplayMember = "Contacto"
            .Properties.ValueMember = "Id"
            .Properties.DataSource = CMDFOR.SelectSql(Cl_FuncionesBD.GetSqlDPNom(Tercero.TxtClave.Text, Referencia.TxtClave.Text, 0))
            .Properties.DropDownRows = 5

        End With
    End Sub

    Private Sub Referencia_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Referencia.Validating

        ValidaReferenciaTercero()

    End Sub

    Public Function ValidaReferenciaTercero() As Boolean
        Dim StrMsg As String = ""

        Try
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCasoValidaContrato") = 1 Then
                If Cl_FuncionesBD.TerceroReferenciaValida(Tercero.TxtClave.Text, Referencia.TxtClave.Text, Date.Now.Date) = False Then
                    StrMsg = "Tercero Referencia Invalido"
                    Cl_FuncionesForms.MensajeCritico(StrMsg)
                    DxErrorProvider1.SetError(TryCast(Referencia.TxtClave, BaseEdit), "")
                    DxErrorProvider1.SetIconAlignment(Referencia, ErrorIconAlignment.BottomRight)
                    DxErrorProvider1.SetError(Referencia, StrMsg, ErrorType.Critical)
                    Referencia.Focus()
                    Return False
                End If
                MostrarDirectoresDeProyecto()
            End If
        Catch ex As Exception

        End Try
        Return True
    End Function

    Private Sub Tiempo_Tick(sender As Object, e As EventArgs) Handles Tiempo.Tick
        CtrlForma.LeerEvento(True, 0)
    End Sub



    Private Sub TblTipoC_TeclaEnter(Sender As Object) Handles TblTipoC.TeclaEnter
        TblEstadoC.CampoClave1 = TblTipoC.TxtClave.Text
    End Sub

    Private Sub TblEstadoC_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblEstadoC.Validating
        TblEstadoC.CampoClave1 = TblTipoC.TxtClave.Text
    End Sub

    Private Sub TblTipo1_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs)
        TblEstadoC.CampoClave1 = TblTipoC.TxtClave.Text

    End Sub

    Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
        Dim Archivo As String
        Try
            With DgrDocumentosCasos.GridView1
                Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo")
            End With
        Catch ex As Exception
            Archivo = ""
        End Try
        Try
            Select Case e.Button.Index
                Case 0
                    Archivo = BuscarArchivo(Archivo)
                    With DgrDocumentosCasos.GridView1
                        .SetRowCellValue(.FocusedRowHandle, "Archivo", Archivo)
                    End With
                Case 1
                    Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)
            End Select
        Catch ex As Exception

        End Try
    End Sub

    Private Function BuscarArchivo(ByVal Archivo As String) As String

        Dim StrArchivos As String
        StrArchivos = "Archivos Todos los archivos (*.*)|*.*"
        'LblArchivo.Text = PTitulo
        Try
            With Me





                .OpenFileDialog1.FileName = ""
                .OpenFileDialog1.Filter = StrArchivos
                .OpenFileDialog1.ShowDialog()
                Archivo = .OpenFileDialog1.FileName


            End With
        Catch ex As Exception

        End Try
        Return Archivo
    End Function

    Private Sub DgrDocumentosCasos_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDocumentosCasos.CambiaFila
        Try
            cmdD.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DgrCasos_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrCasos.CambiaFila
        cmdCasos.GrabarGridVariasTablas()
        'CtrlForma.GetCasosRelacionados()
    End Sub

    Private Sub TxtCaso_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCaso.KeyDown
        Try

            Caso = CType(TxtCaso.EditValue, Long)
            'Doc = TxtDocumento.EditValue
            If e.KeyCode = Keys.Down Then
                Caso = Caso - 1

            End If
            If e.KeyCode = Keys.Up Then
                Caso = Caso + 1

            End If
            TxtCaso.Text = CType(Caso, String)
            CtrlForma.LeerEvento(True, 0)
            MostrarCaso(Caso)
            CtrlForma.GetDocumentosCasos(False)
            CtrlForma.GetCasosRelacionados()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TxtCaso_TeclaEnter(Sender As Object) Handles TxtCaso.TeclaEnter
        Caso = TxtCaso.Text
        CtrlForma.LeerEvento(True, 0)
        MostrarCaso(Caso)
        CtrlForma.GetDocumentosCasos(False)
        CtrlForma.GetCasosRelacionados()

        Referencia.CampoClave1 = Tercero.TxtClave.Text

    End Sub

    Private Sub Tercero_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles Tercero.MostrarMaestro

        If e.KeyCode = Keys.F11 Then
            CL_FuncionesFormulario.TblTercero_MostrarMaestro(Tercero.TxtClave.Text)
        End If
    End Sub
End Class