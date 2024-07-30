Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmGestionDocumental
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim StrOpcion As String
    'Public Shared FormatoPrecio As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit



    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load, RepBoton.Click
        Cl_FuncionesForms.CentrarForma(Me)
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

        'Dim Transacciones As String
        'PBodegas = Cl_Versiones.PermisosExtras(3, 0, 0)
        'If PBodegas <> "NO" Then
        '    Strsql += "And IntBodega IN(" & PBodegas & ")" & vbCrLf
        'End If

        'Dim Transacciones As String
        'Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
        'If Transacciones <> "NO" Then
        '    Cl_Versiones.ActivarOpcionesxTransaccion(ControlesActivar, TblTransaccion.TxtClave.Text)
        'End If




        'ControlesActivar(0).pcontrol = Me.CmdEliminar
        'ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Eliminar
        'ControlesActivar(1).pcontrol = Me.BtnCargar
        'ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Editar

        CmdVisualizar.Enabled = False

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                StrOpcion = "10741"

            Case 3
                StrOpcion = "30651"

            Case Else
                StrOpcion = "10741"


        End Select


        'Obtener los permisos del formulario para el usuario
        Dim permisosFrm As DataTable = Cl_Versiones.OpcionesxForm(StrOpcion)

        For i As Int32 = 0 To permisosFrm.Rows.Count - 1

            If permisosFrm.Rows(i)("Imprimir") Then
                FormatoBtn.Buttons.Item(1).Visible = True
                CmdVisualizar.Enabled = True
            End If

            If permisosFrm.Rows(i)("Editar") Then
                FormatoBtn.Buttons.Item(0).Visible = True
            End If

            If permisosFrm.Rows(i)("Imprimir") And permisosFrm.Rows(i)("Consultar") And (permisosFrm.Rows(i)("Editar") Or permisosFrm.Rows(i)("Ingresar") Or permisosFrm.Rows(i)("Eliminar") Or permisosFrm.Rows(i)("Anular") Or permisosFrm.Rows(i)("Gestion")) Then

            ElseIf permisosFrm.Rows(i)("Imprimir") And permisosFrm.Rows(i)("Consultar") Then
                DgrDetalle.SoloLectura = True
            End If
        Next

        'Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, StrOpcion)
        Cl_FuncionesForms.CentrarForma(Me)


        LeerDetalle(True)

    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntId" & vbCrLf
			StrSql += ",StrDocumento as Descripcion" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",StrTipoDoc as Tipo" & vbCrLf
            StrSql += ",StrClaseDoc as Clase" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",StrArchivo as Archivo" & vbCrLf
            StrSql += "From TblGestionDocumentos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSql += Cl_FuncionesBD.GetCondCombo(TblTablas, "StrTercero")
            Dim PTipos As String
            PTipos = Cl_Versiones.PermisosExtras(4, 0, 0)
            If PTipos <> "NO" Then
                StrSql += "And StrTipoDoc IN(" & PTipos & ")" & vbCrLf
            End If



            StrSql += "Order by IntId" & vbCrLf



            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            If TblTablas.Tabla = "TblTerceros" Then
                cmd.ds.Tables(0).Columns("Tercero").DefaultValue = TblTablas.TxtClave.Text
                cmd.ds.Tables(0).Columns("Empleado").DefaultValue = "0"




            End If


            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("IntId").Visible = False
            DgrDetalle.GridView1.Columns("Tercero").Visible = False
            DgrDetalle.GridView1.Columns("Empleado").Visible = False
            DgrDetalle.Formatogrid(False)
			DgrDetalle.GridView1.Columns("Descripcion").Width = 200
            DgrDetalle.GridView1.Columns("Tipo").Width = 100
            DgrDetalle.GridView1.Columns("Archivo").Width = 200
            DgrDetalle.AltoAnchoGrid(1800, 1800, 15)
            DgrDetalle.PonerFormatoColumna("Archivo", FormatoBtn)
            DgrDetalle.GridView1.Columns("Tipo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposDoc", 2)
            DgrDetalle.GridView1.Columns("Clase").ColumnEdit = Cl_Funciones.GetHgiLookup("TblClasesDoc", 2)
            'DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.SetPermisosGrid(StrOpcion)
            'DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.FormatoCantidad)


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub



    Private Sub Producto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Producto_TeclaEnter(ByVal Sender As Object)
        LeerDetalle(True)
    End Sub



    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try
            cmd.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub GuardarFacturacion()

    '    Dim str As String
    '    Try
    '        If cmd.ds.HasChanges Then
    '            str = cmd.ActualizarDatosDataSet(cmd.ds, "TB1")
    '            If str = "OK" Then
    '            Else
    '                Cl_FuncionesForms.MensajeCritico( str)
    '            End If
    '        End If
    '    Catch ex As Exception
    '    End Try

    'End Sub





    Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Byte = 0
        Dim PStrValor As String
        Dim Campo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            Respuesta = 0
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            Campo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)
            If Respuesta = 1 Then
                With DgrDetalle.GridView1
                    '.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                    DgrDetalle.MostrarMensaje(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                End With
            End If
            If Respuesta = 2 Then
                e.ErrorText = Mensaje
                e.Valid = False
            End If
            DgrDetalle.ActualizoColumna = True
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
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
        StrArchivos = "Archivos Pdf (*.Pdf)|*.Pdf|Todos los archivos (*.*)|*.*"
        'LblArchivo.Text = PTitulo
        Try
            With Me
                'If EsCopia Then
                '    .SaveFileDialog1.InitialDirectory = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaCopias")
                '    .OpenFileDialog1.InitialDirectory = .SaveFileDialog1.InitialDirectory
                'Else
                '    .SaveFileDialog1.InitialDirectory = Cl_VariablesGlobales.Ruta1
                '    .OpenFileDialog1.InitialDirectory = .SaveFileDialog1.InitialDirectory
                'End If





                .OpenFileDialog1.FileName = ""
                .OpenFileDialog1.Filter = StrArchivos
                .OpenFileDialog1.ShowDialog()
                Archivo = .OpenFileDialog1.FileName


            End With
        Catch ex As Exception

        End Try
        Return Archivo
    End Function


    Private Sub TblTablas_TeclaEnter(ByVal Sender As Object) Handles TblTablas.TeclaEnter
        LeerDetalle(True)
    End Sub

    ''' <summary>
    ''' Evento al presionar el botón Visualizar
    ''' </summary>
    ''' <param name="sender">botón visualizar</param>
    ''' <param name="e">evento presionado</param>
    ''' <remarks></remarks>
    Private Sub CmdVisualizar_Click(sender As Object, e As EventArgs) Handles CmdVisualizar.Click
        Dim archivo As String = DgrDetalle.GridView1.GetFocusedRowCellValue("Archivo")

        Cl_FuncionesArchivos.AbrirArchivoNavegador(archivo, 1)
    End Sub

    Private Sub TblTablas_Load(sender As Object, e As EventArgs) Handles TblTablas.Load

    End Sub
End Class