Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmComprobantes
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDParInterfaz As Cl_EjecutarSQL
    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim StrSql As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource
    Dim BolRegistronuevo As Boolean = False
    Dim RepValor As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepNaturaleza As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepTipoRestriccion As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepDocumento As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepTercero As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepAgrupar As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepBase As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepDetalle1 As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepCCosto As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim LokRegimen As HgiLoockup
    Dim LokTipoPersona As New HgiLoockup

    ''' <summary>
    ''' Nombre del Informe 
    ''' </summary>
    ''' <remarks></remarks>
    Public ninforme As String = "Maestro de Líneas"

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Comprobantes"
        StrSql = "SELECT IntEmpresa as Empresa"
        StrSql += ",StrIdComprobante as Codigo"
        StrSql += ",StrDescripcion as Descripcion, " & vbCrLf
        StrSql += "IntManConsecutivo as ControlConsecutivo" & vbCrLf
        StrSql += "FROM TblComprobantes" & vbCrLf
        StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "And StrIdComprobante <> '0'"

        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        TxtEmpresa.DataBindings.Add(New Binding("Text", LECTOR, "Empresa", True))
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        ChkControlConsecutivo.DataBindings.Add(New Binding("Checked", LECTOR, "ControlConsecutivo", True))

        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR

        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)
        '
        FormatoGrid()
    End Sub


    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
        HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
    End Sub

    ''' <summary>
    ''' Ordenar
    ''' </summary>
    ''' <param name="Campo"></param>
    ''' <param name="Asc"></param>
    ''' <remarks></remarks>
    Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
        Dim PAsc As String
        If Asc = 1 Then
            PAsc = " Asc"
        Else
            PAsc = " Desc"
        End If
        LECTOR.Sort = Campo & PAsc
    End Sub

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 2, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)


    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region


    Private Sub HgiText1_EditValueChanged(sender As Object, e As EventArgs) Handles HgiText1.EditValueChanged
        If BolRegistronuevo = False Then
            TxtTransaccion.Text = GetTransaccioncontabilidad()
            GetParContabilidad()
        End If


    End Sub

    Private Function GetTransaccioncontabilidad() As String
        Dim strcondicion As String = ""
        strcondicion = "Where Strcomprobante = '" & HgiText1.Text & "'"
		strcondicion += "And Intempresa = " & Cl_VariablesGlobales.EmpresaActual
        Return Cl_FuncionesBD.GetCampoTablaString("TblTransacciones", "IntIdTransaccion", strcondicion)
    End Function
    Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click

        Dim TransaccionNew As String
        If MsgBox("Esta Seguro de Cargar la Parametrización? , Se Eliminara La parametrizacion Actual", vbYesNo) = vbYes Then
            TransaccionNew = InputBox("Transaccion")
            If TransaccionNew <> "" Then
                Cl_FuncionesBD.CargarTablaTransaccion("TblParametrosContabilidadAdm", TxtTransaccion.Text, TransaccionNew, "IntTransaccion", True, True)
                GetParContabilidad()
            End If
        End If

    End Sub

    Private Sub GetParContabilidad()
        Dim Strsql As String
        Dim TipoTr As Integer
        Dim TipoInterfaz As Integer
        CMDParInterfaz = New Cl_EjecutarSQL(1)
        Try
            TipoTr = Cl_FuncionesBD.GetTransaccionCampoInteger(TxtTransaccion.Text, "IntCausacion")
        Catch ex As Exception
            TipoTr = 0
        End Try
        Try
            TipoInterfaz = CInt(RgTipoInterfaz1.EditValue)
        Catch ex As Exception
            TipoInterfaz = 0
        End Try

        Try
            RgTipoInterfaz1.Properties.Items(2).Enabled = True
        Catch ex As Exception

        End Try



        With RepValor
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"

            Select Case TipoTr
                Case 3
                    Select Case TipoInterfaz
                        Case 0
                            .DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmCauDTrValor")
                            .DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTrValor")
                        Case Else
                            .DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTrValor")

                    End Select
                Case Else
                    .DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTrValor")
            End Select



            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With


        With RepNaturaleza
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
            .DataSource = Cl_Funciones.GetDatosFijos("Naturaleza")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try

        End With

        With RepTipoRestriccion
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
            .DataSource = Cl_Funciones.GetDatosFijos("TipoRestriccion")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try

        End With



        With RepDocumento
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazDocumento")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepTercero
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTercero")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepAgrupar
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazAgrupar")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepBase
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazBase")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepDetalle1
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazDetalle")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepCCosto
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
            .DataSource = Cl_Funciones.GetDatosFijos("OrCCosto")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With





        Try
            If HgiText1.Text <> "" Then
                Strsql = "Select " & vbCrLf
                Strsql += "IntEmpresa As Empresa" & vbCrLf
                Strsql += ",IntTransaccion As Transaccion" & vbCrLf
                Strsql += ",IntCabeza As Cabeza" & vbCrLf
                Strsql += ",IntId As Id " & vbCrLf
                Strsql += ",IntTipo As Tipo " & vbCrLf
                Strsql += ",IntValor As Valor" & vbCrLf
                Strsql += ",StrCartera As Cartera" & vbCrLf
                Strsql += ",StrFPago As FPago" & vbCrLf
                Strsql += ",IntTipoTercero As TipoTercero" & vbCrLf
                Strsql += ",IntResp05 As Resp05" & vbCrLf
                Strsql += ",IntRegimenTercero As RegimenTercero" & vbCrLf
                Strsql += ",StrParametro1Tercero As Par1Tercero" & vbCrLf
                Strsql += ",StrTarActividad As TarAct" & vbCrLf


                Strsql += ",StrVendedor As Vendedor" & vbCrLf
                Strsql += ",StrLinea As Clase" & vbCrLf
                Strsql += ",StrIva As Iva" & vbCrLf
                Strsql += ",StrImpuesto1 As Impuesto1" & vbCrLf
                Strsql += ",StrIRetFte As RetFte"
                Strsql += ",StrSucursalF As SucursalF" & vbCrLf
                Strsql += ",StrCcostoF As CCostoF" & vbCrLf
                Strsql += ",StrNaturaleza As Naturaleza" & vbCrLf
                Strsql += ",Intporcentaje As Porcentaje" & vbCrLf
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    Strsql += ",StrCuentaNIIF As Cuenta" & vbCrLf
                    Strsql += ",StrCuentaPCGA As " & Cl_VariablesGlobales.TitCuentaAux

                Else
                    Strsql += ",StrCuentaPCGA As Cuenta" & vbCrLf
                    Strsql += ",StrCuentaNIIF As " & Cl_VariablesGlobales.TitCuentaAux

                End If

                Strsql += ",StrSucursal As Sucursal" & vbCrLf
                ' SQL += ",IntOrCcosto As OrCCosto" & vbCrLf
                Strsql += ",StrCcosto As CCosto" & vbCrLf
                Strsql += ",StrSubCCosto As SubCCosto" & vbCrLf
                Strsql += ",StrDocumento As Documento" & vbCrLf
                Strsql += ",StrDocRef As DocRef" & vbCrLf
                Strsql += ",StrNit As Tercero" & vbCrLf
                Strsql += ",StrTercero2 As Tercero2" & vbCrLf
                Strsql += ",IntBase As Base" & vbCrLf
                Strsql += ",IntBase2 As Base2 " & vbCrLf
                Strsql += ",StrDetalle As Detalle" & vbCrLf
                Strsql += ",StrAgrupar As Agrupar" & vbCrLf
                Strsql += ",IntVigente As Grupo" & vbCrLf



                Strsql += "From tblparametroscontabilidadadm" & vbCrLf
                Strsql += "WHERE IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And IntTransaccion ='" & TxtTransaccion.Text & "'" & vbCrLf
                'Strsql += "And IntCabeza = " & CInt(RgTipoInterfaz.EditValue) & vbCrLf
                Strsql += "And IntCabeza = " & TipoInterfaz & vbCrLf
                With CMDParInterfaz

                    DgrParInterfaz.MDefecto()
                    DgrParInterfaz.DataSource = Nothing
                    DgrParInterfaz.DataSource = CMDParInterfaz.SelectSqlDataSet(Strsql, "TB1").Tables(0)


                    .ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                    .ds.Tables(0).Columns("Transaccion").DefaultValue = TxtTransaccion.Text
                    .ds.Tables(0).Columns("Cabeza").DefaultValue = RgTipoInterfaz1.EditValue
                    .ds.Tables(0).Columns("Tipo").DefaultValue = TipoTr
                    .ds.Tables(0).Columns("Cartera").DefaultValue = "*"
                    .ds.Tables(0).Columns("Naturaleza").DefaultValue = 1
                    .ds.Tables(0).Columns("FPago").DefaultValue = "*"
                    .ds.Tables(0).Columns("TipoTercero").DefaultValue = "*"
                    .ds.Tables(0).Columns("Resp05").DefaultValue = "*"
                    .ds.Tables(0).Columns("RegimenTercero").DefaultValue = "*"
                    .ds.Tables(0).Columns("Par1Tercero").DefaultValue = "*"
                    .ds.Tables(0).Columns("TarAct").DefaultValue = "*"
                    .ds.Tables(0).Columns("Documento").DefaultValue = "Documento"
                    .ds.Tables(0).Columns("Tercero").DefaultValue = "Tercero"
                    .ds.Tables(0).Columns("DocRef").DefaultValue = "Dcto Ref"
                    .ds.Tables(0).Columns("Agrupar").DefaultValue = "Documento"
                    .ds.Tables(0).Columns("Base").DefaultValue = ""
                    .ds.Tables(0).Columns("Base2").DefaultValue = ""
                    .ds.Tables(0).Columns("Vendedor").DefaultValue = "*"
                    .ds.Tables(0).Columns("Clase").DefaultValue = "*"
                    .ds.Tables(0).Columns("Iva").DefaultValue = "*"
                    .ds.Tables(0).Columns("Impuesto1").DefaultValue = "*"
                    .ds.Tables(0).Columns("RetFte").DefaultValue = "*"
                    .ds.Tables(0).Columns("SucursalF").DefaultValue = "*"
                    .ds.Tables(0).Columns("CCostoF").DefaultValue = "*"
                    .ds.Tables(0).Columns("Sucursal").DefaultValue = "="
                    .ds.Tables(0).Columns("CCosto").DefaultValue = "="
                    .ds.Tables(0).Columns("SubCCosto").DefaultValue = "="
                    .ds.Tables(0).Columns("Porcentaje").DefaultValue = 1
                    .ds.Tables(0).Columns("Cuenta").DefaultValue = "0"
                    .ds.Tables(0).Columns(Cl_VariablesGlobales.TitCuentaAux).DefaultValue = "0"
                    .ds.Tables(0).Columns("Grupo").DefaultValue = 1
                End With
                With DgrParInterfaz.GridView1
                    DgrParInterfaz.Formatogrid(False)
                    DgrParInterfaz.AltoAnchoGrid(760, 760, 13)
                    .Columns("Empresa").Visible = False
                    .Columns("Transaccion").Visible = False
                    .Columns("Cabeza").Visible = False
                    .Columns("Id").Visible = False
                    .Columns("Tipo").Visible = False


                    .Columns("Valor").ColumnEdit = RepValor
                    .Columns("Valor").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Valor").Width = 55

                    Try
                        .Columns("FPago").Tag = "TblFormasdePago"
                        .Columns("FPago").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                        .Columns("FPago").Width = 40
                    Catch ex As Exception

                    End Try

                    .Columns("TipoTercero").Tag = "TblTiposTercero"
                    .Columns("TipoTercero").Width = 40
                    .Columns("TipoTercero").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left

                    .Columns("Resp05").Width = 40
                    .Columns("Resp05").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left


                    .Columns("RegimenTercero").Tag = "TblRegimenTrib"
                    .Columns("RegimenTercero").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("RegimenTercero").Width = 40
                    .Columns("Par1Tercero").Tag = "TblTerParametro1"
                    .Columns("Par1Tercero").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Par1Tercero").Width = 40

                    .Columns("TarAct").Tag = "TblTarifasCree"
                    .Columns("TarAct").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("TarAct").Width = 40

                    .Columns("Clase").Tag = "TblClases"
                    .Columns("Clase").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Clase").Width = 40
                    .Columns("Vendedor").Tag = "TblVendedores"
                    .Columns("Vendedor").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Vendedor").Width = 40
                    .Columns("Iva").Tag = "TblIvas"
                    .Columns("Iva").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Iva").Width = 40
                    .Columns("Impuesto1").Tag = "TblImpuesto1"
                    .Columns("Impuesto1").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Impuesto1").Width = 40
                    .Columns("RetFte").Tag = "TblRetencionFte"
                    .Columns("RetFte").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("RetFte").Width = 40
                    .Columns("SucursalF").Tag = "TblSucursales"
                    .Columns("SucursalF").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("SucursalF").Width = 40
                    .Columns("CCostoF").Tag = "TblCCosto"
                    .Columns("CCostoF").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("CCostoF").Width = 40

                    .Columns("Cartera").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    .Columns("Cartera").Width = 40

                    .Columns("Grupo").Width = 40
                    .Columns("Grupo").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right


                    .Columns("Cuenta").Tag = Cl_VariablesGlobales.PlanContable
                    .Columns(Cl_VariablesGlobales.TitCuentaAux).Tag = Cl_VariablesGlobales.PlanContableAux
                    .Columns("Sucursal").Tag = "TblSucursales"
                    .Columns("CCosto").Tag = "TblCCosto"
                    .Columns("SubCCosto").Tag = "TblSubCCosto"





                    .Columns("Naturaleza").ColumnEdit = RepNaturaleza
                    .Columns("Documento").ColumnEdit = RepDocumento
                    .Columns("DocRef").ColumnEdit = RepDocumento
                    .Columns("Tercero").ColumnEdit = RepTercero
                    .Columns("Tercero2").ColumnEdit = RepTercero
                    '.GridView1.Columns("OrCCosto").ColumnEdit = RepCCosto
                    .Columns("Agrupar").ColumnEdit = RepAgrupar
                    .Columns("Detalle").Tag = "InterfazDetalle"
                    '.GridView1.Columns("Detalle").ColumnEdit = RepDetalle
                    '.GridView1.Columns("Detalle").ColumnEdit = Cl_Funciones.GetDatosFijos("InterfazDetalle")
                    .Columns("Base").ColumnEdit = RepBase
                    .Columns("Base2").ColumnEdit = RepBase

                    If TipoInterfaz = 2 Then
                        .Columns("FPago").Visible = True
                    Else
                        .Columns("FPago").Visible = False
                    End If
                    .Columns("Cartera").Visible = False
                    .Columns("Iva").Visible = False
                    .Columns("Impuesto1").Visible = False
                    .Columns("RetFte").Visible = False
                    .Columns("Clase").Visible = False
                    .Columns("Vendedor").Visible = False
                    .Columns("SucursalF").Visible = False
                    .Columns("CCostoF").Visible = False




                    Select Case TipoTr
                        Case 1
                            Select Case TipoInterfaz
                                Case 0
                                    .Columns("Iva").Visible = True
                                    .Columns("Impuesto1").Visible = True
                                    .Columns("RetFte").Visible = True
                                    .Columns("Clase").Visible = True
                                    .Columns("Vendedor").Visible = True
                                    .Columns("SucursalF").Visible = True
                                    .Columns("CCostoF").Visible = True
                                Case 1
                                    .Columns("Cartera").Visible = True
                                    .Columns("Clase").Visible = True
                                    .Columns("Vendedor").Visible = True
                                    .Columns("SucursalF").Visible = True
                                    .Columns("CCostoF").Visible = True

                                Case 2
                                    .Columns("FPago").Visible = True



                            End Select
                        Case 2
                        Case 3
                            Select Case TipoInterfaz
                                Case 0
                                    .Columns("Iva").Visible = True
                                    .Columns("RetFte").Visible = True
                                    .Columns("Clase").Visible = True

                                Case 1
                                    .Columns("Clase").Visible = True
                                    .Columns("SucursalF").Visible = True
                                    .Columns("CCostoF").Visible = True

                                Case 2
                                    .Columns("FPago").Visible = True



                            End Select

                    End Select


                    If Cl_VariablesGlobales.ModoGral <> 2 Then
                        .Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = False

                    End If





                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub



    Private Sub DgrParInterfaz_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrParInterfaz.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            Respuesta = True
            PStrValor = CStr(e.Value)
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            PintColumna = DgrParInterfaz.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = LCase(DgrParInterfaz.GridView1.Columns(PintColumna).FieldName)

            Select Case PstrCampo
                Case "cuenta"

                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, True) = False Then
                        Respuesta = False

                    Else
                        Respuesta = True

                        With DgrParInterfaz.GridView1
                            '.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                            .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
                            If Cl_VariablesGlobales.ModoGral = 2 Then
                                .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
                            End If

                        End With


                    End If
                Case LCase(Cl_VariablesGlobales.TitCuentaAux)
                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, True, True) = False Then
                        Respuesta = False
                        With DgrParInterfaz.GridView1
                            .SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                        End With
                    End If



            End Select
            'ActualizaDatos()
            If Respuesta = False Then
                'e.ErrorText = " El campo " & DgrDetalle.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
                e.ErrorText = Mensaje
                e.Valid = False
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub Guardar()

        CMDParInterfaz.GrabarGrid()
        HgiNavegar1.Guardar()
        BolRegistronuevo = False
    End Sub

    Private Sub Transaccion_TeclaEnter(Sender As Object) Handles TxtTransaccion.TeclaEnter
        Dim transaccionactionactual As String = ""
        Cl_FuncionesBD.CrearTransaccionContable(TxtTransaccion.Text, HgiTextDescripcion.Text)
        transaccionactionactual = GetTransaccioncontabilidad()
        If transaccionactionactual <> TxtTransaccion.Text Then
            'se actualiza la transaccion en los parametros de contabilidad
            Cl_FuncionesBD.SetParametrosContabilidadCamposStrig(transaccionactionactual, "IntTransaccion", TxtTransaccion.Text)
            'se asigna el comprobante a la nueva transaccion
            Cl_FuncionesBD.SetTransaccionCamposStrig(TxtTransaccion.Text, "Strcomprobante", HgiText1.Text)
            'se elimina el comprobante de la transaccion anterior
            Cl_FuncionesBD.SetTransaccionCamposStrig(transaccionactionactual, "Strcomprobante", "")
		Else
			'se asigna el comprobante a la nueva transaccion
			Cl_FuncionesBD.SetTransaccionCamposStrig(TxtTransaccion.Text, "Strcomprobante", HgiText1.Text)
			
        End If

        GetParContabilidad()

    End Sub

    Public Sub nuevo()
        BolRegistronuevo = True
        DgrParInterfaz.DataSource = Nothing
        TxtTransaccion.Text = ""
        HgiNavegar1.Nuevo()
    End Sub

    Private Sub RgTipoInterfaz1_EditValueChanged(sender As Object, e As EventArgs) Handles RgTipoInterfaz1.EditValueChanged
        Try
            CMDParInterfaz.GrabarGrid()
        Catch ex As Exception

        End Try
        GetParContabilidad()
    End Sub

    Private Sub DgrParInterfaz_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrParInterfaz.CambiaColumna

    End Sub
End Class