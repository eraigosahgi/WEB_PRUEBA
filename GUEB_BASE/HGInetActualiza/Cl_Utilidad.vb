
Option Strict Off
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports VB = Microsoft.VisualBasic
Imports System.Data
Imports System.Data.OleDb

Public Class Cl_Utilidad

	Public Shared Forma1 As FrmAsistente
	'Dim Forma1 As FrmAsistente
	'Dim FuncionesForms As New Cl_FuncionesForms(FrmAsistente)


	Public Structure Clave
		Dim Campo As String
		Dim Posicion As Integer
		Dim Tipo As String
	End Structure
	Public Structure SLista
		Dim Tabla As String
		Dim Campo As String
		Dim Accion As String
		Dim Tipo As String
		Dim Tamano1 As String
		Dim Resultado As String
	End Structure
	Public Structure SListaArchivos
		Dim Archivo As String
		Dim Carpeta As String
		Dim Resultado As String
	End Structure
	Public Shared Origen As Byte
	Public Shared Lista As New SLista
	Public Shared ListaArchivos As New SListaArchivos
	Public Shared IntItem As Integer
	Dim ArchivoConfig As String




	Public Shared Strsql As String
	Public Shared Item As System.Windows.Forms.ListViewItem
	Public Shared PintTiempoconexionM As Short




	Public Shared PintTiempoconexion As Short
	Public Shared BytCrearBase1 As Byte
	Public Shared ProcesoOk As Boolean
	'Public Shared Posicion1 As Boolean
	Public Shared BolDatosDef As Boolean
	Public Shared BolDatosAgr As Boolean
	Public Shared BolProceso As Boolean
	Public Shared BolLista As Boolean = True
	Public Shared Modelo As String
	Public Shared Datos As String
	Public Shared ModeloDbo As String
	Public Shared DatosDbo As String

	Public Shared Veces As Integer
	Public Shared StrIntercalacion As String = "Modern_Spanish_CI_AS"

	Public Shared Procesos As Integer
	Public Shared HoraI As DateTime
	Public Shared HoraF As DateTime
	Public Shared Version As String
	Public Shared ejecuto As Boolean


















	'UPGRADE_WARNING: El evento ChkConsulta.CheckStateChanged se puede desencadenar cuando se inicializa el formulario. Haga clic aquí para obtener más información: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="88B12AE1-6DE0-48A0-86F1-60C0686C026A"'






	Public Shared Sub QuitarEstad(Ptabla As String)

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Estadisticas...."
		MostrarMensaje()
		Dim Strsql As String
		Dim Tabla As String
		'Dim PIntObjeto As Integer
		Dim Estadistica As String

		Strsql = "SELECT OBJECT_NAME(id) AS [table], name AS [index] "
		Strsql = Strsql & " FROM sysindexes "


		Strsql = "SELECT OBJECT_NAME(id) AS tabla " & vbCrLf
		Strsql += ",name AS Estadistica " & vbCrLf
		Strsql += " FROM sysindexes " & vbCrLf
		If Ptabla <> "" Then
			Strsql += "Where OBJECT_NAME(id) ='" & Ptabla & "'" & vbCrLf
		End If


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Tabla = Lector.Rows(J)("Tabla")
			Try
				Estadistica = Lector.Rows(J)("Estadistica")
			Catch ex As Exception
				Estadistica = ""
			End Try

			If Len(Estadistica) > 0 Then
				If UCase(VB.Left(Tabla, 3)) <> "SYS" Then
					Strsql = "Drop Statistics " & Tabla & "." & Estadistica
					Call EjecutaInstruccion(Strsql, 1, 0)
				Else
					If UCase(Tabla) = "SYSAUDIT" Then
						Strsql = "Drop Statistics " & Tabla & "." & Estadistica
						Call EjecutaInstruccion(Strsql, 1, 0)
					End If
				End If
			End If



		Next J
		Cl_Funciones.PararBarraProgreso()



	End Sub
	Public Shared Sub FijarIntercalacion()

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Estableciendo Intercalacion...."
		MostrarMensaje()
		Dim Strsql As String





		Strsql = "SELECT 'ALTER TABLE ' + o.name + ' ALTER COLUMN ' + C.name + ' ' + " & vbCrLf
		Strsql += "T.name +'(' + CAST(c.length as varchar(4)) + ') COLLATE ' + " & vbCrLf
		Strsql += "'" & StrIntercalacion & "' as Str" & vbCrLf
		Strsql += "from syscolumns C, sysobjects O, systypes T " & vbCrLf
		Strsql += "where (C.collation is not null) and C.id = O.id and c.TYPE = T.TYPE AND" & vbCrLf
		Strsql += "C.XUSERTYPE = T.XUSERTYPE AND o.type = 'U'  " & vbCrLf
		Strsql += "ORDER BY O.NAME" & vbCrLf

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Procesa As Boolean = True
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			Strsql = Lector.Rows(J)("Str")
			Strsql = Cl_FuncionesTexto.ReemplazaCaracter(Strsql, "varchar(-1)", "varchar(Max)")
			If EjecutaInstruccion(Strsql, 1, 1) <> "OK" Then
				J = J
			End If



		Next J





		Cl_Funciones.PararBarraProgreso()



	End Sub





	Public Shared Sub FinalizaHgiNetAdm1()
		If PreparaProceso(0) = False Then
			Exit Sub
		End If
		QuitarRelaciones("")

		Strsql = "Update tbldetalledocumentos" & vbCrLf
		Strsql += "Set tbldetalledocumentos.strdescripcion1 = Null" & vbCrLf
		Strsql += "from tbldetalledocumentos inner join tblproductos on tbldetalledocumentos.strproducto = tblproductos.stridproducto" & vbCrLf
		Strsql += "Where tbldetalledocumentos.strdescripcion1 = tblproductos.strDescripcion" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "insert into TblParametrosContabilidadAdm(IntEmpresa,IntTipo,IntTransaccion,StrLinea,IntValor,IntPorcentaje,StrNaturaleza,StrCuentaPCGA,StrSucursal,StrCCosto,StrSubCCosto,StrDocumento,StrDocRef,StrNit,StrAgrupar,StrDetalle,IntBase,IntVigente,StrVendedor,StrIva,StrCartera,IntCabeza,StrFPago,IntTipoTercero,IntRegimenTercero,IntBase2)" & vbCrLf
		Strsql += "SELECT IntEmpresa,IntTipo,IntTransaccion,StrLinea,IntValor,IntPorcentaje,StrNaturaleza,StrCuenta,StrSucursal,StrCCosto,StrSubCCosto,StrDocumento,StrDocRef,StrNit,StrAgrupar,StrDetalle,IntBase,IntVigente,StrVendedor,StrIva,StrCartera,IntCabeza,StrFPago,IntTipoTercero,IntRegimenTercero,IntBase2" & vbCrLf
		Strsql += "From dblParametrosContabilidad" & vbCrLf
		Strsql += "Where len(strCuenta) > 0" & vbCrLf
		Strsql += "And len(strDocumento) > 0" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "Update tblparametroscontabilidadadm" & vbCrLf
		Strsql += "Set IntCabeza = 1" & vbCrLf
		Strsql += "where intTipo = 3" & vbCrLf
		Strsql += "and StrLinea <> '*'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadadm" & vbCrLf
		Strsql += "Set IntCabeza = 0" & vbCrLf
		Strsql += "where intCabeza <> 1" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tbltransacciones" & vbCrLf
		Strsql += "Set intcausacion = 3" & vbCrLf
		Strsql += "Where intcausacion = 1" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tbltransacciones" & vbCrLf
		Strsql += "Set intcausacion = 1" & vbCrLf
		Strsql += "Where intcausacion = 0" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tbltiposRecibo" & vbCrLf
		Strsql += "Set intidtipoRecibo = 'T' + intidtipoRecibo" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update TbltiposRecibo" & vbCrLf
		Strsql += "Set inttipoReciboAux = 'T' + inttipoReciboAux" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "insert into TblTransacciones(IntEmpresa,IntidTransaccion,StrDescripcion,IntTipoPago,IntVisible,IntFormatoFactura,IntFormato1,IntNit,IntDetalle,IntBase,IntCuenta,IntTerceroDefecto,IntAccion,StrPrefijo,IntTipoReciboAux,IntOperacionDoc,IntInicial,IntFinal,IntDiferencia,IntContFecha,IntCambiar,IntCuadre,intManConsecutivo,IntCausacion,IntBeneficiario)" & vbCrLf
		Strsql += "SELECT IntEmpresa,IntidTipoRecibo,StrDescripcion,IntTipo,IntVisible,IntFormato,IntFormato1,IntNit,IntDetalle,IntBase,IntCuenta,IntTerceroDefecto,IntOperacion,StrPrefijo,IntTipoReciboAux,IntResta,IntInicial,IntFinal,IntDiferencia,IntContFecha,IntCambiar,IntCuadre,intConTConsecutivo,2,IntBeneficiario " & vbCrLf
		Strsql += "FROM TblTiposRecibo" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)



		Strsql = "Update tblParaMetrosContabilidadAdm" & vbCrLf
		Strsql += "set intTransaccion = 'T' + intTransaccion" & vbCrLf
		Strsql += "Where intTipo = 2" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)




		Strsql = "Update tblDocPAgos" & vbCrLf
		Strsql += "set inttipoRecibo = 'T' + inttipoRecibo" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblForPAgos" & vbCrLf
		Strsql = Strsql & " set inttipoRecibo = 'T' + inttipoRecibo" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblDetallePagos" & vbCrLf
		Strsql = Strsql & " set inttipoRecibo = 'T' + inttipoRecibo" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
		Strsql += "Set IntCabeza = 1" & vbCrLf
		Strsql += ",IntValor  = 'Valor'" & vbCrLf
		Strsql += "where IntValor  = 'Banco'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
		Strsql += "Set IntValor  = 'Valor'" & vbCrLf
		Strsql += "where IntValor  = '*'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
		Strsql += "Set StrCuentaPCGA  = '='" & vbCrLf
		Strsql += "where StrCuentaPCGA  = '*'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
		Strsql += "Set StrSucursal  = '='" & vbCrLf
		Strsql += "where StrSucursal  = '*'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
		Strsql += "Set StrCCosto  = '='" & vbCrLf
		Strsql += "where StrCCosto  = '*'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
		Strsql += "Set StrSubCCosto  = '='" & vbCrLf
		Strsql += "where StrSubCCosto  = '*'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)





		Strsql = "Delete From tblParaMetrosContabilidadAdm" & vbCrLf
		Strsql += "Where IntTransaccion not in (Select IntIdTransaccion From TblTransacciones)" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblempresas" & vbCrLf
		Strsql += "Set strformatocantidad = 'n0'" & vbCrLf
		Strsql += ",StrFormatoValor= 'n0'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "update  tblmmparametros" & vbCrLf
		Strsql += "Set strcuentaf = strcuenta" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update TblUsuarios" & vbCrLf
		Strsql += "Set IntEstadoUsuario=1" & vbCrLf
		Strsql += "Where StrIdUsuario = 'admin'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "insert into tbldocumentospago(IntEmpresa,IntTransaccion,IntDocumento,IntForPago,StrDocRef,IntDenominacion,IntCant,IntValorUni,IntValor)" & vbCrLf
		'Strsql += "select IntEmpresa,IntTransaccion,IntDocumento,IntFormaPago1,IntDocumentoPago1,0,1,IntTotal,IntTotal" & vbCrLf
		Strsql += "select IntEmpresa,IntTransaccion,IntDocumento,0,0,0,1,IntTotal,IntTotal" & vbCrLf
		Strsql += "From TblDocumentos" & vbCrLf
		Strsql += "where cast(intEmpresa as nvarchar) + cast(intTransaccion as nvarchar) + cast(intDocumento as nvarchar)" & vbCrLf
		Strsql += "not in (Select cast(intEmpresa as nvarchar) + cast(intTransaccion as nvarchar) + cast(intDocumento as nvarchar) From tbldocumentospago)" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update TblSaldosBancos" & vbCrLf
		Strsql += "Set IntSaldoI=IntSaldoF" & vbCrLf
		Strsql += "Where IntSaldoI = 0" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "insert into tblanos(IntIdAno)" & vbCrLf
		Strsql += " select intano from tblcalendarioadm" & vbCrLf
		Strsql += " where intano not in (Select IntIdano From TblAnos)" & vbCrLf
		Strsql += " Group by intano" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "insert into tblanos(IntIdAno)" & vbCrLf
		Strsql += " select intano from tblcalendarioNom" & vbCrLf
		Strsql += " where intano not in (Select IntIdano From TblAnos)" & vbCrLf
		Strsql += " Group by intano" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)



		'Strsql = "insert Into tblprestamos(Intdocumento,StrEmpleado,StrConcepto,IntAno,IntPeriodo,IntValor,IntCuota,Inttasa)" & vbCrLf
		'Strsql += "select IntDocumento,StrEmpleado,StrConcepto" & vbCrLf
		'Strsql += ",Min(intano) as Ano" & vbCrLf
		'Strsql += ",Min(intPeriodo) as Periodo" & vbCrLf
		'Strsql += ",max(intSaldoanterior) as Valor" & vbCrLf
		'Strsql += ",Max(intCuota) as cuota" & vbCrLf
		'Strsql += ",Max(intTasa) as tasa" & vbCrLf
		'Strsql += "from TblSaldosNom" & vbCrLf
		'Strsql += "Group by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
		'Strsql += "order by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
		'Call EjecutaInstruccion(StrSql, 1, 1)
		Strsql = "Delete" & vbCrLf
		Strsql += "From TblParametrosContabilidadAdm" & vbCrLf
		Strsql += "Where  cast(IntEmpresa as varchar) + '-' + cast(IntTransaccion as varchar)" & vbCrLf
		Strsql += "not in (Select cast(IntEmpresa as varchar) + '-' + cast(IntIdTransaccion as varchar)" & vbCrLf
		Strsql += "From TblTransacciones)" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		If ColocarRelaciones(1) = False Then
			Lista.Tabla = "IR"
			Lista.Campo = "Campos"
			Lista.Accion = "Dato"
			Lista.Tipo = ""
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"
			Muestralista()
		End If

		TerminaProceso(0)


		MsgBox("Proceso Finalizado")
	End Sub
	Public Shared Sub FinalizaHgiNetNom1()
		If PreparaProceso(0) = False Then
			Exit Sub
		End If
		Strsql = "Update tblempresas" & vbCrLf
		Strsql = Strsql & " Set strformatocantidad = 'n0'" & vbCrLf
		Strsql = Strsql & " ,StrFormatoValor= 'n0'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "Update TblUsuarios" & vbCrLf
		Strsql += "Set IntEstadoUsuario=1" & vbCrLf
		Strsql += "Where StrIdUsuario = 'admin'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "insert into tblanos(IntIdAno)" & vbCrLf
		Strsql += " select intano from tblcalendarioNom" & vbCrLf
		Strsql += " where intano not in (Select IntIdano From TblAnos)" & vbCrLf
		Strsql += " Group by intano" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "insert Into tblprestamos(Intdocumento,StrEmpleado,StrConcepto,IntAno,IntPeriodo,IntValor,IntCuota,Inttasa)" & vbCrLf
		Strsql += "select IntDocumento,StrEmpleado,StrConcepto" & vbCrLf
		Strsql += ",Min(intano) as IntAno" & vbCrLf
		Strsql += ",Min(intPeriodo) as IntPeriodo" & vbCrLf
		Strsql += ",max(intSaldoanterior) as IntValor" & vbCrLf
		Strsql += ",Max(intCuota) as Intcuota" & vbCrLf
		Strsql += ",Max(intTasa) as Inttasa Into TblPrestamos" & vbCrLf
		Strsql += "from TblSaldosNom" & vbCrLf
		Strsql += "Group by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
		Strsql += "order by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
		'Call EjecutaInstruccion(StrSql, 1, 1)

		TerminaProceso(0)


		MsgBox("Proceso Finalizado")
	End Sub
	Public Shared Sub PreparaHgiNetAdm()


		Strsql = "EXECUTE sp_rename N'dbo.TblFacturaSerie.IntLocal', N'StrLocal', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblGrupos.IntIdGrupo', N'StrIdGrupo', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 0)
		Strsql = "EXECUTE sp_rename N'dbo.TblGrupos.IntLinea', N'StrLinea', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblLineas.IntIdLinea', N'StrIdLinea', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblLocales.IntIdLocal', N'StrIdLocal', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblLocalesPropietarios.IntLocal', N'StrLocal', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblProductos.IntLinea', N'StrLinea', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblProductos.IntGrupo', N'StrGrupo', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.tblsaldosbancos.IntSaldoB', N'IntSaldoF', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblTransacciones.IntResta', N'IntOperacionDoc', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblTransacciones.IntOperacion', N'IntAccion', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 0)
		Strsql = "EXECUTE sp_rename N'dbo.TblCalendario', N'TblCalendarioAdm'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblComisiones', N'TblComisiones1'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblContactos', N'TblContactos1'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblPagos', N'TblDocPagos'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblParametrosContabilidad', N'dblParametrosContabilidad'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblRegimen', N'TblRegimenTrib'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblInterfaz', N'TblInterfaz1'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblTiposInterfaz', N'TblTiposInterfazAdm'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblConsultas', N'TblConsultas1'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblFormasDePago.IntFormaPago', N'IntIdFormaPago', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblFormasDePago.StrFormaPago', N'StrDescripcion', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update tblDetalleInformes" & vbCrLf
		Strsql += "set intcredeb = 3" & vbCrLf
		Strsql += " where intcredeb = 0" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "delete from tblcalendarioadm" & vbCrLf
		Strsql += "where DatFechaInicial < '1900-01-01'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)







	End Sub
	Public Sub PreparaHgiNetNom()

		Strsql = "EXECUTE sp_rename N'dbo.TblCalendario', N'TblCalendarioNom'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblConceptos', N'TblConceptosNom'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblRegimen', N'TblRegimenLab'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblSaldos', N'TblSaldosNom'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblParametrosContabilidad', N'TblParametrosContabilidadNom'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblEmpleados.IntIdEmpleado', N'StrIdEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblConceptoEmpleado.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblDeducciones.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblEmpleadoEvaluacion.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)
		Strsql = "EXECUTE sp_rename N'dbo.TblEmpleadoProfesion.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblEmpleadosContratos.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblLiquidacion.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblNetos.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblSaldosNom.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblNovedadesG.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblNovedadesP.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblVacaciones.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblNoLiquidables.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "EXECUTE sp_rename N'dbo.TblTiempoLaborado.IntEmpleado', N'StrEmpleado', 'COLUMN'"
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "delete from tblformasdepago"
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "delete from TblVacaciones" & vbCrLf
		Strsql += "Where IntValor = 0" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "select IntDocumento" & vbCrLf
		Strsql += ",StrEmpleado " & vbCrLf
		Strsql += ",StrConcepto" & vbCrLf
		Strsql += ",Min(intano) as IntAno" & vbCrLf
		Strsql += ",Min(intPeriodo) as IntPeriodo" & vbCrLf
		Strsql += ",max(intSaldoanterior) as IntValor" & vbCrLf
		Strsql += ",Max(intCuota) as Intcuota" & vbCrLf
		Strsql += ",Max(intTasa) as Inttasa " & vbCrLf
		Strsql += "Into TblPrestamos" & vbCrLf
		Strsql += "from TblSaldosNom" & vbCrLf
		Strsql += "Group by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
		Strsql += "order by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf

		Call EjecutaInstruccion(Strsql, 1, 1)







	End Sub
	Public Sub PreparaHgiNetIni()
		Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)

		Strsql = "Update tblusuarios"
		Strsql = Strsql & " set strIdusuario = 'adminant'"
		Strsql = Strsql & " where strIdusuario = 'admin'"
		Call EjecutaInstruccion(Strsql, 1, 1)


		QuitarDefaults()
		QuitarRelaciones("")
		QuitarEstad("")
		QuitarTriggers()






	End Sub
	Public Sub PreparaHgiNetFin1()



		Strsql = "Update tblEmpresas" & vbCrLf
		Strsql += "Set IntMargenIzq = 25" & vbCrLf
		Strsql += ",IntMargenDer = 25" & vbCrLf
		Strsql += ",IntMargenInf = 25" & vbCrLf
		Strsql += ",IntMargenSup = 25" & vbCrLf
		Strsql += ",StrFuenteNombre = 'Arial'" & vbCrLf
		Strsql += ",StrFuenteTamano = 6.75" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Cl_Funciones.PararBarraProgreso()
	End Sub











	Private Sub DG1_KeyPress(ByRef KeyAscii As Short)
		If KeyAscii = 13 Then
			System.Windows.Forms.SendKeys.Send("{tab}")
		End If
	End Sub









	Public Shared Function ProcesoDb(ByVal BolModoCascada As Boolean, LstProcesos As System.Windows.Forms.ListView, ByRef PProcesoInicial As Boolean) As Boolean
		Dim ActCascada As Byte
		'se asigna si el porceso esta iniciando

		If BolModoCascada = True Then
			ActCascada = 1
		Else
			ActCascada = 0
		End If

		BolProceso = True
		Procesos = Procesos + 1
		Try
			Forma1.LblCiclo1.Text = "Ciclo: " & Procesos
		Catch ex As Exception

		End Try




		If CamposObligatorios(1) = True Then
			IntItem = 0
			Muestraitem()
			'QuitarRelaciones()
			'QuitarClaves("")
			'valida si el porceso esta iniciando  para quitar los triguer y las vistas
			If PProcesoInicial = True Then
				QuitarTriggers()
				If Version <= "2015200" Then
					'QuitarIndices()
				End If
				'QuitarVistas()
				RevisaVersionInicial()
				PProcesoInicial = False
			End If
			Strsql = "ALTER DATABASE " & Cl_VariablesGlobales.BaseDatosSql & " SET MULTI_USER "
			EjecutaInstruccion(Strsql, 1, 1)
			EliminarTablas()
			EliminarDatosTablasTmp()
			EliminarCampos()
			If LstProcesos.Items.Count = 0 Then
				QuitarRestricciones()
				BuscarCambios(1)
			End If
			If LstProcesos.Items.Count = 0 Then
				ColocarRestrcciones()
				PonerVistas()
				BuscarCambios(2)
			End If
			'ojo se quita porque al crear las tablas daña ña auditoria

			If LstProcesos.Items.Count = 0 Then
				BuscarCambiosPosicion()
			End If
			If LstProcesos.Items.Count = 0 Then
				RevisaVersionesAntesClave()
				PonerClaves()
			End If
			If (LstProcesos.Items.Count = 0 And BolDatosAgr = False) Then
				AgregarDatNuevos()
				CrearMaestrosEmpresas()
			End If
			If LstProcesos.Items.Count = 0 Then
				If (LstProcesos.Items.Count = 0 And BolDatosDef = False) Or Forma1.ChkDatos.CheckState = 1 Then
					'ModificarDatDefault()
				End If
				'Cl_FuncionesBD.InsertaFkTblLotes()

				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Relaciones ......"
				MostrarMensaje()
				If ColocarRelaciones(ActCascada) = False Then
					Lista.Tabla = "IR"
					Lista.Campo = Cl_VariablesGlobales.StrRelacion
					Lista.Accion = "Datos"
					Lista.Tipo = ""
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					Muestralista()
				End If



			End If
			If LstProcesos.Items.Count > 0 Then
				ProcesoOk = False
			Else
				ProcesoOk = True
				RevisaVersionesFinal()
				Cl_FuncionesBD.SetRegistroCampoInteger("IntEstado", 1)
				'Si deja la bd a esta version que es el punto de partida para el nuevo proceso de migracion
				Cl_FuncionesBD.SetRegistroCampoString("IntVersionBd", "2023117")
				Strsql = "Delete From TblInterfaz"
				Call EjecutaInstruccion(Strsql, 1, 1)
			End If
		Else
			ProcesoOk = False
		End If
		Forma1.ChkDatos.Checked = False
		If LstProcesos.Items.Count = 0 Then
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Reduciendo Datos...."
			MostrarMensaje()
			'CompactarDatosSql((TxtDatos.Text))

		End If
		Cl_VariablesGlobales.BarraProgresoMensaje1 = ""
		MostrarMensaje()
		Strsql = "ALTER DATABASE " & Cl_VariablesGlobales.BaseDatosSql & " SET MULTI_USER "
		EjecutaInstruccion(Strsql, 1, 1)
		TerminaProceso(0)
		Cl_Funciones.PararBarraProgreso()
		'BolProceso = True
		If BolProceso = True Then
			If ProcesoOk Then
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Se Realizó el Proceso de Actualización Correctamente "
				Forma1.Timer1.Stop()
				'Cl_FuncionesForms.MensajeSatisfactorio(Cl_VariablesGlobales.BarraProgresoMensaje1)
			Else
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "La base de datos Posee Inconsistencias, Por Favor Comuniquése con nuestra Línea de Atención"
				Cl_FuncionesForms.MensajeCritico(Cl_VariablesGlobales.BarraProgresoMensaje1)



			End If
			Return ProcesoOk
		End If
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "La base de datos Posee Inconsistencias"
		MostrarMensaje()
		Return False


	End Function



	Public Shared Function ValidaBaseUtilidad(ByRef PBase As String) As Boolean
		Return Cl_FuncionesBD.ValidaBases(Forma1.TxtServidorM.Text, Forma1.TxtModelo.Text, Forma1.TxtServidor.Text, Forma1.TxtDatos.Text, Modelo, Datos, ModeloDbo, DatosDbo, PBase)
	End Function
	Public Shared Function PreparaProceso(ByVal PModelo As Byte) As Boolean

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Preparando Proceso"
		MostrarMensaje()


		'Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True)
		PreparaProceso = True
		BolLista = True
		PintTiempoconexionM = 0
		PintTiempoconexion = 0
		With Forma1.LstProcesos1



			.Items.Clear()
			.FullRowSelect = True
			.MultiSelect = False
			.HideSelection = False
		End With

		'System.Windows.Forms.Application.DoEvents()

		Cl_VariablesGlobales.ServidorModelo = Forma1.TxtServidorM.Text
		Cl_VariablesGlobales.BaseDatosModelo = Forma1.TxtModelo.Text
		Cl_VariablesGlobales.ServidorSQL = Forma1.TxtServidor.Text
		'Cl_VariablesGlobales.Compania = Forma1.TxtCompania.Text
		Cl_VariablesGlobales.BaseDatosSql = Forma1.TxtDatos.Text

		'Cl_VariablesGlobales.ModoAut = RgAutenticacion.SelectedIndex
		Cl_VariablesGlobales.ModoAutModelo = Cl_VariablesGlobales.ModoAut

		Cl_VariablesGlobales.BaseDatosAU = Cl_VariablesGlobales.BaseDatosSql & "AU.Dbo.SysAudit"
		'Cl_VariablesGlobales.BaseDatosAU1 = "SysAudit"






		If Cl_FuncionesBD.ConectarBd(0, True) Then
			Cl_FuncionesBD.DesConectarBd(0)
		Else
			Return False
		End If
		Try

			Modelo = "[" & Forma1.TxtServidorM.Text & "]." & Forma1.TxtModelo.Text
			Datos = "[" & Forma1.TxtServidor.Text & "]." & Forma1.TxtDatos.Text
			ModeloDbo = Modelo & ".Dbo."
			DatosDbo = Datos & ".Dbo."



			If Cl_FuncionesBD.ConectarBd(1, False) = False Then
				'a = CStr(MIFuncionesForms.MensajeInterrogacion("Base de Datos No Existe, ¿Desea Crearla?"))
				If Cl_FuncionesForms.MensajeInterrogacion("Base de Datos No Existe, ¿Desea Continuar?", False) = System.Windows.Forms.DialogResult.Yes Then
					BytCrearBase1 = 1
					Cl_FuncionesBD.ConectarBd(4, True)
					'Strsql = "CREATE DATABASE " & Forma1.TxtDatos.Text
					'Call EjecutaInstruccion(Strsql, 4, 1)




				End If
				Return False
			End If
			'se crea la base de datos auditoria
			Cl_FuncionesBD.CrearBdAuditoria(Cl_VariablesGlobales.BaseDatosSql)




			If Cl_Versiones.SetInformacionSistema(Forma1, False) = False Then
				Return False
			End If


			Cl_FuncionesBD.DesConectarBd(1)

			Dim Fecha As Date
			Dim Estado As Byte
			Dim Estacion As String = "Utilidad"

			Fecha = Date.Today
			Estado = 0

            Cl_FuncionesBD.DesconectarUsuariosUtilidad(Estado, Fecha)

            Strsql = "sp_addlinkedserver " & "[" & Forma1.TxtServidorM.Text & "]"
			If EjecutaInstruccion(Strsql, 1, 0) <> "OK" Then
				Strsql = Strsql
			End If
			Strsql = "sp_addlinkedserver " & "[" & Forma1.TxtServidor.Text & "]"
			If EjecutaInstruccion(Strsql, 1, 0) <> "OK" Then

			End If

			If PModelo Then
				Strsql = "sp_addlinkedserver " & "[" & Forma1.TxtServidorM.Text & "]"
				EjecutaInstruccion(Strsql, 0, 0)
				EjecutaInstruccion(Strsql, 1, 0)
				Strsql = "sp_addlinkedserver " & "[" & Forma1.TxtServidor.Text & "]"
				EjecutaInstruccion(Strsql, 0, 0)
				EjecutaInstruccion(Strsql, 1, 0)

				Strsql = "select * from sys.dm_exec_sessions "




			End If
			'Strsql = "ALTER DATABASE " & TxtDatos.Text & " SET SINGLE_USER WITH ROLLBACK IMMEDIATE"
			'If EjecutaInstruccion(StrSql, 1, 1) <> "OK" Then
			'Return False
			'End If


		Catch ex As Exception

		End Try

	End Function
	Public Shared Function TerminaProceso(ByVal PModelo As Byte) As Boolean
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Terminando Proceso"
		MostrarMensaje()
		TerminaProceso = True
		'Strsql = "ALTER DATABASE " & TxtDatos.Text & " SET MULTI_USER "
		'EjecutaInstruccion(StrSql, 1, 1)

	End Function



	Public Sub ContarRegistros(ByVal Eliminar As Boolean)
		Dim IntReg As Double
		Dim IntTotReg1 As Double
		Dim Tabla As String
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Contando Registros"
		MostrarMensaje()

		Strsql = " select Table_Name as Tabla"
		Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
		Strsql = Strsql & " where table_Type= 'BASE TABLE'"
		Strsql = Strsql & " Order by table_Name"

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		Dim Proceso As Boolean

		For J = 0 To Lector.Rows.Count - 1

			Tabla = Lector.Rows(J)("Tabla")
			Proceso = True
			If UCase(VB.Left(Tabla, 4)) = "MSYS" Then
				Proceso = False
			End If

			If UCase(Tabla) = "SWITCHBOARD" Then
				Proceso = False
			End If

			If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
				Proceso = False
			End If
			If UCase(Tabla) = "SYSDIAGRAMS" Then
				Proceso = False
			End If
			If Proceso Then
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Tablas " & J
				MostrarMensaje()
				If Eliminar Then
					Strsql = "delete from " & Tabla
					EjecutaInstruccion(Strsql, 1, 1)
					'IntReg = rs.Fields(0)
					'IntTotReg = IntTotReg + IntReg
				End If

				IntReg = Cl_FuncionesBD.RegistrosTabla(Tabla)
				IntTotReg1 = IntTotReg1 + IntReg
				Lista.Tabla = Tabla
				Lista.Campo = ""
				Lista.Tipo = "Registros"
				Lista.Tamano1 = VB.Format(IntReg, "#,###")
				Lista.Resultado = ""
				Muestralista()
				Forma1.LblItems1.Text = VB.Format(IntTotReg1, "#,###")





			End If



		Next J




	End Sub
	Public Shared Sub EliminarDatosTablasTmp()
		Strsql = "Delete From TblBodegas" & vbCrLf
		Strsql += "Where len(IntIdBodega) = 0" & vbCrLf
		EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "Delete From TblFisicoInf" & vbCrLf
		EjecutaInstruccion(Strsql, 1, 1)
	End Sub
	Public Shared Sub EliminarTablas()
		Dim Tabla As String




		Strsql = "select TABLE_NAME  as Tabla" & vbCrLf
		Strsql += "From " & Datos & ".INFORMATION_SCHEMA.tables" & vbCrLf
		Strsql += "where table_Type= 'BASE TABLE'" & vbCrLf
		Strsql += "And TABLE_NAME not in (" & vbCrLf
		Strsql += "select TABLE_NAME  as Tabla" & vbCrLf
		Strsql += "From " & Modelo & ".INFORMATION_SCHEMA.tables" & vbCrLf
		Strsql += "where table_Type= 'BASE TABLE')" & vbCrLf
		Strsql += "Order by table_Name" & vbCrLf

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Tablas Sobrantes ..."
		MostrarMensaje()

		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Dim Proceso As Boolean
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Tabla = Lector.Rows(J)("Tabla")
			Proceso = True
			If UCase(VB.Left(Tabla, 11)) = "SWITCHBOARD" Then
				Proceso = False
			End If
			If UCase(Tabla) = "DTPROPERTIES" Then
				Proceso = False
			End If
			'If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
			' Proceso = False
			'End If
			If Proceso Then
				Lista.Tabla = Tabla
				Lista.Campo = ""
				Lista.Accion = "Eliminar"
				Muestralista()

				If EliminarTabla(Tabla) = True Then
					MuestraResultadoLista(True)
				Else
					MuestraResultadoLista(False)
				End If

			End If




		Next J


	End Sub

	Public Shared Sub PonerClaves()

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Claves"
		MostrarMensaje()
		'System.Windows.Forms.Application.DoEvents()
		Dim Clave As String
		Dim ClaveAnt As String = ""
		Dim Tabla As String
		Dim TablaAnt As String = ""
		Dim Campo As String
		Dim CampoAnt As String = ""



		Strsql = " select Table_Name as Tabla" & vbCrLf
		Strsql += ",Constraint_name as Clave" & vbCrLf
		Strsql += ",Column_name as Campo" & vbCrLf
		Strsql += " From INFORMATION_SCHEMA.KEY_COLUMN_USAGE"
		'Strsql += " Where Constraint_name = 'PK' + TABLE_NAME" & vbCrLf
		Strsql += " Order By Table_Name,Ordinal_Position "


		Strsql = "SELECT" & vbCrLf
		Strsql += "OBJECT_NAME(ic.OBJECT_ID) AS Tabla" & vbCrLf
		Strsql += ",COL_NAME(ic.OBJECT_ID,ic.column_id) AS Campo" & vbCrLf
		Strsql += ",i.name AS Clave" & vbCrLf
		Strsql += "FROM sys.indexes AS i" & vbCrLf
		Strsql += "INNER JOIN sys.index_columns AS ic" & vbCrLf
		Strsql += "ON i.OBJECT_ID = ic.OBJECT_ID" & vbCrLf
		Strsql += "AND i.index_id = ic.index_id" & vbCrLf
		Strsql += "WHERE(i.is_primary_key = 1)" & vbCrLf
		Strsql += "order by OBJECT_NAME(ic.OBJECT_ID),ic.Index_Column_id" & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Dim X As Integer

		Dim J As Integer
		J = 0
		TablaAnt = Lector.Rows(J)("Tabla")
		CampoAnt = Lector.Rows(J)("Campo")
		ClaveAnt = Lector.Rows(J)("Clave")

		For J = 0 To Lector.Rows.Count - 1
			Tabla = Lector.Rows(J)("Tabla")
			Campo = Lector.Rows(J)("Campo")
			Clave = Lector.Rows(J)("Clave")

			If TablaAnt <> Tabla Then
				X = 1
				If TablaAnt = "TblDocumentosPago" Then
					TablaAnt = TablaAnt
				End If

				If CreaClave(TablaAnt, CampoAnt, ClaveAnt) = False Then
					'J = Lector.Rows.Count - 1
				End If
				ClaveAnt = Clave
				TablaAnt = Tabla
				CampoAnt = Campo

			Else
				If X = 1 Then
					CampoAnt = CampoAnt & "," & Campo
				Else
					CampoAnt = Campo
				End If
			End If
		Next J
		Call CreaClave(TablaAnt, CampoAnt, ClaveAnt)



	End Sub



	Public Shared Sub PonerVistas()
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Vistas"
		MostrarMensaje()
		Dim Strsql As String
		Dim Consulta As String
		Dim Sql As String


		Strsql = "Select StrIdConsulta as Consulta" & vbCrLf
		Strsql += ",Strsql as Sql" & vbCrLf
		Strsql += "From TblConsultas" & vbCrLf
		Strsql += "Order by StrIdConsulta" & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			Consulta = Lector.Rows(J)("Consulta")
			Sql = Lector.Rows(J)("Sql")
			If CrearVista(Consulta, Sql) = False Then
				Sql = Sql
			End If
		Next J
	End Sub

	Public Shared Sub ColocarRestrcciones()

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Restricciones...."
		ColocarRestriccion("TblCalendarioNom", "CK_Numero", "IntEvento >0 and IntEvento<6", "IntEvento", 1)
		ColocarRestriccion("TblEmpleados", "CK_HorasDia", "IntHorasDia >0 ", "IntHorasDia", 8)
		ColocarRestriccion("TblEmpleadosContratos", "CK_Estado", "IntEstado >=0 and IntEstado <=1", "IntEstado", 1)
		ColocarRestriccion("TblTerceros", "CK_TercerosTipoPersona", "IntTipoPersona >=1 and IntTipoPersona <=2", "IntTipoPersona", 1)
		ColocarRestriccion("TblParametrosContabilidadNom", "CK_Naturaleza", "StrNaturaleza >= 0 and StrNaturaleza <=2", "StrNaturaleza", 1)


	End Sub
	Public Shared Sub ColocarRestriccion(ByVal PTabla As String, ByVal PRestriccion As String, ByVal Pcondicion As String, ByVal PCampo As String, ByVal Pdefault As String)
		Dim Msg As String


		Strsql = "update " & PTabla & vbCrLf
		Strsql += "Set " & PCampo & " = " & Pdefault & vbCrLf
		Strsql += "Where not " & Pcondicion & vbCrLf
		EjecutaInstruccion(Strsql, 1, 1)





		Strsql = "ALTER TABLE " & PTabla & vbCrLf
		Strsql += "Add CONSTRAINT [" & PRestriccion & "]" & vbCrLf
		Strsql += "CHECK (" & Pcondicion & ")" & vbCrLf
		If EjecutaInstruccion(Strsql, 1, 0) <> "OK" Then
			Msg = PRestriccion & vbCrLf
			Msg += Pcondicion & vbCrLf
			Lista.Tabla = PTabla
			Lista.Campo = ""
			Lista.Accion = "Restriccion"
			Lista.Tipo = PRestriccion
			Lista.Tamano1 = ""
			Lista.Resultado = Pcondicion
			Muestralista()
		End If
	End Sub
	Private Sub ColocarRestrcciones1()

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Restricciones...."
		MostrarMensaje()
		Dim Strsql As String
		Dim PstrTabla As String
		Dim PIntObjeto As Integer
		Dim PStrObjeto As String
		Dim Condicion As String
		Strsql = "select Name as Defecto" & vbCrLf
		Strsql += ",Parent_Obj as Objeto " & vbCrLf
		Strsql += "from sysobjects "
		Strsql += "Where xtype = 'c'" & vbCrLf

		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			PStrObjeto = CStr(Lector.Rows(J)("Defecto"))
			PIntObjeto = CInt(Lector.Rows(J)("Objeto"))
			PstrTabla = NombreObjeto(PIntObjeto, 0)
			Condicion = CondicionCheck(PStrObjeto, 0)
			Strsql = " ALTER TABLE " & PstrTabla
			Strsql = Strsql & " Add CONSTRAINT [" & PStrObjeto & "]"
			Strsql = Strsql & " CHECK " & Condicion

			Call EjecutaInstruccion(Strsql, 1, 1)



		Next J



	End Sub
	Public Shared Function ValidaRelacion(PRelacion As String) As Boolean
		Try
			Strsql = " select " & vbCrLf
			Strsql += "Table_NAME as Tabla " & vbCrLf
			Strsql += ",CONSTRAINT_NAME as relacion " & vbCrLf
			Strsql += " From INFORMATION_SCHEMA.Table_CONSTRAINTS" & vbCrLf
			Strsql += " Where CONSTRAINT_TYPE = 'FOREIGN KEY'" & vbCrLf
			If PRelacion <> "" Then
				Strsql += "And CONSTRAINT_NAME = '" & PRelacion & "'" & vbCrLf
			End If
			Strsql += " Order by CONSTRAINT_NAME" & vbCrLf




			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Dim Procesa As Boolean = True
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			ValidaRelacion = False
			Dim J As Integer
			J = Lector.Rows.Count
			If J > 0 Then
				ValidaRelacion = True
			End If

		Catch ex As Exception

		End Try

	End Function
	Public Shared Function ValidaClave(PRelacion As String) As Boolean
		Try
			Strsql = " select " & vbCrLf
			Strsql += "Table_NAME as Tabla " & vbCrLf
			Strsql += ",CONSTRAINT_NAME as relacion " & vbCrLf
			Strsql += " From INFORMATION_SCHEMA.Table_CONSTRAINTS" & vbCrLf
			Strsql += " Where CONSTRAINT_TYPE = 'Primary KEY'" & vbCrLf
			If PRelacion <> "" Then
				Strsql += "And CONSTRAINT_NAME = '" & PRelacion & "'" & vbCrLf
			End If
			Strsql += " Order by CONSTRAINT_NAME" & vbCrLf




			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Dim Procesa As Boolean = True
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			ValidaClave = False
			Dim J As Integer
			J = Lector.Rows.Count
			If J > 0 Then
				ValidaClave = True
			End If

		Catch ex As Exception

		End Try

	End Function
	Public Shared Sub QuitarRelaciones(PTabla As String)
		Try


			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Relaciones...."
			MostrarMensaje()
			Dim Tabla As String
			Dim Relacion As String
			Strsql = " select " & vbCrLf
			Strsql += "Table_NAME as Tabla " & vbCrLf
			Strsql += ",CONSTRAINT_NAME as relacion " & vbCrLf
			Strsql += " From INFORMATION_SCHEMA.Table_CONSTRAINTS" & vbCrLf
			Strsql += " Where CONSTRAINT_TYPE = 'FOREIGN KEY'" & vbCrLf
			If PTabla <> "" Then
				Strsql += "And CONSTRAINT_NAME like '%" & PTabla & "%'" & vbCrLf
				Strsql += " or Table_NAME = '" & PTabla & "'" & vbCrLf
			End If
			Strsql += " Order by CONSTRAINT_NAME" & vbCrLf




			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Dim Procesa As Boolean = True
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")


			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				Tabla = Lector.Rows(J)("Tabla")
				Procesa = True
				Relacion = Lector.Rows(J)("Relacion")
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Relaciones...." & Relacion
				MostrarMensaje()
				If UCase(VB.Left(Tabla, 4)) = "MSYS" And UCase(VB.Left(Tabla, 12)) = "DTPROPERTIES" Then
					Procesa = False
				End If
				If VB.Left(Relacion, 2) = "CK" Then
					Procesa = False
				End If
				If Procesa Then
					Strsql = "ALTER TABLE " & Tabla
					Strsql = Strsql & " DROP CONSTRAINT [" & Relacion & "]"
					Call EjecutaInstruccion(Strsql, 1, 1)

				End If
				'Vvalor = 

			Next J

		Catch ex As Exception

		End Try

	End Sub

	Public Shared Sub QuitarDefaults()
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Defaults...."
		MostrarMensaje()
		QuitarConstraint("d")
	End Sub
	Public Shared Sub QuitarRestricciones()
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Defaults...."
		MostrarMensaje()
		QuitarConstraint("c")

	End Sub
	Public Shared Sub QuitarConstraint(PTipo As String)

		Dim Strsql As String
		Dim PstrTabla As String
		Dim PIntObjeto As Integer
		Dim PStrObjeto As String
		Strsql = "select Name as Defecto" & vbCrLf
		Strsql += ",Parent_Obj as Objeto " & vbCrLf
		Strsql += "from sysobjects "
		Strsql += "Where xtype = '" & PTipo & "'" & vbCrLf
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			PStrObjeto = CStr(Lector.Rows(J)("Defecto"))
			PIntObjeto = CInt(Lector.Rows(J)("Objeto"))
			PstrTabla = NombreObjeto(PIntObjeto, 1)
			Strsql = " ALTER TABLE " & PstrTabla
			Strsql = Strsql & " Drop CONSTRAINT [" & PStrObjeto & "]"
			'Strsql = Strsql & " Drop CONSTRAINT " & PIntObjeto
			Call EjecutaInstruccion(Strsql, 1, 1)
		Next J
	End Sub

	Private Sub QuitarAutonum()

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Autonumericos...."
		MostrarMensaje()
		Dim Strsql As String
		Dim PTabla As String
		Dim PCampo As String
		Strsql = "select Table_name as Tabla ,column_name as Campo" & vbCrLf
		Strsql += "from information_schema.columns" & vbCrLf
		Strsql += "where columnproperty(object_id(table_name), column_name, 'IsIdentity') = 1" & vbCrLf

		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			PTabla = Lector.Rows(J)("Tabla")
			PCampo = Lector.Rows(J)("Campo")
			QuitarClaves(PTabla)
			EliminaCampo(PTabla, PCampo)




		Next J



	End Sub
	Public Shared Function QuitarDefaultTabla(ByVal PstrTabla As String) As Boolean
		Dim Strsql As String
		Dim PIntObjeto As Integer
		Dim PStrObjeto As String

		PIntObjeto = CodigoObjeto(PstrTabla)
		Strsql = "select Name as Defecto" & vbCrLf
		Strsql += ",Parent_Obj as Objeto" & vbCrLf
		Strsql += "from sysobjects where xtype = 'd'" & vbCrLf
		Strsql += "And Parent_Obj = " & PIntObjeto & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			PStrObjeto = CStr(Lector.Rows(J)("Defecto"))
			PIntObjeto = CInt(Lector.Rows(J)("Objeto"))
			PstrTabla = NombreObjeto(PIntObjeto, 1)
			Strsql = " ALTER TABLE " & PstrTabla
			Strsql = Strsql & " Drop CONSTRAINT [" & PStrObjeto & "]"


			If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
				QuitarDefaultTabla = True
			Else
				QuitarDefaultTabla = False
			End If




		Next J

	End Function
	Public Shared Function QuitarDefaultCampo(ByVal PstrTabla As String, ByVal PstrCampo As String, PTodaTablas As Boolean) As Boolean
		Dim Strsql As String
		QuitarDefaultCampo = False
		Strsql = " ALTER TABLE " & PstrTabla
		Strsql = Strsql & " Drop CONSTRAINT " & "DF_" & PstrTabla & "_" & PstrCampo
		If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
			QuitarDefaultCampo = True
		Else
			If PTodaTablas Then
				QuitarDefaultCampo = QuitarDefaultTabla(PstrTabla)
			End If

		End If
	End Function
	Public Shared Sub RevisaVersionInicial()
		If Forma1.ChkNoValidar1.Checked Then
			Exit Sub
		End If
		If BytCrearBase1 = 1 Then
			Exit Sub
		End If


		If Version < "20134000" Then

			'Quitarestad()


			If ValidaTabla(1, "TblPlanContablePCGA", "TblPlanContable", True) = False Then
			End If


			If ValidaCampoTabla("TblBancos", "StrCuentaPCGA", "StrCtaContable", True, True) = False Then
			End If
			If ValidaCampoTabla("TblConceptosPago", "StrCuentaPCGA", "StrCtaContable", True, True) = False Then
			End If
			If ValidaCampoTabla("TblConDetalleDocumentos", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
			End If

			If ValidaCampoTabla("TblDetalleDocumentosGastos", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
			End If
			If ValidaCampoTabla("TblDetallePagos", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
			End If

			'If ValidaCampoTabla("TblInterfaz", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
			'End If
			If ValidaCampoTabla("TblParametrosContabilidadAdm", "StrCuentaPCGA", "StrCuenta", True, False) = False Then
			End If
			If ValidaCampoTabla("TblParametrosContabilidadNom", "StrCuentaPCGA", "StrCuenta", True, False) = False Then
			End If
		End If

		If Version <= "2017610" Then


			Strsql = "CREATE TABLE [dbo].[TblImagenes](" & vbCrLf
			Strsql += "[IntEmpresa] [smallint] NOT NULL," & vbCrLf
			Strsql += "[StrTabla] [varchar](50) NOT NULL," & vbCrLf
			Strsql += "[StrIdCodigo] [varchar](50) NOT NULL," & vbCrLf
			Strsql += "[IntOrden] [int] NOT NULL," & vbCrLf
			Strsql += "[StrDescripcion] [varchar](200) NULL," & vbCrLf
			Strsql += "[Imagen] [varbinary](max) NULL," & vbCrLf
			Strsql += "[StrArchivo] [varchar](200) NOT NULL," & vbCrLf
			Strsql += "[DatFechaAct] [datetime] NULL)" & vbCrLf

			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "ALTER TABLE dbo.TblImagenes ADD IntEmpresa smallint NOT NULL CONSTRAINT DF_TblImagenes_IntEmpresa_1 DEFAULT ((1))" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblImagenes (IntEmpresa,StrTabla,StrIdCodigo,IntOrden,Imagen,StrArchivo)" & vbCrLf
			Strsql += "Select 1,'TblProductos',StrIdProducto,0,Foto,'' from TblProductos" & vbCrLf
			Strsql += " where StrIdProducto not in(select StrIdCodigo from TblImagenes where Strtabla= 'TblProductos' and IntOrden =0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblImagenes (IntEmpresa,StrTabla,StrIdCodigo,IntOrden,Imagen,StrArchivo)" & vbCrLf
			Strsql += "Select 1,'TblTerceros',StrIdTercero,0,Foto,'' from TblTerceros" & vbCrLf
			Strsql += "where StrIdTercero not in(select StrIdCodigo from TblImagenes where Strtabla= 'TblTerceros' and IntOrden =0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblImagenes (IntEmpresa,StrTabla,StrIdCodigo,IntOrden,Imagen,StrArchivo)" & vbCrLf
			Strsql += "Select IntEmpresaAd,'TblUsuarios',StrIdUsuario,0,ImgUsuario,'' from TblUsuarios" & vbCrLf
			Strsql += " where StrIdUsuario not in(select StrIdCodigo from TblImagenes where Strtabla= 'TblUsuarios' and IntOrden =0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblImagenes (IntEmpresa,StrTabla,StrIdCodigo,IntOrden,Imagen,StrArchivo)" & vbCrLf
			Strsql += "Select IntEmpresaE,'TblEmpleados',StrIdEmpleado,0,Foto,'' from TblEmpleados" & vbCrLf
			Strsql += "where StrIdEmpleado not in(select StrIdCodigo from TblImagenes where Strtabla= 'TblEmpleados' and IntOrden= 0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblImagenes (IntEmpresa,StrTabla,StrIdCodigo,IntOrden,Imagen,StrArchivo)" & vbCrLf
			Strsql += "Select 1,'TblAreas',StrIdArea,0,FotoArea,'' from TblAreas" & vbCrLf
			Strsql += "	where StrIdArea not in(select StrIdCodigo from TblImagenes where Strtabla= 'TblAreas' and IntOrden= 0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblDescuentoFin (IntEmpresa,IntTransaccion,IntDocumento,DatFeclDescuentoFin,IntPorDescuentoFin)" & vbCrLf
			Strsql += "Select TblDocumentos.IntEmpresa,TblDocumentos.IntTransaccion,TblDocumentos.IntDocumento,TblDocumentos.DatFeclDescuentoFin,TblDocumentos.IntPorDescuentoFin" & vbCrLf
			Strsql += "From TblDocumentos" & vbCrLf
			Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Strsql += "LEFT JOIN TblDescuentoFin ON TblDocumentos.IntEmpresa = TblDescuentoFin.IntEmpresa and TblDocumentos.IntTransaccion = TblDescuentoFin.IntTransaccion and TblDocumentos.Intdocumento = TblDescuentoFin.IntDocumento" & vbCrLf
			Strsql += "Where IntDescuentoFin=1" & vbCrLf
			Strsql += "And TblDocumentos.IntDocumento not in(select IntDocumento from TblDescuentoFin)" & vbCrLf
			Strsql += "And TblDocumentos.IntPorDescuentoFin<>0" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "2018803" Then
			Strsql = "drop table TblDocumentosAnexos" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "Update TblTransacciones" & vbCrLf
			Strsql += "set IntPagoF3 = 1" & vbCrLf
			Strsql += "Where IntPuntoVenta = 1" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If


		If Version <= "2021210" Then
			QuitarClaves("TblDescuentoFin")
		End If

		If Version < "2021310" Then
			QuitarRelaciones("TblDetalleDocumentos")
			QuitarClaves("TblDetalleDocumentos")
			QuitarClaves("TblFisico")
			QuitarClaves("TblFisicoInf")
		End If

		'se valida si en el formulario esta la opcion pra reiniciar el indice seleccionada
		If Forma1.ChkReiniciaIndices.Checked Then
			Strsql = " DBCC CHECKIDENT (TblDetalleDocumentos, RESEED, 0)"
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = " DBCC CHECKIDENT (TblConDetalleDocumentos, RESEED, 0)"
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		'se valida si tiene activo para que reasigne las claves, de este modo loque se hace es que se quitan las claves primarias de todas las tablas
		If Forma1.ChkReasignarClaves.Checked Then
			QuitarRelaciones("")
			QuitarClaves("")
		End If
		'se valida si la version es inferior a 2021219 para quitar la clave de tblproductostercero
		If Version <= "2021219" Then
			QuitarClaves("TblProductosTercero")
		End If
		If Version <= "2021411" Then
			QuitarClaves("TblNovedadesDocumentos")
			QuitarClaves("TblReferenciasTercero")
		End If


		If Version <= "2022110" Then
			QuitarClaves("TblParametrosMesas")
			QuitarRelaciones("TblEcommerceEntrega")
		End If

		If Version <= "2022310" Then
			QuitarRelaciones("TblTransportadoras")
			QuitarClaves("TblTransportadoras")
			QuitarRelaciones("TblEcommerceEntrega")
		End If
		'se valida si la version es inferior a la 2022.3rev4 para que quite la clave primaria dela tabla promociones
		If Version <= "2022314" Then
			QuitarRelaciones("TblPromocion")
			QuitarClaves("TblPromocion")
		End If

        If Version <= "2022410" Then
            QuitarRelaciones("TblDocumentosAnexos")

        End If

		If Version < "2023210" Then
			QuitarRelaciones("")
			QuitarClaves("")
		End If

        If Version = "2023210" Then
            QuitarRelaciones("TblPresupuesto")
            QuitarClaves("TblPresupuesto")
            QuitarRelaciones("TmpInforme")
            QuitarClaves("TmpInforme")
            QuitarRelaciones("TmpInforme1")
            QuitarClaves("TmpInforme1")
            QuitarRelaciones("TmpInforme2")
            QuitarClaves("TmpInforme2")
            QuitarRelaciones("TblDetalleInformes")
            QuitarClaves("TblDetalleInformes")
            QuitarRelaciones("TblPresupuestoCon")
            QuitarClaves("TblPresupuestoCon")
            QuitarRelaciones("TblInformes")
            QuitarClaves("TblInformes")
            QuitarRelaciones("TblReferenciasTercero")
            QuitarClaves("TblReferenciasTercero")
        End If

    End Sub
	Public Shared Sub RevisaVersionesFinal()

		Dim Strsql As String

		If Version <= "20142000" Then
			Cl_Utilidad.CreaCampoCia("TblProgramas", "intNroCompanias", "int", 0, False, 1, False, 0)
			Cl_Utilidad.CreaCampoCia("TblProgramas", "intNroEmpresas", "int", 0, False, 1, False, 0)
			Cl_Utilidad.CreaCampoCia("TblCompanias", "IntCodLicencia", "int", 0, False, 1, False, 0)
		End If
		'se crea campos en el dat independiente de la version TblLicencias StrValidacionCrm
		Cl_Utilidad.CreaCampoCia("TblProgramas", "StrValidacionCrm", "Ntext", 50, True, "IuZ800fjTNLAetcxNVsCcQ==", False, 0)
		Cl_Utilidad.CreaCampoCia("TblProgramas", "StrUltVerificacionCrm", "Ntext", 50, True, "IuZ800fjTNLAetcxNVsCcQ==", False, 0)
		Cl_Utilidad.CreaCampoCia("TblLicencias", "StrUltValidacion", "Ntext", 50, True, "IuZ800fjTNLAetcxNVsCcQ==", False, 0)
		Cl_Utilidad.CreaCampoCia("TblLicencias", "StrVigenciaValidacion", "Ntext", 50, True, "IuZ800fjTNLAetcxNVsCcQ==", False, 0)


		If Version < "201125" Then
			Strsql = "Update TblParametrosComisiones " & vbCrLf
			Strsql += "Set IntComVenta = IntComVenta / 100"
			Strsql += ",IntComRecaudo1 = IntComRecaudo1 / 100"
			Strsql += ",IntComRecaudo2 = IntComRecaudo2 / 100"
			Strsql += ",IntComRecaudo3 = IntComRecaudo3 / 100"
			Strsql += ",IntComRecaudo4 = IntComRecaudo4 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblLineas Set TblLineas.IntPorcentaje = TblLineas.IntPorcentaje / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblGrupos Set IntPorcentaje = IntPorcentaje / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "Update TblIvas Set TblIvas.IntValor = TblIvas.IntValor / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblRetencionFte Set TblRetencionFte.IntPorcentaje = TblRetencionFte.IntPorcentaje / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblRetencionFte Set TblRetencionFte.IntPorcentajePn = TblRetencionFte.IntPorcentajePn / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblRetencionFte Set TblRetencionFte.IntPorcentajeIca = TblRetencionFte.IntPorcentajeIca / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblAnos Set TblAnos.IntValPensionE = TblAnos.IntValPensionE / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValSaludE = TblAnos.IntValSaludE / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValSalud = TblAnos.IntValSalud / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValPension = TblAnos.IntValPension / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValCC = TblAnos.IntValCC / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValICBF = TblAnos.IntValICBF / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValSena = TblAnos.IntValSena / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValEsap = TblAnos.IntValEsap / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblAnos Set TblAnos.IntValMinE = TblAnos.IntValMinE / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTarifasArp Set TblTarifasArp.IntValor = TblTarifasArp.IntValor / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblRetRegimen Set TblRetRegimen.IntRetIva = TblRetRegimen.IntRetIva / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblRetRegimen Set TblRetRegimen.IntRetIvaSubTotal = TblRetRegimen.IntRetIvaSubTotal / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblRetFuente Set TblRetFuente.IntPorcentaje = TblRetFuente.IntPorcentaje / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro1 = TblTransacciones.IntPorValParametro1 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro2 = TblTransacciones.IntPorValParametro2 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro3 = TblTransacciones.IntPorValParametro3 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro4 = TblTransacciones.IntPorValParametro4 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblLocales Set TblLocales.IntCoef1 = TblLocales.IntCoef1 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblLocales Set TblLocales.IntCoef2 = TblLocales.IntCoef2 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblLocales Set TblLocales.IntCoef3 = TblLocales.IntCoef3 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblLocales Set TblLocales.IntCoef4 = TblLocales.IntCoef4 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblLocales Set TblLocales.IntCoef5 = TblLocales.IntCoef5 / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTerceros Set TblTerceros.IntDescuento = TblTerceros.IntDescuento / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblDocumentos Set TblDocumentos.IntporDescuentoFin = TblDocumentos.IntporDescuentoFin / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblProductos Set TblProductos.IntPorcentaje = TblProductos.IntPorcentaje / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblPlanContablePCGA Set IntPorcentaje = IntPorcentaje / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblEmpresas Set TblEmpresas.IntTasaInteres = TblEmpresas.IntTasaInteres / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblCalendarioAdm Set TblCalendarioAdm.IntTasa = TblCalendarioAdm.IntTasa/ 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblDetalleDocumentos Set TblDetalleDocumentos.IntPorDescuento = TblDetalleDocumentos.IntPorDescuento / 100"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)






		End If

		If Version < "201128" Then
			Strsql = "Update TblDetalleDocumentos " & vbCrLf

			Strsql += "Set IntDocRefD = StrSerie" & vbCrLf
			Strsql += "Where Isnumeric(StrSerie) = 1" & vbCrLf
			Strsql += "And StrSerie  Not Like '%.%'"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			'Strsql += "And IsNumeric(strnit) = 0"
		End If

		If Version < "201129" Then
			Strsql = "Update TblProductosTercero" & vbCrLf
			Strsql += "Set intdescuento = intdescuento / 100" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If
		If Version < "2011315" Then

			Strsql = "Update TblEmpleadosContratos" & vbCrLf
			Strsql += "Set TblEmpleadosContratos.intEstado = 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblEmpleadosContratos" & vbCrLf
			Strsql += "Set TblEmpleadosContratos.intEstado = TblEmpleados.intEstado" & vbCrLf
			Strsql += "From  TblEmpleadosContratos" & vbCrLf
			Strsql += "Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If
		If Version < "201214" Then

			Strsql = "Update tblempleadoscontratos" & vbCrLf
			Strsql += "Set tblempleadoscontratos.StrTipoCotizante = tblempleados.StrTipoCotizante" & vbCrLf
			Strsql += "From TblEmpleadosContratos" & vbCrLf
			Strsql += "inner join TblEmpleados on TblEmpleadosContratos.StrEmpleado = tblempleados.StrIdEmpleado" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
		End If

		If Version < "201217" Then




			Strsql = "Insert into TblVacacionesDet(StrEmpleado,IntContrato,IntPeriodo,IntSecuencia,DatFechaInicialD,DatFechaFinalD,DatFechaRegreso,IntDiasDisfrutados,IntDiasCompensados,IntValorDis,IntValorCom,IntValorP1,IntValorP2,IntValorP3,IntBase)" & vbCrLf
			Strsql += "Select StrEmpleado,IntContrato,IntPeriodo,1,DatFechaInicialD1,DatFechaFinalD1,DatFechaFinald1 + 1,IntDiasDisfrutados1,IntDiasLaborados1,IntValor1,IntValorLab1,IntValorP11,IntValorP21,IntValorP31,IntBase1" & vbCrLf
			Strsql += "From TblVacaciones" & vbCrLf
			Strsql += "Where IntValor1 > 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 0)
		End If
		If Version <= "201219" Then
			Strsql = "Update TblAsambleas" & vbCrLf
			Strsql += "Set intQuorum = intQuorum / 100" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Strsql = "Update TblTerceros" & vbCrLf

			Strsql += "Set StrNombreComercial = StrDato1" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If

		If Version <= "2012305" Then
			Strsql = "update TblTerceros" & vbCrLf
			Strsql += "Set StrTipoid = 'CC'" & vbCrLf
			Strsql += "Where StrTipoid = 'C'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "update TblTerceros" & vbCrLf
			Strsql += "Set StrTipoid = 'CE'" & vbCrLf
			Strsql += "Where StrTipoid = 'E'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "update TblTerceros" & vbCrLf
			Strsql += "Set StrTipoid = 'DI'" & vbCrLf
			Strsql += "Where StrTipoid = 'M'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "update TblTerceros" & vbCrLf
			Strsql += "Set StrTipoid = 'NI'" & vbCrLf
			Strsql += "Where StrTipoid = 'N'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "update TblTerceros" & vbCrLf
			Strsql += "Set StrTipoid = 'NI'" & vbCrLf
			Strsql += "Where len(StrTipoid) = 1" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		End If

		If Version <= "20124101" Then

			Strsql = "update TblEmpleados" & vbCrLf
			Strsql += "Set StrCiudadLab = StrCiudadNac" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		End If

		If Version <= "20132203" Then

			Strsql = "update TblRetRegimen" & vbCrLf
			Strsql += "Set IntTerceroResp07 = 1" & vbCrLf
			Strsql += "Where IntPersonaReg = 2" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "update TblTerceros" & vbCrLf
			Strsql += "Set IntResp07 = 1" & vbCrLf
			Strsql += "Where IntTipoPersona = 2" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)



		End If

		If Version <= "20134100" Then

			Strsql = "update TblPlanContablePCGA" & vbCrLf
			Strsql += "Set StrCuentaEQ = StrIdCuenta" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)



			Strsql = "update TblBancos" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblConceptosPago" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblConDetalleDocumentos" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblDetalleDocumentosGastos" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblDetallePagos" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblInterfaz" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblParametrosContabilidadAdm" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			Strsql = "update TblParametrosContabilidadNom" & vbCrLf
			Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)


		End If

		If Version <= "20141100" Then
			Strsql = "update TblConceptosNom" & vbCrLf
			Strsql += "Set IntHaceBase10 = IntHaceBase9" & vbCrLf
			Strsql += ",IntHaceBaseH10 = IntHaceBaseH9" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If


		If Version <= "20143000" Then
			Strsql = "Insert into TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "SELECT 8,'HGINET Servicios'" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

		End If
		If Version <= "20143110" Then

			Strsql = "update TblDetalleInformes" & vbCrLf
			Strsql += "Set StrCInicialNIIF = StrCInicial" & vbCrLf
			Strsql += ",StrCFinalNIIF = StrCFinal" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "update TblConActivos" & vbCrLf
			Strsql += "Set StrCuentaActivoNiif = StrCuentaActivo" & vbCrLf
			Strsql += ",StrCuentaDepNiif = StrCuentaDep" & vbCrLf
			Strsql += ",StrCuentaGastoNiif = StrCuentaGasto" & vbCrLf
			Strsql += ",IntVidaUtilNiif = IntTiempo" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		End If

		If Version <= "20153000" Then
			Strsql = "Insert into TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "SELECT 11,'HGINet Servicios Web'" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

			Strsql = "Insert into TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "SELECT 12,'HGINet On Line'" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

			Strsql = "Delete From TblAplicativos" & vbCrLf
			Strsql += "Where IdAplicativo > 4 and IdAplicativo < 10" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

		End If

		If Version < "20165" Then
			Strsql = "update TblDetallePagos" & vbCrLf
			Strsql += "Set StrCuentaPCGA = '0'" & vbCrLf
			Strsql += "where strcuentapcga" & vbCrLf
			Strsql += "not in (Select stridcuenta from tblplancontablepcga)" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "update TblDetallePagos" & vbCrLf
			Strsql += "Set StrCuentaNIIF = '0'" & vbCrLf
			Strsql += "where StrCuentaNiif" & vbCrLf
			Strsql += "not in (Select stridcuenta from tblplancontableNIIF)" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If


		If Version <= "20162000" Then

			Strsql = "Insert into TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "SELECT 10,'HGInet Movil'" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

			Strsql = "Insert into TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "SELECT 11,'HGInet Servicios Web'" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

			Strsql = "Insert into TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "SELECT 12,'HGInet Smart'" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

			Strsql = "Update TblAplicativos(idAplicativo,Aplicatvo)" & vbCrLf
			Strsql += "Set Aplicativo = 'HGInet Smart'" & vbCrLf
			Strsql += "Where Aplicativo = 12" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

			Strsql = "Delete From TblAplicativos" & vbCrLf
			Strsql += "Where IdAplicativo > 4 and IdAplicativo < 10" & vbCrLf
			EjecutaInstruccion(Strsql, 2, 0)

		End If

		If Version <= "20170000" Then
			Strsql = "Update TblOpciones" & vbCrLf
			Strsql += "Set Aplicacion = left(IdOpcion,1)"
			Strsql += "Where Aplicacion = 0" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "20172200" Then
			Strsql = "Update TblTransacciones" & vbCrLf
			Strsql += "set tbltransacciones.IntSoloNeto =[Tblempresas].[IntSoloNetoCxC]" & vbCrLf
			Strsql += "from tbltransacciones" & vbCrLf
			Strsql += "inner join TblEmpresas on tblempresas.IntIdEmpresa=tbltransacciones.IntEmpresa" & vbCrLf
			Strsql += "where tbltransacciones.IntCxC=1" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "Update TblTransacciones" & vbCrLf
			Strsql += "set tbltransacciones.IntSoloNeto =[Tblempresas].[IntSoloNetoCxp]" & vbCrLf
			Strsql += "from tbltransacciones" & vbCrLf
			Strsql += "inner join TblEmpresas on tblempresas.IntIdEmpresa=tbltransacciones.IntEmpresa" & vbCrLf
			Strsql += "where tbltransacciones.IntCxP=1" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If


		If Version <= "2017313" Then
			Strsql = "INSERT INTO TblTipoContrato (IntIdTipoContrato,StrDescripcionTipoContrato)" & vbCrLf
			Strsql += "VALUES (4 ,'Convenio Ejecución Sindical')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "2017314" Then

			Strsql = "INSERT INTO TblTareasTipos (StrIdTipoTarea,StrDescripcion,IntEstado,IntFormUsuarios,IntFormTerceros)" & vbCrLf
			Strsql += "VALUES ('1', 'Copia de seguridad de la base de datos', 1, 0, 0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTipos (StrIdTipoTarea,StrDescripcion,IntEstado,IntFormUsuarios,IntFormTerceros)" & vbCrLf
			Strsql += "VALUES ('2', 'Limpieza de base de datos', 1, 0, 0)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTipos (StrIdTipoTarea,StrDescripcion,IntEstado,IntFormUsuarios,IntFormTerceros)" & vbCrLf
			Strsql += "VALUES ('3', 'Envío de informe por e-mail', 1, 1, 1)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTipos (StrIdTipoTarea,StrDescripcion,IntEstado,IntFormUsuarios,IntFormTerceros)" & vbCrLf
			Strsql += "VALUES ('4', 'Notificaciones', 0, 1, 1)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTiposParametros (StrIdTipoTarea,StrParametro,StrTipoDato,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('1', 'ruta', 'string', 'Ruta de almacenamiento de la copia de seguridad')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTiposParametros (StrIdTipoTarea,StrParametro,StrTipoDato,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('3', 'informe', 'string', 'Informe')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTiposParametros (StrIdTipoTarea,StrParametro,StrTipoDato,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('3', 'plantilla', 'string', 'Plantilla')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTiposParametros (StrIdTipoTarea,StrParametro,StrTipoDato,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('3', 'usuario', 'string', 'Usuario')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblTareasTiposParametros (StrIdTipoTarea,StrParametro,StrTipoDato,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('3', 'empresa', 'int', 'Empresa')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblFrecuencias (StrIdFrecuencia,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('cron', 'Cronómetro')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblFrecuencias (StrIdFrecuencia,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('dia', 'Díaria')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblFrecuencias (StrIdFrecuencia,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('mes', 'Mensual')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)

			Strsql = "INSERT INTO TblFrecuencias (StrIdFrecuencia,StrDescripcion)" & vbCrLf
			Strsql += "VALUES ('sem', 'Semanal')" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "2017314" Then
			ActualizaValorDescuentoFin()
		End If

		If Version < "2018120" Then

			Strsql = "Update TblDocumentos" & vbCrLf
			Strsql += "set intAnoCartera =intAno" & vbCrLf
			Strsql += ", intPeriodoCartera =intPeriodo" & vbCrLf
			Strsql += "from TblDocumentos" & vbCrLf

			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "2018212" Then
			Strsql = "INSERT INTO TblParametrosCorreo (IntIdEmpresa,StrTipoCorreo,StrmailEnvio,StrmailEnvioNombre,StrCuentaEnvio,IntPuertoEnvio,StrPwdmailEnvio,StrHostEnvio,BitSSlEnvio,StrMailEnvioCCO)" & vbCrLf
			Strsql += "Select IntIdEmpresa " & vbCrLf
			Strsql += ",'*'" & vbCrLf
			Strsql += ",StrmailEnvio" & vbCrLf
			Strsql += ",StrmailEnvioNombre" & vbCrLf
			Strsql += ",StrCuentaEnvio" & vbCrLf
			Strsql += ",IntPuertoEnvio" & vbCrLf
			Strsql += ",StrPwdmailEnvio" & vbCrLf
			Strsql += ",StrHostEnvio" & vbCrLf
			Strsql += ",BitSSlEnvio" & vbCrLf
			Strsql += ",StrMailEnvioCCO" & vbCrLf
			Strsql += "from TblEmpresas" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "2018310" Then
			Strsql = "INSERT INTO TblMMDatosEnca (IntEmpresa,IntAno,StrFormato,IntEstado)" & vbCrLf
			Strsql += "Select DISTINCT IntEmpresa " & vbCrLf
			Strsql += ",IntAno" & vbCrLf
			Strsql += ",StrFormato" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "from TblMMDatos" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)
		End If

		If Version <= "2018510" Then
			Strsql = "UPDATE TblEnsamble" & vbCrLf
			Strsql += "SET TblEnsamble.StrUnidad = TblProductos.StrUnidad" & vbCrLf
			Strsql += "FROM TblEnsamble" & vbCrLf
			Strsql += "INNER JOIN TblProductos ON TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)


			Strsql = "UPDATE TblLineas" & vbCrLf
			Strsql += "SET Imagen=TblImagenes.Imagen" & vbCrLf
			Strsql += "FROM TblImagenes" & vbCrLf
			Strsql += "INNER JOIN TblLineas on TblImagenes.StrIdCodigo=TblLineas.StrIdLinea" & vbCrLf
			Strsql += "WHERE Strtabla ='TblLineas'" & vbCrLf
			Strsql += "AND TblImagenes.StrDescripcion='Encabezado'" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 0)


			Strsql = " update TblCiudades " & vbCrLf
			Strsql += "set  StrDivipola = StrDepartamento + strmunicipio" & vbCrLf
			Strsql += " where Len(strmunicipio + StrDepartamento) >= 5" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

		End If
		If Version <= "2018802" Then

			'actualiza el codigoPpal  del producto  con el codigo  que tiene el maestro FE Sandiego
			Strsql = " update TblProductos " & vbCrLf
			Strsql += "set StrProductoPpal = StrIdProducto " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			'se actualizan los esatdos  factura E
			Strsql = " update TblFacturaE " & vbCrLf
			Strsql += "Set Intestado = 300 " & vbCrLf
			Strsql += "where IntProceso= 98 " & vbCrLf
			Strsql += "Or IntProceso = 8 " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = " update TblFacturaE " & vbCrLf
			Strsql += "Set Intestado = 400 " & vbCrLf
			Strsql += "where IntProceso= 90 " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = " update TblFacturaE " & vbCrLf
			Strsql += "Set Intestado = 200 " & vbCrLf
			Strsql += "where IntProceso= 7 " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = " update TblFacturaE " & vbCrLf
			Strsql += "Set Intestado = 100 " & vbCrLf
			Strsql += "where IntProceso < 7 And IntProceso > 2 " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = " update TblFacturaE " & vbCrLf
			Strsql += "Set Intestado = 0 " & vbCrLf
			Strsql += "where IntProceso <= 2 " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = " update TblVinculados  " & vbCrLf
			Strsql += "Set TblVinculados.IntTipoTercero = TblTerceros.IntTipoTercero " & vbCrLf
			Strsql += "From TblVinculados " & vbCrLf
			Strsql += "inner Join TblTerceros On  TblVinculados.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)
		End If

		If Version <= "2019110" Then
			'se valida la version para 
			Strsql = "  update tbltransacciones " & vbCrLf
			Strsql += "Set IntPagoF3 = IntPuntoVenta " & vbCrLf
			Strsql += "where IntPuntoVenta = 1 " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)
		End If

		If Version <= "2020103" Then
			'se valida la version para actualizar los decimales para cartera en la transaccion.
			Strsql = "update TblTransacciones  " & vbCrLf
			Strsql += "Set IntDecimalesCartera = tblempresas.IntDecimalesAdm  " & vbCrLf
			Strsql += "from TblTransacciones  " & vbCrLf
			Strsql += "inner join TblEmpresas on TblEmpresas.IntIdEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)
		End If

		If Version <= "2020210" Then
			'se valida la version para Actualziar el regimen fiscal ya que se crea campo nuevo.
			Strsql = "update TblTerceros  " & vbCrLf
			Strsql += "set IntRegimenFiscal = (case  when IntRegimen = 1 then 1 " & vbCrLf
			Strsql += "when IntRegimen = 2 then 2  " & vbCrLf
			Strsql += "else 0 end)" & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)
		End If

		Cl_FuncionesBD.SetRegistroCampoString("StrNit", Cl_VariablesGlobales.IdNitEmpresa)

		If Version <= "2021210" Then

			Strsql = "update TblDescuentoFin set StrConceptoPago = TblConceptoPagoDFDef " & vbCrLf
			Strsql += " From TblDescuentoFin " & vbCrLf
			Strsql += "inner join TblEmpresas on TblEmpresas.IntIdEmpresa = TblDescuentoFin.IntEmpresa  " & vbCrLf
			Strsql += " WHERE StrConceptoPago = '0' " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = "Update TblProductos Set StrConceptoPago = (Select top(1)TblConceptoPagoDFDef from TblEmpresas)"
			EjecutaInstruccion(Strsql, 1, 1)
		End If

        If Version <= "2022412" Then
            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI CRM'" & vbCrLf
            Strsql += "Where IdAplicativo = 12" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Administrativo'" & vbCrLf
            Strsql += "Where IdAplicativo = 1" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Contable'" & vbCrLf
            Strsql += "Where IdAplicativo = 2" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Nomina'" & vbCrLf
            Strsql += "Where IdAplicativo = 3" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Pos'" & vbCrLf
            Strsql += "Where IdAplicativo = 4" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Ganadero'" & vbCrLf
            Strsql += "Where IdAplicativo = 6" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Movil'" & vbCrLf
            Strsql += "Where IdAplicativo = 10" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)

            Strsql = "Update TblAplicativos" & vbCrLf
            Strsql += "Set Aplicatvo = 'HGI Servicios Web'" & vbCrLf
            Strsql += "Where IdAplicativo = 11" & vbCrLf
            EjecutaInstruccion(Strsql, 2, 0)
        End If

        If Version <= "2023110" Then

            Strsql = "Update TblFormasdePago Set StrIdBancoFPago = (Select top(1)TblBancosDef from TblEmpresas)"
            EjecutaInstruccion(Strsql, 1, 1)

            Strsql = "UPDATE TblConceptosNom" & vbCrLf
            Strsql += "SET StrGrupoUGPP = 0"
            EjecutaInstruccion(Strsql, 1, 1)
        End If

		If Version <= "2023116" Then

            Strsql = "UPDATE TblEmpresas" & vbCrLf
            Strsql += "SET BitAutoGuardarPos = BitAutoGuardar"
            EjecutaInstruccion(Strsql, 1, 1)
        End If

        If Version <= "2023210" Then

            Strsql = "UPDATE TblMMFormatosValor" & vbCrLf
            Strsql += "SET StrCodigo = 'pabop'"
            Strsql += "Where IntValor = 20" & vbCrLf
            EjecutaInstruccion(Strsql, 1, 1)

            Strsql = "UPDATE TblMMFormatosValor" & vbCrLf
            Strsql += "SET StrCodigo = 'vapo'"
            Strsql += "Where IntValor = 21" & vbCrLf
            EjecutaInstruccion(Strsql, 1, 1)

            Strsql = "UPDATE TblMMFormatosValor" & vbCrLf
            Strsql += "SET StrCodigo = 'vaex'"
            Strsql += "Where IntValor = 22" & vbCrLf
            EjecutaInstruccion(Strsql, 1, 1)

            Strsql = "UPDATE TblMMFormatos" & vbCrLf
            Strsql += "SET IntVersion = 4"
            Strsql += "Where StrIdFormato = 2276" & vbCrLf
            EjecutaInstruccion(Strsql, 1, 1)

        End If

    End Sub

    Public Shared Sub RevisaVersionesAntesClave()

		Dim Strsql As String

		If Version < "20136000" Then
			Strsql = "With T" & vbCrLf
			Strsql += "As (Select IntRegistro" & vbCrLf
			Strsql += ",Row_number() OVER (ORDER BY IntEmpresa ) As RN" & vbCrLf
			Strsql += "FROM   TblForPagos)" & vbCrLf
			Strsql += "UPDATE T" & vbCrLf
			Strsql += "Set IntRegistro = RN" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "With T" & vbCrLf
			Strsql += "As (Select IntRegistro" & vbCrLf
			Strsql += ",Row_number() OVER (ORDER BY IntEmpresa ) As RN" & vbCrLf
			Strsql += "FROM   TblDetallePagos)" & vbCrLf
			Strsql += "UPDATE T" & vbCrLf
			Strsql += "Set IntRegistro = RN" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "With T" & vbCrLf
			Strsql += "As (Select IntRegistro" & vbCrLf
			Strsql += ",Row_number() OVER (ORDER BY IntEmpresa ) As RN" & vbCrLf
			Strsql += "FROM   TblDetalleDocumentosGastos)" & vbCrLf
			Strsql += "UPDATE T" & vbCrLf
			Strsql += "Set IntRegistro = RN" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If

		If Version < "20144000" Then
			Strsql = "insert into tblUbicaciones(StrIdUbicacion,StrDescripcion)" & vbCrLf
			Strsql += "Select StrUbicacion As StrIdUbicacion" & vbCrLf
			Strsql += ",StrUbicacion As StrDescripcion" & vbCrLf
			Strsql += "FROM TblMaximoMinimo" & vbCrLf
			Strsql += "Where strubicacion Not In(Select stridubicacion From TblUbicaciones)" & vbCrLf
			Strsql += "And len(StrUbicacion) > 0" & vbCrLf
			Strsql += "Group by StrUbicacion " & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If

		If Version < "2020710" Then
			'se valida la version para ingresar el aplicativo a la tabla de opciones por usuario y opcionesxperfil
			Strsql = "update TblOpcXPerfil  " & vbCrLf
			Strsql += "Set TblOpcXPerfil.Aplicacion= TblOpciones.Aplicacion " & vbCrLf
			Strsql += "from TblOpcXPerfil  " & vbCrLf
			Strsql += "inner join TblOpciones On TblOpcXPerfil.Opcion = TblOpciones.IdOpcion  " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

			Strsql = "update TblOpcXUsuario  " & vbCrLf
			Strsql += "Set TblOpcXUsuario.Aplicacion= TblOpciones.Aplicacion " & vbCrLf
			Strsql += "from TblOpcXUsuario   " & vbCrLf
			Strsql += "inner join TblOpciones On TblOpcXUsuario .Opcion = TblOpciones.IdOpcion  " & vbCrLf
			EjecutaInstruccion(Strsql, 1, 1)

		End If


	End Sub


	Public Shared Sub CrearMaestrosEmpresas()
		If Version <= "2020610" Then
			Dim cmd As Cl_EjecutarSQL
			Dim LECTOR As DataTable
			Dim i As Integer
			Dim Strsql2 As String

			Strsql = "Select  IntIdEmpresa As Empresa" & vbCrLf
			Strsql += "FROM Tblempresas" & vbCrLf
			Strsql += "Where  IntIdEmpresa <> 1 " & vbCrLf

			cmd = New Cl_EjecutarSQL(1)
			LECTOR = New DataTable
			LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For i = 0 To LECTOR.Rows.Count - 1
				'se crea el plan de cuentas niiff para las demas empresas
				Strsql2 = "INSERT INTO [dbo].[TblPlanContableNIIF] ([IntEmpresa]  ,[StrIdCuenta] ,[StrDescripcion] ,[IntTercero] ,[IntSaldoTercero] ,[IntTercero2] " & vbCrLf
				Strsql2 += " ,[IntSaldoTercero2] ,[IntReferencia] ,[IntSaldoRef] ,[IntSucursal]  ,[IntSubCCosto] ,[IntCCosto]  ,[IntActivoFijo] ,[IntBase] ,[IntPorcentaje] ,[IntBase2] " & vbCrLf
				Strsql2 += ",[IntEstado]  ,[StrCuentaEQ] )"
				Strsql2 += "Select  " & LECTOR.Rows(i)("Empresa") & vbCrLf
				Strsql2 += " ,[StrIdCuenta] ,[StrDescripcion] ,[IntTercero] ,[IntSaldoTercero] ,[IntTercero2] " & vbCrLf
				Strsql2 += " ,[IntSaldoTercero2] ,[IntReferencia] ,[IntSaldoRef] ,[IntSucursal]  ,[IntSubCCosto] ,[IntCCosto]  ,[IntActivoFijo] ,[IntBase] ,[IntPorcentaje] ,[IntBase2] " & vbCrLf
				Strsql2 += ",[IntEstado]  ,[StrCuentaEQ] " & vbCrLf
				Strsql2 += " From TblPlanContableNIIF  " & vbCrLf
				Strsql2 += " Where IntEmpresa = 1" & vbCrLf
				EjecutaInstruccion(Strsql2, 1, 0)

				' se crea el plan de cuentas niiff para las demas empresas
				Strsql2 = "INSERT INTO [dbo].[TblPlanContablePCGA] ([IntEmpresa]  ,[StrIdCuenta] ,[StrDescripcion] ,[IntTercero] ,[IntSaldoTercero] ,[IntTercero2] " & vbCrLf
				Strsql2 += " ,[IntSaldoTercero2] ,[IntReferencia] ,[IntSaldoRef] ,[IntSucursal]  ,[IntSubCCosto] ,[IntCCosto]  ,[IntActivoFijo] ,[IntBase] ,[IntPorcentaje] ,[IntBase2] " & vbCrLf
				Strsql2 += ",[IntEstado]  ,[StrCuentaEQ] )"
				Strsql2 += "Select  " & LECTOR.Rows(i)("Empresa") & vbCrLf
				Strsql2 += " ,[StrIdCuenta] ,[StrDescripcion] ,[IntTercero] ,[IntSaldoTercero] ,[IntTercero2] " & vbCrLf
				Strsql2 += " ,[IntSaldoTercero2] ,[IntReferencia] ,[IntSaldoRef] ,[IntSucursal]  ,[IntSubCCosto] ,[IntCCosto]  ,[IntActivoFijo] ,[IntBase] ,[IntPorcentaje] ,[IntBase2] " & vbCrLf
				Strsql2 += ",[IntEstado]  ,[StrCuentaEQ] " & vbCrLf
				Strsql2 += " From TblPlanContablePCGA  " & vbCrLf
				Strsql2 += " Where IntEmpresa = 1" & vbCrLf
				EjecutaInstruccion(Strsql2, 1, 0)

				'se crea los grupo activos para todss las empresas
				Strsql2 = "  INSERT INTO TblGrupoActivos ( IntEmpresa, StrIdGrupoActivo, StrDescripcion )  " & vbCrLf
				Strsql2 += "Select  " & LECTOR.Rows(i)("Empresa") & vbCrLf
				Strsql2 += " ,StrIdGrupoActivo, StrDescripcion   " & vbCrLf
				Strsql2 += " From TblGrupoActivos  " & vbCrLf
				Strsql2 += " Where IntEmpresa = 1" & vbCrLf
				EjecutaInstruccion(Strsql2, 1, 0)

				'se crea el maestro de centros de costo
				Strsql2 = "  INSERT INTO  TblCCosto ( IntEmpresa, StrIdCCosto, StrDescripcion, StrGrupo, IntEstado) " & vbCrLf
				Strsql2 += "Select  " & LECTOR.Rows(i)("Empresa") & vbCrLf
				Strsql2 += " ,StrIdCCosto, StrDescripcion, StrGrupo, IntEstado " & vbCrLf
				Strsql2 += " From  TblCCosto  " & vbCrLf
				Strsql2 += " Where IntEmpresa = 1" & vbCrLf
				EjecutaInstruccion(Strsql2, 1, 0)

				'se crea el maestro de centros de Sub costo
				Strsql2 = "  INSERT INTO TblSubCCosto ( IntEmpresa, StrIdSubCCosto, StrDescripcion, IntEstado) " & vbCrLf
				Strsql2 += "Select  " & LECTOR.Rows(i)("Empresa") & vbCrLf
				Strsql2 += ", StrIdSubCCosto, StrDescripcion, IntEstado " & vbCrLf
				Strsql2 += " From   TblSubCCosto  " & vbCrLf
				Strsql2 += " Where IntEmpresa = 1" & vbCrLf
				EjecutaInstruccion(Strsql2, 1, 0)

				'se crea el maestro de centros de Sucursal
				Strsql2 = "  INSERT INTO TblSucursales( IntEmpresa, StrIdSucursal, StrDescripcion, IntDato1, IntEstado) " & vbCrLf
				Strsql2 += "Select  " & LECTOR.Rows(i)("Empresa") & vbCrLf
				Strsql2 += " ,StrIdSucursal, StrDescripcion, IntDato1, IntEstado " & vbCrLf
				Strsql2 += " From   TblSucursales  " & vbCrLf
				Strsql2 += " Where IntEmpresa = 1" & vbCrLf
				EjecutaInstruccion(Strsql2, 1, 0)

			Next

		End If
	End Sub

	Public Shared Sub QuitarClaves(ByVal PTabla As String)
		If PTabla = "" Then
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Claves...."
		End If
		MostrarMensaje()
		Dim Tabla As String
		Dim Clave As String
		Try





			Strsql = "Select " & vbCrLf
			Strsql += "Table_NAME As Tabla " & vbCrLf
			Strsql += ",CONSTRAINT_NAME As relacion " & vbCrLf
			Strsql += "From INFORMATION_SCHEMA.Table_CONSTRAINTS" & vbCrLf
			Strsql += "Where CONSTRAINT_Type = 'Primary KEY'" & vbCrLf
			If PTabla <> "" Then
				Strsql += "And Table_NAME = '" & PTabla & "'" & vbCrLf
			End If

			Strsql += "Order by CONSTRAINT_NAME" & vbCrLf


			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Dim Procesa As Boolean = True
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				Procesa = True
				Tabla = Lector.Rows(J)("Tabla")
				Clave = Lector.Rows(J)("Relacion")
				If UCase(VB.Left(Tabla, 4)) = "MSYS" And UCase(VB.Left(Tabla, 12)) = "DTPROPERTIES" Then
					Procesa = False
				End If
				'If Clave <> "PK_" & Tabla Then
				'Procesa = False
				'End If
				If Procesa Then
					Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Claves...." & PTabla

					MostrarMensaje()
					Strsql = "ALTER TABLE " & Tabla
					Strsql = Strsql & " DROP CONSTRAINT " & Clave
					Call EjecutaInstruccion(Strsql, 1, 1)

				End If



			Next J

		Catch ex As Exception

		End Try

	End Sub






	Public Shared Sub QuitarVistas()
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Vistas ......"
		MostrarMensaje()
		Dim Vista As String
		Dim j As Integer




		Try
			Strsql = " select "
			Strsql += "Table_schema as Propietario " & vbCrLf
			Strsql += ",Table_NAME as Vista " & vbCrLf
			Strsql += " From INFORMATION_SCHEMA.VIEWS"




			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			j = 0

			For j = 0 To Lector.Rows.Count - 1
				Vista = "[" & Lector.Rows(j)("Propietario") & "].[" & Lector.Rows(j)("Vista") & "]"
				'Vista = Lector.Rows(j)("Vista")

				Strsql = " Drop View " & Vista
				Call EjecutaInstruccion(Strsql, 1, 1)


			Next j

		Catch ex As Exception

		End Try

	End Sub
	Public Shared Function ValidaTabla(ByVal bd As Byte, ByVal PTabla As String, ByVal PTablaAnterior As String, ByVal PCambiar As Boolean) As Boolean


		Strsql = "Select *"
		Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
		Strsql = Strsql & " where table_Type= 'BASE TABLE'"
		Strsql = Strsql & " And table_name='" & PTabla & "'"

		Dim Cmd As New Cl_EjecutarSQL(bd)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			ValidaTabla = True
		Next J

		If ValidaTabla = False Then
			Lista.Tabla = PTabla
			Lista.Campo = ""
			Lista.Accion = "Valida"
			Lista.Tipo = PTablaAnterior
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"
			Muestralista()

			If PCambiar Then
				'Strsql = "EXECUTE sp_rename N'dbo."
				'Strsql += PTablaAnterior & "'"
				'Strsql += ", N'" & PTabla & "'"
				Strsql = "Select * into " & PTabla & vbCrLf
				Strsql += "From " & PTablaAnterior & vbCrLf
				If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
					MuestraResultadoLista(True)
				Else

					MuestraResultadoLista(False)

				End If
			Else
				MuestraResultadoLista(True)

			End If
			'ValidaCampoTabla = True

		End If

	End Function
	Public Function XValidaTablaM(ByVal PstrTabla As String) As Boolean
		Strsql = "Select *"
		Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
		Strsql = Strsql & " where table_Type= 'BASE TABLE'"
		Strsql = Strsql & " And table_name='" & PstrTabla & "'"

		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			XValidaTablaM = True

		Next J
	End Function
	Private Function XValidaCampoM(ByVal Bd As Byte, ByVal PTabla As String, ByVal PCampo As String) As Boolean
		Strsql = " select *"
		Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
		Strsql = Strsql & " where table_name='" & PTabla & "'"
		Strsql = Strsql & " And column_name='" & PCampo & "'"

		Dim Cmd As New Cl_EjecutarSQL(Bd)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			XValidaCampoM = True
			'Vvalor = Lector.Rows(J)("Valor")

		Next J
	End Function

	Private Function ValidaCampo(ByVal Bd As Byte, ByVal PTabla As String, ByVal PCampo As String) As Boolean
		Strsql = " select *"
		Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
		Strsql = Strsql & " where table_name='" & PTabla & "'"
		Strsql = Strsql & " And column_name='" & PCampo & "'"

		Dim Cmd As New Cl_EjecutarSQL(Bd)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			ValidaCampo = True
			'Vvalor = Lector.Rows(J)("Valor")

		Next J
	End Function


	Public Shared Function RecorrerCamposTabla(ByVal PTabla As String, ByVal PCreaDefault As Boolean) As Boolean
		Dim Campo As String
		Dim MStrTipo As String
		Dim MstrTamano As String
		Dim MStrdefault As String
		Dim Nulo As Boolean
		Dim MintPosicion As Short
		Dim MintPrecicion1 As Short
		Dim MintEscala As Short
		Dim MBolAutoNum As Boolean

		RecorrerCamposTabla = True

		Strsql = " select Column_Name as Campo" & vbCrLf
		Strsql += ", Data_Type as Tipo" & vbCrLf
		Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
		Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
		Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
		Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
		Strsql += ",IS_NULLABLE as nulo" & vbCrLf
		Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
		Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
		Strsql += "where table_name='" & PTabla & "'" & vbCrLf
		'Strsql = Strsql & " ORDER BY ORDINAL_POSITION"


		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0



		For J = 0 To Lector.Rows.Count - 1
			Campo = Lector.Rows(J)("Campo")


			MBolAutoNum = EsCampoAutoNumericoUt(0, PTabla, Campo)


			If PTabla = "SysDiagrams" Then

			End If
			MStrTipo = Lector.Rows(J)("Tipo")
			Try
				MintPrecicion1 = CInt(Lector.Rows(J)("Precicion"))
			Catch ex As Exception
				MintPrecicion1 = 0
			End Try
			Try
				MintEscala = CInt(Lector.Rows(J)("Escala"))
			Catch ex As Exception
				MintEscala = 0
			End Try
			Try
				MstrTamano = Lector.Rows(J)("Tamano")
			Catch ex As Exception
				MstrTamano = ""
			End Try
			If MstrTamano = "-1" Then
				MstrTamano = "Max"
			End If
			Try
				MStrdefault = Lector.Rows(J)("Defecto")
			Catch ex As Exception
				MStrdefault = ""
			End Try

			Nulo = True
			Try
				If Lector.Rows(J)("Nulo") = "NO" Then
					Nulo = False
				End If
			Catch ex As Exception

			End Try
			MintPosicion = Lector.Rows(J)("Posicion")
			If ComparaCampo(PTabla, Campo, MStrTipo, MstrTamano, MStrdefault, Nulo, MintPosicion, MBolAutoNum, MintPrecicion1, MintEscala, PCreaDefault) = False Then
				RecorrerCamposTabla = False

			End If

		Next J








	End Function
	Private Function RecorrerTablas() As Boolean
		Dim Tabla As String
		Dim Campo As String
		Dim MStrTipo As String
		Dim MstrTamano As String
		Dim MStrdefault As String
		Dim Nulo As Boolean
		Dim MintPosicion As Short
		Dim MintPrecicion1 As Short
		Dim MintEscala As Short
		Dim MBolAutoNum As Boolean

		RecorrerTablas = True

		Strsql = " select Table_Name as Tabla" & vbCrLf
		Strsql += ",Column_Name as Campo" & vbCrLf
		Strsql += ", Data_Type as Tipo" & vbCrLf
		Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
		Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
		Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
		Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
		Strsql += ",IS_NULLABLE as nulo" & vbCrLf
		Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
		Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
		'Strsql += "where table_name='" & PTabla & "'" & vbCrLf
		'Strsql = Strsql & " ORDER BY ORDINAL_POSITION"
		Strsql += "Order by Table_Name,Column_Name" & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0



		For J = 0 To Lector.Rows.Count - 1
			Tabla = Lector.Rows(J)("Tabla")
			Campo = Lector.Rows(J)("Campo")


			MBolAutoNum = EsCampoAutoNumericoUt(0, Tabla, Campo)



			MStrTipo = Lector.Rows(J)("Tipo")
			Select Case MStrTipo
				Case "nvarchar", "real", "float", "char"
					Lista.Tabla = Tabla
					Lista.Campo = Campo
					Lista.Accion = "Tipo"
					Lista.Tipo = MStrTipo
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					Muestralista()
					'Case "real"
					'Case "float"

				Case "bit", "tinyint", "smallint", "datetime", "varchar", "int", "char", "varbinary", "numeric", "smalldatetime", "nchar", "tinyint"
				Case Else


			End Select


			Try
				MintPrecicion1 = CInt(Lector.Rows(J)("Precicion"))
			Catch ex As Exception
				MintPrecicion1 = 0
			End Try
			Try
				MintEscala = CInt(Lector.Rows(J)("Escala"))
			Catch ex As Exception
				MintEscala = 0
			End Try
			Try
				MstrTamano = Lector.Rows(J)("Tamano")
			Catch ex As Exception
				MstrTamano = ""
			End Try
			If MstrTamano = "-1" Then
				MstrTamano = "Max"
			End If
			Try
				MStrdefault = Lector.Rows(J)("Defecto")
			Catch ex As Exception
				MStrdefault = ""
			End Try

			Nulo = True
			Try
				If Lector.Rows(J)("Nulo") = "NO" Then
					Nulo = False
				End If
			Catch ex As Exception

			End Try


			MintPosicion = Lector.Rows(J)("Posicion")

		Next J








	End Function
	Public Shared Function BuscarCambios(ByVal PTipo As Byte) As Boolean
		Dim Tabla As String
		Dim Campo As String
		Dim MStrTipo As String
		Dim MstrTamano As String
		Dim MStrdefault As String
		Dim Nulo As Boolean
		Dim MintPosicion As Short
		Dim MintPrecicion1 As Short
		Dim MintEscala As Short
		Dim MBolAutoNum As Boolean

		BuscarCambios = True
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Buscando Cambios "
		MostrarMensaje()
		Select Case PTipo
			Case 1
				Strsql = SqlBuscarCambios()
			Case 2

				Strsql = SqlBuscarCambiosAutonum()
		End Select










		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		Dim Procesa As Boolean
		J = 0

		Try


			For J = 0 To Lector.Rows.Count - 1
				Procesa = True
				Tabla = Lector.Rows(J)("Tabla")
				Campo = Lector.Rows(J)("Campo")
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Buscando Cambios ..." & Tabla
				MostrarMensaje()
				Select Case UCase(VB.Left(Tabla, 3))
					Case "DUP", "QPA", "QRY", "QTR", "DTP"
						Procesa = False
					Case "TBL", "DBL", "TMP"
					Case "SYS"
						Select Case UCase(Tabla)
							Case "SYSAUDIT"
							Case Else
								Procesa = False

						End Select

					Case Else

				End Select
				'If Tabla = "TmpInforme" Then
				'    Stop
				'End If

				If Procesa Then

					MBolAutoNum = EsCampoAutoNumericoUt(0, Tabla, Campo)
					If PTipo = 2 And MBolAutoNum Then
						Lista.Tabla = Tabla
						Lista.Campo = Campo
						Lista.Accion = "Elimina"
						Lista.Tipo = ""
						Lista.Tamano1 = ""
						Lista.Resultado = "Procesando"
						Muestralista()
						EliminaCampo(Tabla, Campo)
						BolProceso = False
					Else






						If Tabla = "SysDiagrams" Then
							If Campo = "Foto" Then

							End If
						End If
						MStrTipo = Lector.Rows(J)("Tipo")
						If MStrTipo = "0" Then
							MStrTipo = MStrTipo

						End If
						Try
							MintPrecicion1 = Lector.Rows(J)("Precicion")
						Catch ex As Exception
							MintPrecicion1 = 0
						End Try
						Try
							MintEscala = Lector.Rows(J)("Escala")
						Catch ex As Exception
							MintEscala = 0
						End Try
						Try
							MstrTamano = Lector.Rows(J)("Tamano")
						Catch ex As Exception
							MstrTamano = ""
						End Try
						If MstrTamano = "-1" Then
							MstrTamano = "Max"
						End If
						Try
							MStrdefault = Lector.Rows(J)("Defecto")
						Catch ex As Exception
							MStrdefault = ""
						End Try

						Nulo = True
						Try
							If Lector.Rows(J)("Nulo") = "NO" Then
								Nulo = False
							End If


						Catch ex As Exception

						End Try
						MintPosicion = Lector.Rows(J)("Posicion")
						If Tabla = "TblDetallePagos" Then
							Tabla = Tabla
							If Campo = "IntCuota" Then

								Tabla = Tabla
							End If
						End If

						If Campo = "StrTercero" Then

							Tabla = Tabla
						End If

						If ComparaCampo(Tabla, Campo, MStrTipo, MstrTamano, MStrdefault, Nulo, MintPosicion, MBolAutoNum, MintPrecicion1, MintEscala, True) = False Then
							BuscarCambios = False
						End If
					End If
				End If
			Next J
		Catch ex As Exception

		End Try
	End Function

	Public Shared Function BuscarCambiosPosicion() As Boolean
		Dim Tabla As String

		BuscarCambiosPosicion = True


		Strsql = "select modelo.TABLE_NAME  as Tabla" & vbCrLf
		Strsql += "From " & vbCrLf
		Strsql += Datos & ".INFORMATION_SCHEMA.COLUMNS as Base" & vbCrLf
		Strsql += "inner Join" & vbCrLf
		Strsql += Modelo & ".INFORMATION_SCHEMA.COLUMNS as Modelo" & vbCrLf
		Strsql += "on base.TABLE_NAME = modelo.TABLE_NAME" & vbCrLf
		Strsql += "And base.COLUMN_NAME = modelo.COLUMN_NAME" & vbCrLf
		Strsql += "WHERE Base.ORDINAL_POSITION <> Modelo.ORDINAL_POSITION" & vbCrLf
		Strsql += "Group by Modelo.TABLE_NAME" & vbCrLf
		Strsql += "Order by Modelo.TABLE_NAME" & vbCrLf



		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		Dim Procesa As Boolean
		J = 0



		For J = 0 To Lector.Rows.Count - 1

			Tabla = Lector.Rows(J)("Tabla")
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cambiando posiciones ..." & Tabla
			MostrarMensaje()

			Select Case Tabla
				Case "TblPlanContableNIIF", "__MigrationHistory", "TblPlanContablePCGA", "TblCCosto", "TblConGrupos", "TblGrupoActivos", "TblSubCCosto", "TblSucursales", "TblOpciones", "TblOpcXPerfil", "TblOpcXUsuario", "TblDescuentoFin"
					Procesa = True

				Case Else
					Procesa = False
			End Select

			If Procesa Then
				ReordenarColumnas(Tabla)
			End If


		Next J



		BorraTabla("TblTempo")




	End Function


	Public Shared Sub Muestraitem()
		Forma1.LblItems1.Text = VB.Format(IntItem, "#,###")
		IntItem = IntItem + 1
		Forma1.LblItems1.Refresh()
	End Sub


	Public Shared Function ModificaDatosCamposTabla(ByVal PstrTabla As String) As Boolean
		Dim MstrCampo As String
		Dim MStrdefault As String
		'Dim MStrDescripcion As String



		Strsql = " select Column_Name as Campo" & vbCrLf
		Strsql += " , Column_Default as Defecto" & vbCrLf
		Strsql += " From INFORMATION_SCHEMA.Columns" & vbCrLf
		Strsql += " where table_name='" & PstrTabla & "'"
		'Strsql = Strsql & " And column_name='" & PstrCampo & "'"
		ModificaDatosCamposTabla = True

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			'Vvalor = Lector.Rows(J)("Valor")
			MstrCampo = Lector.Rows(J)("Campo")
			Try
				MStrdefault = Lector.Rows(J)("Defecto")
			Catch ex As Exception
				MStrdefault = ""
			End Try
			If Len(MStrdefault) > 0 Then
				If ActualizaCampoDefault(PstrTabla, MstrCampo, MStrdefault) = False Then
					ModificaDatosCamposTabla = False
				End If
			End If


		Next J


	End Function
	Public Shared Function ActualizaCampoDefault(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PstrDefault As String) As Boolean
		Dim Strsql As String
		Dim Registros As Double
		ActualizaCampoDefault = True
		If Len(PstrDefault) = 0 Then
			Return False
		End If

		Strsql = "Select Count(*) From " & PstrTabla
		Strsql = Strsql & " where " & PstrCampo & " is null"
		Strsql = Strsql & " or  len(" & PstrCampo & ") = 0"
		Registros = EjecutaInstruccionRetorna1(Strsql, 1, True)
		If Registros > 0 Then
			Lista.Tabla = PstrTabla
			Lista.Campo = PstrCampo
			Lista.Accion = "Dato"
			Lista.Tipo = PstrDefault
			Lista.Tamano1 = Registros
			Lista.Resultado = "Procesando"
			Muestralista()


			Strsql = "UPDATE " & PstrTabla & " SET " & PstrCampo & " = " & PstrDefault
			Strsql = Strsql & " where " & PstrCampo & " is null"
			Strsql = Strsql & " or  len(" & PstrCampo & ") = 0"
			Dim mensaje As Byte = 1
			'se valida si el campo a actualizar es el idseguridad para que no muestre el mensaje ya que es corregido en el proceso
			If PstrCampo = "IdSeguridad" Then
				mensaje = 0
			End If

			If EjecutaInstruccion(Strsql, 1, mensaje) = "OK" Then
				MuestraResultadoLista(True)
				ActualizaCampoDefault = True
			Else
				MuestraResultadoLista(False)
				ActualizaCampoDefault = False
			End If


		End If



	End Function


	Public Shared Sub EliminarCampos()
		Dim Tabla As String
		Dim Campo As String




		Strsql = " select Column_Name as Campo"
		Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"


		Strsql = "select TABLE_NAME  as Tabla,COLUMN_NAME  as Campo" & vbCrLf
		Strsql += "From " & Datos & ".INFORMATION_SCHEMA.COLUMNS" & vbCrLf
		Strsql += "Where TABLE_NAME + COLUMN_NAME not in(" & vbCrLf

		Strsql += "Select TABLE_NAME + COLUMN_NAME" & vbCrLf
		Strsql += "From " & Modelo & ".INFORMATION_SCHEMA.COLUMNS" & vbCrLf
		Strsql += ")" & vbCrLf
		Strsql += "AND left(TABLE_NAME,3) In ( 'Tbl', 'Tmp')"

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Campos Sobrantes ..."
		MostrarMensaje()

		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Dim Proceso As Boolean
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Tabla = Lector.Rows(J)("Tabla")
			Campo = Lector.Rows(J)("Campo")
			Proceso = True
			If UCase(VB.Left(Tabla, 11)) = "SWITCHBOARD" Then
				Proceso = False
			End If
			If UCase(Tabla) = "DTPROPERTIES" Then
				Proceso = False
			End If
			If Proceso Then




				Lista.Tabla = Tabla
				Lista.Campo = Campo
				Lista.Accion = "Eliminar"
				Muestralista()
				If EliminaCampo(Tabla, Campo) = True Then
					MuestraResultadoLista(True)
				Else
					MuestraResultadoLista(False)
				End If
			End If

		Next J
	End Sub
	Public Shared Function ComparaCampo(ByVal PTabla As String, ByRef PCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PstrDefault As String, ByRef PBolNulo As Boolean, ByRef PintPosicion As Short, ByRef PBolAutoNum As Boolean, ByRef PintPrecicion1 As Short, ByRef PintEscala As Short, ByVal PCreaDefault1 As Boolean) As Boolean
		Dim intCambia As Byte
		ComparaCampo = False
		Dim Campo As String
		Dim MStrTipo As String
		'Dim MintTamano As Long
		Dim MstrTamano As String
		Dim MStrdefault As String
		Dim Nulo As Boolean
		Dim MintPosicion As Short
		Dim MintPrecicion1 As Short
		Dim MintEscala As Short
		Dim MStrTexto As String = ""
		Dim MBoldefault As Boolean
		Dim MBolAutoNum As Boolean
		Dim CamDef As Boolean = False



		MBoldefault = True

		Strsql = "select Column_Name as Campo" & vbCrLf
		Strsql += ", Data_Type as Tipo" & vbCrLf
		Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
		Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
		Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf
		Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
		Strsql += ",IS_NULLABLE as nulo" & vbCrLf
		Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
		Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
		Strsql += "where table_name='" & PTabla & "'" & vbCrLf
		Strsql += "And Column_name='" & PCampo & "'" & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		If Lector.Rows.Count = 0 Then
			If ValidaTabla(1, PTabla, "", False) = False Then
				Lista.Tabla = PTabla
				Lista.Campo = ""
				Lista.Accion = "Adicionar"
				Lista.Tipo = ""
				Lista.Tamano1 = ""
				Lista.Resultado = "Procesando"
				Muestralista()

				If CrearTabla(PTabla) = True Then
					MuestraResultadoLista(True)
				Else
					MuestraResultadoLista(False)
				End If

			End If

			J = 0
			Lista.Tabla = PTabla
			Lista.Campo = PCampo
			Lista.Accion = "Adicionar"
			Lista.Tipo = PStrTipo
			Lista.Tamano1 = PStrTamano
			Lista.Resultado = "Procesando"
			Muestralista()


			If CreaCampo(PTabla, PCampo, PStrTipo, PStrTamano, PstrDefault, PintPosicion, PBolNulo, PBolAutoNum) = True Then
				MuestraResultadoLista(True)
				If PCreaDefault1 Then
					If Len(PstrDefault) > 0 Then
						ActualizaCampoDefault(PTabla, PCampo, PstrDefault)
					End If
				End If
			Else
				MuestraResultadoLista(False)
			End If
		End If

		For J = 0 To Lector.Rows.Count - 1

			Campo = Lector.Rows(J)("Campo")
			If PTabla = "TblDocumentos" Then
				Campo = Campo
			End If

			MBolAutoNum = EsCampoAutoNumericoUt(1, PTabla, Campo)


			MStrTipo = Lector.Rows(J)("Tipo")
			Try
				MintPrecicion1 = Lector.Rows(J)("Precicion")
			Catch ex As Exception
				MintPrecicion1 = 0
			End Try
			Try
				MintEscala = Lector.Rows(J)("Escala")
			Catch ex As Exception
				MintEscala = 0
			End Try
			Try
				MstrTamano = Lector.Rows(J)("Tamano")
			Catch ex As Exception
				MstrTamano = ""
			End Try
			If MstrTamano = "-1" Then
				MstrTamano = "Max"
			End If
			MStrdefault = ""
			Try
				MStrdefault = Lector.Rows(J)("Defecto")
			Catch ex As Exception
			End Try

			Nulo = True
			Try
				If Lector.Rows(J)("Nulo") = "NO" Then
					Nulo = False
				End If
			Catch ex As Exception

			End Try
			MintPosicion = Lector.Rows(J)("Posicion")
			'If PintPosicion = 0 Then
			'    PstrDefault = MStrdefault
			'    PintPosicion = MintPosicion
			'    PStrTipo = MStrTipo

			'    PStrTamano = MstrTamano
			'    PintPrecicion1 = MintPrecicion1
			'    PintEscala = MintEscala

			'    'PBolAutoNum = MBolAutoNum 
			'    PBolNulo = Nulo



			'End If
			If UCase(PCampo) = UCase(Campo) Then
				intCambia = 0
				CamDef = False
				'If QuitaCaracteres(PstrDefault, "(", ")") <> QuitaCaracteres(MStrdefault, "(", ")") And intCambia = 0 Then
				'If PstrDefault <> MStrdefault Then
				'    Lista.Tabla = PTabla
				'    Lista.Campo = PCampo
				'    Lista.Accion = "Default"
				'    Lista.Tipo = PstrDefault
				'    Lista.Tamano1 = ""
				'    Lista.Resultado = "Procesando"
				'    'Muestralista()
				'    intCambia = 3
				'    CamDef1 = False

				'End If

				If PstrDefault <> MStrdefault Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Default"
					Lista.Tipo = PstrDefault
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					'Muestralista()
					intCambia = 3
					CamDef = True

				End If

				If PStrTipo <> MStrTipo Then
					'And intCambia = 0 Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Tipo"
					Lista.Tipo = PStrTipo
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					'Muestralista()


					intCambia = 1

				End If

				If PStrTamano <> MstrTamano And intCambia = 0 Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Tamaño"
					Lista.Tipo = ""
					Lista.Tamano1 = PStrTamano
					Lista.Resultado = "Procesando"
					'Muestralista()


					intCambia = 1
				End If
				If PintPrecicion1 <> MintPrecicion1 And intCambia = 0 Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Precicion"
					Lista.Tipo = CStr(PintPrecicion1)
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					'Muestralista()


					intCambia = 1
				End If
				If PintEscala <> MintEscala And intCambia = 0 Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Escala"
					Lista.Tipo = CStr(PintEscala)
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					'Muestralista()


					intCambia = 1
				End If
				If PBolAutoNum <> MBolAutoNum And intCambia = 0 Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Autonumerico"
					Lista.Tipo = CStr(PBolAutoNum)
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"

					'Muestralista()
					intCambia = 0
				End If
				If PBolNulo <> Nulo And intCambia = 0 Then
					Lista.Tabla = PTabla
					Lista.Campo = PCampo
					Lista.Accion = "Nulo"
					Lista.Tipo = CStr(PBolNulo)
					Lista.Tamano1 = ""
					Lista.Resultado = "Procesando"
					'Muestralista()

					intCambia = 1
				End If



				'If PintPosicion <> MintPosicion And intCambia = 0 Then
				'    Lista.Tabla = PTabla
				'    Lista.Campo = PCampo
				'    Lista.Accion = "Posición"
				'    Lista.Tipo = CStr(PintPosicion)
				'    Lista.Tamano = ""
				'    Muestralista()

				'    intCambia = 4
				'    Posicion1 = True
				'End If

				If intCambia > 0 Then
					Muestralista()
					If CamDef Then
						'If ActualizaCampoDefault1(PTabla, PCampo, PstrDefault) = False Then
						'End If
						'If QuitarDefaultCampo(PTabla, PCampo, False) = True Then
						'End If
					End If
					If CambiarCampo(PTabla, PCampo, PStrTipo, PStrTamano, PstrDefault, PintPosicion, PBolNulo, intCambia, PBolAutoNum, PintPrecicion1, PintEscala) = True Then
						MuestraResultadoLista(True)
					Else
						MuestraResultadoLista(False)
					End If



				Else
					ComparaCampo = True

				End If
				'ComparaCampo = True


			Else
				MsgBox("Campo Invalido")
			End If



		Next J


















	End Function



	Public Shared Function ValidaCampoTabla(ByVal PTabla As String, ByVal PCampo As String, ByVal PCampoAnterior As String, ByVal PCambiar As Boolean, ByVal Pmensaje As Boolean) As Boolean

		Strsql = "Select *" & vbCrLf
		Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
		Strsql += "where table_name='" & PTabla & "'" & vbCrLf
		Strsql += "And column_name='" & PCampo & "'" & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			ValidaCampoTabla = True

		Next J







		If ValidaCampoTabla = False Then
			Lista.Tabla = PTabla
			Lista.Campo = PCampo
			Lista.Accion = "Valida"
			Lista.Tipo = PCampoAnterior
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"
			If Pmensaje Then
				Muestralista()
			End If

			If PCambiar Then
				'Strsql = "EXECUTE sp_rename N'dbo.TblFacturaSerie.IntLocal', N'StrLocal', 'COLUMN'"
				Strsql = "EXECUTE sp_rename N'dbo."
				Strsql += PTabla & "." & PCampoAnterior & "'"
				Strsql += ", N'" & PCampo & "'"
				Strsql += ", 'COLUMN'"
				If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
					If Pmensaje Then
						MuestraResultadoLista(True)
					End If

				Else
					If Pmensaje Then
						MuestraResultadoLista(CreaCampo(PTabla, PCampo, "VarChar", "1", "", 0, False, False))
					End If


				End If
			Else
				If Pmensaje Then
					MuestraResultadoLista(True)
				End If


			End If
			'ValidaCampoTabla = True

		End If

	End Function
	'    Private Function ValidaCampoTablaAnt(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PstrTablaCampoAnterior As String) As Boolean
	'        ValidaCampoTablaAnt = False

	'        RsArchivo = New ADODB.Recordset
	'        RsArchivo = ConArchivo.OpenSchema(ADODB.SchemaEnum.adSchemaColumns, New Object() {Nothing, Nothing, PstrTabla, PstrCampo})
	'        Do Until RsArchivo.EOF
	'            ValidaCampoTablaAnt = True
	'            RsArchivo.MoveNext()

	'        Loop
	'        RsArchivo.Close()
	'        RsArchivo = Nothing
	'        If ValidaCampoTablaAnt = False Then
	'            Itemx = LstTablas.Items.Add(PstrTabla)
	'            Muestraitem()
	'            If Itemx.SubItems.Count > 1 Then
	'                Itemx.SubItems(1).Text = PstrCampo
	'            Else
	'                Itemx.SubItems.Insert(1, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, PstrCampo))
	'            End If
	'            If Itemx.SubItems.Count > 2 Then
	'                Itemx.SubItems(2).Text = "Valida"
	'            Else
	'                Itemx.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, "Valida"))
	'            End If
	'            If Itemx.SubItems.Count > 3 Then
	'                Itemx.SubItems(3).Text = PstrTablaCampoAnterior
	'            Else
	'                Itemx.SubItems.Insert(3, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, PstrTablaCampoAnterior))
	'            End If

	'        End If
	'        Exit Function
	'MENSAJE:
	'        If Err.Number = 3251 Then
	'            a = CStr(MsgBox("No se puede Realizar la Operacion Es necesario instalar Jet 4.0 Sp 8", MsgBoxStyle.OkCancel))
	'        Else
	'            a = CStr(MsgBox(Err.Description, MsgBoxStyle.OkCancel))
	'        End If
	'        If a = CStr(MsgBoxResult.Cancel) Then
	'            End
	'        End If

	'    End Function
	Public Function xValidaTabla(ByVal PTabla As String, ByRef PTablaAnterior As String) As Boolean

		Strsql = " select *"
		Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
		Strsql = Strsql & " where table_name='" & PTabla & "'"

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			xValidaTabla = True
			'Vvalor = Lector.Rows(J)("Valor")

		Next J









		If xValidaTabla = False Then
			Lista.Tabla = PTabla
			Lista.Campo = ""
			Lista.Accion = "Valida"
			Lista.Tipo = PTablaAnterior
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"
			Muestralista()

		End If
		Exit Function
	End Function
	Public Shared Function CamposTablaUt(ByVal PTabla As String, ByRef PId As Boolean, ByRef Campo1 As String) As String
		Dim Campos As String = ""
		Dim Campo As String
		Dim Ingresa As Boolean
		'Dim TblTempo As String = "TblTempo"
		Strsql = " select *"
		Strsql = Strsql & " From " & PTabla

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Columns.Count - 1
			Campo = Lector.Columns(J).ColumnName
			Ingresa = True
			If EsCampoAutoNumericoUt(1, PTabla, Campo) Then
				Ingresa = False
			End If
			If UCase(Campo) = "ID" Then
				Ingresa = False
				PId = True
			End If
			If Ingresa Then
				If Len(Campos) > 0 Then
					Campos += ","
				Else
					Campo1 = Campo

				End If
				Campos += Campo

			End If
		Next J
		Return Campos
	End Function
	Public Function CamposTablaTipo(ByVal PTabla As String, ByRef PId As Boolean, ByRef Campo1 As String) As String
		Dim Campos As String = ""
		Dim PCampo As String
		Dim Campo As String
		Dim Ingresa As Boolean
		'Dim TblTempo As String = "TblTempo"
		Strsql = " select *"
		Strsql = Strsql & " From " & PTabla

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Columns.Count - 1
			PCampo = Lector.Columns(J).ColumnName
			Ingresa = True
			If EsCampoAutoNumericoUt(1, PTabla, PCampo) Then
				Ingresa = False
			End If
			If UCase(PCampo) = "ID" Then
				Ingresa = False
				PId = True
			End If




			Strsql = "select Column_Name as Campo" & vbCrLf
			Strsql += ", Data_Type as Tipo" & vbCrLf
			Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
			Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
			Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf
			Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
			Strsql += ",IS_NULLABLE as nulo" & vbCrLf
			Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
			Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
			Strsql += "where table_name='" & PTabla & "'" & vbCrLf
			Strsql += "And Column_name='" & PCampo & "'" & vbCrLf

			Dim Tipo As String
			Dim Cmd1 As New Cl_EjecutarSQL(0)
			Dim Lector1 As New DataTable
			Lector1 = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Tipo = Lector1.Rows(0)("Tipo")
			If Tipo = "numeric" Then
				Tipo += "(" & Lector1.Rows(0)("precicion") & "," & Lector1.Rows(0)("Escala") & ")"
			End If




			Campo = "Cast(" & PCampo & " As " & Tipo & ")"


			If Ingresa Then
				If Len(Campos) > 0 Then
					Campos += ","
				Else
					Campo1 = Campo

				End If
				Campos += Campo

			End If
		Next J
		Return Campos
	End Function

	Public Shared Function GetVersionModelo() As String
		Dim versionBD As String = ""
		Try
			Strsql = "SELECT IntVersionBd" & vbCrLf
            Strsql += "FROM TblRegistro" & vbCrLf
            Dim Cmd1 As New Cl_EjecutarSQL(0)
            Dim Lector As New DataTable
			Lector = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			versionBD = Lector.Rows(0)("IntVersionBd")

		Catch ex As Exception

			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
		Return versionBD
	End Function
	Public Shared Function XBorraCampo(ByVal PstrTabla As String, ByRef PstrCampo As String) As Boolean
		XBorraCampo = False

		'QuitarClavesTabla((PstrTabla))
		QuitarDefaultCampo(PstrTabla, PstrCampo, True)
		If Origen = 1 Then
			PstrTabla = "[" & PstrTabla & "]"
		End If


		Strsql = "Alter table " & PstrTabla
		Strsql = Strsql & " Drop Column " & PstrCampo
		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			XBorraCampo = True
		End If



	End Function

	Public Shared Function BorraTabla(ByVal PstrTabla As String) As Boolean
		Dim Msg As String
		BorraTabla = False
		'ConectarBase()
		QuitarRelaciones(PstrTabla)
		QuitarClaves(PstrTabla)
		If Origen = 1 Then
			PstrTabla = "[" & PstrTabla & "]"
		End If
		Strsql = "Drop table " & PstrTabla
		'Strsql = Strsql & " Drop " & PstrCampo
		Msg = EjecutaInstruccion(Strsql, 1, 0)
		If Msg = "OK" Then
			BorraTabla = True
		Else
			BorraTabla = False
		End If



	End Function

	Private Sub LstTablas1_BeforeLabelEdit(ByRef Cancel As Short)

	End Sub




	Public Shared Function CreaCampo(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PstrDefault As String, ByRef PintPosicion As Short, ByRef PBolNulo As Boolean, ByRef PbolAutonumerico As Boolean) As Boolean
		Dim PstrTablaW As Object
		PstrTablaW = PstrTabla
		If Origen = 1 Then
			PstrTablaW = "[" & PstrTablaW & "]"
		End If
		'If UCase(PstrCampo) = "ID" Then
		'PbolAutonumerico = True
		'End If
		CreaCampo = False
		Strsql = " ALTER TABLE  " & PstrTablaW
		Strsql = Strsql & " ADD "
		Strsql = Strsql & PstrCampo
		Strsql = Strsql & " " & PStrTipo
		'If PoneTamanoCampo(PStrTipo) = True Then
		If PStrTamano <> "" Then
			Strsql = Strsql & "(" & PStrTamano & ")"

		End If
		If PBolNulo = True Then
			Strsql = Strsql & " Null"
		Else
			Strsql = Strsql & " Not Null"
		End If

		If PbolAutonumerico Then
			Strsql = Strsql & " IDENTITY (1, 1)"
		Else
			If PStrTipo <> "NText" Then
				If Len(PstrDefault) > 0 Then
					Strsql = Strsql & " CONSTRAINT DF_" & PstrTabla & "_" & PstrCampo
					Strsql = Strsql & " DEFAULT " & PstrDefault
				End If
			End If
		End If
		If EjecutaInstruccionUt(PstrTabla, Strsql, 1, 0) = "OK" Then
			CreaCampo = True
		Else
			CreaCampo = False
		End If


	End Function
	Public Shared Function CreaCampoCia(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PBolNulo As Boolean, PDefault As String, ByRef PbolAutonumerico As Boolean, PMensaje As Byte) As Boolean
		Dim PstrTablaW As Object
		PstrTablaW = PstrTabla
		If Origen = 1 Then
			PstrTablaW = "[" & PstrTablaW & "]"
		End If
		'If UCase(PstrCampo) = "ID" Then
		'PbolAutonumerico = True
		'End If
		CreaCampoCia = False
		Strsql = " ALTER TABLE  " & PstrTablaW
		Strsql = Strsql & " ADD "
		Strsql = Strsql & PstrCampo
		Strsql = Strsql & " " & PStrTipo
		'If PoneTamanoCampo(PStrTipo) = True Then
		If PStrTamano > 0 Then
			Strsql = Strsql & "(" & PStrTamano & ")"

		End If
		If PBolNulo = True Then
			Strsql = Strsql & " Null"
		Else
			Strsql = Strsql & " Not Null"
		End If

		If PbolAutonumerico Then
			Strsql = Strsql & " IDENTITY (1, 1)"
		Else
			If PStrTipo <> "NText" Then
				'    If Len(PstrDefault) > 0 Then
				' Strsql = Strsql & " CONSTRAINT DF_" & PstrTabla & "_" & PstrCampo
				' Strsql = Strsql & " DEFAULT " & PstrDefault
				'End If
			End If
			'Strsql = Strsql & " AFTER " & PstrCampoAnt
		End If
		If EjecutaInstruccion(Strsql, 2, PMensaje) = "OK" Then
			CreaCampoCia = True
		Else
			CreaCampoCia = False
		End If

		If PDefault <> "" Then
			Strsql = "Update " & PstrTablaW & vbCrLf
			Strsql += "Set " & PstrCampo & " = '" & PDefault & "'" & vbCrLf
			'Strsql += "Where len(" & PstrCampo & ") = 0 " & vbCrLf
			Strsql += "Where " & PstrCampo & " Is null" & vbCrLf

			EjecutaInstruccion(Strsql, 2, PMensaje)


		End If


	End Function
	Public Shared Function PwCiaCia(PClave As String) As Boolean
		'Strsql = " ALTER TABLE Password  " & Cl_VariablesGlobales.PstrClaveCia1

		'If EjecutaInstruccion(Strsql, 2, 1) = "OK" Then
		'PwCiaCia1 = True
		'Else
		'PwCiaCia1 = False
		'End If



		Dim cn As OleDbConnection = New OleDbConnection
		Dim StrCon As String
		Try

			'cn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\HgiNet\HgiNet.dat;Jet OLEDB:Database Password=DS920321A;Mode=Share Deny Read|Share Deny Write;"
			StrCon = "Provider=Microsoft.Jet.OLEDB.4.0"
			'StrCon += ";Data Source=C:\HgiNet\HgiNet.dat"
			StrCon += ";Data Source=" & Cl_VariablesGlobales.rutaBaseCompania & Cl_VariablesGlobales.archivoDatosCia
			StrCon += ";Jet OLEDB:Database Password=" & PClave
			'StrCon += ";Mode=Share Deny Read|Share Deny Write;"
			StrCon += ";Mode=Share Deny Read|Share Deny Write"
			cn.ConnectionString = StrCon

			cn.Open()
			Dim cmd As OleDbCommand = New OleDbCommand

			cmd.Connection = cn

			'cmd.CommandText = "ALTER DATABASE PASSWORD [DS920321][DS920321]" 'change password
			'cmd.CommandText = "ALTER DATABASE PASSWORD NULL DS920321" 'change password
			'cmd.CommandText = "ALTER DATABASE PASSWORD DS920321A NULL" 'change password
			cmd.CommandText = "ALTER DATABASE PASSWORD " & Cl_VariablesGlobales.PstrClaveCia & " " & PClave

			cmd.ExecuteNonQuery()
			cn.Close()
		Catch ex As Exception
			cn.Close()
		End Try

	End Function
	Public Shared Function EliminarTabla(ByVal PstrTabla As Object) As Boolean
		'se eliminan las relaciones de la tabla antes de eliminarla
		QuitarRelaciones(PstrTabla)
		Strsql = " Drop TABLE [" & PstrTabla & "]"

		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			EliminarTabla = True
		End If



	End Function



	Public Shared Function CrearTabla(ByVal PstrTabla As Object) As Boolean
		CrearTabla = False
		If Origen = 1 Then
			PstrTabla = "[" & PstrTabla & "]"
		End If
		'UPGRADE_WARNING: No se puede resolver la propiedad predeterminada del objeto PstrTabla. Haga clic aquí para obtener más información: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Strsql = " CREATE TABLE " & PstrTabla
		Strsql = Strsql & " ( A numeric(17, 5)  NULL )"
		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			CrearTabla = True
		End If



	End Function
	Public Shared Function CambiarCampo(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PstrDefault As String, ByRef PintPosicion As Short, ByRef PBolNulo As Boolean, ByRef PintCambia As Byte, ByRef PBolAutoNum As Boolean, ByRef PintPrecicion1 As Short, ByRef PintEscala As Short) As Boolean
		Dim Strsql As String
		Dim PstrTablaW As String
		PstrTablaW = PstrTabla
		If PstrTabla = "TblDetallePagos" Then
			If PstrCampo = "IntCuota" Then
				PstrTabla = PstrTabla
			End If

		End If
		If Origen = 1 Then
			PstrTablaW = "[" & PstrTabla & "]"
		End If
		CambiarCampo = False
		Try


			Strsql = " ALTER TABLE " & PstrTablaW
			Select Case PintCambia
				Case 1
					Strsql = Strsql & " alter cOLUMN " & PstrCampo
					Strsql = Strsql & " "
					Strsql = Strsql & PStrTipo
					If PStrTamano <> "" Then
						Strsql = Strsql & "(" & PStrTamano & ")"
					End If
					Select Case PStrTipo
						Case "numeric"
							If PintPrecicion1 > 0 Then
								Strsql = Strsql & "(" & PintPrecicion1 & "," & PintEscala & ")"
							End If

					End Select

					If PBolNulo = True Then
						Strsql = Strsql & " Null"
					Else
						Strsql = Strsql & " Not Null"
					End If
					If PBolAutoNum Then
						'Strsql = Strsql & " IDENTITY (1, 1)"
					End If

				Case 2
					' Borra default
					Strsql = ""
					'Call QuitarDefaultTabla(PstrTablaW)
					Call QuitarDefaultCampo(PstrTablaW, PstrCampo, True)



				Case 3
					'Crea default


					If Len(PstrDefault) = 0 Then
						PstrDefault = "Null"
					End If

					Strsql = Strsql & " Add CONSTRAINT DF_" & PstrTabla & "_" & PstrCampo
					Strsql = Strsql & " DEFAULT " & PstrDefault
					Strsql = Strsql & " FOR " & PstrCampo

					'Else
					'Strsql = ""
					'End If

				Case 4
					Strsql = ""

				Case 5
					Strsql = ""



			End Select
			'
			If Len(Strsql) > 0 Then
				If EjecutaInstruccionUt(PstrTabla, Strsql, 1, 0) = "OK" Then
					CambiarCampo = True
				Else
					MuestraResultadoLista(False)
					CambiarCampo = False
				End If
			End If

		Catch ex As Exception

		End Try
	End Function






	Public Shared Function EliminaCampo(ByVal PstrTabla As String, ByVal PstrCampo As String) As Boolean

		Call QuitarDefaultCampo(PstrTabla, PstrCampo, False)
		QuitarEstad(PstrTabla)
		QuitarDefaultTabla(PstrTabla)
		'If Origen = 1 Then
		'    PstrTabla = "[" & PstrTabla & "]"
		'End If
		EliminaCampo = False
		Strsql = "ALTER TABLE [" & PstrTabla & "]"
		Strsql = Strsql & " DROP column [" & PstrCampo & "]"
		If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
			EliminaCampo = True
		Else
			QuitarRelaciones(PstrTabla)
			QuitarClaves(PstrTabla)
			QuitarIndices(PstrTabla)
			QuitarDefaultTabla(PstrTabla)

		End If

	End Function

	Public Function EliminaIndice(ByVal Pstrrelacion As String, ByRef PstrTabla As String) As Boolean
		On Error Resume Next

		Strsql = "DROP Index " & PstrTabla & "." & Pstrrelacion

		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
		End If


	End Function
	Public Function EliminaLaEstadistica(ByVal Pstrrelacion As String, ByRef PstrTabla As String) As Boolean
		On Error Resume Next


		Strsql = " DROP Statistics " & PstrTabla & "." & Pstrrelacion

		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then

		End If
	End Function



	Public Shared Function CreaClave(ByVal PTabla As String, ByVal Pcampo As String, PClave As String) As Boolean
		Dim Relacion As String

		Try

			Relacion = "PK_" & PTabla
			Select Case PTabla
				Case "TblPlanContableNIIF", "TblPlanContablePCGA", "TblCCosto", "TblConGrupos", "TblGrupoActivos", "TblSubCCosto", "TblSucursales"

				Case Else
					If ValidaClave(Relacion) Then
						Exit Function
					End If
			End Select

			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Claves... " & Relacion
			MostrarMensaje()


			'If InStr(Pcampo, ",") Then
			'    'Pcampo = CampoClave(PTabla, Pcampo)
			'End If
			Strsql = "ALTER TABLE " & PTabla & vbCrLf
			If Origen = 1 Then
				Strsql = "ALTER TABLE [" & PTabla & "]" & vbCrLf
			End If
			Strsql += "ADD CONSTRAINT " & Relacion & vbCrLf
			Strsql += "PRIMARY KEY " & vbCrLf
			'Strsql += "PRIMARY KEY NonCLUSTERED"
			Strsql += "(" & vbCrLf
			Strsql += Pcampo & vbCrLf
			Strsql += ")" & vbCrLf
			Dim PoneClave As String
			PoneClave = EjecutaInstruccion(Strsql, 1, 0)
			If PoneClave = "OK" Then
				CreaClave = True
			Else
				Select Case PTabla
					Case "TblDetalleDocumentosGastos"
						If ejecuto = False Then
							CrearAutonumericoTabla(PTabla)
							EjecutaInstruccion("Update  set IntRegistro = Autonumerico", 1, 0)
							EjecutaInstruccion("ALTER TABLE dbo.TblDetalleDocumentosGastos	DROP COLUMN Autonumerico", 1, 1)
							ejecuto = True
							CreaClave(PTabla, Pcampo, PClave)
						End If

					Case "TblDetallePagos"
						If ejecuto = False Then
							CrearAutonumericoTabla(PTabla)
							EjecutaInstruccion("Update TblDetallePagos set IntRegistro = Autonumerico", 1, 0)
							EjecutaInstruccion("ALTER TABLE dbo.TblDetallePagos	DROP COLUMN Autonumerico", 1, 1)
							ejecuto = True
							CreaClave(PTabla, Pcampo, PClave)
						End If
					Case "TblDocumentosPago"
						If ejecuto = False Then
							CrearAutonumericoTabla(PTabla)
							EjecutaInstruccion("Update TblDocumentosPago set StrDocref = Autonumerico", 1, 0)
							EjecutaInstruccion("ALTER TABLE dbo.TblDocumentosPago	DROP COLUMN Autonumerico", 1, 1)
							ejecuto = True
							CreaClave = True
							CreaClave(PTabla, Pcampo, PClave)
							Exit Function
						End If
					Case "TblForPagos"
						If ejecuto = False Then
							CrearAutonumericoTabla(PTabla)
							EjecutaInstruccion("Update TblForPagos set IntRegistro = Autonumerico", 1, 0)
							EjecutaInstruccion("ALTER TABLE dbo.TblForPagos	DROP COLUMN Autonumerico", 1, 1)
							ejecuto = True
							CreaClave(PTabla, Pcampo, PClave)
						End If

					Case "TblMMDatosEnca"
						If ejecuto = False Then
							EjecutaInstruccion("Delete TblMMDatosEnca", 1, 0)
							ejecuto = True
							CreaClave = True
							CreaClave(PTabla, Pcampo, PClave)
							Exit Function
						End If

				End Select

				If PoneClave.Contains("ya tiene definida una clave principal") Then
					QuitarRelaciones(PTabla)
					QuitarClaves(PTabla)
					CreaClave(PTabla, Pcampo, PClave)
				Else
					CreaClave = False
					Lista.Tabla = PTabla
					Lista.Campo = Err.Description
					Lista.Accion = "Corregir"
					Lista.Tipo = "Clave"
					Lista.Tamano1 = ""
					Lista.Resultado = PoneClave
					Muestralista()
				End If



			End If

		Catch ex As Exception
			CreaClave = False

			Lista.Tabla = PTabla
			Lista.Campo = Err.Description
			Lista.Accion = "Corregir"
			Lista.Tipo = "Clave"
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"
			Muestralista()

		End Try

	End Function





	Private Function CampoColumna(ByVal PintCampo As Short) As String
		CampoColumna = "Tamano"
		Select Case PintCampo
			Case 1
				CampoColumna = "Tabla"
			Case 2
				CampoColumna = "Campo"
			Case 3
				CampoColumna = "Accion"
			Case 4
				CampoColumna = "Tipo"
			Case 5
				CampoColumna = "Tamano"
		End Select
	End Function
	Private Function NumeroColumna(ByVal PStrColumna As String) As Short
		Select Case PStrColumna
			Case "Tabla"
				NumeroColumna = 1
			Case "Campo"
				NumeroColumna = 2
			Case "Accion"
				NumeroColumna = 3
			Case "Tipo"
				NumeroColumna = 4
			Case "Tamano"
				NumeroColumna = 5
		End Select
	End Function


	Public Shared Function EjecutaInstruccionRetorna1(ByVal PStrsql As String, ByVal Bd As Byte, ByRef PBolMensaje As Boolean) As Double
		Dim Cmd As New Cl_EjecutarSQL(Bd)

		Try
			Return CDbl(Cmd.SelectSqlString(PStrsql, PBolMensaje))

		Catch ex As Exception
			Return 0
		End Try

	End Function




	Public Function QuitaCaracteres(ByVal PstrDato As String, ByRef PstrCaracter1 As String, ByRef PstrCaracter2 As String) As String
		Dim Palabra As String
		Dim Letra As String
		QuitaCaracteres = ""
		Palabra = PstrDato
		Do Until Len(Palabra) = 0
			Letra = VB.Left(Palabra, 1)
			If Letra = PstrCaracter1 Or Letra = PstrCaracter2 Then
			Else
				QuitaCaracteres = QuitaCaracteres & Letra
			End If
			Palabra = VB.Right(Palabra, Len(Palabra) - 1)

		Loop
	End Function





	Private Sub ErrorMessage()
		MsgBox("Error No:   " & Err.Number & vbCrLf & "Message:  " & Err.Description, MsgBoxStyle.Critical)
	End Sub

	Public Shared Sub AgregarDatNuevos()
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Datos ..."
		MostrarMensaje()
		AgregarDatos(BytCrearBase1)
		BolDatosAgr = True


	End Sub


	Public Shared Sub ModificarDatDefault()
		Dim Tabla As String
		BolDatosDef = True
		Strsql = "Select Table_Name as Tabla" & vbCrLf
		Strsql += "From INFORMATION_SCHEMA.tables" & vbCrLf
		Strsql += "where table_Type= 'BASE TABLE'" & vbCrLf
		Strsql += "Order by table_Name" & vbCrLf

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		Dim Proceso As Boolean

		For J = 0 To Lector.Rows.Count - 1

			Tabla = Lector.Rows(J)("Tabla")
			Proceso = True
			If UCase(VB.Left(Tabla, 4)) = "MSYS" Then
				Proceso = False
			End If

			If UCase(Tabla) = "SWITCHBOARD" Then
				Proceso = False
			End If

			If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
				Proceso = False
			End If
			If UCase(Tabla) = "SYSDIAGRAMS" Then
				Proceso = False
			End If
			If Proceso Then

				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Validando Datos " & Tabla
				MostrarMensaje()
				If ModificaDatosCamposTabla(Tabla) = False Then
					BolDatosDef = False
				End If

			End If



		Next J



	End Sub







	Private Sub AgregarDatosAbasto()
		Call CargarTablaNew("TblTiposInterfaz", False)
		If BytCrearBase1 = 1 Then
			Call CargarTablaNew("TblBancos", False)
			Call CargarTablaNew("TblCanales", False)
			Call CargarTablaNew("TblFormaCobros", False)
			Call CargarTablaNew("TblFormaPago", False)
			Call CargarTablaNew("TblInspectores", False)
			Call CargarTablaNew("TblRegion", False)
			Call CargarTablaNew("TblSectores", False)
			Call CargarTablaNew("TblSupervisores", False)
			Call CargarTablaNew("TblTipoConceptos", False)
			'CargarTablaNew ("TblTipoCuentas")
			Call CargarTablaNew("TblTiposTercero", False)
			Call CargarTablaNew("TblGrupoConceptos", False)
		End If

	End Sub





























	Public Shared Function CamposObligatorios(ByVal PintTipoBase As Byte) As Boolean
		CamposObligatorios = True
		'   Exit Function
		If BytCrearBase1 = 1 Then
			Exit Function
		End If

		If Forma1.ChkNoValidar1.CheckState = 1 Then
			Exit Function
		End If
		If PintTipoBase = 1 Or PintTipoBase = 0 Then
			If Forma1.ChkNoValidar1.Checked = False Then



				If ValidaCampoTabla("TblTerceros", "StrMail", "StrEMail", True, True) = False Then
					CamposObligatorios = False
				End If
				If ValidaCampoTabla("TblTerceros", "StrTipoId", "StrTipoIdentificacion", True, True) = False Then
					CamposObligatorios = False
				End If



				'CamposObligatorios = False
			End If


			'If ValidaTabla("TblParametrosContabilidadAdm", "TblParametrosContabilidad") = False Then
			'   CamposObligatorios = False
			'End If


		End If





	End Function

	Public Shared Function CodigoObjeto(ByVal PStrObjeto As String) As Integer
		Dim Strsql As String
		Strsql = "select id from sysobjects where Name = '" & PStrObjeto & "'"
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			CodigoObjeto = CInt(Lector.Rows(J)("Id"))



		Next J


	End Function
	Public Shared Function NombreObjeto(ByVal PIntObjeto As Integer, ByVal Porigen As Byte) As String
		NombreObjeto = ""
		Dim Strsql As String
		Strsql = "select name from sysobjects where Id = " & PIntObjeto
		Dim Cmd As New Cl_EjecutarSQL(Porigen)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			NombreObjeto = Lector.Rows(J)("Name")
		Next J


	End Function
	Private Function CondicionCheck(ByVal PRestriccion As String, ByVal Porigen As Byte) As String
		CondicionCheck = ""
		Dim Strsql As String
		Strsql = "select Check_clause as Name" & vbCrLf
		Strsql += "from INFORMATION_SCHEMA.CHECK_CONSTRAINTS" & vbCrLf
		Strsql += "Where constraint_Name = '" & PRestriccion & "'" & vbCrLf
		Dim Cmd As New Cl_EjecutarSQL(Porigen)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			CondicionCheck = Lector.Rows(J)("Name")
		Next J


	End Function
	Private Sub XCargarTabla(ByVal PTabla As String, ByRef PbolActualiza As Boolean, ByRef PCampos As Byte, ByRef PintPos1 As Short, Optional ByRef Pintpos2 As Short = 0, Optional ByRef Pintpos3 As Short = 0)
		Dim Strsql As String
		Dim StrCondicion As String = ""
		Dim PbytNuevo As Byte
		Strsql = "select * from " & PTabla

		Dim CmdM As New Cl_EjecutarSQL(0)
		Dim LectorM As New DataTable
		LectorM = CmdM.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		Dim TipoD As String
		For J = 0 To LectorM.Rows.Count - 1
			'Lector.Rows(J)("Valor")
			TipoD = VB.Left(LectorM.Columns(PintPos1).DataType.Name, 3)
			Select Case TipoD
				Case "Str"
					StrCondicion = " Where " & LectorM.Columns(PintPos1).ColumnName & "  = '" & LectorM.Rows(J)(PintPos1) & "'"
				Case "Int"
					StrCondicion = " Where " & LectorM.Columns(PintPos1).ColumnName & "  = " & LectorM.Rows(J)(PintPos1)

				Case Else
					TipoD = TipoD
			End Select
			If PCampos > 1 Then
				TipoD = VB.Left(LectorM.Columns(Pintpos2).DataType.Name, 3)
				Select Case TipoD
					Case "Str"
						StrCondicion += " And " & LectorM.Columns(Pintpos2).ColumnName & "  = '" & LectorM.Rows(J)(Pintpos2) & "'"
					Case "Int"
						StrCondicion += " And " & LectorM.Columns(Pintpos2).ColumnName & "  = " & LectorM.Rows(J)(Pintpos2)

					Case Else
						TipoD = TipoD
				End Select
			End If
			If PCampos > 2 Then
				TipoD = VB.Left(LectorM.Columns(Pintpos3).DataType.Name, 3)
				Select Case TipoD
					Case "Str"
						StrCondicion += " And " & LectorM.Columns(Pintpos3).ColumnName & "  = '" & LectorM.Rows(J)(Pintpos3) & "'"
					Case "Int"
						StrCondicion += " And " & LectorM.Columns(Pintpos3).ColumnName & "  = " & LectorM.Rows(J)(Pintpos3)

					Case Else
						TipoD = TipoD
				End Select
			End If
			If PCampos > 3 Then
				TipoD = TipoD
			End If


			Strsql = "select * from " & PTabla
			Strsql = Strsql & StrCondicion


			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			PbytNuevo = 0
			Dim NuevaFila As DataRow = Lector.NewRow
			If Lector.Rows.Count = 0 Then
				'Lector.NewRow()

				PbytNuevo = 1
			End If
			Dim I As Integer
			If PbolActualiza = True Or PbytNuevo = 1 Then
				For I = 0 To LectorM.Columns.Count - 1
					If PbytNuevo = 1 Then
						NuevaFila(I) = LectorM.Rows(J)(I)

					Else
						Lector.Rows(0)(I) = LectorM.Rows(J)(I)
					End If


				Next I
				If PbytNuevo = 1 Then
					Lector.Rows.Add(NuevaFila)
				End If
				Cmd.ActualizarDatosDataSet2("TB1")
			End If



		Next J




	End Sub


	Public Function xBloquearBase2() As Boolean
		Cl_FuncionesBD.ConectarBd(4, True)
		Strsql = "ALTER database " & Forma1.TxtDatos.Text
		Strsql = Strsql & " Set SINGLE_USER  "
		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			xBloquearBase2 = True
		End If
		Cl_FuncionesBD.DesConectarBd(1)



	End Function
	Public Sub XDesBloquearBase2()
		Cl_FuncionesBD.ConectarBd(4, True)
		Strsql = " ALTER database " & Forma1.TxtDatos.Text
		Strsql = Strsql & " Set MULTI_USER  "
		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			Cl_FuncionesForms.MensajeSatisfactorio("Base de Datos DesBloqueada")
		End If
		Cl_FuncionesBD.DesConectarBd(1)


	End Sub
	Public Sub RepararBase2()
		Strsql = " ALTER database " & Forma1.TxtDatos.Text
		Strsql = " DBCC CHECKDB(" & Forma1.TxtDatos.Text
		If Cl_FuncionesForms.MensajeInterrogacion("Reparacion Simple?", False) = System.Windows.Forms.DialogResult.Yes Then
			Strsql = Strsql & ",REPAIR_REBUILD)"
		Else
			Strsql = Strsql & ",REPAIR_ALLOW_DATA_LOSS)"
		End If

		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			Cl_FuncionesForms.MensajeSatisfactorio("Base de Datos Reparada")
		End If


	End Sub

	''' <summary>
	''' 
	''' </summary>
	''' <param name="PStrsql"></param>
	''' <param name="Bd">0=Base de datos Modelo;1=Base de datos sql; 2 =Base de datos access; 3=Base de datos Wap; 4=Base de datos Master</param>
	''' <param name="PbytMensaje"></param>
	''' <returns></returns>
	''' <remarks></remarks>




	Public Shared Function EjecutaInstruccion(ByVal PStrsql As String, ByVal Bd As Byte, ByRef PbytMensaje As Byte) As String
		Dim Cmd As New Cl_EjecutarSQL(Bd)
		Dim Ejecuta As String

		Try
			Select Case Bd
				Case 2
					Ejecuta = Cmd.EjecutarSqlOldb(PStrsql)
				Case Else
					Ejecuta = Cmd.EjecutarSql(PStrsql)

			End Select


			If Ejecuta <> "OK" Then
				If PbytMensaje = 1 Then
					Cl_FuncionesForms.MensajeError(Ejecuta)

				End If


			End If
			Cl_VariablesGlobales.Resultado = Ejecuta
			Return Ejecuta
		Catch ex As Exception
			Return ""
		End Try
	End Function
	Public Shared Function EjecutaInstruccionUt(ByVal PTabla As String, ByVal PStrsql As String, ByVal Bd As Byte, ByRef PbytMensaje As Byte) As String
		Dim Cmd As New Cl_EjecutarSQL(Bd)
		Dim Ejecuta As String
		Dim SqlI As String
		Dim SqlF As String
		Dim Sql As String
		SqlI = "BEGIN TRANSACTION" & vbCrLf
		SqlI += "SET QUOTED_IDENTIFIER ON" & vbCrLf
		SqlI += "SET ARITHABORT ON" & vbCrLf
		SqlI += "SET NUMERIC_ROUNDABORT OFF" & vbCrLf
		SqlI += "SET CONCAT_NULL_YIELDS_NULL ON" & vbCrLf
		SqlI += "SET ANSI_NULLS ON" & vbCrLf
		SqlI += "SET ANSI_PADDING ON" & vbCrLf
		SqlI += "SET ANSI_WARNINGS ON" & vbCrLf
		SqlI += "COMMIT" & vbCrLf

		SqlF = "BEGIN TRANSACTION" & vbCrLf
		SqlF += "ALTER TABLE " & PTabla & " SET (LOCK_ESCALATION = TABLE)" & vbCrLf
		SqlF += "COMMIT" & vbCrLf


		Try
			Sql = SqlI & vbCrLf
			Sql += "BEGIN TRANSACTION" & vbCrLf
			Sql += PStrsql & vbCrLf
			Sql += "COMMIT" & vbCrLf
			Sql += SqlF & vbCrLf


			Ejecuta = Cmd.EjecutarSql(Sql)

			If Ejecuta <> "OK" Then
				'se valida si es la tabla denominaciones para eliminarla.
				If PTabla = "TblDenominaciones" Then
					EliminarTabla(PTabla)
				End If

				If PbytMensaje = 1 Then
					Cl_FuncionesForms.MensajeError(Ejecuta)

				End If


			End If
			Cl_VariablesGlobales.Resultado = Ejecuta
			Return Ejecuta
		Catch ex As Exception
			Return ""
		End Try
	End Function

	Public Shared Function CrearVista(ByVal PstrTabla As Object, ByRef pstrSQL As Object) As Boolean
		CrearVista = CrearVistaSql(PstrTabla, pstrSQL)


	End Function
	Public Shared Function CrearVistaSql(ByVal PstrTabla As Object, ByRef pstrSQL As Object) As Boolean
		Dim Strsql As String
		CrearVistaSql = False
		If VB.Left(PstrTabla, 1) = "~" Then
			Exit Function
		End If
		If CBool(UCase(CStr(VB.Left(pstrSQL, 6) <> "SELECT"))) Then
			Exit Function
		End If
		Strsql = " Create View " & PstrTabla
		Strsql = Strsql & " As "
		Strsql = Strsql & pstrSQL
		If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
			CrearVistaSql = True
		End If



	End Function

	Private Sub CompactarDatosSql(ByVal PstrBase As String)
		Dim Strsql As String
		'Strsql = "BACKUP LOG " & PstrBase & " WITH TRUNCATE_ONLY"
		'EjecutaInstruccion(StrSql, 1, 1)
		'Strsql = "DBCC SHRINKDATABASE(" & PstrBase & ", 10)"
		Strsql = "DBCC SHRINKDATABASE(" & PstrBase & ")"
		EjecutaInstruccion(Strsql, 1, 1)
	End Sub

	Public Shared Sub QuitarTriggers()
		Dim Strsql As String
		Dim PStrTriger As String
		Strsql = " SELECT name FROM sysobjects"
		Strsql = Strsql & " WHERE type = 'TR'"





		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			PStrTriger = Lector.Rows(J)("Name")
			'If Left(PStrTriger, 10) <> "TgAuditHgi" Then
			Strsql = "Drop trigger " & PStrTriger
			EjecutaInstruccion(Strsql, 1, 1)
			'End If

		Next J


	End Sub
	Public Shared Sub QuitarIndices(Optional PTabla As String = "")

		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Indices...."
		MostrarMensaje()
		Dim Tabla As String
		Dim Indice As String

		Strsql = "SELECT t.name AS Tabla, i.name AS Indice, i.type_desc" & vbCrLf
		Strsql = Strsql & ",i.data_space_id, f.name AS [Filegroup Name]" & vbCrLf
		Strsql = Strsql & "FROM sys.indexes AS i" & vbCrLf
		Strsql = Strsql & "JOIN sys.filegroups AS f ON i.data_space_id = f.data_space_id" & vbCrLf
		Strsql = Strsql & "JOIN sys.tables as t ON i.object_id = t.object_id" & vbCrLf
		If PTabla <> "" Then
			Strsql = Strsql & "Where t.name = '" & PTabla & "'" & vbCrLf
		End If

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Try



				Tabla = Lector.Rows(J)("Tabla")
				Indice = ""
				Try
					Indice = Lector.Rows(J)("Indice")
				Catch ex As Exception
				End Try
				If Len(Indice) > 0 Then

					Strsql = " DROP Index " & Tabla & "." & Indice
					EjecutaInstruccion(Strsql, 1, 1)
				End If

			Catch ex As Exception

			End Try



		Next J




	End Sub


	Private Function x1ReordenarColumnas(ByVal PTabla As String) As Boolean
		Dim Strsql As String


		Dim Campos As String
		Dim Campo2 As String = ""
		Dim Pid1 As Boolean = False
		Select Case PTabla
			Case "TblCitas", "TblLocales"
				PTabla = PTabla
		End Select
		BorraTabla("TblTempo")
		'Strsql = "EXEC sp_rename '" & PTabla & "', 'TblTempo'"

		Strsql = "Select  * into TblTempo from " & PTabla
		EjecutaInstruccion(Strsql, 1, 1)
		BorraTabla(PTabla)
		If CrearTabla(PTabla) = True Then
			Lista.Tabla = PTabla
			Lista.Campo = ""
			Lista.Accion = "Reordenar"
			Lista.Tipo = ""
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"

			Muestralista()
			BolLista = False
			RecorrerCamposTabla(PTabla, False)
			BolLista = True


			Strsql = "ALTER TABLE " & PTabla
			Strsql = Strsql & " DROP COLUMN A"
			EjecutaInstruccion(Strsql, 1, 1)
			Campos = CamposTablaUt(PTabla, Pid1, Campo2)
			Strsql = "insert into " & PTabla & "(" & Campos & vbCrLf

			'Strsql = " CREATE TABLE " & PTabla & " AS "
			If Pid1 Then
				'Strsql += ",Id" & vbCrLf
			End If
			Strsql += ")" & vbCrLf
			'Strsql += " Select " & Campos
			Strsql += " Select " & CamposTablaTipo(PTabla, Pid1, Campo2)
			If Pid1 Then
				'Strsql += ", Row_number() Over (ORDER BY " & Campo1 & ") as Id"
			End If


			Strsql += " from TblTempo" & vbCrLf
			If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
				'BorraTabla("TblTempo")
				MuestraResultadoLista(True)
			Else
				BorraTabla(PTabla)
				Strsql = "EXEC sp_rename TblTempo,'" & PTabla & "'"
				EjecutaInstruccion(Strsql, 1, 1)
				MuestraResultadoLista(False)

			End If

			'RecorrerCamposTabla((PTabla))

		End If

	End Function
	Public Shared Function ReordenarColumnas(ByVal PTabla As String) As Boolean
		Dim Strsql As String


		Dim Campos As String
		Dim Campo2 As String = ""
		Dim Pid1 As Boolean = False
		Select Case PTabla
			Case "TblCitas", "TblLocales"
				PTabla = PTabla
		End Select
		QuitarDefaultTabla(PTabla)
		BorraTabla("TblTempo")
		Strsql = "EXEC sp_rename '" & PTabla & "', 'TblTempo'"

		'Strsql = " select  * into TblTempo from " & PTabla
		EjecutaInstruccion(Strsql, 1, 1)
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cambiando posiciones ..." & PTabla
		MostrarMensaje()

		BorraTabla(PTabla)
		If CrearTabla(PTabla) = True Then
			Lista.Tabla = PTabla
			Lista.Campo = ""
			Lista.Accion = "Reordenar"
			Lista.Tipo = ""
			Lista.Tamano1 = ""
			Lista.Resultado = "Procesando"

			Muestralista()
			BolLista = False

			Dim Prec As Boolean
			Veces = 0
			Prec = False
			Do Until Prec = True
				Veces += 1
				Prec = RecorrerCamposTabla(PTabla, False)
			Loop


			BolLista = True


			Strsql = "ALTER TABLE " & PTabla
			Strsql = Strsql & " DROP COLUMN A"
			EjecutaInstruccion(Strsql, 1, 1)
			Campos = CamposTablaUt(PTabla, Pid1, Campo2)
			Strsql = "insert into " & PTabla & "(" & Campos & vbCrLf

			'Strsql = " CREATE TABLE " & PTabla & " AS "
			If Pid1 Then
				'Strsql += ",Id" & vbCrLf
			End If
			Strsql += ")" & vbCrLf
			Strsql += " Select " & Campos
			'Strsql += " Select " & CamposTablaTipo(PTabla, Pid1, Campo2)
			If Pid1 Then
				'Strsql += ", Row_number() Over (ORDER BY " & Campo1 & ") as Id"
			End If


			Strsql += " from TblTempo" & vbCrLf
			If PTabla = "TblDetalleDocumentos" Then
				Strsql += "order by IntId " & vbCrLf
			End If
			If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
				'BorraTabla("TblTempo")
				MuestraResultadoLista(True)
			Else
				BorraTabla(PTabla)
				Strsql = "EXEC sp_rename TblTempo,'" & PTabla & "'"
				EjecutaInstruccion(Strsql, 1, 1)
				MuestraResultadoLista(False)

			End If

			'RecorrerCamposTabla((PTabla))

		End If

	End Function
	Public Shared Sub CargarTablaNew(ByVal PTabla As String, ByVal PbolActualiza As Boolean, Optional ByVal PbolElimina As Boolean = False, Optional ByVal PSoloBuevo As Boolean = False)
		'Public Shared Sub CargarTablaNew(ByVal PTabla As String, ByVal PbolActualiza As Boolean, Optional ByVal PbolElimina As Boolean = False)
		Dim Strsql As String
		Dim StrCondicion As String = ""
		Dim PbytNuevo As Byte
		Dim Vclave(1) As Clave
		ClaveTabla(PTabla, Vclave)
		Strsql = "select * from " & PTabla
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Datos ..." & PTabla
		MostrarMensaje()


		If PSoloBuevo Then
			Dim CmdDat As New Cl_EjecutarSQL(1)
			Dim LectorDat As New DataTable
			LectorDat = CmdDat.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			If LectorDat.Rows.Count > 0 Then

				Exit Sub
			End If


		End If





		Dim CmdMA As New Cl_EjecutarSQL(0)
		Dim LectorMA As New DataTable
		LectorMA = CmdMA.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		Dim x As Integer
		For J = 0 To LectorMA.Rows.Count - 1
			Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorMA.Rows.Count - 1
			'MostrarMensaje()
			StrCondicion = ""
			For x = 1 To UBound(Vclave)
				If Len(StrCondicion) = 0 Then
					StrCondicion = " Where "
				Else
					StrCondicion += " And "
				End If
				Select Case Vclave(x).Tipo
					Case "nvarchar", "varchar", "datetime", "smalldatetime"
						StrCondicion += Vclave(x).Campo & "  = '" & LectorMA.Rows(J)(Vclave(x).Posicion - 1) & "'"
					Case "tinyint", "smallint", "int", "numeric", "float"
						StrCondicion += Vclave(x).Campo & " = " & LectorMA.Rows(J)(Vclave(x).Posicion - 1)
					Case "bit"
						StrCondicion += Vclave(x).Campo & " = " & CInt(LectorMA.Rows(J)(Vclave(x).Posicion - 1))
					Case Else

				End Select
			Next x

			Try


				Strsql = "select * from " & PTabla
				Strsql = Strsql & StrCondicion


				Dim CmdA As New Cl_EjecutarSQL(1)
				Dim LectorA As New DataTable
				LectorA = CmdA.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

				PbytNuevo = 0
				Dim NuevaFila As DataRow = LectorA.NewRow
				If LectorA.Rows.Count = 0 Then
					'Lector.NewRow()


					PbytNuevo = 1
				End If
				Dim I As Integer
				If PbolActualiza = True Or PbytNuevo = 1 Then
					For I = 0 To LectorMA.Columns.Count - 1
						If PbytNuevo = 1 Then
							NuevaFila(I) = LectorMA.Rows(J)(I)

						Else
							LectorA.Rows(0)(I) = LectorMA.Rows(J)(I)
						End If


					Next I
					If PbytNuevo = 1 Then
						LectorA.Rows.Add(NuevaFila)
					End If
					CmdA.ActualizarDatosDataSet2("TB1")
				End If
			Catch ex As Exception

			End Try


		Next J




		If PbolElimina Then





			Strsql = "select * from " & PTabla

			Dim CmdB As New Cl_EjecutarSQL(1)
			Dim LectorB As New DataTable
			LectorB = CmdB.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			J = 0
			x = 0
			For J = 0 To LectorB.Rows.Count - 1
				Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorB.Rows.Count - 1
				StrCondicion = ""
				For x = 1 To UBound(Vclave)
					If Len(StrCondicion) = 0 Then
						StrCondicion = " Where "
					Else
						StrCondicion += " And "
					End If
					Select Case Vclave(x).Tipo
						Case "nvarchar", "varchar", "datetime", "smalldatetime"
							StrCondicion += Vclave(x).Campo & "  = '" & LectorB.Rows(J)(Vclave(x).Posicion - 1) & "'"
						Case "tinyint", "int", "smallint", "numeric", "float"
							StrCondicion += Vclave(x).Campo & " = " & LectorB.Rows(J)(Vclave(x).Posicion - 1)
						Case "bit"
							StrCondicion += Vclave(x).Campo & " = " & CInt(LectorB.Rows(J)(Vclave(x).Posicion - 1))
						Case Else

					End Select
				Next x

				Try


					Strsql = "select * from " & PTabla & vbCrLf
					Strsql += StrCondicion & vbCrLf


					Dim CmdMB As New Cl_EjecutarSQL(0)
					Dim LectorMB As New DataTable
					LectorMB = CmdMB.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

					PbytNuevo = 0
					If LectorMB.Rows.Count = 0 Then
						LectorB.Rows.Item(J).Delete()
						CmdMB.ActualizarDatosDataSet2("TB1")
						Strsql = "Delete from " & PTabla & vbCrLf
						Strsql += StrCondicion & vbCrLf
						Cl_Funciones.EjecutaInstruccion(Strsql, 1)
					Else

					End If
				Catch ex As Exception

				End Try


			Next J

		End If




	End Sub
	Public Shared Sub AgregarDatos(ByVal BytCrearBase1 As Byte)
		Dim Strsql As String
		Strsql = "Delete From TblConsultas" & vbCrLf
		Strsql += "Where IntTipo = 1" & vbCrLf
		If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then

		End If



		If BytCrearBase1 = 1 Then
			Call CargarTablaNew("TblCalendarioAdm", False)
			Call CargarTablaNew("TblCalendarioNom", False)
			Call CargarTablaNew("TblEmpresas", False)

			Call CargarTablaNew("TblFondos", False)
			Call CargarTablaNew("TblGrupoActivos", False)
			Call CargarTablaNew("TblOperaciones", False)
			Call CargarTablaNew("TblPrecioUnitario", False)
			Call CargarTablaNew("TblRegistro", False)
			Call CargarTablaNew("TblRetenedores", False)
			'Call CargarTablaNew("TblTarifasArp", False)

			Call CargarTablaNew("TblTipos", False)
			Call CargarTablaNew("TblTiposRecibo", False)
			Call CargarTablaNew("TblTiposTercero", False)
			Call CargarTablaNew("TblTerParametro1", False)
			Call CargarTablaNew("TblTransacciones", False)
			'Call CargarTablaNew("TblTurnos", False)
			Exit Sub
		End If
        Call CargarTablaNew("[__MigrationHistory]", True)
        Call CargarTablaNew("TblActividadEco", False)
        Call CargarTablaNew("TblTarifasCree", False)
		Call CargarTablaNew("TblAreas", False)
		Call CargarTablaNew("TblActParametro1", False)
		Call CargarTablaNew("TblBancos", False)
		Call CargarTablaNew("TblBarrios", False)
		Call CargarTablaNew("TblBodegas", False)
		Call CargarTablaNew("TblCargos", False)
		Call CargarTablaNew("TblCategoriasProd", False)
		Call CargarTablaNew("TblCategoriaPuntos", False)
		Call CargarTablaNew("TblCausas", False)
		Call CargarTablaNew("TblCCosto", False)
		Call CargarTablaNew("TblCiudades", False)
		Call CargarTablaNew("TblClases", False)
		Call CargarTablaNew("TblColores", False)
		Call CargarTablaNew("TblComprobantes", False)
		Call CargarTablaNew("TblConActivos", False)
		Call CargarTablaNew("TblConceptosPago", False)
		Call CargarTablaNew("TblConceptosNom", False)
		Call CargarTablaNew("TblConceptosNomDIAN", False)
		Call CargarTablaNew("TblConceptosNotasDIAN", True)
		Call CargarTablaNew("TblConceptosDocAdicionalDIAN", True)
		Call CargarTablaNew("TblFormasdePagoDIAN", True)
		Call CargarTablaNew("TblConsultas", True)
		Call CargarTablaNew("TblCorreosCampanias", True)
		Call CargarTablaNew("TblCrmParametro1", False)
		Call CargarTablaNew("TblCrmParametro2", False)
		Call CargarTablaNew("TblCrmParametro3", False)
		Call CargarTablaNew("TblCrmParametro4", False)
		Call CargarTablaNew("TblDescuentos", False)
		Call CargarTablaNew("TblDescuentosDian", True)
		Call CargarTablaNew("TblDepartamento", True)
		Call CargarTablaNew("TblDiasSinIva", False)
		Call CargarTablaNew("TblDivipola", True)
		Call CargarTablaNew("TblDocParametro1", False)
		Call CargarTablaNew("TblEducacion", False)
		Call CargarTablaNew("TblEmpleados", False)
		Call CargarTablaNew("TblEncTipoEncuestas", False)
		Call CargarTablaNew("TblEncTipoPreguntas", False)
		Call CargarTablaNew("TblEncPreguntas", False)

		Call CargarTablaNew("TblEntidades", False)
		Call CargarTablaNew("TblEstado", False)
		Call CargarTablaNew("TblEstados", False)
		Call CargarTablaNew("TblEscolaridad", False)
		Call CargarTablaNew("TblEstablecimientos", False)
		Call CargarTablaNew("TblAgendaEstados", False)
		Call CargarTablaNew("TblEventos", False)
		Call CargarTablaNew("TblFondos", False, False, True)
		Call CargarTablaNew("TblFormasdePago", False)
		Call CargarTablaNew("TblFormasdePagoDIAN", True)
		Call CargarTablaNew("TblFrecuencias", False)
		Call CargarTablaNew("TblGrupoActivos", False)
		Call CargarTablaNew("TblGrupos", False)
		Call CargarTablaNew("TblGruposConcepto", True)
		Call CargarTablaNew("TblGruposUGPP", True)

		Call CargarTablaNew("TblImpuesto1", False)
		Call CargarTablaNew("TblInformesMant", False)

		Call CargarTablaNew("TblIvas", False)
		Call CargarTablaNew("TblLineas", False)
		Call CargarTablaNew("TblLocales", False)
		Call CargarTablaNew("TblLotes", False)
		Call CargarTablaNew("TblMMConceptos", True, True)
		Call CargarTablaNew("TblMMFormatos", True, True)
		Call CargarTablaNew("TblMMFormatosValor", True, True)
		Call CargarTablaNew("TblMMConceptosFormato", True, True)
		Call CargarTablaNew("TblModelos", False)
		Call CargarTablaNew("TblMonedas", False)
		Call CargarTablaNew("TblNivelEvento", False)
		Call CargarTablaNew("TblOportunidades", False)
		Call CargarTablaNew("TblParametrosCia", False)
		Call CargarTablaNew("TblParentesco", False)
		Call CargarTablaNew("TblPerfiles", False)
		Call CargarTablaNew("TblPOSParametro1", False)
		Call CargarTablaNew("TblPOSParametro2", False)
		Call CargarTablaNew("TblPrioridadesEventos", False)
		Call CargarTablaNew("TblProductos", False)
		Call CargarTablaNew("TblProdParametro1", False)
		Call CargarTablaNew("TblProdParametro2", False)
		Call CargarTablaNew("TblProdParametro3", False)
		Call CargarTablaNew("TblProdParametro4", False)
		Call CargarTablaNew("TblProdParametro5", False)
		Call CargarTablaNew("TblProdParametro6", False)
		Call CargarTablaNew("TblProvTecnologico", True)
		Call CargarTablaNew("TblPlanContablePCGA", False)
		Call CargarTablaNew("TblPlanContableNIIF", False)
		Call CargarTablaNew("TblPlantillaCorreo", False)
		Call CargarTablaNew("TblPuesto", False)

		Call CargarTablaNew("TblReferenciaLinea", False)
		Call CargarTablaNew("TblReferenciaMarca", False)
		Call CargarTablaNew("TblReferencias", False)
		Call CargarTablaNew("TblRegimenLab", False)
		Call CargarTablaNew("TblRegimenTrib", True, True)
		Call CargarTablaNew("TblRegistro", False, True)
		Call CargarTablaNew("TblResultados", False)
		Call CargarTablaNew("TblResponsabilidadesDIAN", True)
		Call CargarTablaNew("TblRetencionFte", False)
		Call CargarTablaNew("TblRetFuente", False)
		Call CargarTablaNew("TblRetMinFuente", False)

		Call CargarTablaNew("TblSmsCampanias", False)
		Call CargarTablaNew("TblSubCCosto", False)
		Call CargarTablaNew("TblSucursales", False)
		Call CargarTablaNew("TblSectores", False)
		Call CargarTablaNew("TblTallas", False)
		Call CargarTablaNew("TblTareasTipos", True)
		Call CargarTablaNew("TblTareasTiposParametros", True)
		Call CargarTablaNew("TblTarifasArp", False)
		Call CargarTablaNew("TblTerceros", False)
		Call CargarTablaNew("TblTerParametro1", False)
		Call CargarTablaNew("TblTerParametro2", False)
		Call CargarTablaNew("TblTerParametro3", False)
		Call CargarTablaNew("TblTerParametro4", False)
		Call CargarTablaNew("TblTerParametro5", False)
		Call CargarTablaNew("TblTipoContrato", True)
		Call CargarTablaNew("TblTipoConceptosNom", False)
		Call CargarTablaNew("TblTipoProcesoPuntosColombia", True)
		Call CargarTablaNew("TblTipos", False)
		Call CargarTablaNew("TblTiposAnalisis", True)
		Call CargarTablaNew("TblTiposCalificacionAnalisis", True)
		Call CargarTablaNew("TblTiposCartera", False)
		Call CargarTablaNew("TblTiposCotizantes", False)
		Call CargarTablaNew("TblTiposCorreo", True)
		Call CargarTablaNew("TblTiposEvento", False)
		Call CargarTablaNew("TblTiposInterfazAdm", False)
		Call CargarTablaNew("TblTiposInterfazNom", False)
		Call CargarTablaNew("TblTransportadoras", True)
		'Call CargarTablaNew("TblTiposLiquidacionNom", False)

		Call CargarTablaNew("TblTiposTercero", False)
		Call CargarTablaNew("TblTransportadores", False)
		Call CargarTablaNew("TblTurnos", False)
		Call CargarTablaNew("TblUnidades", False)
		Call CargarTablaNew("TblVariables", False)
		Call CargarTablaNew("TblVendedores", False)
		Call CargarTablaNew("TblVersiones", False)
		Call CargarTablaNew("TblZonas", False)
		Call CargarTablaNew("TblUbicaciones", False)
		'se desactiva ya que estaba creando el usuario admin en las bases de datos
		'Call CargarTablaNew("TblUsuarios", False)
		'Call CargarTablaNew("TblUsuariosXPerfil", False)




	End Sub
	Public Shared Function EsCampoAutoNumericoUt(ByVal bd As Byte, ByVal Ptabla As String, ByVal PCampo As String) As Boolean
		Dim Strsql As String
		Strsql = "SELECT COUNT(TABLE_NAME)"
		Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
		Strsql = Strsql & " WHERE COLUMNPROPERTY ( OBJECT_ID(QUOTENAME(TABLE_NAME)), COLUMN_NAME, 'IsIdentity') = 1"
		Strsql = Strsql & " AND TABLE_NAME = '" & Ptabla & "'"
		Strsql = Strsql & " AND COLUMN_NAME = '" & PCampo & "'"
		If EjecutaInstruccionRetorna1(Strsql, bd, True) > 0 Then
			Return True
		Else
			Return False
		End If

	End Function


	Private Sub CmdHgiNetNom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Try
			If PreparaProceso(0) = False Then
				Exit Sub
			End If

			PreparaHgiNetIni()
			PreparaHgiNetNom()
			PreparaHgiNetFin1()
			MsgBox("Proceso Finalizado")
			TerminaProceso(0)
		Catch ex As Exception
			MsgBox("Proceso no Finalizado")
		End Try
	End Sub

	Private Sub CmdUnir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		If PreparaProceso(0) = True Then

			UnirBases()
			TerminaProceso(0)
		End If
	End Sub
	Private Sub UnirBases()
		Dim Tabla As String

		Strsql = " select Table_Name as Tabla"
		Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
		Strsql = Strsql & " where table_Type= 'BASE TABLE'"
		Strsql = Strsql & " Order by Table_Name"
		Cl_Funciones.IniciarBarrarProgreso("Uniendo Tablas", True, False)

		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		For J = 0 To Lector.Rows.Count - 1
			Tabla = Lector.Rows(J)("Tabla")
			If UCase(VB.Left(Tabla, 3)) = "TBL" Then
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Uniendo Tabla " & Tabla
				'MostrarMensaje()

				'UnirTablas(Tabla)
				Call CargarTablaNew(Tabla, False)
				'Call CargarTablaNewTotal1(Tabla, False)
				'EnviarTabla(Tabla)

			End If
		Next J
		Cl_Funciones.PararBarraProgreso()
		Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
	End Sub
	Private Sub UnirTablas(ByVal Ptabla As String)
		Dim Campos As String
		Dim Pid As Boolean
		Strsql = "Select * From " & Ptabla
		Dim Cmd As New Cl_EjecutarSQL(0)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Dim Valores As String = ""
		Dim Ingresa As Boolean


		Dim J, I As Integer
		For J = 0 To Lector.Rows.Count - 1
			Campos = CamposTablaUt(Ptabla, Pid, "")
			Strsql = "insert into " & Ptabla & "(" & Campos & vbCrLf
			If Pid Then
				Strsql += ",Id" & vbCrLf
			End If
			Strsql += ")" & vbCrLf
			Strsql += " Select '"
			Valores = ""
			For I = 0 To Lector.Columns.Count - 1
				Ingresa = True
				If EsCampoAutoNumericoUt(0, Ptabla, Lector.Columns(I).ColumnName) Then
					Ingresa = False
				End If
				If Ingresa Then
					If Len(Valores) > 0 Then
						Valores += ",'"
					End If
					If Pid Then
						Valores += "Row_number() Over (ORDER BY Id) as Id " & "'"
					Else
						Valores += Lector.Rows(J)(I).ToString & "'"
					End If
				End If
			Next
			Strsql += Valores
			If EjecutaInstruccion(Strsql, 1, 1) <> "OK" Then
				'Strsql = Strsql
			End If
		Next J
	End Sub

	Public Shared Sub Muestralista()
		If BolLista Then
			Item = Forma1.LstProcesos1.Items.Add(Lista.Tabla)
			Muestraitem()
			If Item.SubItems.Count > 1 Then
				Item.SubItems(1).Text = Lista.Campo
			Else
				Item.SubItems.Insert(1, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Campo))
			End If
			If Item.SubItems.Count > 2 Then
				Item.SubItems(2).Text = Lista.Accion
			Else
				Item.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Accion))
			End If
			If Item.SubItems.Count > 3 Then
				Item.SubItems(3).Text = Lista.Tipo
			Else
				Item.SubItems.Insert(3, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Tipo))
			End If
			If Item.SubItems.Count > 4 Then
				Item.SubItems(4).Text = Lista.Tamano1
			Else
				Item.SubItems.Insert(4, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Tamano1))
			End If
			If Item.SubItems.Count > 5 Then
				Item.SubItems(5).Text = Lista.Resultado
			Else
				Item.SubItems.Insert(5, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Resultado))
			End If
			With Forma1.LstProcesos1


				.Items(Forma1.LstProcesos1.Items.Count - 1).Selected = True
				.Items(Forma1.LstProcesos1.Items.Count - 1).Focused = True
				.FocusedItem.EnsureVisible()
				System.Windows.Forms.Application.DoEvents()
			End With

			'System.Windows.Forms.Application.DoEvents()
			'LstTabla.Update()
		Else
			Item.SubItems(1).Text = Veces

		End If


	End Sub
	Public Shared Sub MuestralistaArchivos()

		If BolLista Then
			Item = Forma1.LstArchivos.Items.Add(ListaArchivos.Archivo)
			If Item.SubItems.Count > 1 Then
				Item.SubItems(1).Text = ListaArchivos.Carpeta
			Else
				Item.SubItems.Insert(1, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, ListaArchivos.Carpeta))
			End If

			If Item.SubItems.Count > 2 Then
				Item.SubItems(2).Text = ListaArchivos.Resultado
			Else
				Item.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, ListaArchivos.Resultado))
			End If
			With Forma1.LstArchivos


				.Items(Forma1.LstArchivos.Items.Count - 1).Selected = True
				.Items(Forma1.LstArchivos.Items.Count - 1).Focused = True
				.FocusedItem.EnsureVisible()
				'System.Windows.Forms.Application.DoEvents()
			End With

		Else
			Item.SubItems(1).Text = Veces

		End If


	End Sub

	Public Shared Sub MuestraResultadoLista(ByVal Presultado As Boolean)
		If BolLista Then


			Dim Resultado As String
			If Presultado = True Then
				Resultado = "OK"
				BolProceso = False

			Else
				Dim res As String
				Resultado = Cl_VariablesGlobales.Resultado
				res = VB.Left(Resultado, 48)
				' quitar comentarios para agilizar 
				Select Case res
					Case "No se puede insertar el valor NULL en la columna"
						ActualizaCampoDefault(Lista.Tabla, Lista.Campo, "0")
						BolProceso = False
					Case Else
						res = VB.Left(Resultado, 14)
						Select Case res
							Case "El objeto 'DF_"
								If QuitarDefaultCampo(Lista.Tabla, Lista.Campo, False) Then
									BolProceso = False
								End If


							Case "El objeto 'Id_"
								QuitarRelaciones(Lista.Tabla)
								QuitarClaves(Lista.Tabla)
								QuitarIndices(Lista.Tabla)
								BolProceso = False
							Case "El objeto 'PK_"
								QuitarRelaciones(Lista.Tabla)
								QuitarClaves(Lista.Tabla)
								QuitarIndices(Lista.Tabla)
								BolProceso = False
							Case Else
								Select Case Lista.Tabla
									Case "TblMMTemporal"
										EliminarTabla(Lista.Tabla)
										BolProceso = False
									Case Else
								End Select
								res = Resultado
								If InStr(res, "de tipo estadísticas es dependiente de columna") > 0 Then
									QuitarEstad(Lista.Tabla)
									BolProceso = False
								End If
								If InStr(res, "La columna ya tiene un DEFAULT") > 0 Then
									QuitarDefaultCampo(Lista.Tabla, Lista.Campo, True)
									BolProceso = False
								End If
								If InStr(res, "Ya hay un objeto con el nombre 'DF") Then
									QuitarDefaultCampo(Lista.Tabla, Lista.Campo, True)
									BolProceso = False
								End If
								If InStr(res, "no es una restricción.No se puede quitar la restricción.") Then
									QuitarDefaultCampo(Lista.Tabla, Lista.Campo, True)
									BolProceso = False
								End If
								If res = "Conflicto de tipos de operandos: int es incompatible con uniqueidentifier" Then
									EliminaCampo(Lista.Tabla, "IdSeguridad")
								End If
						End Select
				End Select





			End If
			If Item.SubItems.Count > 5 Then
				Item.SubItems(5).Text = Resultado
			Else
				Item.SubItems.Insert(5, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Resultado))
			End If
			Item.Checked = Presultado
			Forma1.LstProcesos1.FocusedItem.EnsureVisible()
			System.Windows.Forms.Application.DoEvents()

		End If

	End Sub
	Public Shared Sub MuestraResultadoListaArchivos(ByVal Presultado As Boolean)
		If BolLista Then


			Dim Resultado1 As String
			If Presultado = True Then
				Resultado1 = "OK"


			Else
				Resultado1 = Cl_VariablesGlobales.Resultado


			End If
			If Item.SubItems.Count > 2 Then
				Item.SubItems(2).Text = Resultado1
			Else
				Item.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Resultado1))
			End If
			Item.Checked = Presultado
			Forma1.LstArchivos.FocusedItem.EnsureVisible()
			'System.Windows.Forms.Application.DoEvents()

		End If

	End Sub
	Public Shared Sub MostrarMensaje()
		Forma1.LblMensajeProceso1.Text = Cl_VariablesGlobales.BarraProgresoMensaje1
		System.Windows.Forms.Application.DoEvents()

	End Sub



	Private Shared Sub ClaveTabla(ByVal Ptabla As String, ByRef PClave As Clave())
		Dim Strsql As String

		Strsql = "select Claves.COLUMN_NAME as Campo" & vbCrLf
		Strsql += ",Claves.ORDINAL_POSITION as Posicion" & vbCrLf
		Strsql += ",Campos.DATA_TYPE as Tipo" & vbCrLf
		Strsql += "From INFORMATION_SCHEMA.KEY_COLUMN_USAGE as Claves" & vbCrLf
		Strsql += "inner join INFORMATION_SCHEMA.COLUMNS as Campos on Claves.COLUMN_NAME = Campos.COLUMN_NAME AND Claves.TABLE_NAME = Campos.TABLE_NAME" & vbCrLf
		Strsql += "Where CLAVES.Table_NAME = '" & Ptabla & "'" & vbCrLf
		Strsql += "And CLAVES.CONSTRAINT_NAME = 'PK_" & Ptabla & "'" & vbCrLf


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Procesa As Boolean = True
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0
		ReDim PClave(Lector.Rows.Count)
		For J = 0 To Lector.Rows.Count - 1
			Procesa = True
			PClave(J + 1).Campo = CStr(Lector.Rows(J)("Campo"))
			PClave(J + 1).Posicion = CInt(Lector.Rows(J)("Posicion"))
			PClave(J + 1).Tipo = CStr(Lector.Rows(J)("Tipo"))



		Next J



	End Sub
	Public Shared Sub XCargarTablaNewAb1(ByVal PTabla As String, ByVal PbolActualiza As Boolean, Optional ByVal PbolElimina As Boolean = False)
		Dim Strsql As String
		Dim StrCondicion As String = ""
		Dim PbytNuevo As Byte
		Dim Vclave(0) As Clave
		ClaveTabla(PTabla, Vclave)
		Strsql = "select * from " & PTabla
		Cl_VariablesGlobales.BarraProgresoMensaje1 = " Tabla " & PTabla
		Cl_VariablesGlobales.BarraProgresoMensaje2 = 0
		Dim CmdMA As New Cl_EjecutarSQL(0)
		Dim LectorMA As New DataTable
		LectorMA = CmdMA.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		If PTabla = "TblConceptoEmpleado" Then
			PTabla = PTabla

		End If

		Dim J As Integer
		J = 0
		Dim x As Integer
		For J = 0 To LectorMA.Rows.Count - 1
			Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorMA.Rows.Count - 1
			MostrarMensaje()
			StrCondicion = ""
			For x = 1 To UBound(Vclave)
				If Len(StrCondicion) = 0 Then
					StrCondicion = " Where "
				Else
					StrCondicion += " And "
				End If
				Select Case Vclave(x).Tipo
					Case "nvarchar", "varchar", "datetime", "smalldatetime"
						StrCondicion += Vclave(x).Campo & "  = '" & LectorMA.Rows(J)(Vclave(x).Posicion - 1) & "'"
					Case "int", "tinyint", "smallint", "numeric", "float"
						StrCondicion += Vclave(x).Campo & " = " & LectorMA.Rows(J)(Vclave(x).Posicion - 1)
					Case "bit"
						StrCondicion += Vclave(x).Campo & " = " & CInt(LectorMA.Rows(J)(Vclave(x).Posicion - 1))
					Case Else

				End Select
			Next x

			Try


				Strsql = "select * from " & PTabla
				Strsql = Strsql & StrCondicion


				Dim CmdA As New Cl_EjecutarSQL(1)
				Dim LectorA As New DataTable
				LectorA = CmdA.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

				PbytNuevo = 0
				Dim NuevaFila As DataRow = LectorA.NewRow
				If LectorA.Rows.Count = 0 Then
					'Lector.NewRow()


					PbytNuevo = 1
				End If
				Dim I As Integer
				If PbolActualiza = True Or PbytNuevo = 1 Then
					For I = 0 To LectorMA.Columns.Count - 1
						If PbytNuevo = 1 Then
							NuevaFila(I) = LectorMA.Rows(J)(I)

						Else
							LectorA.Rows(0)(I) = LectorMA.Rows(J)(I)
						End If


					Next I
					If PbytNuevo = 1 Then
						LectorA.Rows.Add(NuevaFila)
					End If
					CmdA.ActualizarDatosDataSet2("TB1")
				End If
			Catch ex As Exception

			End Try


		Next J




		If PbolElimina Then





			Strsql = "select * from " & PTabla

			Dim CmdB As New Cl_EjecutarSQL(1)
			Dim LectorB As New DataTable
			LectorB = CmdB.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			J = 0
			x = 0
			For J = 0 To LectorB.Rows.Count - 1
				Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorB.Rows.Count - 1
				MostrarMensaje()
				StrCondicion = ""
				For x = 1 To UBound(Vclave)
					If Len(StrCondicion) = 0 Then
						StrCondicion = " Where "
					Else
						StrCondicion += " And "
					End If
					Select Case Vclave(x).Tipo
						Case "nvarchar", "varchar", "datetime", "smalldatetime"
							StrCondicion += Vclave(x).Campo & "  = '" & LectorB.Rows(J)(Vclave(x).Posicion - 1) & "'"
						Case "int", "tinyint", "smallint", "numeric", "float"
							StrCondicion += Vclave(x).Campo & " = " & LectorB.Rows(J)(Vclave(x).Posicion - 1)
						Case "bit"
							StrCondicion += Vclave(x).Campo & " = " & CInt(LectorB.Rows(J)(Vclave(x).Posicion - 1))
						Case Else

					End Select
				Next x

				Try


					Strsql = "select * from " & PTabla & vbCrLf
					Strsql += StrCondicion & vbCrLf


					Dim CmdMB As New Cl_EjecutarSQL(0)
					Dim LectorMB As New DataTable
					LectorMB = CmdMB.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

					PbytNuevo = 0
					If LectorMB.Rows.Count = 0 Then
						LectorB.Rows.Item(J).Delete()
						CmdMB.ActualizarDatosDataSet2("TB1")
						Strsql = "Delete from " & PTabla & vbCrLf
						Strsql += StrCondicion & vbCrLf
						EjecutaInstruccion(Strsql, 1, 1)
					Else

					End If
				Catch ex As Exception

				End Try


			Next J

		End If




	End Sub
	Public Shared Sub CargarTablaNewTotal1(ByVal PTabla As String, ByRef PbolActualiza As Boolean)
		Dim Strsql As String
		Dim StrCondicion As String = ""
		Dim PbytNuevo As Byte
		Dim Vclave(1) As Clave
		Dim Filas() As DataRow
		ClaveTabla(PTabla, Vclave)
		Strsql = "select * from " & PTabla

		Dim CmdM As New Cl_EjecutarSQL(0)
		Dim LectorM As New DataTable
		LectorM = CmdM.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim CmdD As New Cl_EjecutarSQL(1)
		Dim LectorD As New DataTable
		LectorD = CmdD.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")



		Dim J As Integer
		J = 0
		Dim I As Integer
		Dim x As Integer
		For J = 0 To LectorM.Rows.Count - 1
			Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorM.Rows.Count - 1
			MostrarMensaje()
			StrCondicion = ""
			For x = 1 To UBound(Vclave)
				If Len(StrCondicion) = 0 Then
					'StrCondicion = " Where "
				Else
					StrCondicion += " And "
				End If
				Select Case Vclave(x).Tipo
					Case "nvarchar", "varchar", "datetime"
						StrCondicion += Vclave(x).Campo & "  = '" & LectorM.Rows(J)(Vclave(x).Posicion - 1) & "'"
					Case "int", "tinyint", "smallint", "numeric", "float"
						StrCondicion += Vclave(x).Campo & " = " & LectorM.Rows(J)(Vclave(x).Posicion - 1)

					Case Else

				End Select
			Next x
			Filas = LectorD.Select(StrCondicion)
			Dim NuevaFila As DataRow = LectorD.NewRow

			If Filas.Length > 0 Then
			Else
				PbytNuevo = 1



			End If

			If PbolActualiza = True Or PbytNuevo = 1 Then
				For I = 0 To LectorM.Columns.Count - 1
					If PbytNuevo = 1 Then
						NuevaFila(I) = LectorM.Rows(J)(I)

					Else
						LectorD.Rows(0)(I) = LectorM.Rows(J)(I)
					End If


				Next I
				If PbytNuevo = 1 Then
					LectorD.Rows.Add(NuevaFila)
				End If

			End If



		Next J
		If CmdD.ds.HasChanges Then
			CmdD.ActualizarDatosDataSet2("TB1")
		End If

	End Sub
	Private Shared Sub EnviarTabla(ByVal PTabla As String)
		Dim StrSql As String
		Dim Vclave(1) As Clave
		Dim Clave As String
		Dim X As Integer
		ClaveTabla(PTabla, Vclave)

		If PTabla = "TblCartera" Then
			PTabla = PTabla
		End If

		Clave = ""
		For X = 1 To UBound(Vclave)
			If Clave <> "" Then
				Clave += " + "
			End If

			Clave += "cast(" & Vclave(X).Campo & " as Nvarchar)"




		Next X

		'StrSql = " Insert into " & DatosDbo & PTabla & vbCrLf
		'StrSql += "SELECT *" & vbCrLf
		'StrSql += "From " & Modelodbo & PTabla & " as Modelo" & vbCrLf
		'StrSql += "Where " & Clave & " not in(Select " & Clave & " From " & DatosDbo & PTabla & ")"
		Dim Campos As String


		Campos = CamposTablaUt(PTabla, False, "")

		StrSql = " Insert into " & DatosDbo & PTabla & "(" & Campos & ")" & vbCrLf
		StrSql += "SELECT " & Campos & vbCrLf
		StrSql += "From " & ModeloDbo & PTabla & " as Modelo" & vbCrLf
		StrSql += "Where " & Clave & " not in(Select " & Clave & " From " & DatosDbo & PTabla & ")"



		Cl_Funciones.EjecutaInstruccion(StrSql, 1)
	End Sub
	Public Shared Function SqlBuscarCambios() As String
		Dim Strsql As String
		Strsql = "select modelo.TABLE_NAME  as Tabla" & vbCrLf
		Strsql += ",modelo.COLUMN_NAME  as Campo" & vbCrLf
		Strsql += ",modelo.Data_Type as Tipo" & vbCrLf
		Strsql += ",modelo.CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
		Strsql += ",modelo.NUMERIC_PRECISION as Precicion" & vbCrLf
		Strsql += ",modelo.NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
		Strsql += ",modelo.COLUMN_DEFAULT as Defecto" & vbCrLf
		Strsql += ",modelo.IS_NULLABLE as nulo" & vbCrLf
		Strsql += ",modelo.ORDINAL_POSITION as Posicion" & vbCrLf

		Strsql += "From " & Modelo & ".INFORMATION_SCHEMA.COLUMNS as Modelo" & vbCrLf
		Strsql += "inner join " & Modelo & ".INFORMATION_SCHEMA.tables as ModeloTablas" & vbCrLf
		Strsql += "on MODELO.TABLE_NAME = modelotABLAS.TABLE_NAME" & vbCrLf


		Strsql += "Where MODELO.TABLE_NAME + MODELO.COLUMN_NAME not in(" & vbCrLf

		Strsql += "Select TABLE_NAME + COLUMN_NAME" & vbCrLf
		Strsql += "From " & Datos & ".INFORMATION_SCHEMA.COLUMNS as Base" & vbCrLf
		Strsql += ")" & vbCrLf
		Strsql += "And modeloTablas.table_Type= 'BASE TABLE'" & vbCrLf
		'Strsql += "ORDER BY modelo.ORDINAL_POSITION " & vbCrLf

		Strsql += "Union" & vbCrLf

		Strsql += "select modelo.TABLE_NAME  as Tabla" & vbCrLf
		Strsql += ",modelo.COLUMN_NAME  as Campo" & vbCrLf
		Strsql += ",modelo.Data_Type as Tipo" & vbCrLf
		Strsql += ",modelo.CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
		Strsql += ",modelo.NUMERIC_PRECISION as Precicion" & vbCrLf
		Strsql += ",modelo.NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
		Strsql += ",modelo.COLUMN_DEFAULT as Defecto" & vbCrLf
		Strsql += ",modelo.IS_NULLABLE as nulo" & vbCrLf
		Strsql += ",modelo.ORDINAL_POSITION as Posicion" & vbCrLf

		Strsql += "From " & Datos & ".INFORMATION_SCHEMA.COLUMNS as Base" & vbCrLf

		Strsql += "inner join " & vbCrLf
		Strsql += Modelo & ".INFORMATION_SCHEMA.COLUMNS as Modelo" & vbCrLf
		Strsql += "on base.TABLE_NAME = modelo.TABLE_NAME" & vbCrLf
		Strsql += "And base.COLUMN_NAME = modelo.COLUMN_NAME" & vbCrLf
		Strsql += "WHERE isnull(Base.COLUMN_DEFAULT,'') <> isnull(MODELO.COLUMN_DEFAULT,'')" & vbCrLf
		Strsql += "OR isnull(Base.IS_NULLABLE,'')<> isnull(MODELO.IS_NULLABLE,'')" & vbCrLf
		Strsql += "OR isnull(Base.DATA_TYPE,'') <> isnull(MODELO.DATA_TYPE,'')" & vbCrLf
		Strsql += "OR isnull(Base.CHARACTER_MAXIMUM_LENGTH,'') <> isnull(MODELO.CHARACTER_MAXIMUM_LENGTH,'')" & vbCrLf
		Strsql += "OR isnull(Base.NUMERIC_PRECISION,'') <> isnull(MODELO.NUMERIC_PRECISION,'')" & vbCrLf
		Strsql += "OR isnull(Base.NUMERIC_SCALE,'') <> isnull(MODELO.NUMERIC_SCALE,'')" & vbCrLf
		'Strsql += ",modelo.NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
		Strsql += "OR isnull(Base.CHARACTER_MAXIMUM_LENGTH,'') <> isnull(MODELO.CHARACTER_MAXIMUM_LENGTH,'') " & vbCrLf
		Strsql += "ORDER BY modelo.TABLE_NAME " & vbCrLf
		Strsql += ",modelo.ORDINAL_POSITION " & vbCrLf


		Return Strsql
	End Function
	Public Shared Function SqlBuscarCambiosAutonum() As String
		Dim Strsql As String
		Cl_FuncionesBD.QryCampos()

		Strsql = "select base.Tabla as Tabla"
		Strsql += ", Base.Campo as Campo " & vbCrLf
		Strsql += ",'int' as Tipo" & vbCrLf
		Strsql += ",'' as Tamano" & vbCrLf
		Strsql += ",'10' as Precicion" & vbCrLf
		Strsql += ",'' as Defecto" & vbCrLf
		'Strsql += ",'NO' as nulo" & vbCrLf
		Strsql += ",'0' as nulo" & vbCrLf
		Strsql += ",'0' as Posicion" & vbCrLf
		Strsql += "From " & DatosDbo & "QryCampos as Base" & vbCrLf
		Strsql += "inner join " & vbCrLf
		Strsql += ModeloDbo & "QryCampos as Modelo" & vbCrLf
		Strsql += "on base.TABLA = modelo.TABLA" & vbCrLf
		Strsql += "and base.CAMPO = modelo.CAMPO" & vbCrLf
		Strsql += "WHERE(base.Autonum <> Modelo.Autonum)" & vbCrLf
		Strsql += "Order by Tabla,Campo" & vbCrLf
		Return Strsql
	End Function


	Private Shared Sub CmdQuitarIndices_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
		If PreparaProceso(0) Then
		End If

		QuitarRelaciones("")
		QuitarClaves("")
		QuitarIndices()
		Cl_Funciones.PararBarraProgreso()
		TerminaProceso(0)
		MsgBox("Indices Eliminados")

	End Sub


	Private Sub CmdFinalizaHgiNetAdm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		FinalizaHgiNetAdm1()
	End Sub

	Private Sub CmdFinalizaHgiNetNom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		FinalizaHgiNetNom1()
	End Sub

	Private Sub CmdIntercalacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
		'DesConectarBd(1)
		Cl_FuncionesBD.ConectarBd(4, True)
		Strsql = "alter database " & Forma1.TxtDatos.Text & "  collate " & StrIntercalacion
		If EjecutaInstruccion(Strsql, 1, 1) <> "OK" Then
			Cl_FuncionesBD.DesConectarBd(1)
			Exit Sub
		End If
		Cl_FuncionesBD.DesConectarBd(1)

		PreparaProceso(0)


		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Estableciendo Intercalacion...."
		QuitarDefaults()
		QuitarRelaciones("")
		QuitarClaves("")

		QuitarEstad("")
		QuitarTriggers()
		QuitarAutonum()

		QuitarIndices()


		'BloquearBase2()
		FijarIntercalacion()
		'DesBloquearBase2()
		TerminaProceso(0)
		Cl_Funciones.PararBarraProgreso()
		MsgBox("Intercalacion  Establecida")

	End Sub

	Private Sub CmdQry1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub

	Private Sub CmdRecorrer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
		PreparaProceso(0)
		RecorrerTablas()
		TerminaProceso(0)
		Cl_Funciones.PararBarraProgreso()
		MsgBox("Estadisticas Eliminadas")

	End Sub



	Private Sub CmdDocRef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		If PreparaProceso(0) Then
		End If
		Strsql = "update TblDocumentos" & vbCrLf
		Strsql += "Set StrLocal = IntDocRef" & vbCrLf
		If Cl_FuncionesForms.MensajeInterrogacion("Actualizar Local Como DocRef", False) Then
			Call EjecutaInstruccion(Strsql, 1, 1)
		End If





		Strsql = "update TblDocumentos" & vbCrLf
		Strsql += "Set StrReferencia3 = IntDocRef" & vbCrLf
		If Cl_FuncionesForms.MensajeInterrogacion("Actualizar Referencia3 Como DocRef", False) Then
			Call EjecutaInstruccion(Strsql, 1, 1)
		End If

		Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)




		Strsql = "Update TblDocumentos" & vbCrLf
		Strsql += "Set INTDOCREF = 0" & vbCrLf
		Strsql += "where IsNumeric(IntDocRef) = 0" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "Update TblDocumentos" & vbCrLf
		Strsql += "Set INTDOCREF = 0" & vbCrLf
		Strsql += "where IntDocRef like '%.%'" & vbCrLf
		Strsql += "or IntDocRef like '%,%'" & vbCrLf
		Strsql += "or IntDocRef like '%-%'" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)


		Strsql = "Update TblDocumentos" & vbCrLf
		Strsql += "Set INTDOCREF = Right(IntDocRef, 9)" & vbCrLf
		Strsql += "where Len(IntDocRef) > 9" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)

		Strsql = "update TblDocumentos" & vbCrLf
		Strsql += "Set StrLocal = '0'" & vbCrLf
		Strsql += "where StrLocal Not In (Select StrIdLocal From TblLocales)" & vbCrLf
		Call EjecutaInstruccion(Strsql, 1, 1)
		TerminaProceso(0)
		Cl_Funciones.PararBarraProgreso()

		Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
	End Sub







	Public Shared Function CopiarArchivo(PArchivo As String, PCarpeta As Byte) As Boolean
		Try



			Dim Ruta As String = Forma1.StrRutaActualizacion
			Select Case PCarpeta
				Case 1
					Ruta = Forma1.StrRutaActualizacion
				Case 2
					Ruta = Forma1.StrRutaDatos
				Case 3
					Ruta = Forma1.StrRutaCopia

			End Select
			ListaArchivos.Archivo = Cl_FuncionesTexto.ReemplazaCaracter(PArchivo, "\", "")
			ListaArchivos.Carpeta = Ruta
			ListaArchivos.Resultado = "Copiando"
			MuestralistaArchivos()

			If Cl_FuncionesArchivos.CopiarArchivo(My.Application.Info.DirectoryPath & PArchivo, Ruta & PArchivo, True) Then
				MuestraResultadoListaArchivos(True)
				Return True
			Else
				MuestraResultadoListaArchivos(False)
				Return False
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function



	Public Sub New()
		Forma1 = FrmAsistente
	End Sub
	Public Shared Sub ActualizaValorDescuentoFin()
		Dim CMD As New Cl_EjecutarSQL
		Dim dt As DataTable = New DataTable()
		Dim i As Integer
		Dim Sql As String
		Dim Base As Double
		Dim permiso As Byte
		Dim transaccionTmp As String = ""

		Sql = "Select TblDescuentoFin.IntEmpresa as Empresa,TblDescuentoFin.IntTransaccion as Transaccion,TblDescuentoFin.IntDocumento as Documento" & vbCrLf
		Sql += ",TblDescuentoFin.IntPorDescuentoFin as Porcentaje,TblDocumentos.IntSubtotal as Subtotal,TblDescuentoFin.DatFeclDescuentoFin as FecDesc" & vbCrLf
		Sql += "from TblDescuentoFin" & vbCrLf
		Sql += "inner join TblDocumentos on TblDescuentoFin.IntEmpresa=TblDocumentos.IntEmpresa and TblDescuentoFin.IntTransaccion=TblDocumentos.IntTransaccion and TblDescuentoFin.IntDocumento=TblDocumentos.IntDocumento" & vbCrLf
		dt = CMD.SelectSql(Sql)

		If dt.Rows.Count > 0 Then
			For i = 0 To dt.Rows.Count - 1

				If transaccionTmp <> dt.Rows(i)("Transaccion") Then
					permiso = Cl_FuncionesBD.GetTransaccionCampoByte(dt.Rows(i)("Transaccion"), "IntDescuentoFinProd")
				End If


				If permiso = 1 Then
					Base = Math.Round(Cl_FuncionesBD.GetDocumentoSubTotalCalc(dt.Rows(i)("Transaccion"), dt.Rows(i)("Documento"), 0, Cl_FuncionesBD.GetTransaccionCampoInteger(dt.Rows(i)("Transaccion"), "IntManInteres"), 1, 0, 0, 0), Cl_VariablesGlobales.DecimalesValorAdmTot)
				Else
					Base = dt.Rows(i)("Subtotal")
				End If


				Strsql = "Update TblDescuentoFin" & vbCrLf
				Strsql += "set IntValDescuentoFin =" & dt.Rows(i)("Porcentaje") * Base & vbCrLf
				Strsql += "where IntEmpresa=" & dt.Rows(i)("Empresa") & vbCrLf
				Strsql += "and IntTransaccion='" & dt.Rows(i)("Transaccion") & "'" & vbCrLf
				Strsql += "and IntDocumento=" & dt.Rows(i)("Documento") & vbCrLf
				Strsql += "and DatFeclDescuentoFin='" & dt.Rows(i)("FecDesc") & "'" & vbCrLf
				EjecutaInstruccion(Strsql, 1, 0)

				transaccionTmp = dt.Rows(i)("Transaccion")

			Next
		End If

	End Sub
	Public Shared Function crearRelacion(ByVal PIntNro As Byte, ByVal PIntTriger As Byte, ByVal PstrTabla As String, ByVal PstrTablaFor As String, ByVal PintCampos As Integer, ByVal PintActCascada As Byte, ByVal PintElimCascada As Byte, ByVal Pcampo1 As String, ByVal PcampoF1 As String, Optional ByVal Pcampo2 As String = "", Optional ByVal PcampoF2 As String = "", Optional ByVal Pcampo3 As String = "", Optional ByVal PcampoF3 As String = "", Optional ByVal Pcampo4 As String = "", Optional ByVal PcampoF4 As String = "", Optional ByVal Pcampo5 As String = "", Optional ByVal PcampoF5 As String = "",
										 Optional ByVal Pcampo6 As String = "", Optional ByVal PcampoF6 As String = "", Optional ByVal Pcampo7 As String = "", Optional ByVal PcampoF7 As String = "", Optional ByVal Pcampo8 As String = "", Optional ByVal PcampoF8 As String = "", Optional ByVal Pcampo9 As String = "", Optional ByVal PcampoF9 As String = "", Optional ByVal Pcampo10 As String = "", Optional ByVal PcampoF10 As String = "", Optional ByVal Pcampo11 As String = "", Optional ByVal PcampoF11 As String = "") As Boolean

		Dim Strsql As String
		Dim Pstrrelacion As String
		Dim Mensaje As String
		Dim Pinsertar As Byte
		Try

			If Cl_VariablesGlobales.BolIntegridadDatos = False Then
				Return False
			End If



			Pstrrelacion = "FK_" & PstrTabla & "_" & PstrTablaFor
			Select Case PstrTabla
				Case "TblEnsamble2"
					PstrTabla = "TblEnsamble"
			End Select
			If ValidaRelacion(Pstrrelacion) Then
				Exit Function
			End If
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Relaciones ......" & Pstrrelacion
			MostrarMensaje()


			If PIntNro > 0 Then
				Pstrrelacion = Pstrrelacion & PIntNro

			End If
			If PIntTriger = 1 Then
				Pinsertar = 1
				If PstrTabla = "TblProductosTercero" Then
					Pinsertar = 0

				End If
				Call Cl_FuncionesBD.CrearTriger(PIntNro, PstrTabla, PstrTablaFor, PintCampos, Pinsertar, PintActCascada, PintElimCascada, Pcampo1, PcampoF1, Pcampo2, PcampoF2, Pcampo3, PcampoF3, Pcampo4, PcampoF4)
				Exit Function
			End If


			Strsql = "ALTER TABLE " & PstrTabla
			Strsql = Strsql & " DROP  CONSTRAINT " & Pstrrelacion
			'Call Cl_Funciones.EjecutaInstruccion(Strsql, 0)


			Strsql = "ALTER TABLE " & PstrTabla
			Strsql = Strsql & " ADD CONSTRAINT " & Pstrrelacion

			Strsql = Strsql & " FOREIGN KEY  (" & Pcampo1
			If PintCampos > 1 Then
				Strsql = Strsql & "," & Pcampo2
			End If
			If PintCampos > 2 Then
				Strsql = Strsql & "," & Pcampo3
			End If
			If PintCampos > 3 Then
				Strsql = Strsql & "," & Pcampo4
			End If
			If PintCampos > 4 Then
				Strsql = Strsql & "," & Pcampo5
			End If
			If PintCampos > 5 Then
				Strsql = Strsql & "," & Pcampo6
			End If
			If PintCampos > 6 Then
				Strsql = Strsql & "," & Pcampo7
			End If
			If PintCampos > 7 Then
				Strsql = Strsql & "," & Pcampo8
			End If
			If PintCampos > 8 Then
				Strsql = Strsql & "," & Pcampo9
			End If
			If PintCampos > 9 Then
				Strsql = Strsql & "," & Pcampo10
			End If
			If PintCampos > 10 Then
				Strsql = Strsql & "," & Pcampo11
			End If
			Strsql = Strsql & " ) REFERENCES " & PstrTablaFor & " (" & PcampoF1
			If PintCampos > 1 Then
				Strsql = Strsql & "," & PcampoF2
			End If
			If PintCampos > 2 Then
				Strsql = Strsql & "," & PcampoF3
			End If
			If PintCampos > 3 Then
				Strsql = Strsql & "," & PcampoF4
			End If
			If PintCampos > 4 Then
				Strsql = Strsql & "," & PcampoF5
			End If
			If PintCampos > 5 Then
				Strsql = Strsql & "," & PcampoF6
			End If
			If PintCampos > 6 Then
				Strsql = Strsql & "," & PcampoF7
			End If
			If PintCampos > 7 Then
				Strsql = Strsql & "," & PcampoF8
			End If
			If PintCampos > 8 Then
				Strsql = Strsql & "," & PcampoF9
			End If
			If PintCampos > 9 Then
				Strsql = Strsql & "," & PcampoF10
			End If
			If PintCampos > 10 Then
				Strsql = Strsql & "," & PcampoF11
			End If
			Strsql = Strsql & ") "
			If PintActCascada = 1 Then
				Strsql = Strsql & " ON UPDATE CASCADE"
			End If
			If PintElimCascada = 1 Then
				Strsql = Strsql & " ON DELETE CASCADE"
			End If
			'End If
			crearRelacion = True
			Mensaje = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
			If Mensaje <> "OK" Then

				If InStr(Mensaje, "podrían producirse ciclos o múltiples rutas en cascada") Then
					QuitarRelaciones(PstrTabla)
					PonerClaves()
					ColocarRelaciones(0)
					Exit Function
				End If
				If InStr(Mensaje, "Ya hay un objeto con el nombre 'FK_TblEnsamble2_TblProductos1'") Then
					'QuitarRelaciones(PstrTabla)
					'PonerClaves()
					'ColocarRelaciones(0)
					Exit Function
				End If
				If InStr(Mensaje, "No hay claves principales ni candidatas en la tabla a la que se hace referencia ('TblLotes')") Then
					QuitarRelaciones(PstrTablaFor)
					PonerClaves()
					ColocarRelaciones(0)
					Exit Function
				End If
				If InStr(Mensaje, "Instrucción ALTER TABLE en conflicto con la restricción FOREIGN KEY") Then
					'QuitarRelaciones(PstrTabla)
					'PonerClaves()
					'ColocarRelaciones(0)
					crearRelacion = False
					Cl_VariablesGlobales.BolIntegridadDatos = False
					Cl_VariablesGlobales.StrRelacion = Pstrrelacion + " " + Mensaje
					Exit Function
				End If

				If ArreglaRelacion(Pstrrelacion, PstrTabla, PstrTablaFor, PintCampos, Pcampo1, PcampoF1) Then
					Cl_VariablesGlobales.BolIntegridadDatos = True
					crearRelacion(PIntNro, PIntTriger, PstrTabla, PstrTablaFor, PintCampos, PintActCascada, PintElimCascada, Pcampo1, PcampoF1, Pcampo2, PcampoF2, Pcampo3, PcampoF3, Pcampo4, PcampoF4, Pcampo5, PcampoF5, Pcampo6, PcampoF6, Pcampo7, PcampoF7, Pcampo8, PcampoF8, Pcampo9, PcampoF9, Pcampo10, PcampoF10)
				Else
					crearRelacion = False
					Cl_VariablesGlobales.BolIntegridadDatos = False
					Cl_VariablesGlobales.StrRelacion = Pstrrelacion + " " + Mensaje
				End If

			Else


			End If
		Catch ex As Exception

		End Try

	End Function
	Public Shared Function ArreglaRelacion(Prelacion As String, PTabla As String, PTablaFor As String, ByVal PintCampos As Integer, ByVal Pcampo1 As String, ByVal PcampoF1 As String) As Boolean
		Dim Strsql As String = ""
		Dim StrDefault As String
		StrDefault = Cl_FuncionesBD.DefaultCampo(PTabla, Pcampo1)

		If PintCampos = 1 Then
			If Len(StrDefault) > 0 Then


				Strsql = "Update " & PTabla & vbCrLf
				'Strsql += "Set " & Pcampo1 & "='0'" & vbCrLf
				Strsql += "Set " & Pcampo1 & " = " & Cl_FuncionesBD.DefaultCampo(PTabla, Pcampo1) & vbCrLf
				Strsql += "Where " & Pcampo1 & " Not in (Select " & PcampoF1 & " From " & PTablaFor & ")" & vbCrLf
				Strsql += "And " & Pcampo1 & " <> " & Cl_FuncionesBD.DefaultCampo(PTabla, Pcampo1) & vbCrLf
				Strsql += "or  " & Pcampo1 & " = " & "''" & vbCrLf
			End If
		Else
			Strsql = Cl_FuncionesBD.ConsultaIrUp(Prelacion)
		End If


		If Strsql <> "" Then



			'If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
			'Return True
			'End If
			If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
				Return True
			End If
		End If
		Select Case PTabla
			Case "TblConActivos"
				If PTablaFor = "TblGrupoActivos" Then
					Strsql = "delete  TblConActivos " & vbCrLf
					Strsql += "where IntEmpresa  In  (" & vbCrLf
					Strsql += "select TblConActivos.IntEmpresa from  TblConActivos " & vbCrLf
					Strsql += "left  join TblGrupoActivos On TblConActivos.IntEmpresa = TblGrupoActivos.IntEmpresa" & vbCrLf
					Strsql += "and TblConActivos.StrGrupo = TblGrupoActivos.StrIdGrupoActivo" & vbCrLf
					Strsql += "where StrIdGrupoActivo Is null) " & vbCrLf
					Strsql += "and  StrIdActivo in  (" & vbCrLf
					Strsql += "Select TblConActivos.StrIdActivo from  TblConActivos " & vbCrLf
					Strsql += "left  join TblGrupoActivos on TblConActivos.IntEmpresa = TblGrupoActivos.IntEmpresa" & vbCrLf
					Strsql += "and TblConActivos.StrGrupo = TblGrupoActivos.StrIdGrupoActivo" & vbCrLf
					Strsql += "where StrIdGrupoActivo is null)" & vbCrLf

					If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
						Return True
					End If
				End If
			Case "TblConDetalleDocumentos"
				If PTablaFor = "TblSubCCosto" Then
					Strsql = "INSERT INTO TblSubCCosto   ([IntEmpresa] ,[StrIdSubCCosto] ,[StrDescripcion] ,[IntEstado]) " & vbCrLf
					Strsql += "select d.IntEmpresa,d.StrSubCCosto, 'No Estaba' as descricion, 1 as estado from TblConDetalleDocumentos d " & vbCrLf
					Strsql += " Left Join TblSubCCosto c on d.IntEmpresa = c.IntEmpresa And d.StrSubCCosto = c.StrIdSubCCosto " & vbCrLf
					Strsql += "where c.StrIdSubCCosto is null " & vbCrLf
					Strsql += " group by d.IntEmpresa, d.StrSubCCosto " & vbCrLf
					If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
						Return True
					End If
				End If
			Case "TblDetallePagos"
				If PTablaFor = "TblPlanContablePCGA" Then
					Strsql = "update TblDetallePagos set StrCuentaPCGA = 0 " & vbCrLf
					Strsql += " where StrCuentaPCGA Not in (select stridcuenta from tblplancontablepcga)" & vbCrLf
					If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
						Return True
					End If
				End If
			Case "TblFisico"
				If PTablaFor = "TblLotes" Then
					Strsql = "INSERT INTO [dbo].[TblLotes]  ([StrProducto] ,[StrLote] ,[StrTalla] ,[StrColor]  )" & vbCrLf
					Strsql += " Select f.StrProducto, F.StrLote, F.StrTalla, F.StrColor from TblFisico F " & vbCrLf
					Strsql += "Left Join TblLotes  L on F.StrProducto = L.StrProducto And F.StrLote= L.StrLote And F.StrTalla = L.strtalla " & vbCrLf
					Strsql += "     And F.StrColor = L.StrColor " & vbCrLf
					Strsql += "Where l.strtalla is null"
					If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
						Return True
					End If
				End If
			Case "TblTurnoLaboradoPeriodo"
				If PTablaFor = "TblPuesto" Then
					Strsql = "Delete TblTurnoLaboradoPeriodo where StrPuesto = '' "
					If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
						Return True
					End If
				End If
			Case "TblDocumentosAnexos"
                If PTablaFor = "TblDocumentos" Then
                    Strsql = "DELETE FROM TblDocumentosAnexos 
                                WHERE IdSeguridad in (SELECT a.IdSeguridad from TblDocumentosAnexos a
                                LEFT JOIN TblDocumentos doc On Doc.IntEmpresa = A.IntEmpresa
                                        And Doc.IntTransaccion = a.IntTransaccion And doc.IntDocumento = A.IntDocumento
		                                WHERE Doc.IntDocumento Is null) "
                    If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
                        Return True
                    End If
                End If
            Case "TblDetDocumentoValidacion"
                Strsql = "DELETE TblDetDocumentoValidacion from TblDetDocumentoValidacion
                           LEFT JOIN TblDocumentos on TblDetDocumentoValidacion.IntEmpresa = TblDocumentos.IntEmpresa
                            and TblDetDocumentoValidacion.IntTransaccion = TblDocumentos.IntTransaccion 
                            and TblDetDocumentoValidacion.IntDocumento= TblDocumentos.IntDocumento
                            where TblDocumentos.IntDocumento is null"
                If Cl_Funciones.EjecutaInstruccionRegistros(Strsql, 1) > 0 Then
                    Return True
                End If
        End Select


	End Function
	Public Shared Function ColocarRelaciones(ByVal ActCascada As Byte) As Boolean
		Cl_VariablesGlobales.BolIntegridadDatos = True
		Try




			'Call crearRelacion(0, "TblDetalleDocumentos", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			'Call crearRelacion(0, "TblDetalleDocumentos", "TblProductos", 1, 1, 0, "StrProducto", "StrIdProducto")
			Call Cl_FuncionesBD.CrearTrigerTercero("TblTerceros")

			Call crearRelacion(0, 0, "TblTerceros", "TblActividadEco", 1, 0, 0, "StrActividadEco", "StrIdActividadEco")
			Call crearRelacion(0, 0, "TblEstacionesLic", "TblAplicativos", 1, 1, 1, "IntIdAplicativo", "IntIdAplicativo")
			Call crearRelacion(0, 0, "TblAplicativosActualizacion", "TblAplicativos", 1, 1, 0, "IntIdAplicativo", "IntIdAplicativo")
			Call crearRelacion(0, 0, "TblAplicativosActualizacion", "TblVersiones", 1, 1, 0, "StrVersion", "StrIdVersion")
			Call crearRelacion(0, 0, "TblDocumentos", "TblBodegas", 1, 0, 0, "IntBodegaDes", "IntIdBodega")
			Call crearRelacion(0, 0, "TblAplicativosServidores", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblAsambleasDetalle", "TblAsambleas", 1, 1, 1, "DatFecha", "DatIdFecha")
			Call crearRelacion(0, 0, "TblAgendaEstados", "TblAreas", 1, 1, 0, "StrIdArea", "StrIdArea")
			Call crearRelacion(0, 0, "TblForPagos", "TblBancos", 1, 0, 0, "StrBanco", "StrIdBanco")
			Call crearRelacion(0, 0, "TblSaldosBancos", "TblBancos", 1, 0, 0, "StrBanco", "StrIdBanco")
			Call crearRelacion(0, 0, "TblNetos", "TblBancos", 1, 0, 0, "StrBancoOr", "StrIdBanco")
			Call crearRelacion(0, 0, "TblActividadEcoTercero", "TblActividadEco", 1, 1, 0, "StrActividad", "StrIdActividadEco")
			Call crearRelacion(0, 0, "TblResponsabilidadesTerceros", "TblResponsabilidadesDIAN", 1, 1, 0, "StrResponsabilidad", "StrIdCodigo")
			Call crearRelacion(0, 0, "TblTerceros", "TblBarrios", 1, 1, 0, "StrBarrio", "StrIdBarrio")
			Call crearRelacion(0, 0, "TblTerceros", "TblTerParametro3", 1, 1, 0, "StrParametro3", "StrIdParametro")
			Call crearRelacion(0, 0, "TblTerceros", "TblTerParametro4", 1, 1, 0, "StrParametro4", "StrIdParametro")
			Call crearRelacion(0, 0, "TblTerceros", "TblTerParametro5", 1, 1, 0, "StrParametro5", "StrIdParametro")

			Call crearRelacion(0, 0, "TblDocumentos", "TblBodegas", 1, 0, 0, "IntBodega", "IntIdBodega")
			Call crearRelacion(0, 0, "TblDocumentos", "TblConceptosDocAdicionalDIAN", 1, 0, 0, "StrConceptoDocAdicional", "StrIdCodigo")
			Call crearRelacion(0, 0, "TblDocumentos", "TblFormasdePagoDIAN", 1, 0, 0, "StrFormaDePagoDian", "StrIdCodigo")

			Call crearRelacion(0, 0, "TblDocumentos", "TblBodegas", 1, 0, 0, "IntBodegaDes", "IntIdBodega")
			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblBodegas", 1, 0, 0, "IntBodega", "IntIdBodega")
			Call crearRelacion(0, 0, "TblFisico", "TblBodegas", 1, 1, 1, "IntBodega", "IntIdBodega")
			Call crearRelacion(0, 0, "TblMaximoMinimo", "TblBodegas", 1, 1, 1, "IntBodega", "IntIdBodega")
			'Call crearRelacion(0, "TblSaldosInv", "TblBodegas", 1, 1, 1, "IntBodega", "IntIdBodega")
			Call crearRelacion(0, 0, "TblMovimientosCaja", "TblCajas", 1, 0, 0, "StrIdCaja", "StrIdCaja")

			Call crearRelacion(0, 0, "TblDocumentos", "TblCalendarioAdm", 2, 0, 0, "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblConDocumentos", "TblCalendarioAdm", 2, 0, 0, "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblFisico", "TblCalendarioAdm", 2, 1, 1, "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblDocPagos", "TblCalendarioAdm", 2, 0, 0, "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblSaldosBancos", "TblCalendarioAdm", 2, 0, 0, "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblVariablesDetalle", "TblCalendarioAdm", 2, 0, 0, "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblDeducciones", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblLiquidacion", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblNetos", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblNovedadesG", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblNovedadesP", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblPagosEmpleado", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblSaldosNom", "TblCalendarioNom", 3, 0, 0, "IntEmpresa", "IntEmpresa", "IntAno", "IntAno", "IntPeriodo", "IntPeriodo")
			Call crearRelacion(0, 0, "TblCargoProfesion", "TblCargos", 1, 1, 1, "StrCargo", "StrIdCargo")
			Call crearRelacion(0, 0, "TblContactosCargo", "TblCargos", 1, 1, 0, "StrCargo", "StrIdCargo")
			Call crearRelacion(0, 0, "TblEmpleados", "TblCargos", 1, 1, 0, "StrCargo", "StrIdCargo")
			Call crearRelacion(0, 0, "TblEmpleados", "TblPuesto", 1, 1, 0, "StrPuesto", "StrIdPuesto")
			Call crearRelacion(0, 1, "TblEmpleadosContratos", "TblCargos", 1, 1, 0, "StrCargo", "StrIdCargo")

			Call crearRelacion(0, 0, "TblProductosXCategoria", "TblCategoriasProd", 1, 1, 1, "StrCategoria", "StrIdCategoria")
			Call crearRelacion(0, 0, "TblEventos", "TblCausas", 1, 1, 0, "StrCausa", "StrIdCausa")

			Call crearRelacion(0, 0, "TblOportunidades", "TblCausas", 1, 1, 0, "Causa", "StrIdCausa")
			Call crearRelacion(0, 0, "TblOportunidades", "TblCrmParametro1", 1, 1, 0, "StrCrmParametro1", "StrIdParametro")
			Call crearRelacion(0, 0, "TblDocumentos", "TblOportunidades", 1, 0, 0, "StrOportunidad", "IdOportunidad")
			Call crearRelacion(0, 0, "TblOportunidades", "TblCrmParametro2", 1, 1, 0, "StrCrmParametro2", "StrIdParametro")
			Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblCCosto", 2, 1, 0, "IntEmpresa", "IntEmpresa", "StrCCosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCCosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblDetalleDocumentosGastos", "TblCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCcosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblDocumentos", "TblCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCcosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblDetallePagos", "TblCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCcosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblEmpleados", "TblCCosto", 2, 0, 0, "IntEmpresaE", "IntEmpresa", "StrCCosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblPresupuesto", "TblCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCcosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblVariablesDetalle", "TblCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCCosto", "StrIdCCosto")
			Call crearRelacion(0, 0, "TblEmpleados", "TblCiudades", 1, 1, 0, "StrCiudadDoc", "StrIdCiudad")
			Call crearRelacion(0, 0, "TblEmpleados", "TblCiudades", 1, 1, 0, "StrCiudadNac", "StrIdCiudad")
			Call crearRelacion(0, 0, "TblEmpleados", "TblCiudades", 1, 1, 0, "StrCiudadLab", "StrIdCiudad")
			Call crearRelacion(0, 0, "TblFletes", "TblCiudades", 1, 1, 0, "StrCiudad", "StrIdCiudad")
			Call crearRelacion(0, 0, "TblTerceros", "TblCiudades", 1, 1, 0, "StrCiudad", "StrIdCiudad")
			Call crearRelacion(0, 1, "TblVinculados", "TblCiudades", 1, 1, 0, "StrZona", "StrIdCiudad")
			Call crearRelacion(0, 0, "TblContactos", "TblCiudades", 1, 0, 0, "StrCiudad", "StrIdCiudad")
			Call crearRelacion(0, 0, "TblBodegas", "TblCiudades", 1, 0, 0, "StrCiudad", "StrIdCiudad")
			Call crearRelacion(0, 1, "TblVinculados", "TblBarrios", 1, 1, 0, "StrBarrio", "StrIdBarrio")
			Call crearRelacion(0, 0, "TblVinculados", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblVinculados", "TblVendedores", 1, 1, 0, "StrVendedor", "StrIdVendedor")
			Call crearRelacion(0, 1, "TblVinculados", "TblTiposTercero", 1, 1, 0, "IntTipoTercero", "IntIdTipoTercero")

			Call crearRelacion(0, 0, "TblDocumentos", "TblClases", 1, 0, 0, "StrClase", "StrIdClase")
			Call crearRelacion(0, 0, "TblProductos", "TblClases", 1, 1, 0, "StrClase", "StrIdClase")
			Call crearRelacion(0, 0, "TblClases", "TblBancos", 1, 0, 0, "StrIdBanco", "StrIdBanco")
			Call crearRelacion(0, 0, "TblClases", "TblBancos", 1, 0, 0, "StrIdBancoTCredito", "StrIdBanco")
			Call crearRelacion(0, ActCascada, "TblConDocumentos", "TblComprobantes", 2, ActCascada, 0, "IntEmpresa", "IntEmpresa", "StrComprobante", "StrIdComprobante")
			Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblConActivos", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrActivo", "StrIdActivo")
			Call crearRelacion(0, 0, "TblConceptoEmpleado", "TblConceptosNom", 1, 0, 0, "StrConcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblLiqConceptos", "TblConceptosNom", 1, 0, 0, "StrConceptoLiq", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblLiqConceptos", "TblConceptosNom", 1, 0, 0, "StrConceptoPPal", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblLiquidacion", "TblConceptosNom", 1, 0, 0, "StrConcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblNoLiquidables", "TblConceptosNom", 1, 0, 0, "Strconcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblNovedadesG", "TblConceptosNom", 1, 0, 0, "Strconcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblNovedadesTurnoG", "TblConceptosNom", 1, 0, 0, "Strconcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblNovedadesp", "TblConceptosNom", 1, 0, 0, "Strconcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblNovedadesTurnoP", "TblConceptosNom", 1, 0, 0, "Strconcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblSaldosNom", "TblConceptosNom", 1, 0, 0, "StrConcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblDetallePagos", "TblConceptosPago", 1, 0, 0, "StrConcepto", "StrIdConceptoPago")
			Call crearRelacion(0, 0, "TblContactosCargo", "TblContactos", 2, 1, 1, "StrContacto", "StrIdContacto", "StrTercero", "StrTercero")
			Call crearRelacion(0, 0, "TblContactosReferencia", "TblContactos", 2, 1, 1, "StrContacto", "StrIdContacto", "StrTercero", "StrTercero")
			Call crearRelacion(0, 0, "TblDetallePagos", "TblDocPagos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTipoRecibo", "IntTipoRecibo", "IntRecibo", "IntRecibo")
			Call crearRelacion(0, 0, "TblForPagos", "TblDocPagos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTipoRecibo", "IntTipoRecibo", "IntRecibo", "IntRecibo")
			Call crearRelacion(0, 0, "TblCartera", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblConDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "StrComprobante", "StrComprobante", "IntDocumento", "IntDocumento")

			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblExtensionesDian", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			'Call crearRelacion(0, 0, "TblDocumentosAnexos", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDetallePagos", "TblDocumentos", 3, 1, 0, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDetalleDocumentosGastos", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDocumentosPago", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDocumentosCuotas", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDescuentoFin", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblProfesiones", "TblEducacion", 1, 1, 0, "IntEducacion", "IntidEducacion")
			'Call crearRelacion(0, "TblDetalle", "TblEncabezado", 1, 1, 1, "NumDoc", "NumeroDoc")
			Call crearRelacion(0, 0, "TblCesantiasAno", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblConceptoEmpleado", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblEmpleadosContratos", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblDeducciones", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblEmpleadoEvaluacion", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblEmpleadoProfesion", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblGestionDocumentos", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblLiquidacion", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblNetos", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			'Call crearRelacion(0, "TblNoLiquidables", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblTiempoLaborado", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblNovedadesG", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblNovedadesTurnoG", "TblTurnos", 1, 0, 0, "IntTurno", "IntIdTurno")
			Call crearRelacion(0, 0, "TblNovedadesp", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblNovedadesTurnoP", "TblTurnos", 1, 0, 0, "IntTurno", "IntIdTurno")
			Call crearRelacion(0, 0, "TblPagosEmpleado", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblPrestamos", "TblEmpleados", 1, 0, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblPrimaSem", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblSalarios", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblTurnoLaborado", "TblEmpleados", 1, 1, 1, "StrEmpleado", "StrIdEmpleado")


			Call crearRelacion(0, 0, "TblVacaciones", "TblEmpleados", 1, 1, 0, "StrEmpleado", "StrIdEmpleado")
			'Call crearRelacion(0, "Tmptemporal", "TblEmpleados", 1, 1, 1, "StrEmpleado", "StrIdEmpleado")
			Call crearRelacion(0, 0, "TblFisico", "TblEmpresas", 1, 1, 1, "IntEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblRetRegimen", "TblEmpresas", 1, 0, 0, "IntEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblVariablesDetalle", "TblEmpresas", 1, 0, 0, "IntEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblPresupuesto", "TblEmpresas", 1, 0, 0, "IntEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblSaldosBancos", "TblEmpresas", 1, 0, 0, "IntEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblEncCabeza", "TblEncuestas", 1, 0, 0, "IntEncuesta", "IntEncuesta")
			Call crearRelacion(0, 0, "TblEncPreguntas", "TblEncTipoPreguntas", 2, 0, 0, "IntTipoEncuesta", "IntTipoEncuesta", "IntTipoPregunta", "IntIdTipoPregunta")
			Call crearRelacion(0, 0, "TblEncuestas", "TblEncTipoEncuestas", 1, 0, 0, "IntTipoEncuesta", "IntIdTipoEncuesta")
			Call crearRelacion(0, 0, "TblEncDetalle", "TblEncCabeza", 2, 1, 1, "IntEncuesta", "IntEncuesta", "IntNroEncuesta", "IntNroEncuesta")
			Call crearRelacion(0, 0, "TblEmpleados", "TblEntidades", 1, 1, 0, "StrEntidadF", "StrIdEntidad")
			Call crearRelacion(0, 1, "TblNetos", "TblEntidades", 1, 1, 0, "StrEntidadF", "StrIdEntidad")
			Call crearRelacion(0, 0, "TblEventos", "TblEstado", 1, 1, 0, "IntEstado", "IntIdEstado")
			Call crearRelacion(0, 0, "TblOportunidades", "TblEstado", 1, 1, 0, "Estado", "IntIdEstado")
			Call crearRelacion(0, 0, "TblEstadosXTipoEvento", "TblEstado", 1, 1, 0, "StrEstado", "IntIdEstado")
			Call crearRelacion(0, 0, "TblEventos", "TblNivelEvento", 1, 1, 0, "IntNivel", "IntIdNivel")
			Call crearRelacion(0, 0, "TblEmpleadoEvaluacion", "TblEvaluacion", 1, 1, 1, "IntEvaluacion", "IntIdEvaluacion")
			Call crearRelacion(0, 0, "TblDetalleEventos", "TblEventos", 2, 1, 1, "IntEvento", "IntIdEvento", "IntEmpresa", "IntEmpresa")
			Call crearRelacion(0, 0, "TblForPagos", "TblFormasdePago", 1, 0, 0, "IntForPago", "IntIdFormaPago")
			Call crearRelacion(0, 0, "TblEmpleados", "TblFondos", 1, 1, 0, "StrFondoPensiones", "StrIdFondo")
			Call crearRelacion(0, 0, "TblEmpleados", "TblFondos", 1, 1, 0, "StrFondoCesantias", "StrIdFondo")
			Call crearRelacion(0, 0, "TblEmpleados", "TblFondos", 1, 1, 0, "StrFondoSalud", "StrIdFondo")
			Call crearRelacion(0, 0, "TblEmpleados", "TblFondos", 1, 1, 0, "StrASF", "StrIdFondo")
			Call crearRelacion(0, 0, "TblEmpleados", "TblFormasDePago", 1, 1, 0, "InTFormaPago", "IntIdFormaPago")
			Call crearRelacion(0, 1, "TblNetos", "TblFormasDePago", 1, 1, 0, "IntFormaPago", "IntIdFormaPago")
			Call crearRelacion(0, 0, "TblConActivos", "TblGrupoActivos", 2, 1, 0, "IntEmpresa", "IntEmpresa", "StrGrupo", "StrIdGrupoActivo")
			Call crearRelacion(0, 0, "TblProductos", "TblGrupos", 1, 1, 0, "StrGrupo", "StrIdGrupo")
			Call crearRelacion(0, 0, "TblConceptosNom", "TblGruposUGPP", 1, 1, 0, "StrGrupoUGPP", "StrIdGrupoUGPP")
			Call crearRelacion(0, 0, "TblProductos", "TblImpuesto1", 1, 1, 0, "IntImpuesto1", "IntIdCodigo")
            Call crearRelacion(0, 0, "TblDetalleInformes", "TblInformes", 2, 1, 1, "IntEmpresa", "IntEmpresa", "IntInforme", "IntIdInforme")
            Call crearRelacion(0, 0, "TblProductos", "TblIvas", 1, 1, 0, "IntIva", "IntIdIva")
			Call crearRelacion(0, 0, "TblCambiomonedas", "TblMonedas", 1, 1, 1, "StrMoneda", "StrIdMoneda")
			Call crearRelacion(0, 0, "TblDocumentos", "TblMonedas", 1, 0, 0, "StrMoneda", "StrIdMoneda")
			Call crearRelacion(0, 0, "TblProductos", "TblMonedas", 1, 0, 0, "StrMoneda", "StrIdMoneda")
			Call crearRelacion(0, 0, "TblDetalleMovCaja", "TblMovimientosCaja", 1, 0, 0, "IntIdRegCaja", "IntIdRegistroCaja")
			Call crearRelacion(0, 0, "TblDetalleMovCaja1", "TblDetalleMovCaja", 1, 0, 0, "IdDetReg", "IdDetReg")
			Call crearRelacion(0, 0, "TblMMParametros", "TblMMConceptos", 1, 1, 1, "StrConcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblMMConceptosFormato", "TblMMConceptos", 1, 1, 1, "StrConcepto", "StrIdConcepto")
			Call crearRelacion(0, 0, "TblMMParametros", "TblMMFormatos", 1, 1, 1, "StrFormato", "StrIdFormato")
			Call crearRelacion(0, 0, "TblMMConceptosFormato", "TblMMFormatos", 1, 1, 1, "StrFormato", "StrIdFormato")
			Call crearRelacion(0, 0, "TblProductos", "TblLineas", 1, 1, 0, "StrLinea", "StrIdLinea")
			Call crearRelacion(0, 0, "TblAsambleasDetalle", "TblLocales", 1, 1, 1, "StrLocal", "StrIdLocal")
			Call crearRelacion(0, 0, "TblDocumentos", "TblLocales", 1, 0, 0, "StrLocal", "StrIdLocal")
			Call crearRelacion(0, 0, "TblLocalesApertura", "TblLocales", 1, 1, 1, "Local", "StrIdLocal")
			Call crearRelacion(0, 0, "TblFacturaSerie", "TblLocales", 1, 1, 1, "StrLocal", "StrIdLocal")
			Call crearRelacion(0, 0, "TblLocalesPropietarios", "TblLocales", 1, 1, 1, "StrLocal", "StrIdLocal")
			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblLotes", 4, 0, 0, "StrProducto", "StrProducto", "StrLote", "StrLote", "StrTalla", "StrTalla", "StrColor", "StrColor")
			Call crearRelacion(0, 0, "TblFisico", "TblLotes", 4, 1, 1, "StrProducto", "StrProducto", "StrLote", "StrLote", "StrTalla", "StrTalla", "StrColor", "StrColor")
			Call crearRelacion(0, 0, "TblFisicoTmp", "TblLotes", 4, 1, 1, "StrProducto", "StrProducto", "StrLote", "StrLote", "StrTalla", "StrTalla", "StrColor", "StrColor")
			'Call crearRelacion(0, "TblOportunidadesAct", "TblOportunidades", 1, 1, 1, "Oportunidad", "IdOportunidad")
			Call crearRelacion(0, 0, "TblOpcXPerfil", "TblOpciones", 2, 1, 1, "Aplicacion", "Aplicacion", "Opcion", "IdOpcion")
			Call crearRelacion(0, 0, "TblOpcXUsuario", "TblOpciones", 2, 1, 1, "Aplicacion", "Aplicacion", "Opcion", "IdOpcion")
			RelacionesTblPlanContable()
			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblPresentacion", 2, ActCascada, 0, "StrProducto", "StrProducto", "StrUnidad", "StrUnidad")
			'se quita eliminacion caso 255238
			Call crearRelacion(0, 0, "TblSaldosNom", "TblPrestamos", 3, 1, 0, "IntDocumento", "IntDocumento", "StrEmpleado", "StrEmpleado", "StrConcepto", "StrConcepto")
			Call crearRelacion(0, 0, "TblCargoProfesion", "TblProfesiones", 1, 1, 0, "IntProfesion", "IntIdProfesion")
			Call crearRelacion(0, 0, "TblContactos", "TblProfesiones", 1, 1, 0, "StrProfesion", "IntIdProfesion")
			Call crearRelacion(0, 0, "TblContactos", "TblParentesco", 1, 1, 0, "StrParentesco", "StrIdParentesco")
			Call crearRelacion(0, 0, "TblEmpleadoProfesion", "TblProfesiones", 1, 1, 0, "IntProfesion", "IntIdProfesion")

			Call crearRelacion(0, 0, "TblProductos", "TblProdParametro1", 1, 1, 0, "StrPParametro1", "StrIdPParametro1")
			Call crearRelacion(0, 0, "TblProductos", "TblProdParametro2", 1, 1, 0, "StrPParametro2", "StrIdPParametro")
			Call crearRelacion(0, 0, "TblProductos", "TblProdParametro3", 1, 1, 0, "StrPParametro3", "StrIdPParametro")
			Call crearRelacion(0, 0, "TblProductos", "TblProdParametro4", 1, 1, 0, "StrPParametro4", "StrIdPParametro")
			Call crearRelacion(0, 0, "TblProductos", "TblProdParametro5", 1, 1, 0, "StrPParametro5", "StrIdPParametro")
			Call crearRelacion(0, 0, "TblProductos", "TblProdParametro6", 1, 1, 0, "StrPParametro6", "StrIdPParametro")
			Call crearRelacion(0, 0, "TblProductosEquivalentes", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblProductosXCategoria", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, ActCascada, "TblDetalleDocumentos", "TblProductos", 1, ActCascada, 0, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblEnsamble", "TblProductos", 1, 0, 0, "StrProductoPpal", "StrIdProducto")
			Call crearRelacion(1, 0, "TblEnsamble2", "TblProductos", 1, 0, 0, "StrProductoSecundario", "StrIdProducto")
			Call crearRelacion(0, 0, "TblFacturaSerie", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblFisico", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblMaximoMinimo", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblNovedadesDocumentos", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblPresentacion", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 1, "TblProductosTercero", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblSaldoPedidos", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 1, "TblLotes", "TblProductos", 1, 1, 1, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblProductos", "TblRetencionFte", 1, 1, 0, "IntRetencion", "intIdRetencion")
			Call crearRelacion(0, 0, "TblReferencias", "TblReferenciaMarca", 1, 1, 0, "StrMarca", "StrIdReferenciaMarca")
			Call crearRelacion(0, 0, "TblReferencias", "TblReferenciaLinea", 1, 1, 0, "StrLinea", "StrIdReferenciaLinea")
			Call crearRelacion(0, 0, "TblDocumentos", "TblReferencias", 1, 1, 0, "StrReferencia", "StrIdReferencia")
			Call crearRelacion(0, 0, "TblEncCabeza", "TblReferencias", 1, 1, 1, "StrReferencia", "StrIdReferencia")
			Call crearRelacion(0, 0, "TblEventos", "TblReferencias", 1, 1, 0, "StrReferencia", "StrIdReferencia")
			Call crearRelacion(0, 0, "TblReferenciasTercero", "TblReferencias", 1, 1, 1, "StrReferencia", "StrIdReferencia")
			Call crearRelacion(0, 0, "TblEmpleados", "TblRegimenLab", 1, 1, 0, "IntRegimen", "IntIdRegimen")
			Call crearRelacion(0, 0, "TblOportunidades", "TblResultados", 1, 1, 0, "Resultado", "IdResultado")
			Call crearRelacion(0, 0, "TblTerceros", "TblSectores", 1, 1, 0, "StrSector", "StrIdSector")
			Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblSubCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSubCCosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblSubCCosto", 2, 1, 0, "IntEmpresa", "IntEmpresa", "StrSubCCosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblDetalleDocumentosGastos", "TblSubCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSubCcosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblDetallePagos", "TblSubCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSubCcosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblDocumentos", "TblSubCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSubCcosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblEmpleados", "TblSubCCosto", 2, 1, 0, "IntEmpresaE", "IntEmpresa", "StrSubCCosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblPresupuesto", "TblSubCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSubCcosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblVariablesDetalle", "TblSubCCosto", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSubCCosto", "StrIdSubCCosto")
			Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblSucursales", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblDetalleDocumentos", "TblSucursales", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblDetalleDocumentosGastos", "TblSucursales", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblDetallePagos", "TblSucursales", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblDocumentos", "TblSucursales", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblEmpleados", "TblSucursales", 2, 1, 0, "IntEmpresaE", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblPresupuesto", "TblSucursales", 2, 0, 1, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblVariablesDetalle", "TblSucursales", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrSucursal", "StrIdSucursal")
			'Call crearRelacion(0, 0, "Tblvendedores", "TblSucursales", 1, 0, 0, "StrSucursal", "StrIdSucursal")
			Call crearRelacion(0, 0, "TblEmpleados", "TblTarifasArp", 1, 1, 0, "StrTarifaArp", "StrIdCodigo")
			Call crearRelacion(0, 0, "TblActividadEco", "TblTarifasCree", 1, 1, 0, "IntTarifaCree", "IntIdTarifaCree")
			Call crearRelacion(0, 0, "TblAsambleasDetalle", "TblTerceros", 1, 1, 1, "StrAsistente", "StrIdTercero")
			Call crearRelacion(0, 0, "TblFacturaSerie", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblActividadEcoTercero", "TblTerceros", 1, 0, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblResponsabilidadesTerceros", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")

			Call crearRelacion(0, ActCascada, "TblDetalleDocumentosGastos", "TblTerceros", 1, ActCascada, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, ActCascada, "TblDocumentos", "TblTerceros", 1, ActCascada, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblConActivos", "TblTerceros", 1, 1, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblConActivos", "TblActParametro1", 1, 1, 0, "StrParametro1", "StrIdParametro1")
			Call crearRelacion(0, 0, "TblConActivos", "TblUbicaciones", 1, 1, 0, "StrUbicacion", "StrIdUbicacion")
			Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblTerceros", 1, 1, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblEncCabeza", "TblTerceros", 1, 0, 0, "StrTercero", "StrIdtercero")
			Call crearRelacion(0, 1, "TblGestionDocumentos", "TblTerceros", 1, 1, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 1, "TblLocales", "TblTerceros", 1, 1, 0, "StrRepresentante", "StrIdTercero")
			Call crearRelacion(1, 1, "TblLocales", "TblTerceros", 1, 1, 0, "StrDelegado", "StrIdTercero")
			Call crearRelacion(0, 0, "TblLocalesPropietarios", "TblTerceros", 1, 1, 0, "StrPropietario", "StrIdTercero")
			Call crearRelacion(0, ActCascada, "TblDocPagos", "TblTerceros", 1, ActCascada, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblParDiferidos", "TblTerceros", 1, 1, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, ActCascada, "TblDetallePagos", "TblTerceros", 1, ActCascada, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblEventos", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblEventos", "TblTiposEvento", 1, 1, 0, "StrTipoEvento", "StrIdTipo")
			'Call crearRelacion(0, 0, "TblEventos", "TblCrmParametro4", 1, 1, 0, "StrParametro4", "StrIdParametro")
			Call crearRelacion(0, 0, "TblEventos", "TblPrioridadesEventos", 1, 1, 0, "IntPrioridad", "IntIdCodigo")
			Call crearRelacion(0, 0, "TblEstadosXTipoEvento", "TblTiposEvento", 1, 1, 0, "StrTipoEvento", "StrIdTipo")
			Call crearRelacion(0, 0, "TblContactos", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, ActCascada, "TblNovedadesDocumentos", "TblTerceros", 1, ActCascada, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblProductosTercero", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblReferenciasTercero", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			'Call crearRelacion(0, "TblSaldoPedidos", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")

			Call crearRelacion(0, 0, "TblCitas", "TblTerceros", 1, 1, 1, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblTerceros", "TblTerParametro1", 1, 1, 0, "StrParametro1", "StrIdParametro")
			Call crearRelacion(0, 0, "TblProductos", "TblTipos", 1, 1, 0, "StrTipo", "StrIdTipo")
			Call crearRelacion(0, 0, "TblEmpleadosContratos", "TblTipoContrato", 1, 1, 0, "IntTipoContrato", "IntIdTipoContrato")
			Call crearRelacion(0, 0, "TblEmpleadosContratos", "TblTiposCotizantes", 1, 1, 0, "StrTipoCotizante", "StrIdTipo")
			'Call crearRelacion(0, "TblEmpleados", "TblTiposCotizantes", 1, 1, 0, "StrTipoCotizante", "StrIdTipo")
			Call crearRelacion(0, 0, "TblConceptosNom", "TblTipoConceptosNom", 1, 1, 0, "IntTipoConcepto", "IntIdTipoConcepto")
			Call crearRelacion(0, 0, "TblDocumentos", "TblTiposEvento", 1, 0, 0, "StrTipoEvento", "StrIdTipo")
			Call crearRelacion(0, 0, "TblTerceros", "TblTiposTercero", 1, 0, 0, "IntTipoTercero", "IntIdTipoTercero")
			'' Call crearRelacion(0, 0, "TblTerceros", "TblCategoriaPuntos", 1, 1, 0, "StrCategoriaPuntos", "StrIdCategoriaPuntos")
			'Call crearRelacion(0, 0, "TblTransaccionTipoTercero", "TblTiposTercero", 1, 1, 0, "StrTipoTercero", "IntIdTipoTercero")
			Call crearRelacion(0, ActCascada, "TblDocumentos", "TblTransacciones", 2, ActCascada, 0, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")
			'Call crearRelacion(0, "TblCartera", "TblTransacciones", 2, ActCascada, 0, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")

			Call crearRelacion(0, ActCascada, "TblDocPagos", "TblTransacciones", 2, ActCascada, 0, "IntEmpresa", "IntEmpresa", "IntTipoRecibo", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblFormatosTransaccion", "TblTransacciones", 2, 1, 1, "IntEmpresa", "IntEmpresa", "StrTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblParametrosContabilidadAdm", "TblTransacciones", 2, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblRetRegimen", "TblTransacciones", 2, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, ActCascada, "TblSaldoPedidos", "TblTransacciones", 2, ActCascada, 0, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblTransaccionesCaja", "TblTransacciones", 2, 1, 1, "IntEmpresa", "IntEmpresa", "IntIdTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblTransaccionesRestriccion", "TblTransacciones", 2, 1, 1, "IntEmpresa", "IntEmpresa", "StrTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblTransaccionUsuario", "TblTransacciones", 2, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TbltareasProgramacion", "TblTareas", 1, 1, 1, "StrIdTarea", "StrIdTarea")
			Call crearRelacion(0, 0, "TbltareasParametros", "TblTareas", 1, 1, 1, "StrIdTarea", "StrIdTarea")

			Call crearRelacion(0, 0, "TblFletes", "TblTransportadores", 1, 1, 0, "StrTransportador", "StrIdTransportador")
			Call crearRelacion(0, 0, "TblDocumentos", "TblTransportadores", 1, 0, 0, "StrTransportador", "StrIdTransportador")
			Call crearRelacion(0, 0, "TblEmpleados", "TblTurnos", 1, 1, 0, "IntTurno", "IntIdTurno")
			Call crearRelacion(0, 1, "TblTurnoLaborado", "TblTurnos", 1, 1, 1, "IntTurno", "IntIdTurno")
			'Call crearRelacion(0, ActCascada1, "TblTurnoLaborado", "TblTurnos", 1, ActCascada1, 1, "IntTurno", "IntIdTurno")
			Call crearRelacion(0, 0, "TblConceptosNom", "TblUnidades", 1, 1, 0, "StrUnidad", "StrIdUnidad")
			Call crearRelacion(0, 0, "TblProductos", "TblUnidades", 1, 1, 0, "StrUnidad", "StrIdUnidad")
			Call crearRelacion(0, 1, "TblPresentacion", "TblUnidades", 1, 1, 0, "StrUnidad", "StrIdUnidad")
			Call crearRelacion(0, 0, "TblEncCabeza", "TblUsuarios", 1, 1, 1, "StrUsuario", "StrIdUsuario")
            Call crearRelacion(0, 0, "TblUsuariosCaja", "TblUsuarios", 1, 1, 1, "StrIdUsuario", "StrIdUsuario")
            Call crearRelacion(0, 0, "TblVendedoresCaja", "TblVendedores", 1, 1, 1, "StrIdVendedor", "StrIdVendedor")
            Call crearRelacion(0, 0, "TblOpcXUsuario", "TblUsuarios", 1, 1, 1, "Usuario", "StrIdUsuario")
			Call crearRelacion(0, 0, "TblUsuariosXPerfil", "TblUsuarios", 1, 1, 1, "Usuario", "StrIdUsuario")
			'Call crearRelacion(0, "TblVendedores", "TblUsuarios", 1, 1, 1, "Usuario", "StrIdUsuario")
			Call crearRelacion(0, 0, "TblCitas", "TblUsuarios", 1, 1, 0, "StrUsuario", "StrIdUsuario")
			Call crearRelacion(0, 0, "TblVariablesDetalle", "TblVariables", 1, 1, 0, "IntVariable", "IntIdVariable")
			Call crearRelacion(0, 0, "TblDocumentos", "TblVendedores", 1, 1, 0, "StrDVendedor", "StrIdVendedor")
			Call crearRelacion(0, 1, "TblDetalleDocumentos", "TblVendedores", 1, 1, 0, "StrVendedor", "StrIdVendedor")
			Call crearRelacion(0, 0, "TblParametrosComisiones", "TblVendedores", 1, 1, 1, "StrVendedor", "StrIdVendedor")
			Call crearRelacion(0, 1, "TblTerceros", "TblVendedores", 1, 1, 0, "StrVendedor", "StrIdVendedor")

			'Call crearRelacion(0, 1, "TblVendedores", "TblVendedores", 1, 1, 0, "StrSupervisor", "StrIdVendedor")
			Call crearRelacion(0, 0, "TblEventos", "TblVersiones", 1, 1, 0, "StrVersion", "StrIdVersion")
			Call crearRelacion(0, 0, "TblMaximoMinimo", "TblUbicaciones", 1, 1, 1, "StrUbicacion", "StrIdUbicacion")
			Call crearRelacion(0, 0, "TblCiudades", "TblZonas", 1, 1, 0, "StrZona", "StrIdZona")
			Call crearRelacion(0, 0, "TblListaChequeo", "TblLineas", 1, 0, 0, "StrLinea", "StrIdLinea")
			Call crearRelacion(0, 0, "TblCaracteristicas", "TblListaChequeo", 2, 1, 0, "IntItem", "IntIdItem", "StrLinea", "StrLinea")
			Call crearRelacion(0, 0, "TblDetalleListaChequeo", "TblDetalleDocumentos", 11, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento", "StrProducto", "StrProducto", "StrLote", "StrLote", "StrTalla", "StrTalla", "StrColor", "StrColor", "IntBodega", "IntBodega", "StrSerie", "StrSerie", "StrSerie1", "StrSerie1", "StrUbicacion", "StrUbicacion")
			''Call crearRelacion(0, 0, "TblDetalleListaChequeo", "TblListaChequeo", 1, 0, 0, "IntItem", "IntIdItem")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblFuentes", 1, 0, 0, "StrFuente", "IdFuente")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblOportunidades", 1, 0, 0, "StrOportunidad", "IdOportunidad")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblOportunidadesEdades", 1, 0, 0, "StrEdad", "StrIdOportunidadesEdades")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblOportunidadesPresupuesto", 1, 0, 0, "StrPresupuesto", "StrIdOportunidadesPresupuesto")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblReferenciaLinea", 1, 0, 0, "StrReferenciaLinea", "StrIdReferenciaLinea")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblReferenciaMarca", 1, 0, 0, "StrReferenciaMarca", "StrIdReferenciaMarca")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblTerceros", 1, 0, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblOportunidadesEntradas", "TblVendedores", 1, 0, 0, "StrVendedor", "StrIdVendedor")
			Call crearRelacion(0, 0, "TblCorreosEnviados", "TblTerceros", 1, 0, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblCorreosEnvio", "TblTerceros", 1, 0, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblTurnoLaboradoPeriodo", "TblPuesto", 1, 1, 0, "StrPuesto", "StrIdPuesto")
			Call crearRelacion(0, 0, "TblParametrosCorreo", "TblTiposCorreo", 1, 1, 0, "StrTipoCorreo", "StrIdTipoCorreo")
			Call crearRelacion(0, 0, "TblParametrosCorreo", "TblEmpresas", 1, 1, 0, "IntIdEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblDocParametro1", "TblTerceros", 1, 0, 0, "StrTercero", "StrIdTercero")
			Call crearRelacion(0, 0, "TblHistoricoClics", "TblUsuarios", 1, 0, 0, "StrUsuario", "StrIdUsuario")
			Call crearRelacion(0, 0, "TblTiposCalificacionAnalisis", "TblTiposAnalisis", 1, 0, 0, "IntTipoAnalisis", "IntIdTipoAnalisis")
			Call crearRelacion(0, 0, "TblDocPagos", "TblVendedores", 1, 0, 0, "StrVendedor", "StrIdVendedor")
			Call crearRelacion(0, 0, "TblRangosPrecio", "TblProductos", 1, 0, 0, "StrProducto", "StrIdProducto")
			Call crearRelacion(0, 0, "TblEstacionesPos", "TblEstablecimientos", 1, 0, 0, "StrEstablecimiento", "StrIdEstablecimiento")
			Call crearRelacion(0, 0, "TblFacturaE", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDocumentosAdquiriente", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
			Call crearRelacion(0, 0, "TblDivipola", "TblDepartamento", 1, 0, 0, "StrDepartamento", "StrIdCodigo")
			Call crearRelacion(0, 0, "TblRecaudos", "TblBancos", 1, 0, 0, "StrBanco", "StrIdBanco")
			Call crearRelacion(0, 0, "TblRecaudos", "TblTransacciones", 2, 0, 0, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntIdTransaccion")
			Call crearRelacion(0, 0, "TblRecaudos", "TblDocParametro1", 1, 0, 0, "StrParametroDoc", "StrIdCodigo")
			Call crearRelacion(0, 0, "TblDocumentos", "TblDocParametro1", 1, 0, 0, "StrParametroDoc", "StrIdCodigo")
			Call crearRelacion(0, 0, "TblDocPagos", "TblDocParametro1", 1, 0, 0, "StrParametroDoc", "StrIdCodigo")
			'Call crearRelacion(0, 0, "TblEcommerceEntrega", "TblEcommerceComprador", 1, 0, 0, "IdComprador", "Guid ")
			'Call crearRelacion(0, 0, "TblEcommerceEntrega", "TblDireccionesComprador", 1, 0, 0, "IdDireccionComprador", "IdSeguridad")
			'Call crearRelacion(0, 0, "TblEcommerceDoc", "TblEcommerceComprador", 1, 0, 0, "GuidComprador", "Guid")
			'Call crearRelacion(0, 0, "TblTransportadorasXEmpresa", "TblTransportadoras", 1, 0, 0, "IdTransportadora", "StrCodigo")
			'Call crearRelacion(0, 0, "TblTransportadorasXEmpresa", "TblEmpresas", 1, 1, 1, "IntEmpresa", "IntIdEmpresa")
			Call crearRelacion(0, 0, "TblEmpresasCamposFormato", "TblEmpresas", 1, 0, 0, "IntEmpresa", "IntIdEmpresa")
            Call crearRelacion(0, 0, "TblUsuariosMesas", "TblUsuarios", 1, 1, 0, "StrUsuario", "StrIdUsuario")
            Call crearRelacion(0, 0, "TblFormasdePago", "TblBancos", 1, 1, 0, "StrIdBancoFPago", "StrIdBanco")
            Call crearRelacion(0, 0, "TblUsuariosContraseñas", "TblUsuarios", 1, 1, 0, "StrUsuario", "StrIdUsuario")
            Call crearRelacion(0, 0, "TblParametrosContraseña", "TblEmpresas", 1, 1, 0, "IntIdEmpresa", "IntIdEmpresa")
            crearRelacion(0, 0, "TblDetDocumentoValidacion", "TblDocumentos", 3, 1, 1, "IntEmpresa", "IntEmpresa", "IntTransaccion", "IntTransaccion", "IntDocumento", "IntDocumento")
            ColocarRelaciones = Cl_VariablesGlobales.BolIntegridadDatos
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function
	Private Shared Sub RelacionesTblPlanContable()
		Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblPlanContablePCGA", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaPCGA", "StrIdCuenta")
		Call crearRelacion(0, 0, "TblConDetalleDocumentos", "TblPlanContableNIIF", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaNIIF", "StrIdCuenta")
		Call crearRelacion(0, 0, "TblDetalleDocumentosGastos", "TblPlanContablePCGA", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaPCGA", "StrIdCuenta")
		Call crearRelacion(0, 0, "TblDetalleDocumentosGastos", "TblPlanContableNIIF", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaNIIF", "StrIdCuenta")
		Call crearRelacion(0, 0, "TblDetallePagos", "TblPlanContablePCGA", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaPCGA", "StrIdCuenta")
		Call crearRelacion(0, 0, "TblDetallePagos", "TblPlanContableNIIF", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaNIIF", "StrIdCuenta")
		Call crearRelacion(0, 0, "TblPresupuesto", "TblPlanContablePCGA", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuenta", "StrIdCuenta")
        Call crearRelacion(0, 0, "TblPresupuesto", "TblPlanContableNiif", 2, 0, 0, "IntEmpresa", "IntEmpresa", "StrCuentaNiif", "StrIdCuenta")
        'Call crearRelacion(0, 1, "TblConActivos", "TblPlanContable", 1, 1, 0, "StrCuentaDep", "StrIdCuenta")
        'Call crearRelacion(1, 1, "TblConActivos", "TblPlanContable", 1, 1, 0, "StrCuentaGasto", "StrIdCuenta")
        'Call crearRelacion(2, 1, "TblConActivos", "TblPlanContable", 1, 1, 0, "StrCuentaAi", "StrIdCuenta")
        'Call crearRelacion(3, 1, "TblConActivos", "TblPlanContable", 1, 1, 0, "StrCuentaAiDep", "StrIdCuenta")

        'Call crearRelacion(0, 0, "TblParAjustesInflacion", "TblPlanContable", 1, 1, 1, "StrCAjustar", "StrIdCuenta")
        'Call crearRelacion(1, 1, "TblParAjustesInflacion", "TblPlanContable", 1, 1, 0, "StrCDebito", "StrIdCuenta")
        'Call crearRelacion(2, 1, "TblParAjustesInflacion", "TblPlanContable", 1, 1, 0, "StrCCredito", "StrIdCuenta")
        'Call crearRelacion(0, 0, "TblParCierreAnual", "TblPlanContable", 1, 1, 1, "StrCDestino", "StrIdCuenta")
        'Call crearRelacion(0, 0, "TblParDiferidos", "TblPlanContable", 1, 1, 0, "StrCuentaDep", "StrIdCuenta")
        'Call crearRelacion(1, 1, "TblParDiferidos", "TblPlanContable", 1, 1, 0, "StrCuentaGasto", "StrIdCuenta")
        'Call crearRelacion(0, 0, "TblParDiscosto", "TblPlanContable", 1, 1, 0, "StrCAjustar", "StrIdCuenta")
        'Call crearRelacion(1, 1, "TblParDiscosto", "TblPlanContable", 1, 1, 0, "StrCAjustec", "StrIdCuenta")
        'Call crearRelacion(2, 1, "TblParDiscosto", "TblPlanContable", 1, 1, 0, "StrCCosto", "StrIdCuenta")
        'Call crearRelacion(3, 1, "TblParDiscosto", "TblPlanContable", 1, 1, 0, "StrCAjInfl", "StrIdCuenta")
        'Call crearRelacion(0, 0, "TblParIndirectos", "TblPlanContable", 1, 1, 0, "StrCBase", "StrIdCuenta")
        'Call crearRelacion(1, 1, "TblParIndirectos", "TblPlanContable", 1, 1, 0, "StrCDebito", "StrIdCuenta")
        'Call crearRelacion(2, 1, "TblParIndirectos", "TblPlanContable", 1, 1, 0, "StrCCredito", "StrIdCuenta")
    End Sub

	''' <summary>
	''' crea un campo autonumerico en la tabla
	''' </summary>
	''' <param name="PTabla">nombre de la tabla</param>
	Public Shared Sub CrearAutonumericoTabla(ByVal PTabla As String)
		Dim StrSql As String
		StrSql = "ALTER TABLE " & PTabla & " ADD Autonumerico  int IDENTITY (1, 1) NOT NULL;"
		EjecutaInstruccion(StrSql, 1, 1)
	End Sub


	Public Shared Sub PonerModoUnicoUsuario()
		Dim StrSql As String
		StrSql = "ALTER DATABASE " & Cl_VariablesGlobales.BaseDatosSql & " SET SINGLE_USER WITH ROLLBACK IMMEDIATE " & vbCrLf

		EjecutaInstruccion(StrSql, 1, 1)
	End Sub
	Public Shared Sub PonerModoMultiUsuario()
		Dim StrSql As String
		StrSql = "ALTER DATABASE " & Cl_VariablesGlobales.BaseDatosSql & " SET MULTI_USER  WITH NO_WAIT" & vbCrLf
		EjecutaInstruccion(StrSql, 1, 1)
	End Sub
End Class
