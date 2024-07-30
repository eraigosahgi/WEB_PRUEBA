Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmEmpleados
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CmdContratos As Cl_EjecutarSQL
    Public CmdSalarios As Cl_EjecutarSQL
    Public CmdAcumulados As Cl_EjecutarSQL
    Public CmdPagos As Cl_EjecutarSQL
    Public CMDVacaciones As Cl_EjecutarSQL
    Public CmdDotacion As Cl_EjecutarSQL
    Public CmdAnotacionesUGPP As Cl_EjecutarSQL
    Public LECTOR As BindingSource
    Dim IntPoneDefaults As Integer
	Dim dtImagen As DataTable = New DataTable()
	Dim CmdImgEncabezado As Cl_EjecutarSQL

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'LblTxtCuentaBanco.Lbl.Text = "Cuenta"

        'DgrContratos.SoloLectura = False
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
        LblIdentificacionAlt.Visible = False
        TxtIdentificacionAlt.Visible = False
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt") = 1 Then
            LblIdentificacionAlt.Visible = True
            TxtIdentificacionAlt.Visible = True
        End If
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        IntPoneDefaults = Cl_FuncionesBD.GetEmpresaCampoInteger("IntDefaultReg")
        Me.Text = "Maestro de Empleados"
        Dim StrSql As String
        StrSql = "SELECT" & vbCrLf
        StrSql += "StrIdEmpleado as Codigo" & vbCrLf
        StrSql += ",StrNombre as Nombre" & vbCrLf
        StrSql += ",IntEmpresaE as Empresa" & vbCrLf
        StrSql += ",StrPapellido as PApellido" & vbCrLf
        StrSql += ",StrSapellido as SApellido" & vbCrLf
        StrSql += ",StrPNombre as PNombre" & vbCrLf
        StrSql += ",StrSNombre as SNombre" & vbCrLf
        StrSql += ",StrTipoId as TipoId" & vbCrLf
        StrSql += ",StrIdentificacion as Identificacion" & vbCrLf
        StrSql += ",IntDv as Dv" & vbCrLf
        StrSql += ",StrDireccion as Direccion" & vbCrLf
        StrSql += ",StrTelefono1 as Telefono" & vbCrLf
        StrSql += ",StrCelular as Celular" & vbCrLf
        StrSql += ",StrMail as EMail" & vbCrLf
        StrSql += ",StrConyugue as Conyugue" & vbCrLf
        StrSql += ",StrEscolaridad as Escolaridad" & vbCrLf
        StrSql += ",StrTipoSangre as TipoSangre" & vbCrLf

        StrSql += ",DatFecNac as FechaNac" & vbCrLf
        StrSql += ",BolSexo as Sexo" & vbCrLf
        StrSql += ",IntEstado as Estado" & vbCrLf
        StrSql += ",StrEstadoCivil as EstadoCivil" & vbCrLf
        StrSql += ",IntVivienda as Vivienda" & vbCrLf
        StrSql += ",IntVehiculo as Vehiculo" & vbCrLf
        StrSql += ",StrCiudadNac as CiudadNac" & vbCrLf
        StrSql += ",StrCiudadDoc as CiudadDoc" & vbCrLf
        StrSql += ",StrCiudadDir as CiudadDir" & vbCrLf
        StrSql += ",IntHijos as Hijos" & vbCrLf
		' StrSql += ",Foto" & vbCrLf
        StrSql += ",StrCargo as Cargo" & vbCrLf
        StrSql += ",IntRegimen as Regimen" & vbCrLf
        StrSql += ",StrSucursal as Sucursal" & vbCrLf
        StrSql += ",StrCCosto as CCosto" & vbCrLf
        StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
        StrSql += ",IntSalarioIntegral as SalarioIntegral" & vbCrLf
		StrSql += ",IntPagaTransporte as Transporte" & vbCrLf
		StrSql += ",IntPignoracion as Pignoracion" & vbCrLf
        StrSql += ",IntHorasDia as HorasDiarias" & vbCrLf
        StrSql += ",IntValorHora as ValorHora" & vbCrLf
        StrSql += ",IntContratoActual as ContratoActual" & vbCrLf
        StrSql += ",IntTurno as Turno" & vbCrLf
        StrSql += ",StrTipoIdAnt as TipoIdAnt" & vbCrLf
        StrSql += ",StrIdentificacionAnt as IdentificacionAnt" & vbCrLf
        StrSql += ",StrCondicionEspecial as CondicionEspecial" & vbCrLf
        '--------------------
        ' Nómina
        '--------------------
        StrSql += ",InTFormaPago as FormaPago" & vbCrLf
        StrSql += ",StrCuentaBancaria as CuentaBancaria" & vbCrLf
        StrSql += ",IntTipoCuenta as TipoCuenta" & vbCrLf
		StrSql += ",StrEntidadF as EntidadFin" & vbCrLf
        StrSql += ",StrCiudadBanco as CiudadBanco" & vbCrLf
        StrSql += ",StrCodigoBanco as CodigoBanco" & vbCrLf
        StrSql += ",StrFondoPensiones as FondoPensiones" & vbCrLf
        StrSql += ",StrFondoCesantias as FondoCesantias" & vbCrLf
        StrSql += ",StrFondoSalud as FondoSalud" & vbCrLf
        StrSql += ",StrASF as ASF" & vbCrLf
        StrSql += ",StrTarifaArp as TarifaArp" & vbCrLf
		StrSql += ",StrSubActividad as SubActividad" & vbCrLf
		StrSql += ",StrCiudadLab as CiudadLab" & vbCrLf
		StrSql += ",StrPuesto as Puesto" & vbCrLf
        'StrSql += ",StrTipoCotizante as TipoCotizante" & vbCrLf
        StrSql += ",IntProcRf as ProcedimientoRteFte" & vbCrLf
        StrSql += ",IntPromedioRf as PromedioRteFte" & vbCrLf
        StrSql += ",StrTipoSalario as TipoSalario" & vbCrLf
        StrSql += ",IntApoVolPension as PensionVoluntaria" & vbCrLf
        StrSql += ",IntAporteAFC as AporteAFC" & vbCrLf
        StrSql += ",IntMedPrepEdu as MedPrep" & vbCrLf
        StrSql += ",IntEduViv as EduViv" & vbCrLf
        StrSql += ",IntPersonasCargo as PersonasCargo" & vbCrLf
        StrSql += ",IntPorcentajeRfP2 as PorcentajeRfP2" & vbCrLf
		StrSql += ",IntAcumRentaExenta as AcumRentaExenta" & vbCrLf


        StrSql += ",IntAporteSalud as AporteSalud" & vbCrLf
        StrSql += ",IntAportePension as AportePension" & vbCrLf
        StrSql += ",IntAuditaRf as AuditaRf" & vbCrLf
        StrSql += ",IntDeclaraRenta as DeclaraRenta" & vbCrLf
        StrSql += ",InTUpcAdicional as UpcAdicional" & vbCrLf
        StrSql += ",StrBeneficiarioPacto as BeneficiarioPacto" & vbCrLf
        StrSql += ",IntSubTipoCotizante as SubTipoCotizante" & vbCrLf
        StrSql += ",IntRiesgoAFP as RiesgoAFP" & vbCrLf
        StrSql += ",IntExtranjeroNoCotizaPension as ExtranjeroNoCotizaPension" & vbCrLf
        StrSql += ",IntColombianoExterior as ColombianoExterior" & vbCrLf
        StrSql += ",IntMarcado as Marcado" & vbCrLf
        StrSql += ",StrAnotaciones as Anotaciones" & vbCrLf

        StrSql += ",IntIndentificacionAlterna as IndentificacionAlterna" & vbCrLf
        StrSql += ",StrTipoIdBanco as TipoIDBanco" & vbCrLf
        StrSql += ",StrIdentificacionBanco as IdentificacionBanco" & vbCrLf
        StrSql += ",StrTipoIDSeguridadSocial as TipoIDSeguridadSocial" & vbCrLf
        StrSql += ",StrIdentificacionSeguridadSocial as IdentificacionSeguridadSocial" & vbCrLf


        StrSql += "From TblEmpleados" & vbCrLf
        StrSql += "Where IntEmpresaE =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "And StrIdEmpleado <> '0'" & vbCrLf

        CMD = New Cl_EjecutarSQL(1)
        CmdContratos = New Cl_EjecutarSQL(1)
        CmdSalarios = New Cl_EjecutarSQL(1)
        CmdAcumulados = New Cl_EjecutarSQL(1)
        CmdPagos = New Cl_EjecutarSQL(1)
        CMDVacaciones = New Cl_EjecutarSQL(1)
        CmdDotacion = New Cl_EjecutarSQL(1)
        CmdAnotacionesUGPP = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource

        Try

            LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            LECTOR.MoveFirst()
            'Enlace de datos
            '-------------------------
            'Pestaña General
            '--------------------------

            With CMD

                .ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                .ds.Tables(0).Columns("CiudadDoc").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCiudades")
                .ds.Tables(0).Columns("CiudadNac").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCiudades")
				.ds.Tables(0).Columns("CiudadDir").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCiudades")
				.ds.Tables(0).Columns("CiudadBanco").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCiudades")
                .ds.Tables(0).Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSucursales")
                .ds.Tables(0).Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCCosto")
                .ds.Tables(0).Columns("SubCCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSubCCosto")
                .ds.Tables(0).Columns("EntidadFin").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblEntidades")
                .ds.Tables(0).Columns("TipoId").DefaultValue = "CC"
                .ds.Tables(0).Columns("TipoIdAnt").DefaultValue = "CC"
                .ds.Tables(0).Columns("TipoIDBanco").DefaultValue = "CC"
                .ds.Tables(0).Columns("TipoIDSeguridadSocial").DefaultValue = "CC"
                .ds.Tables(0).Columns("Cargo").DefaultValue = 0
                .ds.Tables(0).Columns("Regimen").DefaultValue = 0
                .ds.Tables(0).Columns("Turno").DefaultValue = 0
                .ds.Tables(0).Columns("HorasDiarias").DefaultValue = 8
                .ds.Tables(0).Columns("ValorHora").DefaultValue = 0
                .ds.Tables(0).Columns("Transporte").DefaultValue = 1
                .ds.Tables(0).Columns("SalarioIntegral").DefaultValue = 0
                .ds.Tables(0).Columns("FormaPago").DefaultValue = 1
                .ds.Tables(0).Columns("CuentaBancaria").DefaultValue = ""
                .ds.Tables(0).Columns("TipoCuenta").DefaultValue = 1
                .ds.Tables(0).Columns("FondoPensiones").DefaultValue = 0
                .ds.Tables(0).Columns("FondoCesantias").DefaultValue = 0
                .ds.Tables(0).Columns("FondoSalud").DefaultValue = 0
                .ds.Tables(0).Columns("ASF").DefaultValue = 0
                .ds.Tables(0).Columns("TarifaArp").DefaultValue = 0
                .ds.Tables(0).Columns("TipoSalario").DefaultValue = "F"
                .ds.Tables(0).Columns("PensionVoluntaria").DefaultValue = 0
                .ds.Tables(0).Columns("AporteAFC").DefaultValue = 0
                .ds.Tables(0).Columns("MedPrep").DefaultValue = 0
                .ds.Tables(0).Columns("EduViv").DefaultValue = 0
                .ds.Tables(0).Columns("PersonasCargo").DefaultValue = 0
                .ds.Tables(0).Columns("UpcAdicional").DefaultValue = 0
                .ds.Tables(0).Columns("Marcado").DefaultValue = 0
                .ds.Tables(0).Columns("Hijos").DefaultValue = 0
                .ds.Tables(0).Columns("Vivienda").DefaultValue = 0
                .ds.Tables(0).Columns("Vehiculo").DefaultValue = 0
                .ds.Tables(0).Columns("ProcedimientoRteFte").DefaultValue = 0
                .ds.Tables(0).Columns("PromedioRteFte").DefaultValue = 0
                .ds.Tables(0).Columns("AporteSalud").DefaultValue = 0
                .ds.Tables(0).Columns("AportePension").DefaultValue = 0
                .ds.Tables(0).Columns("AuditaRF").DefaultValue = 0
                .ds.Tables(0).Columns("Estado").DefaultValue = 1
                .ds.Tables(0).Columns("Dv").DefaultValue = 0
                .ds.Tables(0).Columns("SubActividad").DefaultValue = ""
				.ds.Tables(0).Columns("AcumRentaExenta").DefaultValue = 0


            End With



            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            TxtNombre.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
            PApellido.DataBindings.Add(New Binding("Text", LECTOR, "PApellido", True))
            PNombre.DataBindings.Add(New Binding("Text", LECTOR, "PNombre", True))
            SApellido.DataBindings.Add(New Binding("Text", LECTOR, "SApellido", True))
            SNombre.DataBindings.Add(New Binding("Text", LECTOR, "SNombre", True))
            TxtIdentificacionAlt.DataBindings.Add(New Binding("Text", LECTOR, "Identificacion", True))
            TxtIdentificacionAnt.DataBindings.Add(New Binding("Text", LECTOR, "IdentificacionAnt", True))
            TxtDV.DataBindings.Add(New Binding("Text", LECTOR, "Dv", True))
            HgiTextDireccion.DataBindings.Add(New Binding("Text", LECTOR, "Direccion", True))
            HgiTextTelefono.DataBindings.Add(New Binding("Text", LECTOR, "Telefono", True))
            HgiTextCelular.DataBindings.Add(New Binding("Text", LECTOR, "Celular", True))
            HgiTextEmail.DataBindings.Add(New Binding("Text", LECTOR, "EMail", True))
            HgiTextConyugue.DataBindings.Add(New Binding("Text", LECTOR, "Conyugue", True))
            TblEscolaridad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Escolaridad", True))
            CboTipoSangre.DataBindings.Add(New Binding("EditValue", LECTOR, "TipoSangre", True))
            HgiTextNHijos.DataBindings.Add(New Binding("Text", LECTOR, "Hijos", True))
            'CboTipoId.DataBindings.Add(New Binding("EditValue", LECTOR, "TipoId", True))
            With CboTipoId
                .DataBindings.Add("EditValue", LECTOR, "TipoId")
                .Properties.DisplayMember = "Descripcion"
                .Properties.DisplayMember = "Codigo"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
                .Inicializa1()

            End With

            DatFechaNac.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaNac", True))
            RadioGroupSexo.DataBindings.Add(New Binding("EditValue", LECTOR, "Sexo", True))
            RGEstado.DataBindings.Add(New Binding("EditValue", LECTOR, "Estado", True))
            'ChkVivienda.DataBindings.Add(New Binding("Checked", LECTOR, "Vivienda", True))
            With CboVivienda
                .DataBindings.Add("EditValue", LECTOR, "Vivienda")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("Vivienda")
                .Inicializa1()

            End With
            With CboVehiculo
                .DataBindings.Add("EditValue", LECTOR, "Vehiculo")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("Vehiculo")
                .Inicializa1()
            End With
            'ChkVehiculo.DataBindings.Add(New Binding("Checked", LECTOR, "Vehiculo", True))
            TblCiudadDir.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadDir", True))
            TblCiudadDoc.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadDoc", True))
            TblCiudadNac.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadNac", True))
            With CboECivil1
                .DataBindings.Add("EditValue", LECTOR, "EstadoCivil")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("EstadoCivil")
                .Inicializa1()
            End With
            With CboTipoIdAnt
                .DataBindings.Add("EditValue", LECTOR, "TipoIdAnt")
                .Properties.DisplayMember = "Descripcion"
                .Properties.DisplayMember = "Codigo"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
                .Inicializa1()
            End With

            With CboCondicionEspecial
                .DataBindings.Add("EditValue", LECTOR, "CondicionEspecial")
                .Properties.DisplayMember = "Descripcion"
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Descripcion"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("CondicionEspecial")
                .Inicializa1()

            End With


			'HgiFoto.PicFoto.DataBindings.Add(New Binding("Image", LECTOR, "Foto", True))
            '--------------------------
            'Pestaña Prestaciones
            '--------------------------
            TblCargo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Cargo", True))
            TblRegimen.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Regimen", True))
            TblSucursal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Sucursal", True))
            TblCcosto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CCosto", True))
            TblSubCCosto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SubCCosto", True))
            TblTurno.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Turno", True))
            CheckSalarioI.DataBindings.Add(New Binding("Checked", LECTOR, "SalarioIntegral", True))
			CheckTransporte.DataBindings.Add(New Binding("Checked", LECTOR, "Transporte", True))
			CheckPignoracion.DataBindings.Add(New Binding("Checked", LECTOR, "Pignoracion", True))
            TxtHorasDiarias.DataBindings.Add(New Binding("Text", LECTOR, "HorasDiarias", True))
            TxtValorHora.DataBindings.Add(New Binding("Text", LECTOR, "ValorHora", True))
            HgiTextContratoActual.DataBindings.Add(New Binding("Text", LECTOR, "ContratoActual", True))
            '-------------------------
            'Pestaña Contratos
            '--------------------------
            DgrContratos.GridView1.OptionsView.ShowGroupPanel = False
            DgrContratos.GridView1.OptionsView.ColumnAutoWidth = True
            '--------------------------
            'Pestaña Nómina
            '--------------------------
            TblFormaPago.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FormaPago", True))
            LblTxtCuentaBanco.Txt.DataBindings.Add(New Binding("Text", LECTOR, "CuentaBancaria", True))
            With HgiCMTipoCuenta
                .DataBindings.Add(New Binding("Editvalue", LECTOR, "TipoCuenta", True))
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoCuenta")
                .Inicializa1()

            End With
			TblEntidadF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "EntidadFin", True))
            TblCiudadBanco.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadBanco", True))
            LblTxtCodigoBanco.Txt.DataBindings.Add(New Binding("Text", LECTOR, "CodigoBanco", True))
            TblFondoPension.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FondoPensiones", True))
            TblFondoCesantias.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FondoCesantias", True))
            TblEPS.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FondoSalud", True))
            TblCCF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ASF", True))
            TblTarifaARP.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TarifaArp", True))
			'TxtSubActividad
			TxtSubActividad.DataBindings.Add(New Binding("Text", LECTOR, "SubActividad", True))
			TblCiudadLab.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadLab", True))
			TblPuesto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Puesto", True))
            'HgiCTTipoCot.TxtClave.DataBindings.Add(New Binding("Text", LECTOR1, "TipoCotizante", True))
            HgiComboProcedimiento.DataBindings.Add(New Binding("Text", LECTOR, "ProcedimientoRteFte", True))
            TxtPromedio.DataBindings.Add(New Binding("Text", LECTOR, "PromedioRteFte", True))
            HgiComboTipoSalario.DataBindings.Add(New Binding("Text", LECTOR, "TipoSalario", True))
            HgiTextPensionVol.DataBindings.Add(New Binding("Text", LECTOR, "PensionVoluntaria", True))
            TxtAporteAFC.DataBindings.Add(New Binding("Text", LECTOR, "AporteAFC", True))
            TxtMPre.DataBindings.Add(New Binding("Text", LECTOR, "MedPrep", True))
            TxtEdVI.DataBindings.Add(New Binding("Text", LECTOR, "EduViv", True))
            ChkPersonasCargo.DataBindings.Add(New Binding("Checked", LECTOR, "PersonasCargo", True))
			TxtContRentEx.DataBindings.Add(New Binding("Text", LECTOR, "AcumRentaExenta", True))

            TxtPorcentajeRF.DataBindings.Add(New Binding("EditValue", LECTOR, "PorcentajeRfP2", True))

            TxtAporteSalud.DataBindings.Add(New Binding("Text", LECTOR, "AporteSalud", True))
            TxtAportePension.DataBindings.Add(New Binding("Text", LECTOR, "AportePension", True))
            ChkAuditaRf1.DataBindings.Add(New Binding("Checked", LECTOR, "AuditaRF", True))
            ChkDeclRenta.DataBindings.Add(New Binding("Checked", LECTOR, "DeclaraRenta", True))
            TxtUPCAdicional.DataBindings.Add(New Binding("Text", LECTOR, "UpcAdicional", True))
            TxtBeneficiarioPacto.DataBindings.Add(New Binding("Text", LECTOR, "BeneficiarioPacto", True))
            'ChkPensionado.DataBindings.Add(New Binding("Checked", LECTOR, "Pensionado", True))

            With CboSubTipoCot
                .DataBindings.Add("EditValue", LECTOR, "SubTipoCotizante")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("SubTipoCotizante")
                .Inicializa1()

            End With

            ChkMarcado.DataBindings.Add(New Binding("Checked", LECTOR, "Marcado", True))
            ChkRiesgo.DataBindings.Add(New Binding("Checked", LECTOR, "RiesgoAFP", True))
            ChkExtranjeroNoCotizaPension.DataBindings.Add(New Binding("Checked", LECTOR, "ExtranjeroNoCotizaPension", True))
            ChkColombianoExterior.DataBindings.Add(New Binding("Checked", LECTOR, "ColombianoExterior", True))
            '--------------------------
            'Pestaña Anotaciones
            '--------------------------
            TxtAnotaciones.DataBindings.Add(New Binding("EditValue", LECTOR, "Anotaciones", True))
            '--------------------------
            'Pestaña identificacion Alterna
            '--------------------------
            With CboTipoIdBanco
                .DataBindings.Add("EditValue", LECTOR, "TipoIDBanco")
                .Properties.DisplayMember = "Descripcion"
                .Properties.DisplayMember = "Codigo"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
                .Inicializa1()

            End With

            With CboTipoIdSS
                .DataBindings.Add("EditValue", LECTOR, "TipoIDSeguridadSocial")
                .Properties.DisplayMember = "Descripcion"
                .Properties.DisplayMember = "Codigo"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
                .Inicializa1()

            End With
            ChkIdentificacionAlterna.DataBindings.Add(New Binding("Checked", LECTOR, "IndentificacionAlterna", True))
            TxtIdentificacionBanco.DataBindings.Add(New Binding("Text", LECTOR, "IdentificacionBanco", True))
            TxtIdentificacionSS.DataBindings.Add(New Binding("Text", LECTOR, "IdentificacionSeguridadSocial", True))

            'Filtro por Defecto del Buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

            'Enlazar grid
            HgiGrid1.DataSource = LECTOR
            'HgiGrid1.GridView1.Columns("Foto").ColumnEdit = Me.RepositoryItemPictureEdit1

            Me.RepositoryItemLookUpEdit1.DisplayMember = "Descripcion"
            Me.RepositoryItemLookUpEdit1.ValueMember = "Codigo"
            Me.RepositoryItemLookUpEdit1.DataSource = Cl_Funciones.GetDatosFijos("EstadoCivil")
            Me.RepositoryItemLookUpEdit1.PopulateColumns()
            Me.RepositoryItemLookUpEdit1.Columns(0).Visible = False
            Me.RepositoryItemLookUpEdit1.Columns(2).Visible = False
            HgiGrid1.GridView1.Columns("EstadoCivil").ColumnEdit = Me.RepositoryItemLookUpEdit1

            HgiNavegar1.frm = Me
            HgiNavegar1.AsignarForma()
            Cl_FuncionesForms.CentrarForma(Me)

            FormatoGrid()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub
  
    Private Sub CambiaNombre(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PApellido.EditValueChanged, SApellido.EditValueChanged, PNombre.EditValueChanged, SNombre.EditValueChanged
        'ActualizaNombre1()
    End Sub
    Private Sub ActualizaNombre()
        Dim StrNombre As String = ""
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
            If Len(PNombre.Text) > 0 Then
                If Len(TxtNombre.Text) > 0 Then
                    StrNombre += " "
                End If
                StrNombre += PNombre.Text
            End If
            If Len(SNombre.Text) > 0 Then
                If Len(TxtNombre.Text) > 0 Then
                    StrNombre += " "
                End If
                StrNombre += SNombre.Text
            End If
            StrNombre = PApellido.Text & " " & SApellido.Text & " " & PNombre.Text & " " & SNombre.Text
            StrNombre = LTrim(RTrim(StrNombre))
            StrNombre = Cl_FuncionesTexto.ReemplazaCaracter(StrNombre, "  ", " ")
            If TxtNombre.Text <> StrNombre Then

                TxtNombre.Text = StrNombre
            End If
            TxtDV.Text = CType(Cl_FuncionesTexto.Dv(HgiText1.Text), String)
            'TxtDV.Text = CStr(5)




        Catch ex As Exception

        End Try
    End Sub

    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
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
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub


    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TxtNombre.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub

    ''' <summary>
    ''' Carga los Contratos de cada empleado
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetContratos()
        'CmdContratos2 = New Cl_EjecutarSQL(1)
        Dim StrSql As String
        Try

            If HgiText1.Text <> "" Then
                StrSql = "SELECT" & vbCrLf
                StrSql += "StrEmpleado as Codigo" & vbCrLf
                StrSql += ",IntContrato as Contrato" & vbCrLf
                StrSql += ",IntTipoContrato as TipoContrato" & vbCrLf
                StrSql += ",StrTipoCotizante as Cotizante" & vbCrLf
                StrSql += ",StrTipoVinculacion as TipoVinculacion" & vbCrLf
                StrSql += ",StrCargo as Cargo" & vbCrLf
                StrSql += ",IntSalarioActual as Salario" & vbCrLf
                StrSql += ",DatFecIngreso as FechaIngreso" & vbCrLf
                StrSql += ",DatVenceContrato as FechaFinal" & vbCrLf
                StrSql += ",DatFecRetiro as FechaRetiro" & vbCrLf
                StrSql += ",IntEstado as Estado" & vbCrLf
                StrSql += ",StrMotivoRetiro as MotivoRetiro" & vbCrLf
                StrSql += "From TblEmpleadosContratos" & vbCrLf
                StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'"
                With DgrContratos


                    .DataSource = Nothing
                    .DataSource = CmdContratos.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                    CmdContratos.ds.Tables("TB1").Columns("Codigo").DefaultValue = HgiText1.Text
                    CmdContratos.ds.Tables("TB1").Columns("Estado").DefaultValue = 1
                    .GridView1.Columns("TipoContrato").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTipoContrato", 2)
                    .GridView1.Columns("Cotizante").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposCotizantes", 2)
                    .GridView1.Columns("TipoVinculacion").ColumnEdit = Cl_Funciones.GetHgiLookup("TipoVinculacion", 2)
                    .GridView1.Columns("Cargo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblCargos", 2)
                    .GridView1.Columns("Codigo").Visible = False
                End With
                'DgrContratos, False)
                'DgrContratos, 800, 800, 5)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub
    Private Sub GetSalarios()
        Dim StrSql As String
        Try

            If HgiText1.Text <> "" Then
                StrSql = "SELECT" & vbCrLf
                StrSql += "StrEmpleado as Codigo" & vbCrLf
                StrSql += ",IntContrato as Contrato" & vbCrLf
                StrSql += ",DatFecha as Fecha" & vbCrLf
                StrSql += ",IntSalario as Salario" & vbCrLf
                StrSql += "From TblSalarios" & vbCrLf
                StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'"
                StrSql += "Order by DatFecha Desc" & vbCrLf
                With DgrSalarios


                    .DataSource = Nothing
                    .DataSource = CmdSalarios.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                    CmdSalarios.ds.Tables("TB1").Columns("Codigo").DefaultValue = HgiText1.Text
                    .GridView1.Columns("Codigo").Visible = False
                End With
                DgrSalarios.Formatogrid(False)
                DgrSalarios.AltoAnchoGrid(800, 800, 3)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub
    Private Sub GetDotacion()
        Dim StrSql As String
        Try

            If HgiText1.Text <> "" Then
                StrSql = "SELECT" & vbCrLf
                StrSql += "StrEmpleado as Codigo" & vbCrLf
                StrSql += ",StrDotacion as Dotacion" & vbCrLf
                StrSql += ",StrTalla as Talla" & vbCrLf
                StrSql += "From TblDotacionEmpleados" & vbCrLf
                StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'"
                With DgrDotacion
                    .DataSource = Nothing
                    .DataSource = CmdDotacion.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                    CmdDotacion.ds.Tables("TB1").Columns("Codigo").DefaultValue = HgiText1.Text
                    .GridView1.Columns("Codigo").Visible = False
                    .GridView1.Columns("Dotacion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblDotaciones", 2)
                End With
                DgrDotacion.Formatogrid(False)
                'DgrSalarios.AltoAnchoGrid(800, 800, 3)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub


    Private Sub GetAnotacionesUGPP()
        Dim StrSql As String
        Try

            If HgiText1.Text <> "" Then
                StrSql = "SELECT" & vbCrLf
                StrSql += "StrEmpleado as Codigo" & vbCrLf
                StrSql += ",IntAno as Año" & vbCrLf
                StrSql += ",IntPeriodo as Mes" & vbCrLf
                StrSql += ",StrDescripcion as Anotacion " & vbCrLf
                StrSql += "From TblNotasUGPP" & vbCrLf
                StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'"
                With DgrAnotacionesUGPP
                    .DataSource = Nothing
                    .DataSource = CmdAnotacionesUGPP.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                    CmdAnotacionesUGPP.ds.Tables("TB1").Columns("Codigo").DefaultValue = HgiText1.Text
                    .GridView1.Columns("Codigo").Visible = False
                    .GridView1.Columns("Anotacion").Width = 500
                End With
                DgrAnotacionesUGPP.Formatogrid(False)
                DgrAnotacionesUGPP.GridView1.Columns("Anotacion").Width = 600
                'DgrSalarios.AltoAnchoGrid(800, 800, 3)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub
    ''' <summary>
    ''' Carga los acumulados de cada empleado
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetAcumulados()
        Dim StrSql As String
        Try
            If HgiText1.Text <> "" Then
                If Not HgiTextContratoActual.Text <> "" Then
                    HgiTextContratoActual.Text = "0"
                End If
                StrSql = "SELECT" & vbCrLf
                StrSql += "StrEmpleado as Codigo" & vbCrLf
                StrSql += ",IntContrato as Contrato" & vbCrLf
                StrSql += ",IntAno as Año" & vbCrLf
                StrSql += ",IntMes as Mes" & vbCrLf
                StrSql += ",IntValor1 as AcumCesantias" & vbCrLf
                StrSql += ",IntValor2 as AcumPrima" & vbCrLf
                StrSql += ",IntValor3 as AcumVacaciones" & vbCrLf
                StrSql += ",IntValor4 as AcumSalud" & vbCrLf
                StrSql += ",IntValor5 as AcumRF" & vbCrLf
                StrSql += ",IntValor6 as VacLiq" & vbCrLf
                StrSql += ",IntValor7 as AcumPension" & vbCrLf
                StrSql += ",IntValor8 as AcumRiesgos" & vbCrLf
                StrSql += ",IntValor9 as AcumCCF" & vbCrLf
                StrSql += ",IntValor10 as AcumParafiscales" & vbCrLf

                StrSql += "From QryAcumulados" & vbCrLf
                StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'" & vbCrLf
                'StrSql += "AND IntContrato =" & HgiTextContratoActual.Text & vbCrLf

                StrSql += "ORDER BY IntAno desc,IntMes desc"
                DgrAcumulados.DataSource = Nothing
                DgrAcumulados.DataSource = CmdAcumulados.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                DgrAcumulados.GridView1.Columns("Codigo").Visible = False
                DgrAcumulados.Formatogrid(False)
                DgrAcumulados.AltoAnchoGrid(630, 630, 7)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Private Sub GetPagos()
        Dim StrSql As String
        Try
            If HgiText1.Text <> "" Then
                If Not HgiTextContratoActual.Text <> "" Then
                    HgiTextContratoActual.Text = "0"
                End If
                StrSql = "SELECT" & vbCrLf
                StrSql += "StrEmpleado as Codigo" & vbCrLf
                StrSql += ",IntContrato as Contrato" & vbCrLf
                StrSql += ",IntAno as Año" & vbCrLf
                StrSql += ",IntPeriodo as Periodo" & vbCrLf
                StrSql += ",IntValorPagos as Devengados" & vbCrLf
                StrSql += ",IntValorDeducciones as Deducciones" & vbCrLf
                StrSql += ",IntValorNetos as Neto" & vbCrLf
                StrSql += "From TblNetos" & vbCrLf
                StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'" & vbCrLf
                'StrSql += "AND IntContrato =" & HgiTextContratoActual.Text & vbCrLf

                StrSql += "ORDER BY IntAno desc,IntPeriodo desc"
                DgrPagos.DataSource = Nothing
                DgrPagos.DataSource = CmdPagos.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                DgrPagos.GridView1.Columns("Codigo").Visible = False
                DgrPagos.Formatogrid(False)
                DgrPagos.AltoAnchoGrid(630, 630, 7)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    ''' <summary>
    ''' Carga las vacaciones de cada empleado
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetVacaciones()
        Dim Strsql As String
        Try
            If HgiText1.Text <> "" Then
                Strsql = "SELECT" & vbCrLf
                Strsql += "StrEmpleado as Codigo" & vbCrLf
                Strsql += ",InTPeriodo as Periodo" & vbCrLf
                Strsql += ",DatFechaInicial as FechaInicial" & vbCrLf
                Strsql += ",DatFechaFinal as FechaFinal" & vbCrLf
                Strsql += ",IntDiasCausados as DiasCausados" & vbCrLf
                Strsql += ",IntDiasPendientes as DiasPendientes" & vbCrLf
                'Strsql += "IntValor as Valor," & vbCrLf
                'Strsql += "IntBase as Base" & vbCrLf
                Strsql += "From TblVacaciones" & vbCrLf
                Strsql += "WHERE StrEmpleado ='" & HgiText1.Text & "'"
                HgiGridVacaciones.DataSource = Nothing
                HgiGridVacaciones.DataSource = CMDVacaciones.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                CMDVacaciones.ds.Tables("TB1").Columns("Codigo").DefaultValue = HgiText1.Text
                HgiGridVacaciones.GridView1.Columns("Codigo").Visible = False
                HgiGridVacaciones.Formatogrid(False)
                HgiGridVacaciones.AltoAnchoGrid(630, 630, 5)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Public Sub Guardar()
        Dim Codigo As String = ""
        ActualizaNombre()

        Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)


        If Cl_VariablesGlobales.ValidaCampos Then
            If ValidaDatos() Then
                Try
                    HgiNavegar1.Guardar(False)
                Catch ex As Exception

                End Try
                Try
                    CreaImagen()
                Catch ex As Exception

                End Try
                Try
                    CmdContratos.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdSalarios.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CMDVacaciones.GrabarGrid() 'Guarda Vacaciones
                Catch ex As Exception

                End Try
                Try
                    CmdDotacion.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    CmdAnotacionesUGPP.GrabarGrid()
                Catch ex As Exception

                End Try
                Try
                    HgiNavegar1.Guardar()
                Catch ex As Exception

                End Try



                'Codigo = HgiText1.Text
                'HgiNavegar1.QuitarFiltro()
                'HgiNavegar1.strfiltro = "Contains([Codigo], '" & Codigo & "')"
                'HgiNavegar1.Buscar1(False)



                MostrarDatos()
            End If
        Else
            Cl_FuncionesForms.MensajeCritico("Hay Campos que no cumplen los criterios")
        End If

    End Sub
    Public Sub Posicionar()

        MostrarDatos()




    End Sub

    Public Sub Editar()
        '  HgiCMTipoCuenta.Properties.Columns(0).Visible = False
        ' HgiCMTipoCuenta.Properties.Columns(2).Visible = False
        HgiNavegar1.Editar()
    End Sub
    Public Sub Nuevo()
        Try


            'HgiCMTipoCuenta.Properties.Columns(0).Visible = False
            'HgiCMTipoCuenta.Properties.Columns(2).Visible = False
            DgrContratos.DataSource = Nothing
            'GetContratos()
            DgrAcumulados.DataSource = Nothing
            HgiGridVacaciones.DataSource = Nothing
            DgrSalarios.DataSource = Nothing
            DgrPagos.DataSource = Nothing
            'RGEstado.EditValue = 1
            HgiNavegar1.Nuevo()
        Catch ex As Exception

        End Try
    End Sub


    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        'If Cl_Funciones.ValidaRegistro("TblEmpleados", "StrIdEmpleado", HgiText1.Text, "0", False) Then
        If HgiNavegar1.Operacion <> HgiNavegar.Accion.Nuevo And HgiNavegar1.Operacion <> HgiNavegar.Accion.Editar Then



            GetAcumulados()
            GetPagos()
            GetVacaciones()
            GetContratos()
            GetSalarios()
            GetDotacion()
            GetAnotacionesUGPP()
        End If


    End Sub
#End Region

    Private Sub DgrContratos_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrContratos.CambiaColumna
        Dim Contrato As Integer = 0
        Try
            With DgrContratos.GridView1
                Dim Campo As String = e.PrevFocusedColumn.FieldName

                Select Case Campo
                    Case "Salario"
                        Dim ValorSalario As Double = CDbl(.GetRowCellValue(.FocusedRowHandle, "Salario"))
                        Dim SalarioActual As Double = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(HgiText1.Text, CByte(.GetRowCellValue(.FocusedRowHandle, "Contrato")), "IntSalarioActual")
                        If ValorSalario <> SalarioActual Then
                            Cl_FuncionesBD.InsertaSalario(HgiText1.Text, ValorSalario, CInt(.GetRowCellValue(.FocusedRowHandle, "Contrato")))
                        End If
                End Select
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MostrarDatos()
        Dim Tabx As DevExpress.XtraTab.XtraTabPage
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
		GetImagenesEncabezado()
        GetAcumulados()
        GetPagos()
        GetVacaciones()
        GetContratos()
        GetSalarios()
        GetDotacion()
        GetAnotacionesUGPP()
    End Sub
    Private Sub PonerDefaults()
        Try
            With CMD
                .ds.Tables(0).Columns("CiudadDoc").DefaultValue = TblCiudadDoc.TxtClave.Text
                .ds.Tables(0).Columns("CiudadNac").DefaultValue = TblCiudadNac.TxtClave.Text
                .ds.Tables(0).Columns("CiudadDir").DefaultValue = TblCiudadDir.TxtClave.Text
                .ds.Tables(0).Columns("Sucursal").DefaultValue = TblSucursal.TxtClave.Text
                .ds.Tables(0).Columns("CCosto").DefaultValue = TblCcosto.TxtClave.Text
                .ds.Tables(0).Columns("SubCCosto").DefaultValue = TblSubCCosto.TxtClave.Text
				.ds.Tables(0).Columns("EntidadFin").DefaultValue = TblEntidadF.TxtClave.Text
				.ds.Tables(0).Columns("CiudadBanco").DefaultValue = TblEntidadF.TxtClave.Text
                .ds.Tables(0).Columns("Cargo").DefaultValue = TblCargo.TxtClave.Text
                .ds.Tables(0).Columns("Regimen").DefaultValue = TblRegimen.TxtClave.Text
                .ds.Tables(0).Columns("Turno").DefaultValue = TblTurno.TxtClave.Text
                .ds.Tables(0).Columns("FormaPago").DefaultValue = TblFormaPago.TxtClave.Text
                .ds.Tables(0).Columns("FondoPensiones").DefaultValue = TblFondoPension.TxtClave.Text
                .ds.Tables(0).Columns("FondoCesantias").DefaultValue = TblFondoCesantias.TxtClave.Text
                .ds.Tables(0).Columns("FondoSalud").DefaultValue = TblEPS.TxtClave.Text
                .ds.Tables(0).Columns("ASF").DefaultValue = TblCCF.TxtClave.Text
                .ds.Tables(0).Columns("TarifaArp").DefaultValue = TblTarifaARP.TxtClave.Text

            End With


        Catch ex As Exception
        End Try
    End Sub





    Private Function ValidaDatos() As Boolean
        Dim Msg As String = ""

        'If TxtDV1.Text <> CStr(Cl_FuncionesTexto.Dv(HgiText1.Text)) Then
        '    Tab.SelectedTabPage = Me.TabGeneral
        '    TxtDV.Focus()
        '    Msg = "Digito de Verificación no Valido"
        '    Cl_FuncionesForms.MensajeCritico(Msg)
        '    Return False
        'End If


        Return True





    End Function
	''' <summary>
	''' Carga la imagen asociadas al area
	''' </summary>
	''' <remarks></remarks>
	Private Sub GetImagenesEncabezado()
		Dim Sql As String = ""
		CmdImgEncabezado = New Cl_EjecutarSQL()
		Try

			If HgiText1.Text <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(HgiText1.Text, 0, "TblEmpleados", 1)

				dtImagen = CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				If dtImagen.Rows.Count > 0 Then
					If dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
						HgiFoto.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(dtImagen.Rows(0)("Imagen"), Byte()))
					Else
						HgiFoto.PicFoto.Image = Nothing
					End If
				Else
					HgiFoto.PicFoto.Image = Nothing
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub
	''' <summary>
	''' Graba la imagen asociadas al area.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CreaImagen()

		If dtImagen.Rows.Count = 0 Then
			Dim drG As DataRow = dtImagen.NewRow
			' Le Asignamos un valor a la columna
			drG.Item("Empresa") = Cl_VariablesGlobales.EmpresaActual
			drG.Item("Tabla") = "TblEmpleados"
			drG.Item("CodigoProducto") = HgiText1.Text
			drG.Item("Descripcion") = "Encabezado"
			drG.Item("Orden") = 0
			drG.Item("Archivo") = ""
			drG.Item("Imagen") = Cl_FuncionesBD.Imagen_Bytes(HgiFoto.PicFoto.Image)
            drG.Item("FechaAct") = Date.Now
			' Añadimos la fila al objeto DataTable
			dtImagen.Rows.Add(drG)
		Else
            dtImagen.Rows(0)("Imagen") = Cl_FuncionesBD.Imagen_Bytes(HgiFoto.PicFoto.Image)
            dtImagen.Rows(0)("FechaAct") = Date.Now
		End If
        If HgiFoto.PicFoto.Image IsNot Nothing Or HgiFoto.EliminarImagen = True Then
            CmdImgEncabezado.GrabarGrid()
            HgiFoto.EliminarImagen = False
        End If


	End Sub


    Private Sub HgiText1_TeclaEnter(Sender As Object) Handles HgiText1.TeclaEnter
        GetContratos()
    End Sub

    Private Sub ChkIdentificacionAlterna_CheckedChanged(sender As Object, e As EventArgs) Handles ChkIdentificacionAlterna.CheckedChanged
        Try
            If ChkIdentificacionAlterna.Checked Then
                Label46.Visible = True
                Label47.Visible = True
                Label48.Visible = True
                Label45.Visible = True
                CboTipoIdBanco.Visible = True
                CboTipoIdSS.Visible = True
                TxtIdentificacionBanco.Visible = True
                TxtIdentificacionSS.Visible = True
            Else
                Label46.Visible = False
                Label47.Visible = False
                Label48.Visible = False
                Label45.Visible = False
                CboTipoIdBanco.Visible = False
                CboTipoIdSS.Visible = False
                TxtIdentificacionBanco.Visible = False
                TxtIdentificacionSS.Visible = False
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
