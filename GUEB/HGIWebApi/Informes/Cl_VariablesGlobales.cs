using System;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;

public class Cl_VariablesGlobales
{
    /*JAFM
    static Cl_VariablesGlobales()
    {
        FmtMemo = new Repository.RepositoryItemMemoExEdit();
        FmtFecha = new Repository.RepositoryItemDateEdit();
    }
    */

    public static DataSet lectorGlobal = new DataSet();

    /// <summary>
	/// Archivo general de registro de todas las apliaciones
	/// </summary>
	/// <remarks></remarks>
    //JAFM public static frmClave objfrmClave = new frmClave();
    public const string archivoDeRegistro = @"\Hgi.ini";
    //JAFM private string XGstrBaseDatosCia;
    public string XbaseCia = "";

    /// <summary>
	/// Archivo de base de daros de la compañia
	/// </summary>
	/// <remarks></remarks>
    public const string archivoDatosCia = @"\Hginet.dat";
    // Public Const GstrArchivoDatosCia1 As String = "\Hginet.accdb"




    /// <summary>
	/// Ruta base para la base de datos de la compañia.
	/// </summary>
	/// <remarks></remarks>
    public static string rutaBaseCompania;


    /// <summary>
	/// Clave para el archivo de base de datos de la compañia
	/// </summary>
	/// <remarks></remarks>
    public const string PstrClaveCia = "DS920321";
    // Public Shared VersionAp1 As String = "2011.2.3"






    /// <summary>
	/// Nombre del Servidor sql
	/// </summary>
	/// <remarks></remarks>
    public static string ServidorSQL = "";
    public static string ServidorModelo = "";
    /// Modo de autenticación al servidor 0=autenticacion windows 1= autenticación sql
    public static int Compania = 1;
    public static int ModoAut = 0;
    public static int ModoAutModelo = 0;
    public static string UsrSql = "";
    public static string PwdSql = "";
    public static bool FormatoHgiLookup = false;
    //JAFM public static Repository.RepositoryItemMemoExEdit FormatoMemo = new Repository.RepositoryItemMemoExEdit();

    /// <summary>
	/// Tiempo de espera en conexion
	/// </summary>
	/// <remarks></remarks>
    public static int TiempoConexion = 0;

    /// <summary>
	/// Base de datos Sql
	/// </summary>
	/// <remarks></remarks>
    public static string BaseDatosModelo = "";
    public static string BaseDatosSql = "";
    public static string BaseDatosAU = "";
    public static string TablaAU1 = "";

    /// <summary>
	/// Id del Usuario Activo de la aplicación
	/// </summary>
	/// <remarks></remarks>

    public partial struct StuUsuarios
    {
        public string Usuario;
        // Dim Pwd As String
        public string Nombre;
        public string UsuarioIni;
        public DateTime FechaIngreso;
        public int EstadoUsuarioActivo;
        public string Moneda;
        public string Vendedor;
        public byte ExportaInformes;
        public byte Procesos;
        public byte OtrosUsuarios;
        public bool ConsultaCosto;
    }

    public static StuUsuarios Usuario;
    // Public Shared UsuarioActivo1 As String = ""
    // Public Shared UsuarioPwd1 As String = ""
    // Public Shared UsuarioActivoIni1 As String = ""
    // Public Shared FechaIngresoUsuario1 As Date

    // Public Shared EstadoUsuarioActivo1 As Integer

    // Public Shared xAnoVersion As Integer = 2015
    public static string NroUsuarioConectados;
    public static int EmpresaActual;
    public static int AgnoActual = 2018;
    public static DateTime FechaNula = Convert.ToDateTime("1900-01-01");
    //JAFM private static Repository.RepositoryItemMemoExEdit _FmtMemo;

    /*//JAFM 
    public static Repository.RepositoryItemMemoExEdit FmtMemo
    {
    [MethodImpl(MethodImplOptions.Synchronized)]
    get
    {
        return _FmtMemo;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    set
    {
        _FmtMemo = value;
    }
    }
    
    private static Repository.RepositoryItemDateEdit _FmtFecha;

    public static Repository.RepositoryItemDateEdit FmtFecha
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            return _FmtFecha;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            _FmtFecha = value;
        }
    }
    */
    public static int TipoPuntos;
    public static int PeriodoActual = 1;
    public static int MesActual = 1;
    public static byte ModoActual = 0;
    public static string TitCuentaAux;
    public static string PlanContable = "TblPlanContable";
    public static string PlanContableAux;

    /// <summary>
    /// Variable para capturar el dato del formulario combo
    /// </summary>
    /// <remarks></remarks>
    public static string GStrDatoCombo;
    public static string GStrDatoCombo2a;

    /// <summary>
    /// Variable para el nombre de la tabla del combo
    /// </summary>
    /// <remarks></remarks>
    public static string GStrTabla;
    public static string GStrCampoClave1;
    public static string GStrCampoClave2;

    /// <summary>
    /// Formulario el cual se asigan apara cualquier operacion
    /// </summary>
    /// <remarks></remarks>
    public static string GStrCampoDes;


    /// <summary>
    /// Estado actual de la barra de origreso
    /// </summary>
    /// <remarks></remarks>
    public static short EstadoBarra = 1;
    // Public Shared ObjFrmBarraP As FrmProgreso

    /// <summary>
    /// Indica si muestra la barra de estado
    /// </summary>
    /// <remarks></remarks>
    public static bool MostrarBarraEstado = true;
    public static string GStrDatoComboBusq;

    /// <summary>
    /// Identificacion de la Aplicacion
    /// </summary>
    /// <remarks>1 Adm 2 Con 3 Nom 4 Pos 5 Mtto 6 Gan 7 Addin</remarks>
    public static int IdLicencia;
    public static int IdAplicativo;
    public static int IdEdicion = 1;
    public static string IdNitEmpresa;
    public static bool IntMaestrosEnMemoria;
    // Public Shared IdCompania As String

    public static bool TerminaBorradoAuditoria = true;

    public partial struct LicenciaHgiNet
    {
        public string SerialAplicacion;
        public int Licencia;
        public string Identificacion;
        public int Aplicativo;
        public int Edicion;
        public int Companias;
        public int Empresas;
        public int Estaciones;
        public int Accesos;
        public int Estado;
    }

    public static LicenciaHgiNet DatLic;
    public static string Idprograma;
    public static int IdLicenciaEstacion;





    /// <summary>
    /// Nombre de la aplicacion
    /// </summary>
    /// <remarks></remarks>
    public static string NombreAplicacion;
    public static bool IngresoAplicacion = false;
    public static string NombreVersion;
    public static string NombreEstacion;
    public static bool UsuarioBloqueado = false;
    public static bool IngresoBloqueandoUsuario = false;
    public static string NombreProceso;
    public static string Resultado;
    // Public Shared gIntApl As Byte

    /*//JAFM 
    public static Form FormaPpal;
    public static Form FormaActual2;
    public static Form FormaModal;
    */
    public static string PCodigo;
    // Public Shared Lok As DevExpress.LookAndFeel.DefaultLookAndFeel

    // Maestros

    public static bool BolTerceroConsultaDato1A = true;
    public static bool BolProductoConsultaCodAlt = true;
    public static byte SeguridadEnCampos = 1;
    public static bool BolConsultaInactivos = true;

    // Generales
    //JAFM public static Image LogoEmpresa;
    public static bool AutoGuardar;
    public static bool GrabarAlImprimir;
    public static bool BolMaximizaConsulta = false;
    public static byte BytPermiteDatoCeroDoc;
    public static byte BytPermiteDatoCeroTbl;
    public static byte Label1Doc;
    public static byte Label2Doc;
    public static byte Label3Doc;
    public static bool AgrupaSeccion1 = true;
    public static int ModoGral;
    public static int ModoControlSerial;
    public static bool BolUbicacion;
    public static bool BolFactor;
    public static byte BolPlantillaDefault;
    public static bool BolLotePeso;
    public static bool BolLoteUltUbicacion;
    public static bool BolDiasLote;
    public static bool BolLoteUsuario;

    // Docuentos

    public static bool Reimprimir;
    public static bool DocControlUbicacion;
    public static byte xInteresesEnTotal;
    public static bool TotalizaCantidad;
    public static bool ExportarAlImprimir;
    public static byte FechaActualDoc;
    public static string DocParametro1;
    public static string CodProducto;
    public static string CondicionTipoTercero;
    public static bool CasoAuto;
    public static string StrClase;
    public static string StrUrlProvFacturaE;
    public static string StrUrlRutaCloudServices;
    public static bool ActualizoConcecutivoListaChequeo;

    // Cartera
    public static byte CarteraPlazoMayor0;
    public static byte CarteraPagosSinCartera;


    // Inventarios
    public static int IntKardexAutomatico;
    public static byte ValuacionInventario;
    public static byte IncluyeDescuentoEnCosto;
    public static byte IntFormaCosteo;
    public static byte IntCostoxLote;



    // Ensamble
    public static byte EnsambleRecalculaPrecio;
    public static byte EnsambleRecalculaCosto;


    // Decimales
    public static byte DecimalesValorAdmTot;
    public static byte DecimalesValorAdmDet1;
    public static byte DecimalesValorCon;
    public static byte DecimalesValorNom;
    public static byte DecimalesCantidad;
    public static byte DecimalesPrecio;
    public static byte DecimalesPorcentaje;


    // Pedidos
    public static bool PedidosIniciaEnPeriodo1;
    public static bool PedidoSoloSaldo;
    public static bool PedidoXBodega;
    public static bool PedidoXLote;
    public static bool PedidoXTalla;
    public static bool PedidoXColor;
    public static bool PedidoXSerie;
    public static bool PedidoXSerie1;
    public static bool PedidoXDocRef;
    public static bool PedidoXVinculado;
    public static bool PedidoParcial;
    public static bool PedidoParcialSal;
    public static bool PedidoCargaCeros;
    public static bool PedidosSoloTercero;
    public static byte ControlExistenciasPedidos;


    // Parametros

    public static string TerParametro1;
    public static string TerParametro2;
    public static string TerParametro3;
    public static string TerParametro4;
    public static string TerParametro5;
    public static string TerDato1;
    public static string TerDato2;
    public static string TerDatoN1;
    public static string TerDatoN2;
    public static string ProdDato1;
    public static string ProdParametro1;
    public static string ProdParametro2;
    public static string ProdParametro3;
    public static string ProdParametro4;
    public static string ProdParametro5;
    public static string ProdParametro6;
    public static string Serie;
    public static string Serie1;
    public static string Serie2;
    public static string Serie3;
    public static bool SaldoXLote;
    public static string DesLote;
    public static bool SaldoXTalla;
    public static string DesTalla;
    public static bool SaldoXColor;
    public static string DesColor;
    public static string DesActParametro1;

    // CRM
    public static string CRMParametro1;
    public static string CRMParametro2;
    public static string CRMParametro3;
    public static string CRMTipoEvento;
    public static int CRMColorEstado;
    public static bool CrmFecha1;
    public static bool CrmFecha2;
    public static bool CrmFecha3;
    public static bool CrmFecha4;
    public static string CrmDesFecha1;
    public static string CrmDesFecha2;
    public static string CrmDesFecha3;
    public static string CrmDesFecha4;

    // nomina
    public static string TituloPlanilla;
    public static string MensajePlanilla;
    public static byte VacacionesEnNomina;


    // Punto de Venta
    public static string NroEstacion;
    public static byte TipoCajon;
    public static bool MostrarBanco;
    public static bool MostrarTransDoc;
    public static bool MostrarFecVen;
    public static bool ManejoMesas;

    public enum _TipoPuerto
    {
        Bascula = 0,
        DataLogic = 1
    }

    public partial struct PuertoSerial
    {
        public string Puerto;
        public int Bs;
        //JAFM  public Global.System.IO.Ports.Parity Paridad;
        public int BDatos;
        public int BParada;
        public _TipoPuerto TipoPuerto;
        public int FactorPuerto; // = 1
        public string ComandoPesa; // = "S11"
        public string ComandoLector; // = "S08F"
                                     // Dim CF As Integer
    }

    public static PuertoSerial PuertoCajon;
    public static PuertoSerial PuertoBalanza;
    public static byte PermiteCierreSaldo;



    // Ph
    public static byte TipoIntereses = 2;
    public static byte TipoManejo = 3;
    public static byte TipoIncentivo = 4;
    public static decimal ManejoPorcentaje = 0.1M;
    public static int ModoIncentivo;
    public static decimal IncentivoPorcentajeDia;
    public static decimal IncentivoPorcentajeFestivo;
    public static string IncentivoProducto;
    public static int TipoTransaccion = 0; // Se utiliza para luego filtrar el tipo de ConceptoNotasDIAN

    public enum _IntPersonalizacion
    {
        Ninguna = 0,
        PH = 1,
        EStacionDeServicio = 2
    }

    public static _IntPersonalizacion IntPersonalizacion;
    // Nomina
    public static byte CCCostoLiquidacion = 1;







    /// <summary>
    /// Campo actual para filtro
    /// </summary>
    /// <remarks></remarks>
    public static string CampoActual;
    public static string TerceroActual;
    public static string BodegaActual;
    /// <summary>
    /// Estado del periodo actual cerrado o abierto
    /// </summary>
    /// <remarks></remarks>
    public static byte EstadoPeriodo;
    /// <summary>
    /// Valida los Campos del formulario antes de grabar
    /// </summary>
    /// <remarks></remarks>
    public static bool ValidaCampos = true;
    /// <summary>
    /// Variable para caracter de separacion de Fecha
    /// </summary>
    /// <remarks></remarks>
    public partial struct CamposInf
    {
        public int Izquierda;
        public int Ancho;
    }

    public partial struct Parametro
    {
        public string Campo;
        public System.Data.SqlDbType Tipo;
        public int Tamamo;
    }

    public partial struct CamposMail
    {
        public int Envio;
        public string Cuenta;
        public string Asunto;
        public string Cuerpo;
        public string[] Adjunto;
        public string Tercero;
    }

    public static System.Drawing.Color ColorFActivo;
    public static System.Drawing.Color ColorFInactivo;
    public static System.Drawing.Color ColorFSoloLectura;
    public static System.Drawing.Color ColorFFoco;
    public static System.Drawing.Color ColorTActivo;
    public static System.Drawing.Color ColorTInactivo;
    public static System.Drawing.Color ColorTSoloLectura;
    public static System.Drawing.Color ColorTFoco;

    // Colores de los foneos de los paneles de los maestros y documentos
    public static object ColorFondo1 = Color.SlateGray;
    public static object ColorFondo2 = Color.WhiteSmoke;
    public static DateTime FechaInicial;
    public static DateTime FechaFinal;
    // Public Shared GstrCFecha As String = "'"
    public static short PeriodosAno1;
    public static string GstrLogProceso;
    public static string CadenaFiltro; // Cadena de filtro
    public static bool BolIntegridadDatos;
    public static string StrRelacion;
    // ojo hacer consultas
    public static byte RetencionXProducto;
    public static byte NoManejaBasesReteFteEmp;
    public static byte NoManejaBasesReteIvaEmp;
    public static string BarraProgresoMensaje1;
    public static string BarraProgresoMensaje2;
    public static int BarraProgresoMaximo = 100;
    public static int BarraProgresoValor = 0;
    public static bool BarraProgresoMostrarTiempo;
    public static bool BarraProgresoControl1;
    public static Thread trd;
    public static Thread trdBarra;
    public static bool HayError;
    public static string VersionSQl;
    public static int NroConexionesAbiertas = 0;
    public static int NroConexionesCerradas = 0;
    //JAFM public static Cl_Versiones.InformacionSistema InformacionSistema;
    public static bool InterfazEnlinea;
    public static int BloqueoDocumentoInterfaz;
    public static System.Drawing.Font FuenteGral = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
    public static System.Drawing.Font FuenteInf = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
    public static System.Drawing.Font FuenteDoc = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
    public static System.Drawing.Size Tamano = new System.Drawing.Size(0, 20);
    public static string FormatoIValor = "#,###";
    public static string FormatoICantidad = "#,###";
    public static string FormatoICantidadPH = "#,###";
    public static string FormatoIPrecio = "#,###";
    public static string FormatoIPorcentaje = "0.0%";
    public static string FormatoValorT = "n";
    public static string FormatoValorD = "n";
    public static string FormatoValorAT = "n2";
    public static string FormatoValorAD1 = "n2";
    public static string FormatoValorC = "n2";
    public static string FormatoValorN = "n";
    public static string FormatoVotos = "n2";
    public static string FormatoPorcentaje = "p2";
    public static string FormatoCantidad = "n2";
    public static string FormatoCantidadA = "n2";
    public static string FormatoCantidadN = "n2";
    public static string FormatoCantidadPH = "n5";
    public static string FormatoPrecio = "n0";
    public static string FormatoFecha = "yy-MM-dd";
    public static string FormatoFechaHora = "yy-MM-dd HH:MM";
    public static string RutaTempo;
    public static string RutaDocumentos;
    public static string NombreInforme;
    // Public Shared FormatoIPorcentaje2 As String = "p2"
    // Public Shared FormatoIPorcentaje3 As String = "p3"

    /*//JAFM 
    public static Repository.RepositoryItemTextEdit RepFormatoPorcentaje2;
    public static Repository.RepositoryItemTextEdit RepFormatoPorcentaje3;
    public static Repository.RepositoryItemTextEdit RepFormato2Decimales;
    public static Repository.RepositoryItemCalcEdit RepFormatoCalculadoraV;
    public static Repository.RepositoryItemCalcEdit RepFormatoCalculadoraC;
    public static Repository.RepositoryItemTextEdit RePFormatoValorDet;
    public static Repository.RepositoryItemTextEdit RePFormatoValorTot;
    public static Repository.RepositoryItemTextEdit RepFormatoCantidad;
    public static Repository.RepositoryItemTextEdit RepFormatoPrecio1;
    public static Repository.RepositoryItemDateEdit RepFormatoFechaHora;
    public static Repository.RepositoryItemCalcEdit RepFormatoVotos;
    */
    // FormatoCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
    // .DisplayFormat.FormatString = Cl_VariablesGlobales.DecCantidad1
    // .Mask.EditMask = Cl_VariablesGlobales.DecCantidad1
    // .Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

    // End With

    public static System.Drawing.Color ColorIBorde = System.Drawing.Color.Black;
    public static System.Drawing.Color ColorITexto = System.Drawing.Color.Black;
    public static System.Drawing.Color ColorIFondo = System.Drawing.Color.White;
    // Public Shared ColorIFondo As System.Drawing.Color = System.Drawing.Color.Transparent
    public static System.Drawing.Color ColorIFondoPar = System.Drawing.Color.WhiteSmoke;
    public static System.Drawing.Color ColorIFondoTit = System.Drawing.Color.Silver;
    public static int BordeTit = 28;



    // Variables de alertas CRM
    public static bool RecordarCitas = true;
    public static int TiempoRecordarCitas = 15;
    public static int TiempoTareas = 30000;
    // Public Shared MintDecimalesKCant As Byte = 5
    // Public Shared MintDecimalesKVal As Byte = 4

    public static bool BolIngreso = false;
    public static int[] TipoAnexo = new int[1];

    /*//JAFM 
    public static object RetornaSql(string Pstrsql, bool Pmensaje = true)
    {
        object RetornaSqlRet = default;
        var cmd = new Cl_EjecutarSQL();
        try
        {
            RetornaSqlRet = cmd.SelectSqlString(Pstrsql, Pmensaje);
        }
        catch (Exception ex)
        {
            RetornaSqlRet = 0;
        }

        cmd = default;
        return RetornaSqlRet;
    }

    public static object RetornaSqlMaster(string Pstrsql, bool Pmensaje = true)
    {
        object RetornaSqlMasterRet = default;
        var cmd = new Cl_EjecutarSQL(4);
        try
        {
            RetornaSqlMasterRet = cmd.SelectSqlString(Pstrsql, Pmensaje);
        }
        catch (Exception ex)
        {
            RetornaSqlMasterRet = 0;
        }

        cmd = default;
        return RetornaSqlMasterRet;
    }

    public static DataTable RetornaSqlDataTable(string Pstrsql)
    {
        DataTable RetornaSqlDataTableRet = default;
        var cmd = new Cl_EjecutarSQL();
        try
        {
            RetornaSqlDataTableRet = cmd.SelectSql(Pstrsql);
        }
        catch (Exception ex)
        {
            RetornaSqlDataTableRet = default;
        }

        cmd = default;
        return RetornaSqlDataTableRet;
    }

    public static double TarIvaTarifa()
    {
        double IvaGeneral;
        IvaGeneral = Cl_FuncionesBD.GetIvaTarifa(Cl_FuncionesBD.GetEmpresaCampoString("StrIvaGeneral"));
        return IvaGeneral;
    }
    */
}
