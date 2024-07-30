Option Strict Off
Option Explicit On
Imports FworkHgi
''' <summary>
''' Clase General para maestros
''' </summary>
''' <remarks></remarks>
Public Class HgiNavegar
    Inherits System.Windows.Forms.UserControl

#Region "Variables"
    Public FuncionesForms As Cl_FuncionesForms
    Public frm As Object
    ''' <summary>
    ''' Nro de registros del origen de datos
    ''' </summary>
    ''' <remarks></remarks>
    Public NroRegistros As Integer
    ''' <summary>
    ''' Posición del registro actual
    ''' </summary>
    ''' <remarks></remarks>
    Public Posicion As Integer
    ''' <summary>
    ''' Posición Anterior por si cancelan
    ''' </summary>
    ''' <remarks></remarks>
    Public PosicionAnt As Integer
    ''' <summary>
    ''' Operaciones posibles en el navegador
    ''' </summary>
    ''' <remarks></remarks>
    Public Operacion As Accion = Accion.Consultar
    ''' <summary>
    ''' Varable de operaciones con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    ''' <summary>
    ''' Accion en el navegador Nuevo="",Editar="",Eliminar=""
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum Accion
        Nuevo
        Editar
        Eliminar
        Consultar
        Cancelar
    End Enum
    ''' <summary>
    ''' Nombre del campo activo para filtrar-y otros
    ''' </summary>
    ''' <remarks></remarks>
    Public ncampoactivo As String
    ''' <summary>
    ''' valor del campo activo para filtrar
    ''' </summary>
    ''' <remarks></remarks>
    ''' 
    Public valorcampoactivo As String
    ''' <summary>
    ''' Indica si los campos estan filtrados o no
    ''' </summary>
    ''' <remarks></remarks>
    ''' 
    Public filtrado As Boolean = False
    ''' <summary>
    ''' Descripci{on del campo para mostrar en la búsqueda
    ''' </summary>
    ''' <remarks></remarks>
    Public descampo As String = ""
    Public campoactivo As Control
    Public camposactivos() As Control
    Public strfiltro As String = ""
    Public tipocampo As String = ""
    Public ninforme As String = ""
    Public BaseDatos As Integer = 1
    Public OpcEditar As Integer = 1
    Public OpcNuevo As Integer = 1
    Public OpcEliminar As Integer = 1
    Public OpcImprimir As Integer = 1
    Public formBuscar As FrmFiltrar

    Dim PintAlto As Integer
    Dim PintArr As Integer
#End Region

#Region "EventosBotones"

    'Nuevo Registro
    Private Sub CmdNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdNuevo.Click
        Operacion = Accion.Nuevo
        Me.QuitarFiltro()
        Try

            Call frm.ActivarCampos(False)
        Catch ex As Exception
            Call Me.ActivarCampos(False)
        End Try
        Try
            Call frm.Nuevo()
        Catch ex As Exception
            Me.Nuevo()
        End Try
        Try
            frm.hgitext1.focus()
        Catch ex As Exception

        End Try

    End Sub

    'Guardar
    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        DatFechaAct.EditValue = Date.Now
        Try
            'Cl_VariablesGlobales.ValidaCampos = True

            Call frm.Guardar()
        Catch ex As Exception
            Try
                Cl_FuncionesForms.RecorreControlesTab(frm.registro, False, 3, Me)
                If Cl_VariablesGlobales.ValidaCampos Then
                    Me.Guardar()
                    CmdNuevo.Focus()
                Else
                    Cl_FuncionesForms.MensajeCritico("Hay Campos que no cumplen los criterios")
                End If
            Catch ex1 As Exception

            End Try

        End Try


    End Sub
    'Eliminar
    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        Try
            Call frm.Eliminar()
        Catch ex As Exception
            Me.Eliminar()
        End Try
    End Sub
    'Editar
    Private Sub CmdEditar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEditar.Click
        Try
            Call frm.ActivarCampos(False)

        Catch ex As Exception
            Me.ActivarCampos(False)
        End Try
        Try
            Call frm.Editar()
        Catch ex As Exception
            Me.Editar()
        End Try
    End Sub
    'Primero
    Private Sub CmdPrimero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPrimero.Click
        Lector.MoveFirst()
        RegistroActual()
    End Sub
    'Anterior
    Private Sub CmdAnterior_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnterior.Click
        Lector.MovePrevious()
        RegistroActual()
    End Sub
    'Siguiente
    Private Sub CmdSiguiente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSiguiente.Click
        Lector.MoveNext()
        RegistroActual()
    End Sub
    'Ultimo
    Private Sub CmdUltimo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdUltimo.Click
        Lector.MoveLast()
        RegistroActual()
    End Sub
    'Buscar
    Private Sub CmdBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdBuscar.Click
        Try
            Call frm.Buscar()
        Catch ex As Exception
            Me.Buscar()
        End Try
    End Sub
    'Imprimir
    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        Try
            Call frm.Imprimir()
        Catch ex As Exception
            Me.imprimir()
        End Try
    End Sub
    'Cancelar
    Private Sub CmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCancelar.Click
        Try
            Call frm.Cancelar()
        Catch ex As Exception
            Me.Cancelar()

        End Try
    End Sub
    'Salir
    Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click
        Try
            Call frm.Salir()
        Catch ex As Exception
            Me.Salir()
        End Try
    End Sub

    'Quitar filtro
    Private Sub CmdDesFiltrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Call frm.QuitarFiltro()
        Catch ex As Exception
            Me.QuitarFiltro()
        End Try
    End Sub
#End Region

#Region "AccionesNavegar"
    ''' <summary>
    ''' Nuevo
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Nuevo()
        PosicionAnt = Posicion - 1
        Operacion = Accion.Nuevo
        Try
            Lector.AddNew()
            Me.ActivarBotones()
            frm.HgiText1.Focus()
            If Cl_VariablesGlobales.BolCrearMaestro = True Then
                frm.HgiText1.text = Cl_VariablesGlobales.PCodigo
            End If
        Catch ex As Exception
            Me.ActivarBotones()
        End Try
    End Sub

    ''' <summary>
    ''' Guarda el formulario
    ''' </summary>
    ''' <param name="PActivarBotones"> Cuando se envia en falso guarda el maestro, pero no activa  ni recarga el formulario</param>
    ''' <returns></returns>
    Public Function Guardar(Optional ByVal PActivarBotones As Boolean = True) As Boolean
        Dim result As String

        Dim changesDataSet As DataSet
        changesDataSet = CMD.ds.GetChanges()


        Lector.EndEdit()
        changesDataSet = CMD.ds.GetChanges()
        If CMD.ds.HasChanges Then
            Cl_Funciones.IniciarBarrarProgreso("Actualizando", False, False)
            If BaseDatos = 0 Then
                result = CMD.ActualizarDatosDataSetOLDB("TB1")
            Else
                result = CMD.ActualizarDatosDataSet2("TB1")
            End If
            Cl_Funciones.PararBarraProgreso()

            If result = "OK" Then
                Guardar = True
                Operacion = Accion.Consultar

                If PActivarBotones Then
                    ActivarBotones()

                    Try
                        Call frm.ActivarCampos(True)
                    Catch ex As Exception
                        Call Me.ActivarCampos(True)
                    End Try

                End If

            Else
                Guardar = False
                Cl_FuncionesForms.MensajeCritico(result)

            End If
        Else
            Operacion = Accion.Consultar
            If PActivarBotones Then
                ActivarBotones()
                Try
                    Call frm.ActivarCampos(True)
                Catch ex As Exception
                    Call Me.ActivarCampos(True)
                End Try
            End If

        End If

        If Cl_VariablesGlobales.BolCrearMaestro Then
            frm.close
        End If

    End Function

    ''' <summary>
    ''' Editar
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Editar()
        Try
            PosicionAnt = Posicion - 1
            Operacion = Accion.Editar
            ActivarBotones()
            frm.hgitext1.Focus()
        Catch ex As Exception

        End Try

    End Sub
    ''' <summary>
    ''' Eliminar
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Eliminar()
        Try
            If Cl_FuncionesForms.MensajeInterrogacion("Está seguro de eliminar el registro actual", False) = DialogResult.Yes Then
                Lector.RemoveCurrent()
                Guardar()
                Operacion = Accion.Consultar
                ActivarBotones()
            End If
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Buscar
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Buscar(Optional ByVal MostrarDialogo As Boolean = True)
        Try

            If MostrarDialogo Then
                formBuscar.ShowDialog()

            Else
                If formBuscar.FilterControl1.FilterString <> "" Then
                    Try
                        formBuscar.FilterControl1.ApplyFilter()
                    Catch ex As Exception

                    End Try

                    Try
                        Cl_VariablesGlobales.CadenaFiltro = formBuscar.FilterControl1.FilterString
                    Catch ex As Exception

                    End Try

                End If
            End If

            Try
                ActivarBotones()
                'Me.QuitarFiltro()
                If NroRegistros > 0 Then
                    If formBuscar.FilterControl1.FilterString <> "" Then
                        PonerFiltro1()
                    End If
                    'PonerFiltro()
                Else
                    Cl_FuncionesForms.MensajeAdvertencia("No hay registros con los criterios de busqueda")
                    Me.QuitarFiltro()
                End If

                If Cl_VariablesGlobales.CadenaFiltro = "" Then
                    Me.QuitarFiltro()
                End If
                CmdSiguiente.Focus()

            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)

            End Try
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' Imprimir
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub imprimir()
        'CL_FuncionesFastReport.VisualizarInformeMaestros(Lector.List, "TB1", ninforme)
        Try



            Dim PstrInforme As String
            Dim PstrCaracteristicas As String
            Dim Informe As New Cl_Informes(frm)
            'Dim Informe As New Cl_Informes(Me.Parent)
            'Dim Strsql As String
            Dim j As Integer
            'Forma.GrupoReporte.ValidaGrupos()

            Dim PFuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
            Dim PTamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")

            Dim VCampos(13) As Cl_VariablesGlobales.CamposInf
            Try


                Informe.SetAnchoCampo(VCampos, 1, 100)
                Informe.SetAnchoCampo(VCampos, 2, 700)
                Informe.SetAnchoCampo(VCampos, 3, 100)
                Informe.SetAnchoCampo(VCampos, 4, 370)

                'Strsql = SqlOportunidades(Forma.GrupoReporte)


                PstrInforme = ninforme
                PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
                'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
                PstrInforme = UCase(PstrInforme)
                PstrCaracteristicas = UCase(PstrCaracteristicas)

                Informe.CrearInformeNav(Lector.DataSource, PstrInforme)


                Array.Resize(Informe.ACampos, 0)
                PintAlto = 15
                PintArr = 82


                'Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                If Lector.DataSource.Columns(0).ColumnName = "Empresa" Then

                    Informe.LlenarArr(VCampos(1), Lector.DataSource.Columns(1).ColumnName, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(2), Lector.DataSource.Columns(2).ColumnName, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Else

                    Informe.LlenarArr(VCampos(1), Lector.DataSource.Columns(0).ColumnName, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(2), Lector.DataSource.Columns(1).ColumnName, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If





                Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
                Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
                Dim PGrupoReporte As New GruposReporte
                Dim i As Integer
                PGrupoReporte.VUltimo = 1
                For j = 1 To PGrupoReporte.VUltimo
                    i = PGrupoReporte.VUltimo - j + 1
                    LlenarCamposGrupoMaes(Informe, Lector.DataSource, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
                Next j
                'Array.Resize(Informe.ACampos, 0)
                'PintArr = 10
                'PintAlto = 15
                'Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(3), "Oportunidades", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                'Informe.CrearTotal("Total", 5, Informe.ACampos)
                Informe.MostrarInformeScript()
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)

            End Try
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub
    Private Sub LlenarCamposGrupoMaes(ByVal Informe As Cl_Informes, ByVal PdataTable As DataTable, ByVal PGrupoReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel1 As New NivelReporte
        Dim Detalle As Boolean
        'Dim StrCampo1 As String = ""
        'Dim StrCampo2 As String = ""
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""

        Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Try


            Array.Resize(Informe.ACampos, 0)
            PintAlto = 15
            PintArr = 0
            pBolNegrilla = False
            Pnivel1.PbolImprime = True
            Pnivel1.CboNivel.Text = "Maestro"
            'Forma.GrupoReporte.EvaluaNivelGrupo(PintNivel, Pnivel,pBolNegrilla, PintArr, StrCodigo, StrDescripcion, StrDescripcion1, StrDescripcion2, StrDescripcion3, StrDescripcion4, StrDescripcion5)
            'If Len(Pnivel.CboNivel.Text) = 0 Then
            'Exit Sub
            'End If

            If PintNivel = PGrupoReporte.VUltimo Then
                Detalle = True
            Else
                Detalle = False
            End If

            'StrCampo = Pnivel.CboNivel.Text
            'report.Campo1.Text = "[" & ntabla & "." & PdataTable.Table.Columns.Item(0).ColumnName & "]"
            'StrCodigo = PdataTable.DataSource.Tables(0).Columns.Item(0).ColumnName

            If Lector.DataSource.Columns(0).ColumnName = "Empresa" Then
                StrCodigo = PdataTable.Columns(1).ColumnName
                StrDescripcion = PdataTable.Columns(2).ColumnName
            Else
                StrCodigo = PdataTable.Columns(0).ColumnName
                StrDescripcion = PdataTable.Columns(1).ColumnName

            End If

            'StrCampo1 = StrCodigo
            'StrCampo2 = StrDescripcion
            'PBorde = (Pnivel.CboBorde.EditValue)

            Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)



            Informe.ImprimeSeccion(PGrupoReporte, Pnivel1, PintNivel, VCampos)
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Cancelar
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Cancelar()
        Lector.CancelEdit()
        Operacion = Accion.Consultar
        ActivarBotones()
        CmdEditar.Focus()

    End Sub
    ''' <summary>
    ''' Salir
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Salir()
        Lector.EndEdit()
        Dim changesDataSet As DataSet
        changesDataSet = CMD.ds.GetChanges()
        If CMD.ds.HasChanges And CmdGrabar.Enabled Then
            If Cl_FuncionesForms.MensajeInterrogacion("Hay cambios pendientes por guardar, desea salir sin guardar?", False) = DialogResult.Yes Then
                Lector.CancelEdit()
                frm.close()
            End If
        Else
            Try
                frm.close()
            Catch ex As Exception

            End Try


        End If
    End Sub

    ''' <summary>
    ''' Quitar filtro activo
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub QuitarFiltro()
        Lector.RemoveFilter()
        ActivarBotones()
        'ToolTipFiltrado.Hide(TxtNroRegistro)
        CheckFiltro.Visible = False
        GroupHgiNavegar.Text = "Sin Filtro"
    End Sub

    Public Sub PonerFiltro1()
        '        ToolTipFiltrado.Show(Cl_VariablesGlobales.CadenaFiltro, TxtNroRegistro, 3000)
        GroupHgiNavegar.Text = ""
        CheckFiltro.Text = "Filtro = " & Cl_VariablesGlobales.CadenaFiltro
        CheckFiltro.Checked = True
        CheckFiltro.Visible = True
    End Sub


#End Region

#Region "MetodosGenerales"
    ''' <summary>
    ''' Método para activar los botones según la acción
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ActivarBotones()
        Try
            NroRegistros = Lector.Count

            Select Case Operacion
                'Nuevo
                Case Accion.Nuevo
                    CmdCancelar.Enabled = True
                    CmdGrabar.Enabled = True
                    CmdNuevo.Enabled = False
                    CmdBuscar.Enabled = False
                    CmdEditar.Enabled = False
                    CmdEliminar.Enabled = False
                    CmdImprimir.Enabled = False

                    'Editar
                Case Accion.Editar
                    CmdCancelar.Enabled = True
                    CmdGrabar.Enabled = True
                    CmdNuevo.Enabled = False
                    CmdBuscar.Enabled = True
                    CmdEditar.Enabled = False
                    CmdEliminar.Enabled = False
                    CmdImprimir.Enabled = True

                    'Consulta
                Case Accion.Consultar
                    If NroRegistros = 0 Then
                        If OpcNuevo = 1 Then
                            CmdNuevo.Enabled = True
                        Else
                            CmdNuevo.Enabled = False
                        End If
                        CmdGrabar.Enabled = False
                        CmdBuscar.Enabled = False
                        CmdCancelar.Enabled = False
                        CmdEditar.Enabled = False
                        CmdEliminar.Enabled = False
                        CmdImprimir.Enabled = False

                    Else
                        If OpcNuevo = 1 Then
                            CmdNuevo.Enabled = True
                        Else
                            CmdNuevo.Enabled = False
                        End If
                        CmdGrabar.Enabled = False
                        CmdBuscar.Enabled = True
                        CmdCancelar.Enabled = False

                        If OpcEditar = 1 Then
                            CmdEditar.Enabled = True
                        Else
                            CmdEditar.Enabled = False
                        End If

                        If OpcEliminar = 1 Then
                            CmdEliminar.Enabled = True
                        Else
                            CmdEliminar.Enabled = False
                        End If

                        If OpcImprimir = 1 Then
                            CmdImprimir.Enabled = True
                        Else
                            CmdImprimir.Enabled = False
                        End If
                    End If
                    'Cancelar
                Case Accion.Cancelar
                    If NroRegistros = 0 Then
                        If OpcNuevo = 1 Then
                            CmdNuevo.Enabled = True
                        Else
                            CmdNuevo.Enabled = False
                        End If
                        CmdGrabar.Enabled = False
                        CmdBuscar.Enabled = False
                        CmdCancelar.Enabled = False
                        CmdEditar.Enabled = False
                        CmdEliminar.Enabled = False

                    Else
                        Lector.Position = PosicionAnt
                        If OpcNuevo = 1 Then
                            CmdNuevo.Enabled = True
                        Else
                            CmdNuevo.Enabled = False
                        End If

                        CmdGrabar.Enabled = False
                        CmdBuscar.Enabled = True
                        CmdCancelar.Enabled = False

                        If OpcEditar = 1 Then
                            CmdEditar.Enabled = True
                        Else
                            CmdEditar.Enabled = False
                        End If

                        If OpcEliminar = 1 Then
                            CmdEliminar.Enabled = True
                        Else
                            CmdEliminar.Enabled = False
                        End If

                        If OpcImprimir = 1 Then
                            CmdImprimir.Enabled = True
                        Else
                            CmdImprimir.Enabled = False
                        End If

                    End If
            End Select
            RegistroActual()
            Try
                'Cl_Funciones.DefaultBoolean(ChkEtiquetas.Checked)
                'frm.hgigrid1.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
                frm.hgigrid1.SoloLectura = Not (CmdEliminar.Enabled)
                frm.hgigrid1.GridView1.OptionsBehavior.AllowDeleteRows = Cl_Funciones.DefaultBoolean(CmdEliminar.Enabled)

            Catch ex As Exception

            End Try

        Catch ex As Exception

        End Try
    End Sub

    ''' <summary>
    ''' Método para establecer el registro actual
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RegistroActual()
        Try


            If NroRegistros > 0 Then
                Posicion = Lector.Position + 1
            Else
                Posicion = 0
            End If
            LblRegistro.Text = " de " & NroRegistros
            TxtNroRegistro.Text = Posicion

            If NroRegistros = 0 Or NroRegistros = 1 Or Operacion = Accion.Nuevo Or Operacion = Accion.Editar Then
                CmdPrimero.Enabled = False
                CmdAnterior.Enabled = False
                CmdSiguiente.Enabled = False
                CmdUltimo.Enabled = False
            Else
                If Posicion = 1 Then
                    CmdPrimero.Enabled = False
                    CmdAnterior.Enabled = False
                    CmdSiguiente.Enabled = True
                    CmdUltimo.Enabled = True
                ElseIf Posicion = NroRegistros Then
                    CmdPrimero.Enabled = True
                    CmdAnterior.Enabled = True
                    CmdSiguiente.Enabled = False
                    CmdUltimo.Enabled = False
                Else
                    CmdPrimero.Enabled = True
                    CmdAnterior.Enabled = True
                    CmdSiguiente.Enabled = True
                    CmdUltimo.Enabled = True
                End If
            End If
            Try
                Select Case Operacion
                    Case Accion.Editar, Accion.Nuevo
                        Try
                            Call frm.ActivarCampos(False)
                        Catch ex As Exception
                            Me.ActivarCampos(False)
                        End Try

                    Case Accion.Consultar, Accion.Cancelar
                        'Lector.CancelEdit()
                        Try
                            Call frm.ActivarCampos(True)
                        Catch ex As Exception
                            Me.ActivarCampos(True)
                        End Try

                End Select

            Catch ex As Exception

            End Try
            'System.Windows.Forms.Application.DoEvents()
            Try
                Call frm.Posicionar()
            Catch ex As Exception

            End Try
        Catch ex As Exception

        End Try

    End Sub
    ''' <summary>
    ''' Posicionarse en registro por el numero
    ''' </summary>
    ''' <remarks></remarks>

    Public Sub AsignarForma()
        Me.Lector = frm.Lector
        Me.CMD = frm.cmd
        Me.ninforme = frm.Text
        formBuscar = New FrmFiltrar(frm.Lector)
        Me.ActivarBotones()
        Try
            FuncionesForms = New Cl_FuncionesForms(frm)

        Catch ex As Exception

        End Try
        Try
            Cl_FuncionesForms.RecorreControlesTab(frm.Registro, False, 1, Me)
        Catch ex As Exception
        End Try

        Try
            frm.ActivarCampos(True)
        Catch ex As Exception
            ActivarCampos(True)
        End Try
        Try
            Cl_Versiones.ActivarOperacionesBarra(Me, frm.Tag.ToString)
        Catch ex As Exception

        End Try

    End Sub
#End Region





    Private Sub HgiNavegar_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.TxtNroRegistro.Properties.Appearance.BackColor = Color.White
        Me.TxtNroRegistro.Properties.AppearanceFocused.BackColor = Color.White
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.BackColor = Color.White
        Me.LblRegistro.Properties.Appearance.BackColor = Color.White
        Me.LblRegistro.Properties.AppearanceFocused.BackColor = Color.White
        Me.LblRegistro.Properties.AppearanceReadOnly.BackColor = Color.White

    End Sub

    Private Sub TxtNroRegistro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtNroRegistro.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If CInt(TxtNroRegistro.Text) - 1 < NroRegistros Then
                    Lector.Position = CInt(TxtNroRegistro.Text) - 1
                    RegistroActual()
                Else
                    Lector.Position = NroRegistros
                    RegistroActual()
                End If
        End Select
    End Sub
    Private Sub Lector_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lector.PositionChanged
        RegistroActual()
    End Sub

    Private Sub CheckFiltro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckFiltro.CheckedChanged
        If CheckFiltro.Checked = False Then
            Me.QuitarFiltro()
        End If
    End Sub
    Public Sub ActivarCampos(ByVal activar As Boolean)
        Try
            Cl_FuncionesForms.RecorreControlesTab(frm.registro, activar, 2, Me)
        Catch ex As Exception
        End Try
    End Sub
    Public Sub Iniciar()
        Cl_Funciones.PararBarraProgreso()
        If Len(Cl_VariablesGlobales.PCodigo) > 0 And Cl_VariablesGlobales.BolCrearMaestro = False Then
            If Cl_VariablesGlobales.CampoActual = "Codigo" Then
                Me.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Cl_VariablesGlobales.PCodigo & "'"

            Else
                Me.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '%" & Cl_VariablesGlobales.PCodigo & "%'"
            End If
            Me.Buscar(False)
        End If
        If Cl_VariablesGlobales.BolCrearMaestro = True Then
            CmdNuevo.PerformClick()
            frm.hgitext1.focus()
            frm.focus()

        End If
        Cl_VariablesGlobales.PCodigo = ""
    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()




        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
End Class
