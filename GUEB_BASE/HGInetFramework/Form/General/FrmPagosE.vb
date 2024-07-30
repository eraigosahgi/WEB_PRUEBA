Imports FworkHgi
Public Class FrmPagosE
    Dim PAgosElectronicos As New Cl_PagosElectronicos(Me)
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim Origen As Byte
    Dim LokEntidad As HgiLoockup
    Dim LokTipoCuenta1 As HgiLoockup
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Public StrOpcion As String
    Public Sub New(ByVal POrigen As Byte)
        Origen = POrigen
        InitializeComponent()
        Select Case POrigen
            Case 1
                ChkGeneral.Visible = False
                ChkRetirados.Visible = False
                ChkVacaciones.Visible = False
            Case 2
                Me.TblTransaccion.Visible = False
                Me.TblParametro1.Visible = False
                Me.SpnDocInicial.Visible = False
                Me.SpnDocFinal.Visible = False
                Me.DatFechaI.Visible = False
                Me.FechaF.Visible = False
                Me.LblDocI.Visible = False
                Me.LblDocF.Visible = False
                Me.LblFinicial.Visible = False
                Me.LblFFinal.Visible = False
                Me.TblTercero.Tabla = "TblEmpleados"
                Me.TblTercero.titulo = "Empleado"
                If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
                    MostrarCombo1(True, 0, LblCombo1A)
                End If
        End Select


    End Sub
    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        TblTransaccion.TxtClave.Text = ""
        DatFechaI.Text = Now.Date
        FechaF.Text = Now.Date
        Me.FechaElab.Text = Now.Date
        Me.FechaApl.Text = Now.Date
        LokEntidad = Cl_Funciones.GetHgiLookup("TblEntidades", 2)
        LokTipoCuenta1 = Cl_Funciones.GetHgiLookup("TipoCuenta", 2)
        Cl_FuncionesForms.CentrarForma(Me)
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                StrOpcion = "10621"
            Case 2
                StrOpcion = "30612"
            Case Else
                StrOpcion = "10621"
        End Select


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
                DgrDetalle.SoloLectura = True
            End If
        Next

    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub FechaI_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatFechaI.EditValueChanged
        SpnDocInicial.EditValue = Cl_FuncionesBD.GetPagoDocI(TblTransaccion.TxtClave.Text, DatFechaI.EditValue)
    End Sub

    Private Sub FechaF_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FechaF.EditValueChanged
        SpnDocFinal.EditValue = Cl_FuncionesBD.GetPagoDocF(TblTransaccion.TxtClave.Text, FechaF.EditValue)
    End Sub


    Private Sub Transaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
        SpnDocInicial.EditValue = Cl_FuncionesBD.GetPagoDocI(TblTransaccion.TxtClave.Text, DatFechaI.EditValue)
        SpnDocFinal.EditValue = Cl_FuncionesBD.GetPagoDocF(TblTransaccion.TxtClave.Text, FechaF.EditValue)

    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id" & vbCrLf
            StrSql += ",StrUsuario as Usuario" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf

            StrSql += ",StrNombre as Nombre" & vbCrLf
            StrSql += ",StrEntidad as Entidad" & vbCrLf
            StrSql += ",IntTipoCuenta as Tipo" & vbCrLf
            StrSql += ",StrCuenta as Cuenta" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql += ",StrDocumento as Documento" & vbCrLf
            StrSql += ",StrObservaciones as Observaciones" & vbCrLf
            StrSql += ",StrArchivo as Archivo" & vbCrLf
            StrSql += "From TblConsignacion " & vbCrLf
            StrSql += "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            StrSql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSql += " AND IntOrigen = " & Origen & vbCrLf
            StrSql += "Order by IntId" & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
            'cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            'cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            'cmd.ds.Tables("TB1").Columns("Banco").DefaultValue = Banco.TxtClave.Text
            With DgrDetalle.GridView1

                .Columns("Id").Visible = False
                .Columns("Usuario").Visible = False
                '.Columns("Ano").Visible = False
                '.Columns("Periodo").Visible = False
                '.Columns("Banco").Visible = False

                DgrDetalle.Formatogrid(False)
                .BestFitColumns()
                '.Columns("Detalle").Width = 250
                '.Columns("Entidad").ColumnEdit = LokEntidad
                .Columns("Entidad").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEntidades", 2)

                .Columns("Entidad").Width = 160
                .Columns("Tipo").ColumnEdit = LokTipoCuenta1
                .Columns("Entidad").Width = 80
                .Columns("Archivo").Width = 200
                DgrDetalle.PonerFormatoColumna("Archivo", FormatoBtn)

                .Columns("Valor").Width = 100
                .Columns("Documento").DisplayFormat.FormatString = ""



                'DgrDetalle.AltoAnchoGrid(1500, 1500, 9)
                DgrDetalle.PonerTotalGrid("Valor", 1)
                DgrDetalle.PonerTotalGrid("Cuenta", 2)
                '.Columns("Valor").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValorA

            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub HgiBoton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsignacion.Click
        Cl_PagosElectronicos.DetalleConsignacion(Origen, Me.Banco.TxtClave.Text, TblEntidad, TblTercero, TblSucursal, TblCCosto, TblSubCCosto, TblTransaccion.TxtClave.Text, 2, DatFechaI.EditValue, FechaF.EditValue, SpnDocInicial.EditValue, SpnDocFinal.EditValue, ChkGeneral.EditValue, ChkVacaciones.EditValue, ChkRetirados.EditValue, CboCombo1A.Text, TblParametro1)

        LeerDetalle(True)
    End Sub




    Private Sub Guardar()
        cmd.GrabarGrid()

    End Sub


    Private Sub Banco_TeclaEnter(ByVal Sender As Object) Handles Banco.TeclaEnter
        ArcArchivo.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\" & Banco.CboDatos.Text & "-" & MonthName(Month(Date.Now), True) & Cl_FuncionesFecha.Dia2(Date.Now) & ".Txt"
        LeerDetalle(True)
    End Sub



    Private Sub CmdPlano_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPlano.Click
        Try
            If PAgosElectronicos.GeneraPlano(Banco.TxtClave.Text, Origen, Banco.TxtClave.Text, ChkMatricular.Checked, ChkEditar.Checked, ArcArchivo.TxtArchivo.Text, FechaElab.EditValue, FechaApl.EditValue) Then
                Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
            Else
                Cl_FuncionesForms.MensajeCriticoOk("proceso No Generado")

            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub CmdEmail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEmail.Click
        Cl_PagosElectronicos.EnvioMails(Origen, Banco.TxtClave.Text, ChkMatricular.Checked, ChkEditar.Checked, ArcArchivo.TxtArchivo.Text, FechaElab.EditValue, FechaApl.EditValue)
    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Guardar()
    End Sub


    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        Guardar()
    End Sub

    Private Sub TblEntidad_TeclaEnter(ByVal Sender As Object) Handles TblEntidad.TeclaEnter

    End Sub
    Private Sub MostrarCombo1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte, ByRef PLabeL As HgiLabel)
        With CboCombo1A
            Select Case PTipo
                Case 0
                    PLabeL.Text = "Novedad"
                    .Text = "Nomina"

            End Select
            PLabeL.Visible = Pmostrar
            .Visible = Pmostrar
        End With

    End Sub

    Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
        Dim Archivo As String
        Try
            With DgrDetalle.GridView1
                Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo")
            End With
        Catch ex As Exception
            Archivo = ""
        End Try
        Try
            Select Case e.Button.Index
                Case 0
                    Archivo = BuscarArchivo(Archivo)
                    With DgrDetalle.GridView1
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

    Private Sub BtnAnexar_Click(sender As Object, e As EventArgs) Handles BtnAnexar.Click
        Dim strSql As String
        Dim FDAbrir As New OpenFileDialog()
        'Dim StrArchivos As String = "Archivos de Csv (*.Csv)|*.Csv|Todos los archivos (*.*)|*.*"
        Dim StrArchivos As String = "Todos los archivos (*.*)|*.*|Archivos de Csv (*.Csv)|*.Csv"
        Dim ArchivoCsv() As String
        Try


            With FDAbrir
                '.InitialDirectory = Cl_VariablesGlobales.Ruta1
                '.DefaultExt = "*.Csv"
                .DefaultExt = "*.*"
                .Multiselect = False



                .FileName = ""
                .Filter = StrArchivos

                If .ShowDialog() = DialogResult.OK Then
                    ArchivoCsv = .FileNames
                    ' Open the file and use the contents. 
                    'System.Diagnostics.Process.Start(filename)
                Else
                    Exit Sub
                End If
            End With





            TxtAnexos.Text = FDAbrir.FileName


        Catch ex As Exception

        End Try

        Try

            strSql = "Update TblConsignacion Set StrArchivo = '" & TxtAnexos.Text & "'" & vbCrLf
            strSql += "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            strSql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            strSql += " AND IntOrigen = " & Origen & vbCrLf
            Cl_Funciones.EjecutaInstruccion(strSql, 1)

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
        LeerDetalle(False)
    End Sub
End Class
