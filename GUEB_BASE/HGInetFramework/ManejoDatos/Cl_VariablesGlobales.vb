Imports System.Threading
Imports DevExpress.XtraEditors


''' <summary>
''' Objeto para la integracion entre happgi y el ERP para el manejo de las variables globales
''' </summary>
Public Class ObjVariablesGlobales
	Private servidor_sql_value As String
	Public Property servidor_sql() As String
		Get
			' Gets the property value.
			Return servidor_sql_value
		End Get
		Set(ByVal Value As String)
			' Sets the property value.
			servidor_sql_value = Value
		End Set
	End Property

	Public Property base_datos As String
	Public Property usuario_bd As String
	Public Property clave_bd As String


	Public Property lectorGlobal As New DataSet

	''' <summary>
	''' Archivo general de registro de todas las apliaciones
	''' </summary>
	''' <remarks></remarks>
	''' 
	Public Property objfrmClave As New frmClave
	Public Const archivoDeRegistro = "\Hgi.ini"
	Private XGstrBaseDatosCia As String
	Public XbaseCia As String = ""

	''' <summary>
	''' Archivo de base de daros de la compañia
	''' </summary>
	''' <remarks></remarks>
	Public Const archivoDatosCia As String = "\Hginet.dat"
	'Public Const GstrArchivoDatosCia1 As String = "\Hginet.accdb"




	''' <summary>
	''' Ruta base para la base de datos de la compañia.
	''' </summary>
	''' <remarks></remarks>
	Public Property rutaBaseCompania As String


	''' <summary>
	''' Clave para el archivo de base de datos de la compañia
	''' </summary>
	''' <remarks></remarks>
	Public Const PstrClaveCia As String = "DS920321"
	'Public Property VersionAp1 As String = "2011.2.3"






	''' <summary>
	''' Nombre del Servidor sql
	''' </summary>
	''' <remarks></remarks>

	Public Property ServidorModelo As String = ""
	''' Modo de autenticación al servidor 0=autenticacion windows 1= autenticación sql
	Public Property Compania As Integer = 1
	Public Property ModoAut As Integer = 0
	Public Property ModoAutModelo As Integer = 0

	Public Property FormatoHgiLookup As Boolean = False
	Public Property FormatoMemo As New Repository.RepositoryItemMemoExEdit

	''' <summary>
	''' Tiempo de espera en conexion
	''' </summary>
	''' <remarks></remarks>
	Public Property TiempoConexion As Integer = 0

	''' <summary>
	''' Base de datos Sql
	''' </summary>
	''' <remarks></remarks>
	''' 
	Public Property BaseDatosModelo As String = ""
	Public Property BaseDatosSql As String = ""

	Public Property BaseDatosAU As String = ""
	Public Property TablaAU1 As String = ""

	''' <summary>
	''' Id del Usuario Activo de la aplicación
	''' </summary>
	''' <remarks></remarks>
	''' 

	Public Structure StuUsuarios
		Dim Usuario As String
		'Dim Pwd As String
		Dim Nombre As String
		Dim UsuarioIni As String
		Dim FechaIngreso As Date
		Dim EstadoUsuarioActivo As Integer
		Dim Moneda As String
		Dim Vendedor As String
		Dim ExportaInformes As Byte
		Dim Procesos As Byte
		Dim OtrosUsuarios As Byte
		Dim ConsultaCosto As Boolean
	End Structure
	Public Property Usuario As StuUsuarios
	'Public Property UsuarioActivo1 As String = ""
	'Public Property UsuarioPwd1 As String = ""
	'Public Property UsuarioActivoIni1 As String = ""
	'Public Property FechaIngresoUsuario1 As Date

	'Public Property EstadoUsuarioActivo1 As Integer

	'Public Property xAnoVersion As Integer = 2015
	Public Property NroUsuarioConectados As String

	Public Property EmpresaActual As Integer
	Public Property AgnoActual As Integer = 2020
	Public Property FechaNula As Date = "1900-01-01"
	Public Property TipoPuntos As Integer
	Public Property ValorUVT As Double = 0

	Public Property PeriodoActual As Integer = 1
	Public Property MesActual As Integer = 1
	Public Property ModoActual As Byte = 0
	Public Property TitCuentaAux As String
	Public Property PlanContable As String = "TblPlanContable"
	Public Property PlanContableAux As String

	''' <summary>
	''' Variable para capturar el dato del formulario combo
	''' </summary>
	''' <remarks></remarks>
	Public Property GStrDatoCombo As String
	Public Property GStrDatoCombo2a As String

	''' <summary>
	''' Variable para el nombre de la tabla del combo
	''' </summary>
	''' <remarks></remarks>
	Public Property GStrTabla As String
	Public Property GStrCampoClave1 As String
	Public Property GStrCampoClave2 As String

	''' <summary>
	''' Formulario el cual se asigan apara cualquier operacion
	''' </summary>
	''' <remarks></remarks>
	Public Property GStrCampoDes As String


	''' <summary>
	''' Estado actual de la barra de origreso
	''' </summary>
	''' <remarks></remarks>
	Public Property EstadoBarra As Int16 = 1
	'Public Property ObjFrmBarraP As FrmProgreso

	''' <summary>
	''' Indica si muestra la barra de estado
	''' </summary>
	''' <remarks></remarks>
	Public Property MostrarBarraEstado As Boolean = True

	Public Property GStrDatoComboBusq As String

	''' <summary>
	''' Identificacion de la Aplicacion
	''' </summary>
	''' <remarks>1 Adm 2 Con 3 Nom 4 Pos 5 Mtto 6 Gan 7 Addin</remarks>
	''' 
	Public Property IdLicencia As Integer
	Public Property IdAplicativo As Integer
	Public Property IdEdicion As Integer = 1
	Public Property IdNitEmpresa As String
	Public Property IntMaestrosEnMemoria As Boolean
	Public Property MensajeHappgi As String
	'Public Property IdCompania As String

	Public Property TerminaBorradoAuditoria As Boolean = True

	Public Structure LicenciaHgiNet
		Dim SerialAplicacion As String
		Dim Licencia As Integer
		Dim Identificacion As String
		Dim Aplicativo As Integer
		Dim Edicion As Integer
		Dim Companias As Integer
		Dim Empresas As Integer
		Dim Estaciones As Integer
		Dim Accesos As Integer
		Dim Estado As Integer
	End Structure
	Public Property DatLic As LicenciaHgiNet





	Public Property Idprograma As String
	Public Property IdLicenciaEstacion As Integer





	''' <summary>
	''' Nombre de la aplicacion
	''' </summary>
	''' <remarks></remarks>
	Public Property NombreAplicacion As String

	Public Property IngresoAplicacion As Boolean = False

	Public Property NombreVersion As String
    Public Property NombreEstacion As String

    Public Property PinEstacion As String
    Public Property UsuarioBloqueado As Boolean = False
	Public Property IngresoBloqueandoUsuario As Boolean = False
	Public Property NombreProceso As String
	Public Property Resultado As String
	'Public Property gIntApl As Byte

	Public Property FormaPpal As Form
	Public Property FormaActual2 As Form
	Public Property FormaModal As Form
    Public Property PCodigo As String
    Public Property BolCrearMaestro As Boolean
    Public Property InformacionXEmpresa As Byte
	Public Property MaestrosXEmpresa As Byte
	Public Property Pasavalorcero As Byte

	'Public Property Lok As DevExpress.LookAndFeel.DefaultLookAndFeel

	' Maestros

	Public Property BolTerceroConsultaDato1A As Boolean = True
	Public Property BolProductoConsultaCodAlt As Boolean = True
	Public Property SeguridadEnCampos As Byte = 1
	Public Property BolConsultaInactivos As Boolean = True
	Public Property TipoDocGestionDocumental As String

	' Generales
	Public Property LogoEmpresa As Image
	Public Property AutoGuardar As Boolean
	Public Property GrabarAlImprimir As Boolean
	Public Property BolMaximizaConsulta As Boolean = False
	Public Property BytPermiteDatoCeroDoc As Byte
	Public Property BytPermiteDatoCeroTbl As Byte
	Public Property Label1Doc As Byte
	Public Property Label2Doc As Byte
	Public Property Label3Doc As Byte
	Public Property AgrupaSeccion1 As Boolean = True
	Public Property ModoGral As Integer
	Public Property ModoControlSerial As Integer
	Public Property BolUbicacion As Boolean
	Public Property BolFactor As Boolean
	Public Property BolPlantillaDefault As Byte
	Public Property BolLotePeso As Boolean
	Public Property BolLoteUltUbicacion As Boolean
	Public Property BolDiasLote As Boolean
	Public Property BolLoteUsuario As Boolean
	Public Property ModoHGIPrint As Integer

	'Docuentos

	Public Property Reimprimir As Boolean
	Public Property DocControlUbicacion As Boolean
	Public Property xInteresesEnTotal As Byte
	Public Property TotalizaCantidad As Boolean
	Public Property ExportarAlImprimir As Boolean
	Public Property FechaActualDoc As Byte
	Public Property DocParametro1 As String
	Public Property CodProducto As String
	Public Property CondicionTipoTercero As String
	Public Property CasoAuto As Boolean
	Public Property StrClase As String
	Public Property StrUrlProvFacturaE As String
	Public Property StrUrlRutaCloudServices As String
	Public Property ActualizoConcecutivoListaChequeo As Boolean
	Public Property StrTransaccionActual As String
	Public Property TransaccionTactil As String
	Public Property CajaPos As String
	Public Property F6ProductosSinSaldo As Boolean
    Public Property StrTerceroDocumento As String
    Public Property BolMuestraTerceroF11 As Boolean

    'Cartera
    Public Property CarteraPlazoMayor0 As Byte
	Public Property CarteraPagosSinCartera As Byte
	Public Property ValidaCupo As Integer
	Public Property CupoDependencia As Integer
	Public Property PedidosEnCartera As Integer
	Public Property BloqueoDiasXDependencia As Integer
	Public Property ControlDias As Integer
	Public Property DiasBloqueo As Integer

	'Inventarios
	Public Property IntKardexAutomatico As Integer
	Public Property ValuacionInventario As Byte
	Public Property IncluyeDescuentoEnCosto As Byte
	Public Property IntFormaCosteo As Byte
	Public Property IntCostoxLote As Byte
    Public Property IntCostoSaldoNegativo As Byte
	Public Property IntCostoxBodega As Byte



    'Ensamble
    Public Property EnsambleRecalculaPrecio As Byte
	Public Property EnsambleRecalculaCosto As Byte


	'Decimales
	Public Property DecimalesValorAdmTot As Byte
	Public Property DecimalesValorAdmDet1 As Byte

	Public Property DecimalesValorCon As Byte
	Public Property DecimalesValorNom As Byte
	Public Property DecimalesCantidad As Byte
	Public Property DecimalesPrecio As Byte
	Public Property DecimalesPorcentaje As Byte


	'Pedidos
	Public Property PedidosIniciaEnPeriodo1 As Boolean
	Public Property PedidoSoloSaldo As Boolean
	Public Property PedidoXBodega As Boolean
	Public Property PedidoXLote As Boolean
	Public Property PedidoXTalla As Boolean
	Public Property PedidoXColor As Boolean
	Public Property PedidoXSerie As Boolean
	Public Property PedidoXSerie1 As Boolean

	Public Property PedidoXDocRef As Boolean
	Public Property PedidoXVinculado As Boolean
	Public Property PedidoParcial As Boolean
	Public Property PedidoParcialSal As Boolean
	Public Property PedidoCargaCeros As Boolean
	Public Property PedidosSoloTercero As Boolean
	Public Property ControlExistenciasPedidos As Byte


	'Parametros

	Public Property TerParametro1 As String
	Public Property TerParametro2 As String
	Public Property TerParametro3 As String
	Public Property TerParametro4 As String
	Public Property TerParametro5 As String
	Public Property TerDato1 As String
	Public Property TerDato2 As String
	Public Property TerDatoN1 As String
	Public Property TerDatoN2 As String
	Public Property ProdDato1 As String
	Public Property ProdDato2 As String
	Public Property ProdDato3 As String
	Public Property ProdDato4 As String
	Public Property ProdDato5 As String
	Public Property ProdDato6 As String
	Public Property ProdDato7 As String
	Public Property ProdDato8 As String
	Public Property ProdDato9 As String
	Public Property ProdParametro1 As String
	Public Property ProdParametro2 As String
	Public Property ProdParametro3 As String
	Public Property ProdParametro4 As String
	Public Property ProdParametro5 As String
	Public Property ProdParametro6 As String
	Public Property Serie As String
	Public Property Serie1 As String
	Public Property Serie2 As String
	Public Property Serie3 As String

	Public Property SaldoXLote As Boolean
	Public Property DesLote As String

	Public Property SaldoXTalla As Boolean
	Public Property DesTalla As String

	Public Property SaldoXColor As Boolean
	Public Property DesColor As String
	Public Property DesActParametro1 As String

	Public Property SaldoXUbicacion As Boolean

	'CRM
	Public Property CRMParametro1 As String
	Public Property CRMParametro2 As String
	Public Property CRMParametro3 As String
	Public Property CRMParametro4 As String
	Public Property CRMTipoEvento As String
	Public Property CRMColorEstado As Integer
	Public Property CrmFecha1 As Boolean
	Public Property CrmFecha2 As Boolean
	Public Property CrmFecha3 As Boolean
	Public Property CrmFecha4 As Boolean
	Public Property CrmDesFecha1 As String
	Public Property CrmDesFecha2 As String
	Public Property CrmDesFecha3 As String
	Public Property CrmDesFecha4 As String

	'nomina
	Public Property TituloPlanilla As String
	Public Property MensajePlanilla As String
    Public Property VacacionesEnNomina As Byte
    Public Property VacacionesIBCParafiscales As Byte


    'Punto de Venta
    Public Property NroEstacion As String
	Public Property TipoCajon As Byte
	Public Property MostrarBanco As Boolean
	Public Property MostrarTransDoc As Boolean
	Public Property MostrarFecVen As Boolean
	Public Property ManejoMesas As Boolean
	Public Property SeparaCuentaTactil As Boolean
	Public Property PosParametro1 As String
	Public Property PosParametro2 As String
	Public Property PosParametro1Destino As Byte
	Public Property PosParametro2Destino As Byte
	Public Property AnchoImagenTactil As Integer
	Public Property AltoImagenTactil As Integer

	Enum _TipoPuerto
		Bascula = 0
		DataLogic = 1
	End Enum
	Public Structure PuertoSerial
		Dim Puerto As String
		Dim Bs As Integer
		Dim Paridad As IO.Ports.Parity
		Dim BDatos As Integer
		Dim BParada As Integer

		Dim TipoPuerto As _TipoPuerto
		Dim FactorPuerto As Integer '= 1
		Dim ComandoPesa As String '= "S11"
		Dim ComandoLector As String ' = "S08F"
		'Dim CF As Integer
	End Structure

	Public Property PuertoCajon As PuertoSerial
	Public Property PuertoBalanza As PuertoSerial
	Public Property PermiteCierreSaldo As Byte



	' Ph
	Public Property TipoIntereses As Byte = 2
	Public Property TipoManejo As Byte = 3
	Public Property TipoIncentivo As Byte = 4
	Public Property ManejoPorcentaje As Decimal = 0.1
	Public Property ModoIncentivo As Integer
	Public Property IncentivoPorcentajeDia As Decimal
	Public Property IncentivoPorcentajeFestivo As Decimal
	Public Property IncentivoProducto As String
	Public Property TipoTransaccion As Int32 = 0 'Se utiliza para luego filtrar el tipo de ConceptoNotasDIAN


	'Enum _IntPersonalizacion
	'	Ninguna = 0
	'	PH = 1
	'	EStacionDeServicio = 2
	'End Enum
	'Public Property IntPersonalizacion As _IntPersonalizacion
	' Nomina
	Public Property CCCostoLiquidacion As Byte = 1







	''' <summary>
	''' Campo actual para filtro
	''' </summary>
	''' <remarks></remarks>
	Public Property CampoActual As String
	Public Property TerceroActual As String
	Public Property BodegaActual As String
	''' <summary>
	''' Estado del periodo actual cerrado o abierto
	''' </summary>
	''' <remarks></remarks>
	Public Property EstadoPeriodo As Byte
	''' <summary>
	''' Valida los Campos del formulario antes de grabar
	''' </summary>
	''' <remarks></remarks>
	Public Property ValidaCampos As Boolean = True
	''' <summary>
	''' Variable para caracter de separacion de Fecha
	''' </summary>
	''' <remarks></remarks>
	''' 
	Public Structure CamposInf
		Dim Izquierda As Integer
		Dim Ancho As Integer
	End Structure
	Public Structure Parametro
		Dim Campo As String
		Dim Tipo As System.Data.SqlDbType
		Dim Tamamo As Integer
	End Structure
	Public Structure CamposMail
		Dim Envio As Integer
		Dim Cuenta As String
		Dim Asunto As String
		Dim Cuerpo As String
		Dim Adjunto() As String
		Dim Tercero As String

	End Structure
	Public Property ColorFActivo As System.Drawing.Color
	Public Property ColorFInactivo As System.Drawing.Color
	Public Property ColorFSoloLectura As System.Drawing.Color
	Public Property ColorFFoco As System.Drawing.Color
	Public Property ColorTActivo As System.Drawing.Color
	Public Property ColorTInactivo As System.Drawing.Color
	Public Property ColorTSoloLectura As System.Drawing.Color
	Public Property ColorTFoco As System.Drawing.Color

	'Colores de los foneos de los paneles de los maestros y documentos
	Public Property ColorFondo1 = Color.SlateGray
	Public Property ColorFondo2 = Color.WhiteSmoke

	Public Property FechaInicial As Date
	Public Property FechaFinal As Date
	'Public Property GstrCFecha As String = "'"
	Public Property PeriodosAno1 As Short
	Public Property GstrLogProceso As String
	Public Property CadenaFiltro As String 'Cadena de filtro
	Public Property BolIntegridadDatos As Boolean
	Public Property StrRelacion As String
	'ojo hacer consultas
	Public Property RetencionXProducto As Byte
	Public Property NoManejaBasesReteFteEmp As Byte
	Public Property NoManejaBasesReteIvaEmp As Byte
	Public Property BarraProgresoMensaje1 As String
	Public Property BarraProgresoMensaje2 As String
	Public Property BarraProgresoMaximo As Integer = 100
	Public Property BarraProgresoValor As Integer = 0
	Public Property BarraProgresoMostrarTiempo As Boolean
	Public Property BarraProgresoControl1 As Boolean
	Public Property trd As Thread
	Public Property trdBarra As Thread


	Public Property HayError As Boolean
	Public Property VersionSQl As String
	Public Property NroConexionesAbiertas As Integer = 0
	Public Property NroConexionesCerradas As Integer = 0
	Public Property InformacionSistema As Cl_Versiones.InformacionSistema
	Public Property InterfazEnlinea As Boolean
	Public Property BloqueoDocumentoInterfaz As Integer


	Public Property FuenteGral As System.Drawing.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
	Public Property FuenteInf As System.Drawing.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
	Public Property FuenteDoc As System.Drawing.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))

	Public Property Tamano As System.Drawing.Size = New System.Drawing.Size(0, 20)

	Public Property FormatoIValor As String = "#,###"
	Public Property FormatoICantidad As String = "#,###"
	Public Property FormatoICantidadPH As String = "#,###"
	Public Property FormatoIPrecio As String = "#,###"
	Public Property FormatoIPorcentaje As String = "0.0%"

	Public Property FormatoValorT As String = "n"
	Public Property FormatoValorD As String = "n"
	Public Property FormatoValorAT As String = "n2"
	Public Property FormatoValorAD1 As String = "n2"
	Public Property FormatoValorC As String = "n2"
	Public Property FormatoValorN As String = "n"
	Public Property FormatoVotos As String = "n2"
	Public Property FormatoPorcentaje As String = "p2"

	Public Property FormatoCantidad As String = "n2"
	Public Property FormatoCantidadA As String = "n2"
	Public Property FormatoCantidadN As String = "n2"
	Public Property FormatoCantidadPH As String = "n5"
	Public Property FormatoPrecio As String = "n0"
	Public Property FormatoFecha As String = "yy-MM-dd"
	Public Property FormatoFechaHora As String = "yy-MM-dd HH:MM"

	Public Property RutaTempo As String
	Public Property RutaDocumentos As String
	Public Property NombreInforme As String
	'Public Property FormatoIPorcentaje2 As String = "p2"
	'Public Property FormatoIPorcentaje3 As String = "p3"


	Public Property RepFormatoPorcentaje2 As Repository.RepositoryItemTextEdit
	Public Property RepFormatoPorcentaje3 As Repository.RepositoryItemTextEdit
	Public Property RepFormato2Decimales As Repository.RepositoryItemTextEdit
	Public Property RepFormatoCalculadoraV As Repository.RepositoryItemCalcEdit
	Public Property RepFormatoCalculadoraC As Repository.RepositoryItemCalcEdit
	Public Property RePFormatoValorDet As Repository.RepositoryItemTextEdit
	Public Property RePFormatoValorTot As Repository.RepositoryItemTextEdit
	Public Property RepFormatoCantidad As Repository.RepositoryItemTextEdit
	Public Property RepFormatoPrecio1 As Repository.RepositoryItemTextEdit
	Public Property RepFormatoFechaHora As Repository.RepositoryItemDateEdit
	Public Property RepFormatoVotos As Repository.RepositoryItemCalcEdit
	'FormatoCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
	'        .DisplayFormat.FormatString = Cl_VariablesGlobales.DecCantidad1
	'        .Mask.EditMask = Cl_VariablesGlobales.DecCantidad1
	'        .Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

	'    End With

	Public Property ColorIBorde As System.Drawing.Color = System.Drawing.Color.Black
	Public Property ColorITexto As System.Drawing.Color = System.Drawing.Color.Black
	Public Property ColorIFondo As System.Drawing.Color = System.Drawing.Color.White
	'Public Property ColorIFondo As System.Drawing.Color = System.Drawing.Color.Transparent
	Public Property ColorIFondoPar As System.Drawing.Color = System.Drawing.Color.WhiteSmoke
	Public Property ColorIFondoTit As System.Drawing.Color = System.Drawing.Color.Silver
	Public Property BordeTit As Integer = 28



    'Variables de alertas CRM
    Public Property RecordarCitas As Boolean = True
	Public Property TiempoRecordarCitas As Integer = 15
	Public Property TiempoTareas As Integer = 30000
	'Public Property MintDecimalesKCant As Byte = 5
	'Public Property MintDecimalesKVal As Byte = 4

	Public Property BolIngreso As Boolean = False

	''' <summary>
	''' Nomina
	''' </summary>
	''' <returns></returns>
	Public Property GintSalarioMinimo As Double
	Public Property gIntMes As Integer
	Public Property GStrConceptoBasico As String
	Public Property GIntDiasCalendario As Short
	Public Property NroSalariosTope1 As Integer = 25

End Class


''' <summary>
''' CLASE GENERAL PARA LAS VARIABLES GLOBALES
''' </summary>
''' <remarks></remarks>

Public Class Cl_VariablesGlobales

	Public Shared lectorGlobal As New DataSet

	''' <summary>
	''' Archivo general de registro de todas las apliaciones
	''' </summary>
	''' <remarks></remarks>
	''' 
	Public Shared objfrmClave As New frmClave
	Public Const archivoDeRegistro = "\Hgi.ini"
	Private XGstrBaseDatosCia As String
	Public XbaseCia As String = ""

	''' <summary>
	''' Archivo de base de daros de la compañia
	''' </summary>
	''' <remarks></remarks>
	Public Const archivoDatosCia As String = "\Hginet.dat"
	'Public Const GstrArchivoDatosCia1 As String = "\Hginet.accdb"




	''' <summary>
	''' Ruta base para la base de datos de la compañia.
	''' </summary>
	''' <remarks></remarks>
	Public Shared rutaBaseCompania As String


	''' <summary>
	''' Clave para el archivo de base de datos de la compañia
	''' </summary>
	''' <remarks></remarks>
	Public Const PstrClaveCia As String = "DS920321"
	'Public Shared VersionAp1 As String = "2011.2.3"






	''' <summary>
	''' Nombre del Servidor sql
	''' </summary>
	''' <remarks></remarks>
	Public Shared ServidorSQL As String = ""
	Public Shared ServidorModelo As String = ""
	''' Modo de autenticación al servidor 0=autenticacion windows 1= autenticación sql
	Public Shared Compania As Integer = 1
	Public Shared ModoAut As Integer = 0
	Public Shared ModoAutModelo As Integer = 0
	Public Shared UsrSql As String = ""
	Public Shared PwdSql As String = ""
	Public Shared FormatoHgiLookup As Boolean = False
	Public Shared FormatoMemo As New Repository.RepositoryItemMemoExEdit

	''' <summary>
	''' Tiempo de espera en conexion
	''' </summary>
	''' <remarks></remarks>
	Public Shared TiempoConexion As Integer = 0

	''' <summary>
	''' Base de datos Sql
	''' </summary>
	''' <remarks></remarks>
	''' 
	Public Shared BaseDatosModelo As String = ""
	Public Shared BaseDatosSql As String = ""

	Public Shared BaseDatosAU As String = ""
	Public Shared TablaAU1 As String = ""

	''' <summary>
	''' Id del Usuario Activo de la aplicación
	''' </summary>
	''' <remarks></remarks>
	''' 

	Public Structure StuUsuarios
		Dim Usuario As String
		'Dim Pwd As String
		Dim Nombre As String
		Dim UsuarioIni As String
		Dim FechaIngreso As Date
		Dim EstadoUsuarioActivo As Integer
		Dim Moneda As String
		Dim Vendedor As String
		Dim ExportaInformes As Byte
		Dim Procesos As Byte
		Dim OtrosUsuarios As Byte
		Dim ConsultaCosto As Boolean
	End Structure
	Public Shared Usuario As StuUsuarios
	'Public Shared UsuarioActivo1 As String = ""
	'Public Shared UsuarioPwd1 As String = ""
	'Public Shared UsuarioActivoIni1 As String = ""
	'Public Shared FechaIngresoUsuario1 As Date

	'Public Shared EstadoUsuarioActivo1 As Integer

	'Public Shared xAnoVersion As Integer = 2015
	Public Shared NroUsuarioConectados As String

	Public Shared EmpresaActual As Integer
	Public Shared AgnoActual As Integer = 2020
	Public Shared FechaNula As Date = "1900-01-01"
	Public Shared WithEvents FmtMemo As New Repository.RepositoryItemMemoExEdit
	Public Shared WithEvents FmtFecha As New Repository.RepositoryItemDateEdit()
	Public Shared TipoPuntos As Integer
	Public Shared ValorUVT As Double = 0

	Public Shared PeriodoActual As Integer = 1
	Public Shared MesActual As Integer = 1
	Public Shared ModoActual As Byte = 0
	Public Shared TitCuentaAux As String
	Public Shared PlanContable As String = "TblPlanContable"
	Public Shared PlanContableAux As String

	''' <summary>
	''' Variable para capturar el dato del formulario combo
	''' </summary>
	''' <remarks></remarks>
	Public Shared GStrDatoCombo As String
	Public Shared GStrDatoCombo2a As String

	''' <summary>
	''' Variable para el nombre de la tabla del combo
	''' </summary>
	''' <remarks></remarks>
	Public Shared GStrTabla As String
	Public Shared GStrCampoClave1 As String
	Public Shared GStrCampoClave2 As String

	''' <summary>
	''' Formulario el cual se asigan apara cualquier operacion
	''' </summary>
	''' <remarks></remarks>
	Public Shared GStrCampoDes As String


	''' <summary>
	''' Estado actual de la barra de origreso
	''' </summary>
	''' <remarks></remarks>
	Public Shared EstadoBarra As Int16 = 1
	'Public Shared ObjFrmBarraP As FrmProgreso

	''' <summary>
	''' Indica si muestra la barra de estado
	''' </summary>
	''' <remarks></remarks>
	Public Shared MostrarBarraEstado As Boolean = True

	Public Shared GStrDatoComboBusq As String

	''' <summary>
	''' Identificacion de la Aplicacion
	''' </summary>
	''' <remarks>1 Adm 2 Con 3 Nom 4 Pos 5 Mtto 6 Gan 7 Addin</remarks>
	''' 
	Public Shared IdLicencia As Integer
	Public Shared IdAplicativo As Integer
	Public Shared IdEdicion As Integer = 1
	Public Shared IdNitEmpresa As String
	Public Shared IntMaestrosEnMemoria As Boolean
	Public Shared MensajeHappgi As String
	'Public Shared IdCompania As String

	Public Shared TerminaBorradoAuditoria As Boolean = True

	Public Structure LicenciaHgiNet
		Dim SerialAplicacion As String
		Dim Licencia As Integer
		Dim Identificacion As String
		Dim Aplicativo As Integer
		Dim Edicion As Integer
		Dim Companias As Integer
		Dim Empresas As Integer
		Dim Estaciones As Integer
		Dim Accesos As Integer
		Dim Estado As Integer
		Dim FechaRegistro As Date
	End Structure
	Public Shared DatLic As LicenciaHgiNet





	Public Shared Idprograma As String
	Public Shared IdLicenciaEstacion As Integer





	''' <summary>
	''' Nombre de la aplicacion
	''' </summary>
	''' <remarks></remarks>
	Public Shared NombreAplicacion As String

	Public Shared IngresoAplicacion As Boolean = False

	Public Shared NombreVersion As String
    Public Shared NombreEstacion As String
    Public Shared PinEstacion As String
    Public Shared UsuarioBloqueado As Boolean = False
	Public Shared IngresoBloqueandoUsuario As Boolean = False
	Public Shared NombreProceso As String
	Public Shared Resultado As String
	'Public Shared gIntApl As Byte

	Public Shared FormaPpal As Form
	Public Shared FormaActual2 As Form
	Public Shared FormaModal As Form
    Public Shared PCodigo As String
    Public Shared BolCrearMaestro As Boolean
    Public Shared InformacionXEmpresa As Byte
	Public Shared MaestrosXEmpresa As Byte
	Public Shared Pasavalorcero As Byte

	'Public Shared Lok As DevExpress.LookAndFeel.DefaultLookAndFeel

	' Maestros

	Public Shared BolTerceroConsultaDato1A As Boolean = True
	Public Shared BolProductoConsultaCodAlt As Boolean = True
	Public Shared SeguridadEnCampos As Byte = 1
	Public Shared BolConsultaInactivos As Boolean = True
	Public Shared TipoDocGestionDocumental As String

	' Generales
	Public Shared LogoEmpresa As Image
	Public Shared AutoGuardar As Boolean
	Public Shared GrabarAlImprimir As Boolean
	Public Shared BolMaximizaConsulta As Boolean = False
	Public Shared BytPermiteDatoCeroDoc As Byte
	Public Shared BytPermiteDatoCeroTbl As Byte
	Public Shared Label1Doc As Byte
	Public Shared Label2Doc As Byte
	Public Shared Label3Doc As Byte
	Public Shared AgrupaSeccion1 As Boolean = True
	Public Shared ModoGral As Integer
	Public Shared ModoControlSerial As Integer
	Public Shared BolUbicacion As Boolean
	Public Shared BolFactor As Boolean
	Public Shared BolPlantillaDefault As Byte
	Public Shared BolLotePeso As Boolean
	Public Shared BolLoteUltUbicacion As Boolean
	Public Shared BolDiasLote As Boolean
	Public Shared BolLoteUsuario As Boolean
	Public Shared ModoHGIPrint As Integer

	'Docuentos

	Public Shared Reimprimir As Boolean
	Public Shared DocControlUbicacion As Boolean
	Public Shared xInteresesEnTotal As Byte
	Public Shared TotalizaCantidad As Boolean
	Public Shared ExportarAlImprimir As Boolean
	Public Shared FechaActualDoc As Byte
	Public Shared DocParametro1 As String
	Public Shared CodProducto As String
	Public Shared CondicionTipoTercero As String
	Public Shared CasoAuto As Boolean
	Public Shared StrClase As String
	Public Shared StrUrlProvFacturaE As String
	Public Shared StrUrlRutaCloudServices As String
	Public Shared ActualizoConcecutivoListaChequeo As Boolean
	Public Shared StrTransaccionActual As String
	Public Shared TransaccionTactil As String
	Public Shared CajaPos As String
	Public Shared F6ProductosSinSaldo As Boolean
    Public Shared StrTerceroDocumento As String
    Public Shared BolMuestraTerceroF11 As Boolean

    'Cartera
    Public Shared CarteraPlazoMayor0 As Byte
	Public Shared CarteraPagosSinCartera As Byte
	Public Shared ValidaCupo As Integer
	Public Shared CupoDependencia As Integer
	Public Shared PedidosEnCartera As Integer
	Public Shared BloqueoDiasXDependencia As Integer
	Public Shared ControlDias As Integer
	Public Shared DiasBloqueo As Integer

	'Inventarios
	Public Shared IntKardexAutomatico As Integer
	Public Shared ValuacionInventario As Byte
	Public Shared IncluyeDescuentoEnCosto As Byte
	Public Shared IntFormaCosteo As Byte
	Public Shared IntCostoxLote As Byte
    Public Shared IntCostoSaldoNegativo As Byte
	Public Shared CostoXBodega As Byte



    'Ensamble
    Public Shared EnsambleRecalculaPrecio As Byte
	Public Shared EnsambleRecalculaCosto As Byte


	'Decimales
	Public Shared DecimalesValorAdmTot As Byte
	Public Shared DecimalesValorAdmDet1 As Byte

	Public Shared DecimalesValorCon As Byte
	Public Shared DecimalesValorNom As Byte
	Public Shared DecimalesCantidad As Byte
	Public Shared DecimalesPrecio As Byte
	Public Shared DecimalesPorcentaje As Byte


	'Pedidos
	Public Shared PedidosIniciaEnPeriodo1 As Boolean
	Public Shared PedidoSoloSaldo As Boolean
	Public Shared PedidoXBodega As Boolean
	Public Shared PedidoXLote As Boolean
	Public Shared PedidoXTalla As Boolean
	Public Shared PedidoXColor As Boolean
	Public Shared PedidoXSerie As Boolean
	Public Shared PedidoXSerie1 As Boolean

	Public Shared PedidoXDocRef As Boolean
	Public Shared PedidoXVinculado As Boolean
	Public Shared PedidoParcial As Boolean
	Public Shared PedidoParcialSal As Boolean
	Public Shared PedidoCargaCeros As Boolean
	Public Shared PedidosSoloTercero As Boolean
	Public Shared ControlExistenciasPedidos As Byte


	'Parametros

	Public Shared TerParametro1 As String
	Public Shared TerParametro2 As String
	Public Shared TerParametro3 As String
	Public Shared TerParametro4 As String
	Public Shared TerParametro5 As String
	Public Shared TerDato1 As String
	Public Shared TerDato2 As String
	Public Shared TerDatoN1 As String
	Public Shared TerDatoN2 As String
	Public Shared ProdDato1 As String
	Public Shared ProdDato2 As String
	Public Shared ProdDato3 As String
	Public Shared ProdDato4 As String
	Public Shared ProdDato5 As String
	Public Shared ProdDato6 As String
	Public Shared ProdDato7 As String
	Public Shared ProdDato8 As String
	Public Shared ProdDato9 As String
	Public Shared ProdParametro1 As String
	Public Shared ProdParametro2 As String
	Public Shared ProdParametro3 As String
	Public Shared ProdParametro4 As String
	Public Shared ProdParametro5 As String
	Public Shared ProdParametro6 As String
	Public Shared Serie As String
	Public Shared Serie1 As String
	Public Shared Serie2 As String
	Public Shared Serie3 As String

	Public Shared SaldoXLote As Boolean
	Public Shared DesLote As String

	Public Shared SaldoXTalla As Boolean
	Public Shared DesTalla As String

	Public Shared SaldoXColor As Boolean
	Public Shared DesColor As String
	Public Shared DesActParametro1 As String

	Public Shared SaldoXUbicacion As Boolean

	'CRM
	Public Shared CRMParametro1 As String
	Public Shared CRMParametro2 As String
	Public Shared CRMParametro3 As String
	Public Shared CRMParametro4 As String
	Public Shared CRMTipoEvento As String
	Public Shared CRMColorEstado As Integer
	Public Shared CrmFecha1 As Boolean
	Public Shared CrmFecha2 As Boolean
	Public Shared CrmFecha3 As Boolean
	Public Shared CrmFecha4 As Boolean
	Public Shared CrmDesFecha1 As String
	Public Shared CrmDesFecha2 As String
	Public Shared CrmDesFecha3 As String
	Public Shared CrmDesFecha4 As String

	'nomina
	Public Shared TituloPlanilla As String
	Public Shared MensajePlanilla As String
    Public Shared VacacionesEnNomina As Byte
    Public Shared VacacionesIBCParafiscales As Byte


    'Punto de Venta
    Public Shared NroEstacion As String
	Public Shared TipoCajon As Byte
	Public Shared MostrarBanco As Boolean
	Public Shared MostrarTransDoc As Boolean
	Public Shared MostrarFecVen As Boolean
	Public Shared ManejoMesas As Boolean
	Public Shared SeparaCuentaTactil As Boolean
	Public Shared PosParametro1 As String
	Public Shared PosParametro2 As String
	Public Shared PosParametro1Destino As Byte
	Public Shared PosParametro2Destino As Byte
	Public Shared AnchoImagenTactil As Integer
	Public Shared AltoImagenTactil As Integer

	Enum _TipoPuerto
		Bascula = 0
		DataLogic = 1
	End Enum
	Public Structure PuertoSerial
		Dim Puerto As String
		Dim Bs As Integer
		Dim Paridad As IO.Ports.Parity
		Dim BDatos As Integer
		Dim BParada As Integer

		Dim TipoPuerto As _TipoPuerto
		Dim FactorPuerto As Integer '= 1
		Dim ComandoPesa As String '= "S11"
		Dim ComandoLector As String ' = "S08F"
		'Dim CF As Integer
	End Structure

	Public Shared PuertoCajon As PuertoSerial
	Public Shared PuertoBalanza As PuertoSerial
	Public Shared PermiteCierreSaldo As Byte



	' Ph
	Public Shared TipoIntereses As Byte = 2
	Public Shared TipoManejo As Byte = 3
	Public Shared TipoIncentivo As Byte = 4
	Public Shared ManejoPorcentaje As Decimal = 0.1
	Public Shared ModoIncentivo As Integer
	Public Shared IncentivoPorcentajeDia As Decimal
	Public Shared IncentivoPorcentajeFestivo As Decimal
	Public Shared IncentivoProducto As String
	Public Shared OperacionIncentivo As Integer
	Public Shared TipoTransaccion As Int32 = 0 'Se utiliza para luego filtrar el tipo de ConceptoNotasDIAN


	Enum _IntPersonalizacion
		Ninguna = 0
		PH = 1
		EStacionDeServicio = 2
	End Enum
	Public Shared IntPersonalizacion As _IntPersonalizacion
	' Nomina
	Public Shared CCCostoLiquidacion As Byte = 1







	''' <summary>
	''' Campo actual para filtro
	''' </summary>
	''' <remarks></remarks>
	Public Shared CampoActual As String
	Public Shared TerceroActual As String
	Public Shared BodegaActual As String
	''' <summary>
	''' Estado del periodo actual cerrado o abierto
	''' </summary>
	''' <remarks></remarks>
	Public Shared EstadoPeriodo As Byte
	''' <summary>
	''' Valida los Campos del formulario antes de grabar
	''' </summary>
	''' <remarks></remarks>
	Public Shared ValidaCampos As Boolean = True
	''' <summary>
	''' Variable para caracter de separacion de Fecha
	''' </summary>
	''' <remarks></remarks>
	''' 
	Public Structure CamposInf
		Dim Izquierda As Integer
		Dim Ancho As Integer
	End Structure
	Public Structure Parametro
		Dim Campo As String
		Dim Tipo As System.Data.SqlDbType
		Dim Tamamo As Integer
	End Structure
	Public Structure CamposMail
		Dim Envio As Integer
		Dim Cuenta As String
		Dim Asunto As String
		Dim Cuerpo As String
		Dim Adjunto() As String
		Dim Tercero As String

	End Structure
	Public Shared ColorFActivo As System.Drawing.Color
	Public Shared ColorFInactivo As System.Drawing.Color
	Public Shared ColorFSoloLectura As System.Drawing.Color
	Public Shared ColorFFoco As System.Drawing.Color
	Public Shared ColorTActivo As System.Drawing.Color
	Public Shared ColorTInactivo As System.Drawing.Color
	Public Shared ColorTSoloLectura As System.Drawing.Color
	Public Shared ColorTFoco As System.Drawing.Color

	'Colores de los foneos de los paneles de los maestros y documentos
	Public Shared ColorFondo1 = Color.SlateGray
	Public Shared ColorFondo2 = Color.WhiteSmoke

	Public Shared FechaInicial As Date
	Public Shared FechaFinal As Date
	'Public Shared GstrCFecha As String = "'"
	Public Shared PeriodosAno1 As Short
	Public Shared GstrLogProceso As String
	Public Shared CadenaFiltro As String 'Cadena de filtro
	Public Shared BolIntegridadDatos As Boolean
	Public Shared StrRelacion As String
	'ojo hacer consultas
	Public Shared RetencionXProducto As Byte
	Public Shared NoManejaBasesReteFteEmp As Byte
	Public Shared NoManejaBasesReteIvaEmp As Byte
	Public Shared BarraProgresoMensaje1 As String
	Public Shared BarraProgresoMensaje2 As String
	Public Shared BarraProgresoMaximo As Integer = 100
	Public Shared BarraProgresoValor As Integer = 0
	Public Shared BarraProgresoMostrarTiempo As Boolean
	Public Shared BarraProgresoControl1 As Boolean
	Public Shared trd As Thread
	Public Shared trdBarra As Thread


	Public Shared HayError As Boolean
	Public Shared VersionSQl As String
	Public Shared NroConexionesAbiertas As Integer = 0
	Public Shared NroConexionesCerradas As Integer = 0
	Public Shared InformacionSistema As Cl_Versiones.InformacionSistema
	Public Shared InterfazEnlinea As Boolean
	Public Shared BloqueoDocumentoInterfaz As Integer


	Public Shared FuenteGral As System.Drawing.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
	Public Shared FuenteInf As System.Drawing.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
	Public Shared FuenteDoc As System.Drawing.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))

	Public Shared Tamano As System.Drawing.Size = New System.Drawing.Size(0, 20)

	Public Shared FormatoIValor As String = "#,###"
	Public Shared FormatoICantidad As String = "#,###"
	Public Shared FormatoICantidadPH As String = "#,###"
	Public Shared FormatoIPrecio As String = "#,###"
	Public Shared FormatoIPorcentaje As String = "0.0%"

	Public Shared FormatoValorT As String = "n"
	Public Shared FormatoValorD As String = "n"
	Public Shared FormatoValorAT As String = "n2"
	Public Shared FormatoValorAD1 As String = "n2"
	Public Shared FormatoValorC As String = "n2"
	Public Shared FormatoValorN As String = "n"
	Public Shared FormatoVotos As String = "n2"
	Public Shared FormatoPorcentaje As String = "p2"

	Public Shared FormatoCantidad As String = "n2"
	Public Shared FormatoCantidadA As String = "n2"
	Public Shared FormatoCantidadN As String = "n2"
	Public Shared FormatoCantidadPH As String = "n5"
	Public Shared FormatoPrecio As String = "n0"
	Public Shared FormatoFecha As String = "yy-MM-dd"
	Public Shared FormatoFechaHora As String = "yy-MM-dd HH:MM"

	Public Shared RutaTempo As String
	Public Shared RutaDocumentos As String
	Public Shared NombreInforme As String
	'Public Shared FormatoIPorcentaje2 As String = "p2"
	'Public Shared FormatoIPorcentaje3 As String = "p3"


	Public Shared RepFormatoPorcentaje2 As Repository.RepositoryItemTextEdit
	Public Shared RepFormatoPorcentaje3 As Repository.RepositoryItemTextEdit
	Public Shared RepFormato2Decimales As Repository.RepositoryItemTextEdit
	Public Shared RepFormatoCalculadoraV As Repository.RepositoryItemCalcEdit
	Public Shared RepFormatoCalculadoraC As Repository.RepositoryItemCalcEdit
	Public Shared RePFormatoValorDet As Repository.RepositoryItemTextEdit
	Public Shared RePFormatoValorTot As Repository.RepositoryItemTextEdit
	Public Shared RepFormatoCantidad As Repository.RepositoryItemTextEdit
	Public Shared RepFormatoPrecio1 As Repository.RepositoryItemTextEdit
	Public Shared RepFormatoFechaHora As Repository.RepositoryItemDateEdit
	Public Shared RepFormatoVotos As Repository.RepositoryItemCalcEdit
	'FormatoCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
	'        .DisplayFormat.FormatString = Cl_VariablesGlobales.DecCantidad1
	'        .Mask.EditMask = Cl_VariablesGlobales.DecCantidad1
	'        .Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

	'    End With

	Public Shared ColorIBorde As System.Drawing.Color = System.Drawing.Color.Black
	Public Shared ColorITexto As System.Drawing.Color = System.Drawing.Color.Black
	Public Shared ColorIFondo As System.Drawing.Color = System.Drawing.Color.White
	'Public Shared ColorIFondo As System.Drawing.Color = System.Drawing.Color.Transparent
	Public Shared ColorIFondoPar As System.Drawing.Color = System.Drawing.Color.WhiteSmoke
	Public Shared ColorIFondoTit As System.Drawing.Color = System.Drawing.Color.Silver
	Public Shared BordeTit As Integer = 28



	'Variables de alertas CRM
	Public Shared RecordarCitas As Boolean = True
	Public Shared TiempoRecordarCitas As Integer = 15
	Public Shared TiempoTareas As Integer = 30000
	'Public Shared MintDecimalesKCant As Byte = 5
	'Public Shared MintDecimalesKVal As Byte = 4

	Public Shared BolIngreso As Boolean = False
	Public Shared TipoAnexo(0) As Integer






	Public Shared Function RetornaSql(ByVal Pstrsql As String, Optional Pmensaje As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object
		Dim cmd As New Cl_EjecutarSQL
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL(obj_variables_globales)
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		Try
			If IdAplicativo = 10 Or IdAplicativo = 11 Or (IdAplicativo >= 23 And IdAplicativo < 30) Then
				Pmensaje = False
			End If
			RetornaSql = cmd.SelectSqlString(Pstrsql, Pmensaje, obj_variables_globales)
		Catch ex As Exception
			RetornaSql = 0
		End Try
		cmd = Nothing

	End Function
	'Public Shared Function RetornaSql(ByVal Pstrsql As String, ByVal obj_variables_globales As ObjVariablesGlobales) As Object
	'	Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
	'	Try
	'		'If Cl_VariablesGlobales.IdAplicativo = 10 Or Cl_VariablesGlobales.IdAplicativo = 11 Then
	'		'	Pmensaje = False
	'		'End If
	'		RetornaSql = cmd.SelectSqlString(Pstrsql, False)
	'	Catch ex As Exception
	'		RetornaSql = 0
	'	End Try
	'	cmd = Nothing

	'End Function

	Public Shared Function RetornaSqlMaster(ByVal Pstrsql As String, Optional Pmensaje As Boolean = True) As Object
		Dim cmd As New Cl_EjecutarSQL(4)
		Try
			RetornaSqlMaster = cmd.SelectSqlString(Pstrsql, Pmensaje)
		Catch ex As Exception
			RetornaSqlMaster = 0
		End Try
		cmd = Nothing

	End Function
	Public Shared Function RetornaSqlDataTable(ByVal Pstrsql As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable
		Dim cmd As New Cl_EjecutarSQL
		'Validacion Happgi		
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If
		Try
			RetornaSqlDataTable = cmd.SelectSql(Pstrsql, obj_variables_globales)
		Catch ex As Exception
			RetornaSqlDataTable = Nothing
		End Try
		cmd = Nothing


	End Function
	Public Shared Function TarIvaTarifa(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim IvaGeneral As Double
		IvaGeneral = (Cl_FuncionesBD.GetIvaTarifa(Cl_FuncionesBD.GetEmpresaCampoString("StrIvaGeneral", obj_variables_globales), obj_variables_globales))
		Return IvaGeneral
	End Function


End Class
