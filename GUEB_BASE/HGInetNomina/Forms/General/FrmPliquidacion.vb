Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmPLiquidacion
    Inherits DevExpress.XtraEditors.XtraForm
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Private CtrlForma As Ctrl_FrmPLiquidacion
    Dim GintProcesos As Integer
    Dim GintProceso As Integer
    Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
    Public Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_FrmPLiquidacion(Me)
        TblBanco.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla(TblBanco.Tabla)
        TblFormaPago.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla(TblFormaPago.Tabla)
    End Sub



    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        CmdEliminar.Enabled = False
        ControlesActivar(0).pcontrol = CmdEliminar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Eliminar

        CmdGeneraNetos.Enabled = False
        ControlesActivar(1).pcontrol = CmdGeneraNetos
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Editar
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 3
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "3031")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "3031")

        End Select
        If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
            ChkLiquidaPrestamos.Visible = True
        Else
            ChkLiquidaPrestamos.Visible = False
        End If


    End Sub






    Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar.Click
        If Cl_FuncionesBD.ValidarConceptosNOmCtaCorriente() = False Then
            Cl_FuncionesForms.MensajeCritico("Proceso Cancelado")
            Exit Sub
        End If

        LiquidaNomina()
    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click

        Try

            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
                Exit Sub
            End If
            If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar La liquidación del periodo", False) = DialogResult.No Then
                Exit Sub
            End If
            Cl_Funciones.IniciarBarrarProgreso("...Eliminando la Liquidación...", True, False)

            Dim PBorrar As New Cl_FuncionesLiquidar(Me)
            If PBorrar.BorraLiquidacion(XmSucursal, XmCCosto, TblSubCCosto, TblEmpleados) Then
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeSatisfactorio("Liquidación Eliminada")
            Else
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeAdvertencia("Liquidación No Eliminada")
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Private Sub LiquidaNomina()
        GintProceso = 0
        GintProcesos = 50
        Dim PbytFormaPago As Byte
        Dim PintConsecutivo As Short
        Dim Pliquidar As New Cl_FuncionesLiquidar(Me)
        Dim Procesa As Boolean = True
        Dim DtContratos As DataTable = New DataTable()
        Dim i As Integer = 0
        Dim Empleados As String = ""
        Try




            PbytFormaPago = CByte(TblFormaPago.TxtClave.Text)
            Try
                PintConsecutivo = CShort(TxtConsecutivo.Text)
            Catch ex As Exception
                PintConsecutivo = 0
            End Try

            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
                Exit Sub
            End If

            Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Liquidando Nomina del Periodo ... "

            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

            'Cl_Funciones.IniciarBarrarProgreso(" ... Liquidando Nomina del Periodo ... ", True, False)
            Dim PDatFechaI As Date
            Dim PDatFechaF As Date
            Dim PAno As Integer
            Dim Pmes As Integer


            Cl_VariablesGlobalesNomina.GStrConceptoBasico = Cl_FuncionesBD.GetEmpresaCampoString("StrChorasOd")
           
            If Cl_FuncionesBD.ValidaConceptoNom(Cl_VariablesGlobalesNomina.GStrConceptoBasico) = False Then
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Concepto de Salario Básico Invalido")
                Procesa = False
            End If

            Cl_VariablesGlobalesNomina.GIntDiasCalendario = CShort(Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "intDias"))
            Cl_VariablesGlobalesNomina.gIntMes = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntMes")



            PAno = Cl_VariablesGlobales.AgnoActual
            Pmes = Cl_VariablesGlobalesNomina.gIntMes
            Pmes = CShort(Pmes - 1)
            If Pmes = 0 Then
                PAno = PAno - 1
                Pmes = 12
            End If

            PDatFechaI = CDate(PAno & "-" & Pmes & "-01")
            PDatFechaF = CDate(PAno & "-" & Pmes & "-" & Cl_FuncionesFecha.DiasMes(Pmes))
            If Procesa Then
                Dim FechaIni As Date = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
                Dim FechaFin As Date = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")

                ' se cambia pxdias 
                Call Ctrl_GeneralNomina.LeerAcumulados(TblEmpleados, 0, False, 0, 1, PDatFechaI, PDatFechaF, True, 0)
				Pliquidar.liquidar(TblBanco.TxtClave.Text, ChkTodos.Checked, PbytFormaPago, PintConsecutivo, XmSucursal, XmCCosto, TblSubCCosto, TblEmpleados, 1, ChkLiquidaPrestamos.Checked)


				Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
            Else

                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Proceso Cancelado")


            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try
    End Sub
    Private Sub CmdGeneraNetos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGeneraNetos.Click
        Dim Pliquidar As New Cl_FuncionesLiquidar(Me)
        Dim PbytFormaPago As Byte

        Try
            Cl_Funciones.IniciarBarrarProgreso("...Generando Netos...", True, False)
            PbytFormaPago = CByte(TblFormaPago.TxtClave.Text)
            Pliquidar.CreaNetos(TblBanco.TxtClave.Text, ChkTodos.Checked, PbytFormaPago, XmSucursal, XmCCosto, TblSubCCosto, TblEmpleados, False)
            Pliquidar.GetRiesgoAFP(XmSucursal, XmCCosto, TblSubCCosto, TblEmpleados)
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Se generaron los Netos Correctamente.")
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try
    End Sub


End Class