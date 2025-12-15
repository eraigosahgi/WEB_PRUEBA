Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmEmpresas
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CmdTercero As Cl_EjecutarSQL
    Public CmdResponsabilidades As Cl_EjecutarSQL
    Public CmdActividadesEco As Cl_EjecutarSQL
    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim SQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

    ''' <summary>
    ''' Variable para validar todos los campos
    ''' </summary>
    ''' <remarks></remarks>
    Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        EnlazarDatos()

        'Activar opciones de barra
        'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Try


            Me.Text = "Maestro de Empresas"
            SQL = "SELECT IntIdEmpresa as Codigo"
            SQL += ",StrEmpresa as Nombre" & vbCrLf
            SQL += ",StrTipoId AS TipoId" & vbCrLf
            SQL += ",StrNit AS Nit" & vbCrLf
            SQL += ",StrDV as DV" & vbCrLf
            SQL += ",StrDireccion as Direccion" & vbCrLf
            SQL += ",StrTelefono as Telefono" & vbCrLf
            SQL += ",StrFax as Fax" & vbCrLf
            SQL += ",StrMail as Mail" & vbCrLf
            SQL += ",StrWeb as Web" & vbCrLf
            SQL += ",StrCiudad as Ciudad" & vbCrLf
            SQL += ",IntRegimen as Regimen" & vbCrLf
            SQL += ",IntResp05 as Resp05" & vbCrLf
            SQL += ",IntResp07 as Resp07" & vbCrLf
            SQL += ",IntResp09 as Resp09" & vbCrLf
            SQL += ",IntResp35 as Resp35" & vbCrLf
            SQL += ",IntAutoretenedor as Autoretenedor" & vbCrLf
            SQL += ",IntGranContribuyente as GranContribuyente" & vbCrLf
            SQL += ",StrResolContri as ResolGC" & vbCrLf
            SQL += ",IntTipoPersona as TipoPersona" & vbCrLf
            SQL += ",StrActividad as ActividadEco" & vbCrLf
            'SQL += ",StrActividadEco as ActividadEco" & vbCrLf
            SQL += ",StrEan as EAN" & vbCrLf
            SQL += ",IntApl1 as LicAdm" & vbCrLf
            SQL += ",IntApl2 as LicCon" & vbCrLf
            SQL += ",IntApl3 as LicNom" & vbCrLf
            SQL += ",IntApl4 as LicPos" & vbCrLf
            SQL += ",StrSerialFacturaE as Serial" & vbCrLf
            SQL += ",StrSerialCloudServices as SerialPagos" & vbCrLf
            SQL += ",StrSeccionalDIAN as SeccionalDIAN" & vbCrLf
            SQL += ",IntAmbienteFENomina as AmbienteFENomina" & vbCrLf
            SQL += "From TblEmpresas"

            CMD = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
            LECTOR.MoveFirst()

            CMD.ds.Tables("TB1").Columns("TipoPersona").DefaultValue = 2
            CMD.ds.Tables("TB1").Columns("Regimen").DefaultValue = 2
            CMD.ds.Tables("TB1").Columns("AutoRetenedor").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("GranContribuyente").DefaultValue = 0


            'Enlace de datos
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))

            TxtNit.DataBindings.Add(New Binding("Text", LECTOR, "Nit", True))
            TxtDv.DataBindings.Add(New Binding("Text", LECTOR, "DV", True))
            TxtDireccion.DataBindings.Add(New Binding("Text", LECTOR, "Direccion", True))
            TxtTelefono.DataBindings.Add(New Binding("Text", LECTOR, "Telefono", True))
            TxtFax.DataBindings.Add(New Binding("Text", LECTOR, "Fax", True))
            TxtEmail.DataBindings.Add(New Binding("Text", LECTOR, "Mail", True))
            TxtWeb.DataBindings.Add(New Binding("Text", LECTOR, "Web", True))
            ChkAr.DataBindings.Add(New Binding("Checked", LECTOR, "AutoRetenedor", True))
            ChkGc.DataBindings.Add(New Binding("Checked", LECTOR, "GranContribuyente", True))

            TxtResolGc.DataBindings.Add(New Binding("Text", LECTOR, "ResolGC", True))
            'TxtActividad.DataBindings.Add(New Binding("Text", LECTOR, "Actividad", True))
            TxtEAN.DataBindings.Add(New Binding("Text", LECTOR, "EAN", True))
			TxtSerial.DataBindings.Add(New Binding("Text", LECTOR, "Serial", True))
            txtSerialPagos.DataBindings.Add(New Binding("Text", LECTOR, "SerialPagos", True))
            TxtSeccionalDian.DataBindings.Add(New Binding("Text", LECTOR, "SeccionalDIAN", True))

            With CboTipoId
                .DataBindings.Add("EditValue", LECTOR, "TipoId")
                .Properties.DisplayMember = "Descripcion"
                .Properties.DisplayMember = "Codigo"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
                .Inicializa1()

            End With

            With CboTipoPersona
                .DataBindings.Add("EditValue", LECTOR, "TipoPersona")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPersona")
                .Inicializa1()

            End With




            With CboRegimenVentas
                Dim CmdL As New Cl_EjecutarSQL
                .DataBindings.Add("EditValue", LECTOR, "Regimen")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = CmdL.SelectSql(Cl_Funciones.SqlTabla("TblRegimenTrib", 1, 2))
                .Inicializa1()

            End With

            With CboAmbienteFENomina
                .DataBindings.Add("EditValue", LECTOR, "AmbienteFENomina")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("FacturacionElectronica")
                .Inicializa1()
            End With
            ChkResp05.DataBindings.Add(New Binding("Checked", LECTOR, "Resp05", True))
            ChkResp07.DataBindings.Add(New Binding("Checked", LECTOR, "Resp07", True))
            ChkResp09.DataBindings.Add(New Binding("Checked", LECTOR, "Resp09", True))
            ChkResp35.DataBindings.Add(New Binding("Checked", LECTOR, "Resp35", True))

            TblCiudad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Ciudad", True))
            TblActividad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ActividadEco", True))

            ChkLicAdm.DataBindings.Add(New Binding("Checked", LECTOR, "LicAdm", True))
            ChkLicCon.DataBindings.Add(New Binding("Checked", LECTOR, "LicCon", True))
            ChkLicNom.DataBindings.Add(New Binding("Checked", LECTOR, "LicNom", True))
            ChkLicPos.DataBindings.Add(New Binding("Checked", LECTOR, "LicPos", True))

            'Filtro por Defecto del Buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

            'Enlazar grid
            HgiGrid1.DataSource = LECTOR
            FormatoGrid()

            'Enlazar el HgiNavegar
            HgiNavegar1.frm = Me
            HgiNavegar1.AsignarForma()
            Cl_FuncionesForms.CentrarForma(Me)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub


    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        With HgiGrid1.GridView1
            HgiGrid1.Formatogrid(True)
            HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
        End With
    End Sub

    ''' <summary>
    ''' Ordenar
    ''' </summary>
    ''' <param name="Campo"></param>
    ''' <param name="Asc"></param>
    ''' <remarks></remarks>
    Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte)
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
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

    Private Sub HgiText3_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtNit.EditValueChanged
        If HgiNavegar1.Operacion = HgiNavegar.Accion.Editar Or HgiNavegar1.Operacion = HgiNavegar.Accion.Nuevo Then
            TxtDv.Text = CStr(Cl_FuncionesTexto.Dv(TxtNit.Text))
        End If
    End Sub

    Public Sub Nuevo()
        If Not Cl_Versiones.ValidarNroEmpresas(1) Then
            Cl_FuncionesForms.MensajeCritico("El Número de Empresas no está soportado en la licencia")
            HgiNavegar1.Cancelar()
        Else
            HgiNavegar1.Nuevo()
        End If

    End Sub

    Private Sub DgrResponsabilidades_Guardar(ByVal sender As Object)
        CmdResponsabilidades.GrabarGrid()
    End Sub

    Private Sub DgrActividades_Guardar(ByVal sender As Object)
        CmdActividadesEco.GrabarGrid()
    End Sub

    Private Sub cmdDuplicar_Click(sender As Object, e As EventArgs) Handles cmdDuplicar.Click
        Dim StrSql As String
        Dim EmpresaNew As String = ""
        EmpresaNew = InputBox("Nueva Empresan")
        If EmpresaNew <> "" Then
            StrSql = " Drop TABLE Tmp"
            Cl_Funciones.EjecutaInstruccion(StrSql, 0)

            If Len(EmpresaNew) > 0 Then
                Duplicar(EmpresaNew)
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else

                Cl_FuncionesForms.MensajeCritico("Proceso Cancelado")

            End If
        End If
    End Sub

    Private Sub Duplicar(PEmpresaNew As String)
        Dim StrSql As String

        StrSql = " Drop TABLE Tmp"
        Cl_Funciones.EjecutaInstruccion(StrSql, 0)
        'se crea la nueva empresa
        StrSql = "select * into Tmp" & vbCrLf
        StrSql += "From TblEmpresas" & vbCrLf
        StrSql += "Where IntIdEmpresa = '" & HgiText1.Text & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Update Tmp" & vbCrLf
        StrSql += "Set IntIdEmpresa = '" & PEmpresaNew & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Insert into TblEmpresas" & vbCrLf
        StrSql += "Select * from Tmp" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        ''CargarInterfazTransaccion(TransaccionNew)
        'Cl_FuncionesBD.CargarTablaTransaccion("TblParametrosContabilidadAdm", HgiText1.Text, PTransaccionNew, "IntTransaccion", False, False)
        'Cl_FuncionesBD.CargarTablaTransaccion("TblRetregimen", HgiText1.Text, PTransaccionNew, "IntTransaccion", False, False)
        'Cl_FuncionesBD.CargarTablaTransaccion("TblFormatosTransaccion", HgiText1.Text, PTransaccionNew, "StrTransaccion", False, False)
        'Cl_FuncionesBD.CargarTablaTransaccion("TblTransaccionesRestriccion", HgiText1.Text, PTransaccionNew, "StrTransaccion", False, False)
        ' Cl_FuncionesBD.CargarTablaTransaccion("TblTransaccionesCaja", HgiText1.Text, PTransaccionNew, "IntIdTransaccion", False, False)
        'Cl_FuncionesBD.CargarTablaTransaccion("TblTransaccionusuario", HgiText1.Text, PTransaccionNew, "IntTransaccion", False, False)

        'se crean las tablas relacionadas
        CrearTablas("TblTransacciones", PEmpresaNew)
        CrearTablas("TblParametrosContabilidadAdm", PEmpresaNew)
        CrearTablas("TblRetregimen", PEmpresaNew)
        CrearTablas("TblFormatosTransaccion", PEmpresaNew)
        CrearTablas("TblTransaccionesRestriccion", PEmpresaNew)
        CrearTablas("TblTransaccionesCaja", PEmpresaNew)
        CrearTablas("TblTransaccionusuario", PEmpresaNew)
        CrearTablas("TblComprobantes", PEmpresaNew)
        CrearTablas("TblPlanContableNIIF", PEmpresaNew)
        CrearTablas("TblPlanContablePCGA", PEmpresaNew)
        CrearTablas("TblGrupoActivos", PEmpresaNew)
        CrearTablas("TblConGrupos", PEmpresaNew)
        CrearTablas("TblCCosto", PEmpresaNew)
        CrearTablas("TblSubCCosto", PEmpresaNew)
        CrearTablas("TblSucursales", PEmpresaNew)
    End Sub

    Private Sub CrearTablas(PstrTabla As String, ByVal PEmpresaNew As String)
        Dim StrSql As String
        StrSql = " Drop TABLE Tmp"
        Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        'se crean transacciones
        StrSql = "select * into Tmp" & vbCrLf
        StrSql += "FROM  " & PstrTabla & vbCrLf
        StrSql += "Where IntEmpresa =  '" & HgiText1.Text & "'" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Update Tmp" & vbCrLf
        StrSql += "Set IntEmpresa = '" & PEmpresaNew & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Insert into " & PstrTabla & vbCrLf
        Select Case PstrTabla
            Case "TblParametrosContabilidadAdm"
                StrSql += "Select IntEmpresa, IntTransaccion, IntCabeza,  IntTipo, IntValor, StrFPago, IntTipoTercero, IntRegimenTercero, IntResp05, StrParametro1Tercero, StrTarActividad, StrCartera, StrVendedor, StrLinea, StrIva, StrImpuesto1, 
                         StrIRetFte, StrSucursalF, StrCCostoF, IntPorcentaje, StrNaturaleza, StrCuentaPCGA, StrCuentaNIIF, StrSucursal, IntOriCCosto, StrCCosto, StrSubCCosto, StrDocumento, StrDocRef, StrNit, StrTercero2, StrAgrupar, StrDetalle, 
                         IntBase, IntBase2, IntVigente, IdSeguridad from Tmp" & vbCrLf
            Case Else
                StrSql += "Select * from Tmp" & vbCrLf
        End Select


        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub

#End Region

    Private Sub GetTerceros()
        CmdTercero = New Cl_EjecutarSQL(1)
        Try
            If TxtNit.Text <> "" Then
                SQL = "SELECT" & vbCrLf
                SQL += "StrIdTercero as Codigo" & vbCrLf
                SQL += ",StrNombre as Nombre" & vbCrLf
                SQL += ",StrTipoId as TipoId" & vbCrLf
                SQL += ",IntDv as Dv" & vbCrLf
                SQL += ",StrApellido1 as Apellido1" & vbCrLf
                SQL += ",StrApellido2 as Apellido2" & vbCrLf
                SQL += ",StrNombre1 as Nombre1" & vbCrLf
                SQL += ",StrNombre2 as Nombre2" & vbCrLf
                SQL += ",StrNombreComercial as NombreComercial" & vbCrLf
                SQL += ",StrDireccion as Direccion" & vbCrLf
                SQL += ",StrTelefono as Telefono" & vbCrLf
                SQL += ",StrCiudad as Ciudad" & vbCrLf
                SQL += ",IntTEstado as Activo" & vbCrLf
                SQL += ",StrMailFE as EmailFE" & vbCrLf
                SQL += ",StrWeb as Web" & vbCrLf
                SQL += ", IntTipoTercero as TipoTercero " & vbCrLf
                SQL += ", IntTipoPersona As TipoPersona " & vbCrLf
                SQL += ",StrCodPostal  as CodigoPostal" & vbCrLf
                SQL += "From tblTerceros"
                SQL += " WHERE StrIdTercero='" & TxtNit.Text & "'" & vbCrLf

                With DgrTercero
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CmdTercero.SelectSqlDataSet(SQL, "TB1").Tables(0)

                    CmdTercero.ds.Tables(0).Columns("Codigo").DefaultValue = TxtNit.Text
                    CmdTercero.ds.Tables(0).Columns("Nombre").DefaultValue = TxtDescripcion.Text
                    CmdTercero.ds.Tables(0).Columns("TipoId").DefaultValue = CboTipoId.Text
                    CmdTercero.ds.Tables(0).Columns("Dv").DefaultValue = TxtDv.Text
                    CmdTercero.ds.Tables(0).Columns("Direccion").DefaultValue = TxtDireccion.Text
                    CmdTercero.ds.Tables(0).Columns("Telefono").DefaultValue = TxtTelefono.Text
                    CmdTercero.ds.Tables(0).Columns("Ciudad").DefaultValue = TblCiudad.TxtClave.Text
                    CmdTercero.ds.Tables(0).Columns("Activo").DefaultValue = 1
                    CmdTercero.ds.Tables(0).Columns("TipoTercero").DefaultValue = 0
                    If CboTipoId.Text = "NI" Then
                        CmdTercero.ds.Tables(0).Columns("TipoPersona").DefaultValue = 2
                    Else
                        CmdTercero.ds.Tables(0).Columns("TipoPersona").DefaultValue = 1
                    End If

                    CmdTercero.ds.Tables(0).Columns("Web").DefaultValue = TxtWeb.Text

                    .GridView1.Columns("Codigo").Visible = False
                    .GridView1.Columns("Nombre").Visible = False
                    .GridView1.Columns("TipoId").Visible = False
                    .GridView1.Columns("Dv").Visible = False
                    .GridView1.Columns("Direccion").Visible = False
                    .GridView1.Columns("Telefono").Visible = False
                    .GridView1.Columns("Ciudad").Visible = False
                    .GridView1.Columns("Activo").Visible = False
                    .GridView1.Columns("Web").Visible = False
                    .GridView1.Columns("TipoTercero").Visible = False
                    .GridView1.Columns("TipoPersona").Visible = False

                    .GridView1.BestFitColumns()
                End With

            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub HgiText1_EditValueChanged(sender As Object, e As EventArgs) Handles HgiText1.EditValueChanged
        GetTerceros()
    End Sub

    Public Sub Guardar()

        HgiNavegar1.Guardar()
        CmdTercero.GrabarGrid()
        Cl_FuncionesBD.CrearMaestrosContablesDef(HgiText1.Text)
    End Sub

    Private Sub CboTipoId_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoId.EditValueChanged
        Try
            Dim strSql As String
            If CmdTercero.ds.Tables.Count() > 0 Then
                If CboTipoId.Text = "NI" Then
                    strSql = "UPDATE TBlTerceros set  IntTipoPersona = 2 " & vbCrLf
                    strSql += " WHERE StrIdTercero='" & TxtNit.Text & "'" & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(strSql, 1)
                Else
                    strSql = "UPDATE TBlTerceros set  IntTipoPersona = 1 " & vbCrLf
                    strSql += " WHERE StrIdTercero='" & TxtNit.Text & "'" & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(strSql, 1)
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub TxtNit_TeclaEnter(Sender As Object) Handles TxtNit.TeclaEnter
        GetTerceros()
    End Sub
End Class