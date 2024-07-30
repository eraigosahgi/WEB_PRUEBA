Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmICartera
	Private CtrlForma As Ctrl_ICartera
	Public Permisos As CL_Permisos = New CL_Permisos()

    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_ICartera(Me)
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.PermisosInforme("10412", Informe)
            Case 4
                Cl_Versiones.PermisosInforme("40412", Informe)
            Case Else
		End Select

        GrupoReporte.frm = Me
    End Sub

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        'Intervalo.OptIntervalo.Properties.Items(0).Enabled = False
        Intervalo.DesactivarIntervalos()
        'Intervalo.OptIntervalo.Properties.Items(0).Enabled = False


        'Intervalo.OptIntervalo.EditValue = "Fecha"


    End Sub
    Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.F11 Then

        End If
    End Sub
    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        'Intervalo.Enabled = False
        'Intervalo.Visible = False
        LblDias.Visible = False
        SpnDiasI.Visible = False
        SpnDiasF.Visible = False
        ChkFiltro1.Visible = False
        ChkFiltro2.Visible = False
        ChkFiltro3.Visible = False
        ChkFiltro4.Visible = False
        LblColumna1.Visible = False
        CboColumna1.Visible = False
        ChkDetallePagos.Visible = False

        'GrupoReporte.VItems1 = 7
        Me.RgrTipoCartera.Visible = True

        'Valida los permisos del informe seleccionado.
        ValidaPermisos()


        Select Case Informe.CboInforme.Text
            Case "Acta Reembolso"
                RgrTipoCartera.Visible = False
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Hide
                HgiImprimir.ActAsDropDown = False

            Case "Cartera x Edades", "Cartera x Tipo", "Movimiento"
                'GrFecha1.Visible = True
                MostrarFiltro1(True, 0)
                MostrarFiltro2(True, 0)
                MostrarFiltro3(True, 0)
                MostrarFiltro4(True, 0)
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Hide
                HgiImprimir.ActAsDropDown = False
                LblColumna1.Visible = True
                With CboColumna1
                    .Visible = True
                    .Properties.Items.Clear()
                    .Properties.Items.Add("Valor")
                    .Properties.Items.Add("Doc Ref")
                End With

                LblDias.Visible = True
                SpnDiasI.Visible = True
                SpnDiasF.Visible = True

                If Informe.CboInforme.Text = "Cartera x Edades" Then
                    ChkDetallePagos.Visible = True
                End If
                'GrupoReporte.VItems1 = 5
            Case "Extracto"
                'GrFecha1.Visible = True
                MostrarFiltro1(True, 0)
                MostrarFiltro2(True, 0)
                MostrarFiltro3(True, 0)
                MostrarFiltro4(True, 0)
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Default
                HgiImprimir.ActAsDropDown = True
                LblColumna1.Visible = True
                With CboColumna1
                    .Visible = True
                    .Properties.Items.Clear()
                    .Properties.Items.Add("Valor")
                    .Properties.Items.Add("Doc Ref")
                End With

                LblDias.Visible = True
                SpnDiasI.Visible = True
                SpnDiasF.Visible = True

            Case "Pagos", "Pagos Combinados", "Pago Documento"

                MostrarFiltro1(True, 2)
                RgrTipoCartera.Visible = False
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Hide
                HgiImprimir.ActAsDropDown = False
                'GrupoReporte.VItems1 = 5
            Case "PagosDet"
                RgrTipoCartera.Visible = False
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Hide
                HgiImprimir.ActAsDropDown = False
                MostrarFiltro1(True, 1)
            Case Else
                Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)
        End Select

        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Try


            Informe.Titulo.Text = Pinforme
            Intervalo.DesactivarIntervalos()
            lblNumActa.Visible = False
            TxtNumActa.Visible = False

            Select Case Pinforme
                Case "Acta Reembolso"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = Cl_VariablesGlobales.DocParametro1
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        ChkFiltro2.Checked = False
                        lblNumActa.Visible = True
                        TxtNumActa.Visible = True
                    End If
                    Intervalo.ActivarIntervalo(2)
                    Intervalo.ActivarIntervalo(1)
                    Intervalo.ActivarIntervalo(0)

                Case "Movimiento"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Tercero"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Documento"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        CboColumna1.Text = "Doc Ref"
                        ChkFiltro2.Checked = True
                    End If
                    Intervalo.ActivarIntervalo(0)
                Case "Cartera x Edades"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Tercero"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Documento"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        CboColumna1.Text = "Doc Ref"
                    End If
                    Intervalo.ActivarIntervalo(0)
                    Intervalo.ActivarIntervalo(1)
                    Intervalo.ActivarIntervalo(2)

                Case "Cartera x Tipo"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Grupo"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                    End If
                    Intervalo.ActivarIntervalo(2)

                Case "Extracto"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "TerceroD"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Sp = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Documento"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                    End If
                    Intervalo.ActivarIntervalo(0)
                    Intervalo.ActivarIntervalo(1)
                    Intervalo.ActivarIntervalo(2)

                Case "Pagos", "PagosDet", "Pago Documento"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Tercero"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Pago"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                    End If
                    Intervalo.ActivarIntervalo(1)
                    Intervalo.ActivarIntervalo(2)
                    Intervalo.ActivarIntervalo(0)

                Case "Pagos Combinados"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Tercero"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Pago"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                    End If
                    Intervalo.ActivarIntervalo(1)
                    Intervalo.ActivarIntervalo(2)
                    Intervalo.ActivarIntervalo(0)


                Case Else
                    Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)


            End Select
        Catch ex As Exception

        End Try

    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Pnivel.Combo.TxtClave.Text = "*"
        Pnivel.Combo.CboDatos.Visible = True
        Pnivel.Combo.Tabla = ""
        Pnivel.Combo.LblNombre.Text = ""
        Pnivel.CboOrdenC.Properties.Items.Clear()
        Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
        Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")

        Select Case Me.Informe.CboInforme.Text
            Case "Acta Reembolso"
                Select Case Pnivel.CboNivel.Text
                    Case Cl_VariablesGlobales.DocParametro1
                        Pnivel.Combo.Tabla = "TblDocParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo"
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select

            Case "Cartera x Edades", "Cartera x Tipo", "Extracto", "Movimiento"
                Pnivel.CboOrdenC.Properties.Items.Add("Saldo")
                Pnivel.CboOrdenC.Properties.Items.Add("Edad")
                Select Case Pnivel.CboNivel.Text
                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto"
                    Case "Ciudad"
                        Pnivel.Combo.Tabla = "TblCiudades"
                        Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
                    Case "CiudadDep"
                        Pnivel.Combo.Tabla = "TblCiudades"
                        Pnivel.Combo.LblNombre.Text = "TblCiudadesDep.StrIdCiudad"
                    Case "Clase"
                        Pnivel.Combo.Tabla = "TblClases"
                        Pnivel.Combo.LblNombre.Text = "TblClases.StrIdClase"
                    Case "Cuota"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblCartera.IntCuota"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Dependencia", "DependenciaD"
                        Pnivel.Combo.Tabla = "TblDependencias"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado"

                    Case "Documento", "DocumentoP"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblCartera.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "DocRef"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Estado"
                        Pnivel.Combo.Tabla = "TblEstados"
                        Pnivel.Combo.LblNombre.Text = "TblEstados.IntIdEstado"
                    Case "Grupo"
                        Pnivel.Combo.Tabla = "TblGrupos"
                        Pnivel.Combo.LblNombre.Text = "TblCartera.StrGrupo"
                    Case "Gestion"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentosGestion.StrDetalle"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"
                    Case "Moneda"
                        Pnivel.Combo.Tabla = "TblMonedas"
                        Pnivel.Combo.LblNombre.Text = "TblMonedas.StrIdMoneda"
                    Case "Pago"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
                    Case "Referencia1"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia1"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Referencia2"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia2"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Referencia3"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia3"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Sector"
                        Pnivel.Combo.Tabla = "TblSectores"
                        Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal"
                    Case "SubCCosto"
                        Pnivel.Combo.Tabla = "TblSubCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto"
                    Case "Tercero", "TerceroD"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero"
                    Case "TerceroAux"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTipos"
                        Pnivel.Combo.LblNombre.Text = "TblCartera.IntCuota"
                    Case "TipoCartera"
                        Pnivel.Combo.Tabla = "TblTiposCartera"
                        Pnivel.Combo.LblNombre.Text = "TblTiposCartera.StrIdTipoCartera"
                    Case "TipoTercero"
                        Pnivel.Combo.Tabla = "TblTiposTercero"
                        Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblCartera.IntTransaccion"
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                    Case "Zona"
                        Pnivel.Combo.Tabla = "TblZonas"
                        Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona"
                    Case "ZonaDep"
                        Pnivel.Combo.Tabla = "TblZonas"
                        Pnivel.Combo.LblNombre.Text = "TblZonasDep.StrIdZona"
                    Case Cl_VariablesGlobales.TerParametro1
                        Pnivel.Combo.Tabla = "TblTerParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro2
                        Pnivel.Combo.Tabla = "TblTerParametro2"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro3
                        Pnivel.Combo.Tabla = "TblTerParametro3"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro3.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro4
                        Pnivel.Combo.Tabla = "TblTerParametro4"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro4.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro5
                        Pnivel.Combo.Tabla = "TblTerParametro5"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro5.StrIdParametro"
                    Case Cl_VariablesGlobales.DocParametro1
                        Pnivel.Combo.Tabla = "TblDocParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo"
                   

                    Case ""

                    Case Else

                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)

                End Select
            Case "Pagos", "PagosDet", "Pago Documento"
                Pnivel.CboOrdenC.Properties.Items.Add("Total")
                Pnivel.CboOrdenC.Properties.Items.Add("Fecha")
                Select Case Pnivel.CboNivel.Text
                    Case "Ciudad"
                        Pnivel.Combo.Tabla = "TblCiudades"
                        Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"

                    Case "Concepto"
                        Pnivel.Combo.Tabla = "TblConceptosPago"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrConcepto"

                    Case "Cuota"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Dependencia"
                        Pnivel.Combo.Tabla = "TblDependencias"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado"

                    Case "DependenciaP"
                        Pnivel.Combo.Tabla = "TblDependencias"
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntVinculado"


                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "DocRef"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef"
                        Pnivel.Combo.CboDatos.Visible = False


                    Case "DocRefPago"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocRef"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        'Pnivel.Combo.LblNombre.Text = "TblDocPagos.DatFecha"
                        Pnivel.Combo.LblNombre.Text = "cast(left(TblDocPagos.DatFecha,11) as datetime)"
                    Case "Fecha Pago"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "cast(left(TblDocPagos.DatFechaPago,11) as datetime)"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Grupo"
                        Pnivel.Combo.Tabla = "TblGrupos"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrGrupo"
                    Case "Imprimir"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.Impresiones"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"
                    Case "Pago"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntRecibo"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Recaudador"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblRecaudador.StrIdVendedor"

                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"

                    Case "Sector"
                        Pnivel.Combo.Tabla = "TblSectores"
                        Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"

                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal"

                    Case "Tercero", "TerceroD"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero"

                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "TerceroDet"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosDet.StrIdTercero"
                    Case "TerceroAux"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTipos"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota"

                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTransaccion"

                    Case "TrPago"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTipoRecibo"

                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.StrUsuarioGra"

                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                    Case "VendedorTer"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedoresTer.StrIdVendedor"
                    Case "VendedorTerDet"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedoresTerDet.StrIdVendedor"

                    Case Cl_VariablesGlobales.TerParametro1
                        Pnivel.Combo.Tabla = "TblTerParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"

                    Case Cl_VariablesGlobales.DocParametro1
                        Pnivel.Combo.Tabla = "TblDocParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo"

                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)



                End Select
            Case "Pagos Combinados"
                Select Case Pnivel.CboNivel.Text
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "QryPagos.Transaccion"
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "QryPagos.Documento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "TrPago"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "QryPagos.TrPago"
                    Case "Pago", "PagoTer"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "QryPagos.DocPago"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        'Pnivel.Combo.LblNombre.Text = "TblDocPagos.DatFecha"
                        Pnivel.Combo.LblNombre.Text = "cast(left(TblDocPagos.DatFecha,11) as datetime)"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "FPago"
                        Pnivel.Combo.Tabla = "TblFormasdepago"
                        Pnivel.Combo.LblNombre.Text = "QryPagos.ForPago"
                    Case "Banco"
                        Pnivel.Combo.Tabla = "TblBancos"
                        Pnivel.Combo.LblNombre.Text = "QryPagos.Banco"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)



                End Select

            Case Else
                Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)

        End Select


    End Sub


    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro1.Visible = False
        Select Case PTipo
            Case 0
                ChkFiltro1.Text = "Solo Fecha"
            Case 1
                ChkFiltro1.Text = "Agrupa Documento"
            Case 2
                ChkFiltro1.Text = "Solo Anulados"
        End Select
        ChkFiltro1.Visible = Pmostrar
    End Sub
    Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro2.Visible = False
        Select Case PTipo
            Case 0
                ChkFiltro2.Text = "Saldos en Cero"

        End Select
        ChkFiltro2.Visible = Pmostrar
    End Sub
    Private Sub MostrarFiltro3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro3.Visible = False
        Select Case PTipo
            Case 0
                ChkFiltro3.Text = "Sobre Cupo"

        End Select
        ChkFiltro3.Visible = Pmostrar
    End Sub
    Private Sub MostrarFiltro4(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro4.Visible = False
        Select Case PTipo
            Case 0
                ChkFiltro4.Text = "Nombre Ccial"


        End Select
        ChkFiltro4.Visible = Pmostrar
    End Sub


    Private Sub FechaCorte_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub GrupoReporte_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    ''' <summary>
    ''' Valida los permisos del informe seleccionado.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ValidaPermisos()
        Select Case Informe.CboInforme.Text

            Case "Acta Reembolso"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104128")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104128")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case "Cartera x Edades"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104121")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104121")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404121")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404121")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select


            Case "Cartera x Tipo"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104122")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104122")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404122")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404122")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case "Extracto"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104123")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104123")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404123")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404123")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case "Movimiento"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104127")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104127")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404127")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404127")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case "Pagos"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104124")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104124")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404124")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404124")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case "Pago Documento"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104129")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104129")
                            HabilitaCampos()
                        End If

                End Select
            Case "Pagos Combinados"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104126")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104126")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404126")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404126")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case "PagosDet"

                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104125")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104125")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404125")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404125")
                            HabilitaCampos()
                        End If
                    Case Else
                End Select

            Case Else
        End Select
    End Sub
    ''' <summary>
    ''' Habilita los campos del formulario segun los permisos.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub HabilitaCampos()

        If CBool(Permisos.Editar.Tag) = False Then
            GrupoReporte.Enabled = False
            GroupBox1.Enabled = False
        Else
            GrupoReporte.Enabled = True
            GroupBox1.Enabled = True
        End If

        If CBool(Permisos.Consultar.Tag) = False Then
            Intervalo.Enabled = False
        Else
            Intervalo.Enabled = True
        End If
    End Sub

    Private Sub HgiImprimir_Click(sender As Object, e As EventArgs) Handles HgiImprimir.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub

    Private Sub HgiImprimir_SelOpcion(IdOpcion As Integer) Handles HgiImprimir.SelOpcion
        Select Case IdOpcion
            Case 1
                CtrlForma.GenerarInformeLote(2, False, False)
            Case 2
                CtrlForma.GenerarInformeLote(3, False, False)
        End Select
    End Sub
End Class