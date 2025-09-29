using DevExpress.XtraReports.UI;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HGICtrlFormatos.Controladores;
using HGICtrlGeneral.HGIErp_Funciones;

namespace HGICtrlFormatos
{
    public class Ctrl_Administrativo : BaseObject<TblEmpresas>
    {
        public Ctrl_Administrativo(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        public XtraReport Formato(TipoFormato tipoFormato, string codigo_transaccion = "", int numero_documento = 0)
        {
            XtraReport report = new XtraReport();
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("Debe indicar el código de la transacción.");

                if (numero_documento <= 0)
                    throw new ApplicationException("Debe indicar el número de documento.");

                int cod_formato = -1;

                Ctrl_Transacciones ctrl_transacciones = new Ctrl_Transacciones(autenticacion);

                TblTransacciones tbl_transaccion = ctrl_transacciones.Consultar(codigo_transaccion);


                if (tbl_transaccion != null)
                {
                    cod_formato = (tbl_transaccion.IntFormatoFactura != 0) ? tbl_transaccion.IntFormatoFactura : -1;
                }
                else
                    throw new ApplicationException(string.Format("No se encontraron datos para la transacción {0}.", codigo_transaccion));

                if (cod_formato == -1)
                    throw new ApplicationException(string.Format("No se encontró un formato configurado para la transacción {0}.", codigo_transaccion));

                TblFormatosNet datos_formato = null;

                if (tbl_transaccion.IntTipoDocumentoElectronico > 0)
                {
                    var edicion = autenticacion.App_Edicion_Codigo;
                    string empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
                    string url_central = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                    Cl_ClienteRest<List<TblFormatosNet>> cliente_rest = new Cl_ClienteRest<List<TblFormatosNet>>(string.Format("{0}/api/FormatosNet/ConsultarFormatosCentralizadoCodigo?empresa_identificacion={1}", url_central, empresa_identificacion), 1, "");
                    try
                    {
                        datos_formato = cliente_rest.GET().FirstOrDefault();
                    }
                    catch (Exception ex)
                    {
                    }

                }
                else
                {
                    //Obtener diseño de formato.
                    Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
                    datos_formato = ctrl_formatos.Consultar(cod_formato);
                }


                if (datos_formato != null)
                {
                    if (datos_formato.ByteFormatoWeb == null)
                        throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", cod_formato));

                    MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

                    //asigna el diseño y datos al reporte.
                    report.LoadLayoutFromXml(formato);
                }
                else
                    throw new ApplicationException("No se encontró el formato solicitado.");
                DataTable dt = new DataTable();
                switch (tipoFormato)
                {
                    case TipoFormato.Documentos:

                        DataSet ds = new DataSet();
                        Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

                        //Obtiene los datos en BD
                        DataTable data_documentos = ctrl_erp.GetSqlDocumentos(codigo_transaccion, numero_documento, cod_formato, false, tbl_transaccion.IntTipoDocumentoElectronico);
                        DataTable data_detalles = ctrl_erp.GetSqlDetalleDocumento(codigo_transaccion, numero_documento, "", cod_formato, false);

                        //Copia los datatable para insertar en el dataset
                        DataTable copy_documentos = data_documentos.Copy();
                        DataTable copy_detalles = data_detalles.Copy();

                        //inserta los DT en el DataSet
                        ds.Tables.Add(copy_documentos);
                       ds.Tables.Add(copy_detalles);

                        if (datos_formato.BitImprimeCartera)
                        {
                            DataTable data_anexo = ctrl_erp.GetSqlAnexoDoc(datos_formato, codigo_transaccion, numero_documento);
                            DataTable copy_anexo = data_anexo.Copy();
                            ds.Tables.Add(copy_anexo);
                        }

                        report.DataSource = ds;
                        break;

                    case TipoFormato.Pagos:

                        dt = GetSqlPago(codigo_transaccion, numero_documento, cod_formato);

                        if (dt.Rows.Count > 0)
                            report.DataSource = dt;
                        else
                            throw new ApplicationException("El documento no contiene datos.");

                        break;
                    case TipoFormato.Causaciones:

                        ds = new DataSet();

                        //Obtiene los datos en BD						
                        data_documentos = GetSqlDetalleCausaciones(codigo_transaccion, numero_documento, "", cod_formato, false);
                        //Copia los datatable para insertar en el dataset
                        copy_documentos = data_documentos.Copy();
                        //inserta los DT en el DataSet
                        ds.Tables.Add(copy_documentos);
                        report.DataSource = ds;
                        break;
                    default:
                        break;
                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return report;
        }


        public XtraReport FormatoProductos(int cod_formato, DataTable lista_productos)
        {
            XtraReport report = new XtraReport();
            try
            {

                //Obtener diseño de formato.
                Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
                var datos_formato = ctrl_formatos.Consultar(cod_formato);

                if (datos_formato != null)
                {
                    if (datos_formato.ByteFormatoWeb == null)
                        throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", cod_formato));

                    MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

                    //asigna el diseño y datos al reporte.
                    report.LoadLayoutFromXml(formato);
                }
                else
                {
                    throw new ApplicationException("No se encontró el formato solicitado.");
                }

                var ds = new DataSet();

                //Obtiene los datos en BD						
                DataTable data_productos = lista_productos;// GetSqlProductos(cod_formato);
                                                           //Copia los datatable para insertar en el dataset
                var copy_documentos = data_productos.Copy();
                //inserta los DT en el DataSet
                copy_documentos = ExpandirPorCantidad(copy_documentos, "Cantidad", "CantidadK", false);
                ds.Tables.Add(copy_documentos);
                report.DataSource = ds;


            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return report;
        }
        #region SQLPagos

        public DataTable GetSqlPago(string PTransaccion, long PDocumento, int PFormato)
        {
            string Strsql = string.Empty;
            string StrMarcaAgua = string.Empty;
            byte AplicaA = 0;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato, "StrMarcaAgua", conexion_sql);
                AplicaA = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoPago", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
            }
            catch (Exception) { }

            try
            {

                //Usuario con el que se va a crear las vistas para que no genere error el .com 
                //de los usuarios que manejan correos
                string usuario_vistas = autenticacion.App_Usuario;
                try
                {
                    usuario_vistas = usuario_vistas.Split('@').FirstOrDefault();
                    usuario_vistas = Regex.Replace(usuario_vistas, @"[^0-9a-zA-Z]+", "");
                }
                catch (Exception)
                {
                }

                Strsql = "Select TblDocumentos.StrTercero,Sum(TblCartera.IntSaldoF) As ValorS" + Environment.NewLine;
                Strsql += "from QryCartera As TblCartera" + Environment.NewLine;
                Strsql += "INNER JOIN TblDocumentos  On TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += "Inner Join TblTransacciones On TblCartera.IntEmpresa = TblTransacciones.IntEmpresa And TblCartera.IntTransaccion= TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                Strsql += "Where TblCartera.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And TblCartera.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "And TblCartera.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

                switch (AplicaA)
                {
                    case 1:
                        {
                            Strsql += "And Tbltransacciones.IntCxc = 1" + Environment.NewLine;
                            break;
                        }
                    case 2:
                        {
                            Strsql += "And Tbltransacciones.IntCxP = 1" + Environment.NewLine;
                            break;
                        }
                }

                Strsql += "Group by TblDocumentos.Strtercero" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QryCarteraTercero" + usuario_vistas, Strsql, conexion_sql);

                Strsql = "Select Origen" + Environment.NewLine;
                Strsql += ",Id As Id" + Environment.NewLine;
                Strsql += ",Empresa" + Environment.NewLine;
                Strsql += ",Transaccion As TrPago" + Environment.NewLine;
                Strsql += ",Documento As DocumentoPago" + Environment.NewLine;
                Strsql += ",ForPago" + Environment.NewLine;
                Strsql += ",Banco" + Environment.NewLine;
                Strsql += ",TrPago As Transaccion" + Environment.NewLine;
                Strsql += ",DocPago As Documento" + Environment.NewLine;
                Strsql += ",Cuota" + Environment.NewLine;
                Strsql += ",Cuotas" + Environment.NewLine;
                Strsql += ",Concepto" + Environment.NewLine;
                Strsql += ",Grupo" + Environment.NewLine;
                Strsql += ",Naturaleza" + Environment.NewLine;
                Strsql += ",DocRef" + Environment.NewLine;
                Strsql += ",Local" + Environment.NewLine;
                Strsql += ",Referencia" + Environment.NewLine;

                if (autenticacion.App_Parametros.UsuarioModoContable == 1)
                    Strsql += ",CuentaNIIF As Cuenta" + Environment.NewLine;
                else
                    Strsql += ",CuentaPCGA As Cuenta" + Environment.NewLine;

                Strsql += ",CuentaNIIF As CuentaNIIF" + Environment.NewLine;
                Strsql += ",CuentaPCGA As CuentaPCGA" + Environment.NewLine;
                Strsql += ",Base" + Environment.NewLine;
                Strsql += ",TblSucursales.StrIdSucursal As Sucursal" + Environment.NewLine;
                Strsql += ",TblSucursales.StrDescripcion As SucursalDes" + Environment.NewLine;
                Strsql += ",TblCCosto.StrIdCcosto As CCosto" + Environment.NewLine;
                Strsql += ",TblCCosto.StrDescripcion As CCostoDes" + Environment.NewLine;
                Strsql += ",TblSubCCosto.StrIdSubCcosto As SubCCosto" + Environment.NewLine;
                Strsql += ",TblSubCCosto.StrDescripcion As SubCCostoDes" + Environment.NewLine;
                Strsql += ",Detalle" + Environment.NewLine;
                Strsql += ",BancoCon" + Environment.NewLine;
                Strsql += ",BancoConDes" + Environment.NewLine;
                Strsql += ",(Valor) As Valor" + Environment.NewLine;
                Strsql += ",(Case Naturaleza When 1 Then (Valor)  Else 0 End) As 'Debito'" + Environment.NewLine;
                Strsql += ",(CASE Naturaleza When 2 THEN (Valor)  ELSE 0 END) AS 'Credito' " + Environment.NewLine;
                Strsql += ",TblDocPagos.DatFecha as Fecha" + Environment.NewLine;
                Strsql += ",TblDocPagos.DatFechaPago as FechaPago" + Environment.NewLine;
                Strsql += ",TblDocPagos.StrObservaciones as Observaciones" + Environment.NewLine;
                Strsql += ",TblDocPagos.StrBeneficiario as Beneficiario" + Environment.NewLine;
                Strsql += ",TblDocPagos.IntPago as Pago" + Environment.NewLine;
                Strsql += ",TblDocPagos.StrUsuarioGra as UsuarioGra" + Environment.NewLine;
                Strsql += ",TblDocPagos.IntCaja as Caja " + Environment.NewLine;
                // Strsql += ",dbo.MontoEscrito(abs(TblDocPagos.IntPago)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString1(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscrito" & vbCrLf
                Strsql += ",dbo.MontoEscrito(abs(TblDocPagos.IntPago),'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscrito" + Environment.NewLine;

                Strsql += ",CASE TblDocPagos.IntEstado" + Environment.NewLine;
                Strsql += "When 2 THEN 'ANULADO' " + Environment.NewLine;
                Strsql += "else '" + StrMarcaAgua + "'" + Environment.NewLine;
                Strsql += "End as MarcaAgua" + Environment.NewLine;

                Strsql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
                Strsql += ",TblTerceros.StrIdTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" + Environment.NewLine;
                Strsql += ",TblTerceros.StrCiudad as Ciudad" + Environment.NewLine;
                Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" + Environment.NewLine;
                Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" + Environment.NewLine;
                Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" + Environment.NewLine;
                Strsql += ",TblTerceros.IntTipoCuenta as TerceroTipoCuentaBanco" + Environment.NewLine;
                Strsql += ",TblTerceros.StrEntidad as TerceroBanco" + Environment.NewLine;
                Strsql += ",TblTerceros.StrDato1 as TerceroDato1" + Environment.NewLine;

                Strsql += ",TblVinculados.IntIdVinculado as DependenciaCodigo" + Environment.NewLine;
                Strsql += ",TblVinculados.StrNombre as DependenciaNombre" + Environment.NewLine;
                Strsql += ",TblVinculados.StrDireccion as DependenciaDireccion" + Environment.NewLine;
                Strsql += ",TblVinculados.StrTelefono as DependenciaTelefono" + Environment.NewLine;
                Strsql += ",TblVinculados.StrEan as DependenciaEan" + Environment.NewLine;
                Strsql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" + Environment.NewLine;
                Strsql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" + Environment.NewLine;
                Strsql += ",TblVendedoresVin.StrIdVendedor as DependenciaVendedor" + Environment.NewLine;
                Strsql += ",TblVendedoresVin.StrNombre as DependenciaVendedorNom" + Environment.NewLine;

                Strsql += ",TblPlanContable.StrDescripcion as CuentaDes" + Environment.NewLine;

                Strsql += ",TblEntidades.StrIdEntidad as Entidad" + Environment.NewLine;
                Strsql += ",TblEntidades.StrDescripcion as EntidadDes" + Environment.NewLine;
                Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" + Environment.NewLine;
                Strsql += ",TblFormasdePago.StrDescripcion as ForPagoDes" + Environment.NewLine;
                Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" + Environment.NewLine;
                Strsql += ",TblEmpresas.StrNit as EmpresaNit" + Environment.NewLine;
                Strsql += ",TblEmpresas.Logo as EmpresaLogo" + Environment.NewLine;
                Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" + Environment.NewLine;
                Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" + Environment.NewLine;
                Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" + Environment.NewLine;
                Strsql += ",QryPagos.Tercero as TerceroDetalle" + Environment.NewLine;
                Strsql += ",T1.StrNombre as TerceroDetalleNombre" + Environment.NewLine;
                Strsql += ",TblLocales.StrDescripcion as LocalDes" + Environment.NewLine;
                Strsql += ",TblLocales.StrUbicacion as LocalDireccion" + Environment.NewLine;
                Strsql += ",TblArrendatarios.StrIdTercero as Arrendatario" + Environment.NewLine;
                Strsql += ",TblArrendatarios.StrNombre as ArrendatarioNom" + Environment.NewLine;
                Strsql += ",QryCarteraTercero.Valors as TerceroSaldoCartera" + Environment.NewLine;
                Strsql += ",'" + autenticacion.App_Usuario + "' as Usuario" + Environment.NewLine;
                Strsql += ",'" + autenticacion.App_Parametros.UsuarioNombre + "' as UsuarioNom" + Environment.NewLine;
                Strsql += ",TblSectores.StrIdSector as Sector" + Environment.NewLine;
                Strsql += ",TblSectores.StrDescripcion as SectorDes" + Environment.NewLine;
                Strsql += ",TblTerParametro1.StrIdParametro as TerParametro1" + Environment.NewLine;
                Strsql += ",TblTerParametro1.StrDescripcion as TerParametro1Des" + Environment.NewLine;
                Strsql += ",doc.StrReferencia1 as Referencia1 " + Environment.NewLine;
                Strsql += ",doc.StrReferencia2 as Referencia2 " + Environment.NewLine;
                Strsql += ",doc.StrReferencia3 as Referencia3 " + Environment.NewLine;

                Strsql += "FROM QryPagos " + Environment.NewLine;
                Strsql += "INNER JOIN TblDocPagos On QryPagos.Empresa = TblDocPagos.IntEmpresa And QryPagos.TrPago = TblDocPagos.IntTipoRecibo And QryPagos.DocPago = TblDocPagos.IntRecibo" + Environment.NewLine;
                Strsql += "INNER JOIN TblTerceros On TblDocPagos.StrTercero = TblTerceros.StrIdTercero " + Environment.NewLine;
                Strsql += "LEFT JOIN QryCarteraTercero" + usuario_vistas + " As QryCarteraTercero  On TblTerceros.StrIdTercero = QryCarteraTercero.StrTercero" + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpresas On QryPagos.Empresa = TblEmpresas.IntIdEmpresa" + Environment.NewLine;
                Strsql += "INNER JOIN TblTransacciones On QryPagos.Empresa = TblTransacciones.IntEmpresa And QryPagos.TrPago = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                Strsql += "INNER JOIN TblTerceros As T1 On QryPagos.Tercero = T1.StrIdTercero " + Environment.NewLine;
                Strsql += "INNER JOIN TblCiudades On TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + Environment.NewLine;
                Strsql += "INNER JOIN TblVinculados On TblDocPagos.IntVinculado = TblVinculados.IntIdVinculado And TblDocPagos.StrTercero = TblVinculados.StrTercero" + Environment.NewLine;
                Strsql += "INNER JOIN TblCiudades As TblCiudadesVin On TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" + Environment.NewLine;
                Strsql += "INNER JOIN TblVendedores As TblVendedoresVin On TblVendedoresVin.StrIdVendedor = TblVinculados.StrVendedor" + Environment.NewLine;
                Strsql += "LEFT JOIN TblFormasdePago On QryPagos.ForPago = TblFormasdePago.IntIdFormaPago " + Environment.NewLine;
                Strsql += "LEFT JOIN TblEntidades On TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" + Environment.NewLine;
                Strsql += "LEFT JOIN TblSucursales On QryPagos.Empresa = TblSucursales.IntEmpresa And  QryPagos.Sucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
                Strsql += "LEFT JOIN TblCCosto On QryPagos.Empresa = TblCCosto.IntEmpresa And QryPagos.CCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
                Strsql += "LEFT JOIN TblSubCCosto On QryPagos.Empresa = TblSubCCosto.IntEmpresa And QryPagos.SubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
                Strsql += "LEFT JOIN TblSectores On TblSectores.StrIdSector = TblTerceros.StrSector" + Environment.NewLine;
                Strsql += "LEFT JOIN TblTerParametro1 On TblTerParametro1.StrIdParametro = TblTerceros.StrParametro1" + Environment.NewLine;


                if (autenticacion.App_Parametros.UsuarioModoContable == 1)
                    Strsql += "INNER JOIN TblPlanContableNIIF As TblPlanContable On    QryPagos.empresa = TblPlancontable.Intempresa And QryPagos.CuentaNIIF = TblPlanContable.StrIdCuenta" + Environment.NewLine;
                else
                    Strsql += "INNER JOIN TblPlanContablePCGA As TblPlanContable On QryPagos.empresa = TblPlancontable.Intempresa And  QryPagos.CuentaPCGA = TblPlanContable.StrIdCuenta" + Environment.NewLine;

                // Strsql += "LEFT JOIN TblLocales On QryPagos.DocRef = TblLocales.StrIdLocal" & vbCrLf
                Strsql += "LEFT JOIN TblLocales On QryPagos.Local = TblLocales.StrIdLocal" + Environment.NewLine;
                Strsql += "LEFT JOIN TblTerceros As TblArrendatarios  On TblLocales.StrArrendatario = TblArrendatarios.StrIdTercero" + Environment.NewLine;
                Strsql += "LEFT JOIN TblDocumentos doc On doc.IntEmpresa = QryPagos.Empresa And doc.IntTransaccion = QryPagos.Transaccion And doc.IntDocumento = QryPagos.Documento " + Environment.NewLine;
                Strsql += "Where Empresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And TrPago = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "AND DocPago  = " + PDocumento + Environment.NewLine;

                // ojo para manejo

                // If Cl_FuncionesBD.GetEmpresaCampoInteger("IntCalculaCartera") <> 1 Then
                // Strsql += "AND Cuota <> " & Cl_VariablesGlobales.TipoManejo & vbCrLf
                // End If

                // Strsql += "order by QryPagos.Origen Desc,QryPagos.DocRef Desc"
                Strsql += "order by QryPagos.Origen ,QryPagos.DocRef Desc";


                DataTable dt = new DataTable();
                var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                return dt;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(string.Format("Error método GetSqlPago - Ctrl_Administrativo. {0}", ex.Message), ex.InnerException);
            }
        }

        #endregion

        #region Causaciones
        public DataTable GetSqlDetalleCausaciones(string PTransaccion, long PDocumento, string PCondicion, int PFormato, bool PAgrupaDetalle)
        {
            string StrSql = "";
            byte ImprimeCantidad0;
            int GbytManejaInteres;
            int ImprimeImagnes;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            DataTable Lector = new DataTable();
            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            GbytManejaInteres = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntManInteres", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
            ImprimeCantidad0 = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntImprimeCant0", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
            ImprimeImagnes = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntImprimeImagenes", conexion_sql);

            //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            //FworkHgi.ObjVariablesGlobales obj_variables_globales = new FworkHgi.ObjVariablesGlobales();
            //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
            //StrSql = Cl_FuncionesFormatos.GetSqlCausacion(PTransaccion, PDocumento, PFormato, ref obj_variables_globales);

            string marca_agua = context.TblFormatosNet.Where(x => x.IntIdFormato == PFormato).Select(x => x.StrMarcaAgua ?? "").FirstOrDefault();
            StrSql = Cl_FuncionesFormatos.GetSqlCausacion(PTransaccion, PDocumento, marca_agua, autenticacion);


            StrSql += PCondicion + Environment.NewLine;
            // StrSql += " Order By cast(TblDetalleDocumentos.StrSerie as Integer)"
            // StrSql += " Order By TblDetalleDocumentos.IntId"

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "Detalles").Tables["Detalles"];

            return dt;
        }
        #endregion

        #region Productos
        public DataTable GetSqlProductos(int PFormato)
        {
            string StrSql = "";

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            DataTable Lector = new DataTable();
            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

            string marca_agua = context.TblFormatosNet.Where(x => x.IntIdFormato == PFormato).Select(x => x.StrMarcaAgua ?? "").FirstOrDefault();
            StrSql = Cl_FuncionesFormatos.GetSqlProductos(autenticacion);

            //StrSql += PCondicion + Environment.NewLine;

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "Detalles").Tables["Detalles"];

            return dt;
        }
        #endregion

        private DataTable ExpandirPorCantidad(DataTable origen,
                                      string nombreColCantidad = "Cantidad",
                                      string nombreColCantidadK = "CantidadK",
                                      bool incluirResto = false)
        {
            DataTable destino = origen.Clone(); // copia la estructura

            foreach (DataRow r in origen.Rows)
            {
                decimal qty = r[nombreColCantidad] != DBNull.Value
                                ? Convert.ToDecimal(r[nombreColCantidad])
                                : 0m;

                int enteros = (int)Math.Truncate(qty);
                decimal resto = qty - enteros;

                // Genera N filas con Cantidad = 1
                for (int i = 0; i < enteros; i++)
                {
                    DataRow nr = destino.NewRow();
                    foreach (DataColumn c in origen.Columns)
                        nr[c.ColumnName] = r[c.ColumnName];

                    nr[nombreColCantidad] = 1m;
                    if (destino.Columns.Contains(nombreColCantidadK))
                        nr[nombreColCantidadK] = 1m;

                    destino.Rows.Add(nr);
                }

                // Si hay parte decimal y se quiere conservar, agrega fila con el resto
                if (incluirResto && resto > 0)
                {
                    DataRow nrResto = destino.NewRow();
                    foreach (DataColumn c in origen.Columns)
                        nrResto[c.ColumnName] = r[c.ColumnName];

                    nrResto[nombreColCantidad] = resto;
                    if (destino.Columns.Contains(nombreColCantidadK))
                        nrResto[nombreColCantidadK] = resto;

                    destino.Rows.Add(nrResto);
                }
            }

            destino.AcceptChanges();
            return destino;
        }


    }
}
