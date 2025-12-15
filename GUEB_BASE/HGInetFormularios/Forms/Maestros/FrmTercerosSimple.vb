Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Xml
Imports DevExpress.XtraReports.UI
Imports System.Threading
Imports System.IO
Imports HgiCrmPuntos.PuntosColombia
Imports LibreriaGlobalHGInet.Funciones
Imports HgiCrmPuntos.Enumerables
Imports ConexionDatosHGInet

Public Class FrmTercerosSimple
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>

    Public CMD As Cl_EjecutarSQL
    Public CmdDependencias As Cl_EjecutarSQL
    Public CmdTelefonos As Cl_EjecutarSQL
    Public CmdTerceroXEmpresa As Cl_EjecutarSQL
    Public CmdResponsabilidades As Cl_EjecutarSQL
    Public CmdActividadesEco As Cl_EjecutarSQL
    Public CmdPrecios As Cl_EjecutarSQL
    Public CmdContactos As Cl_EjecutarSQL
    Public CmdCargos As Cl_EjecutarSQL
    Public CmdReferencias As Cl_EjecutarSQL
    Public CMDLineas As Cl_EjecutarSQL
    Public CMDLineasXTercero As Cl_EjecutarSQL
    Public TipoFormato As String
    Private CtrlForma As Ctrl_Terceros
    Dim PstrCampo As String = ""
    Public Rdestino1 As DataRow
    Public Rdestino2 As DataRow
    Public Rorigen As DataRowView
    Public Rorigen2 As DataRow
    Public StrTerceroAnterior As String
    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource
    Dim Concatena As Byte
    Dim IntPoneDefaults As Integer
    Public TxtCosto As New HgiText
    Public TotalPuntos As Double
    Public Reporte As XtraReport
    Public Destino As Integer
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    Public ReporteW As DevExpress.XtraReports.UI.XtraReport
    Public dtImagen As DataTable = New DataTable()
    Public CmdImgEncabezado As Cl_EjecutarSQL
    Public EsComprador As Boolean 'Variable para saber si el formulario se lleno con los datos del formulario de comprador
    Public ControlesActivar(0) As Cl_Versiones.ControlesHgi
    Public EmpresaG As ConexionDatosHGInet.TblEmpresas = New ConexionDatosHGInet.TblEmpresas
#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes CamposC:\HgiNet\Hgi\FWORKHGI\Form\Maestros\FrmPermisosXPerfil.vb
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Inicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        EmpresaG = New ConexionDatosHGInet.TblEmpresas
        'obtiene la información de la Empresa
        Dim empresa As DataTable = Cl_FuncionesBD.GetTabla("TblEmpresas", Cl_VariablesGlobales.EmpresaActual.ToString)

        'convierte el DataTable al objeto
        EmpresaG = empresa.DataTableToList(Of ConexionDatosHGInet.TblEmpresas)().FirstOrDefault()

        'CtrlForma = New Ctrl_Terceros(Me)
        Tab.SelectedTabPage = Me.TabPrecios
        'Tab.SelectedTabPage = Me.TabGeneral

        If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
            Select Case Cl_VariablesGlobales.IdAplicativo
                Case 1
                    TxtCosto.P_Muestra = False
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtCosto), "1011501")

                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtCupoCredito), "1012201")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtPorDescuento), "1012202")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtPlazo), "1012203")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtDiasGracia), "1012203")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(DgrPrecios), "1012204")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TblProducto), "1012204")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TblTiposTercero), "1012205")

                Case 2
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtCupoCredito), "2122101")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtPorDescuento), "2122102")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtPlazo), "2122103")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtDiasGracia), "2122103")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(DgrPrecios), "2122104")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TblProducto), "2122104")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TblTiposTercero), "2122105")

                Case 4
                    TxtCosto.P_Muestra = False
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtCosto), "4011501")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtCupoCredito), "4012201")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtPorDescuento), "4012202")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtPlazo), "4012203")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtDiasGracia), "4012203")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(DgrPrecios), "4012204")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TblProducto), "4012204")
                    Cl_Versiones.ActivarOpcionesxCampo(CObj(TblTiposTercero), "4012205")

                Case Else

            End Select
        End If
        'DgrPreciosTer1.Visible = False

        ControlesActivar(0).pcontrol = Me.BtnAgregarCon
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Gestion
        ControlesActivar(0).pOculta = True


        'se valida solo el permiso adminsitrativo para activar los botones de la lineas 
        Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10122")
        'se valida el permiso de crea usuario
        'Cl_Versiones.ActivarOpcionesxCampo(CObj(BtnCrearUsuarioCrm), "10511")

        Dim I As Integer
        For I = 0 To 7
            Select Case I
                Case 0
                    PonerLabels(LblDato0, Dato0, I, False)
                Case 1
                    PonerLabels(LblDato1, Dato1, I, False)
                    PonerLabels(LblDatoN1, DatoN1, I, True)
                Case 2
                    PonerLabels(LblDato2, Dato2, I, False)
                    PonerLabels(LblDatoN2, DatoN2, I, True)
                Case 3
                    PonerLabels(LblDato3, Dato3, I, False)
                Case 4
                    PonerLabels(LblDato4, Dato4, I, False)
                Case 5
                    PonerLabels(LblDato5, Dato5, I, False)
                Case 6
                    PonerLabels(LblDato6, Dato6, I, False)
                Case 7
                    PonerLabels(LblDato7, Dato71, I, False)
            End Select
        Next
        LblTec1.Text = EmpresaG.StrNombreContactoTecnico1 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreContactoTecnico1")
        LblTec2.Text = EmpresaG.StrNombreContactoTecnico2 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreContactoTecnico2")
        LblTec3.Text = EmpresaG.StrNombreContactoTecnico3 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreContactoTecnico3")
        LblTec4.Text = EmpresaG.StrNombreContactoTecnico4 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreContactoTecnico4")
        LblTec5.Text = EmpresaG.StrNombreContactoTecnico5 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreContactoTecnico5")
        TblParametro1.titulo = Cl_VariablesGlobales.TerParametro1
        If TblParametro1.titulo = "" Then
            TblParametro1.Visible = False
        End If

        TblParametro2.titulo = Cl_VariablesGlobales.TerParametro2
        If TblParametro2.titulo = "" Then
            TblParametro2.Visible = False
        End If

        TblParametro3.titulo = Cl_VariablesGlobales.TerParametro3
        If TblParametro3.titulo = "" Then
            TblParametro3.Visible = False
        End If
        TblParametro4.titulo = Cl_VariablesGlobales.TerParametro4
        If TblParametro4.titulo = "" Then
            TblParametro4.Visible = False
        End If
        TblParametro5.titulo = Cl_VariablesGlobales.TerParametro5
        If TblParametro5.titulo = "" Then
            TblParametro5.Visible = False
        End If

        Concatena = CByte(EmpresaG.IntConcatenaNombreTercero) 'Cl_FuncionesBD.GetEmpresaCampoByte("IntConcatenaNombreTercero")
        If Concatena = 1 Then

            TxtNombre.TabStop = False
        Else
            TxtNombre.TabStop = True
        End If
        ''oculta la pestaña puntos para las ediciones basica y estandar
        If Cl_VariablesGlobales.IdEdicion <= 2 Then
            Tab.TabPages(7).PageVisible = False

        End If
        'se valida para que el tag de lineas solo se muestre desde el administrativo
        If Cl_VariablesGlobales.IdAplicativo = 1 Then
            If Cl_VariablesGlobales.IdEdicion <= 2 Then
                Tab.TabPages(8).PageVisible = False
            Else
                If BtnAgregarCon.Enabled = False Then
                    Tab.TabPages(8).PageVisible = False
                End If

            End If
        Else
            'se oculta la pestaña para las ediciones basica y estandar
            Tab.TabPages(8).PageVisible = False
        End If

        If Cl_VariablesGlobales.MaestrosXEmpresa = 1 Then
            DgrEmpresas.Visible = True
        Else
            DgrEmpresas.Visible = False
        End If

        EnlazarDatos()

        'Activar opciones de barra


        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
        HgiNavegar1.Iniciar()

        'If Len(Cl_VariablesGlobales.PCodigo) > 0 Then
        '    If Cl_VariablesGlobales.CampoActual = "Codigo" Then
        '        HgiNavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Cl_VariablesGlobales.PCodigo & "'"

        '    Else
        '        HgiNavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '%" & Cl_VariablesGlobales.PCodigo & "%'"
        '    End If
        '    HgiNavegar1.Buscar(False)
        'End If

        For I = 1 To 8
            Tab.TabPages(I).PageVisible = False
        Next

        TxtNombre.ReadOnly = True

    End Sub

    ''' <summary>
    ''' Método General para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()

        'EmpresaG = New ConexionDatosHGInet.TblEmpresas
        ''obtiene la información de la Empresa
        'Dim empresa As DataTable = Cl_FuncionesBD.GetTabla("TblEmpresas", Cl_VariablesGlobales.EmpresaActual.ToString)

        ''convierte el DataTable al objeto
        'EmpresaG = empresa.DataTableToList(Of ConexionDatosHGInet.TblEmpresas)().FirstOrDefault()

        IntPoneDefaults = EmpresaG.IntDefaultReg 'Cl_FuncionesBD.GetEmpresaCampoInteger("IntDefaultReg")

        Dim StrSql As String
        Me.Text = "Maestro de Terceros"

        StrSql = Datos()

        CMD = New Cl_EjecutarSQL(1)
        CMDLineas = New Cl_EjecutarSQL(1)
        CMDLineasXTercero = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource

        CMDLineasXTercero.da.DeleteCommand = CMDLineasXTercero.SqlDelete
        CMDLineasXTercero.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@StrLinea", SqlDbType.NVarChar, 50, "Linea"))
        CMDLineasXTercero.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@StrTercero", SqlDbType.NVarChar, 50, "Tercero"))
        CMDLineasXTercero.SqlDelete.CommandText = "Delete From TblLineasXTercero " &
             " Where StrLinea=@StrLinea and StrTercero=@StrTercero"

        CMDLineasXTercero.da.InsertCommand = CMDLineasXTercero.SqlInsert
        CMDLineasXTercero.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@StrLinea", SqlDbType.NVarChar, 50, "Linea"))
        CMDLineasXTercero.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@StrTercero", SqlDbType.NVarChar, 50, "Tercero"))
        CMDLineasXTercero.SqlInsert.CommandText = "Insert Into TblLineasXTercero (StrLinea, StrTercero) Values(@StrLinea,@StrTercero)"

        CMDLineasXTercero.da.DeleteCommand = CMDLineasXTercero.SqlDelete
        CMDLineasXTercero.da.InsertCommand = CMDLineasXTercero.SqlInsert

        Try

            With CMD


                LECTOR.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                LECTOR.MoveFirst()


                .ds.Tables("TB1").Columns("FechaIngreso").DefaultValue = Date.Now.Date
                .ds.Tables("TB1").Columns("TipoTercero").DefaultValue = Val(Cl_FuncionesBD.GetDefectoTabla(TblTiposTercero.Tabla))
                .ds.Tables("TB1").Columns("TipoId").DefaultValue = EmpresaG.StrTerTipoIdDef 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerTipoIdDef") '"NI"
                .ds.Tables("TB1").Columns("Direccion").DefaultValue = EmpresaG.StrTerDireccionDef 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerDireccionDef")
                .ds.Tables("TB1").Columns("Telefono").DefaultValue = EmpresaG.StrTerTelefonoDef 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerTelefonoDef")
                .ds.Tables("TB1").Columns("CodPostal").DefaultValue = EmpresaG.StrTerCodPostalDef 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerCodPostalDef")
                .ds.Tables("TB1").Columns("EmailFE").DefaultValue = EmpresaG.StrTerMailDef 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerMailDef")
                .ds.Tables("TB1").Columns("Ciudad").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblCiudad.Tabla)
                .ds.Tables("TB1").Columns("Sector").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblSector.Tabla)
                .ds.Tables("TB1").Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblSucursal.Tabla)
                .ds.Tables("TB1").Columns("Barrio").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblBarrio.Tabla)
                .ds.Tables("TB1").Columns("Vendedor").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblVendedor.Tabla)
                .ds.Tables("TB1").Columns("TipoPersona").DefaultValue = EmpresaG.IntTipoPersonaDef 'Cl_FuncionesBD.GetEmpresaCampoByte("IntTipoPersonaDef")
                .ds.Tables("TB1").Columns("Regimen").DefaultValue = EmpresaG.IntRegimenDef 'Cl_FuncionesBD.GetEmpresaCampoByte("IntRegimenDef")
                .ds.Tables("TB1").Columns("RegimenFiscal").DefaultValue = 0
                .ds.Tables("TB1").Columns("Resp05").DefaultValue = 0
                .ds.Tables("TB1").Columns("Resp07").DefaultValue = 0
                .ds.Tables("TB1").Columns("Resp09").DefaultValue = 0
                .ds.Tables("TB1").Columns("RetenedorIca").DefaultValue = 0
                .ds.Tables("TB1").Columns("AR").DefaultValue = 0
                .ds.Tables("TB1").Columns("GC").DefaultValue = 0
                .ds.Tables("TB1").Columns("NoManejaBases").DefaultValue = 0
                .ds.Tables("TB1").Columns("NoManejaBasesReteIva").DefaultValue = 0
                .ds.Tables("TB1").Columns("Entidad").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Entidad.Tabla)
                .ds.Tables("TB1").Columns("CiudadBanco").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblCiudad.Tabla)
                .ds.Tables("TB1").Columns("Parametro1").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblParametro1.Tabla)
                .ds.Tables("TB1").Columns("Parametro2").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblParametro2.Tabla)
                .ds.Tables("TB1").Columns("Parametro3").DefaultValue = "0"
                .ds.Tables("TB1").Columns("Parametro4").DefaultValue = "0"
                .ds.Tables("TB1").Columns("Parametro5").DefaultValue = "0"
                .ds.Tables("TB1").Columns("Plazo").DefaultValue = 0
                .ds.Tables("TB1").Columns("DiasGracia").DefaultValue = 0

                .ds.Tables("TB1").Columns("Cupo").DefaultValue = 0
                .ds.Tables("TB1").Columns("Descuento").DefaultValue = 0
                .ds.Tables("TB1").Columns("Activo").DefaultValue = 1
                .ds.Tables("TB1").Columns("NoManejaBases").DefaultValue = 0
                .ds.Tables("TB1").Columns("NoManejaBasesReteIva").DefaultValue = 0
                .ds.Tables("TB1").Columns("RetenedorIca").DefaultValue = 0
                .ds.Tables("TB1").Columns("ContratoEstabilidad").DefaultValue = 0
                .ds.Tables("TB1").Columns("Marcado").DefaultValue = 0
                .ds.Tables("TB1").Columns("ActualizaNombre").DefaultValue = 0
                .ds.Tables("TB1").Columns("CategoriaPuntos").DefaultValue = 0
                .ds.Tables("TB1").Columns("TipoCuenta").DefaultValue = 1
                .ds.Tables("TB1").Columns("FechaRetiro").DefaultValue = "1900-01-01"
                .ds.Tables("TB1").Columns("CausaRetiro").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblCausaRet.Tabla)
                .ds.Tables("TB1").Columns("Representante").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblRepLegal.Tabla)
                .ds.Tables("TB1").Columns("ProvTecnologico").DefaultValue = 0
                .ds.Tables("TB1").Columns("ActividadEco").DefaultValue = "01"
                .ds.Tables("TB1").Columns("FechaAct").DefaultValue = Date.Now
                'Habeas Data
                .ds.Tables("TB1").Columns("HDSms").DefaultValue = 0
                .ds.Tables("TB1").Columns("HDTel").DefaultValue = 0
                .ds.Tables("TB1").Columns("HDCorreo").DefaultValue = 0
                .ds.Tables("TB1").Columns("HDDireccion").DefaultValue = 0

            End With



            'Enlace de datos
            '-------------------------
            'Principal
            '--------------------------
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            TxtNombre.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))

            Try
                'Se valida Si tiene puntos colombia para entonces habilitar el panel de consulta
                If Cl_VariablesGlobales.TipoPuntos = 2 Then
                    PnlPuntosColombia.Visible = True
                    Dim controlador As New Ctrl_PuntosColombia
                    lblDocumento.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
                    lblNombre.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
                    TblCategoriaPuntos.Visible = False
                Else
                    PnlPuntosColombia.Visible = False
                End If
            Catch ex As Exception
            End Try

            '-------------------------
            'Pestaña General
            '--------------------------

            With CboTipoId
                .DataBindings.Add("EditValue", LECTOR, "TipoId")
                .Properties.DisplayMember = "Codigo"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
                .Inicializa1()
            End With

            TxtDV.DataBindings.Add(New Binding("Text", LECTOR, "Dv", True))

            PApellido.DataBindings.Add(New Binding("Text", LECTOR, "Apellido1", True))

            SApellido.DataBindings.Add(New Binding("Text", LECTOR, "Apellido2", True))


            PNombre1.DataBindings.Add(New Binding("Text", LECTOR, "Nombre1", True))
            SNombre.DataBindings.Add(New Binding("Text", LECTOR, "Nombre2", True))
            TxtNombreComercial.DataBindings.Add(New Binding("Text", LECTOR, "NombreComercial", True))
            'If 1 = 2 Then
            TxtDireccion.DataBindings.Add(New Binding("Text", LECTOR, "Direccion", True))
            TxtDireccion2.DataBindings.Add(New Binding("Text", LECTOR, "Direccion2", True))
            TxtCodPostal.DataBindings.Add(New Binding("Text", LECTOR, "CodPostal", True))
            HgiTextTelefono.DataBindings.Add(New Binding("Text", LECTOR, "Telefono", True))

            FechaIng1.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaIngreso", True))
            TxtPlazo.DataBindings.Add(New Binding("Text", LECTOR, "Plazo", True))
            TxtDiasGracia.DataBindings.Add(New Binding("Text", LECTOR, "DiasGracia", True))

            TxtPorDescuento.DataBindings.Add(New Binding("EditValue", LECTOR, "Descuento", True))
            TxtPorGenDocAux.DataBindings.Add(New Binding("EditValue", LECTOR, "PorGenDocAux", True))
            TblTiposTercero.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoTercero", True))
            TblCiudad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Ciudad", True))
            TblCiudad.TxtClave.P_HgiNavegar = HgiNavegar1
            TblSector.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Sector", True))
            TblSucursal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Sucursal", True))
            TblBarrio.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Barrio", True))
            TblVendedor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Vendedor", True))
            TblEstado.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Activo", True))
            ChkMarcado.DataBindings.Add(New Binding("Checked", LECTOR, "Marcado", True))
            ChkActNombre.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaNombre", True))
            TxtLineaNegocio.DataBindings.Add(New Binding("Text", LECTOR, "LineaNegocio", True))


            Tab.SelectedTabPage = Tab.TabPages(1)
            Tab.SelectedTabPage = Me.TabParametros
            Tab.SelectedTabPage = Me.TabInfTributaria
            With CboTipoPersona
                .DataBindings.Add("EditValue", LECTOR, "TipoPersona")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPersona")
                .Inicializa1()
            End With
            Dim CmdL As New Cl_EjecutarSQL
            With CboRegimenVentas
                .DataBindings.Add("EditValue", LECTOR, "Regimen")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = CmdL.SelectSql(Cl_Funciones.SqlTabla("TblRegimenTrib", 1, 2))

                .Inicializa1()
            End With

            With CboRegimenFiscal
                .DataBindings.Add("EditValue", LECTOR, "RegimenFiscal")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("RegimenFiscal")

                .Inicializa1()
            End With

            ChkResp05.DataBindings.Add(New Binding("Checked", LECTOR, "Resp05", True))
            ChkResp07.DataBindings.Add(New Binding("Checked", LECTOR, "Resp07", True))
            ChkResp09.DataBindings.Add(New Binding("Checked", LECTOR, "Resp09", True))

            ChkAr.DataBindings.Add(New Binding("Checked", LECTOR, "Ar", True))
            ChkGc.DataBindings.Add(New Binding("Checked", LECTOR, "Gc", True))
            ChkNoBasesRteFte.DataBindings.Add(New Binding("Checked", LECTOR, "NoManejaBases", True))
            ChkNoBasesRteIva.DataBindings.Add(New Binding("Checked", LECTOR, "NoManejaBasesReteIva", True))
            ChkRetenedorIca.DataBindings.Add(New Binding("Checked", LECTOR, "RetenedorIca", True))
            ChkContratoEstabilidad.DataBindings.Add(New Binding("Checked", LECTOR, "ContratoEstabilidad", True))
            'CodActividad.DataBindings.Add(New Binding("Text", LECTOR, "CodAcComercial", True))
            'NomActividad.DataBindings.Add(New Binding("Text", LECTOR, "NomAcComercial", True))
            TblActividadEco.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ActividadEco", True))

            Cuenta.DataBindings.Add(New Binding("Text", LECTOR, "Cuenta", True))
            With TipoCuenta
                .DataBindings.Add("EditValue", LECTOR, "TipoCuenta")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoCuenta")
                .Inicializa1()

            End With
            Entidad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Entidad", True))
            TblCiudadBanco.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadBanco", True))
            LblTxtCodigoBanco.Txt.DataBindings.Add(New Binding("Text", LECTOR, "CodigoBanco", True))
            TxtEmailFE.DataBindings.Add(New Binding("Text", LECTOR, "EmailFE", True))
            TxtCupoCredito.DataBindings.Add(New Binding("Text", LECTOR, "Cupo", True))

            ConTec1.DataBindings.Add(New Binding("Text", LECTOR, "Contecnico1", True))
            ConTec2.DataBindings.Add(New Binding("Text", LECTOR, "Contecnico2", True))
            ConTec3.DataBindings.Add(New Binding("Text", LECTOR, "RepLegal", True))
            ConTec4.DataBindings.Add(New Binding("Text", LECTOR, "ConComercial", True))
            ConTec5.DataBindings.Add(New Binding("Text", LECTOR, "ConCartera", True))


            TxtOtrosDatos.DataBindings.Add(New Binding("Text", LECTOR, "OtrosDatos", True))
            Dato0.DataBindings.Add(New Binding("Text", LECTOR, "Dato0", True))
            Dato1.DataBindings.Add(New Binding("Text", LECTOR, "Dato1", True))
            Dato2.DataBindings.Add(New Binding("Text", LECTOR, "Dato2", True))
            Dato3.DataBindings.Add(New Binding("Text", LECTOR, "Dato3", True))
            Dato4.DataBindings.Add(New Binding("Text", LECTOR, "Dato4", True))
            Dato5.DataBindings.Add(New Binding("Text", LECTOR, "Dato5", True))
            Dato6.DataBindings.Add(New Binding("Text", LECTOR, "Dato6", True))
            Dato71.DataBindings.Add(New Binding("Text", LECTOR, "Dato7", True))
            DatoN1.DataBindings.Add(New Binding("Text", LECTOR, "DatoN1", True))
            DatoN2.DataBindings.Add(New Binding("Text", LECTOR, "DatoN2", True))

            TblRepLegal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Representante", True))
            TblProvTecnologico.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ProvTecnologico", True))
            TblParametro1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro1", True))
            TblParametro2.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro2", True))
            TblParametro3.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro3", True))
            TblParametro4.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro4", True))
            TblParametro5.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro5", True))
            Ean.DataBindings.Add(New Binding("Text", LECTOR, "Ean", True))
            'HgiFoto.PicFoto.DataBindings.Add(New Binding("Image", LECTOR, "Foto", True))

            DatFechaRet.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaRetiro", True))
            TblCausaRet.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CausaRetiro", True))
            HgiNavegar1.DatFechaAct.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaAct", True))
            'Habeas Data
            ChkSms.DataBindings.Add(New Binding("Checked", LECTOR, "HDSms", True))
            ChkTelefono.DataBindings.Add(New Binding("Checked", LECTOR, "HDTel", True))
            ChkEmail.DataBindings.Add(New Binding("Checked", LECTOR, "HDCorreo", True))
            ChkDireccion.DataBindings.Add(New Binding("Checked", LECTOR, "HDDireccion", True))
            '-------------------------
            'Pestaña Puntos
            '--------------------------

            TblCategoriaPuntos.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CategoriaPuntos", True))

            Tab.SelectedTabPage = Tab.TabPages(0)



            'Filtro por Defecto del Buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre
            'End If

            'Enlazar grid

            HgiGrid1.DataSource = LECTOR
            'HgiGrid1.GridView1.Columns("Foto").ColumnEdit = Me.RepositoryItemPictureEdit1

            HgiNavegar1.frm = Me
            HgiNavegar1.AsignarForma()
            Cl_FuncionesForms.CentrarForma(Me)
            '
            FormatoGrid()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub

    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
    End Sub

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

    Private Sub HgiText1_TeclaEnter(ByVal Sender As Object) Handles HgiText1.TeclaEnter
        Me.TxtDV.Text = CType(Cl_FuncionesTexto.Dv(HgiText1.Text), String)
        'CtrlForma.GetImagenesEncabezado()
        'CtrlForma.GetMovimiento()
        'CtrlForma.GetDependencias()
        'CtrlForma.GetTelefonos()
        'CtrlForma.GetPrecios()
        'CtrlForma.GetContactos()
        'CtrlForma.GetActividadesEonomicas()
        'CtrlForma.GetResponsabilidades()
        'CtrlForma.GetLineasProducto()
        'CtrlForma.GetLineasXTercero()
    End Sub
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
        Cl_VariablesGlobales.TerceroActual = HgiText1.Text
    End Sub
    ''' <summary>
    ''' Carga las vacaciones de cada empleado
    ''' </summary>
    ''' <remarks></remarks>


    Public Sub Guardar()
        If TxtDV.Text = String.Empty Then
            Me.TxtDV.Text = CType(Cl_FuncionesTexto.Dv(HgiText1.Text), String)
        End If

        If Concatena = 1 Then
            ActualizaNombre()
        End If
        If Cl_VariablesGlobales.BytPermiteDatoCeroTbl = 0 Then
            Try
                Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)
            Catch ex As Exception

            End Try
        End If

        'Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)
        If Cl_VariablesGlobales.ValidaCampos Then
            If ValidaDatos() Then
                Try
                    HgiNavegar1.Guardar(False)
                Catch ex As Exception

                End Try
                Try
                    CmdDependencias.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdTelefonos.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdTerceroXEmpresa.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdPrecios.GrabarGrid()
                Catch ex As Exception

                End Try

                Try
                    CmdCargos.GrabarGrid()
                Catch ex As Exception

                End Try

                Try
                    CmdReferencias.GrabarGrid()
                Catch ex As Exception

                End Try

                Try
                    CmdResponsabilidades.GrabarGrid()
                Catch ex As Exception

                End Try

                Try
                    CmdActividadesEco.GrabarGrid()
                Catch ex As Exception

                End Try

                Try
                    CmdContactos.GrabarGrid()
                Catch ex As Exception

                End Try

                Try
                    CmdCargos.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdReferencias.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdTerceroXEmpresa.GrabarGrid()
                Catch ex As Exception

                End Try

                'CtrlForma.CreaImagen()

                Try
                    HgiNavegar1.Guardar(True)
                Catch ex As Exception

                End Try

                'se crea la dependecia 0
                Try
                    Cl_FuncionesBD.TblVinculadoInsertar(HgiText1.Text, "0", "General", TblCiudad.TxtClave.Text, TblBarrio.TxtClave.Text, TblVendedor.TxtClave.Text)
                    CtrlForma.GetDependencias()
                    Tab.SelectedTabPage = Tab.TabPages(0)
                Catch ex As Exception

                End Try
                'se valida si tiene activo el registro anterior para agregar las lineas  que tenia el registro anterior
                Try
                    If IntPoneDefaults = 1 Then

                        CtrlForma.CrearLineasTercero()
                        CtrlForma.GetLineasProducto()
                        CtrlForma.GetLineasXTercero()

                    End If
                Catch ex As Exception

                End Try

                Try
                    If DgrContactos.GridView1.RowCount > 1 Then
                        CmdContactos.GrabarGrid()
                    Else
                        Cl_FuncionesBD.TblContactosInsertar(HgiText1.Text, HgiText1.Text, PApellido.Text & " " & SApellido.Text, PNombre1.Text & " " & SNombre.Text, "0", "0", "", HgiTextTelefono.Text, "", DateTime.Now())
                        CtrlForma.GetContactos()
                    End If

                Catch ex As Exception

                End Try


                'proceso para validar el comprador como tercero
                If EsComprador Then
                    Cl_FuncionesBD.validarComprador(HgiText1.Text)
                End If
                EsComprador = False

            End If


        Else
            Cl_FuncionesForms.MensajeCritico("Hay Campos que no cumplen los criterios")
        End If
        MostrarDatos()
    End Sub

    Public Sub Editar()
        'HgiCMTipoCuenta.Properties.Columns(0).Visible = False
        'HgiCMTipoCuenta.Properties.Columns(2).Visible = False
        HgiNavegar1.Editar()
    End Sub
    Public Sub Nuevo()

        HgiNavegar1.Nuevo()


        'se activa y desactiva el check ya que aunque estaba activada por defecto no quedaba activo.
        ChkResp05.Checked = False
        ChkResp05.Checked = True
        ChkResp07.Checked = True
        ChkResp07.Checked = False
    End Sub
    Public Sub ActivarCampos(ByVal activar As Boolean)
        Try
            HgiNavegar1.ActivarCampos(activar)

        Catch ex As Exception
        End Try
    End Sub
    Private Sub PonerLabels(ByRef LblDato As HgiLabel, ByRef TxtDato As HgiText, ByVal i As Integer, ByVal PNUM As Boolean)
        Dim Vancho As Integer
        If PNUM Then
            Vancho = Cl_FuncionesBD.GetEmpresaCampoInteger("intTerceroAnchoDatoN" & i)
        Else
            Vancho = Cl_FuncionesBD.GetEmpresaCampoInteger("intTerceroAnchoDato" & i)
        End If

        If Vancho > 0 Then
            If PNUM Then
                LblDato.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDatoN" & i)
            Else
                LblDato.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDato" & i)

            End If

            TxtDato.Width = Vancho
            TxtDato.Properties.MaxLength = Vancho
        Else
            LblDato.Visible = False
            TxtDato.Visible = False
        End If


    End Sub

#End Region



    Public Sub Posicionar()
        MostrarDatos()
    End Sub

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        CtrlForma.GetMovimientoDet()
    End Sub







    Private Sub CambialosNombre(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PApellido.EditValueChanged, SApellido.EditValueChanged, PNombre1.EditValueChanged, SNombre.EditValueChanged
        If Concatena = 1 Then
            ActualizaNombre()

        End If

    End Sub

    Private Sub ActualizaNombre()
        Dim NombreActual As String
        Dim StrNombre As String = ""
        NombreActual = TxtNombre.Text



        Try
            StrNombre = ""
            If Len(PApellido.Text) > 0 Then
                StrNombre = PApellido.Text
            End If
            If Len(SApellido.Text) > 0 Then
                If Len(StrNombre) > 0 Then
                    StrNombre += " "
                End If
                StrNombre += SApellido.Text
            End If
            If Len(PNombre1.Text) > 0 Then
                If Len(TxtNombre.Text) > 0 Then
                    StrNombre += " "
                End If
                StrNombre += PNombre1.Text
            End If
            If Len(SNombre.Text) > 0 Then
                If Len(TxtNombre.Text) > 0 Then
                    StrNombre += " "
                End If
                StrNombre += SNombre.Text
            End If
            StrNombre = PApellido.Text & " " & SApellido.Text & " " & PNombre1.Text & " " & SNombre.Text
            StrNombre = LTrim(RTrim(StrNombre))
            StrNombre = Cl_FuncionesTexto.ReemplazaCaracter(StrNombre, "  ", " ")
            If StrNombre <> NombreActual Then
                TxtNombre.Text = StrNombre
            End If


        Catch ex As Exception

        End Try
    End Sub


    'Private Sub DgrDEpendencias_Guardar(ByVal sender As Object) Handles DgrDependencias.Guardar
    '	CmdDependencias.GrabarGrid()
    'End Sub
    Private Sub DgrTelefonos_Guardar(ByVal sender As Object) Handles DgrTelefonos.Guardar
        CmdTelefonos.GrabarGrid()
    End Sub




    Private Sub DgrPreciosTer_Guardar(ByVal sender As Object) Handles DgrPrecios.Guardar
        CmdPrecios.GrabarGrid()
    End Sub



    Private Sub DgrContactos_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrContactos.CambiaFila
        CtrlForma.MostrarContacto()
    End Sub


    Private Sub PApellido_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles PApellido.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub

    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta.Click
        Dim frm As New FrmConsultaTercero(HgiText1.Text)
        frm.ShowDialog()

    End Sub
    Private Function ValidaDatos() As Boolean
        Dim Msg As String = ""

        If TxtDV.Text <> CStr(Cl_FuncionesTexto.Dv(HgiText1.Text)) Then
            Tab.SelectedTabPage = Me.TabGeneral
            TxtDV.Focus()
            Msg = "Digito de Verificación no Valido"
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False
        End If
        If Len(Cl_FuncionesBD.GetCiudadCampoString(TblCiudad.TxtClave.Text, "StrMunicipio")) <> 3 Then
            Tab.SelectedTabPage = Me.TabGeneral
            TblCiudad.Focus()
            Msg = "Codigo Municipio de la ciudad no valido" & vbCrLf & vbCrLf & "Valide la configuración de la ciudad configurada por defecto"
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False

        End If

        If Len(Cl_FuncionesBD.GetCiudadCampoString(TblCiudad.TxtClave.Text, "StrDepartamento")) <> 2 Then
            Tab.SelectedTabPage = Me.TabGeneral
            TblCiudad.Focus()
            Msg = "Codigo Departamento de la ciudad no valido" & vbCrLf & vbCrLf & "Valide la configuración de la ciudad configurada por defecto"
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False

        End If

        If EmpresaG.IntTerDireccionDef = True And Len(TxtDireccion.EditValue) < 1 Then
            Tab.SelectedTabPage = Me.TabGeneral
            Me.TxtDireccion.Focus()
            Msg = "Dirección no valida"
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False

        End If

        If Len(TxtEmailFE.EditValue) > 0 Then
            If Cl_FuncionesTexto.ValidaEmail(TxtEmailFE.Text) = False Then
                Tab.SelectedTabPage = Me.TabGeneral
                Me.TxtEmailFE.Focus()
                Msg = "Dirección de correo no valida"
                Cl_FuncionesForms.MensajeCritico(Msg)
                Return False
            End If
        Else
            If EmpresaG.IntTerMailDef = True Then
                Tab.SelectedTabPage = Me.TabGeneral
                Msg = "El Email de Factura electronica es obligatorio"
                Cl_FuncionesForms.MensajeCritico(Msg)
                Me.TxtEmailFE.Focus()
                Return False
            End If
        End If

        If Len(PApellido.EditValue) = 0 And CboTipoId.Text = "CC" Then
            Msg = "PApellido Obligatorio Para el Tipo de Documento Indicado"
            Tab.SelectedTabPage = Me.TabGeneral
            Me.PApellido.Focus()
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False

        End If

        If EmpresaG.IntTerCodPostalDef = True And Len(TxtCodPostal.EditValue) = 0 Then
            Msg = "El codigo postal es obligatorio"
            Tab.SelectedTabPage = Me.TabGeneral
            Me.TxtCodPostal.Focus()
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False
        End If

        If EmpresaG.IntTerTelefonoDef = True And Len(HgiTextTelefono.EditValue) = 0 Then
            Msg = "El número de telefono es obligatorio"
            Tab.SelectedTabPage = Me.TabGeneral
            Me.HgiTextTelefono.Focus()
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False
        End If

        If Len(PNombre1.EditValue) = 0 And CboTipoId.Text = "CC" Then
            Msg = "PNombre Obligatorio Para el Tipo de Documento Indicado"
            Tab.SelectedTabPage = Me.TabGeneral
            Me.PNombre1.Focus()
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False

        End If
        If CInt(CboTipoPersona.EditValue) = 2 And CboTipoId.Text = "CC" Then
            Msg = "Las Personas juridicas no deben tener como tipo de documento una cedula"
            Tab.SelectedTabPage = Me.TabGeneral
            Me.CboTipoPersona.Focus()
            Cl_FuncionesForms.MensajeCritico(Msg)
            Return False
        End If
        If CInt(CboRegimenVentas.EditValue) = 1 Then
            'If CboTipoPersona.EditValue <> 1 Or CboTipoId.EditValue <> "CC" Then
            If CInt(CboTipoPersona.EditValue) <> 1 Then
                'If CboTipoId.EditValue <> "CC" Then
                Msg = "El Regimen No responsable de IVA solo aplica para personas Naturales"
                Tab.SelectedTabPage = Me.TabGeneral
                Me.CboTipoPersona.Focus()
                Cl_FuncionesForms.MensajeCritico(Msg)
                Return False
            End If

        End If
        If HgiText1.Text <> "222222222" Then
            If CStr(CboTipoId.EditValue) <> "DI" And CStr(CboTipoId.EditValue) <> "CE" Then
                If CInt(CboTipoPersona.EditValue) = 1 Then
                    Try
                        If CDbl(HgiText1.Text) > 800000000 And CDbl(HgiText1.Text) < 999900000 Then
                            Msg = "Nit Invalido Para Tipo de Persona"
                            Cl_FuncionesForms.MensajeCritico(Msg)
                            Return False
                        End If
                    Catch ex As Exception

                    End Try

                End If

                If CInt(CboTipoPersona.EditValue) = 2 Then
                    Try
                        If CDbl(HgiText1.Text) < 800000000 And CDbl(HgiText1.Text) > 999900000 Then
                            Msg = "Nit Invalido Para Tipo de Persona"
                            Cl_FuncionesForms.MensajeCritico(Msg)
                            Return False
                        End If
                    Catch ex As Exception

                    End Try

                End If
            End If
        End If

        'Validación de retiro de un tercero 
        If TblEstado.TxtClave.Text = "0" Then
            If TblCausaRet.TxtClave.Text = "0" Then
                Msg = "La Causa del Retiro no puede ser cero"
                Cl_FuncionesForms.MensajeCritico(Msg)
                Return False
            End If
        End If


        Return True
    End Function



    Private Sub DgrPreciosTer_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrPrecios.CambiaFila
        Try


            With DgrPrecios.GridView1
                TblProducto.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Producto"))
            End With
        Catch ex As Exception

        End Try

    End Sub
    Private Sub MostrarDatos()
        Dim Tabx As DevExpress.XtraTab.XtraTabPage
        Try

            Tabx = Tab.SelectedTabPage
            Tab.SelectedTabPage = Tab.TabPages(0)
            Tab.SelectedTabPage = Tab.TabPages(1)
            Tab.SelectedTabPage = Tab.TabPages(2)
            Tab.SelectedTabPage = Tab.TabPages(3)
            Tab.SelectedTabPage = Tabx




            If IntPoneDefaults = 1 Then
                If HgiNavegar1.Operacion <> HgiNavegar.Accion.Nuevo Then
                    PonerDefaults()
                End If


            End If
            If HgiText1.Text <> "" Then
                CtrlForma.GetImagenesEncabezado()
                CtrlForma.GetMovimiento()
                CtrlForma.GetDependencias()
                CtrlForma.GetTelefonos()
                CtrlForma.GetEmpresasXTercero()
                CtrlForma.GetPrecios()
                CtrlForma.GetContactos()
                'Se valida si tiene puntos HGI, entonces hago las consultas
                If Cl_VariablesGlobales.TipoPuntos = 1 Then
                    CtrlForma.GetPuntosAcumulados()
                    CtrlForma.GetTotalPuntos()
                    CtrlForma.GetPuntosRedimidos()
                    CtrlForma.GetTotalPuntosRedimidos()
                End If
                'Si no tiene Puntos, oculto el Panel de Puntos
                If Cl_VariablesGlobales.TipoPuntos = 0 Then
                    Tab.TabPages(7).PageVisible = False
                End If

                CtrlForma.GetActividadesEonomicas()
                CtrlForma.GetResponsabilidades()
                CtrlForma.GetLineasProducto()
                CtrlForma.GetLineasXTercero()
            End If

            BtnAgregarCon.Enabled = Me.HgiNavegar1.CmdGrabar.Enabled
            BtnQuitarCon.Enabled = Me.HgiNavegar1.CmdGrabar.Enabled
            BtnAgregarTodos.Enabled = Me.HgiNavegar1.CmdGrabar.Enabled
            BtnQuitarTodos.Enabled = Me.HgiNavegar1.CmdGrabar.Enabled
            'GetCargos()
            'GetReferencias()
        Catch ex As Exception

        End Try

    End Sub
    Private Sub PonerDefaults()
        Try

            With CMD


                .ds.Tables("TB1").Columns("TipoTercero").DefaultValue = TblTiposTercero.TxtClave.Text

                .ds.Tables("TB1").Columns("Ciudad").DefaultValue = TblCiudad.TxtClave.Text
                .ds.Tables("TB1").Columns("Sector").DefaultValue = TblSector.TxtClave.Text
                .ds.Tables("TB1").Columns("Sucursal").DefaultValue = TblSucursal.TxtClave.Text
                .ds.Tables("TB1").Columns("Barrio").DefaultValue = TblBarrio.TxtClave.Text
                .ds.Tables("TB1").Columns("Vendedor").DefaultValue = TblVendedor.TxtClave.Text
                .ds.Tables("TB1").Columns("Parametro1").DefaultValue = TblParametro1.TxtClave.Text
                .ds.Tables("TB1").Columns("Parametro2").DefaultValue = TblParametro2.TxtClave.Text
                .ds.Tables("TB1").Columns("Parametro3").DefaultValue = "0"
                .ds.Tables("TB1").Columns("Parametro4").DefaultValue = "0"
                .ds.Tables("TB1").Columns("Parametro5").DefaultValue = "0"
                .ds.Tables("TB1").Columns("Representante").DefaultValue = TblRepLegal.TxtClave.Text
                .ds.Tables("TB1").Columns("ActividadEco").DefaultValue = TblActividadEco.TxtClave.Text
                .ds.Tables("TB1").Columns("CategoriaPuntos").DefaultValue = TblCategoriaPuntos.TxtClave.Text

            End With
        Catch ex As Exception
        End Try
    End Sub




    Private Sub DgrContactos_ValidatingEditor(sender As Object, e As Controls.BaseContainerValidateEditorEventArgs) Handles DgrContactos.ValidatingEditor
        With DgrContactos.GridView1
            .SetRowCellValue(.FocusedRowHandle, "FechaAct", Date.Now)

            '.SetRowCellValue(.FocusedRowHandle, "FechaAct", "2014-01-01")
        End With

    End Sub

    Private Sub CmdImprimirTercero_Click(sender As Object, e As EventArgs) Handles CmdImprimirTercero.Click
        TipoFormato = "FormatoTercero"
        EstablecerFormato()
        ImprimirTercero(HgiText1.Text)
    End Sub

    Private Sub ImprimirTercero(ByVal PTercero As String)
        Dim Tabla As New HgiComboTabla
        Tabla.Tabla = "TblTerceros"
        Tabla.TxtClave.Text = PTercero

        'Verificar que el formato este cargado si no esperar a que se carge
        Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
        Do While FormatoCargado = False
        Loop
        Dim Informe As New Cl_Informes(Me)
        Try
            Informe.ImprimeDato(GetSqlImprimeTercero(Tabla), Reporte, Destino, IntFormato)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Public Function GetSqlImprimeTercero(ByVal PTercero As HgiComboTabla) As String

        Try
            Return Cl_FuncionesBD.GetSqlTercero(PTercero, "")

        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)

        'Dim IntFormato As Integer
        Dim Pformato As Byte()
        Reporte = New XtraReport

        Try
            Select Case TipoFormato
                Case "FormatoTercero"
                    If FormatoDestinoRuta Then
                        IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoTercero")
                    End If
                Case "FormatoPuntos"
                    If FormatoDestinoRuta Then
                        IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoTerceroPuntos")
                    End If
            End Select

            If FormatoDestinoRuta Then
                'Destino
                Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")

            End If

            'Informe Ppal
            Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")

            'Crar memory strem a partir de array de bytes
            Dim Pstrem1 As New MemoryStream(Pformato)
            Reporte.LoadLayout(Pstrem1)

            'Terminar hilo
            trd.Abort()
        Catch ex As ArgumentNullException
            FormatoCargado = True
        Catch ex As ThreadAbortException
            FormatoCargado = True

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
        FormatoCargado = False
        trd = New Thread(AddressOf EstablecerFormatoImpresion)
        trd.IsBackground = True
        trd.Start()
    End Sub
    Public Sub GenerarInformeLote(ByVal Pdestino As Integer, ByVal PMostrardialogo As Boolean, ByVal PImpLote As Boolean)

        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Tabla As New HgiComboTabla
        Tabla.Tabla = "TblTerceros"
        Tabla.TxtClave.Text = HgiText1.Text
        Dim Strsql As String

        Try
            Dim CmdEmp As New Cl_EjecutarSQL(1)
            Dim LectorEmp As New DataTable
            Dim J As Integer
            Dim Tercero As String
            Dim Envio As Integer
            Dim Informe As New Cl_Informes(Me)

            Strsql = "select Distinct tercero,Nombre,Mail, Direccion, Telefono, Mail,Tarjetapunto, CategoriaPuntos,CategoriaPuntosDes,Ciudad from (" & GetSqlImprimeTercero(Tabla) & ") T"
            Select Case Pdestino
                Case 2

                    Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
                Case 4

                    'Strsql = GetSqlImprimePlanilla("", True, True)
                    Cl_FuncionesBD.ValidaEmail(Strsql, 1)
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf

            End Select


            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)





            LectorEmp = CmdEmp.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            'Array.Resize(SqlDoc, Lector.Rows.Count)
            Envio = Cl_FuncionesBD.GetCorreoEnvio
            For J = 0 To LectorEmp.Rows.Count - 1
                ReporteW = Reporte
                Tercero = CStr(LectorEmp.Rows(J)("Tercero"))
                Informe.ImprimeDocumentoSinSubReporte(IntFormato, Strsql, ReporteW, True, Envio, Pdestino, Tercero, "4")
            Next J
            Informe.FinalizaImpresionLote(Pdestino, Envio)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub HgiImprimir_SelOpcion(IdOpcion As Integer) Handles HgiImprimir.SelOpcion
        TipoFormato = "FormatoPuntos"
        EstablecerFormato()
        Do While FormatoCargado = False
        Loop
        Select Case IdOpcion
            Case 0
                ImprimirTercero(HgiText1.Text)
            Case 1
                GenerarInformeLote(2, False, False)
            Case 2
                If ChkEmail.Checked Then
                    GenerarInformeLote(4, False, False)
                Else
                    Dim Msg As String = "El tercero no cuenta con la autorización del envío de correo electronico"
                    Cl_FuncionesForms.MensajeCritico(Msg)
                End If

        End Select
    End Sub


    Private Sub VerDocumentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem.Click
        Dim transaccion As String = ""
        Dim documento As Long
        Dim TipoTr As Byte

        If DgrDetalle.Focused = True Then
            With DgrDetalle.GridView1
                transaccion = CType(.GetRowCellValue(.FocusedRowHandle, "Transaccion"), String)
                documento = CType(.GetRowCellValue(.FocusedRowHandle, "Documento"), Long)
            End With
        End If

        If DgrPagos.Focused = True Then
            With DgrPagos.GridView1
                transaccion = CType(.GetRowCellValue(.FocusedRowHandle, "Transaccion"), String)
                documento = CType(.GetRowCellValue(.FocusedRowHandle, "Documento"), Long)
            End With
        End If

        TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
        CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
    End Sub

    Private Sub DgrDetalle_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        DgrDetalle.ContextMenuStrip = Nothing
        With DgrDetalle.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Transaccion"
                        DgrDetalle.ContextMenuStrip = ContextMenuStrip1()
                End Select
            Catch ex As Exception

            End Try
        End With
    End Sub

    Private Sub DgrPagos_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrPagos.CambiaColumna
        DgrPagos.ContextMenuStrip = Nothing
        With DgrPagos.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Transaccion"
                        DgrPagos.ContextMenuStrip = ContextMenuStrip1()
                End Select
            Catch ex As Exception

            End Try
        End With
    End Sub

    Private Sub TblEstado_TeclaEnter(Sender As Object) Handles TblEstado.TeclaEnter
        CtrlForma.ActualizaFechaCambiaEstado()
    End Sub
    ''' <summary>
    ''' Proceso para la validación de los datos del tercero en Puntos Colombia
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub btnPuntosColombia_Click(sender As Object, e As EventArgs) Handles btnPuntosColombia.Click
        Try

            Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Consultado datos en Puntos Colombia ... "
            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

            Dim partnerCode As String
            Dim DtPC As DataTable = New DataTable()
            'Obtener Configuracion de Puntos Colombia
            DtPC = Cl_FuncionesBD.ObtenerConfigPC("0")


            Cl_VariablesGlobales.TerceroActual = HgiText1.Text


            If String.IsNullOrEmpty(DtPC.Rows(0)("UrlPuntosColombia").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("ClientID").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("ClientSecret").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("RutaCertificado").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("ClaveCertificado").ToString()) Then
                Cl_FuncionesForms.MensajeAdvertencia(String.Format("Existen campos vacios en la configuración de Puntos Colombia: De no manejar puntos colombia, quite esta opción en parametros de la empresa y de la transacción.", vbCrLf))
                Exit Sub
            End If

            partnerCode = DtPC.Rows(0)("partnerCode").ToString()
            'Aqui busco el tipo de documento y se lo asigno a la variable que voy a utilizar para ello
            Ctrl_Documentos.TipoDocumentoPuntosColombia = Cl_FuncionesBD.GetCampoTablaString("TblTerceros", "StrTipoId", String.Format("where StrIdTercero = '{0}'", Cl_VariablesGlobales.TerceroActual))
            'Aqui se debe buscar el equivalente del tipo de documento de HGI con PC, se debe crear un enumerable
            Dim TipoDoc As String = Cl_FuncionesBD.GetCampoTablaString("TblTerceros", "StrTipoId", String.Format("where StrIdTercero = '{0}'", Cl_VariablesGlobales.TerceroActual))

            Try
                Ctrl_Documentos.TipoDocumentoPuntosColombia = CType(Enumeracion.GetValueFromDescription(Of TipoDocumento)(TipoDoc), String)
            Catch ex As Exception
                Cl_FuncionesForms.MensajeAdvierte(String.Format("Tipo de documento no es valido para Puntos Colombia"))
                Exit Sub
            End Try

            Dim Balance As New AccountBalanceOut()
            Dim controlador As New Ctrl_PuntosColombia

            Ctrl_Documentos.TerceroPuntosColombia = controlador.ObtenerTerceroPC(Cl_VariablesGlobales.TerceroActual)
            'Aqui busco el balance de puntos colombia                        
            Dim BalanceErrorOut As New PCError
            If controlador.ObtenerBalance(Ctrl_Documentos.TerceroPuntosColombia, Ctrl_Documentos.TipoDocumentoPuntosColombia, partnerCode, DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("ClientID").ToString(), DtPC.Rows(0)("ClientSecret").ToString(), DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), Ctrl_Documentos.TokenPuntosColombia, Balance, BalanceErrorOut) Then

                Dim Estado As String = Balance.statuses.accStatus
                lblStatus.Text = controlador.GetStatusPC(Estado)
                Ctrl_Documentos.OperacionesPC = controlador.ValidarOperacionesPC(Balance.statuses.accStatus, Balance.statuses.cusStatus)

                If Ctrl_Documentos.OperacionesPC.Redimir Then
                    lblRedencioPC.Text = "SI"
                Else
                    lblRedencioPC.Text = "NO"
                End If

                If Ctrl_Documentos.OperacionesPC.Acumular Then
                    lblAcumulacionPC.Text = "SI"
                Else
                    lblAcumulacionPC.Text = "NO"
                End If

                If Ctrl_Documentos.OperacionesPC.AnularRedencion Then
                    lblAnRedPC.Text = "SI"
                Else
                    lblAnRedPC.Text = "NO"
                End If

                If Ctrl_Documentos.OperacionesPC.AnularAcumulacion Then
                    lblAnAcuPC.Text = "SI"
                Else
                    lblAnAcuPC.Text = "NO"
                End If
                pnlDatosPC.Visible = True
                Cl_Funciones.PararBarraProgreso()
            Else
                Try
                    lblRedencioPC.Text = "N/A"
                    lblAcumulacionPC.Text = "N/A"
                    lblAnRedPC.Text = "N/A"
                    lblAnAcuPC.Text = "N/A"
                    lblStatus.Text = controlador.GetDescriptionFromName(Of ErrorAccountBalancePC)(BalanceErrorOut.errorCode)
                    pnlDatosPC.Visible = True
                    Cl_Funciones.PararBarraProgreso()
                Catch ex As Exception
                    lblStatus.Text = BalanceErrorOut.errorCode
                    Cl_Funciones.PararBarraProgreso()
                End Try

            End If
        Catch ex As Exception
            lblRedencioPC.Text = "N/A"
            lblAcumulacionPC.Text = "N/A"
            lblAnRedPC.Text = "N/A"
            lblAnAcuPC.Text = "N/A"
            lblStatus.Text = "N/A"
            pnlDatosPC.Visible = True
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub HgiText1_TextChanged(sender As Object, e As EventArgs) Handles HgiText1.TextChanged
        pnlDatosPC.Visible = False
        'se valida que solo sea cuando se este consultando
        If HgiNavegar1.Operacion = HgiNavegar.Accion.Consultar Then
            'se valida que solo sea si el tecto es diferente de  vacio
            If HgiText1.Text <> "" Then
                StrTerceroAnterior = HgiText1.Text
            End If

        End If



    End Sub
    Private Sub BtnAgregarCon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAgregarCon.Click
        AgregarUnaLinea()
    End Sub

    Private Sub BtnAgregarTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAgregarTodos.Click
        AgregarTodaslaslineas()
    End Sub

    Private Sub BtnQuitarCon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnQuitarCon.Click
        QuitarUnaLinea()
    End Sub

    Private Sub BtnQuitarTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnQuitarTodos.Click
        QuitarTodasLasLineas()
    End Sub

    Private Sub ListBoxOrigen_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        AgregarUnaLinea()
    End Sub
    Private Sub ListBoxDestino_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        QuitarUnaLinea()
    End Sub

    Private Sub AgregarUnaLinea()
        Try
            Rorigen = CType(LstBoxOrigen.SelectedItem, DataRowView)
            Rdestino1 = CMDLineasXTercero.ds.Tables("TB2").NewRow
            Rdestino1("Tercero") = HgiText1.Text.ToString
            Rdestino1("Linea") = Rorigen("Linea")
            Rdestino1("Descripcion") = Rorigen("Descripcion")
            CMDLineasXTercero.ds.Tables("TB2").Rows.Add(Rdestino1)
            CMDLineas.ds.Tables("TB1").Rows.RemoveAt(LstBoxOrigen.SelectedIndex)
            Me.GuardarLineasTercero()
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>
    ''' Agragar todos los conceptos.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub AgregarTodaslaslineas()
        Try
            Dim i As Integer = 0
            For i = 0 To CMDLineas.ds.Tables("TB1").Rows.Count - 1
                Rorigen2 = CMDLineas.ds.Tables("TB1").Rows(i)
                Rdestino1 = CMDLineasXTercero.ds.Tables("TB2").NewRow
                Rdestino1("Tercero") = HgiText1.Text.ToString
                Rdestino1("Linea") = Rorigen2("Linea")
                Rdestino1("Descripcion") = Rorigen2("Descripcion")
                CMDLineasXTercero.ds.Tables("TB2").Rows.Add(Rdestino1)
                CMDLineas.ds.Tables("TB1").Rows(i).Delete()
                Me.GuardarLineasTercero()
            Next
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Quitar un concepto
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub QuitarUnaLinea()
        Try
            Dim ractiva As DataRowState
            Rorigen = CType(LstBoxDestino.SelectedItem, DataRowView)
            ractiva = Rorigen.Row().RowState
            Rdestino2 = CMDLineas.ds.Tables("TB1").NewRow
            Rdestino2("Linea") = Rorigen("Linea")
            Rdestino2("Descripcion") = Rorigen("Descripcion")
            CMDLineas.ds.Tables("TB1").Rows.Add(Rdestino2)
            CMDLineasXTercero.ds.Tables("TB2").Rows(LstBoxDestino.SelectedIndex).Delete()
            Me.GuardarLineasTercero()
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Quitar todos los conceptos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub QuitarTodasLasLineas()
        Try
            Dim i As Integer = 0
            For i = 0 To CMDLineasXTercero.ds.Tables("TB2").Rows.Count - 1
                Rorigen2 = CMDLineasXTercero.ds.Tables("TB2").Rows(i)
                Rdestino1 = CMDLineas.ds.Tables("TB1").NewRow
                Rdestino1("Linea") = Rorigen2("Linea")
                Rdestino1("Descripcion") = Rorigen2("Descripcion")
                CMDLineas.ds.Tables("TB1").Rows.Add(Rdestino1)
                CMDLineasXTercero.ds.Tables("TB2").Rows(i).Delete()
            Next
            Me.GuardarLineasTercero()
        Catch ex As Exception
        End Try
    End Sub


    Private Sub GuardarLineasTercero()
        Try
            If CMDLineasXTercero.ds.HasChanges Then
                CMDLineasXTercero.AbrirConexionSQL(True)
                CMDLineasXTercero.da.DeleteCommand = CMDLineasXTercero.SqlDelete
                CMDLineasXTercero.da.InsertCommand = CMDLineasXTercero.SqlInsert
                CMDLineasXTercero.SqlInsert.Connection = CMDLineasXTercero.objconexionSQL
                CMDLineasXTercero.SqlDelete.Connection = CMDLineasXTercero.objconexionSQL
                CMDLineasXTercero.da.Update(CMDLineasXTercero.ds, "TB2")
                CMDLineasXTercero.CerrarConexionSQL()
            End If
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Abre vista de terceros y carga los datos del comprador
    ''' </summary>
    ''' <param name="tipoId">tipo de identificacion</param>
    ''' <param name="Identificacion">Identificación</param>
    ''' <param name="nombres">Nombres</param>
    ''' <param name="apellidos">Apellidos</param>
    ''' <param name="correo">Correo electrónico</param>
    ''' <param name="telefono">Teléfono </param>
    ''' <param name="direccion">Dirección</param>
    ''' <param name="ciudad">Ciudad</param>
    ''' <param name="codigo_postal">Codigo Postal</param>
    Public Sub CrearComprador(tipoId As String, Identificacion As String, nombres As String, apellidos As String, correo As String, telefono As String, direccion As String, ciudad As String, codigo_postal As String)


        Nuevo()
        Dim arreglo_nombres() As String = Split(nombres, " ")
        Dim arreglo_apellidos() As String = Split(apellidos, " ")
        CboTipoId.Text = tipoId
        HgiText1.Text = Identificacion
        Try
            PNombre1.Text = arreglo_nombres(0)
            SNombre.Text = arreglo_nombres(1)
        Catch ex As Exception
        End Try
        Try
            PApellido.Text = arreglo_apellidos(0)
            SApellido.Text = arreglo_apellidos(1)
        Catch ex As Exception
        End Try
        HgiTextTelefono.Text = telefono
        TxtDireccion.Text = direccion
        TblCiudad.TxtClave.Text = ciudad
        TxtCodPostal.Text = codigo_postal
        EsComprador = True
    End Sub


    Private Sub TblVendedor_TeclaEnter(Sender As Object) Handles TblVendedor.TeclaEnter
        Try
            If MsgBox("Desea Actualizar el vendedor en todas las dependencia ? ", CType(vbYesNo + vbDefaultButton2, Global.Microsoft.VisualBasic.MsgBoxStyle)) = vbYes Then

                CtrlForma.ActualizaVendedorDependencias()
                CtrlForma.GetDependencias()

                Cl_FuncionesForms.MensajeInforma("Vendedores Actualizados")


            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub BtnCrearUsuarioCrm_Click(sender As Object, e As EventArgs)
        Try
            CtrlForma.CrearUsuarioCRM()
            CtrlForma.EnviarCorreo()
            Cl_FuncionesForms.MensajeInforma("El usuario se creo correctamente")
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub
    Public Function Datos() As String
        Return Cl_FuncionesBD.SqlTercero()

    End Function

    Private Sub CboTipoPersona_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoPersona.EditValueChanged
        If CInt(CboTipoPersona.EditValue) = 2 Then
            CboRegimenVentas.ItemIndex = 2
        Else
            CboRegimenVentas.ItemIndex = 1
        End If
    End Sub
End Class
