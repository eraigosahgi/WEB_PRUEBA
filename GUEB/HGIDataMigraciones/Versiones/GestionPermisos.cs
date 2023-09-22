using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class GestionPermisos
	{
		#region Permisos HGI ERP

		public static DataTable ObtenerEmpresaUsuario(ObjAutenticacion auth)
		{
			try
			{
				string campo_empresa = "IntEmpresaAd";
				if (auth.app_codigo == CodigosAplicativo.HGInetAdministrativ.GetHashCode())
					campo_empresa = "IntEmpresaAd";
				else if (auth.app_codigo == CodigosAplicativo.HGInetContable.GetHashCode())
					campo_empresa = "IntEmpresaCo";
				else if (auth.app_codigo == CodigosAplicativo.HGInetNomina.GetHashCode())
					campo_empresa = "IntEmpresaNo";
				else if (auth.app_codigo == CodigosAplicativo.HGInetPOS.GetHashCode())
					campo_empresa = "IntEmpresaPo";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
				int empresa_usuario = Cl_FuncionesBD.GetUsuarioCampoByte(auth.app_usuario, campo_empresa, conexion_sql);

				string script = "SELECT * FROM TblEmpresas Where IntIdEmpresa=" + empresa_usuario;
				Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

				DataTable dt_empresa = new DataTable();
				dt_empresa = Cmd.SelectSqlDataSet(script, "TB1").Tables[0];

				return dt_empresa;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI ERP - Modulo Administrativo
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosAdministrativo(ObjAutenticacion auth)
		{
			try
			{
				byte seguridad_campos = 0;
				try
				{
					DataTable dt_empresa = ObtenerEmpresaUsuario(auth);
					seguridad_campos = System.Convert.ToByte(dt_empresa.Rows[0]["IntSeguridadEnCampos"]);
				}
				catch (Exception) { seguridad_campos = 0; }

				string script = "";

				script += ConstruirInsert(0, "0", "Opciones", "Opciones", "Ppal", -1, "", "0", 0, 1);
				script += ConstruirInsert(1, "1", "HGI Administrativo", "HgiNetAdmin", "Ppal", -1, "", "0", 0, 1);

				//Menu principal archivo
				script += ConstruirInsert(1, "101", "Archivos", "Archivos", "Ppal", -1, "", "1", 0, 1);

				//GRUPO DE MAESTROS
				script += ConstruirInsert(1, "1011", "Productos y/o Servicios", "AGMaestros", "Ppal", -1, "", "101", 0, 1);
				script += ConstruirInsert(1, "10111", "Lineas", "ALineas", "Ppal", 0, "Maestra para categorizar los productos", "1011", 1, 1);
				script += ConstruirInsert(1, "10112", "Grupos", "AGrupos", "Ppal", 1, "Maestra para categorizar los productos", "1011", 1, 1);
				script += ConstruirInsert(1, "10113", "Clases", "AClases", "Ppal", 0, "Maestra para categorizar los productos", "1011", 1, 1);
				script += ConstruirInsert(1, "10114", "Tipos", "ATipos", "Ppal", 1, "Maestra para categorizar los productos", "1011", 1, 1);
				script += ConstruirInsert(1, "10115", "Productos", "AProductos", "Ppal", -1, "Maestro de Productos", "1011", 1, 1);

				if (seguridad_campos == 1)
				{
					script += ConstruirInsert(1, "1011501", "Costo", "Costo", "Costo", 1, "Costo", "10115", 2, 0);
					script += ConstruirInsert(1, "1011502", "Descuento", "Descuento", "Descuento", 1, "Descuento", "10115", 2, 0);
					script += ConstruirInsert(1, "1011503", "DescuentoMax", "DescuentoMax", "DescuentoMax", 1, "DescuentoMax", "10115", 2, 0);
					script += ConstruirInsert(1, "1011504", "Margen", "Margen", "Margen", 1, "Margen", "10115", 2, 0);
				}

				script += ConstruirInsert(1, "10116", "Ensamble", "AEnsamble", "Ppal", 2, "Opción para generar productos ensamblados de otros productos", "1011", 1, 1);
				script += ConstruirInsert(1, "10117", "Parametro 1 Productos", "AProdParametro1", "Ppal", 1, "Maestro Parametro1 de Productos", "1011", 1, 1);
				script += ConstruirInsert(1, "101171", "Parametro 2 Productos", "AProdParametro2", "Ppal", 3, "Maestro Parametro2 de Productos", "1011", 1, 1);
				script += ConstruirInsert(1, "101172", "Parametro 3 Productos", "AProdParametro3", "Ppal", 3, "Maestro Parametro3 de Productos", "1011", 1, 1);
				script += ConstruirInsert(1, "101173", "Parametro 4 Productos", "AProdParametro4", "Ppal", 3, "Maestro Parametro4 de Productos", "1011", 1, 1);
				script += ConstruirInsert(1, "101174", "Parametro 5 Productos", "AProdParametro5", "Ppal", 3, "Maestro Parametro5 de Productos", "1011", 1, 1);
				script += ConstruirInsert(1, "101175", "Parametro 6 Productos", "AProdParametro6", "Ppal", 3, "Maestro Parametro6 de Productos", "1011", 1, 1);
				script += ConstruirInsert(1, "10118", "Categorias", "ACategorias", "Ppal", 3, "Maestro de Categorias", "1011", 1, 1);
				script += ConstruirInsert(1, "10119", "Tallas", "ATallas", "Ppal", 3, "Maestro de Tallas", "1011", 1, 1);
				script += ConstruirInsert(1, "1011901", "Colores", "AColores", "Ppal", 3, "Maestro de Colores", "1011", 1, 1);
				script += ConstruirInsert(1, "101111", "Característica", "ACaracteristica", "Ppal", 3, "Maestro de Caracteristica", "1011", 1, 1);
				script += ConstruirInsert(1, "101112", "Lista Chequeo", "ACaracteristicasLinea", "Ppal", 3, "Maestro de Lista de Chequeo", "1011", 1, 1);
				script += ConstruirInsert(1, "101113", "Estaciones", "AEstaciones", "Ppal", 1, "Maestro de Estaciones", "1011", 1, 1);
				script += ConstruirInsert(1, "101114", "Establecimientos", "AEstablecimientos", "Ppal", 1, "Maestro de Establecimientos", "1011", 1, 1);

				//GRUPO DE TERCEROS
				script += ConstruirInsert(1, "1012", "Terceros", "AGTerceros", "Ppal", -1, "", "101", 0, 1);
				script += ConstruirInsert(1, "10121", "Tipos Tercero", "ATiposTercero", "Ppal", 1, "Maestro de Clasificación de terceros", "1012", 1, 1);
				script += ConstruirInsert(1, "10122", "Terceros", "ATerceros", "Ppal", -1, "Maestro de Terceros", "1012", 1, 1);

				if (seguridad_campos == 1)
				{
					script += ConstruirInsert(1, "1012201", "CupoCredito", "CupoCredito", "CupoCredito", 1, "CupoCredito", "10122", 2, 0);
					script += ConstruirInsert(1, "1012202", "Descuento", "Descuento", "Descuento", 1, "Descuento", "10122", 2, 0);
					script += ConstruirInsert(1, "1012203", "Plazo", "Plazo", "Plazo", 1, "Plazo", "10122", 2, 0);
					script += ConstruirInsert(1, "1012204", "Precios", "Precios", "Precios", 1, "Precios", "10122", 2, 0);
					script += ConstruirInsert(1, "1012205", "Tipo Tercero", "Tipo Tercero", "Tipo Tercero", 3, "Tipo Tercero", "10122", 2, 0);
				}

				script += ConstruirInsert(1, "10123", "Vendedores", "AVendedores", "Ppal", 1, "Maestro de Vendedores", "1012", 1, 1);
				script += ConstruirInsert(1, "10124", "Cargos", "ACargos", "Ppal", 1, "Maestro de Cargos", "1012", 1, 1);
				script += ConstruirInsert(1, "10125", "Parametro 1 Tercero", "ATerParametro1", "Ppal", 1, "Maestro Parametro1 de Terceros", "1012", 1, 1);
				script += ConstruirInsert(1, "10126", "Parametro 2 Tercero", "ATerParametro2", "Ppal", 1, "Maestro Parametro2 de Terceros", "1012", 1, 1);
				script += ConstruirInsert(1, "101261", "Parametro 3 Tercero", "ATerParametro3", "Ppal", 1, "Maestro Parametro3 de Terceros", "1012", 1, 1);
				script += ConstruirInsert(1, "101262", "Parametro 4 Tercero", "ATerParametro4", "Ppal", 1, "Maestro Parametro4 de Terceros", "1012", 1, 1);
				script += ConstruirInsert(1, "101263", "Parametro 5 Tercero", "ATerParametro5", "Ppal", 1, "Maestro Parametro5 de Terceros", "1012", 1, 1);
				script += ConstruirInsert(1, "10127", "Actividades Eco", "AActividadEco", "Ppal", -1, "Maestro de Actividades Económicas", "1012", 1, 1);
				script += ConstruirInsert(1, "10128", "Categoria Puntos", "ACategoriasPuntos", "Ppal", 3, "Maestro de Categoria Puntos", "1012", 1, 1);
				script += ConstruirInsert(1, "10129", "Parentesco", "AParentesco", "Ppal", 3, "Maestro de Parentesco", "1012", 1, 1);
				script += ConstruirInsert(1, "101264", "Comprador", "ACompradores", "Ppal", 3, "Maestro de Compradores", "1012", 1, 1);

				//GRUPO DE LOCALIZACION
				script += ConstruirInsert(1, "1013", "Localización", "ALocalizacion", "Ppal", -1, "", "101", 0, 1);
				script += ConstruirInsert(1, "10131", "Bodegas", "ABodegas", "Ppal", 1, "Maestro de Bodegas", "1013", 1, 1);
				script += ConstruirInsert(1, "101311", "Ubicaciones", "AUbicaciones", "Ppal", 3, "Maestro de Ubicaciones", "1013", 1, 1);
				script += ConstruirInsert(1, "10132", "Zonas", "AZonas", "Ppal", 1, "Maestro de Zonas", "1013", 1, 1);
				script += ConstruirInsert(1, "10133", "Ciudades", "ACiudades", "Ppal", -1, "Maestro de Ciudades", "1013", 1, 1);
				script += ConstruirInsert(1, "10134", "Barrios", "ABarrios", "Ppal", 1, "Maestro de Barrios", "1013", 1, 1);
				script += ConstruirInsert(1, "10135", "Sectores", "ASectores", "Ppal", 1, "Maestro de Sectores", "1013", 1, 1);
				script += ConstruirInsert(1, "10136", "Sucursales", "ASucursales", "Ppal", 1, "Maestro de Sucursales", "1013", 1, 1);
				script += ConstruirInsert(1, "10138", "Centros de Costo", "ACCosto", "Ppal", 1, "Maestro de Centros de Costo", "1013", 1, 1);
				script += ConstruirInsert(1, "10139", "SubCentros de Costo", "ASubCCosto", "Ppal", 1, "Maestro de SubCentros de Costo", "1013", 1, 1);
				script += ConstruirInsert(1, "101391", "Parametro1 documentos", "ADocParametro1", "Ppal", 3, "Maestro de parametro1", "1013", 1, 1);

				//IMPUESTOS Y UNIDADES
				script += ConstruirInsert(1, "1014", "Impuestos y Unidades", "AGImpuestos", "Ppal", -1, "", "101", 0, 1);
				script += ConstruirInsert(1, "10141", "Tarifas de Iva", "ATarifasIva", "Ppal", -1, "Tarifas de Clasificación de Iva", "1014", 1, 1);
				script += ConstruirInsert(1, "10142", "Tabla de Retención en la Fte", "AReteFte", "Ppal", -1, "Maestro de Retención en la Fte", "1014", 1, 1);
				script += ConstruirInsert(1, "10143", "Formas de Pago", "AFormaPago", "Ppal", -1, "Maestro Formas de Pago", "1014", 1, 1);
				script += ConstruirInsert(1, "10144", "Conceptos Pago", "AConceptosPago", "Ppal", 1, "Maesto de Conceptos de Pago", "1014", 1, 1);
				script += ConstruirInsert(1, "10145", "Monedas", "AMonedas", "Ppal", -1, "Maestro de Monedas", "1014", 1, 1);
				script += ConstruirInsert(1, "10146", "Cambio Monedas", "ACambioMonedas", "Ppal", -1, "Cambio y homologación de Monedas", "1014", 1, 1);
				script += ConstruirInsert(1, "10147", "Unidades", "AUnidades", "Ppal", -1, "Maestro de Unidades para Clasificación de Productos", "1014", 1, 1);
				script += ConstruirInsert(1, "10148", "Entidades Financieras", "AEntidadesFin", "Ppal", 1, "Maestro de Entidades Financieras", "1014", 1, 1);
				script += ConstruirInsert(1, "10149", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "1014", 1, 1);
				script += ConstruirInsert(1, "101491", "Tarifas de Impuesto1", "AImpuesto1", "Ppal", -1, "Tarifas de Impuesto1", "1014", 1, 1);
				script += ConstruirInsert(1, "101492", "Transportadores", "ATransportadores", "Ppal", 3, "Transportadores", "1014", 1, 1);
				script += ConstruirInsert(1, "101493", "Tarifas Cree", "ATarifasCree", "Ppal", 1, "Tarifas del Cree", "1014", 1, 1);

				//Configuración
				script += ConstruirInsert(1, "1015", "Configuración", "AGConfiguracion", "Ppal", -1, "", "101", 0, 1);
				script += ConstruirInsert(1, "10151", "Empresas", "AEmpresas", "Ppal", -1, "Maestro de Empresas", "1015", 1, 1);
				script += ConstruirInsert(1, "10152", "Calendario", "ACalendario", "Ppal", -1, "Calendario del Sistema", "1015", 1, 1);
				script += ConstruirInsert(1, "10153", "Transacciones", "ATransacciones", "Ppal", -1, "Maestro de Transacciones", "1015", 1, 1);
				script += ConstruirInsert(1, "10154", "Tipos Cartera", "ATiposCartera", "Ppal", 1, "Maestro de Tipos de Cartera", "1015", 3, 1);

				//Movimiento
				script += ConstruirInsert(1, "102", "Movimiento", "Movimientos", "Ppal", -1, "", "1", 0, 1);
				script += ConstruirInsert(1, "1021", "Movimiento", "Movimientos", "Ppal", -1, "", "102", 0, 1);
				script += ConstruirInsert(1, "10211", "Documentos", "MDocumentos", "Ppal", -1, "Movimiento de Documentos", "1021", 1, 1);
				script += ConstruirInsert(1, "102111", "Trasladar", "BtnTrasladar", "Trasladar", 3, "Traslado de Documentos", "10211", 1, 0);
				script += ConstruirInsert(1, "102112", "Recibir", "BtnRecibir", "Recibir", 3, "Recibir el Documento", "10211", 1, 0);
				script += ConstruirInsert(1, "102113", "Terminar", "BtnTerminar", "Terminar", 3, "Indica que terminó el proceso", "10211", 1, 0);
				script += ConstruirInsert(1, "102114", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "10211", 1, 0);
				script += ConstruirInsert(1, "102115", "Imprimir Lote", "CmdImprimirLote", "Imprimir Lote", 2, "Imprime un rango de documentos", "10211", 1, 0);
				script += ConstruirInsert(1, "102116", "Gestion", "CmdGestion", "Gestion", 2, "Permite gestionar pedidos", "10211", 1, 0);
				script += ConstruirInsert(1, "10212", "Pagos", "MPagos", "Ppal", 1, "Pago de Documentos", "1021", 1, 1);
				script += ConstruirInsert(1, "10213", "Causaciones", "MCausaciones", "Ppal", 1, "Causaciones", "1021", 1, 1);
				script += ConstruirInsert(1, "10214", "Consula de Productos", "MconsultaProducto", "Ppal", 3, "Consulta de productos", "1021", 1, 1);
				script += ConstruirInsert(1, "10215", "Produccion", "MProduccion", "Ppal", 3, "Produccion", "1021", 1, 1);
				script += ConstruirInsert(1, "1022", "Herramientas", "MHerramientas", "Ppal", 1, "Movimiento de Documentos", "102", 0, 1);
				script += ConstruirInsert(1, "10221", "Opciones - Toma Física", "MTomaFisicaOpciones", "Ppal", 1, "Opciones Toma Física de Inventario", "1022", 1, 1);
				script += ConstruirInsert(1, "102211", "Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "10221", 1, 1);
				script += ConstruirInsert(1, "102212", "Toma Física por fecha", "MTomaFisicaFecha", "Ppal", 3, "Toma Física de Inventario por fecha", "10221", 1, 1);
				script += ConstruirInsert(1, "10221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "1022", 1, 1);
				script += ConstruirInsert(1, "10222", "Valor Neto Realizable", "MValorNetoR", "Ppal", 1, "Valor Neto Realizable", "1022", 1, 0);
				script += ConstruirInsert(1, "10223", "Presupuesto Ventas", "MPresupuesto", "Ppal", 3, "Presupuesto de ventas", "1022", 1, 1);
				script += ConstruirInsert(1, "10224", "Deterioro de Cartera", "MDeterioroCartera", "Ppal", 3, "Genera el deterioro de la Cartera", "1022", 1, 0);
				script += ConstruirInsert(1, "10225", "Cambia Dato", "MUbicacionLote", "Ppal", 3, "Cambia Dato", "1022", 1, 0);
				script += ConstruirInsert(1, "10226", "Presupuesto Contable", "MPresupuestoCon", "Ppal", 3, "Presupuesto Contable", "1022", 1, 0);
				script += ConstruirInsert(1, "1023", "Facturación Electrónica", "FacturaE", "Ppal", -1, "", "1", 0, 1);
				script += ConstruirInsert(1, "10231", "FacturaE", "FGFacturaE", "Ppal", -1, "FacturaE", "1023", 0, 1);
				script += ConstruirInsert(1, "102311", "Facturador", "MFacturaE", "Ppal", -1, "Facturación Electrónica", "10231", 1, 1);
				script += ConstruirInsert(1, "102313", "Pagos Electronicos", "MFacturaEPagos", "Ppal", 1, "Pagos", "10231", 1, 1);
				script += ConstruirInsert(1, "10232", "Adquiriente", "FGRecepcion", "Ppal", -1, "Recepción", "1023", 0, 1);
				script += ConstruirInsert(1, "102321", "Recepción", "MAutorizaRecepcion", "Ppal", 1, "Adquiriente", "10232", 1, 1);
				script += ConstruirInsert(1, "102322", "Gestión", "MAdquiriente", "Ppal", 1, "Adquiriente", "10232", 1, 1);

				//WMS
				script += ConstruirInsert(1, "102A", "WMS", "WMS", "Ppal", 3, "", "1", 0, 1);
				script += ConstruirInsert(1, "102A1", "Autorizar", "Autorizar", "Ppal", 3, "", "102A", 0, 1);
				script += ConstruirInsert(1, "102A11", "Gestionar Documento", "WGestionDoc", "Ppal", 3, "Gestionar Documentos", "102A1", 0, 1);
				script += ConstruirInsert(1, "102A2", "Recepción", "Recepción", "Ppal", 3, "", "102A", 0, 1);
				script += ConstruirInsert(1, "102A21", "Orden De Compra", "WOrdenCompra", "Ppal", 3, "Orden De Compra", "102A2", 0, 1);
				script += ConstruirInsert(1, "102A22", "Ubicar", "WRececpcion", "Ppal", 3, "Crea el documento de compra", "102A2", 0, 1);
				script += ConstruirInsert(1, "102A3", "Alistamiento", "WGDespacho", "Ppal", 3, "Alistamiento de pedidos", "102A", 0, 1);
				script += ConstruirInsert(1, "102A31", "Pedidos", "WPedidos", "Ppal", 3, "Pedidos para picking", "102A3", 0, 1);
				script += ConstruirInsert(1, "102A32", "Picking", "WPicking", "Ppal", 3, "Proceso de picking", "102A3", 0, 1);

				//PROCESOS
				script += ConstruirInsert(1, "103", "Procesos", "Procesos", "Ppal", 1, "", "1", 0, 0);
				script += ConstruirInsert(1, "1031", "Generales", "Generales", "Ppal", 1, "Generales", "103", 0, 0);
				script += ConstruirInsert(1, "10311", "Inventario", "PInventario", "Ppal", 1, "Generación de Inventario", "1031", 1, 0);
				script += ConstruirInsert(1, "103111", "Inventario con saldo inicial", "PSaldoInicialInv", "Ppal", 1, "Generación de Inventario con saldo inicail", "1031", 1, 0);
				script += ConstruirInsert(1, "10312", "Cartera", "PCartera", "Ppal", 1, "Generación de Cartera", "1031", 1, 0);
				script += ConstruirInsert(1, "10313", "Pedidos", "PPedidos", "Ppal", 1, "Pedidos", "1031", 1, 0);
				script += ConstruirInsert(1, "10314", "Puntos", "PPuntos", "Ppal", 3, "Puntos", "1031", 1, 0);

				//INFORMES
				script += ConstruirInsert(1, "104", "Informes", "Informes", "Ppal", -1, "Informes", "1", 0, 0);

				//Informes mAESTROS
				script += ConstruirInsert(1, "1040", "Informes Maestros", "IGMaestros", "Ppal", -1, "", "104", 0, 0);
				script += ConstruirInsert(1, "10401", "Maestros", "IMaestros", "Ppal", -1, "Informes de Maestros", "1040", 1, 0);
				script += ConstruirInsert(1, "104011", "Productos", "IProductos", "Ppal", -1, "Productos", "10401", 1, 0);
				script += ConstruirInsert(1, "104012", "Terceros", "ITerceros", "Ppal", -1, "Terceros", "10401", 1, 0);
				script += ConstruirInsert(1, "104013", "Dependencias", "IDependencias", "Ppal", 1, "Dependencias", "10401", 1, 0);
				script += ConstruirInsert(1, "104014", "Inmuebles", "IInmuebles", "Ppal", 1, "Inmuebles", "10401", 1, 0);
				script += ConstruirInsert(1, "104015", "Precios Tercero", "IPreciosTercero", "Ppal", 1, "Precios Por Tercero", "10401", 1, 0);
				script += ConstruirInsert(1, "104016", "Referencias", "IReferencias", "Ppal", 2, "Referencias", "10401", 1, 0);
				script += ConstruirInsert(1, "104017", "Contacto Tercero", "IContactoTercero", "Ppal", 3, "Contacto Tercero", "10401", 1, 0);
				script += ConstruirInsert(1, "104018", "Terceros Sin Movimiento", "ITerceroSinMov", "Ppal", 3, "Terceros Sin Movimiento", "10401", 1, 0);

				//Informes de Movimientos
				script += ConstruirInsert(1, "1041", "Informes Movimiento", "IGMovimiento", "Ppal", -1, "", "104", 0, 0);
				script += ConstruirInsert(1, "10411", "Documentos", "IDocumentos", "Ppal", -1, "Informes de Documentos", "1041", 1, 0);
				script += ConstruirInsert(1, "104111", "Documentos", "IDocumentos", "Ppal", -1, "Documentos", "10411", 1, 0);
				script += ConstruirInsert(1, "104112", "DocumentosT", "IDocumentosT", "Ppal", 1, "DocumentosT", "10411", 1, 0);
				script += ConstruirInsert(1, "104113", "Detalle", "IDetalle", "Ppal", -1, "Detalle", "10411", 1, 0);
				script += ConstruirInsert(1, "104114", "DetalleT", "IDetalleT", "Ppal", 1, "DetalleT", "10411", 1, 0);
				script += ConstruirInsert(1, "104115", "Comparativo", "IComparativo", "Ppal", 1, "Comparativo", "10411", 1, 0);
				script += ConstruirInsert(1, "104115A", "Comparativo Cantidad", "IComparativo", "Ppal", 1, "Comparativo Cantidad", "10411", 1, 0);
				script += ConstruirInsert(1, "104116", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "10411", 1, 0);
				script += ConstruirInsert(1, "104117", "Comprobante Informe Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Informe Diario", "10411", 1, 0);
				script += ConstruirInsert(1, "104118", "Comprobante Informe Diario-T", "IComprobanteDiario-T", "Ppal", 1, "Comprobante Informe Diario", "10411", 1, 0);
				script += ConstruirInsert(1, "104119", "Cuadre", "ICuadre", "Ppal", 1, "Cuadre", "10411", 1, 0);
				script += ConstruirInsert(1, "1041191", "Documentos-Pago", "IDocumentos-Pago", "Ppal", 1, "Documentos-Pago", "10411", 1, 0);
				script += ConstruirInsert(1, "1041192", "Documentos-Detalle", "IDocumentos-Detalle", "Ppal", 1, "Documentos-Detalle", "10411", 1, 0);
				script += ConstruirInsert(1, "1041193", "Horas", "IHoras", "Ppal", 1, "Documentos Por Hora", "10411", 1, 0);
				script += ConstruirInsert(1, "1041194", "Cierre Diario", "ICierreDiario", "Ppal", 1, "Cierre Diario", "10411", 1, 0);
				script += ConstruirInsert(1, "1041195", "Documentos Activos", "IDocumentosActivos", "Ppal", 1, "Documentos Activos", "10411", 1, 0);
				script += ConstruirInsert(1, "1041196", "Admon Turno", "IAdmonTurno", "Ppal", 1, "Administracion de Turnos", "10411", 1, 0);
				script += ConstruirInsert(1, "1041197", "Puntos Colombia", "IDocumentos", "Ppal", 1, "Puntos Colombia", "10411", 1, 0);
				//script += ConstruirInsert(1, "1041198", "Factura Electronica", "IDocumentos", "Ppal", 1, "Factura Electronica", "10411", 1, 0);
				script += ConstruirInsert(1, "1041199", "Compras Electronicas", "IDocumentos", "Ppal", 1, "Compras Electronicas", "10411", 1, 0);
				script += ConstruirInsert(1, "10411A", "Formas De Pago", "IDocumentos", "Ppal", 1, "Formas De Pago", "10411", 1, 0);
				script += ConstruirInsert(1, "10412", "Cartera", "ICartera", "Ppal", 1, "Informes de Cartera", "1041", 1, 0);
				script += ConstruirInsert(1, "104121", "Cartera x Edades", "ICarteraxEdades", "Ppal", 1, "Cartera x Edades", "10412", 1, 0);
				script += ConstruirInsert(1, "104122", "Cartera x Tipo", "ICarteraxTipo", "Ppal", 1, "Cartera x Tipo", "10412", 1, 0);
				script += ConstruirInsert(1, "104123", "Extracto", "IExtracto", "Ppal", 1, "Extracto", "10412", 1, 0);
				script += ConstruirInsert(1, "104124", "Pagos", "IPagos", "Ppal", 1, "Pagos", "10412", 1, 0);
				script += ConstruirInsert(1, "104125", "PagosDet", "IPagosDet", "Ppal", 1, "PagosDet", "10412", 1, 0);
				script += ConstruirInsert(1, "104126", "Pagos Combinados", "IPagosCombinados", "Ppal", 1, "Pagos Combinados", "10412", 1, 0);
				script += ConstruirInsert(1, "104127", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento", "10412", 1, 0);
				script += ConstruirInsert(1, "104128", "Acta Reembolso", "IActaReembolso", "Ppal", 1, "Acta Reembolso", "10412", 1, 0);
				script += ConstruirInsert(1, "104129", "Pago Documento", "IPagoDocumento", "Ppal", 1, "Pago Documento", "10412", 1, 0);

				//Informes Inventarios
				script += ConstruirInsert(1, "10413", "Inventarios", "IInventarios", "Ppal", 1, "Informes de Inventarios", "1041", 1, 0);
				script += ConstruirInsert(1, "104131", "Kardex", "IKardex", "Ppal", 1, "Kardex", "10413", 1, 0);
				script += ConstruirInsert(1, "104132", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "10413", 1, 0);
				script += ConstruirInsert(1, "104133", "Máximos y Mínimos", "IMaximosyMinimos", "Ppal", 2, "Máximos y Mínimos", "10413", 1, 0);
				script += ConstruirInsert(1, "104134", "Diferencias en Físico", "IDiferenciasenFisico", "Ppal", 1, "Diferencias en Físico", "10413", 1, 0);
				script += ConstruirInsert(1, "104135", "Rotación de Inventarios", "IRotaciondeInventarios", "Ppal", 1, "Rotación de Inventarios", "10413", 1, 0);
				script += ConstruirInsert(1, "104136", "Productos Sin Movimiento", "IProductosSinMovimiento", "Ppal", 1, "Productos Sin Movimiento", "10413", 1, 0);
				script += ConstruirInsert(1, "104137", "Ensamble", "IEnsamble", "Ppal", 2, "Ensamble", "10413", 1, 0);
				script += ConstruirInsert(1, "104138", "Saldos Vs Pedidos", "ISaldosVsPedidos", "Ppal", 1, "Saldos Vs Pedidos", "10413", 1, 0);
				script += ConstruirInsert(1, "104139", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento de Productos", "10413", 1, 0);
				script += ConstruirInsert(1, "1041391", "Ultimo Costo", "IUltimoCosto", "Ppal", 1, "Ultimo Costo", "10413", 1, 0);
				script += ConstruirInsert(1, "1041392", "Diferencias en Físico Por Fecha", "IDiferenciasenFisicoFecha", "Ppal", 3, "Diferencias en Físico Por Fecha", "10413", 1, 0);
				script += ConstruirInsert(1, "10414", "Pedidos", "IPedidos", "Ppal", 1, "Informes de Pedidos", "1041", 1, 0);
				script += ConstruirInsert(1, "104141", "Pendientes", "IPendientes", "Ppal", 1, "Pendientes", "10414", 1, 0);
				script += ConstruirInsert(1, "10415", "Tesoreria", "ITesoreria", "Ppal", 1, "Informes de Tesorería", "1041", 1, 0);
				script += ConstruirInsert(1, "104151", "Bancos", "IBancos", "Ppal", 1, "Bancos", "10415", 1, 0);
				script += ConstruirInsert(1, "104152", "Pagos Banco", "IPagosBanco", "Ppal", 1, "Pagos Banco", "10415", 1, 0);
				script += ConstruirInsert(1, "10416", "Produccion", "IProduccion", "Ppal", 3, "Informes de Producción", "1041", 1, 0);
				script += ConstruirInsert(1, "104161", "Explosion de Materiales", "IExplosionMateriales", "Ppal", 1, "Explosión de Materiales", "10416", 1, 0);
				script += ConstruirInsert(1, "10417", "Reporte Documentos", "IReporteDocumento", "Ppal", 3, "Reporte Documentos", "1041", 1, 0);

				//Informes de Gestion
				script += ConstruirInsert(1, "1042", "Informes Gestion", "IGGestion", "Ppal", 1, "Informes de Gestión", "104", 0, 0);
				script += ConstruirInsert(1, "10421", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "1042", 1, 0);
				script += ConstruirInsert(1, "104211", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "10421", 1, 0);
				script += ConstruirInsert(1, "104212", "Comisiones FP", "IComisiones", "Ppal", 2, "Comisiones Forma de Pago", "10421", 1, 0);
				script += ConstruirInsert(1, "104213", "Recaudo", "IComisiones", "Ppal", 2, "Comisiones por Recaudo", "10421", 1, 0);
				script += ConstruirInsert(1, "10422", "Costos", "ICostos", "Ppal", 1, "Informes de Costos", "1042", 1, 0);
				script += ConstruirInsert(1, "104221", "Utilidad Operativa", "IUtilidadOperativa", "Ppal", 1, "Utilidad Operativa", "10422", 1, 0);
				script += ConstruirInsert(1, "10423", "Informe Presupuestos", "IPresupuesto", "Ppal", 3, "Informe Presupuestos", "1042", 1, 0);

				//Informes de crm
				script += ConstruirInsert(1, "1043", "Informes CRM", "IGCrm", "Ppal", 3, "", "104", 0, 0);
				script += ConstruirInsert(1, "10431", "Informes CRM", "ICRM", "Ppal", 3, "Informes CRM", "1043", 1, 0);
				script += ConstruirInsert(1, "104311", "Agenda", "IAgenda", "Ppal", 3, "Agenda", "10431", 1, 0);
				script += ConstruirInsert(1, "104312", "Casos", "ICasos", "Ppal", 3, "Casos", "10431", 1, 0);
				script += ConstruirInsert(1, "104313", "Oportunidades", "IOportunidades", "Ppal", 3, "Oportunidades", "10431", 1, 0);
				script += ConstruirInsert(1, "104314", "Contratos", "IContratos", "Ppal", 3, "Contratos", "10431", 1, 0);
				script += ConstruirInsert(1, "104315", "Gestion Op", "GOp", "Ppal", 3, "Gestion Oportunidades", "10431", 1, 0);
				script += ConstruirInsert(1, "104316", "Casos validacion", "GOp", "Ppal", 3, "Casos validacion", "10431", 1, 0);
				script += ConstruirInsert(1, "104317", "Cumplimiento Fechas", "GOp", "Ppal", 3, "Cumplimiento Fechas", "10431", 1, 0);
				script += ConstruirInsert(1, "104318", "Tiempos", "GOp", "Ppal", 3, "Tiempos", "10431", 1, 0);
				script += ConstruirInsert(1, "10432", "Informes Telefonía", "ITelefonia", "Ppal", 3, "Informes Telefonia", "1043", 1, 0);
				script += ConstruirInsert(1, "104321", "Llamadas", "ITLlamadas", "Ppal", 3, "Llamadas", "10432", 1, 0);
				script += ConstruirInsert(1, "104322", "Servicio", "ITServicio", "Ppal", 3, "Servicio", "10432", 1, 0);
				script += ConstruirInsert(1, "10433", "Informes Mensajería", "IMensajeria", "Ppal", 3, "Informes Mensajería", "1043", 1, 0);
				script += ConstruirInsert(1, "104331", "Correos Bloqueados", "IMCorreosBloquedados", "Ppal", 3, "Correos Bloqueados", "10433", 1, 0);
				script += ConstruirInsert(1, "104332", "Correos Enviados", "IMCorreosEnviados", "Ppal", 3, "Correos Enviados", "10433", 1, 0);

				//Informes de ph
				script += ConstruirInsert(1, "1044", "Informes PH", "IGPH", "Ppal", 3, "", "104", 0, 0);
				script += ConstruirInsert(1, "10441", "Informes PH", "IPH", "Ppal", 3, "Informes PH", "1044", 1, 0);
				script += ConstruirInsert(1, "104411", "Inmuebles", "IInmuebles", "Ppal", 3, "Inmuebles", "10441", 1, 0);
				script += ConstruirInsert(1, "104412", "Novedades", "INovedades", "Ppal", 3, "Novedades", "10441", 1, 0);
				script += ConstruirInsert(1, "104413", "Facturacion", "IPhFacturacion", "Ppal", 3, "Parametros de Facturación", "10441", 1, 0);
				script += ConstruirInsert(1, "104414", "Facturacion Local", "IPhFacturacionLocal", "Ppal", 3, "Parametros de Facturación por local", "10441", 1, 0);
				script += ConstruirInsert(1, "104415", "Asambleas", "IPhAsambleas", "Ppal", 3, "Informe de Asambleas", "10441", 1, 0);
				script += ConstruirInsert(1, "104416", "Votaciones", "IPhVotaciones", "Ppal", 3, "Informe de Votaciones", "10441", 1, 0);

				// Informes Generales
				script += ConstruirInsert(1, "1045", "Informes Generales", "IGGenerales", "Ppal", 1, "", "104", 0, 0);
				script += ConstruirInsert(1, "10451", "Generales", "IGenerales", "Ppal", 1, "Informes Generales", "1045", 1, 0);
				script += ConstruirInsert(1, "104511", "Parametrizacion Contable", "IParametrizacionContable", "Ppal", 1, "Parametrizacion Contable", "10451", 1, 0);

				// Informes Formatos
				script += ConstruirInsert(1, "1046", "Informes Formatos", "IGFormatos", "Ppal", 1, "", "104", 0, 0);
				script += ConstruirInsert(1, "10461", "Formatos", "IFormatos", "Ppal", 3, "Informes de Formatos", "1046", 1, 0);

				// Informes Seguridad
				script += ConstruirInsert(1, "1049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "104", 0, 0);
				script += ConstruirInsert(1, "10491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "1049", 1, 0);
				script += ConstruirInsert(1, "104911", "Usuarios", "IUsuarios", "Ppal", 3, "Informe de Usuarios", "10491", 1, 0);
				script += ConstruirInsert(1, "104912", "Perfiles", "IPerfiles", "Ppal", 3, "Informe de Perfiles", "10491", 1, 0);
				script += ConstruirInsert(1, "104913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "10491", 1, 0);
				script += ConstruirInsert(1, "104914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "10491", 1, 0);
				script += ConstruirInsert(1, "104915", "Permisos Extras Perfil", "IPExPerfil", "Ppal", 3, "Informe de Permisos de Extras X Perfil", "10491", 1, 0);
				script += ConstruirInsert(1, "104916", "Permisos Extras Usuario", "IPExUsuario", "Ppal", 3, "Informe de Permisos de Extras X Usuario", "10491", 1, 0);
				script += ConstruirInsert(1, "104919", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "10491", 1, 0);

				//Herramientas
				script += ConstruirInsert(1, "105", "Herramientas", "Herramientas", "Ppal", -1, "", "1", 0, 1);
				script += ConstruirInsert(1, "1051", "Usuarios", "HGUsuarios", "Ppal", -1, "", "105", 0, 1);
				script += ConstruirInsert(1, "10511", "Usuarios", "HUsuarios", "Ppal", -1, "Maestro de Usuarios", "1051", 1, 1);
				script += ConstruirInsert(1, "10512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", -1, "Permisos X Usuario", "1051", 1, 1);
				script += ConstruirInsert(1, "10513", "Cambio Clave", "HCambioClave", "Ppal", -1, "Cambio de Clave del Usuario Actual", "1051", 1, 0);
				script += ConstruirInsert(1, "1052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "105", 0, 1);
				script += ConstruirInsert(1, "10521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "1052", 1, 1);
				script += ConstruirInsert(1, "10522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "1052", 1, 1);
				script += ConstruirInsert(1, "10523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "1052", 1, 1);
				script += ConstruirInsert(1, "10524", "Cambio Periodo", "HCambioPeriodo", "Ppal", 1, "Cambio Periodo x Perfil", "1052", 1, 0);
				script += ConstruirInsert(1, "1053", "Administracion", "HGAdministracion", "Ppal", -1, "Administracion", "105", 0, 1);
				script += ConstruirInsert(1, "10531", "Abrir Periodo", "HuCerrado", "Ppal", -1, "Abrir Periodo Actual", "1053", 1, 0);
				script += ConstruirInsert(1, "10532", "Parámetros", "HuParametros", "Ppal", -1, "Parámetros Generales del Sistema", "1053", 1, 0);
				script += ConstruirInsert(1, "10533", "Parametros Año", "HuParametrosAno", "Ppal", -1, "Parámetros x Año", "1053", 1, 1);
				script += ConstruirInsert(1, "10534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "1053", 1, 1);
				script += ConstruirInsert(1, "10535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "1053", 1, 0);
				script += ConstruirInsert(1, "10536", "Cambio Clave Compañía", "HACAMBIOCC", "Ppal", 1, "Cambio de clave compañias", "1053", 1, 0);
				script += ConstruirInsert(1, "10537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "1053", 1, 0);
				script += ConstruirInsert(1, "10538", "Copias de Seguridad", "HaCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "1053", 1, 0);
				script += ConstruirInsert(1, "10539", "Parámetros Cia", "HuParametrosCia", "Ppal", -1, "Parámetros Generales de la Compañia", "1053", 1, 0);
				script += ConstruirInsert(1, "105391", "Parámetros Cron", "HuParametrosCron", "Ppal", 2, "Parámetros Generales de HgiNet Cron", "1053", 1, 0);

				// Interfaz
				script += ConstruirInsert(1, "1054", "Interfaz", "HGInterfaz", "Ppal", -1, "", "105", 0, 0);
				script += ConstruirInsert(1, "10541", "Contabilidad", "HIContabilidad", "Ppal", -1, "Generar Información a la Contabilidad", "1054", 1, 0);
				script += ConstruirInsert(1, "10542", "Movimiento", "HIMovimiento", "Ppal", -1, "Exportar Movimiento", "1054", 1, 0);
				script += ConstruirInsert(1, "10543", "Archivos", "HInterfaz", "Ppal", -1, "Interfaz de archivos", "1054", 1, 0);

				//Utilitarios
				script += ConstruirInsert(1, "106", "Utilitarios", "Utilitarios", "Ppal", 1, "", "1", 0, 1);
				script += ConstruirInsert(1, "1061", "Conciliación Bancaria", "UGConciliacion", "Ppal", 2, "Conciliación Bancaria", "106", 0, 1);
				script += ConstruirInsert(1, "10611", "Extractos", "UCBExtracto", "Ppal", 2, "Extractos Bancarios", "1061", 1, 1);
				script += ConstruirInsert(1, "10612", "Conciliación", "UCBConciliacion", "Ppal", 2, "Conciliación Bancaria", "1061", 1, 0);
				script += ConstruirInsert(1, "1062", "Tesorería", "UGTesoreria", "Ppal", 1, "Tesorería", "106", 0, 1);
				script += ConstruirInsert(1, "10621", "Dispersión de Fondos", "UTPagos", "Ppal", 3, "Pago Electrónicos", "1062", 1, 0);
				script += ConstruirInsert(1, "10622", "Recaudo Empresarial", "URecaudoEmpresarial", "Ppal", 3, "Recaudo Empresarial", "1062", 1, 0);
				script += ConstruirInsert(1, "10623", "Programación Pagos", "UProgramacionPagos", "Ppal", 3, "Programación de Pagos a Proveedores", "1062", 1, 1);
				script += ConstruirInsert(1, "1063", "Utilidades", "UGUTilidades", "Ppal", 1, "Utilidades", "106", 0, 1);
				script += ConstruirInsert(1, "10631", "Generales", "UUGenerales", "Ppal", 1, "Utilidades Generales", "1063", 1, 0);
				//procesos o consultas dentro de las utilidades
				script += ConstruirInsert(1, "106311", "Inventario Periodos", "UInventarioPeriodos", "", 1, "Inventario Periodos", "10631", 1, 0);
				script += ConstruirInsert(1, "106312", "Cartera Periodos", "UCarteraPeriodos", "", 1, "Cartera Periodos", "10631", 1, 0);
				script += ConstruirInsert(1, "106313", "Pedidos Periodos", "UPedidosPeriodos", "Ppal", 1, "Pedidos Periodos", "10631", 1, 0);
				script += ConstruirInsert(1, "106314", "Bodega Detalle", "UBodegaDetalle", "Ppal", 1, "Bodega Detalle", "10631", 1, 0);
				script += ConstruirInsert(1, "106315", "Crea Presentacion", "UCreaPresentacion", "Ppal", 1, "Crea Presentacion", "10631", 1, 0);
				script += ConstruirInsert(1, "106316", "QuitarDV", "UQuitarDV", "Ppal", 1, "Cartera Periodos", "10631", 1, 0);
				script += ConstruirInsert(1, "106317", "Guardar Periodos", "UGuardarPeriodos", "Ppal", 1, "Guardar Periodos", "10631", 1, 0);
				script += ConstruirInsert(1, "106318", "Abrir Periodos", "UAbrirPeriodos", "Ppal", 1, "Abrir Periodos", "10631", 1, 0);
				script += ConstruirInsert(1, "106319", "RecalculaDV", "URecalculaDV", "Ppal", 1, "RecalculaDV", "10631", 1, 0);
				script += ConstruirInsert(1, "1063110", "Quita Espacios", "UQuitaEspacios", "Ppal", 1, "Quita Espacios", "10631", 1, 0);
				script += ConstruirInsert(1, "1063111", "Crea Lotes", "UCreaLotes", "Ppal", 1, "Crea Lotes", "10631", 1, 0);
				script += ConstruirInsert(1, "1063112", "Abrir Cajon", "UAbrirCajon", "Ppal", 1, "AbrirCajon", "10631", 1, 0);
				script += ConstruirInsert(1, "1063113", "Crea Dependencias", "UCreaDependencias", "Ppal", 1, "CreaDependencias", "10631", 1, 0);
				script += ConstruirInsert(1, "1063114", "Quita Espacios Bodega", "UQuitaEspaciosBodega", "Ppal", 1, "Quita Espacios Bodega", "10631", 1, 0);
				script += ConstruirInsert(1, "1063115", "Eliminar Documentos Factura E", "UEliminarDocumentosFacturaE", "Ppal", 1, "Eliminar Documentos Factura E", "10631", 1, 0);
				script += ConstruirInsert(1, "1063116", "Exportar Saldos Iniciales Inventarios", "UExportarSaldosII", "Ppal", 1, "Exportar Saldos Iniciales Inventarios", "10631", 1, 0);
				script += ConstruirInsert(1, "1063117", "Exportar Saldos Iniciales CXC", "UExportarSaldosICXC", "Ppal", 1, "Exportar Saldos Iniciales CXC", "10631", 1, 0);
				script += ConstruirInsert(1, "1063118", "Exportar Saldos Iniciales CxP", "UExportarSaldosICxP", "Ppal", 1, "Exportar Saldos Iniciales CxP", "10631", 1, 0);
				script += ConstruirInsert(1, "1063119", "Elimina historico de Movimiento", "UEliminaHistoricoM", "Ppal", 1, "Elimina historico de Movimiento", "10631", 1, 0);
				script += ConstruirInsert(1, "1063120", "Desconectar Usuarios", "UDesconectarUsuarios", "Ppal", 1, "Desconectar Usuarios", "10631", 1, 0);
				script += ConstruirInsert(1, "1063121", "Elimina Documentos Temporales", "UEliminaDocumentosTmp", "Ppal", 1, "Elimina Documentos Temporales", "10631", 1, 0);
				script += ConstruirInsert(1, "1063122", "Crea Cuota Generica", "UCreaCuotas", "Ppal", 1, "Crea Cuota Generica", "10631", 1, 0);
				script += ConstruirInsert(1, "1063123", "Eliminar Registros Balanza", "UEliminarRegistros", "Ppal", 1, "Eliminar Registros Balanza", "10631", 1, 0);

				script += ConstruirInsert(1, "10632", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Datos en tablas de movimiento", "1063", 1, 0);
				script += ConstruirInsert(1, "10633", "Transporte Datos", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "1063", 1, 0);
				script += ConstruirInsert(1, "106331", "Enviar", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "10633", 1, 0);
				script += ConstruirInsert(1, "106332", "Recibir", "UTransporteDatos", "Ppal", 2, "Transporte de Datos", "10633", 1, 0);
				script += ConstruirInsert(1, "10634", "Activar", "UActivaDocumentos", "Ppal", 1, "Activación de Documentos", "1063", 1, 0);
				script += ConstruirInsert(1, "10635", "Asignar Precios", "UAsingnarPreciosVenta", "Ppal", 2, "Asignar Precios de Venta", "1063", 1, 0);
				script += ConstruirInsert(1, "10636", "Genera Novedades", "UPedidos", "Ppal", 3, "Generación de Novedades", "1063", 1, 0);
				script += ConstruirInsert(1, "10637", "Admon turno", "UAdmonTurno", "Ppal", 3, "Administracion de turno", "1063", 1, 0);
				script += ConstruirInsert(1, "10638", "Mvto Caja", "UMovCaja", "Ppal", 3, "Movimientos de caja", "1063", 1, 0);
				script += ConstruirInsert(1, "10639", "Rango Intereses", "URangoIntereses", "Ppal", 3, "Control Rango Intereses", "1063", 1, 0);
				script += ConstruirInsert(1, "10640", "Cambiar Vendedor", "UActualizaVendedor", "Ppal", 3, "Cambiar Vendedor", "1063", 1, 0);
				script += ConstruirInsert(1, "10640A", "Decreto 551", "UDecreto551", "Ppal", 1, "Decreto 551", "1063", 1, 0);
				script += ConstruirInsert(1, "1064", "Intercambio de Datos", "UGIntercambioDatos", "Ppal", 3, "Intercambio De Datos", "106", 0, 0);
				script += ConstruirInsert(1, "10641", "Documentos Edi", "UIEdi", "Ppal", 3, "Documentos Edi", "1064", 1, 0);
				script += ConstruirInsert(1, "10642", "Documentos Wap", "UIWap", "Ppal", 3, "Documentos Wap", "1064", 1, 0);
				script += ConstruirInsert(1, "10643", "Envio Cartera", "UICartera", "Ppal", 3, "Envio Cartera", "1064", 1, 0);
				script += ConstruirInsert(1, "1065", "Cuadro de Mando", "UGCuadroMando", "Ppal", 3, "Cuadro de Mando", "106", 0, 1);
				script += ConstruirInsert(1, "10651", "Indicadores", "UCMIndicadores", "Ppal", 3, "Indicadores", "1065", 1, 1);
				script += ConstruirInsert(1, "10652", "Medicion", "UCMMedicion", "Ppal", 3, "Medicion", "1065", 1, 1);
				script += ConstruirInsert(1, "10653", "Analisis", "UCMAnalisis", "Ppal", 3, "Analisis", "1065", 1, 0);
				script += ConstruirInsert(1, "10654", "Acciones", "AAcciones", "Ppal", 3, "Registros de Acciones (Correctivas, preventivas, mejora, etc)", "1065", 1, 1);

				//Ojo muy delicado
				if (auth.empresa_identificacion.Equals("811021438"))
				{
					script += ConstruirInsert(1, "1069", "Hgi", "UGHgi", "Ppal", 3, "", "106", 0, 1);
					script += ConstruirInsert(1, "10691", "Registro", "UHRegistro", "Ppal", 3, "Registro de Licencias", "1069", 1, 1);
					script += ConstruirInsert(1, "10692", "Informes", "UHInformes", "Ppal", 3, "Informes de Registro", "1069", 1, 0);
				}

				//CRM
				script += ConstruirInsert(1, "107", "CRM", "Crm", "Ppal", 2, "", "1", 0, 1);
				script += ConstruirInsert(1, "1070", "Maestros CRM", "CGMaestrosCrm", "Ppal", 3, "Maestros CRM", "107", 0, 1);
				script += ConstruirInsert(1, "10701", "Areas", "CrmAreas", "Ppal", 3, "Areas de agrupamiento de los usuarios", "1070", 1, 1);
				script += ConstruirInsert(1, "10702", "Tipos de Casos", "CrmTipoEvento", "Ppal", 3, "Tipos de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10703", "Actividades de Casos", "CrmActividades", "Ppal", 3, "Actividades de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10704", "Diagnósticos de Casos", "CrmDiagnostico", "Ppal", 3, "Diagnósticos de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10705", "Estados", "CrmEstados", "Ppal", 3, "Estados de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10706", "Referencias de Casos", "CrmReferencia", "Ppal", 3, "Referencias de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10707", "Causas", "CrmCausas", "Ppal", 3, "Causas de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10708", "Versiones", "AVersiones", "Ppal", 3, "Versiones de Casos", "1070", 1, 1);
				script += ConstruirInsert(1, "10709", "Proveedores", "ACompetidores", "Ppal", 3, "Proveedores", "1070", 1, 1);
				script += ConstruirInsert(1, "107010", "Fuentes", "AFuentes", "Ppal", 3, "Fuentes", "1070", 1, 1);
				script += ConstruirInsert(1, "107011", "Resultados", "AResultados", "Ppal", 3, "Maestro de Resultados", "1070", 1, 1);
				script += ConstruirInsert(1, "107012", "MarcasRef", "AMarcasRef", "Ppal", 3, "Maestro de Marcas de Referencias", "1070", 1, 1);
				script += ConstruirInsert(1, "107013", "LineasRef", "ALineasRef", "Ppal", 3, "Maestro de Lineas de Referencias", "1070", 1, 1);
				script += ConstruirInsert(1, "107014", "Niveles", "ANiveles", "Ppal", 3, "Maestro de Niveles", "1070", 1, 1);
				script += ConstruirInsert(1, "107015", "Oportunidad Edades", "AOportunidadEdades", "Ppal", 3, "Maestro de Oportunidad Edades", "1070", 1, 1);
				script += ConstruirInsert(1, "107016", "Oportunidad Presupuesto", "AOportunidadPresupuesto", "Ppal", 3, "Maestro de Oportunidad Presupuesto", "1070", 1, 1);
				script += ConstruirInsert(1, "107017", "parametro 1 ", "ACrmParametro1", "Ppal", 3, "Maestro parametro1 CRM", "1070", 1, 1);
				script += ConstruirInsert(1, "107018", "parametro 2 ", "ACrmParametro2", "Ppal", 3, "Maestro parametro2 CRM", "1070", 1, 1);
				script += ConstruirInsert(1, "107019", "parametro 3 ", "ACrmParametro3", "Ppal", 3, "Maestro parametro3 CRM", "1070", 1, 1);
				script += ConstruirInsert(1, "107020", "Descuentos ", "ACrmDescuentos", "Ppal", 3, "Maestro de Descuentos", "1070", 1, 1);
				script += ConstruirInsert(1, "107021", "Campañas correos", "ACampanias", "Ppal", 3, "Maestro de Campañas correo", "1070", 1, 0);
				script += ConstruirInsert(1, "107022", "Campañas SMS", "ACampaniasSms", "Ppal", 3, "Maestro de Campañas SMS", "1070", 1, 0);
				script += ConstruirInsert(1, "107023", "parametro 4 ", "ACrmParametro4", "Ppal", 3, "Maestro parametro4 CRM", "1070", 1, 1);
				script += ConstruirInsert(1, "1071", "Servicio", "CGServicio", "Ppal", 3, "Servicio", "107", 0, 1);
				script += ConstruirInsert(1, "10711", "Contratos", "USContratos", "Ppal", 3, "Contratos de Terceros", "1071", 1, 1);
				script += ConstruirInsert(1, "10712", "Casos", "USRegistroCaso", "Ppal", 3, "Casos o Eventos x Tercero", "1071", 1, 1);
				script += ConstruirInsert(1, "10713", "Consulta Casos", "USConsultaCaso", "Ppal", 3, "Consulta y edición de Casos", "1071", 1, 0);
				script += ConstruirInsert(1, "10714", "Agenda", "USAgenda", "Ppal", 3, "Agenda de Citas", "1071", 1, 1);
				script += ConstruirInsert(1, "10715", "CDR", "USCDR", "Ppal", 3, "Call Detail Record", "1071", 1, 0);
				script += ConstruirInsert(1, "10716", "Gant", "USGant", "Ppal", 3, "Diagrama de Gant", "1071", 1, 0);
				script += ConstruirInsert(1, "1072", "Gestión Comercial", "CGGestionComercial", "Ppal", 3, "Gestión Comercial", "107", 0, 1);
				script += ConstruirInsert(1, "10721", "Oportunidades", "CGCOportunidades", "Ppal", 3, "Oportunidades de Negocio", "1072", 1, 1);
				script += ConstruirInsert(1, "10722", "Gestion Terceros", "CGCGestionTerceros", "Ppal", 3, "Gestión de Terceros", "1072", 1, 1);
				script += ConstruirInsert(1, "10723", "Tipo Encuestas", "ATipoEncuestas", "Ppal", 3, "Tipo Encuestas", "1072", 1, 0);
				script += ConstruirInsert(1, "10724", "Parametrización Puntos", "CGPuntos", "Ppal", 3, "Parametrización de Puntos", "1072", 1, 1);
				script += ConstruirInsert(1, "10725", "Ofertas", "CGOfertas", "Ppal", 3, "Ofertas", "1072", 1, 1);
				script += ConstruirInsert(1, "1073", "Visor Gerencial", "CGVisorGerencial", "Ppal", 2, "Visor Gerencial", "107", 0, 0);
				script += ConstruirInsert(1, "10731", "Visor Gerencial", "UFVisorGerencial", "Ppal", 2, "Consulta y Graficación de Movimientos", "1073", 1, 0);
				script += ConstruirInsert(1, "10732", "HgiNet Excel", "UFExcel", "Ppal", 3, "Archivos Excel Con Funciones HgiNet", "1073", 1, 0);
				script += ConstruirInsert(1, "1074", "Gestión Documental", "CGGestionDocumental", "Ppal", 3, "Gestión Documental", "107", 0, 1);
				script += ConstruirInsert(1, "10741", "Documentos", "UGestionDocumental", "Ppal", 3, "Gestión de Documentos", "1074", 1, 1);
				script += ConstruirInsert(1, "10742", "Clases", "AClasesDoc", "Ppal", 3, "Clases de Documento", "1074", 1, 1);
				script += ConstruirInsert(1, "10743", "Tipos", "ATiposDoc", "Ppal", 3, "Tipos de Documento", "1074", 1, 1);
				script += ConstruirInsert(1, "1075", "Gestión Correos", "GGestionCorreos", "Ppal", 3, "Gestión Correos", "107", 0, 0);
				script += ConstruirInsert(1, "10751", "Correos", "BCorreos", "Ppal", 3, "Correos", "1075", 1, 0);
				script += ConstruirInsert(1, "10752", "SMS", "BSms", "Ppal", 3, "SMS", "1075", 1, 0);

				//Opciones.idOpcion = "10752"
				//Opciones.nOpcion = "Correos Bloq"
				//Opciones.nControl = "BCorreosBloq"
				//Opciones.nMenu = "Ppal"
				//Opciones.nEdicion = 3
				//Opciones.ndescripcion = "Correos Bloqueados"
				//Opciones.OpcionPadre = "1075"
				//Opciones.IdImagen = 1
				//CrearOpcion(Opciones);

				//P.H
				script += ConstruirInsert(1, "108", "P.H", "Ph", "Ppal", 3, "", "1", 0, 1);
				script += ConstruirInsert(1, "1081", "General", "PHGGeneral", "Ppal", 3, "Opciones Generales de Propiedad Horizontal", "108", 0, 1);
				script += ConstruirInsert(1, "10811", "Inmuebles", "PHInmuebles", "Ppal", 3, "Inmuebles o locales", "1081", 1, 1);
				script += ConstruirInsert(1, "10812", "Horarios", "PHHorarios", "Ppal", 3, "Apertura y Cumplimiento de Horarios", "1081", 1, 1);
				script += ConstruirInsert(1, "10813", "Facturación", "PHFacturacion", "Ppal", 3, "Parámetros de Facturación", "1081", 1, 1);
				script += ConstruirInsert(1, "10814", "Novedades", "PHNovedades", "Ppal", 3, "Novedades de Facturación", "1081", 1, 1);
				script += ConstruirInsert(1, "10815", "Generar Documentos", "PHDocumentos", "Ppal", 3, "Generación de Documentos P.H", "1081", 1, 1);
				script += ConstruirInsert(1, "1082", "Asamblea", "PHGAsamblea", "Ppal", 3, "Manejo de Asamblea", "108", 0, 1);
				script += ConstruirInsert(1, "10821", "Registro", "PHAsamblea", "Ppal", 3, "Registro de Asambleas", "1082", 1, 1);
				script += ConstruirInsert(1, "10822", "Quorum", "PHQuorum", "Ppal", 3, "Consulta de Quorom", "1082", 1, 0);
				script += ConstruirInsert(1, "10823", "Votaciones", "PHVotaciones", "Ppal", 3, "Votaciones", "1082", 1, 1);

				//Otras Aplicaciones
				script += ConstruirInsert(1, "199", "Otras Aplicaciones", "UOtrasAP", "Ppal", 1, "", "1", 0, 0);
				script += ConstruirInsert(1, "1991", "Maestros", "UMOtrasAp", "Ppal", 1, "Maestros otras aplicaciones", "199", 0, 0);
				script += ConstruirInsert(1, "199101", "Plan de Cuentas", "APlanContable", "Ppal", 1, "Maestra PUC", "1991", 1, 0);

				script += PermisosCrm(auth);
				script += PermisosAdministrativoServiciosWeb(auth);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI ERP - Modulo Contable
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosContable(ObjAutenticacion auth)
		{
			try
			{
				byte seguridad_campos = 0;
				try
				{
					DataTable dt_empresa = ObtenerEmpresaUsuario(auth);
					seguridad_campos = System.Convert.ToByte(dt_empresa.Rows[0]["IntSeguridadEnCampos"]);
				}
				catch (Exception) { seguridad_campos = 0; }

				string script = "";

				script += ConstruirInsert(2, "2", "HGI Contable", "HgiNetContable", "Ppal", 1, "", "0", 0, 1);
				script += ConstruirInsert(2, "201", "Archivos", "Archivos", "Ppal", 1, "", "2", 0, 1);

				//GRUPO DE MAESTROS
				script += ConstruirInsert(2, "2011", "Maestros", "AGMaestros", "Ppal", 1, "", "201", 0, 1);
				script += ConstruirInsert(2, "20111", "Plan de Cuentas", "APlanContable", "Ppal", 1, "Maestra PUC", "2011", 1, 1);
				script += ConstruirInsert(2, "20112", "Areas", "AAreas", "Ppal", 1, "Maestra para categorizar los movimientos", "2011", 1, 1);
				script += ConstruirInsert(2, "20113", "Sucursales", "ASucursales", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1);
				script += ConstruirInsert(2, "20114", "Centro de Costos", "ACCosto", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1);
				script += ConstruirInsert(2, "20115", "Sub Centro de Costos", "ASubCCosto", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1);
				script += ConstruirInsert(2, "20116", "Grupos Contables", "AGruposC", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1);
				script += ConstruirInsert(2, "20117", "Ciudades", "ACiudades", "Ppal", 1, "Maestra para categorizar movimientos", "2011", 1, 1);
				script += ConstruirInsert(2, "20118", "Bancos", "ABancos", "Ppal", 3, "Maestro de Bancos", "2011", 1, 1);
				script += ConstruirInsert(2, "20119", "Estados", "CrmEstados", "Ppal", 3, "Estados de Casos", "2011", 1, 0);

				//GRUPO DE TERCEROS
				script += ConstruirInsert(2, "2012", "Terceros", "AGTerceros", "Ppal", 1, "", "201", 0, 1);
				script += ConstruirInsert(2, "20121", "Terceros", "ATerceros", "Ppal", 1, "Maestro de Terceros", "2012", 1, 1);

				if (seguridad_campos == 1)
				{
					script += ConstruirInsert(2, "2012101", "CupoCredito", "CupoCredito", "CupoCredito", 1, "CupoCredito", "20121", 2, 0);
					script += ConstruirInsert(2, "2012102", "Descuento", "Descuento", "Descuento", 1, "Descuento", "20121", 2, 0);
					script += ConstruirInsert(2, "2012103", "Plazo", "Plazo", "Plazo", 1, "Plazo", "20121", 2, 0);
					script += ConstruirInsert(2, "2012104", "Precios", "Precios", "Precios", 1, "Precios", "20121", 2, 0);
					script += ConstruirInsert(2, "2012105", "Tipo Tercero", "Tipo Tercero", "Tipo Tercero", 3, "Tipo Tercero", "20121", 2, 0);
				}

				script += ConstruirInsert(2, "20122", "Grupos Contables", "AGruposContables", "Ppal", 1, "Maestro de Grupos Contables", "2012", 1, 1);

				//Configuración
				script += ConstruirInsert(2, "2013", "Configuración", "AGConfiguracion", "Ppal", 1, "", "201", 0, 1);
				script += ConstruirInsert(2, "20131", "Empresas", "AEmpresas", "Ppal", 1, "Maestro de Empresas", "2013", 1, 1);
				script += ConstruirInsert(2, "20132", "Calendario", "ACalendario", "Ppal", 1, "Calendario del Sistema", "2013", 1, 1);
				script += ConstruirInsert(2, "20133", "Comprobantes", "AComprobantes", "Ppal", 1, "Maestro de Comprobantes", "2013", 1, 1);

				//Activos Fijos
				script += ConstruirInsert(2, "2014", "ActivosFijos", "AGActivosFijos", "Ppal", 3, "", "201", 0, 1);
				script += ConstruirInsert(2, "20141", "Activos", "AActivos", "Ppal", 3, "Maestro de Activos", "2014", 1, 1);
				script += ConstruirInsert(2, "20142", "Grupos Activos", "AGruposActivos", "Ppal", 3, "Maestro de Grupos Activos", "2014", 1, 1);
				script += ConstruirInsert(2, "20143", "Parametro 1", "AActParametro1", "Ppal", 3, "Maestra de parametro 1", "2014", 1, 1);
				script += ConstruirInsert(2, "20144", "Ubicaciones", "AUbicaciones", "Ppal", 3, "Maestra de Ubicaciones", "2014", 1, 1);

				script += ConstruirInsert(2, "202", "Movimientos", "Movimientos", "Ppal", 1, "", "2", 0, 1);
				script += ConstruirInsert(2, "2021", "Movimientos", "MGMovimientos", "Ppal", 1, "", "202", 0, 1);
				script += ConstruirInsert(2, "20211", "Documentos", "MDocumentos", "Ppal", 1, "Movimiento de Documentos", "2021", 1, 1);
				script += ConstruirInsert(2, "20212", "Consulta", "MDocConsulta", "Ppal", 3, "Consulta de Movimiento", "2021", 1, 0);
				script += ConstruirInsert(2, "2022", "Utilidades", "MGUtilidades", "Ppal", 1, "", "202", 0, 0);
				script += ConstruirInsert(2, "20221", "Presupuesto", "MPresupuesto", "Ppal", 3, "Presupuesto Contable", "2022", 1, 0);
				script += ConstruirInsert(2, "20222", "Certificados", "MCertificados", "Ppal", 3, "Certificados de Retención", "2022", 1, 0);

				//PROCESOS
				script += ConstruirInsert(2, "203", "Procesos", "Procesos", "Ppal", 1, "", "2", 0, 0);
				script += ConstruirInsert(2, "2031", "Generales", "PGenerales", "Ppal", 1, "Procesos Generales", "203", 1, 0);
				script += ConstruirInsert(2, "20311", "Actualiza Movimiento", "PActMovimiento", "Ppal", 1, "Actualiza Movimiento Contable", "203", 1, 0);
				script += ConstruirInsert(2, "20312", "Indirectos", "PIndirectos", "Ppal", 1, "Generación de Indirectos", "2031", 1, 0);
				script += ConstruirInsert(2, "20313", "Distribución Costo", "PDistribucionCosto", "Ppal", 3, "Proceso de Distribución de Costo", "2031", 1, 0);
				script += ConstruirInsert(2, "20314", "Depreciación", "PDepreciacion", "Ppal", 3, "Genera Depreciación de Activos", "2031", 1, 0);
				script += ConstruirInsert(2, "20315", "Diferidos", "PDiferidos", "Ppal", 1, "Genera Diferidos", "2031", 1, 0);
				script += ConstruirInsert(2, "20316", "Distribución de Valores", "PDistValores", "Ppal", 1, "Distribuye Valores", "2031", 1, 0);
				script += ConstruirInsert(2, "20317", "Cierre Anual", "PCierreAnual", "Ppal", 1, "Genera Cierre Anual", "2031", 1, 0);
				script += ConstruirInsert(2, "20318", "Retiro de Activos", "PRetiroActivos", "Ppal", 3, "Retiro de Activos", "2031", 1, 0);
				script += ConstruirInsert(2, "20319", "Cruce", "PCruce", "Ppal", 3, "Cruce de Saldo de cuentas", "2031", 1, 0);
				script += ConstruirInsert(2, "2032", "Otros", "POtros", "Ppal", 1, "Otros Procesos", "203", 1, 0);
				script += ConstruirInsert(2, "20320", "Ajuste Saldos Adm", "PAjusteSaldosAdm", "Ppal", 3, "Ajuste de Saldo de cuentas", "2032", 1, 0);
				script += ConstruirInsert(2, "20321", "Apertura", "PApertura", "Ppal", 1, "Proceso de Apertura NIIF", "2032", 1, 0);

				//Opciones.idOpcion = "20322"
				//Opciones.nOpcion = "Instrumentos Financieros"
				//Opciones.nControl = "PInstrumentosF"
				//Opciones.nMenu = "Ppal"
				//Opciones.nEdicion = 1
				//Opciones.ndescripcion = "Instrumentos Financieros"
				//Opciones.OpcionPadre = "2032"
				//Opciones.IdImagen = 1
				//CrearOpcion(Opciones);

				//INFORMES
				script += ConstruirInsert(2, "204", "Informes", "Informes", "Ppal", 1, "Informes", "2", 0, 0);

				//Informes de Maestros
				script += ConstruirInsert(2, "2041", "Generales", "IGGenerales", "Ppal", 1, "", "204", 0, 0);
				script += ConstruirInsert(2, "20411", "Maestros", "IMaestros", "Ppal", 1, "Informes Maestros", "2041", 1, 0);
				script += ConstruirInsert(2, "204111", "Terceros", "ITerceros", "Ppal", 1, "Terceros", "20411", 1, 0);
				script += ConstruirInsert(2, "204112", "Plan Contable", "IPlanContable", "Ppal", 1, "Plan Contable", "20411", 1, 0);
				script += ConstruirInsert(2, "204113", "Activos Fijos", "IActivosFijos", "Ppal", 1, "Maestro de Activos Fijos", "20411", 1, 0);
				script += ConstruirInsert(2, "20412", "Informes Contables", "IContables", "Ppal", 1, "Informes Contables", "2041", 1, 0);
				script += ConstruirInsert(2, "204121", "Balance de Prueba", "IBalancedePrueba", "Ppal", 1, "Balance de Prueba", "20412", 1, 0);
				script += ConstruirInsert(2, "204122", "Auxiliar", "IAuxiliar", "Ppal", 1, "Auxiliar", "20412", 1, 0);
				script += ConstruirInsert(2, "204123", "Comprobante Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Diario", "20412", 1, 0);
				script += ConstruirInsert(2, "204124", "Inventario y Balance", "IInventarioyBalance", "Ppal", 1, "Inventario y Balance", "20412", 1, 0);
				script += ConstruirInsert(2, "204125", "Libro Mayor", "ILibroMayor", "Ppal", 1, "Libro Mayor", "20412", 1, 0);
				script += ConstruirInsert(2, "204126", "Caja Diario", "ICajaDiario", "Ppal", 1, "Caja Diario", "20412", 1, 0);
				script += ConstruirInsert(2, "204127", "Cuenta y Razon", "ICuentayRazon", "Ppal", 1, "Cuenta y Razon", "20412", 1, 0);

				//ADMINISTRATIVOS
				script += ConstruirInsert(2, "20413", "Informes Administrativos", "IAdministrativos", "Ppal", 1, "Informes Administrativos", "2041", 1, 0);
				script += ConstruirInsert(2, "204131", "Documentos", "IDocumentos", "Ppal", 1, "Documentos", "20413", 1, 0);
				script += ConstruirInsert(2, "204132", "Documentos Año", "IDocumentosAño", "Ppal", 1, "Documentos Año", "20413", 1, 0);
				script += ConstruirInsert(2, "204133", "Activos Fijos", "IActivosFijos", "Ppal", 3, "Activos Fijos", "20413", 1, 0);
				script += ConstruirInsert(2, "204134", "Diferidos", "IDiferidos", "Ppal", 1, "Diferidos", "20413", 1, 0);
				script += ConstruirInsert(2, "204135", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "20413", 1, 0);
				script += ConstruirInsert(2, "204136", "Hojas Registrados", "IHojasRegistrados", "Ppal", 1, "Hojas Registrados", "20413", 1, 0);
				script += ConstruirInsert(2, "204137", "Saldos por Edades", "ISaldosXEdades", "Ppal", 1, "Informe de Saldos X edades", "20413", 1, 0);
				script += ConstruirInsert(2, "20414", "Informes Tributarios", "ITributarios", "Ppal", 2, "Informes Tributarios", "2041", 1, 0);
				script += ConstruirInsert(2, "204141", "Bases", "IBases", "Ppal", 1, "Bases", "20414", 1, 0);
				script += ConstruirInsert(2, "204142", "Certificado de RF a titulo de Renta", "ICertificadodeRFatitulodeRenta", "Ppal", 1, "Certificado de Retención en la Fuente a titulo de Renta", "20414", 1, 0);
				script += ConstruirInsert(2, "204143", "Certificado de RF a titulo de impuesto a las ventas", "ICertificadodeRFatitulodeimpuestoalasventas", "Ppal", 1, "Certificado de Retención en la fuenta a titulo de impuesto a las ventas", "20414", 1, 0);
				script += ConstruirInsert(2, "204144", "Certificado de Retención de ICA", "ICertificadodeRetencióndeICA", "Ppal", 1, "Certificado de Retención de ICA", "20414", 1, 0);
				//Informe.CboInforme.Properties.Items.Add("Certificado de Retención de ICA")
				script += ConstruirInsert(2, "20415", "Generador de Reportes", "IGenerador", "Ppal", 2, "Generador de Reportes", "2041", 1, 0);

				// Informes Seguridad
				script += ConstruirInsert(2, "2049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "204", 0, 0);
				script += ConstruirInsert(2, "20491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "2049", 1, 0);
				script += ConstruirInsert(2, "204911", "Usuarios", "IUsuarios", "Ppal", 3, "Informe de Usuarios", "20491", 1, 0);
				script += ConstruirInsert(2, "204912", "Perfiles", "IPerfiles", "Ppal", 3, "Informe de Perfiles", "20491", 1, 0);
				script += ConstruirInsert(2, "204913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "20491", 1, 0);
				script += ConstruirInsert(2, "204914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "20491", 1, 0);
				script += ConstruirInsert(2, "204915", "Auditoria", "IAuditoria", "Ppal", 1, "Auditoria", "20491", 1, 0);

				//Herramientas
				script += ConstruirInsert(2, "205", "Herramientas", "Herramientas", "Ppal", 1, "", "2", 0, 1);
				script += ConstruirInsert(2, "2051", "Usuarios", "HGUsuarios", "Ppal", 1, "", "205", 0, 1);
				script += ConstruirInsert(2, "20511", "Usuarios", "HUsuarios", "Ppal", 1, "Maestro de Usuarios", "2051", 1, 1);
				script += ConstruirInsert(2, "20512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", 1, "Permisos x Usuario", "2051", 1, 1);
				script += ConstruirInsert(2, "20513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "2051", 1, 0);
				script += ConstruirInsert(2, "2052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "205", 0, 1);
				script += ConstruirInsert(2, "20521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "2052", 1, 1);
				script += ConstruirInsert(2, "20522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "2052", 1, 1);
				script += ConstruirInsert(2, "20523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "2052", 1, 1);
				script += ConstruirInsert(2, "2053", "Administracion", "HGAdministracion", "Ppal", 1, "", "205", 0, 1);
				script += ConstruirInsert(2, "20531", "Abrir Periodo", "HuCerrado", "Ppal", 1, "Abrir Periodo Actual", "2053", 1, 0);
				script += ConstruirInsert(2, "20532", "Parámetros", "HuParametros", "Ppal", 1, "Parámetros Generales del Sistema", "2053", 1, 1);
				script += ConstruirInsert(2, "20533", "Parámetros Año", "HuParametrosAno", "Ppal", 1, "Parámetros x Año", "2053", 1, 1);
				script += ConstruirInsert(2, "20534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "2053", 1, 0);
				script += ConstruirInsert(2, "20535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "2053", 1, 0);
				script += ConstruirInsert(2, "20536", "Cambio Clave Compañía", "HaCambioCC", "Ppal", 1, "Cambio Clave Compañía", "2053", 1, 0);
				script += ConstruirInsert(2, "20537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "2053", 1, 0);
				script += ConstruirInsert(2, "20538", "Copias de Seguridad", "HaCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "2053", 1, 0);
				script += ConstruirInsert(2, "20539", "Parámetros Cia", "HuParametrosCia", "Ppal", -1, "Parámetros Generales de la Compañia", "2053", 1, 0);
				script += ConstruirInsert(2, "2054", "Datos Externos", "HGDatosExternos", "Ppal", 1, "", "205", 0, 0);
				script += ConstruirInsert(2, "20541", "Importar", "HEImportar", "Ppal", 1, "", "2054", 1, 0);
				script += ConstruirInsert(2, "20542", "Archivos", "HInterfaz", "Ppal", 1, "", "2054", 1, 0);
				script += ConstruirInsert(2, "20543", "Interfaz Cloud", "HEInterfazCloud", "Ppal", 1, "", "2054", 1, 0);
				script += ConstruirInsert(2, "2055", "Generales", "HGGenerales", "Ppal", 1, "", "205", 0, 0);
				script += ConstruirInsert(2, "20551", "Reportes", "AInformes", "Ppal", 1, "Maestro de Reportes", "2055", 1, 0);
				script += ConstruirInsert(2, "20552", "Generador de Reportes", "HGGeneradorRep", "Ppal", 1, "Generados de Reportes", "2055", 1, 0);

				//Utilitarios
				script += ConstruirInsert(2, "206", "Utilitarios", "Utilitarios", "Ppal", 1, "", "2", 0, 0);
				script += ConstruirInsert(2, "2061", "Generales", "UGGenerales", "Ppal", 1, "Utilidades Generales", "206", 0, 0);
				script += ConstruirInsert(2, "20611", "Visor Contable", "UGVisorContable", "Ppal", 3, "Visor Contable", "2061", 1, 0);
				script += ConstruirInsert(2, "20612", "ConciliacionAdm", "UGConciliacionAdm", "Ppal", 3, "oncilia Informacion Administrativa y contable", "2061", 1, 0);
				script += ConstruirInsert(2, "20613", "HgiNetExcel", "UFExcel", "Ppal", 3, "HgiNetExcel", "2061", 1, 0);
				script += ConstruirInsert(2, "2062", "Medios Magneticos", "UGMediosM", "Ppal", 2, "Medios Magneticos", "206", 0, 0);
				script += ConstruirInsert(2, "20621", "Definicion", "UMDefinicion", "Ppal", 2, "Definición de los medios magneticos", "2062", 1, 0);
				script += ConstruirInsert(2, "20622", "Generacion", "UMGeneracion", "Ppal", 2, "Generación de la información Exogena", "2062", 1, 0);
				script += ConstruirInsert(2, "20623", "Formatos", "AMMFormatos", "Ppal", 2, "Formatos de Medios Magneticos", "2062", 1, 0);
				script += ConstruirInsert(2, "20624", "Conceptos", "AMMConceptos", "Ppal", 2, "Conceptos de Medios Magneticos", "2062", 1, 0);
				script += ConstruirInsert(2, "2063", "Utilidades", "UGUtilidades", "Ppal", 2, "Utilidades", "206", 0, 0);
				script += ConstruirInsert(2, "20631", "Generales", "UUGenerales", "Ppal", 2, "Utilidades Generales", "2063", 1, 0);
				script += ConstruirInsert(2, "20632", "Consolidar", "UConsolidar", "Ppal", 3, "Consolidar Empresas", "2063", 1, 0);
				script += ConstruirInsert(2, "20633", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Datos en tablas de movimiento", "2063", 1, 0);
				script += ConstruirInsert(2, "20634", "Indicadores", "UIndicadores", "Ppal", 3, "Maestro de Indicadores", "2063", 1, 0);
				script += ConstruirInsert(2, "20635", "Mediciones", "UMediciones", "Ppal", 3, "Captura de Indicadores", "2063", 1, 0);
				script += ConstruirInsert(2, "20636", "TransporteDatos", "UCTransporteDatos", "Ppal", 3, "Transporte de Datos", "2063", 1, 0);
				script += ConstruirInsert(2, "20637", "Activar", "UCActivarFormato", "Ppal", 2, "Activar", "2063", 1, 0);
				script += ConstruirInsert(2, "20638", "Unir Empresas", "UCUnirEmpresas", "Ppal", 2, "Unir Empresas", "2063", 1, 0);
				script += ConstruirInsert(2, "2064", "Conciliación Bancaria", "UGConciliacion", "Ppal", 3, "Conciliación Bancaria", "206", 0, 0);
				script += ConstruirInsert(2, "20641", "Extractos", "UCBExtracto", "Ppal", 3, "Extractos Bancarios", "2064", 1, 0);
				script += ConstruirInsert(2, "20642", "Conciliación", "UCBConciliacion", "Ppal", 3, "Conciliación Bancaria", "2064", 1, 0);

				script += PermisosContableServiciosWeb(auth);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI ERP - Modulo Nómina
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosNomina(ObjAutenticacion auth)
		{
			try
			{
				string script = "";

				//script += ConstruirInsert(3, "0", "Opciones", "Opciones", "Ppal", 1, "", "0", 0, 1);
				script += ConstruirInsert(3, "3", "HGI Nomina", "HgiNetNomina", "Ppal", 1, "", "0", 0, 1);
				script += ConstruirInsert(3, "301", "Archivos", "Archivos", "Ppal", 1, "", "3", 0, 1);

				//GRUPO DE MAESTROS
				script += ConstruirInsert(3, "3011", "Maestros", "AGMaestros", "Ppal", 1, "", "301", 0, 1);
				script += ConstruirInsert(3, "30111", "Sucursales", "ASucursales", "Ppal", 1, "Maestro de Sucursales", "3011", 1, 1);
				script += ConstruirInsert(3, "30112", "Centros de Costo", "ACCostos", "Ppal", 1, "Maestro de Centros de Costo", "3011", 1, 1);
				script += ConstruirInsert(3, "30113", "SubCentros de Costo", "ASubCCostos", "Ppal", 1, "Maestro de SubCentros de Costo", "3011", 1, 1);
				script += ConstruirInsert(3, "30114", "Cargos", "ACargos", "Ppal", 1, "Maestro de Cargos", "3011", 1, 1);
				script += ConstruirInsert(3, "30115", "Instituciones", "AInstituciones", "Ppal", 1, "Maestro de Instituciones", "3011", 1, 1);
				script += ConstruirInsert(3, "30116", "Títulos", "ATitulos", "Ppal", 1, "Maestro de Títulos", "3011", 1, 1);
				script += ConstruirInsert(3, "30117", "Turnos", "ATurnos", "Ppal", 1, "Maestro de Turnos de Labor", "3011", 1, 1);
				script += ConstruirInsert(3, "30118", "Empleados", "AEmpleados", "Ppal", 1, "Maestro de Empleados", "3011", 1, 1);
				script += ConstruirInsert(3, "30119", "Evaluación", "AEvaluacion", "Ppal", 3, "Maestro de Evaluación", "3011", 1, 1);
				script += ConstruirInsert(3, "301191", "Diagnosticos", "ADiagnostico", "Ppal", 3, "Maestro de Diagnósticos", "3011", 1, 1);
				script += ConstruirInsert(3, "301192", "Puesto", "APuesto", "Ppal", 3, "Maestro de Puesto", "3011", 1, 1);
				script += ConstruirInsert(3, "301193", "Escolaridad", "AEscolaridad", "Ppal", 3, "Maestro de Escolaridad", "3011", 1, 1);
				script += ConstruirInsert(3, "301194", "Dotaciones", "ADotaciones", "Ppal", 3, "Maestro de Dotaciones", "3011", 1, 1);

				//GRUPO DE PARAFISCALES
				script += ConstruirInsert(3, "3012", "Parafiscales", "AGParafiscales", "Ppal", 1, "", "301", 0, 1);
				script += ConstruirInsert(3, "30121", "Fondos", "AFondos", "Ppal", 1, "Maestro de Fondos", "3012", 1, 1);
				script += ConstruirInsert(3, "30122", "Tarifas ARL", "ATarifasArp", "Ppal", 1, "Maestro de Tarifas Arl", "3012", 1, 1);
				script += ConstruirInsert(3, "30123", "Regímenes", "ARegimenes", "Ppal", 1, "Maestro de Regímenes", "3012", 1, 1);
				script += ConstruirInsert(3, "30124", "ReteFte", "AReteFte", "Ppal", 1, "Maestro de Retención en la Fuente", "3012", 1, 1);
				script += ConstruirInsert(3, "30125", "GruposUGPP", "AGruposUGPP", "Ppal", 3, "Maestro de Grupos Para UGPP", "3012", 1, 1);
				//script += ConstruirInsert(3, "30126", "ReteFteMin", "AReteFteMin", "Ppal", 1, "Maestro de Retención en la Fuente Mínima", "3012", 1, 1);

				//Configuración
				script += ConstruirInsert(3, "3013", "Configuración", "AGConfiguracion", "Ppal", 1, "", "301", 0, 1);
				script += ConstruirInsert(3, "30131", "Ciudades", "ACiudades", "Ppal", 1, "Maestro de Ciudades", "3013", 1, 1);
				script += ConstruirInsert(3, "30132", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "3013", 1, 1);
				script += ConstruirInsert(3, "30133", "Empresas", "AEmpresas", "Ppal", 1, "Maestro de Empresas", "3013", 1, 1);
				script += ConstruirInsert(3, "30134", "Calendario", "ACalendario", "Ppal", 1, "Calendario del Sistema", "3013", 1, 1);
				script += ConstruirInsert(3, "30135", "Conceptos", "AConceptos", "Ppal", 1, "Maestro de Conceptos", "3013", 1, 1);
				script += ConstruirInsert(3, "30136", "FormasPago", "AFormaPago", "Ppal", 1, "Formas de Pago", "3013", 1, 1);
				script += ConstruirInsert(3, "30137", "EntidadesFin", "AEntidadesFin", "Ppal", 1, "Entidades Financieras", "3013", 1, 1);


				script += ConstruirInsert(3, "302", "Movimiento", "Movimientos", "Ppal", 1, "", "3", 0, 1);

				//Novedades
				script += ConstruirInsert(3, "3021", "Novedades", "MGNovedades", "Ppal", 1, "", "302", 0, 1);
				script += ConstruirInsert(3, "30211", "Novedades por Empleado", "MEmpleado", "Ppal", 1, "Novedades por Empleado", "3021", 1, 1);
				script += ConstruirInsert(3, "30212", "Novedades por Concepto", "MConcepto", "Ppal", 1, "Novedades por Concepto", "3021", 1, 1);
				script += ConstruirInsert(3, "30213", "Novedades por por Empleado/Concepto", "MConEmpl", "Ppal", 1, "Novedades por Empleado/Concepto", "3021", 1, 1);
				script += ConstruirInsert(3, "30214", "Prestamos", "MPrestamos", "Ppal", 1, "Prestamos a Empleados", "3021", 1, 1);
				script += ConstruirInsert(3, "30215", "Saldos", "MSaldos", "Ppal", 1, "Saldos de Préstamos", "3021", 1, 1);
				script += ConstruirInsert(3, "30216", "Tiempo Laborado", "MTiempoLab", "Ppal", 3, "Tiempo Laborado", "3021", 1, 1);
				script += ConstruirInsert(3, "30217", "Incapacidades", "MIncapacidades", "Ppal", 3, "Incapacidades", "3021", 1, 1);

				//Dian
				script += ConstruirInsert(3, "30218", "NominaE", "NominaE", "Ppal", 1, "", "3", 0, 1);
				script += ConstruirInsert(3, "302181", "Nomina Electrónica", "NominaE", "Ppal", 1, "", "30218", 0, 1);
				script += ConstruirInsert(3, "3021811", "Envio", "NEnvio", "Ppal", 1, "Liquidación de Nómina", "302181", 1, 1);

				//Liquidación
				script += ConstruirInsert(3, "3022", "Liquidación", "MGLiquidacion", "Ppal", 1, "", "302", 0, 1);
				script += ConstruirInsert(3, "30221", "Liquidacion", "MLiquidacion", "Ppal", 1, "Liquidación de Nómina", "3022", 1, 1);

				//Recurso Humano
				script += ConstruirInsert(3, "3023", "Recurso Humano", "MGRecursoHumano", "Ppal", 3, "", "302", 0, 0);
				script += ConstruirInsert(3, "30231", "Evaluación de Desempeño", "MDesempeno", "Ppal", 3, "Evaluación de Desempeño", "3023", 1, 0);

				//Prestaciones
				script += ConstruirInsert(3, "3024", "Prestaciones", "MGPrestaciones", "Ppal", 1, "", "302", 0, 0);
				script += ConstruirInsert(3, "30241", "Cesantias", "MCesantias", "Ppal", 1, "Cesantias", "3024", 1, 0);
				script += ConstruirInsert(3, "30242", "Prima", "MPrimaS", "Ppal", 1, "Prima de Servicios", "3024", 1, 0);

				//PROCESOS
				script += ConstruirInsert(3, "303", "Procesos", "Procesos", "Ppal", 1, "", "3", 0, 0);
				script += ConstruirInsert(3, "3031", "Liquidación de Periodo", "PLiqPeriodo", "Ppal", 1, "Liquidación de Periodo", "303", 1, 0);
				script += ConstruirInsert(3, "3032", "Liquida Prima de Servicios", "PPrima", "Ppal", 1, "Liquida Prima de Servicios", "303", 1, 0);
				script += ConstruirInsert(3, "3033", "Vacaciones", "PVacaciones", "Ppal", 1, "Liquidación de Vacaciones", "303", 1, 0);
				script += ConstruirInsert(3, "30331", "Vacaciones Masivas ", "PVacacionesMasiva", "Ppal", 3, "Liquidación de Vacaciones Masiva", "303", 1, 0);
				script += ConstruirInsert(3, "3034", "Liquidación de Cesantias", "PCesantias", "Ppal", 1, "Liquidación de Cesantias", "303", 1, 0);
				script += ConstruirInsert(3, "3035", "Liquidación Definitiva", "PLiqDefinitiva", "Ppal", 1, "Liquidación Definitiva", "303", 1, 0);
				script += ConstruirInsert(3, "3036", "Cesantias Anticipadas", "PCesantiasAnt", "Ppal", 1, "Liquidación de Cesantias Anticipadas", "303", 1, 0);
				script += ConstruirInsert(3, "3037", "Saldos Contables", "PSaldoContable", "Ppal", 3, "Proceso de Saldos Contables", "303", 1, 0);
				script += ConstruirInsert(3, "3038", "Liquidación Definitiva Masiva", "PLiqDefinitivaMasiva", "Ppal", 1, "Liquidación Definitiva Masiva", "303", 1, 0);

				//INFORMES
				script += ConstruirInsert(3, "304", "Informes", "Informes", "Ppal", 1, "Informes", "3", 0, 0);

				//Informes de Maestros
				script += ConstruirInsert(3, "3041", "Informes Maestros", "IGMaestros", "Ppal", 1, "", "304", 0, 0);
				script += ConstruirInsert(3, "30411", "Informes Maestros", "IMaestros", "Ppal", 1, "Informes Maestros", "3041", 1, 0);
				script += ConstruirInsert(3, "304111", "Empleados", "IEmpleados", "Ppal", 1, "Empleados", "30411", 1, 0);
				script += ConstruirInsert(3, "304112", "Conceptos", "IConceptos", "Ppal", 1, "Conceptos", "30411", 1, 0);
				script += ConstruirInsert(3, "304113", "Dotación", "IDotacion", "Ppal", 3, "Dotación", "30411", 1, 0);

				//Informes Nómina
				script += ConstruirInsert(3, "3042", "Informes Nómina", "IGNomina", "Ppal", 1, "", "304", 0, 0);
				script += ConstruirInsert(3, "30421", "Liquidación", "INomina", "Ppal", 1, "Informes de Liquidación de Nómina", "3042", 3, 0);
				script += ConstruirInsert(3, "304211", "Relacion de Pagos", "IRelaciondePagos", "Ppal", 1, "Relacion de Pagos", "30421", 1, 0);
				script += ConstruirInsert(3, "304212", "Novedades", "INovedades", "Ppal", 1, "Novedades", "30421", 1, 0);
				script += ConstruirInsert(3, "304213", "Prenómina", "IPrenomina", "Ppal", 1, "Prenómina", "30421", 1, 0);
				script += ConstruirInsert(3, "304214", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "30421", 1, 0);
				script += ConstruirInsert(3, "304215", "Liquidacion", "ILiquidacion", "Ppal", 1, "Liquidacion", "30421", 1, 0);
				script += ConstruirInsert(3, "304216", "Ausentismo", "IAusentismo", "Ppal", 1, "Ausentismo", "30421", 1, 0);
				script += ConstruirInsert(3, "304217", "Novedades Turno", "INovedadesTurno", "Ppal", 1, "Novedades Turno", "30421", 1, 0);
				script += ConstruirInsert(3, "304218", "Empleados Turno", "IEmpleadosTurno", "Ppal", 1, "Empleados Turno", "30421", 1, 0);
				script += ConstruirInsert(3, "30422", "Planilla", "IPlanilla", "Ppal", 1, "Planilla de Pago de Nómina", "3042", 3, 0);

				//Informes Prestaciones Sociales
				script += ConstruirInsert(3, "3043", "Informes Prestaciones sociales", "IGPrestaciones", "Ppal", 1, "", "304", 0, 0);
				script += ConstruirInsert(3, "30431", "Informes Prestaciones Sociales", "IPrestaciones", "Ppal", 1, "Informes Prestaciones Sociales", "3043", 1, 0);
				script += ConstruirInsert(3, "304311", "Prima de Servicios", "IPrimadeServicios", "Ppal", 1, "Prima de Servicios", "30431", 1, 0);
				script += ConstruirInsert(3, "304312", "Cesantias", "ICesantias", "Ppal", 1, "Cesantias", "30431", 1, 0);
				script += ConstruirInsert(3, "304313", "Vacaciones", "IVacaciones", "Ppal", 1, "Vacaciones", "30431", 1, 0);
				script += ConstruirInsert(3, "304314", "Liquidacion Def", "ILiquidacionDef", "Ppal", 1, "Liquidacion Definitiva", "30431", 1, 0);
				script += ConstruirInsert(3, "304315", "Consolidado", "IConsolidado", "Ppal", 1, "Consolidado de Prestaciones", "30431", 1, 0);

				//Informes Seguridad Social
				script += ConstruirInsert(3, "3044", "Informes Seguridad Social", "IGSeguridadSocial", "Ppal", 1, "", "304", 0, 0);
				script += ConstruirInsert(3, "30441", "Informes Seguridad Social", "ISegSocial", "Ppal", 1, "Informes Seguridad Social", "3044", 1, 0);
				script += ConstruirInsert(3, "304411", "Aportes", "IAportes", "Ppal", 1, "Aportes", "30441", 1, 0);
				script += ConstruirInsert(3, "304412", "Incapacidades", "IIncapacidades", "Ppal", 3, "Incapacidades", "30441", 1, 0);

				//Informes Generales
				script += ConstruirInsert(3, "3045", "Informes Generales", "IGGenerales", "Ppal", 1, "", "304", 0, 0);
				script += ConstruirInsert(3, "30451", "Certificados", "ICertificados", "Ppal", 1, "Certificados", "3045", 1, 0);
				script += ConstruirInsert(3, "304511", "Carta Laboral", "ICartaLaboral", "Ppal", 1, "Carta Laboral", "30451", 1, 0);
				script += ConstruirInsert(3, "304512", "Certificado de Ingresos", "ICertificadodeIngresos", "Ppal", 1, "Certificado de Ingresos", "30451", 1, 0);
				script += ConstruirInsert(3, "30452", "Otros", "IOtros", "Ppal", 1, "Otros Informes", "3045", 1, 0);
				script += ConstruirInsert(3, "304521", "Contratos", "IContratos", "Ppal", 1, "Contratos", "30452", 1, 0);

				//Informes Saldos Contable
				script += ConstruirInsert(3, "3046", "Informes Saldos Contable", "IGSaldoContable", "Ppal", 1, "", "304", 0, 0);
				script += ConstruirInsert(3, "30461", "Saldo Contable", "ISaldoContable", "Ppal", 1, "Saldo Contable", "3046", 1, 0);

				// Informes Seguridad
				script += ConstruirInsert(3, "3049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "304", 0, 0);
				script += ConstruirInsert(3, "30491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes del Seguridad", "3049", 1, 0);
				script += ConstruirInsert(3, "304911", "Usuarios", "IUsuarios", "Ppal", 3, "Informes del Usuarios", "30491", 1, 0);
				script += ConstruirInsert(3, "304912", "Perfiles", "IPerfiles", "Ppal", 3, "Informes del Perfiles", "30491", 1, 0);
				script += ConstruirInsert(3, "304913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "30491", 1, 0);
				script += ConstruirInsert(3, "304914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "30491", 1, 0);
				script += ConstruirInsert(3, "304915", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "30491", 1, 0);

				//Herramientas
				script += ConstruirInsert(3, "305", "Herramientas", "Herramientas", "Ppal", 1, "", "3", 0, 1);
				script += ConstruirInsert(3, "3051", "Usuarios", "HGUsuarios", "Ppal", 1, "", "305", 0, 1);
				script += ConstruirInsert(3, "30511", "Usuarios", "HUsuarios", "Ppal", 1, "Maestro de Usuarios", "3051", 1, 1);
				script += ConstruirInsert(3, "30512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", 1, "Permisos x Usuario", "3051", 1, 1);
				script += ConstruirInsert(3, "30513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "3051", 1, 0);
				script += ConstruirInsert(3, "3052", "Perfiles", "HGPerfiles", "Ppal", 1, "Perfiles", "305", 0, 1);
				script += ConstruirInsert(3, "30521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "3052", 1, 1);
				script += ConstruirInsert(3, "30522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "3052", 1, 1);
				script += ConstruirInsert(3, "30523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "3052", 1, 1);
				script += ConstruirInsert(3, "3053", "Administracion", "HGAdministracion", "Ppal", 1, "Administracion", "305", 0, 1);
				script += ConstruirInsert(3, "30531", "Abrir Periodo", "HuCerrado", "Ppal", 1, "Abrir Periodo Actual", "3053", 1, 0);
				script += ConstruirInsert(3, "30532", "Parámetros", "HuParametros", "Ppal", 1, "Parámetros Generales del Sistema", "3053", 1, 1);
				script += ConstruirInsert(3, "30533", "Parametros Año", "HuParametrosAno", "Ppal", 1, "Parámetros x Año", "3053", 1, 1);
				script += ConstruirInsert(3, "30534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "3053", 1, 0);
				script += ConstruirInsert(3, "30535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "3053", 1, 0);
				script += ConstruirInsert(3, "30536", "Cambio Clave Compañias", "HCambioCC", "Ppal", 1, "Cambio Clave Compañias", "3053", 1, 0);
				script += ConstruirInsert(3, "30537", "Consultas", "HConsultas", "Ppal", 1, "Consultas a la base de datos", "3053", 1, 0);
				script += ConstruirInsert(3, "30538", "Copias de Seguridad", "HCopiasSeg", "Ppal", 1, "Realizar Copias de Seguridad de la BD actual", "3053", 1, 0);
				script += ConstruirInsert(3, "30539", "Parámetros Cia", "HuParametrosCia", "Ppal", 1, "Parámetros Generales de la Compañia", "3053", 1, 0);
				script += ConstruirInsert(3, "3054", "Interfaz", "HGInterfaz", "Ppal", 1, "", "305", 0, 0);
				script += ConstruirInsert(3, "30541", "Parametros Contabilidad", "HParContabilidad", "Ppal", 1, "Parametros de Interfaz Contable", "3054", 1, 0);
				script += ConstruirInsert(3, "30542", "Interfaz Contabilidad", "HEContabilidad", "Ppal", 1, "Generacion de Interfaz Contable", "3054", 1, 0);
				script += ConstruirInsert(3, "30543", "Interfaz Tesoreria", "HETesoreria", "Ppal", 3, "Generacion de Interfaz Tesoreria", "3054", 1, 0);
				script += ConstruirInsert(3, "30544", "Novedades", "HINovedades", "Ppal", 3, "Importacionde Novedades", "3054", 1, 0);
				script += ConstruirInsert(3, "30545", "Cesantias", "HICesantias", "Ppal", 3, "Exportacion de Cesantias", "3054", 1, 0);
				script += ConstruirInsert(3, "30546", "Archivos", "HInterfaz", "Ppal", 1, "Interfaz de archivos", "3054", 1, 0);

				//Utilitarios
				script += ConstruirInsert(3, "306", "Utilitarios", "Utilitarios", "Ppal", 1, "", "3", 0, 1);
				script += ConstruirInsert(3, "3061", "Exportar Datos", "UGGenerarDatos", "Ppal", 1, "Exportar Datos", "306", 0, 0);
				script += ConstruirInsert(3, "30611", "Planilla Unica", "UPlanillaU", "Ppal", 1, "Planilla Unica", "3061", 1, 0);
				script += ConstruirInsert(3, "30612", "Dispersión de Fondos", "UPagosElectronicos", "Ppal", 3, "Pagos Electronicos", "3061", 1, 0);
				script += ConstruirInsert(3, "30613", "UGPP", "UPlanillaUGPP", "Ppal", 3, "Genera Archivos UGPP", "3061", 1, 0);
				script += ConstruirInsert(3, "3062", "Utilitadades", "UGUtilitarios", "Ppal", 1, "Utilitarios", "306", 0, 0);
				script += ConstruirInsert(3, "30621", "Cambio Movimiento", "UCambioMvto", "Ppal", 1, "Cambio de Movimiento", "3062", 1, 0);
				script += ConstruirInsert(3, "30622", "Cambio Salarios", "UCambioSalario", "Ppal", 3, "Cambio de Salarios", "3062", 1, 0);
				script += ConstruirInsert(3, "30623", "Retencion en la fuente", "UGenPRetFte", "Ppal", 3, "Genera porcentajes para el procedimiento 2", "3062", 1, 0);
				script += ConstruirInsert(3, "30624", "Cambio Empleados", "UCambioEmpresaEmpl", "Ppal", 1, "Cambio de Empresa Empleados", "3062", 1, 0);
				script += ConstruirInsert(3, "30625", "Biométrico", "UBiometrico", "Ppal", 3, "Biométrico", "3062", 1, 0);

				//se valida que el registro no sea cloud para activar esta opcion
				if (auth.modo_control_serial != 2)
				{
					script += ConstruirInsert(3, "30626", "Cambio Empleado Compañia", "UCambioDeCompania", "Ppal", 3, "Cambio Empleado Compañia", "3062", 1, 0);
				}

				script += ConstruirInsert(3, "30627", "Generar Factura", "UGenerarFactura", "Ppal", 3, "Generar Factura", "3062", 1, 0);
				script += ConstruirInsert(3, "3063", "Correos", "UGCorreos", "Ppal", 3, "Correos", "306", 0, 0);
				script += ConstruirInsert(3, "30631", "Gestion", "UGestionCorreos", "Ppal", 3, "Gestion de Correos", "3063", 1, 0);
				script += ConstruirInsert(3, "3064", "Visor", "UGVisor", "Ppal", 2, "Visor", "3063", 0, 0);
				script += ConstruirInsert(3, "30641", "Visor", "UVisor", "Ppal", 3, "Visor", "3063", 1, 0);
				script += ConstruirInsert(3, "3065", "Gestión Documental", "CGGestionDocumental", "Ppal", 3, "Gestión Documental", "306", 0, 1);
				script += ConstruirInsert(3, "30651", "Documentos", "UGestionDocumental", "Ppal", 3, "Gestión Documental", "3065", 1, 1);
				script += ConstruirInsert(3, "30652", "Clases", "AClasesDoc", "Ppal", 3, "Clases de Documento", "3065", 1, 1);
				script += ConstruirInsert(3, "30653", "Tipos", "ATiposDoc", "Ppal", 3, "Tipos de Documento", "3065", 1, 1);

				//Otras Aplicaciones
				script += ConstruirInsert(3, "399", "Otras Aplicaciones", "UOtrasAP", "Ppal", 3, "", "3", 0, 1);
				script += ConstruirInsert(3, "3991", "Maestros", "UMOtrasAp", "Ppal", 3, "Maestros otras aplicaciones", "399", 0, 1);
				script += ConstruirInsert(3, "399101", "Plan de Cuentas", "APlanContable", "Ppal", 3, "Maestra PUC", "3991", 1, 1);

				script += PermisosNominaServiciosWeb(auth);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI ERP - Modulo Pos
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosPos(ObjAutenticacion auth)
		{
			try
			{
				byte seguridad_campos = 0;
				try
				{
					DataTable dt_empresa = ObtenerEmpresaUsuario(auth);
					seguridad_campos = System.Convert.ToByte(dt_empresa.Rows[0]["IntSeguridadEnCampos"]);
				}
				catch (Exception) { seguridad_campos = 0; }

				string script = "";

				//script += ConstruirInsert(4, "0", "Opciones", "Opciones", "Ppal", 1, "", "0", 0, 1);

				//HGI Pos
				script += ConstruirInsert(4, "4", "HGI POS", "HgiNetPos", "Ppal", 1, "", "0", 0, 1);
				script += ConstruirInsert(4, "401", "Archivos", "Archivos", "Ppal", 1, "", "4", 0, 1);

				//GRUPO DE MAESTROS
				script += ConstruirInsert(4, "4011", "Productos", "GProductos", "Ppal", 1, "", "401", 0, 1);
				script += ConstruirInsert(4, "40111", "Lineas", "ALineas", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1);
				script += ConstruirInsert(4, "40112", "Grupos", "AGrupos", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1);
				script += ConstruirInsert(4, "40113", "Clases", "AClases", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1);
				script += ConstruirInsert(4, "40114", "Tipos", "ATipos", "Ppal", 1, "Maestra para categorizar los productos", "4011", 1, 1);
				script += ConstruirInsert(4, "40115", "Productos", "AProductos", "Ppal", 1, "Maestro de Productos", "4011", 1, 1);

				if (seguridad_campos == 1)
				{
					script += ConstruirInsert(4, "4011501", "Costo", "Costo", "Ppal", 1, "Costo", "40115", 2, 0);
					script += ConstruirInsert(4, "4011502", "Descuento", "Descuento", "Ppal", 1, "Descuento", "40115", 2, 0);
					script += ConstruirInsert(4, "4011503", "DescuentoMax", "DescuentoMax", "Ppal", 1, "DescuentoMax", "40115", 2, 0);
					script += ConstruirInsert(4, "4011504", "Margen", "Margen", "Ppal", 1, "Margen", "40115", 2, 0);
					script += ConstruirInsert(4, "4011505", "Tipo Tercero", "Tipo Tercero", "Tipo Tercero", 3, "Tipo Tercero", "40115", 2, 0);
				}

				script += ConstruirInsert(4, "40116", "Ensamble", "AEnsamble", "Ppal", 3, "Kits de Productos", "4011", 1, 1);
				script += ConstruirInsert(4, "40117", "Cajas", "ACajas", "Ppal", 1, "Maestro General Cajas", "4011", 1, 1);
				script += ConstruirInsert(4, "40118", "Estaciones", "AEstaciones", "Ppal", 1, "Maestro General Estaciones", "4011", 1, 1);
				script += ConstruirInsert(4, "40119", "Parametro 1 Productos", "AProdParametro1", "Ppal", 1, "Maestro Parametro1 de Productos", "4011", 1, 0);
				script += ConstruirInsert(4, "401191", "Establecimientos", "AEstablecimientos", "Ppal", 1, "Maestro de Establecimientos", "4011", 1, 1);
				script += ConstruirInsert(4, "401192", "Tallas", "ATallas", "Ppal", 3, "Maestro de Tallas", "4011", 1, 1);
				script += ConstruirInsert(4, "401193", "Colores", "AColores", "Ppal", 3, "Maestro de Colores", "4011", 1, 1);
				script += ConstruirInsert(4, "401194", "Parametro 2 Productos", "AProdParametro2", "Ppal", 3, "Maestro Parametro2 de Productos", "4011", 1, 0);
				script += ConstruirInsert(4, "401195", "Parametro 3 Productos", "AProdParametro3", "Ppal", 3, "Maestro Parametrode Productos", "4011", 1, 0);
				script += ConstruirInsert(4, "401196", "Parametro 1 Pos", "APosParametro1", "Ppal", 3, "Maestro Parametro pos", "4011", 1, 0);
				script += ConstruirInsert(4, "401197", "Parametro 2 Pos", "APosParametro2", "Ppal", 3, "Maestro Parametro Pos", "4011", 1, 0);

				//GRUPO DE TERCEROS
				script += ConstruirInsert(4, "4012", "Terceros", "AGrupo2", "Ppal", 1, "", "401", 0, 1);
				script += ConstruirInsert(4, "40121", "Tipos Tercero", "ATiposTercero", "Ppal", 1, "Maestro de Clasificación de terceros", "4012", 1, 1);
				script += ConstruirInsert(4, "40122", "Terceros", "ATerceros", "Ppal", 1, "Maestro de terceros", "4012", 1, 1);

				if (seguridad_campos == 1)
				{

					script += ConstruirInsert(4, "4012201", "CupoCredito", "CupoCredito", "Ppal", 1, "CupoCredito", "40122", 2, 0);
					script += ConstruirInsert(4, "4012202", "Descuento", "Descuento", "Ppal", 1, "Descuento", "40122", 2, 0);
					script += ConstruirInsert(4, "4012203", "Plazo", "Plazo", "Ppal", 1, "Plazo", "40122", 2, 0);
					script += ConstruirInsert(4, "4012204", "Precios", "Precios", "Ppal", 1, "Precios", "40122", 2, 0);
				}

				script += ConstruirInsert(4, "40123", "Vendedores", "AVendedores", "Ppal", 1, "Maestro de Vendedores", "4012", 1, 1);
				script += ConstruirInsert(4, "40124", "Parametro 1 Tercero", "ATerParametro1", "Ppal", 3, "Maestro Parametro1 de Terceros", "4012", 1, 1);
				script += ConstruirInsert(4, "40127", "Actividades Eco", "AActividadEco", "Ppal", 1, "Maestro de Actividades Económicas", "4012", 1, 1);

				//GRUPO DE LOCALIZACION
				script += ConstruirInsert(4, "4013", "Localización", "AGrupo3", "Ppal", 1, "", "401", 0, 1);
				script += ConstruirInsert(4, "40131", "Bodegas", "ABodegas", "Ppal", 1, "Maestro de Bodegas", "4013", 1, 1);
				script += ConstruirInsert(4, "40132", "Zonas", "AZonas", "Ppal", 1, "Maestro de Zonas", "4013", 1, 1);
				script += ConstruirInsert(4, "40133", "Ciudades", "ACiudades", "Ppal", 1, "Maestro de Ciudades", "4013", 1, 1);
				script += ConstruirInsert(4, "40135", "Parametro 1 documentos", "ADocParametro1", "Ppal", 1, "Maestro de Parametro1", "4013", 1, 1);

				//IMPUESTOS Y UNIDADES
				script += ConstruirInsert(4, "4014", "Impuestos y Unidades", "AGrupo4", "Ppal", 1, "", "401", 0, 1);
				script += ConstruirInsert(4, "40141", "Tarifas de Iva", "ATarifasIva", "Ppal", 1, "Tarifas de Clasificación de Iva", "4014", 1, 1);
				script += ConstruirInsert(4, "40142", "Tabla de Retención en la Fte", "AReteFte", "Ppal", 1, "Maestro de Retención en la Fte", "4014", 1, 1);
				script += ConstruirInsert(4, "40143", "Formas de Pago", "AFormaPago", "Ppal", 1, "Maestro Formas de Pago", "4014", 1, 1);
				script += ConstruirInsert(4, "40144", "Conceptos Pago", "AConceptosPago", "Ppal", 3, "Maestro de Conceptos Pago", "4014", 1, 1);
				script += ConstruirInsert(4, "40147", "Unidades", "AUnidades", "Ppal", 1, "Maestro de Unidades para Clasificación de Productos", "4014", 1, 1);
				script += ConstruirInsert(4, "40149", "Bancos", "ABancos", "Ppal", 1, "Maestro de Bancos", "4014", 1, 1);
				script += ConstruirInsert(4, "401491", "Tarifas de Impuesto1", "AImpuesto1", "Ppal", -1, "Tarifas de Impuesto1", "4014", 1, 1);
				script += ConstruirInsert(4, "401493", "Tarifas Cree de Impuesto1", "ATarifasCree", "Ppal", 1, "Tarifas del Cree", "4014", 1, 1);
				script += ConstruirInsert(4, "401494", "Denominaciones", "ADenominaciones", "Ppal", 1, "Denominaciones de moneda", "4014", 1, 1);

				//Configuración
				script += ConstruirInsert(4, "4015", "Configuración", "AGrupo5", "Ppal", 1, "", "401", 0, 1);
				script += ConstruirInsert(4, "40151", "Empresas", "AEmpresas", "Ppal", 1, "Maestro de Empresas", "4015", 1, 1);
				script += ConstruirInsert(4, "40152", "Calendario", "ACalendario", "Ppal", 1, "Calendario del Sistema", "4015", 1, 1);
				script += ConstruirInsert(4, "40153", "Transacciones", "ATransacciones", "Ppal", 1, "Maestro de Transacciones", "4015", 1, 1);

				//Movimiento
				script += ConstruirInsert(4, "402", "Movimiento", "Movimiento", "Ppal", 1, "", "4", 0, 1);
				script += ConstruirInsert(4, "4021", "Movimientos", "Movimientos", "Ppal", 1, "Movimientos", "402", 0, 1);
				script += ConstruirInsert(4, "40211", "Documentos", "MDocumentos", "Ppal", 1, "Movimiento de Documentos", "4021", 1, 1);
				script += ConstruirInsert(4, "402111", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "40211", 1, 0);
				script += ConstruirInsert(4, "40212", "Movimientos de Caja", "MMovCaja", "Ppal", 1, "Movimientos de Caja", "4021", 1, 0);
				script += ConstruirInsert(4, "40213", "Punto de Venta", "MPtoVenta", "Ppal", 1, "Punto de Venta", "4021", 1, 0);
				script += ConstruirInsert(4, "402131", "DIAN", "BtnDIAN", "DIAN", -1, "Envia Documento A la DIAN", "40213", 1, 0);
				script += ConstruirInsert(4, "40214", "Punto de Venta Tactil", "MPtoVentaTactil", "Ppal", 3, "Punto de Venta Táctil", "4021", 1, 0);
				script += ConstruirInsert(4, "402141", "Pago", "CmdPago", "Pago", 3, "Permite mostra laventana depago del F3", "40214", 1, 0);
				script += ConstruirInsert(4, "402142", "Comanda", "CmdComanda", "Comanda", 3, "Permite imprimir la comanda", "40214", 1, 0);
				script += ConstruirInsert(4, "402143", "Abrir cajon", "CmdAbrirCajon", "AbrirCajon", 3, "Abre cajon moneder", "40214", 1, 0);
				script += ConstruirInsert(4, "40215", "Pagos", "MPagos", "Ppal", 3, "Pago de Documentos", "4021", 1, 1);
				script += ConstruirInsert(4, "40216", "Consula de Productos", "MconsultaProducto", "Ppal", 1, "Consulta de productos", "4021", 1, 0);
				script += ConstruirInsert(4, "4022", "Herramientas", "GHerramientas", "Ppal", 1, "Herramientas", "402", 0, 1);
				script += ConstruirInsert(4, "40221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 3, "Toma Física de Inventario", "4022", 1, 1);
				script += ConstruirInsert(4, "4023", "Facturación Electrónica", "FacturaE", "Ppal", 1, "", "4", 0, 1);
				script += ConstruirInsert(4, "40231", "FacturaE", "FGFacturaE", "Ppal", 1, "FacturaE", "4023", 0, 1);
				script += ConstruirInsert(4, "402311", "Factura E", "MFacturaE", "Ppal", 1, "Facturación Electrónica", "40231", 1, 1);
				script += ConstruirInsert(4, "40232", "Adquiriente", "FGRecepcion", "Ppal", -1, "Recepción", "4023", 0, 1);
				script += ConstruirInsert(4, "402321", "Recepción", "MAutorizaRecepcion", "Ppal", 1, "Adquiriente", "40232", 1, 1);
				script += ConstruirInsert(4, "402322", "Gestion", "MAdquiriente", "Ppal", 1, "Adquiriente", "40232", 1, 1);

				//PROCESOS
				script += ConstruirInsert(4, "403", "Procesos", "Procesos", "Ppal", 1, "", "4", 0, 0);
				script += ConstruirInsert(4, "4031", "Generales", "Generales", "Ppal", 1, "Generales", "403", 0, 0);
				script += ConstruirInsert(4, "40311", "Inventario", "PInventario", "Ppal", 1, "Generación de Inventario", "4031", 1, 0);
				script += ConstruirInsert(4, "40312", "Cartera", "PCartera", "Ppal", 3, "Generación de Cartera", "4031", 1, 0);
				script += ConstruirInsert(4, "40314", "Puntos", "PPuntos", "Ppal", 3, "Puntos", "4031", 1, 0);

				//Opciones.idOpcion = "1033"
				//Opciones.nOpcion = "Pedidos"
				//Opciones.nControl = "PPedidos"
				//Opciones.nMenu = "Ppal"
				//Opciones.nEdicion = 1
				//Opciones.ndescripcion = "Pedidos"
				//Opciones.OpcionPadre = "103"
				//Opciones.IdImagen = 1
				//CrearOpcion(Opciones);

				//INFORMES
				script += ConstruirInsert(4, "404", "Informes", "Informes", "Ppal", 1, "Informes", "4", 0, 0);

				//Informes mAESTROS
				script += ConstruirInsert(4, "4040", "Informes Maestros", "IGrupo5", "Ppal", 1, "", "404", 0, 0);
				script += ConstruirInsert(4, "40401", "Maestros", "IMaestros", "Ppal", 1, "Informes de Maestros", "4040", 1, 0);
				script += ConstruirInsert(4, "404011", "Productos", "IProductos", "Ppal", 1, "Productos", "40401", 1, 0);
				script += ConstruirInsert(4, "404012", "Terceros", "ITerceros", "Ppal", 1, "Terceros", "40401", 1, 0);

				//Informes de Movimientos
				script += ConstruirInsert(4, "4041", "Informes Movimiento", "IGMovimiento", "Ppal", 1, "", "404", 0, 0);
				script += ConstruirInsert(4, "40411", "Documentos", "IDocumentos", "Ppal", 1, "Informes de Documentos", "4041", 1, 0);
				script += ConstruirInsert(4, "404111", "Documentos", "IDocumentos", "Ppal", 1, "Documentos", "40411", 1, 0);
				script += ConstruirInsert(4, "404112", "DocumentosT", "IDocumentosT", "Ppal", 1, "DocumentosT", "40411", 1, 0);
				script += ConstruirInsert(4, "404113", "Detalle", "IDetalle", "Ppal", 1, "Detalle", "40411", 1, 0);
				script += ConstruirInsert(4, "404114", "DetalleT", "IDetalleT", "Ppal", 1, "DetalleT", "40411", 1, 0);
				script += ConstruirInsert(4, "404115", "Comparativo", "IComparativo", "Ppal", 1, "Comparativo", "40411", 1, 0);
				script += ConstruirInsert(4, "404116", "Consecutivos", "IConsecutivos", "Ppal", 1, "Consecutivos", "40411", 1, 0);
				script += ConstruirInsert(4, "404117", "Comprobante Informe Diario", "IComprobanteDiario", "Ppal", 1, "Comprobante Informe Diario", "40411", 1, 0);
				script += ConstruirInsert(4, "404118", "Comprobante Informe Diario-T", "IComprobanteDiario-T", "Ppal", 1, "Comprobante Informe Diario", "40411", 1, 0);
				script += ConstruirInsert(4, "404119", "Cuadre", "ICuadre", "Ppal", 1, "Cuadre", "40411", 1, 0);
				script += ConstruirInsert(4, "4041191", "Documentos-Pago", "IDocumentos-Pago", "Ppal", 1, "Documentos-Pago", "40411", 1, 0);
				script += ConstruirInsert(4, "4041192", "Documentos-Detalle", "IDocumentos-Detalle", "Ppal", 1, "Documentos-Detalle", "40411", 1, 0);
				script += ConstruirInsert(4, "4041193", "Formas De Pago", "IDocumentos", "Ppal", 1, "Formas De Pago", "40411", 1, 0);
				script += ConstruirInsert(4, "40412", "Cartera", "ICartera", "Ppal", 3, "Informes de Cartera", "4041", 1, 0);
				script += ConstruirInsert(4, "404121", "Cartera x Edades", "ICarteraxEdades", "Ppal", 3, "Cartera x Edades", "40412", 1, 0);
				script += ConstruirInsert(4, "404122", "Cartera x Tipo", "ICarteraxTipo", "Ppal", 3, "Cartera x Tipo", "40412", 1, 0);
				script += ConstruirInsert(4, "404123", "Extracto", "IExtracto", "Ppal", 3, "Extracto", "40412", 1, 0);
				script += ConstruirInsert(4, "404124", "Pagos", "IPagos", "Ppal", 3, "Pagos", "40412", 1, 0);
				script += ConstruirInsert(4, "404125", "PagosDet", "IPagosDet", "Ppal", 3, "PagosDet", "40412", 1, 0);
				script += ConstruirInsert(4, "404126", "Pagos Combinados", "IPagosCombinados", "Ppal", 3, "Pagos Combinados", "40412", 1, 0);
				script += ConstruirInsert(4, "404127", "Movimiento", "IMovimiento", "Ppal", 3, "Movimiento", "40412", 1, 0);
				script += ConstruirInsert(4, "40413", "Inventarios", "IInventarios", "Ppal", 1, "Informes de Inventarios", "4041", 1, 0);
				script += ConstruirInsert(4, "404131", "Kardex", "IKardex", "Ppal", 1, "Kardex", "40413", 1, 0);
				script += ConstruirInsert(4, "404132", "Saldos", "ISaldos", "Ppal", 1, "Saldos", "40413", 1, 0);
				script += ConstruirInsert(4, "404133", "Máximos y Mínimos", "IMaximosyMinimos", "Ppal", 2, "Máximos y Mínimos", "40413", 1, 0);
				script += ConstruirInsert(4, "404134", "Diferencias en Físico", "IDiferenciasenFisico", "Ppal", 1, "Diferencias en Físico", "40413", 1, 0);
				script += ConstruirInsert(4, "404135", "Rotación de Inventarios", "IRotaciondeInventarios", "Ppal", 1, "Rotación de Inventarios", "40413", 1, 0);
				script += ConstruirInsert(4, "404136", "Productos Sin Movimiento", "IProductosSinMovimiento", "Ppal", 1, "Productos Sin Movimiento", "40413", 1, 0);
				script += ConstruirInsert(4, "404137", "Ensamble", "IEnsamble", "Ppal", 2, "Ensamble", "40413", 1, 0);
				script += ConstruirInsert(4, "404138", "Ultimo Costo", "IUltimoCosto", "Ppal", 1, "Ultimo Costo", "40413", 3, 0);

				/*if (auth.app_edicion_codigo >= 3)
					CrearOpcion(Opciones);*/

				script += ConstruirInsert(4, "404138", "Saldos Vs Pedidos", "ISaldosVsPedidos", "Ppal", 1, "Saldos Vs Pedidos", "40413", 1, 0);
				//CrearOpcion(Opciones);
				script += ConstruirInsert(4, "404139", "Movimiento", "IMovimiento", "Ppal", 1, "Movimiento de Productos", "40413", 1, 0);

				//Punto de venta
				script += ConstruirInsert(4, "40414", "Punto de Venta", "IPtoVenta", "Ppal", 1, "Informes del Punto de Venta", "4041", 1, 0);
				script += ConstruirInsert(4, "404141", "Caja", "ICaja", "Ppal", 1, "Caja", "40414", 1, 0);
				script += ConstruirInsert(4, "404142", "Denominacion", "IDenominacion", "Ppal", 1, "Mvto por Denominacion", "40414", 1, 0);
				script += ConstruirInsert(4, "404143", "Detalle Caja", "IDetalleCaja", "Ppal", 1, "Detalle Caja", "40414", 1, 0);

				script += ConstruirInsert(4, "40415", "Reporte Documentos", "IReporteDocumento", "Ppal", 3, "Reporte Documentos", "4041", 1, 0);
				//script += ConstruirInsert(4, "404151", "Reporte Documentos", "IReporteDocumento", "Ppal", 3, "Reporte Documentos", "40415", 1, 0);

				//Informes de Gestion
				script += ConstruirInsert(4, "4042", "Informes Gestion", "IGGestion", "Ppal", 1, "Informes Gestion", "404", 0, 0);
				//script += ConstruirInsert(4, "40421", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "4042", 1, 1);
				//script += ConstruirInsert(4, "404211", "Comisiones", "IComisiones", "Ppal", 2, "Comisiones", "40421", 1, 1);
				script += ConstruirInsert(4, "40422", "Costos", "ICostos", "Ppal", 3, "Informes de Costos", "4042", 1, 0);
				script += ConstruirInsert(4, "404221", "Utilidad Operativa", "IUtilidadOperativa", "Ppal", 3, "Utilidad Operativa", "40422", 1, 0);

				// Informes Seguridad
				script += ConstruirInsert(4, "4049", "Informes del Sistema", "IGSistema", "Ppal", 1, "Informes del Sistema", "404", 0, 0);
				script += ConstruirInsert(4, "40491", "Seguridad", "ISeguridad", "Ppal", 1, "Informes de Seguridad", "4049", 1, 0);
				script += ConstruirInsert(4, "404911", "Usuarios", "IUsuarios", "Ppal", 3, "Informes de Usuarios", "40491", 1, 0);
				script += ConstruirInsert(4, "404912", "Perfiles", "IPerfiles", "Ppal", 3, "Informes de Perfiles", "40491", 1, 0);
				script += ConstruirInsert(4, "404913", "Permisos Usuario", "IPUsuario", "Ppal", 3, "Informe de Permisos X Usuario", "40491", 1, 0);
				script += ConstruirInsert(4, "404914", "Permisos Perfil", "IPPerfil", "Ppal", 3, "Informe de Permisos X Perfil", "40491", 1, 0);
				script += ConstruirInsert(4, "404915", "Auditoria", "IAuditoria", "Ppal", 1, "Informe de Auditoria", "40491", 1, 0);

				//Herramientas
				script += ConstruirInsert(4, "405", "Herramientas", "Herramientas", "Ppal", 1, "", "4", 0, 1);
				script += ConstruirInsert(4, "4051", "Usuarios", "GUsuarios", "Ppal", 1, "", "405", 0, 1);
				script += ConstruirInsert(4, "40511", "Usuarios", "HUsuarios", "Ppal", 1, "Maestro de Usuarios", "4051", 1, 1);
				script += ConstruirInsert(4, "40512", "Permisos x Usuario", "HPermisosUsuario", "Ppal", 1, "Permisos x Usuario", "4051", 1, 1);
				script += ConstruirInsert(4, "40513", "Cambio Clave", "HCambioClave", "Ppal", 1, "Cambio de Clave del Usuario Actual", "4051", 1, 0);
				script += ConstruirInsert(4, "4052", "Perfiles", "GPerfiles", "Ppal", 1, "Perfiles", "405", 0, 1);
				script += ConstruirInsert(4, "40521", "Perfiles", "HPerfiles", "Ppal", 1, "Perfiles de Seguridad del Sistema", "4052", 1, 1);
				script += ConstruirInsert(4, "40522", "Permisos x Perfil", "HPermisosPerfil", "Ppal", 1, "Permisos x Perfil", "4052", 1, 1);
				script += ConstruirInsert(4, "40523", "Usuarios x Perfil", "HUsuariosPerfil", "Ppal", 1, "Usuarios x Perfil", "4052", 1, 1);
				script += ConstruirInsert(4, "40524", "Cambio Periodo", "HCambioPeriodo", "Ppal", 1, "Cambio Periodo x Perfil", "4052", 1, 0);
				script += ConstruirInsert(4, "4053", "Administracion", "GAdministracion", "Ppal", 1, "", "405", 0, 1);
				script += ConstruirInsert(4, "40531", "Abrir Periodo", "HuCerrado", "Ppal", 1, "Abrir Periodo Actual", "4053", 1, 0);
				script += ConstruirInsert(4, "40532", "Parámetros", "HuParametros", "Ppal", 1, "Parámetros Generales del Sistema", "4053", 1, 0);
				script += ConstruirInsert(4, "40533", "Parametros Año", "HuParametrosAno", "Ppal", 1, "Parámetros x Año", "4053", 1, 1);
				script += ConstruirInsert(4, "40534", "Formatos", "HaFormatos", "Ppal", 1, "Formatos de impresión de documentos", "4053", 1, 1);
				script += ConstruirInsert(4, "40535", "Auditoría", "HaAuditoria", "Ppal", 1, "Auditoría del Sistema", "4053", 1, 0);
				script += ConstruirInsert(4, "40536", "Cambio Clave Compañía", "HACAMBIOCC", "Ppal", 1, "Cambio Clave Compañía", "4053", 1, 0);
				script += ConstruirInsert(4, "40537", "Consultas", "HaConsultas", "Ppal", 1, "Consultas a la base de datos", "4053", 1, 0);
				script += ConstruirInsert(4, "40538", "Copia Seguridad", "HaCopiasSeg", "Ppal", 1, "Copias de Seguridad de la base de datos", "4053", 1, 0);
				script += ConstruirInsert(4, "40539", "Diseñador Local", "HaDisenoLocal", "Ppal", 3, "Diseñador de Locales", "4053", 1, 0);
				script += ConstruirInsert(4, "4053A", "Parámetros Cia", "HuParametrosCia", "Ppal", 1, "Parámetros Generales de la Compañia", "4053", 1, 0);
				script += ConstruirInsert(4, "4054", "Interfaz", "GInterfaz", "Ppal", 1, "", "405", 0, 0);
				script += ConstruirInsert(4, "40541", "Contabilidad", "HIContabilidad", "Ppal", 1, "Interfaz Contable", "4054", 1, 0);
				script += ConstruirInsert(4, "40542", "Archivos", "HInterfaz", "Ppal", 1, "Archivos", "4054", 1, 0);

				//Utilitarios
				script += ConstruirInsert(4, "406", "Utilitarios", "Utilitarios", "Ppal", 1, "", "4", 0, 0);
				script += ConstruirInsert(4, "4061", "Generales", "GGenerales", "Ppal", 1, "Generales", "406", 0, 0);
				script += ConstruirInsert(4, "40611", "Visor Gerencial POS", "UGVisor", "Ppal", 3, "Visor Gerencial Puntos de Venta", "4061", 1, 1);
				script += ConstruirInsert(4, "40612", "Transporte Datos", "UTransporteDatos", "Ppal", 3, "Transporte de Datos", "4061", 1, 0);
				script += ConstruirInsert(4, "40613", "Activar", "UActivaDocumentos", "Ppal", 1, "Activar de Documentos", "4061", 1, 0);
				script += ConstruirInsert(4, "40614", "Generales", "UGenerales", "Ppal", 1, "Generales", "4061", 1, 0);
				script += ConstruirInsert(4, "40615", "Asignar Precios", "UAsingnarPreciosVenta", "Ppal", 2, "Asignar Precios de Venta", "4061", 1, 0);
				script += ConstruirInsert(4, "40616", "Puntos", "UPuntos", "Ppal", 3, "parametrizacion de Puntos", "4061", 1, 0);
				script += ConstruirInsert(4, "40617", "Ofertas", "UOfertas", "Ppal", 3, "parametrizacion de Ofertas", "4061", 1, 0);

				//Otras Aplicaciones
				script += ConstruirInsert(4, "499", "Otras Aplicaciones", "UOtrasAP", "Ppal", 3, "", "4", 0, 1);
				script += ConstruirInsert(4, "4991", "Maestros", "UMOtrasAp", "Ppal", 3, "Maestros otras aplicaciones", "499", 0, 1);
				script += ConstruirInsert(4, "499101", "Plan de Cuentas", "APlanContable", "Ppal", 3, "Maestro Plan Contable", "4991", 1, 1);
				script += ConstruirInsert(4, "499102", "Causas", "CRMCausas", "Ppal", 3, "Maestro Causas", "4991", 1, 0);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}
		#endregion

		#region Permisos HGI Servicios Web

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI Servicios Web - Modulo Administrativo
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosAdministrativoServiciosWeb(ObjAutenticacion auth)
		{
			try
			{
				string script = "";

				script += ConstruirInsert(1, "111", "HGI Servicios Web", "11", "Ppal", 1, "", "111", 0, 0);
				script += ConstruirInsert(1, "11-1", "HGI Administrativo", "11-1", "Ppal", 1, "", "111", 0, 0);
				script += ConstruirInsert(1, "11-1-1", "Archivos", "11-1-1", "Ppal", 1, "", "11-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1", "Productos y/o Servicios", "11-1-1-1", "Ppal", 1, "", "11-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-1", "Líneas", "11-1-1-1-1", "Ppal", 1, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-2", "Grupos", "11-1-1-1-2", "Ppal", 1, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-3", "Clases", "11-1-1-1-3", "Ppal", 1, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-4", "Tipos", "11-1-1-1-4", "Ppal", 1, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-5", "Productos", "11-1-1-1-5", "Ppal", 1, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-6", "Parámetro 1 Productos", "11-1-1-1-6", "Ppal", 1, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-7", "Categorías", "11-1-1-1-7", "Ppal", 3, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-8", "Tallas", "11-1-1-1-8", "Ppal", 3, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-1-9", "Colores", "11-1-1-1-9", "Ppal", 3, "", "11-1-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-2", "Terceros", "11-1-1-2", "Ppal", 2, "", "11-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-2-1", "Tipos Tercero", "11-1-1-2-1", "Ppal", 2, "", "11-1-1-2", 0, 0);
				script += ConstruirInsert(1, "11-1-1-2-2", "Terceros", "11-1-1-2-2", "Ppal", 2, "", "11-1-1-2", 0, 0);
				script += ConstruirInsert(1, "11-1-1-2-3", "Parámetros", "11-1-1-2-3", "Ppal", 2, "", "11-1-1-2", 0, 0);
				script += ConstruirInsert(1, "11-1-1-2-5", "Vendedores", "11-1-1-2-5", "Ppal", 2, "", "11-1-1-2", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3", "Localización", "11-1-1-3", "Ppal", 1, "", "11-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-1", "Bodegas", "11-1-1-3-1", "Ppal", 3, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-2", "Ubicaciones", "11-1-1-3-2", "Ppal", 3, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-3", "Ciudades", "11-1-1-3-3", "Ppal", 1, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-4", "Sucursales", "11-1-1-3-4", "Ppal", 1, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-5", "Centros Costos", "11-1-1-3-5", "Ppal", 2, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-6", "SubCentros Costos", "11-1-1-3-6", "Ppal", 2, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-7", "Barrios", "11-1-1-3-7", "Ppal", 3, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-3-8", "Zonas", "11-1-1-3-8", "Ppal", 3, "", "11-1-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4", "Impuestos y Unidades", "11-1-1-4", "Ppal", 1, "", "11-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-1", "Tarifas de Iva", "11-1-1-4-1", "Ppal", 1, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-2", "Conceptos Pago", "11-1-1-4-2", "Ppal", 3, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-3", "Retención en la Fte", "11-1-1-4-3", "Ppal", 2, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-4", "Unidades", "11-1-1-4-4", "Ppal", 1, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-5", "Bancos", "11-1-1-4-5", "Ppal", 3, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-6", "Formas de Pago", "11-1-1-4-6", "Ppal", 3, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-7", "Tarifas Impuesto 1", "11-1-1-4-7", "Ppal", 3, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-4-8", "Cambio Monedas", "11-1-1-4-8", "Ppal", 3, "", "11-1-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-1-5", "Configuración", "11-1-1-5", "Ppal", 1, "", "11-1-1", 0, 0);
				script += ConstruirInsert(1, "11-1-1-5-1", "Empresas", "11-1-1-5-1", "Ppal", 1, "", "11-1-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-1-5-2", "Transacciones", "11-1-1-5-2", "Ppal", 3, "", "11-1-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-1-5-3", "Tipos Cartera", "11-1-1-5-3", "Ppal", 3, "", "11-1-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-2", "Movimientos", "11-1-2", "Ppal", 2, "", "11-1", 0, 0);
				script += ConstruirInsert(1, "11-1-2-1", "Movimientos", "11-1-2-1", "Ppal", 2, "", "11-1-2", 0, 0);
				script += ConstruirInsert(1, "11-1-2-1-1", "Documentos", "11-1-2-1-1", "Ppal", 2, "", "11-1-2-1", 0, 0);
				script += ConstruirInsert(1, "11-1-2-1-2", "Pagos", "11-1-2-1-2", "Ppal", 2, "", "11-1-2-1", 0, 0);
				script += ConstruirInsert(1, "11-1-3", "Consultas", "11-1-3", "Ppal", 2, "", "11-1", 0, 0);
				script += ConstruirInsert(1, "11-1-3-1", "Cartera", "11-1-3-1", "Ppal", 3, "", "11-1-3", 0, 0);
				script += ConstruirInsert(1, "11-1-4", "Herramientas", "11-1-4", "Ppal", 2, "", "11-1", 0, 0);
				script += ConstruirInsert(1, "11-1-4-1", "Usuarios", "11-1-4-1", "Ppal", 2, "", "11-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-4-1-1", "Usuarios", "11-1-4-1-1", "Ppal", 2, "", "11-1-4-1", 0, 0);
				script += ConstruirInsert(1, "11-1-4-1-2", "Permisos", "11-1-4-1-2", "Ppal", 2, "", "11-1-4-1", 0, 0);
				script += ConstruirInsert(1, "11-1-4-2", "Administración", "11-1-4-2", "Ppal", 3, "", "11-1-4", 0, 0);
				script += ConstruirInsert(1, "11-1-4-2-1", "Parámetros Cia", "11-1-4-2-1", "Ppal", 3, "", "11-1-4-2", 0, 0);
				script += ConstruirInsert(1, "11-1-5", "CRM", "11-1-5", "Ppal", 2, "", "11-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1", "Maestros CRM", "11-1-5-1", "Ppal", 2, "", "11-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-1", "Áreas", "11-1-5-1-1", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-2", "Área Clasificación", "11-1-5-1-2", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-3", "Área Estado", "11-1-5-1-3", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-4", "Estados", "11-1-5-1-4", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-5", "Referencias de Casos", "11-1-5-1-5", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-6", "Causas", "11-1-5-1-6", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-7", "Competidores", "11-1-5-1-7", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-8", "Fuentes", "11-1-5-1-8", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-9", "Resultados", "11-1-5-1-9", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-10", "Niveles", "11-1-5-1-10", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-11", "Diagnósticos de Casos", "11-1-5-1-11", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-12", "Versiones", "11-1-5-1-12", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-13", "Actividades de Casos", "11-1-5-1-13", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-14", "Actividades Tipo Evento", "11-1-5-1-14", "Ppal", 2, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-15", "Líneas  Ref", "11-1-5-1-15", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-16", "Marca  Ref", "11-1-5-1-16", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-17", "Oportunidades Edades", "11-1-5-1-17", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-18", "Oportunidades Presupuesto", "11-1-5-1-18", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-1-19", "Tipo Evento", "11-1-5-1-19", "Ppal", 3, "", "11-1-5-1", 0, 0);
				script += ConstruirInsert(1, "11-1-5-2", "Servicio", "11-1-5-2", "Ppal", 3, "", "11-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-5-2-1", "Contrato", "11-1-5-2-1", "Ppal", 3, "", "11-1-5-2", 0, 0);
				script += ConstruirInsert(1, "11-1-5-2-2", "Agenda", "11-1-5-2-2", "Ppal", 3, "", "11-1-5-2", 0, 0);
				script += ConstruirInsert(1, "11-1-5-2-3", "Casos", "11-1-5-2-3", "Ppal", 3, "", "11-1-5-2", 0, 0);
				script += ConstruirInsert(1, "11-1-5-2-4", "Llamadas", "11-1-5-2-4", "Ppal", 3, "", "11-1-5-2", 0, 0);
				script += ConstruirInsert(1, "11-1-5-3", "Gestión comercial", "11-1-5-3", "Ppal", 3, "", "11-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-5-3-1", "Oportunidades", "11-1-5-3-1", "Ppal", 3, "", "11-1-5-3", 0, 0);
				script += ConstruirInsert(1, "11-1-5-4", "Gestión Documental", "11-1-5-4", "Ppal", 3, "", "11-1-5", 0, 0);
				script += ConstruirInsert(1, "11-1-5-4-1", "Documentos", "11-1-5-4-1", "Ppal", 3, "", "11-1-5-4", 0, 0);
				script += ConstruirInsert(1, "11-1-5-4-2", "Clases", "11-1-5-4-2", "Ppal", 3, "", "11-1-5-4", 0, 0);
				script += ConstruirInsert(1, "11-1-5-4-3", "Tipos", "11-1-5-4-3", "Ppal", 3, "", "11-1-5-4", 0, 0);
				script += ConstruirInsert(1, "11-1-6", "Utilitarios", "11-1-6", "Ppal", 3, "", "11-1", 0, 0);
				script += ConstruirInsert(1, "11-1-6-1", "Utilidades", "11-1-6-1", "Ppal", 3, "", "11-1-6", 0, 0);
				script += ConstruirInsert(1, "11-1-6-1-1", "Admon Turno", "11-1-6-1-1", "Ppal", 3, "", "11-1-6-1", 0, 0);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI Servicios Web - Modulo Contable
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosContableServiciosWeb(ObjAutenticacion auth)
		{
			try
			{
				string script = "";

				script += ConstruirInsert(2, "211", "HGI Servicios  Web", "11", "Ppal", 1, "", "211", 0, 0);
				script += ConstruirInsert(2, "11-2", "HGI Contable", "11-2", "Ppal", 1, "", "211", 0, 0);
				script += ConstruirInsert(2, "11-2-1", "Archivos", "11-2-1", "Ppal", 2, "", "11-2", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1", "Maestros", "11-2-1-1", "Ppal", 2, "", "11-2-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-1", "Plan de Cuentas", "11-2-1-1-1", "Ppal", 2, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-2", "Sucursales", "11-2-1-1-3", "Ppal", 1, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-3", "Centros Costos", "11-2-1-1-4", "Ppal", 2, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-4", "SubCentros Costos", "11-2-1-1-5", "Ppal", 2, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-5", "Ciudades", "11-2-1-1-6", "Ppal", 1, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-6", "Bancos", "11-2-1-1-7", "Ppal", 3, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-1-7", "Estados", "11-2-1-1-8", "Ppal", 3, "", "11-2-1-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-2", "Terceros", "11-2-1-2", "Ppal", 2, "", "11-2-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-2-1", "Terceros", "11-2-1-2-1", "Ppal", 2, "", "11-2-1-2", 0, 0);
				script += ConstruirInsert(2, "11-2-1-2-2", "Grupos Contables", "11-2-1-2-2", "Ppal", 2, "", "11-2-1-2", 0, 0);
				script += ConstruirInsert(2, "11-2-1-3", "Configuración", "11-2-1-3", "Ppal", 1, "", "11-2-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-3-1", "Empresas", "11-2-1-3-1", "Ppal", 1, "", "11-2-1-3", 0, 0);
				script += ConstruirInsert(2, "11-2-1-4", "Activos Fijos", "11-2-1-4", "Ppal", 2, "", "11-2-1", 0, 0);
				script += ConstruirInsert(2, "11-2-1-4-1", "Activos", "11-2-1-4-1", "Ppal", 2, "", "11-2-1-4", 0, 0);
				script += ConstruirInsert(2, "11-2-1-4-2", "Grupos Activos", "11-2-1-4-2", "Ppal", 2, "", "11-2-1-4", 0, 0);
				script += ConstruirInsert(2, "11-2-1-4-3", "Ubicaciones", "11-2-1-4-3", "Ppal", 3, "", "11-2-1-4", 0, 0);
				script += ConstruirInsert(2, "11-2-2", "Movimientos", "11-2-2", "Ppal", 1, "", "11-2", 0, 0);
				script += ConstruirInsert(2, "11-2-2-1", "Movimientos", "11-2-2-1", "Ppal", 1, "", "11-2-2", 0, 0);
				script += ConstruirInsert(2, "11-2-2-1-1", "Documentos", "11-2-2-1-1", "Ppal", 2, "", "11-2-2-1", 0, 0);
				script += ConstruirInsert(2, "11-2-3", "Informes", "11-2-3", "Ppal", 1, "", "11-2", 0, 0);
				script += ConstruirInsert(2, "11-2-3-1", "Generales", "11-2-3-1", "Ppal", 1, "", "11-2-3", 0, 0);
				script += ConstruirInsert(2, "11-2-3-1-1", "Informes Tributarios", "11-2-3-1-1", "Ppal", 1, "", "11-2-3-1", 0, 0);
				script += ConstruirInsert(2, "11-2-3-1-1-1", "Certificados Retenciones", "11-2-2-1-2", "Ppal", 1, "", "11-2-3-1-1", 0, 0);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI Servicios Web - Modulo Nómina
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosNominaServiciosWeb(ObjAutenticacion auth)
		{
			try
			{
				string script = "";

				script += ConstruirInsert(3, "311", "HGI Servicios Web", "11", "Ppal", 1, "", "311", 0, 0);
				script += ConstruirInsert(3, "11-3", "HGI Nómina", "11-3", "Ppal", 1, "", "311", 0, 0);
				script += ConstruirInsert(3, "11-3-1", "Archivos", "11-3-1", "Ppal", 1, "", "11-3", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1", "Maestros", "11-3-1-1", "Ppal", 1, "", "11-3-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-1", "Sucursales", "11-3-1-1-1", "Ppal", 1, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-2", "Centros Costos", "11-3-1-1-2", "Ppal", 1, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-3", "SubCentros Costos", "11-3-1-1-3", "Ppal", 1, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-4", "Cargos", "11-3-1-1-4", "Ppal", 1, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-5", "Empleados", "11-3-1-1-5", "Ppal", 1, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-6", "Diagnósticos", "11-3-1-1-6", "Ppal", 3, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-1-7", "Turnos", "11-3-1-1-7", "Ppal", 2, "", "11-3-1-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-2", "Parafiscales", "11-3-1-2", "Ppal", 2, "", "11-3-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-2-1", "Regímenes", "11-3-1-2-1", "Ppal", 2, "", "11-3-1-2", 0, 0);
				script += ConstruirInsert(3, "11-3-1-3", "Configuración", "11-3-1-3", "Ppal", 2, "", "11-3-1", 0, 0);
				script += ConstruirInsert(3, "11-3-1-3-1", "Ciudades", "11-3-1-3-1", "Ppal", 1, "", "11-3-1-3", 0, 0);
				script += ConstruirInsert(3, "11-3-1-3-2", "Bancos", "11-3-1-3-2", "Ppal", 3, "", "11-3-1-3", 0, 0);
				script += ConstruirInsert(3, "11-3-1-3-3", "Empresas", "11-3-1-3-3", "Ppal", 1, "", "11-3-1-3", 0, 0);
				script += ConstruirInsert(3, "11-3-1-3-4", "Conceptos", "11-3-1-3-4", "Ppal", 2, "", "11-3-1-3", 0, 0);
				script += ConstruirInsert(3, "11-3-1-3-5", "Formas de Pago", "11-3-1-3-5", "Ppal", 3, "", "11-3-1-3", 0, 0);
				script += ConstruirInsert(3, "11-3-2", "Movimientos", "11-3-2", "Ppal", 2, "", "11-3", 0, 0);
				script += ConstruirInsert(3, "11-3-2-1", "Novedades", "11-3-2-1", "Ppal", 2, "", "11-3-2", 0, 0);
				script += ConstruirInsert(3, "11-3-2-1-1", "Tiempos Laborados", "11-3-2-1-1", "Ppal", 2, "", "11-3-2-1", 0, 0);
				script += ConstruirInsert(3, "11-3-3", "Informes", "11-3-3", "Ppal", 2, "", "11-3", 0, 0);
				script += ConstruirInsert(3, "11-3-3-1", "Informes Nómina", "11-3-3-1", "Ppal", 2, "", "11-3-3", 0, 0);
				script += ConstruirInsert(3, "11-3-3-1-1", "Liquidación", "11-3-3-1-1", "Ppal", 2, "", "11-3-3-1", 0, 0);
				script += ConstruirInsert(3, "11-3-3-2", "Informes Prestaciones sociales", "11-3-3-2", "Ppal", 2, "", "11-3-3", 0, 0);
				script += ConstruirInsert(3, "11-3-3-2-1", "Informes Prestaciones sociales", "11-3-3-2-1", "Ppal", 2, "", "11-3-3-2", 0, 0);
				script += ConstruirInsert(3, "11-3-3-2-1-1", "Vacaciones", "11-3-3-2-1-1", "Ppal", 2, "", "11-3-3-2-1", 0, 0);
				script += ConstruirInsert(3, "11-3-3-2-1-2", "Liquidación Def", "11-3-3-2-1-2", "Ppal", 2, "", "11-3-3-2-1", 0, 0);
				script += ConstruirInsert(3, "11-3-4", "Herramientas", "11-3-4", "Ppal", 2, "", "11-3", 0, 0);
				script += ConstruirInsert(3, "11-3-4-1", "Interfaz", "11-3-4-1", "Ppal", 2, "", "11-3-4", 0, 0);
				script += ConstruirInsert(3, "11-3-4-1-1", "Novedades", "11-3-4-1-1", "Ppal", 2, "", "11-3-4-1", 0, 0);
				script += ConstruirInsert(3, "11-3-5", "Utilitarios", "11-3-5", "Ppal", 2, "", "11-3", 0, 0);
				script += ConstruirInsert(3, "11-3-5-1", "Retención en la Fuente", "11-3-5-1", "Ppal", 2, "", "11-3-5", 0, 0);
				script += ConstruirInsert(3, "11-3-6", "Gestión Documental", "11-3-6", "Ppal", 2, "", "11-3", 0, 0);
				script += ConstruirInsert(3, "11-3-6-1", "Documentos", "11-3-6-1", "Ppal", 3, "", "11-3-6", 0, 0);
				script += ConstruirInsert(3, "11-3-6-2", "Clases", "11-3-6-2", "Ppal", 3, "", "11-3-6", 0, 0);
				script += ConstruirInsert(3, "11-3-6-3", "Tipos", "11-3-6-3", "Ppal", 3, "", "11-3-6", 0, 0);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Permisos HGI CRM

		/// <summary>
		/// Crea el script de la lista de opciones disponibles para HGI CRM
		/// </summary>
		/// <param name="auth">objeto con variables de autenticación</param>
		/// <returns></returns>
		public static string PermisosCrm(ObjAutenticacion auth)
		{
			try
			{
				byte seguridad_campos = 0;
				try
				{
					DataTable dt_empresa = ObtenerEmpresaUsuario(auth);
					seguridad_campos = System.Convert.ToByte(dt_empresa.Rows[0]["IntSeguridadEnCampos"]);
				}
				catch (Exception) { seguridad_campos = 0; }

				string script = "";

				script += ConstruirInsert(1, "12", "HGI CRM", "12", "Ppal", 1, "", "HGI CRM", 0, 0);
				script += ConstruirInsert(1, "12-1", "Hgi Administrativo", "12-1", "Ppal", 1, "", "12", 0, 0);
				script += ConstruirInsert(1, "12-10", "HGI Móvil", "12-10", "Ppal", 1, "", "12", 0, 0);
				script += ConstruirInsert(1, "12-10-1", "Seguimiento", "12-10-1", "Item", 1, "", "12-10", 0, 0);
				script += ConstruirInsert(1, "12-10-101", "Seguimiento por Tiempo", "12-10-101", "SubItem", 1, "", "12-10-1", 0, 0);
				script += ConstruirInsert(1, "12-10-102", "Seguimiento por Documento", "12-10-102", "SubItem", 1, "", "12-10-1", 0, 0);

				//se valida si el nit del registro es de ARROW MEDICA para crear los permisos de informes diseñados para ellos
				if (auth.empresa_identificacion.Equals("811001723"))
				{
					script += ConstruirInsert(1, "12-1-1", "Consultas", "12-1-1", "Ppal", 3, "", "12-1", 0, 0);
					script += ConstruirInsert(1, "12-1-101", "Documentos", "12-1-101", "Item", 3, "", "12-1-1", 0, 0);
					script += ConstruirInsert(1, "12-1-1011", "Reporte Documento Detallado", "12-1-1011", "SubItem", 3, "", "12-1-101", 0, 0);
					script += ConstruirInsert(1, "12-1-1012", "Reporte Pedidos Pendientes", "12-1-1012", "SubItem", 3, "", "12-1-101", 0, 0);
					script += ConstruirInsert(1, "12-1-102", "Cartera", "12-1-102", "Item", 1, "", "12-1-1", 0, 0);
					script += ConstruirInsert(1, "12-1-1021", "Reporte Cartera", "12-1-1021", "SubItem", 3, "", "12-1-102", 0, 0);
					script += ConstruirInsert(1, "12-1-1022", "Reporte Recaudo", "12-1-1022", "SubItem", 3, "", "12-1-102", 0, 0);
					script += ConstruirInsert(1, "12-1-103", "Productos", "12-1-103", "Item", 3, "", "12-1-1", 0, 0);
					script += ConstruirInsert(1, "12-1-1031", "Reporte Saldos Inventario Detallado", "12-1-1031", "SubItem", 3, "", "12-1-103", 0, 0);
				}

				script += ConstruirInsert(1, "12-1-2", "CRM", "12-1-2", "Ppal", 3, "", "12-1", 0, 0);
				script += ConstruirInsert(1, "12-1-201", "Casos", "12-1-201", "SubItem", 3, "", "12-1-2", 0, 0);
				script += ConstruirInsert(1, "12-1-202", "Agenda", "12-1-202", "SubItem", 3, "", "12-1-2", 0, 0);
				script += ConstruirInsert(1, "12-1-203", "Registro de visitas", "12-1-203", "SubItem", 3, "", "12-1-2", 0, 0);
				script += ConstruirInsert(1, "12-1-204", "Indicadores CRM", "12-1-204", "SubItem", 3, "", "12-1-2", 0, 0);

				script += ConstruirInsert(1, "12-1-205", "Puntos Colombia", "12-1-205", "SubItem", 3, "", "12-1-2", 0, 0);
				script += ConstruirInsert(1, "12-1-2051", "Informe Transaccional", "12-1-2051", "SubItem", 3, "", "12-1-205", 0, 0);

				script += ConstruirInsert(1, "12-1-3", "Pagos Clientes", "12-1-3", "Ppal", 3, "", "12-1", 0, 0);
				script += ConstruirInsert(1, "12-1-301", "Pagos en Línea", "12-1-301", "SubItem", 3, "", "12-1-3", 0, 0);
				script += ConstruirInsert(1, "12-1-302", "Consulta de Pagos", "12-1-302", "SubItem", 3, "", "12-1-3", 0, 0);
				script += ConstruirInsert(1, "12-1-303", "Pagos en Proceso", "12-1-303", "SubItem", 3, "", "12-1-3", 0, 0);
				script += ConstruirInsert(1, "12-1-304", "Pagos Procesados", "12-1-304", "SubItem", 3, "", "12-1-3", 0, 0);
				script += ConstruirInsert(1, "12-1-4", "Archivos", "12-1-4", "Ppal", 2, "", "12-1", 0, 0);
				script += ConstruirInsert(1, "12-1-401", "Terceros", "12-1-401", "Item", 2, "", "12-1-4", 0, 0);
				script += ConstruirInsert(1, "12-1-4011", "Información General Tercero", "12-1-4011", "SubItem", 2, "", "12-1-401", 0, 0);
				script += ConstruirInsert(1, "12-1-402", "Productos y/o Servicios", "12-1-402", "Item", 3, "", "12-1-4", 0, 0);
				script += ConstruirInsert(1, "12-1-4021", "Productos por Tercero", "12-1-4021", "SubItem", 3, "", "12-1-402", 0, 0);

				if (seguridad_campos == 1)
				{
					script += ConstruirInsert(1, "12-1-40211", "Costo", "12-1-40211", "SubItem", 3, "", "12-1-4021", 0, 0);
				}

				script += ConstruirInsert(1, "12-1-5", "Transacciones", "12-1-5", "Ppal", 3, "", "12-1", 0, 0);
				script += ConstruirInsert(1, "12-1-501", "Ecommerce", "12-1-501", "SubItem", 3, "", "12-1-5", 0, 0);
				script += ConstruirInsert(1, "12-1-502", "Historial de Compras", "12-1-502", "SubItem", 3, "", "12-1-5", 0, 0);

				script += ConstruirInsert(1, "12-1-6", "Pagos Proveedores", "12-1-6", "Ppal", 3, "", "12-1", 0, 0);
				script += ConstruirInsert(1, "12-1-601", "Consulta de Cartera", "12-1-601", "SubItem", 3, "", "12-1-6", 0, 0);
				script += ConstruirInsert(1, "12-1-602", "Consulta de Pagos", "12-1-602", "SubItem", 3, "", "12-1-6", 0, 0);
				//Informes
				script += ConstruirInsert(1, "12-1-7", "Consultas", "12-1-7", "Ppal", 3, "", "12-1", 0, 0);
				script += ConstruirInsert(1, "12-1-701", "Documentos", "12-1-701", "Item", 3, "", "12-1-7", 0, 0);
				script += ConstruirInsert(1, "12-1-7011", "Reporte Documentos", "12-1-7011", "SubItem", 3, "", "12-1-701", 0, 0);
				script += ConstruirInsert(1, "12-1-7012", "Reporte Ventas por Vendedor", "12-1-7012", "SubItem", 3, "", "12-1-701", 0, 0);
				script += ConstruirInsert(1, "12-1-702", "Cartera", "12-1-702", "Item", 3, "", "12-1-7", 0, 0);
				script += ConstruirInsert(1, "12-1-7021", "Reporte Cartera", "12-1-7021", "SubItem", 3, "", "12-1-702", 0, 0);
				script += ConstruirInsert(1, "12-1-7022", "Reporte Recaudos", "12-1-7022", "SubItem", 3, "", "12-1-702", 0, 0);
				script += ConstruirInsert(1, "12-1-703", "Productos y/o Servicios", "12-1-703", "Item", 3, "", "12-1-7", 0, 0);
				script += ConstruirInsert(1, "12-1-7031", "Informe por Demanda", "12-1-7031", "Item", 3, "", "12-1-703", 0, 0);

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		public static string ConstruirInsert(int Aplicacion, string IdOpcion, string Descripcion, string control, string Menu, int Edicion, string ndescripcion, string OpcionPadre, int IdImagen, int IntHabAuditoria, string StrClaseCss = null, string StrUrl = null)
		{
			try
			{
				string script = @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '" + IdOpcion + @"')
				BEGIN
					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (" + Aplicacion + ",'" + IdOpcion + "','" + Descripcion + "','" + Menu + "'," + Edicion + ",'" + control + "','" + OpcionPadre + "','" + IdImagen + "',0,1," + IntHabAuditoria;

				if (string.IsNullOrWhiteSpace(StrUrl))
					script += ",NULL";
				else
					script += ",'" + StrUrl + "'";

				if (string.IsNullOrWhiteSpace(StrClaseCss))
					script += ",NULL";
				else
					script += ",'" + StrClaseCss + "'";

				script += ",0, NEWID())" + Environment.NewLine;
				script += @"END" + Environment.NewLine + Environment.NewLine;

				return script;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


	}
}
