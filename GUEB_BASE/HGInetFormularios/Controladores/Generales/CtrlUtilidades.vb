Imports FworkHgi
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Threading
Imports System.Drawing
Imports System.Windows.Forms
Public Class CtrlUtilidades
    Public forma As FrmUtilidades
    Dim FuncionesForms As New Cl_FuncionesForms(forma)
    Dim FuncionesBD As New Cl_FuncionesBD(forma)

    ''' <summary>
    ''' Actualiza la cuenta NIIF de los documentos de Pagos o Causaciones
    ''' </summary>
    ''' <param name="Docini">Documento Inicial</param>
    ''' <param name="DocFin">Documento Final</param>
    ''' <param name="Transaccion">Número de la Transacción</param>
    ''' <Relation>Utilidades </Relation>
    ''' <remarks>
    ''' <see>
    '''  Cl_FuncionesForms
    '''  FrmSeleccionDocumentos
    ''' </see>
    ''' </remarks>
    Public Sub GetActualizaDocumentos(Docini As Long, DocFin As Long, Transaccion As String)
        Dim Tipo As Long
        Dim Strsql As String
        Try

            'Obtine si es una causacion o un pago 
            Tipo = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intCausacion")

            Select Case Tipo
                Case 1
                    Cl_FuncionesForms.MensajeCritico("Transacción seleccionada no corresponde a Pagos o Causaciones")
                Case 2
                    Strsql = "UPDATE TbldetallePagos" & vbCrLf
                    Strsql += "SET TbldetallePagos.strCuentaNIIF = [Tblconceptospago].[strCuentaNIIF]" & vbCrLf
                    Strsql += "FROM tblconceptospago" & vbCrLf
                    Strsql += "INNER JOIN TbldetallePagos on Tblconceptospago.StrIdConceptoPago=TbldetallePagos.StrConcepto" & vbCrLf
                    Strsql += "WHERE TbldetallePagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And TbldetallePagos.IntTipoRecibo = '" & Transaccion & "'" & vbCrLf
                    Strsql += "And TbldetallePagos.IntRecibo  >= " & Docini & vbCrLf
                    Strsql += "And TbldetallePagos.IntRecibo  <= " & DocFin & vbCrLf

                    If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
                    End If
                Case 3
                    Strsql = "UPDATE TblDetalleDocumentosGastos" & vbCrLf
                    Strsql += "SET TblDetalleDocumentosGastos.strCuentaNIIF = [TblPlanContablePCGA].[strCuentaEQ]" & vbCrLf
                    Strsql += "FROM TblPlanContablePCGA" & vbCrLf
                    Strsql += "INNER JOIN TblDetalleDocumentosGastos on TblDetalleDocumentosGastos.Intempresa =  TblPlanContablePCGA.Intempresa and TblPlanContablePCGA.StrIdCuenta=TblDetalleDocumentosGastos.strCuentaPCGA" & vbCrLf
                    Strsql += "WHERE TblDetalleDocumentosGastos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And TblDetalleDocumentosGastos.IntTransaccion = '" & Transaccion & "'" & vbCrLf
                    Strsql += "And TblDetalleDocumentosGastos.IntDocumento  >= " & Docini & vbCrLf
                    Strsql += "And TblDetalleDocumentosGastos.IntDocumento  <= " & DocFin & vbCrLf

                    If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
                    End If
            End Select

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Elimina un rago de documentos contables
    ''' </summary>
    ''' <param name="Comprobante">Número del comprobante contable</param>
    ''' <param name="Docini">Documento inicial</param>
    ''' <param name="DocFin">Documento final</param>
    ''' <remarks>
    ''' <see>
    '''  Cl_EjecutarSQL
    '''  Cl_Funciones
    ''' </see>
    ''' </remarks>
    Public Sub EliminaDocCon(Comprobante As String, Docini As Long, DocFin As Long)
        Dim Documento As Long
        Dim Strsql As String
        Dim Ok As Boolean = False
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Lector As DataTable = New DataTable


        Strsql = "Select Distinct strComprobante as Transaccion" & vbCrLf
        Strsql += ",IntDocumento as Documento" & vbCrLf
        Strsql += "From TblConDetalleDocumentos" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And strComprobante = '" & Comprobante & "'" & vbCrLf
        Strsql += "And IntDocumento  >= " & Docini & vbCrLf
        Strsql += "And IntDocumento  <= " & DocFin & vbCrLf

        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0
        Try
            If Lector.Rows.Count <> 0 Then
                If Cl_FuncionesForms.MensajeInterrogacion("Está seguro que desea eliminar los documentos desde el " & Docini & " hasta " & DocFin, True) Then
                    For J = 0 To Lector.Rows.Count - 1
                        Try
                            Comprobante = Lector.Rows(J)("Transaccion")
                            Documento = Lector.Rows(J)("Documento")
                            If Cl_FuncionesBD.EliminaDocumentoCon(Comprobante, Documento, False, True) Then
                                Ok = True
                            End If
                        Catch ex As Exception

                        End Try
                    Next J
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try
        If Ok Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If

    End Sub
    ''' <summary>
    ''' Elimina los documentos de factura E que estabn en estado cero
    ''' </summary>
    Public Sub EliminarDocumentosDian()
        Dim Strsql As String

        Strsql = "Delete  From TblFacturaE" & vbCrLf
        Strsql += "where IntProceso = 0" & vbCrLf

        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If
    End Sub

    ''' <summary>
    ''' Elimina los documentos de factura E que estabn en estado cero
    ''' </summary>
    Public Sub EliminarDocumentosTemporales()
        Dim Strsql As String

        Strsql = "Delete  From Tbldocumentos" & vbCrLf
        Strsql += "where Inttransaccion in (Select IntIdTransaccion from Tbltransacciones where IntActualizaConsecutivo = 1)" & vbCrLf
        Strsql += " And Intdocumento In ( Select IntDocumento " & vbCrLf
        Strsql += "from TblPendientes "
        Strsql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & ")" & vbCrLf
        Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "AND (Intdocumento NOT IN (SELECT IntDocumento FROM tblFacturaE) " & vbCrLf
        Strsql += "OR (Intdocumento IN ( " & vbCrLf
        Strsql += "SELECT IntDocumento " & vbCrLf
        Strsql += "FROM tblFacturaE where (intProceso < 8 OR intProceso >=92 ))))" & vbCrLf

        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If
    End Sub
    ''' <summary>
    ''' retorna el sql  con los saldos de inventario
    ''' </summary>
    ''' <returns></returns>
    Public Function SqlsaldoInventario() As String
        Dim strSql As String = ""
        Try
            strSql = "Select StrProducto, IntBodega, StrLote, StrColor, IntCantidadFinal as IntCantidadDoc, IntValorFinal as Intvalorunitario " & vbCrLf
            strSql += "From QrySaldosInv" & vbCrLf
            strSql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            strSql += " And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            strSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            strSql += "AND IntCantidadFinal <> 0" & vbCrLf
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
            Return strSql
        End Try
        Return strSql
    End Function
    ''' <summary>
    ''' Retorna el sql con la estructura de importacion de documentos de  hgi para montar los saldos de cartera
    ''' </summary>
    ''' <param name="BoolCXC">indica si la cartera es de Cuentas por pagar</param>
    ''' <returns></returns>
    Public Function SqlSaldosCartera(ByVal BoolCXC As Boolean) As String
        Dim strSql As String = ""
        Try
            strSql = "SELECT  TblDocumentos.IntTransaccion Transaccion
                ,TblDocumentos.IntDocumento Documento
                ,CONVERT(DATE,TblDocumentos.DatFecha) Fecha
                ,TblDocumentos.IntTranAux TransacciónAuxiliar
                , TblDocumentos.IntDocRef DocRef
                ,TblDocumentos.StrTercero Tercero
                ,TblDocumentos.StrDVendedor Vendedor
                ,TblDocumentos.IntBodega Bodega
                ,TblDocumentos.StrSucursal Sucursal 
                ,TblDocumentos.StrCCosto Ccosto
                ,TblDocumentos.StrSubCCosto SubCCosto
                ,TblDocumentos.StrLocal Inmueble 
                ,tbldocumentos.StrReferencia Referencia 
                , 999 as producto
                , 1 as cantidad 
                ,Sum(TblCartera.IntSaldoF) / 1 as Saldo
                ,0 as descuento
                ,TblDocumentos.StrTerceroAux TerceroAuxiliar
                ,TblDocumentos.IntVinculado Dependencia 
                FROM QryCartera as TblCartera
                INNER JOIN TblDocumentos ON TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and  TblCartera.IntDocumento = TblDocumentos.IntDocumento
                LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

            strSql += "where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            strSql += " And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            strSql += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            strSql += "And TblCartera.IntSaldoF <> 0" & vbCrLf
            'se valida si es cuentas por pagar
            If BoolCXC Then
                strSql += " And TblCartera.IntTransaccion IN (Select IntIdTransaccion From TblTransacciones  Where  IntEmpresa = 1 And  IntCxC = 1)" & vbCrLf
            Else
                strSql += " And TblCartera.IntTransaccion IN (Select IntIdTransaccion From TblTransacciones  Where  IntEmpresa = 1 And  IntCxP = 1)" & vbCrLf
            End If

            strSql += "  GROUP BY TblDocumentos.StrTercero 
                      ,TblDocumentos.IntTransaccion
                        ,TblDocumentos.IntDocumento
                        ,TblDocumentos.DatFecha
                        ,TblDocumentos.DatVencimiento
                        , TblDocumentos.IntDocRef
                        ,TblDocumentos.IntTranAux
                        ,TblDocumentos.StrDVendedor
                        ,TblDocumentos.IntBodega
                        ,TblDocumentos.StrSucursal
                        ,TblDocumentos.StrCCosto 
                        ,TblDocumentos.StrSubCCosto
                        ,TblDocumentos.StrLocal
                        ,tbldocumentos.StrReferencia
                        ,TblDocumentos.StrTerceroAux
                        ,TblDocumentos.IntVinculado" & vbCrLf

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
            Return strSql
        End Try
        Return strSql
    End Function
    ''' <summary>
    ''' Eloimina el historico del movimiento desde un año en especifico
    ''' </summary>
    ''' <param name="PAno">año desde el cual se va a eliminar</param>
    Public Sub ProcesoEliminaMovimientoHistorico(ByVal PAno As Integer)
        Dim strSql As String = ""
        Try
            Cl_Funciones.IniciarBarrarProgreso(" ... Eliminando pagos...", True, False)
            'se elimina primero los pagos
            strSql = "Delete TblDocPagos " & vbCrLf
            strSql += "where  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            strSql += "And IntAno <=  " & PAno
            'si se ejecuta correctamente se eliminan los documentos que no tengan pagos asociados
            If Cl_Funciones.EjecutaInstruccion(strSql, 1) = "OK" Then
                Cl_Funciones.PararBarraProgreso()
                Cl_Funciones.IniciarBarrarProgreso(" ... Eliminando documentos...", True, False)
                strSql = "Delete  TblDocumentos " & vbCrLf
                strSql += "where  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                strSql += "And IntAno <=  " & PAno & vbCrLf
                strSql += " and IdSeguridad not in (select  doc.IdSeguridad 
						from TblDocumentos doc
						Inner join TblDetallePagos  det on doc.IntEmpresa =  det.IntEmpresa 
						and doc.IntTransaccion = det.IntTransaccion and Doc.IntDocumento = det.IntDocumento
						Group by  doc.IdSeguridad )"
                If Cl_Funciones.EjecutaInstruccion(strSql, 1) = "OK" Then
                    Cl_Funciones.PararBarraProgreso()
                    If Cl_FuncionesForms.MensajeInterrogacion("Ya se elimino los documentos administrativos, ¿Desea eliminar el  Movimento Contable ?", False) = DialogResult.Yes Then
                        'se elimina el movimiento contable
                        Cl_Funciones.IniciarBarrarProgreso(" ... Eliminando documentos Contables...", True, False)
                        strSql = "Delete TblConDocumentos  " & vbCrLf
                        strSql += "where  IntAno <= " & PAno
                        If Cl_Funciones.EjecutaInstruccion(strSql, 1) = "OK" Then
                            Cl_Funciones.PararBarraProgreso()
                            Cl_FuncionesForms.MensajeInforma("Se realizo el porceso correctamente")
                        End If


                    End If
                End If

            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Public Sub ProcesoEliminaMovimientoHistorico(ByVal PstrBodega As HgiComboTabla, ByVal PBolEliminatTodo As Boolean)
        Dim strSql As String = ""
        Try

            Cl_Funciones.IniciarBarrarProgreso(" ... Eliminando Registros...", True, False)
            'se elimina 
            If PstrBodega.TxtClave.Text = "*" And PBolEliminatTodo = True Then
                strSql = "TRUNCATE TABLE TblBalanzaregistros"
            Else
                strSql = "Delete TblBalanzaregistros " & vbCrLf
                strSql += "where  IntFacturado = IntFacturado" & vbCrLf
                If PBolEliminatTodo = False Then
                    strSql += "and  IntFacturado =  1" & vbCrLf
                End If
                strSql += Cl_FuncionesBD.GetCondCombo(PstrBodega, "IntBodega")
            End If


            If Cl_Funciones.EjecutaInstruccion(strSql, 1) = "OK" Then

            End If
            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Public Sub DesconectarUsuariosAplicativo()
        Cl_Funciones.IniciarBarrarProgreso("Desconectando usuarios", False, False)
        Cl_FuncionesBD.DesconectarUsuarios()
        Cl_Funciones.PararBarraProgreso()
    End Sub

    Public Sub CrearCuota(ByVal Transaccion As String, ByVal FInicial As String, ByVal FFinal As String, ByVal Actualiza_cuota As Boolean)
        Dim LectorDocumentos As DataTable = New DataTable
        Dim LectorPagos As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim CmdPagos As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Strsql As String = ""

		If Actualiza_cuota = False
			Strsql += "SELECT IntDocumento" & vbCrLf
			Strsql += ", IntTotal" & vbCrLf
			Strsql += ", DatVencimiento" & vbCrLf
			Strsql += "FROM TblDocumentos" & vbCrLf
			Strsql += "WHERE inttransaccion = '" & Transaccion & "'" & vbCrLf
			Strsql += "AND Datfecha BETWEEN '" & FInicial & "' AND '" & FFinal & "'" & vbCrLf
			Strsql += "AND IntDocumento NOT IN (" & vbCrLf
			Strsql += "SELECT DISTINCT IntDocumento" & vbCrLf
			Strsql += "FROM QryCartera" & vbCrLf
			Strsql += "WHERE inttransaccion = '" & Transaccion & "'" & vbCrLf
			Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += "And IntSaldoF <> 0)" & vbCrLf

			LectorDocumentos = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Strsql = "SELECT DISTINCT IntDocumento" & vbCrLf
			Strsql += "FROM TblDetallePagos" & vbCrLf
			Strsql += "WHERE inttransaccion = '" & Transaccion & "'" & vbCrLf

			LectorPagos = CmdPagos.SelectSqlDataSet(Strsql, "TB2").Tables("TB2")

			Dim i As Integer
			Dim j As Integer
			Dim documento As String
			Dim bandera As Boolean
			Dim Contador As Integer = 0

			For i = 0 To LectorDocumentos.Rows.Count - 1
				documento = LectorDocumentos.Rows(i)("IntDocumento")
				bandera = False

				If LectorDocumentos.Rows(i)("IntTotal") = 0 Then
					Continue For
				End If

				For j = 0 To LectorPagos.Rows.Count - 1

					'Si el documento ya tiene pago se pasa al siguiente documento
					If documento = LectorPagos.Rows(j)(0) Then
						bandera = True
						Exit For
					End If
				Next
				'Se valida si bandera es verdadera, el documento ya tiene cartera
				If bandera = False Then
					If Cl_FuncionesBD.GetDocumentoCampoByte(Transaccion, documento, "IntCartera") = 1 Then
						Try
							Cl_FuncionesBD.GrabaCuotaDocumento(Transaccion, documento, 1, LectorDocumentos.Rows(i)("DatVencimiento"), LectorDocumentos.Rows(i)("IntTotal"), LectorDocumentos.Rows(i)("IntTotal"), 0, 1)
							Contador += 1
						Catch ex As Exception
						End Try
					End If
				End If
			Next
			Cl_FuncionesForms.MensajeInforma("Se creo la cuota generica de " & Contador & " Documentos")
		Else

			Strsql += "SELECT doc.IntTransaccion, doc.IntDocumento" & vbCrLf
			Strsql += ", doc.IntTotal" & vbCrLf	 
			Strsql += ", doc_cuota.IntValor as Valor_Cuota" & vbCrLf
			Strsql += ", (doc.IntTotal - doc_cuota.IntValor ) as IntDiferencia" & vbCrLf
			Strsql += ", doc_cuota.IntCuota IntCuota" & vbCrLf
			Strsql += "FROM TblDocumentos doc" & vbCrLf
			Strsql += "inner join TblDocumentosCuotas doc_cuota on doc.IntEmpresa = doc_cuota.IntEmpresa and doc.IntTransaccion = doc_cuota.IntTransaccion and doc.IntDocumento = doc_cuota.IntDocumento" & vbCrLf
			Strsql += "WHERE doc.IntTransaccion = '" & Transaccion & "'" & vbCrLf
			Strsql += "And doc.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND doc.DatFecha BETWEEN '" & FInicial & "' AND '" & FFinal & "'" & vbCrLf
			Strsql += "AND doc.IntTotal <> doc_cuota.IntValor" & vbCrLf
			Strsql += "And (doc.IntTotal - doc_cuota.IntValor ) > 0" & vbCrLf

			LectorDocumentos = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim i As Integer
			Dim documento As String
			Dim Diferencia As Double

			For i = 0 To LectorDocumentos.Rows.Count - 1
				documento = LectorDocumentos.Rows(i)("IntDocumento")
				Diferencia = LectorDocumentos.Rows(i)("IntDiferencia")

				Cl_FuncionesBD.ModificarDocumentosCuota(Transaccion, LectorDocumentos.Rows(i)("IntDocumento"), LectorDocumentos.Rows(i)("IntDiferencia"), LectorDocumentos.Rows(i)("IntCuota"))
			Next
			Cl_FuncionesForms.MensajeInforma("Se creo la cuota generica de " & LectorDocumentos.Rows.Count & " Documentos")

			
		End If
        
    End Sub
End Class
