Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetControladores
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider


Public Class FrmPagoDocTactil

	Inherits DevExpress.XtraEditors.XtraForm
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Dim FuncionesBd As New Cl_FuncionesBD(Me)
	Dim FuncionesPos As New CL_FuncionesPOS(Me)

#Region "Variables Básicas"
	Public CmdPago As Cl_EjecutarSQL
	'Public StrSql As String
	Public dtcajas As DataTable
	Public IdCaja As String
	Public Transaccion As String
	Public Doc As Integer
	Public Total As Double = 0
	Public Estado As Boolean = False
	Public Pago As Double = 0
	Public Cambio As Double = 0
	Public Tercero As String
	Public TerceroVC As String
	Dim Puntos As Double
	Dim AplicaA As Byte
	Dim DocCartera As String
	Dim TrCartera As String
	Dim ValorCartera As Double
	Dim PFila As Integer
	Public mintTipoRecibo As String = ""
	Public MintRecibo As Long = 0
	Dim Concepto As String
	Dim CuentaPCGA As String
	Dim CuentaNIIF As String
	Dim TotalPago As Double
	Dim cuota As String
	Dim grupo As String
	Public IntCopias As Double = 0
	Public Bonos As String = String.Empty
	Public Cheques As String = String.Empty
	Public Efectivo As String = String.Empty
	Public TCredito As String = String.Empty
	Public TDebito As String = String.Empty
	Public VCredito As String = String.Empty
	Public Strsql As String = String.Empty
	'Dim Origen As Byte
#End Region

	''' <summary>
	''' Constructor
	''' </summary>
	''' <param name="ptransaccion"></param>
	''' <param name="pdoc"></param>
	''' <param name="pvalor"></param>
	''' <remarks></remarks>
	Public Sub New(ByVal ptransaccion As String, ByVal pdoc As Integer, ByVal Pvalor As Double, ByVal ptercero As String)

		' Llamada necesaria para el Diseñador de Windows Forms.
		InitializeComponent()

		' Agregue cualquier inicialización después de la llamada a InitializeComponent().
		Transaccion = ptransaccion
		Doc = pdoc
		Total = Pvalor
		Tercero = ptercero
		LblNombreTer.Text = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre")
	End Sub
	''' <summary>
	''' Load del formulario
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub FrmPagoDoc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


		CL_FuncionesPOS.MostrarGauge(DgValor, Total, True)

		CmdPago = New Cl_EjecutarSQL(1)
		AplicaA = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoPago")
		MostraFormasdePago()
        LeerDetallePago()

    End Sub
	Private Sub MostraFormasdePago()
		Dim SQL As String = String.Empty
		Dim i As Integer = 0
		Dim dt As DataTable = New DataTable()

		SQL = "SELECT IntIdFormaPago as Codigo" & vbCrLf
		SQL += ",StrDescripcion as Descripcion" & vbCrLf
		SQL += ", IntFpGrupo as Grupo" & vbCrLf
		Sql += ", IntPos as Pos" & vbCrLf
		SQL += "FROM TblFormasdePago" & vbCrLf
		SQL += "WHERE IntPos=1"

		Dim cmd As New Cl_EjecutarSQL

		dt = cmd.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

		For i = 0 To dt.Rows.Count - 1
			If dt.Rows(i)("Grupo").ToString() = "1" Then
				LblEfectivo.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				Efectivo = dt.Rows(i)("Codigo").ToString()
				TxtEfectivo.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				LblEfectivo.Text = dt.Rows(i)("Descripcion").ToString()
			End If

			If dt.Rows(i)("Grupo").ToString() = "2" Then
				LblCheque.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				Cheques = dt.Rows(i)("Codigo").ToString()
				TxtCheque.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				LblCheque.Text = dt.Rows(i)("Descripcion").ToString()
			End If

			If dt.Rows(i)("Grupo").ToString() = "5" Then
				LblVCredito.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				VCredito = dt.Rows(i)("Codigo").ToString()
				TxtVCredito.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				LblNombreTer.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				HgiLabel4.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				LblVCredito.Text = dt.Rows(i)("Descripcion").ToString()
			End If

			If dt.Rows(i)("Grupo").ToString() = "6" Then
				LblBonos.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				Bonos = dt.Rows(i)("Codigo").ToString()
				TxtBonos.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
				LblBonos.Text = dt.Rows(i)("Descripcion").ToString()
			End If
			If dt.Rows(i)("Grupo").ToString() = "4" Then

				If dt.Rows(i)("Descripcion").ToString().ToLower().Contains("debito") Then
					LblDebito.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
					TDebito = dt.Rows(i)("Codigo").ToString()
					TxtDebito.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
					LblDebito.Text = CStr(dt.Rows(i)("Descripcion"))
				End If
				If dt.Rows(i)("Descripcion").ToString().ToLower().Contains("credito") Then
					LblCredito.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
					TCredito = dt.Rows(i)("Codigo").ToString()
					TxtCredito.Visible = Convert.ToBoolean(dt.Rows(i)("Pos"))
					LblCredito.Text = dt.Rows(i)("Descripcion").ToString()
				End If
			End If
		Next


	End Sub



	Private Sub LeerDetallePago()
		Dim i As Integer = 0
		Dim dt As DataTable = New DataTable()
		Try

			Try

				dt = CmdPago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePago(Transaccion, Doc), "TB1").Tables("TB1")

				For i = 0 To CmdPago.ds.Tables("TB1").Rows.Count - 1
					If CmdPago.ds.Tables("TB1").Rows(i)("FormaPago").ToString() = Bonos Then
						TxtBonos.Text = CmdPago.ds.Tables("TB1").Rows(i)("Valor").ToString()
					End If
					If CmdPago.ds.Tables("TB1").Rows(i)("FormaPago").ToString() = Efectivo Then
						TxtEfectivo.Text = CmdPago.ds.Tables("TB1").Rows(i)("Valor").ToString()
					End If
					If CmdPago.ds.Tables("TB1").Rows(i)("FormaPago").ToString() = Cheques Then
						TxtCheque.Text = CmdPago.ds.Tables("TB1").Rows(i)("Valor").ToString()
					End If
					If CmdPago.ds.Tables("TB1").Rows(i)("FormaPago").ToString() = VCredito Then
						TxtVCredito.Text = CmdPago.ds.Tables("TB1").Rows(i)("Valor").ToString()
					End If
					If CmdPago.ds.Tables("TB1").Rows(i)("FormaPago").ToString() = TCredito Then
						TxtCredito.Text = CmdPago.ds.Tables("TB1").Rows(i)("Valor").ToString()
					End If
					If CmdPago.ds.Tables("TB1").Rows(i)("FormaPago").ToString() = TDebito Then
						TxtDebito.Text = CmdPago.ds.Tables("TB1").Rows(i)("Valor").ToString()
					End If
				Next

			Catch ex As Exception

			End Try

			ActualizarTotal()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub
	''' <summary>
	''' Actualiza los totales del formulario
	''' </summary>
	''' <remarks></remarks>
	Private Sub ActualizarTotal()
		Dim Total As Double = 0
		Pago = 0

		If TxtBonos.Text <> "0" And TxtBonos.Text <> "" Then
			Pago += CDbl(TxtBonos.Text)
		End If
		If TxtEfectivo.Text <> "0" And TxtEfectivo.Text <> "" Then
			Pago += CDbl(TxtEfectivo.Text)
		End If
		If TxtCheque.Text <> "0" And TxtCheque.Text <> "" Then
			Pago += CDbl(TxtCheque.Text)
		End If
		If TxtVCredito.Text <> "0" And TxtVCredito.Text <> "" Then
			Pago += CDbl(TxtVCredito.Text)
		End If
		If TxtCredito.Text <> "0" And TxtCredito.Text <> "" Then
			Pago += CDbl(TxtCredito.Text)
		End If
		If TxtDebito.Text <> "0" And TxtDebito.Text <> "" Then
			Pago += CDbl(TxtDebito.Text)
		End If

		Total = CDbl(DgValor.Text)
		Cambio = Pago - Total

		CL_FuncionesPOS.MostrarGauge(DgPago, Pago, True)

		CL_FuncionesPOS.MostrarGauge(DgCambio, Cambio, True)
	End Sub

    Private Sub BtnAceptar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnAceptar.Click
        Grabar(True)
        IntCopias = 1
    End Sub
    Private Sub Grabar(ByVal PEstado As Boolean)
        Try

            Dim Strsql As String
            Dim PPuntos As Double = 0
            Dim PPuntos1 As Double = 0
            Dim ManejoPuntos As Double = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intManejaPuntos")

            If Cambio < 0 Then
                Cl_FuncionesForms.MensajeAdvertencia("El documento no ha sido cancelado en su totalidad")
                Exit Sub

            Else
            End If
            If ManejoPuntos = 1 Or ManejoPuntos = 2 Then
                If CmdPago.ds.Tables("TB1").Rows.Count() > 0 Then
                    Dim Puntos As Double
                    Dim IntBase As Double
                    Dim GintPuntos1 As Integer = 1

                    Dim j As Integer
                    For j = 0 To CmdPago.ds.Tables("TB1").Rows.Count() - 1
                        Try
                            Puntos = Cl_FuncionesBD.GetPuntosFPagoCampo(CDbl(CmdPago.ds.Tables("TB1").Rows(j)("FormaPago")))

                        Catch ex As Exception
                            Puntos = 0
                        End Try

                        'Obtiene el valor base para el calculo de los puntos
                        IntBase = Cl_FuncionesBD.GetPuntosXFPagoValorTotal(CDbl(CmdPago.ds.Tables("TB1").Rows(j)("FormaPago")))
                        If IntBase > 0 Then
                            If CDbl(CmdPago.ds.Tables("TB1").Rows(j)("Valor")) >= IntBase Then
                                PPuntos = (CDbl(CmdPago.ds.Tables("TB1").Rows(j)("Valor")) * Puntos) / IntBase
                                PPuntos = Math.Round(PPuntos, 0, MidpointRounding.AwayFromZero)
                            Else
                                PPuntos = 0
                            End If
                        Else
                            PPuntos = 0
                        End If

                        If ManejoPuntos = 1 Then 'Suma puntos
                            PPuntos1 += PPuntos
                        ElseIf ManejoPuntos = 2 Then 'Resta puntos
                            PPuntos1 += PPuntos * -1
                        End If

                    Next

                End If
            End If
            GrabarDocumentosPago()
            'Siempre crea el documento auxiliar a si el documento tenga consecutivo al imprimir o al grabar.
            If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intGenDocumentoCar") = 1 Then
                Cl_FuncionesGenerales.CreaCredito(Transaccion, Doc, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            End If

            Strsql = "Update TblDocumentos" & vbCrLf
            Strsql += "Set intCambio =" & Cambio & vbCrLf
            Strsql += ",intPago =" & Pago & vbCrLf
            If ManejoPuntos = 1 Or ManejoPuntos = 1 Then
                Strsql += ",intPuntos = intPuntos + " & PPuntos1 & vbCrLf
            End If
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntTransaccion = '" & Transaccion & "'" & vbCrLf
            Strsql += "And IntDocumento = " & Doc & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



            Estado = PEstado
            Me.Close()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub HgiBtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnCancelar.Click
		Salir()
	End Sub
	Private Sub Salir()
		Me.Close()
	End Sub

	Private Sub DgrPago_Salir(ByVal sender As Object)
		Salir()
	End Sub

	''' <summary>
	''' Graba el documento de pagos
	''' </summary>
	''' <remarks></remarks>
	Private Sub GrabarDocumentosPago()
		Dim Registro As Integer = 0

		Strsql = "Delete from TblDocumentosPago" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntTransaccion = '" & Transaccion & "'" & vbCrLf
		Strsql += "And IntDocumento = " & Doc & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		If TxtBonos.Text <> "0" And TxtBonos.Text <> "" Then
			Registro += 1
			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Transaccion & "'" & vbCrLf
			Strsql += ", " & Doc & " " & vbCrLf
			Strsql += "," & Bonos & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & Registro & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & CDbl(TxtBonos.Text)
			Cl_FuncionesBD.TblDocumentosPagoInsertar(Strsql, False, False)
		End If
		If TxtEfectivo.Text <> "0" And TxtEfectivo.Text <> "" Then
			Registro += 1
			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Transaccion & "'" & vbCrLf
			Strsql += ", " & Doc & " " & vbCrLf
			Strsql += "," & Efectivo & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & Registro & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & CDbl(TxtEfectivo.Text)
			Cl_FuncionesBD.TblDocumentosPagoInsertar(Strsql, False, False)
		End If
		If TxtCheque.Text <> "0" And TxtCheque.Text <> "" Then
			Registro += 1
			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Transaccion & "'" & vbCrLf
			Strsql += ", " & Doc & " " & vbCrLf
			Strsql += "," & Cheques & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & Registro & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & CDbl(TxtCheque.Text)
			Cl_FuncionesBD.TblDocumentosPagoInsertar(Strsql, False, False)
		End If
		If TxtVCredito.Text <> "0" And TxtVCredito.Text <> "" Then
			Registro += 1
			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Transaccion & "'" & vbCrLf
			Strsql += ", " & Doc & " " & vbCrLf
			Strsql += "," & VCredito & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & Registro & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & CDbl(TxtVCredito.Text)
			Cl_FuncionesBD.TblDocumentosPagoInsertar(Strsql, False, False)
		End If
		If TxtCredito.Text <> "0" And TxtCredito.Text <> "" Then
			Registro += 1
			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Transaccion & "'" & vbCrLf
			Strsql += ", " & Doc & " " & vbCrLf
			Strsql += "," & TCredito & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & Registro & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & CDbl(TxtCredito.Text)
			Cl_FuncionesBD.TblDocumentosPagoInsertar(Strsql, False, False)
		End If
		If TxtDebito.Text <> "0" And TxtDebito.Text <> "" Then
			Registro += 1
			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Transaccion & "'" & vbCrLf
			Strsql += ", " & Doc & " " & vbCrLf
			Strsql += "," & TDebito & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & Registro & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "," & CDbl(TxtDebito.Text)
			Cl_FuncionesBD.TblDocumentosPagoInsertar(Strsql, False, False)
		End If

	End Sub

	Private Sub ActualizarTotal_Click(ByVal Sender As Object, e As EventArgs) Handles TxtBonos.Click, TxtVCredito.Click, TxtEfectivo.Click, TxtCredito.Click, TxtDebito.Click, TxtCheque.Click
		ActualizarTotal()
	End Sub

	Private Sub ActualizarTotal_TeclaEnter(Sender As Object) Handles TxtBonos.TeclaEnter, TxtVCredito.TeclaEnter, TxtEfectivo.TeclaEnter, TxtDebito.TeclaEnter, TxtCredito.TeclaEnter, TxtCheque.TeclaEnter
		ActualizarTotal()
		
	End Sub

	Private Sub ActualizaTercero()
		Strsql = "UPDATE TBLDocumentos " & vbCrLf
		Strsql += "SET StrTercero='" & TerceroVC & "'" & vbCrLf
		Strsql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "AND IntTransaccion='" & Transaccion & "'" & vbCrLf
		Strsql += "AND IntDocumento= " & Doc & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

	End Sub

	Private Sub TxtVCredito_Validated(sender As Object, e As EventArgs) Handles TxtVCredito.Validated
        If TxtVCredito.Text <> "0" And TxtVCredito.Text <> "" Then
            If Cl_FuncionesForms.MensajeInterrogacion("Desea cambiar el tercero para el pago a credito", False) = DialogResult.Yes Then
                'Tercero = TerceroVC
                TerceroVC = Cl_Funciones.TeclaMaestro("TblTerceros", "", "", "", 115, 0)

                If TerceroVC = "" Then
                    Exit Sub
                End If

                If Cl_FuncionesBD.GetTerceroCampoString(TerceroVC, "StrIdTercero") = Nothing And Cl_FuncionesBD.GetEmpresaCampoBoolean("IntCreaMaestroPV") Then
                    If Cl_FuncionesForms.MensajeInterrogacion("El tercero " & TerceroVC & " no existe." & vbCrLf & "¿Desea crearlo?", False) = DialogResult.Yes Then
                        Cl_VariablesGlobales.BolCrearMaestro = True
                        HGInetFormularios.CL_FuncionesFormulario.TblTercero_MostrarMaestro(TerceroVC)
                        Cl_VariablesGlobales.BolCrearMaestro = False
                    Else
                        TerceroVC = ""
                    End If
                End If

                If Cl_FuncionesBD.GetTerceroCampoString(TerceroVC, "StrIdTercero") = Nothing Then
                    Exit Sub
                End If

                If TerceroVC = "" Then
                    TerceroVC = Tercero
                Else
                    Tercero = TerceroVC
                    LblNombreTer.Text = Cl_FuncionesBD.GetTerceroCampoString(TerceroVC, "StrNombre")
                End If
                If TerceroVC <> Tercero Then
                    ActualizaTercero()
                End If
            End If
        End If
    End Sub

    Private Sub BtnCambiarTercero_Click(sender As Object, e As EventArgs) Handles BtnCambiarTercero.Click
        'Tercero = TerceroVC
        TerceroVC = Cl_Funciones.TeclaMaestro("TblTerceros", "", "", "", 115, 0)

        If TerceroVC = "" Then
            Exit Sub
        End If


        If Cl_FuncionesBD.GetTerceroCampoString(TerceroVC, "StrIdTercero") = Nothing And Cl_FuncionesBD.GetEmpresaCampoBoolean("IntCreaMaestroPV") Then
            If Cl_FuncionesForms.MensajeInterrogacion("El tercero " & TerceroVC & " no existe." & vbCrLf & "¿Desea crearlo?", False) = DialogResult.Yes Then
                Cl_VariablesGlobales.BolCrearMaestro = True
                HGInetFormularios.CL_FuncionesFormulario.TblTercero_MostrarMaestro(TerceroVC)
                Cl_VariablesGlobales.BolCrearMaestro = False
            Else
                TerceroVC = ""
            End If
        End If

        If Cl_FuncionesBD.GetTerceroCampoString(TerceroVC, "StrIdTercero") = Nothing Then
            Exit Sub
        End If

        If TerceroVC = "" Then
            TerceroVC = Tercero
        Else
            Tercero = TerceroVC
            LblNombreTer.Text = Cl_FuncionesBD.GetTerceroCampoString(TerceroVC, "StrNombre")
        End If
    End Sub
End Class