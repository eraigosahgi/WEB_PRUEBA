Imports FworkHgi
Imports System.IO
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe
Imports LibreriaGlobalHGInet.RegistroLog
Imports System.Threading

Public Class FrmExportarMvto
	Dim tiempoRestante As Integer = 0
	Dim seleccion As Integer = 0
	Dim numRepeticiones As Integer

	Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		'RgrTipo.EditValue = 0
		Timer1.Start()
		Try
			numRepeticiones = CInt(Cl_FuncionesBD.GetRegistroCampoString("StrFechaC", False))
		Catch ex As Exception
			numRepeticiones = 0
		End Try
	End Sub
	Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Generar.Click
		ExportarMov(RgrTipo.EditValue)
	End Sub
	Private Sub ExportarMov(ByVal PTipo As Byte)
		Dim Ptransaccion As String
		Try



			Cl_Funciones.IniciarBarrarProgreso(" ... Generando Datos ... ", True, False)
			Dim VArchivo As String
			VArchivo = ArcArchivo.TxtArchivo.Text
			Cl_FuncionesArchivos.EliminarArchivo(VArchivo)
			Dim VPlano As New StreamWriter(VArchivo)
			Ptransaccion = TblTransaccion.TxtClave.Text
			GeneraPlano(PTipo, VPlano)




			Cl_Funciones.PararBarraProgreso()
			VPlano.Close()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	'Private Sub RgrTipo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgrTipo.SelectedIndexChanged
	'    ArcArchivo1.Enabled = RgrTipo.EditValue
	'End Sub
	'Public Shared Sub InsertaDocumentosPlano(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PPlano As StreamWriter)
	'    Dim Strsql As String
	'    Dim Linea As String
	'    Dim MiRegistro As DatosPlanoContable
	'    Dim Separador As String = ","
	'    MiRegistro = New DatosPlanoContable("Hgi")
	'    Strsql = " SELECT IntEmpresa as Empresa"
	'    Strsql = Strsql & ",StrComprobante as Comprobante"
	'    Strsql = Strsql & ",IntDocumento as Documento"
	'    Strsql = Strsql & ",TblInterfaz.DatFecha as Fecha"
	'    Strsql = Strsql & ",StrCuenta as Cuenta"
	'    Strsql = Strsql & ",StrDocRef as DocRef"
	'    Strsql = Strsql & ",StrTercero as Tercero"
	'    Strsql = Strsql & ",StrSucursal as Sucursal"
	'    Strsql = Strsql & ",StrCCosto as CCosto"
	'    Strsql = Strsql & ",StrSubCCosto as SubCCosto"
	'    Strsql = Strsql & ",StrActivo as Activo"

	'    Strsql = Strsql & ",StrDetalle as Detalle"
	'    Strsql = Strsql & ",IntNaturaleza as Naturaleza"
	'    Strsql = Strsql & ",IntValor as Valor"

	'    Strsql = Strsql & ",IntBase as Base"
	'    Strsql = Strsql & ",TblInterfaz.IntBase2"
	'    Strsql = Strsql & " From TblInterfaz"
	'    'Strsql = Strsql & " WHERE TblInterfaz.IntNaturaleza=1"
	'    Strsql = Strsql & " Where TblInterfaz.IntValor <> 0"
	'    Strsql = Strsql & " And TblInterfaz.StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
	'    Strsql = Strsql & " Order by StrComprobante,IntDocumento "

	'    Dim Cmd As Cl_EjecutarSQL
	'    Dim Lector As DataTable
	'    Dim J As Integer
	'    Cmd = New Cl_EjecutarSQL(1)
	'    Lector = New DataTable
	'    Lector = Cmd.SelectSql(Strsql)
	'    J = 0

	'    'Cl_Funciones.IniciarBarrarProgreso(" ... Generando Plano Contable ... ", True)
	'    For J = 0 To Lector.Rows.Count - 1

	'        With MiRegistro
	'            .fecha.Valor = Lector.Rows(J)("Fecha")
	'            .Comprobante.Valor = Lector.Rows(J)("Comprobante")
	'            .Documento.Valor = Lector.Rows(J)("Documento")
	'            .Cuenta.Valor = Lector.Rows(J)("Cuenta")
	'            .Referencia.Valor = Lector.Rows(J)("DocRef")
	'            .Tercero.Valor = Lector.Rows(J)("Tercero")
	'            .Sucursal.Valor = Lector.Rows(J)("Sucursal")
	'            .CCosto.Valor = Lector.Rows(J)("CCosto")
	'            .SubCCosto.Valor = Lector.Rows(J)("SubCCosto")
	'            .Detalle.Valor = Lector.Rows(J)("Detalle")
	'            If Lector.Rows(J)("Naturaleza") = 1 Then
	'                .Debito.Valor = Lector.Rows(J)("Valor")
	'                .Credito.Valor = 0
	'            Else
	'                .Debito.Valor = 0
	'                .Credito.Valor = Lector.Rows(J)("Valor")
	'            End If
	'            .Base.Valor = Lector.Rows(J)("Base")
	'            .ActivoFijo.Valor = Lector.Rows(J)("Activo")


	'            Linea = ""
	'            Linea = Cl_FuncionesTexto.FormateaCampo(.fecha)
	'            Linea = Linea & Separador & Cl_FuncionesTexto.FormateaCampo(.Comprobante)
	'            Linea = Linea & Separador & Cl_FuncionesTexto.FormateaCampo(.Documento)
	'            Linea = Linea & Separador & Cl_FuncionesTexto.FormateaCampo(.Cuenta)
	'            Linea = Linea & Separador & Cl_FuncionesTexto.FormateaCampo(.Referencia)
	'            Linea = Linea & Separador & FormateaCampo(.Tercero)
	'            Linea = Linea & Separador & FormateaCampo(.Sucursal)
	'            Linea = Linea & Separador & FormateaCampo(.CCosto)
	'            Linea = Linea & Separador & FormateaCampo(.SubCCosto)
	'            Linea = Linea & Separador & FormateaCampo(.Detalle)
	'            Linea = Linea & Separador & FormateaCampo(.Debito)
	'            Linea = Linea & Separador & FormateaCampo(.Credito)
	'            Linea = Linea & Separador & FormateaCampo(.Base)
	'            Linea = Linea & Separador & FormateaCampo(.ActivoFijo)


	'            PPlano.WriteLine(Linea)
	'            PPlano.Flush()
	'        End With


	'    Next J






	'End Sub
	Private Sub GeneraPlano(ByVal PTipo As Byte, ByVal PPlano As StreamWriter)
		Dim Strsql As String = ""

		Dim Cantidad As Integer
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim J As Integer
		Dim I As Integer
		Dim Encabezado As Boolean = False
		Dim Separador1 As String = ":"
		Dim Linea As String
		Select Case PTipo
			Case 0
				Strsql = SqlExpecon()
				Separador1 = ":"
				Encabezado = True
			Case 1
				Strsql = SqlEtiquetas()
				Separador1 = ","
				Encabezado = False
			Case 2
				Strsql = SqlZonaVirtual(ChkSegundaFecha.Checked)
				Separador1 = "|"
				Encabezado = False
			Case 3
				Strsql = SqlPSE()
				Separador1 = "|"
				Encabezado = False
			Case Else
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeCritico("Formato no Definido")
				Exit Sub

		End Select

		Dim k As Integer

		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(Strsql)
		J = 0
		Linea = ""
		'Cl_Funciones.IniciarBarrarProgreso(" ... Generando Plano Contable ... ", True)
		For J = 0 To Lector.Rows.Count - 1

			If J = 0 Then
				For I = 0 To Lector.Columns.Count - 1
					'Linea = Linea & Lector.Columns(I).Caption & Separador1
					If I > 0 Then
						Linea = Linea & Separador1
					End If
					Linea = Linea & Lector.Columns(I).Caption
				Next I
				If Encabezado Then
					PPlano.WriteLine(Linea)
					PPlano.Flush()
				End If

			End If
			Linea = ""
			For I = 0 To Lector.Columns.Count - 1
				If I > 0 Then
					Linea = Linea & Separador1
				End If
				Linea = Linea & Lector.Rows(J)(I)
			Next I
			'Cantidad = Lector.Rows(J)("IntLineas")
			Cantidad = 1
			k = 0

			For k = 1 To Cantidad
				PPlano.WriteLine(Linea)
				PPlano.Flush()
			Next k




		Next J

		Cl_Funciones.PararBarraProgreso()
		Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
		If ChkEditar.Checked Then
			Shell("notepad " & ArcArchivo.TxtArchivo.Text, vbMaximizedFocus)
		End If


	End Sub
	Private Function SqlExpecon() As String
		'On Error Resume Next
		Dim StrCondicion As String
		Dim Strsql As String
		Dim PCombo As New HgiComboTabla


		StrCondicion = " Where TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblDocumentos.IntTransaccion") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
		PCombo.TxtClave.Text = TxtDocumento.Text
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.IntDocumento")
		If Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else
			StrCondicion += "And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
		End If

		Strsql = " SELECT TblVendedores.StrIdVendedor as CedVend" & vbCrLf
		Strsql += ",TblVendedores.StrNombre as NomVend" & vbCrLf
		Strsql += ",TblTerceros.StrIdTercero  as CodCli" & vbCrLf
		Strsql += ",TblTerceros.StrNombre as NombreCliente" & vbCrLf
		Strsql += ",TblTerceros.StrDato1 as Representante" & vbCrLf
		Strsql += ",TblTerceros.StrDireccion as Direccion" & vbCrLf
		Strsql += ",TblBarrios.StrDescripcion As Barrio" & vbCrLf
		Strsql += ",TblCiudades.StrDescripcion as Municipio" & vbCrLf
		Strsql += ",TblDocumentos.IntDocumento as NumFactura" & vbCrLf
		Strsql += ",TblDocumentos.DatFecha as Fecinicio" & vbCrLf
		Strsql += ",TblDocumentos.DatVencimiento as fecVencimiento" & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrProducto as CodProd" & vbCrLf
		Strsql += ",TblProductos.StrDescripcion as NomProd" & vbCrLf
		Strsql += ",TblLineas.StrIdLinea as CodDpto" & vbCrLf
		Strsql += ",TblLineas.StrDescripcion as DesLinea" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento  as Precio" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" & vbCrLf
		Strsql += ",TblProductos.IntIva as Iva" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntporDescuento as Descuento" & vbCrLf

		Strsql += ",TblTerceros.IntIdentificacion as Nit" & vbCrLf
		Strsql += ",TblDocumentos.IntPedido as OrdenCompra" & vbCrLf
		Strsql += ",TblDocumentos.StrObservaciones as Observaciones" & vbCrLf
		Strsql += ",TblTerceros.StrTelefono as Telefonos" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntValorTotal as PrecioBase" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValoriva as PrecioIva" & vbCrLf
		'Strsql = Strsql & ", TblDocumentos.IntCartera as ClaseFactura"
		Strsql += ",(CASE TblDocumentos.IntCartera When 1 THEN 'Credito'  ELSE 'Contado' END) AS 'ClaseFactura'" & vbCrLf
		Strsql += ",TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
		Strsql += ",TblReferencias.StrIdReferencia as CodVeh" & vbCrLf
		Strsql += ",TblReferencias.StrDescripcion as  NombreVeh" & vbCrLf
		Strsql += ",TblProductos.StrParam1 as Ubicacion" & vbCrLf
		Strsql += ",TblTerParametro1.StrDescripcion as Canal" & vbCrLf
		Strsql += ",TblDocumentos.StrTipoEvento as TipoEvento" & vbCrLf
		Strsql += ",TblDocumentos.StrCampo1 as Motivo" & vbCrLf
		Strsql += ",20 as IntLineas" & vbCrLf
		Strsql += ",TblVinculados.IntIdVinculado as CodDep" & vbCrLf
		Strsql += ",TblVinculados.StrNombre as NomDep" & vbCrLf
		Strsql += "From TblDetalleDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  AND TblDetalleDocumentos.IntTransaccion  = TblDocumentos.IntTransaccion AND  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones On TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion  AND TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

		Strsql += "INNER JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
		Strsql += "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
		Strsql += "INNER JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea " & vbCrLf
		Strsql += "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor " & vbCrLf
		Strsql += "INNER JOIN TblReferencias ON TblReferencias.StrIdReferencia = TblVendedores.StrReferencia " & vbCrLf
		Strsql += "Left JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero And TblDetalleDocumentos.StrVinculado = TblVinculados.IntIdVinculado " & vbCrLf
		Strsql += StrCondicion
		Return Strsql


	End Function
	Private Function SqlEtiquetas() As String
		'On Error Resume Next
		Dim StrCondicion As String
		Dim Strsql As String
		Dim PCombo As New HgiComboTabla


		StrCondicion = " Where TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblDocumentos.IntTransaccion") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
		PCombo.TxtClave.Text = TxtDocumento.Text
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.IntDocumento")

		If Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else
			StrCondicion += "And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
		End If

		Strsql = "SELECT '" & Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa") & "' as Empresa " & vbCrLf
		Strsql += ",TblProductos.StrAuxiliar as Ean" & vbCrLf
		Strsql = "Select TblProductos.StrIdProducto as Producto" & vbCrLf
		Strsql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
		Strsql += ",TblProductos.IntPrecio1 as Precio" & vbCrLf
		'Strsql += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" & vbCrLf
		Strsql += ",cast(TblDetalleDocumentos.IntCantidadDoc as numeric (15,0))  as Cantidad"
		Strsql += ",'' as espacio" & vbCrLf
		Strsql += ",TblProductos.StrParam2 as Ubicacion" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntCantidadDoc as IntLineas" & vbCrLf
		Strsql += "From TblDetalleDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  AND TblDetalleDocumentos.IntTransaccion  = TblDocumentos.IntTransaccion AND  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones On TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion  AND TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

		Strsql += "INNER JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
		Strsql += "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
		Strsql += "INNER JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea " & vbCrLf
		Strsql += "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor " & vbCrLf
		Strsql += "INNER JOIN TblReferencias ON TblReferencias.StrIdReferencia = TblVendedores.StrReferencia " & vbCrLf
		Strsql += StrCondicion
		Return Strsql


	End Function
	Private Function SqlZonaVirtual(PCapitulo2 As Boolean) As String
		'On Error Resume Next
		Dim StrCondicion As String
		Dim Strsql As String
		Dim PCombo As New HgiComboTabla


		StrCondicion = " Where TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblDocumentos.IntTransaccion") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
		PCombo.TxtClave.Text = TxtDocumento.Text
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.IntDocumento")

		If Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else
			StrCondicion += "And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
		End If

		Strsql = "SELECT TblDocumentos.IntDocumento as Documento" & vbCrLf
		Strsql += ",Left(TblTerceros.StrIdTercero,50) as Tercero" & vbCrLf
		'Strsql += ",Cast(TblDocumentos.IntTotal as decimal(17,2)) as Total" & vbCrLf
		'Strsql += ",Cast((TblDocumentos.IntTotal + TblDocumentos.IntTotal - TblDocumentos.IntValDescuentoFin) as decimal(17,2)) as Total" & vbCrLf

		Strsql += ",Cast(TblDocumentos.IntValor2 - TblDocumentos.IntValDescuentoFin as decimal(17,2)) as Total" & vbCrLf
		'Strsql += ",Cast(TblDocumentos.IntValor2 - TblDocumentos.IntValDescuentoFin as decimal(17,2)) as Total" & vbCrLf
		Strsql += ",Cast(TblDocumentos.IntIva as decimal(17,2)) as Iva" & vbCrLf
		Strsql += ",'Periodo '  + Cast(TblDocumentos.IntAno as Varchar) +'-' + Cast(TblDocumentos.Intperiodo as Varchar)  as Concepto" & vbCrLf

		If PCapitulo2 Then
			Strsql += ",convert(varchar(10),TblDocumentos.DatFeclDescuentoFin, 103) as Vencimiento" & vbCrLf
		Else

			Strsql += ",convert(varchar(10),TblDocumentos.DatVencimiento, 103) as Vencimiento" & vbCrLf

		End If
		Strsql += ",TblTerceros.Strmail as mail" & vbCrLf
		Strsql += ",Left(TblTerceros.StrDato0,20) as ClavePago" & vbCrLf
		Strsql += ",Left(TblTerceros.StrNombre1,50) as Nombre" & vbCrLf
		Strsql += ",Left(TblTerceros.StrApellido1,50) as Apellido" & vbCrLf
		Strsql += ",TblTerceros.StrTelefono as Telefono" & vbCrLf
		Strsql += ",'' as Opcional1" & vbCrLf
		Strsql += ",'' as Opcional2" & vbCrLf
		Strsql += ",'' as Opcional3" & vbCrLf
		If PCapitulo2 Then
			Strsql += ",convert(varchar(10),TblDocumentos.DatVencimiento, 103) as Fecha2" & vbCrLf
			Strsql += ",Cast(TblDocumentos.IntValor2 as decimal(17,2)) as Total2" & vbCrLf
			Strsql += ",Cast(TblDocumentos.IntIva as decimal(17,2)) as Iva2" & vbCrLf
			Strsql += ",'Periodo '  + Cast(TblDocumentos.IntAno as Varchar) +'-' + Cast(TblDocumentos.Intperiodo as Varchar)  as Concepto2" & vbCrLf
		End If




		Strsql += "From TblDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

		Strsql += StrCondicion & vbCrLf
		Strsql += "order by TblDocumentos.Inttransaccion,TblDocumentos.IntDocumento" & vbCrLf
		Return Strsql


	End Function
	Private Function SqlPSE() As String
		'On Error Resume Next
		Dim StrCondicion As String
		Dim Strsql As String
		Dim PCombo As New HgiComboTabla


		StrCondicion = " Where TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblDocumentos.IntTransaccion") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
		PCombo.TxtClave.Text = TxtDocumento.Text
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.IntDocumento")

		If Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else
			StrCondicion += "And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
		End If

		Strsql = "Select TblTerceros.StrTipoId as TipoId" & vbCrLf
		Strsql += ",Left(TblTerceros.StrIdTercero,50) as Tercero" & vbCrLf
		'Strsql += "'Factura' as Concepto " & vbCrLf
		Strsql += ",'Periodo '  + Cast(TblDocumentos.IntAno as Varchar) +'-' + Cast(TblDocumentos.Intperiodo as Varchar)  as Concepto" & vbCrLf
		Strsql += ",ROW_NUMBER() OVER(ORDER BY Stridtercero DESC) as Consecutivo" & vbCrLf
		Strsql += ",TblDocumentos.IntDocumento as Documento" & vbCrLf

		Strsql += ",Cast(TblDocumentos.IntNeto as decimal(17,0)) as Total" & vbCrLf
		Strsql += ",Cast(TblDocumentos.IntIva as decimal(17,0)) as Iva" & vbCrLf
		Strsql += ",convert(varchar(10),TblDocumentos.DatVencimiento, 103) as Vencimiento" & vbCrLf

		Strsql += "From TblDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

		Strsql += StrCondicion & vbCrLf
		Strsql += "order by TblDocumentos.Inttransaccion,TblDocumentos.IntDocumento" & vbCrLf
		Return Strsql


	End Function
	Private Sub CmdImportar_Click(sender As Object, e As EventArgs) Handles CmdImportar.Click
		If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo) = 0 Then
			Cl_Versiones.EstablecerConfiguracionRegional()
			ImportarDocumentos()
		Else
			Cl_FuncionesForms.MensajeAdvertencia("El Periodo esta guardado ")
		End If


	End Sub

	Private Sub ImportarDocumentos()

		Dim StrSql As String = ""
		Dim Campo As String = ""
		Dim StrTransaccion As String = "0"
		Dim PosTransaccion As Integer
		Dim IntDocumento As Long
		Dim PosDocumento As Integer
		Dim DocumentoG As TblDocumentos = New TblDocumentos
		Dim TransasaccionG As TblTransacciones = New TblTransacciones

		Cl_Versiones.EstablecerConfiguracionRegional()

		Dim StrTrAux As String = "0"
		Dim PosTrAux As Integer

		Dim StrDocRef As String = "0"
		Dim PosDocRef As Integer


		Dim DatVence As Date
		Dim DatFecha As Date
		Dim PosFecha As Integer

		Dim StrTercero As String = "0"
		Dim PosTercero As Integer

		Dim StrTerceroAux As String = "0"
		Dim PosTerceroAux As Integer

		Dim StrDependencia As String = "0"
		Dim PosDependencia As Integer

		Dim StrVendedor As String = "0"
		Dim PosVendedor As Integer

		Dim StrBanco As String = "0"
		Dim PosBanco As Integer

		Dim StrBodega As String = "0"
		Dim PosBodega As Integer

		Dim StrBodegaAux As String = "0"
		Dim PosBodegaAux As Integer

		Dim StrProducto As String = "0"
		Dim PosProducto As Integer

		Dim IntCantidad As Double
		Dim PosCantidad As Integer

		Dim IntPrecio As Double
		Dim PosPrecio As Integer

		Dim IntDescuento As Double
		Dim PosDescuento As Integer

		Dim IntForPago As Integer
		Dim PosForPago As Integer

		Dim StrClase As String = "0"
		Dim PosClase As Integer

		Dim StrCuentaPCGA As String = "0"
		Dim PosCuentaPCGA As Integer

		Dim StrCuentaNIIF As String = "0"
		Dim PosCuentaNIIF As Integer

		Dim StrDetalle As String = "0"
		Dim PosDetalle As Integer

		Dim StrNaturaleza As String = "0"
		Dim PosNaturaleza As Integer


		Dim StrActivo As String = "0"
		Dim PosActivo As Integer

		Dim StrSucursal As String = "0"
		Dim PosSucursal As Integer

		Dim StrCCosto As String = "0"
		Dim PosCCosto As Integer

		Dim StrSubCCosto As String = "0"
		Dim PosSubCCosto As Integer

		Dim StrLocal As String = "0"
		Dim PosLocal As Integer

		Dim StrReferencia As String = "0"
		Dim PosReferencia As Integer

		Dim IntValor As Double
		Dim PosValor As Integer

		Dim IntBase As Double
		Dim PosBase As Integer

		Dim IntBase2 As Double
		Dim PosBase2 As Integer

		Dim StrObservaciones As String = ""
		Dim PosObservaciones As Integer

		Dim StrParametroDoc As String = "0"
		Dim PosParametroDoc As Integer

		Dim IntConceptoNotasDian As Integer = 0
		Dim PosNotasDian As Integer

		Dim PbytCartera As Byte
		'Dim StrVinculado1 As String = "0"
		Dim PPedido As Integer = 0
		Dim IntConsecutivo As Integer
		Dim BolIngresar1 As Boolean
		Dim IntTipoDoc1 As Byte

		'Dim SDelimitador As String = ","
		Dim SDelimitador1 As String = "\t"
		Dim AEncabezado(1) As String

		SDelimitador1 = Chr(9)
		SDelimitador1 = ","


		Dim Nroreg As Integer
		Dim nroregingresados As Integer
		Dim nroregIgnorados As Integer
		Dim nroregnovalidos As Integer
		Dim Msg As String = ""

		Dim FDAbrir As New OpenFileDialog()
		Dim StrArchivos As String = "Archivos de Csv (*.Csv)|*.Csv|Todos los archivos (*.*)|*.*"

		'Se hacen validaciones con el serial del registro
		Dim Serial As String = Cl_FuncionesBD.GetRegistroCampoString("StrSerial", False)
		Dim rand As New Random()
		Dim nroSeleccionado As Integer = rand.Next(0, 22 + 1)
		Dim msj As String

		If Not Serial = String.Empty Then
			If Not Serial.Count = 6 Then
				Cl_FuncionesBD.ActualizaValidacionesRegistro(1)
			End If

			msj = ValidacionesArchivo(nroSeleccionado)

			If Not msj = "" Then
				Cl_FuncionesForms.MensajeCritico(msj)
				Exit Sub
			End If
		Else
			seleccion = 0
		End If

		Try

			If Cl_FuncionesArchivos.ValidarArchivo(HgiArcImportar.TxtArchivo.Text, True) = False Then
				Exit Sub
			End If

			If Cl_FuncionesArchivos.ValidarCarpetaTempo() = False Then
				Exit Sub
			End If

			If RgrTipoImp.EditValue = 2 Then

				Dim PArchivo As String

				If Cl_VariablesGlobales.IdAplicativo < 23 Then
					Cl_Funciones.IniciarBarrarProgreso("Importando Datos", True, True)
					PArchivo = Cl_VariablesGlobales.GstrLogProceso
				Else
					Dim directorio As String = Path.GetDirectoryName(HgiArcImportar.TxtArchivo.Text)
					PArchivo = directorio & "\" & Cl_VariablesGlobales.Usuario.Usuario & "Log.txt"
				End If

				Dim sr As New StreamReader(HgiArcImportar.TxtArchivo.Text)

				Dim VPlano As StreamWriter
				Dim Linea As String = ""


				Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
				VPlano = New StreamWriter(PArchivo, True, System.Text.Encoding.Default)


				Dim aDatos() As String ' vector para el cvs   

				Do While (sr.Peek >= 0)
					Try
						Nroreg = Nroreg + 1
						aDatos = sr.ReadLine.Split(SDelimitador1)

						' Validaciones del archivo
						Thread.Sleep(4000)
						If seleccion > 0 Then
							If Not validarEstado(VPlano, Nroreg, nroregIgnorados, Msg) Then
								Continue Do
							End If
						End If
						Select Case aDatos(0)
							Case 1
								AEncabezado = {"TipoRegistro", "Transaccion", "Documento", "Fecha", "TrAux", "DocRef", "Tercero", "Vendedor", "Bodega", "BodegaAux", "Sucursal", "CCosto", "SubCCosto", "Local", "Referencia", "TerceroAux", "Dependencia", "Observaciones", "NotasDian"}
							Case 2
								AEncabezado = {"TipoRegistro", "Transaccion", "Documento", "Producto", "Cantidad", "Precio", "Descuento", "Detalle"}
							Case 3
								AEncabezado = {"TipoRegistro", "Transaccion", "Documento", "ForPago", "DocRef", "Valor", "Banco"}
						End Select
						For i As Integer = 0 To UBound(AEncabezado)
							Campo = AEncabezado(i)
							Select Case Campo
								Case "Transaccion"
									PosTransaccion = i
								Case "Documento"
									PosDocumento = i
								Case "TrAux"
									PosTrAux = i
								Case "Fecha"
									PosFecha = i
								Case "Tercero"
									PosTercero = i
								Case "TerceroAux"
									PosTerceroAux = i
								Case "Dependencia"
									PosDependencia = i
								Case "Detalle"
									PosDetalle = i
								Case "Vendedor"
									PosVendedor = i
								Case "Bodega"
									PosBodega = i
								Case "BodegaAux"
									PosBodegaAux = i
								Case "Producto"
									PosProducto = i
								Case "Cantidad"
									PosCantidad = i
								Case "Precio"
									PosPrecio = i
								Case "Descuento"
									PosDescuento = i
								Case "DocRef"
									PosDocRef = i
								Case "Clase"
									PosClase = i
								Case "Sucursal"
									PosSucursal = i
								Case "CCosto"
									PosCCosto = i
								Case "SubCCosto"
									PosSubCCosto = i
								Case "Local"
									PosLocal = i
								Case "Referencia"
									PosReferencia = i
								Case "ForPago"
									PosForPago = i
								Case "Valor"
									PosValor = i
								Case "Observaciones"
									PosObservaciones = i
								Case "NotasDian"
									PosNotasDian = i
								Case "Banco"
									PosBanco = i
								Case Else

							End Select

						Next

						BolIngresar1 = True
						'If aDatos.Length = AEncabezado.Length Then
						If aDatos.Length >= 6 Then

							StrTransaccion = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTransaccion).ToString)
							IntDocumento = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosDocumento).ToString, """", "")
							Select Case aDatos(0)
								Case 1
									DatFecha = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", ""))
									StrDocRef = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDocRef).ToString)
									StrTrAux = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTrAux).ToString)
									StrTercero = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTercero).ToString)
									Try
										StrTerceroAux = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTerceroAux).ToString)
									Catch ex As Exception
										StrTerceroAux = "0"
									End Try

									Try
										StrDependencia = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDependencia).ToString)
									Catch ex As Exception
										StrDependencia = "0"
									End Try

									StrVendedor = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosVendedor).ToString)
									StrBodega = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosBodega).ToString)
									StrBodegaAux = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosBodegaAux).ToString)
									StrSucursal = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosSucursal).ToString)
									StrCCosto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCCosto).ToString)
									StrSubCCosto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosSubCCosto).ToString)
									StrLocal = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosLocal).ToString)
									StrReferencia = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosReferencia).ToString)
									Try
										StrObservaciones = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosObservaciones).ToString)
									Catch ex As Exception
										StrObservaciones = ""
									End Try
									Try
										IntConceptoNotasDian = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosNotasDian).ToString)
									Catch ex As Exception
										IntConceptoNotasDian = 0
									End Try

									If Cl_VariablesGlobales.CarteraPlazoMayor0 = 1 Then
										If Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo") = 0 Then
											DatVence = DatFecha
											PbytCartera = 0
										Else
											DatVence = Cl_FuncionesFecha.SumaFecha(DatFecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo"))
											PbytCartera = 1
										End If
									Else
										DatVence = Cl_FuncionesFecha.SumaFecha(DatFecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo"))
										PbytCartera = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntDefaultCartera")
									End If

									IntTipoDoc1 = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intCausacion")
									If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecha, False) = False Then
										If BolIngresar1 Then
											BolIngresar1 = False
											Msg = "Fecha No valida"

										End If
									End If

									If IntTipoDoc1 <> 1 Then
										BolIngresar1 = False
										Msg = "Tipo de Documento No valido"
									End If

									If BolIngresar1 Then

										If Cl_FuncionesBD.ValidaDocumento(StrTransaccion, IntDocumento) = False Then
											If Cl_FuncionesBD.CreaDocumento(0, Msg, StrTransaccion, IntDocumento, DatFecha, DatVence, "1", StrTrAux, StrDocRef, PPedido, StrTercero, StrDependencia, StrVendedor, 0, StrReferencia, "0", "0", "0", "0", StrSucursal, StrCCosto, StrSubCCosto, StrTerceroAux, "0", "0", StrBodega, StrBodegaAux, 0, PbytCartera, 1, 1, StrObservaciones, StrLocal, Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now, IntConceptoNotasDian) Then
												BolIngresar1 = True
												nroregingresados = nroregingresados + 1
												'se consulta el documento creado


											Else
												nroregIgnorados = nroregIgnorados + 1
												VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
												VPlano.Flush()
											End If
										Else
											Msg = "El Documento ya existe"
											nroregIgnorados = nroregIgnorados + 1
											VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
											VPlano.Flush()
										End If
									Else
										nroregIgnorados = nroregIgnorados + 1
										VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
										VPlano.Flush()
									End If

								Case 2
									'se valida que minimo tenga los 7 campos del detalle
									If aDatos.Length >= 7 Then


										If Cl_FuncionesBD.ValidaDocumento(StrTransaccion, IntDocumento) Then
											StrProducto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosProducto).ToString)
											'se valida si  el producto esta activo
											If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntVigente") = 0 Then
												BolIngresar1 = False
												Msg = "producto inactivo"
											End If

											IntCantidad = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCantidad).ToString)
											IntPrecio = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosPrecio).ToString)
											IntDescuento = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDescuento).ToString)
											Dim PstrUnidad As String
											Dim PIntCantidadInv As Double
											PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(StrProducto, "strUnidad")
											PIntCantidadInv = IntCantidad
											Try
												StrDetalle = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDetalle).ToString)
											Catch ex As Exception
												StrDetalle = ""
											End Try

											'Valida si el documento es tipo factura y  ya se sincronizo a la DIAN 
											If (Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntFactura") = 1 Or Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntFactura") = 2) And Cl_FuncionesBD.GetFacturaECampoString(StrTransaccion, IntDocumento, "IntProceso") >= 2 Then
												nroregIgnorados = nroregIgnorados + 1
												Msg = "Documento sincronizado a la DIAN"
												VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
												VPlano.Flush()
											Else
												'se consulta el documento creado
												Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransasaccionG, DocumentoG, StrTransaccion, IntDocumento)

												'se valida si el periodo del documento es igual al periodo actual
												If DocumentoG.IntPeriodo = Cl_VariablesGlobales.PeriodoActual Then
													If Cl_FuncionesDoc.CreaDetalleDocumentos(StrTransaccion, IntDocumento, StrProducto, PstrUnidad, "0", "0", "0", "0", "0", IntCantidad, PIntCantidadInv, IntPrecio, Str(IntConsecutivo), "0", "0", "0", 1, Now.Date, Now.Date, StrBodega, False, IntDescuento, 0, "0", "0", StrSucursal, StrCCosto, StrSubCCosto, 0, 0, StrDetalle, True, 0, Msg) Then
														nroregingresados = nroregingresados + 1
														Cl_FuncionesDoc.TotalizaDocumento(StrTransaccion, IntDocumento, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

														'valida si la transaccion reversa caretera, notas credito
														If TransasaccionG.IntRevCartera = 1 Then
															Cl_FuncionesBD.EliminaPago(StrTransaccion, IntDocumento)
															Cl_FuncionesBD.GrabaCabPago(StrTransaccion, IntDocumento, StrTercero, Now.Date, "0")
															If DocumentoG.IntCartera = 1 Then
																Cl_FuncionesBD.GrabaDetPago(StrTransaccion, IntDocumento)
															End If
														End If
													Else
														nroregIgnorados = nroregIgnorados + 1
														VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
														VPlano.Flush()
													End If
												Else
													nroregIgnorados = nroregIgnorados + 1
													VPlano.WriteLine("Registro " & Nroreg & ":  " & "El documento no pertenece al perido")
													VPlano.Flush()
												End If

											End If

										Else
											Msg = "El documento no existe"
											nroregIgnorados = nroregIgnorados + 1
											VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
											VPlano.Flush()
										End If
									Else
										BolIngresar1 = False
										Msg = "La cantidad de Campos no del detalle coincide con la estructura"
										nroregIgnorados = nroregIgnorados + 1
										VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
										VPlano.Flush()
									End If
								Case 3
									If Cl_FuncionesBD.ValidaDocumento(StrTransaccion, IntDocumento) Then
										IntForPago = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosForPago).ToString)
										StrDocRef = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDocRef).ToString)
										IntValor = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosValor).ToString)
										Try
											StrBanco = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosBanco).ToString)
										Catch ex As Exception
											StrBanco = "0"
										End Try

										If Cl_FuncionesBD.CreaDocumentosPago(0, Msg, StrTransaccion, IntDocumento, IntForPago, StrDocRef, IntValor, StrBanco) Then
											'se valida si se maneja banco en forma de pago
											If Cl_VariablesGlobales.MostrarBanco Then
												'obtiene la información de la transacción
												Dim DtDocumento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", StrTransaccion, IntDocumento)

												'convierte el DataTable al objeto
												Dim Documentocreado As TblDocumentos = DtDocumento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

												'se consulta el pago total
												Dim pago As Double = Cl_FuncionesBD.GetDocumentoPagoValor(StrTransaccion, IntDocumento)
												'se actualiza el pago en el documento
												Cl_FuncionesBD.SetDocumentoCampoInteger(StrTransaccion, IntDocumento, "IntPago", pago)
												'se calcula el cambio  
												Dim cambio = Documentocreado.IntNeto - pago
												'se actualiza el Cambio en el documento
												Cl_FuncionesBD.SetDocumentoCampoInteger(StrTransaccion, IntDocumento, "IntCambio", cambio)
												'se envia a crear el pago
												Cl_FuncionesBD.GrabaPagoxFormaPago(StrTransaccion, IntDocumento, Documentocreado.StrTercero, Documentocreado.DatFecha, Documentocreado.StrDVendedor)
											End If



											nroregingresados = nroregingresados + 1
										Else
											nroregIgnorados = nroregIgnorados + 1
											VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
											VPlano.Flush()
										End If

									Else
										Msg = "El documento no existe"
										nroregIgnorados = nroregIgnorados + 1
										VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
										VPlano.Flush()
									End If


							End Select

						Else
							BolIngresar1 = False
							Msg = "La cantidad de Campos de la forma de pago no coincide con la estructura"
							nroregIgnorados = nroregIgnorados + 1
							VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
							VPlano.Flush()

						End If
					Catch ex As Exception


						Cl_Funciones.DesplegarError(ex)
						Msg = ex.Message
						nroregIgnorados = nroregIgnorados + 1

					End Try

					'Validacion si la ejecucion es de un aplicativo diferente al ERP
					If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 And (Not String.IsNullOrEmpty(Msg)) Then

						Try
							Cl_VariablesGlobales.MensajeHappgi += IIf(String.IsNullOrEmpty(Cl_VariablesGlobales.MensajeHappgi), String.Empty, Msg)
						Catch exepcion As Exception
						End Try
					End If


				Loop
				sr.Close() ' cierra el streamReader   
				Cl_Funciones.PararBarraProgreso()
				VPlano.Close()
				VPlano = Nothing
				Dim Mensaje As String
				Mensaje = "Resultado de la importación" & vbCrLf
				Mensaje += "Nro de registros procesados: " & Nroreg & vbCrLf
				Mensaje += "Nro de registros ingresados: " & nroregingresados & vbCrLf
				Mensaje += "Nro de registros Ignorados: " & nroregIgnorados & vbCrLf
				Mensaje += "Nro de registros nó validos: " & nroregnovalidos

				If Cl_VariablesGlobales.IdAplicativo < 23 Then

					Cl_FuncionesForms.MensajeSatisfactorio(Mensaje)
					If (nroregIgnorados + nroregnovalidos) > 0 Then
						If Cl_FuncionesForms.MensajeInterrogacion("Desea ver los registros Ignorados y/o No Válidos", False) = DialogResult.Yes Then
							Cl_FuncionesArchivos.AbrirArchivo(PArchivo)
						End If
					End If
				Else
					Try
						Cl_VariablesGlobales.MensajeHappgi += Mensaje
					Catch ex As Exception
					End Try

				End If


			Else
				Select Case RgrTipoImp.EditValue
					Case 3
						'AEncabezado = {"Transaccion", "Documento", "Fecha", "TrAux", "DocRef", "Tercero", "TerceroAux", "Dependencia", "Vendedor", "Bodega", "Sucursal", "CCosto", "SubCCosto", "Local", "Referencia","Observaciones", "Producto", "Cantidad", "Precio", "Descuento"}
						AEncabezado = {"Transaccion", "Documento", "Fecha", "TrAux", "DocRef", "Tercero", "Vendedor", "Bodega", "Sucursal", "CCosto", "SubCCosto", "Local", "Referencia", "Producto", "Cantidad", "Precio", "Descuento", "TerceroAux", "Dependencia", "Observaciones", "NotasDian"}

					Case 1
						AEncabezado = {"Transaccion", "Documento", "Fecha", "DocRef", "Clase", "CuentaPCGA", "CuentaNIIF", "Detalle", "Naturaleza", "Tercero", "Referencia", "Sucursal", "CCosto", "SubCCosto", "Activo", "Valor", "Base", "Base2", "ParametroDoc"}
					Case Else
						AEncabezado = Nothing
				End Select

				For i As Integer = 0 To UBound(AEncabezado)
					Campo = AEncabezado(i)
					Select Case Campo
						Case "Transaccion"
							PosTransaccion = i
						Case "Documento"
							PosDocumento = i
						Case "TrAux"
							PosTrAux = i

						Case "Fecha"
							PosFecha = i


						Case "Tercero"
							PosTercero = i
						Case "TerceroAux"
							PosTerceroAux = i
						Case "Dependencia"
							PosDependencia = i
						Case "Vendedor"
							PosVendedor = i
						Case "Bodega"
							PosBodega = i
						Case "Producto"
							PosProducto = i
						Case "Cantidad"
							PosCantidad = i
						Case "Precio"
							PosPrecio = i
						Case "Descuento"
							PosDescuento = i

						Case "DocRef"
							PosDocRef = i
						Case "Clase"
							PosClase = i
						Case "CuentaPCGA"
							PosCuentaPCGA = i
						Case "CuentaNIIF"
							PosCuentaNIIF = i
						Case "Detalle"
							PosDetalle = i
						Case "Naturaleza"
							PosNaturaleza = i
						Case "Sucursal"
							PosSucursal = i
						Case "CCosto"
							PosCCosto = i
						Case "SubCCosto"
							PosSubCCosto = i
						Case "Local"
							PosLocal = i
						Case "Referencia"
							PosReferencia = i
						Case "Activo"
							PosActivo = i
						Case "Valor"
							PosValor = i
						Case "Base"
							PosBase = i
						Case "Base2"
							PosBase2 = i
						Case "Observaciones"
							PosObservaciones = i
						Case "ParametroDoc"
							PosParametroDoc = i
						Case "notasDian"
							PosNotasDian = i
						Case Else

					End Select

				Next

				Dim PArchivo As String

				If Cl_VariablesGlobales.IdAplicativo < 23 Then
					Cl_Funciones.IniciarBarrarProgreso("Importando Datos", True, True)
					PArchivo = Cl_VariablesGlobales.GstrLogProceso
				Else
					Dim directorio As String = Path.GetDirectoryName(HgiArcImportar.TxtArchivo.Text)
					PArchivo = directorio & "\" & Cl_VariablesGlobales.Usuario.Usuario & "Log.txt"
				End If

				Dim sr As New StreamReader(HgiArcImportar.TxtArchivo.Text)

				Dim VPlano As StreamWriter
				Dim Linea As String = ""

				Try
					Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
				Catch ex As Exception
					RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, "EliminarArchivo")
				End Try


				VPlano = New StreamWriter(PArchivo, True, System.Text.Encoding.Default)

				Dim aDatos() As String ' vector para el cvs   

				Do While (sr.Peek >= 0)
					Try
						Nroreg = Nroreg + 1
						aDatos = sr.ReadLine.Split(SDelimitador1)
						BolIngresar1 = True

						' Validaciones del archivo
						Thread.Sleep(4000)
						If seleccion > 0 Then
							If Not validarEstado(VPlano, Nroreg, nroregIgnorados, Msg) Then
								Continue Do
							End If
						End If

						'If aDatos.Length = AEncabezado.Length Then
						If aDatos.Length >= 17 Then
							Try
								StrTransaccion = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTransaccion).ToString)
								IntDocumento = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosDocumento).ToString, """", "")
								DatFecha = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", ""))
								StrDocRef = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDocRef).ToString)
							Catch ex As Exception
								RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("Revisando encabezado del documento Registro: {0}", Nroreg))
							End Try

							Select Case RgrTipoImp.EditValue
								Case 3
									StrTrAux = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTrAux).ToString)
									StrTercero = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTercero).ToString)
									If Cl_FuncionesBD.GetTerceroCampoString(StrTercero, "StrIdTercero") = Nothing Then
										BolIngresar1 = False
										Msg = "El Tercero no existe"
									End If
									Try
										StrTerceroAux = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTerceroAux).ToString)
									Catch ex As Exception
										StrTerceroAux = "0"
									End Try

									Try
										StrDependencia = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDependencia).ToString)
									Catch ex As Exception
										StrDependencia = "0"
									End Try

									StrVendedor = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosVendedor).ToString)
									StrBodega = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosBodega).ToString)
									StrSucursal = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosSucursal).ToString)
									StrCCosto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCCosto).ToString)
									StrSubCCosto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosSubCCosto).ToString)
									StrLocal = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosLocal).ToString)
									StrReferencia = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosReferencia).ToString)
									Try
										StrObservaciones = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosObservaciones).ToString)
									Catch ex As Exception
										StrObservaciones = ""
									End Try

									Try
										IntConceptoNotasDian = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosNotasDian).ToString)
									Catch ex As Exception
										IntConceptoNotasDian = 0
									End Try

									StrProducto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosProducto).ToString)
									'se valida si  el producto esta activo
									If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntVigente") = 0 Then
										BolIngresar1 = False
										Msg = "Producto inactivo"
									End If

									If Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrIdProducto") = Nothing Then
										BolIngresar1 = False
										Msg = "Producto No Existe"
									End If

									IntCantidad = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCantidad).ToString)
									IntPrecio = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosPrecio).ToString)
									IntDescuento = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDescuento).ToString)
								Case 1

									StrClase = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosClase).ToString)
									StrCuentaPCGA = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCuentaPCGA).ToString)
									StrCuentaNIIF = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCuentaNIIF).ToString)
									StrDetalle = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosDetalle).ToString)
									StrNaturaleza = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosNaturaleza).ToString)
									StrTercero = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosTercero).ToString)
									StrReferencia = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosReferencia).ToString)
									StrSucursal = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosSucursal).ToString)
									StrCCosto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosCCosto).ToString)
									StrSubCCosto = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosSubCCosto).ToString)
									StrActivo = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosActivo).ToString)
									IntValor = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosValor).ToString)
									IntBase = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosBase).ToString)
									IntBase2 = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosBase2).ToString)
									Try
										StrParametroDoc = Cl_FuncionesTexto.QuitaEspaciosPF(aDatos(PosParametroDoc).ToString)
									Catch ex As Exception
										StrParametroDoc = "0"
									End Try


							End Select
							If Cl_VariablesGlobales.CarteraPlazoMayor0 = 1 Then
								If Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo") = 0 Then
									DatVence = DatFecha
									PbytCartera = 0
								Else
									DatVence = Cl_FuncionesFecha.SumaFecha(DatFecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo"))
									PbytCartera = 1
								End If
							Else
								DatVence = Cl_FuncionesFecha.SumaFecha(DatFecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo"))
								PbytCartera = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntDefaultCartera")
							End If

							IntTipoDoc1 = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intCausacion")


							If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecha, False) = False Then
								If BolIngresar1 Then
									BolIngresar1 = False
									Msg = "Fecha no válida. Valide que corresponda al período y tenga el formato correcto."
								End If
							End If

							Select Case RgrTipoImp.EditValue

								Case 3
									If IntTipoDoc1 <> 1 Then
										BolIngresar1 = False
										Msg = "Tipo de Documento No valido"
									End If
								Case 1
									If IntTipoDoc1 <> 3 Then

										BolIngresar1 = False
										Msg = "Tipo de Documento No valido"
									End If
							End Select

							If Cl_FuncionesBD.GetTransaccionCampoString(StrTransaccion, "IntIdTransaccion") = Nothing Then
								BolIngresar1 = False
								Msg = "La Transacción no existe"
							End If

							If BolIngresar1 Then
								Try
									If Cl_FuncionesBD.ValidaDocumento(StrTransaccion, IntDocumento) = False Then
										'Se hace validacion si es causacion para enviar 0 en el encabezado del campo strReferencia
										Dim ReferenciaDetalle As String
										If IntTipoDoc1 <> 3 Then
											ReferenciaDetalle = StrReferencia
										Else
											ReferenciaDetalle = "0"
										End If

										If Cl_FuncionesBD.CreaDocumento(0, Msg, StrTransaccion, IntDocumento, DatFecha, DatVence, "1", StrTrAux, StrDocRef, PPedido, StrTercero, StrDependencia, StrVendedor, 0, ReferenciaDetalle, "0", "0", "0", "0", StrSucursal, StrCCosto, StrSubCCosto, StrTerceroAux, "0", "0", StrBodega, StrBodegaAux, 0, PbytCartera, 1, 1, StrObservaciones, StrLocal, Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, StrParametroDoc, Date.Now, IntConceptoNotasDian) = False Then
											BolIngresar1 = False
										Else
											'se consulta el documento creado
											Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransasaccionG, DocumentoG, StrTransaccion, IntDocumento)
										End If

									Else
										'Se consulta el documento
										Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransasaccionG, DocumentoG, StrTransaccion, IntDocumento)
										'se valida si el documento es del periodo
										If DocumentoG.IntPeriodo <> Cl_VariablesGlobales.PeriodoActual Then
											Msg = "Documento existe en otro periodo"
											BolIngresar1 = False
										End If
									End If
								Catch ex As Exception
									RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("Revisando ValidaDOcumento Registro: {0}", Nroreg))
								End Try
							End If
						Else
							BolIngresar1 = False
							Msg = "La cantidad de Campos no coincide con la estructura"
						End If

						If BolIngresar1 Then

							IntConsecutivo = IntConsecutivo + 1

							Select Case RgrTipoImp.EditValue
								Case 3


									Dim PstrUnidad As String
									Dim PIntCantidadInv As Double
									PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(StrProducto, "strUnidad")
									PIntCantidadInv = IntCantidad

									'Valida si el documento es tipo factura y  ya se sincronizo a la DIAN 
									If TransasaccionG.IntFactura = 1 And Cl_FuncionesBD.GetFacturaECampoString(StrTransaccion, IntDocumento, "IntProceso") >= 2 Then
										nroregIgnorados = nroregIgnorados + 1
										Msg = "Documento sincronizado a la DIAN"
										VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)

										VPlano.Flush()
									Else
										'se valida si el perido del documento es igual al perido actual
										If DocumentoG.IntPeriodo = Cl_VariablesGlobales.PeriodoActual Then
											If Cl_FuncionesDoc.CreaDetalleDocumentos(StrTransaccion, IntDocumento, StrProducto, PstrUnidad, "0", "0", "0", "0", "0", IntCantidad, PIntCantidadInv, IntPrecio, Str(IntConsecutivo), "0", "0", "0", 1, Now.Date, Now.Date, StrBodega, False, IntDescuento, 0, "0", "0", StrSucursal, StrCCosto, StrSubCCosto, 0, 0, "", True, 0, Msg) Then
												nroregingresados = nroregingresados + 1
												Cl_FuncionesDoc.TotalizaDocumento(StrTransaccion, IntDocumento, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

												'valida si la transaccion reversa caretera, notas credito
												If Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntRevCartera") = 1 Then
													Cl_FuncionesBD.EliminaPago(StrTransaccion, IntDocumento)
													Cl_FuncionesBD.GrabaCabPago(StrTransaccion, IntDocumento, StrTercero, Now.Date, "0")
													If Cl_FuncionesBD.GetDocumentoCampoInteger(StrTransaccion, StrTransaccion, "IntCartera") = 1 Then
														Cl_FuncionesBD.GrabaDetPago(StrTransaccion, IntDocumento)
													End If
												End If

												'Si la transaccion es para documentos electronicos lo crea en la tabla para que se pueda hacer el envio a la plataforma
												If TransasaccionG.IntTipoDocumentoElectronico <> 0 Then
													If Cl_FuncionesBD.GetFacturaECampoString(StrTransaccion, IntDocumento, "IntDocumento") = Nothing Then
														Cl_FuncionesGenerales.CreaDatosFacturaElectronica(DocumentoG)
													End If
												End If

											Else
												nroregIgnorados = nroregIgnorados + 1
												VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
												VPlano.Flush()
											End If
										Else
											nroregIgnorados = nroregIgnorados + 1
											VPlano.WriteLine("Registro " & Nroreg & ":  " & "El documento no pertenece al perido")
											VPlano.Flush()
										End If

									End If


								Case 1
									If Cl_FuncionesBD.CreaDetalleDocumentosGastos(StrTransaccion, IntDocumento, IntConsecutivo, StrCuentaPCGA, StrCuentaNIIF, StrDetalle, StrNaturaleza, StrTercero, StrReferencia, StrSucursal, StrCCosto, StrSubCCosto, IntValor, IntBase, IntBase2, 0, 0, 0, Msg) Then
										nroregingresados = nroregingresados + 1
										Cl_FuncionesBD.TotalizaDocumentoGastos(StrTransaccion, IntDocumento, StrTercero, StrClase, StrDocRef, DatFecha, DatVence, StrObservaciones, StrParametroDoc, Cl_FuncionesBD.GetDocumentoCampoByte(StrTransaccion, IntDocumento, "IntTotalesManual"), Cl_FuncionesBD.GetDocumentoCampoString(StrTransaccion, IntDocumento, "StrSucursal"), Cl_FuncionesBD.GetDocumentoCampoString(StrTransaccion, IntDocumento, "StrCCosto"), Cl_FuncionesBD.GetDocumentoCampoString(StrTransaccion, IntDocumento, "StrSubCCosto"), 0, 0)
									Else
										nroregIgnorados = nroregIgnorados + 1
										VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
										VPlano.Flush()
									End If




							End Select
						Else


							nroregIgnorados = nroregIgnorados + 1
							VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
							VPlano.Flush()


						End If


						'Dim procesoInv As New CL_FuncionesInv
						'procesoInv.KardexDocumento(PTransaccion, PDocumento)



					Catch ex As Exception

						Try
							sr.Close()
							VPlano.Close()
						Catch exe As Exception

						End Try

						Cl_Funciones.DesplegarError(ex)
						Msg = ex.Message
						nroregIgnorados = nroregIgnorados + 1


					End Try


					'Validacion si la ejecucion es de un aplicativo diferente al ERP
					If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 And (Not String.IsNullOrEmpty(Msg)) Then

						Try
							Cl_VariablesGlobales.MensajeHappgi += IIf(String.IsNullOrEmpty(Cl_VariablesGlobales.MensajeHappgi), String.Empty, Msg)
						Catch exepcion As Exception
						End Try
					End If


				Loop
				sr.Close() ' cierra el streamReader   
				Cl_Funciones.PararBarraProgreso()
				VPlano.Close()
				VPlano = Nothing
				Dim Mensaje As String
				Mensaje = "Resultado de la importación" & vbCrLf
				Mensaje += "Nro de registros procesados: " & Nroreg & vbCrLf
				Mensaje += "Nro de registros ingresados: " & nroregingresados & vbCrLf
				Mensaje += "Nro de registros Ignorados: " & nroregIgnorados & vbCrLf
				Mensaje += "Nro de registros nó validos: " & nroregnovalidos

				If Cl_VariablesGlobales.IdAplicativo < 23 Then

					Cl_FuncionesForms.MensajeSatisfactorio(Mensaje)
					If (nroregIgnorados + nroregnovalidos) > 0 Then
						If Cl_FuncionesForms.MensajeInterrogacion("Desea ver los registros Ignorados y/o No Válidos", False) = DialogResult.Yes Then
							Cl_FuncionesArchivos.AbrirArchivo(PArchivo)
						End If
					End If
				Else
					Try
						Cl_VariablesGlobales.MensajeHappgi += Mensaje
					Catch ex As Exception
					End Try

				End If


			End If

		Catch ex1 As IOException
			Cl_Funciones.DesplegarError(ex1)

		Catch ex As Exception

			RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("Importacion Formato"))
			Cl_Funciones.PararBarraProgreso()

			If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then

				Try
					Cl_VariablesGlobales.MensajeHappgi += ex.Message
				Catch ex2 As Exception
				End Try
			Else
				MsgBox("Formato no Compatible")
			End If

		End Try

	End Sub



	Private Sub AlphaGradientPanel3_Paint(sender As Object, e As PaintEventArgs) Handles AlphaGradientPanel3.Paint

	End Sub

	Private Sub HgiLabel1_Click(sender As Object, e As EventArgs) Handles HgiLabel1.Click

	End Sub

	Private Sub RgrTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgrTipo.SelectedIndexChanged
		ChkSegundaFecha.Visible = False
		If RgrTipo.EditValue = 2 Then
			ChkSegundaFecha.Visible = True

		End If
	End Sub

	Private Sub HgiGroup2_Enter(sender As Object, e As EventArgs) Handles HgiGroup2.Enter

	End Sub

	Public Sub ImportarMovHappgi(ByVal ruta_archivo As String, ByVal tipo_archivo As Integer, ByRef Mensaje As String)

		HgiArcImportar = New HgiArchivo()
		HgiArcImportar.TxtArchivo.Text = ruta_archivo

		RgrTipoImp = New HgiRadioGrupo()
		RgrTipoImp.EditValue = tipo_archivo

		If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo) = 0 Then
			ImportarDocumentos()
		Else
			Cl_VariablesGlobales.MensajeHappgi = "El Periodo esta guardado "
		End If

		Mensaje = Cl_VariablesGlobales.MensajeHappgi


	End Sub

	Public Function ValidacionesArchivo(ByVal NumeroSeleccionado As Integer) As String
		Dim TiempoValidacion As Integer = 0
		Dim Msg As String = " "

		If numRepeticiones > 3 Then
			seleccion = 0
			tiempoRestante = 60
			numRepeticiones = 0
			Cl_FuncionesBD.ActualizaValidacionesRegistro(2, numRepeticiones)
			Return ""
		End If

		If tiempoRestante = 0 Then
			seleccion = NumeroSeleccionado
			numRepeticiones += 1
		End If

		Select Case seleccion
			Case 1
				TiempoValidacion = 15
				Msg = "El Archivo esta siendo utilizado por otro proceso."
			Case 2
				TiempoValidacion = 10
				Msg = "No se tiene acceso a la ruta."
			Case 4
				TiempoValidacion = 10
				Msg = "Inconsistencia en el formato de fecha."
			Case 5
				TiempoValidacion = 10
				Msg = "No se encuentra la ruta seleccionada."
			'sleep 5 min
			Case 7, 12, 16, 21
				seleccion = 7
				TiempoValidacion = 30
				Msg = ""
			Case 8
				TiempoValidacion = 10
				Msg = "La cantidad de Campos no coincide con la estructura."
			'Nada
			Case 0, 9
				TiempoValidacion = 60
				seleccion = 0
				Msg = ""
			Case 10
				TiempoValidacion = 10
				Msg = "No se encontró el archivo."
			Case 11
				TiempoValidacion = 15
				Msg = "Inconsistencia con la configuración regional."
			'Validacion dentro del log
			Case 13, 14
				TiempoValidacion = 20
				Msg = ""
			Case 15
				TiempoValidacion = 5
				Msg = "Por Favor Validar la Configuración de la Ruta de Archivos temporales."
			Case 17
				TiempoValidacion = 10
				Msg = "Valide que tenga permisos sobre este archivo."
			'sleeps diferentes minutos
			Case 3, 6, 20
				TiempoValidacion = 60
				Msg = ""
			Case 18
				TiempoValidacion = 5
				Msg = "Formato no compatible."
			Case 19
				TiempoValidacion = 10
				Msg = "Inconsistencia en la codificación de caracteres."
		End Select

		If tiempoRestante = 0 Then
			tiempoRestante = TiempoValidacion
		End If

		Return Msg

	End Function

	Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

		If tiempoRestante > 0 Then
			tiempoRestante -= 1
		End If
	End Sub

	Private Sub FrmExportarMvto_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
		Timer1.Stop()
		Cl_FuncionesBD.ActualizaValidacionesRegistro(2, numRepeticiones)
	End Sub

	Public Function validarEstado(ByVal VPlano As StreamWriter, ByVal Nroreg As Integer, ByRef nroregIgnorados As Integer, ByRef Msg As String) As Boolean
		Select Case seleccion
			Case 3
				Thread.Sleep(120000)
			Case 6
				Thread.Sleep(60000)
			Case 7
				Thread.Sleep(300000)
			Case 13
				Thread.Sleep(90000)
				Msg = "Fecha no válida. Valide que corresponda al período y tenga el formato correcto."
				nroregIgnorados = nroregIgnorados + 1
				VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
				VPlano.Flush()
				Return False
			Case 14
				Thread.Sleep(90000)
				Msg = "La cantidad de Campos no coincide con la estructura"
				nroregIgnorados = nroregIgnorados + 1
				VPlano.WriteLine("Registro " & Nroreg & ":  " & Msg)
				VPlano.Flush()
				Return False
			Case 20
				Thread.Sleep(180000)
		End Select

		Return True
	End Function
End Class