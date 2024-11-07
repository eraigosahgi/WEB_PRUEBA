Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetFormularios
Imports System.Threading
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports System.IO
Imports HGIFe


Public Class FrmPCesantias
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Semestre As Byte
    Dim BytCesantiasAuxTte As Byte

    Public Reporte As DevExpress.XtraReports.UI.XtraReport
    Public ReporteW As DevExpress.XtraReports.UI.XtraReport
    Public XDestino As Integer
    Public SeparaDoc As Boolean
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread



    Public Sub New()
        InitializeComponent()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        DatFechaCorte.EditValue = Cl_VariablesGlobales.AgnoActual & "-12-30"
        DatFechaAI.EditValue = Cl_VariablesGlobales.AgnoActual & "-01-01"
        DatFechaAF.EditValue = Cl_VariablesGlobales.AgnoActual & "-12-30"
        Dim StrSql As String
        StrSql = "Select Intano From TblCalendarioNom"
        StrSql = StrSql & " Group by IntAno"
        Cl_Funciones.CargarCombo(CboAno, StrSql)
        CboAno.Text = CStr(Cl_VariablesGlobales.AgnoActual)
        'IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoCesantias")
        EstablecerFormato()





    End Sub




    Private Sub TxtMeses_TeclaEnter(ByVal Sender As Object) Handles TxtMeses.TeclaEnter
        CambiaFechaF()
    End Sub


    Private Sub DatFechaAI_TeclaEnter(ByVal Sender As Object) Handles DatFechaAI.TeclaEnter
        CambiaFechaF()
    End Sub


    Private Sub DatFechaAF_TeclaEnter(ByVal Sender As Object) Handles DatFechaAF.TeclaEnter
        CambiaMeses()
    End Sub
    Private Sub CambiaFechaF()
        DatFechaAF.EditValue = DateAdd(DateInterval.Month, CDbl(TxtMeses.Text), DatFechaAI.DateTime.Date)
        DatFechaAF.EditValue = DateAdd(DateInterval.Day, -1, DatFechaAF.DateTime.Date)

    End Sub
    Private Sub CambiaMeses()
        TxtMeses.Text = CStr(DateDiff(DateInterval.Month, DatFechaAI.DateTime.Date, DatFechaAF.DateTime.Date) + 1)
    End Sub

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub

    Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar.Click
        Liquidar()
    End Sub

    Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
        If Cargar(TblSucursal, TblCCosto, TblSubCCosto, TblEmpleado) = True Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If


    End Sub
    Private Function Cargar(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla) As Boolean
        Dim Msg As String
        Dim Strsql As String
        Dim ConceptoCes As String
        Dim StrCondicion As String
        ConceptoCes = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoIntCesantias")
        Cargar = False
        If Cl_FuncionesBD.ValidaConceptoNom(ConceptoCes) = False Then
            Cl_FuncionesForms.MensajeCritico("Concepto de Intereces a las Cesantias Invalido")
            Exit Function
        End If

        StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal")
        StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto")
        StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto")
        StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado")


        Msg = "Se Eliminaran las Novedades de Intereses de Cesantias ya Cargadas en el Periodo" & vbCrLf
        Msg += "Esta seguro de Realizar el Proceso?"
        'If MessageBox.Show(a, "HgiNet", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
        ' Exit Function
        'End If

        If MsgBox(Msg, vbYesNo) = vbYes Then
            Strsql = "Delete TblNovedadesp" & vbCrLf
            Strsql += "FRom TblNovedadesp" & vbCrLf
            Strsql += "Inner Join TblEmpleados On TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
            Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "and IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And StrConcepto = '" & ConceptoCes & "'" & vbCrLf
            Strsql += StrCondicion
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += ",StrEmpleado" & vbCrLf
            Strsql += ",IntContratoActual" & vbCrLf
            Strsql += ",'" & ConceptoCes & "'" & vbCrLf

            Strsql += ",IntDocumento" & vbCrLf
            'Strsql += "," & Now.Date & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",1" & vbCrLf
            Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
            Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
            Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
            Strsql += ",intDiasLab" & vbCrLf
            Strsql += ",intDiasLab" & vbCrLf
            'Strsql += ",(intIntereses - IntInteresesAnt) as Intereses " & vbCrLf
            Strsql += ",intIntereses" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += "FROM TblCesantiasAno " & vbCrLf
            Strsql += "Inner Join TblEmpleados On TblCesantiasAno.StrEmpleado = tblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno =" & CboAno.Text & vbCrLf
            Strsql += StrCondicion
            If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
                Cargar = True
            End If

        End If



    End Function
	Public Sub Liquidar(Optional ByVal Mensaje As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Dim TblEmpleado As New HgiComboTabla
		'TblEmpleado.TxtClave.Text = "*"

		'Ctrl_GeneralNomina.LeerAcumulados(TblEmpleado, 0, 0, 1, DatFechaAI.DateTime, DatFechaAF.DateTime, True, 1)
		'Cl_Funciones.IniciarBarrarProgreso("Calculando Cesantias", True, True)
		Cl_FuncionesBD.EmpleadosConPignoracion(TblEmpleado, TblSucursal, TblCCosto, TblSubCCosto, obj_variables_globales)
		Ctrl_GeneralNomina.LeerAcumulados(TblEmpleado, 0, False, 0, 1, DatFechaAI.DateTime, DatFechaAF.DateTime, True, 1, obj_variables_globales)
		Ctrl_GeneralNomina.Salario3Meses(obj_variables_globales.AgnoActual, Month(CDate(DatFechaCorte.EditValue)))
		liquidacionCesantias(TblSucursal, TblCCosto, TblSubCCosto, TblEmpleado)
		Cl_Funciones.PararBarraProgreso()
		If Mensaje = True Then
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
		End If






	End Sub

	Private Sub liquidacionCesantias(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim SubTransporte As Double
        Dim SalarioMinimo As Double
        Dim IntTasa As Double
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Lector1 As New DataTable
        Dim DatFechaUltimaLiq As Date
        Dim DiasInteres As Double

        Try

            Dim StrCondicion As String
            StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado")

            IntTasa = CDbl(TxtTasa.EditValue)
            SalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSalarioMinimo")
            SubTransporte = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSubTransporte")
            BytCesantiasAuxTte = Cl_FuncionesBD.GetEmpresaCampoByte("IntCesantiasAuxTte")

            Strsql = "DELETE TblCesantiasAno" & vbCrLf
            Strsql += "FROM TblCesantiasAno" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados on TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += StrCondicion & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = intdiasF"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "UPDATE TblAcumulado SET IntDiasF = 360" & vbCrLf
            Strsql += "Where intDiasF > 360" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            'Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = IntDiasF / 12"
            'Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            'Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = (cast(IntDiasF as decimal) / 360) * tblregimenLab.intdiascesantias" & vbCrLf
            Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = (cast(IntDiasF as Real) / 360) * tblregimenLab.intdiascesantias" & vbCrLf
            Strsql += "From TblAcumulado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblRegimenLab ON TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
            Strsql += "Where IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            If BytCesantiasAuxTte = 1 Then
                Strsql = "UPDATE TblAcumulado" & vbCrLf
                Strsql += "Set IntValor1 = IntValor1 + " & SubTransporte & vbCrLf
                Strsql += "From TblAcumulado" & vbCrLf
                Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
                Strsql += "Where IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And TblEmpleados.intpagatransporte = 1" & vbCrLf
                Strsql += "And intsalarioActual  < " & SalarioMinimo * 2 & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If

            Strsql = "INSERT INTO TblCesantiasAno ( IntEmpresa,IntAno,StrEmpleado, IntDocumento, IntSalario,IntDiasPag,IntDiasLab )" & vbCrLf
            Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += ",1 AS Expr1" & vbCrLf
            Strsql += ",TblAcumulado.IntValor1" & vbCrLf
            Strsql += ",TblAcumulado.IntDiasLaborados" & vbCrLf
            Strsql += ",TblAcumulado.IntDiasF" & vbCrLf
            Strsql += "From TblAcumulado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
            Strsql += "Where IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblEmpleados.IntEstado = 1" & vbCrLf


            Strsql += StrCondicion & vbCrLf
            Strsql += "And TblAcumulado.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf

            Strsql += "And TblAcumulado.IntDiasH> 0" & vbCrLf
            Strsql += "And TblEmpleadosContratos.StrTipoCotizante not in ('12','19')" & vbCrLf
            Strsql += "And TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
            Strsql += "Where IntCesantias = 1)" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "UPDATE TblCesantiasAno" & vbCrLf
            Strsql += "SET IntValor = Round((IntSalario / 30) * IntDiasPag,0)" & vbCrLf
            Strsql += "FROM TblCesantiasAno" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados on TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += StrCondicion & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



            Strsql = "UPDATE TblCesantiasAno" & vbCrLf
            Strsql += "SET IntIntereses = round(IntValor * IntDiasLab * " & IntTasa & " / 360,0)" & vbCrLf
            Strsql += ",IntPago = IntValor" & vbCrLf
            Strsql += "FROM TblCesantiasAno" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados on TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += StrCondicion & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            'Query que optiene los valores reales a pagar cuando se tiene anticipo de cesnatias
            Strsql = "SELECT TblCesantiasAno.StrEmpleado as Empleado" & vbCrLf
            Strsql += ",case when Sum(TblCesantiasAnt.intValor)<>0 then TblCesantiasAno.IntPago-Sum(TblCesantiasAnt.intValor) else TblCesantiasAno.IntPago end as Pago" & vbCrLf
            Strsql += ",Sum(TblCesantiasAnt.intValor) as Pagocesantias" & vbCrLf
            Strsql += ",Sum(TblCesantiasAnt.intIntereses) as Pagointereses" & vbCrLf
            Strsql += ",MAX(TblCesantiasAnt.DatFecha) as Fecha " & vbCrLf
            Strsql += "FROM TblCesantiasAno" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados on TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblCesantiasAnt On TblCesantiasAnt.IntEmpresa = TblCesantiasAno.IntEmpresa And TblCesantiasAnt.StrEmpleado = TblCesantiasAno.StrEmpleado And  TblCesantiasAnt.IntAno = TblCesantiasAno.IntAno" & vbCrLf
            Strsql += "WHERE TblCesantiasAno.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblCesantiasAno.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += " And TblCesantiasAnt.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
            Strsql += StrCondicion & vbCrLf
            Strsql += "GROUP BY TblCesantiasAno.StrEmpleado,TblCesantiasAno.IntPago,TblCesantiasAno.IntValor" & vbCrLf
            Lector = Cmd.SelectSql(Strsql)
            If Lector.Rows.Count > 0 Then
                Dim J As Integer
                J = 0
                For J = 0 To Lector.Rows.Count - 1
                    Dim Cesantias As String = CStr(Lector.Rows(J)("Pagocesantias"))
                    Dim Intereses As String = CStr(Lector.Rows(J)("Pagointereses"))
                    Dim Pago As String = CStr(Lector.Rows(J)("Pago"))
                    Dim Empleado As String = CStr(Lector.Rows(J)("Empleado"))
                    'se captura la fecha de la ultima liquidacion de anticipo para tenerr los dias sobre los cuales se debe liquidar los intereses
                    DatFechaUltimaLiq = CDate(Lector.Rows.Item(J).Item("Fecha"))
                    DiasInteres = (Cl_FuncionesFecha.MesesEntreFechas(DatFechaUltimaLiq, DatFechaCorte.DateTime, False) * 30)

                    Strsql = "UPDATE TblCesantiasAno" & vbCrLf
                    Strsql += "Set IntIntereses = round(" & Pago & " * " & DiasInteres & " * 0.12 / 360,0) " & vbCrLf
                    Strsql += ",IntPago =" & Pago & vbCrLf
                    Strsql += ",intCesantiasAnt = " & Cesantias & vbCrLf
                    Strsql += ",intInteresesAnt = " & Intereses & vbCrLf
                    Strsql += "FROM TblCesantiasAno" & vbCrLf
                    Strsql += "INNER JOIN TblEmpleados On TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                    Strsql += "WHERE TblCesantiasAno.StrEmpleado = '" & Empleado & "'" & vbCrLf
                    Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                Next J
            End If

			'case when round((TblCalendarioNom.IntHoras / TblCalendarioNom.IntDias), 5) = TblEmpleados.IntHorasDia then TblAcumulado.IntDiasH else TblAcumulado.IntDiasH * 2 end as Diaslaborados
			'inner Join TblCalendarioNom on TblCalendarioNom.IntAno =  TblCesantiasAno.IntAno
			'WHERE TblCesantiasAno.IntEmpresa = 1
			'And TblCalendarioNom.IntAno = 2023
			'and TblCalendarioNom.IntMes = 12
			'and TblCalendarioNom.IntEvento = 1
			'And TblCesantiasAno.StrEmpleado = '1066458785'

			'749147 - Si el empleado es de medio turno, deberia tener la mitad en horas del turno normal, si es asi se multiplica por 2 pra que los dias laborados esten bien
			'Si el empleado tiene horas diarias diferente al turno normal, va a multiplicar por 2 los dias.
            Strsql = "UPDATE TblCesantiasAno" & vbCrLf
            'Strsql += "SET TblCesantiasAno.IntDiasLab = TblAcumulado.IntDiasH" & vbCrLf
			Strsql += "SET TblCesantiasAno.IntDiasLab = case when round((TblCalendarioNom.IntHoras / TblCalendarioNom.IntDias), 5) = TblEmpleados.IntHorasDia then TblAcumulado.IntDiasH else TblAcumulado.IntDiasH * 2 end" & vbCrLf
            Strsql += "FROM TblCesantiasAno" & vbCrLf
            Strsql += " INNER JOIN TblAcumulado  On TblAcumulado.StrEmpleado = TblCesantiasAno.StrEmpleado " & vbCrLf
            Strsql += "INNER JOIN TblEmpleados on TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "inner Join TblCalendarioNom on TblCalendarioNom.IntAno =  TblCesantiasAno.IntAno" & vbCrLf
            Strsql += "WHERE TblCesantiasAno.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            'Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntEvento = 1"
            Strsql += StrCondicion & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Catch ex As Exception

        End Try

    End Sub



    Private Sub ImprimirPlanilla()
        Dim Destino As Integer
        'Verificar que el formato este cargado si no esperar a que se carge
        EstablecerFormato()
        Do While FormatoCargado = False
        Loop
        Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
        ReporteW = Reporte
        Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
        Dim Informe As New Cl_Informes(Me)
        Try
            Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla("", False, False), ReporteW, False, 0, Destino, "", "3")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub ImprimirPlanillaLote(PFormato As Integer, ByVal PDestino As Integer)

        'Verificar que el formato este cargado si no esperar a que se carge
        EstablecerFormato()
        Do While FormatoCargado = False
        Loop
        Try


            Dim Informe As New Cl_Informes(Me)
            Dim i As Integer = 0
            Dim Ndoc As Integer = 0
            Dim SqlDoc(1) As String
            Dim Empleado As String
            Dim Strsql As String

            Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
            ReporteW = Reporte

            Select Case PDestino
                Case 2

                    Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
                Case 4

                    'Strsql = GetSqlImprimePlanilla("", True, True)

                    Strsql = "select Distinct Empleado,Nombre,Mail from (" & GetSqlImprimePlanilla("", True, True) & ") T"
                    Cl_FuncionesBD.ValidaEmail(Strsql, 1)
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf

            End Select


            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)


            Strsql = GetSqlImprimePlanilla("", True, False)

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim Envio As Integer
            Envio = Cl_FuncionesBD.GetCorreoEnvio
            Dim J As Integer
            J = 0
            Array.Resize(SqlDoc, Lector.Rows.Count)
            For J = 0 To Lector.Rows.Count - 1
                Empleado = CStr(Lector.Rows(J)("Empleado"))
                'SqlDoc(J) = GetSqlImprimePlanilla(Empleado)
                Strsql = GetSqlImprimePlanilla(Empleado, False, False)
                Informe.ImprimeDocumentoSinSubReporte(PFormato, Strsql, ReporteW, True, Envio, PDestino, Empleado, "3")
            Next J
            Cl_Funciones.PararBarraProgreso()

            Informe.FinalizaImpresionLote(PDestino, Envio)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
        FormatoCargado = False
        trd = New Thread(AddressOf EstablecerFormatoImpresion)
        trd.CurrentCulture = CType(Application.CurrentCulture.Clone, Globalization.CultureInfo)
        trd.IsBackground = True
        trd.Start()
    End Sub
    Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)
        Dim Pformato As Byte()
        Reporte = New DevExpress.XtraReports.UI.XtraReport
        Try
            If FormatoDestinoRuta Then
                IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoCesantias")
            End If
            If FormatoDestinoRuta Then
                SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")
            End If
            Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
            'Crar memory strem a partir de array de bytes
            Dim Pstrem1 As New MemoryStream(Pformato)
            Reporte.LoadLayout(Pstrem1)
            'Terminar hilo
            trd.Abort()
            FormatoCargado = True
        Catch ex As ArgumentNullException
            FormatoCargado = True
        Catch ex As ThreadAbortException
            FormatoCargado = True
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Function GetSqlImprimePlanilla(ByVal PEmpleado As String, ByVal PbolResumen As Boolean, ByVal PBolValidaMail As Boolean) As String

        Try

            Return Cl_FuncionesFormatos.GetSqlCesantias1(PEmpleado, TblEmpleado, TblSucursal, TblCCosto, TblSubCCosto)

        Catch ex As Exception
            Return ""
        End Try
    End Function



    Private Sub HgiImprimir_SelOpcion(IdOpcion As Integer) Handles HgiImprimir.SelOpcion
        Select Case IdOpcion
            Case 0
                ImprimirPlanilla()
            Case 1
                ImprimirPlanillaLote(IntFormato, 2)
            Case 2
                ImprimirPlanillaLote(IntFormato, 4)
        End Select
    End Sub

End Class