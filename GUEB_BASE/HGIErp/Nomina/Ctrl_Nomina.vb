Imports System.Windows.Forms
Imports FworkHgi
Imports HGInetControladores
Imports HgiNetNomina

Public Class Ctrl_Nomina

	Dim liquidar As Cl_FuncionesLiquidar = New Cl_FuncionesLiquidar()


	Public Sub ConexionBD(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String)

		Cl_Conexion.Establecer(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Sub
	''' <summary>
	''' Configura las variables globales en el objeto de happgi
	''' </summary>
	''' <param name="id_aplicativo"></param>
	''' <param name="nit_compania"></param>
	''' <param name="empresa"></param>
	''' <param name="agno"></param>
	''' <param name="periodo"></param>
	''' <param name="usuario_hgi"></param>
	''' <param name="servidor_sql"></param>
	''' <param name="base_datos"></param>
	''' <param name="usuario_bd"></param>
	''' <param name="clave_bd"></param>
	''' <param name="modo_autenticacion_sql"></param>
	''' <returns></returns>
	Public Function EstablecerConexion(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String) As ObjVariablesGlobales
		Dim resultado = New ObjVariablesGlobales()
		Dim conexion = New Cl_Conexion()
		Return conexion.EstablecerConexion(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Function

	Public Sub LiquidarNomina(ByVal combo_empleado As String, ByVal PAno As Integer, ByVal Pmes As Integer, ByVal PstrBanco As String, ByVal PBytFormaPago As Byte, ByVal obj_variables_globales As ObjVariablesGlobales)

		Try

			Cl_Versiones.EstablecerConfiguracionRegional()

			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim gIntMes As Integer = Cl_VariablesGlobalesNomina.gIntMes
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
			Dim GStrConceptoBasico As String = Cl_VariablesGlobalesNomina.GStrConceptoBasico
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				gIntMes = obj_variables_globales.gIntMes
				MesActual = obj_variables_globales.MesActual
				GStrConceptoBasico = obj_variables_globales.GStrConceptoBasico
			End If

			Dim PDatFechaI As Date
			Dim PDatFechaF As Date
			Dim contrato As Integer

			Dim CboSucursal As HgiComboTabla = New HgiComboTabla
			CboSucursal.Name = "CboSucursal"
			CboSucursal.Tabla = "TblSucursales"
			CboSucursal.titulo = "Sucursal"
			CboSucursal.TxtClave.Text = "*"

			Dim CboCCosto As HgiComboTabla = New HgiComboTabla
			CboCCosto.Name = "CboCCosto"
			CboCCosto.Tabla = "TblCCosto"
			CboCCosto.titulo = "CCosto"
			CboCCosto.TxtClave.Text = "*"

			Dim CboSubCCosto As HgiComboTabla = New HgiComboTabla
			CboSubCCosto.Name = "CboSubCCosto"
			CboSubCCosto.Tabla = "TblSubCCosto"
			CboSubCCosto.titulo = "SubCCosto"
			CboSubCCosto.TxtClave.Text = "*"

			Dim CboEmpleado As HgiComboTabla = New HgiComboTabla()
			CboEmpleado.Name = "TblEmpleados"
			CboEmpleado.Tabla = "TblEmpleados"
			CboEmpleado.titulo = "Empleado"
			CboEmpleado.TxtClave.Text = combo_empleado

			If IdAplicativo < 23 Then
				Throw New ApplicationException(String.Format("Código {0} del Aplicativo es invalido", IdAplicativo))
			End If

			If Not IsNothing(obj_variables_globales) Then
				obj_variables_globales.GIntDiasCalendario = CShort(Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "intDias", obj_variables_globales))
				obj_variables_globales.gIntMes = MesActual
				gIntMes = MesActual
				obj_variables_globales.GintSalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(AgnoActual, "IntSalarioMinimo", obj_variables_globales)
				obj_variables_globales.GStrConceptoBasico = Cl_FuncionesBD.GetEmpresaCampoString("StrChorasOd", obj_variables_globales)
				GStrConceptoBasico = obj_variables_globales.GStrConceptoBasico
			Else
				Cl_VariablesGlobalesNomina.GIntDiasCalendario = CShort(Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "intDias", obj_variables_globales))
				Cl_VariablesGlobalesNomina.gIntMes = MesActual
				gIntMes = MesActual
				Cl_VariablesGlobalesNomina.GintSalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(AgnoActual, "IntSalarioMinimo", obj_variables_globales)
				Cl_VariablesGlobalesNomina.GStrConceptoBasico = Cl_FuncionesBD.GetEmpresaCampoString("StrChorasOd", obj_variables_globales)
				GStrConceptoBasico = Cl_VariablesGlobalesNomina.GStrConceptoBasico
			End If

			If Cl_FuncionesBD.ValidaConceptoNom(GStrConceptoBasico, obj_variables_globales) = False Then
				Throw New ApplicationException("Concepto de Salario Básico Invalido")
			End If

			PDatFechaI = CDate(PAno & "-" & gIntMes & "-01")
			PDatFechaF = CDate(PAno & "-" & gIntMes & "-" & Cl_FuncionesFecha.DiasMes(gIntMes))

			If CboEmpleado.TxtClave.Text <> "*" Then
				contrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(CboEmpleado.TxtClave.Text, "IntContratoActual", obj_variables_globales)
			End If

			Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, contrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 0, obj_variables_globales)

			liquidar.liquidar(PstrBanco, True, PBytFormaPago, 0, CboSucursal, CboCCosto, CboCCosto, CboEmpleado, 1, False, True, obj_variables_globales)


		Catch ex As Exception
			'Dim mensaje As String
			'mensaje = ex.Message.Replace(vbCrLf,"<br/>")
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	Public Sub EliminarLiquidacion(ByVal combo_empleado As String, ByVal PAno As Integer, ByVal Pmes As Integer, ByVal PstrBanco As String, ByVal PBytFormaPago As Byte, ByVal obj_variables_globales As ObjVariablesGlobales)

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim gIntMes As Integer = Cl_VariablesGlobalesNomina.gIntMes
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim GStrConceptoBasico As String = Cl_VariablesGlobalesNomina.GStrConceptoBasico
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			gIntMes = obj_variables_globales.gIntMes
			MesActual = obj_variables_globales.MesActual
			GStrConceptoBasico = obj_variables_globales.GStrConceptoBasico
		End If

		Dim CboSucursal As HgiComboTabla = New HgiComboTabla
		CboSucursal.Name = "CboSucursal"
		CboSucursal.Tabla = "TblSucursales"
		CboSucursal.titulo = "Sucursal"
		CboSucursal.TxtClave.Text = "*"

		Dim CboCCosto As HgiComboTabla = New HgiComboTabla
		CboCCosto.Name = "CboCCosto"
		CboCCosto.Tabla = "TblCCosto"
		CboCCosto.titulo = "CCosto"
		CboCCosto.TxtClave.Text = "*"

		Dim CboSubCCosto As HgiComboTabla = New HgiComboTabla
		CboSubCCosto.Name = "CboSubCCosto"
		CboSubCCosto.Tabla = "TblSubCCosto"
		CboSubCCosto.titulo = "SubCCosto"
		CboSubCCosto.TxtClave.Text = "*"

		Dim CboEmpleado As HgiComboTabla = New HgiComboTabla()
		CboEmpleado.Name = "TblEmpleados"
		CboEmpleado.Tabla = "TblEmpleados"
		CboEmpleado.titulo = "Empleado"
		CboEmpleado.TxtClave.Text = combo_empleado

		Try

			If IdAplicativo < 23 Then
				Throw New ApplicationException(String.Format("Código {0} del Aplicativo es invalido", IdAplicativo))
			End If

			liquidar = New Cl_FuncionesLiquidar()
			If liquidar.BorraLiquidacion(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) = False Then

				Throw New ApplicationException("Liquidación No Eliminada")
			End If
		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try


	End Sub

	''' <summary>
	''' Generar consulta de Dispersión de pagos desde happgi
	''' </summary>
	''' <param name="Origen"></param>
	''' <param name="Banco"></param>
	''' <param name="Entidad"></param>
	''' <param name="Tercero"></param>
	''' <param name="Sucursal"></param>
	''' <param name="CCosto"></param>
	''' <param name="SubCCosto"></param>
	''' <param name="Transaccion"></param>
	''' <param name="PintForPago"></param>
	''' <param name="DatFechaI"></param>
	''' <param name="FechaF"></param>
	''' <param name="PintDoci"></param>
	''' <param name="PintDocf"></param>
	''' <param name="PGeneral"></param>
	''' <param name="PVacaciones"></param>
	''' <param name="PRetirados"></param>
	''' <param name="PStrNomina"></param>
	''' <param name="PParametro1"></param>
	Public Sub GenerarConsignacion(Origen As Byte, Banco As String, Entidad As String, Tercero As String, Sucursal As String, CCosto As String, SubCCosto As String, Transaccion As String, PintForPago As Byte, DatFechaI As Date, FechaF As Date, PintDoci As Long, PintDocf As Long, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, PStrNomina As String, PParametro1 As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim CboEntidad As HgiComboTabla = New HgiComboTabla
		CboEntidad.Name = "CboEntidad"
		CboEntidad.Tabla = "TblTerceros"
		CboEntidad.titulo = "StrEntidad"
		CboEntidad.TxtClave.Text = Entidad

		Dim CboTercero As HgiComboTabla = New HgiComboTabla
		CboTercero.Name = "CboTercero"
		CboTercero.Tabla = "TblDocPagos"
		CboTercero.titulo = "StrTercero"
		CboTercero.TxtClave.Text = Tercero

		Dim CboSucursal As HgiComboTabla = New HgiComboTabla
		CboSucursal.Name = "CboSucursal"
		CboSucursal.Tabla = "TblEmpleados"
		CboSucursal.titulo = "StrSucursal"
		CboSucursal.TxtClave.Text = Sucursal

		Dim CboCCosto As HgiComboTabla = New HgiComboTabla
		CboCCosto.Name = "CboCCosto"
		CboCCosto.Tabla = "TblEmpleados"
		CboCCosto.titulo = "StrSucursal"
		CboCCosto.TxtClave.Text = CCosto

		Dim CboSubCCosto As HgiComboTabla = New HgiComboTabla
		CboSubCCosto.Name = "CboSubCCosto"
		CboSubCCosto.Tabla = "TblEmpleados"
		CboSubCCosto.titulo = "StrSucursal"
		CboSubCCosto.TxtClave.Text = SubCCosto

		Dim CboPParametro1 As HgiComboTabla = New HgiComboTabla
		CboPParametro1.Name = "CboPParametro1"
		CboPParametro1.Tabla = "TblDocPagos"
		CboPParametro1.titulo = "StrParametroDoc"
		CboPParametro1.TxtClave.Text = PParametro1

		Cl_PagosElectronicos.DetalleConsignacion(Origen, Banco, CboEntidad, CboTercero, CboSucursal, CboCCosto, CboSubCCosto, Transaccion, 2, DatFechaI, FechaF, PintDoci, PintDocf, PGeneral, PVacaciones, PRetirados, PStrNomina, CboPParametro1, obj_variables_globales)

	End Sub
	''' <summary>
	''' Generar archivo Plano
	''' </summary>
	''' <param name="Banco"></param>
	''' <param name="POrigen"></param>
	''' <param name="PBanco"></param>
	''' <param name="PbolMatricula"></param>
	''' <param name="PEditar"></param>
	''' <param name="PArchivo"></param>
	''' <param name="PFechaElab"></param>
	''' <param name="PFechaApl"></param>
	''' <param name="obj_variables_globales"></param>
	Public Sub GeneraPlano(ByVal Banco As String, ByVal POrigen As Byte, ByVal PBanco As String, ByVal PbolMatricula As Boolean, ByVal PEditar As Boolean, ByVal PArchivo As String, ByVal PFechaElab As Date, ByVal PFechaApl As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Cl_Versiones.EstablecerConfiguracionRegional()
		Cl_PagosElectronicos.GeneraPlano(Banco, POrigen, PBanco, PbolMatricula, PEditar, PArchivo, PFechaElab, PFechaApl, obj_variables_globales)

	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="POrigen"></param>
	''' <param name="PBanco"></param>
	''' <param name="PbolMatricula"></param>
	''' <param name="PEditar"></param>
	''' <param name="PArchivo"></param>
	''' <param name="PFechaElab"></param>
	''' <param name="PFechaApl"></param>
	''' <param name="obj_variables_globales"></param>
	Public Sub EnvioMails(ByVal POrigen As Byte, ByVal PBanco As String, ByVal PbolMatricula As Boolean, ByVal PEditar As Boolean, ByVal PArchivo As String, ByVal PFechaElab As Date, ByVal PFechaApl As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByRef Envio As Integer = 0)

		Cl_Versiones.EstablecerConfiguracionRegional()
		Cl_PagosElectronicos.EnvioMails(POrigen, PBanco, PbolMatricula, PEditar, PArchivo, PFechaElab, PFechaApl, obj_variables_globales, Envio)

	End Sub

End Class
