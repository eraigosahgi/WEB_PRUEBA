Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmITesoreria
	Private CtrlForma As Ctrl_ITesoreria
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_ITesoreria(Me)
        'Informe.CboInforme.Properties.Items.Add("Pagos")
        Cl_Versiones.PermisosInforme("10415", Informe)
        'Informe.CboInforme.Properties.Items.Add("Bancos")
        'Informe.CboInforme.Properties.Items.Add("Pagos Banco")
        GrupoReporte.frm = Me



    End Sub



    Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        FechaCorte.EditValue = Now.Date
        Intervalo.OptIntervalo.EditValue = "Periodo"


    End Sub


    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        'Intervalo.Visible = False
        GrFecha.Visible = False
        RgrTipoCartera.Visible = True
		ChkFiltro1.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Pagos"
                'MostraFiltro1(True, 1)
                Intervalo.Visible = True
                RgrTipoCartera.Visible = False
            Case "Bancos"
            Case "Pagos Banco"
                MostraFiltro1(True, 0)
                RgrTipoCartera.Visible = False
            Case Else
                Cl_FuncionesForms.NoInforme()
        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
            
			Case "Bancos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Banco"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Detalle"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Pagos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Tercero"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Pago"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Pagos Banco"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "TrPago"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Pago"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
            Case Else
                Cl_FuncionesForms.NoInforme()


        End Select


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
            
            
            Case "Bancos"
                Select Case Pnivel.CboNivel.Text
                    Case "Banco"
                        Pnivel.Combo.Tabla = "TblBancos"
                        Pnivel.Combo.LblNombre.Text = "TblForPagos.StrBanco"
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblForPagos.IntRecibo"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""

                    Case Else


                End Select
            Case "Pagos"
                Select Case Pnivel.CboNivel.Text
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTransaccion"
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "TrPago"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTipoRecibo"
                    Case "Pago"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntRecibo"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "TerceroDet"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosDet.StrIdTercero"
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        'Pnivel.Combo.LblNombre.Text = "TblTerceros.StrVendedor"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrDVendedor"
                    Case "Grupo"
                        Pnivel.Combo.Tabla = "TblGrupos"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrGrupo"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrSucursal"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTipos"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota"
                    Case "Cuota"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Concepto"
                        Pnivel.Combo.Tabla = "TblConceptosPago"
                        Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrConcepto"
                    Case Else


                End Select

            Case "Pagos Banco"
                Select Case Pnivel.CboNivel.Text
                    Case "TrPago"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntTipoRecibo"
                    Case "Pago"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntRecibo"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"

                    Case "Banco"
                        Pnivel.Combo.Tabla = "TblBancos"
                        Pnivel.Combo.LblNombre.Text = "TblBancos.StrIdBanco"
                    Case "FPago"
                        Pnivel.Combo.Tabla = "TblFormasdepago"
                        Pnivel.Combo.LblNombre.Text = "TblFormasdepago.IntIdFormaPago"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblForPagos.StrDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblForPagos.StrDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.DatFecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
                    Case "Caja"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntCaja"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""
                    Case Else


                End Select

            Case Else
                Cl_FuncionesForms.NoInforme()

        End Select


    End Sub


    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub
    Private Sub MostraFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo

            Case 0
                ChkFiltro1.Text = "Mostrar Pie"
            
        End Select
        ChkFiltro1.Visible = Pmostrar
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Pagos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("")
					HabilitaCampos()
				End If
			Case "Bancos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104151")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104151")
					HabilitaCampos()
				End If
			Case "Pagos Banco"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104152")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104152")
					HabilitaCampos()
				End If
			Case Else
                Cl_FuncionesForms.NoInforme()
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
	End Sub
End Class