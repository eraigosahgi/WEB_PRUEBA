using DevExpress.XtraReports.UI;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIFe;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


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

                //Obtener diseño de formato.
                Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
                TblFormatosNet datos_formato = ctrl_formatos.Consultar(cod_formato);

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

                        //Obtiene los datos en BD
                        DataTable data_documentos = GetSqlDocumentos(codigo_transaccion, numero_documento, cod_formato);
                        DataTable data_detalles = GetSqlDetalleDocumento(codigo_transaccion, numero_documento, "", cod_formato, false);

                        //Copia los datatable para insertar en el dataset
                        DataTable copy_documentos = data_documentos.Copy();
                        DataTable copy_detalles = data_detalles.Copy();

                        //inserta los DT en el DataSet
                        ds.Tables.Add(copy_documentos);
                        ds.Tables.Add(copy_detalles);

                        if (datos_formato.BitImprimeCartera)
                        {
                            DataTable data_anexo = GetSqlAnexoDoc(datos_formato, codigo_transaccion, numero_documento);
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

        #region SQLDocumentos

        public DataTable GetSqlDocumentos(string PTransaccion, long PDocumento, int PFormato1, bool PBolDesdeImprimir = false)
        {
            string Strsql;
            string StrMarcaAgua;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato1, "StrMarcaAgua", conexion_sql);

            Strsql = "SELECT  TOP(1)" + Environment.NewLine;
            Strsql += "TblDocumentos.IntEmpresa as Empresa" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntTransaccion as Transaccion" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntDocumento as Numero" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha as Fecha" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatVencimiento as Vence" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFeclDescuentoFin as FechaDesFin" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrPlazo as Plazo" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor as Valor " + Environment.NewLine;
            Strsql += ",TblDocumentos.IntDDescuento as Descuento" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValDescuentoFin as DescuentoFin" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntSubTotal as SubTotal" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntIva as Iva" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntVrImpuesto1 as Impuesto1" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetFte as RetFte" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetCree as RetCree" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetIva as RetIva" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetIca as RetIca" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntTotal as Total" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntNeto as Neto" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPago as Pago" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCambio as Cambio" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCaja as Caja" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntIntereses as Intereses" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCostoAgregado as CostoAgregado" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntFletes as Fletes" + Environment.NewLine;

            Strsql += ",TblDocumentos.IntPorDescuento as PorDescuento" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPorDescuentoFin as PorDescuentoFin" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrObservaciones as Observaciones" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrCampo1 as Campo1" + Environment.NewLine;

            Strsql += ",TblDocumentos.IntDocRef as DocRef" + Environment.NewLine;
            Strsql += ",TblDocumentos.Impresiones as Impresiones" + Environment.NewLine;
            // Strsql += ",TblDocumentos.StrReferencia as Referencia" & vbCrLf
            Strsql += ",TblDocumentos.StrReferencia1 as Referencia1" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrReferencia2 as Referencia2" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrReferencia3 as Referencia3" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPedido as NroPedido" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar1 as ValorPar1" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar2 as ValorPar2" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar3 as ValorPar3" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar4 as ValorPar4" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFechaGra as FechaGra" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrUsuarioGra as UsuarioGra" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor1 as Valor1" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor2 as Valor2" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor3 as Valor3" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor4 as Valor4" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCuotas as Cuotas" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha1 as Fecha1" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha2 as Fecha2" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha3 as Fecha3" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha4 as Fecha4" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCartera as Cartera" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntEstado as Estado" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrFacturaECufe as FacturaECufe" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPuntos as PCPuntos" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatVencimientoPuntos as PCFechavencPuntos" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntSaldoPuntos as PCSaldoPuntos" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPuntosPVenc as PCPuntosPVenc" + Environment.NewLine;
            Strsql += ",TblEmpresas.IntTipoPuntos as PCTipoPuntos" + Environment.NewLine;

            Strsql += ",CASE " + Environment.NewLine;
            Strsql += "When TblFacturaE.StrCodigoQR IS NOT NULL THEN TblFacturaE.StrCodigoQR" + Environment.NewLine;
            Strsql += "else " + Environment.NewLine;
            Strsql += "dbo.GenerarQR(TblDocumentos.intEmpresa,TblDocumentos.intTransaccion,TblDocumentos.intdocumento,TblTransacciones.intTipoDocumentoElectronico)" + Environment.NewLine;
            Strsql += "End as Codigo_QR" + Environment.NewLine;

            Strsql += ",CASE " + Environment.NewLine;
            // Strsql += "When 0 THEN ''" & vbCrLf
            if (PBolDesdeImprimir)
                Strsql += "When TblFacturaE.IntEstado <= 200 THEN 'DOCUMENTO SIN VALIDAR POR LA DIAN'  " + Environment.NewLine;
            Strsql += "When TblDocumentos.IntEstado = 2 THEN 'ANULADO'  " + Environment.NewLine;
            // Strsql += "else  TblTransacciones.StrMarcaAgua" & vbCrLf
            Strsql += "else '" + StrMarcaAgua + "'" + Environment.NewLine;
            Strsql += "End as MarcaAgua" + Environment.NewLine;

            Strsql += ",QryPuntos.IntPuntos as PuntosAc" + Environment.NewLine;

            Strsql += ",CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112) as VenceTexto";

            // Strsql += ",dbo.MontoEscrito(Round(TblDocumentos.IntTotal,0)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscrito" & vbCrLf
            // Strsql += ",dbo.MontoEscrito(Round(TblDocumentos.IntNeto,0)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscritoNeto" & vbCrLf

            Strsql += ",dbo.MontoEscrito(TblDocumentos.IntTotal,'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscrito" + Environment.NewLine;
            Strsql += ",dbo.MontoEscrito(TblDocumentos.IntNeto,'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscritoNeto" + Environment.NewLine;

            // Strsql += ",'(415)' + " & CampoEsp("TblEmpresas.StrEan", 13)

            // Strsql += ",'(415)' + TblEmpresas.StrEan + '(8020)' + CAST(TblDocumentos.IntDocumento as nvarchar) + '(3900)' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '(96)' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudoP" & vbCrLf
            // Strsql += ",'(415)' + " & CampoEsp("TblEmpresas.StrEan", 13) & " + '(8020)' + CAST(TblDocumentos.IntDocumento as nvarchar) + '(3900)' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '(96)' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudoP" & vbCrLf
            // Strsql += ",'415' + TblEmpresas.StrEan + '8020' + CAST(TblDocumentos.IntDocumento as nvarchar) + '3900' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '96' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudo" & vbCrLf
            // Strsql += ",'415' + " & CampoEsp("TblEmpresas.StrEan", 13) & " + '8020' + CAST(TblDocumentos.IntDocumento as nvarchar) + '3900' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '96' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudo" & vbCrLf
            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrNit as EmpresaNitSinDv" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrEAN as EmpresaEAN" + Environment.NewLine;
            // Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf

            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrMail as EmpresaMail" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrWeb as EmpresaWeb" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrFax as EmpresaFax" + Environment.NewLine;
            Strsql += ",TblEmpresas.Logo as EmpresaLogo" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrActividad as EmpresaActividad" + Environment.NewLine;
            Strsql += ",CiudadEmpresa.StrDescripcion as EmpresaCiudadDes" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrResolucion as TransaccionResDian" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrPrefijo as TransaccionPrefijo" + Environment.NewLine;
            Strsql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
            Strsql += ",TblTerceros.StrNombreComercial as TerceroNombreComercial" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDireccion2 as TerceroDireccionAlterna" + Environment.NewLine;
            Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" + Environment.NewLine;
            Strsql += ",TblTerceros.StrCelular as TerceroCelular" + Environment.NewLine;
            Strsql += ",TblTerceros.StrFax as TerceroFax" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato0 as TerceroDato0" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato1 as TerceroDato1" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato2 as TerceroDato2" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato3 as TerceroDato3" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato4 as TerceroDato4" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato5 as TerceroDato5" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato6 as TerceroDato6" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato7 as TerceroDato7" + Environment.NewLine;
            Strsql += ",TblTerceros.IntIdentificacion as TerceroCodAux" + Environment.NewLine;
            Strsql += ",TblTerceros.StrMail as TerceroEMail" + Environment.NewLine;
            Strsql += ",TblTerceros.StrMailFE as TerceroEMailFE" + Environment.NewLine;
            Strsql += ",TblTerceros.StrContactoComercal as TerceroContactoComercial" + Environment.NewLine;
            Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" + Environment.NewLine;
            Strsql += ",TblTerceros.IntTipoCuenta as TerceroTipoCuentaBanco" + Environment.NewLine;
            Strsql += ",TblTerceros.StrEntidad as TerceroBanco" + Environment.NewLine;
            Strsql += ",TblTerceros.IntPlazo as TerceroPlazo" + Environment.NewLine;
            Strsql += ",TblTerceros.IntDescuento as TerceroDescuento" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrIdTercero as TerceroAux" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrNombre as TerceroAuxNombre" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrIdTercero + '-' + cast(TblTercerosAux.IntDv as nvarchar) as TerceroAuxNit" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrDireccion as TerceroAuxDireccion" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrTelefono as TerceroAuxTelefono" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrMail as TerceroAuxEMail" + Environment.NewLine;

            Strsql += ",TblTerParametro1.StrIdParametro as TerParametro1" + Environment.NewLine;
            Strsql += ",TblTerParametro1.StrDescripcion as TerParametro1Des" + Environment.NewLine;
            Strsql += ",TblTerParametro2.StrIdParametro as TerParametro2" + Environment.NewLine;
            Strsql += ",TblTerParametro2.StrDescripcion as TerParametro2Des" + Environment.NewLine;
            Strsql += ",TblTerParametro3.StrIdParametro as TerParametro3" + Environment.NewLine;
            Strsql += ",TblTerParametro3.StrDescripcion as TerParametro3Des" + Environment.NewLine;
            Strsql += ",TblTerParametro4.StrIdParametro as TerParametro4" + Environment.NewLine;
            Strsql += ",TblTerParametro4.StrDescripcion as TerParametro4Des" + Environment.NewLine;
            Strsql += ",TblTerParametro5.StrIdParametro as TerParametro5" + Environment.NewLine;
            Strsql += ",TblTerParametro5.StrDescripcion as TerParametro5Des" + Environment.NewLine;

            Strsql += ",TblVinculados.IntIdVinculado as DependenciaCodigo" + Environment.NewLine;
            Strsql += ",TblVinculados.StrNombre as DependenciaNombre" + Environment.NewLine;
            Strsql += ",TblVinculados.StrDireccion as DependenciaDireccion" + Environment.NewLine;
            Strsql += ",TblVinculados.StrTelefono as DependenciaTelefono" + Environment.NewLine;
            Strsql += ",TblVinculados.StrEan as DependenciaEan" + Environment.NewLine;
            Strsql += ",TblVinculados.StrContacto as DependenciaContacto" + Environment.NewLine;

            Strsql += ",TblCiudades.StrIdCiudad as TerceroCiudad" + Environment.NewLine;
            Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" + Environment.NewLine;
            Strsql += ",TblCiudadesTerceroAux.StrDescripcion as TerceroAuxCiudadDes" + Environment.NewLine;

            Strsql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" + Environment.NewLine;
            Strsql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" + Environment.NewLine;

            Strsql += ",TblZonas.StrIdZona as TerceroZona" + Environment.NewLine;
            Strsql += ",TblZonas.StrDescripcion as TerceroZonaDes" + Environment.NewLine;
            Strsql += ",TblZonasVin.StrIdZona as DependenciaZona" + Environment.NewLine;
            Strsql += ",TblZonasVin.StrDescripcion as DependenciaZonaDes" + Environment.NewLine;

            Strsql += ",TblBarrios.StrIdBarrio as TerceroBarrio" + Environment.NewLine;
            Strsql += ",TblBarrios.StrDescripcion as TerceroBarrioDes" + Environment.NewLine;

            Strsql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" + Environment.NewLine;
            Strsql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" + Environment.NewLine;

            Strsql += ",TblSectores.StrIdSector as TerceroSector" + Environment.NewLine;
            Strsql += ",TblSectores.StrDescripcion as TerceroSectorDes" + Environment.NewLine;

            Strsql += ",TblSectoresVin.StrIdSector as DependenciaSector" + Environment.NewLine;
            Strsql += ",TblSectoresVin.StrDescripcion as DependenciaSectorDes" + Environment.NewLine;

            Strsql += ",TblRegimenTrib.IntIdRegimen as TerceroRegimen" + Environment.NewLine;
            Strsql += ",TblRegimenTrib.StrDescripcion as TerceroRegimenDes" + Environment.NewLine;
            Strsql += ",TblEntidades.StrIdEntidad as Entidad" + Environment.NewLine;
            Strsql += ",TblEntidades.StrDescripcion as EntidadDes" + Environment.NewLine;

            Strsql += ",TblVendedores.StrIdVendedor as Vendedor" + Environment.NewLine;
            Strsql += ",TblVendedores.StrNombre as VendedorNom" + Environment.NewLine;
            Strsql += ",TblVendedoresVin.StrIdVendedor as DependenciaVendedor" + Environment.NewLine;
            Strsql += ",TblVendedoresVin.StrNombre as DependenciaVendedorNom" + Environment.NewLine;

            Strsql += ",TblSucursales.StrIdSucursal as Sucursal" + Environment.NewLine;
            Strsql += ",TblSucursales.StrDescripcion as SucursalDes" + Environment.NewLine;
            Strsql += ",TblCCosto.StrIdCcosto as CCosto" + Environment.NewLine;
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" + Environment.NewLine;
            Strsql += ",TblSubCCosto.StrIdSubCcosto as SubCCosto" + Environment.NewLine;
            Strsql += ",TblSubCCosto.StrDescripcion as SubCCostoDes" + Environment.NewLine;

            Strsql += ",TblClases.StrIdClase as Clase" + Environment.NewLine;
            Strsql += ",TblClases.StrDescripcion as ClaseDes" + Environment.NewLine;

            Strsql += ",TblBodegas.IntIdBodega as Bodegas" + Environment.NewLine;
            Strsql += ",TblBodegas.StrBodega as BodegaDess" + Environment.NewLine;

            Strsql += ",TblBodegasAux.IntIdBodega as BodegaAux" + Environment.NewLine;
            Strsql += ",TblBodegasAux.StrBodega as BodegaAuxDes" + Environment.NewLine;

            Strsql += ",TblReferencias.StrIdReferencia as Referencia" + Environment.NewLine;
            Strsql += ",TblReferencias.StrDescripcion as ReferenciaDes" + Environment.NewLine;
            Strsql += ",TblReferencias.StrModelo as ReferenciaModelo" + Environment.NewLine;
            Strsql += ",TblReferencias.StrMarca as ReferenciaMarca" + Environment.NewLine;
            Strsql += ",TblReferenciaMarca.StrDescripcion as ReferenciaMarcaDes" + Environment.NewLine;
            Strsql += ",TblReferencias.Strlinea as ReferenciaLinea" + Environment.NewLine;
            Strsql += ",TblReferenciaLinea.StrDescripcion as ReferenciaLineaDes" + Environment.NewLine;

            Strsql += ",TblLocales.StrIdLocal as Local" + Environment.NewLine;
            Strsql += ",TblLocales.StrDescripcion as LocalDes" + Environment.NewLine;
            Strsql += ",TblLocales.StrUbicacion as LocalDireccion" + Environment.NewLine;
            Strsql += ",TblLocales.StrCaracteristicas as LocalCaracteristicas" + Environment.NewLine;
            Strsql += ",TblLocales.Incentivo1 as LocalIncentivo1" + Environment.NewLine;
            Strsql += ",TblLocales.Dias1 as LocalDias1" + Environment.NewLine;

            Strsql += ",TblLocales.Incentivo2 as LocalIncentivo2" + Environment.NewLine;
            Strsql += ",TblLocales.Dias2 as LocalDias2" + Environment.NewLine;

            Strsql += ",TblLocales.Incentivo3 as LocalIncentivo3" + Environment.NewLine;
            Strsql += ",TblLocales.Dias3 as LocalDias3" + Environment.NewLine;

            Strsql += ",TblArrendatarios.StrIdTercero as Arrendatario" + Environment.NewLine;
            Strsql += ",TblArrendatarios.StrNombre as ArrendatarioNom" + Environment.NewLine;

            Strsql += ",TblMonedas.StrIdMoneda as Moneda" + Environment.NewLine;
            Strsql += ",TblMonedas.StrDescripcion as MonedaDes" + Environment.NewLine;

            Strsql += ",TblTiposEvento.StrIdTipo as TipoEvento" + Environment.NewLine;
            Strsql += ",TblTiposEvento.StrDescripcion as TipoEventoDes" + Environment.NewLine;

            Strsql += ",TblTransportadores.StrIdTransportador as Transportador" + Environment.NewLine;
            Strsql += ",TblTransportadores.StrDescripcion as TransportadorDes" + Environment.NewLine;

            Strsql += ",TblProductos.StrIdProducto as ProductoP" + Environment.NewLine;
            Strsql += ",TblProductos.StrDescripcion as ProductoPDes" + Environment.NewLine;

            Strsql += ",TblDocParametro1.StrIdCodigo as ParamDoc1" + Environment.NewLine;
            Strsql += ",TblDocParametro1.StrDescripcion as ParamDoc1Des" + Environment.NewLine;

            // Strsql += ",TblContactos.StrIdContacto as ContactoDependencia" & vbCrLf

            Strsql += ",'" + autenticacion.App_Usuario + "' as Usuario" + Environment.NewLine;
            Strsql += ",'" + autenticacion.App_Parametros.UsuarioNombre + "' as UsuarioNom" + Environment.NewLine;
            // 'optiene los puntos disponibles
            Strsql += ",QrySaldosPuntos.saldoFinal as PuntosDisponibles" + Environment.NewLine;
            Strsql += ",TblEventos.IntIdEvento as Caso" + Environment.NewLine;
            Strsql += ", TblFormasdePagoDIAN.StrIdCodigo as FpagoDian " + Environment.NewLine;
            Strsql += ", TblFormasdePagoDIAN.StrDescripcion as FpagoDianDes " + Environment.NewLine;
            Strsql += "  , TRFactura.StrPrefijo as TranAuxPrefijo " + Environment.NewLine;
            Strsql += ", DocFactura.StrFacturaECufe As DocAuxCufe " + Environment.NewLine;
            Strsql += ", DocFactura.DatFecha as DocAuxFecha " + Environment.NewLine;
            Strsql += ",TblConceptosNotasDIAN.IntIdCodigo as ConceptosNotasDIAN " + Environment.NewLine;
            Strsql += ",TblConceptosNotasDIAN.StrDescripcion as ConceptosNotasDIANDes " + Environment.NewLine;

            Strsql += "FROM TblDocumentos" + Environment.NewLine;
            Strsql += "LEFT JOIN TblEmpresas On TblDocumentos.IntEmpresa = TblEmpresas.IntIdEmpresa" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
            // Strsql += "LEFT JOIN TblContactos On TblContactos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Strsql += "LEFT JOIN TblTerceros As TblTercerosAux On TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro1 On TblTerParametro1.StrIdParametro = TblTerceros.StrParametro1" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro2 On TblTerParametro2.StrIdParametro = TblTerceros.StrParametro2" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro3 On TblTerParametro3.StrIdParametro = TblTerceros.StrParametro3" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro4 On TblTerParametro4.StrIdParametro = TblTerceros.StrParametro4" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro5 On TblTerParametro5.StrIdParametro = TblTerceros.StrParametro5" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCiudades On TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCiudades As CiudadEmpresa On TblEmpresas.StrCiudad = CiudadEmpresa.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblZonas On TblCiudades.StrZona = TblZonas.StrIdZona" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSectores On TblTerceros.StrSector = TblSectores.StrIdSector" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBarrios On TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" + Environment.NewLine;
            Strsql += "LEFT JOIN TblRegimenTrib On TblTerceros.IntRegimen = TblRegimenTrib.IntIdRegimen" + Environment.NewLine;
            Strsql += "LEFT JOIN TblEntidades On TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" + Environment.NewLine;
            Strsql += "LEFT JOIN QryPuntos On TblTerceros.StrIdTercero = QryPuntos.StrTercero" + Environment.NewLine;

            Strsql += "LEFT JOIN TblVendedores On TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
            Strsql += "LEFT JOIN TblVinculados On TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado And TblDocumentos.StrTercero = TblVinculados.StrTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCiudades As TblCiudadesVin On TblVinculados.StrZona = TblCiudadesVin.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblZonas As TblZonasVin On TblCiudadesVin.StrZona = TblZonasVin.StrIdZona" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBarrios As TblBarriosVin On  TblVinculados.StrBarrio = TblBarriosVin.StrIdBarrio" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSectores As TblSectoresVin On  TblVinculados.StrSector = TblSectoresVin.StrIdSector" + Environment.NewLine;
            Strsql += "LEFT JOIN TblVendedores As TblVendedoresVin On  TblVinculados.StrVendedor = TblVendedoresVin.StrIdVendedor" + Environment.NewLine;

            Strsql += "LEFT JOIN TblCiudades As TblCiudadesTerceroAux On TblTercerosAux.StrCiudad = TblCiudadesTerceroAux.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSucursales On TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa  And  TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCCosto On TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa And TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSubCCosto On TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
            Strsql += "LEFT JOIN TblReferencias On TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + Environment.NewLine;
            Strsql += "LEFT JOIN TblReferenciaMarca On TblReferenciaMarca.StridReferenciamarca = TblReferencias.StrMarca" + Environment.NewLine;
            Strsql += "LEFT JOIN TblReferenciaLinea On TblReferenciaLinea.StridReferenciaLinea = TblReferencias.StrLinea" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBodegas On TblDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBodegas As TblBodegasAux On TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" + Environment.NewLine;
            // Strsql += "LEFT JOIN TblLocales  On TblDocumentos.IntDocRef = TblLocales.StrIdLocal" & vbCrLf
            Strsql += "LEFT JOIN TblLocales  On TblDocumentos.StrLocal = TblLocales.StrIdLocal" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerceros As TblArrendatarios  On TblLocales.StrArrendatario = TblArrendatarios.StrIdTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblMonedas   On TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTiposEvento   On TblDocumentos.StrTipoEvento = TblTiposEvento.StrIdTipo" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTransportadores   On TblDocumentos.StrTransportador = TblTransportadores.StrIdTransportador" + Environment.NewLine;
            Strsql += "LEFT JOIN TblProductos   On TblDocumentos.StrProductoP = TblProductos.StrIdProducto" + Environment.NewLine;
            Strsql += "LEFT JOIN TblDocParametro1 On TblDocParametro1.StrIdCodigo = TblDocumentos.StrParametroDoc" + Environment.NewLine;
            Strsql += "LEFT JOIN QrySaldosPuntos On TblDocumentos.IntEmpresa = QrySaldosPuntos.IntEmpresa And TblDocumentos.IntAno = QrySaldosPuntos.IntAno And TblDocumentos.IntPeriodo = QrySaldosPuntos.IntPeriodo And TblDocumentos.StrTercero = QrySaldosPuntos.StrTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblEventos On TblEventos.IntEmpresa = TblDocumentos.IntEmpresa And TblEventos.IntTransaccion = TblDocumentos.IntTransaccion And  TblEventos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
            Strsql += "LEFT JOIN TblClases   On TblDocumentos.StrClase = TblClases.StrIdClase" + Environment.NewLine;
            Strsql += "LEFT JOIN TblFacturaE On TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa And TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion And TblDocumentos.Intdocumento = tblFacturae.Intdocumento" + Environment.NewLine;
            Strsql += "LEFT JOIN  TblFormasdePagoDIAN On  TblDocumentos.StrFormaDePagoDian = TblFormasdePagoDIAN.StrIdCodigo " + Environment.NewLine;
            Strsql += " Left Join TblTransacciones TRFactura  On TblDocumentos.IntEmpresa =  TRFactura.IntEmpresa And  TblDocumentos.IntTranAux =  TRFactura.IntIdTransaccion " + Environment.NewLine;
            Strsql += "Left Join TblDocumentos DocFactura On TblDocumentos.IntEmpresa =  DocFactura.IntEmpresa And TblDocumentos.IntTranAux =  DocFactura.IntTransaccion And TblDocumentos.IntDocRef =  convert (nvarchar,DocFactura.IntDocumento) " + Environment.NewLine;
            Strsql += "Left Join TblConceptosNotasDIAN On TblDocumentos.IntConceptoNotasDian = TblConceptosNotasDIAN.IntIdCodigo And TblTransacciones.IntTipoDocumentoElectronico = TblConceptosNotasDIAN.IntTipo " + Environment.NewLine;

            Strsql += "WHERE" + Environment.NewLine;
            Strsql += "TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            Strsql += "And TblDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
            Strsql += "AND TblDocumentos.IntDocumento = " + PDocumento + Environment.NewLine;

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(Strsql, "Documento").Tables["Documento"];

            return dt;
        }

        public DataTable GetSqlDetalleDocumento(string PTransaccion, long PDocumento, string PCondicion, int PFormato, bool PAgrupaDetalle)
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

            if (PAgrupaDetalle == true)
            {
                StrSql = "SELECT ROW_NUMBER() OVER(ORDER BY TblProductos.StrProductoPpal DESC) AS Codigo, " + Environment.NewLine;
                StrSql += "TblProductos.StrProductoPpal AS Producto," + Environment.NewLine;
                StrSql += "(select a.Strauxiliar from TblProductos a  " + Environment.NewLine;
                StrSql += "where StrIdProducto = StrProductoPpal " + Environment.NewLine;
                StrSql += "and  StrProductoPpal = TblProductos.StrProductoPpal) AS ProductoEAN," + Environment.NewLine;
                StrSql += "(select a.StrUnidad from TblProductos a " + Environment.NewLine;
                StrSql += "where StrIdProducto = StrProductoPpal " + Environment.NewLine;
                StrSql += "and  StrProductoPpal = TblProductos.StrProductoPpal) as Unidad, " + Environment.NewLine;
                StrSql += "(select a.StrDescripcion from TblProductos a" + Environment.NewLine;
                StrSql += "where StrIdProducto = StrProductoPpal" + Environment.NewLine;
                StrSql += "And  StrProductoPpal = TblProductos.StrProductoPpal) ProductoDes," + Environment.NewLine;
                StrSql += "Case When min(TblDetalleDocumentos.StrProducto)<>min(TblProductos.StrProductoPpal) Then null Else min(TblDetalleDocumentos.StrDescripcion1)  End As Detalle," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntCantidad) As Cantidad, " + Environment.NewLine;
                StrSql += "Case When sum(TblDetalleDocumentos.IntCantidad)=0 Then 0 Else sum(TblDetalleDocumentos.IntValorTotal) / sum(TblDetalleDocumentos.IntCantidad) End As ValorUnitario, " + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntValorTotal) - sum(TblDetalleDocumentos.IntValorDescuento) As ValorSubTotal," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntVrImpuesto1) As ValorImpuestoConsumo," + Environment.NewLine;

                StrSql += ",Sum(QryDocumentosDetalle.IntVrImpuesto2) As Impuesto2" + System.Environment.NewLine;

                StrSql += "(Select TblIvas.intValor from TblProductos a inner join TblIvas On a.IntIva = TblIvas.IntIdIva  where StrIdProducto = StrProductoPpal And  StrProductoPpal = TblProductos.StrProductoPpal)As IvaPorcentaje," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntValorIva) As IvaValor," + Environment.NewLine;
                StrSql += "Case When sum(TblDetalleDocumentos.IntReteFte)=0 Then 0 Else ROUND(sum(TblDetalleDocumentos.IntReteFte) / (sum(TblDetalleDocumentos.IntVlrBaseImpto) ), 4) * 100 End As ReteFuentePorcentaje," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntReteFte) As ReteFuenteValor," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntPorDescuento * 100) As DescuentoPorcentaje, " + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntValorDescuento) As DescuentoValor " + Environment.NewLine;
                StrSql += "FROM   TblDetalleDocumentos" + Environment.NewLine;
                StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                StrSql += "INNER JOIN  TblIvas On TblProductos.IntIva = TblIvas.IntIdIva" + Environment.NewLine;

                StrSql += "Where TblDetalleDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                StrSql += "And (TblDetalleDocumentos.IntTransaccion = '" + PTransaccion + "')" + Environment.NewLine;
                StrSql += " AND (TblDetalleDocumentos.IntDocumento = " + PDocumento + ")" + Environment.NewLine;
                StrSql += "Group by TblProductos.StrProductoPpal " + Environment.NewLine;
            }
            else
            {
                StrSql += "SELECT" + Environment.NewLine;

                StrSql += "TblDetalleDocumentos.IntEmpresa as Empresa" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntTransaccion as Transaccion" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntDocumento as Documento" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrProducto as Producto" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" + Environment.NewLine;
                // StrSql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidad as CantidadK" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntFactor as Factor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntValorUnitario as VrUnitario" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntValorTotal as VrTotal" + Environment.NewLine;


                // StrSql += ",(CASE TblProductos.StrTipo When '0' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo0'" & vbCrLf
                // StrSql += ",(CASE TblProductos.StrTipo When '1' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo1'" & vbCrLf
                // StrSql += ",(CASE TblProductos.StrTipo When '2' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo2'" & vbCrLf

                StrSql += ",TblDetalleDocumentos.IntValorIva as VrIva" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntVrImpuesto1 as VrImpuesto1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntVrImpuesto2 as VrImpuesto2" + Environment.NewLine;

                StrSql += ",TblDetalleDocumentos.IntValorDescuento as VrDescuento" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntPorDescuento as PorDescuento" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCostoAgregado as VrCostoAgregado" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntValorCosto as VrCosto" + Environment.NewLine;
                // StrSql += ",Cast(TblDetalleDocumentos.StrSerie as Integer) as Serie" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrSerie as Serie" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSerie1  as Serie1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSerie2  as Serie2" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntDocRefD  as DocRef" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntId  as Id" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntSaldoF   as Existencia" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha1  as Fecha1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha2  as Fecha2" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntTipo  as Tipo" + Environment.NewLine;
                StrSql += ",(TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva) as VrTotalMasIva" + Environment.NewLine;
                StrSql += ",(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) as VrTotalMenDesMasIva" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntControl as Control" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntPeso as Peso" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar1  as DocumentoValorPar1" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar2  as DocumentoValorPar2" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar3  as DocumentoValorPar3" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar4  as DocumentoValorPar4" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntPorDescuento as DocumentoPorDescuento" + Environment.NewLine;
                StrSql += ",TblProductos.StrProductoPpal as ProductoPpal" + Environment.NewLine;
                StrSql += ",(select a.StrDescripcion from TblProductos a where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) ProductoPpalDesc" + Environment.NewLine;
                StrSql += ",TblProductos.StrDescripcion as ProductoDes" + Environment.NewLine;
                StrSql += ",TblProductos.StrAuxiliar as ProductoEAN" + Environment.NewLine;
                if (ImprimeImagnes == 1)
                    StrSql += ",TblImagenes.Imagen as ProductoFoto" + Environment.NewLine;

                StrSql += ",TblProductos.StrParam1 as ProductoParam1" + Environment.NewLine;
                StrSql += ",TblProductos.StrParam2 as ProductoParam2" + Environment.NewLine;
                StrSql += ",TblProductos.StrParam3 as ProductoParam3" + Environment.NewLine;
                StrSql += ",TblProductos.IntMarcado as ProductoMarcado" + Environment.NewLine;
                StrSql += ",TblProductos.StrCodAlterno as ProductoCodigoAlterno" + Environment.NewLine;
                StrSql += ",TblProductos.IntDescuento as ProductoDescuento" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio1 as Precio1" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio2 as Precio2" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio3 as Precio3" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio4 as Precio4" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio5 as Precio5" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio6 as Precio6" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio7 as Precio7" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio8 as Precio8" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc1 as PorDesc1" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc2 as PorDesc2" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc3 as PorDesc3" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc4 as PorDesc4" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc5 as PorDesc5" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc6 as PorDesc6" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc7 as PorDesc7" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc8 as PorDesc8" + Environment.NewLine;
                StrSql += ",TblBodegas.IntIdBodega  as Bodega" + Environment.NewLine;
                StrSql += ",TblBodegas.StrBodega  as BodegaDescripcion" + Environment.NewLine;


                StrSql += ",TblLineas.StrIdLinea as Linea" + Environment.NewLine;
                StrSql += ",TblLineas.StrDescripcion as LineaDescripcion" + Environment.NewLine;
                StrSql += ",TblLineas.IntDescuento as LineaDescuento" + Environment.NewLine;
                StrSql += ",TblGrupos.StrIdGrupo as Grupo" + Environment.NewLine;
                StrSql += ",TblGrupos.StrDescripcion as GrupoDescripcion" + Environment.NewLine;
                StrSql += ",TblGrupos.StrTexto as GrupoTexto" + Environment.NewLine;
                StrSql += ",TblGrupos.IntDescuento as GrupoDescuento" + Environment.NewLine;
                StrSql += ",TblClases.StrIdClase as Clase" + Environment.NewLine;
                StrSql += ",TblClases.StrDescripcion as ClaseDescripcion" + Environment.NewLine;
                StrSql += ",TblIvas.IntIdIva as TarifaIva" + Environment.NewLine;
                StrSql += ",TblIvas.StrDescripcion as TarifaIvaDes" + Environment.NewLine;
                StrSql += ",TblIvas.IntValor as TarifaIvaPorcentaje" + Environment.NewLine;
                StrSql += ",TblTipos.StrIdTipo as Tipo" + Environment.NewLine;
                StrSql += ",TblTipos.StrDescripcion as TipoDescripcion" + Environment.NewLine;
                StrSql += ",TblLotes.StrLote as Lote" + Environment.NewLine;
                StrSql += ",TblLotes.DatProduccion as LoteFecProd" + Environment.NewLine;
                StrSql += ",TblLotes.DatVencimiento as LoteFecVence" + Environment.NewLine;
                StrSql += ",TblLotes.StrEAN as EANLote" + Environment.NewLine;
                StrSql += ",TblLotes.StrSKU as LoteSKU" + Environment.NewLine;
                StrSql += ",TblTerceros.StrIdTercero as Tercero" + Environment.NewLine;
                StrSql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
                StrSql += ",TblTerceros.IntDescuento as TerceroDescuento" + Environment.NewLine;
                StrSql += ",TblProveedor.StrIdTercero as Proveedor" + Environment.NewLine;
                StrSql += ",TblProveedor.StrNombre as ProveedorNombre" + Environment.NewLine;
                StrSql += ",TblVendedores.StrIdVendedor as Vendedor" + Environment.NewLine;
                StrSql += ",TblVendedores.StrNombre as VendedorNombre" + Environment.NewLine;
                StrSql += ",TblUnidades.StrIdUnidad as Unidad" + Environment.NewLine;
                StrSql += ",TblUnidades.StrDescripcion as UnidadDescripcion" + Environment.NewLine;

                StrSql += ",TblVinculados.IntIdVinculado as Dependencia" + Environment.NewLine;
                StrSql += ",TblVinculados.StrNombre as DependenciaDescripcion" + Environment.NewLine;

                StrSql += ",TblMAximoMinimo.StrUbicacion as Ubicacion" + Environment.NewLine;

                // StrSql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
                // StrSql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf
                // StrSql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" & vbCrLf
                // StrSql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" & vbCrLf

                StrSql += ",TblSucursales.StrIdSucursal as Sucursal" + Environment.NewLine;
                StrSql += ",TblSucursales.StrDescripcion as SucursalDet" + Environment.NewLine;
                StrSql += ",TblCCosto.StrIdCCosto as CCosto" + Environment.NewLine;
                StrSql += ",TblCCosto.StrDescripcion as CCostoDet" + Environment.NewLine;
                StrSql += ",TblSubCCosto.StrIdSubCCosto as SubCCosto" + Environment.NewLine;
                StrSql += ",TblSubCCosto.StrDescripcion as SubCCostoDet" + Environment.NewLine;

                StrSql += ",TblColores.StrIdColor as Color" + Environment.NewLine;
                StrSql += ",TblColores.StrDescripcion as ColorDes" + Environment.NewLine;
                StrSql += ",TblTallas.StrIdTalla as Talla" + Environment.NewLine;
                StrSql += ",TblTallas.StrDescripcion as TallaDes" + Environment.NewLine;

                StrSql += ",TblRetencionFte.IntIdRetencion as RetencionFte" + Environment.NewLine;
                StrSql += ",TblRetencionFte.StrDescripcion as RetencionFteDes" + Environment.NewLine;


                StrSql += "FROM TblDetalleDocumentos" + Environment.NewLine;
                StrSql += "LEFT JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                StrSql += "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                StrSql += "LEFT JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
                StrSql += "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" + Environment.NewLine;
                StrSql += "LEFT JOIN TblVendedores ON TblDetalleDocumentos.StrVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTerceros ON TblDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                StrSql += "LEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" + Environment.NewLine;
                StrSql += "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + Environment.NewLine;
                StrSql += "LEFT JOIN TblColores ON TblColores.StrIdColor = TblDetalleDocumentos.StrColor" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTallas ON TblTallas.StrIdTalla = TblDetalleDocumentos.StrTalla" + Environment.NewLine;
                StrSql += "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
                StrSql += "LEFT JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" + Environment.NewLine;
                StrSql += "LEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" + Environment.NewLine;
                if (ImprimeImagnes == 1)
                    StrSql += "LEFT JOIN TblImagenes ON TblProductos.StrIdProducto = TblImagenes.StrIdCodigo AND TblImagenes.StrTabla = 'TblProductos' AND TblImagenes.IntOrden = 0 " + Environment.NewLine;

                StrSql += "LEFT JOIN TblMaximoMinimo ON TblDetalleDocumentos.StrProducto = TblMaximoMinimo.StrProducto and TblDetalleDocumentos.IntBodega = TblMaximoMinimo.IntBodega" + Environment.NewLine;
                StrSql += "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero And TblDetalleDocumentos.StrVinculado = TblVinculados.IntIdVinculado" + Environment.NewLine;
                // StrSql += "LEFT JOIN TblCiudades AS TblCiudadesVin ON TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" & vbCrLf
                // StrSql += "LEFT JOIN TblBarrios AS TblBarriosVin ON TblBarriosVin.StrIdBarrio = TblVinculados.StrBarrio" & vbCrLf
                StrSql += "LEFT JOIN TblSucursales ON TblDetalleDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
                StrSql += "LEFT JOIN TblCCosto ON TblDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDetalleDocumentos.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
                StrSql += "LEFT JOIN TblSubCCosto ON TblDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
                StrSql += "LEFT JOIN TblRetencionFte ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTerceros AS TblProveedor ON TblProductos.StrProveedor = TblProveedor.StrIdTercero" + Environment.NewLine;
                StrSql += "WHERE TblDetalleDocumentos.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                StrSql += "AND TblDetalleDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                StrSql += "AND TblDetalleDocumentos.IntDocumento  = " + PDocumento + Environment.NewLine;

                if (GbytManejaInteres == 1)
                    StrSql += "AND TblProductos.StrTipo <> '2'" + Environment.NewLine;
                if (ImprimeCantidad0 == 0)
                    StrSql += "AND TblDetalleDocumentos.IntCantidadDoc <> 0" + Environment.NewLine;

                /*if (Cl_VariablesGlobales.IntPersonalizacion == Cl_VariablesGlobales._IntPersonalizacion.PH)
					StrSql += "And TblProductos.IntIncentivo =0" + Environment.NewLine;*/
            }

            StrSql += PCondicion + Environment.NewLine;
            // StrSql += " Order By cast(TblDetalleDocumentos.StrSerie as Integer)"
            // StrSql += " Order By TblDetalleDocumentos.IntId"

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "Detalles").Tables["Detalles"];

            return dt;
        }


        #endregion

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

            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            StrSql = Cl_FuncionesFormatos.GetSqlCausacion(PTransaccion, PDocumento, PFormato);

            StrSql += PCondicion + Environment.NewLine;
            // StrSql += " Order By cast(TblDetalleDocumentos.StrSerie as Integer)"
            // StrSql += " Order By TblDetalleDocumentos.IntId"

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "Detalles").Tables["Detalles"];

            return dt;
        }
        #endregion

        #region Anexos

        /// <summary>
        /// NumRep - 0
        /// IntFormatoFactura - PFormato
        /// </summary>
        /// <param name="NumRep"></param>
        /// <param name="PFormato"></param>
        /// <param name="Transaccion"></param>
        /// <param name="PDocumento"></param>
        /// <returns></returns>
        public DataTable GetSqlAnexoDoc(TblFormatosNet datos_formato, string Transaccion, long PDocumento)
        {
            string Tercero = "0", StrLocal = "0";
            int PAnexoSoloTr, Tipo;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Tipo = (datos_formato.IntTipo.HasValue) ? datos_formato.IntTipo.Value : 0;
            PAnexoSoloTr = datos_formato.IntAnexoSoloTr;

            switch (Tipo)
            {
                case 1:
                    {
                        Tercero = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrTercero", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        StrLocal = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrLocal", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        break;
                    }
                case 2:
                    {
                        Tercero = Cl_FuncionesBD.GetDocPagosCampoString(Transaccion, PDocumento, "StrTercero", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        PAnexoSoloTr = 0;
                        break;
                    }
                case 18:
                    {
                        Tercero = Cl_FuncionesBD.GetDocPagosCampoString(Transaccion, PDocumento, "StrTercero", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        StrLocal = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrLocal", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        break;
                    }
            }

            // Formato = Cl_FuncionesBD.GetTransaccionCampoLong(Transaccion, "IntFormatoFactura")

            string StrSql = "";
            // TipoCartera = 0

            int TipoAnexo = datos_formato.IntTipoCartera;

            switch (TipoAnexo)
            {
                case 0:
                    {
                        switch (Tipo)
                        {
                            case 18:
                                {
                                    StrSql += "SELECT distinct( TblCartera.IntTransaccion)" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntCuota" + Environment.NewLine;
                                    StrSql += ",TblCartera.StrGrupo" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatFecha" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntEdadDoc" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntVrDocumento as IntValorDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoI as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIngresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntPagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoF as IntValorSaldo" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIntereses" + Environment.NewLine;

                                    StrSql += "FROM QryCartera as TblCartera" + Environment.NewLine;
                                    StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                                    // 'StrSql += "INNER JOIN TblDetallePagos on TblDetallePagos.IntEmpresa = TblCartera.IntEmpresa and TblDetallePagos.IntTransaccion = TblCartera.IntTransaccion And TblDetallePagos.IntDocumento = TblCartera.IntDocumento" & vbCrLf
                                    StrSql += "Where TblCartera.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and TblCartera.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and TblCartera.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                                    StrSql += "and TblDocumentos.StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    // StrSql += "and TblDocumentos.StrLocal='" & StrLocal & "'" & vbCrLf
                                    StrSql += "Order by TblCartera.IntDocumento";
                                    break;
                                }
                            default:
                                {
                                    StrSql += "SELECT TblCartera.IntTransaccion" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntCuota" + Environment.NewLine;
                                    StrSql += ",TblCartera.StrGrupo" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatFecha" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",TblDocumentos.StrLocal as StrLocal" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntEdadDoc" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntVrDocumento as IntValorDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoI as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIngresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntPagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoF as IntValorSaldo" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIntereses" + Environment.NewLine;
                                    StrSql += ",TblDependencias.IntIdVinculado as DependenciaCod" + Environment.NewLine;
                                    StrSql += ",TblDependencias.StrNombre as DependenciaDes" + Environment.NewLine;

                                    StrSql += "FROM QryCartera as TblCartera" + Environment.NewLine;
                                    StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                                    StrSql += "LEFT JOIN TblVinculados as TblDependencias on TblDocumentos.StrTercero = TblDependencias.StrTercero and TblDocumentos.IntVinculado = TblDependencias.IntIdVinculado" + Environment.NewLine;
                                    StrSql += "Where TblCartera.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and TblCartera.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and TblCartera.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

                                    if (PAnexoSoloTr == 1)
                                        StrSql += "and TblDocumentos.IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                                    StrSql += "and TblDocumentos.StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    StrSql += "and TblDocumentos.StrLocal='" + StrLocal + "'" + Environment.NewLine;
                                    StrSql += "Order by TblCartera.IntDocumento";
                                    break;
                                }
                        }
                        break;
                    }

                case 1:
                    {
                        switch (Tipo)
                        {
                            case 18:
                                {
                                    StrSql += "SELECT QryCarGrupo.IntTransaccion" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntDocumento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntCuota" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrGrupo" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatFecha" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrLocal as StrLocal" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntEdadDoc" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.SaldoAnt as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo as IntValorSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt1 as IntCapitalInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos1 as IntCapitalIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos1 as IntCapitalPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo1 as IntCapitalSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt2 as IntInteresesInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos2 as IntInteresesIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos2 as IntInteresesPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo2 as IntInteresesSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt3 as IntManejoInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos3 as IntManejoIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos3 as IntManejoPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo3 as IntManejoSaldo" + Environment.NewLine;

                                    StrSql += ",TblGrupos.StrDescripcion as GrupoDes" + Environment.NewLine;

                                    StrSql += "From QryCarGrupo" + Environment.NewLine;
                                    StrSql += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
                                    StrSql += "INNER JOIN TblDetallePagos on TblDetallePagos.IntEmpresa = QryCarGrupo.IntEmpresa and TblDetallePagos.IntTransaccion = QryCarGrupo.IntTransaccion And TblDetallePagos.IntDocumento = QryCarGrupo.IntDocumento" + Environment.NewLine;
                                    StrSql += "Where QryCarGrupo.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                                    StrSql += "and QryCarGrupo.StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    StrSql += "and TblDetallePagos.IntTipoRecibo='" + Transaccion + "'" + Environment.NewLine;
                                    StrSql += "and TblDetallePagos.IntRecibo=" + PDocumento + Environment.NewLine;
                                    if (PAnexoSoloTr == 1)
                                        StrSql += "and QryCarGrupo.IntTransaccion='" + Transaccion + "'" + Environment.NewLine;

                                    StrSql += "and StrLocal='" + StrLocal + "'" + Environment.NewLine;
                                    StrSql += "Order by QryCarGrupo.IntDocumento";
                                    break;
                                }
                            default:
                                {
                                    // SQL += "SELECT *" & vbCrLf
                                    StrSql += "SELECT QryCarGrupo.IntTransaccion" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntDocumento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntCuota" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrGrupo" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatFecha" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrLocal as StrLocal" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntEdadDoc" + Environment.NewLine;
                                    // SQL += ",QryCarGrupo.IntVrDocumento as IntValorDocumento" & vbCrLf
                                    StrSql += ",QryCarGrupo.SaldoAnt as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo as IntValorSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt1 as IntCapitalInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos1 as IntCapitalIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos1 as IntCapitalPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo1 as IntCapitalSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt2 as IntInteresesInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos2 as IntInteresesIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos2 as IntInteresesPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo2 as IntInteresesSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt3 as IntManejoInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos3 as IntManejoIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos3 as IntManejoPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo3 as IntManejoSaldo" + Environment.NewLine;

                                    StrSql += ",TblGrupos.StrDescripcion as GrupoDes" + Environment.NewLine;

                                    StrSql += "From QryCarGrupo" + Environment.NewLine;
                                    StrSql += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
                                    // SQL += "INNER Join TblTransacciones on  QryCarGrupo.IntEmpresa = TblTransacciones.intEmpresa and QryCarGrupo.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                                    StrSql += "Where QryCarGrupo.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                                    StrSql += "and StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    if (PAnexoSoloTr == 1)
                                        StrSql += "and IntTransaccion='" + Transaccion + "'" + Environment.NewLine;

                                    StrSql += "and StrLocal='" + StrLocal + "'" + Environment.NewLine;
                                    StrSql += "Order by IntDocumento";
                                    break;
                                }
                        }
                        break;
                    }
                case 2:
                    {
                        StrSql += "SELECT IntForPago as ForPagoCod" + Environment.NewLine;
                        StrSql += ",StrDocRef as  DocRef" + Environment.NewLine;
                        StrSql += ",IntValor as  Valor" + Environment.NewLine;
                        StrSql += ",TblFormasdepago.StrDescripcion as ForPagoDes" + Environment.NewLine;
                        StrSql += ",StrObservaciones as Observaciones" + Environment.NewLine;
                        StrSql += "From TblDocumentosPago	" + Environment.NewLine;
                        StrSql += "inner join TblFormasdepago on tbldocumentospago.intforpago = tblformasdepago.intidformapago" + Environment.NewLine;
                        // SQL += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                        // SQL += "INNER Join TblTransacciones on  QryCarGrupo.IntEmpresa = TblTransacciones.intEmpresa and QryCarGrupo.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                        StrSql += "Where IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += "and IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                        StrSql += "and IntDocumento=" + PDocumento + Environment.NewLine;
                        break;
                    }
                case 3:
                    {
                        StrSql += "SELECT TblIvas.IntIdIva as Codigo" + Environment.NewLine;
                        StrSql += ",TblIvas.Strdescripcion as Descripcion" + Environment.NewLine;
                        StrSql += ",TblIvas.IntValor  as Porcentaje" + Environment.NewLine;
                        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal) as Valor" + Environment.NewLine;
                        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) as SubTotal" + Environment.NewLine;

                        StrSql += ",Sum(TblDetalleDocumentos.IntValorIva) as Iva" + Environment.NewLine;
                        StrSql += "From TblDetalleDocumentos" + Environment.NewLine;
                        StrSql += "inner join TblProductos on TblDetalleDocumentos.StrProducto = TblProductos.Stridproducto" + Environment.NewLine;
                        StrSql += "inner join TblIvas on TblProductos.IntIva = TblIvas.intidiva" + Environment.NewLine;

                        StrSql += "Where IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += "and IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                        StrSql += "and IntDocumento=" + PDocumento + Environment.NewLine;

                        StrSql += "Group by TblIvas.IntIdIva" + Environment.NewLine;
                        StrSql += ",TblIvas.Strdescripcion" + Environment.NewLine;
                        StrSql += ",TblIvas.IntValor" + Environment.NewLine;
                        break;
                    }
                case 4:
                    {
                        // SQL += "SELECT *" & vbCrLf
                        StrSql += "SELECT TblCuotas.IntTransaccion as Transaccion" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntDocumento as Documento" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntCuota as Cuota" + Environment.NewLine;
                        StrSql += ",TblCuotas.DatVencimiento as Vencimiento" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntPorcentaje as Porcentaje" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntValor as Valor" + Environment.NewLine;
                        StrSql += ",TblDocumentos.DatFecha as Fecha" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntCuotas as Cuotas" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrIdTercero as TerceroCodigo" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
                        StrSql += ",TblTerceros.IntIdentificacion as TerceroCodAuxiliar" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrDireccion as TerceroDireccion" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrTelefono as TerceroTelefono" + Environment.NewLine;
                        StrSql += ",TblCiudades.StrIdCiudad as TerceroCiudad" + Environment.NewLine;
                        StrSql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" + Environment.NewLine;
                        StrSql += ",dbo.MontoEscrito(TblCuotas.IntValor,'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscrito" + Environment.NewLine;

                        StrSql += "FROM TblDocumentosCuotas as TblCuotas" + Environment.NewLine;
                        StrSql += "INNER JOIN TblDocumentos on TblCuotas.IntEmpresa = TblDocumentos.IntEmpresa and TblCuotas.IntTransaccion = TblDocumentos.IntTransaccion And TblCuotas.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                        StrSql += "INNER JOIN TblTerceros on TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                        StrSql += "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + Environment.NewLine;
                        StrSql += "Where TblCuotas.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += "and TblCuotas.IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                        StrSql += "and TblCuotas.IntDocumento=" + PDocumento + Environment.NewLine;
                        StrSql += "Order by TblCuotas.IntCuota";
                        break;
                    }
                case 5:
                    {
                        StrSql = "Select TblDescuentoFin.IntEmpresa as Empresa " + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntTransaccion as Transaccion " + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntDocumento as Documento" + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.DatFeclDescuentoFin as Fecha " + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntPorDescuentoFin as DescFin" + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntValDescuentoFin as ValorDescFin" + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.StrConceptoPago as Cpto" + Environment.NewLine;
                        StrSql += ",(TblDocumentos.IntNeto-TblDescuentoFin.IntValDescuentoFin) as TotalDescFin" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor1 as Valor1" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor2 as Valor2" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor3 as Valor3" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor4 as Valor4" + Environment.NewLine;
                        StrSql += " From TblDescuentoFin" + Environment.NewLine;
                        StrSql += " Inner Join TblDocumentos on TblDocumentos.IntEmpresa=TblDescuentoFin.IntEmpresa and TblDocumentos.IntTransaccion=TblDescuentoFin.IntTransaccion and TblDocumentos.IntDocumento=TblDescuentoFin.IntDocumento" + Environment.NewLine;
                        StrSql += " Where TblDescuentoFin.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += " And TblDescuentoFin.IntTransaccion  = '" + Transaccion + "'" + Environment.NewLine;
                        StrSql += " And TblDescuentoFin.IntDocumento  = " + PDocumento + Environment.NewLine;
                        StrSql += " Order By TblDescuentoFin.DatFeclDescuentoFin" + Environment.NewLine;
                        break;
                    }
                case 6:
                    {
                        //try
                        //{
                        //	// Si esta entrando desde el diseñador de Formatos, entonces mostramos los campos basicos que debe tener el formato
                        //	/*if (PDocumento == 0)
                        //		return "SELECT 'UNIDAD' AS UNIDAD, 'MES 1' AS [MES 1],'MES 2' AS [MES 2],'MES 3' AS [MES 3],'MES 4' AS [MES 4]";*/

                        //	string SQLWHERE;
                        //	int PeriodosAtras;
                        //	int AnioAtras;
                        //	string strSQLMeses = "";

                        //	short AnioDocumento;
                        //	short PeriodoDocumento;
                        //	DateTime FechaDocumento;

                        //	// Ubico el año del documento que estan consultando
                        //	AnioDocumento = Convert.ToInt16(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "IntAno", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql));
                        //	// Ubico el periodo del documento que estan consultando
                        //	PeriodoDocumento = Convert.ToInt16(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "IntPeriodo", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql));

                        //	FechaDocumento = Cl_FuncionesBD.GetDocumentoCampoFecha(Transaccion, PDocumento, "DatFecha", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

                        //	// Si el Documento consultado no tiene periodo, entonces ubico el periodo actual
                        //	if (AnioDocumento == 0)
                        //		AnioDocumento = autenticacion.App_Parametros.UsuarioAnyo;

                        //	if (PeriodoDocumento == 0)
                        //		PeriodoDocumento = autenticacion.App_Parametros.UsuarioPeriodo;

                        //	// 'Validar Periodo actual
                        //	switch (PeriodoDocumento)
                        //	{
                        //		case 1:
                        //			{
                        //				// 'Si es Enero, entonces debo restar un año y comienza desde OCTUBRE
                        //				PeriodosAtras = 10;
                        //				AnioAtras = AnioDocumento - 1;
                        //				break;
                        //			}
                        //		case 2:
                        //			{
                        //				// 'Si es Febrero, entonces debo restar un año y comienza desde NOVIEMBRE
                        //				PeriodosAtras = 11;
                        //				AnioAtras = AnioDocumento - 1;
                        //				break;
                        //			}
                        //		case 3:
                        //			{
                        //				// 'Si es MARZO, entonces debo restar un año y comienza desde DICIEMBRE
                        //				PeriodosAtras = 12;
                        //				AnioAtras = AnioDocumento - 1;
                        //				break;
                        //			}
                        //		default:
                        //			{
                        //				// 'Si es MAYOR A MARZO, entonces el año es el mismo y resto 3 meses
                        //				AnioAtras = AnioDocumento;
                        //				PeriodosAtras = PeriodoDocumento - 3;
                        //				break;
                        //			}
                        //	}

                        //	SQLWHERE = "WHERE       " + Environment.NewLine;
                        //	SQLWHERE += "((TblDocumentos.StrTercero = '" + Cl_VariablesGlobales.TerceroActual + "' ) And (TblDocumentos.IntTransaccion = '" + Transaccion + "'))" + Environment.NewLine;

                        //	SQLWHERE += "AND (((TblDocumentos.IntPeriodo >= " + PeriodosAtras + " ) And (TblDocumentos.IntAno = " + AnioAtras + ")" + Environment.NewLine;


                        //	if (AnioAtras == AnioDocumento)
                        //		SQLWHERE += "AND (TblDocumentos.IntPeriodo <= " + PeriodoDocumento + ")";

                        //	SQLWHERE += " OR (TblDocumentos.IntPeriodo <= " + PeriodoDocumento + ") And (TblDocumentos.IntAno = " + AnioDocumento + "))" + Environment.NewLine;

                        //	if (AnioAtras == AnioDocumento)
                        //		SQLWHERE += "AND (TblDocumentos.IntPeriodo >= " + PeriodosAtras + ")";

                        //	SQLWHERE += ")";


                        //	// 'Variable para la conversión de numero a meses
                        //	strSQLMeses = "When	TblDocumentos.IntPeriodo  = 1 Then 'ENERO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 2 THEN 'FEBRERO'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 3 Then 'MARZO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 4 THEN 'ABRIL'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 5 Then 'MAYO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 6 THEN 'JUNIO'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 7 Then 'JULIO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 8 THEN 'AGOSTO'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 9 Then 'SEPTIEMBRE'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 10 THEN 'OCTUBRE'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 11 Then 'NOVIEMBRE'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 12 THEN 'DICIEMBRE'" + Environment.NewLine;

                        //	// Consulta Inicial para ubicar los meses donde se encuentra información
                        //	StrSql = "DECLARE @CAMPOS As VARCHAR(250)" + Environment.NewLine;
                        //	StrSql += "DECLARE @sql nvarchar(max)" + Environment.NewLine;
                        //	StrSql += "Set @CAMPOS = STUFF(" + Environment.NewLine;
                        //	StrSql += "(" + Environment.NewLine;
                        //	StrSql += "SELECT " + Environment.NewLine;
                        //	StrSql += "    ',' + QUOTENAME(LTRIM(Periodo))" + Environment.NewLine;
                        //	StrSql += "	FROM " + Environment.NewLine;
                        //	StrSql += "(Select DISTINCT TblDocumentos.IntAno,TblDocumentos.IntPeriodo," + Environment.NewLine;
                        //	StrSql += "CASE " + Environment.NewLine;
                        //	StrSql += strSQLMeses + Environment.NewLine;
                        //	StrSql += "End As Periodo" + Environment.NewLine;
                        //	StrSql += "FROM            TblDocumentos INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblDetalleDocumentos On TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And " + Environment.NewLine;
                        //	StrSql += "TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblUnidades On TblProductos.StrUnidad = TblUnidades.StrIdUnidad						" + Environment.NewLine;
                        //	StrSql += SQLWHERE;
                        //	StrSql += "GROUP BY TblDocumentos.IntAno,TblDocumentos.IntPeriodo,TblDocumentos.IntEmpresa, TblDetalleDocumentos.StrUnidad, TblUnidades.StrDescripcion" + Environment.NewLine;
                        //	StrSql += ") As T " + Environment.NewLine;
                        //	StrSql += "ORDER BY IntAno,IntPeriodo" + Environment.NewLine;
                        //	StrSql += "For XML PATH('')" + Environment.NewLine;
                        //	StrSql += "),1 , 1, '');" + Environment.NewLine;
                        //	StrSql += "Select @CAMPOS as Columnas" + Environment.NewLine;

                        //	string Campos;
                        //	DataSet ds1 = new DataSet();
                        //	ds1 = Cl_FuncionesFormatos.GetDataSetAnexo(StrSql);
                        //	// string con los meses donde se encuentra información
                        //	Campos = ds1.Tables(0).Rows(0).Item(0).ToString;

                        //	if (string.IsNullOrEmpty(Campos))
                        //		// Aqui se debe validar si no se generan las columnas dinamicas, entonces debememos retornar un error.
                        //		return "SELECT '' AS UNIDAD, '' AS [MES 1],'' AS [MES 2],'' AS [MES 3],'' AS [MES 4]";

                        //	string TituloRegistro = "";
                        //	string Registros = "";
                        //	// Convertimos a lista los campos donde tenemos información
                        //	var ListaCampos = Campos.Split(",");
                        //	int i = 1;
                        //	// Ubicamos los Meses que deben existir en la consulta sin importar si tenemos datos en ellos
                        //	TituloRegistro = ObtenerTituloReporte(PeriodoDocumento);

                        //	var ListaReal = TituloRegistro.Split(",");
                        //	TituloRegistro = "";
                        //	// 'Recorremos la lista de meses
                        //	foreach (string item in ListaReal)
                        //	{
                        //		TituloRegistro += item.Replace("[", "'").Replace("]", "' AS [MES " + i + "],");
                        //		// 'Si en la lista de meses que debemos mostrar no existe información debemos crear el titulo en la consulta final
                        //		if (ListaCampos.Contains(item))
                        //			Registros += item.Replace("[", "CAST([").Replace("]", "] As VARCHAR(20)),");
                        //		else
                        //			Registros += "'' AS " + item + " ,";


                        //		i = i + 1;
                        //	}

                        //	// Quitamos la ultima coma(,) de la lista de campos y lista de titulos
                        //	TituloRegistro = Strings.Left(TituloRegistro, TituloRegistro.Length - 1);
                        //	Registros = Strings.Left(Registros, Registros.Length - 1);



                        //	// Generamos la consulta definitiva ya con todos los cambios
                        //	StrSql = "SELECT 'Unidad de medida' UNIDAD,  " + TituloRegistro + Environment.NewLine;
                        //	StrSql += "UNION SELECT UPPER (StrDescripcion) StrUnidad,  " + Registros + Environment.NewLine;
                        //	StrSql += "FROM" + Environment.NewLine;
                        //	StrSql += "(" + Environment.NewLine;
                        //	StrSql += "SELECT TblDocumentos.IntEmpresa AS empresa,  " + Environment.NewLine;
                        //	StrSql += "CASE " + Environment.NewLine;
                        //	StrSql += strSQLMeses + Environment.NewLine;
                        //	StrSql += "End As Periodo" + Environment.NewLine;
                        //	StrSql += ",TblUnidades.StrDescripcion, SUM(CAST(TblDetalleDocumentos.IntCantidad AS  decimal(10," + IIf(Cl_VariablesGlobales.DecimalesCantidad > 6, 6, Cl_VariablesGlobales.DecimalesCantidad) + "))) as Total" + Environment.NewLine;
                        //	StrSql += "FROM            TblDocumentos INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND " + Environment.NewLine;
                        //	StrSql += "TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblUnidades On TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad " + Environment.NewLine;
                        //	StrSql += SQLWHERE;
                        //	StrSql += "AND TblDocumentos.DatFecha <='" + FechaDocumento + "'" + Environment.NewLine;
                        //	StrSql += "GROUP BY TblDocumentos.IntAno,TblDocumentos.IntPeriodo,TblDocumentos.IntEmpresa, TblUnidades.StrDescripcion" + Environment.NewLine;
                        //	StrSql += ") As Datos" + Environment.NewLine;
                        //	StrSql += "PIVOT" + Environment.NewLine;
                        //	StrSql += "(SUM(Datos.Total) " + Environment.NewLine;
                        //	StrSql += "For Datos.Periodo IN (" + Environment.NewLine;
                        //	StrSql += Campos + Environment.NewLine;
                        //	StrSql += ")" + Environment.NewLine;
                        //	StrSql += ") As Consumo ORDER BY 2 DESC;" + Environment.NewLine;
                        //}
                        //catch (Exception ex)
                        //{
                        //	return "SELECT '' AS UNIDAD, '' AS [MES 1],'' AS [MES 2],'' AS [MES 3],'' AS [MES 4]";
                        //}

                        break;
                    }

                default:
                    {
                        //AMTR Cl_FuncionesForms.MensajeCritico("Anexo no Configurado");
                        break;
                    }
            }

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "AnexoPago").Tables["AnexoPago"];

            return dt;
        }

        #endregion

    }
}
