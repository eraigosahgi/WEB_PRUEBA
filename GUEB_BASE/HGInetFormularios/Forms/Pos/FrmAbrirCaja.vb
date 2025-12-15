Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.IO
Imports System.Threading
Imports HGIFe

Public Class FrmAbrirCaja
	Inherits DevExpress.XtraEditors.XtraForm
	Public Reporte As DevExpress.XtraReports.UI.XtraReport
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Dim FuncionesPos As New CL_FuncionesPOS(Me)
	Public IntFormato As Integer
	Public IntTipoFormato As Integer
	Public SeparaDoc As Boolean
	Public trd As Thread
	Public FormatoCargado As Boolean
	Dim FechaR As Date
	Dim Turno As String = String.Empty


#Region "Variables Básicas"
	Public CMDCajas As Cl_EjecutarSQL
	Public CMDMovCajas As New Cl_EjecutarSQL
	Public StrSql As String
	Public dtcajas As DataTable
	Public dtmovcajas As DataTable
	Public IdCaja As String
	Public IdUltimoMov As Integer
	Public Operacion As Integer '0=Abrir Caja 1=Retiros Parciales 2=Cierre de caja
	Public Base As Double = 0
	Public Ventas1 As Double = 0
	Public Recaudos As Double = 0
	Public Retiros As Double = 0
	Public Creditos As Double = 0
	Public Saldo1 As Double = 0
	Public SubTotal As Double = 0
	Public BaseI As Double = 0
	Dim Origen As Byte = 1
	Public ControlesActivar(0) As Cl_Versiones.ControlesHgi

#End Region
	Public Sub New(ByVal POrigen As Byte, Optional ByVal Pturno As String = "0", Optional ByVal Fecha As Date = Nothing)
		InitializeComponent()
		Origen = POrigen
		If Fecha = Nothing Then
			FechaR = Now
		Else
			FechaR = Fecha
		End If
		Turno = Pturno
	End Sub

	''' <summary>
	''' Load del formulario
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		TblCaja.TxtClave.Text = IdCaja
		TblUsuario.TxtClave.Text = Cl_VariablesGlobales.Usuario.Usuario
		IdentificarOperacion()
		TblCaja.Focus()


		ControlesActivar(0).pcontrol = Me.PanelEstadoCaja
		ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Gestion
		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 4
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40212")
			Case Else
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40212")

		End Select
		PanelEstadoCaja.Visible = PanelEstadoCaja.Enabled
	End Sub

	''' <summary>
	''' Con este metodo se verificara que tipo de usuario es para activar o desactivar las diferentes opciones
	''' </summary>
	''' <remarks></remarks>
	Private Sub IdentificarOperacion()

		GetEstadoCaja()
		Select Case Operacion
			'Apertura de caja
			Case 0
				HgiBtnOperacionCaja.Text = "Abrir Caja"
				HgiLblTitulo.Text = "ABRIR CAJA"
				Me.Text = "ABRIR CAJA"
				Me.HgiBtnOperacionCaja.Image = Global.FworkHgi.My.Resources.Resources.HGIabrircaja
				GetMovimientosCaja(4)

				'Retiros parciales
			Case 1
				HgiBtnOperacionCaja.Text = "Retiro Parcial"
				HgiLblTitulo.Text = "RETIRO PARCIAL"
				Me.Text = "RETIRO PARCIAL"
				Me.HgiBtnOperacionCaja.Image = Global.FworkHgi.My.Resources.Resources.HGIretiroparcial
				GetMovimientosCaja(1)
				'Cierre de Caja
			Case 2
				HgiBtnOperacionCaja.Text = "Cerrar Caja"
				HgiLblTitulo.Text = "CERRAR CAJA"
				Me.Text = "CERRAR CAJA"
				Me.HgiBtnOperacionCaja.Image = Global.FworkHgi.My.Resources.Resources.HGIcerrarcaja
				GetMovimientosCaja(2)

		End Select
	End Sub

	''' <summary>
	''' Estado y datos de la caja actual
	''' </summary>
	''' <remarks></remarks>
	Private Sub GetEstadoCaja()

		FuncionesPos.SetEstadoCaja(IdCaja, Origen)

		CMDCajas = New Cl_EjecutarSQL(1)
		Try
			If TblCaja.TxtClave.Text <> "" Then
				dtcajas = Nothing
				dtcajas = FuncionesPos.GetEstadoCaja(IdCaja)

				If dtcajas.Rows.Count > 0 Then
					With dtcajas
						HgiTextBase.Text = .Rows(0)("Base").ToString
						TxtVentas1.Text = .Rows(0)("Ventas").ToString
						TxtRecaudos1.Text = .Rows(0)("Recaudos").ToString
						TextCreditos.Text = .Rows(0)("VentasCredito").ToString
						TxtRetiros.Text = .Rows(0)("Retiros").ToString
						TxtSaldo.Text = .Rows(0)("Saldo").ToString

						Base = CDbl(.Rows(0)("Base"))
						If Operacion = 0 Then
							BaseI = Base
						Else
							BaseI = 0
						End If

						Ventas1 = CDbl(.Rows(0)("Ventas"))
						Recaudos = CDbl(.Rows(0)("Recaudos"))
						Retiros = CDbl(.Rows(0)("Retiros"))
						Creditos = CDbl(.Rows(0)("VentasCredito"))
						Saldo1 = CDbl(.Rows(0)("Saldo"))

					End With

				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub

	''' <summary>
	''' Movimientos de la caja actual
	''' </summary>
	''' <remarks></remarks>
	Private Sub GetMovimientosCaja(ByVal tipo As Integer)
		Try
			StrSql = "SELECT" & vbCrLf
			StrSql += "IntFormaPago as FormaPago" & vbCrLf
			StrSql += ",IntDenominacion as Denominacion" & vbCrLf
			StrSql += ",IntCant as Cant" & vbCrLf
			StrSql += ",IntValorUni as VrUnitario" & vbCrLf
			StrSql += ",IntValor as Total" & vbCrLf
			StrSql += "From TblDetalleMovCaja1" & vbCrLf
			StrSql += "Where IdDetReg=(" & vbCrLf
			StrSql += "Select max(iddetreg) as idreg" & vbCrLf
			StrSql += "From TblDetalleMovCaja" & vbCrLf
			StrSql += "Where IntIdRegCaja=(" & vbCrLf
			StrSql += "Select max(IntIdRegistroCaja) as idreg" & vbCrLf
			StrSql += "from TblMovimientosCaja" & vbCrLf
			StrSql += "Where StrIdCaja='" & IdCaja & "')" & vbCrLf
			'StrSql += "And IntTipo=" & tipo & ")" & vbCrLf
			StrSql += "And IntTipo=" & 9 & ")" & vbCrLf

			With HgiGridMovCaja
				dtcajas = CMDMovCajas.SelectSql(StrSql)
				.DataSource = dtcajas
				Me.GridView1.Columns("Total").OptionsColumn.AllowEdit = False
				Me.GridView1.Columns("Total").OptionsColumn.ReadOnly = False
				Me.GridView1.Columns("Total").OptionsColumn.AllowFocus = False
				Me.GridView1.Columns("FormaPago").ColumnEdit = Cl_Funciones.GetHgiLookup("TblFormasdePago", 2)
				Me.GridView1.Columns("Denominacion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblDenominaciones", 2)
				Me.GridView1.Columns("VrUnitario").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
				Me.GridView1.Columns("VrUnitario").DisplayFormat.FormatString = "n"
				Me.GridView1.Columns("Total").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
				Me.GridView1.Columns("Total").DisplayFormat.FormatString = "n"
				Me.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom
				Me.GridView1.BestFitColumns()
				Me.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True
				Me.GridView1.OptionsBehavior.Editable = True
				'ojo
				'GridView1.PonerTotalGrid("Total", 1)
			End With
			ActualizarTotal()
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
			'Me.Close()
		End Try
	End Sub

	Private Sub GridView1_CustomDrawRowIndicator(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs) Handles GridView1.CustomDrawRowIndicator
		Try
			Dim rowIndex As Integer = e.RowHandle
			If rowIndex >= 0 Then
				rowIndex += 1
				e.Info.DisplayText = rowIndex.ToString()
			End If
		Catch ex As Exception

		End Try

	End Sub

	Private Sub GridView1_BeforeLeaveRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowAllowEventArgs) Handles GridView1.BeforeLeaveRow
		Try
			ActualizarTotal()
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Private Sub GridView1_FocusedColumnChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles GridView1.FocusedColumnChanged
		Try
			ActualizarTotal()
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	''' <summary>
	''' Actualiza los totales del formulario
	''' </summary>
	''' <remarks></remarks>
	Private Sub ActualizarTotal()

		Dim IntCantidad As Double
		Dim IntVrUnitario As Double
		Dim IntVrTotal As Double
		Dim RetirosP As Double
		Dim IntDenominacion As String
		GridView1.Columns("Total").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
		'GridView1.OptionsView.ShowFooter = True
		'GridView1.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleAlways









		Try
			With Me.GridView1
				Try
					IntCantidad = CDbl(.GetRowCellValue(.FocusedRowHandle, "Cant"))
				Catch ex As Exception
					IntCantidad = 0
				End Try
				If CDbl(.GetRowCellValue(.FocusedRowHandle, "VrUnitario")) = 0 Then


					Try
						IntDenominacion = CStr(.GetRowCellValue(.FocusedRowHandle, "Denominacion"))
					Catch ex As Exception
						IntDenominacion = "0"
					End Try
					IntVrUnitario = Cl_FuncionesBD.GetDenominacionCampoDouble(IntDenominacion, "IntValor")
					.SetRowCellValue(.FocusedRowHandle, "VrUnitario", IntVrUnitario)
				End If

				IntVrUnitario = CDbl(.GetRowCellValue(.FocusedRowHandle, "VrUnitario"))
				IntVrTotal = IntCantidad * IntVrUnitario
				.SetRowCellValue(.FocusedRowHandle, "Total", IntVrTotal)
			End With
		Catch ex As Exception
			Me.GridView1.SetRowCellValue(Me.GridView1.FocusedRowHandle, "Cant", 0)
			Me.GridView1.SetRowCellValue(Me.GridView1.FocusedRowHandle, "VrUnitario", 0)
			Me.GridView1.SetRowCellValue(Me.GridView1.FocusedRowHandle, "Total", IntVrTotal)
		End Try

		Dim Total As Double

		Select Case Operacion

			Case 0


			Case Else


		End Select

		If IntVrTotal = 0 Then
			Total = CDbl(GridView1.Columns("Total").SummaryItem.SummaryValue) + BaseI
		Else
			Total = IntVrTotal + BaseI
		End If

		SubTotal = Total
		RetirosP = Total


		RetirosP = Retiros + RetirosP
		'RetirosP = Retiros
		Saldo1 = Math.Round(Base, 2) + Math.Round(Ventas1, 2) + Math.Round(Recaudos, 2) - Math.Round(RetirosP, 2) - Math.Round(Creditos, 2)


		Select Case Operacion
			Case 0
				Me.HgiTextBase.Text = Total.ToString
				Me.TxtSaldo.Text = Total.ToString
				'Me.TxtSaldo.Text = CStr(Saldo1)
				'Retiro Parcial 
			Case 1, 2
				If RetirosP <= (Base + Ventas1 + Recaudos - Creditos) Then
					Me.TxtRetiros.Text = RetirosP.ToString
					Me.TxtSaldo.Text = CStr(Saldo1)
				Else
					'Cl_FuncionesForms.MensajeCritico("La suma de las salidas sobrepasa el total")
					Throw New ApplicationException("La suma de las salidas sobrepasa el total")
				End If
		End Select

	End Sub

	Private Sub HgiBtnOperacionCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnOperacionCaja.Click

		Select Case Operacion
			Case 0
				AbrirCaja()
			Case 1
				Try
					RetiroParcial()
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try
			Case 2
				CerrarCaja()
		End Select
	End Sub

	Private Sub HgiBtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnCancelar.Click
		Me.Close()
	End Sub

	''' <summary>
	''' Apertura de caja
	''' </summary>
	''' <remarks></remarks>
	Private Sub AbrirCaja()
		ActualizarTotal()
		Dim CmdGuardar As New Cl_EjecutarSQL
		Dim StrSql As String = ""
		Dim idReg As Integer
		Dim idReg2 As Integer
		Dim i As Integer = 0


		Try
			EstablecerFormato()

			'Crear un nuevo movimiento
			'Buscar el consecutivo
			idReg = FuncionesPos.ConsecutivoMovCaja
			'FechaR = Now

			'Ingresamos el movimiento de caja
			StrSql = "Insert Into TblMovimientosCaja" & vbCrLf
			StrSql += "(IntIdRegistroCaja,StrIdCaja,DatFechaA,StrIdUsuarioA,IntBase,IntSaldo,IntEstado)" & vbCrLf
			StrSql += "values" & vbCrLf
			StrSql += "(" & vbCrLf
			StrSql += idReg.ToString & vbCrLf
			StrSql += ",'" & IdCaja & "'" & vbCrLf
			StrSql += ",'" & FechaR & "'" & vbCrLf
			StrSql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			StrSql += "," & CLng(HgiTextBase.EditValue) & vbCrLf
			StrSql += "," & CLng(HgiTextBase.EditValue) & vbCrLf
			StrSql += ",1)" & vbCrLf

			If CmdGuardar.EjecutarSql(StrSql) = "OK" Then
				'Consecutivo Detalle Movimiento Caja
				idReg2 = FuncionesPos.ConsecutivoDetalleMovCaja
				'Ingresamos el movimiento de caja
				StrSql = "Insert into TblDetalleMovCaja" & vbCrLf
				StrSql += "(IdDetReg,IntIdRegCaja,StrIdUsuario,DatFecha,IntDocumento,IntTipo,IntValor,StrObs)" & vbCrLf
				StrSql += "Values" & vbCrLf
				StrSql += "(" & vbCrLf
				StrSql += idReg2.ToString & vbCrLf
				StrSql += "," & idReg.ToString & vbCrLf
				StrSql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				StrSql += ",'" & FechaR & "'" & vbCrLf
				StrSql += ",'" & HgiTextDocRef.Text & vbCrLf
				StrSql += "',0" & vbCrLf 'abrir caja
				StrSql += "," & CDbl(HgiTextBase.EditValue) & vbCrLf
				StrSql += ",'" & HgiMTextObs.Text & vbCrLf
				StrSql += "')" & vbCrLf

				If CmdGuardar.EjecutarSql(StrSql) = "OK" Then
					'Ingresamos el detalle movimiento de caja, los pagos
					StrSql = ""
					Dim dt2 As DataTable
					dt2 = CType(HgiGridMovCaja.DataSource, DataTable)
					dt2.AcceptChanges()
					For i = 0 To dt2.Rows.Count - 1
						StrSql += "Insert into TblDetalleMovCaja1" & vbCrLf
						StrSql += "(IdDetReg,IntFormaPago,IntDenominacion,IntCant,IntValorUni,IntValor)" & vbCrLf
						StrSql += "Values" & vbCrLf
						StrSql += "(" & vbCrLf
						StrSql += idReg2.ToString & vbCrLf
						StrSql += ",'" & dt2.Rows(i)("FormaPago").ToString & "'" & vbCrLf
						StrSql += ",'" & dt2.Rows(i)("Denominacion").ToString & "'" & vbCrLf
						StrSql += "," & dt2.Rows(i)("Cant").ToString & vbCrLf
						StrSql += "," & dt2.Rows(i)("VrUnitario").ToString & vbCrLf
						StrSql += "," & dt2.Rows(i)("Total").ToString & vbCrLf
						StrSql += ")" & vbCrLf & vbCrLf
					Next i

					'Ejecutar Instrucción
					CmdGuardar.EjecutarSql(StrSql)
					'Actualizar el estado de la caja.   
					StrSql = "Update TblCajas Set" & vbCrLf
					StrSql += "DatFechaA='" & FechaR & "'" & vbCrLf
					StrSql += ",StrIdUsuarioA='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
					StrSql += ",DatFechaC=NULL" & vbCrLf
					StrSql += ",StrIdUsuarioC=''" & vbCrLf
					StrSql += ",IntBase=" & CDbl(HgiTextBase.Text) & vbCrLf
					StrSql += ",IntVentas=0" & vbCrLf
					StrSql += ",IntRetiros=0" & vbCrLf
					StrSql += ",IntSaldo=0" & vbCrLf
					StrSql += ",IntEstado=1" & vbCrLf
					StrSql += ",Intturno=" & idReg & vbCrLf
					StrSql += "Where Stridcaja='" & TblCaja.TxtClave.Text & "'" & vbCrLf
					If CmdGuardar.EjecutarSql(StrSql) = "OK" Then

						FuncionesPos.SetEstadoCaja(IdCaja, Origen)
						Cl_FuncionesForms.MensajeSatisfactorio("La apertura de la caja se realizó correctamente")
						Me.Close()
						'Realiza el informe para el cliente sea impreso o en pantalla
						ImprimirFormato(idReg2)
					Else

					End If
				Else
				End If
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Retiro Parcial
	''' </summary>
	''' <remarks></remarks>
	Private Sub RetiroParcial()
		ActualizarTotal()
		Dim CmdGuardar As New Cl_EjecutarSQL
		Dim sql As String = ""
		Dim idReg As Integer
		Dim idReg2 As Integer
		Dim i As Integer = 0
		Dim dt2 As DataTable
		Dim topeRetiro As Double


		Try
			dt2 = CType(HgiGridMovCaja.DataSource, DataTable)
			dt2.AcceptChanges()
			topeRetiro = Cl_FuncionesBD.GetCajaCampoDouble(IdCaja, "IntTopeRetiro")
			If dt2.Rows.Count > 0 Then

				Try
					If topeRetiro > 0 Then
						If SubTotal > topeRetiro Then
							Cl_FuncionesForms.MensajeCritico("El valor que desea retirar supera el tope establecido para esta caja." & vbCrLf & vbCrLf & "Tope de Retiro: " & topeRetiro.ToString("#,##0 $"))
							Exit Sub
						End If
					End If



					EstablecerFormato()

					'Buscar el consecutivo
					idReg = FuncionesPos.IdMovCajaActivo(TblCaja.TxtClave.Text)
					'FechaR = Now

					'Consecutivo Detalle Movimiento Caja
					idReg2 = FuncionesPos.ConsecutivoDetalleMovCaja
					'Ingresamos el movimiento de caja
					sql = "Insert into TblDetalleMovCaja" & vbCrLf
					sql += "(IdDetReg,IntIdRegCaja,StrIdUsuario,DatFecha,IntDocumento,IntTipo,IntValor,StrObs,IntTurno)" & vbCrLf
					sql += "Values" & vbCrLf
					sql += "(" & vbCrLf
					sql += idReg2.ToString & vbCrLf
					sql += "," & idReg.ToString & vbCrLf
					sql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
					sql += ",'" & FechaR & "'" & vbCrLf
					sql += ",'" & HgiTextDocRef.Text & vbCrLf
					sql += "',1" & vbCrLf ' 1=Retiro Parcial
					sql += "," & SubTotal & vbCrLf
					sql += ",'" & HgiMTextObs.Text & "'" & vbCrLf
					sql += ",'" & Turno & "'" & vbCrLf
					sql += ")" & vbCrLf

					If CmdGuardar.EjecutarSql(sql) = "OK" Then
						'Ingresamos el detalle movimiento de caja, los pagos
						sql = ""

						For i = 0 To dt2.Rows.Count - 1
							sql += "Insert into TblDetalleMovCaja1" & vbCrLf
							sql += "(IdDetReg,IntFormaPago,IntDenominacion,IntCant,IntValorUni,IntValor,IntTurno)" & vbCrLf
							sql += "Values" & vbCrLf
							sql += "(" & vbCrLf
							sql += idReg2 & vbCrLf
							sql += ",'" & dt2.Rows(i)("FormaPago").ToString & "'" & vbCrLf
							sql += ",'" & dt2.Rows(i)("Denominacion").ToString & "'" & vbCrLf
							sql += "," & dt2.Rows(i)("Cant").ToString & vbCrLf
							sql += "," & dt2.Rows(i)("VrUnitario").ToString & vbCrLf
							sql += "," & dt2.Rows(i)("Total").ToString & vbCrLf
							sql += ",'" & Turno & "'" & vbCrLf
							sql += ")" & vbCrLf & vbCrLf
						Next i

						If CmdGuardar.EjecutarSql(sql) = "OK" Then
							FuncionesPos.SetEstadoCaja(IdCaja, Origen)
							Cl_FuncionesForms.MensajeSatisfactorio("El retiro parcial se ha realizado satisfactoriamente")
							Me.Close()
							'Realiza el informe para el cliente sea impreso o en pantalla
							ImprimirFormato(idReg2)

						End If
					End If

				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try

			Else
				Cl_FuncionesForms.MensajeAdvertencia("No hay detalle del retiro.")
				HgiGridMovCaja.Focus()

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	''' <summary>
	''' Cerrar caja
	''' </summary>
	''' <remarks></remarks>
	Private Sub CerrarCaja()
		Dim CmdGuardar As New Cl_EjecutarSQL
		Dim Strsql As String = ""
		Dim idReg As Integer
		Dim idReg2 As Integer
		Dim i As Integer = 0
		'Dim FechaR As Date
		Dim Subtotal As Double

		'Se valida si hay temporales en uso para no permitir cerrar la caja
		If Cl_FuncionesBD.ValidaTemporalesEnUso(TblCaja.TxtClave.Text).Equals(True) Then
			Exit Sub
		End If

		Try
			EstablecerFormato()

			'If Cl_VariablesGlobales.PermiteCierreSaldo1 = 0 Then
			'    If CDbl(HgiTextSaldo.EditValue) <> 0 Then
			'        Cl_FuncionesForms.MensajeCritico("La caja no esta cuadrada")
			'        Exit Sub
			'    End If
			'End If

			If Cl_FuncionesBD.GetCajaCampoDouble(TblCaja.TxtClave.Text, "IntPermiteCierreSaldo") = 0 Then
				If CDbl(TxtSaldo.EditValue) <> 0 Then
					Cl_FuncionesForms.MensajeCritico("La caja no esta cuadrada")
					Exit Sub
				End If
			End If

			Subtotal = CDbl(GridView1.Columns("Total").SummaryItem.SummaryValue)

			'Buscar el consecutivo
			idReg = FuncionesPos.IdMovCajaActivo(TblCaja.TxtClave.Text)
			'FechaR = Now

			'Consecutivo Detalle Movimiento Caja
			idReg2 = FuncionesPos.ConsecutivoDetalleMovCaja
			'Ingresamos el movimiento de caja
			Strsql = "Insert into TblDetalleMovCaja" & vbCrLf

			Strsql += "(IdDetReg,IntIdRegCaja,StrIdUsuario,DatFecha,IntDocumento,IntTipo,IntValor,StrObs,IntTurno)" & vbCrLf
			Strsql += "Values" & vbCrLf
			Strsql += "(" & vbCrLf
			Strsql += idReg2.ToString & vbCrLf
			Strsql += "," & idReg.ToString & vbCrLf
			Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += ",'" & FechaR & "'" & vbCrLf
			Strsql += ",'" & HgiTextDocRef.Text & vbCrLf
			Strsql += "',2" & vbCrLf ' 2=cerrar caja
			'Strsql += "," & CDbl(TxtRetiros.Text) & vbCrLf
			Strsql += "," & Subtotal & vbCrLf
			Strsql += ",'" & HgiMTextObs.Text & "'" & vbCrLf
			Strsql += ",'" & Turno & "'" & vbCrLf
			Strsql += ")" & vbCrLf

			If CmdGuardar.EjecutarSql(Strsql) = "OK" Then
				'Ingresamos el detalle movimiento de caja, los pagos
				Strsql = ""
				Dim dt2 As DataTable
				dt2 = CType(HgiGridMovCaja.DataSource, DataTable)
				dt2.AcceptChanges()
				For i = 0 To dt2.Rows.Count - 1
					Strsql += "Insert into TblDetalleMovCaja1" & vbCrLf
					Strsql += "(IdDetReg,IntFormaPago,IntDenominacion,IntCant,IntValorUni,IntValor,IntTurno)" & vbCrLf
					Strsql += "Values" & vbCrLf
					Strsql += "(" & vbCrLf
					Strsql += idReg2.ToString & vbCrLf
					Strsql += ",'" & dt2.Rows(i)("FormaPago").ToString & "'" & vbCrLf
					Strsql += ",'" & dt2.Rows(i)("Denominacion").ToString & "'" & vbCrLf
					Strsql += "," & dt2.Rows(i)("Cant").ToString & vbCrLf
					Strsql += "," & dt2.Rows(i)("VrUnitario").ToString & vbCrLf
					Strsql += "," & dt2.Rows(i)("Total").ToString & vbCrLf
					Strsql += ",'" & Turno & "'" & vbCrLf
					Strsql += ")" & vbCrLf & vbCrLf
				Next i

				'Ejecutar instrucción
				CmdGuardar.EjecutarSql(Strsql)
				'Actualizar el estado de la caja.  a cerrado
				Strsql = "Update TblCajas Set" & vbCrLf
				Strsql += "DatFechaC='" & FechaR & "'" & vbCrLf
				Strsql += ",StrIdUsuarioC='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				Strsql += ",IntBase=" & CDbl(TxtSaldo.Text) & vbCrLf
				Strsql += ",IntVentas=0" & vbCrLf
				Strsql += ",IntRecaudos=0" & vbCrLf
				Strsql += ",IntRetiros=0" & vbCrLf
				Strsql += ",IntSaldo=" & CDbl(TxtSaldo.Text) & vbCrLf
				Strsql += ",IntEstado=0" & vbCrLf
				Strsql += "Where Stridcaja='" & TblCaja.TxtClave.Text & "'" & vbCrLf

				'Ejecutar instrucción
				CmdGuardar.EjecutarSql(Strsql)

				'Actualizar el movimiento del la caja   
				Strsql = "Update TblMovimientosCaja Set" & vbCrLf
				Strsql += "DatFechaC='" & FechaR & "'" & vbCrLf
				Strsql += ",StrIdUsuarioC='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				Strsql += ",IntBase=" & CDbl(HgiTextBase.Text) & vbCrLf
				Strsql += ",IntVentas=" & CDbl(TxtVentas1.Text) & vbCrLf
				Strsql += ",IntRecaudos=" & CDbl(TxtRecaudos1.Text) & vbCrLf
				Strsql += ",IntRetiros=" & CDbl(TxtRetiros.Text) & vbCrLf
				Strsql += ",IntSaldo=" & CDbl(TxtSaldo.Text) & vbCrLf
				Strsql += ",IntEstado=0" & vbCrLf
				Strsql += "Where IntIdRegistroCaja=" & idReg & vbCrLf

				If CmdGuardar.EjecutarSql(Strsql) = "OK" Then
					Cl_FuncionesForms.MensajeSatisfactorio("La caja ha sido cerrada satisfactoriamente")
					'Valida si se tiene activo el parametro general de envio de correos POS
					If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntCorreoPos") Then
						EnviarCorreo(idReg2)
					End If

					Me.Close()
					'Realiza el informe para el cliente sea impreso o en pantalla
					ImprimirFormato(idReg2)
				End If

			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub GridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles GridView1.KeyDown
		If e.KeyCode = Keys.Delete Then
			Dim Msg As String
			If GridView1.SelectedRowsCount >= 1 Then
				Msg = " Esta seguro de Eliminar la Fila Seleccionada?"
			Else
				Msg = " Esta seguro de Eliminar las " & GridView1.SelectedRowsCount & " Filas Seleccionadas?"
			End If

			If GridView1.GetSelectedCells.Length >= 0 Then
				If MessageBox.Show(Msg, "HGI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then
					GridView1.DeleteSelectedRows()
				End If
			End If
		End If
	End Sub
	''' <summary>
	''' Consulta la parametización que tiene el formato a imprimir
	''' </summary>
	''' <param name="FormatoDestinoRuta"></param>
	''' <remarks></remarks>
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)
		Dim Pformato As Byte()
		Reporte = New DevExpress.XtraReports.UI.XtraReport

		Try
			If FormatoDestinoRuta Then
				IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoRetiroPos")
			End If

			If FormatoDestinoRuta Then
				'Separa Doc
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")
			End If

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")

			IntTipoFormato = 12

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
	''' <summary>
	''' hilo que ejecuta la consulta de la parametrización del formato.
	''' </summary>
	''' <param name="FormatoDestinoRuta"></param>
	''' <remarks></remarks>
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = CType(Application.CurrentCulture.Clone, Globalization.CultureInfo)
		trd.IsBackground = True
		trd.Start()
	End Sub
	''' <summary>
	''' Genere el informe y lo imprime como se parametriza el formato.
	''' </summary>
	''' <param name="reg">Numero de Registros</param>
	''' <remarks></remarks>
	Private Sub ImprimirFormato(ByVal reg As Integer)
		Dim Destino As Integer
		'Verificar que el formato este cargado si no esperar a que se carge

		Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
		'EstablecerFormato()
		Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
		Do While FormatoCargado = False
		Loop
		ReporteW = Reporte

		Dim Informe As New Cl_Informes(Me)
		Try
			Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla(reg), ReporteW, False, 0, Destino, "", "1")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Public Function GetSqlImprimePlanilla(ByVal PReg As Integer) As String

		Try
			Return Cl_FuncionesFormatos.GetSqlRecaudos(PReg)

		Catch ex As Exception
			Return ""
		End Try
	End Function
	''' <summary>
	''' Proceso para el envio de correos configurado en los parametros general
	''' </summary>
	''' <param name="reg">Numero de Registros</param>
	Private Sub EnviarCorreo(ByVal reg As Integer)
		Dim Sql As String = String.Empty
		Dim dt As DataTable = New DataTable()
		Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		Dim i As Integer = 0

		Sql = "SELECT StrUsuario as Usuario" & vbCrLf
		Sql += " from TblCorreosPos" & vbCrLf
		Sql += " Where IntTipoProceso = 1" & vbCrLf
		dt = cmd.SelectSqlDataSet(Sql, "TB1").Tables("TB1")

		If dt.Rows.Count > 0 Then
			For i = 0 To dt.Rows.Count - 1
				Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
				Do While FormatoCargado = False
				Loop
				ReporteW = Reporte

				Dim Informe As New Cl_Informes(Me)
				Try
					Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla(reg), ReporteW, True, 0, 4, dt.Rows(i)("Usuario").ToString(), "1")
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next

		End If

	End Sub
End Class