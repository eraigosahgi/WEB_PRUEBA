Imports System.IO
Imports System.Management
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Threading
Imports System.Diagnostics
Imports System.Windows.Forms
Imports HgiLibrerias
Imports ConexionDatosHGInet





''' <summary>
''' Clase General de manejo de versiones y seguridad de todas las aplicaciones
''' </summary>
''' <remarks></remarks>
''' 



Public Class Cl_Versiones
	Dim FormaP As Form
	Dim FuncionesBd As Cl_FuncionesBD
	Public Shared Forma As frmClave
	Public Shared OpcionesVersion(1) As OpcionesHgi
	Public Shared Frm1 As Object
	Public Shared TiempoInactivo1 As Integer = 0
	Public Shared RutaBD As String
	Public Shared trdAuditoria As Thread
	''' <summary>
	''' Estructura para guardar la información de cada opcion de cada programa
	''' </summary>
	''' <remarks></remarks>
	Public Structure OpcionesHgi
		Dim idOpcion As String
		Dim Aplicacion As Integer
		Dim nOpcion As String

		''' <summary>
		''' Nombre del control
		''' </summary>
		''' <remarks></remarks>
		Dim nControl As String

		''' <summary>
		''' Menu padre del control
		''' </summary>
		''' <remarks></remarks>
		Dim nMenu As String

		''' <summary>
		''' Edicion del control
		''' </summary>
		''' <remarks></remarks>
		Dim nEdicion As Integer

		''' <summary>
		''' Descripción de la Opcion
		''' </summary>
		''' <remarks></remarks>
		Dim ndescripcion As String

		''' <summary>
		''' Opcion padre
		''' </summary>
		''' <remarks></remarks>
		Dim OpcionPadre As String


		''' <summary>
		''' Id de la imagen que se mostrara en el arbol de opciones
		''' </summary>
		''' <remarks></remarks>
		Dim IdImagen As Integer
		Dim HabAuditoria As Byte

		''' <summary>
		''' Url de redirección para app web
		''' </summary>
		Dim Url As String

		''' <summary>
		''' Clase para opción de menú en app web
		''' </summary>
		Dim CssClass As String
	End Structure

	''' <summary>
	''' Accion que se ejecuta en los formularios
	''' </summary>
	''' <remarks></remarks>
	Public Enum AccionFrm
		Nuevo
		Editar
		Eliminar
		Consultar
		Cancelar
		Anular
		Imprimir
		Gestion
	End Enum

	''' <summary>
	''' Controles Hgi para activar seguridad
	''' </summary>
	''' <remarks></remarks>
	Public Structure ControlesHgi
		Dim pcontrol As Control
		Dim popcion As AccionFrm
		Dim pOculta As Boolean
	End Structure

	''' <summary>
	''' Información general del sistema
	''' </summary>
	''' <remarks></remarks>
	Public Structure InformacionSistema
		Dim Nservidor As String
		Dim VersionSql As String
		Dim EdicionSql As String
		Dim Nmaquina As String
		Dim TamanototalDD As String
		Dim TamanoLibreDD As String
		Dim TamanoDisponible As String
		Dim MemoriaFisicaTotal As String
		Dim MemoriaFisicaDisponible As String
		Dim SistemaOperativo As String
		Dim NombreBD As String
		Dim TamanoBD As String
		Dim TmaximoBD As String
		Dim NroRegistros As String
		Dim TamanoAuditoria As String
		Dim NroRegistrosAuditoria As String
		Dim NombreProcesador As String
	End Structure


	''' <summary>
	''' Id de la aplicación
	''' </summary>
	''' <param name="Aplicaion">Nombre Aplicación</param>
	''' <returns>Id aplicación</returns>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Function IdAplicacion(ByVal Aplicaion As String)
		Dim idapli As String = ""
		Select Case Aplicaion
			Case "HGINET Administrativo"
				idapli = 1
			Case "HGINET Contable"
				idapli = 2
			Case "HGINET Nómina"
				idapli = 3
			Case "HGINET Pos"
				idapli = 4
			Case "HGINET Mantenimiento"
				idapli = 5
			Case "HGINET Ganadero"
				idapli = 6
			Case "HGINET AddIn"
				idapli = 7
		End Select
		Return idapli
	End Function

	''' <summary>
	''' Establece la aplicación
	''' </summary>
	''' <param name="NroApli">Aplicación: 1 Administrativo, 2 Contable, 3 Nómina, 4 Pos</param>
	''' <param name="NroEdicion">Edición: 1 Básica, 2 Estándar, 3 Avanzada, 4 Contador</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub EstablecerAplicacion(ByVal NroApli As Integer, ByVal NroEdicion As Integer)
		Dim NEdicion As String = ""
		'Nro de la Aplicación
		Select Case NroApli
			'Administrativo
			Case 1
				Forma.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIadmin1
				Forma.Icon = Global.FworkHgi.My.Resources.IconoHGINETAdminico
				'Contable
			Case 2
				Forma.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIcont1
				Forma.Icon = Global.FworkHgi.My.Resources.IconoHGINETCont2
				'Nomina
			Case 3
				Forma.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGInomi1
				Forma.Icon = Global.FworkHgi.My.Resources.Resources.IconoHGINETNomi
				'Pos
			Case 4
				Forma.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIpos1
				Forma.Icon = Global.FworkHgi.My.Resources.Resources.IconoHGINETPos
			Case 5
				'Forma.Icon = CType(Global.FworkHgi.My.Resources.Resources.Hgi_Mantenimiento1, System.Drawing.Icon)
			Case Else
		End Select

		'Edición
		Select Case NroEdicion
			Case -1
				NEdicion = "Edición Factura"
			Case 0
				NEdicion = "Edición Express"
			Case 1
				NEdicion = "Edición Básica"
			Case 2
				NEdicion = "Edición Estándar"
			Case 3
				NEdicion = "Edición Avanzada"
			Case 4
				NEdicion = "Edición Contador"
		End Select

		'Variables Generales
		Forma.txtUsuario.Text = Cl_Funciones.UsuarioWindows
		Forma.Text = Cl_VariablesGlobales.NombreAplicacion & " " & NEdicion
		Forma.LblVersion1.Text = Forma.Version
		Forma.LblNombreVersion.Text = NEdicion
		Cl_VariablesGlobales.NombreVersion = NEdicion
	End Sub

	''' <summary>
	''' !!! Color según edición
	''' </summary>
	''' <param name="nedicion">Número de la edición</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ColorSegunEdicion(ByVal nedicion As Integer) As String
		Select Case nedicion
			'Basica
			Case 1
				Return "Black"
				'Standar
			Case 2
				Return "Black"
				'Enterprice
			Case 3
				Return "Black"
			Case Else
				Return "Black"
		End Select
	End Function

	''' <summary>
	''' Códigos de la versión que se cargan según cada versión una versión puede cobijar varias
	''' </summary>
	''' <param name="Edicion">Edición: 1 Basic, 2 Standard, 3 Enterprise</param>
	''' <relation>Negocio</relation>
	''' <returns>Id Aplicación</returns>
	''' <remarks></remarks>
	Public Shared Function OpcionesSegunEdicion(ByVal Edicion As Integer)
		Dim idapli As String = ""
		Select Case Edicion
			 'FACTU
			Case -1
				idapli = "'-1'"
			  'FACTU
			Case 0
				idapli = "'-1','0'"
			' Basic
			Case 1
				idapli = "'-1','0','1'"
				'Standard
			Case 2
				idapli = "'-1','0','1','2'"
				'Enterprise
			Case 3, 4
				idapli = "'-1','0','1','2','3'"

		End Select
		Return idapli
	End Function

	''' <summary>
	''' Opciones según el aplicativo
	''' </summary>
	''' <param name="nidAplicativo">Id aplicación: 1 Administrativo, 2 Contable, 3 Nómina, 4 Pos</param>
	''' <relation>Negocio</relation>
	''' <returns>Estructura</returns>
	''' <remarks></remarks>
	Public Shared Function OpcionesSegunAplicativo(ByVal nidAplicativo As Byte) As OpcionesHgi()
		Dim Opciones As OpcionesHgi = Nothing

		Select Case nidAplicativo

			'Administrativo
			'Primer digito del id de la opcion= 1 
			Case 1
				Return OpcionesHginetAdministrativo()
				'Contable
			Case 2
				Return OpcionesHgiNetContable()
				'Nomina
			Case 3
				Return OpcionesHgiNetNomina()
				'POS
			Case 4
				Return OpcionesHginetPos()

			Case 6
				Return OpcionesHginetGan()

			Case 23
				Return OpcionesHginetAdministrativoHappgi()

			Case 24
				Return OpcionesHgiNetContableHappgi()

			Case 25
				Return OpcionesHgiNetNominaHappgi()

			Case Else

				Return OpcionesHginetAdministrativo()
		End Select

	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Admistrativo
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    CrearOpcion
	''' </see></remarks>
	''' 
	Private Shared Function OpcionesHginetAdministrativo() As OpcionesHgi()

		Dim Opciones As OpcionesHgi = Nothing
		RutaBD = Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql
		'
		'HGI ADMINISTRATIVO
		'
		GeneraOpciones(0, "0", "Opciones", "Opciones", "Ppal", -1, "", "0", 0, 1)
		GeneraOpciones(1, "1", "HGI Administrativo", "HgiNetAdmin", "Ppal", -1, "", "0", 0, 1)
		'
		'Menu principal archivo
		'
		GeneraOpciones(1, "101", "Archivos", "Archivos", "Ppal", -1, "", "1", 0, 1)

		'
		'GRUPO DE MAESTROS
		'
		GeneraOpciones(1, "1011", "Productos y/o Servicios", "AGMaestros", "Ppal", -1, "", "101", 0, 1)
		GeneraOpciones(1, "10111", "Lineas", "ALineas", "Ppal", 0, "Maestra para categorizar los productos", "1011", 1, 1)
		GeneraOpciones(1, "10112", "Grupos", "AGrupos", "Ppal", 1, "Maestra para categorizar los productos", "1011", 1, 1)
		GeneraOpciones(1, "10113", "Clases", "AClases", "Ppal", 0, "Maestra para categorizar los productos", "1011", 1, 1)
		GeneraOpciones(1, "10114", "Tipos", "ATipos", "Ppal", 1, "Maestra para categorizar los productos", "1011", 1, 1)
		GeneraOpciones(1, "10115", "Productos", "AProductos", "Ppal", -1, "Maestro de Productos", "1011", 1, 1)


		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then

			GeneraOpciones(1, "1011501", "Costo", "Costo", "Costo", 1, "Costo", "10115", 2, 0)
			GeneraOpciones(1, "1011502", "Descuento", "Descuento", "Descuento", 1, "Descuento", "10115", 2, 0)
			GeneraOpciones(1, "1011503", "DescuentoMax", "DescuentoMax", "DescuentoMax", 1, "DescuentoMax", "10115", 2, 0)
			GeneraOpciones(1, "1011504", "Margen", "Margen", "Margen", 1, "Margen", "10115", 2, 0)
			GeneraOpciones(1, "1011505", "Ultima Entrada", "Ultima Entrada", "Ultima Entrada", 1, "Ultima Entrada", "10115", 2, 0)
		End If

		GeneraOpciones(1, "10116", "Ensamble", "AEnsamble", "Ppal", 2, "Opción para generar productos ensamblados de otros productos", "1011", 1, 1)
		GeneraOpciones(1, "10117", "Parametro 1 Productos", "AProdParametro1", "Ppal", 1, "Maestro Parametro1 de Productos", "1011", 1, 1)
		GeneraOpciones(1, "101171", "Parametro 2 Productos", "AProdParametro2", "Ppal", 3, "Maestro Parametro2 de Productos", "1011", 1, 1)
		GeneraOpciones(1, "101172", "Parametro 3 Productos", "AProdParametro3", "Ppal", 3, "Maestro Parametro3 de Productos", "1011", 1, 1)
		GeneraOpciones(1, "101173", "Parametro 4 Productos", "AProdParametro4", "Ppal", 3, "Maestro Parametro4 de Productos", "1011", 1, 1)
		GeneraOpciones(1, "101174", "Parametro 5 Productos", "AProdParametro5", "Ppal", 3, "Maestro Parametro5 de Productos", "1011", 1, 1)
		GeneraOpciones(1, "101175", "Parametro 6 Productos", "AProdParametro6", "Ppal", 3, "Maestro Parametro6 de Productos", "1011", 1, 1)
		GeneraOpciones(1, "10118", "Categorias", "ACategorias", "Ppal", 3, "Maestro de Categorias", "1011", 1, 1)
		GeneraOpciones(1, "10119", "Tallas", "ATallas", "Ppal", 3, "Maestro de Tallas", "1011", 1, 1)
		GeneraOpciones(1, "1011901", "Colores", "AColores", "Ppal", 3, "Maestro de Colores", "1011", 1, 1)
		GeneraOpciones(1, "101111", "Característica", "ACaracteristica", "Ppal", 3, "Maestro de Caracteristica", "1011", 1, 1)
		GeneraOpciones(1, "101112", "Lista Chequeo", "ACaracteristicasLinea", "Ppal", 3, "Maestro de Lista de Chequeo", "1011", 1, 1)
		GeneraOpciones(1, "101113", "Estaciones", "AEstaciones", "Ppal", 1, "Maestro de Estaciones", "1011", 1, 1)
		GeneraOpciones(1, "101114", "Establecimientos", "AEstablecimientos", "Ppal", 1, "Maestro de Establecimientos", "1011", 1, 1)
		'
		'GRUPO DE TERCEROS
		'
		GeneraOpciones(1, "1012", "Terceros", "AGTerceros", "Ppal", -1, "", "101", 0, 1)
		GeneraOpciones(1, "10121", "Tipos Tercero", "ATiposTercero", "Ppal", 1, "Maestro de Clasificación de terceros", "1012", 1, 1)
		GeneraOpciones(1, "10122", "Terceros", "ATerceros", "Ppal", -1, "Maestro de Terceros", "1012", 1, 1)


		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then

			GeneraOpciones(1, "1012201", "CupoCredito", "CupoCredito", "CupoCredito", 1, "CupoCredito", "10122", 2, 0)
			GeneraOpciones(1, "1012202", "Descuento", "Descuento", "Descuento", 1, "Descuento", "10122", 2, 0)
			GeneraOpciones(1, "1012203", "Plazo", "Plazo", "Plazo", 1, "Plazo", "10122", 2, 0)
			GeneraOpciones(1, "1012204", "Precios", "Precios", "Precios", 1, "Precios", "10122", 2, 0)
			GeneraOpciones(1, "1012205", "Tipo Tercero", "Tipo Tercero", "Tipo Tercero", 3, "Tipo Tercero", "10122", 2, 0)
			GeneraOpciones(1, "1012206", "Valor Ultima Entrada", "Valor Ultima Entrada", "Valor Ultima Entrada", 3, "Valor Ultima Entrada", "10122", 2, 0)

		End If

		GeneraOpciones(1, "10123", "Vendedores", "AVendedores", "Ppal", 1, "Maestro de Vendedores", "1012", 1, 1)
		GeneraOpciones(1, "10124", "Cargos", "ACargos", "Ppal", 1, "Maestro de Cargos", "1012", 1, 1)
		GeneraOpciones(1, "10125", "Parametro 1 Tercero", "ATerParametro1", "Ppal", 1, "Maestro Parametro1 de Terceros", "1012", 1, 1)
		GeneraOpciones(1, "10126", "Parametro 2 Tercero", "ATerParametro2", "Ppal", 1, "Maestro Parametro2 de Terceros", "1012", 1, 1)
		GeneraOpciones(1, "101261", "Parametro 3 Tercero", "ATerParametro3", "Ppal", 1, "Maestro Parametro3 de Terceros", "1012", 1, 1)
		GeneraOpciones(1, "101262", "Parametro 4 Tercero", "ATerParametro4", "Ppal", 1, "Maestro Parametro4 de Terceros", "1012", 1, 1)
		GeneraOpciones(1, "101263", "Parametro 5 Tercero", "ATerParametro5", "Ppal", 1, "Maestro Parametro5 de Terceros", "1012", 1, 1)
		GeneraOpciones(1, "10127", "Actividades Eco", "AActividadEco", "Ppal", -1, "Maestro de Actividades Económicas", "1012", 1, 1)
		GeneraOpciones(1, "10128", "Categoria Puntos", "ACategoriasPuntos", "Ppal", 3, "Maestro de Categoria Puntos", "1012", 1, 1)
		GeneraOpciones(1, "10129", "Parentesco", "AParentesco", "Ppal", 3, "Maestro de Parentesco", "1012", 1, 1)
		GeneraOpciones(1, "101264", "Comprador", "ACompradores", "Ppal", 3, "Maestro de Compradores", "1012", 1, 1)
		'
		'GRUPO DE LOCALIZACION
		'
		GeneraOpciones(1, "1013", "Localización", "ALocalizacion", "Ppal", -1, "", "101", 0, 1)
		GeneraOpciones(1, "10131", "Bodegas", "ABodegas", "Ppal", 1, "Maestro de Bodegas", "1013", 1, 1)
		GeneraOpciones(1, "101311", "Ubicaciones", "AUbicaciones", "Ppal", 3, "Maestro de Ubicaciones", "1013", 1, 1)
		GeneraOpciones(1, "10132", "Zonas", "AZonas", "Ppal", 1, "Maestro de Zonas", "1013", 1, 1)
		GeneraOpciones(1, "10133", "Ciudades", "ACiudades", "Ppal", -1, "Maestro de Ciudades", "1013", 1, 1)
		GeneraOpciones(1, "10134", "Barrios", "ABarrios", "Ppal", 1, "Maestro de Barrios", "1013", 1, 1)
		GeneraOpciones(1, "10135", "Sectores", "ASectores", "Ppal", 1, "Maestro de Sectores", "1013", 1, 1)
		GeneraOpciones(1, "10136", "Sucursales", "ASucursales", "Ppal", 1, "Maestro de Sucursales", "1013", 1, 1)
		GeneraOpciones(1, "10138", "Centros de Costo", "ACCosto", "Ppal", 1, "Maestro de Centros de Costo", "1013", 1, 1)
		GeneraOpciones(1, "10139", "SubCentros de Costo", "ASubCCosto", "Ppal", 1, "Maestro de SubCentros de Costo", "1013", 1, 1)
		GeneraOpciones(1, "101391", "Parametro1 documentos", "ADocParametro1", "Ppal", 3, "Maestro de parametro1", "1013", 1, 1)
		'
		'IMPUESTOS Y UNIDADES
		'
		GeneraOpciones(1, "1014", "Impuestos y Unidades", "AGImpuestos", "Ppal", -1, "", "101", 0, 1)
		GeneraOpciones(1, "10141", "Tarifas de Iva", "ATarifasIva", "Ppal", -1, "Tarifas de Clasificación de Iva", "1014", 1, 1)
		GeneraOpciones(1, "10142", "Tabla de Retención en la Fte", "AReteFte", "Ppal", -1, "Maestro de Retención en la Fte", "1014", 1, 1)
		GeneraOpciones(1, "10143", "Formas de Pago", "AFormaPago", "Ppal", -1, "Maestro Formas de Pago", "1014", 1, 1)
		GeneraOpciones(1, "10144", "Conceptos Pago", "AConceptosPago", "Ppal", 1, "Maesto de Conceptos de Pago", "1014", 1, 1)
		GeneraOpciones(1, "10145", "Monedas", "AMonedas", "Ppal", -1, "Maestro de Monedas", "1014", 1, 1)
		GeneraOpciones(1, "10146", "Cambio Monedas", "ACambioMonedas", "Ppal", -1, "Cambio y homologación de Monedas", "1014", 1, 1)
		GeneraOpciones(1, "10147", "Unidades", "AUnidades", "Ppal", -1, "Maestro de Unidades para Clasificación de Productos", "1014", 1, 1)
		GeneraOpciones(1, "10148", "Entidades Financieras", "AEntidadesFin", "Ppal", 1, "Maestro de Entidades Financieras", "1014", 1, 1)
		GeneraOpciones(1, "10149", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "1014", 1, 1)
		GeneraOpciones(1, "101491", "Tarifas de Impuesto", "AImpuesto1", "Ppal", -1, "Tarifas de Impuestos al Consumo", "1014", 1, 1)
		GeneraOpciones(1, "101492", "Transportadores", "ATransportadores", "Ppal", 3, "Transportadores", "1014", 1, 1)
		GeneraOpciones(1, "101493", "Tarifas Cree", "ATarifasCree", "Ppal", 1, "Tarifas del Cree", "1014", 1, 1)
		'
		'Configuración
		'
		GeneraOpciones(1, "1015", "Configuración", "AGConfiguracion", "Ppal", -1, "", "101", 0, 1)
		GeneraOpciones(1, "10151", "Empresas", "AEmpresas", "Ppal", -1, "Maestro de Empresas", "1015", 1, 1)
		GeneraOpciones(1, "10152", "Calendario", "ACalendario", "Ppal", -1, "Calendario del Sistema", "1015", 1, 1)
		GeneraOpciones(1, "10153", "Transacciones", "ATransacciones", "Ppal", -1, "Maestro de Transacciones", "1015", 1, 1)
		GeneraOpciones(1, "10154", "Tipos Cartera", "ATiposCartera", "Ppal", 1, "Maestro de Tipos de Cartera", "1015", 3, 1)
		'
		'Movimiento
		'
		GeneraOpciones(1, "102", "Movimiento", "Movimientos", "Ppal", -1, "", "1", 0, 1)
		GeneraOpciones(1, "1021", "Movimiento", "Movimientos", "Ppal", -1, "", "102", 0, 1)
		GeneraOpciones(1, "10211", "Documentos", "MDocumentos", "Ppal", -1, "Movimiento de Documentos", "1021", 1, 1)
		GeneraOpciones(1, "102111", "Trasladar", "BtnTrasladar", "Trasladar", 3, "Traslado de Documentos", "10211", 1, 0)
		GeneraOpciones(1, "102112", "Recibir", "BtnRecibir", "Recibir", 3, "Recibir el Documento", "10211", 1, 0)
		GeneraOpciones(1, "102113", "Terminar", "BtnTerminar", "Terminar", 3, "Indica que terminó el proceso", "10211", 1, 0)
		GeneraOpciones(1, "102114", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "10211", 1, 0)
		GeneraOpciones(1, "102115", "Imprimir Lote", "CmdImprimirLote", "Imprimir Lote", 2, "Imprime un rango de documentos", "10211", 1, 0)
		GeneraOpciones(1, "102116", "Gestion", "CmdGestion", "Gestion", 2, "Permite gestionar pedidos", "10211", 1, 0)
		GeneraOpciones(1, "102117", "DetalleProduccion", "DetProduccion", "DetalleProduccion", 2, "Detalle Produccion", "10211", 1, 0)
		GeneraOpciones(1, "102118", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "10211", 1, 0)
		GeneraOpciones(1, "10212", "Pagos", "MPagos", "Ppal", 1, "Pago de Documentos", "1021", 1, 1)
		GeneraOpciones(1, "10213", "Causaciones", "MCausaciones", "Ppal", 1, "Causaciones", "1021", 1, 1)
		GeneraOpciones(1, "10214", "Consulta Producto", "MconsultaProducto", "Ppal", 3, "Consulta de productos", "1021", 1, 1)
		GeneraOpciones(1, "10215", "Produccion", "MProduccion", "Ppal", 3, "Liquidación de Costos", "1021", 1, 1)
		GeneraOpciones(1, "1022", "Herramientas", "MHerramientas", "Ppal", 1, "Movimiento de Documentos", "102", 0, 1)
		GeneraOpciones(1, "10221", "Opciones - Toma Física", "MTomaFisicaOpciones", "Ppal", 1, "Opciones Toma Física de Inventario", "1022", 1, 1)
		GeneraOpciones(1, "102211", "Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "10221", 1, 1)
		GeneraOpciones(1, "102212", "Toma Física por fecha", "MTomaFisicaFecha", "Ppal", 3, "Toma Física de Inventario por fecha", "10221", 1, 1)
		GeneraOpciones(1, "10221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "1022", 1, 1)
		GeneraOpciones(1, "10222", "Valor Neto Realizable", "MValorNetoR", "Ppal", 1, "Valor Neto Realizable", "1022", 1, 0)
		GeneraOpciones(1, "10223", "Presupuesto Ventas", "MPresupuesto", "Ppal", 3, "Presupuesto de ventas", "1022", 1, 1)
		GeneraOpciones(1, "10224", "Deterioro de Cartera", "MDeterioroCartera", "Ppal", 3, "Genera el deterioro de la Cartera", "1022", 1, 0)
		GeneraOpciones(1, "10225", "Cambia Dato", "MUbicacionLote", "Ppal", 3, "Cambia Dato", "1022", 1, 0)
		GeneraOpciones(1, "10226", "Presupuesto Contable", "MPresupuestoCon", "Ppal", 3, "Presupuesto Contable", "1022", 1, 0)
		GeneraOpciones(1, "1023", "Facturación Electrónica", "FacturaE", "Ppal", -1, "", "1", 0, 1)
		GeneraOpciones(1, "10231", "FacturaE", "FGFacturaE", "Ppal", -1, "FacturaE", "1023", 0, 1)
		GeneraOpciones(1, "102311", "Facturador", "MFacturaE", "Ppal", -1, "Facturación Electrónica", "10231", 1, 1)
		GeneraOpciones(1, "102313", "Pagos Electronicos", "MFacturaEPagos", "Ppal", 1, "Pagos", "10231", 1, 1)
		GeneraOpciones(1, "10232", "Adquiriente", "FGRecepcion", "Ppal", -1, "Recepción", "1023", 0, 1)
		GeneraOpciones(1, "102321", "Recepción", "MAutorizaRecepcion", "Ppal", 1, "Adquiriente", "10232", 1, 1)
		GeneraOpciones(1, "102322", "Gestión", "MAdquiriente", "Ppal", 1, "Adquiriente", "10232", 1, 1)

		'
		'WMS
		'
		GeneraOpciones(1, "102A", "WMS", "WMS", "Ppal", 3, "", "1", 0, 1)
		GeneraOpciones(1, "102A1", "Autorizar", "Autorizar", "Ppal", 3, "", "102A", 0, 1)
		GeneraOpciones(1, "102A11", "Gestionar Documento", "WGestionDoc", "Ppal", 3, "Gestionar Documentos", "102A1", 0, 1)
		GeneraOpciones(1, "102A2", "Recepción", "Recepción", "Ppal", 3, "", "102A", 0, 1)
		GeneraOpciones(1, "102A21", "Orden De Compra", "WOrdenCompra", "Ppal", 3, "Orden De Compra", "102A2", 0, 1)
		GeneraOpciones(1, "102A22", "Ubicar", "WRececpcion", "Ppal", 3, "Crea el documento de compra", "102A2", 0, 1)
		GeneraOpciones(1, "102A3", "Alistamiento", "WGDespacho", "Ppal", 3, "Alistamiento de pedidos", "102A", 0, 1)
		GeneraOpciones(1, "102A31", "Pedidos", "WPedidos", "Ppal", 3, "Pedidos para picking", "102A3", 0, 1)
		GeneraOpciones(1, "102A32", "Picking", "WPicking", "Ppal", 3, "Proceso de picking", "102A3", 0, 1)
		'
		'PROCESOS
		'
		GeneraOpciones(1, "103", "Procesos", "Procesos", "Ppal", 1, "", "1", 0, 0)
		GeneraOpciones(1, "1031", "Generales", "Generales", "Ppal", 1, "Generales", "103", 0, 0)
		GeneraOpciones(1, "10311", "Inventario", "PInventario", "Ppal", 1, "Generación de Inventario", "1031", 1, 0)
		GeneraOpciones(1, "103111", "Inventario con saldo inicial", "PSaldoInicialInv", "Ppal", 1, "Generación de Inventario con saldo inicail", "1031", 1, 0)
		GeneraOpciones(1, "10312", "Cartera", "PCartera", "Ppal", 1, "Generación de Cartera", "1031", 1, 0)
		GeneraOpciones(1, "10313", "Pedidos", "PPedidos", "Ppal", 1, "Pedidos", "1031", 1, 0)
		GeneraOpciones(1, "10314", "Puntos", "PPuntos", "Ppal", 3, "Puntos", "1031", 1, 0)
		'
		'INFORMES
		'
		GeneraOpciones(1, "104", "Informes", "Informes", "Ppal", -1, "Informes", "1", 0, 0)
		'
		'Informes mAESTROS
		'
		GeneraOpciones(1, "1040", "Informes Maestros", "IGMaestros", "Ppal", -1, "", "104", 0, 0)
		GeneraOpciones(1, "10401", "Maestros", "IMaestros", "Ppal", -1, "Informes de Maestros", "1040", 1, 0)
		GeneraOpciones(1, "104011", "Productos", "IProductos", "Ppal", -1, "Productos", "10401", 1, 0)
		GeneraOpciones(1, "104012", "Terceros", "ITerceros", "Ppal", -1, "Terceros", "10401", 1, 0)
		GeneraOpciones(1, "104013", "Dependencias", "IDependencias", "Ppal", 1, "Dependencias", "10401", 1, 0)
		GeneraOpciones(1, "104014", "Inmuebles", "IInmuebles", "Ppal", 1, "Inmuebles", "10401", 1, 0)
		GeneraOpciones(1, "104015", "Precios Tercero", "IPreciosTercero", "Ppal", 1, "Precios Por Tercero", "10401", 1, 0)
		GeneraOpciones(1, "104016", "Referencias", "IReferencias", "Ppal", 2, "Referencias", "10401", 1, 0)
		GeneraOpciones(1, "104017", "Contacto Tercero", "IContactoTercero", "Ppal", 3, "Contacto Tercero", "10401", 1, 0)
		GeneraOpciones(1, "104018", "Terceros Sin Movimiento", "ITerceroSinMov", "Ppal", 3, "Terceros Sin Movimiento", "10401", 1, 0)

		'
		'Informes de Movimientos

		GeneraOpciones(1, "1041", "Informes Movimiento", "IGMovimiento", "Ppal", -1, "", "104", 0, 0)
		GeneraOpciones(1, "10411", "Documentos", "IDocumentos", "Ppal", -1, "Informes de Documentos", "1041", 1, 0)
		GeneraOpciones(1, "104111", "Documentos", "IDocumentos", "Ppal", -1, "Documentos", "10411", 1, 0)
		GeneraOpciones(1, "104112", "DocumentosT", "IDocumentosT", "Ppal", 1, "DocumentosT", "10411", 1, 0)
		GeneraOpciones(1, "104113", "Detalle", "IDetalle", "Ppal", -1, "Detalle", "10411", 1, 0)
		GeneraOpciones(1, "104114", "DetalleT", "IDetalleT", "Ppal", 1, "DetalleT", "10411", 1, 0)
		GeneraOpciones(1, "104115", "Comparativo", "IComparativo", "Ppal", 1, "Comparativo", "10411", 1, 0)
		GeneraOpciones(1, "104115A", "Comparativo Cantidad", "IComparativo", "Ppal", 1, "Comparativo Cantidad", "10411", 1, 0)
		GeneraOpciones(1, "104116", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "10411", 1, 0)
		GeneraOpciones(1, "104117", "Comprobante Informe Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Informe Diario", "10411", 1, 0)
		GeneraOpciones(1, "104118", "Comprobante Informe Diario-T", "IComprobanteDiario-T", "Ppal", 1, "Comprobante Informe Diario", "10411", 1, 0)
		GeneraOpciones(1, "104119", "Cuadre", "ICuadre", "Ppal", 1, "Cuadre", "10411", 1, 0)
		GeneraOpciones(1, "1041191", "Documentos-Pago", "IDocumentos-Pago", "Ppal", 1, "Documentos-Pago", "10411", 1, 0)
		GeneraOpciones(1, "1041192", "Documentos-Detalle", "IDocumentos-Detalle", "Ppal", 1, "Documentos-Detalle", "10411", 1, 0)
		GeneraOpciones(1, "1041193", "Horas", "IHoras", "Ppal", 1, "Documentos Por Hora", "10411", 1, 0)
		GeneraOpciones(1, "1041194", "Cierre Diario", "ICierreDiario", "Ppal", 1, "Cierre Diario", "10411", 1, 0)
		GeneraOpciones(1, "1041195", "Documentos Activos", "IDocumentosActivos", "Ppal", 1, "Documentos Activos", "10411", 1, 0)
		GeneraOpciones(1, "1041196", "Admon Turno", "IAdmonTurno", "Ppal", 1, "Administracion de Turnos", "10411", 1, 0)
		GeneraOpciones(1, "1041197", "Puntos Colombia", "IDocumentos", "Ppal", 1, "Puntos Colombia", "10411", 1, 0)
		'GeneraOpciones(1, "1041198", "Factura Electronica", "IDocumentos", "Ppal", 1, "Factura Electronica", "10411", 1, 0)
		GeneraOpciones(1, "1041199", "Compras Electronicas", "IDocumentos", "Ppal", 1, "Compras Electronicas", "10411", 1, 0)
		GeneraOpciones(1, "10411A", "Formas De Pago", "IDocumentos", "Ppal", 1, "Formas De Pago", "10411", 1, 0)
		GeneraOpciones(1, "10412", "Cartera", "ICartera", "Ppal", 1, "Informes de Cartera", "1041", 1, 0)
		GeneraOpciones(1, "104121", "Cartera x Edades", "ICarteraxEdades", "Ppal", 1, "Cartera x Edades", "10412", 1, 0)
		GeneraOpciones(1, "104122", "Cartera x Tipo", "ICarteraxTipo", "Ppal", 1, "Cartera x Tipo", "10412", 1, 0)
		GeneraOpciones(1, "104123", "Extracto", "IExtracto", "Ppal", 1, "Extracto", "10412", 1, 0)
		GeneraOpciones(1, "104124", "Pagos", "IPagos", "Ppal", 1, "Pagos", "10412", 1, 0)
		GeneraOpciones(1, "104125", "PagosDet", "IPagosDet", "Ppal", 1, "PagosDet", "10412", 1, 0)
		GeneraOpciones(1, "104126", "Pagos Combinados", "IPagosCombinados", "Ppal", 1, "Pagos Combinados", "10412", 1, 0)
		GeneraOpciones(1, "104127", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento", "10412", 1, 0)
		GeneraOpciones(1, "104128", "Acta Reembolso", "IActaReembolso", "Ppal", 1, "Acta Reembolso", "10412", 1, 0)
		GeneraOpciones(1, "104129", "Pago Documento", "IPagoDocumento", "Ppal", 1, "Pago Documento", "10412", 1, 0)
		'
		'Informes Inventarios
		'
		GeneraOpciones(1, "10413", "Inventarios", "IInventarios", "Ppal", 1, "Informes de Inventarios", "1041", 1, 0)
		GeneraOpciones(1, "104131", "Kardex", "IKardex", "Ppal", 1, "Kardex", "10413", 1, 0)
		GeneraOpciones(1, "104132", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "10413", 1, 0)
		GeneraOpciones(1, "104133", "Máximos y Mínimos", "IMaximosyMinimos", "Ppal", 2, "Máximos y Mínimos", "10413", 1, 0)
		GeneraOpciones(1, "104134", "Diferencias en Físico", "IDiferenciasenFisico", "Ppal", 1, "Diferencias en Físico", "10413", 1, 0)
		GeneraOpciones(1, "104135", "Rotación de Inventarios", "IRotaciondeInventarios", "Ppal", 1, "Rotación de Inventarios", "10413", 1, 0)
		GeneraOpciones(1, "104136", "Productos Sin Movimiento", "IProductosSinMovimiento", "Ppal", 1, "Productos Sin Movimiento", "10413", 1, 0)
		GeneraOpciones(1, "104137", "Ensamble", "IEnsamble", "Ppal", 2, "Ensamble", "10413", 1, 0)
		GeneraOpciones(1, "104138", "Saldos Vs Pedidos", "ISaldosVsPedidos", "Ppal", 1, "Saldos Vs Pedidos", "10413", 1, 0)
		GeneraOpciones(1, "104139", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento de Productos", "10413", 1, 0)
		GeneraOpciones(1, "1041391", "Ultimo Costo", "IUltimoCosto", "Ppal", 1, "Ultimo Costo", "10413", 1, 0)
		GeneraOpciones(1, "1041392", "Diferencias en Físico Por Fecha", "IDiferenciasenFisicoFecha", "Ppal", 3, "Diferencias en Físico Por Fecha", "10413", 1, 0)
		GeneraOpciones(1, "10414", "Pedidos", "IPedidos", "Ppal", 1, "Informes de Pedidos", "1041", 1, 0)
		GeneraOpciones(1, "104141", "Pendientes", "IPendientes", "Ppal", 1, "Pendientes", "10414", 1, 0)
		GeneraOpciones(1, "10415", "Tesoreria", "ITesoreria", "Ppal", 1, "Informes de Tesorería", "1041", 1, 0)
		GeneraOpciones(1, "104151", "Bancos", "IBancos", "Ppal", 1, "Bancos", "10415", 1, 0)
		GeneraOpciones(1, "104152", "Pagos Banco", "IPagosBanco", "Ppal", 1, "Pagos Banco", "10415", 1, 0)
		GeneraOpciones(1, "10416", "Produccion", "IProduccion", "Ppal", 3, "Informes de Producción", "1041", 1, 0)
		GeneraOpciones(1, "104161", "Explosion de Materiales", "IExplosionMateriales", "Ppal", 1, "Explosión de Materiales", "10416", 1, 0)
		GeneraOpciones(1, "104162", "Produccion vs Ensamble", "IProduccionvsEnsamble", "Ppal", 1, "Produccion vs Ensamble", "10416", 1, 0)
		GeneraOpciones(1, "10417", "Reporte Documentos", "IReporteDocumento", "Ppal", 3, "Reporte Documentos", "1041", 1, 0)
		'
		'Informes de Gestion
		'
		GeneraOpciones(1, "1042", "Informes Gestion", "IGGestion", "Ppal", 1, "Informes de Gestión", "104", 0, 0)
		GeneraOpciones(1, "10421", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "1042", 1, 0)
		GeneraOpciones(1, "104211", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "10421", 1, 0)
		GeneraOpciones(1, "104212", "Comisiones FP", "IComisiones", "Ppal", 2, "Comisiones Forma de Pago", "10421", 1, 0)
		GeneraOpciones(1, "104213", "Recaudo", "IComisiones", "Ppal", 2, "Comisiones por Recaudo", "10421", 1, 0)
		GeneraOpciones(1, "10422", "Costos", "ICostos", "Ppal", 1, "Informes de Costos", "1042", 1, 0)
		GeneraOpciones(1, "104221", "Utilidad Operativa", "IUtilidadOperativa", "Ppal", 1, "Utilidad Operativa", "10422", 1, 0)
		GeneraOpciones(1, "10423", "Informe Presupuestos", "IPresupuesto", "Ppal", 3, "Informe Presupuestos", "1042", 1, 0)
		'
		'Informes de crm
		'
		GeneraOpciones(1, "1043", "Informes CRM", "IGCrm", "Ppal", 3, "", "104", 0, 0)
		GeneraOpciones(1, "10431", "Informes CRM", "ICRM", "Ppal", 3, "Informes CRM", "1043", 1, 0)
		GeneraOpciones(1, "104311", "Agenda", "IAgenda", "Ppal", 3, "Agenda", "10431", 1, 0)
		GeneraOpciones(1, "104312", "Casos", "ICasos", "Ppal", 3, "Casos", "10431", 1, 0)
		GeneraOpciones(1, "104313", "Oportunidades", "IOportunidades", "Ppal", 3, "Oportunidades", "10431", 1, 0)
		GeneraOpciones(1, "104314", "Contratos", "IContratos", "Ppal", 3, "Contratos", "10431", 1, 0)
		GeneraOpciones(1, "104315", "Gestion Op", "GOp", "Ppal", 3, "Gestion Oportunidades", "10431", 1, 0)
		GeneraOpciones(1, "104316", "Casos validacion", "GOp", "Ppal", 3, "Casos validacion", "10431", 1, 0)
		GeneraOpciones(1, "104317", "Cumplimiento Fechas", "GOp", "Ppal", 3, "Cumplimiento Fechas", "10431", 1, 0)
		GeneraOpciones(1, "104318", "Tiempos", "GOp", "Ppal", 3, "Tiempos", "10431", 1, 0)
		GeneraOpciones(1, "10432", "Informes Telefonía", "ITelefonia", "Ppal", 3, "Informes Telefonia", "1043", 1, 0)
		GeneraOpciones(1, "104321", "Llamadas", "ITLlamadas", "Ppal", 3, "Llamadas", "10432", 1, 0)
		GeneraOpciones(1, "104322", "Servicio", "ITServicio", "Ppal", 3, "Servicio", "10432", 1, 0)
		GeneraOpciones(1, "10433", "Informes Mensajería", "IMensajeria", "Ppal", 3, "Informes Mensajería", "1043", 1, 0)
		GeneraOpciones(1, "104331", "Correos Bloqueados", "IMCorreosBloquedados", "Ppal", 3, "Correos Bloqueados", "10433", 1, 0)
		GeneraOpciones(1, "104332", "Correos Enviados", "IMCorreosEnviados", "Ppal", 3, "Correos Enviados", "10433", 1, 0)
		'
		'Informes de ph
		'
		GeneraOpciones(1, "1044", "Informes PH", "IGPH", "Ppal", 3, "", "104", 0, 0)

		GeneraOpciones(1, "10441", "Informes PH", "IPH", "Ppal", 3, "Informes PH", "1044", 1, 0)
		GeneraOpciones(1, "104411", "Inmuebles", "IInmuebles", "Ppal", 3, "Inmuebles", "10441", 1, 0)
		GeneraOpciones(1, "104412", "Novedades", "INovedades", "Ppal", 3, "Novedades", "10441", 1, 0)
		GeneraOpciones(1, "104413", "Facturacion", "IPhFacturacion", "Ppal", 3, "Parametros de Facturación", "10441", 1, 0)
		GeneraOpciones(1, "104414", "Facturacion Local", "IPhFacturacionLocal", "Ppal", 3, "Parametros de Facturación por local", "10441", 1, 0)
		GeneraOpciones(1, "104415", "Asambleas", "IPhAsambleas", "Ppal", 3, "Informe de Asambleas", "10441", 1, 0)
		GeneraOpciones(1, "104416", "Votaciones", "IPhVotaciones", "Ppal", 3, "Informe de Votaciones", "10441", 1, 0)
		' Informes Generales

		GeneraOpciones(1, "1045", "Informes Generales", "IGGenerales", "Ppal", 1, "", "104", 0, 0)
		GeneraOpciones(1, "10451", "Generales", "IGenerales", "Ppal", 1, "Informes Generales", "1045", 1, 0)
		GeneraOpciones(1, "104511", "Parametrizacion Contable", "IParametrizacionContable", "Ppal", 1, "Parametrizacion Contable", "10451", 1, 0)
		' Informes Formatos

		GeneraOpciones(1, "1046", "Informes Formatos", "IGFormatos", "Ppal", 1, "", "104", 0, 0)
		GeneraOpciones(1, "10461", "Formatos", "IFormatos", "Ppal", 3, "Informes de Formatos", "1046", 1, 0)
		' Informes Seguridad

		GeneraOpciones(1, "1049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "104", 0, 0)
		GeneraOpciones(1, "10491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "1049", 1, 0)
		GeneraOpciones(1, "104911", "Usuarios", "IUsuarios", "Ppal", 3, "Informe de Usuarios", "10491", 1, 0)
		GeneraOpciones(1, "104912", "Perfiles", "IPerfiles", "Ppal", 3, "Informe de Perfiles", "10491", 1, 0)
		GeneraOpciones(1, "104913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "10491", 1, 0)
		GeneraOpciones(1, "104914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "10491", 1, 0)
		GeneraOpciones(1, "104915", "Permisos Extras Perfil", "IPExPerfil", "Ppal", 3, "Informe de Permisos de Extras X Perfil", "10491", 1, 0)
		GeneraOpciones(1, "104916", "Permisos Extras Usuario", "IPExUsuario", "Ppal", 3, "Informe de Permisos de Extras X Usuario", "10491", 1, 0)
		GeneraOpciones(1, "104919", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "10491", 1, 0)
		'
		'Herramientas
		'
		GeneraOpciones(1, "105", "Herramientas", "Herramientas", "Ppal", -1, "", "1", 0, 1)
		GeneraOpciones(1, "1051", "Usuarios", "HGUsuarios", "Ppal", -1, "", "105", 0, 1)
		GeneraOpciones(1, "10511", "Usuarios", "HUsuarios", "Ppal", -1, "Maestro de Usuarios", "1051", 1, 1)
		GeneraOpciones(1, "10512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", -1, "Permisos X Usuario", "1051", 1, 1)
		GeneraOpciones(1, "10513", "Cambio Clave", "HCambioClave", "Ppal", -1, "Cambio de Clave del Usuario Actual", "1051", 1, 0)
		GeneraOpciones(1, "1052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "105", 0, 1)
		GeneraOpciones(1, "10521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "1052", 1, 1)
		GeneraOpciones(1, "10522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "1052", 1, 1)
		GeneraOpciones(1, "10523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "1052", 1, 1)
		GeneraOpciones(1, "10524", "Cambio Periodo", "HCambioPeriodo", "Ppal", 1, "Cambio Periodo x Perfil", "1052", 1, 0)
		GeneraOpciones(1, "1053", "Administracion", "HGAdministracion", "Ppal", -1, "Administracion", "105", 0, 1)
		GeneraOpciones(1, "10531", "Abrir Periodo", "HuCerrado", "Ppal", -1, "Abrir Periodo Actual", "1053", 1, 0)
		GeneraOpciones(1, "10532", "Parámetros", "HuParametros", "Ppal", -1, "Parámetros Generales del Sistema", "1053", 1, 0)
		GeneraOpciones(1, "10533", "Parametros Año", "HuParametrosAno", "Ppal", -1, "Parámetros x Año", "1053", 1, 1)
		GeneraOpciones(1, "10534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "1053", 1, 1)
		GeneraOpciones(1, "10535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "1053", 1, 0)
		GeneraOpciones(1, "10536", "Cambio Clave Compañía", "HACAMBIOCC", "Ppal", 1, "Cambio de clave compañias", "1053", 1, 0)
		GeneraOpciones(1, "10537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "1053", 1, 0)
		GeneraOpciones(1, "10538", "Copias de Seguridad", "HaCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "1053", 1, 0)
		GeneraOpciones(1, "10539", "Parámetros Cia", "HuParametrosCia", "Ppal", -1, "Parámetros Generales de la Compañia", "1053", 1, 0)
		GeneraOpciones(1, "105391", "Parámetros Cron", "HuParametrosCron", "Ppal", 2, "Parámetros Generales de HgiNet Cron", "1053", 1, 0)
		' Interfaz

		GeneraOpciones(1, "1054", "Interfaz", "HGInterfaz", "Ppal", -1, "", "105", 0, 0)
		GeneraOpciones(1, "10541", "Contabilidad", "HIContabilidad", "Ppal", -1, "Generar Información a la Contabilidad", "1054", 1, 0)
		GeneraOpciones(1, "10542", "Movimiento", "HIMovimiento", "Ppal", -1, "Exportar Movimiento", "1054", 1, 0)
		GeneraOpciones(1, "10543", "Archivos", "HInterfaz", "Ppal", -1, "Interfaz de archivos", "1054", 1, 0)
		'
		'Utilitarios
		'
		GeneraOpciones(1, "106", "Utilitarios", "Utilitarios", "Ppal", 1, "", "1", 0, 1)
		GeneraOpciones(1, "1061", "Conciliación Bancaria", "UGConciliacion", "Ppal", 2, "Conciliación Bancaria", "106", 0, 1)
		GeneraOpciones(1, "10611", "Extractos", "UCBExtracto", "Ppal", 2, "Extractos Bancarios", "1061", 1, 1)
		GeneraOpciones(1, "10612", "Conciliación", "UCBConciliacion", "Ppal", 2, "Conciliación Bancaria", "1061", 1, 0)
		GeneraOpciones(1, "1062", "Tesorería", "UGTesoreria", "Ppal", 1, "Tesorería", "106", 0, 1)
		GeneraOpciones(1, "10621", "Dispersión de Fondos", "UTPagos", "Ppal", 3, "Pago Electrónicos", "1062", 1, 0)
		GeneraOpciones(1, "10622", "Recaudo Empresarial", "URecaudoEmpresarial", "Ppal", 3, "Recaudo Empresarial", "1062", 1, 0)
		GeneraOpciones(1, "10623", "Programación Pagos", "UProgramacionPagos", "Ppal", 3, "Programación de Pagos a Proveedores", "1062", 1, 1)
		GeneraOpciones(1, "1063", "Utilidades", "UGUTilidades", "Ppal", 1, "Utilidades", "106", 0, 1)
		GeneraOpciones(1, "10631", "Generales", "UUGenerales", "Ppal", 1, "Utilidades Generales", "1063", 1, 0)
		'procesos o consultas dentro de las utilidades
		GeneraOpciones(1, "106311", "Inventario Periodos", "UInventarioPeriodos", "", 1, "Inventario Periodos", "10631", 1, 0)
		GeneraOpciones(1, "106312", "Cartera Periodos", "UCarteraPeriodos", "", 1, "Cartera Periodos", "10631", 1, 0)
		GeneraOpciones(1, "106313", "Pedidos Periodos", "UPedidosPeriodos", "Ppal", 1, "Pedidos Periodos", "10631", 1, 0)
		GeneraOpciones(1, "106314", "Bodega Detalle", "UBodegaDetalle", "Ppal", 1, "Bodega Detalle", "10631", 1, 0)
		GeneraOpciones(1, "106315", "Crea Presentacion", "UCreaPresentacion", "Ppal", 1, "Crea Presentacion", "10631", 1, 0)
		GeneraOpciones(1, "106316", "QuitarDV", "UQuitarDV", "Ppal", 1, "Cartera Periodos", "10631", 1, 0)
		GeneraOpciones(1, "106317", "Guardar Periodos", "UGuardarPeriodos", "Ppal", 1, "Guardar Periodos", "10631", 1, 0)
		GeneraOpciones(1, "106318", "Abrir Periodos", "UAbrirPeriodos", "Ppal", 1, "Abrir Periodos", "10631", 1, 0)
		GeneraOpciones(1, "106319", "RecalculaDV", "URecalculaDV", "Ppal", 1, "RecalculaDV", "10631", 1, 0)
		GeneraOpciones(1, "1063110", "Quita Espacios", "UQuitaEspacios", "Ppal", 1, "Quita Espacios", "10631", 1, 0)
		GeneraOpciones(1, "1063111", "Crea Lotes", "UCreaLotes", "Ppal", 1, "Crea Lotes", "10631", 1, 0)
		GeneraOpciones(1, "1063112", "Abrir Cajon", "UAbrirCajon", "Ppal", 1, "AbrirCajon", "10631", 1, 0)
		GeneraOpciones(1, "1063113", "Crea Dependencias", "UCreaDependencias", "Ppal", 1, "CreaDependencias", "10631", 1, 0)
		GeneraOpciones(1, "1063114", "Quita Espacios Bodega", "UQuitaEspaciosBodega", "Ppal", 1, "Quita Espacios Bodega", "10631", 1, 0)
		GeneraOpciones(1, "1063115", "Eliminar Documentos Factura E", "UEliminarDocumentosFacturaE", "Ppal", 1, "Eliminar Documentos Factura E", "10631", 1, 0)
		GeneraOpciones(1, "1063116", "Exportar Saldos Iniciales Inventarios", "UExportarSaldosII", "Ppal", 1, "Exportar Saldos Iniciales Inventarios", "10631", 1, 0)
		GeneraOpciones(1, "1063117", "Exportar Saldos Iniciales CXC", "UExportarSaldosICXC", "Ppal", 1, "Exportar Saldos Iniciales CXC", "10631", 1, 0)
		GeneraOpciones(1, "1063118", "Exportar Saldos Iniciales CxP", "UExportarSaldosICxP", "Ppal", 1, "Exportar Saldos Iniciales CxP", "10631", 1, 0)
		GeneraOpciones(1, "1063119", "Elimina historico de Movimiento", "UEliminaHistoricoM", "Ppal", 1, "Elimina historico de Movimiento", "10631", 1, 0)
		GeneraOpciones(1, "1063120", "Desconectar Usuarios", "UDesconectarUsuarios", "Ppal", 1, "Desconectar Usuarios", "10631", 1, 0)
		GeneraOpciones(1, "1063121", "Elimina Documentos Temporales", "UEliminaDocumentosTmp", "Ppal", 1, "Elimina Documentos Temporales", "10631", 1, 0)
		GeneraOpciones(1, "1063122", "Crea Cuota Generica", "UCreaCuotas", "Ppal", 1, "Crea Cuota Generica", "10631", 1, 0)
		GeneraOpciones(1, "1063123", "Eliminar Registros Balanza", "UEliminarRegistros", "Ppal", 1, "Eliminar Registros Balanza", "10631", 1, 0)

		GeneraOpciones(1, "10632", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Datos en tablas de movimiento", "1063", 1, 0)
		GeneraOpciones(1, "10633", "Transporte Datos", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "1063", 1, 0)
		GeneraOpciones(1, "106331", "Enviar", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "10633", 1, 0)
		GeneraOpciones(1, "106332", "Recibir", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "10633", 1, 0)
		GeneraOpciones(1, "10634", "Activar", "UActivaDocumentos", "Ppal", 1, "Activación de Documentos", "1063", 1, 0)
		GeneraOpciones(1, "10635", "Asignar Precios", "UAsingnarPreciosVenta", "Ppal", 2, "Asignar Precios de Venta", "1063", 1, 0)
		GeneraOpciones(1, "10636", "Genera Novedades", "UPedidos", "Ppal", 3, "Generación de Novedades", "1063", 1, 0)
		GeneraOpciones(1, "10637", "Admon turno", "UAdmonTurno", "Ppal", 3, "Administracion de turno", "1063", 1, 0)
		GeneraOpciones(1, "10638", "Mvto Caja", "UMovCaja", "Ppal", 3, "Movimientos de caja", "1063", 1, 0)
		GeneraOpciones(1, "10639", "Rango Intereses", "URangoIntereses", "Ppal", 3, "Control Rango Intereses", "1063", 1, 0)
		GeneraOpciones(1, "10640", "Cambiar Vendedor", "UActualizaVendedor", "Ppal", 3, "Cambiar Vendedor", "1063", 1, 0)
		GeneraOpciones(1, "10640A", "Decreto 551", "UDecreto551", "Ppal", 1, "Decreto 551", "1063", 1, 0)
		GeneraOpciones(1, "10640B", "Impresion Lote", "UImpresionLote", "Ppal", 3, "Impresión Lote", "1063", 1, 0)
		GeneraOpciones(1, "1064", "Intercambio de Datos", "UGIntercambioDatos", "Ppal", 3, "Intercambio De Datos", "106", 0, 0)
		GeneraOpciones(1, "10641", "Documentos Edi", "UIEdi", "Ppal", 3, "Documentos Edi", "1064", 1, 0)
		GeneraOpciones(1, "10642", "Documentos Wap", "UIWap", "Ppal", 3, "Documentos Wap", "1064", 1, 0)
		GeneraOpciones(1, "10643", "Envio Cartera", "UICartera", "Ppal", 3, "Envio Cartera", "1064", 1, 0)
		GeneraOpciones(1, "1065", "Cuadro de Mando", "UGCuadroMando", "Ppal", 3, "Cuadro de Mando", "106", 0, 1)
		GeneraOpciones(1, "10651", "Indicadores", "UCMIndicadores", "Ppal", 3, "Indicadores", "1065", 1, 1)
		GeneraOpciones(1, "10652", "Medicion", "UCMMedicion", "Ppal", 3, "Medicion", "1065", 1, 1)
		GeneraOpciones(1, "10653", "Analisis", "UCMAnalisis", "Ppal", 3, "Analisis", "1065", 1, 0)
		GeneraOpciones(1, "10654", "Acciones", "AAcciones", "Ppal", 3, "Registros de Acciones (Correctivas, preventivas, mejora, etc)", "1065", 1, 1)
		'Ojo muy delicado
		If RutaBD = "192.168.0.251\HGINET/Hgi" Then

			GeneraOpciones(1, "1069", "Hgi", "UGHgi", "Ppal", 3, "", "106", 0, 1)
			GeneraOpciones(1, "10691", "Registro", "UHRegistro", "Ppal", 3, "Registro de Licencias", "1069", 1, 1)
			GeneraOpciones(1, "10692", "Informes", "UHInformes", "Ppal", 3, "Informes de Registro", "1069", 1, 0)
		End If
		' 
		'CRM
		'
		GeneraOpciones(1, "107", "CRM", "Crm", "Ppal", 2, "", "1", 0, 1)
		GeneraOpciones(1, "1070", "Maestros CRM", "CGMaestrosCrm", "Ppal", 3, "Maestros CRM", "107", 0, 1)
		GeneraOpciones(1, "10701", "Areas", "CrmAreas", "Ppal", 3, "Areas de agrupamiento de los usuarios", "1070", 1, 1)
		GeneraOpciones(1, "10702", "Tipos de Casos", "CrmTipoEvento", "Ppal", 3, "Tipos de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10703", "Actividades de Casos", "CrmActividades", "Ppal", 3, "Actividades de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10704", "Diagnósticos de Casos", "CrmDiagnostico", "Ppal", 3, "Diagnósticos de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10705", "Estados", "CrmEstados", "Ppal", 3, "Estados de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10706", "Referencias de Casos", "CrmReferencia", "Ppal", 3, "Referencias de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10707", "Causas", "CrmCausas", "Ppal", 3, "Causas de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10708", "Versiones", "AVersiones", "Ppal", 3, "Versiones de Casos", "1070", 1, 1)
		GeneraOpciones(1, "10709", "Proveedores", "ACompetidores", "Ppal", 3, "Proveedores", "1070", 1, 1)

		GeneraOpciones(1, "107010", "Fuentes", "AFuentes", "Ppal", 3, "Fuentes", "1070", 1, 1)
		GeneraOpciones(1, "107011", "Resultados", "AResultados", "Ppal", 3, "Maestro de Resultados", "1070", 1, 1)
		GeneraOpciones(1, "107012", "MarcasRef", "AMarcasRef", "Ppal", 3, "Maestro de Marcas de Referencias", "1070", 1, 1)
		GeneraOpciones(1, "107013", "LineasRef", "ALineasRef", "Ppal", 3, "Maestro de Lineas de Referencias", "1070", 1, 1)
		GeneraOpciones(1, "107014", "Niveles", "ANiveles", "Ppal", 3, "Maestro de Niveles", "1070", 1, 1)
		GeneraOpciones(1, "107015", "Oportunidad Edades", "AOportunidadEdades", "Ppal", 3, "Maestro de Oportunidad Edades", "1070", 1, 1)
		GeneraOpciones(1, "107016", "Oportunidad Presupuesto", "AOportunidadPresupuesto", "Ppal", 3, "Maestro de Oportunidad Presupuesto", "1070", 1, 1)
		GeneraOpciones(1, "107017", "parametro 1 ", "ACrmParametro1", "Ppal", 3, "Maestro parametro1 CRM", "1070", 1, 1)
		GeneraOpciones(1, "107018", "parametro 2 ", "ACrmParametro2", "Ppal", 3, "Maestro parametro2 CRM", "1070", 1, 1)
		GeneraOpciones(1, "107019", "parametro 3 ", "ACrmParametro3", "Ppal", 3, "Maestro parametro3 CRM", "1070", 1, 1)
		GeneraOpciones(1, "107020", "Descuentos ", "ACrmDescuentos", "Ppal", 3, "Maestro de Descuentos", "1070", 1, 1)
		GeneraOpciones(1, "107021", "Campañas correos", "ACampanias", "Ppal", 3, "Maestro de Campañas correo", "1070", 1, 0)
		GeneraOpciones(1, "107022", "Campañas SMS", "ACampaniasSms", "Ppal", 3, "Maestro de Campañas SMS", "1070", 1, 0)
		GeneraOpciones(1, "107023", "parametro 4 ", "ACrmParametro4", "Ppal", 3, "Maestro parametro4 CRM", "1070", 1, 1)

		GeneraOpciones(1, "1071", "Servicio", "CGServicio", "Ppal", 3, "Servicio", "107", 0, 1)
		GeneraOpciones(1, "10711", "Contratos", "USContratos", "Ppal", 3, "Contratos de Terceros", "1071", 1, 1)
		GeneraOpciones(1, "10712", "Casos", "USRegistroCaso", "Ppal", 3, "Casos o Eventos x Tercero", "1071", 1, 1)
		GeneraOpciones(1, "10713", "Consulta Casos", "USConsultaCaso", "Ppal", 3, "Consulta y edición de Casos", "1071", 1, 0)
		GeneraOpciones(1, "10714", "Agenda", "USAgenda", "Ppal", 3, "Agenda de Citas", "1071", 1, 1)
		GeneraOpciones(1, "10715", "CDR", "USCDR", "Ppal", 3, "Call Detail Record", "1071", 1, 0)
		GeneraOpciones(1, "10716", "Gant", "USGant", "Ppal", 3, "Diagrama de Gant", "1071", 1, 0)
		GeneraOpciones(1, "1072", "Gestión Comercial", "CGGestionComercial", "Ppal", 3, "Gestión Comercial", "107", 0, 1)
		GeneraOpciones(1, "10721", "Oportunidades", "CGCOportunidades", "Ppal", 3, "Oportunidades de Negocio", "1072", 1, 1)
		GeneraOpciones(1, "10722", "Gestion Terceros", "CGCGestionTerceros", "Ppal", 3, "Gestión de Terceros", "1072", 1, 1)
		GeneraOpciones(1, "10723", "Tipo Encuestas", "ATipoEncuestas", "Ppal", 3, "Tipo Encuestas", "1072", 1, 0)
		GeneraOpciones(1, "10724", "Parametrización Puntos", "CGPuntos", "Ppal", 3, "Parametrización de Puntos", "1072", 1, 1)
		GeneraOpciones(1, "10725", "Ofertas", "CGOfertas", "Ppal", 3, "Ofertas", "1072", 1, 1)
		GeneraOpciones(1, "1073", "Visor Gerencial", "CGVisorGerencial", "Ppal", 2, "Visor Gerencial", "107", 0, 0)
		GeneraOpciones(1, "10731", "Visor Gerencial", "UFVisorGerencial", "Ppal", 2, "Consulta y Graficación de Movimientos", "1073", 1, 0)
		GeneraOpciones(1, "10732", "HgiNet Excel", "UFExcel", "Ppal", 3, "Archivos Excel Con Funciones HgiNet", "1073", 1, 0)
		GeneraOpciones(1, "1074", "Gestión Documental", "CGGestionDocumental", "Ppal", 3, "Gestión Documental", "107", 0, 1)
		GeneraOpciones(1, "10741", "Documentos", "UGestionDocumental", "Ppal", 3, "Gestión de Documentos", "1074", 1, 1)
		GeneraOpciones(1, "10742", "Clases", "AClasesDoc", "Ppal", 3, "Clases de Documento", "1074", 1, 1)
		GeneraOpciones(1, "10743", "Tipos", "ATiposDoc", "Ppal", 3, "Tipos de Documento", "1074", 1, 1)
		GeneraOpciones(1, "1075", "Gestión Correos", "GGestionCorreos", "Ppal", 3, "Gestión Correos", "107", 0, 0)
		GeneraOpciones(1, "10751", "Correos", "BCorreos", "Ppal", 3, "Correos", "1075", 1, 0)
		GeneraOpciones(1, "10752", "SMS", "BSms", "Ppal", 3, "SMS", "1075", 1, 0)

		'Opciones.idOpcion = "10752"
		'Opciones.nOpcion = "Correos Bloq"
		'Opciones.nControl = "BCorreosBloq"
		'Opciones.nMenu = "Ppal"
		'Opciones.nEdicion = 3
		'Opciones.ndescripcion = "Correos Bloqueados"
		'Opciones.OpcionPadre = "1075"
		'Opciones.IdImagen = 1
		'CrearOpcion(Opciones)
		'
		'P.H
		'
		GeneraOpciones(1, "108", "P.H", "Ph", "Ppal", 3, "", "1", 0, 1)
		GeneraOpciones(1, "1081", "General", "PHGGeneral", "Ppal", 3, "Opciones Generales de Propiedad Horizontal", "108", 0, 1)
		GeneraOpciones(1, "10811", "Inmuebles", "PHInmuebles", "Ppal", 3, "Inmuebles o locales", "1081", 1, 1)
		GeneraOpciones(1, "10812", "Horarios", "PHHorarios", "Ppal", 3, "Apertura y Cumplimiento de Horarios", "1081", 1, 1)
		GeneraOpciones(1, "10813", "Facturación", "PHFacturacion", "Ppal", 3, "Parámetros de Facturación", "1081", 1, 1)
		GeneraOpciones(1, "10814", "Novedades", "PHNovedades", "Ppal", 3, "Novedades de Facturación", "1081", 1, 1)
		GeneraOpciones(1, "10815", "Generar Documentos", "PHDocumentos", "Ppal", 3, "Generación de Documentos P.H", "1081", 1, 1)
		GeneraOpciones(1, "1082", "Asamblea", "PHGAsamblea", "Ppal", 3, "Manejo de Asamblea", "108", 0, 1)
		GeneraOpciones(1, "10821", "Registro", "PHAsamblea", "Ppal", 3, "Registro de Asambleas", "1082", 1, 1)
		GeneraOpciones(1, "10822", "Quorum", "PHQuorum", "Ppal", 3, "Consulta de Quorom", "1082", 1, 0)
		GeneraOpciones(1, "10823", "Votaciones", "PHVotaciones", "Ppal", 3, "Votaciones", "1082", 1, 1)

		'Otras Aplicaciones
		'
		GeneraOpciones(1, "199", "Otras Aplicaciones", "UOtrasAP", "Ppal", 1, "", "1", 0, 0)
		GeneraOpciones(1, "1991", "Maestros", "UMOtrasAp", "Ppal", 1, "Maestros otras aplicaciones", "199", 0, 0)
		GeneraOpciones(1, "199101", "Plan de Cuentas", "APlanContable", "Ppal", 1, "Maestra PUC", "1991", 1, 0)


		OpcionesHginetSmart()
		OpcionesServiciosWebAdm()

		Return OpcionesVersion
	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Contable
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Function OpcionesHgiNetContable() As OpcionesHgi()

		Dim Opciones As OpcionesHgi = Nothing


		GeneraOpciones(2, "2", "HGI Contable", "HgiNetContable", "Ppal", 1, "", "0", 0, 1)
		GeneraOpciones(2, "201", "Archivos", "Archivos", "Ppal", 1, "", "2", 0, 1)

		'
		'GRUPO DE MAESTROS
		'
		GeneraOpciones(2, "2011", "Maestros", "AGMaestros", "Ppal", 1, "", "201", 0, 1)
		GeneraOpciones(2, "20111", "Plan de Cuentas", "APlanContable", "Ppal", 1, "Maestra PUC", "2011", 1, 1)
		GeneraOpciones(2, "20112", "Areas", "AAreas", "Ppal", 1, "Maestra para categorizar los movimientos", "2011", 1, 1)
		GeneraOpciones(2, "20113", "Sucursales", "ASucursales", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1)
		GeneraOpciones(2, "20114", "Centro de Costos", "ACCosto", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1)
		GeneraOpciones(2, "20115", "Sub Centro de Costos", "ASubCCosto", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1)
		GeneraOpciones(2, "20116", "Grupos Contables", "AGruposC", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1)
		GeneraOpciones(2, "20117", "Ciudades", "ACiudades", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1)
		GeneraOpciones(2, "20118", "Bancos", "ABancos", "Ppal", 3, "Maestro de Bancos", "2011", 1, 1)
		GeneraOpciones(2, "20119", "Estados", "CrmEstados", "Ppal", 3, "Estados de Casos", "2011", 1, 0)

		'
		'GRUPO DE TERCEROS
		'
		GeneraOpciones(2, "2012", "Terceros", "AGTerceros", "Ppal", 1, "", "201", 0, 1)
		GeneraOpciones(2, "20121", "Terceros", "ATerceros", "Ppal", 1, "Maestro de Terceros", "2012", 1, 1)
		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
			GeneraOpciones(2, "2012101", "CupoCredito", "CupoCredito", "CupoCredito", 1, "CupoCredito", "20121", 2, 0)
			GeneraOpciones(2, "2012102", "Descuento", "Descuento", "Descuento", 1, "Descuento", "20121", 2, 0)
			GeneraOpciones(2, "2012103", "Plazo", "Plazo", "Plazo", 1, "Plazo", "20121", 2, 0)
			GeneraOpciones(2, "2012104", "Precios", "Precios", "Precios", 1, "Precios", "20121", 2, 0)
			GeneraOpciones(2, "2012105", "Tipo Tercero", "Tipo Tercero", "Tipo Tercero", 3, "Tipo Tercero", "20121", 2, 0)
		End If

		GeneraOpciones(2, "20122", "Grupos Contables", "AGruposContables", "Ppal", 1, "Maestro de Grupos Contables", "2012", 1, 1)

		'
		'Configuración
		'

		GeneraOpciones(2, "2013", "Configuración", "AGConfiguracion", "Ppal", 1, "", "201", 0, 1)
		GeneraOpciones(2, "20131", "Empresas", "AEmpresas", "Ppal", 1, "Maestro de Empresas", "2013", 1, 1)
		GeneraOpciones(2, "20132", "Calendario", "ACalendario", "Ppal", 1, "Calendario del Sistema", "2013", 1, 1)
		GeneraOpciones(2, "20133", "Comprobantes", "AComprobantes", "Ppal", 1, "Maestro de Comprobantes", "2013", 1, 1)

		'
		'Activos Fijos
		'
		GeneraOpciones(2, "2014", "ActivosFijos", "AGActivosFijos", "Ppal", 3, "", "201", 0, 1)
		GeneraOpciones(2, "20141", "Activos", "AActivos", "Ppal", 3, "Maestro de Activos", "2014", 1, 1)
		GeneraOpciones(2, "20142", "Grupos Activos", "AGruposActivos", "Ppal", 3, "Maestro de Grupos Activos", "2014", 1, 1)
		GeneraOpciones(2, "20143", "Parametro 1", "AActParametro1", "Ppal", 3, "Maestra de parametro 1", "2014", 1, 1)
		GeneraOpciones(2, "20144", "Ubicaciones", "AUbicaciones", "Ppal", 3, "Maestra de Ubicaciones", "2014", 1, 1)

		'
		'
		GeneraOpciones(2, "202", "Movimientos", "Movimientos", "Ppal", 1, "", "2", 0, 1)
		GeneraOpciones(2, "2021", "Movimientos", "MGMovimientos", "Ppal", 1, "", "202", 0, 1)
		GeneraOpciones(2, "20211", "Documentos", "MDocumentos", "Ppal", 1, "Movimiento de Documentos", "2021", 1, 1)
		GeneraOpciones(2, "20212", "Consulta", "MDocConsulta", "Ppal", 3, "Consulta de Movimiento", "2021", 1, 0)
		GeneraOpciones(2, "2022", "Utilidades", "MGUtilidades", "Ppal", 1, "", "202", 0, 0)
		GeneraOpciones(2, "20221", "Presupuesto", "MPresupuesto", "Ppal", 3, "Presupuesto Contable", "2022", 1, 0)
		GeneraOpciones(2, "20222", "Certificados", "MCertificados", "Ppal", 3, "Certificados de Retención", "2022", 1, 0)

		'
		'PROCESOS
		'
		GeneraOpciones(2, "203", "Procesos", "Procesos", "Ppal", 1, "", "2", 0, 0)
		GeneraOpciones(2, "2031", "Generales", "PGenerales", "Ppal", 1, "Procesos Generales", "203", 1, 0)
		GeneraOpciones(2, "20311", "Actualiza Movimiento", "PActMovimiento", "Ppal", 1, "Actualiza Movimiento Contable", "203", 1, 0)
		GeneraOpciones(2, "20312", "Indirectos", "PIndirectos", "Ppal", 1, "Generación de Indirectos", "2031", 1, 0)
		GeneraOpciones(2, "20313", "Distribución Costo", "PDistribucionCosto", "Ppal", 3, "Proceso de Distribución de Costo", "2031", 1, 0)
		GeneraOpciones(2, "20314", "Depreciación", "PDepreciacion", "Ppal", 3, "Genera Depreciación de Activos", "2031", 1, 0)
		GeneraOpciones(2, "20315", "Diferidos", "PDiferidos", "Ppal", 1, "Genera Diferidos", "2031", 1, 0)
		GeneraOpciones(2, "20316", "Distribución de Valores", "PDistValores", "Ppal", 1, "Distribuye Valores", "2031", 1, 0)
		GeneraOpciones(2, "20317", "Cierre Anual", "PCierreAnual", "Ppal", 1, "Genera Cierre Anual", "2031", 1, 0)
		GeneraOpciones(2, "20318", "Retiro de Activos", "PRetiroActivos", "Ppal", 3, "Retiro de Activos", "2031", 1, 0)
		GeneraOpciones(2, "20319", "Cruce", "PCruce", "Ppal", 3, "Cruce de Saldo de cuentas", "2031", 1, 0)
		GeneraOpciones(2, "2032", "Otros", "POtros", "Ppal", 1, "Otros Procesos", "203", 1, 0)
		GeneraOpciones(2, "20320", "Ajuste Saldos Adm", "PAjusteSaldosAdm", "Ppal", 3, "Ajuste de Saldo de cuentas", "2032", 1, 0)
		GeneraOpciones(2, "20321", "Apertura", "PApertura", "Ppal", 1, "Proceso de Apertura NIIF", "2032", 1, 0)

		Opciones.idOpcion = "20322"
		Opciones.nOpcion = "Instrumentos Financieros"
		Opciones.nControl = "PInstrumentosF"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Instrumentos Financieros"
		Opciones.OpcionPadre = "2032"
		Opciones.IdImagen = 1
		'CrearOpcion(Opciones)


		'
		'INFORMES
		'
		GeneraOpciones(2, "204", "Informes", "Informes", "Ppal", 1, "Informes", "2", 0, 0)

		'
		'Informes de Maestros
		'
		GeneraOpciones(2, "2041", "Generales", "IGGenerales", "Ppal", 1, "", "204", 0, 0)
		GeneraOpciones(2, "20411", "Maestros", "IMaestros", "Ppal", 1, "Informes Maestros", "2041", 1, 0)
		GeneraOpciones(2, "204111", "Terceros", "ITerceros", "Ppal", 1, "Terceros", "20411", 1, 0)
		GeneraOpciones(2, "204112", "Plan Contable", "IPlanContable", "Ppal", 1, "Plan Contable", "20411", 1, 0)
		GeneraOpciones(2, "204113", "Activos Fijos", "IActivosFijos", "Ppal", 1, "Maestro de Activos Fijos", "20411", 1, 0)
		GeneraOpciones(2, "20412", "Informes Contables", "IContables", "Ppal", 1, "Informes Contables", "2041", 1, 0)
		GeneraOpciones(2, "204121", "Balance de Prueba", "IBalancedePrueba", "Ppal", 1, "Balance de Prueba", "20412", 1, 0)
		GeneraOpciones(2, "204122", "Auxiliar", "IAuxiliar", "Ppal", 1, "Auxiliar", "20412", 1, 0)
		GeneraOpciones(2, "204123", "Comprobante Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Diario", "20412", 1, 0)
		GeneraOpciones(2, "204124", "Inventario y Balance", "IInventarioyBalance", "Ppal", 1, "Inventario y Balance", "20412", 1, 0)
		GeneraOpciones(2, "204125", "Libro Mayor", "ILibroMayor", "Ppal", 1, "Libro Mayor", "20412", 1, 0)
		GeneraOpciones(2, "204126", "Caja Diario", "ICajaDiario", "Ppal", 1, "Caja Diario", "20412", 1, 0)
		GeneraOpciones(2, "204127", "Cuenta y Razon", "ICuentayRazon", "Ppal", 1, "Cuenta y Razon", "20412", 1, 0)

		'ADMINISTRATIVOS

		GeneraOpciones(2, "20413", "Informes Administrativos", "IAdministrativos", "Ppal", 1, "Informes Administrativos", "2041", 1, 0)
		GeneraOpciones(2, "204131", "Documentos", "IDocumentos", "Ppal", 1, "Documentos", "20413", 1, 0)
		GeneraOpciones(2, "204132", "Documentos Año", "IDocumentosAño", "Ppal", 1, "Documentos Año", "20413", 1, 0)
		GeneraOpciones(2, "204133", "Activos Fijos", "IActivosFijos", "Ppal", 3, "Activos Fijos", "20413", 1, 0)
		GeneraOpciones(2, "204134", "Diferidos", "IDiferidos", "Ppal", 1, "Diferidos", "20413", 1, 0)
		GeneraOpciones(2, "204135", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "20413", 1, 0)
		GeneraOpciones(2, "204136", "Hojas Registrados", "IHojasRegistrados", "Ppal", 1, "Hojas Registrados", "20413", 1, 0)
		GeneraOpciones(2, "204137", "Saldos por Edades", "ISaldosXEdades", "Ppal", 1, "Informe de Saldos X edades", "20413", 1, 0)
		GeneraOpciones(2, "20414", "Informes Tributarios", "ITributarios", "Ppal", 2, "Informes Tributarios", "2041", 1, 0)
		GeneraOpciones(2, "204141", "Bases", "IBases", "Ppal", 1, "Bases", "20414", 1, 0)
		GeneraOpciones(2, "204142", "Certificado de RF a titulo de Renta", "ICertificadodeRFatitulodeRenta", "Ppal", 1, "Certificado de Retención en la Fuente a titulo de Renta", "20414", 1, 0)
		GeneraOpciones(2, "204143", "Certificado de RF a titulo de impuesto a las ventas", "ICertificadodeRFatitulodeimpuestoalasventas", "Ppal", 1, "Certificado de Retención en la fuenta a titulo de impuesto a las ventas", "20414", 1, 0)
		GeneraOpciones(2, "204144", "Certificado de Retención de ICA", "ICertificadodeRetencióndeICA", "Ppal", 1, "Certificado de Retención de ICA", "20414", 1, 0)
		'Informe.CboInforme.Properties.Items.Add("Certificado de Retención de ICA")
		GeneraOpciones(2, "20415", "Generador de Reportes", "IGenerador", "Ppal", 2, "Generador de Reportes", "2041", 1, 0)

		' Informes Seguridad

		GeneraOpciones(2, "2049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "204", 0, 0)
		GeneraOpciones(2, "20491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "2049", 1, 0)
		GeneraOpciones(2, "204911", "Usuarios", "IUsuarios", "Ppal", 3, "Informe de Usuarios", "20491", 1, 0)
		GeneraOpciones(2, "204912", "Perfiles", "IPerfiles", "Ppal", 3, "Informe de Perfiles", "20491", 1, 0)
		GeneraOpciones(2, "204913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "20491", 1, 0)
		GeneraOpciones(2, "204914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "20491", 1, 0)
		GeneraOpciones(2, "204915", "Auditoria", "IAuditoria", "Ppal", 1, "Auditoria", "20491", 1, 0)

		'
		'Herramientas
		'
		GeneraOpciones(2, "205", "Herramientas", "Herramientas", "Ppal", 1, "", "2", 0, 1)
		GeneraOpciones(2, "2051", "Usuarios", "HGUsuarios", "Ppal", 1, "", "205", 0, 1)
		GeneraOpciones(2, "20511", "Usuarios", "HUsuarios", "Ppal", 1, "Maestro de Usuarios", "2051", 1, 1)
		GeneraOpciones(2, "20512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", 1, "Permisos x Usuario", "2051", 1, 1)
		GeneraOpciones(2, "20513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "2051", 1, 0)
		GeneraOpciones(2, "2052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "205", 0, 1)
		GeneraOpciones(2, "20521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "2052", 1, 1)
		GeneraOpciones(2, "20522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "2052", 1, 1)
		GeneraOpciones(2, "20523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "2052", 1, 1)
		GeneraOpciones(2, "2053", "Administracion", "HGAdministracion", "Ppal", 1, "", "205", 0, 1)
		GeneraOpciones(2, "20531", "Abrir Periodo", "HuCerrado", "Ppal", 1, "Abrir Periodo Actual", "2053", 1, 0)
		GeneraOpciones(2, "20532", "Parámetros", "HuParametros", "Ppal", 1, "Parámetros Generales del Sistema", "2053", 1, 1)
		GeneraOpciones(2, "20533", "Parámetros Año", "HuParametrosAno", "Ppal", 1, "Parámetros x Año", "2053", 1, 1)
		GeneraOpciones(2, "20534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "2053", 1, 0)
		GeneraOpciones(2, "20535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "2053", 1, 0)
		GeneraOpciones(2, "20536", "Cambio Clave Compañía", "HaCambioCC", "Ppal", 1, "Cambio Clave Compañía", "2053", 1, 0)
		GeneraOpciones(2, "20537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "2053", 1, 0)
		GeneraOpciones(2, "20538", "Copias de Seguridad", "HaCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "2053", 1, 0)
		GeneraOpciones(2, "20539", "Parámetros Cia", "HuParametrosCia", "Ppal", -1, "Parámetros Generales de la Compañia", "2053", 1, 0)
		GeneraOpciones(2, "2054", "Datos Externos", "HGDatosExternos", "Ppal", 1, "", "205", 0, 0)
		GeneraOpciones(2, "20541", "Importar", "HEImportar", "Ppal", 1, "", "2054", 1, 0)
		GeneraOpciones(2, "20542", "Archivos", "HInterfaz", "Ppal", 1, "", "2054", 1, 0)
		GeneraOpciones(2, "20543", "Interfaz Cloud", "HEInterfazCloud", "Ppal", 1, "", "2054", 1, 0)
		GeneraOpciones(2, "2055", "Generales", "HGGenerales", "Ppal", 1, "", "205", 0, 0)
		GeneraOpciones(2, "20551", "Reportes", "AInformes", "Ppal", 1, "Maestro de Reportes", "2055", 1, 0)
		GeneraOpciones(2, "20552", "Generador de Reportes", "HGGeneradorRep", "Ppal", 1, "Generados de Reportes", "2055", 1, 0)

		'
		'Utilitarios
		'
		GeneraOpciones(2, "206", "Utilitarios", "Utilitarios", "Ppal", 1, "", "2", 0, 0)
		GeneraOpciones(2, "2061", "Generales", "UGGenerales", "Ppal", 1, "Utilidades Generales", "206", 0, 0)
		GeneraOpciones(2, "20611", "Visor Contable", "UGVisorContable", "Ppal", 3, "Visor Contable", "2061", 1, 0)
		GeneraOpciones(2, "20612", "ConciliacionAdm", "UGConciliacionAdm", "Ppal", 3, "oncilia Informacion Administrativa y contable", "2061", 1, 0)
		GeneraOpciones(2, "20613", "HgiNetExcel", "UFExcel", "Ppal", 3, "HgiNetExcel", "2061", 1, 0)
		GeneraOpciones(2, "2062", "Medios Magneticos", "UGMediosM", "Ppal", 2, "Medios Magneticos", "206", 0, 0)
		GeneraOpciones(2, "20621", "Definicion", "UMDefinicion", "Ppal", 2, "Definición de los medios magneticos", "2062", 1, 0)
		GeneraOpciones(2, "20622", "Generacion", "UMGeneracion", "Ppal", 2, "Generación de la información Exogena", "2062", 1, 0)
		GeneraOpciones(2, "20623", "Formatos", "AMMFormatos", "Ppal", 2, "Formatos de Medios Magneticos", "2062", 1, 0)
		GeneraOpciones(2, "20624", "Conceptos", "AMMConceptos", "Ppal", 2, "Conceptos de Medios Magneticos", "2062", 1, 0)
		GeneraOpciones(2, "2063", "Utilidades", "UGUtilidades", "Ppal", 2, "Utilidades", "206", 0, 0)
		GeneraOpciones(2, "20631", "Generales", "UUGenerales", "Ppal", 2, "Utilidades Generales", "2063", 1, 0)
		GeneraOpciones(2, "20632", "Consolidar", "UConsolidar", "Ppal", 3, "Consolidar Empresas", "2063", 1, 0)
		GeneraOpciones(2, "20633", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Datos en tablas de movimiento", "2063", 1, 0)
		GeneraOpciones(2, "20634", "Indicadores", "UIndicadores", "Ppal", 3, "Maestro de Indicadores", "2063", 1, 0)
		GeneraOpciones(2, "20635", "Mediciones", "UMediciones", "Ppal", 3, "Captura de Indicadores", "2063", 1, 0)
		GeneraOpciones(2, "20636", "TransporteDatos", "UCTransporteDatos", "Ppal", 3, "Transporte de Datos", "2063", 1, 0)
		GeneraOpciones(2, "20637", "Activar", "UCActivarFormato", "Ppal", 2, "Activar", "2063", 1, 0)
		GeneraOpciones(2, "20638", "Unir Empresas", "UCUnirEmpresas", "Ppal", 2, "Unir Empresas", "2063", 1, 0)
		GeneraOpciones(2, "2064", "Conciliación Bancaria", "UGConciliacion", "Ppal", 3, "Conciliación Bancaria", "206", 0, 0)
		GeneraOpciones(2, "20641", "Extractos", "UCBExtracto", "Ppal", 3, "Extractos Bancarios", "2064", 1, 0)
		GeneraOpciones(2, "20642", "Conciliación", "UCBConciliacion", "Ppal", 3, "Conciliación Bancaria", "2064", 1, 0)

		OpcionesServiciosWebConta()
		Return OpcionesVersion
	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Admistrativo
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    CrearOpcion
	''' </see></remarks>
	'''  
	Private Shared Function OpcionesHginetAdministrativoHappgi() As OpcionesHgi()

		Dim Opciones As OpcionesHgi = Nothing
		RutaBD = Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql
		'
		'HGI ADMINISTRATIVO
		'
		GeneraOpciones(0, "0", "Opciones", "Opciones", "Ppal", -1, "Ppal", "0", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "23", "Happgi", "HgiNetAdmin", "Ppal", -1, "", "0", 0, 1, "icon-primitive-dot")
		'
		'Menu principal archivo
		'
		GeneraOpciones(23, "23101", "Archivos", "Archivos", "Ppal", -1, "", "23", 0, 1, "icon-primitive-dot")

		'
		'GRUPO DE MAESTROS
		'
		GeneraOpciones(23, "231011", "Productos y/o Servicios", "AGMaestros", "Ppal", -1, "", "23101", 0, 1, "fas fa-box-open")
		GeneraOpciones(23, "2310111", "Lineas", "ALineas", "Ppal", 0, "Maestra para categorizar los productos", "231011", 1, 1, "icon-list3", "Lineas")
		GeneraOpciones(23, "2310112", "Grupos", "AGrupos", "Ppal", 1, "Maestra para categorizar los productos", "231011", 1, 1, "icon-make-group", "Grupos")
		GeneraOpciones(23, "2310113", "Clases", "AClases", "Ppal", 0, "Maestra para categorizar los productos", "231011", 1, 1, "icon-ungroup", "Clases")
		GeneraOpciones(23, "2310114", "Tipos", "ATipos", "Ppal", 1, "Maestra para categorizar los productos", "231011", 1, 1, "icon-vector2", "Tipos")
		GeneraOpciones(23, "2310115", "Productos", "AProductos", "Ppal", -1, "Maestro de Productos", "231011", 1, 1, "fas fa-box-open", "Productos")


		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then

			GeneraOpciones(23, "231011501", "Costo", "Costo", "Costo", 1, "Costo", "2310115", 2, 0)
			GeneraOpciones(23, "231011502", "Descuento", "Descuento", "Descuento", 1, "Descuento", "2310115", 2, 0)
			GeneraOpciones(23, "231011503", "DescuentoMax", "DescuentoMax", "DescuentoMax", 1, "DescuentoMax", "2310115", 2, 0)
			GeneraOpciones(23, "231011504", "Margen", "Margen", "Margen", 1, "Margen", "2310115", 2, 0)
		End If

		GeneraOpciones(23, "2310116", "Ensamble", "AEnsamble", "Ppal", 2, "Opción para generar productos ensamblados de otros productos", "231011", 1, 1)
		GeneraOpciones(23, "2310117", "Parametro 1 Productos", "AProdParametro1", "Ppal", 2, "Maestro Parametro1 de Productos", "231011", 1, 1)
		GeneraOpciones(23, "23101171", "Parametro 2 Productos", "AProdParametro2", "Ppal", 3, "Maestro Parametro2 de Productos", "231011", 1, 1)
		GeneraOpciones(23, "23101172", "Parametro 3 Productos", "AProdParametro3", "Ppal", 3, "Maestro Parametro3 de Productos", "231011", 1, 1)
		GeneraOpciones(23, "23101173", "Parametro 4 Productos", "AProdParametro4", "Ppal", 3, "Maestro Parametro4 de Productos", "231011", 1, 1)
		GeneraOpciones(23, "23101174", "Parametro 5 Productos", "AProdParametro5", "Ppal", 3, "Maestro Parametro5 de Productos", "231011", 1, 1)
		GeneraOpciones(23, "23101175", "Parametro 6 Productos", "AProdParametro6", "Ppal", 3, "Maestro Parametro6 de Productos", "231011", 1, 1)
		GeneraOpciones(23, "2310118", "Categorias", "ACategorias", "Ppal", 3, "Maestro de Categorias", "231011", 1, 1)
		GeneraOpciones(23, "2310119", "Tallas", "ATallas", "Ppal", 3, "Maestro de Tallas", "231011", 1, 1)
		GeneraOpciones(23, "231011901", "Colores", "AColores", "Ppal", 3, "Maestro de Colores", "231011", 1, 1)
		GeneraOpciones(23, "23101111", "Característica", "ACaracteristica", "Ppal", 3, "Maestro de Caracteristica", "231011", 1, 1)
		GeneraOpciones(23, "23101112", "Lista Chequeo", "ACaracteristicasLinea", "Ppal", 3, "Maestro de Lista de Chequeo", "231011", 1, 1)
		GeneraOpciones(23, "23101113", "Estaciones", "AEstaciones", "Ppal", 1, "Maestro de Estaciones", "231011", 1, 1)
		GeneraOpciones(23, "23101114", "Establecimientos", "AEstablecimientos", "Ppal", 1, "Maestro de Establecimientos", "231011", 1, 1)
		'
		'GRUPO DE TERCEROS
		'
		GeneraOpciones(23, "231012", "Terceros", "AGTerceros", "Ppal", -1, "", "23101", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310121", "Tipos Tercero", "ATiposTercero", "Ppal", 1, "Maestro de Clasificación de terceros", "231012", 1, 1, "icon-gallery", "TiposTercero")
		GeneraOpciones(23, "2310122", "Terceros", "ATerceros", "Ppal", -1, "Maestro de Terceros", "231012", 1, 1, "fas fa-people-carry", "Terceros")


		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then

			GeneraOpciones(23, "231012201", "CupoCredito", "CupoCredito", "CupoCredito", 1, "CupoCredito", "2310122", 2, 0)
			GeneraOpciones(23, "231012202", "Descuento", "Descuento", "Descuento", 1, "Descuento", "2310122", 2, 0)
			GeneraOpciones(23, "231012203", "Plazo", "Plazo", "Plazo", 1, "Plazo", "2310122", 2, 0)
			GeneraOpciones(23, "231012204", "Precios", "Precios", "Precios", 1, "Precios", "2310122", 2, 0)

		End If

		GeneraOpciones(23, "2310123", "Vendedores", "AVendedores", "Ppal", 1, "Maestro de Vendedores", "231012", 1, 1, "icon-user-tie", "Vendedores")
		'GeneraOpciones(23, "10124", "Cargos", "ACargos", "Ppal", 2, "Maestro de Cargos", "1012", 1, 1)
		'GeneraOpciones(23, "10125", "Parametro 1 Tercero", "ATerParametro1", "Ppal", 1, "Maestro Parametro1 de Terceros", "1012", 1, 1)
		'GeneraOpciones(23, "10126", "Parametro 2 Tercero", "ATerParametro2", "Ppal", 1, "Maestro Parametro2 de Terceros", "1012", 1, 1)
		'GeneraOpciones(23, "101261", "Parametro 3 Tercero", "ATerParametro3", "Ppal", 1, "Maestro Parametro3 de Terceros", "1012", 1, 1)
		'GeneraOpciones(23, "101262", "Parametro 4 Tercero", "ATerParametro4", "Ppal", 1, "Maestro Parametro4 de Terceros", "1012", 1, 1)
		'GeneraOpciones(23, "101263", "Parametro 5 Tercero", "ATerParametro5", "Ppal", 1, "Maestro Parametro5 de Terceros", "1012", 1, 1)
		GeneraOpciones(23, "2310127", "Actividades Eco", "AActividadEco", "Ppal", -1, "Maestro de Actividades Económicas", "231012", 1, 1, "icon-store", "ActividadesEconomicas")
		GeneraOpciones(23, "2310128", "Categoria Puntos", "ACategoriasPuntos", "Ppal", 3, "Maestro de Categoria Puntos", "231012", 1, 1)
		GeneraOpciones(23, "2310129", "Parentesco", "AParentesco", "Ppal", 3, "Maestro de Parentesco", "231012", 1, 1)

		'
		'GRUPO DE LOCALIZACION
		'
		GeneraOpciones(23, "231013", "Localización", "ALocalizacion", "Ppal", -1, "", "23101", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310131", "Bodegas", "ABodegas", "Ppal", 1, "Maestro de Bodegas", "231013", 1, 1, "icon-home7", "Bodegas")
		GeneraOpciones(23, "23101311", "Ubicaciones", "AUbicaciones", "Ppal", 3, "Maestro de Ubicaciones", "231013", 1, 1)
		GeneraOpciones(23, "2310132", "Zonas", "AZonas", "Ppal", 1, "Maestro de Zonas", "231013", 1, 1, "fas fa-map-marked-alt", "Zonas")
		GeneraOpciones(23, "2310133", "Ciudades", "ACiudades", "Ppal", -1, "Maestro de Ciudades", "231013", 1, 1, "icon-city", "Ciudades")
		GeneraOpciones(23, "2310134", "Barrios", "ABarrios", "Ppal", 1, "Maestro de Barrios", "231013", 1, 1, "icon-city", "Barrios")
		GeneraOpciones(23, "2310135", "Sectores", "ASectores", "Ppal", 1, "Maestro de Sectores", "231013", 1, 1, "icon-map", "Sectores")
		GeneraOpciones(23, "2310136", "Sucursales", "ASucursales", "Ppal", 1, "Maestro de Sucursales", "231013", 1, 1, "icon-location4", "Sucursales")
		GeneraOpciones(23, "2310138", "Centros de Costo", "ACCosto", "Ppal", 1, "Maestro de Centros de Costo", "231013", 1, 1, "icon-cash", "CentrosCostos")
		GeneraOpciones(23, "2310139", "SubCentros de Costo", "ASubCCosto", "Ppal", 1, "Maestro de SubCentros de Costo", "231013", 1, 1, "icon-coin-dollar", "SubCentrosCostos")
		GeneraOpciones(23, "23101391", "Parametro1 documentos", "ADocParametro1", "Ppal", 3, "Maestro de parametro1", "231013", 1, 1)

		'
		'IMPUESTOS Y UNIDADES
		'
		GeneraOpciones(23, "231014", "Impuestos y Unidades", "AGImpuestos", "Ppal", -1, "", "23101", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310141", "Tarifas de Iva", "ATarifasIva", "Ppal", -1, "Tarifas de Clasificación de Iva", "231014", 1, 1, "icon-percent", "TarifasIva")
		GeneraOpciones(23, "2310142", "Tabla de Retención en la Fte", "AReteFte", "Ppal", -1, "Maestro de Retención en la Fte", "231014", 1, 1, "icon-percent", "TarifasRtFte")
		GeneraOpciones(23, "2310143", "Formas de Pago", "AFormaPago", "Ppal", -1, "Maestro Formas de Pago", "231014", 1, 1, "icon-credit-card", "FormasPago")
		GeneraOpciones(23, "2310144", "Conceptos Pago", "AConceptosPago", "Ppal", 1, "Maesto de Conceptos de Pago", "231014", 1, 1, "icon-coins", "ConceptosPago")
		GeneraOpciones(23, "2310145", "Monedas", "AMonedas", "Ppal", -1, "Maestro de Monedas", "231014", 1, 1, "icon-coins", "Monedas")
		GeneraOpciones(23, "2310146", "Cambio Monedas", "ACambioMonedas", "Ppal", -1, "Cambio y homologación de Monedas", "231014", 1, 1)
		GeneraOpciones(23, "2310147", "Unidades", "AUnidades", "Ppal", -1, "Maestro de Unidades para Clasificación de Productos", "231014", 1, 1, "icon-new-tab2", "Unidades")
		GeneraOpciones(23, "2310148", "Entidades Financieras", "AEntidadesFin", "Ppal", 1, "Maestro de Entidades Financieras", "231014", 1, 1, "icon-home2", "EntidadesFinancieras")
		GeneraOpciones(23, "2310149", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "231014", 1, 1, "icon-piggy-bank", "Bancos")
		GeneraOpciones(23, "23101491", "Tarifas de Impuesto", "AImpuesto1", "Ppal", -1, "Tarifas de Impuestos al Consumo", "231014", 1, 1, "icon-percent", "TarifasImpuesto1")
		GeneraOpciones(23, "23101492", "Transportadores", "ATransportadores", "Ppal", 3, "Transportadores", "231014", 1, 1)
		GeneraOpciones(23, "23101493", "Tarifas Cree", "ATarifasCree", "Ppal", 1, "Tarifas del Cree", "231014", 1, 1, "icon-percent", "TarifasCree")

		'
		'Configuración
		'
		GeneraOpciones(23, "231015", "Configuración", "AGConfiguracion", "Ppal", -1, "", "23101", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310151", "Empresas", "AEmpresas", "Ppal", -1, "Maestro de Empresas", "231015", 1, 1, "icon-office", "Empresas")
		GeneraOpciones(23, "2310152", "Calendario", "ACalendario", "Ppal", -1, "Calendario del Sistema", "231015", 1, 1, "fas fa-calendar-alt", "Calendario")
		GeneraOpciones(23, "2310153", "Transacciones", "ATransacciones", "Ppal", -1, "Maestro de Transacciones", "231015", 1, 1, "icon-file-zip", "Transacciones")
		' GeneraOpciones(23, "2310154", "Tipos Cartera", "ATiposCartera", "Ppal", 1, "Maestro de Tipos de Cartera", "231015", 3, 1)


		'Otras aplicaciones
		GeneraOpciones(23, "23199", "Otras Aplicaciones", "UOtrasAP", "Ppal", 1, "", "23101", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "231991", "Maestros", "UMOtrasAp", "Ppal", 1, "Maestros Otras Aplicaciones", "23199", 0, 1, "")
		GeneraOpciones(23, "23199101", "Plan de Cuentas", "AplanContable", "Ppal", 1, "Maestra PUC", "23199", 1, 1, "icon-file-text3", "PlanContable")


		'
		'Movimiento

		'
		GeneraOpciones(23, "23102", "Movimientos", "Movimientos", "Ppal", -1, "", "23", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "231021", "Movimientos", "Movimientos", "Ppal", -1, "", "23102", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310211", "Documentos", "MDocumentos", "Ppal", -1, "Movimiento de Documentos", "231021", 1, 1, "fas fa-file-invoice-dollar", "Documentos")
		GeneraOpciones(23, "23102111", "Trasladar", "BtnTrasladar", "Trasladar", 3, "Traslado de Documentos", "231021", 1, 0)
		GeneraOpciones(23, "23102112", "Recibir", "BtnRecibir", "Recibir", 3, "Recibir el Documento", "231021", 1, 0)
		GeneraOpciones(23, "23102113", "Terminar", "BtnTerminar", "Terminar", 3, "Indica que terminó el proceso", "231021", 1, 0)
		GeneraOpciones(23, "23102114", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "231021", 1, 0, "icon-primitive-dot")
		GeneraOpciones(23, "23102115", "Imprimir Lote", "CmdImprimirLote", "Imprimir Lote", 2, "Imprime un rango de documentos", "231021", 1, 0)
		GeneraOpciones(23, "2310212", "Pagos", "MPagos", "Ppal", 1, "Pago de Documentos", "231021", 1, 1, "icon-credit-card", "DocumentosPago")
		GeneraOpciones(23, "2310213", "Causaciones", "MCausaciones", "Ppal", 1, "Causaciones", "231021", 1, 1, "fas fa-file-invoice-dollar", "Causaciones")
		GeneraOpciones(23, "231022", "Herramientas", "MHerramientas", "Ppal", 1, "Movimiento de Documentos", "23102", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "231022", 1, 1, "fas fa-file-invoice", "TomaFisica")
		'GeneraOpciones(23, "2310222", "Valor Neto Realizable", "MValorNetoR", "Ppal", 1, "Valor Neto Realizable", "231022", 1, 0)
		GeneraOpciones(23, "2310223", "Presupuesto Ventas", "MPresupuesto", "Ppal", 3, "Presupuesto de ventas", "231022", 1, 1)
		GeneraOpciones(23, "2310224", "Deterioro de Cartera", "MDeterioroCartera", "Ppal", 3, "Genera el deterioro de la Cartera", "231022", 1, 0)
		GeneraOpciones(23, "2310225", "Cambia Dato", "MUbicacionLote", "Ppal", 3, "Cambia Dato", "231022", 1, 0)
		GeneraOpciones(23, "2310226", "Presupuesto Contable", "MPresupuestoCon", "Ppal", 3, "Presupuesto Contable", "231022", 1, 0)

		'DIAN
		GeneraOpciones(23, "231023", "Facturación Electrónica", "FacturaE", "Ppal", -1, "", "23", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310231", "FacturaE", "FGFacturaE", "Ppal", -1, "FacturaE", "231023", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "23102311", "Facturador", "MFacturaE", "Ppal", -1, "Facturación Electrónica", "2310231", 1, 1, "icon-file-upload", "FacturaE")
		GeneraOpciones(23, "23102312", "Adquiriente", "MAdquiriente", "Ppal", 1, "Adquiriente", "2310231", 1, 1, "icon-file-download", "AdquirienteFE")
		GeneraOpciones(23, "231024", "Contabilidad", "Contabilidad", "Ppal", -1, "", "23102", 0, 1)
		GeneraOpciones(23, "2310244", "Comprobantes", "MComprobantes", "Ppal", 1, "Movimiento de Documentos", "231024", 1, 1)
		'
		'PROCESOS
		'
		GeneraOpciones(23, "23103", "Procesos", "Procesos", "Ppal", 1, "", "23", 0, 0, "icon-primitive-dot")
		GeneraOpciones(23, "231031", "Generales", "Generales", "Ppal", 1, "Generales", "23103", 0, 0, "icon-primitive-dot")
		GeneraOpciones(23, "2310311", "Inventario", "PInventario", "Ppal", 1, "Generación de Inventario", "231031", 1, 0, "icon-clipboard5", "Procesos/Inventario")
		GeneraOpciones(23, "23103111", "Inventario con saldo inicial", "PSaldoInicialInv", "Ppal", 1, "Generación de Inventario con saldo inicial", "231031", 1, 0, "icon-clipboard5", "Procesos/Inventarioconsaldoinicial")
		GeneraOpciones(23, "2310312", "Cartera", "PCartera", "Ppal", 1, "Generación de Cartera", "231031", 1, 0, "fas fa-file-invoice-dollar", "Cartera")
		GeneraOpciones(23, "2310313", "Pedidos", "PPedidos", "Ppal", 1, "Pedidos", "231031", 1, 0, "fas fa-file-signature", "Pedidos")
		GeneraOpciones(23, "2310314", "Puntos", "PPuntos", "Ppal", 3, "Puntos", "231031", 1, 0)
		GeneraOpciones(23, "231032", "Generales", "Generales", "Ppal", 1, "Generales", "23103", 0, 0)
		GeneraOpciones(23, "2310321", "Actualiza Movimiento", "PActMovimiento", "Ppal", 1, "Actualiza Movimiento Contable", "231032", 1, 0)
		GeneraOpciones(23, "2310322", "Cierre Anual", "PCierreAnual", "Ppal", 1, "Genera Cierre Anual", "231032", 1, 0)
		'
		'INFORMES
		'
		GeneraOpciones(23, "23104", "Informes", "Informes", "Ppal", -1, "Informes", "23", 0, 0, "icon-primitive-dot")
		'
		'Informes mAESTROS
		'
		GeneraOpciones(23, "231040", "Informes Maestros", "IGMaestros", "Ppal", -1, "", "23104", 0, 0, "")
		GeneraOpciones(23, "2310401", "Maestros", "IMaestros", "Ppal", -1, "Informes de Maestros", "231040", 1, 0)
		GeneraOpciones(23, "23104011", "Productos", "IProductos", "Ppal", -1, "Productos", "2310401", 1, 0)
		GeneraOpciones(23, "23104012", "Terceros", "ITerceros", "Ppal", -1, "Terceros", "2310401", 1, 0)
		'GeneraOpciones(23, "23104013", "Dependencias", "IDependencias", "Ppal", 1, "Dependencias", "2310401", 1, 0)
		'GeneraOpciones(23, "23104014", "Inmuebles", "IInmuebles", "Ppal", 1, "Inmuebles", "2310401", 1, 0)
		'GeneraOpciones(23, "23104015", "Precios Tercero", "IPreciosTercero", "Ppal", 1, "Precios Por Tercero", "2310401", 1, 0)
		'GeneraOpciones(23, "23104016", "Referencias", "IReferencias", "Ppal", 2, "Referencias", "2310401", 1, 0)
		'GeneraOpciones(23, "23104017", "Contacto Tercero", "IContactoTercero", "Ppal", 3, "Contacto Tercero", "2310401", 1, 0)

		'
		'Informes de Movimientos

		GeneraOpciones(23, "231041", "Informes Movimiento", "IGMovimiento", "Ppal", -1, "", "23104", 0, 0, "icon-primitive-dot")
		GeneraOpciones(23, "2310411", "Documentos", "IDocumentos", "Ppal", -1, "Informes de Documentos", "231041", 1, 0, "icon-file-presentation", "InformesDeDocumentos")
		GeneraOpciones(23, "23104111", "Documentos", "IDocumentos", "Ppal", -1, "Documentos", "2310411", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104112", "DocumentosT", "IDocumentosT", "Ppal", 1, "DocumentosT", "2310411", 1, 0)
		GeneraOpciones(23, "23104113", "Detalle", "IDetalle", "Ppal", -1, "Detalle", "2310411", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104114", "DetalleT", "IDetalleT", "Ppal", 1, "DetalleT", "2310411", 1, 0)
		'GeneraOpciones(23, "23104115", "Comparativo", "IComparativo", "Ppal", 1, "Comparativo", "2310411", 1, 0)
		'GeneraOpciones(23, "23104116", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "2310411", 1, 0)
		GeneraOpciones(23, "23104117", "Comprobante Informe Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Informe Diario", "2310411", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104118", "Comprobante Informe Diario-T", "IComprobanteDiario-T", "Ppal", 1, "Comprobante Informe Diario", "2310411", 1, 0)
		'GeneraOpciones(23, "23104119", "Cuadre", "ICuadre", "Ppal", 1, "Cuadre", "2310411", 1, 0)
		GeneraOpciones(23, "231041191", "Documentos-Pago", "IDocumentos-Pago", "Ppal", 1, "Documentos-Pago", "2310411", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "231041192", "Documentos-Detalle", "IDocumentos-Detalle", "Ppal", 1, "Documentos-Detalle", "2310411", 1, 0)
		'GeneraOpciones(23, "231041193", "Horas", "IHoras", "Ppal", 1, "Documentos Por Hora", "2310411", 1, 0)
		'GeneraOpciones(23, "231041194", "Cierre Diario", "ICierreDiario", "Ppal", 1, "Cierre Diario", "2310411", 1, 0)
		'GeneraOpciones(23, "231041195", "Documentos Activos", "IDocumentosActivos", "Ppal", 1, "Documentos Activos", "2310411", 1, 0)
		'GeneraOpciones(23, "231041196", "Admon Turno", "IAdmonTurno", "Ppal", 1, "Administracion de Turnos", "2310411", 1, 0)
		'GeneraOpciones(23, "231041197", "Puntos Colombia", "IDocumentos", "Ppal", 1, "Puntos Colombia", "2310411", 1, 0)
		'GeneraOpciones(23, "231041198", "Factura Electronica", "IDocumentos", "Ppal", 1, "Factura Electronica", "2310411", 1, 0)
		GeneraOpciones(23, "2310412", "Cartera", "ICartera", "Ppal", 1, "Informes de Cartera", "231041", 1, 0, "fas fa-file-invoice-dollar", "InformesCartera")
		GeneraOpciones(23, "23104121", "Cartera x Edades", "ICarteraxEdades", "Ppal", 1, "Cartera x Edades", "2310412", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104122", "Cartera x Tipo", "ICarteraxTipo", "Ppal", 1, "Cartera x Tipo", "2310412", 1, 0)
		'GeneraOpciones(23, "23104123", "Extracto", "IExtracto", "Ppal", 1, "Extracto", "2310412", 1, 0)
		GeneraOpciones(23, "23104124", "Pagos", "IPagos", "Ppal", 1, "Pagos", "2310412", 1, 0, "icon-primitive-dot")
		GeneraOpciones(23, "23104125", "PagosDet", "IPagosDet", "Ppal", 1, "PagosDet", "2310412", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104126", "Pagos Combinados", "IPagosCombinados", "Ppal", 1, "Pagos Combinados", "2310412", 1, 0)
		'GeneraOpciones(23, "23104127", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento", "2310412", 1, 0)
		'GeneraOpciones(23, "23104128", "Acta Reembolso", "IActaReembolso", "Ppal", 1, "Acta Reembolso", "2310412", 1, 0)
		'GeneraOpciones(23, "23104129", "Pago Documento", "IPagoDocumento", "Ppal", 1, "Pago Documento", "2310412", 1, 0)

		'
		'Informes Inventarios
		'
		GeneraOpciones(23, "2310413", "Inventarios", "IInventarios", "Ppal", 1, "Informes de Inventarios", "231041", 1, 0, "icon-clipboard5", "InformesInventario")
		GeneraOpciones(23, "23104131", "Kardex", "IKardex", "Ppal", 1, "Kardex", "2310413", 1, 0, "icon-primitive-dot")
		GeneraOpciones(23, "23104132", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "2310413", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104133", "Máximos y Mínimos", "IMaximosyMinimos", "Ppal", 2, "Máximos y Mínimos", "2310413", 1, 0)
		GeneraOpciones(23, "23104134", "Diferencias en Físico", "IDiferenciasenFisico", "Ppal", 1, "Diferencias en Físico", "2310413", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "23104135", "Rotación de Inventarios", "IRotaciondeInventarios", "Ppal", 1, "Rotación de Inventarios", "2310413", 1, 0)
		'GeneraOpciones(23, "23104136", "Productos Sin Movimiento", "IProductosSinMovimiento", "Ppal", 1, "Productos Sin Movimiento", "2310413", 1, 0)
		'GeneraOpciones(23, "23104137", "Ensamble", "IEnsamble", "Ppal", 2, "Ensamble", "2310413", 1, 0)
		'GeneraOpciones(23, "23104138", "Saldos Vs Pedidos", "ISaldosVsPedidos", "Ppal", 1, "Saldos Vs Pedidos", "2310413", 1, 0)
		'GeneraOpciones(23, "23104139", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento de Productos", "2310413", 1, 0)
		'GeneraOpciones(23, "231041391", "Ultimo Costo", "IUltimoCosto", "Ppal", 1, "Ultimo Costo", "2310413", 1, 0)
		GeneraOpciones(23, "2310414", "Pedidos", "IPedidos", "Ppal", 1, "Informes de Pedidos", "231041", 1, 0, "fas fa-file-signature", "InformesPedidos")
		GeneraOpciones(23, "23104141", "Pendientes", "IPendientes", "Ppal", 1, "Pendientes", "2310414", 1, 0, "icon-primitive-dot")
		GeneraOpciones(23, "2310415", "Tesoreria", "ITesoreria", "Ppal", 1, "Informes de Tesorería", "231041", 1, 0, "icon-coins", "InformesTesoreria")
		GeneraOpciones(23, "23104151", "Bancos", "IBancos", "Ppal", 1, "Bancos", "2310415", 1, 0, "icon-primitive-dot")
		GeneraOpciones(23, "23104152", "Pagos Banco", "IPagosBanco", "Ppal", 1, "Pagos Banco", "2310415", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(23, "2310416", "Produccion", "IProduccion", "Ppal", 3, "Informes de Producción", "231041", 1, 0)
		'GeneraOpciones(23, "23104161", "Explosion de Materiales", "IExplosionMateriales", "Ppal", 3, "Explosión de Materiales", "2310416", 1, 0)
		'
		'Informes de Gestion
		'
		GeneraOpciones(23, "231042", "Informes Gestión", "IGGestion", "Ppal", 1, "Informes de Gestión", "23104", 0, 0, "icon-primitive-dot")
		GeneraOpciones(23, "2310421", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "231042", 1, 0)
		GeneraOpciones(23, "23104211", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "2310421", 1, 0)
		GeneraOpciones(23, "23104212", "Comisiones FP", "IComisiones", "Ppal", 2, "Comisiones Forma de Pago", "2310421", 1, 0)
		GeneraOpciones(23, "23104213", "Recaudo", "IComisiones", "Ppal", 2, "Comisiones por Recaudo", "2310421", 1, 0)
		GeneraOpciones(23, "2310422", "Costos", "ICostos", "Ppal", 1, "Informes de Costos", "231042", 1, 0, "icon-coin-dollar", "InformesCostos")
		GeneraOpciones(23, "23104221", "Utilidad Operativa", "IUtilidadOperativa", "Ppal", 1, "Utilidad Operativa", "2310422", 1, 0, "icon-primitive-dot")
		GeneraOpciones(23, "2310423", "Informe Presupuestos", "IPresupuesto", "Ppal", 3, "Informe Presupuestos", "231042", 1, 0)

		'
		'Informes de crm
		'
		GeneraOpciones(23, "231043", "Informes CRM", "IGCrm", "Ppal", 3, "", "23104", 0, 0)
		GeneraOpciones(23, "2310431", "Informes CRM", "ICRM", "Ppal", 3, "Informes CRM", "231043", 1, 0)
		GeneraOpciones(23, "23104311", "Agenda", "IAgenda", "Ppal", 3, "Agenda", "2310431", 1, 0)
		GeneraOpciones(23, "23104312", "Casos", "ICasos", "Ppal", 3, "Casos", "2310431", 1, 0)
		GeneraOpciones(23, "23104313", "Oportunidades", "IOportunidades", "Ppal", 3, "Oportunidades", "2310431", 1, 0)
		GeneraOpciones(23, "23104314", "Contratos", "IContratos", "Ppal", 3, "Contratos", "2310431", 1, 0)
		GeneraOpciones(23, "23104315", "Gestion Op", "GOp", "Ppal", 3, "Gestion Oportunidades", "2310431", 1, 0)
		GeneraOpciones(23, "23104316", "Casos validacion", "GOp", "Ppal", 3, "Casos validacion", "2310431", 1, 0)
		GeneraOpciones(23, "23104317", "Cumplimiento Fechas", "GOp", "Ppal", 3, "Cumplimiento Fechas", "2310431", 1, 0)
		GeneraOpciones(23, "23104318", "Tiempos", "GOp", "Ppal", 3, "Tiempos", "2310431", 1, 0)
		GeneraOpciones(23, "2310432", "Informes Telefonía", "ITelefonia", "Ppal", 3, "Informes Telefonia", "231043", 1, 0)
		GeneraOpciones(23, "23104321", "Llamadas", "ITLlamadas", "Ppal", 3, "Llamadas", "2310432", 1, 0)
		GeneraOpciones(23, "23104322", "Servicio", "ITServicio", "Ppal", 3, "Servicio", "2310432", 1, 0)
		GeneraOpciones(23, "2310433", "Informes Mensajería", "IMensajeria", "Ppal", 3, "Informes Mensajería", "231043", 1, 0)
		GeneraOpciones(23, "23104331", "Correos Bloqueados", "IMCorreosBloquedados", "Ppal", 3, "Correos Bloqueados", "2310433", 1, 0)
		GeneraOpciones(23, "23104332", "Correos Enviados", "IMCorreosEnviados", "Ppal", 3, "Correos Enviados", "2310433", 1, 0)
		'
		'Informes de ph
		'
		GeneraOpciones(23, "231044", "Informes PH", "IGPH", "Ppal", 3, "", "23104", 0, 0)
		GeneraOpciones(23, "2310441", "Informes PH", "IPH", "Ppal", 3, "Informes PH", "231044", 1, 0)
		GeneraOpciones(23, "23104411", "Inmuebles", "IInmuebles", "Ppal", 3, "Inmuebles", "2310441", 1, 0)
		GeneraOpciones(23, "23104412", "Novedades", "INovedades", "Ppal", 3, "Novedades", "2310441", 1, 0)
		GeneraOpciones(23, "23104413", "Facturacion", "IPhFacturacion", "Ppal", 3, "Parametros de Facturación", "2310441", 1, 0)
		GeneraOpciones(23, "23104414", "Facturacion Local", "IPhFacturacionLocal", "Ppal", 3, "Parametros de Facturación por local", "2310441", 1, 0)
		GeneraOpciones(23, "23104415", "Asambleas", "IPhAsambleas", "Ppal", 3, "Informe de Asambleas", "2310441", 1, 0)
		GeneraOpciones(23, "23104416", "Votaciones", "IPhVotaciones", "Ppal", 3, "Informe de Votaciones", "2310441", 1, 0)

		' Informes Generales
		GeneraOpciones(23, "231045", "Informes Generales", "IGGenerales", "Ppal", 2, "", "104", 0, 0)
		GeneraOpciones(23, "2310451", "Generales", "IGenerales", "Ppal", 2, "Informes Generales", "231045", 1, 0)
		GeneraOpciones(23, "23104511", "Parametrizacion Contable", "IParametrizacionContable", "Ppal", 2, "Parametrizacion Contable", "2310451", 1, 0)

		' Informes Formatos
		GeneraOpciones(23, "231046", "Informes Formatos", "IGFormatos", "Ppal", 2, "", "23104", 0, 0)
		GeneraOpciones(23, "2310461", "Formatos", "IFormatos", "Ppal", 3, "Informes de Formatos", "231046", 1, 0)

		' Informes Seguridad

		GeneraOpciones(23, "231049", "Informes del Sistema", "IGSistema", "Ppal", 2, "Informes del Sistema", "23104", 0, 0)
		GeneraOpciones(23, "2310491", "Seguridad", "ISeguridad", "Ppal", 2, "Informes de Seguridad", "231049", 1, 0)
		GeneraOpciones(23, "23104911", "Usuarios", "IUsuarios", "Ppal", 3, "Informe de Usuarios", "2310491", 1, 0)
		GeneraOpciones(23, "23104912", "Perfiles", "IPerfiles", "Ppal", 3, "Informe de Perfiles", "2310491", 1, 0)
		GeneraOpciones(23, "23104913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "2310491", 1, 0)
		GeneraOpciones(23, "23104914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "2310491", 1, 0)
		GeneraOpciones(23, "23104915", "Permisos Extras Perfil", "IPExPerfil", "Ppal", 3, "Informe de Permisos de Extras X Perfil", "2310491", 1, 0)
		GeneraOpciones(23, "23104916", "Permisos Extras Usuario", "IPExUsuario", "Ppal", 3, "Informe de Permisos de Extras X Usuario", "2310491", 1, 0)
		GeneraOpciones(23, "23104919", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "2310491", 1, 0)

		'
		'Herramientas
		'
		GeneraOpciones(23, "23105", "Herramientas", "Herramientas", "Ppal", -1, "", "23", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "231051", "Usuarios", "HGUsuarios", "Ppal", -1, "", "23105", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310511", "Usuarios", "HUsuarios", "Ppal", -1, "Maestro de Usuarios", "231051", 1, 1, "icon-users4", "Usuarios")
		GeneraOpciones(23, "2310512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", -1, "Permisos X Usuario", "231051", 1, 1, "icon-user-check", "UsuariosPermisos")
		GeneraOpciones(23, "2310513", "Cambio Clave", "HCambioClave", "Ppal", -1, "Cambio de Clave del Usuario Actual", "231051", 1, 0)
		GeneraOpciones(23, "231052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "23105", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "231052", 1, 1, "icon-users2", "Perfiles")
		GeneraOpciones(23, "2310522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "231052", 1, 1, "icon-user-check", "PermisosPerfil")
		GeneraOpciones(23, "2310523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "231052", 1, 1, "icon-users", "UsuariosPerfil")
		GeneraOpciones(23, "2310524", "Cambio Periodo", "HCambioPeriodo", "Ppal", 1, "Cambio Periodo x Perfil", "231052", 1, 0)
		GeneraOpciones(23, "231053", "Administracion", "HGAdministracion", "Ppal", -1, "Administracion", "23105", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310531", "Abrir Periodo", "HuCerrado", "Ppal", -1, "Abrir Periodo Actual", "231053", 1, 0, "icon-primitive-dot", "CambioPeriodo")
		GeneraOpciones(23, "2310532", "Parámetros", "HuParametros", "Ppal", -1, "Parámetros Generales del Sistema", "231053", 1, 0, "icon-hammer-wrench", "ParametrosGenerales")
		GeneraOpciones(23, "2310533", "Parametros Año", "HuParametrosAno", "Ppal", -1, "Parámetros x Año", "231053", 1, 1, "icon-calendar", "ParametrosAño")
		GeneraOpciones(23, "2310534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "231053", 1, 1, "icon-file-spreadsheet", "Formatos")
		GeneraOpciones(23, "2310535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "231053", 1, 0)
		GeneraOpciones(23, "2310536", "Cambio Clave Compañía", "HACAMBIOCC", "Ppal", 1, "Cambio de clave compañias", "231053", 1, 0)
		GeneraOpciones(23, "2310537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "231053", 1, 0)
		GeneraOpciones(23, "2310538", "Copias de Seguridad", "HaCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "231053", 1, 0)
		GeneraOpciones(23, "2310539", "Parámetros Cia", "HuParametrosCia", "Ppal", 3, "Parámetros Generales de la Compañia", "231053", 1, 0)
		GeneraOpciones(23, "23105391", "Parámetros Cron", "HuParametrosCron", "Ppal", 2, "Parámetros Generales de HgiNet Cron", "231053", 1, 0)
		' Interfaz

		GeneraOpciones(23, "231054", "Interfaz", "HGInterfaz", "Ppal", -1, "", "23105", 0, 0, "icon-primitive-dot")
		GeneraOpciones(23, "2310541", "Contabilidad", "HIContabilidad", "Ppal", -1, "Generar Información a la Contabilidad", "231054", 1, 0, "icon-calculator2", "Contabilidad")
		GeneraOpciones(23, "2310542", "Movimiento", "HIMovimiento", "Ppal", -1, "Exportar Movimiento", "231054", 1, 0)
		GeneraOpciones(23, "2310543", "Archivos", "HInterfaz", "Ppal", -1, "Interfaz de archivos", "231054", 1, 0, "icon-files-empty2", "Archivos")
		'
		'Utilitarios
		'
		GeneraOpciones(23, "23106", "Utilitarios", "Utilitarios", "Ppal", 1, "", "23", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "231061", "Conciliación Bancaria", "UGConciliacion", "Ppal", 2, "Conciliación Bancaria", "23106", 0, 1)
		GeneraOpciones(23, "2310611", "Extractos", "UCBExtracto", "Ppal", 2, "Extractos Bancarios", "231061", 1, 1)
		GeneraOpciones(23, "2310612", "Conciliación", "UCBConciliacion", "Ppal", 2, "Conciliación Bancaria", "231061", 1, 0)
		GeneraOpciones(23, "231062", "Tesorería", "UGTesoreria", "Ppal", 1, "Tesorería", "23106", 0, 1)
		GeneraOpciones(23, "2310621", "Pagos Electrónicos", "UTPagos", "Ppal", 3, "Pago Electrónicos", "231062", 1, 0)
		GeneraOpciones(23, "2310622", "Recaudo Empresarial", "URecaudoEmpresarial", "Ppal", 3, "Recaudo Empresarial", "231062", 1, 0)
		GeneraOpciones(23, "2310623", "Programación Pagos", "UProgramacionPagos", "Ppal", 3, "Programación de Pagos a Proveedores", "231062", 1, 1)
		GeneraOpciones(23, "231063", "Utilidades", "UGUTilidades", "Ppal", 1, "Utilidades", "23106", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2310631", "Generales", "UUGenerales", "Ppal", 1, "Utilidades Generales", "231063", 1, 0, "fas fa-pencil-ruler", "UtilidadesGenerales")
		'procesos o consultas dentro de las utilidades
		'GeneraOpciones(1, "23106311", "Inventario Periodos", "UInventarioPeriodos", "", 1, "Inventario Periodos", "2310631", 1, 0)
		'GeneraOpciones(1, "23106312", "Cartera Periodos", "UCarteraPeriodos", "", 1, "Cartera Periodos", "2310631", 1, 0)
		'GeneraOpciones(1, "23106313", "Pedidos Periodos", "UPedidosPeriodos", "Ppal", 1, "Pedidos Periodos", "2310631", 1, 0)
		'GeneraOpciones(1, "23106314", "Bodega Detalle", "UBodegaDetalle", "Ppal", 1, "Bodega Detalle", "2310631", 1, 0)
		'GeneraOpciones(1, "23106315", "Crea Presentacion", "UCreaPresentacion", "Ppal", 1, "Crea Presentacion", "2310631", 1, 0)
		'GeneraOpciones(1, "23106316", "QuitarDV", "UQuitarDV", "Ppal", 1, "Cartera Periodos", "2310631", 1, 0)
		'GeneraOpciones(1, "23106317", "Guardar Periodos", "UGuardarPeriodos", "Ppal", 1, "Guardar Periodos", "2310631", 1, 0)
		'GeneraOpciones(1, "23106318", "Abrir Periodos", "UAbrirPeriodos", "Ppal", 1, "Abrir Periodos", "2310631", 1, 0)
		'GeneraOpciones(1, "23106319", "RecalculaDV", "URecalculaDV", "Ppal", 1, "RecalculaDV", "2310631", 1, 0)
		GeneraOpciones(1, "231063110", "Quita Espacios", "UQuitaEspacios", "Ppal", 1, "Quita Espacios", "2310631", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(1, "231063111", "Crea Lotes", "UCreaLotes", "Ppal", 1, "Crea Lotes", "2310631", 1, 0)
		'GeneraOpciones(1, "231063112", "Abrir Cajon", "UAbrirCajon", "Ppal", 1, "AbrirCajon", "2310631", 1, 0)
		'GeneraOpciones(1, "231063113", "Crea Dependencias", "UCreaDependencias", "Ppal", 1, "CreaDependencias", "2310631", 1, 0)
		'GeneraOpciones(1, "231063114", "Quita Espacios Bodega", "UQuitaEspaciosBodega", "Ppal", 1, "Quita Espacios Bodega", "2310631", 1, 0)
		'GeneraOpciones(1, "231063115", "Eliminar Documentos Factura E", "UEliminarDocumentosFacturaE", "Ppal", 1, "Eliminar Documentos Factura E", "2310631", 1, 0)
		'GeneraOpciones(1, "231063116", "Exportar Saldos Iniciales Inventarios", "UExportarSaldosII", "Ppal", 1, "Exportar Saldos Iniciales Inventarios", "2310631", 1, 0)
		'GeneraOpciones(1, "231063117", "Exportar Saldos Iniciales CXC", "UExportarSaldosICXC", "Ppal", 1, "Exportar Saldos Iniciales CXC", "2310631", 1, 0)
		'GeneraOpciones(1, "231063118", "Exportar Saldos Iniciales CxP", "UExportarSaldosICxP", "Ppal", 1, "Exportar Saldos Iniciales CxP", "2310631", 1, 0)
		'GeneraOpciones(1, "231063119", "Elimina historico de Movimiento", "UEliminaHistoricoM", "Ppal", 1, "Elimina historico de Movimiento", "2310631", 1, 0)
		'GeneraOpciones(1, "231063120", "Desconectar Usuarios", "UDesconectarUsuarios", "Ppal", 1, "Desconectar Usuarios", "2310631", 1, 0)
		'GeneraOpciones(1, "231063121", "Elimina Documentos Temporales", "UEliminaDocumentosTmp", "Ppal", 1, "Elimina Documentos Temporales", "2310631", 1, 0)
		'GeneraOpciones(1, "231063122", "Crea Cuota Generica", "UCreaCuotas", "Ppal", 1, "Crea Cuota Generica", "2310631", 1, 0)

		GeneraOpciones(23, "2310632", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Datos en tablas de movimiento", "231063", 1, 0)
		GeneraOpciones(23, "2310633", "Transporte Datos", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "231063", 1, 0)
		GeneraOpciones(23, "2310634", "Activar", "UActivaDocumentos", "Ppal", 1, "Activación de Documentos", "231063", 1, 0, "icon-switch", "Activar")
		GeneraOpciones(23, "2310635", "Asignar Precios", "UAsingnarPreciosVenta", "Ppal", 2, "Asignar Precios de Venta", "231063", 1, 0)
		GeneraOpciones(23, "2310636", "Genera Novedades", "UPedidos", "Ppal", 3, "Generación de Novedades", "231063", 1, 0)
		GeneraOpciones(23, "2310637", "Admon turno", "UAdmonTurno", "Ppal", 3, "Administracion de turno", "231063", 1, 0)
		GeneraOpciones(23, "2310638", "Mvto Caja", "UMovCaja", "Ppal", 3, "Movimientos de caja", "231063", 1, 0)
		GeneraOpciones(23, "2310639", "Rango Intereses", "URangoIntereses", "Ppal", 3, "Control Rango Intereses", "231063", 1, 0)
		GeneraOpciones(23, "231064", "Intercambio de Datos", "UGIntercambioDatos", "Ppal", 3, "Intercambio De Datos", "23106", 0, 0)
		GeneraOpciones(23, "2310641", "Documentos Edi", "UIEdi", "Ppal", 3, "Documentos Edi", "231064", 1, 0)
		GeneraOpciones(23, "2310642", "Documentos Wap", "UIWap", "Ppal", 3, "Documentos Wap", "231064", 1, 0)
		GeneraOpciones(23, "2310643", "Envio Cartera", "UICartera", "Ppal", 3, "Envio Cartera", "231064", 1, 0)
		GeneraOpciones(23, "231065", "Cuadro de Mando", "UGCuadroMando", "Ppal", 3, "Cuadro de Mando", "23106", 0, 1)
		GeneraOpciones(23, "2310651", "Indicadores", "UCMIndicadores", "Ppal", 3, "Indicadores", "231065", 1, 1)
		GeneraOpciones(23, "2310652", "Medicion", "UCMMedicion", "Ppal", 3, "Medicion", "231065", 1, 1)
		GeneraOpciones(23, "2310653", "Analisis", "UCMAnalisis", "Ppal", 3, "Analisis", "231065", 1, 0)
		GeneraOpciones(23, "2310654", "Acciones", "AAcciones", "Ppal", 3, "Registros de Acciones (Correctivas, preventivas, mejora, etc)", "231065", 1, 1)

		' 
		'CRM
		'
		GeneraOpciones(23, "23107", "CRM", "Crm", "Ppal", 2, "", "23", 0, 1)
		GeneraOpciones(23, "231070", "Maestros CRM", "CGMaestrosCrm", "Ppal", 3, "Maestros CRM", "23107", 0, 1)
		GeneraOpciones(23, "2310701", "Areas", "CrmAreas", "Ppal", 3, "Areas de agrupamiento de los usuarios", "231070", 1, 1)
		GeneraOpciones(23, "2310702", "Tipos de Casos", "CrmTipoEvento", "Ppal", 3, "Tipos de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310703", "Actividades de Casos", "CrmActividades", "Ppal", 3, "Actividades de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310704", "Diagnósticos de Casos", "CrmDiagnostico", "Ppal", 3, "Diagnósticos de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310705", "Estados", "CrmEstados", "Ppal", 3, "Estados de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310706", "Referencias de Casos", "CrmReferencia", "Ppal", 3, "Referencias de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310707", "Causas", "CrmCausas", "Ppal", 3, "Causas de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310708", "Versiones", "AVersiones", "Ppal", 3, "Versiones de Casos", "231070", 1, 1)
		GeneraOpciones(23, "2310709", "Proveedores", "ACompetidores", "Ppal", 3, "Proveedores", "231070", 1, 1)

		GeneraOpciones(23, "23107010", "Fuentes", "AFuentes", "Ppal", 3, "Fuentes", "231070", 1, 1)
		GeneraOpciones(23, "23107011", "Resultados", "AResultados", "Ppal", 3, "Maestro de Resultados", "231070", 1, 1)
		GeneraOpciones(23, "23107012", "MarcasRef", "AMarcasRef", "Ppal", 3, "Maestro de Marcas de Referencias", "231070", 1, 1)
		GeneraOpciones(23, "23107013", "LineasRef", "ALineasRef", "Ppal", 3, "Maestro de Lineas de Referencias", "231070", 1, 1)
		GeneraOpciones(23, "23107014", "Niveles", "ANiveles", "Ppal", 3, "Maestro de Niveles", "231070", 1, 1)
		GeneraOpciones(23, "23107015", "Oportunidad Edades", "AOportunidadEdades", "Ppal", 3, "Maestro de Oportunidad Edades", "231070", 1, 1)
		GeneraOpciones(23, "23107016", "Oportunidad Presupuesto", "AOportunidadPresupuesto", "Ppal", 3, "Maestro de Oportunidad Presupuesto", "231070", 1, 1)
		GeneraOpciones(23, "23107017", "parametro 1 ", "ACrmParametro1", "Ppal", 3, "Maestro parametro1 CRM", "231070", 1, 1)
		GeneraOpciones(23, "23107018", "parametro 2 ", "ACrmParametro2", "Ppal", 3, "Maestro parametro2 CRM", "231070", 1, 1)
		GeneraOpciones(23, "23107019", "parametro 3 ", "ACrmParametro3", "Ppal", 3, "Maestro parametro2 CRM", "231070", 1, 1)
		GeneraOpciones(23, "23107020", "Descuentos ", "ACrmDescuentos", "Ppal", 3, "Maestro de Descuentos", "231070", 1, 1)
		GeneraOpciones(23, "23107021", "Campañas correos", "ACampanias", "Ppal", 3, "Maestro de Campañas correo", "231070", 1, 0)
		GeneraOpciones(23, "23107022", "Campañas SMS", "ACampaniasSms", "Ppal", 3, "Maestro de Campañas SMS", "231070", 1, 0)

		GeneraOpciones(23, "231071", "Servicio", "CGServicio", "Ppal", 3, "Servicio", "23107", 0, 1)
		GeneraOpciones(23, "2310711", "Contratos", "USContratos", "Ppal", 3, "Contratos de Terceros", "231071", 1, 1)
		GeneraOpciones(23, "2310712", "Casos", "USRegistroCaso", "Ppal", 3, "Casos o Eventos x Tercero", "231071", 1, 1)
		GeneraOpciones(23, "2310713", "Consulta Casos", "USConsultaCaso", "Ppal", 3, "Consulta y edición de Casos", "231071", 1, 0)
		GeneraOpciones(23, "2310714", "Agenda", "USAgenda", "Ppal", 3, "Agenda de Citas", "231071", 1, 1)
		GeneraOpciones(23, "2310715", "CDR", "USCDR", "Ppal", 3, "Call Detail Record", "231071", 1, 0)
		GeneraOpciones(23, "231072", "Gestión Comercial", "CGGestionComercial", "Ppal", 3, "Gestión Comercial", "23107", 0, 1)
		GeneraOpciones(23, "2310721", "Oportunidades", "CGCOportunidades", "Ppal", 3, "Oportunidades de Negocio", "231072", 1, 1)
		GeneraOpciones(23, "2310722", "Gestion Terceros", "CGCGestionTerceros", "Ppal", 3, "Gestión de Terceros", "231072", 1, 1)
		GeneraOpciones(23, "2310723", "Tipo Encuestas", "ATipoEncuestas", "Ppal", 3, "Tipo Encuestas", "231072", 1, 0)
		GeneraOpciones(23, "2310724", "Parametrización Puntos", "CGPuntos", "Ppal", 3, "Parametrización de Puntos", "231072", 1, 1)
		GeneraOpciones(23, "2310725", "Ofertas", "CGOfertas", "Ppal", 3, "Ofertas", "231072", 1, 1)
		GeneraOpciones(23, "231073", "Visor Gerencial", "CGVisorGerencial", "Ppal", 2, "Visor Gerencial", "23107", 0, 0)
		GeneraOpciones(23, "2310731", "Visor Gerencial", "UFVisorGerencial", "Ppal", 2, "Consulta y Graficación de Movimientos", "231073", 1, 0)
		GeneraOpciones(23, "2310732", "HgiNet Excel", "UFExcel", "Ppal", 3, "Archivos Excel Con Funciones HgiNet", "231073", 1, 0)
		GeneraOpciones(23, "231074", "Gestión Documental", "CGGestionDocumental", "Ppal", 3, "Gestión Documental", "23107", 0, 1)
		GeneraOpciones(23, "2310741", "Documentos", "UGestionDocumental", "Ppal", 3, "Gestión de Documentos", "231074", 1, 1)
		GeneraOpciones(23, "2310742", "Clases", "AClasesDoc", "Ppal", 3, "Clases de Documento", "231074", 1, 1)
		GeneraOpciones(23, "2310743", "Tipos", "ATiposDoc", "Ppal", 3, "Tipos de Documento", "231074", 1, 1)
		GeneraOpciones(23, "231075", "Gestión Correos", "GGestionCorreos", "Ppal", 3, "Gestión Correos", "23107", 0, 0)
		GeneraOpciones(23, "2310751", "Correos", "BCorreos", "Ppal", 3, "Correos", "231075", 1, 0)
		GeneraOpciones(23, "2310752", "SMS", "BSms", "Ppal", 3, "SMS", "231075", 1, 0)

		'Opciones.idOpcion = "10752"
		'Opciones.nOpcion = "Correos Bloq"
		'Opciones.nControl = "BCorreosBloq"
		'Opciones.nMenu = "Ppal"
		'Opciones.nEdicion = 3
		'Opciones.ndescripcion = "Correos Bloqueados"
		'Opciones.OpcionPadre = "1075"
		'Opciones.IdImagen = 1
		'CrearOpcion(Opciones)
		'
		'P.H
		'
		GeneraOpciones(23, "23108", "P.H", "Ph", "Ppal", 3, "", "23", 0, 1)
		GeneraOpciones(23, "231081", "General", "PHGGeneral", "Ppal", 3, "Opciones Generales de Propiedad Horizontal", "23108", 0, 1)
		GeneraOpciones(23, "2310811", "Inmuebles", "PHInmuebles", "Ppal", 3, "Inmuebles o locales", "231081", 1, 1)
		GeneraOpciones(23, "2310812", "Horarios", "PHHorarios", "Ppal", 3, "Apertura y Cumplimiento de Horarios", "231081", 1, 1)
		GeneraOpciones(23, "2310813", "Facturación", "PHFacturacion", "Ppal", 3, "Parámetros de Facturación", "231081", 1, 1)
		GeneraOpciones(23, "2310814", "Novedades", "PHNovedades", "Ppal", 3, "Novedades de Facturación", "231081", 1, 1)
		GeneraOpciones(23, "2310815", "Generar Documentos", "PHDocumentos", "Ppal", 3, "Generación de Documentos P.H", "231081", 1, 1)
		GeneraOpciones(23, "231082", "Asamblea", "PHGAsamblea", "Ppal", 3, "Manejo de Asamblea", "23108", 0, 1)
		GeneraOpciones(23, "2310821", "Registro", "PHAsamblea", "Ppal", 3, "Registro de Asambleas", "231082", 1, 1)
		GeneraOpciones(23, "2310822", "Quorum", "PHQuorum", "Ppal", 3, "Consulta de Quorom", "231082", 1, 0)
		GeneraOpciones(23, "2310823", "Votaciones", "PHVotaciones", "Ppal", 3, "Votaciones", "231082", 1, 1)


		'DIAN
		GeneraOpciones(23, "23500", "Reportes", "Reportes", "Ppal", -1, "", "23", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "235001", "Reportes", "Reportes", "Ppal", -1, "Reportes", "23500", 0, 1, "icon-primitive-dot")
		GeneraOpciones(23, "2350011", "Consulta Reportes", "Reportes", "Ppal", -1, "Consulta Reportes", "235001", 1, 1, "icon-file-spreadsheet", "Reportes")
		GeneraOpciones(23, "2350012", "Maestro de Reportes", "Reportes", "Ppal", 1, "Maestro de Reportes", "235001", 1, 1, "icon-file-spreadsheet", "ReportesConsulta")



		Return OpcionesVersion
	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Contable
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Function OpcionesHgiNetContableHappgi() As OpcionesHgi()

		Dim Opciones As OpcionesHgi = Nothing

		GeneraOpciones(0, "0", "Opciones", "Opciones", "Ppal", -1, "", "0", 0, 1)
		GeneraOpciones(24, "24", "Happgi Contable", "HgiNetContable", "Ppal", -1, "", "0", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "24201", "Archivos", "Archivos", "Ppal", -1, "", "24", 0, 1, "icon-primitive-dot")

		'
		'GRUPO DE MAESTROS
		'
		GeneraOpciones(24, "242011", "Maestros", "AGMaestros", "Ppal", -1, "", "24201", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420111", "Plan de Cuentas", "APlanContable", "Ppal", -1, "Maestro PUC", "242011", 1, 1, "icon-file-text3", "PlanContable")
		'GeneraOpciones(24, "2420112", "Areas", "AAreas", "Ppal", 1, "Maestro para categorizar los movimientos", "242011", 1, 1)
		'GeneraOpciones(24, "2420113", "Sucursales", "ASucursales", "Ppal", 1, "Maestro para categorizar movimientos", "242011", 1, 1)
		'GeneraOpciones(24, "2420114", "Centro de Costos", "ACCosto", "Ppal", 1, "Maestro para categorizar movimientos", "242011", 1, 1)
		'GeneraOpciones(24, "2420115", "Sub Centro de Costos", "ASubCCosto", "Ppal", 1, "Maestro para categorizar movimientos", "242011", 1, 1)
		GeneraOpciones(24, "2420116", "Grupos Contables", "AGruposC", "Ppal", -1, "Maestro para categorizar movimientos", "242011", 1, 1)
		GeneraOpciones(24, "2420117", "Ciudades", "ACiudades", "Ppal", -1, "Maestro para categorizar movimientos", "242011", 1, 1, "icon-city", "Ciudades")
		'GeneraOpciones(24, "2420118", "Bancos", "ABancos", "Ppal", 3, "Maestro de Bancos", "242011", 1, 1)
		'GeneraOpciones(24, "2420119", "Estados", "CrmEstados", "Ppal", 3, "Estados de Casos", "242011", 1, 0)

		'
		'GRUPO DE TERCEROS
		'
		GeneraOpciones(24, "242012", "Terceros", "AGTerceros", "Ppal", -1, "", "24201", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420121", "Terceros", "ATerceros", "Ppal", -1, "Maestro de Terceros", "242012", 1, 1, "fas fa-people-carry", "Terceros")
		'If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
		'	GeneraOpciones(24, "242012101", "CupoCredito", "CupoCredito", "CupoCredito", 1, "CupoCredito", "2420121", 2, 0)
		'	GeneraOpciones(24, "242012102", "Descuento", "Descuento", "Descuento", 1, "Descuento", "2420121", 2, 0)
		'	GeneraOpciones(24, "242012103", "Plazo", "Plazo", "Plazo", 1, "Plazo", "2420121", 2, 0)
		'	GeneraOpciones(24, "242012104", "Precios", "Precios", "Precios", 1, "Precios", "2420121", 2, 0)
		'End If

		GeneraOpciones(24, "2420122", "Grupos Contables", "AGruposContables", "Ppal", -1, "Maestro de Grupos Contables", "242012", 1, 1, "icon-calculator2", "GruposContables")

		'
		'Configuración
		'
		GeneraOpciones(24, "242013", "Configuración", "AGConfiguracion", "Ppal", -1, "", "24201", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420131", "Empresas", "AEmpresas", "Ppal", -1, "Maestro de Empresas", "242013", 1, 1, "icon-office", "Empresas")
		GeneraOpciones(24, "2420132", "Calendario", "ACalendario", "Ppal", -1, "Calendario del Sistema", "242013", 1, 1, "fas fa-calendar-alt", "Calendario")
		GeneraOpciones(24, "2420133", "Comprobantes", "AComprobantes", "Ppal", -1, "Maestro de Comprobantes", "242013", 1, 1, "icon-tab", "Comprobantes")

		'
		'Activos Fijos
		'
		'GeneraOpciones(24, "242014", "ActivosFijos", "AGActivosFijos", "Ppal", 1, "", "24201", 0, 1)
		'GeneraOpciones(24, "2420141", "Activos", "AActivos", "Ppal", 3, "Maestro de Activos", "242014", 1, 1)
		'GeneraOpciones(24, "2420142", "Grupos Activos", "AGruposActivos", "Ppal", 1, "Maestro de Grupos Activos", "242014", 1, 1)
		'GeneraOpciones(24, "2420143", "Parametro 1", "AActParametro1", "Ppal", 3, "Maestra de parametro 1", "242014", 1, 1)
		'GeneraOpciones(24, "2420144", "Ubicaciones", "AUbicaciones", "Ppal", 3, "Maestra de Ubicaciones", "242014", 1, 1)

		'
		'
		GeneraOpciones(24, "24202", "Movimientos", "Movimientos", "Ppal", -1, "", "24", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "242021", "Movimientos", "MGMovimientos", "Ppal", -1, "", "24202", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420211", "Documentos", "MDocumentos", "Ppal", -1, "Movimiento de Documentos", "242021", 1, 1, "fas fa-file-invoice-dollar", "ConDocumentos")
		'GeneraOpciones(24, "2420212", "Consulta", "MDocConsulta", "Ppal", 3, "Consulta de Movimiento", "242021", 1, 0)
		'GeneraOpciones(24, "242022", "Utilidades", "MGUtilidades", "Ppal", 1, "", "24202", 0, 0)
		'GeneraOpciones(24, "2420221", "Presupuesto", "MPresupuesto", "Ppal", 3, "Presupuesto Contable", "242022", 1, 0)
		'GeneraOpciones(24, "2420222", "Certificados", "MCertificados", "Ppal", 3, "Certificados de Retención", "242022", 1, 0)

		'
		'PROCESOS
		'
		GeneraOpciones(24, "24203", "Procesos", "Procesos", "Ppal", -1, "", "24", 0, 0, "icon-primitive-dot")
		GeneraOpciones(24, "242031", "Generales", "PGenerales", "Ppal", -1, "Procesos Generales", "24203", 1, 0, "icon-primitive-dot")
		GeneraOpciones(24, "2420311", "Actualiza Movimiento", "PActMovimiento", "Ppal", -1, "Actualiza Movimiento Contable", "242031", 1, 0, "icon-loop3", "ActualizaMovimiento")
		'GeneraOpciones(24, "2420312", "Indirectos", "PIndirectos", "Ppal", 1, "Generación de Indirectos", "242031", 1, 0)
		'GeneraOpciones(24, "2420313", "Distribución Costo", "PDistribucionCosto", "Ppal", 3, "Proceso de Distribución de Costo", "242031", 1, 0)
		'GeneraOpciones(24, "2420314", "Depreciación", "PDepreciacion", "Ppal", 3, "Genera Depreciación de Activos", "242031", 1, 0)
		'GeneraOpciones(24, "2420315", "Diferidos", "PDiferidos", "Ppal", 1, "Genera Diferidos", "242031", 1, 0)
		'GeneraOpciones(24, "2420316", "Distribución de Valores", "PDistValores", "Ppal", 1, "Distribuye Valores", "242031", 1, 0)
		GeneraOpciones(24, "2420317", "Cierre Anual", "PCierreAnual", "Ppal", -1, "Genera Cierre Anual", "242031", 1, 0, "icon-lock5", "CierreAnual")
		'GeneraOpciones(24, "2420318", "Retiro de Activos", "PRetiroActivos", "Ppal", 3, "Retiro de Activos", "242031", 1, 0)
		'GeneraOpciones(24, "2420319", "Cruce", "PCruce", "Ppal", 3, "Cruce de Saldo de cuentas", "242031", 1, 0)
		'GeneraOpciones(24, "242032", "Otros", "POtros", "Ppal", 1, "Otros Procesos", "24203", 1, 0)
		'      GeneraOpciones(24, "2420321", "Apertura", "PApertura", "Ppal", 1, "Proceso de Apertura NIIF", "242032", 1, 0)

		'      Opciones.idOpcion = "2420322"
		'Opciones.nOpcion = "Instrumentos Financieros"
		'Opciones.nControl = "PInstrumentosF"
		'Opciones.nMenu = "Ppal"
		'Opciones.nEdicion = 1
		'Opciones.ndescripcion = "Instrumentos Financieros"
		'Opciones.OpcionPadre = "242032"
		'Opciones.IdImagen = 1
		''CrearOpcion(Opciones)


		'
		'INFORMES
		'
		GeneraOpciones(24, "24204", "Informes", "Informes", "Ppal", -1, "Informes", "24", 0, 0, "icon-primitive-dot")

		'
		'Informes de Maestros
		'
		GeneraOpciones(24, "242041", "Generales", "IGGenerales", "Ppal", -1, "", "24204", 0, 0, "icon-primitive-dot")
		GeneraOpciones(24, "2420411", "Maestros", "IMaestros", "Ppal", -1, "Informes Maestros", "242041", 1, 0)
		GeneraOpciones(24, "24204111", "Terceros", "ITerceros", "Ppal", -1, "Terceros", "2420411", 1, 0)
		GeneraOpciones(24, "24204112", "Plan Contable", "IPlanContable", "Ppal", -1, "Plan Contable", "2420411", 1, 0)
		'GeneraOpciones(24, "24204113", "Activos Fijos", "IActivosFijos", "Ppal", 1, "Maestro de Activos Fijos", "2420411", 1, 0)
		GeneraOpciones(24, "2420412", "Informes Contables", "IContables", "Ppal", -1, "Informes Contables", "242041", 1, 0, "icon-file-presentation", "InformesContables")
		GeneraOpciones(24, "24204121", "Balance de Prueba", "IBalancedePrueba", "Ppal", -1, "Balance de Prueba", "2420412", 1, 0, "icon-primitive-dot")
		GeneraOpciones(24, "24204122", "Auxiliar", "IAuxiliar", "Ppal", -1, "Auxiliar", "2420412", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(24, "24204123", "Comprobante Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Diario", "2420412", 1, 0)
		'GeneraOpciones(24, "24204124", "Inventario y Balance", "IInventarioyBalance", "Ppal", 1, "Inventario y Balance", "2420412", 1, 0)
		'GeneraOpciones(24, "24204125", "Libro Mayor", "ILibroMayor", "Ppal", 1, "Libro Mayor", "2420412", 1, 0)
		'GeneraOpciones(24, "24204126", "Caja Diario", "ICajaDiario", "Ppal", 1, "Caja Diario", "2420412", 1, 0)
		'GeneraOpciones(24, "24204127", "Cuenta y Razon", "ICuentayRazon", "Ppal", 1, "Cuenta y Razon", "2420412", 1, 0)

		'ADMINISTRATIVOS

		'      GeneraOpciones(24, "2420413", "Informes Administrativos", "IAdministrativos", "Ppal", 1, "Informes Administrativos", "242041", 1, 0)
		'GeneraOpciones(24, "24204131", "Documentos", "IDocumentos", "Ppal", 1, "Documentos", "2420413", 1, 0)
		'GeneraOpciones(24, "24204132", "Documentos Año", "IDocumentosAño", "Ppal", 1, "Documentos Año", "2420413", 1, 0)
		'GeneraOpciones(24, "24204133", "Activos Fijos", "IActivosFijos", "Ppal", 3, "Activos Fijos", "2420413", 1, 0)
		'GeneraOpciones(24, "24204134", "Diferidos", "IDiferidos", "Ppal", 1, "Diferidos", "2420413", 1, 0)
		'GeneraOpciones(24, "24204135", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "2420413", 1, 0)
		'GeneraOpciones(24, "24204136", "Hojas Registrados", "IHojasRegistrados", "Ppal", 1, "Hojas Registrados", "2420413", 1, 0)
		'GeneraOpciones(24, "24204137", "Saldos por Edades", "ISaldosXEdades", "Ppal", 1, "Informe de Saldos X edades", "2420413", 1, 0)
		GeneraOpciones(24, "2420414", "Informes Tributarios", "ITributarios", "Ppal", -1, "Informes Tributarios", "242041", 1, 0, "icon-stats-growth", "InformesTributarios")
		GeneraOpciones(24, "24204141", "Bases", "IBases", "Ppal", -1, "IBases", "2420414", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(24, "24204142", "Certificado de RF a titulo de Renta", "ICertificadodeRFatitulodeRenta", "Ppal", 1, "Certificado de Retención en la Fuente a titulo de Renta", "2420414", 1, 0)
		'GeneraOpciones(24, "24204143", "Certificado de RF a titulo de impuesto a las ventas", "ICertificadodeRFatitulodeimpuestoalasventas", "Ppal", 1, "Certificado de Retención en la fuenta a titulo de impuesto a las ventas", "2420414", 1, 0)
		'GeneraOpciones(24, "24204144", "Certificado de Retención de ICA", "ICertificadodeRetencióndeICA", "Ppal", 1, "Certificado de Retención de ICA", "2420414", 1, 0)
		''Informe.CboInforme.Properties.Items.Add("Certificado de Retención de ICA")
		'GeneraOpciones(24, "2420415", "Generador de Reportes", "IGenerador", "Ppal", 2, "Generador de Reportes", "242041", 1, 0)

		' Informes Seguridad

		'      GeneraOpciones(24, "242049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "24204", 0, 0)
		'GeneraOpciones(24, "2420491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "242049", 1, 0)
		'GeneraOpciones(24, "24204911", "Usuarios", "IUsuarios", "Ppal", 3, "Informe de Usuarios", "2420491", 1, 0)
		'GeneraOpciones(24, "24204912", "Perfiles", "IPerfiles", "Ppal", 3, "Informe de Perfiles", "2420491", 1, 0)
		'GeneraOpciones(24, "24204913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "2420491", 1, 0)
		'GeneraOpciones(24, "24204914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "2420491", 1, 0)
		'GeneraOpciones(24, "24204915", "Auditoria", "IAuditoria", "Ppal", 1, "Auditoria", "2420491", 1, 0)

		'
		'Herramientas
		'
		GeneraOpciones(24, "24205", "Herramientas", "Herramientas", "Ppal", -1, "", "24", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "242051", "Usuarios", "HGUsuarios", "Ppal", -1, "", "24205", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420511", "Usuarios", "HUsuarios", "Ppal", -1, "Maestro de Usuarios", "242051", 1, 1, "icon-users4", "Usuarios")
		GeneraOpciones(24, "2420512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", -1, "Permisos x Usuario", "242051", 1, 1, "icon-user-check", "UsuariosPermisos")
		'GeneraOpciones(24, "2420513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "242051", 1, 0)
		GeneraOpciones(24, "242052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "24205", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "242052", 1, 1, "icon-users2", "Perfiles")
		GeneraOpciones(24, "2420522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "242052", 1, 1, "icon-user-check", "PermisosPerfil")
		GeneraOpciones(24, "2420523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "242052", 1, 1, "icon-users", "UsuariosPerfil")
		GeneraOpciones(24, "242053", "Administracion", "HGAdministracion", "Ppal", -1, "", "24205", 0, 1, "icon-primitive-dot")
		GeneraOpciones(24, "2420531", "Abrir Periodo", "HuCerrado", "Ppal", -1, "Abrir Periodo Actual", "242053", 1, 0, "icon-primitive-dot", "CambioPeriodo")
		GeneraOpciones(24, "2420532", "Parámetros", "HuParametros", "Ppal", -1, "Parámetros Generales del Sistema", "242053", 1, 1, "icon-hammer-wrench", "ParametrosGenerales")
		GeneraOpciones(24, "2420533", "Parámetros Año", "HuParametrosAno", "Ppal", -1, "Parámetros x Año", "242053", 1, 1, "icon-calendar", "ParametrosAño")
		GeneraOpciones(24, "2420534", "Formatos", "HaFormatos", "Ppal", -1, "Formatos de impresión de documentos", "242053", 1, 0, "icon-file-spreadsheet", "Formatos")
		GeneraOpciones(24, "2420535", "Auditoría", "HaAuditoria", "Ppal", -1, "Auditoría del Sistema", "242053", 1, 0)
		'GeneraOpciones(24, "2420536", "Cambio Clave Compañía", "HaCambioCC", "Ppal", 1, "Cambio Clave Compañía", "242053", 1, 0)
		'GeneraOpciones(24, "2420537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "242053", 1, 0)
		'GeneraOpciones(24, "2420538", "Copias de Seguridad", "HaCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "242053", 1, 0)
		GeneraOpciones(24, "242054", "Datos Externos", "HGDatosExternos", "Ppal", 1, "", "24205", 0, 0, "icon-primitive-dot")
		'GeneraOpciones(24, "2420541", "Importar", "HEImportar", "Ppal", 1, "", "242054", 1, 0)
		GeneraOpciones(24, "2420542", "Archivos", "HInterfaz", "Ppal", 1, "", "242054", 1, 0, "icon-files-empty2", "Archivos")
		'GeneraOpciones(24, "242055", "Generales", "HGGenerales", "Ppal", 1, "", "24205", 0, 0)
		'GeneraOpciones(24, "2420551", "Reportes", "AInformes", "Ppal", 1, "Maestro de Reportes", "242055", 1, 0)
		'GeneraOpciones(24, "2420552", "Generador de Reportes", "HGGeneradorRep", "Ppal", 1, "Generados de Reportes", "242055", 1, 0)

		'
		'Utilitarios
		'  
		'GeneraOpciones(24, "24206", "Utilitarios", "Utilitarios", "Ppal", 1, "", "24", 0, 0)
		'GeneraOpciones(24, "242061", "Generales", "UGGenerales", "Ppal", 1, "Utilidades Generales", "24206", 0, 0)
		'GeneraOpciones(24, "2420611", "Visor Contable", "UGVisorContable", "Ppal", 3, "Visor Contable", "24206", 1, 0)
		'GeneraOpciones(24, "2420612", "ConciliacionAdm", "UGConciliacionAdm", "Ppal", 3, "oncilia Informacion Administrativa y contable", "242061", 1, 0)
		'GeneraOpciones(24, "2420613", "HgiNetExcel", "UFExcel", "Ppal", 3, "HgiNetExcel", "242061", 1, 0)
		'GeneraOpciones(24, "242062", "Medios Magneticos", "UGMediosM", "Ppal", 2, "Medios Magneticos", "24206", 0, 0)
		'GeneraOpciones(24, "2420621", "Definicion", "UMDefinicion", "Ppal", 2, "Definición de los medios magneticos", "242062", 1, 0)
		'GeneraOpciones(24, "2420622", "Generacion", "UMGeneracion", "Ppal", 2, "Generación de la información Exogena", "242062", 1, 0)
		'GeneraOpciones(24, "2420623", "Formatos", "AMMFormatos", "Ppal", 2, "Formatos de Medios Magneticos", "242062", 1, 0)
		'GeneraOpciones(24, "2420624", "Conceptos", "AMMConceptos", "Ppal", 2, "Conceptos de Medios Magneticos", "242062", 1, 0)
		'GeneraOpciones(24, "242063", "Utilidades", "UGUtilidades", "Ppal", 2, "Utilidades", "24206", 0, 0)
		'GeneraOpciones(24, "2420631", "Generales", "UUGenerales", "Ppal", 2, "Utilidades Generales", "242063", 1, 0)
		'GeneraOpciones(24, "2420632", "Consolidar", "UConsolidar", "Ppal", 3, "Consolidar Empresas", "242063", 1, 0)
		'GeneraOpciones(24, "2420633", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Datos en tablas de movimiento", "242063", 1, 0)
		'GeneraOpciones(24, "2420634", "Indicadores", "UIndicadores", "Ppal", 3, "Maestro de Indicadores", "242063", 1, 0)
		'GeneraOpciones(24, "2420635", "Mediciones", "UMediciones", "Ppal", 3, "Captura de Indicadores", "242063", 1, 0)
		'GeneraOpciones(24, "2420636", "TransporteDatos", "UCTransporteDatos", "Ppal", 3, "Transporte de Datos", "242063", 1, 0)
		'GeneraOpciones(24, "2420637", "Activar", "UCActivarFormato", "Ppal", 2, "Activar", "242063", 1, 0)
		'GeneraOpciones(24, "242064", "Conciliación Bancaria", "UGConciliacion", "Ppal", 3, "Conciliación Bancaria", "24206", 0, 0)
		'GeneraOpciones(24, "2420641", "Extractos", "UCBExtracto", "Ppal", 3, "Extractos Bancarios", "242064", 1, 0)
		'GeneraOpciones(24, "2420642", "Conciliación", "UCBConciliacion", "Ppal", 3, "Conciliación Bancaria", "242064", 1, 0)

		'OpcionesServiciosWebConta()
		Return OpcionesVersion
	End Function



	Private Shared Function OpcionesHgiNetNominaHappgi() As OpcionesHgi()


		Dim Opciones As OpcionesHgi = Nothing

		GeneraOpciones(0, "0", "Opciones", "Opciones", "Ppal", -1, "", "0", 0, 1)
		GeneraOpciones(25, "25", "Happgi Nomina", "HgiNetNomina", "Ppal", -1, "", "0", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "25301", "Archivos", "Archivos", "Ppal", -1, "", "25", 0, 1, "icon-primitive-dot")

		'
		'GRUPO DE MAESTROS
		'
		GeneraOpciones(25, "253011", "Maestros", "AGMaestros", "Ppal", -1, "", "25301", 0, 1, "icon-primitive-dot")
		'GeneraOpciones(25, "2530111", "Sucursales", "ASucursales", "Ppal", 1, "Maestro de Sucursales", "253011", 1, 1, "icon-location4", "Sucursales")
		'GeneraOpciones(25, "2530112", "Centros de Costo", "ACCostos", "Ppal", 1, "Maestro de Centros de Costo", "253011", 1, 1, "icon-cash", "CentrosCostos")
		'GeneraOpciones(25, "2530113", "SubCentros de Costo", "ASubCCostos", "Ppal", 1, "Maestro de SubCentros de Costo", "253011", 1, 1, "icon-coin-dollar", "SubCentrosCostos")
		'      GeneraOpciones(25, "2530114", "Cargos", "ACargos", "Ppal", 1, "Maestro de Cargos", "253011", 1, 1)
		'GeneraOpciones(25, "2530115", "Instituciones", "AInstituciones", "Ppal", 1, "Maestro de Instituciones", "253011", 1, 1)
		'GeneraOpciones(25, "2530116", "Títulos", "ATitulos", "Ppal", 1, "Maestro de Títulos", "253011", 1, 1)
		'GeneraOpciones(25, "2530117", "Turnos", "ATurnos", "Ppal", 1, "Maestro de Turnos de Labor", "253011", 1, 1, "icon-alarm", "Turnos")
		GeneraOpciones(25, "2530118", "Empleados", "AEmpleados", "Ppal", -1, "Maestro de Empleados", "253011", 1, 1, "icon-user", "Empleados")
		'GeneraOpciones(25, "2530119", "Evaluación", "AEvaluacion", "Ppal", 3, "Maestro de Evaluación", "253011", 1, 1)
		'GeneraOpciones(25, "25301191", "Diagnosticos", "ADiagnostico", "Ppal", 3, "Maestro de Diagnósticos", "253011", 1, 1)
		'GeneraOpciones(25, "25301192", "Puesto", "APuesto", "Ppal", 3, "Maestro de Puesto", "253011", 1, 1)
		'GeneraOpciones(25, "25301193", "Escolaridad", "AEscolaridad", "Ppal", 3, "Maestro de Escolaridad", "253011", 1, 1)
		'GeneraOpciones(25, "25301194", "Dotaciones", "ADotaciones", "Ppal", 3, "Maestro de Dotaciones", "253011", 1, 1)

		'
		'GRUPO DE PARAFISCALES
		'
		'      GeneraOpciones(25, "253012", "Parafiscales", "AGParafiscales", "Ppal", 1, "", "25301", 0, 1)
		'GeneraOpciones(25, "2530121", "Fondos", "AFondos", "Ppal", 1, "Maestro de Fondos", "253012", 1, 1)
		'GeneraOpciones(25, "2530122", "Tarifas ARL", "ATarifasArp", "Ppal", 1, "Maestro de Tarifas Arl", "253012", 1, 1)
		'GeneraOpciones(25, "2530123", "Regímenes", "ARegimenes", "Ppal", 1, "Maestro de Regímenes", "253012", 1, 1)
		'GeneraOpciones(25, "2530124", "ReteFte", "AReteFte", "Ppal", 1, "Maestro de Retención en la Fuente", "253012", 1, 1)
		'GeneraOpciones(25, "2530125", "GruposUGPP", "AGruposUGPP", "Ppal", 3, "Maestro de Grupos Para UGPP", "253012", 1, 1)
		'GeneraOpciones(25, "2530126", "ReteFteMin", "AReteFteMin", "Ppal", 1, "Maestro de Retención en la Fuente Mínima", "253012", 1, 1)

		'
		'Configuración
		'
		GeneraOpciones(25, "253013", "Configuración", "AGConfiguracion", "Ppal", -1, "", "25301", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "2530131", "Ciudades", "ACiudades", "Ppal", -1, "Maestro de Ciudades", "253013", 1, 1, "icon-city", "Ciudades")
		GeneraOpciones(25, "2530132", "Bancos", "ABancos", "Ppal", -1, "Maestro de Bancos", "253013", 1, 1, "icon-piggy-bank", "Bancos")
		GeneraOpciones(25, "2530133", "Empresas", "AEmpresas", "Ppal", -1, "Maestro de Empresas", "253013", 1, 1, "icon-office", "Empresas")
		GeneraOpciones(25, "2530134", "Calendario", "ACalendario", "Ppal", -1, "Calendario del Sistema", "253013", 1, 1, "fas fa-calendar-alt", "CalendarioNomina")
		GeneraOpciones(25, "2530135", "Conceptos", "AConceptos", "Ppal", -1, "Maestro de Conceptos", "253013", 1, 1, "icon-vcard", "ConceptosNomina")
		GeneraOpciones(25, "2530136", "FormasPago", "AFormaPago", "Ppal", -1, "Formas de Pago", "253013", 1, 1, "icon-credit-card", "FormasPago")
		GeneraOpciones(25, "2530137", "EntidadesFin", "AEntidadesFin", "Ppal", -1, "Entidades Financieras", "253013", 1, 1, "icon-home2", "EntidadesFinancieras")

		'
		'
		GeneraOpciones(25, "25302", "Movimientos", "Movimientos", "Ppal", -1, "", "25", 0, 1, "icon-primitive-dot")
		'
		'Novedades
		'
		GeneraOpciones(25, "253021", "Novedades", "MGNovedades", "Ppal", -1, "", "25302", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "2530211", "Novedades por Empleado", "MEmpleado", "Ppal", -1, "Novedades por Empleado", "253021", 1, 1, "fas fa-user-shield", "Novedades/Empleados")
		GeneraOpciones(25, "2530212", "Novedades por Concepto", "MConcepto", "Ppal", -1, "Novedades por Concepto", "253021", 1, 1, "fas fa-shield-alt", "Novedades/Conceptos")
		'GeneraOpciones(25, "2530213", "Novedades por por Empleado/Concepto", "MConEmpl", "Ppal", 1, "Novedades por Empleado/Concepto", "253021", 1, 1)
		'GeneraOpciones(25, "2530214", "Prestamos", "MPrestamos", "Ppal", 1, "Prestamos a Empleados", "253021", 1, 1)
		'GeneraOpciones(25, "2530215", "Saldos", "MSaldos", "Ppal", 1, "Saldos de Préstamos", "253021", 1, 1)
		'GeneraOpciones(25, "2530216", "Tiempo Laborado", "MTiempoLab", "Ppal", 3, "Tiempo Laborado", "253021", 1, 1)
		'GeneraOpciones(25, "2530217", "Incapacidades", "MIncapacidades", "Ppal", 3, "Incapacidades", "253021", 1, 1)


		'
		'Dian
		'
		GeneraOpciones(25, "2530218", "NominaE", "NominaE", "Ppal", -1, "", "25", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "25302181", "Nomina Electrónica", "NominaE", "Ppal", -1, "", "2530218", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "253021811", "Envio", "NEnvio", "Ppal", -1, "Liquidación de Nómina", "25302181", 1, 1, "icon-primitive-dot", "NominaE")


		'
		'Liquidación
		'
		GeneraOpciones(25, "253022", "Liquidación", "MGLiquidacion", "Ppal", 1, "", "25302", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "2530221", "Liquidacion", "MLiquidacion", "Ppal", 1, "Liquidación de Nómina", "253022", 1, 1, "icon-paypal", "LiquidacionNom")
		'
		'Recurso Humano
		'
		'GeneraOpciones(25, "253023", "Recurso Humano", "MGRecursoHumano", "Ppal", 3, "", "25302", 0, 0)
		'GeneraOpciones(25, "2530231", "Evaluación de Desempeño", "MDesempeno", "Ppal", 3, "Evaluación de Desempeño", "253023", 1, 0)

		'
		'Prestaciones
		'
		'      GeneraOpciones(25, "253024", "Prestaciones", "MGPrestaciones", "Ppal", 1, "", "25302", 0, 0)
		'GeneraOpciones(25, "2530241", "Cesantias", "MCesantias", "Ppal", 1, "Cesantias", "253024", 1, 0)
		'GeneraOpciones(25, "2530242", "Prima", "MPrimaS", "Ppal", 1, "Prima de Servicios", "253024", 1, 0)
		''Opciones.idOpcion = "2530243"
		'Opciones.nOpcion = "CesantiasAnt"
		'Opciones.nControl = "MCesantiasAnt"
		'Opciones.nMenu = "Ppal"
		'Opciones.nEdicion = 1
		'Opciones.ndescripcion = "Cesantias Anticipadas"
		'Opciones.OpcionPadre = "253024"
		'Opciones.IdImagen = 1
		'Opciones.HabAuditoria = 1
		'CrearOpcion(Opciones)


		'
		'PROCESOS
		'
		GeneraOpciones(25, "25303", "Procesos", "Procesos", "Ppal", -1, "", "25", 0, 0, "icon-primitive-dot")
		GeneraOpciones(25, "253031", "Generales", "Generales", "Ppal", -1, "", "25303", 1, 0, "icon-primitive-dot")
		GeneraOpciones(25, "2530311", "Liquidación de Periodo", "PLiqPeriodo", "Ppal", -1, "Liquidación de Periodo", "253031", 1, 0, "fas fa-users-cog", "LiquidacionPeriodo")
		'GeneraOpciones(25, "25325032", "Liquida Prima de Servicios", "PPrima", "Ppal", 1, "Liquida Prima de Servicios", "25303", 1, 0)
		'GeneraOpciones(25, "253033", "Vacaciones", "PVacaciones", "Ppal", 1, "Liquidación de Vacaciones", "25303", 1, 0)
		'GeneraOpciones(25, "253034", "Liquidación de Cesantias", "PCesantias", "Ppal", 1, "Liquidación de Cesantias", "25303", 1, 0)
		'GeneraOpciones(25, "253035", "Liquidación Definitiva", "PLiqDefinitiva", "Ppal", 1, "Liquidación Definitiva", "25303", 1, 0)
		'GeneraOpciones(25, "253036", "Cesantias Anticipadas", "PCesantiasAnt", "Ppal", 1, "Liquidación de Cesantias Anticipadas", "25303", 1, 0)
		'GeneraOpciones(25, "253037", "Saldos Contables", "PSaldoContable", "Ppal", 3, "Proceso de Saldos Contables", "25303", 1, 0)
		'GeneraOpciones(25, "253038", "Liquidación Definitiva Masiva", "PLiqDefinitivaMasiva", "Ppal", 1, "Liquidación Definitiva Masiva", "25303", 1, 0)
		'
		'INFORMES
		'
		GeneraOpciones(25, "25304", "Informes", "Informes", "Ppal", -1, "Informes", "25", 0, 0, "icon-primitive-dot")

		'
		'Informes de Maestros
		'
		'GeneraOpciones(25, "253041", "Informes Maestros", "IGMaestros", "Ppal", 1, "", "25304", 0, 0)
		'GeneraOpciones(25, "2530411", "Informes Maestros", "IMaestros", "Ppal", 1, "Informes Maestros", "253041", 1, 0)
		'GeneraOpciones(25, "25304111", "Empleados", "IEmpleados", "Ppal", 1, "Empleados", "2530411", 1, 0)
		'GeneraOpciones(25, "25304112", "Conceptos", "IConceptos", "Ppal", 1, "Conceptos", "2530411", 1, 0)
		'GeneraOpciones(25, "25304113", "Dotación", "IDotacion", "Ppal", 3, "Dotación", "2530411", 1, 0)

		'
		'Informes Nómina
		'
		GeneraOpciones(25, "253042", "Informes Nómina", "IGNomina", "Ppal", -1, "", "25304", 0, 0, "icon-primitive-dot")
		GeneraOpciones(25, "2530421", "Liquidación", "INomina", "Ppal", -1, "Informes de Liquidación de Nómina", "253042", 3, 0, "icon-file-presentation", "InformesNomina")
		'GeneraOpciones(25, "25304211", "Relacion de Pagos", "IRelaciondePagos", "Ppal", 1, "Relacion de Pagos", "2530421", 1, 0)
		'GeneraOpciones(25, "25304212", "Novedades", "INovedades", "Ppal", 1, "Novedades", "2530421", 1, 0)
		GeneraOpciones(25, "25304213", "Prenómina", "IPrenomina", "Ppal", -1, "Prenómina", "2530421", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(25, "25304214", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "2530421", 1, 0)
		GeneraOpciones(25, "25304215", "Liquidación", "ILiquidacion", "Ppal", -1, "Liquidación", "2530421", 1, 0, "icon-primitive-dot")
		'GeneraOpciones(25, "25304216", "Ausentismo", "IAusentismo", "Ppal", 1, "Ausentismo", "2530421", 1, 0)
		'GeneraOpciones(25, "25304217", "Novedades Turno", "INovedadesTurno", "Ppal", 1, "Novedades Turno", "2530421", 1, 0)
		'GeneraOpciones(25, "25304218", "Empleados Turno", "IEmpleadosTurno", "Ppal", 1, "Empleados Turno", "2530421", 1, 0)
		GeneraOpciones(25, "2530422", "Planilla Pago", "IPlanilla", "Ppal", -1, "Planilla de Pago de Nómina", "253042", 3, 0, "icon-coins", "PlanillaPago")

		'
		'Informes Prestaciones Sociales
		''
		'GeneraOpciones(25, "253043", "Informes Prestaciones sociales", "IGPrestaciones", "Ppal", 1, "", "25304", 0, 0)
		'GeneraOpciones(25, "2530431", "Informes Prestaciones Sociales", "IPrestaciones", "Ppal", 1, "Informes Prestaciones Sociales", "253043", 1, 0)
		'GeneraOpciones(25, "25304311", "Prima de Servicios", "IPrimadeServicios", "Ppal", 1, "Prima de Servicios", "2530431", 1, 0)
		'GeneraOpciones(25, "25304312", "Cesantias", "ICesantias", "Ppal", 1, "Cesantias", "2530431", 1, 0)
		'GeneraOpciones(25, "25304313", "Vacaciones", "IVacaciones", "Ppal", 1, "Vacaciones", "2530431", 1, 0)
		'GeneraOpciones(25, "25304314", "Liquidacion Def", "ILiquidacionDef", "Ppal", 1, "Liquidacion Definitiva", "2530431", 1, 0)
		'GeneraOpciones(25, "25304315", "Consolidado", "IConsolidado", "Ppal", 1, "Consolidado de Prestaciones", "2530431", 1, 0)


		'
		'Informes Seguridad Social
		'
		'      GeneraOpciones(25, "253044", "Informes Seguridad Social", "IGSeguridadSocial", "Ppal", 1, "", "25304", 0, 0)
		'GeneraOpciones(25, "2530441", "Informes Seguridad Social", "ISegSocial", "Ppal", 1, "Informes Seguridad Social", "253044", 1, 0)
		'GeneraOpciones(25, "25304411", "Aportes", "IAportes", "Ppal", 1, "Aportes", "2530441", 1, 0)
		'GeneraOpciones(25, "25304412", "Incapacidades", "IIncapacidades", "Ppal", 3, "Incapacidades", "2530441", 1, 0)

		'
		'Informes Generales
		'
		'      GeneraOpciones(25, "253045", "Informes Generales", "IGGenerales", "Ppal", 1, "", "25304", 0, 0)
		'GeneraOpciones(25, "2530451", "Certificados", "ICertificados", "Ppal", 1, "Certificados", "253045", 1, 0)
		'GeneraOpciones(25, "25304511", "Carta Laboral", "ICartaLaboral", "Ppal", 1, "Carta Laboral", "2530451", 1, 0)
		'GeneraOpciones(25, "25304512", "Certificado de Ingresos", "ICertificadodeIngresos", "Ppal", 1, "Certificado de Ingresos", "2530451", 1, 0)
		'GeneraOpciones(25, "2530452", "Otros", "IOtros", "Ppal", 1, "Otros Informes", "253045", 1, 0)
		'GeneraOpciones(25, "25304521", "Contratos", "IContratos", "Ppal", 1, "Contratos", "2530452", 1, 0)

		'
		'Informes Saldos Contable
		'
		'      GeneraOpciones(25, "253046", "Informes Saldos Contable", "IGSaldoContable", "Ppal", 1, "", "25304", 0, 0)
		'GeneraOpciones(25, "2530461", "Saldo Contable", "ISaldoContable", "Ppal", 1, "Saldo Contable", "253046", 1, 0)

		' Informes Seguridad
		'      GeneraOpciones(25, "253049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "25304", 0, 0)
		'GeneraOpciones(25, "2530491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes del Seguridad", "253049", 1, 0)
		'GeneraOpciones(25, "25304911", "Usuarios", "IUsuarios", "Ppal", 3, "Informes del Usuarios", "2530491", 1, 0)
		'GeneraOpciones(25, "25304912", "Perfiles", "IPerfiles", "Ppal", 3, "Informes del Perfiles", "2530491", 1, 0)
		'GeneraOpciones(25, "25304913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "2530491", 1, 0)
		'GeneraOpciones(25, "25304914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "2530491", 1, 0)
		'GeneraOpciones(25, "25304915", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "2530491", 1, 0)

		'
		'Herramientas
		'
		GeneraOpciones(25, "25305", "Herramientas", "Herramientas", "Ppal", -1, "", "25", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "253051", "Usuarios", "HGUsuarios", "Ppal", -1, "", "25305", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "2530511", "Usuarios", "HUsuarios", "Ppal", -1, "Maestro de Usuarios", "253051", 1, 1, "icon-users4", "Usuarios")
		GeneraOpciones(25, "2530512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", -1, "Permisos x Usuario", "253051", 1, 1, "icon-user-check", "UsuariosPermisos")
		'GeneraOpciones(25, "2530513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "253051", 1, 0)
		GeneraOpciones(25, "253052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "25305", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "2530521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "253052", 1, 1, "icon-users2", "Perfiles")
		GeneraOpciones(25, "2530522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "253052", 1, 1, "icon-user-check", "PermisosPerfil")
		GeneraOpciones(25, "2530523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "253052", 1, 1, "icon-users", "UsuariosPerfil")
		GeneraOpciones(25, "253053", "Administración", "HGAdministracion", "Ppal", -1, "Administracion", "25305", 0, 1, "icon-primitive-dot")
		GeneraOpciones(25, "2530531", "Abrir Periodo", "HuCerrado", "Ppal", -1, "Abrir Periodo Actual", "253053", 1, 0, "icon-primitive-dot", "CambioPeriodo")
		GeneraOpciones(25, "2530532", "Parámetros", "HuParametros", "Ppal", -1, "Parámetros Generales del Sistema", "253053", 1, 1, "icon-hammer-wrench", "ParametrosGenerales")
		GeneraOpciones(25, "2530533", "Parametros Año", "HuParametrosAno", "Ppal", -1, "Parámetros x Año", "253053", 1, 1, "icon-calendar", "ParametrosAño")
		GeneraOpciones(25, "2530534", "Formatos", "HaFormatos", "Ppal", -1, "Formatos de impresión de documentos", "253053", 1, 0, "icon-file-spreadsheet", "Formatos")
		'GeneraOpciones(25, "2530535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "253053", 1, 0)
		'GeneraOpciones(25, "2530536", "Cambio Clave Compañias", "HCambioCC", "Ppal", 1, "Cambio Clave Compañias", "253053", 1, 0)
		'GeneraOpciones(25, "2530537", "Consultas", "HConsultas", "Ppal", 1, "Consultas a la base de datos", "253053", 1, 0)
		'GeneraOpciones(25, "2530538", "Copias de Seguridad", "HCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "253053", 1, 0)
		'GeneraOpciones(25, "2530539", "Parámetros Cia", "HuParametrosCia", "Ppal", 1, "Parámetros Generales de la Compañia", "252053", 1, 0)
		GeneraOpciones(25, "253054", "Interfaz", "HGInterfaz", "Ppal", 1, "", "25305", 0, 0, "icon-primitive-dot")
		'GeneraOpciones(25, "2530541", "Parametros Contabilidad", "HParContabilidad", "Ppal", 1, "Parametros de Interfaz Contable", "253054", 1, 0)
		'GeneraOpciones(25, "2530542", "Interfaz Contabilidad", "HEContabilidad", "Ppal", 1, "Generacion de Interfaz Contable", "253054", 1, 0)
		'GeneraOpciones(25, "2530543", "Interfaz Tesoreria", "HETesoreria", "Ppal", 3, "Generacion de Interfaz Tesoreria", "253054", 1, 0)
		'GeneraOpciones(25, "2530544", "Novedades", "HINovedades", "Ppal", 3, "Importacionde Novedades", "253054", 1, 0)
		'GeneraOpciones(25, "2530545", "Cesantias", "HICesantias", "Ppal", 3, "Exportacion de Cesantias", "253054", 1, 0)
		GeneraOpciones(25, "2530546", "Archivos", "HInterfaz", "Ppal", 1, "Interfaz de archivos", "253054", 1, 0, "icon-files-empty2", "Archivos")

		'
		'Utilitarios
		'
		'      GeneraOpciones(25, "25306", "Utilitarios", "Utilitarios", "Ppal", 1, "", "25", 0, 1)
		'GeneraOpciones(25, "253061", "Exportar Datos", "UGGenerarDatos", "Ppal", 1, "Exportar Datos", "25306", 0, 0)
		'GeneraOpciones(25, "2530611", "Planilla Unica", "UPlanillaU", "Ppal", 1, "Planilla Unica", "253061", 1, 0)
		'GeneraOpciones(25, "2530612", "Pagos Electronicos", "UPagosElectronicos", "Ppal", 3, "Pagos Electronicos", "253061", 1, 0)
		'GeneraOpciones(25, "2530613", "UGPP", "UPlanillaUGPP", "Ppal", 3, "Genera Archivos UGPP", "253061", 1, 0)
		'GeneraOpciones(25, "253062", "Utilitarios", "UGUtilitarios", "Ppal", 3, "Utilitarios", "25306", 0, 0)
		'GeneraOpciones(25, "2530621", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Movimiento", "253062", 1, 0)
		'GeneraOpciones(25, "2530622", "Cambio Salarios", "UCambioSalario", "Ppal", 3, "Cambio de Salarios", "253062", 1, 0)
		'GeneraOpciones(25, "2530623", "Retencion en la fuente", "UGenPRetFte", "Ppal", 3, "Genera porcentajes para el procedimiento 2", "253062", 1, 0)
		'GeneraOpciones(25, "2530624", "Cambio Empleados", "UCambioEmpresaEmpl", "Ppal", 1, "Cambio de Empresa Empleados", "253062", 1, 0)
		'GeneraOpciones(25, "2530625", "Biométrico", "UBiometrico", "Ppal", 3, "Biométrico", "253062", 1, 0)
		'GeneraOpciones(25, "2530626", "Cambio Empleado Compañia", "UCambioDeCompania", "Ppal", 3, "Cambio Empleado Compañia", "253062", 1, 0)
		'GeneraOpciones(25, "253063", "Correos", "UGCorreos", "Ppal", 3, "Correos", "25306", 0, 0)
		'GeneraOpciones(25, "2530631", "Gestion", "UGestionCorreos", "Ppal", 3, "Gestion de Correos", "253063", 1, 0)
		'GeneraOpciones(25, "253064", "Visor", "UGVisor", "Ppal", 2, "Visor", "253063", 0, 0)
		'GeneraOpciones(25, "2530641", "Visor", "UVisor", "Ppal", 3, "Visor", "253063", 1, 0)
		'GeneraOpciones(25, "253065", "Gestión Documental", "CGGestionDocumental", "Ppal", 3, "Gestión Documental", "25306", 0, 1)
		'GeneraOpciones(25, "2530651", "Documentos", "UGestionDocumental", "Ppal", 3, "Gestión Documental", "253065", 1, 1)
		'GeneraOpciones(25, "2530652", "Clases", "AClasesDoc", "Ppal", 3, "Clases de Documento", "253065", 1, 1)
		'GeneraOpciones(25, "2530653", "Tipos", "ATiposDoc", "Ppal", 3, "Tipos de Documento", "253065", 1, 1)

		'Otras Aplicaciones
		'
		'      GeneraOpciones(25, "25399", "Otras Aplicaciones", "UOtrasAP", "Ppal", 3, "", "25", 0, 1)
		'GeneraOpciones(25, "253991", "Maestros", "UMOtrasAp", "Ppal", 3, "Maestros otras aplicaciones", "25399", 0, 1)
		'GeneraOpciones(25, "25399101", "Plan de Cuentas", "APlanContable", "Ppal", 3, "Maestra PUC", "253991", 1, 1)

		Return OpcionesVersion
	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Nómina
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    CrearOpcion
	''' </see></remarks>
	Private Shared Function OpcionesHgiNetNomina() As OpcionesHgi()


		Dim Opciones As OpcionesHgi = Nothing


		'GeneraOpciones(3, "0", "Opciones", "Opciones", "Ppal", 1, "", "0", 0, 1)
		'
		GeneraOpciones(3, "3", "HGI Nomina", "HgiNetNomina", "Ppal", 1, "", "0", 0, 1)
		'
		GeneraOpciones(3, "301", "Archivos", "Archivos", "Ppal", 1, "", "3", 0, 1)

		'
		'GRUPO DE MAESTROS
		'
		GeneraOpciones(3, "3011", "Maestros", "AGMaestros", "Ppal", 1, "", "301", 0, 1)
		GeneraOpciones(3, "30111", "Sucursales", "ASucursales", "Ppal", 1, "Maestro de Sucursales", "3011", 1, 1)
		GeneraOpciones(3, "30112", "Centros de Costo", "ACCostos", "Ppal", 1, "Maestro de Centros de Costo", "3011", 1, 1)
		GeneraOpciones(3, "30113", "SubCentros de Costo", "ASubCCostos", "Ppal", 1, "Maestro de SubCentros de Costo", "3011", 1, 1)
		GeneraOpciones(3, "30114", "Cargos", "ACargos", "Ppal", 1, "Maestro de Cargos", "3011", 1, 1)
		GeneraOpciones(3, "30115", "Instituciones", "AInstituciones", "Ppal", 1, "Maestro de Instituciones", "3011", 1, 1)
		GeneraOpciones(3, "30116", "Títulos", "ATitulos", "Ppal", 1, "Maestro de Títulos", "3011", 1, 1)
		GeneraOpciones(3, "30117", "Turnos", "ATurnos", "Ppal", 1, "Maestro de Turnos de Labor", "3011", 1, 1)
		GeneraOpciones(3, "30118", "Empleados", "AEmpleados", "Ppal", 1, "Maestro de Empleados", "3011", 1, 1)
		GeneraOpciones(3, "30119", "Evaluación", "AEvaluacion", "Ppal", 3, "Maestro de Evaluación", "3011", 1, 1)
		GeneraOpciones(3, "301191", "Diagnosticos", "ADiagnostico", "Ppal", 3, "Maestro de Diagnósticos", "3011", 1, 1)
		GeneraOpciones(3, "301192", "Puesto", "APuesto", "Ppal", 3, "Maestro de Puesto", "3011", 1, 1)
		GeneraOpciones(3, "301193", "Escolaridad", "AEscolaridad", "Ppal", 3, "Maestro de Escolaridad", "3011", 1, 1)
		GeneraOpciones(3, "301194", "Dotaciones", "ADotaciones", "Ppal", 3, "Maestro de Dotaciones", "3011", 1, 1)

		'
		'GRUPO DE PARAFISCALES
		'
		GeneraOpciones(3, "3012", "Parafiscales", "AGParafiscales", "Ppal", 1, "", "301", 0, 1)
		GeneraOpciones(3, "30121", "Fondos", "AFondos", "Ppal", 1, "Maestro de Fondos", "3012", 1, 1)
		GeneraOpciones(3, "30122", "Tarifas ARL", "ATarifasArp", "Ppal", 1, "Maestro de Tarifas Arl", "3012", 1, 1)
		GeneraOpciones(3, "30123", "Regímenes", "ARegimenes", "Ppal", 1, "Maestro de Regímenes", "3012", 1, 1)
		GeneraOpciones(3, "30124", "ReteFte", "AReteFte", "Ppal", 1, "Maestro de Retención en la Fuente", "3012", 1, 1)
		GeneraOpciones(3, "30125", "GruposUGPP", "AGruposUGPP", "Ppal", 3, "Maestro de Grupos Para UGPP", "3012", 1, 1)
		'GeneraOpciones(3, "30126", "ReteFteMin", "AReteFteMin", "Ppal", 1, "Maestro de Retención en la Fuente Mínima", "3012", 1, 1)

		'
		'Configuración
		'
		GeneraOpciones(3, "3013", "Configuración", "AGConfiguracion", "Ppal", 1, "", "301", 0, 1)
		GeneraOpciones(3, "30131", "Ciudades", "ACiudades", "Ppal", 1, "Maestro de Ciudades", "3013", 1, 1)
		GeneraOpciones(3, "30132", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "3013", 1, 1)
		GeneraOpciones(3, "30133", "Empresas", "AEmpresas", "Ppal", 1, "Maestro de Empresas", "3013", 1, 1)
		GeneraOpciones(3, "30134", "Calendario", "ACalendario", "Ppal", 1, "Calendario del Sistema", "3013", 1, 1)
		GeneraOpciones(3, "30135", "Conceptos", "AConceptos", "Ppal", 1, "Maestro de Conceptos", "3013", 1, 1)
		GeneraOpciones(3, "30136", "FormasPago", "AFormaPago", "Ppal", 1, "Formas de Pago", "3013", 1, 1)
		GeneraOpciones(3, "30137", "EntidadesFin", "AEntidadesFin", "Ppal", 1, "Entidades Financieras", "3013", 1, 1)

		'
		'
		GeneraOpciones(3, "302", "Movimiento", "Movimientos", "Ppal", 1, "", "3", 0, 1)
		'
		'Novedades
		'
		GeneraOpciones(3, "3021", "Novedades", "MGNovedades", "Ppal", 1, "", "302", 0, 1)
		GeneraOpciones(3, "30211", "Novedades por Empleado", "MEmpleado", "Ppal", 1, "Novedades por Empleado", "3021", 1, 1)
		GeneraOpciones(3, "30212", "Novedades por Concepto", "MConcepto", "Ppal", 1, "Novedades por Concepto", "3021", 1, 1)
		GeneraOpciones(3, "30213", "Novedades por por Empleado/Concepto", "MConEmpl", "Ppal", 1, "Novedades por Empleado/Concepto", "3021", 1, 1)
		GeneraOpciones(3, "30214", "Prestamos", "MPrestamos", "Ppal", 1, "Prestamos a Empleados", "3021", 1, 1)
		GeneraOpciones(3, "30215", "Saldos", "MSaldos", "Ppal", 1, "Saldos de Préstamos", "3021", 1, 1)
		GeneraOpciones(3, "30216", "Tiempo Laborado", "MTiempoLab", "Ppal", 3, "Tiempo Laborado", "3021", 1, 1)
		GeneraOpciones(3, "30217", "Incapacidades", "MIncapacidades", "Ppal", 3, "Incapacidades", "3021", 1, 1)


		'
		'Dian
		'
		GeneraOpciones(3, "30218", "NominaE", "NominaE", "Ppal", 1, "", "3", 0, 1)
		GeneraOpciones(3, "302181", "Nomina Electrónica", "NominaE", "Ppal", 1, "", "30218", 0, 1)
		GeneraOpciones(3, "3021811", "Envio", "NEnvio", "Ppal", 1, "Liquidación de Nómina", "302181", 1, 1)
		'
		'Liquidación
		'
		GeneraOpciones(3, "3022", "Liquidación", "MGLiquidacion", "Ppal", 1, "", "302", 0, 1)
		GeneraOpciones(3, "30221", "Liquidacion", "MLiquidacion", "Ppal", 1, "Liquidación de Nómina", "3022", 1, 1)

		'
		'Recurso Humano
		'
		GeneraOpciones(3, "3023", "Recurso Humano", "MGRecursoHumano", "Ppal", 3, "", "302", 0, 0)
		GeneraOpciones(3, "30231", "Evaluación de Desempeño", "MDesempeno", "Ppal", 3, "Evaluación de Desempeño", "3023", 1, 0)

		'
		'Prestaciones
		'
		GeneraOpciones(3, "3024", "Prestaciones", "MGPrestaciones", "Ppal", 1, "", "302", 0, 0)
		GeneraOpciones(3, "30241", "Cesantias", "MCesantias", "Ppal", 1, "Cesantias", "3024", 1, 0)
		GeneraOpciones(3, "30242", "Prima", "MPrimaS", "Ppal", 1, "Prima de Servicios", "3024", 1, 0)


		'
		'PROCESOS
		'
		GeneraOpciones(3, "303", "Procesos", "Procesos", "Ppal", 1, "", "3", 0, 0)
		GeneraOpciones(3, "3031", "Liquidación de Periodo", "PLiqPeriodo", "Ppal", 1, "Liquidación de Periodo", "303", 1, 0)
		GeneraOpciones(3, "3032", "Liquida Prima de Servicios", "PPrima", "Ppal", 1, "Liquida Prima de Servicios", "303", 1, 0)
		GeneraOpciones(3, "3033", "Vacaciones", "PVacaciones", "Ppal", 1, "Liquidación de Vacaciones", "303", 1, 0)
		GeneraOpciones(3, "30331", "Vacaciones Masivas ", "PVacacionesMasiva", "Ppal", 3, "Liquidación de Vacaciones Masiva", "303", 1, 0)
		GeneraOpciones(3, "3034", "Liquidación de Cesantias", "PCesantias", "Ppal", 1, "Liquidación de Cesantias", "303", 1, 0)
		GeneraOpciones(3, "3035", "Liquidación Definitiva", "PLiqDefinitiva", "Ppal", 1, "Liquidación Definitiva", "303", 1, 0)
		GeneraOpciones(3, "3036", "Cesantias Anticipadas", "PCesantiasAnt", "Ppal", 1, "Liquidación de Cesantias Anticipadas", "303", 1, 0)
		GeneraOpciones(3, "3037", "Saldos Contables", "PSaldoContable", "Ppal", 3, "Proceso de Saldos Contables", "303", 1, 0)
		GeneraOpciones(3, "3038", "Liquidación Definitiva Masiva", "PLiqDefinitivaMasiva", "Ppal", 1, "Liquidación Definitiva Masiva", "303", 1, 0)
		'
		'INFORMES
		'
		GeneraOpciones(3, "304", "Informes", "Informes", "Ppal", 1, "Informes", "3", 0, 0)

		'
		'Informes de Maestros
		'
		GeneraOpciones(3, "3041", "Informes Maestros", "IGMaestros", "Ppal", 1, "", "304", 0, 0)
		GeneraOpciones(3, "30411", "Informes Maestros", "IMaestros", "Ppal", 1, "Informes Maestros", "3041", 1, 0)
		GeneraOpciones(3, "304111", "Empleados", "IEmpleados", "Ppal", 1, "Empleados", "30411", 1, 0)
		GeneraOpciones(3, "304112", "Conceptos", "IConceptos", "Ppal", 1, "Conceptos", "30411", 1, 0)
		GeneraOpciones(3, "304113", "Dotación", "IDotacion", "Ppal", 3, "Dotación", "30411", 1, 0)

		'
		'Informes Nómina
		'
		GeneraOpciones(3, "3042", "Informes Nómina", "IGNomina", "Ppal", 1, "", "304", 0, 0)
		GeneraOpciones(3, "30421", "Liquidación", "INomina", "Ppal", 1, "Informes de Liquidación de Nómina", "3042", 3, 0)
		GeneraOpciones(3, "304211", "Relacion de Pagos", "IRelaciondePagos", "Ppal", 1, "Relacion de Pagos", "30421", 1, 0)
		GeneraOpciones(3, "304212", "Novedades", "INovedades", "Ppal", 1, "Novedades", "30421", 1, 0)
		GeneraOpciones(3, "304213", "Prenómina", "IPrenomina", "Ppal", 1, "Prenómina", "30421", 1, 0)
		GeneraOpciones(3, "304214", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "30421", 1, 0)
		GeneraOpciones(3, "304215", "Liquidacion", "ILiquidacion", "Ppal", 1, "Liquidacion", "30421", 1, 0)
		GeneraOpciones(3, "304216", "Ausentismo", "IAusentismo", "Ppal", 1, "Ausentismo", "30421", 1, 0)
		GeneraOpciones(3, "304217", "Novedades Turno", "INovedadesTurno", "Ppal", 1, "Novedades Turno", "30421", 1, 0)
		GeneraOpciones(3, "304218", "Empleados Turno", "IEmpleadosTurno", "Ppal", 1, "Empleados Turno", "30421", 1, 0)
		GeneraOpciones(3, "30422", "Planilla", "IPlanilla", "Ppal", 1, "Planilla de Pago de Nómina", "3042", 3, 0)

		'
		'Informes Prestaciones Sociales
		'
		GeneraOpciones(3, "3043", "Informes Prestaciones sociales", "IGPrestaciones", "Ppal", 1, "", "304", 0, 0)
		GeneraOpciones(3, "30431", "Informes Prestaciones Sociales", "IPrestaciones", "Ppal", 1, "Informes Prestaciones Sociales", "3043", 1, 0)
		GeneraOpciones(3, "304311", "Prima de Servicios", "IPrimadeServicios", "Ppal", 1, "Prima de Servicios", "30431", 1, 0)
		GeneraOpciones(3, "304312", "Cesantias", "ICesantias", "Ppal", 1, "Cesantias", "30431", 1, 0)
		GeneraOpciones(3, "304313", "Vacaciones", "IVacaciones", "Ppal", 1, "Vacaciones", "30431", 1, 0)
		GeneraOpciones(3, "304314", "Liquidacion Def", "ILiquidacionDef", "Ppal", 1, "Liquidacion Definitiva", "30431", 1, 0)
		GeneraOpciones(3, "304315", "Consolidado", "IConsolidado", "Ppal", 1, "Consolidado de Prestaciones", "30431", 1, 0)


		'
		'Informes Seguridad Social
		'
		GeneraOpciones(3, "3044", "Informes Seguridad Social", "IGSeguridadSocial", "Ppal", 1, "", "304", 0, 0)
		GeneraOpciones(3, "30441", "Informes Seguridad Social", "ISegSocial", "Ppal", 1, "Informes Seguridad Social", "3044", 1, 0)
		GeneraOpciones(3, "304411", "Aportes", "IAportes", "Ppal", 1, "Aportes", "30441", 1, 0)
		GeneraOpciones(3, "304412", "Incapacidades", "IIncapacidades", "Ppal", 3, "Incapacidades", "30441", 1, 0)

		'
		'Informes Generales
		'
		GeneraOpciones(3, "3045", "Informes Generales", "IGGenerales", "Ppal", 1, "", "304", 0, 0)
		GeneraOpciones(3, "30451", "Certificados", "ICertificados", "Ppal", 1, "Certificados", "3045", 1, 0)
		GeneraOpciones(3, "304511", "Carta Laboral", "ICartaLaboral", "Ppal", 1, "Carta Laboral", "30451", 1, 0)
		GeneraOpciones(3, "304512", "Certificado de Ingresos", "ICertificadodeIngresos", "Ppal", 1, "Certificado de Ingresos", "30451", 1, 0)
		GeneraOpciones(3, "30452", "Otros", "IOtros", "Ppal", 1, "Otros Informes", "3045", 1, 0)
		GeneraOpciones(3, "304521", "Contratos", "IContratos", "Ppal", 1, "Contratos", "30452", 1, 0)

		'
		'Informes Saldos Contable
		'
		GeneraOpciones(3, "3046", "Informes Saldos Contable", "IGSaldoContable", "Ppal", 1, "", "304", 0, 0)
		GeneraOpciones(3, "30461", "Saldo Contable", "ISaldoContable", "Ppal", 1, "Saldo Contable", "3046", 1, 0)

		' Informes Seguridad
		GeneraOpciones(3, "3049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "304", 0, 0)
		GeneraOpciones(3, "30491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes del Seguridad", "3049", 1, 0)
		GeneraOpciones(3, "304911", "Usuarios", "IUsuarios", "Ppal", 3, "Informes del Usuarios", "30491", 1, 0)
		GeneraOpciones(3, "304912", "Perfiles", "IPerfiles", "Ppal", 3, "Informes del Perfiles", "30491", 1, 0)
		GeneraOpciones(3, "304913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "30491", 1, 0)
		GeneraOpciones(3, "304914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "30491", 1, 0)
		GeneraOpciones(3, "304915", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "30491", 1, 0)

		'
		'Herramientas
		'
		GeneraOpciones(3, "305", "Herramientas", "Herramientas", "Ppal", 1, "", "3", 0, 1)
		GeneraOpciones(3, "3051", "Usuarios", "HGUsuarios", "Ppal", 1, "", "305", 0, 1)
		GeneraOpciones(3, "30511", "Usuarios", "HUsuarios", "Ppal", 1, "Maestro de Usuarios", "3051", 1, 1)
		GeneraOpciones(3, "30512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", 1, "Permisos x Usuario", "3051", 1, 1)
		GeneraOpciones(3, "30513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "3051", 1, 0)
		GeneraOpciones(3, "3052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "305", 0, 1)
		GeneraOpciones(3, "30521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "3052", 1, 1)
		GeneraOpciones(3, "30522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "3052", 1, 1)
		GeneraOpciones(3, "30523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "3052", 1, 1)
		GeneraOpciones(3, "3053", "Administracion", "HGAdministracion", "Ppal", 1, "Administracion", "305", 0, 1)
		GeneraOpciones(3, "30531", "Abrir Periodo", "HuCerrado", "Ppal", 1, "Abrir Periodo Actual", "3053", 1, 0)
		GeneraOpciones(3, "30532", "Parámetros", "HuParametros", "Ppal", 1, "Parámetros Generales del Sistema", "3053", 1, 1)
		GeneraOpciones(3, "30533", "Parametros Año", "HuParametrosAno", "Ppal", 1, "Parámetros x Año", "3053", 1, 1)
		GeneraOpciones(3, "30534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "3053", 1, 0)
		GeneraOpciones(3, "30535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "3053", 1, 0)
		GeneraOpciones(3, "30536", "Cambio Clave Compañias", "HCambioCC", "Ppal", 1, "Cambio Clave Compañias", "3053", 1, 0)
		GeneraOpciones(3, "30537", "Consultas", "HConsultas", "Ppal", 1, "Consultas a la base de datos", "3053", 1, 0)
		GeneraOpciones(3, "30538", "Copias de Seguridad", "HCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "3053", 1, 0)
		GeneraOpciones(3, "30539", "Parámetros Cia", "HuParametrosCia", "Ppal", 1, "Parámetros Generales de la Compañia", "3053", 1, 0)
		GeneraOpciones(3, "3054", "Interfaz", "HGInterfaz", "Ppal", 1, "", "305", 0, 0)
		GeneraOpciones(3, "30541", "Parametros Contabilidad", "HParContabilidad", "Ppal", 1, "Parametros de Interfaz Contable", "3054", 1, 0)
		GeneraOpciones(3, "30542", "Interfaz Contabilidad", "HEContabilidad", "Ppal", 1, "Generacion de Interfaz Contable", "3054", 1, 0)
		GeneraOpciones(3, "30543", "Interfaz Tesoreria", "HETesoreria", "Ppal", 3, "Generacion de Interfaz Tesoreria", "3054", 1, 0)
		GeneraOpciones(3, "30544", "Novedades", "HINovedades", "Ppal", 3, "Importacionde Novedades", "3054", 1, 0)
		GeneraOpciones(3, "30545", "Cesantias", "HICesantias", "Ppal", 3, "Exportacion de Cesantias", "3054", 1, 0)
		GeneraOpciones(3, "30546", "Archivos", "HInterfaz", "Ppal", 1, "Interfaz de archivos", "3054", 1, 0)

		'
		'Utilitarios
		'
		GeneraOpciones(3, "306", "Utilitarios", "Utilitarios", "Ppal", 1, "", "3", 0, 1)
		GeneraOpciones(3, "3061", "Exportar Datos", "UGGenerarDatos", "Ppal", 1, "Exportar Datos", "306", 0, 0)
		GeneraOpciones(3, "30611", "Planilla Unica", "UPlanillaU", "Ppal", 1, "Planilla Unica", "3061", 1, 0)
		GeneraOpciones(3, "30612", "Dispersión de Fondos", "UPagosElectronicos", "Ppal", 3, "Pagos Electronicos", "3061", 1, 0)
		GeneraOpciones(3, "30613", "UGPP", "UPlanillaUGPP", "Ppal", 3, "Genera Archivos UGPP", "3061", 1, 0)
		GeneraOpciones(3, "3062", "Utilitadades", "UGUtilitarios", "Ppal", 1, "Utilitarios", "306", 0, 0)
		GeneraOpciones(3, "30621", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Movimiento", "3062", 1, 0)
		GeneraOpciones(3, "30622", "Cambio Salarios", "UCambioSalario", "Ppal", 3, "Cambio de Salarios", "3062", 1, 0)
		GeneraOpciones(3, "30623", "Retencion en la fuente", "UGenPRetFte", "Ppal", 3, "Genera porcentajes para el procedimiento 2", "3062", 1, 0)
		GeneraOpciones(3, "30624", "Cambio Empleados", "UCambioEmpresaEmpl", "Ppal", 1, "Cambio de Empresa Empleados", "3062", 1, 0)
		GeneraOpciones(3, "30625", "Biométrico", "UBiometrico", "Ppal", 3, "Biométrico", "3062", 1, 0)
		'se valida que el registro no sea cloud para activar esta opcion
		If Cl_VariablesGlobales.ModoControlSerial <> 2 Then
			GeneraOpciones(3, "30626", "Cambio Empleado Compañia", "UCambioDeCompania", "Ppal", 3, "Cambio Empleado Compañia", "3062", 1, 0)
		End If
		GeneraOpciones(3, "30627", "Generar Factura", "UGenerarFactura", "Ppal", 3, "Generar Factura", "3062", 1, 0)

		GeneraOpciones(3, "3063", "Correos", "UGCorreos", "Ppal", 3, "Correos", "306", 0, 0)
		GeneraOpciones(3, "30631", "Gestion", "UGestionCorreos", "Ppal", 3, "Gestion de Correos", "3063", 1, 0)
		GeneraOpciones(3, "3064", "Visor", "UGVisor", "Ppal", 2, "Visor", "3063", 0, 0)
		GeneraOpciones(3, "30641", "Visor", "UVisor", "Ppal", 3, "Visor", "3063", 1, 0)
		GeneraOpciones(3, "3065", "Gestión Documental", "CGGestionDocumental", "Ppal", 3, "Gestión Documental", "306", 0, 1)
		GeneraOpciones(3, "30651", "Documentos", "UGestionDocumental", "Ppal", 3, "Gestión Documental", "3065", 1, 1)
		GeneraOpciones(3, "30652", "Clases", "AClasesDoc", "Ppal", 3, "Clases de Documento", "3065", 1, 1)
		GeneraOpciones(3, "30653", "Tipos", "ATiposDoc", "Ppal", 3, "Tipos de Documento", "3065", 1, 1)

		'Otras Aplicaciones
		'
		GeneraOpciones(3, "399", "Otras Aplicaciones", "UOtrasAP", "Ppal", 3, "", "3", 0, 1)
		GeneraOpciones(3, "3991", "Maestros", "UMOtrasAp", "Ppal", 3, "Maestros otras aplicaciones", "399", 0, 1)
		GeneraOpciones(3, "399101", "Plan de Cuentas", "APlanContable", "Ppal", 3, "Maestra PUC", "3991", 1, 1)

		OpcionesServiciosWebNom()
		Return OpcionesVersion
	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Pos
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    CrearOpcion
	''' </see></remarks>
	Private Shared Function OpcionesHginetPos() As OpcionesHgi()

		Dim Opciones As OpcionesHgi = Nothing


		'GeneraOpciones(4, "0", "Opciones", "Opciones", "Ppal", 1, "", "0", 0, 1)
		'
		'HGI Pos
		'

		GeneraOpciones(4, "4", "HGI POS", "HgiNetPos", "Ppal", 1, "", "0", 0, 1)
		'
		'
		GeneraOpciones(4, "401", "Archivos", "Archivos", "Ppal", 1, "", "4", 0, 1)


		'GRUPO DE MAESTROS
		'

		GeneraOpciones(4, "4011", "Productos", "GProductos", "Ppal", 1, "", "401", 0, 1)
		GeneraOpciones(4, "40111", "Lineas", "ALineas", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1)
		GeneraOpciones(4, "40112", "Grupos", "AGrupos", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1)
		GeneraOpciones(4, "40113", "Clases", "AClases", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1)
		GeneraOpciones(4, "40114", "Tipos", "ATipos", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1)
		GeneraOpciones(4, "40115", "Productos", "AProductos", "Ppal", 1, "Maestro de Productos", "4011", 1, 1)

		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
			GeneraOpciones(4, "4011501", "Costo", "Costo", "Ppal", 1, "Costo", "40115", 2, 0)
			GeneraOpciones(4, "4011502", "Descuento", "Descuento", "Ppal", 1, "Descuento", "40115", 2, 0)
			GeneraOpciones(4, "4011503", "DescuentoMax", "DescuentoMax", "Ppal", 1, "DescuentoMax", "40115", 2, 0)
			GeneraOpciones(4, "4011504", "Margen", "Margen", "Ppal", 1, "Margen", "40115", 2, 0)
			GeneraOpciones(4, "4011505", "Tipo Tercero", "Tipo Tercero", "Tipo Tercero", 3, "Tipo Tercero", "40115", 2, 0)
			GeneraOpciones(4, "4011506", "Ultima Entrada", "Ultima Entrada", "Ultima Entrada", 1, "Ultima Entrada", "40115", 2, 0)

		End If

		GeneraOpciones(4, "40116", "Ensamble", "AEnsamble", "Ppal", 3, "Kits de Productos", "4011", 1, 1)
		GeneraOpciones(4, "40117", "Cajas", "ACajas", "Ppal", 1, "Maestro General Cajas", "4011", 1, 1)
		GeneraOpciones(4, "40118", "Estaciones", "AEstaciones", "Ppal", 1, "Maestro General Estaciones", "4011", 1, 1)
		GeneraOpciones(4, "40119", "Parametro 1 Productos", "AProdParametro1", "Ppal", 1, "Maestro Parametro1 de Productos", "4011", 1, 0)
		GeneraOpciones(4, "401191", "Establecimientos", "AEstablecimientos", "Ppal", 1, "Maestro de Establecimientos", "4011", 1, 1)
		GeneraOpciones(4, "401192", "Tallas", "ATallas", "Ppal", 3, "Maestro de Tallas", "4011", 1, 1)
		GeneraOpciones(4, "401193", "Colores", "AColores", "Ppal", 3, "Maestro de Colores", "4011", 1, 1)
		GeneraOpciones(4, "401194", "Parametro 2 Productos", "AProdParametro2", "Ppal", 3, "Maestro Parametro2 de Productos", "4011", 1, 0)
		GeneraOpciones(4, "401195", "Parametro 3 Productos", "AProdParametro3", "Ppal", 3, "Maestro Parametrode Productos", "4011", 1, 0)
		GeneraOpciones(4, "401196", "Parametro 1 Pos", "APosParametro1", "Ppal", 3, "Maestro Parametro pos", "4011", 1, 0)
		GeneraOpciones(4, "401197", "Parametro 2 Pos", "APosParametro2", "Ppal", 3, "Maestro Parametro Pos", "4011", 1, 0)
		'
		'GRUPO DE TERCEROS
		'
		GeneraOpciones(4, "4012", "Terceros", "AGrupo2", "Ppal", 1, "", "401", 0, 1)
		GeneraOpciones(4, "40121", "Tipos Tercero", "ATiposTercero", "Ppal", 1, "Maestro de Clasificación de terceros", "4012", 1, 1)
		GeneraOpciones(4, "40122", "Terceros", "ATerceros", "Ppal", 1, "Maestro de terceros", "4012", 1, 1)

		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then

			GeneraOpciones(4, "4012201", "CupoCredito", "CupoCredito", "Ppal", 1, "CupoCredito", "40122", 2, 0)
			GeneraOpciones(4, "4012202", "Descuento", "Descuento", "Ppal", 1, "Descuento", "40122", 2, 0)
			GeneraOpciones(4, "4012203", "Plazo", "Plazo", "Ppal", 1, "Plazo", "40122", 2, 0)
			GeneraOpciones(4, "4012204", "Precios", "Precios", "Ppal", 1, "Precios", "40122", 2, 0)

		End If

		GeneraOpciones(4, "40123", "Vendedores", "AVendedores", "Ppal", 1, "Maestro de Vendedores", "4012", 1, 1)
		GeneraOpciones(4, "40124", "Parametro 1 Tercero", "ATerParametro1", "Ppal", 3, "Maestro Parametro1 de Terceros", "4012", 1, 1)
		GeneraOpciones(4, "40127", "Actividades Eco", "AActividadEco", "Ppal", 1, "Maestro de Actividades Económicas", "4012", 1, 1)

		'
		'GRUPO DE LOCALIZACION
		'
		GeneraOpciones(4, "4013", "Localización", "AGrupo3", "Ppal", 1, "", "401", 0, 1)
		GeneraOpciones(4, "40131", "Bodegas", "ABodegas", "Ppal", 1, "Maestro de Bodegas", "4013", 1, 1)
		GeneraOpciones(4, "40132", "Zonas", "AZonas", "Ppal", 1, "Maestro de Zonas", "4013", 1, 1)
		GeneraOpciones(4, "40133", "Ciudades", "ACiudades", "Ppal", 1, "Maestro de Ciudades", "4013", 1, 1)
		GeneraOpciones(4, "40135", "Parametro 1 documentos", "ADocParametro1", "Ppal", 1, "Maestro de Parametro1", "4013", 1, 1)

		'
		'IMPUESTOS Y UNIDADES
		'
		GeneraOpciones(4, "4014", "Impuestos y Unidades", "AGrupo4", "Ppal", 1, "", "401", 0, 1)
		GeneraOpciones(4, "40141", "Tarifas de Iva", "ATarifasIva", "Ppal", 1, "Tarifas de Clasificación de Iva", "4014", 1, 1)
		GeneraOpciones(4, "40142", "Tabla de Retención en la Fte", "AReteFte", "Ppal", 1, "Maestro de Retención en la Fte", "4014", 1, 1)
		GeneraOpciones(4, "40143", "Formas de Pago", "AFormaPago", "Ppal", 1, "Maestro Formas de Pago", "4014", 1, 1)
		GeneraOpciones(4, "40144", "Conceptos Pago", "AConceptosPago", "Ppal", 3, "Maestro de Conceptos Pago", "4014", 1, 1)
		GeneraOpciones(4, "40147", "Unidades", "AUnidades", "Ppal", 1, "Maestro de Unidades para Clasificación de Productos", "4014", 1, 1)
		GeneraOpciones(4, "40149", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "4014", 1, 1)
		GeneraOpciones(4, "401491", "Tarifas de Impuesto", "AImpuesto1", "Ppal", -1, "Tarifas de Impuestos al Consumo", "4014", 1, 1)
		GeneraOpciones(4, "401493", "Tarifas Cree de Impuesto1", "ATarifasCree", "Ppal", 1, "Tarifas del Cree", "4014", 1, 1)
		GeneraOpciones(4, "401494", "Denominaciones", "ADenominaciones", "Ppal", 1, "Denominaciones de moneda", "4014", 1, 1)

		'
		'Configuración
		'
		GeneraOpciones(4, "4015", "Configuración", "AGrupo5", "Ppal", 1, "", "401", 0, 1)
		GeneraOpciones(4, "40151", "Empresas", "AEmpresas", "Ppal", 1, "Maestro de Empresas", "4015", 1, 1)
		GeneraOpciones(4, "40152", "Calendario", "ACalendario", "Ppal", 1, "Calendario del Sistema", "4015", 1, 1)
		GeneraOpciones(4, "40153", "Transacciones", "ATransacciones", "Ppal", 1, "Maestro de Transacciones", "4015", 1, 1)

		'
		'Movimiento
		'
		GeneraOpciones(4, "402", "Movimiento", "Movimiento", "Ppal", 1, "", "4", 0, 1)
		GeneraOpciones(4, "4021", "Movimientos", "Movimientos", "Ppal", 1, "Movimientos", "402", 0, 1)
		GeneraOpciones(4, "40211", "Documentos", "MDocumentos", "Ppal", 1, "Movimiento de Documentos", "4021", 1, 1)
		GeneraOpciones(4, "402111", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "40211", 1, 0)
		GeneraOpciones(4, "402112", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "40211", 1, 0)
		GeneraOpciones(4, "40212", "Movimientos de Caja", "MMovCaja", "Ppal", 1, "Movimientos de Caja", "4021", 1, 0)
		GeneraOpciones(4, "40213", "Punto de Venta", "MPtoVenta", "Ppal", 1, "Punto de Venta", "4021", 1, 0)
		GeneraOpciones(4, "402131", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "40213", 1, 0)
		GeneraOpciones(4, "402132", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "40213", 1, 0)
		GeneraOpciones(4, "402133", "Estado de Caja", "CmdEstadoCaja1", "EstadoDeCaja", -1, "Estado de Caja", "40213", 1, 0)
		GeneraOpciones(4, "402134", "Recuados", "CmdRecaudos", "Recaudos", -1, "Recaudos", "40213", 1, 0)
		GeneraOpciones(4, "402135", "Retiro", "CmdRetiro", "Retiro", -1, "Retiro", "40213", 1, 0)
		GeneraOpciones(4, "402136", "Cerrar Caja", "CmdCerrarCaja", "CerrarCaja", -1, "Cerrar Caja", "40213", 1, 0)
		GeneraOpciones(4, "40214", "Punto de Venta Tactil", "MPtoVentaTactil", "Ppal", 3, "Punto de Venta Táctil", "4021", 1, 0)
		GeneraOpciones(4, "402141", "Pago", "CmdPago", "Pago", 3, "Permite mostra laventana depago del F3", "40214", 1, 0)
		GeneraOpciones(4, "402142", "Comanda", "CmdComanda", "Comanda", 3, "Permite imprimir la comanda", "40214", 1, 0)
		GeneraOpciones(4, "402143", "Abrir cajon", "CmdAbrirCajon", "AbrirCajon", 3, "Abre cajon moneder", "40214", 1, 0)
		GeneraOpciones(4, "402144", "DIAN", "BtnDIAN", "DIAN", 3, "Envia Documento A la DIAN", "40214", 1, 0)
		GeneraOpciones(4, "40215", "Pagos", "MPagos", "Ppal", 3, "Pago de Documentos", "4021", 1, 1)
		GeneraOpciones(4, "40216", "Consulta Producto", "MconsultaProducto", "Ppal", 1, "Consulta de productos", "4021", 1, 0)
		GeneraOpciones(4, "4022", "Herramientas", "GHerramientas", "Ppal", 1, "Herramientas", "402", 0, 1)
		GeneraOpciones(4, "40221", "Opciones - Toma Física", "MTomaFisicaOpciones", "Ppal", 3, "Opciones Toma Física de Inventario", "4022", 1, 1)
		GeneraOpciones(4, "402211", "Toma Física", "MTomaFisica", "Ppal", 3, "Toma Física de Inventario", "40221", 1, 1)
		GeneraOpciones(4, "402212", "Toma Física por fecha", "MTomaFisicaFecha", "Ppal", 3, "Toma Física de Inventario por fecha", "40221", 1, 1)
		'GeneraOpciones(4, "40221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 3, "Toma Física de Inventario", "4022", 1, 1)

		GeneraOpciones(4, "4023", "Facturación Electrónica", "FacturaE", "Ppal", 1, "", "4", 0, 1)
		GeneraOpciones(4, "40231", "FacturaE", "FGFacturaE", "Ppal", 1, "FacturaE", "4023", 0, 1)
		GeneraOpciones(4, "402311", "Factura E", "MFacturaE", "Ppal", 1, "Facturación Electrónica", "40231", 1, 1)
		GeneraOpciones(4, "40232", "Adquiriente", "FGRecepcion", "Ppal", -1, "Recepción", "4023", 0, 1)
		GeneraOpciones(4, "402321", "Recepción", "MAutorizaRecepcion", "Ppal", 1, "Adquiriente", "40232", 1, 1)
		GeneraOpciones(4, "402322", "Gestion", "MAdquiriente", "Ppal", 1, "Adquiriente", "40232", 1, 1)
		'
		'PROCESOS
		'
		GeneraOpciones(4, "403", "Procesos", "Procesos", "Ppal", 1, "", "4", 0, 0)
		GeneraOpciones(4, "4031", "Generales", "Generales", "Ppal", 1, "Generales", "403", 0, 0)
		GeneraOpciones(4, "40311", "Inventario", "PInventario", "Ppal", 1, "Generación de Inventario", "4031", 1, 0)
		GeneraOpciones(4, "40312", "Cartera", "PCartera", "Ppal", 3, "Generación de Cartera", "4031", 1, 0)
		GeneraOpciones(4, "40314", "Puntos", "PPuntos", "Ppal", 3, "Puntos", "4031", 1, 0)

		'Opciones.idOpcion = "1033"
		'Opciones.nOpcion = "Pedidos"
		'Opciones.nControl = "PPedidos"
		'Opciones.nMenu = "Ppal"
		'Opciones.nEdicion = 1
		'Opciones.ndescripcion = "Pedidos"
		'Opciones.OpcionPadre = "103"
		'Opciones.IdImagen = 1
		'CrearOpcion(Opciones)

		'
		'INFORMES
		'
		GeneraOpciones(4, "404", "Informes", "Informes", "Ppal", 1, "Informes", "4", 0, 0)

		'
		'Informes mAESTROS
		'
		GeneraOpciones(4, "4040", "Informes Maestros", "IGrupo5", "Ppal", 1, "", "404", 0, 0)
		GeneraOpciones(4, "40401", "Maestros", "IMaestros", "Ppal", 1, "Informes de Maestros", "4040", 1, 0)
		GeneraOpciones(4, "404011", "Productos", "IProductos", "Ppal", 1, "Productos", "40401", 1, 0)
		GeneraOpciones(4, "404012", "Terceros", "ITerceros", "Ppal", 1, "Terceros", "40401", 1, 0)

		'
		'Informes de Movimientos
		'
		GeneraOpciones(4, "4041", "Informes Movimiento", "IGMovimiento", "Ppal", 1, "", "404", 0, 0)
		GeneraOpciones(4, "40411", "Documentos", "IDocumentos", "Ppal", 1, "Informes de Documentos", "4041", 1, 0)
		GeneraOpciones(4, "404111", "Documentos", "IDocumentos", "Ppal", 1, "Documentos", "40411", 1, 0)
		GeneraOpciones(4, "404112", "DocumentosT", "IDocumentosT", "Ppal", 1, "DocumentosT", "40411", 1, 0)
		GeneraOpciones(4, "404113", "Detalle", "IDetalle", "Ppal", 1, "Detalle", "40411", 1, 0)
		GeneraOpciones(4, "404114", "DetalleT", "IDetalleT", "Ppal", 1, "DetalleT", "40411", 1, 0)
		GeneraOpciones(4, "404115", "Comparativo", "IComparativo", "Ppal", 1, "Comparativo", "40411", 1, 0)
		GeneraOpciones(4, "404116", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "40411", 1, 0)
		GeneraOpciones(4, "404117", "Comprobante Informe Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Informe Diario", "40411", 1, 0)
		GeneraOpciones(4, "404118", "Comprobante Informe Diario-T", "IComprobanteDiario-T", "Ppal", 1, "Comprobante Informe Diario", "40411", 1, 0)
		GeneraOpciones(4, "404119", "Cuadre", "ICuadre", "Ppal", 1, "Cuadre", "40411", 1, 0)
		GeneraOpciones(4, "4041191", "Documentos-Pago", "IDocumentos-Pago", "Ppal", 1, "Documentos-Pago", "40411", 1, 0)
		GeneraOpciones(4, "4041192", "Documentos-Detalle", "IDocumentos-Detalle", "Ppal", 1, "Documentos-Detalle", "40411", 1, 0)
		GeneraOpciones(4, "4041193", "Formas De Pago", "IDocumentos", "Ppal", 1, "Formas De Pago", "40411", 1, 0)
		GeneraOpciones(4, "40412", "Cartera", "ICartera", "Ppal", 3, "Informes de Cartera", "4041", 1, 0)
		GeneraOpciones(4, "404121", "Cartera x Edades", "ICarteraxEdades", "Ppal", 3, "Cartera x Edades", "40412", 1, 0)
		GeneraOpciones(4, "404122", "Cartera x Tipo", "ICarteraxTipo", "Ppal", 3, "Cartera x Tipo", "40412", 1, 0)
		GeneraOpciones(4, "404123", "Extracto", "IExtracto", "Ppal", 3, "Extracto", "40412", 1, 0)
		GeneraOpciones(4, "404124", "Pagos", "IPagos", "Ppal", 3, "Pagos", "40412", 1, 0)
		GeneraOpciones(4, "404125", "PagosDet", "IPagosDet", "Ppal", 3, "PagosDet", "40412", 1, 0)
		GeneraOpciones(4, "404126", "Pagos Combinados", "IPagosCombinados", "Ppal", 3, "Pagos Combinados", "40412", 1, 0)
		GeneraOpciones(4, "404127", "Movimiento", "IMovimiento", "Ppal", 3, "Movimiento", "40412", 1, 0)
		GeneraOpciones(4, "40413", "Inventarios", "IInventarios", "Ppal", 1, "Informes de Inventarios", "4041", 1, 0)
		GeneraOpciones(4, "404131", "Kardex", "IKardex", "Ppal", 1, "Kardex", "40413", 1, 0)
		GeneraOpciones(4, "404132", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "40413", 1, 0)
		GeneraOpciones(4, "404133", "Máximos y Mínimos", "IMaximosyMinimos", "Ppal", 2, "Máximos y Mínimos", "40413", 1, 0)
		GeneraOpciones(4, "404134", "Diferencias en Físico", "IDiferenciasenFisico", "Ppal", 1, "Diferencias en Físico", "40413", 1, 0)
		GeneraOpciones(4, "404135", "Rotación de Inventarios", "IRotaciondeInventarios", "Ppal", 1, "Rotación de Inventarios", "40413", 1, 0)
		GeneraOpciones(4, "404136", "Productos Sin Movimiento", "IProductosSinMovimiento", "Ppal", 1, "Productos Sin Movimiento", "40413", 1, 0)
		GeneraOpciones(4, "404137", "Ensamble", "IEnsamble", "Ppal", 2, "Ensamble", "40413", 1, 0)
		GeneraOpciones(4, "404138", "Ultimo Costo", "IUltimoCosto", "Ppal", 1, "Ultimo Costo", "40413", 3, 0)

		If Cl_VariablesGlobales.IdEdicion >= 3 Then
			CrearOpcion(Opciones)

		End If
		GeneraOpciones(4, "404138", "Saldos Vs Pedidos", "ISaldosVsPedidos", "Ppal", 1, "Saldos Vs Pedidos", "40413", 1, 0)
		'CrearOpcion(Opciones)
		GeneraOpciones(4, "404139", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento de Productos", "40413", 1, 0)

		'Punto de venta
		GeneraOpciones(4, "40414", "Punto de Venta", "IPtoVenta", "Ppal", 1, "Informes del Punto de Venta", "4041", 1, 0)
		GeneraOpciones(4, "404141", "Caja", "ICaja", "Ppal", 1, "Caja", "40414", 1, 0)
		GeneraOpciones(4, "404142", "Denominacion", "IDenominacion", "Ppal", 1, "Mvto por Denominacion", "40414", 1, 0)
		GeneraOpciones(4, "404143", "Detalle Caja", "IDetalleCaja", "Ppal", 1, "Detalle Caja", "40414", 1, 0)
		GeneraOpciones(4, "404144", "CuadreCaja", "ICuadreCaja", "Ppal", 1, "Cuadre Caja", "40414", 1, 0)

		GeneraOpciones(4, "40415", "Reporte Documentos", "IReporteDocumento", "Ppal", 3, "Reporte Documentos", "4041", 1, 0)
		'GeneraOpciones(4, "404151", "Reporte Documentos", "IReporteDocumento", "Ppal", 3, "Reporte Documentos", "40415", 1, 0)

		'Informes de Gestion
		'
		GeneraOpciones(4, "4042", "Informes Gestion", "IGGestion", "Ppal", 1, "Informes Gestion", "404", 0, 0)
		'GeneraOpciones(4, "40421", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "4042", 1, 1)
		'GeneraOpciones(4, "404211", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "40421", 1, 1)
		GeneraOpciones(4, "40422", "Costos", "ICostos", "Ppal", 3, "Informes de Costos", "4042", 1, 0)
		GeneraOpciones(4, "404221", "Utilidad Operativa", "IUtilidadOperativa", "Ppal", 3, "Utilidad Operativa", "40422", 1, 0)

		' Informes Seguridad
		GeneraOpciones(4, "4049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "404", 0, 0)
		GeneraOpciones(4, "40491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "4049", 1, 0)
		GeneraOpciones(4, "404911", "Usuarios", "IUsuarios", "Ppal", 3, "Informes de Usuarios", "40491", 1, 0)
		GeneraOpciones(4, "404912", "Perfiles", "IPerfiles", "Ppal", 3, "Informes de Perfiles", "40491", 1, 0)
		GeneraOpciones(4, "404913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "40491", 1, 0)
		GeneraOpciones(4, "404914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "40491", 1, 0)
		GeneraOpciones(4, "404915", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "40491", 1, 0)

		'
		'Herramientas
		'
		GeneraOpciones(4, "405", "Herramientas", "Herramientas", "Ppal", 1, "", "4", 0, 1)
		GeneraOpciones(4, "4051", "Usuarios", "GUsuarios", "Ppal", 1, "", "405", 0, 1)
		GeneraOpciones(4, "40511", "Usuarios", "HUsuarios", "Ppal", 1, "Maestro de Usuarios", "4051", 1, 1)
		GeneraOpciones(4, "40512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", 1, "Permisos x Usuario", "4051", 1, 1)
		GeneraOpciones(4, "40513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "4051", 1, 0)
		GeneraOpciones(4, "4052", "Perfiles", "GPerfiles", "Ppal", 1, "Perfiles", "405", 0, 1)
		GeneraOpciones(4, "40521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "4052", 1, 1)
		GeneraOpciones(4, "40522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "4052", 1, 1)
		GeneraOpciones(4, "40523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "4052", 1, 1)
		GeneraOpciones(4, "40524", "Cambio Periodo", "HCambioPeriodo", "Ppal", 1, "Cambio Periodo x Perfil", "4052", 1, 0)
		GeneraOpciones(4, "4053", "Administracion", "GAdministracion", "Ppal", 1, "", "405", 0, 1)
		GeneraOpciones(4, "40531", "Abrir Periodo", "HuCerrado", "Ppal", 1, "Abrir Periodo Actual", "4053", 1, 0)
		GeneraOpciones(4, "40532", "Parámetros", "HuParametros", "Ppal", 1, "Parámetros Generales del Sistema", "4053", 1, 0)
		GeneraOpciones(4, "40533", "Parametros Año", "HuParametrosAno", "Ppal", 1, "Parámetros x Año", "4053", 1, 1)
		GeneraOpciones(4, "40534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "4053", 1, 1)
		GeneraOpciones(4, "40535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "4053", 1, 0)
		GeneraOpciones(4, "40536", "Cambio Clave Compañía", "HACAMBIOCC", "Ppal", 1, "Cambio Clave Compañía", "4053", 1, 0)
		GeneraOpciones(4, "40537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "4053", 1, 0)
		GeneraOpciones(4, "40538", "Copia Seguridad", "HaCopiasSeg", "Ppal", 1, "Copias de Seguridad de la base de datos", "4053", 1, 0)
		GeneraOpciones(4, "40539", "Diseñador Local", "HaDisenoLocal", "Ppal", 3, "Diseñador de Locales", "4053", 1, 0)
		GeneraOpciones(4, "4053A", "Parámetros Cia", "HuParametrosCia", "Ppal", 1, "Parámetros Generales de la Compañia", "4053", 1, 0)
		GeneraOpciones(4, "4054", "Interfaz", "GInterfaz", "Ppal", 1, "", "405", 0, 0)
		GeneraOpciones(4, "40541", "Contabilidad", "HIContabilidad", "Ppal", 1, "Interfaz Contable", "4054", 1, 0)
		GeneraOpciones(4, "40542", "Archivos", "HInterfaz", "Ppal", 1, "Archivos", "4054", 1, 0)


		'
		'Utilitarios
		'
		GeneraOpciones(4, "406", "Utilitarios", "Utilitarios", "Ppal", 1, "", "4", 0, 0)
		GeneraOpciones(4, "4061", "Generales", "GGenerales", "Ppal", 1, "Generales", "406", 0, 0)
		GeneraOpciones(4, "40611", "Visor Gerencial POS", "UGVisor", "Ppal", 3, "Visor Gerencial Puntos de Venta", "4061", 1, 1)
		GeneraOpciones(4, "40612", "Transporte Datos", "UTransporteDatos", "Ppal", 3, "Transporte de Datos", "4061", 1, 0)
		GeneraOpciones(4, "40613", "Activar", "UActivaDocumentos", "Ppal", 1, "Activar de Documentos", "4061", 1, 0)
		GeneraOpciones(4, "40614", "Generales", "UGenerales", "Ppal", 1, "Generales", "4061", 1, 0)
		GeneraOpciones(4, "40615", "Asignar Precios", "UAsingnarPreciosVenta", "Ppal", 2, "Asignar Precios de Venta", "4061", 1, 0)
		GeneraOpciones(4, "40616", "Puntos", "UPuntos", "Ppal", 3, "parametrizacion de Puntos", "4061", 1, 0)
		GeneraOpciones(4, "40617", "Ofertas", "UOfertas", "Ppal", 3, "parametrizacion de Ofertas", "4061", 1, 0)
		'Otras Aplicaciones
		'
		GeneraOpciones(4, "499", "Otras Aplicaciones", "UOtrasAP", "Ppal", 3, "", "4", 0, 1)
		GeneraOpciones(4, "4991", "Maestros", "UMOtrasAp", "Ppal", 3, "Maestros otras aplicaciones", "499", 0, 1)
		GeneraOpciones(4, "499101", "Plan de Cuentas", "APlanContable", "Ppal", 3, "Maestro Plan Contable", "4991", 1, 1)
		GeneraOpciones(4, "499102", "Causas", "CRMCausas", "Ppal", 3, "Maestro Causas", "4991", 1, 0)


		Return OpcionesVersion
	End Function

	''' <summary>
	''' Obtiene las opciones de la aplicación HGINet Ganadero
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>Opciones</returns>
	''' <remarks><see>
	'''    CrearOpcion
	''' </see></remarks>
	Private Shared Function OpcionesHginetGan() As OpcionesHgi()
		Dim Opciones As OpcionesHgi = Nothing

		Opciones.Aplicacion = 0
		Opciones.idOpcion = "0"
		Opciones.nOpcion = "Opciones"
		Opciones.nControl = "Opciones"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.OpcionPadre = "0"
		Opciones.IdImagen = 0
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)

		'
		'
		Opciones.Aplicacion = 6
		Opciones.idOpcion = "6"
		Opciones.nOpcion = "HgiNet Ganadero"
		Opciones.nControl = "HgiNetGanadero"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.OpcionPadre = "0"
		Opciones.IdImagen = 0
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)


		'
		'
		Opciones.idOpcion = "601"
		Opciones.nOpcion = "Archivos"
		Opciones.nControl = "Archivos"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.OpcionPadre = "6"
		Opciones.IdImagen = 0
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)

		'
		'GRUPO DE MAESTROS
		'
		Opciones.idOpcion = "6011"
		Opciones.nOpcion = "Maestros"
		Opciones.nControl = "AGrupo1"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "601"
		Opciones.IdImagen = 0
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60111"
		Opciones.nOpcion = "Animales"
		Opciones.nControl = "AAnimales"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Maestra de Animales"
		Opciones.OpcionPadre = "6011"
		Opciones.IdImagen = 1
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)


		'
		'Configuración
		'
		Opciones.idOpcion = "6015"
		Opciones.nOpcion = "Configuración"
		Opciones.nControl = "AGrupo5"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "601"
		Opciones.IdImagen = 0
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60151"
		Opciones.nOpcion = "Empresas"
		Opciones.nControl = "AEmpresas"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Maestro de Empresas"
		Opciones.OpcionPadre = "6015"
		Opciones.IdImagen = 1
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)


		'
		Opciones.idOpcion = "602"
		Opciones.nOpcion = "Movimiento"
		Opciones.nControl = "Movimientos"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "6"
		Opciones.IdImagen = 0
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "6021"
		Opciones.nOpcion = "Documentos"
		Opciones.nControl = "MDocumentos"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Movimiento de Documentos"
		Opciones.OpcionPadre = "602"
		Opciones.IdImagen = 1
		Opciones.HabAuditoria = 1
		CrearOpcion(Opciones)

		'
		'PROCESOS
		'
		Opciones.idOpcion = "603"
		Opciones.nOpcion = "Procesos"
		Opciones.nControl = "Procesos"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "6"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		Opciones.idOpcion = "6031"
		Opciones.nOpcion = "Inventario"
		Opciones.nControl = "PInventario"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Generación de Inventario"
		Opciones.OpcionPadre = "603"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)
		'
		'INFORMES
		'
		Opciones.idOpcion = "604"
		Opciones.nOpcion = "Informes"
		Opciones.nControl = "Informes"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Informes"
		Opciones.OpcionPadre = "6"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		'
		'Informes mAESTROS
		'
		Opciones.idOpcion = "6040"
		Opciones.nOpcion = "Informes Maestros"
		Opciones.nControl = "IGrupo5"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "604"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)


		Opciones.idOpcion = "60401"
		Opciones.nOpcion = "Maestros"
		Opciones.nControl = "IMaestros"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Informes de Maestros"
		Opciones.OpcionPadre = "6040"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		'
		'Informes de Movimientos
		'
		Opciones.idOpcion = "6041"
		Opciones.nOpcion = "Informes Generales"
		Opciones.nControl = "IGGenerales"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "604"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)


		Opciones.idOpcion = "60411"
		Opciones.nOpcion = "Inventario"
		Opciones.nControl = "IInventario"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Informes de Inventarios"
		Opciones.OpcionPadre = "6041"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		'
		'Herramientas
		'
		Opciones.idOpcion = "605"
		Opciones.nOpcion = "Herramientas"
		Opciones.nControl = "Herramientas"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "6"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		Opciones.idOpcion = "6051"
		Opciones.nOpcion = "Usuarios"
		Opciones.nControl = "HGrupo1"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "605"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60511"
		Opciones.nOpcion = "Usuarios"
		Opciones.nControl = "HUsuarios"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Maestro de Usuarios"
		Opciones.OpcionPadre = "6051"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60512"
		Opciones.nOpcion = "Permisos x Usuario"
		Opciones.nControl = "HPermisosUsuario"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Permisos X Usuario"
		Opciones.OpcionPadre = "6051"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60513"
		Opciones.nOpcion = "Cambio Clave"
		Opciones.nControl = "HCambioClave"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Cambio de Clave del Usuario Actual"
		Opciones.OpcionPadre = "6051"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "6052"
		Opciones.nOpcion = "Perfiles"
		Opciones.nControl = "HGrupo2"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Perfiles"
		Opciones.OpcionPadre = "605"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60521"
		Opciones.nOpcion = "Perfiles"
		Opciones.nControl = "HPerfiles"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Perfiles de Seguridad del Sistema"
		Opciones.OpcionPadre = "6052"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60522"
		Opciones.nOpcion = "Permisos x Perfil"
		Opciones.nControl = "HPermisosPerfil"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Permisos x Perfil"
		Opciones.OpcionPadre = "6052"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60523"
		Opciones.nOpcion = "Usuarios x Perfil"
		Opciones.nControl = "HUsuariosPerfil"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Usuarios x Perfil"
		Opciones.OpcionPadre = "6052"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)


		Opciones.idOpcion = "6053"
		Opciones.nOpcion = "Administracion"
		Opciones.nControl = "HGrupo3"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "605"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60531"
		Opciones.nOpcion = "Abrir Periodo"
		Opciones.nControl = "HuCerrado"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Abrir Periodo Actual"
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60532"
		Opciones.nOpcion = "Parámetros"
		Opciones.nControl = "HuParametros"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Parámetros Generales del Sistema"
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)


		Opciones.idOpcion = "60534"
		Opciones.nOpcion = "Formatos"
		Opciones.nControl = "HaFormatos"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Formatos de impresión de documentos"
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60535"
		Opciones.nOpcion = "Auditoría"
		Opciones.nControl = "HaAuditoria"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 3
		Opciones.ndescripcion = "Auditoría del Sistema"
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60536"
		Opciones.nOpcion = "Cambio Clave Compañía"
		Opciones.nControl = "HACAMBIOCC"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Cambio de clave compañias"
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60537"
		Opciones.nOpcion = "Consultas"
		Opciones.nControl = "HaConsultas"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Consultas a la base de datos"
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60538"
		Opciones.nOpcion = "Visor Gerencial"
		Opciones.nControl = "UFVisorGerencial"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Visor Gerencial "
		Opciones.OpcionPadre = "6053"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)


		Opciones.idOpcion = "6054"
		Opciones.nOpcion = "Interfaz"
		Opciones.nControl = "HGrupo4"
		Opciones.nMenu = "Ppal"
		Opciones.OpcionPadre = "605"
		Opciones.IdImagen = 0
		Opciones.nEdicion = 1
		CrearOpcion(Opciones)

		Opciones.idOpcion = "60541"
		Opciones.nOpcion = "Contabilidad"
		Opciones.nControl = "HEContabilidad"
		Opciones.nMenu = "Ppal"
		Opciones.OpcionPadre = "6054"
		Opciones.IdImagen = 1
		Opciones.nEdicion = 1
		CrearOpcion(Opciones)


		'
		''crm
		'
		Opciones.idOpcion = "606"
		Opciones.nOpcion = "Crm"
		Opciones.nControl = "Crm"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Crm"
		Opciones.OpcionPadre = "6"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)

		'

		'
		Opciones.idOpcion = "6060"
		Opciones.nOpcion = "Visor"
		Opciones.nControl = "CGVisorGerencial"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = ""
		Opciones.OpcionPadre = "606"
		Opciones.IdImagen = 0
		CrearOpcion(Opciones)


		Opciones.idOpcion = "60601"
		Opciones.nOpcion = "Visor"
		Opciones.nControl = "UFVisorGerencial"
		Opciones.nMenu = "Ppal"
		Opciones.nEdicion = 1
		Opciones.ndescripcion = "Visor"
		Opciones.OpcionPadre = "6060"
		Opciones.IdImagen = 1
		CrearOpcion(Opciones)

		' 


		Return OpcionesVersion
	End Function

	Private Shared Function OpcionesHginetSmart() As OpcionesHgi()

		GeneraOpciones(1, "12", "HGI CRM", "12", "Ppal", 1, "", "HGI CRM", 0, 0)
		GeneraOpciones(1, "12-1", "Hgi Administrativo", "12-1", "Ppal", 1, "", "12", 0, 0)
		GeneraOpciones(1, "12-10", "HGI Móvil", "12-10", "Ppal", 1, "", "12", 0, 0)
		GeneraOpciones(1, "12-10-1", "Seguimiento", "12-10-1", "Item", 1, "", "12-10", 0, 0)
		GeneraOpciones(1, "12-10-101", "Seguimiento por Tiempo", "12-10-101", "SubItem", 1, "", "12-10-1", 0, 0)
		GeneraOpciones(1, "12-10-102", "Seguimiento por Documento", "12-10-102", "SubItem", 1, "", "12-10-1", 0, 0)

		'se valida si el nit del registro es de ARROW MEDICA para crear los permisos de informes diseñados para ellos
		If Cl_VariablesGlobales.IdNitEmpresa = "811001723" Then
			GeneraOpciones(1, "12-1-1", "Consultas", "12-1-1", "Ppal", 3, "", "12-1", 0, 0)
			GeneraOpciones(1, "12-1-101", "Documentos", "12-1-101", "Item", 3, "", "12-1-1", 0, 0)
			GeneraOpciones(1, "12-1-1011", "Reporte Documento Detallado", "12-1-1011", "SubItem", 3, "", "12-1-101", 0, 0)
			GeneraOpciones(1, "12-1-1012", "Reporte Pedidos Pendientes", "12-1-1012", "SubItem", 3, "", "12-1-101", 0, 0)
			GeneraOpciones(1, "12-1-102", "Cartera", "12-1-102", "Item", 1, "", "12-1-1", 0, 0)
			GeneraOpciones(1, "12-1-1021", "Reporte Cartera", "12-1-1021", "SubItem", 3, "", "12-1-102", 0, 0)
			GeneraOpciones(1, "12-1-1022", "Reporte Recaudo", "12-1-1022", "SubItem", 3, "", "12-1-102", 0, 0)
			GeneraOpciones(1, "12-1-103", "Productos", "12-1-103", "Item", 3, "", "12-1-1", 0, 0)
			GeneraOpciones(1, "12-1-1031", "Reporte Saldos Inventario Detallado", "12-1-1031", "SubItem", 3, "", "12-1-103", 0, 0)
		End If

		GeneraOpciones(1, "12-1-2", "CRM", "12-1-2", "Ppal", 3, "", "12-1", 0, 0)
		GeneraOpciones(1, "12-1-201", "Casos", "12-1-201", "SubItem", 3, "", "12-1-2", 0, 0)
		GeneraOpciones(1, "12-1-202", "Agenda", "12-1-202", "SubItem", 3, "", "12-1-2", 0, 0)
		GeneraOpciones(1, "12-1-203", "Registro de visitas", "12-1-203", "SubItem", 3, "", "12-1-2", 0, 0)
		GeneraOpciones(1, "12-1-204", "Indicadores CRM", "12-1-204", "SubItem", 3, "", "12-1-2", 0, 0)

		GeneraOpciones(1, "12-1-205", "Puntos Colombia", "12-1-205", "SubItem", 3, "", "12-1-2", 0, 0)
		GeneraOpciones(1, "12-1-2051", "Informe Transaccional", "12-1-2051", "SubItem", 3, "", "12-1-205", 0, 0)

		GeneraOpciones(1, "12-1-3", "Pagos Clientes", "12-1-3", "Ppal", 3, "", "12-1", 0, 0)
		GeneraOpciones(1, "12-1-301", "Pagos en Línea", "12-1-301", "SubItem", 3, "", "12-1-3", 0, 0)
		GeneraOpciones(1, "12-1-302", "Consulta de Pagos", "12-1-302", "SubItem", 3, "", "12-1-3", 0, 0)
		GeneraOpciones(1, "12-1-303", "Pagos en Proceso", "12-1-303", "SubItem", 3, "", "12-1-3", 0, 0)
		GeneraOpciones(1, "12-1-304", "Pagos Procesados", "12-1-304", "SubItem", 3, "", "12-1-3", 0, 0)
		GeneraOpciones(1, "12-1-4", "Archivos", "12-1-4", "Ppal", 2, "", "12-1", 0, 0)
		GeneraOpciones(1, "12-1-401", "Terceros", "12-1-401", "Item", 2, "", "12-1-4", 0, 0)
		GeneraOpciones(1, "12-1-4011", "Información General Tercero", "12-1-4011", "SubItem", 2, "", "12-1-401", 0, 0)
		GeneraOpciones(1, "12-1-402", "Productos y/o Servicios", "12-1-402", "Item", 3, "", "12-1-4", 0, 0)
		GeneraOpciones(1, "12-1-4021", "Productos por Tercero", "12-1-4021", "SubItem", 3, "", "12-1-402", 0, 0)

		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
			GeneraOpciones(1, "12-1-40211", "Costo", "12-1-40211", "SubItem", 3, "", "12-1-4021", 0, 0)
		End If

		GeneraOpciones(1, "12-1-5", "Transacciones", "12-1-5", "Ppal", 3, "", "12-1", 0, 0)
		GeneraOpciones(1, "12-1-501", "Ecommerce", "12-1-501", "SubItem", 3, "", "12-1-5", 0, 0)
		GeneraOpciones(1, "12-1-502", "Historial de Compras", "12-1-502", "SubItem", 3, "", "12-1-5", 0, 0)

		GeneraOpciones(1, "12-1-6", "Pagos Proveedores", "12-1-6", "Ppal", 3, "", "12-1", 0, 0)
		GeneraOpciones(1, "12-1-601", "Consulta de Cartera", "12-1-601", "SubItem", 3, "", "12-1-6", 0, 0)
		GeneraOpciones(1, "12-1-602", "Consulta de Pagos", "12-1-602", "SubItem", 3, "", "12-1-6", 0, 0)
		'Informes
		GeneraOpciones(1, "12-1-7", "Consultas", "12-1-7", "Ppal", 3, "", "12-1", 0, 0)
		GeneraOpciones(1, "12-1-701", "Documentos", "12-1-701", "Item", 3, "", "12-1-7", 0, 0)
		GeneraOpciones(1, "12-1-7011", "Reporte Documentos", "12-1-7011", "SubItem", 3, "", "12-1-701", 0, 0)
		GeneraOpciones(1, "12-1-7012", "Reporte Ventas por Vendedor", "12-1-7012", "SubItem", 3, "", "12-1-701", 0, 0)
		GeneraOpciones(1, "12-1-702", "Cartera", "12-1-702", "Item", 3, "", "12-1-7", 0, 0)
		GeneraOpciones(1, "12-1-7021", "Reporte Cartera", "12-1-7021", "SubItem", 3, "", "12-1-702", 0, 0)
		GeneraOpciones(1, "12-1-7022", "Reporte Recaudos", "12-1-7022", "SubItem", 3, "", "12-1-702", 0, 0)
		GeneraOpciones(1, "12-1-703", "Productos y/o Servicios", "12-1-703", "Item", 3, "", "12-1-7", 0, 0)
		GeneraOpciones(1, "12-1-7031", "Informe por Demanda", "12-1-7031", "Item", 3, "", "12-1-703", 0, 0)

		Return OpcionesVersion
	End Function

	Private Shared Function OpcionesServiciosWebAdm() As OpcionesHgi()

		GeneraOpciones("1", "111", "HGI Servicios Web", "11", "Ppal", "1", "", "111", 0, 0)
		GeneraOpciones("1", "11-1", "HGI Administrativo", "11-1", "Ppal", "1", "", "111", 0, 0)
		GeneraOpciones("1", "11-1-1", "Archivos", "11-1-1", "Ppal", "1", "", "11-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1", "Productos y/o Servicios", "11-1-1-1", "Ppal", "1", "", "11-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-1", "Líneas", "11-1-1-1-1", "Ppal", "1", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-2", "Grupos", "11-1-1-1-2", "Ppal", "1", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-3", "Clases", "11-1-1-1-3", "Ppal", "1", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-4", "Tipos", "11-1-1-1-4", "Ppal", "1", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-5", "Productos", "11-1-1-1-5", "Ppal", "1", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-6", "Parámetro 1 Productos", "11-1-1-1-6", "Ppal", "1", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-7", "Categorías", "11-1-1-1-7", "Ppal", "3", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-8", "Tallas", "11-1-1-1-8", "Ppal", "3", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-1-9", "Colores", "11-1-1-1-9", "Ppal", "3", "", "11-1-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-2", "Terceros", "11-1-1-2", "Ppal", "2", "", "11-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-2-1", "Tipos Tercero", "11-1-1-2-1", "Ppal", "2", "", "11-1-1-2", 0, 0)
		GeneraOpciones("1", "11-1-1-2-2", "Terceros", "11-1-1-2-2", "Ppal", "2", "", "11-1-1-2", 0, 0)
		GeneraOpciones("1", "11-1-1-2-3", "Parámetros", "11-1-1-2-3", "Ppal", "2", "", "11-1-1-2", 0, 0)
		GeneraOpciones("1", "11-1-1-2-5", "Vendedores", "11-1-1-2-5", "Ppal", "2", "", "11-1-1-2", 0, 0)
		GeneraOpciones("1", "11-1-1-3", "Localización", "11-1-1-3", "Ppal", "1", "", "11-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-3-1", "Bodegas", "11-1-1-3-1", "Ppal", "3", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-2", "Ubicaciones", "11-1-1-3-2", "Ppal", "3", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-3", "Ciudades", "11-1-1-3-3", "Ppal", "1", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-4", "Sucursales", "11-1-1-3-4", "Ppal", "1", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-5", "Centros Costos", "11-1-1-3-5", "Ppal", "2", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-6", "SubCentros Costos", "11-1-1-3-6", "Ppal", "2", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-7", "Barrios", "11-1-1-3-7", "Ppal", "3", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-3-8", "Zonas", "11-1-1-3-8", "Ppal", "3", "", "11-1-1-3", 0, 0)
		GeneraOpciones("1", "11-1-1-4", "Impuestos y Unidades", "11-1-1-4", "Ppal", "1", "", "11-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-4-1", "Tarifas de Iva", "11-1-1-4-1", "Ppal", "1", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-2", "Conceptos Pago", "11-1-1-4-2", "Ppal", "3", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-3", "Retención en la Fte", "11-1-1-4-3", "Ppal", "2", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-4", "Unidades", "11-1-1-4-4", "Ppal", "1", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-5", "Bancos", "11-1-1-4-5", "Ppal", "3", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-6", "Formas de Pago", "11-1-1-4-6", "Ppal", "3", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-7", "Tarifas Impuesto 1", "11-1-1-4-7", "Ppal", "3", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-4-8", "Cambio Monedas", "11-1-1-4-8", "Ppal", "3", "", "11-1-1-4", 0, 0)
		GeneraOpciones("1", "11-1-1-5", "Configuración", "11-1-1-5", "Ppal", "1", "", "11-1-1", 0, 0)
		GeneraOpciones("1", "11-1-1-5-1", "Empresas", "11-1-1-5-1", "Ppal", "1", "", "11-1-1-5", 0, 0)
		GeneraOpciones("1", "11-1-1-5-2", "Transacciones", "11-1-1-5-2", "Ppal", "3", "", "11-1-1-5", 0, 0)
		GeneraOpciones("1", "11-1-1-5-3", "Tipos Cartera", "11-1-1-5-3", "Ppal", "3", "", "11-1-1-5", 0, 0)
		GeneraOpciones("1", "11-1-2", "Movimientos", "11-1-2", "Ppal", "2", "", "11-1", 0, 0)
		GeneraOpciones("1", "11-1-2-1", "Movimientos", "11-1-2-1", "Ppal", "2", "", "11-1-2", 0, 0)
		GeneraOpciones("1", "11-1-2-1-1", "Documentos", "11-1-2-1-1", "Ppal", "2", "", "11-1-2-1", 0, 0)
		GeneraOpciones("1", "11-1-2-1-2", "Pagos", "11-1-2-1-2", "Ppal", "2", "", "11-1-2-1", 0, 0)
		GeneraOpciones("1", "11-1-3", "Consultas", "11-1-3", "Ppal", "2", "", "11-1", 0, 0)
		GeneraOpciones("1", "11-1-3-1", "Cartera", "11-1-3-1", "Ppal", "3", "", "11-1-3", 0, 0)
		GeneraOpciones("1", "11-1-4", "Herramientas", "11-1-4", "Ppal", "2", "", "11-1", 0, 0)
		GeneraOpciones("1", "11-1-4-1", "Usuarios", "11-1-4-1", "Ppal", "2", "", "11-1-4", 0, 0)
		GeneraOpciones("1", "11-1-4-1-1", "Usuarios", "11-1-4-1-1", "Ppal", "2", "", "11-1-4-1", 0, 0)
		GeneraOpciones("1", "11-1-4-1-2", "Permisos", "11-1-4-1-2", "Ppal", "2", "", "11-1-4-1", 0, 0)
		GeneraOpciones("1", "11-1-4-2", "Administración", "11-1-4-2", "Ppal", "3", "", "11-1-4", 0, 0)
		GeneraOpciones("1", "11-1-4-2-1", "Parámetros Cia", "11-1-4-2-1", "Ppal", "3", "", "11-1-4-2", 0, 0)
		GeneraOpciones("1", "11-1-5", "CRM", "11-1-5", "Ppal", "2", "", "11-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1", "Maestros CRM", "11-1-5-1", "Ppal", "2", "", "11-1-5", 0, 0)
		GeneraOpciones("1", "11-1-5-1-1", "Áreas", "11-1-5-1-1", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-2", "Área Clasificación", "11-1-5-1-2", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-3", "Área Estado", "11-1-5-1-3", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-4", "Estados", "11-1-5-1-4", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-5", "Referencias de Casos", "11-1-5-1-5", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-6", "Causas", "11-1-5-1-6", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-7", "Competidores", "11-1-5-1-7", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-8", "Fuentes", "11-1-5-1-8", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-9", "Resultados", "11-1-5-1-9", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-10", "Niveles", "11-1-5-1-10", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-11", "Diagnósticos de Casos", "11-1-5-1-11", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-12", "Versiones", "11-1-5-1-12", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-13", "Actividades de Casos", "11-1-5-1-13", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-14", "Actividades Tipo Evento", "11-1-5-1-14", "Ppal", "2", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-15", "Líneas  Ref", "11-1-5-1-15", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-16", "Marca  Ref", "11-1-5-1-16", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-17", "Oportunidades Edades", "11-1-5-1-17", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-18", "Oportunidades Presupuesto", "11-1-5-1-18", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-1-19", "Tipo Evento", "11-1-5-1-19", "Ppal", "3", "", "11-1-5-1", 0, 0)
		GeneraOpciones("1", "11-1-5-2", "Servicio", "11-1-5-2", "Ppal", "3", "", "11-1-5", 0, 0)
		GeneraOpciones("1", "11-1-5-2-1", "Contrato", "11-1-5-2-1", "Ppal", "3", "", "11-1-5-2", 0, 0)
		GeneraOpciones("1", "11-1-5-2-2", "Agenda", "11-1-5-2-2", "Ppal", "3", "", "11-1-5-2", 0, 0)
		GeneraOpciones("1", "11-1-5-2-3", "Casos", "11-1-5-2-3", "Ppal", "3", "", "11-1-5-2", 0, 0)
		GeneraOpciones("1", "11-1-5-2-4", "Llamadas", "11-1-5-2-4", "Ppal", "3", "", "11-1-5-2", 0, 0)
		GeneraOpciones("1", "11-1-5-3", "Gestión comercial", "11-1-5-3", "Ppal", "3", "", "11-1-5", 0, 0)
		GeneraOpciones("1", "11-1-5-3-1", "Oportunidades", "11-1-5-3-1", "Ppal", "3", "", "11-1-5-3", 0, 0)
		GeneraOpciones("1", "11-1-5-4", "Gestión Documental", "11-1-5-4", "Ppal", "3", "", "11-1-5", 0, 0)
		GeneraOpciones("1", "11-1-5-4-1", "Documentos", "11-1-5-4-1", "Ppal", "3", "", "11-1-5-4", 0, 0)
		GeneraOpciones("1", "11-1-5-4-2", "Clases", "11-1-5-4-2", "Ppal", "3", "", "11-1-5-4", 0, 0)
		GeneraOpciones("1", "11-1-5-4-3", "Tipos", "11-1-5-4-3", "Ppal", "3", "", "11-1-5-4", 0, 0)
		GeneraOpciones("1", "11-1-6", "Utilitarios", "11-1-6", "Ppal", "3", "", "11-1", 0, 0)
		GeneraOpciones("1", "11-1-6-1", "Utilidades", "11-1-6-1", "Ppal", "3", "", "11-1-6", 0, 0)
		GeneraOpciones("1", "11-1-6-1-1", "Admon Turno", "11-1-6-1-1", "Ppal", "3", "", "11-1-6-1", 0, 0)
		Return OpcionesVersion
	End Function

	Private Shared Function OpcionesServiciosWebConta() As OpcionesHgi()

		GeneraOpciones("2", "211", "HGI Servicios  Web", "11", "Ppal", "1", "", "211", 0, 0)
		GeneraOpciones("2", "11-2", "HGI Contable", "11-2", "Ppal", "1", "", "211", 0, 0)
		GeneraOpciones("2", "11-2-1", "Archivos", "11-2-1", "Ppal", "2", "", "11-2", 0, 0)
		GeneraOpciones("2", "11-2-1-1", "Maestros", "11-2-1-1", "Ppal", "2", "", "11-2-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-1", "Plan de Cuentas", "11-2-1-1-1", "Ppal", "2", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-2", "Sucursales", "11-2-1-1-3", "Ppal", "1", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-3", "Centros Costos", "11-2-1-1-4", "Ppal", "2", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-4", "SubCentros Costos", "11-2-1-1-5", "Ppal", "2", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-5", "Ciudades", "11-2-1-1-6", "Ppal", "1", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-6", "Bancos", "11-2-1-1-7", "Ppal", "3", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-1-7", "Estados", "11-2-1-1-8", "Ppal", "3", "", "11-2-1-1", 0, 0)
		GeneraOpciones("2", "11-2-1-2", "Terceros", "11-2-1-2", "Ppal", "2", "", "11-2-1", 0, 0)
		GeneraOpciones("2", "11-2-1-2-1", "Terceros", "11-2-1-2-1", "Ppal", "2", "", "11-2-1-2", 0, 0)
		GeneraOpciones("2", "11-2-1-2-2", "Grupos Contables", "11-2-1-2-2", "Ppal", "2", "", "11-2-1-2", 0, 0)
		GeneraOpciones("2", "11-2-1-3", "Configuración", "11-2-1-3", "Ppal", "1", "", "11-2-1", 0, 0)
		GeneraOpciones("2", "11-2-1-3-1", "Empresas", "11-2-1-3-1", "Ppal", "1", "", "11-2-1-3", 0, 0)
		GeneraOpciones("2", "11-2-1-4", "Activos Fijos", "11-2-1-4", "Ppal", "2", "", "11-2-1", 0, 0)
		GeneraOpciones("2", "11-2-1-4-1", "Activos", "11-2-1-4-1", "Ppal", "2", "", "11-2-1-4", 0, 0)
		GeneraOpciones("2", "11-2-1-4-2", "Grupos Activos", "11-2-1-4-2", "Ppal", "2", "", "11-2-1-4", 0, 0)
		GeneraOpciones("2", "11-2-1-4-3", "Ubicaciones", "11-2-1-4-3", "Ppal", "3", "", "11-2-1-4", 0, 0)
		GeneraOpciones("2", "11-2-2", "Movimientos", "11-2-2", "Ppal", "1", "", "11-2", 0, 0)
		GeneraOpciones("2", "11-2-2-1", "Movimientos", "11-2-2-1", "Ppal", "1", "", "11-2-2", 0, 0)
		GeneraOpciones("2", "11-2-2-1-1", "Documentos", "11-2-2-1-1", "Ppal", "2", "", "11-2-2-1", 0, 0)
		GeneraOpciones("2", "11-2-3", "Informes", "11-2-3", "Ppal", "1", "", "11-2", 0, 0)
		GeneraOpciones("2", "11-2-3-1", "Generales", "11-2-3-1", "Ppal", "1", "", "11-2-3", 0, 0)
		GeneraOpciones("2", "11-2-3-1-1", "Informes Tributarios", "11-2-3-1-1", "Ppal", "1", "", "11-2-3-1", 0, 0)
		GeneraOpciones("2", "11-2-3-1-1-1", "Certificados Retenciones", "11-2-2-1-2", "Ppal", "1", "", "11-2-3-1-1", 0, 0)
		Return OpcionesVersion
	End Function

	Private Shared Function OpcionesServiciosWebNom() As OpcionesHgi()
		GeneraOpciones("3", "311", "HGI Servicios Web", "11", "Ppal", "1", "", "311", 0, 0)
		GeneraOpciones("3", "11-3", "HGI Nómina", "11-3", "Ppal", "1", "", "311", 0, 0)
		GeneraOpciones("3", "11-3-1", "Archivos", "11-3-1", "Ppal", "1", "", "11-3", 0, 0)
		GeneraOpciones("3", "11-3-1-1", "Maestros", "11-3-1-1", "Ppal", "1", "", "11-3-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-1", "Sucursales", "11-3-1-1-1", "Ppal", "1", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-2", "Centros Costos", "11-3-1-1-2", "Ppal", "2", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-3", "SubCentros Costos", "11-3-1-1-3", "Ppal", "2", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-4", "Cargos", "11-3-1-1-4", "Ppal", "1", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-5", "Empleados", "11-3-1-1-5", "Ppal", "1", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-6", "Diagnósticos", "11-3-1-1-6", "Ppal", "3", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-1-7", "Turnos", "11-3-1-1-7", "Ppal", "2", "", "11-3-1-1", 0, 0)
		GeneraOpciones("3", "11-3-1-2", "Parafiscales", "11-3-1-2", "Ppal", "2", "", "11-3-1", 0, 0)
		GeneraOpciones("3", "11-3-1-2-1", "Regímenes", "11-3-1-2-1", "Ppal", "2", "", "11-3-1-2", 0, 0)
		GeneraOpciones("3", "11-3-1-3", "Configuración", "11-3-1-3", "Ppal", "2", "", "11-3-1", 0, 0)
		GeneraOpciones("3", "11-3-1-3-1", "Ciudades", "11-3-1-3-1", "Ppal", "1", "", "11-3-1-3", 0, 0)
		GeneraOpciones("3", "11-3-1-3-2", "Bancos", "11-3-1-3-2", "Ppal", "3", "", "11-3-1-3", 0, 0)
		GeneraOpciones("3", "11-3-1-3-3", "Empresas", "11-3-1-3-3", "Ppal", "1", "", "11-3-1-3", 0, 0)
		GeneraOpciones("3", "11-3-1-3-4", "Conceptos", "11-3-1-3-4", "Ppal", "2", "", "11-3-1-3", 0, 0)
		GeneraOpciones("3", "11-3-1-3-5", "Formas de Pago", "11-3-1-3-5", "Ppal", "3", "", "11-3-1-3", 0, 0)
		GeneraOpciones("3", "11-3-2", "Movimientos", "11-3-2", "Ppal", "2", "", "11-3", 0, 0)
		GeneraOpciones("3", "11-3-2-1", "Novedades", "11-3-2-1", "Ppal", "2", "", "11-3-2", 0, 0)
		GeneraOpciones("3", "11-3-2-1-1", "Tiempos Laborados", "11-3-2-1-1", "Ppal", "2", "", "11-3-2-1", 0, 0)
		GeneraOpciones("3", "11-3-3", "Informes", "11-3-3", "Ppal", "2", "", "11-3", 0, 0)
		GeneraOpciones("3", "11-3-3-1", "Informes Nómina", "11-3-3-1", "Ppal", "2", "", "11-3-3", 0, 0)
		GeneraOpciones("3", "11-3-3-1-1", "Liquidación", "11-3-3-1-1", "Ppal", "2", "", "11-3-3-1", 0, 0)
		GeneraOpciones("3", "11-3-3-2", "Informes Prestaciones sociales", "11-3-3-2", "Ppal", "2", "", "11-3-3", 0, 0)
		GeneraOpciones("3", "11-3-3-2-1", "Informes Prestaciones sociales", "11-3-3-2-1", "Ppal", "2", "", "11-3-3-2", 0, 0)
		GeneraOpciones("3", "11-3-3-2-1-1", "Vacaciones", "11-3-3-2-1-1", "Ppal", "2", "", "11-3-3-2-1", 0, 0)
		GeneraOpciones("3", "11-3-3-2-1-2", "Liquidación Def", "11-3-3-2-1-2", "Ppal", "2", "", "11-3-3-2-1", 0, 0)
		GeneraOpciones("3", "11-3-4", "Herramientas", "11-3-4", "Ppal", "2", "", "11-3", 0, 0)
		GeneraOpciones("3", "11-3-4-1", "Interfaz", "11-3-4-1", "Ppal", "2", "", "11-3-4", 0, 0)
		GeneraOpciones("3", "11-3-4-1-1", "Novedades", "11-3-4-1-1", "Ppal", "2", "", "11-3-4-1", 0, 0)
		GeneraOpciones("3", "11-3-5", "Utilitarios", "11-3-5", "Ppal", "2", "", "11-3", 0, 0)
		GeneraOpciones("3", "11-3-5-1", "Retención en la Fuente", "11-3-5-1", "Ppal", "2", "", "11-3-5", 0, 0)
		GeneraOpciones("3", "11-3-6", "Gestión Documental", "11-3-6", "Ppal", "2", "", "11-3", 0, 0)
		GeneraOpciones("3", "11-3-6-1", "Documentos", "11-3-6-1", "Ppal", "3", "", "11-3-6", 0, 0)
		GeneraOpciones("3", "11-3-6-2", "Clases", "11-3-6-2", "Ppal", "3", "", "11-3-6", 0, 0)
		GeneraOpciones("3", "11-3-6-3", "Tipos", "11-3-6-3", "Ppal", "3", "", "11-3-6", 0, 0)
		Return OpcionesVersion
	End Function

	''' <summary>
	''' Crea cada opción del sistema
	''' </summary>
	''' <param name="opciones">Opciones</param>
	''' <relation>Negocio</relation>
	''' <remarks></remarks>
	Private Shared Sub CrearOpcion(ByRef opciones As OpcionesHgi)
		Dim j As Integer

		j = OpcionesVersion.Length
		Array.Resize(OpcionesVersion, j + 1)
		OpcionesVersion(j).idOpcion = opciones.idOpcion
		OpcionesVersion(j).Aplicacion = opciones.Aplicacion
		OpcionesVersion(j).nOpcion = opciones.nOpcion
		OpcionesVersion(j).nControl = opciones.nControl
		OpcionesVersion(j).nMenu = opciones.nMenu
		OpcionesVersion(j).nEdicion = opciones.nEdicion
		OpcionesVersion(j).ndescripcion = opciones.ndescripcion
		OpcionesVersion(j).OpcionPadre = opciones.OpcionPadre
		OpcionesVersion(j).IdImagen = opciones.IdImagen
		OpcionesVersion(j).HabAuditoria = opciones.HabAuditoria
		OpcionesVersion(j).CssClass = opciones.CssClass
		OpcionesVersion(j).Url = opciones.Url
		opciones.idOpcion = ""
		opciones.nOpcion = ""
		opciones.nControl = ""
		opciones.nMenu = ""
		opciones.nEdicion = 1
		opciones.ndescripcion = ""
		opciones.OpcionPadre = ""
		opciones.IdImagen = 0
		opciones.HabAuditoria = 0
	End Sub

	''' <summary>
	''' Ingresa todas las opciones a todos los perfiles
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks>
	''' Por   : Juan Cardona
	''' Fecha : 09/11/2009
	''' </remarks>
	Public Shared Sub IngresarOpcionesXPerfil()
		Dim cdm As New Cl_EjecutarSQL
		Dim sql As String = ""
		sql = "INSERT INTO TblOpcXPerfil (Aplicacion, Opcion, Perfil )" & vbCrLf
		sql += "SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion, TblPerfiles.IdPerfil" & vbCrLf
		sql += "FROM TblOpciones, TblPerfiles" & vbCrLf
		sql += "WHERE(CAST(TblOpciones.Aplicacion as nvarchar) + '-'+CAST(TblOpciones.IdOpcion as nvarchar) + '-'+  TblPerfiles.IdPerfil)" & vbCrLf
		sql += "NOT IN(Select CAST(Aplicacion as nvarchar) +'-' +CAST(Opcion as nvarchar) +'-' +Perfil From TblOpcXPerfil)" & vbCrLf
		'sql += "WHERE(CONCAT(TblOpciones.IdOpcion,'-',TblPerfiles.IdPerfil))" & vbCrLf
		'sql += "NOT IN(Select CONCAT(Opcion ,'-', Perfil) From TblOpcXPerfil)" & vbCrLf
		'sql += "And Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
		'sql += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf

		Try
			cdm.EjecutarSql(sql)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

		sql = "UPDATE TblOpcXPerfil SET activado =1,ingresar = 1,editar=1,eliminar=1,anular=1,imprimir=1,gestion=1"
		sql += " WHERE perfil ='01'"
		Try
			cdm.EjecutarSql(sql)
		Catch ex As Exception
		End Try
	End Sub

	''' <summary>
	''' Ingresa todas las opciones a todos los usuarios
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks></remarks>
	Public Shared Sub IngresarOpcionesXUsuario(Optional ByVal PUsuario As String = "")
		'Dim cdm As New Cl_EjecutarSQL
		Dim Strsql As String = ""
		'Dim Opcion As String
		'Dim Usuario As String
		'Dim Aplicacion As String

		Strsql = "INSERT INTO TblOpcXUsuario ( Aplicacion,Opcion, Usuario ) " & vbCrLf
		Strsql += "SELECT TblOpciones.Aplicacion,TblOpciones.IdOpcion as Opcion ,  TblUsuarios.StrIdUsuario as Usuario " & vbCrLf
		Strsql += "FROM TblOpciones, TblUsuarios" & vbCrLf
		Strsql += "WHERE(CAST(TblOpciones.Aplicacion as nvarchar) + '-'+CAST(TblOpciones.IdOpcion as nvarchar) + '-'+ TblUsuarios.StrIdUsuario)" & vbCrLf
		Strsql += "NOT IN(Select CAST(TblOpcXUsuario.Aplicacion as nvarchar) + '-'+ CAST(Opcion as nvarchar)  + '-'+ Usuario From TblOpcXUsuario)" & vbCrLf
		'Strsql += "WHERE (CONCAT(TblOpciones.IdOpcion,'-' , TblUsuarios.StrIdUsuario))" & vbCrLf
		'Strsql += "NOT IN(Select CONCAT(Opcion ,'-' , Usuario) From TblOpcXUsuario)" & vbCrLf
		'Strsql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
		If PUsuario <> "" Then
			Strsql += "And TblUsuarios.StrIdUsuario='" & PUsuario & "'" & vbCrLf
		End If

		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		'sql += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf


		'Try
		'    cdm.EjecutarSql(sql)
		'Catch ex As Exception
		'    Cl_Funciones.DesplegarError(ex)
		'End Try






		'Dim Cmd As New Cl_EjecutarSQL(1)
		'Dim Lector As DataTable

		'Cmd = New Cl_EjecutarSQL(1)
		'Lector = New DataTable
		'Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		'Dim J As Integer
		'J = 0

		'For J = 0 To Lector.Rows.Count - 1
		'    Opcion = Lector.Rows(J)("Opcion")
		'    Usuario = Lector.Rows(J)("Usuario")
		'    Aplicacion = Lector.Rows(J)("Aplicacion")
		'    Strsql = "INSERT INTO TblOpcXUsuario (Opcion,Aplicacion, Usuario)" & vbCrLf
		'    Strsql += "Select '" & Opcion & "','" & Aplicacion & "'" & "','" & Usuario & "'" & vbCrLf
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		'Next J

	End Sub

	''' <summary>
	''' !!! Ingresa todas las opciones a todos los perfiles
	''' </summary>
	''' <relation></relation>
	''' <remarks>
	''' Por   : Juan Cardona
	''' Fecha : 09/11/2009
	''' </remarks>
	Public Shared Sub IngresarUsuariosXPerfil()
		'Dim cdm As New Cl_EjecutarSQL
		'Dim sql As String = ""
		'sql += "INSERT INTO TblUsuariosXPerfil ( Usuario, Perfil )" & vbCrLf
		'sql += "SELECT TblUsuarios.StrIdUsuario, TblPerfiles.Idperfil" & vbCrLf
		'sql += "FROM TblUsuarios, TblPerfiles" & vbCrLf
		'sql += "WHERE(TblUsuarios.StrIdUsuario + TblPerfiles.IdPerfil)" & vbCrLf
		'sql += "NOT IN(Select Usuario + Perfil From TblUsuariosXPerfil)" & vbCrLf
		'Try
		'    cdm.EjecutarSql(sql)
		'Catch ex As Exception
		'End Try

		'sql = "UPDATE TblUsuariosXPerfil SET activado =1"
		'sql += " WHERE perfil ='01'"
		'sql += " And usuario ='admin'"

		'Try
		'    cdm.EjecutarSql(sql)
		'Catch ex As Exception
		'End Try
	End Sub

	''' <summary>
	''' Establece los parámetros de las aplicaciones
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    SetParametrosEmpresaGan
	'''    SetParametrosEmpresaHgiNet
	'''    SetParametrosAno
	'''    EstablecerFormatos
	'''    MostrarEmpresayPeriodo
	''' </see></remarks>
	Public Sub SetParametrosApliacion()
		Try
			'Cl_FuncionesBD.CrearTriggersBd()
			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 6
					SetParametrosUsuario(Cl_VariablesGlobales.Usuario.Usuario)
					SetParametrosEmpresaGan()

				Case Else
					Try
						SetParametrosUsuario(Cl_VariablesGlobales.Usuario.Usuario)
						SetParametrosEmpresaHgiNet()
						SetParametrosAno()
					Catch ex As Exception

					End Try



			End Select
			Try
				EstablecerFormatos()
			Catch ex As Exception

			End Try


			Cl_VariablesGlobales.BolIngreso = True
			If Cl_VariablesGlobales.IdEdicion < 3 Then
				Cl_VariablesGlobales.SeguridadEnCampos = 0
			End If


			MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)
			'If Cl_VariablesGlobales.IdAplicativo = 1 Or Cl_VariablesGlobales.IdAplicativo = 4 Then
			'             Cl_FuncionesBD.TrCreaQryBd(False)
			'         End If
		Catch ex As Exception

		End Try

	End Sub
	Public Shared Sub SetParametrosUsuario(Pusuario As String)
		Dim strsql As String = ""
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim i As Integer
		''se valida si tiene la opcion de consultar costo  para la consulta del f6 creando una variable global.
		Try
			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 1
					strsql = SqlOpciones("1011501")
				Case 4
					strsql = SqlOpciones("4011501")
			End Select
			dt = cmd.SelectSql(strsql)

			If dt.Rows.Count > 0 Then
				For i = 0 To dt.Rows.Count - 1
					If dt.Rows(i).Item("Consultar") = True Then
						Cl_VariablesGlobales.Usuario.ConsultaCosto = True
					End If
				Next
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Try

			Cl_VariablesGlobales.Usuario.Moneda = Cl_FuncionesBD.GetUsuarioCampoString(Pusuario, "StrMoneda")
			Cl_VariablesGlobales.Usuario.Nombre = Cl_FuncionesBD.GetUsuarioCampoString(Pusuario, "StrNombre")
			Cl_VariablesGlobales.Usuario.Vendedor = Cl_FuncionesBD.GetUsuarioCampoString(Pusuario, "StrVendedor")
			Cl_VariablesGlobales.Usuario.ExportaInformes = Cl_FuncionesBD.GetUsuarioCampoByte(Pusuario, "ExportarInformes")
			Cl_VariablesGlobales.Usuario.Procesos = Cl_FuncionesBD.GetUsuarioCampoByte(Pusuario, "IntProcesos")
			Cl_VariablesGlobales.Usuario.OtrosUsuarios = Cl_FuncionesBD.GetUsuarioCampoByte(Pusuario, "OtrosUsuarios")



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Shared Sub SetParametrosEmpresaHgiNet()
		Dim Empresa As DataTable
		Dim EmpresaG As TblEmpresas = Nothing

		Try
			'obtiene la información de la transacción
			Empresa = Cl_FuncionesBD.GetTabla("TblEmpresas", Cl_VariablesGlobales.EmpresaActual)

			''convierte el DataTable al objeto
			' EmpresaG = Empresa.DataTableToList(Of TblEmpresas)().FirstOrDefault()


			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 3, 25
					Cl_VariablesGlobales.FechaInicial = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
					Cl_VariablesGlobales.FechaFinal = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")
				Case 7
					Cl_VariablesGlobales.FechaInicial = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
					Cl_VariablesGlobales.FechaFinal = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")
				Case Else
					Cl_VariablesGlobales.FechaInicial = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
					Cl_VariablesGlobales.FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")
			End Select

			'Maestros

			Cl_VariablesGlobales.BolTerceroConsultaDato1A = Empresa.Rows(0)("BitTerceroConsultaDato1") '' Cl_FuncionesBD.GetEmpresaCampoBoolean("BitTerceroConsultaDato1")
			Cl_VariablesGlobales.BolProductoConsultaCodAlt = Empresa.Rows(0)("BitProductoConsultaCodAlt") 'Cl_FuncionesBD.GetEmpresaCampoBoolean("BitProductoConsultaCodAlt")
			Cl_VariablesGlobales.SeguridadEnCampos = Empresa.Rows(0)("IntSeguridadEnCampos") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntSeguridadEnCampos")
			Cl_VariablesGlobales.BolConsultaInactivos = Empresa.Rows(0)("BitConsultaInactivos") ' Cl_FuncionesBD.GetEmpresaCampoBoolean("BitConsultaInactivos")
			Cl_VariablesGlobales.TipoDocGestionDocumental = Empresa.Rows(0)("TblTiposDocDef")

			'Cl_VariablesGlobales.FuenteInf1 = Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidoIniciaEnPeriodo")

			Cl_VariablesGlobales.FuenteInf = Cl_Funciones.TipoDeletraFuenteInf(False)
			Cl_VariablesGlobales.FuenteDoc = Cl_Funciones.TipoDeletraFuenteDoc(False)



			'Cl_VariablesGlobales.FuenteInf1.Name = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
			'Cl_VariablesGlobales.FuenteInf1.Size = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")





			'Generales

			Cl_VariablesGlobales.LogoEmpresa = Cl_FuncionesArchivos.GetLogoEmpresa(0)
			Cl_VariablesGlobales.AutoGuardar = Empresa.Rows(0)("BitAutoGuardar") 'Cl_FuncionesBD.GetEmpresaCampoBoolean("BitAutoGuardar")
			If Cl_VariablesGlobales.IdAplicativo = 4 Then
				Cl_VariablesGlobales.AutoGuardar = Empresa.Rows(0)("BitAutoGuardarPos")
			End If
			Cl_VariablesGlobales.AgrupaSeccion1 = Empresa.Rows(0)("BitAgrupaSeccion") 'Cl_FuncionesBD.GetEmpresaCampoBoolean("BitAgrupaSeccion")
			Cl_VariablesGlobales.GrabarAlImprimir = Empresa.Rows(0)("IntDocumentosGrabarAlImprimir") 'Cl_FuncionesBD.GetEmpresaCampoBoolean("IntDocumentosGrabarAlImprimir")
			Cl_VariablesGlobales.BolMaximizaConsulta = Empresa.Rows(0)("BitMaximizaConsulta") ' Cl_FuncionesBD.GetEmpresaCampoBoolean("BitMaximizaConsulta")
			Cl_VariablesGlobales.BytPermiteDatoCeroDoc = Empresa.Rows(0)("IntPermiteDatoCero") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPermiteDatoCero")
			Cl_VariablesGlobales.BytPermiteDatoCeroTbl = Empresa.Rows(0)("IntPermiteDatoCeroTbl") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPermiteDatoCeroTbl")
			Cl_VariablesGlobales.Label1Doc = Empresa.Rows(0)("Intlabel1Doc") 'Cl_FuncionesBD.GetEmpresaCampoByte("Intlabel1Doc")
			Cl_VariablesGlobales.Label2Doc = Empresa.Rows(0)("Intlabel2Doc") 'Cl_FuncionesBD.GetEmpresaCampoByte("Intlabel2Doc")
			Cl_VariablesGlobales.Label3Doc = Empresa.Rows(0)("Intlabel3Doc") 'Cl_FuncionesBD.GetEmpresaCampoByte("Intlabel3Doc")
			Cl_VariablesGlobales.ModoGral = Empresa.Rows(0)("IntModoGral") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntModoGral")
			If Cl_VariablesGlobales.ModoGral <> 2 Then
				Cl_VariablesGlobales.ModoActual = Cl_VariablesGlobales.ModoGral
			End If
			Cl_VariablesGlobales.InformacionXEmpresa = Empresa.Rows(0)("IntInformacionXempresa")
			Cl_VariablesGlobales.BolUbicacion = Empresa.Rows(0)("IntUbicacionLote") ' Cl_FuncionesBD.GetEmpresaCampoString("IntUbicacionLote")
			Cl_VariablesGlobales.BolFactor = Empresa.Rows(0)("IntFactorLote") 'Cl_FuncionesBD.GetEmpresaCampoString("IntFactorLote")
			Cl_VariablesGlobales.BolPlantillaDefault = Empresa.Rows(0)("IntPlantillaDefault") ' Cl_FuncionesBD.GetEmpresaCampoString("IntPlantillaDefault")
			Cl_VariablesGlobales.BolLotePeso = Empresa.Rows(0)("IntPesoLote") 'Cl_FuncionesBD.GetEmpresaCampoString("IntPesoLote")
			Cl_VariablesGlobales.BolLoteUltUbicacion = Empresa.Rows(0)("IntUltUbicacionLote") 'Cl_FuncionesBD.GetEmpresaCampoString("IntUltUbicacionLote")
			Cl_VariablesGlobales.BolDiasLote = Empresa.Rows(0)("IntDiasLote")
			Cl_VariablesGlobales.BolLoteUsuario = Empresa.Rows(0)("IntUsuarioLote") 'Cl_FuncionesBD.GetEmpresaCampoString("IntUsuarioLote")

			'Select Case Cl_VariablesGlobales.ModoGral1
			'    Case 0
			'        Cl_VariablesGlobales.ModoActual1 = 0
			'    Case 1
			'        Cl_VariablesGlobales.ModoActual1 = 1

			'End Select





			Cl_VariablesGlobales.InterfazEnlinea = Empresa.Rows(0)("IntInterfazLinea") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntInterfazLinea")
			Cl_VariablesGlobales.BloqueoDocumentoInterfaz = Empresa.Rows(0)("IntBloqueoDocumentoInterfaz")

			' Ensamble
			Cl_VariablesGlobales.EnsambleRecalculaPrecio = Empresa.Rows(0)("IntEnsambleRecalculaPrecio") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntEnsambleRecalculaPrecio")
			Cl_VariablesGlobales.EnsambleRecalculaCosto = Empresa.Rows(0)("IntEnsambleRecalculaCosto") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntEnsambleRecalculaCosto")


			' inventarios
			Cl_VariablesGlobales.IntKardexAutomatico = Empresa.Rows(0)("IntKardexAut") 'Cl_FuncionesBD.GetEmpresaCampoInteger("IntKardexAut")
			Cl_VariablesGlobales.ValuacionInventario = Empresa.Rows(0)("intValuacioninventario") 'Cl_FuncionesBD.GetEmpresaCampoByte("intValuacioninventario")
			Cl_VariablesGlobales.IncluyeDescuentoEnCosto = Empresa.Rows(0)("intincluyedescuentoencosto") 'Cl_FuncionesBD.GetEmpresaCampoByte("intincluyedescuentoencosto")
			Cl_VariablesGlobales.IntFormaCosteo = Empresa.Rows(0)("IntFormaCosteo") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntFormaCosteo")
			Cl_VariablesGlobales.IntCostoxLote = Empresa.Rows(0)("IntCostoLote") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntCostoLote")
			If Empresa.Rows(0)("IntCostoSaldoNegativo") = True Then
				Cl_VariablesGlobales.IntCostoSaldoNegativo = 1
			End If
			Cl_VariablesGlobales.CostoXBodega = Empresa.Rows(0)("IntCostoBodega")


			'Documentos
			Cl_VariablesGlobales.Reimprimir = Empresa.Rows(0)("IntReimprimir") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntReimprimir")
			'Cl_VariablesGlobales.InteresesEnTotal1 = Cl_FuncionesBD.GetEmpresaCampoByte("IntInteresesEnTotal")
			Cl_VariablesGlobales.TotalizaCantidad = Empresa.Rows(0)("IntTotalizaCantidad") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntTotalizaCantidad")
			Cl_VariablesGlobales.ExportarAlImprimir = Empresa.Rows(0)("IntExportarAlImprimir") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntExportarAlImprimir")
			Cl_VariablesGlobales.FechaActualDoc = Empresa.Rows(0)("IntFechaActualDoc") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntFechaActualDoc")
			Cl_VariablesGlobales.DocControlUbicacion = Empresa.Rows(0)("IntDocControlUbicacion") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntDocControlUbicacion")
			Cl_VariablesGlobales.CasoAuto = Empresa.Rows(0)("IntCasoAuto") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntCasoAuto")
			Try
				Cl_VariablesGlobales.TransaccionTactil = Empresa.Rows(0)("TblTrTactilDef")
			Catch ex As Exception
				Cl_VariablesGlobales.TransaccionTactil = 0
			End Try
			Try
				Cl_VariablesGlobales.CajaPos = Empresa.Rows(0)("TblCajaDef")
			Catch ex As Exception
				Cl_VariablesGlobales.CajaPos = 0
			End Try

			Cl_VariablesGlobales.F6ProductosSinSaldo = Empresa.Rows(0)("IntF6ProdutosSinSaldo")

			'Cartera
			Cl_VariablesGlobales.CarteraPlazoMayor0 = Empresa.Rows(0)("IntCarteraPlazoMayor0") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntCarteraPlazoMayor0")
			Cl_VariablesGlobales.CarteraPagosSinCartera = Empresa.Rows(0)("IntPagosSinCartera") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPagosSinCartera")
			Cl_VariablesGlobales.ValidaCupo = Empresa.Rows(0)("intControlCupoCartera")
			Cl_VariablesGlobales.CupoDependencia = Empresa.Rows(0)("IntCupoXDependencia")
			Cl_VariablesGlobales.PedidosEnCartera = Empresa.Rows(0)("IntPedidosEnCupoCartera")
			Try
				Cl_VariablesGlobales.BloqueoDiasXDependencia = Empresa.Rows(0)("IntDiasXDependencia")
			Catch ex As Exception
				Cl_VariablesGlobales.BloqueoDiasXDependencia = 0
			End Try

			Cl_VariablesGlobales.ControlDias = Empresa.Rows(0)("IntControlDiasCartera")
			Cl_VariablesGlobales.DiasBloqueo = Empresa.Rows(0)("IntDiasBloqueoCartera")
			'Costo
			'Cl_VariablesGlobales.ValidaCosto = Cl_FuncionesBD.GetEmpresaCampoByte("IntValidaCosto")

			'Pedidos


			Cl_VariablesGlobales.PedidosIniciaEnPeriodo1 = Empresa.Rows(0)("IntPedidoIniciaEnPeriodo") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidoIniciaEnPeriodo")
			Cl_VariablesGlobales.PedidoSoloSaldo = Empresa.Rows(0)("intpedidosSoloSaldo") 'Cl_FuncionesBD.GetEmpresaCampoByte("intpedidosSoloSaldo")
			Cl_VariablesGlobales.PedidoXLote = Empresa.Rows(0)("IntPedidosXLote") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXLote")
			Cl_VariablesGlobales.PedidoXTalla = Empresa.Rows(0)("IntPedidosXTalla") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXTalla")
			Cl_VariablesGlobales.PedidoXColor = Empresa.Rows(0)("IntPedidosXColor") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXColor")
			Cl_VariablesGlobales.PedidoXSerie = Empresa.Rows(0)("IntPedidosXserie") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXserie")
			Cl_VariablesGlobales.PedidoXSerie1 = Empresa.Rows(0)("IntPedidosXserie1") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXserie1")
			Cl_VariablesGlobales.PedidoXBodega = Empresa.Rows(0)("IntPedidosXBodega") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXBodega")
			Cl_VariablesGlobales.PedidoXDocRef = Empresa.Rows(0)("IntPedidosXDctoRef") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXDctoRef")
			Cl_VariablesGlobales.PedidoXVinculado = Empresa.Rows(0)("IntPedidosXVinculado") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidosXVinculado")
			Cl_VariablesGlobales.PedidoParcial = Empresa.Rows(0)("IntPedidoParcial") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPedidoParcial")
			Cl_VariablesGlobales.PedidoCargaCeros = Empresa.Rows(0)("intpedidoCargaCeros") ' Cl_FuncionesBD.GetEmpresaCampoByte("intpedidoCargaCeros")
			Cl_VariablesGlobales.PedidosSoloTercero = Empresa.Rows(0)("IntPedidosSoloTercero")
			Cl_VariablesGlobales.ControlExistenciasPedidos = Empresa.Rows(0)("IntCtlExistenciasPedidos")

			'Impuestos

			Cl_VariablesGlobales.RetencionXProducto = Empresa.Rows(0)("IntRetencionPorProducto") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntRetencionPorProducto")
			Cl_VariablesGlobales.NoManejaBasesReteFteEmp = Empresa.Rows(0)("IntNoManejaBasesReteFte") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntNoManejaBasesReteFte")
			Cl_VariablesGlobales.NoManejaBasesReteIvaEmp = Empresa.Rows(0)("IntNoManejaBasesReteIva") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntNoManejaBasesReteIva")


			'Decimales
			Cl_VariablesGlobales.DecimalesCantidad = Empresa.Rows(0)("IntDecimalesCan") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesCan")
			Cl_VariablesGlobales.DecimalesPrecio = Empresa.Rows(0)("IntDecimalesPrecio") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesPrecio")
			Cl_VariablesGlobales.DecimalesValorAdmTot = Empresa.Rows(0)("IntDecimalesAdm") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesAdm")
			Cl_VariablesGlobales.DecimalesValorAdmDet1 = Empresa.Rows(0)("IntDecimalesAdmD") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesAdmD")
			Cl_VariablesGlobales.DecimalesValorCon = Empresa.Rows(0)("IntDecimalesCon") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesCon")
			Cl_VariablesGlobales.DecimalesValorNom = Empresa.Rows(0)("IntDecimalesNom") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesNom")
			Cl_VariablesGlobales.DecimalesPorcentaje = Empresa.Rows(0)("IntDecimalesPorcentaje") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntDecimalesPorcentaje")
			Cl_VariablesGlobales.FormatoVotos = Empresa.Rows(0)("IntDecimalesVotos") 'Cl_FuncionesBD.GetEmpresaCampoString("IntDecimalesVotos")



			' Formatos
			Cl_VariablesGlobales.FormatoCantidadA = Empresa.Rows(0)("StrFormatoCantidad") ' Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoCantidad")
			Cl_VariablesGlobales.FormatoValorAT = Empresa.Rows(0)("StrFormatoValor") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoValor")
			Cl_VariablesGlobales.FormatoValorAD1 = Empresa.Rows(0)("StrFormatoValorD") ' Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoValorD")
			Cl_VariablesGlobales.FormatoPrecio = Empresa.Rows(0)("StrFormatoPrecio") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoPrecio")

			Cl_VariablesGlobales.FormatoCantidadN = Empresa.Rows(0)("StrFormatoCantidadN") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoCantidadN")
			Cl_VariablesGlobales.FormatoValorN = Empresa.Rows(0)("StrFormatoValorN") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoValorN")
			Cl_VariablesGlobales.FormatoPorcentaje = Empresa.Rows(0)("StrFormatoPorcentaje") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoPorcentaje")

			' Contabilidad
			Cl_VariablesGlobales.FormatoValorC = Empresa.Rows(0)("StrFormatoValorContable") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoValorContable")
			Cl_VariablesGlobales.MaestrosXEmpresa = Empresa.Rows(0)("IntMaestrosXempresa")
			Try
				Cl_VariablesGlobales.Pasavalorcero = Empresa.Rows(0)("IntPasavalorcero")
			Catch ex As Exception
				Cl_VariablesGlobales.Pasavalorcero = 0
			End Try

			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 1, 4
					Cl_VariablesGlobales.FormatoValorT = Cl_VariablesGlobales.FormatoValorAT
					Cl_VariablesGlobales.FormatoValorD = Cl_VariablesGlobales.FormatoValorAD1
					Cl_VariablesGlobales.FormatoCantidad = Cl_VariablesGlobales.FormatoCantidadA

				Case 2
					Cl_VariablesGlobales.FormatoValorT = Cl_VariablesGlobales.FormatoValorC
					Cl_VariablesGlobales.FormatoValorD = Cl_VariablesGlobales.FormatoValorC
					Cl_VariablesGlobales.FormatoCantidad = Cl_VariablesGlobales.FormatoCantidadA

				Case 3
					Cl_VariablesGlobales.FormatoValorT = Cl_VariablesGlobales.FormatoValorN
					Cl_VariablesGlobales.FormatoValorD = Cl_VariablesGlobales.FormatoValorN
					Cl_VariablesGlobales.FormatoCantidad = Cl_VariablesGlobales.FormatoCantidadN

				Case Else
					Cl_VariablesGlobales.FormatoValorT = Cl_VariablesGlobales.FormatoValorAT
					Cl_VariablesGlobales.FormatoValorD = Cl_VariablesGlobales.FormatoValorAD1

					Cl_VariablesGlobales.FormatoCantidad = Cl_VariablesGlobales.FormatoCantidadA


			End Select

			Cl_VariablesGlobales.FormatoICantidad = Empresa.Rows(0)("StrFormatoICantidad") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoICantidad")
			Cl_VariablesGlobales.FormatoIValor = Empresa.Rows(0)("StrFormatoIValor") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoIValor")
			Try
				Cl_VariablesGlobales.FormatoIPrecio = Empresa.Rows(0)("StrFormatoIPrecio") 'Cl_FuncionesBD.GetEmpresaCampoString("StrFormatoIPrecio")
			Catch ex As Exception
				Cl_VariablesGlobales.FormatoIPrecio = "n"
			End Try

			Cl_VariablesGlobales.FormatoCantidadPH = Cl_VariablesGlobales.FormatoCantidad
			'Cl_VariablesGlobales.FormatoICantidadPH = "#,###.0000"
			Cl_VariablesGlobales.FormatoICantidadPH = Cl_VariablesGlobales.FormatoICantidad
			'Cl_VariablesGlobales.DecimalesValorAdmDet = Cl_VariablesGlobales.DecimalesValorAdmTot


			' punto de venta
			Cl_VariablesGlobales.TipoCajon = Empresa.Rows(0)("IntInterfazCajon") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntInterfazCajon")
			With Cl_VariablesGlobales.PuertoCajon
				.Puerto = "Com" & Empresa.Rows(0)("IntPCajon") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPCajon")
				.Bs = Empresa.Rows(0)("IntPCajonBS") 'Cl_FuncionesBD.GetEmpresaCampoInteger("IntPCajonBS")
				.BDatos = Empresa.Rows(0)("IntPCajonBDatos") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPCajonBDatos")
				.Paridad = Empresa.Rows(0)("IntPCajonParidad") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPCajonParidad")
				.BParada = Empresa.Rows(0)("IntPCajonBParada") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPCajonBParada")
			End With

			With Cl_VariablesGlobales.PuertoBalanza
				.Puerto = "Com" & Empresa.Rows(0)("IntPBalanza") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPBalanza")
				.Bs = Empresa.Rows(0)("IntPBalanzaBS") 'Cl_FuncionesBD.GetEmpresaCampoInteger("IntPBalanzaBS")
				.BDatos = Empresa.Rows(0)("IntPBalanzaBDatos") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPBalanzaBDatos")
				.Paridad = Empresa.Rows(0)("IntPBalanzaParidad") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPBalanzaParidad")
				.BParada = Empresa.Rows(0)("IntPBalanzaBParada") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPBalanzaBParada")
				.ComandoPesa = "S11"
				.ComandoLector = "S08F"
				.TipoPuerto = Cl_VariablesGlobales._TipoPuerto.DataLogic
				.FactorPuerto = 1

				.ComandoPesa = Empresa.Rows(0)("StrPBalanzaComPesa") 'Cl_FuncionesBD.GetEmpresaCampoString("StrPBalanzaComPesa")
				.ComandoLector = Empresa.Rows(0)("StrPBalanzaComLector") 'Cl_FuncionesBD.GetEmpresaCampoString("StrPBalanzaComLector")
				.TipoPuerto = Empresa.Rows(0)("IntPBalanzaTipo") 'Cl_FuncionesBD.GetEmpresaCampoInteger("IntPBalanzaTipo")
				.FactorPuerto = Empresa.Rows(0)("IntPBalanzaFactor") 'Cl_FuncionesBD.GetEmpresaCampoInteger("IntPBalanzaFactor")

			End With
			Cl_VariablesGlobales.MostrarBanco = Empresa.Rows(0)("IntMostrarBanco") ' Cl_FuncionesBD.GetEmpresaCampoByte("IntMostrarBanco")
			Cl_VariablesGlobales.ManejoMesas = Empresa.Rows(0)("IntManejaMesas")
			Cl_VariablesGlobales.SeparaCuentaTactil = Empresa.Rows(0)("IntSeparaCuenta")
			Cl_VariablesGlobales.PosParametro1 = Empresa.Rows(0)("StrPOSParametro1")
			Cl_VariablesGlobales.PosParametro2 = Empresa.Rows(0)("StrPOSParametro2")
			Cl_VariablesGlobales.PosParametro1Destino = Empresa.Rows(0)("StrPOSParametro1Destino")
			Cl_VariablesGlobales.PosParametro2Destino = Empresa.Rows(0)("StrPOSParametro2Destino")
			Cl_VariablesGlobales.AltoImagenTactil = Empresa.Rows(0)("IntAltoImagenTactil")
			Cl_VariablesGlobales.AnchoImagenTactil = Empresa.Rows(0)("IntAnchoImagenTactil")
			'Cl_VariablesGlobales.PermiteCierreSaldo1 = Cl_FuncionesBD.GetEmpresaCampoByte("IntPosPermiteCierreSaldo")

			' Ph
			Cl_VariablesGlobales.IntPersonalizacion = Empresa.Rows(0)("IntPh") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntPh")
			Cl_VariablesGlobales.ModoIncentivo = Empresa.Rows(0)("IntIncentivoModo") ' Cl_FuncionesBD.GetEmpresaCampoInteger("IntIncentivoModo")
			Cl_VariablesGlobales.IncentivoPorcentajeDia = Empresa.Rows(0)("IntIncentivoPorDia") 'Cl_FuncionesBD.GetEmpresaCampoDouble("IntIncentivoPorDia")
			Cl_VariablesGlobales.IncentivoPorcentajeFestivo = Empresa.Rows(0)("IntIncentivoPorFestivo") ' Cl_FuncionesBD.GetEmpresaCampoDouble("IntIncentivoPorFestivo")
			Cl_VariablesGlobales.IncentivoProducto = Empresa.Rows(0)("TblIncentivoProducto") 'Cl_FuncionesBD.GetEmpresaCampoString("TblIncentivoProducto")
			Cl_VariablesGlobales.OperacionIncentivo = Empresa.Rows(0)("IntOperacionIncentivo") 'Cl_FuncionesBD.GetEmpresaCampoString("IntOperacionIncentivo")



			Cl_VariablesGlobales.StrUrlRutaCloudServices = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")

			Cl_VariablesGlobales.TipoPuntos = Cl_FuncionesBD.GetSql(String.Format("Select IntTipoPuntos from tblempresas where IntIdEmpresa={0}", Cl_VariablesGlobales.EmpresaActual))

			''facturacion electronica
			'Select Case Empresa.Rows(0)("IntEstadoFacturaE") 'Cl_FuncionesBD.GetEmpresaCampoString("IntEstadoFacturaE")
			'	Case 0
			'		Cl_VariablesGlobales.StrUrlProvFacturaE = ""
			'	Case 1
			'		Cl_VariablesGlobales.StrUrlProvFacturaE = "http://app.mifacturaenlinea.com.co/"
			'	Case 2
			'		Cl_VariablesGlobales.StrUrlProvFacturaE = "http://habilitacion.mifacturaenlinea.com.co/"
			'	Case 3
			'		Try

			'			'Obtiene el valor de la Ruta de Facturacion electronica del .Ini
			'			Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 10)

			'			If Cl_VariablesGlobales.StrUrlProvFacturaE = "" Then
			'				Cl_FuncionesForms.MensajeCritico("En el .Ini falta la ruta del Servicio de factura electrónica")

			'			Else

			'			End If
			'		Catch ex As Exception
			'			Cl_Funciones.DesplegarError(ex)
			'		End Try
			'End Select

			' Tiempo
			Cl_VariablesGlobales.TiempoTareas = Empresa.Rows(0)("IntTiempoTareas") * 1000 ' Cl_FuncionesBD.GetEmpresaCampoString("IntTiempoTareas") * 1000

			' Ruta
			'tmp
			Try
				Cl_VariablesGlobales.RutaTempo = Empresa.Rows(0)("StrRutaTempo") 'Cl_FuncionesBD.GetEmpresaCampoString("StrRutaTempo")
			Catch ex As Exception
				Cl_VariablesGlobales.RutaTempo = ""
			End Try
			If Not Cl_VariablesGlobales.RutaTempo.Length > 0 Then
				Cl_VariablesGlobales.RutaTempo = My.Application.Info.DirectoryPath
			End If
			Cl_VariablesGlobales.GstrLogProceso = Cl_VariablesGlobales.RutaTempo & "\" & Cl_VariablesGlobales.Usuario.Usuario & "Log.txt"
			'documentos
			Try
				Cl_VariablesGlobales.RutaDocumentos = Empresa.Rows(0)("StrRutaDocumentos") 'Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
			Catch ex As Exception
				Cl_VariablesGlobales.RutaDocumentos = ""
			End Try
			If Not Cl_VariablesGlobales.RutaDocumentos.Length > 0 Then
				Cl_VariablesGlobales.RutaDocumentos = My.Application.Info.DirectoryPath
			End If
			'Parametros

			Cl_VariablesGlobales.Serie = Empresa.Rows(0)("StrDescSerie") 'Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie")
			Cl_VariablesGlobales.Serie1 = Empresa.Rows(0)("StrDescSerie1") 'Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie1")
			Cl_VariablesGlobales.Serie2 = Empresa.Rows(0)("StrDescSerie2") 'Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie2")
			Cl_VariablesGlobales.Serie3 = Empresa.Rows(0)("StrDescSerie3") 'Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie3")

			Cl_VariablesGlobales.SaldoXLote = CBool(Empresa.Rows(0)("IntInventarioLote")) 'Cl_FuncionesBD.GetEmpresaCampoByte("IntInventarioLote")
			Cl_VariablesGlobales.DesLote = Empresa.Rows(0)("StrNombreLote") 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreLote")

			Cl_VariablesGlobales.SaldoXTalla = CBool(Empresa.Rows(0)("IntInvTalla")) 'Cl_FuncionesBD.GetEmpresaCampoByte("IntInvTalla"))
			Cl_VariablesGlobales.DesTalla = Empresa.Rows(0)("StrInvDesTalla") 'Cl_FuncionesBD.GetEmpresaCampoString("StrInvDesTalla")

			Cl_VariablesGlobales.SaldoXColor = CBool(Empresa.Rows(0)("IntInvColor")) 'Cl_FuncionesBD.GetEmpresaCampoByte("IntInvColor"))
			Cl_VariablesGlobales.DesColor = Empresa.Rows(0)("StrInvDesColor") ' Cl_FuncionesBD.GetEmpresaCampoString("StrInvDesColor")

			Cl_VariablesGlobales.SaldoXUbicacion = CBool(Empresa.Rows(0)("IntInvUbicacion"))

			Try
				Cl_VariablesGlobales.TerParametro1 = Empresa.Rows(0)("StrTerceroParametro1") ' Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroParametro1")
			Catch ex As Exception
				Cl_VariablesGlobales.TerParametro1 = ""
			End Try
			Try
				Cl_VariablesGlobales.TerParametro2 = Empresa.Rows(0)("StrTerceroParametro2") 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroParametro2")
			Catch ex As Exception
				Cl_VariablesGlobales.TerParametro2 = ""
			End Try
			Try
				Cl_VariablesGlobales.TerParametro3 = Empresa.Rows(0)("StrTerceroParametro3") 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroParametro2")
			Catch ex As Exception
				Cl_VariablesGlobales.TerParametro3 = ""
			End Try
			Try
				Cl_VariablesGlobales.TerParametro4 = Empresa.Rows(0)("StrTerceroParametro4") 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroParametro2")
			Catch ex As Exception
				Cl_VariablesGlobales.TerParametro4 = ""
			End Try
			Try
				Cl_VariablesGlobales.TerParametro5 = Empresa.Rows(0)("StrTerceroParametro5") 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroParametro2")
			Catch ex As Exception
				Cl_VariablesGlobales.TerParametro3 = ""
			End Try
			Try
				Cl_VariablesGlobales.TerDato1 = Empresa.Rows(0)("StrTerceroDato1") ' Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDato1")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.TerDato2 = Empresa.Rows(0)("StrTerceroDato2") 'Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDato2")
			Catch ex As Exception

			End Try
			Try
				Cl_VariablesGlobales.TerDatoN1 = Empresa.Rows(0)("StrTerceroDatoN1") ' Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDatoN1")
			Catch ex As Exception
				Cl_VariablesGlobales.TerDatoN1 = "TerceroDatoN1"
			End Try
			Try
				Cl_VariablesGlobales.TerDatoN2 = Empresa.Rows(0)("StrTerceroDatoN2") ' Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDatoN2")

			Catch ex As Exception
				Cl_VariablesGlobales.TerDatoN2 = "TerceroDatoN2"
			End Try
			Try
				Cl_VariablesGlobales.ProdDato1 = Empresa.Rows(0)("StrParam1Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato1 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato2 = Empresa.Rows(0)("StrParam2Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato2 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato3 = Empresa.Rows(0)("StrParam3Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato3 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato4 = Empresa.Rows(0)("StrParam4Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato4 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato5 = Empresa.Rows(0)("StrParam5Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato5 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato6 = Empresa.Rows(0)("StrParam6Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato6 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato7 = Empresa.Rows(0)("StrParam7Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato7 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato8 = Empresa.Rows(0)("StrParam8Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato8 = ""
			End Try
			Try
				Cl_VariablesGlobales.ProdDato9 = Empresa.Rows(0)("StrParam9Producto")
			Catch ex As Exception
				Cl_VariablesGlobales.ProdDato9 = ""
			End Try

			Cl_VariablesGlobales.ProdParametro1 = Empresa.Rows(0)("StrProductoParametro1") 'Cl_FuncionesBD.GetEmpresaCampoString("StrProductoParametro1")
			Cl_VariablesGlobales.ProdParametro2 = Empresa.Rows(0)("StrProductoParametro2") 'Cl_FuncionesBD.GetEmpresaCampoString("StrProductoParametro2")
			Cl_VariablesGlobales.ProdParametro3 = Empresa.Rows(0)("StrProductoParametro3") 'Cl_FuncionesBD.GetEmpresaCampoString("StrProductoParametro3")
			Cl_VariablesGlobales.ProdParametro4 = Empresa.Rows(0)("StrProductoParametro4") ' Cl_FuncionesBD.GetEmpresaCampoString("StrProductoParametro4")
			Cl_VariablesGlobales.ProdParametro5 = Empresa.Rows(0)("StrProductoParametro5") 'Cl_FuncionesBD.GetEmpresaCampoString("StrProductoParametro5")
			Cl_VariablesGlobales.ProdParametro6 = Empresa.Rows(0)("StrProductoParametro6") 'Cl_FuncionesBD.GetEmpresaCampoString("StrProductoParametro6")

			Cl_VariablesGlobales.DocParametro1 = Empresa.Rows(0)("StrDocParametro1") 'Cl_FuncionesBD.GetEmpresaCampoString("StrDocParametro1")

			Cl_VariablesGlobales.Serie = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.Serie, " ", "")
			Cl_VariablesGlobales.Serie1 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.Serie1, " ", "")
			Cl_VariablesGlobales.Serie2 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.Serie2, " ", "")

			Cl_VariablesGlobales.DesLote = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.DesLote, " ", "")
			Cl_VariablesGlobales.DesTalla = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.DesTalla, " ", "")
			Cl_VariablesGlobales.DesColor = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.DesColor, " ", "")

			Cl_VariablesGlobales.TerParametro1 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.TerParametro1, " ", "")
			Cl_VariablesGlobales.TerParametro2 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.TerParametro2, " ", "")
			Cl_VariablesGlobales.TerParametro3 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.TerParametro3, " ", "")
			Cl_VariablesGlobales.TerParametro4 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.TerParametro4, " ", "")
			Cl_VariablesGlobales.TerParametro5 = Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.TerParametro5, " ", "")
			Cl_VariablesGlobales.DesActParametro1 = Empresa.Rows(0)("StrNombreActParametro1") 'Cl_FuncionesBD.GetEmpresaCampoString("StrNombreActParametro1")

			'Nomina
			Cl_VariablesGlobales.TituloPlanilla = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrTitulo", " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & " And IntTipoPlantilla = 1")
			Cl_VariablesGlobales.MensajePlanilla = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrMensaje", " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & " And IntTipoPlantilla = 1")
			Cl_VariablesGlobales.VacacionesEnNomina = Empresa.Rows(0)("IntVacacionesNomina") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntVacacionesNomina")
			Cl_VariablesGlobales.VacacionesIBCParafiscales = Empresa.Rows(0)("IntVacacionesIBCParafiscales") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntVacacionesIBCParafiscales")

			'CRM
			Cl_VariablesGlobales.MostrarTransDoc = Empresa.Rows(0)("IntMostrarTransDoc") 'Cl_FuncionesBD.GetEmpresaCampoByte("IntMostrarTransDoc")

			Cl_VariablesGlobales.MostrarFecVen = Empresa.Rows(0)("IntMostrarFecVen")
			Cl_VariablesGlobales.CRMColorEstado = Empresa.Rows(0)("IntColorEstado")
			Try
				Cl_VariablesGlobales.CRMParametro1 = Empresa.Rows(0)("StrCrmParametro1") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro1")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.CRMParametro2 = Empresa.Rows(0)("StrCrmParametro2") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro2")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.CRMParametro3 = Empresa.Rows(0)("StrCrmParametro3") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro3")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.CRMParametro4 = Empresa.Rows(0)("StrCrmParametro4") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro3")
			Catch ex As Exception
			End Try

			Cl_VariablesGlobales.CrmFecha1 = CBool(Empresa.Rows(0)("IntFecha1"))
			Cl_VariablesGlobales.CrmFecha2 = CBool(Empresa.Rows(0)("IntFecha2"))
			Cl_VariablesGlobales.CrmFecha3 = CBool(Empresa.Rows(0)("IntFecha3"))
			Cl_VariablesGlobales.CrmFecha4 = CBool(Empresa.Rows(0)("IntFecha4"))

			Try
				Cl_VariablesGlobales.CrmDesFecha1 = Empresa.Rows(0)("StrDesFecha1") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro3")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.CrmDesFecha2 = Empresa.Rows(0)("StrDesFecha2") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro3")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.CrmDesFecha3 = Empresa.Rows(0)("StrDesFecha3") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro3")
			Catch ex As Exception
			End Try
			Try
				Cl_VariablesGlobales.CrmDesFecha4 = Empresa.Rows(0)("StrDesFecha4") 'Cl_FuncionesBD.GetEmpresaCampoString("StrCrmParametro3")
			Catch ex As Exception
			End Try

			Try
				Cl_VariablesGlobales.IntMaestrosEnMemoria = Cl_FuncionesBD.GetMaestrosEnMemoria()
			Catch ex As Exception
			End Try



			'Dim Impresora As String
			'Impresora = Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrImpresora")
			SetFuentesYColores()
			'Cl_Funciones.CapturaPuerto(Impresora)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Public Sub ObtenerParametrosEmpresaHgiNet(ByRef obj_variables_globales As ObjVariablesGlobales)
		Dim Empresa As DataTable
		Dim EmpresaG As TblEmpresas = Nothing

		'Validacion Happgi
		Dim EmpresaActual As Integer
		Dim AgnoActual As Integer
		Dim PeriodoActual As Integer
		Dim MesActual As Integer
		Dim IdAplicativo As Integer
		EmpresaActual = obj_variables_globales.EmpresaActual
		AgnoActual = obj_variables_globales.AgnoActual
		PeriodoActual = obj_variables_globales.PeriodoActual
		MesActual = obj_variables_globales.MesActual
		IdAplicativo = obj_variables_globales.IdAplicativo
		obj_variables_globales.gIntMes = obj_variables_globales.MesActual
		Try

			'parametros Año
			obj_variables_globales.ValorUVT = Cl_FuncionesBD.GetAnoCampoDouble(AgnoActual, "IntUVT", obj_variables_globales)


			'obtiene la información de la transacción
			Empresa = Cl_FuncionesBD.GetTabla("TblEmpresas", EmpresaActual, 0, obj_variables_globales)

			''convierte el DataTable al objeto
			' EmpresaG = Empresa.DataTableToList(Of TblEmpresas)().FirstOrDefault()


			Select Case IdAplicativo
				Case 3, 25
					obj_variables_globales.FechaInicial = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
					obj_variables_globales.FechaFinal = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales)
				Case 7
					obj_variables_globales.FechaInicial = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
					obj_variables_globales.FechaFinal = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales)
				Case Else
					obj_variables_globales.FechaInicial = Cl_FuncionesBD.GetCalendarioAdmCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
					obj_variables_globales.FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales)
			End Select

			'Maestros

			obj_variables_globales.BolTerceroConsultaDato1A = Empresa.Rows(0)("BitTerceroConsultaDato1")
			obj_variables_globales.BolProductoConsultaCodAlt = Empresa.Rows(0)("BitProductoConsultaCodAlt")
			obj_variables_globales.SeguridadEnCampos = Empresa.Rows(0)("IntSeguridadEnCampos")
			obj_variables_globales.BolConsultaInactivos = Empresa.Rows(0)("BitConsultaInactivos")
			obj_variables_globales.TipoDocGestionDocumental = Empresa.Rows(0)("TblTiposDocDef")

			obj_variables_globales.FuenteInf = Cl_Funciones.TipoDeletraFuenteInf(False, obj_variables_globales)
			obj_variables_globales.FuenteDoc = Cl_Funciones.TipoDeletraFuenteDoc(False, obj_variables_globales)

			'Generales

			obj_variables_globales.LogoEmpresa = Cl_FuncionesArchivos.GetLogoEmpresa(0, obj_variables_globales)
			obj_variables_globales.AutoGuardar = Empresa.Rows(0)("BitAutoGuardar")
			obj_variables_globales.AgrupaSeccion1 = Empresa.Rows(0)("BitAgrupaSeccion")
			obj_variables_globales.GrabarAlImprimir = Empresa.Rows(0)("IntDocumentosGrabarAlImprimir")
			obj_variables_globales.BolMaximizaConsulta = Empresa.Rows(0)("BitMaximizaConsulta")
			obj_variables_globales.BytPermiteDatoCeroDoc = Empresa.Rows(0)("IntPermiteDatoCero")
			obj_variables_globales.BytPermiteDatoCeroTbl = Empresa.Rows(0)("IntPermiteDatoCeroTbl")
			obj_variables_globales.Label1Doc = Empresa.Rows(0)("Intlabel1Doc")
			obj_variables_globales.Label2Doc = Empresa.Rows(0)("Intlabel2Doc")
			obj_variables_globales.Label3Doc = Empresa.Rows(0)("Intlabel3Doc")
			obj_variables_globales.ModoGral = Empresa.Rows(0)("IntModoGral")

			If obj_variables_globales.ModoGral <> 2 Then
				obj_variables_globales.ModoActual = obj_variables_globales.ModoGral
			End If

			obj_variables_globales.InformacionXEmpresa = Empresa.Rows(0)("IntInformacionXempresa")
			obj_variables_globales.BolUbicacion = Empresa.Rows(0)("IntUbicacionLote")
			obj_variables_globales.BolFactor = Empresa.Rows(0)("IntFactorLote")
			obj_variables_globales.BolPlantillaDefault = Empresa.Rows(0)("IntPlantillaDefault")
			obj_variables_globales.BolLotePeso = Empresa.Rows(0)("IntPesoLote")
			obj_variables_globales.BolLoteUltUbicacion = Empresa.Rows(0)("IntUltUbicacionLote")
			obj_variables_globales.BolDiasLote = Empresa.Rows(0)("IntDiasLote")
			obj_variables_globales.BolLoteUsuario = Empresa.Rows(0)("IntUsuarioLote")



			obj_variables_globales.InterfazEnlinea = Empresa.Rows(0)("IntInterfazLinea")
			obj_variables_globales.BloqueoDocumentoInterfaz = Empresa.Rows(0)("IntBloqueoDocumentoInterfaz")

			' Ensamble
			obj_variables_globales.EnsambleRecalculaPrecio = Empresa.Rows(0)("IntEnsambleRecalculaPrecio")
			obj_variables_globales.EnsambleRecalculaCosto = Empresa.Rows(0)("IntEnsambleRecalculaCosto")


			' inventarios
			obj_variables_globales.IntKardexAutomatico = Empresa.Rows(0)("IntKardexAut")
			obj_variables_globales.ValuacionInventario = Empresa.Rows(0)("intValuacioninventario")
			obj_variables_globales.IncluyeDescuentoEnCosto = Empresa.Rows(0)("intincluyedescuentoencosto")
			obj_variables_globales.IntFormaCosteo = Empresa.Rows(0)("IntFormaCosteo")
			obj_variables_globales.IntCostoxLote = Empresa.Rows(0)("IntCostoLote")

			If Empresa.Rows(0)("IntCostoSaldoNegativo") = True Then
				obj_variables_globales.IntCostoSaldoNegativo = 1
			End If
			obj_variables_globales.IntCostoxBodega = Empresa.Rows(0)("IntCostoBodega")

			'Documentos
			obj_variables_globales.Reimprimir = Empresa.Rows(0)("IntReimprimir")
			obj_variables_globales.TotalizaCantidad = Empresa.Rows(0)("IntTotalizaCantidad")
			obj_variables_globales.ExportarAlImprimir = Empresa.Rows(0)("IntExportarAlImprimir")
			obj_variables_globales.FechaActualDoc = Empresa.Rows(0)("IntFechaActualDoc")
			obj_variables_globales.DocControlUbicacion = Empresa.Rows(0)("IntDocControlUbicacion")
			obj_variables_globales.CasoAuto = Empresa.Rows(0)("IntCasoAuto")

			Try
				obj_variables_globales.TransaccionTactil = Empresa.Rows(0)("TblTrTactilDef")
			Catch ex As Exception
				obj_variables_globales.TransaccionTactil = 0
			End Try

			Try
				obj_variables_globales.CajaPos = Empresa.Rows(0)("TblCajaDef")
			Catch ex As Exception
				obj_variables_globales.CajaPos = 0
			End Try

			obj_variables_globales.F6ProductosSinSaldo = Empresa.Rows(0)("IntF6ProdutosSinSaldo")

			'Cartera
			obj_variables_globales.CarteraPlazoMayor0 = Empresa.Rows(0)("IntCarteraPlazoMayor0")
			obj_variables_globales.CarteraPagosSinCartera = Empresa.Rows(0)("IntPagosSinCartera")
			obj_variables_globales.ValidaCupo = Empresa.Rows(0)("intControlCupoCartera")
			obj_variables_globales.CupoDependencia = Empresa.Rows(0)("IntCupoXDependencia")
			obj_variables_globales.PedidosEnCartera = Empresa.Rows(0)("IntPedidosEnCupoCartera")

			Try
				obj_variables_globales.BloqueoDiasXDependencia = Empresa.Rows(0)("IntDiasXDependencia")
			Catch ex As Exception
				obj_variables_globales.BloqueoDiasXDependencia = 0
			End Try

			obj_variables_globales.ControlDias = Empresa.Rows(0)("IntControlDiasCartera")
			obj_variables_globales.DiasBloqueo = Empresa.Rows(0)("IntDiasBloqueoCartera")

			'Pedidos
			obj_variables_globales.PedidosIniciaEnPeriodo1 = Empresa.Rows(0)("IntPedidoIniciaEnPeriodo")
			obj_variables_globales.PedidoSoloSaldo = Empresa.Rows(0)("intpedidosSoloSaldo")
			obj_variables_globales.PedidoXLote = Empresa.Rows(0)("IntPedidosXLote")
			obj_variables_globales.PedidoXTalla = Empresa.Rows(0)("IntPedidosXTalla")
			obj_variables_globales.PedidoXColor = Empresa.Rows(0)("IntPedidosXColor")
			obj_variables_globales.PedidoXSerie = Empresa.Rows(0)("IntPedidosXserie")
			obj_variables_globales.PedidoXSerie1 = Empresa.Rows(0)("IntPedidosXserie1")
			obj_variables_globales.PedidoXBodega = Empresa.Rows(0)("IntPedidosXBodega")
			obj_variables_globales.PedidoXDocRef = Empresa.Rows(0)("IntPedidosXDctoRef")
			obj_variables_globales.PedidoXVinculado = Empresa.Rows(0)("IntPedidosXVinculado")
			obj_variables_globales.PedidoParcial = Empresa.Rows(0)("IntPedidoParcial")
			obj_variables_globales.PedidoCargaCeros = Empresa.Rows(0)("intpedidoCargaCeros")
			obj_variables_globales.PedidosSoloTercero = Empresa.Rows(0)("IntPedidosSoloTercero")
			obj_variables_globales.ControlExistenciasPedidos = Empresa.Rows(0)("IntCtlExistenciasPedidos")

			'Impuestos

			obj_variables_globales.RetencionXProducto = Empresa.Rows(0)("IntRetencionPorProducto")
			obj_variables_globales.NoManejaBasesReteFteEmp = Empresa.Rows(0)("IntNoManejaBasesReteFte")
			obj_variables_globales.NoManejaBasesReteIvaEmp = Empresa.Rows(0)("IntNoManejaBasesReteIva")


			'Decimales
			obj_variables_globales.DecimalesCantidad = Empresa.Rows(0)("IntDecimalesCan")
			obj_variables_globales.DecimalesPrecio = Empresa.Rows(0)("IntDecimalesPrecio")
			obj_variables_globales.DecimalesValorAdmTot = Empresa.Rows(0)("IntDecimalesAdm")
			obj_variables_globales.DecimalesValorAdmDet1 = Empresa.Rows(0)("IntDecimalesAdmD")
			obj_variables_globales.DecimalesValorCon = Empresa.Rows(0)("IntDecimalesCon")
			obj_variables_globales.DecimalesValorNom = Empresa.Rows(0)("IntDecimalesNom")
			obj_variables_globales.DecimalesPorcentaje = Empresa.Rows(0)("IntDecimalesPorcentaje")
			obj_variables_globales.FormatoVotos = Empresa.Rows(0)("IntDecimalesVotos")



			' Formatos
			obj_variables_globales.FormatoCantidadA = Empresa.Rows(0)("StrFormatoCantidad")
			obj_variables_globales.FormatoValorAT = Empresa.Rows(0)("StrFormatoValor")
			obj_variables_globales.FormatoValorAD1 = Empresa.Rows(0)("StrFormatoValorD")
			obj_variables_globales.FormatoPrecio = Empresa.Rows(0)("StrFormatoPrecio")

			obj_variables_globales.FormatoCantidadN = Empresa.Rows(0)("StrFormatoCantidadN")
			obj_variables_globales.FormatoValorN = Empresa.Rows(0)("StrFormatoValorN")
			obj_variables_globales.FormatoPorcentaje = Empresa.Rows(0)("StrFormatoPorcentaje")

			' Contabilidad
			obj_variables_globales.FormatoValorC = Empresa.Rows(0)("StrFormatoValorContable")
			obj_variables_globales.MaestrosXEmpresa = Empresa.Rows(0)("IntMaestrosXempresa")

			Try
				obj_variables_globales.Pasavalorcero = Empresa.Rows(0)("IntPasavalorcero")
			Catch ex As Exception
				obj_variables_globales.Pasavalorcero = 0
			End Try

			Select Case obj_variables_globales.IdAplicativo
				Case 1, 4
					obj_variables_globales.FormatoValorT = obj_variables_globales.FormatoValorAT
					obj_variables_globales.FormatoValorD = obj_variables_globales.FormatoValorAD1
					obj_variables_globales.FormatoCantidad = obj_variables_globales.FormatoCantidadA

				Case 2
					obj_variables_globales.FormatoValorT = obj_variables_globales.FormatoValorC
					obj_variables_globales.FormatoValorD = obj_variables_globales.FormatoValorC
					obj_variables_globales.FormatoCantidad = obj_variables_globales.FormatoCantidadA

				Case 3
					obj_variables_globales.FormatoValorT = obj_variables_globales.FormatoValorN
					obj_variables_globales.FormatoValorD = obj_variables_globales.FormatoValorN
					obj_variables_globales.FormatoCantidad = obj_variables_globales.FormatoCantidadN

				Case Else
					obj_variables_globales.FormatoValorT = obj_variables_globales.FormatoValorAT
					obj_variables_globales.FormatoValorD = obj_variables_globales.FormatoValorAD1

					obj_variables_globales.FormatoCantidad = obj_variables_globales.FormatoCantidadA


			End Select

			obj_variables_globales.FormatoICantidad = Empresa.Rows(0)("StrFormatoICantidad")
			obj_variables_globales.FormatoIValor = Empresa.Rows(0)("StrFormatoIValor")
			Try
				obj_variables_globales.FormatoIPrecio = Empresa.Rows(0)("StrFormatoIPrecio")
			Catch ex As Exception
				obj_variables_globales.FormatoIPrecio = "n"
			End Try

			obj_variables_globales.FormatoCantidadPH = obj_variables_globales.FormatoCantidad
			obj_variables_globales.FormatoICantidadPH = obj_variables_globales.FormatoICantidad


			'' punto de venta
			'obj_variables_globales.TipoCajon = Empresa.Rows(0)("IntInterfazCajon")
			'With obj_variables_globales.PuertoCajon
			'	.Puerto = "Com" & Empresa.Rows(0)("IntPCajon")
			'	.Bs = Empresa.Rows(0)("IntPCajonBS")
			'	.BDatos = Empresa.Rows(0)("IntPCajonBDatos")
			'	.Paridad = Empresa.Rows(0)("IntPCajonParidad")
			'	.BParada = Empresa.Rows(0)("IntPCajonBParada")
			'End With

			'With obj_variables_globales.PuertoBalanza
			'	.Puerto = "Com" & Empresa.Rows(0)("IntPBalanza")
			'	.Bs = Empresa.Rows(0)("IntPBalanzaBS")
			'	.BDatos = Empresa.Rows(0)("IntPBalanzaBDatos")
			'	.Paridad = Empresa.Rows(0)("IntPBalanzaParidad")
			'	.BParada = Empresa.Rows(0)("IntPBalanzaBParada")
			'	.ComandoPesa = "S11"
			'	.ComandoLector = "S08F"
			'	.TipoPuerto = obj_variables_globales._TipoPuerto.DataLogic
			'	.FactorPuerto = 1

			'	.ComandoPesa = Empresa.Rows(0)("StrPBalanzaComPesa")
			'	.ComandoLector = Empresa.Rows(0)("StrPBalanzaComLector")
			'	.TipoPuerto = Empresa.Rows(0)("IntPBalanzaTipo")
			'	.FactorPuerto = Empresa.Rows(0)("IntPBalanzaFactor")

			'End With
			obj_variables_globales.MostrarBanco = Empresa.Rows(0)("IntMostrarBanco")
			obj_variables_globales.ManejoMesas = Empresa.Rows(0)("IntManejaMesas")
			obj_variables_globales.SeparaCuentaTactil = Empresa.Rows(0)("IntSeparaCuenta")
			obj_variables_globales.PosParametro1 = Empresa.Rows(0)("StrPOSParametro1")
			obj_variables_globales.PosParametro2 = Empresa.Rows(0)("StrPOSParametro2")
			obj_variables_globales.PosParametro1Destino = Empresa.Rows(0)("StrPOSParametro1Destino")
			obj_variables_globales.PosParametro2Destino = Empresa.Rows(0)("StrPOSParametro2Destino")
			obj_variables_globales.AltoImagenTactil = Empresa.Rows(0)("IntAltoImagenTactil")
			obj_variables_globales.AnchoImagenTactil = Empresa.Rows(0)("IntAnchoImagenTactil")

			' Ph
			'obj_variables_globales.IntPersonalizacion = Empresa.Rows(0)("IntPh")
			obj_variables_globales.ModoIncentivo = Empresa.Rows(0)("IntIncentivoModo")
			obj_variables_globales.IncentivoPorcentajeDia = Empresa.Rows(0)("IntIncentivoPorDia")
            obj_variables_globales.IncentivoPorcentajeFestivo = Empresa.Rows(0)("IntIncentivoPorFestivo")

            Try
                obj_variables_globales.IncentivoProducto = Empresa.Rows(0)("TblIncentivoProducto")
            Catch ex As Exception
                obj_variables_globales.IncentivoProducto = "0"
            End Try

            obj_variables_globales.StrUrlRutaCloudServices = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios", obj_variables_globales)

			obj_variables_globales.TipoPuntos = Cl_FuncionesBD.GetSql(String.Format("Select IntTipoPuntos from tblempresas where IntIdEmpresa={0}", obj_variables_globales.EmpresaActual), obj_variables_globales)


			obj_variables_globales.TiempoTareas = Empresa.Rows(0)("IntTiempoTareas") * 1000

			' Ruta
			'tmp
			Try
				obj_variables_globales.RutaTempo = Empresa.Rows(0)("StrRutaTempo")
			Catch ex As Exception
				obj_variables_globales.RutaTempo = ""
			End Try
			If Not obj_variables_globales.RutaTempo.Length > 0 Then
				obj_variables_globales.RutaTempo = My.Application.Info.DirectoryPath
			End If
			obj_variables_globales.GstrLogProceso = obj_variables_globales.RutaTempo & "\" & obj_variables_globales.Usuario.Usuario & "Log.txt"
			'documentos
			Try
				obj_variables_globales.RutaDocumentos = Empresa.Rows(0)("StrRutaDocumentos")
			Catch ex As Exception
				obj_variables_globales.RutaDocumentos = ""
			End Try
			If Not obj_variables_globales.RutaDocumentos.Length > 0 Then
				obj_variables_globales.RutaDocumentos = My.Application.Info.DirectoryPath
			End If
			'Parametros

			obj_variables_globales.Serie = Empresa.Rows(0)("StrDescSerie")
			obj_variables_globales.Serie1 = Empresa.Rows(0)("StrDescSerie1")
			obj_variables_globales.Serie2 = Empresa.Rows(0)("StrDescSerie2")
			obj_variables_globales.Serie3 = Empresa.Rows(0)("StrDescSerie3")

			obj_variables_globales.SaldoXLote = CBool(Empresa.Rows(0)("IntInventarioLote"))
			obj_variables_globales.DesLote = Empresa.Rows(0)("StrNombreLote")

			obj_variables_globales.SaldoXTalla = CBool(Empresa.Rows(0)("IntInvTalla"))
			obj_variables_globales.DesTalla = Empresa.Rows(0)("StrInvDesTalla")

			obj_variables_globales.SaldoXColor = CBool(Empresa.Rows(0)("IntInvColor"))
			obj_variables_globales.DesColor = Empresa.Rows(0)("StrInvDesColor")

			obj_variables_globales.SaldoXUbicacion = CBool(Empresa.Rows(0)("IntInvUbicacion"))

			Try
				obj_variables_globales.TerParametro1 = Empresa.Rows(0)("StrTerceroParametro1")
			Catch ex As Exception
				obj_variables_globales.TerParametro1 = ""
			End Try
			Try
				obj_variables_globales.TerParametro2 = Empresa.Rows(0)("StrTerceroParametro2")
			Catch ex As Exception
				obj_variables_globales.TerParametro2 = ""
			End Try
			Try
				obj_variables_globales.TerParametro3 = Empresa.Rows(0)("StrTerceroParametro3")
			Catch ex As Exception
				obj_variables_globales.TerParametro3 = ""
			End Try
			Try
				obj_variables_globales.TerParametro4 = Empresa.Rows(0)("StrTerceroParametro4")
			Catch ex As Exception
				obj_variables_globales.TerParametro4 = ""
			End Try
			Try
				obj_variables_globales.TerParametro5 = Empresa.Rows(0)("StrTerceroParametro5")
			Catch ex As Exception
				obj_variables_globales.TerParametro3 = ""
			End Try
			Try
				obj_variables_globales.TerDato1 = Empresa.Rows(0)("StrTerceroDato1")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.TerDato2 = Empresa.Rows(0)("StrTerceroDato2")
			Catch ex As Exception

			End Try
			Try
				obj_variables_globales.TerDatoN1 = Empresa.Rows(0)("StrTerceroDatoN1")
			Catch ex As Exception
				obj_variables_globales.TerDatoN1 = "TerceroDatoN1"
			End Try
			Try
				obj_variables_globales.TerDatoN2 = Empresa.Rows(0)("StrTerceroDatoN2")

			Catch ex As Exception
				obj_variables_globales.TerDatoN2 = "TerceroDatoN2"
			End Try
			Try
				obj_variables_globales.ProdDato1 = Empresa.Rows(0)("StrParam1Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato1 = ""
			End Try
			Try
				obj_variables_globales.ProdDato2 = Empresa.Rows(0)("StrParam2Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato2 = ""
			End Try
			Try
				obj_variables_globales.ProdDato3 = Empresa.Rows(0)("StrParam3Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato3 = ""
			End Try
			Try
				obj_variables_globales.ProdDato4 = Empresa.Rows(0)("StrParam4Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato4 = ""
			End Try
			Try
				obj_variables_globales.ProdDato5 = Empresa.Rows(0)("StrParam5Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato5 = ""
			End Try
			Try
				obj_variables_globales.ProdDato6 = Empresa.Rows(0)("StrParam6Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato6 = ""
			End Try
			Try
				obj_variables_globales.ProdDato7 = Empresa.Rows(0)("StrParam7Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato7 = ""
			End Try
			Try
				obj_variables_globales.ProdDato8 = Empresa.Rows(0)("StrParam8Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato8 = ""
			End Try
			Try
				obj_variables_globales.ProdDato9 = Empresa.Rows(0)("StrParam9Producto")
			Catch ex As Exception
				obj_variables_globales.ProdDato9 = ""
			End Try

			obj_variables_globales.ProdParametro1 = Empresa.Rows(0)("StrProductoParametro1")
			obj_variables_globales.ProdParametro2 = Empresa.Rows(0)("StrProductoParametro2")
			obj_variables_globales.ProdParametro3 = Empresa.Rows(0)("StrProductoParametro3")
			obj_variables_globales.ProdParametro4 = Empresa.Rows(0)("StrProductoParametro4")
			obj_variables_globales.ProdParametro5 = Empresa.Rows(0)("StrProductoParametro5")
			obj_variables_globales.ProdParametro6 = Empresa.Rows(0)("StrProductoParametro6")

			obj_variables_globales.DocParametro1 = Empresa.Rows(0)("StrDocParametro1")

			obj_variables_globales.Serie = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.Serie, " ", "")
			obj_variables_globales.Serie1 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.Serie1, " ", "")
			obj_variables_globales.Serie2 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.Serie2, " ", "")

			obj_variables_globales.DesLote = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.DesLote, " ", "")
			obj_variables_globales.DesTalla = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.DesTalla, " ", "")
			obj_variables_globales.DesColor = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.DesColor, " ", "")

			obj_variables_globales.TerParametro1 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.TerParametro1, " ", "")
			obj_variables_globales.TerParametro2 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.TerParametro2, " ", "")
			obj_variables_globales.TerParametro3 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.TerParametro3, " ", "")
			obj_variables_globales.TerParametro4 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.TerParametro4, " ", "")
			obj_variables_globales.TerParametro5 = Cl_FuncionesTexto.ReemplazaCaracter(obj_variables_globales.TerParametro5, " ", "")
			obj_variables_globales.DesActParametro1 = Empresa.Rows(0)("StrNombreActParametro1")

			'Nomina
			obj_variables_globales.TituloPlanilla = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrTitulo", " Where IntEmpresa = " & obj_variables_globales.EmpresaActual & " And IntTipoPlantilla = 1", obj_variables_globales)
			obj_variables_globales.MensajePlanilla = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrMensaje", " Where IntEmpresa = " & obj_variables_globales.EmpresaActual & " And IntTipoPlantilla = 1", obj_variables_globales)
			obj_variables_globales.VacacionesEnNomina = Cl_FuncionesBD.GetEmpresaCampoByte("IntVacacionesNomina", obj_variables_globales)
			obj_variables_globales.VacacionesIBCParafiscales = Cl_FuncionesBD.GetEmpresaCampoByte("IntVacacionesIBCParafiscales", obj_variables_globales)
			'CRM
			obj_variables_globales.MostrarTransDoc = Empresa.Rows(0)("IntMostrarTransDoc")

			obj_variables_globales.MostrarFecVen = Empresa.Rows(0)("IntMostrarFecVen")
			obj_variables_globales.CRMColorEstado = Empresa.Rows(0)("IntColorEstado")
			Try
				obj_variables_globales.CRMParametro1 = Empresa.Rows(0)("StrCrmParametro1")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.CRMParametro2 = Empresa.Rows(0)("StrCrmParametro2")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.CRMParametro3 = Empresa.Rows(0)("StrCrmParametro3")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.CRMParametro4 = Empresa.Rows(0)("StrCrmParametro4")
			Catch ex As Exception
			End Try

			obj_variables_globales.CrmFecha1 = CBool(Empresa.Rows(0)("IntFecha1"))
			obj_variables_globales.CrmFecha2 = CBool(Empresa.Rows(0)("IntFecha2"))
			obj_variables_globales.CrmFecha3 = CBool(Empresa.Rows(0)("IntFecha3"))
			obj_variables_globales.CrmFecha4 = CBool(Empresa.Rows(0)("IntFecha4"))

			Try
				obj_variables_globales.CrmDesFecha1 = Empresa.Rows(0)("StrDesFecha1")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.CrmDesFecha2 = Empresa.Rows(0)("StrDesFecha2")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.CrmDesFecha3 = Empresa.Rows(0)("StrDesFecha3")
			Catch ex As Exception
			End Try
			Try
				obj_variables_globales.CrmDesFecha4 = Empresa.Rows(0)("StrDesFecha4")
			Catch ex As Exception
			End Try

			SetFuentesYColores()


			'LLENAR
			'NombreAplicacion
			'NombreVersion

			'VALIDAR
			'_IntPersonalizacion
			'CamposMail

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' ??? Asigna parámetros
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesArchivos
	'''    Cl_FuncionesBD
	'''    SetFuentesYColores
	''' </see></remarks>
	Public Shared Sub SetParametrosEmpresaGan()

		Cl_VariablesGlobales.LogoEmpresa = Cl_FuncionesArchivos.GetLogoEmpresa(0)
		Cl_VariablesGlobales.RutaTempo = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaExportacion")
		Cl_VariablesGlobales.BytPermiteDatoCeroTbl = 1

		Cl_VariablesGlobales.FechaInicial = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
		Cl_VariablesGlobales.FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")



		'Decimales
		Cl_VariablesGlobales.DecimalesCantidad = 2
		SetFuentesYColores()
		Cl_FuncionesBD.QryDatosFijos("GanActividades", False)


	End Sub

	''' <summary>
	''' Asigna fuentes y colores
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub SetFuentesYColores()

		'Fuente
		Cl_VariablesGlobales.FuenteGral = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Cl_VariablesGlobales.Tamano = New System.Drawing.Size(0, 20)

		'Colores
		Cl_VariablesGlobales.ColorFActivo = Color.White
		Cl_VariablesGlobales.ColorFInactivo = Color.LightGray
		Cl_VariablesGlobales.ColorFSoloLectura = Color.Snow
		Cl_VariablesGlobales.ColorFFoco = Color.AliceBlue
		Cl_VariablesGlobales.ColorTActivo = System.Drawing.Color.Black
		Cl_VariablesGlobales.ColorTInactivo = System.Drawing.Color.Gray
		Cl_VariablesGlobales.ColorTSoloLectura = System.Drawing.Color.Gray
		Cl_VariablesGlobales.ColorTFoco = System.Drawing.Color.BlueViolet

	End Sub

	''' <summary>
	''' Asigna parámetros año
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub SetParametrosAno()
		Cl_VariablesGlobales.PeriodosAno1 = Cl_FuncionesBD.GetAnoPeriodosAno(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.IdAplicativo)
	End Sub

	''' <summary>
	''' Ingresa todas las opciones a la base de datos
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub IngresarOpciones()
		Dim cdm As New Cl_EjecutarSQL
		Dim sql As String = ""
		Dim i As Integer = 0
		Dim k As Integer = 0
		Dim n As Integer
		Dim result As String
		Dim opciones As OpcionesHgi()
		Try
			opciones = Nothing
			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 6
					opciones = Cl_Versiones.OpcionesSegunAplicativo(6)
				Case Else
					For k = 1 To 4
						opciones = Cl_Versiones.OpcionesSegunAplicativo(k)

					Next k
			End Select

			For k = 23 To 25
				opciones = Cl_Versiones.OpcionesSegunAplicativo(k)
			Next k

			sql = "Update TblOpciones Set IntActual = 0" & vbCrLf
			result = cdm.EjecutarSql(sql)

			If RutaBD <> "192.168.0.251\HGINET/Hgi" Then

				sql = "DELETE  FROM TblOpciones " & vbCrLf
				sql += "Where idOpcion in(1069,10691,10692)"
				result = cdm.EjecutarSql(sql)

				sql = "DELETE  FROM TblOpcXUsuario " & vbCrLf
				sql += "Where Opcion in(1069,10691,10692)"
				result = cdm.EjecutarSql(sql)

				sql = "DELETE  FROM TblOpcXPerfil " & vbCrLf
				sql += "Where Opcion in(1069,10691,10692)"
				result = cdm.EjecutarSql(sql)
			End If

			n = opciones.Length - 1
			For i = 1 To n
				If opciones(i).nOpcion <> "" Then
					'sql = "INSERT INTO TblOpciones (idOpcion,Descripcion,Menu,Edicion,opcionpadre,idimagen,control,IntActual)" & vbCrLf
					'sql += "Values ('" & opciones(i).idOpcion & "',"
					'sql += "'" & opciones(i).nOpcion & "',"
					'sql += "'" & opciones(i).nMenu & "',"
					'sql += "'" & opciones(i).nEdicion & "',"
					'sql += "'" & opciones(i).OpcionPadre & "',"
					'sql += "'" & opciones(i).IdImagen & "',"
					'sql += "'" & opciones(i).nControl & "')"
					'sql += vbCrLf

					If opciones(i).idOpcion = "10147" Then
						i = i
					End If




					sql = "INSERT INTO TblOpciones (idOpcion,Aplicacion,Descripcion,Menu,Edicion,opcionpadre,idimagen,control,IntActual,IntHabAuditoria,StrUrl,StrClaseCss)" & vbCrLf
					sql += "Values ('" & opciones(i).idOpcion & "'" & vbCrLf
					sql += "," & opciones(i).Aplicacion & vbCrLf
					sql += ",'" & opciones(i).nOpcion & "'" & vbCrLf
					sql += ",'" & opciones(i).nMenu & "'" & vbCrLf
					sql += ",'" & opciones(i).nEdicion & "'" & vbCrLf
					sql += ",'" & opciones(i).OpcionPadre & "'" & vbCrLf
					sql += ",'" & opciones(i).IdImagen & "'" & vbCrLf
					sql += ",'" & opciones(i).nControl & "'" & vbCrLf
					sql += ",1" & vbCrLf
					sql += "," & opciones(i).HabAuditoria & vbCrLf

					If opciones(i).Url IsNot Nothing Then
						sql += ",'" & opciones(i).Url & "'" & vbCrLf
					Else
						sql += ",NULL" & vbCrLf
					End If


					If opciones(i).CssClass IsNot Nothing Then
						sql += ",'" & opciones(i).CssClass & "'" & vbCrLf
					Else
						sql += ",NULL" & vbCrLf
					End If

					sql += ")" & vbCrLf


					result = cdm.EjecutarSql(sql)

					If Not result = "OK" Then

						sql = "UPDATE TblOpciones Set" & vbCrLf
						sql += "Descripcion='" & opciones(i).nOpcion & "'" & vbCrLf
						sql += ",Aplicacion=" & opciones(i).Aplicacion & vbCrLf
						sql += ",Menu='" & opciones(i).nMenu & "'" & vbCrLf
						sql += ",Edicion=" & opciones(i).nEdicion & vbCrLf
						sql += ",OpcionPadre='" & opciones(i).OpcionPadre & "'" & vbCrLf
						sql += ",IdImagen=" & opciones(i).IdImagen & vbCrLf
						sql += ",Control='" & opciones(i).nControl & "'" & vbCrLf
						sql += ",IntActual=1" & vbCrLf
						sql += ",IntHabAuditoria=" & opciones(i).HabAuditoria & vbCrLf

						If opciones(i).Url IsNot Nothing Then
							sql += ",StrUrl='" & opciones(i).Url & "'" & vbCrLf
						Else
							sql += ",StrUrl=NULL" & vbCrLf
						End If

						If opciones(i).CssClass IsNot Nothing Then
							sql += ",StrClaseCss='" & opciones(i).CssClass & "'" & vbCrLf
						Else
							sql += ",StrClaseCss=NULL" & vbCrLf
						End If

						sql += "Where idopcion='" & opciones(i).idOpcion & "'"

						'cdm.EjecutarSql(sql)
						result = cdm.EjecutarSql(sql)

						If Not result = "OK" Then

							result = result
						End If
					End If
				End If
			Next i
			sql = "Delete " & vbCrLf
			sql += "From TblOpciones " & vbCrLf
			sql += "Where IntActual = 0" & vbCrLf
			result = cdm.EjecutarSql(sql)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!! Opción para activar el menú principal
	''' </summary>
	''' <param name="Frmx">De tipo menú principal</param>
	''' <relation>Presentación</relation>
	''' <remarks>
	''' Por:   Juan Cardona 
	''' Fecha: 09/11/2009
	''' <see>
	'''    FworkHgi.Cl_Versiones
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	''' </see>
	''' </remarks>
	Public Sub ActivarMenuPpal(ByRef Frmx As Object)

		Dim Opciones As FworkHgi.Cl_Versiones.OpcionesHgi()
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim i, j, n, m As Integer
		Dim opcionid As String = ""
		Dim ncontrol As String = ""
		Dim ngrupo As String = ""
		Dim ngrupoant As String = ""
		Dim ndescripcion As String = ""
		Dim nedicion As Integer
		Dim pagina As HgiPaginaRibbon
		Try


			Frm1 = Frmx
			Opciones = Nothing

			'Verificar las opciones que tiene activa tanto en grupos como en usuarios
			Opciones = Cl_Versiones.OpcionesSegunAplicativo(Cl_VariablesGlobales.IdAplicativo)
			'Opciones = OpcionesVersion
			m = Opciones.GetLength(0)

			sql = "SELECT TblOpciones.IdOpcion AS opcionid,TblOpciones.Edicion" & vbCrLf
			sql += "FROM TblOpciones" & vbCrLf
			sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
			sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
			sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND TblOpcXPerfil.Activado=1 AND TblUsuariosXPerfil.Activado=1" & vbCrLf
			'sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND TblOpcXPerfil.Activado=1 " & vbCrLf
			sql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
			sql += "And TblOpciones.aplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
			If Cl_VariablesGlobales.ModoControlSerial = 2 Then
				'Se agrega validacion si es cloud no permite hacer copias de seguridad, no se muestra la opcion asi tenga permisos
				sql += "And not TblOpciones.IdOpcion = '10538'"
				sql += "And not TblOpciones.IdOpcion = '20538'"
				sql += "And not TblOpciones.IdOpcion = '30538'"
				sql += "And not TblOpciones.IdOpcion = '40538'"
			End If
			sql += "UNION" & vbCrLf

			sql += "SELECT TblOpciones.IdOpcion as opcionid,TblOpciones.Edicion" & vbCrLf
			sql += "FROM TblOpcXUsuario" & vbCrLf
			sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
			sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND Activado=1" & vbCrLf
			sql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
			sql += "And TblOpciones.aplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
			dt = cmd.SelectSql(sql)
			n = dt.Rows.Count
			If n > 0 Then
				Dim Grafico As Byte
				Grafico = Cl_FuncionesBD.GetUsuarioCampoByte(Cl_VariablesGlobales.Usuario.Usuario, "Grafico")
				Grafico = 0
				For i = 0 To n - 1
					opcionid = dt.Rows(i).Item("opcionid")
					nedicion = dt.Rows(i).Item("Edicion")
					'If opcionid = "1063" Then
					'    opcionid = opcionid
					'End If

					'Validar que esta opción si sea de la versión
					For j = 0 To m - 1
						If opcionid = Opciones(j).idOpcion And nedicion = Opciones(j).nEdicion Then
							ncontrol = Opciones(j).nControl
							ndescripcion = Opciones(j).ndescripcion

							'Validar las páginas
							Try
								For Each pagina In Frmx.BarraMenu.Pages
									If pagina.Name = ncontrol Or pagina.Name = "Ayuda" Then
										If Grafico = 0 Then
											pagina.Image = Nothing
										Else
											pagina.Image = pagina.Imagen2
										End If
										pagina.Visible = True
										''ojo
										If pagina.Name = "Pos" Then
											pagina.Visible = False
										End If

										Exit For
									End If
								Next pagina
							Catch ex As Exception
							End Try

							'Validar los botones de la barra de menú
							Try
								With Frmx
									.BarraMenu.Items(ncontrol).Visibility = DevExpress.XtraBars.BarItemVisibility.Always
									.BarraMenu.Items(ncontrol).Visibility = DevExpress.XtraBars.BarItemVisibility.Always
									.BarraMenu.Items(ncontrol).LargeImageIndex = .BarraMenu.Items(ncontrol).ImageIndex
									.BarraMenu.Items(ncontrol).supertip = GetHgiSuperToolTip(ndescripcion)
									ngrupo = .BarraMenu.Items(ncontrol).tag



									'Poner visible el grupo al que pertenece
									If ngrupo <> ngrupoant Then
										Try
											For Each pagina In .BarraMenu.Pages
												Try
													pagina.Groups.Item(ngrupo).Visible = True
													ngrupoant = ngrupo
													Exit For
												Catch ex As Exception
												End Try
											Next pagina
										Catch ex As Exception
										End Try
									End If
								End With

								Exit For
							Catch ex As Exception

							End Try

							'Validar la barra de Trabajo
							Try
								Frmx.BarTrabajo.Items(ncontrol).Visible = True
							Catch ex As Exception
							End Try
							Exit For
						End If
					Next j
				Next i
			End If
			MostrarEmpresayPeriodo1(Frmx)

			If Cl_VariablesGlobales.IdEdicion = 3 Then
				Cl_FuncionesBD.SetPametrosAgenda()
			Else
				Cl_VariablesGlobales.RecordarCitas = False
				Cl_VariablesGlobales.TiempoRecordarCitas = 60
			End If


			If Cl_VariablesGlobales.IntMaestrosEnMemoria Then
				Cl_FuncionesBD.IniciaHiloMaestros()
			End If

			IniciarHilos()

		Catch ex As Exception

		End Try
	End Sub
	Public Sub IniciarHilos()

		'      If Cl_FuncionesBD.GetParametroCiaCampoByte("IntValAud") = 0 Then
		'	Cl_FuncionesBD.ValidarRegistrosAuditoria()
		'End If
		Cl_FuncionesBD.IniciaHiloMaestros()

	End Sub
	''' <summary>
	''' Muestra empresa y período
	''' </summary>
	''' <param name="Frmx">Formulario</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	'''    Cl_VariablesGlobales
	'''    NroUsuariosConectados
	'''    FuncionesBd
	'''    Ordenativo
	'''    NombreIntervalo
	''' </see></remarks>
	Public Sub MostrarEmpresayPeriodo1(ByRef Frmx As Object)
		Try
			'If Cl_VariablesGlobales.IdAplicativo = 1 Or Cl_VariablesGlobales.IdAplicativo = 4 Then
			'Cl_FuncionesBD.CrearQryBd(False)
			'End If

			With Frmx
				Try
					.ActualizaVariables()
				Catch ex As Exception

				End Try


				.TxtUsuarioActivo.Caption = String.Format("Usr:{0}  |", Cl_VariablesGlobales.Usuario.Usuario)
				.TxtVersion.Caption = Cl_Funciones.VersionApl(My.Application.Info, 2)
				.TxtFecha.Caption = Now
				.BarraMenu.ApplicationCaption = Cl_VariablesGlobales.NombreAplicacion & " - " & Cl_VariablesGlobales.NombreVersion
				'version
				'.TxtConectado.Caption = String.Format("Conectado a:{0}  |", Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql) & " - Versión SQL: " & Cl_VariablesGlobales.InformacionSistema.VersionSql1 & " - " & Cl_VariablesGlobales.InformacionSistema.EdicionSql
				.TxtConectado.Caption = "Conectado a: " & Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql
				') & " - Versión SQL: " & Cl_VariablesGlobales.InformacionSistema.VersionSql1 & " - " & Cl_VariablesGlobales.InformacionSistema.EdicionSql
				'usuarios conectados
				Cl_VariablesGlobales.NroUsuarioConectados = NroUsuariosConectados(Frmx.TxtUsuariosCon)
				.TxtUsuariosCon.Caption = Cl_VariablesGlobales.NroUsuarioConectados
				.TXTESTACION.CAPTION = "Estación: " & Cl_VariablesGlobales.NombreEstacion
			End With

			With Frmx
				.Empresa.EditValue = Cl_Funciones.ConsultarDescripcion("TblEmpresas", Cl_VariablesGlobales.EmpresaActual, "", "")
				.Periodo.EditValue = String.Format("{0} de {1}", Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.AgnoActual)
				If Cl_VariablesGlobales.ModoActual = 1 Then
					Cl_VariablesGlobales.TitCuentaAux = "CtaPCGA"
					Cl_VariablesGlobales.PlanContable = "TblPlanContableNIIF"
					Cl_VariablesGlobales.PlanContableAux = "TblPlanContablePCGA"
				Else
					Cl_VariablesGlobales.TitCuentaAux = "CtaNIIF"
					Cl_VariablesGlobales.PlanContable = "TblPlanContablePCGA"
					Cl_VariablesGlobales.PlanContableAux = "TblPlanContableNIIF"


				End If
				Try
					If Cl_VariablesGlobales.ModoActual = 1 Then
						.Modo.EditValue = "NIIF"
					Else
						.Modo.EditValue = "PCGA"

					End If

				Catch ex As Exception

				End Try
				'Cl_VariablesGlobales.EstadoPeriodo = Cl_FuncionesBD.GetEstadoAplicacion(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)






				If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, False) = True Then
					.HuCerrado.Caption = "Guardar Periodo"
					Select Case Cl_VariablesGlobales.IdAplicativo
						Case 1, 4
							.OpcPeriodo.ImageIndex = 82
						Case 2
							.OpcPeriodo.ImageIndex = 59
						Case 3
							.OpcPeriodo.ImageIndex = 53
					End Select


					.Periodo.EditValue = Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual & " (Abierto)"
				Else
					.HuCerrado.Caption = "Abrir Periodo"
					Select Case Cl_VariablesGlobales.IdAplicativo
						Case 1, 4
							.OpcPeriodo.ImageIndex = 100
						Case 2
							.OpcPeriodo.ImageIndex = 72
						Case 3
							.OpcPeriodo.ImageIndex = 54

					End Select


					.Periodo.EditValue = Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual & " (Guardado)"
				End If
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 3

						.Periodo.EditValue += "  " & Ordenativo(Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntEvento"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntIntervalo"))
						.Periodo.EditValue += "  " & NombreIntervalo(Cl_FuncionesBD.GetEmpresaCampoInteger("IntIntervalo"))
						.Periodo.EditValue += " de " & DateAndTime.MonthName(Cl_VariablesGlobales.MesActual)
				End Select
				.OpcPeriodo.LargeImageIndex = .OpcPeriodo.ImageIndex
				'.txtEmpresa.with = 50
			End With


		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Asigna nombre ordenativo
	''' </summary>
	''' <param name="PintNumero">Número: 1 Primera, 2 Segunda, 3 Tercera, 4 Cuarta, 5 Quinta</param>
	''' <param name="PintIntervalo">Intervalo</param>
	''' <relation>Utilidades</relation>
	''' <returns>Nombre ordenativo</returns>
	''' <remarks></remarks>
	Public Shared Function Ordenativo(ByVal PintNumero As Integer, ByVal PintIntervalo As Integer) As String
		Ordenativo = "Primera"
		Select Case PintNumero
			Case 1
				Ordenativo = "Primera"
			Case 2
				Ordenativo = "Segunda"
			Case 3
				Ordenativo = "Tercera"
			Case 4
				Ordenativo = "Cuarta"
			Case 5
				Ordenativo = "Quinta"
		End Select
		If PintIntervalo = 4 Then
			Ordenativo = ""
		End If
	End Function

	''' <summary>
	''' Asigna el nombre de un intervalo
	''' </summary>
	''' <param name="PintNumero">Número: 0 Semana, 1 Década, 2 Catorcena, 3 Quincena, 4 Mes</param>
	''' <relation>Utilidades</relation>
	''' <returns>Nombre intervalo</returns>
	''' <remarks></remarks>
	Public Shared Function NombreIntervalo(ByVal PintNumero As Integer) As String
		NombreIntervalo = "Quincena"
		Select Case PintNumero
			Case 0
				NombreIntervalo = "Semana"
			Case 1
				NombreIntervalo = "Decada"
			Case 2
				NombreIntervalo = "Catorcena"
			Case 3
				NombreIntervalo = "Quincena"
			Case 4
				NombreIntervalo = "Mes"
		End Select
	End Function

	''' <summary>
	''' !!! Agregar accesos rápidos por usuario
	''' </summary>
	''' <param name="Frm">Formulario</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_Versiones
	'''    Cl_VariablesGlobales
	'''    OpcionesSegunEdicion
	''' </see></remarks>
	Public Shared Sub AgregarAccesosRapidosXUsuario(ByRef Frm As Object)
		Dim Opciones As FworkHgi.Cl_Versiones.OpcionesHgi()
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim i, j, n, m As Integer
		Dim opcionid As String = 0
		Dim ncontrol As String = ""
		Dim opcion As DevExpress.XtraBars.BarItem
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Opciones = Cl_Versiones.OpcionesVersion
		m = Opciones.GetLength(0)
		sql += "SELECT TblOpciones.IdOpcion AS opcionid" & vbCrLf
		sql += "FROM TblOpciones" & vbCrLf
		sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
		sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		sql += "INNER JOIN TblOpcRapXUsuario ON TblOpcRapXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		sql += "WHERE TblOpcRapXUsuario.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND TblOpcXPerfil.Activado=1 AND TblUsuariosXPerfil.Activado=1" & vbCrLf
		sql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf

		sql += "And TblOpciones.Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		sql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")"

		sql += "UNION" & vbCrLf

		sql += "SELECT TblOpciones.IdOpcion AS opcionid" & vbCrLf
		sql += "FROM TblOpcXUsuario" & vbCrLf
		sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		sql += "INNER JOIN TblOpcRapXUsuario ON TblOpcRapXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		sql += "WHERE TblOpcRapXUsuario.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND Activado=1"
		sql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf

		sql += "And TblOpciones.Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		sql += "And TblOpciones.Edicion in(" & OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")"

		dt = cmd.SelectSql(sql)
		n = dt.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				opcionid = dt.Rows(i).Item("opcionid")
				'validar que esta opcion si sea de la version
				For j = 0 To m - 1
					If opcionid = Opciones(j).idOpcion Then
						ncontrol = Opciones(j).nControl
						'Validar las páginas
						Try
							opcion = Frm.BarraMenu.Items(ncontrol)
							'Agregar controles a barra
							Frm.BarraMenu.Toolbar.ItemLinks.Add(opcion)
							opcion.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
						Catch ex As Exception
						End Try
					End If
				Next
			Next
		End If
	End Sub

	''' <summary>
	''' !!! Agregar y/o quitar accesos rápidos por usuario
	''' </summary>
	''' <param name="Frm">Formulario</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_Versiones
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub AgregarAccesosRapidosXUsuarioAlaBD(ByRef Frm As Object)
		Dim Opciones As FworkHgi.Cl_Versiones.OpcionesHgi()
		Dim cmd As New Cl_EjecutarSQL
		Dim sql As String = ""
		Dim i, j, m As Integer
		Dim opcionid As Integer = 0
		Dim ncontrol As String = ""
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Opciones = Cl_Versiones.OpcionesVersion
		m = Opciones.GetLength(0)

		'Borrar las que tiene
		sql = ""
		sql += "Delete A" & vbCrLf
		sql += "From TblOpcRapXUsuario as A" & vbCrLf
		sql += "INNER JOIN TblOpciones as B ON B.IdOpcion = A.Opcion" & vbCrLf
		sql += "WHERE A.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		sql += "And B.Edicion in(" & Cl_Versiones.OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")"
		sql += "And B.Aplicacion=" & Cl_VariablesGlobales.IdAplicativo
		Try
			cmd.EjecutarSql(sql)
		Catch ex As Exception
		End Try

		If Frm.BarraMenu.Toolbar.ItemLinks.Count > 0 Then
			For i = 0 To Frm.BarraMenu.Toolbar.ItemLinks.Count - 1
				ncontrol = Frm.BarraMenu.Toolbar.ItemLinks.Item(i).Item.Name
				'validar que esta opcion si sea de la version
				For j = 0 To m - 1
					If ncontrol = Opciones(j).nControl Then
						opcionid = Opciones(j).idOpcion
						'Validar las páginas
						Try
							sql = ""
							sql += "Insert Into TblOpcRapXUsuario (Opcion,Usuario)" & vbCrLf
							sql += "Values('" & opcionid & "','" & Cl_VariablesGlobales.Usuario.Usuario & "')"
							cmd.EjecutarSql(sql)
						Catch ex As Exception
						End Try
					End If
				Next
			Next
		End If
	End Sub

	''' <summary>
	''' Activa las operaciones en el control HgiNavegar
	''' </summary>
	''' <param name="BarraNavegacion">Barra navegación</param>
	''' <param name="control">Control</param>
	''' <returns>True si las operaciones en barra se activaron</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Function ActivarOperacionesBarra(ByRef BarraNavegacion As FworkHgi.HgiNavegar, ByVal control As String) As Boolean
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim i, n, Activado, editar, ingresar, eliminar, anular, imprimir, Gestion As Integer
		Dim ncontrol As String = ""
		sql += "SELECT TblOpcXPerfil.Activado as Activado" & vbCrLf
		sql += ",TblOpcXPerfil.Editar as Editar" & vbCrLf
		sql += ",TblOpcXPerfil.Ingresar as Ingresar" & vbCrLf
		sql += ",TblOpcXPerfil.Eliminar as Eliminar" & vbCrLf
		sql += ",TblOpcXPerfil.Anular as Anular" & vbCrLf
		sql += ",TblOpcXPerfil.Imprimir as Imprimir" & vbCrLf
		sql += ",TblOpcXPerfil.Gestion as Gestion" & vbCrLf
		sql += "FROM TblOpciones" & vbCrLf
		sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
		sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		'sql += "AND TblUsuariosXPerfil.Activado=1" & vbCrLf
		sql += "AND TblOpcXPerfil.Activado=1" & vbCrLf
		sql += "And TblOpciones.control='" & control & "'" & vbCrLf
		sql += "And TblOpciones.Aplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		sql += "UNION" & vbCrLf
		sql += "SELECT TblOpcXUsuario.Activado as Activado" & vbCrLf
		sql += ",TblOpcXUsuario.Editar as Editar" & vbCrLf
		sql += ",TblOpcXUsuario.Ingresar as Ingresar" & vbCrLf
		sql += ",TblOpcXUsuario.Eliminar as Eliminar" & vbCrLf
		sql += ",TblOpcXUsuario.Anular as Anular" & vbCrLf
		sql += ",TblOpcXUsuario.Imprimir as Imprimir" & vbCrLf
		sql += ",TblOpcXUsuario.Gestion as Gestion" & vbCrLf
		sql += "FROM TblOpcXUsuario" & vbCrLf
		sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		sql += "AND Activado=1" & vbCrLf
		sql += "And TblOpciones.control='" & control & "'"
		sql += "And TblOpciones.Aplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		dt = cmd.SelectSql(sql)
		n = dt.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				Activado = dt.Rows(i).Item("Activado")
				editar = dt.Rows(i).Item("Editar")
				ingresar = dt.Rows(i).Item("ingresar")
				eliminar = dt.Rows(i).Item("Eliminar")
				anular = dt.Rows(i).Item("Anular")
				imprimir = dt.Rows(i).Item("imprimir")
				Gestion = dt.Rows(i).Item("Gestion")

				'Validar los Botones
				Try
					'Editar
					If editar = -1 Then
						BarraNavegacion.CmdEditar.Enabled = True
						BarraNavegacion.OpcEditar = 1
					Else
						BarraNavegacion.CmdEditar.Enabled = False
						BarraNavegacion.OpcEditar = 0
					End If

					'Ingresar
					If ingresar = -1 Then
						BarraNavegacion.CmdNuevo.Enabled = True
						BarraNavegacion.OpcNuevo = 1
					Else
						BarraNavegacion.CmdNuevo.Enabled = False
						BarraNavegacion.OpcNuevo = 0
					End If

					'Eliminar
					If eliminar = -1 Then
						BarraNavegacion.CmdEliminar.Enabled = True
						BarraNavegacion.OpcEliminar = 1
					Else
						BarraNavegacion.CmdEliminar.Enabled = False
						BarraNavegacion.OpcEliminar = 0
					End If

					'Imprimir
					If imprimir = -1 Then
						BarraNavegacion.CmdImprimir.Enabled = True
						BarraNavegacion.OpcImprimir = 1
					Else
						BarraNavegacion.CmdImprimir.Enabled = False
						BarraNavegacion.OpcImprimir = 0
					End If

					ActivarOperacionesBarra = True
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next
		Else
			'FuncionesForms.MensajeAdvertencia("Opcion Restringida")
			ActivarOperacionesBarra = False
			If Cl_VariablesGlobales.IdAplicativo = 6 Then
				ActivarOperacionesBarra = True

			End If
		End If
		'    BarraNavegacion.Lector.MoveLast()
	End Function

	''' <summary>
	''' !!! Referencias: ActivarMenuPpal(que no es usado). Agregar supertooltip a las opciones de cada menú
	''' </summary>
	''' <param name="detalle">Detalle</param>
	''' <relation>Utilidades</relation>
	''' <returns>SuperToolTip</returns>
	''' <remarks></remarks>
	Public Shared Function GetHgiSuperToolTip(ByVal detalle As String, Optional ByVal titulo As String = Nothing) As HgiSuperToolTip
		Dim stip As New HgiSuperToolTip
		stip.Titulo.Text = titulo
		stip.Detalle.Text = detalle
		Return stip
	End Function

	''' <summary>
	''' Activa opciones según formulario
	''' </summary>
	''' <param name="Pcontroles">Controles</param>
	''' <param name="Popcionid">Opción Id</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub ActivarOpcionesxForm(ByRef Pcontroles() As ControlesHgi, ByVal Popcionid As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
		Dim dt As DataTable
		Dim Strsql As String = ""
		Dim i, j, n, Editar, Consultar, ingresar, eliminar, anular, imprimir, Gestion As Integer
		Strsql = SqlOpciones(Popcionid, obj_variables_globales)
		dt = cmd.SelectSql(Strsql, obj_variables_globales)
		n = dt.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				Consultar = dt.Rows(i).Item("Consultar")
				Editar = dt.Rows(i).Item("Editar")
				ingresar = dt.Rows(i).Item("ingresar")
				eliminar = dt.Rows(i).Item("Eliminar")
				anular = dt.Rows(i).Item("Anular")
				imprimir = dt.Rows(i).Item("imprimir")
				Gestion = dt.Rows(i).Item("Gestion")


				For j = 0 To Pcontroles.Length - 1
					Pcontroles(j).pcontrol.Enabled = False
					Try
						'Try
						'    Pcontroles(j).pcontrol.Enabled = False
						'Catch ex As Exception

						'End Try
						'Consultar
						If Consultar = -1 Then

							If Pcontroles(j).popcion = AccionFrm.Consultar Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Editar
						If Editar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Editar Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Ingresar
						If ingresar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Nuevo Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Eliminar

						If eliminar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Eliminar Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Anular
						If anular = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Anular Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Imprimir
						If imprimir = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Imprimir Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If


						'Gestion
						If Gestion = -1 Then
							Pcontroles(j).pcontrol.Enabled = True
							If Pcontroles(j).popcion = AccionFrm.Gestion Then
								Try
									Pcontroles(j).pcontrol.Enabled = True

									If Pcontroles(j).pOculta = False Then
										Pcontroles(j).pcontrol.Visible = True
									End If

								Catch ex As Exception

								End Try
							End If
						End If

						Try
							Pcontroles(j).pcontrol.Tag = Pcontroles(j).pcontrol.Enabled
						Catch ex As Exception

						End Try


					Catch ex As Exception
						'Cl_Funciones.DesplegarError(ex)
						Throw New ApplicationException(ex.Message, ex.InnerException)
					End Try
				Next
			Next
		End If
	End Sub

	''' <summary>
	''' Activa opciones por campo
	''' </summary>
	''' <param name="Pcontrol">Control</param>
	''' <param name="PCampo">Campo</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub ActivarOpcionesxCampo(ByRef Pcontrol As Object, ByVal PCampo As String)
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim Strsql As String = ""
		Dim i, n, Editar, Consultar, ingresar, eliminar, anular, imprimir, Gestion As Integer
		Dim PhgiText1 As New HgiText
		Dim PhgiGrid1 As New HgiGrid


		Strsql = SqlOpciones(PCampo)

		dt = cmd.SelectSql(Strsql)
		n = dt.Rows.Count

		If n >= 0 Then
			For i = 0 To n - 1
				Consultar = dt.Rows(i).Item("Consultar")
				Editar = dt.Rows(i).Item("Editar")
				ingresar = dt.Rows(i).Item("ingresar")
				eliminar = dt.Rows(i).Item("Eliminar")
				anular = dt.Rows(i).Item("Anular")
				imprimir = dt.Rows(i).Item("imprimir")
				Gestion = dt.Rows(i).Item("Gestion")


				Try
					'Pcontroles(j).pcontrol.Visible = False
					'Pcontroles(j).pcontrol.Enabled = False




					If TypeOf Pcontrol Is HgiText Then
						'PhgiText = Pcontrol
						'PhgiText1.P_Muestra = False
						Pcontrol.P_Muestra = False

						Pcontrol.Properties.PasswordChar = "?"

						Pcontrol.Enabled = False
					ElseIf TypeOf Pcontrol Is HgiGrid Then

						Pcontrol.Visible = False
						Pcontrol.SoloLectura = True
					ElseIf TypeOf Pcontrol Is HgiComboTabla Then
						Pcontrol.Visible = False
						Pcontrol.Enabled = False



					Else
						Pcontrol.Visible = False
						Pcontrol.Enabled = False

					End If





					'Consultar
					If Consultar = -1 Then
						Try
							If TypeOf Pcontrol Is HgiText Then
								Pcontrol.Properties.PasswordChar = ""
								Pcontrol.P_Muestra = True
							ElseIf TypeOf Pcontrol Is HgiGrid Then
								Pcontrol.Visible = True
							ElseIf TypeOf Pcontrol Is HgiComboTabla Then
								Pcontrol.Visible = True
							Else
								Pcontrol.Visible = True




							End If

						Catch ex As Exception
						End Try
					End If

					'Editar
					If Editar = -1 Then

						Try
							If TypeOf Pcontrol Is HgiText Then
								Pcontrol.Enabled = True
							ElseIf TypeOf Pcontrol Is HgiGrid Then

								Pcontrol.SoloLectura = False
							ElseIf TypeOf Pcontrol Is HgiComboTabla Then
								Pcontrol.Enabled = True
							Else
								Pcontrol.Enabled = True

							End If
						Catch ex As Exception

						End Try

					End If

					'Gestion
					If Gestion = -1 Then

						Try
							If TypeOf Pcontrol Is HgiText Then
								Pcontrol.Properties.PasswordChar = ""
								Pcontrol.Enabled = True
								Pcontrol.P_Muestra = True
							ElseIf TypeOf Pcontrol Is HgiGrid Then
								Pcontrol.SoloLectura = False
								Pcontrol.Visible = True
							ElseIf TypeOf Pcontrol Is HgiComboTabla Then
								Pcontrol.Enabled = True
								Pcontrol.Visible = True
							Else

								Pcontrol.Enabled = True
								Pcontrol.Visible = True
							End If

						Catch ex As Exception

						End Try
					End If

					Try
						'Pcontroles(j).pcontrol.Tag = Pcontroles(j).pcontrol.Enabled
					Catch ex As Exception

					End Try

				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next
		End If
	End Sub

	''' <summary>
	''' ??? Sql opciones
	''' </summary>
	''' <param name="POpcionId">Opción Id</param>
	''' <relation>Utilidades</relation>
	''' <returns>Sentencia Sql</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function SqlOpciones(ByVal POpcionId As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String

		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		StrSql = "SELECT TblOpcXPerfil.Activado as Consultar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Editar as Editar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Ingresar as Ingresar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Eliminar as Eliminar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Anular as Anular" & vbCrLf
		StrSql += ",TblOpcXPerfil.Imprimir as Imprimir" & vbCrLf
		StrSql += ",TblOpcXPerfil.Gestion as Gestion" & vbCrLf
		StrSql += "FROM TblOpciones" & vbCrLf
		StrSql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
		StrSql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		StrSql += "WHERE TblUsuariosXPerfil.Usuario='" & Usuario & "'" & vbCrLf
		StrSql += "AND TblUsuariosXPerfil.Activado=1" & vbCrLf
		StrSql += "And TblOpciones.IdOpcion='" & POpcionId & "'" & vbCrLf
		StrSql += "UNION" & vbCrLf
		StrSql += "SELECT TblOpcXUsuario.Activado as Consultar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Editar as Editar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Ingresar as Ingresar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Eliminar as Eliminar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Anular as Anular" & vbCrLf
		StrSql += ",TblOpcXUsuario.Imprimir as Imprimir" & vbCrLf
		StrSql += ",TblOpcXUsuario.Gestion as Gestion" & vbCrLf
		StrSql += "FROM TblOpcXUsuario" & vbCrLf
		StrSql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		StrSql += "WHERE Usuario='" & Usuario & "'" & vbCrLf
		''StrSql += "AND Activado=1" & vbCrLf
		StrSql += "And TblOpciones.IdOpcion='" & POpcionId & "'"

		Return StrSql

	End Function

	''' <summary>
	''' !!! Activa opciones por transacción
	''' </summary>
	''' <param name="Pcontroles">Controles</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PEstadoDoc">parametro opcional Estado del documento 0=General,2=Anulado,3=Traslado,4=Recibir</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub ActivarOpcionesxTransaccion(ByRef Pcontroles() As ControlesHgi, ByVal PTransaccion As String, Optional ByVal PEstadoDoc As Integer = -1, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim dt As DataTable
		Dim sql As String = ""
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		Dim i, j, n, Editar, Consultar, ingresar, eliminar, anular, imprimir, Gestion As Integer
		sql += "SELECT TblOpcExtrasXPerfil.Activado as Consultar" & vbCrLf
		sql += ",TblOpcExtrasXPerfil.Editar as Editar" & vbCrLf
		sql += ",TblOpcExtrasXPerfil.Ingresar as Ingresar" & vbCrLf
		sql += ",TblOpcExtrasXPerfil.Eliminar as Eliminar" & vbCrLf
		sql += ",TblOpcExtrasXPerfil.Anular as Anular" & vbCrLf
		sql += ",TblOpcExtrasXPerfil.Imprimir as Imprimir" & vbCrLf
		sql += ",TblOpcExtrasXPerfil.Gestion as Gestion" & vbCrLf


		sql += "FROM TblOpcExtrasXPerfil" & vbCrLf
		sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcExtrasXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		sql += "WHERE TblOpcExtrasXPerfil.IntEmpresa=" & EmpresaActual & vbCrLf
		sql += "And TblUsuariosXPerfil.Usuario='" & Usuario & "'" & vbCrLf
		sql += "And TblOpcExtrasXPerfil.IntTipo=1" & vbCrLf

		'sql += "AND TblUsuariosXPerfil.Activado=1" & vbCrLf
		sql += "And TblOpcExtrasXPerfil.StrValor='" & PTransaccion & "'" & vbCrLf
		If PEstadoDoc <> -1 Then
			sql += "And TblOpcExtrasXPerfil.IntEstadoDoc=" & PEstadoDoc & vbCrLf
		End If
		sql += "UNION" & vbCrLf
		sql += "SELECT TblOpcExtrasXUsuario.Activado as Consultar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Editar as Editar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Ingresar as Ingresar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Eliminar as Eliminar" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Anular as Anular" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Imprimir as Imprimir" & vbCrLf
		sql += ",TblOpcExtrasXUsuario.Gestion as Gestion" & vbCrLf
		sql += "FROM TblOpcExtrasXUsuario" & vbCrLf
		'sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		sql += "WHERE TblOpcExtrasXUsuario.IntEmpresa=" & EmpresaActual & vbCrLf
		sql += "And Usuario='" & Usuario & "'" & vbCrLf
		sql += "And TblOpcExtrasXUsuario.IntTipo=1" & vbCrLf
		'sql += "AND TblOpcExtrasXUsuario.Activado=1" & vbCrLf
		sql += "And TblOpcExtrasXUsuario.StrValor='" & PTransaccion & "'" & vbCrLf
		'sql += "And TblOpciones.IdOpcion='" & opcionid & "'"
		If PEstadoDoc <> -1 Then
			sql += "And TblOpcExtrasXUsuario.IntEstadoDoc=" & PEstadoDoc & vbCrLf
		End If
		dt = cmd.SelectSql(sql, obj_variables_globales)

		If PEstadoDoc <> -1 And dt.Rows.Count = 0 Then
			Dim row As DataRow = dt.NewRow()
			row("Consultar") = False
			row("Editar") = False
			row("ingresar") = False
			row("Eliminar") = False
			row("Anular") = False
			row("imprimir") = False
			row("Gestion") = False
			dt.Rows.Add(row)


		End If

		n = dt.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				Consultar = dt.Rows(i).Item("Consultar")
				Editar = dt.Rows(i).Item("Editar")
				ingresar = dt.Rows(i).Item("ingresar")
				eliminar = dt.Rows(i).Item("Eliminar")
				anular = dt.Rows(i).Item("Anular")
				imprimir = dt.Rows(i).Item("imprimir")
				Gestion = dt.Rows(i).Item("Gestion")


				For j = 0 To Pcontroles.Length - 1
					Try
						Try
							Pcontroles(j).pcontrol.Enabled = False
						Catch ex As Exception

						End Try
						'Consultar
						If Consultar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Consultar Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Editar
						If Editar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Editar Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Ingresar
						If ingresar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Nuevo Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Eliminar
						If eliminar = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Eliminar Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Anular
						If anular = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Anular Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Imprimir
						If imprimir = -1 Then
							If Pcontroles(j).popcion = AccionFrm.Imprimir Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
								Catch ex As Exception

								End Try

							End If
						End If

						'Gestion
						If Gestion = -1 Then

							If Pcontroles(j).popcion = AccionFrm.Gestion Then
								Try
									Pcontroles(j).pcontrol.Enabled = True
									If Pcontroles(j).pOculta = False Then
										Pcontroles(j).pcontrol.Visible = True
									End If

								Catch ex As Exception

								End Try
							End If
						End If

						Try
							Pcontroles(j).pcontrol.Tag = Pcontroles(j).pcontrol.Enabled
						Catch ex As Exception

						End Try


					Catch ex As Exception
						Cl_Funciones.DesplegarError(ex)
					End Try
				Next
			Next
		End If
	End Sub

	''' <summary>
	''' Obtiene las opciones por formulario
	''' </summary>
	''' <param name="Popcionid">Opción Id</param>
	''' <relation>Utilidades</relation>
	''' <returns>DataTable</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function OpcionesxForm(ByVal POpcionId As String) As DataTable
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable = Nothing
		Dim sql As String = ""



		'sql += "SELECT TblOpcXPerfil.Editar as Editar," & vbCrLf
		'sql += "TblOpcXPerfil.Ingresar as Ingresar," & vbCrLf
		'sql += "TblOpcXPerfil.Eliminar as Eliminar," & vbCrLf
		'sql += "TblOpcXPerfil.Anular as Anular," & vbCrLf
		'sql += "TblOpcXPerfil.Imprimir as Imprimir" & vbCrLf
		'sql += "TblOpcXPerfil.Gestion as Gestionar," & vbCrLf

		'sql += "FROM TblOpciones" & vbCrLf
		'sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
		'sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		'sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		'sql += "AND TblUsuariosXPerfil.Activado=1" & vbCrLf
		'sql += "And TblOpciones.IdOpcion='" & POpcionId & "'" & vbCrLf
		'sql += "UNION" & vbCrLf
		'sql += "SELECT TblOpcXUsuario.Editar as Editar," & vbCrLf
		'sql += "TblOpcXUsuario.Ingresar as Ingresar," & vbCrLf
		'sql += "TblOpcXUsuario.Eliminar as Eliminar," & vbCrLf
		'sql += "TblOpcXUsuario.Anular as Anular," & vbCrLf
		'sql += "TblOpcXUsuario.Imprimir as Imprimir," & vbCrLf
		'sql += "TblOpcXUsuario.Gestion as Gestionar" & vbCrLf
		'sql += "FROM TblOpcXUsuario" & vbCrLf
		'sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		'sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		'sql += "AND Activado=1" & vbCrLf
		'sql += "And TblOpciones.IdOpcion='" & POpcionId & "'"

		sql = SqlOpciones(POpcionId)
		Try
			dt = cmd.SelectSql(sql)
			Return dt
		Catch ex As Exception
			Return dt
		End Try

	End Function

	''' <summary>
	''' !!! Referencias: OpcionesdeInicio(que no es usado). Verifica si hay actualización del sistema
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>True si hay actualización</returns>
	''' <remarks><see>
	'''    Cl_Funciones
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Function VerificarActualizacion() As Boolean
		Dim narchivo As String
		Dim ractualizacion As String
		Dim VActualiza As String
		Dim Retorna As Boolean = False
		Dim i As Integer = 0
		Dim nversionAr As String
		Dim nversionAp As String
		Dim Nom_Proceso_actualizacion As String = "\Actualizando.txt"
		'Dim Proceso_actualizacion As Boolean = False 
		Try

			'Cl_FuncionesForms.MensajeError(String.Format("Ingreso - Ruta {0}",My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion))

			'Se debe leer archivo validando si esta en un proceso de actualizacion
			If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion, False) = False Then

				VActualiza = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 4)

				'MessageBox.Show(VActualiza)
				If UCase(VActualiza) = "SI" Then

					narchivo = "\HgiVersion.ini"
					narchivo = "\" & My.Application.Info.AssemblyName & ".Exe"
					ractualizacion = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 5)

					ractualizacion += narchivo
					Dim Archivo As FileVersionInfo = FileVersionInfo.GetVersionInfo(ractualizacion)

					'nversionAr = Cl_VariablesGlobales.AnoVersion & "." & Archivo.FileVersion
					nversionAr = Archivo.FileVersion
					nversionAp = Cl_Funciones.VersionApl(My.Application.Info, 1)

					'MessageBox.Show(nversionAr & vbCrLf & nversionAp)

					If Not nversionAr = nversionAp Then


						Dim mensaje As String = String.Format("En el momento se esta ejecutando el proceso de actualizacion a la version {0} - Fecha de Inicio de proceso {1}", nversionAr, System.DateTime.Today.ToString("yyyy-MM-dd"))

						'se crea archivo para indicar que se esta actualizando
						File.WriteAllText(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion, mensaje)

						Dim ArchivoAc As String
						Dim ArchivoAcN As String
						ArchivoAc = My.Application.Info.DirectoryPath

						'Archivo = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.ArchivoDeRegistro, 5)
						ArchivoAcN = ArchivoAc
						ArchivoAc += "\HgiActualizacion.exe"
						ArchivoAcN += "\HgiActualizacionN.exe"
						Cl_Funciones.CopiarArchivo(ArchivoAc, ArchivoAcN, True)

						If Cl_FuncionesArchivos.ValidarArchivo(ArchivoAcN, False) Then
							Cl_FuncionesArchivos.AbrirArchivo(ArchivoAcN)
							'End
						Else
							Cl_FuncionesForms.MensajeError("El archivo de actualización HgiActualizacion.exe no existe")
							'End
						End If

						Retorna = True

					End If

				End If

			Else

				Dim fecha_archivo As DateTime = File.GetCreationTime(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)

				'Se valida si el archivo lleva mas de 4 minutos lo elimina y lo envia al proceso de validar si hay una actualizacion
				If DateDiff(DateInterval.Minute, fecha_archivo, DateTime.Now) >= 5 Then
					Cl_FuncionesArchivos.EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)
					VerificarActualizacion()
				Else
					'Se puede poner que ejecute el proceso de actualizacion para que el usuario sepa que en el momento se esta actualizando el sistema
					Cl_FuncionesArchivos.AbrirArchivo(My.Application.Info.DirectoryPath & "\HgiAlertaActualizacion.exe")
					Retorna = True
					Return Retorna
				End If


			End If

			Try
				Cl_VariablesGlobales.NroEstacion = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 2)
			Catch ex As Exception
				Cl_VariablesGlobales.NroEstacion = "0"
			End Try
			If Cl_VariablesGlobales.NroEstacion = "0" Then
				Try
					Cl_VariablesGlobales.NroEstacion = InputBox("Numero de Estacion")
					'se valida que el numero de estacion no este en blanco
					If Cl_VariablesGlobales.NroEstacion = "" Then
						Cl_FuncionesForms.MensajeInforma("No se ingreso el número de la estación de trabajo")
						Return True
					End If
				Catch ex As Exception

				End Try

			End If

		Catch ex As Exception
			Return Retorna
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Retorna

	End Function

	''' <summary>
	''' !!! Asigna nombre al archivo ejecutable
	''' </summary>
	''' <param name="Aplicaion">Aplicación</param>
	''' <relation>Utilidades</relation>
	''' <returns>Nombre ejecutable aplicación</returns>
	''' <remarks></remarks>
	Public Shared Function NombreExeAaplicacion(ByVal Aplicaion As String) As String
		Dim nejecutable As String = ""
		Select Case Aplicaion
			Case "Hgi Administrativo"
				nejecutable = "HgiAdministrativo.exe"

			Case "Hgi Nomina"
				nejecutable = "HgiAdministrativo.exe"

			Case "Hgi Contable"
				nejecutable = "HgiAdministrativo.exe"

			Case "Hgi Mantenimiento"
				nejecutable = "HgiAdministrativo.exe"

			Case "Hgi Ganadero"
				nejecutable = "HgiAdministrativo.exe"
		End Select
		Return nejecutable
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="file1"></param>
	''' <param name="file2"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function CompararArchivos(ByVal file1 As String, ByVal file2 As String) As Boolean
		Dim file1byte As Integer
		Dim file2byte As Integer
		Dim fs1 As FileStream
		Dim fs2 As FileStream

		' Determine if the same file was referenced two times.
		'If (file1 = file2) Then
		'    ' Return 0 to indicate that the files are the same.
		'    Return True
		'End If

		' Open the two files.
		fs2 = New FileStream(file2, FileMode.Open)
		file2byte = fs2.ReadByte()
		file2byte = fs2.ReadByte()
		file2byte = fs2.ReadByte()
		file2byte = fs2.ReadByte()
		file2byte = fs2.ReadByte()

		fs1 = New FileStream(file1, FileMode.Open)


		' Check the file sizes. If they are not the same, the files
		' are not equal.
		If (fs1.Length <> fs2.Length) Then
			' Close the file
			fs1.Close()
			fs2.Close()

			' Return a non-zero value to indicate that the files are different.
			Return False
		End If

		' Read and compare a byte from each file until either a
		' non-matching set of bytes is found or until the end of
		' file1 is reached.
		Do
			' Read one byte from each file.
			file1byte = fs1.ReadByte()
			file2byte = fs2.ReadByte()
		Loop While ((file1byte = file2byte) And (file1byte <> -1))

		' Close the files.
		fs1.Close()
		fs2.Close()

		' Return the success of the comparison. "file1byte" is
		' equal to "file2byte" at this point only if the files are 
		' the same.
		Return ((file1byte - file2byte) = 0)
	End Function

	''' <summary>
	''' Crea un trigger para auditoría
	''' </summary>
	''' <param name="Tabla">Tabla</param>
	''' <param name="Ntrigger">Trigger</param>
	''' <relation>Datos</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub CrearTrigerAuditoria(ByVal Tabla As String, ByVal Ntrigger As String)
		Dim Sql As String = ""
		Dim cmd As New Cl_EjecutarSQL(1)


		Sql = "Drop TRIGGER " & Ntrigger
		cmd.EjecutarSql(Sql)


		Sql = "CREATE TRIGGER" & vbCrLf
		Sql += Ntrigger & vbCrLf
		Sql += "on " & Tabla & vbCrLf
		Sql += "WITH ENCRYPTION" & vbCrLf
		Sql += "FOR INSERT, UPDATE, DELETE" & vbCrLf
		Sql += "AS" & vbCrLf
		Sql += "declare @bit int ," & vbCrLf
		Sql += "@field Int ," & vbCrLf
		Sql += "@maxfield Int ," & vbCrLf
		Sql += "@char int ," & vbCrLf
		Sql += "@fieldname varchar(128) ," & vbCrLf
		Sql += "@TableName varchar(128) ," & vbCrLf
		Sql += "@PKCols varchar(8000) ," & vbCrLf
		Sql += "@sql varchar(8000), " & vbCrLf
		Sql += "@UpdateDate varchar(21) ," & vbCrLf
		Sql += "@UserName varchar(128) ," & vbCrLf
		Sql += "@Type varchar(20) ," & vbCrLf
		Sql += "@PKFieldSelect varchar(1000)," & vbCrLf
		Sql += "@PKValueSelect varchar(1000)," & vbCrLf
		Sql += "@App varchar(1000)," & vbCrLf
		Sql += "@Maq varchar(1000)" & vbCrLf

		Sql += "select @TableName ='" & Tabla & "'" & vbCrLf
		Sql += "select @App = LEFT(APP_NAME(),8)" & vbCrLf
		Sql += "select @UserName = APP_NAME()" & vbCrLf
		Sql += "select @Maq = host_name()" & vbCrLf & vbCrLf

		'Verificar si lo esta ejecutando nuestras aplicaciones
		Sql += "--IF @App='Database' OR @App='HgiAdmin' OR @App='HgiConta' OR @App='HgiNomin'  OR @App='HgiPospv' OR @App='HgiMante' OR @App='HgiGanad' OR @App='HgiSinCo'" & vbCrLf
		Sql += "--BEGIN" & vbCrLf

		Sql += "-- Date and user" & vbCrLf
		Sql += "select @UserName = SUBSTRING(@UserName,10,LEN(@UserName)) ," & vbCrLf
		Sql += "@UpdateDate = convert(varchar(8), getdate(), 112) + ' ' + convert(varchar(12), getdate(), 114)" & vbCrLf & vbCrLf

		Sql += "-- Acción" & vbCrLf
		Sql += "if exists (select * from inserted)" & vbCrLf
		Sql += "if exists (select * from deleted)" & vbCrLf
		Sql += "select @Type = 'U'" & vbCrLf
		Sql += "else" & vbCrLf
		Sql += "select @Type = 'I'" & vbCrLf
		Sql += "else" & vbCrLf
		Sql += "select @Type = 'D'" & vbCrLf

		Sql += "-- get list of columns" & vbCrLf
		Sql += "select * into #ins from inserted" & vbCrLf
		Sql += "select * into #del from deleted" & vbCrLf & vbCrLf

		Sql += "-- Get primary key columns for full outer join" & vbCrLf
		Sql += "select @PKCols = coalesce(@PKCols + ' and', ' on') + ' i.' + c.COLUMN_NAME + ' = d.' + c.COLUMN_NAME" & vbCrLf
		Sql += "from INFORMATION_SCHEMA.TABLE_CONSTRAINTS pk ," & vbCrLf
		Sql += "INFORMATION_SCHEMA.KEY_COLUMN_USAGE c" & vbCrLf
		Sql += "where pk.TABLE_NAME = @TableName" & vbCrLf
		Sql += "and CONSTRAINT_TYPE = 'PRIMARY KEY'" & vbCrLf
		Sql += "and c.TABLE_NAME = pk.TABLE_NAME" & vbCrLf
		Sql += "and c.CONSTRAINT_NAME = pk.CONSTRAINT_NAME" & vbCrLf
		Sql += "Order by ORDINAL_POSITION" & vbCrLf & vbCrLf


		Sql += "-- Get primary key fields select for insert" & vbCrLf
		Sql += "select @PKFieldSelect = coalesce(@PKValueSelect+'+ ''-'' + ','') + '''' + COLUMN_NAME + '''' " & vbCrLf
		Sql += "from INFORMATION_SCHEMA.TABLE_CONSTRAINTS pk ," & vbCrLf
		Sql += "INFORMATION_SCHEMA.KEY_COLUMN_USAGE c" & vbCrLf
		Sql += "where pk.TABLE_NAME = @TableName" & vbCrLf
		Sql += "and CONSTRAINT_TYPE = 'PRIMARY KEY'" & vbCrLf
		Sql += "and c.TABLE_NAME = pk.TABLE_NAME" & vbCrLf
		Sql += "and c.CONSTRAINT_NAME = pk.CONSTRAINT_NAME" & vbCrLf
		Sql += "Order by ORDINAL_POSITION" & vbCrLf & vbCrLf

		Sql += "select @PKValueSelect = coalesce(@PKValueSelect+'+ ''-'' + ','') + 'convert(varchar(100), coalesce(i.' + COLUMN_NAME + ',d.' + COLUMN_NAME + '))'" & vbCrLf
		Sql += "from INFORMATION_SCHEMA.TABLE_CONSTRAINTS pk ,    " & vbCrLf
		Sql += "INFORMATION_SCHEMA.KEY_COLUMN_USAGE c" & vbCrLf
		Sql += "where pk.TABLE_NAME = @TableName" & vbCrLf
		Sql += "and CONSTRAINT_TYPE = 'PRIMARY KEY'" & vbCrLf
		Sql += "and c.TABLE_NAME = pk.TABLE_NAME" & vbCrLf
		Sql += "and c.CONSTRAINT_NAME = pk.CONSTRAINT_NAME " & vbCrLf
		Sql += "Order by ORDINAL_POSITION" & vbCrLf & vbCrLf


		Sql += "if @PKCols is null" & vbCrLf
		Sql += "begin" & vbCrLf
		Sql += "raiserror('no PK on table %s', 16, -1, @TableName)" & vbCrLf
		Sql += "Return" & vbCrLf
		Sql += "End" & vbCrLf & vbCrLf

		Sql += "IF @Type = 'U'" & vbCrLf
		Sql += "BEGIN" & vbCrLf

		Sql += "select @field = 0, @maxfield = max(ORDINAL_POSITION) from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = @TableName" & vbCrLf
		Sql += "while @field < @maxfield" & vbCrLf
		Sql += "begin" & vbCrLf
		Sql += "select @field = min(ORDINAL_POSITION) from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = @TableName and ORDINAL_POSITION > @field" & vbCrLf
		Sql += "select @bit = (@field - 1 )% 8 + 1" & vbCrLf
		Sql += "select @bit = power(2,@bit - 1)" & vbCrLf
		Sql += "select @char = ((@field - 1) / 8) + 1" & vbCrLf
		Sql += "if substring(COLUMNS_UPDATED(),@char, 1) & @bit > 0 or @Type in ('I','D')" & vbCrLf
		Sql += "begin" & vbCrLf & vbCrLf
		Sql += "select @fieldname = COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = @TableName and ORDINAL_POSITION = @field" & vbCrLf
		Sql += "SET @Type= 'Actualización'" & vbCrLf
		'Sql += "select @sql = 'insert SysAudit (Tipo, Tabla, CampoClave, ValorClave, Campo, VrAnt, VrNuevo, Fecha, Usuario,Aplicacion,Maquina)'" & vbCrLf
		Sql += "select @sql = 'insert " & Cl_VariablesGlobales.BaseDatosAU & " (Tipo, Tabla, CampoClave, ValorClave, Campo, VrAnt, VrNuevo, Fecha, Usuario,Aplicacion,Maquina)'" & vbCrLf
		Sql += "select @sql = @sql + ' select ''' + @Type + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @TableName + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',' + @PKFieldSelect" & vbCrLf
		Sql += "select @sql = @sql + ',' + @PKValueSelect" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @fieldname + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',convert(varchar(4000),d.' + @fieldname + ')'" & vbCrLf
		Sql += "select @sql = @sql + ',convert(varchar(4000),i.' + @fieldname + ')'" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @UpdateDate + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @UserName + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @App + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @Maq + ''''" & vbCrLf
		Sql += "select @sql = @sql + ' from #ins i full outer join #del d'" & vbCrLf
		Sql += "select @sql = @sql + @PKCols" & vbCrLf
		Sql += "select @sql = @sql + ' where i.' + @fieldname + ' <> d.' + @fieldname " & vbCrLf
		Sql += "select @sql = @sql + ' or (i.' + @fieldname + ' is null and  d.' + @fieldname + ' is not null)' " & vbCrLf
		Sql += "select @sql = @sql + ' or (i.' + @fieldname + ' is not null and  d.' + @fieldname + ' is null)' " & vbCrLf
		Sql += "exec (@sql)" & vbCrLf
		Sql += "End" & vbCrLf
		Sql += "End" & vbCrLf
		Sql += "End" & vbCrLf & vbCrLf


		Sql += "ELSE" & vbCrLf
		Sql += "BEGIN" & vbCrLf
		Sql += "IF substring(COLUMNS_UPDATED(),@char, 1) & @bit > 0 or @Type in ('I','D')"
		Sql += "BEGIN" & vbCrLf
		Sql += "select @fieldname = COLUMN_NAME" & vbCrLf
		Sql += "from INFORMATION_SCHEMA.COLUMNS" & vbCrLf
		Sql += "where TABLE_NAME = @TableName AND ORDINAL_POSITION = 1" & vbCrLf & vbCrLf

		Sql += "SET @Type=(CASE @Type" & vbCrLf
		Sql += "WHEN 'I' THEN 'Ingreso'" & vbCrLf
		Sql += "WHEN 'D' THEN 'Eliminación'" & vbCrLf
		Sql += "END)" & vbCrLf

		Sql += "--Costruir SQl para ingresar datos" & vbCrLf
		'Sql += "select @sql = 'insert SysAudit (Tipo, Tabla, CampoClave, ValorClave, Campo, VrAnt, VrNuevo, Fecha,Usuario,Aplicacion,Maquina)'" & vbCrLf
		Sql += "select @sql = 'insert " & Cl_VariablesGlobales.BaseDatosAU & " (Tipo, Tabla, CampoClave, ValorClave, Campo, VrAnt, VrNuevo, Fecha,Usuario,Aplicacion,Maquina)'" & vbCrLf
		Sql += "select @sql = @sql + ' select ''' + @Type + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @TableName + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',' + @PKFieldSelect" & vbCrLf
		Sql += "select @sql = @sql + ',' + @PKValueSelect" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @fieldname + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',convert(varchar(4000),d.' + @fieldname + ')'" & vbCrLf
		Sql += "select @sql = @sql + ',convert(varchar(4000),i.' + @fieldname + ')'" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @UpdateDate + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @UserName + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @App + ''''" & vbCrLf
		Sql += "select @sql = @sql + ',''' + @Maq + ''''" & vbCrLf
		Sql += "select @sql = @sql + ' from #ins i full outer join #del d'" & vbCrLf
		Sql += "select @sql = @sql + @PKCols" & vbCrLf
		Sql += "select @sql = @sql + ' where i.' + @fieldname + ' <> d.' + @fieldname " & vbCrLf
		Sql += "select @sql = @sql + ' or (i.' + @fieldname + ' is null and  d.' + @fieldname + ' is not null)' " & vbCrLf
		Sql += "select @sql = @sql + ' or (i.' + @fieldname + ' is not null and  d.' + @fieldname + ' is null)' " & vbCrLf
		Sql += "exec (@sql)" & vbCrLf
		Sql += "End" & vbCrLf
		Sql += "End" & vbCrLf

		Sql += "--End" & vbCrLf & vbCrLf
		Sql += "--ELSE" & vbCrLf
		Sql += "--BEGIN" & vbCrLf
		Sql += "--Devolver la operación" & vbCrLf
		Sql += "--ROLLBACK" & vbCrLf
		Sql += "--End"

		cmd.EjecutarSql(Sql)

	End Sub


	''' <summary>
	''' Nombre del aplicativo para la auditoria sql
	''' </summary>
	''' <param name="IdAplicaion">Id aplicación: 1 HgiAdmin, 2 HgiConta, 3 HgiNomin, 4 HgiPospv, 6 HgiMante, 7 HgiGanad</param>
	''' <relation>Utilidades</relation>
	''' <returns>Nombre aplicativo</returns>
	''' <remarks></remarks>
	Public Shared Function NombreAplicacionSQL(ByVal IdAplicaion As Integer) As String
		'Ojo debe ser de 7 caracteres
		Dim naplicatcion As String = ""
		Select Case IdAplicaion
			Case 1
				naplicatcion = "HgiAdmin"
			Case 2
				naplicatcion = "HgiConta"
			Case 3
				naplicatcion = "HgiNomin"
			Case 4
				naplicatcion = "HgiPospv"
			Case 6
				naplicatcion = "HgiMante"
			Case 7
				naplicatcion = "HgiGanad"

			Case Else
				naplicatcion = "HgiSinCo"
		End Select
		Return naplicatcion
	End Function

	''' <summary>
	''' Tablas para realizar auditoria según opción.
	''' </summary>
	''' <param name="Idopcion">Opción</param>
	''' <relation>Negocio</relation>
	''' <returns>Array nombres tablas</returns>
	''' <remarks></remarks>
	Public Shared Function TablasSegunOpcion(ByVal Idopcion As String) As String()
		Dim arraytablas(0) As String
		Select Case Idopcion
			Case "0"
				arraytablas(0) = "TblOpciones"
			Case "1", "101", "1011", "1012", "1013", "1014", "1015", "102", "1021", "1022", "1023", "10231", "103", "105", "1051", "1052", "1053", "106", "1061", "1062", "1063", "1065", "1069", "107", "1070", "1071", "1072", "1074", "108", "1081", "1082"

			Case "10111"
				arraytablas(0) = "TblLineas"
			Case "101111"
				arraytablas(0) = "TblCaracteristicas"
			Case "101112"
				arraytablas(0) = "TblListaChequeo"
			Case "101113"
				arraytablas(0) = "TblEstacionesPos"
			Case "101114"
				arraytablas(0) = "TblEstablecimientos"
			Case "10112"
				arraytablas(0) = "TblGrupos"
			Case "10113"
				arraytablas(0) = "TblClases"
			Case "10114"
				arraytablas(0) = "TblTipos"
			Case "10115", "10214"
				arraytablas(0) = "TblProductos"
			Case "10116"
				arraytablas(0) = "TblEnsamble"
			Case "10117", "40119"
				arraytablas(0) = "TblProdParametro1"
			Case "101171",
				arraytablas(0) = "TblProdParametro2"
			Case "101172",
				arraytablas(0) = "TblProdParametro3"
			Case "101173",
				arraytablas(0) = "TblProdParametro4"
			Case "101174",
				arraytablas(0) = "TblProdParametro5"
			Case "101175",
				arraytablas(0) = "TblProdParametro6"
			Case "10118",
				arraytablas(0) = "TblCategoriasProd"
			Case "10119",
				arraytablas(0) = "TblTallas"
			Case "1011901",
				arraytablas(0) = "TblColores"

			Case "10121"
				arraytablas(0) = "TblTiposTercero"
			Case "10122", "20121", "40122"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblTerceros"
				arraytablas(1) = "TblContactos"
			Case "10123"
				arraytablas(0) = "TblVendedores"
			Case "10124", "30114"
				arraytablas(0) = "TblCargos"
			Case "10125"
				arraytablas(0) = "TblTerParametro1"
			Case "10126"
				arraytablas(0) = "TblTerParametro2"
			Case "101261"
				arraytablas(0) = "TblTerParametro3"
			Case "101262"
				arraytablas(0) = "TblTerParametro4"
			Case "101263"
				arraytablas(0) = "TblTerParametro5"
			Case "10127"
				arraytablas(0) = "TblActividadEco"
			Case "10128"
				arraytablas(0) = "TblCategoriaPuntos"
			Case "10129"
				arraytablas(0) = "TblParentesco"
			Case "10131"
				arraytablas(0) = "TblBodegas"
			Case "101311"
				arraytablas(0) = "TblUbicaciones"
			Case "10132"
				arraytablas(0) = "TblZonas"
			Case "10133", "20117", "30131"
				arraytablas(0) = "TblCiudades"
			Case "10134"
				arraytablas(0) = "TblBarrios"
			Case "10135"
				arraytablas(0) = "TblSectores"
			Case "10136"
				arraytablas(0) = "TblCCosto"
			Case "10138"
				arraytablas(0) = "TblSucursales"
			Case "10139"
				arraytablas(0) = "TblSubCCosto"
			Case "101391"
				arraytablas(0) = "TblDocParametro1"
			Case "10141"
				arraytablas(0) = "TblIvas"
			Case "10142", "40142"
				arraytablas(0) = "TblRetencionFte"
			Case "10143", "30136"
				arraytablas(0) = "TblFormasdePago"
			Case "10144", "40144"
				arraytablas(0) = "TblConceptosPago"

			Case "10145"
				arraytablas(0) = "TblMonedas"
			Case "10146"
				arraytablas(0) = "TblCambioMonedas"
			Case "10147"
				arraytablas(0) = "TblUnidades"
			Case "10148", "30137"
				arraytablas(0) = "TblEntidades"
			Case "10149", "20118", "30132"
				arraytablas(0) = "TblBancos"
			Case "101491", "401491"
				arraytablas(0) = "TblImpuesto1"
			Case "101492"
				arraytablas(0) = "TblTransportadores"
			Case "101493"
				arraytablas(0) = "TblTarifasCree"

			Case "10151", "20131", "30133", "30532", "20532"
				arraytablas(0) = "TblEmpresas"

			Case "10152", "20132"
				arraytablas(0) = "TblCalendarioAdm"

			Case "10153"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblTransacciones"
				arraytablas(1) = "TblParametrosContabilidadAdm"
			Case "10154",
				arraytablas(0) = "TblTiposCartera"

			Case "10211"
				Array.Resize(arraytablas, 3)
				arraytablas(0) = "TblDocumentos"
				arraytablas(1) = "TblDetalleDocumentos"
				arraytablas(2) = "TblDocumentosCuotas"

			Case "10212"
				Array.Resize(arraytablas, 3)
				arraytablas(0) = "TblDocPagos"
				arraytablas(1) = "TblForPagos"
				arraytablas(2) = "TblDetallePagos"

			Case "10213"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblDocumentos"
				arraytablas(0) = "TblDetalleDocumentosGastos"

			Case "10215"
				arraytablas(0) = "TblDocumentos"

			Case "10221"
				arraytablas(0) = "TblFisico"
			Case "10223"
				arraytablas(0) = "TblPresupuesto"

			Case "102311"
				arraytablas(0) = "TblFacturaE"
			Case "102312"
				arraytablas(0) = "TblDocumentosAdquiriente"

			Case "10511", "20511", "30511"
				arraytablas(0) = "TblUsuarios"
			Case "10512", "20512", "30512"
				arraytablas(0) = "TblOpcXUsuario"
			Case "10521", "20521", "30521"
				arraytablas(0) = "TblPerfiles"
			Case "10522", "20522", "30522"
				arraytablas(0) = "TblOpcXPerfil"
			Case "10523", "20523", "30523"
				arraytablas(0) = "TblUsuariosXPerfil"
			Case "10533", "20533", "30533"
				arraytablas(0) = "TblAnos"
			Case "10534"
				arraytablas(0) = "TblFormatosNet"
			Case "10611"
				arraytablas(0) = "TblExtracto"
			Case "10623"
				arraytablas(0) = "TblProgramacionPagos"



			Case "10651"
				arraytablas(0) = "TblVariables"
			Case "10652"
				arraytablas(0) = "TblVariablesDetalle"
			Case "10654"
				arraytablas(0) = "TblAcciones"

			Case "10691"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblAplicativos"
				arraytablas(1) = "TblEstacionesLic"



			Case "10701"
				arraytablas(0) = "TblAreas"
			Case "10702"
				arraytablas(0) = "TblTiposEvento"
			Case "107020"
				arraytablas(0) = "TblDescuentos"
			Case "10703"
				arraytablas(0) = "TblActividades"
			Case "10704", "301191"
				arraytablas(0) = "TblDiasgnosticos"
			Case "10705"
				arraytablas(0) = "TblEstado"
			Case "10706"
				arraytablas(0) = "TblReferencias"
			Case "10707", "490102"
				arraytablas(0) = "TblCausas"
			Case "10708"
				arraytablas(0) = "TblVersiones"
			Case "10709"
				arraytablas(0) = "TblCompetidores"




			Case "107010"
				arraytablas(0) = "TblFuentes"
			Case "107011"
				arraytablas(0) = "TblResultados"
			Case "107012"
				arraytablas(0) = "TblReferenciaMarca"
			Case "107013"
				arraytablas(0) = "TblReferenciaLinea"
			Case "107014"
				arraytablas(0) = "TblNiveles"
			Case "107015"
				arraytablas(0) = "TblOportunidadesEdades"
			Case "107016"
				arraytablas(0) = "TblOportunidadesPresupuesto"
			Case "107017"
				arraytablas(0) = "TblCrmParametro1"
			Case "107018"
				arraytablas(0) = "TblCrmParametro2"
			Case "107019"
				arraytablas(0) = "TblCrmParametro3"
			Case "10711"
				arraytablas(0) = "TblReferenciasTercero"


			Case "10712"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblEventos"
				arraytablas(1) = "TblDetalleEventos"
			Case "10714"
				arraytablas(0) = "TblCitas"

			Case "10721"
				arraytablas(0) = "TblOportunidades"
			Case "10722"
				arraytablas(0) = "TblDocumentosGestion"
			Case "10724"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblPuntosXFPago"
				arraytablas(1) = "TblPuntosXProductos"
			Case "10725"
				arraytablas(0) = "TblPromocion"
			Case "10741", "30651"
				arraytablas(0) = "TblGestionDocumentos"
			Case "10742", "30652"
				arraytablas(0) = "TblClasesDoc"
			Case "10743", "30653"
				arraytablas(0) = "TblTiposDoc"

			Case "10811"
				arraytablas(0) = "TblLocales"
			Case "10812"
				arraytablas(0) = "TblLocalesApertura"
			Case "10813"
				arraytablas(0) = "TblFacturaSerie"
			Case "10814"
				arraytablas(0) = "tblnovedadesDocumentos"
			Case "10815"
				'Array.Resize(arraytablas, 2)
				'arraytablas(0) = "TblDocumentos"
				'arraytablas(1) = "TblDetalleDocumentos"
			Case "10821"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblAsambleas"
				arraytablas(1) = "TblAsambleasDetalle"
			Case "10823"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblVotaciones"
				arraytablas(1) = "TblVotacionesDetalle"

			Case "2", "201", "202", "205", "2011", "2012", "2013", "2014", "2051", "2052", "2053"
			Case "20111", "399101", "499101"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblPlanContableNIIF"
				arraytablas(1) = "TblPlanContablePCGA"

			Case "20112"
				arraytablas(0) = "TblAreas"
			Case "20113", "30111"
				arraytablas(0) = "TblSucursales"
			Case "20114", "30112"
				arraytablas(0) = "TblCCosto"
			Case "20115", "30113"
				arraytablas(0) = "TblSubCCosto"
			Case "20116"
				arraytablas(0) = "TblGruposCon"
			Case "20122"
				arraytablas(0) = "TblConActivos"
			Case "20123"
				arraytablas(0) = "TblGrupoActivos"
			Case "20124"
				arraytablas(0) = "TblConGrupos"
			Case "20133"
				arraytablas(0) = "TblComprobantes"

			Case "20141"
				arraytablas(0) = "TblConActivos"
			Case "20142"
				arraytablas(0) = "TblGrupoActivos"
			Case "20143"
				arraytablas(0) = "TblActParametro1"
			Case "20144"
				arraytablas(0) = "TblUbicaciones"

			Case "20211"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblConDocumentos"
				arraytablas(1) = "TblConDetalleDocumentos"
			Case "2022"
				arraytablas(0) = "TblPresupestoCon"

			Case "3", "301", "303", "302", "305", "306", "399", "3011", "3012", "3013", "3051", "3052", "3053", "3065", "3991"

			Case "30115"
				arraytablas(0) = "TblInstituciones"
			Case "30116"
				arraytablas(0) = "TblTitulos"
			Case "30117"
				arraytablas(0) = "TblTurnos"
			Case "30118"
				arraytablas(0) = "TblEmpleados"
			Case "30119"
				arraytablas(0) = "TblEvaluacion"
			Case "301192"
				arraytablas(0) = "TblPuesto"
			Case "301193"
				arraytablas(0) = "TblEscolaridad"
			Case "301194"
				arraytablas(0) = "TblDotacionEmpleados"
			Case "30121"
				arraytablas(0) = "TblFondos"
			Case "30122"
				arraytablas(0) = "TblTarifasArp"
			Case "30123"
				arraytablas(0) = "TblRegimenLab"
			Case "30124"
				arraytablas(0) = "TblRetFuente"
			Case "30125"
				arraytablas(0) = "TblGruposUGPP"
			Case "30134"
				arraytablas(0) = "TblCalendarioNom"
			Case "30135"
				arraytablas(0) = "TblConceptosNom"

			Case "3021", "3022", "3024"
			Case "30211", "30212", "30213"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblNovedadesG"
				arraytablas(1) = "TblNovedadesP"
			Case "30214"
				arraytablas(0) = "TblPrestamos"
			Case "30215"
				arraytablas(0) = "TblSaldosNom"
			Case "30216"
				arraytablas(0) = "TblTiempoLabBase"
			Case "30217"
				arraytablas(0) = "TblIncapacidades"
			Case "3021811"
				arraytablas(0) = "TblNominaDian"
			Case "30221"
				arraytablas(0) = "TblLiquidacion"
			Case "30241"
				arraytablas(0) = "TblCesantiasAno"
			Case "30242"
				arraytablas(0) = "TblPrimaSem"

			Case "4", "401", "4011", "4012", "4013", "4014", "4015", "402", "4021", "4022", "403", "405", "4051", "4052", "4053", "499", "4991"

			Case "40111"
				arraytablas(0) = "TblLineas"
			Case "40112"
				arraytablas(0) = "TblGrupos"
			Case "40113"
				arraytablas(0) = "TblClases"
			Case "40114"
				arraytablas(0) = "TblTipos"
			Case "40115"
				arraytablas(0) = "TblProductos"
			Case "40116"
				arraytablas(0) = "TblEnsamble"
			Case "40117"
				arraytablas(0) = "TblCajas"
			Case "40118"
				arraytablas(0) = "TblEstacionesPos"

			Case "401191"
				arraytablas(0) = "TblEstablecimientos"
			Case "40121"
				arraytablas(0) = "TblTiposTercero"



			Case "40123"
				arraytablas(0) = "TblVendedores"
				'Case "10124", "30114"
				'    arraytablas(0) = "TblCargos"
				'Case "10125"
				'    arraytablas(0) = "TblTerParametro1"
				'Case "10126"
				'    arraytablas(0) = "TblTerParametro2"
			Case "10127"
				arraytablas(0) = "TblActividadEco"
			Case "40131"
				arraytablas(0) = "TblBodegas"
			Case "40132"
				arraytablas(0) = "TblZonas"
			Case "40133"
				arraytablas(0) = "TblCiudades"
			Case "10134"
				arraytablas(0) = "TblBarrios"
				'Case "10135"
				'    arraytablas(0) = "TblSectores"


			Case "40141"
				arraytablas(0) = "TblIvas"
				'Case "10142"
				'   arraytablas(0) = "TblRetencionFte"
			Case "40143"
				arraytablas(0) = "TblFormasdePago"
				'Case "10144"
				'   arraytablas(0) = "TblConceptosPago"

				'Case "10145"
				'    arraytablas(0) = "TblMonedas"
				'Case "10146"
				'    arraytablas(0) = "TblCambioMonedas"
			Case "40147"
				arraytablas(0) = "TblUnidades"
				'Case "10148"
				'    arraytablas(0) = "TblEntidades"
			Case "40149"
				arraytablas(0) = "TblBancos"
			Case "401493"
				arraytablas(0) = "TblTarifasCree"
			Case "401494"
				arraytablas(0) = "TblDenominaciones"
			Case "40150"
				arraytablas(0) = "TblImpuesto1"



			Case "40151"
				arraytablas(0) = "TblEmpresas"

			Case "40152"
				arraytablas(0) = "TblCalendarioAdm"

			Case "40153"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblTransacciones"
				arraytablas(1) = "TblParametrosContabilidadAdm"


			Case "40211"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblDocumentos"
				arraytablas(1) = "TblDetalleDocumentos"

			Case "40212"
				arraytablas(0) = "TblDetalleMovcaja"


			Case "40213"
				Array.Resize(arraytablas, 2)
				arraytablas(0) = "TblDocumentos"
				arraytablas(1) = "TblDetalleDocumentos"

			Case "40215"
				Array.Resize(arraytablas, 3)
				arraytablas(0) = "TblDocPagos"
				arraytablas(1) = "TblForPagos"
				arraytablas(2) = "TblDetallePagos"


			Case "40221"
				arraytablas(0) = "TblFisico"
				'Case "10222"
				'    arraytablas(0) = "TblPresupuesto"




			Case "40511", "40536"
				arraytablas(0) = "TblUsuarios"
			Case "40512"
				arraytablas(0) = "TblOpcXUsuario"
			Case "40513"
				arraytablas(0) = "TblOpcXUsuario"
			Case "40521"
				arraytablas(0) = "TblPerfiles"
			Case "40522"
				arraytablas(0) = "TblOpcXPerfil"
			Case "40523"
				arraytablas(0) = "TblUsuariosXPerfil"
			Case "40531"
				arraytablas(0) = "TblCalendarioAdm"

			Case "40532"
				arraytablas(0) = "TblEmpresas"

			Case "40533"
				arraytablas(0) = "TblAnos"
			Case "40534"
				arraytablas(0) = "TblFormatosNet"

			Case "10531", "20531", "30531", "40531", "106317", "106318"
				arraytablas(0) = "TblCalendarioEstado"
				'Case "40611"
				'    arraytablas(0) = "TblExtracto"
				'Case "10651"
				'    arraytablas(0) = "TblVariables"
				'Case "10652"
				'    arraytablas(0) = "TblVariablesDetalle"
				'Case "10654"
				'    arraytablas(0) = "TblAcciones"

				'Case "10691"
				'    Array.Resize(arraytablas, 2)
				'    arraytablas(0) = "TblAplicativos"
				'    arraytablas(1) = "TblEstaciones"



				'Case "10701"
				'    arraytablas(0) = "TblAreas"
				'Case "10702"
				'    arraytablas(0) = "TblTiposEvento"
				'Case "10703"
				'    arraytablas(0) = "TblActividades"
				'Case "10704"
				'    arraytablas(0) = "TblDiasgnosticos"
				'Case "10705"
				'    arraytablas(0) = "TblEstado"
				'Case "10706"
				'    arraytablas(0) = "TblReferencias"
				'Case "10707"
				'    arraytablas(0) = "TblCausas"
				'Case "10708"
				'    arraytablas(0) = "TblVersiones"
				'Case "10709"
				'    arraytablas(0) = "TblCompetidores"




				'Case "107010"
				'    arraytablas(0) = "TblFuentes"
				'Case "107011"
				'    arraytablas(0) = "TblResultados"
				'Case "107012"
				'    arraytablas(0) = "TblReferenciaMarca"
				'Case "107013"
				'    arraytablas(0) = "TblReferenciaLinea"


				'Case "10711"
				'    arraytablas(0) = "TblReferenciasTercero"


				'Case "10712"
				'    Array.Resize(arraytablas, 2)
				'    arraytablas(0) = "TblEventos"
				'    arraytablas(1) = "TblDetalleEventos"
				'Case "10714"
				'    arraytablas(0) = "TblCitas"

				'Case "10721"
				'    arraytablas(0) = "TblOportunidades"
				'Case "10741"
				'    arraytablas(0) = "TblGestionDocumentos"
				'Case "10742"
				'    arraytablas(0) = "TblClasesDoc"
				'Case "10743"
				'    arraytablas(0) = "TblTiposDoc"

				'Case "10811"
				'    arraytablas(0) = "TblLocales"
				'Case "10812"
				'    arraytablas(0) = "TblLocalesApertura"
				'Case "10813"
				'    arraytablas(0) = "TblFacturaSerie"
				'Case "10814"
				'    arraytablas(0) = "tblnovedadesDocumentos"
				'Case "10815"
				'    'Array.Resize(arraytablas, 2)
				'    'arraytablas(0) = "TblDocumentos"
				'    'arraytablas(1) = "TblDetalleDocumentos"
				'Case "10816"
				'    Array.Resize(arraytablas, 2)
				'    arraytablas(0) = "TblAsambleas"
				'    arraytablas(1) = "TblAsambleasDetalle"

			Case Else
				Array.Resize(arraytablas, 0)
				Idopcion = Idopcion

		End Select
		Return arraytablas
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Forma">Forma</param>
	''' <param name="PAuditoria">True o False</param>
	''' <relation>Utilidades</relation>
	''' <returns></returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	'''    Cl_FuncionesForms
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Function SetInformacionSistema(Forma As Form, ByVal PAuditoria As Boolean) As Boolean
		Dim cmd As New Cl_EjecutarSQL(1)
		Dim dtinf As DataTable
		Dim sql As String = ""
		Dim wmiService As WMIService

		'procesador  MEMORIAS Y DISCOS DUROS
		wmiService = WMIService.GetInstance(Nothing)
		If wmiService.Connected Then
			Dim processors() As String = GetProcessorNames(wmiService)
			With Cl_VariablesGlobales.InformacionSistema
				.NombreProcesador = processors(0)
				.SistemaOperativo = GetOSName(wmiService)
				.MemoriaFisicaTotal = GetTotalMemorySizeMB(wmiService) & " MB"
				.TamanototalDD = GetTotalHDDSizeGB(wmiService) & " GB"
				.TamanoLibreDD = GetFreeHDDSizeGB(wmiService) & " GB"
				.MemoriaFisicaDisponible = GetFreeMemorySizeMB(wmiService) & "MB"

			End With
		End If

		sql += "Select" & vbCrLf
		sql += "SERVERPROPERTY('ProductVersion') AS CodVersion," & vbCrLf
		sql += "SERVERPROPERTY('Edition') AS Edicion," & vbCrLf
		sql += "SERVERPROPERTY('ProductLevel') AS Actualizacion," & vbCrLf
		sql += "SERVERPROPERTY('MachineName') AS Nmaquina," & vbCrLf
		sql += "SERVERPROPERTY('EngineEdition') AS CodEdicion" & vbCrLf
		Try
			dtinf = cmd.SelectSql(sql)
			If dtinf.Rows.Count > 0 Then
				With Cl_VariablesGlobales.InformacionSistema
					.Nservidor = Cl_VariablesGlobales.ServidorSQL
					.VersionSql = VersionSqlCodigo(dtinf.Rows(0).Item("CodVersion"))
					.EdicionSql = dtinf.Rows(0).Item("Edicion") & " - " & dtinf.Rows(0).Item("Actualizacion")
					.NombreBD = Cl_VariablesGlobales.BaseDatosSql
					.Nmaquina = dtinf.Rows(0).Item("Nmaquina")
					If dtinf.Rows(0).Item("CodEdicion") = 4 Then
						.TmaximoBD = "10 GB"
					Else
						.TmaximoBD = .TamanoLibreDD
					End If
				End With
			End If


			sql = "EXEC sp_helpdb " & Cl_VariablesGlobales.BaseDatosSql
			dtinf.Clear()
			dtinf = cmd.SelectSql(sql)

			With Cl_VariablesGlobales.InformacionSistema
				.TamanoBD = Trim(dtinf.Rows(0).Item("db_size"))
			End With

			Try
				If PAuditoria Then
					If Left(Cl_VariablesGlobales.BaseDatosAU, 3) = "Sys" Then
						sql = "EXEC sp_spaceused '" & Cl_VariablesGlobales.BaseDatosAU & "'"
						dtinf.Clear()
						dtinf = cmd.SelectSql(sql)
						With Cl_VariablesGlobales.InformacionSistema
							.TamanoAuditoria = Trim(dtinf.Rows(0).Item("data"))
							.NroRegistrosAuditoria = Trim(dtinf.Rows(0).Item("rows"))
						End With
					Else
						sql = "EXEC sp_helpdb " & Cl_VariablesGlobales.BaseDatosAU.Remove(Len(Cl_VariablesGlobales.BaseDatosAU) - 13, 13)
						dtinf.Clear()
						dtinf = cmd.SelectSql(sql)

						With Cl_VariablesGlobales.InformacionSistema
							.TamanoAuditoria = Trim(dtinf.Rows(0).Item("db_size"))
							'.NroRegistrosAuditoria = Trim(dtinf.Rows(0).Item("rows"))
						End With

					End If



				End If

			Catch ex As Exception

			End Try

			Cl_Versiones.ActulizaPantalla()

			Select Case Cl_VariablesGlobales.InformacionSistema.VersionSql
				Case "2008", "2008 R2", "2012", "2014", "2016", "2017", "2019", "2022"
				Case Else
					Dim Msg As String
					Msg = "La versión " & Cl_VariablesGlobales.InformacionSistema.VersionSql
					Msg += " de la base de Datos no está Soportada" & vbCrLf
					Msg += "Favor contactar con nuestro servicio de Soporte" & vbCrLf

					Cl_FuncionesForms.MensajeCritico(Msg)
					Return False


			End Select

			Return True


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Return False
		End Try
	End Function

	''' <summary>
	''' !!! Referencias: SetInformacionSistema(que no es usado). Version de sql server según código de versión
	''' </summary>
	''' <param name="CodVersion">Código versión</param>
	''' <relation>Utilidades</relation>
	''' <returns>Versión</returns>
	''' <remarks></remarks>
	Public Shared Function VersionSqlCodigo(ByVal CodVersion As String) As String
		Dim version As String
		version = Left(CodVersion, 4)

		Select Case version
			Case "8.00"
				version = "2000"
			Case "9.00"
				version = "2005"
			Case "10.0"
				version = "2008"
			Case "10.5"
				version = "2008 R2"
			Case "11.0"
				version = "2012"
			Case "12.0"
				version = "2014"
			Case "13.0"
				version = "2016"
			Case "14.0"
				version = "2017"
			Case "15.0"
				version = "2019"
			Case "16.0"
				version = "2022"
			Case Else
				version = "Sin Identificar"
		End Select
		Return version
	End Function

	''' <summary>
	''' Nombre de procesos
	''' </summary>
	''' <param name="wmiService"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function GetProcessorNames(ByVal wmiService As WMIService) As String()
		Dim collection() As ManagementObject = wmiService.GetObjects("Select Name From Win32_Processor", True)
		Dim result(collection.Length - 1) As String
		For i As Integer = 0 To collection.Length - 1
			result(i) = CStr(collection(i).Properties("Name").Value)
		Next i
		Return result
	End Function

	''' <summary>
	''' !!! Referencias: SetInformacionSistema(que no es usado). Optine nombre sistema operativo
	''' </summary>
	''' <param name="wmiService"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function GetOSName(ByVal wmiService As WMIService) As String
		Dim collection() As ManagementObject = wmiService.GetObjects("Select Caption From Win32_OperatingSystem", True)
		If (collection.Length = 1) Then
			Return CStr(collection(0).Properties("Caption").Value)
		Else
			Return String.Empty
		End If
	End Function

	''' <summary>
	''' !!! Referencias: SetInformacionSistema(que no es usado). Total memoria
	''' </summary>
	''' <param name="wmiService"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function GetTotalMemorySizeMB(ByVal wmiService As WMIService) As Integer
		Dim collection() As ManagementObject = wmiService.GetObjects("Select TotalVisibleMemorySize From Win32_OperatingSystem", True)
		If (collection.Length = 1) Then
			Return CInt(Fix(CULng(collection(0).Properties("TotalVisibleMemorySize").Value) / 1024))
		Else
			Return 4096
		End If
	End Function

	''' <summary>
	''' !!! Referencias: SetInformacionSistema(que no es usado). Total tamaño didsoc duro en gb
	''' </summary>
	''' <param name="wmiService"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function GetTotalHDDSizeGB(ByVal wmiService As WMIService) As Integer
		Dim collection() As ManagementObject = wmiService.GetObjects("Select Size From Win32_LogicalDisk ", True)
		Dim size As UInt64 = 0
		For i As Integer = 0 To collection.Length - 1
			Dim pData As PropertyData = collection(i).Properties("Size")
			If (pData IsNot Nothing AndAlso pData.Value IsNot Nothing) Then
				size += (CULng(pData.Value))
			Else
				size += (0UI)
			End If
		Next i
		Return CInt(Fix(size >> 30))
	End Function

	''' <summary>
	''' !!! Referencias: SetInformacionSistema(que no es usado). Espacio libre den dd
	''' </summary>
	''' <param name="wmiService"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function GetFreeHDDSizeGB(ByVal wmiService As WMIService) As Integer
		Dim collection() As ManagementObject = wmiService.GetObjects("Select FreeSpace From Win32_LogicalDisk ", False)
		Dim size As UInt64 = 0
		For i As Integer = 0 To collection.Length - 1
			Dim pData As PropertyData = collection(i).Properties("FreeSpace")
			If (pData IsNot Nothing AndAlso pData.Value IsNot Nothing) Then
				size += (CULng(pData.Value))
			Else
				size += (0UI)
			End If
		Next i
		Return CInt(Fix(size >> 30))
	End Function

	''' <summary>
	''' !!! Referencias: SetInformacionSistema(que no es usado). Memoria Libre en el momento del sistema
	''' </summary>
	''' <param name="wmiService"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function GetFreeMemorySizeMB(ByVal wmiService As WMIService) As Integer
		Dim collection() As ManagementObject = wmiService.GetObjects("Select FreePhysicalMemory From Win32_OperatingSystem", False)
		If (collection.Length = 1) Then
			Return CInt(Fix(CULng(collection(0).Properties("FreePhysicalMemory").Value) / 1024))
		Else
			Return 4096
		End If
	End Function

	''' <summary>
	''' Registra el ingreso de un acceso a la aplicación en la estación definida
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	''' </see></remarks>
	Public Shared Sub RegistrarIngresoAplicación()
		If Not Cl_VariablesGlobales.IngresoBloqueandoUsuario Then
			Dim cmd As New Cl_EjecutarSQL(2)
			Dim Sql As String = ""
			'Actualizar accesos por estacion
			Sql = "Update TblLicencias" & vbCrLf
			Sql += "Set" & vbCrLf
			Sql += "IntAccesos=IntAccesos+1" & vbCrLf
			Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
			cmd.EjecutarSqlOldb(Sql)
		End If
		'Actualizar el estado del usuario
		Cl_Versiones.ActualizarEstadoUsuario(Cl_VariablesGlobales.Usuario.Usuario, 1, False)
		'SetParametrosUsuario(Cl_VariablesGlobales.Usuario.Usuario)

	End Sub

	''' <summary>
	''' Registra la salida de la aplicación en la estación definida
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	''' </see></remarks>
	Public Shared Function RegistrarSalidaAplicacion() As Boolean
		Dim NroInstancias As Integer = 0
		If Cl_VariablesGlobales.TerminaBorradoAuditoria = False Then
			Dim Msg As String
			Msg = "Se estan Realizando labores de mantenimiento de la auditoria." & vbCrLf
			Msg += "Por favor permanezca en la aplicacion" & vbCrLf

			'Cl_FuncionesForms.MensajeAdvierte(Msg)
			'Return False
			Cl_FuncionesBD.SetParametroCiaCampoByte1("IntValAud", 0)
			Cl_VariablesGlobales.TerminaBorradoAuditoria = True
		End If

		'Si el usuario esta no esta saliendo por bloquo 
		If Not Cl_VariablesGlobales.UsuarioBloqueado Then
			Dim cmd As New Cl_EjecutarSQL(2)
			Dim Sql As String = ""

			Sql = "SELECT IntAccesos" & vbCrLf
			Sql += "FROM TblLicencias" & vbCrLf
			Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
			NroInstancias = cmd.SelectSqlStringOLDB(Sql)
			If NroInstancias >= 0 Then
				'Actualizar accesos por estacion
				Sql = "Update TblLicencias" & vbCrLf
				Sql += "Set" & vbCrLf
				Sql += "IntAccesos=IntAccesos-1" & vbCrLf
				Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
				cmd.EjecutarSqlOldb(Sql)
			Else
				ResetearEstaciones()
			End If

			'Actualizar Estado del usaurio
			Cl_Versiones.ActualizarEstadoUsuario(Cl_VariablesGlobales.Usuario.Usuario, 0, False)
			Return True
		End If
	End Function

	''' <summary>
	''' Valida si el registro del producto es correcto o lo modificaron internamente
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>True si el registro es válido</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Seguridad
	'''    ValidarRegistroEstacion
	''' </see></remarks>
	Public Shared Function ValidarRegistroProducto() As Boolean
		If Cl_VariablesGlobales.IdAplicativo = 6 Then
			Return True
		End If
		Dim verificacion As Boolean = False
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim Sql As String = ""
		Dim SerialProgramaReg As String
		Dim SerialProgramaReal As String
		Dim NroCompanias As String
		Dim NroEmpresas As String
		Dim NroEstaciones As String
		Dim NroAccesos As String
		Dim dt As DataTable


		'Se consulta el nro de accesos actuales
		Sql = "SELECT * " & vbCrLf
		Sql += "FROM TblProgramas" & vbCrLf
		Sql += "WHERE IntIdPrograma=" & Cl_VariablesGlobales.Idprograma & vbCrLf
		dt = cmd.SelectSqlOLEDB(Sql)
		If dt.Rows.Count > 0 Then
			SerialProgramaReg = dt.Rows(0)("StrSerialAplicacion")
			Try

			Catch ex As Exception

			End Try
			NroCompanias = dt.Rows(0)("IntNroCompanias")
			NroEmpresas = dt.Rows(0)("IntNroEmpresas")
			NroEstaciones = dt.Rows(0)("IntNroEstaciones")
			NroAccesos = dt.Rows(0)("IntNroConexiones")
			verificacion = True
			SerialProgramaReal = Cl_Seguridad.SerialPrograma(Cl_VariablesGlobales.IdLicencia, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.IdAplicativo, Cl_VariablesGlobales.IdEdicion, NroCompanias, NroEmpresas, NroEstaciones, NroAccesos)
			If SerialProgramaReg <> SerialProgramaReal Then
				If ValidarRegistroEstacion(NroAccesos) Then
					verificacion = False
				End If

			End If
			If ValidarRegistroEstacion(NroAccesos) Then
			Else
				verificacion = False
			End If
			'If Cl_FuncionesBD.CompaniasInstaladas(Cl_VariablesGlobales.Idprograma) < NroCompanias Then
			'    verificacion = False
			'    Cl_FuncionesForms.MensajeError("El Numero de Compañias no esta soportado en la licencia")
			'    End

			'End If
		End If
		Return (verificacion)
	End Function

	''' <summary>
	''' Valida el número de companías
	''' </summary>
	''' <param name="Plicencia">Licencia</param>
	''' <relation>Negocio</relation>
	''' <returns>True si el número de compañías es válido</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Shared Function ValidarNroCompanias(Plicencia As Integer) As Boolean
		Dim verificacion As Boolean = False
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim Sql As String = ""
		Dim NroCompanias As String
		Dim NroEmpresas As String
		Dim IdAplicativo As Integer
		Dim IdEdicion As Integer
		Dim dt As DataTable


		'Se consulta el nro de accesos actuales
		Sql = "SELECT * " & vbCrLf
		Sql += "FROM TblProgramas" & vbCrLf
		Sql += "WHERE IntIdPrograma=" & Cl_VariablesGlobales.Idprograma & vbCrLf
		dt = cmd.SelectSqlOLEDB(Sql)
		If dt.Rows.Count > 0 Then
			Try

			Catch ex As Exception

			End Try
			NroCompanias = dt.Rows(0)("IntNroCompanias")
			NroEmpresas = dt.Rows(0)("IntNroEmpresas")
			IdAplicativo = dt.Rows(0)("IdAplicacion")
			IdEdicion = dt.Rows(0)("IdEdicion")
			'NroEstaciones1 = dt.Rows(0)("IntNroEstaciones")
			'NroAccesos = dt.Rows(0)("IntNroConexiones")
			verificacion = True
			If Cl_FuncionesBD.CompaniasInstaladas(Plicencia, IdAplicativo, IdEdicion, Cl_VariablesGlobales.IdNitEmpresa) > NroCompanias Then
				verificacion = False

			End If
		End If
		Return (verificacion)
	End Function

	''' <summary>
	''' Valida el número de empresas
	''' </summary>
	''' <param name="PAdiciona">Adiciona</param>
	''' <relation>Negocio</relation>
	''' <returns>True si el número de empresas es válido</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Shared Function ValidarNroEmpresas(PAdiciona As Byte) As Boolean
		Dim verificacion As Boolean = False
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim Sql As String = ""
		Dim NroCompanias As String
		Dim NroEmpresas As Integer
		Dim IdCompania As Integer
		Dim IdAplicacion As Integer
		Dim TotEmpresas As Integer

		Dim dt As DataTable
		'Se consulta el nro de accesos actuales
		Sql = "SELECT * " & vbCrLf
		Sql += "FROM TblProgramas" & vbCrLf
		Sql += "WHERE IntIdPrograma=" & Cl_VariablesGlobales.Idprograma & vbCrLf
		dt = cmd.SelectSqlOLEDB(Sql)
		If dt.Rows.Count > 0 Then
			Try
			Catch ex As Exception
			End Try
			IdCompania = dt.Rows(0)("StrIdCompania")
			NroCompanias = dt.Rows(0)("IntNroCompanias")
			NroEmpresas = dt.Rows(0)("IntNroEmpresas")
			IdAplicacion = dt.Rows(0)("IdAplicacion")
			'NroEstaciones1 = dt.Rows(0)("IntNroEstaciones")
			Dim Edicion As Integer = dt.Rows(0)("IdEdicion")
			verificacion = True
			'se valida si el modo control serial es  diferente 2 que indica que es cloud y la edicion es difernete de  4 que es contador para que deje las empresas que consulto.
			If Cl_VariablesGlobales.ModoControlSerial <> 2 And Edicion <> 4 Then
				If IdCompania <> 1 Then
					NroEmpresas = 1
				End If
			End If


			TotEmpresas = Cl_FuncionesBD.EmpresasInstaladas + PAdiciona
			If TotEmpresas > NroEmpresas Then
				verificacion = False
			End If
		End If
		Return (verificacion)
	End Function


	''' <summary>
	''' Valida si el registro de las estaciones es correcto o lo modificaron internamente
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>True si el registro de estación es válido</returns>
	''' <remarks></remarks>
	Public Shared Function ValidarRegistroEstacion(ByVal NroAccesosReales As Integer) As Boolean
		Dim verificacion As Boolean = False
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim Sql As String = ""
		Dim NroAccesosReg As String
		'Se consulta el nro de accesos actuales
		Sql = "SELECT Sum(IntNroAccesos) AS NroAccesos" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdPrograma=" & Cl_VariablesGlobales.Idprograma
		NroAccesosReg = cmd.SelectSqlStringOLDB(Sql)

		If IsNumeric(NroAccesosReg) Then
			If NroAccesosReg <= NroAccesosReales Then
				verificacion = True
			End If

		End If
		Return verificacion

	End Function

	''' <summary>
	''' Instancias sql server en red
	''' </summary>
	''' <param name="Combo"></param>
	''' <remarks></remarks>
	Public Shared Sub IntanciasSQLServer(ByRef Combo As HgiCombo)
		Dim Servidores As Sql.SqlDataSourceEnumerator
		Dim sqls As DataTable
		Servidores = Sql.SqlDataSourceEnumerator.Instance
		sqls = Servidores.GetDataSources
		Combo.Properties.Items.Clear()
		For Each servSQL As DataRow In sqls.Rows
			Combo.Properties.Items.Add(servSQL("ServerName") & "\" & servSQL("InstanceName"))
		Next
		Combo.Properties.DropDownRows = sqls.Rows.Count
	End Sub

	''' <summary>
	''' Bases de datos de un servidor SQL
	''' </summary>
	''' <param name="ServidorSQL">Servidor Sql</param>
	''' <param name="Autenticacion">Autenticación: 0 Windows, 1 Sql</param>
	''' <param name="Usr">Usuario</param>
	''' <param name="Pwd">Password</param>
	''' <param name="Combo">Combo</param>
	''' <relation>Datos</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub BasesDatosSQLServer(ByVal ServidorSQL As String, ByVal Autenticacion As Integer, ByVal Usr As String, ByVal Pwd As String, ByRef Combo As HgiCombo)
		Dim CadenaConexion As String
		Dim con As SqlConnection
		Dim SelectSQL As String
		'Componemos la cadena de conexión con el servidor seleccionado y  
		'seguridad integrada  ' si la autenticación se hace con usuario y password hay  ' que cambiar la cadena  
		CadenaConexion = "Data Source=" & ServidorSQL
		'0=Windows 1=SQL
		If Autenticacion = 0 Then
			CadenaConexion += ";Integrated Security=True;Initial Catalog=master"
		Else
			'CadenaConexion += ";User Id=Hgi"
			'CadenaConexion += ";Password=Hgi
			CadenaConexion += ";Initial Catalog=master"
			CadenaConexion += ";User Id=" & Cl_VariablesGlobales.UsrSql
			CadenaConexion += ";Password=" & Cl_VariablesGlobales.PwdSql

			'CadenaConexion += ";User Id=" & Usr
			'CadenaConexion += ";Password=" & Pwd


		End If

		con = New SqlConnection(CadenaConexion)
		'Abrimos la conexión

		Try
			con.Open()
		Catch ex As Exception
			Cl_Funciones.DesplegarErrorConexion(ServidorSQL & "/master", ex.Message)
			Combo.Properties.Items.Clear()
			Exit Sub
		End Try

		'Obtenemos los nombres de las bases de datos que haya en el servidor
		SelectSQL = "Select name from sys.databases ORDER BY NAME"
		Dim com As SqlCommand = New SqlCommand(SelectSQL, con)
		Dim dt As DataTable = New DataTable()
		Dim da As SqlDataAdapter = New SqlDataAdapter(com)
		Dim i As Integer
		da.Fill(dt)
		con.Close()
		Combo.Properties.Items.Clear()
		'Recorremos el datatable
		For i = 0 To dt.Rows.Count - 1
			Combo.Properties.Items.Add(dt.Rows(i)(0).ToString)
		Next
		Combo.Properties.DropDownRows = dt.Rows.Count
	End Sub

	''' <summary>
	''' Obtiene el Sql para consultar datos de usuario
	''' </summary>
	''' <param name="IdUsuario">Id usuario</param>
	''' <relation>Utilidades</relation>
	''' <returns>Sql para datos usuario</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function SqlUsuario(ByVal IdUsuario As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByVal PDesconecta As Boolean = False) As String
		Dim Strsql As String = ""
		'Validacion Happgi
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If
		Strsql = "Select StrIdUsuario" & vbCrLf
		Strsql += ",StrClave as Clave" & vbCrLf


		'Validar que aplicacion es para buscar la empresa,año, periodo activos
		Select Case IdAplicativo
			'Administrativo
			Case 1, 6, 23, 27, 28
				Strsql += ",IntEstadoUsuario as EstadoUsuario" & vbCrLf
				Strsql += ",IntEmpresaAd as IntEmpresa"
				Strsql += ",IntAnoAd as IntAno"
				Strsql += ",IntPeriodoAd as IntPeriodo"
				Strsql += ",IntEstadoAd as IntEstado"
				Strsql += ",StrEstacionAd as Estacion"
				Strsql += ",DatUaAd as FechaI"

				'Contable
			Case 2, 24
				Strsql += ",IntEstadoUsuario as EstadoUsuario" & vbCrLf
				Strsql += ",IntEmpresaCo as IntEmpresa"
				Strsql += ",IntAnoCo as IntAno"
				Strsql += ",IntPeriodoCo as IntPeriodo"
				Strsql += ",IntEstadoCo as IntEstado"
				Strsql += ",StrEstacionCo as Estacion"
				Strsql += ",DatUaCo as FechaI"

				'Nomina
			Case 3, 25
				Strsql += ",IntEstadoUsuario as EstadoUsuario" & vbCrLf
				Strsql += ",IntEmpresaNo as IntEmpresa"
				Strsql += ",IntAnoNo as IntAno"
				Strsql += ",IntPeriodoNo as IntPeriodo"
				Strsql += ",IntEstadoNo as IntEstado"
				Strsql += ",StrEstacionNo as Estacion"
				Strsql += ",DatUaNo as FechaI"

			Case 4, 26
				Strsql += ",IntEstadoUsuario as EstadoUsuario" & vbCrLf
				Strsql += ",IntEmpresaPo as IntEmpresa"
				Strsql += ",IntAnoPo as IntAno"
				Strsql += ",IntPeriodoPo as IntPeriodo"
				Strsql += ",IntEstadoPo as IntEstado"
				Strsql += ",StrEstacionPo as Estacion"
				Strsql += ",DatUaPo as FechaI"






			Case 7
				Strsql += ",1 as EstadoUsuario" & vbCrLf
				Strsql += ",IntEmpresa as IntEmpresa"
				Strsql += ",StrAnoTrabajo as IntAno"
				Strsql += ",StrPeriodoTrabajo as IntPeriodo"
				Strsql += ",IntEstadoC as IntEstado"
				Strsql += ",StrEstacionC as Estacion"
				Strsql += ",DatUaC as FechaI"
			Case Else
		End Select

		If PDesconecta Then
			Strsql += ",StrUsuarioDesconecta as UsuarioDesconecta" & vbCrLf
		End If

		Strsql += ",IntModoCo as Modo" & vbCrLf
		Strsql += "From TblUsuarios Where Stridusuario='" & IdUsuario & "'"
		Return Strsql
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PValidaActualizacion"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Function OpcionesdeInicio(ByVal PValidaActualizacion As Boolean) As Boolean
		If PValidaActualizacion Then
			If Cl_Versiones.VerificarActualizacion = True Then
				Return True
			End If

		End If

		Cl_Versiones.EstablecerVariables()
		Cl_Versiones.EstablecerConfiguracionRegional()
		'Cl_Versiones.EstablecerFormatos()
		Cl_Versiones.EstablecerLookAndFeel()

		Return False

	End Function

	''' <summary>
	''' Establece formatos
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub EstablecerFormatos()
		Cl_VariablesGlobales.RepFormatoCalculadoraV = New DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit
		Cl_VariablesGlobales.RepFormatoCalculadoraC = New DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit
		Cl_VariablesGlobales.RepFormatoVotos = New DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit

		With Cl_VariablesGlobales.RepFormatoCalculadoraV
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValorD
			.Mask.EditMask = Cl_VariablesGlobales.FormatoValorD
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
			.ShowCloseButton = True
			.ValidateOnEnterKey = True
			.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
			.Buttons(0).Visible = False
		End With

		With Cl_VariablesGlobales.RepFormatoCalculadoraC
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad
			.Mask.EditMask = Cl_VariablesGlobales.FormatoCantidad
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
			.ShowCloseButton = True
			.ValidateOnEnterKey = True
			.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
			.Buttons(0).Visible = False
		End With

		Cl_VariablesGlobales.RepFormatoCantidad = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RepFormatoCantidad
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad
			.Mask.EditMask = Cl_VariablesGlobales.FormatoCantidad
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

		End With

		Cl_VariablesGlobales.RePFormatoValorTot = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RePFormatoValorTot
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValorT
			.Mask.EditMask = Cl_VariablesGlobales.FormatoValorT
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		End With

		Cl_VariablesGlobales.RePFormatoValorDet = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RePFormatoValorDet
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValorD
			.Mask.EditMask = Cl_VariablesGlobales.FormatoValorD
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		End With


		Cl_VariablesGlobales.RepFormatoPrecio1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RepFormatoPrecio1
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoPrecio
			.Mask.EditMask = Cl_VariablesGlobales.FormatoPrecio
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		End With


		Cl_VariablesGlobales.RepFormatoPorcentaje2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RepFormatoPorcentaje2
			'.AutoHeight = False
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoPorcentaje
			.Mask.EditMask = Cl_VariablesGlobales.FormatoPorcentaje
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

		End With
		Cl_VariablesGlobales.RepFormatoPorcentaje3 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RepFormatoPorcentaje3
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = "p3"
			.Mask.EditMask = .DisplayFormat.FormatString
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

		End With


		Cl_VariablesGlobales.RepFormato2Decimales = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		With Cl_VariablesGlobales.RepFormato2Decimales
			'.AutoHeight = False
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = "n2"
			.Mask.EditMask = "n2"
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

		End With
		Cl_VariablesGlobales.RepFormatoFechaHora = New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit
		With Cl_VariablesGlobales.RepFormatoFechaHora


			.AutoHeight = False
			.DisplayFormat.FormatString = "G"
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
			.Mask.EditMask = "G"
			.Name = "repositoryItemDateEdit1"
			.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
			.VistaEditTime = DevExpress.Utils.DefaultBoolean.True
		End With

		With Cl_VariablesGlobales.RepFormatoVotos
			.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
			.DisplayFormat.FormatString = "n" & Cl_VariablesGlobales.FormatoVotos
			.Mask.EditMask = "n" & Cl_VariablesGlobales.FormatoVotos
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
			.ShowCloseButton = True
			.ValidateOnEnterKey = True
			.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
			.Buttons(0).Visible = False
		End With

	End Sub

	''' <summary>
	''' !!! Referencias: OpcionesdeInicio(que no es usado)
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub EstablecerLookAndFeel()


		'"DevExpress Style"
		'"iMaginary"
		'"Caramel"
		'"Black"
		'        Cl_VariablesGlobales.Lok.LookAndFeel.SkinName = "Black"
		'Cl_VariablesGlobales.Lok.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Skin



		'DevExpress.UserSkins.OfficeSkins.Register()
		'DevExpress.UserSkins.BonusSkins.Register()


		DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = "Black"
		'DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = "Caramel"
		DevExpress.LookAndFeel.UserLookAndFeel.Default.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Skin
		'DevExpress.LookAndFeel.UserLookAndFeel.Default.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat







	End Sub

	''' <summary>
	''' Establece la configuración regional para las aplicaciones
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Sub EstablecerConfiguracionRegional()

		'Establecer configuracion regional 
		Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("es")
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "-"
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortTimePattern = "HH:mm:ss"
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss"
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.AMDesignator = "Am"
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.PMDesignator = "Pm"
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "yyyy-MM-dd"

		Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator = "."
		Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyGroupSeparator = ","
		Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol = "$"
		Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator = "."
		Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalDigits = 0
		Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator = ","

		Thread.CurrentThread.CurrentCulture.NumberFormat.PercentGroupSeparator = ","
		Thread.CurrentThread.CurrentCulture.NumberFormat.PercentDecimalSeparator = "."
		Thread.CurrentThread.CurrentCulture.NumberFormat.PercentSymbol = "%"



		'EstablecerLookAndFeel1()



	End Sub

	''' <summary>
	''' !!! Referencias: OpcionesdeInicio(que no es usado)
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub EstablecerVariables()

		Cl_VariablesGlobales.UsrSql = "Hgi"
		Cl_VariablesGlobales.PwdSql = "Hgi"
		Cl_VariablesGlobales.objfrmClave = New frmClave

		'Cl_VariablesGlobales.UsrSql = "grupolinea"
		'Cl_VariablesGlobales.PwdSql = "@gl0375#"
		With Cl_VariablesGlobales.FmtFecha
			'.AutoHeight = False
			'.DisplayFormat.FormatString = "G"
			'.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
			''.Mask.EditMask = "G"
			''.Mask.
			'.Mask.UseMaskAsDisplayFormat = True
			'.Name = "repositoryItemDateEdit1"
			'.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
			'.VistaEditTime = DevExpress.Utils.DefaultBoolean.True



			.AutoHeight = False
			.Mask.EditMask = "G"
			.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
			.Mask.UseMaskAsDisplayFormat = True
			.VistaEditTime = DevExpress.Utils.DefaultBoolean.True
		End With

		With Cl_VariablesGlobales.FmtMemo
			.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.SingleClick
		End With



	End Sub
	Public Shared Function ObtenerAccesosSerial() As Integer
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim NroAccesosSerial As Integer = 0
		Dim verificacion As Boolean = False
		Dim Sql As String

		'Nro de accesos disponibles por estacionCargar compañias
		Sql = "SELECT IntNroAccesos" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		NroAccesosSerial = cmd.SelectSqlStringOLDB(Sql)

		'Nombre estación
		Sql = "SELECT StrNombre" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		Cl_VariablesGlobales.NombreEstacion = cmd.SelectSqlStringOLDB(Sql)

		Return NroAccesosSerial
	End Function

	''' <summary>
	''' Valida el número de conexiones permitidas
	''' </summary>
	''' <relation></relation>
	''' <returns>True si el número de conexiones es válido</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function ValidarNroConexiones() As Boolean
		If Cl_VariablesGlobales.IdAplicativo = 6 Then
			Return True
		End If
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim NroAccesos As String = ""
		Dim NroInstancias As Integer = 0
		Dim verificacion As Boolean = False
		Dim Sql As String

		'Se consulta el nro de accesos actuales
		Sql = "SELECT IntAccesos" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		NroInstancias = cmd.SelectSqlStringOLDB(Sql)

		If NroInstancias < 0 Then
			Cl_Versiones.ResetearEstaciones()
			NroInstancias = 0
		End If
		'Nro de accesos disponibles por estacionCargar compañias
		Sql = "SELECT IntNroAccesos" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		NroAccesos = cmd.SelectSqlStringOLDB(Sql)

		'Nombre estación
		Sql = "SELECT StrNombre" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		Cl_VariablesGlobales.NombreEstacion = cmd.SelectSqlStringOLDB(Sql)

		'Pin estación
		Sql = "SELECT StrPin" & vbCrLf
		Sql += "FROM TblLicencias" & vbCrLf
		Sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		Cl_VariablesGlobales.PinEstacion = cmd.SelectSqlStringOLDB(Sql)
		Try
			If NroInstancias < CInt(NroAccesos) Then
				verificacion = True
			Else
				verificacion = False
			End If
		Catch ex As Exception
			Return verificacion
		End Try
		If Cl_VariablesGlobales.IdAplicativo = 6 Then
			Return True
		End If

		Return verificacion
	End Function

	''' <summary>
	''' Valida que la estación este registrada en el archivo de compañías
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>True si la estación está registrada</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	''' </see></remarks>
	Public Shared Function ValidarEstacion() As Boolean
		If Cl_VariablesGlobales.IdAplicativo = 6 Then
			Return True
		End If
		Dim cmd As New Cl_EjecutarSQL(2)
		Dim IdLicencia As String = ""
		Dim verificacion1 As Boolean = False
		Dim sql As String
		Dim SerialAct As String
		With Cl_VariablesGlobales.DatLic
			SerialAct = Cl_Versiones.SerialEstacion(Cl_Versiones.PinEstacion(Cl_VariablesGlobales.IdAplicativo), .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
		End With



		'CodLicencia, Nit, IdAplicativo, IdEdicion, NroCompanias, NroEmpresas, NroEstaciones, NroConexiones


		'Cargar compañias
		sql = "SELECT IntIdLicencia" & vbCrLf
		If Cl_VariablesGlobales.ModoControlSerial = 2 Then
			sql += " From TblCompanias INNER Join (TblProgramas INNER Join TblLicencias On TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma) ON TblCompanias.StrIdCompania = TblProgramas.StrIdCompania " & vbCrLf
		Else
			sql += "FROM TblLicencias" & vbCrLf
			sql += "INNER JOIN TblProgramas" & vbCrLf
			sql += "ON TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma " & vbCrLf
		End If

		'sql += "WHERE TblLicencias.IntIdPrograma=" & Cl_VariablesGlobales.Idprograma & vbCrLf

		If Cl_VariablesGlobales.ModoControlSerial = 2 Then
			sql += "WHERE StrNit='" & Cl_VariablesGlobales.IdNitEmpresa & "'" & vbCrLf
		Else
			sql += "WHERE TblProgramas.StrIdCompania='1'"
		End If
		sql += "AND TblProgramas.IdAplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		sql += "AND TblLicencias.StrCodigoActivacion='" & SerialAct & "'"



		IdLicencia = cmd.SelectSqlStringOLDB(sql)
		If IdLicencia <> "" Then
			verificacion1 = True
			Cl_VariablesGlobales.IdLicenciaEstacion = CInt(IdLicencia)
		End If
		If Cl_VariablesGlobales.IdAplicativo = 6 Then
			Return True
		End If
		Return verificacion1
	End Function

	''' <summary>
	''' Actualiza el estado del o los usuarios
	''' </summary>
	''' <param name="idusuario">Id usuario</param>
	''' <param name="Estado">1 Entró, 0 Salió, 2 Bloquear todos</param>
	''' <param name="ActualizaTodos">True o False</param>
	''' <param name = "UsrDesconectado">Usuario que se esta desconectando. Este parametro se usa para el proceso de desconexión de usuarios</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub ActualizarEstadoUsuario(ByVal idusuario As String, ByVal Estado As Integer, ByVal ActualizaTodos As Boolean, Optional ByVal UsrDesconectado As String = "", Optional ByVal PAplicativo As Integer = 0)
		Dim Sql As String
		Dim cmd As New Cl_EjecutarSQL
		Dim Fecha As Date
		Dim Aplicativo As String
		Fecha = Date.Now

		Aplicativo = PAplicativo.ToString().Chars(PAplicativo.ToString().Length - 1)

		If PAplicativo = 0 Then
			Aplicativo = Cl_VariablesGlobales.IdAplicativo
		End If

		If idusuario = "" Then
			idusuario = Cl_VariablesGlobales.Usuario.Usuario
		End If

		Sql = "Update TblUsuarios Set" & vbCrLf

		Select Case Aplicativo

			'Administrativo
			Case "1", "6"
				Sql += "IntEstadoAd=" & Estado & vbCrLf
				Sql += ",StrEstacionAd='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf
				Sql += ",DatUaAd ='" & Fecha & "'" & vbCrLf
				Sql += ",StrPinEstacionAd ='" & Cl_VariablesGlobales.PinEstacion & "'" & vbCrLf

				'Contable
			Case "2"
				Sql += "IntEstadoCo=" & Estado & vbCrLf
				Sql += ",StrEstacionCo='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf
				Sql += ",DatUaCo ='" & Fecha & "'" & vbCrLf
				Sql += ",StrPinEstacionCo ='" & Cl_VariablesGlobales.PinEstacion & "'" & vbCrLf

				'Nomina
			Case "3"
				Sql += "IntEstadoNo=" & Estado & vbCrLf
				Sql += ",StrEstacionNo='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf
				Sql += ",DatUaNo='" & Fecha & "'" & vbCrLf
				Sql += ",StrPinEstacionNo ='" & Cl_VariablesGlobales.PinEstacion & "'" & vbCrLf

				'Pos
			Case "4"
				Sql += "IntEstadoPo=" & Estado & vbCrLf
				Sql += ",StrEstacionPo='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf
				Sql += ",DatUaPo='" & Fecha & "'" & vbCrLf
				Sql += ",StrPinEstacionPo ='" & Cl_VariablesGlobales.PinEstacion & "'" & vbCrLf

			Case "7"
				Sql += "IntEstadoC=" & Estado & vbCrLf
				Sql += ",StrEstacionC='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf
				Sql += ",DatUaC ='" & Fecha & "'" & vbCrLf
			Case Else

		End Select


		'Si se actualizan todos los usuarios
		If ActualizaTodos Then
			Sql += ",StrUsuarioDesconecta ='" & idusuario & "'" & vbCrLf
			Select Case Cl_VariablesGlobales.IdAplicativo

				'Administrativo
				Case 1, 6
					Sql += "Where StrEstacionAd='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf

					'Contable
				Case 2
					Sql += "Where StrEstacionCo='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf

					'Nomina
				Case 3
					Sql += "Where StrEstacionNo='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf

				Case 4
					Sql += "Where StrEstacionPo='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf

				Case Else

			End Select

		Else
			If UsrDesconectado = "" Then
				Sql += ",StrUsuarioDesconecta ='" & idusuario & "'" & vbCrLf
				Sql += "Where Stridusuario='" & idusuario & "'"
			Else
				Sql += ",StrUsuarioDesconecta ='" & idusuario & "'" & vbCrLf
				Sql += "Where Stridusuario= '" & UsrDesconectado & "'"
			End If
		End If

		Try
			cmd.EjecutarSql(Sql, True)
			If Estado = 1 Then
				Cl_VariablesGlobales.Usuario.EstadoUsuarioActivo = 1
				Cl_VariablesGlobales.Usuario.FechaIngreso = Fecha
				Cl_VariablesGlobales.IngresoAplicacion = True
			End If

		Catch ex As Exception

		End Try
	End Sub


	''' <summary>
	''' Verifica si el usuario no esta bloqueado
	''' </summary>
	''' <param name="Forma">Forma</param>
	''' <param name="POpcion">Opción</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el usuario está activo</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesForms
	'''    VerificarBloqueoTablas1
	'''    Cl_Versiones
	''' </see></remarks>
	Public Shared Function VerificarEstadoUsuario(Forma As Form, ByVal POpcion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim verificacion As Boolean = False
		Dim cmd As New Cl_EjecutarSQL
		Dim FechaR As Date
		Dim dt As DataTable
		Dim msg As String = ""
		'If LCase(POpcion) <> "btnlogueo" Then
		If LCase(POpcion) <> "txtusuarioactivo" Then
			msg = LCase(POpcion)

			Dim usuario As String = Cl_VariablesGlobales.Usuario.Usuario
			Dim FechaIngreso As Date = Cl_VariablesGlobales.Usuario.FechaIngreso

			If Not IsNothing(obj_variables_globales) Then
				cmd.CerrarConexionSQL()
				cmd = New Cl_EjecutarSQL(obj_variables_globales)

				usuario = obj_variables_globales.Usuario.Usuario
				FechaIngreso = obj_variables_globales.Usuario.FechaIngreso
			End If

			dt = cmd.SelectSql(SqlUsuario(usuario, obj_variables_globales, True), obj_variables_globales)
			If dt.Rows.Count > 0 Then
				FechaR = dt.Rows(0)("FechaI")
				If CStr(FechaR) = CStr(FechaIngreso) Then
					verificacion = True
					verificacion = VerificarBloqueoTablas1()
				Else
					msg = "El usuario " & UCase(dt.Rows(0).Item("UsuarioDesconecta")) & " ha bloqueado esta sesión" & vbCrLf
					msg += "Fecha: " & dt.Rows(0).Item("FechaI") & vbCrLf
					msg += "Estación: " & dt.Rows(0).Item("Estacion") & vbCrLf
					msg += "El sistema se cerrará a continuación"
					Cl_FuncionesForms.MensajeCritico(msg, obj_variables_globales)
					Cl_VariablesGlobales.UsuarioBloqueado = True
					'    verificacion = True
				End If
			End If
		Else
			verificacion = True
			verificacion = VerificarBloqueoTablas1(obj_variables_globales)
		End If
		Cl_Versiones.ActulizaPantalla()
		Return verificacion
	End Function

	''' <summary>
	''' Varifica el bloqueo de tablas
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>???</returns>
	''' <remarks><see>
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Function VerificarBloqueoTablas1(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim sql As String = ""
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable = Nothing
		Dim Retorna As Boolean = True
		Dim Msg As String = ""
		Return True

		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		'Verificar si el usuario es administrador para poder resetear los usuarios
		sql = "select * from sysobjects "
		sql += "where xtype = 'TR'"
		sql += "and left(name,8) = 'TgHgiNet'"
		dt = cmd.SelectSql(sql, obj_variables_globales)

		If dt.Rows.Count >= 275 Then
			Retorna = True
		Else

			Msg = "Se ha cambiado la estructura de la base de datos" & vbCrLf
			Msg += "El sistema se cerrará a continuación"
			Cl_FuncionesForms.MensajeCritico(Msg, obj_variables_globales)
			Retorna = False
		End If

		Return Retorna
	End Function


	''' <summary>
	''' Verifica si el usuario es admin
	''' </summary>
	''' <param name="idusuario">Id usuario</param>
	''' <returns>True si es admin</returns>
	''' <remarks></remarks>
	Public Shared Function EsUsuarioAdmin(ByVal idusuario As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim sql As String = ""
		Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
		'If Not IsNothing(obj_variables_globales) Then
		'	cmd.CerrarConexionSQL()
		'	cmd = New Cl_EjecutarSQL(obj_variables_globales)
		'End If

		Dim dt As DataTable
		Dim EsAdmin As Boolean

		'Verificar si el usuario es administrador para poder resetear los usuarios
		sql = "SELECT usuario" & vbCrLf
		sql += "FROM TblUsuariosXPerfil" & vbCrLf
		sql += "Where Usuario='" & idusuario & "' and Perfil='01'" & vbCrLf
		'sql += "Where Usuario='" & idusuario & "' and Activado=1" & " and Perfil='01'" & vbCrLf
		dt = cmd.SelectSql(sql, obj_variables_globales)

		If dt.Rows.Count > 0 Then
			EsAdmin = True
		Else
			EsAdmin = False
		End If
		Return EsAdmin
	End Function

	''' <summary>
	''' Resetea todos los accesos de esta estación y el estado de los usuarios
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	''' </see></remarks>
	Public Shared Sub ResetearEstaciones(Optional ByVal resetear_todos As Boolean = True, Optional PinEstacion As String = "", Optional ByVal UsuarioDesc As String = "", Optional numUsuarios As Integer = 0)
		Dim sql As String = ""
		Dim cmd As New Cl_EjecutarSQL
		Dim Aplicativo As Integer
		'Actualizar accesos por estacion

		'sql = "SELECT IntAccesos" & vbCrLf
		'sql += "FROM TblLicencias" & vbCrLf
		'sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf

		Dim NroInstancias As Integer = 0

		'Se consulta el nro de accesos actuales
		If resetear_todos = False Then
			sql = "SELECT intAccesos" & vbCrLf
			sql += "FROM TblLicencias" & vbCrLf
			sql += "WHERE StrPIN= '" & PinEstacion & "'" & vbCrLf
			NroInstancias = cmd.SelectSqlStringOLDB(sql) - 1
		Else
			sql = "SELECT intAccesos" & vbCrLf
			sql += "FROM TblLicencias" & vbCrLf
			sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
			NroInstancias = cmd.SelectSqlStringOLDB(sql) - numUsuarios

			If numUsuarios = 0 And NroInstancias > 0 Then
				NroInstancias = 0
			End If

			If NroInstancias < 0 Then
				NroInstancias = 0
			End If
		End If

		sql = "SELECT IntIdPrograma" & vbCrLf
		sql += "FROM TblLicencias" & vbCrLf
		sql += "WHERE StrPIN= '" & PinEstacion & "'" & vbCrLf
		Aplicativo = cmd.SelectSqlStringOLDB(sql)

		sql = "Update TblLicencias" & vbCrLf
		sql += "Set" & vbCrLf
		sql += "IntAccesos=" & NroInstancias & vbCrLf

		If resetear_todos = False Then
			sql += "WHERE StrPIN= '" & PinEstacion & "'" & vbCrLf
		Else
			sql += "WHERE IntIdLicencia=" & Cl_VariablesGlobales.IdLicenciaEstacion & vbCrLf
		End If

		'sql += "WHERE IntIdPrograma=" & Cl_VariablesGlobales.Idprograma & vbCrLf
		'    sql += "and StrNombre='" & Cl_VariablesGlobales.NombreEstacion & "'" & vbCrLf
		cmd.EjecutarSqlOldb(sql)

		'Actualizar Estado de todos los usuarios
		Cl_Versiones.ActualizarEstadoUsuario(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text, 0, resetear_todos, UsuarioDesc, Aplicativo)
	End Sub

	''' <summary>
	''' Obtiene el primer usuario conectado a la aplicación
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Usuario</returns>
	''' <remarks><see>
	'''    SqlUsuariosConectados
	''' </see></remarks>
	Public Shared Function PrimerUsuarioConectado() As String
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim i As Integer = 0
		sql = SqlUsuariosConectados(False)
		dt = cmd.SelectSql(sql)
		Dim usr As String = ""
		For i = 0 To dt.Rows.Count - 1
			usr = dt.Rows(i)(0).ToString


		Next i



		Return usr

	End Function

	''' <summary>
	''' Obtiene los usuarios conectados a la aplicación
	''' </summary>
	''' <param name="control">Control</param>
	''' <relation>Utilidades</relation>
	''' <returns>Usuarios</returns>
	''' <remarks><see>
	'''    SqlUsuariosConectados
	''' </see></remarks>
	Public Shared Function NroUsuariosConectados(Optional ByVal control As Object = Nothing) As String
		Dim cmd As New Cl_EjecutarSQL
		Dim nrou As String
		Dim dt As DataTable

		Dim sql As String = ""
		Dim UsuariosCon As String = "      Usuario             Fecha Ingreso         Estación      "
		UsuariosCon += "______________________________________________________________" & vbCrLf
		Dim i As Integer = 0
		sql = SqlUsuariosConectados(False)
		dt = cmd.SelectSql(sql)
		nrou = dt.Rows.Count.ToString
		Dim usr As String
		Dim estacion As String
		For i = 0 To dt.Rows.Count - 1
			usr = dt.Rows(i)(0).ToString
			estacion = dt.Rows(i)(2).ToString
			If usr.Length < 20 Then
				usr += "                   "
				usr = Left(usr, 20)
			End If

			If estacion.Length < 20 Then
				estacion += "                   "
				estacion = Left(estacion, 20)
			End If
			UsuariosCon += (i + 1) & "-" & usr & "-" & dt.Rows(i)(1).ToString & "-" & estacion & vbCrLf

		Next i

		Try
			control.SuperTip = Nothing
			Dim supertip As New HgiSuperToolTip
			supertip.Titulo.Text = "Usuarios Conectados"
			supertip.Detalle.Text = UsuariosCon
			supertip.Detalle.Text += vbCrLf & "Para actualizar haga clic aquí"
			control.SuperTip = supertip
		Catch ex As Exception
		End Try

		Return nrou

	End Function

	''' <summary>
	''' Obtiene pin del equipo
	''' </summary>
	''' <param name="PAplicativo">Aplicativo</param>
	''' <relation>Utilidades</relation>
	''' <returns>Pin</returns>
	''' <remarks><see>
	'''    Cl_Encriptacion
	''' </see></remarks>
	Public Shared Function PinEstacion(PAplicativo As Integer) As String
		Dim Pin As String = ""
		Try

			Pin = PAplicativo & Cl_Funciones.GetIdEquipo
			Pin = Cl_Encriptacion.Encripta(Pin)
			'MessageBox.Show(serial)

			If Pin.Length < 6 Then
				Pin = "HGI2010" & Pin
			End If
			'MessageBox.Show(serial)

			Pin = Right(Pin, 6)

		Catch ex As Exception

		End Try
		Return Pin
	End Function

	''' <summary>
	''' Obtiene la sentencia Sql de usuarios conectados
	''' </summary>
	''' <param name="PPrimero">Primero</param>
	''' <relation>Utilidades</relation>
	''' <returns>Sentencia Sql</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function SqlUsuariosConectados(ByVal PPrimero As Boolean, Optional ByVal PSeleccion As Boolean = False) As String
		Dim Sql As String
		Dim campo As String = ""
		Dim campo2 As String = ""
		Sql = "Select" & vbCrLf
		If PPrimero Then
			Sql = "Top 1 " & vbCrLf

		End If

		If PSeleccion = True Then
			Sql += "CAST(0  As bit) As Seleccion," & vbCrLf
		End If

		'Validar que aplicacion es para buscar la empresa,año, periodo activos
		Select Case Cl_VariablesGlobales.IdAplicativo
			'Administrativo
			Case 1, 6
				campo = "IntEstadoAd"
				campo2 = "strIdUsuario,DatUaAd,StrEstacionAd"

				If PSeleccion = True Then
					Sql += "StrPinEstacionAd As PinEstacion," & vbCrLf
				End If


				'Contable
			Case 2
				campo = "IntEstadoCo"
				campo2 = "strIdUsuario,DatUaCo,StrEstacionCo"

				If PSeleccion = True Then
					Sql += "StrPinEstacionCo As PinEstacion," & vbCrLf
				End If

				'Nomina
			Case 3
				campo = "IntEstadoNo"
				campo2 = "strIdUsuario,DatUaNo,StrEstacionNo"

				If PSeleccion = True Then
					Sql += "StrPinEstacionNo As PinEstacion," & vbCrLf
				End If

				'Pos

			Case 4
				campo = "IntEstadoPo"
				campo2 = "strIdUsuario,DatUaPo,StrEstacionPo"

				If PSeleccion = True Then
					Sql += "StrPinEstacionPo As PinEstacion," & vbCrLf
				End If


			Case Else
				campo = "IntEstadoAd"
				campo2 = "strIdUsuario,DatUaAd,StrEstacionAd"
				'Contable

		End Select
		Sql += campo2 & " From TblUsuarios Where " & campo & "=1" & vbCrLf

		If PSeleccion = True Then
			Dim partes As String() = campo2.Split(","c)

			Sql += "Order By " & partes(partes.Length - 2) & " Asc"
		Else
			Sql += "Order By " & campo2
		End If


		Return Sql
	End Function

	''' <summary>
	''' Obtiene el serial para registrar en una estación
	''' </summary>
	''' <param name="Pin">Pin</param>
	''' <param name="CodLicencia">Código licencia</param>
	''' <param name="Identificacion">Identificación</param>
	''' <param name="Programa">Programa</param>
	''' <param name="Edicion">Edición</param>
	''' <param name="Companias">Compañías</param>
	''' <param name="Empresas">Empresas</param>
	''' <param name="Estaciones">Estaciones</param>
	''' <param name="Accesos">Accesos</param>
	''' <relation>Negocio</relation>
	''' <returns>Serial</returns>
	''' <remarks><see>
	'''    Cl_Encriptacion
	''' </see></remarks>
	Public Shared Function SerialEstacion(ByVal Pin As String, ByVal CodLicencia As String, ByVal Identificacion As String, ByVal Programa As String, ByVal Edicion As String, ByVal Companias As Integer, ByVal Empresas As Integer, ByVal Estaciones As Integer, ByVal Accesos As Integer) As String
		'ByVal CodLicencia As String, ByVal Identificacion As String, ByVal Programa As String, ByVal Edicion As String, ByVal Companias As Integer, ByVal Empresas As Integer, ByVal Estaciones As Integer, ByVal Accesos As Integer
		Dim serial As String = ""
		Dim serialfinal As String = ""
		Dim i As Integer = 0
		Dim StrSerialApl

		' If Programa = 2 And Edicion = 4 Then
		'Companias = 999
		'End If
		'StrSerialApl = Cl_VariablesGlobales.IdLicencia1 & Cl_VariablesGlobales.IntLicAplicativo & Cl_VariablesGlobales.IntLicEdicion & Cl_VariablesGlobales.IntLicNroCompanias & Cl_VariablesGlobales.IntLicNroEmpresas & Cl_VariablesGlobales.StrLicNitEmpresa
		StrSerialApl = Pin & CodLicencia & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos
		'CodLicencia & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos
		'Pin += StrSerialApl
		'Pin = Cl_Encriptacion.Encripta(Pin)
		'StrSerialApl = Cl_Encriptacion.Encripta(StrSerialApl)

		'serial = Pin & StrSerialApl
		'1A85F81800509712100100100100
		serial = Cl_Encriptacion.Encripta(StrSerialApl)

		If serial.Length < 6 Then
			serial += "2010HGI"
		End If
		serialfinal = Right(serial, 3)
		serial = Left(serial, 3)
		serialfinal = serialfinal & serial
		Return serialfinal
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Pin1"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function XSerialEstaciones(ByVal Pin1 As String) As String
		Dim serial As String = ""
		Dim serialfinal As String = ""
		Dim i As Integer = 0




		serial = Cl_Encriptacion.Encripta(Pin1)
		If serial.Length < 6 Then
			serial += "2010HGI"
		End If
		serialfinal = Right(serial, 3)
		serial = Left(serial, 3)
		serialfinal = serialfinal & serial
		Return serialfinal
	End Function

	''' <summary>
	''' !!! Serial de los programas
	''' </summary>
	''' <param name="CodLicencia">Codigo Licencia</param>
	''' <param name="Identificacion">Nit</param>
	''' <param name="Programa">Id programa</param>
	''' <param name="Edicion">Edicion del programa</param>
	''' <param name="Estaciones">Nro Estaciones lic</param>
	''' <param name="Accesos">Nro Accesos</param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function SerialPrograma1(ByVal CodLicencia As String, ByVal Identificacion As String, ByVal Programa As String, ByVal Edicion As String, ByVal Companias As Integer, ByVal Empresas As Integer, ByVal Estaciones As Integer, ByVal Accesos As Integer) As String







		Dim serial As String = ""
		'If Programa = 2 And Edicion = 4 Then
		'Companias = 999
		'End If

		If Identificacion.Length < 6 Then
			Identificacion += "HGINET1234"
		End If
		'serial = Cl_Encriptacion.Encripta(Codigo & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos)
		'serial = Cl_Encriptacion.Encripta(Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos)
		serial = Cl_Encriptacion.Encripta(CodLicencia & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos)

		If serial.Length < 25 Then
			serial += "KB14GG58LOP58UYOJHR47OUY598"
		End If
		serial = Left(serial, 25)
		Return serial
	End Function

	''' <summary>
	''' Obtiene datos de la licencia
	''' </summary>
	''' <param name="PIdCompania">Id compañía</param>
	''' <param name="PIdAplicacion">Id aplicación</param>
	''' <relation>Utilidades</relation>
	''' <returns>Datos licencia</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function DatosLicencia(PIdCompania As Integer, PIdAplicacion As Integer) As Cl_VariablesGlobales.LicenciaHgiNet
		Dim DatLic As New Cl_VariablesGlobales.LicenciaHgiNet
		Dim result As Boolean = False
		Dim Strsql As String = ""
		Dim dt As DataTable
		Dim cmd As New Cl_EjecutarSQL
		Strsql = "Select TblCompanias.StrIdCompania" & vbCrLf
		Strsql += ",TblCompanias.IntCodLicencia as Licencia" & vbCrLf
		Strsql += ",TblCompanias.StrNit as Identificacion" & vbCrLf
		Strsql += ",TblProgramas.IdAplicacion as Aplicativo" & vbCrLf
		Strsql += ",TblProgramas.IdEdicion as Edicion" & vbCrLf
		Strsql += ",TblProgramas.IntNroCompanias as Companias" & vbCrLf
		Strsql += ",TblProgramas.IntNroEmpresas as Empresas " & vbCrLf
		Strsql += ",TblProgramas.IntNroEstaciones as Estaciones" & vbCrLf
		Strsql += ",TblProgramas.IntNroConexiones as Accesos " & vbCrLf
		Strsql += ",TblProgramas.StrSerialAplicacion as Serial " & vbCrLf



		Strsql += "From TblCompanias" & vbCrLf
		Strsql += "INNER JOIN TblProgramas" & vbCrLf
		Strsql += "ON TblCompanias.StrIdCompania = TblProgramas.StrIdCompania " & vbCrLf
		Strsql += "Where IdAplicacion = " & PIdAplicacion & vbCrLf
		Strsql += "And TblCompanias.StrIdCompania='" & PIdCompania & "'" & vbCrLf
		'Strsql += "And TblCompanias.intActiva=1" & vbCrLf
		Strsql += "ORDER BY TblCompanias.StrIdCompania" & vbCrLf
		Try
			dt = cmd.SelectSqlOLEDB(Strsql)
			With DatLic
				.SerialAplicacion = dt.Rows(0)("Serial")
				.Licencia = dt.Rows(0)("Licencia")
				.Identificacion = dt.Rows(0)("Identificacion")
				.Aplicativo = dt.Rows(0)("Aplicativo")
				.Edicion = dt.Rows(0)("Edicion")
				.Companias = dt.Rows(0)("Companias")
				.Empresas = dt.Rows(0)("Empresas")
				.Estaciones = dt.Rows(0)("Estaciones")
				.Accesos = dt.Rows(0)("Accesos")
			End With

			Return DatLic


		Catch ex As Exception
			Return Nothing
		End Try
	End Function


	''' <summary>
	''' Obtiene los valores de los permisos extras
	''' </summary>
	''' <param name="PTipo">Tipo: 1 Transacciones, 2 Tipo Tercero, 3 Bodegas, 4 TipoDoc</param>
	''' <param name="PTipoCampo">Tipo campo: 0 String, 1 Integer</param>
	''' <param name="PPerfil">Perfil: 0 Cualquiera, 1 Activado, 2 Editar, 3 Ingresar, 4 Eliminar, 5 Anular, 6 Imprimir, 7 Gestion </param>
	''' <relation>Negocio</relation>
	''' <returns>NO si no hay permiso y cadena con los valores</returns>
	Public Shared Function PermisosExtras(ByVal PTipo As Integer, ByVal PTipoCampo As Integer, ByVal PPerfil As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

		If Not IsNothing(obj_variables_globales) Then
			'cmd.CerrarConexionSQL()
			'cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		Dim dt As DataTable
		Dim sql As String = ""
		Dim i, n As Integer
		Dim ncampo As String = ""
		Dim Valores As String = ""
		'Si es string  
		If PTipoCampo = 0 Then
			ncampo = "StrValor as Valor"
		Else
			ncampo = "IntValor as Valor"
		End If

		'Opciones x Perfil  
		sql = "SELECT" & vbCrLf
		sql += "TblOpcExtrasXPerfil." & ncampo & vbCrLf
		sql += "FROM TblOpcExtrasXPerfil" & vbCrLf
		sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcExtrasXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		sql += "WHERE TblUsuariosXPerfil.Usuario='" & Usuario & "'" & vbCrLf
		sql += "And IntEmpresa=" & EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo & vbCrLf
		Select Case PPerfil
			Case 0
			Case 1
				sql += "And TblOpcExtrasXPerfil.Activado = 1" & vbCrLf
			Case 2
				sql += "And TblOpcExtrasXPerfil.Editar = 1" & vbCrLf
			Case 3
				sql += "And TblOpcExtrasXPerfil.Ingresar = 1" & vbCrLf
			Case 4
				sql += "And TblOpcExtrasXPerfil.Eliminar = 1" & vbCrLf
			Case 5
				sql += "And TblOpcExtrasXPerfil.Anular = 1" & vbCrLf
			Case 6
				sql += "And TblOpcExtrasXPerfil.Imprimir = 1" & vbCrLf
			Case 7
				sql += "And TblOpcExtrasXPerfil.Gestion = 1" & vbCrLf
			Case Else

		End Select


		sql += "UNION" & vbCrLf

		'Opciones Por usuario.
		sql += "SELECT" & vbCrLf
		sql += "TblOpcExtrasXUsuario." & ncampo & vbCrLf
		sql += "FROM TblOpcExtrasXUsuario" & vbCrLf
		sql += "WHERE Usuario='" & Usuario & "'" & vbCrLf
		sql += "And IntEmpresa=" & EmpresaActual & vbCrLf
		sql += "And IntTipo=" & PTipo
		Select Case PPerfil
			Case 0
			Case 1
				sql += "And TblOpcExtrasXUsuario.Activado = 1" & vbCrLf
			Case 2
				sql += "And TblOpcExtrasXUsuario.Editar = 1" & vbCrLf
			Case 3
				sql += "And TblOpcExtrasXUsuario.Ingresar = 1" & vbCrLf
			Case 4
				sql += "And TblOpcExtrasXUsuario.Eliminar = 1" & vbCrLf
			Case 5
				sql += "And TblOpcExtrasXUsuario.Anular = 1" & vbCrLf
			Case 6
				sql += "And TblOpcExtrasXUsuario.Imprimir = 1" & vbCrLf
			Case 7
				sql += "And TblOpcExtrasXUsuario.Gestion = 1" & vbCrLf
			Case Else
		End Select

		dt = cmd.SelectSql(sql, obj_variables_globales)
		n = dt.Rows.Count
		If n > 0 Then

			For i = 0 To n - 1
				Try

					If PTipoCampo = 0 Then
						Valores += "'" & dt.Rows(i).Item("Valor") & "',"
					Else
						Valores += dt.Rows(i).Item("Valor") & ","
					End If

				Catch ex As Exception
					Throw New ApplicationException(ex.Message, ex.InnerException)
				End Try
			Next

			Valores = Mid(Valores, 1, Valores.Length - 1)

		Else
			'If POpcion = 0 Then
			Valores = "NO"
			'End If

		End If

		Return Valores

	End Function


	Public Shared Function PermisosEmpresa() As String
		'Verificar las opciones que tiene activa tanto en grupos como en usuarios
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim i, n As Integer
		Dim ncampo As String = ""
		Dim Valores As String = ""


		'Opciones x Perfil  
		sql = "SELECT" & vbCrLf
		sql += "TblEmpresasXPerfil.IntEmpresa" & vbCrLf
		sql += "FROM TblEmpresasXPerfil" & vbCrLf
		sql += "INNER JOIN TblUsuariosXPerfil ON TblEmpresasXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf

		sql += "UNION" & vbCrLf

		'Opciones Por usuario.
		sql += "SELECT" & vbCrLf
		sql += "TblEmpresasXUsuario.IntEmpresa" & vbCrLf
		sql += "FROM TblEmpresasXUsuario" & vbCrLf
		sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf

		dt = cmd.SelectSql(sql)
		n = dt.Rows.Count
		If n > 0 Then

			For i = 0 To n - 1
				Try

					Valores += "'" & dt.Rows(i).Item("IntEmpresa") & "',"

				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next

			Valores = Mid(Valores, 1, Valores.Length - 1)

		Else
			'If POpcion = 0 Then
			Valores = "NO"
			'End If

		End If

		Return Valores

	End Function




	''' <summary>
	''' Activa auditoría
	''' </summary>
	''' <param name="idopcion">Id opción</param>
	''' <param name="activo">True o False</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_Versiones
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub ActivarlaAuditoria(ByVal idopcion As String, ByVal activo As Boolean)
		Dim i As Integer = 0
		Dim tablas() As String
		Dim ntrigger As String
		Dim sql As String = ""
		Dim CMD3 As New Cl_EjecutarSQL(1)
		tablas = Cl_Versiones.TablasSegunOpcion(idopcion)

		For i = 0 To tablas.Length - 1
			'Verificar si existe el trigger
			If Len(tablas(i)) > 0 Then



				ntrigger = "TgAuditHgi_" & tablas(i)
				If Cl_FuncionesBD.TriggerExiste(ntrigger) = True Then
					sql = "DROP TRIGGER " & ntrigger
					Cl_Funciones.EjecutaInstruccion(sql, 1)
					Cl_Versiones.CrearTrigerAuditoria(tablas(i), ntrigger)
				Else
					Cl_Versiones.CrearTrigerAuditoria(tablas(i), ntrigger)
				End If

				If activo Then
					'Cl_Versiones.CrearTrigerAuditoria(tablas(i), ntrigger)

					'Activar
					sql = "ENABLE TRIGGER " & ntrigger & " ON " & tablas(i)
				Else
					'DesActivar
					sql = "DISABLE TRIGGER " & ntrigger & " ON " & tablas(i)
				End If
				CMD3.EjecutarSql(sql)
			Else
			End If

			Dim Strsql As String
			Strsql = "Update TblOpciones" & vbCrLf
			Strsql += "Set Auditoria = '" & CBool(activo) & "'" & vbCrLf
			Strsql += "Where IdOpcion  = '" & idopcion & "'" & vbCrLf
			Strsql += "And Auditoria <> '" & CBool(activo) & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Next
	End Sub
	''' <summary>
	''' crea el Hilo para activar la auditoria
	''' </summary>
	Public Shared Sub trdSetAuditoria()
		Cl_Versiones.EstablecerConfiguracionRegional()

		trdAuditoria = New Thread(DirectCast(Sub() SetAuditoria(), ThreadStart))
		trdAuditoria.IsBackground = True
		trdAuditoria.Start()
	End Sub

	''' <summary>
	''' Activa o desactiva la auditoria chequeada
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    ActivarlaAuditoria1
	''' </see></remarks>
	Public Shared Sub SetAuditoria()
		Dim cmd2 As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim Opc As String
		Dim i, n As Integer
		'sql += "SELECT IdOpcion" & vbCrLf
		'sql += "FROM TblOpciones" & vbCrLf
		'sql += "Where IntHabAuditoria = 1" & vbCrLf
		'sql += "And Auditoria = 1" & vbCrLf
		'sql += "and ((TblOpciones.Edicion in(" & Cl_Versiones.OpcionesSegunEdicion(Cl_VariablesGlobales.IdEdicion) & ")" & vbCrLf
		'sql += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		'sql += ")" & vbCrLf
		'sql += "Or IdOpcion = '0')" & vbCrLf
		'sql += "Order By IdOpcion" & vbCrLf

		'se crea la auditoria sobre la tabla de opciones
		CreaAutiroriatblOpciones()


		sql += "SELECT IdOpcion" & vbCrLf
		sql += "FROM TblOpciones" & vbCrLf
		sql += "Where IntHabAuditoria = 1" & vbCrLf
		sql += "And (Auditoria = 1" & vbCrLf
		sql += "Or IdOpcion = '0')" & vbCrLf
		sql += "Order By IdOpcion" & vbCrLf

		dt = cmd2.SelectSql(sql)
		n = dt.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				Opc = dt.Rows(i).Item("IdOpcion")
				ActivarlaAuditoria(Opc, True)
			Next
		End If
	End Sub

	''' <summary>
	''' Quita la auditoría
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    ActivarlaAuditoria1
	''' </see></remarks>
	Public Shared Sub QuitarAuditoria1()
		Dim cmd2 As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String = ""
		Dim Opc As String
		Dim i, n As Integer


		sql += "SELECT IdOpcion" & vbCrLf
		sql += "FROM TblOpciones" & vbCrLf
		sql += "Where Auditoria = 1" & vbCrLf
		'sql += "And (Auditoria = 1" & vbCrLf
		sql += "Order By IdOpcion" & vbCrLf

		dt = cmd2.SelectSql(sql)
		n = dt.Rows.Count
		If n > 0 Then
			For i = 0 To n - 1
				Opc = dt.Rows(i).Item("IdOpcion")
				ActivarlaAuditoria(Opc, False)
			Next
		End If
	End Sub

	''' <summary>
	''' Crea la auditoria para saber si desactivaron alguna opcion
	''' </summary>
	Public Shared Sub CreaAutiroriatblOpciones()
		Dim ntrigger As String
		Dim sql As String = ""
		Dim CMD3 As New Cl_EjecutarSQL(1)
		Try
			ntrigger = "TgAuditHgi_TblOpciones"
			If Cl_FuncionesBD.TriggerExiste(ntrigger) = True Then
				sql = "DROP TRIGGER " & ntrigger
				Cl_Funciones.EjecutaInstruccion(sql, 1)
				Cl_Versiones.CrearTrigerAuditoria("TblOpciones", ntrigger)
			Else
				Cl_Versiones.CrearTrigerAuditoria("TblOpciones", ntrigger)
			End If
			'Activar
			sql = "ENABLE TRIGGER " & ntrigger & " ON " & "TblOpciones"

			CMD3.EjecutarSql(sql)


		Catch ex As Exception

		End Try
	End Sub

	''' <summary>
	''' Actualiza pantalla
	''' </summary>
	''' <relation>Presentación</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub ActulizaPantalla()
		Try
			Cl_VariablesGlobales.NroUsuarioConectados = NroUsuariosConectados(Frm1.TxtUsuariosCon)
			Frm1.TxtUsuariosCon.Caption = "" & Cl_VariablesGlobales.NroUsuarioConectados
			Frm1.TxtUsuarioActivo.Caption = String.Format("Usr:{0}  |", Cl_VariablesGlobales.Usuario.Usuario)

		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Valida timer
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Versiones
	'''    Cl_FuncionesForms
	'''    PrimerUsuarioConectado
	'''    GeneraPlano
	''' </see></remarks>
	''' 
	Public Shared Sub ValidaTiempo(ByRef Tiempo As System.Windows.Forms.Timer)
		Try

			Tiempo.Interval = Cl_VariablesGlobales.TiempoTareas
			Frm1.TxtFecha.Caption = Now
			'Cl_Versiones.ActulizaPantalla()

			If Cl_VariablesGlobales.RecordarCitas Then
				Cl_FuncionesForms.DesplegarAlerta(Frm1.AlertaInactividad, 1)

			End If

		Catch ex As Exception

		End Try

	End Sub
	Public Shared Sub xValidaTimer1()
		Try

			If Cl_VariablesGlobales.BolIngreso Then
				Frm1.TxtFecha.Caption = Now
				TiempoInactivo1 += 100

				'TiempoInactivo = 15000
				If TiempoInactivo1 >= Cl_VariablesGlobales.TiempoTareas And Cl_VariablesGlobales.TiempoTareas > 0 Then
					TiempoInactivo1 = 0
					Cl_Versiones.ActulizaPantalla()

					If Cl_VariablesGlobales.RecordarCitas Then
						Cl_FuncionesForms.DesplegarAlerta(Frm1.AlertaInactividad, 1)

					End If

					'Try
					'    If PrimerUsuarioConectado() = Cl_VariablesGlobales.Usuario.Usuario Then
					'    GeneraPlano()
					'    End If

					'Catch ex As Exception

					'End Try


				End If
				'Cl_Versiones.ActulizaPantalla()
			End If
			'tiempoinactivo += 1000
			'If tiempoinactivo = 10000 Then
			'AlertaInactividad.Show(Me, "Se cerrara: " & Cl_VariablesGlobales.NombreAplicacion, "El sistema a detectado inactivida por mas de 1 minuto y se cerrará a  continuación")
			'End If
			'If tiempoinactivo = 15000 Then
			'    AlertaInactividad.Show(Me, "Inactividad en: " & Cl_VariablesGlobales.NombreAplicacion, "El sistema a detectado inactivida por mas de 1 minutos, en un minuto mas se cerrara")
			'End If

			'If tiempoinactivo >= 16000 Then
			'    End
			'End If
		Catch ex As Exception

		End Try


	End Sub

	''' <summary>
	''' Genera plano
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesTexto
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesFecha
	'''    Cl_FuncionesArchivos
	''' </see></remarks>
	Public Shared Sub GeneraPlano()
		Dim StrConsulta As String
		Dim Parchivo As String = "HgiDat" & Now & ".txt"
		Dim Tiempo As Date

		Dim C1 As String = "?"
		Dim C2 As String = "'"
		Dim Strsql As String
		'Strsql = "Select * from tblProductos"
		'Strsql = "Select StrProducto" & vbCrLf
		'Strsql += ",CAST(Sum(IntCantidadFinal) AS iNTEGER)" & vbCrLf
		'Strsql += "From QrySaldosInv" & vbCrLf
		'Strsql += "Where(IntAno = DatePart(Year, getdate()))" & vbCrLf
		'Strsql += "And IntPeriodo= DATEPART(month,getdate())" & vbCrLf
		'Strsql += "And IntBodega in('1','2')" & vbCrLf
		'Strsql += "Group by  strproducto" & vbCrLf
		'Strsql += "having(Sum(IntCantidadFinal) <> 0)" & vbCrLf


		Tiempo = Now
		StrConsulta = Cl_FuncionesBD.GetConsultaCampoString("ConAut", "Strsql")
		StrConsulta = Cl_FuncionesTexto.ReemplazaCaracter(StrConsulta, C1, C2)
		If Len(StrConsulta) = 0 Then
			Exit Sub
		End If

		Parchivo = Cl_VariablesGlobales.RutaTempo
		Parchivo += "\Hgi"
		Parchivo += Cl_FuncionesFecha.FechaDeTextoT(Now, 1)
		Parchivo += ".txt"
		Strsql = StrConsulta

		Cl_FuncionesArchivos.EliminarArchivo(Parchivo)
		Dim VPlano As New StreamWriter(Parchivo, True, System.Text.Encoding.Default)

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

		Dim J As Integer
		Dim I As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Dim Linea As String
			Linea = ""
			I = 0
			For I = 0 To Lector.Columns.Count - 1
				If Len(Linea) > 0 Then
					Linea += ","
				End If
				Try
					Linea += CStr(Lector.Rows(J)(I))
				Catch ex As Exception

				End Try


			Next I

			VPlano.WriteLine(Linea)
			VPlano.Flush()
		Next J
		VPlano.Close()

	End Sub

	''' <summary>
	''' Permisos informe
	''' </summary>
	''' <param name="POpcion">Opción</param>
	''' <param name="PInforme">Informe</param>
	''' <relation>Negocio</relation>
	''' <returns>??? True</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function PermisosInforme(ByVal POpcion As String, ByVal PInforme As HgiInforme, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Strsql As String
		Dim POpcionI As String
		Dim POpcionF As String
		Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
		Dim dt As DataTable
		Dim j As Integer

		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim IdEdicion As Byte = Cl_VariablesGlobales.IdEdicion
		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
			IdEdicion = obj_variables_globales.IdEdicion
		End If

		POpcionI = POpcion
		POpcionF = POpcion & "9999"
		Strsql = "SELECT IdOpcion as Opcion" & vbCrLf
		Strsql += ",Descripcion" & vbCrLf
		Strsql += "FROM TblOpciones" & vbCrLf
		Strsql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
		Strsql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		Strsql += "WHERE TblUsuariosXPerfil.Usuario='" & Usuario & "'" & vbCrLf
		Strsql += "AND TblOpcXPerfil.Activado=1" & vbCrLf
		Strsql += "And  TblOpciones.OpcionPadre ='" & POpcionI & "'" & vbCrLf
		' Strsql += "And TblOpciones.IdOpcion<='" & POpcionF & "'" & vbCrLf
		Strsql += "And TblOpciones.Edicion <= " & IdEdicion & vbCrLf

		Strsql += "UNION" & vbCrLf
		Strsql += "SELECT IdOpcion as Opcion" & vbCrLf
		Strsql += ",Descripcion" & vbCrLf

		Strsql += "FROM TblOpcXUsuario" & vbCrLf
		Strsql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		Strsql += "WHERE Usuario='" & Usuario & "'" & vbCrLf
		Strsql += "AND Activado=1" & vbCrLf
		Strsql += "And TblOpciones.OpcionPadre = '" & POpcionI & "'" & vbCrLf
		'Strsql += "And TblOpciones.IdOpcion<='" & POpcionF & "'" & vbCrLf
		Strsql += "And TblOpciones.Edicion <= " & IdEdicion & vbCrLf

		dt = cmd.SelectSql(Strsql, obj_variables_globales)
		For j = 0 To dt.Rows.Count - 1
			PInforme.CboInforme.Properties.Items.Add(dt.Rows(j).Item("Descripcion"))
		Next

		Return True
	End Function


	''' <summary>
	''' Constructor de la clase
	''' </summary>
	''' <param name="PForma">Forma</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub New(PForma As Form)
		FormaP = PForma
		FuncionesBd = New Cl_FuncionesBD(FormaP)


	End Sub
	Public Sub New()
	End Sub
	''' <summary>
	''' crea opciones  de los menus para cada uno de los aplicativos
	''' </summary>
	''' <param name="aplicacion">codigo del aplicativo</param>
	''' <param name="idopcion">opcion</param>
	''' <param name="nopcion">nombre de la opcion</param>
	''' <param name="ncontrol">Nombre del boton del menu</param>
	''' <param name="nmenu">nombre del menu</param>
	''' <param name="nedicion">edicion en la cual es visible el boton</param>
	''' <param name="opcionpadre">menu dependiente o principal al cuel pertenece</param>
	''' <param name="idimagen">imagen</param>
	''' <param name="HabAuditoria">habilita la auditoria</param>
	''' <remarks></remarks>
	Private Shared Sub GeneraOpciones(ByVal aplicacion As Integer, ByVal idopcion As String, ByVal nopcion As String, ByVal ncontrol As String, ByVal nmenu As String, ByVal nedicion As Integer, ByVal ndescripcion As String, ByVal opcionpadre As String, ByVal idimagen As Integer, ByVal HabAuditoria As String,
	Optional ByVal CssOpcion As String = Nothing, Optional ByVal UrlOpcion As String = Nothing)
		Dim Opciones As OpcionesHgi = Nothing

		Opciones.Aplicacion = aplicacion
		Opciones.idOpcion = idopcion
		Opciones.nOpcion = nopcion
		Opciones.nControl = ncontrol
		Opciones.nMenu = nmenu
		Opciones.nEdicion = nedicion
		Opciones.ndescripcion = ndescripcion
		Opciones.OpcionPadre = opcionpadre
		Opciones.IdImagen = idimagen
		Opciones.HabAuditoria = HabAuditoria
		Opciones.Url = UrlOpcion
		Opciones.CssClass = CssOpcion
		CrearOpcion(Opciones)

	End Sub

End Class

