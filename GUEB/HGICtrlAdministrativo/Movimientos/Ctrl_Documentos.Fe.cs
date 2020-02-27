using HGIData.ControllerSql;
using HGIData.Modelo;
using HGInetFeAPI.ServicioNotaCredito;
using HGInetFeAPI.ServicioNotaDebito;
using HGInetFeAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGInetFeAPI.ServicioFactura;
using DocumentoDetalle = HGInetFeAPI.ServicioFactura.DocumentoDetalle;
using DocumentoRespuesta = HGInetFeAPI.ServicioFactura.DocumentoRespuesta;
using Factura = HGInetFeAPI.ServicioFactura.Factura;
using Formato = HGInetFeAPI.ServicioFactura.Formato;
using System.Configuration;
using HGICtrlAdministrativo.FacturaE;
using HGICtrlGeneral.ImpuestosUnidades;

namespace HGICtrlAdministrativo.Movimientos
{
	public partial class Ctrl_Documentos : BaseObject<TblDocumentos>
	{

		public bool Fe_Enviar(List<Guid> id_documentos, TblTransacciones transaccion)
		{
			int LotePeticion = 0;
			int CantidadEnvioDoc = 100;
			bool instanciar = true;
			var Lista_documentos = (dynamic)null;
			var respuesta_Fe = (dynamic)null;
			Ctrl_FacturaE _facturae = null;
			TblFacturaE doc_facturae = null;

			//Proceso para Obtener ruta de la plataforma segun el ambiente configurado en la transaccion
			AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(transaccion.IntEstadoFacturaE);
			string ruta_plataforma_servicios = ConfigurationManager.AppSettings["RutaPlataformaServicios"].ToString();
			Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
			string url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);

			try
			{

				if (id_documentos == null)
					throw new ApplicationException("No se encontraron datos.");

				//Obtengo el serial de FE de la empresa
				Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas empresa = _empresa.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				if (empresa == null || string.IsNullOrEmpty(empresa.StrSerialFacturaE))
					throw new ApplicationException("No se encontro Serial de FE configurado en la Empresa");

				foreach (Guid item in id_documentos)
				{
					try
					{
						//se valida si hay que resetear por que ya se sincronizo segun la CantidadEnvioDoc 
						if (instanciar == true)
						{
							//Proceso para validar que tipo de documento se va a enviar
							if (transaccion.IntTipoDocumentoElectronico < 2 || transaccion.IntTipoDocumentoElectronico > 3)
							{
								Lista_documentos = new List<HGInetFeAPI.ServicioFactura.Factura>();
								respuesta_Fe = new List<HGInetFeAPI.ServicioFactura.DocumentoRespuesta>();
							}
							else if (transaccion.IntTipoDocumentoElectronico == 3)
							{
								Lista_documentos = new List<HGInetFeAPI.ServicioNotaCredito.NotaCredito>();
								respuesta_Fe = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta>();
							}
							else if (transaccion.IntTipoDocumentoElectronico == 2)
							{
								Lista_documentos = new List<HGInetFeAPI.ServicioNotaDebito.NotaDebito>();
								respuesta_Fe = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta>();
							}
							
							//Si se requiere hacer modificaciones en las propiedades, comentar las validaciones anteriores y habilitar este codigo.
							//Lista_documentos = new List<HGInetFeAPI.ServicioFactura.Factura>();
							//respuesta_Fe = new List<DocumentoRespuesta>();

							instanciar = false;
						}

						var documento_Fe = (dynamic)null;

						documento_Fe = ConvertirFe(item, empresa, transaccion);
						Lista_documentos.Add(documento_Fe);
						LotePeticion += 1;

						if (id_documentos.Count > CantidadEnvioDoc)
						{
							if (LotePeticion == CantidadEnvioDoc)
							{
								respuesta_Fe = HGInetFeAPI.Ctl_Factura.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
								LotePeticion = Lista_documentos.count;
								instanciar = true;

								//Actualiza TblFacturaE
								_facturae = new Ctrl_FacturaE(autenticacion);
								doc_facturae = _facturae.Actualizar(respuesta_Fe, transaccion);
							}
							else if (LotePeticion == id_documentos.Count)
							{
								respuesta_Fe = HGInetFeAPI.Ctl_Factura.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
								_facturae = new Ctrl_FacturaE(autenticacion);
								doc_facturae = _facturae.Actualizar(respuesta_Fe, transaccion);
							}
						}
						else if (LotePeticion == id_documentos.Count)
						{
							respuesta_Fe = HGInetFeAPI.Ctl_Factura.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
							_facturae = new Ctrl_FacturaE(autenticacion);
							doc_facturae = _facturae.Actualizar(respuesta_Fe, transaccion);

						}

					}
					catch (Exception e)
					{

						throw;
					}
				}

				return true;



			}
			catch (Exception)
			{

				return false;
				throw;
			}
		}



		public dynamic ConvertirFe(Guid id_documento, TblEmpresas empresa, TblTransacciones transaccion)
		{


			//Obtengo el documento

			/*TblDocumentos documento = (from doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblTerceros").Include("TblFacturaE")
										.Include("TblMonedas")
									   where doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
									   && doc.IdSeguridad == item
									   select doc).FirstOrDefault();*/

			autenticacion.BD_Entidad_Relacion = true;
			TblDocumentos documento = ConsultarPorCodigo(id_documento);


			if (documento == null)
				throw new ApplicationException("No se encontraron datos.");

			if (documento.TblFacturaE.IntEstado > 100 && documento.TblFacturaE.IntProceso > 2)
				throw new ApplicationException("Documento ya sincronizado");

			//Obtengo el Obligado a Facturar
			/*TblTerceros Obligado = (from tercero in context.TblTerceros
									where tercero.StrIdTercero == empresa.StrEmpresa
									select tercero).FirstOrDefault();*/

			Ctrl_Terceros _obligado = new Ctrl_Terceros(autenticacion);
			TblTerceros Obligado = _obligado.Consultar(empresa.StrNit);

			//TblTransacciones transaccion = (from tra in context.TblTransacciones where tra.IntIdTransaccion.Equals(documento.IntTransaccion) && tra.IntEmpresa.Equals(documento.IntEmpresa) select tra).FirstOrDefault();

			//Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
			//TblTransacciones transaccion = _transaccion.Consultar(documento.IntTransaccion);

			var documento_Fe = (dynamic)null;
			documento_Fe = ConvertirFe_Encabezado(documento, transaccion, Obligado, empresa);


			return documento_Fe;
		}




		public dynamic ConvertirFe_Encabezado(TblDocumentos documento, TblTransacciones transaccion, TblTerceros Obligado, TblEmpresas empresa)
		{

			//Proceso para validar que tipo de documento se va a convertir
			var documento_obj = (dynamic)null;

			if (transaccion.IntTipoDocumentoElectronico < 2 || transaccion.IntTipoDocumentoElectronico > 3)
			{
				documento_obj = new Factura();
				documento_obj.FechaVence = documento.DatVencimiento;
				documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioFactura.Formato();
				if (transaccion.IntTipoDocumentoElectronico == 5)
					documento_obj.Trm = new HGInetFeAPI.ServicioFactura.TasaCambio();
			}
			else if (transaccion.IntTipoDocumentoElectronico == 3)
			{
				documento_obj = new NotaCredito();

				//Consultar documento Auxiliar para obtener CUFE y Fecha de generacion
				documento_obj.CufeFactura = "";
				documento_obj.FechaFactura = documento.DatVencimiento;
				documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioNotaCredito.Formato();
			}
			else if (transaccion.IntTipoDocumentoElectronico == 2)
			{
				documento_obj = new NotaDebito();

				//Consultar documento Auxiliar para obtener CUFE y Fecha de generacion
				documento_obj.CufeFactura = "";
				documento_obj.FechaFactura = documento.DatVencimiento;

				documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioNotaDebito.Formato();
			}
			

			//Factura documento_obj = new Factura();
			//documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioFactura.Formato();

			int tipo_doc = transaccion.IntTipoDocumentoElectronico;

			//Validacion si es contingencia
			if (transaccion.IntTipoDocumentoElectronico == 4)
			{
				//Permite indicar el tipo operación del documento según las opciones (0 - Factura, 1 - Contingencia, 2 - Exportación)
				tipo_doc = 1;

				documento_obj.TipoOperacion = 1;

				//Se cambia a la fecha actual cuando es contingencia por si se hizo antes,solo para el envio a la DIAN

				documento.DatVencimiento = documento.DatFecha;

			}//poner exportacion y TRM
			else if (transaccion.IntTipoDocumentoElectronico == 5)
			{
				tipo_doc = 1;

				documento_obj.TipoOperacion = 2;
				documento_obj.Trm = new HGInetFeAPI.ServicioFactura.TasaCambio();
				documento_obj.Trm.Moneda = "COP";
				//De donde se toma la Fecha de la TRM
				Ctrl_MonedasCambio _cambio = new Ctrl_MonedasCambio(autenticacion);

				documento_obj.Trm.FechaTrm = documento.DatFecha;
				//De donde se Toma el Valor del TRM
				TblCambioMonedas cambio_moneda = _cambio.Consultar(documento.StrMoneda, documento.DatFecha);
				if (cambio_moneda != null)
				{
					documento_obj.Trm.Valor = decimal.Round((decimal)cambio_moneda.IntCambio, 2, MidpointRounding.AwayFromZero);
				}
				
			}


			//Llenado del Obligado
			documento_obj.DatosObligado = ConvertirFe_terceros(Obligado, tipo_doc);

			//Llenado del Adquiriente
			Ctrl_Terceros _adquiriente = new Ctrl_Terceros(autenticacion);
			TblTerceros Adquiriente = _adquiriente.Consultar(documento.StrTercero);
			documento_obj.DatosAdquiriente = ConvertirFe_terceros(Adquiriente, tipo_doc);

			//documento_obj.DataKey = Ctl_Utilidades.Encriptar_SHA512(string.Format("{0}{1}",empresa.StrSerialFacturaE,Obligado.StrIdTercero));
			documento_obj.CodigoRegistro = documento.IdSeguridad.ToString();
			documento_obj.Documento = documento.IntDocumento;
			documento_obj.NumeroResolucion = transaccion.StrNumResolucion;
			documento_obj.Prefijo = transaccion.StrPrefijo;
			documento_obj.Cufe = string.Empty;
			documento_obj.Nota = documento.StrObservaciones;
			documento_obj.Moneda = documento.TblMonedas.StrCodigoMonedaIso;
			documento_obj.Plazo = Convert.ToInt16(documento.StrPlazo);
			documento_obj.IdentificacionProveedor = Adquiriente.StrProvTecnologico;

			//Consulta la Version que fue generado el documento
			Ctrl_Registro _registro = new Ctrl_Registro(autenticacion);
			TblRegistro registro = _registro.Consultar().FirstOrDefault();
			documento_obj.VersionAplicativo = string.Format("{0}-Version: {1}", this.autenticacion.App_Edicion_Nombre, registro.IntVersionBd);

			//Fecha del documento
			DateTime hora = documento.DatFechaGra.Value;
			DateTime fecha_doc = new DateTime(documento.DatFecha.Year, documento.DatFecha.Month, documento.DatFecha.Day, hora.Hour, hora.Minute, hora.Second);
			documento_obj.Fecha = fecha_doc;

			//Se debe agregar la Forma que el cliente indique la opcion segun listados de la DIAN
			if (documento.IntCartera == 0)
			{
				documento_obj.FormaPago = 1;
				documento_obj.TerminoPago = Convert.ToInt16(documento.StrFormaDePagoDian);

			}
			else
			{
				documento_obj.FormaPago = 2;
				documento_obj.TerminoPago = Convert.ToInt16(documento.StrFormaDePagoDian);
			}

			//Valores
			documento_obj.Valor = Decimal.Round(documento.IntValor, 2, MidpointRounding.AwayFromZero);
			documento_obj.ValorSubtotal = Decimal.Round(documento.IntSubtotal, 2, MidpointRounding.AwayFromZero);
			documento_obj.ValorIva = Decimal.Round(documento.IntIva, 2, MidpointRounding.AwayFromZero);
			documento_obj.ValorReteIva = Decimal.Round(documento.IntRetIva, 2, MidpointRounding.AwayFromZero);
			documento_obj.ValorImpuestoConsumo = Decimal.Round(documento.IntVrImpuesto1, 2, MidpointRounding.AwayFromZero);
			documento_obj.ValorReteFuente = Decimal.Round(documento.IntRetFte, 2, MidpointRounding.AwayFromZero);
			documento_obj.ValorReteIca = Decimal.Round(documento.IntRetIca, 2);
			documento_obj.Total = Decimal.Round(documento.IntTotal, 2, MidpointRounding.AwayFromZero);
			documento_obj.Neto = Decimal.Round(documento.IntNeto, 2, MidpointRounding.AwayFromZero);

			//Asignacion de Formato
			documento_obj.DocumentoFormato.Codigo = transaccion.IntFormatoFactura;


			//Determina el calculo de los impuestos
			bool excluido = false;
			if (documento_obj.DatosObligado.Responsabilidades.Contains("O-16") == true)
				excluido = true;
			bool excento = false;
			if (Adquiriente.IntRegimen.Equals(3) || (documento_obj.DatosObligado.Responsabilidades.Contains("O-19") == true))
				excento = true;

			int CalculoIva = 0;

			if (excento == true)
				CalculoIva = 1;

			if (excluido == true)
				CalculoIva = 2;

			var lista_detalle = (dynamic)null;
			lista_detalle = ConvertirFe_detalle(documento, CalculoIva, transaccion, tipo_doc, empresa);

			documento_obj.DocumentoDetalles = lista_detalle;



			return documento_obj;
		}


		public dynamic ConvertirFe_detalle(TblDocumentos documento, int CalculoIva, TblTransacciones transaccion, int tipo_doc, TblEmpresas empresa)
		{

			//Proceso para validar que tipo de documento se va a convertir
			var lista_detalle = (dynamic)null;
			var detalle_obj = (dynamic)null;

			if (tipo_doc == 1)
			{
				lista_detalle = new List<HGInetFeAPI.ServicioFactura.DocumentoDetalle>();
			}
			else if (tipo_doc == 3)
			{
				lista_detalle = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoDetalle>();
			}
			else if (tipo_doc == 2)
			{
				lista_detalle = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoDetalle>();
			}



			//List<DocumentoDetalle> lista_detalle = new List<DocumentoDetalle>();
			int id = 1;

			try
			{
				foreach (TblDetalleDocumentos item in documento.TblDetalleDocumentos)
				{
					if (tipo_doc == 1)
					{
						detalle_obj = new HGInetFeAPI.ServicioFactura.DocumentoDetalle();
					}
					else if (tipo_doc == 3)
					{
						detalle_obj = new HGInetFeAPI.ServicioNotaCredito.DocumentoDetalle();
					}
					else if (tipo_doc == 2)
					{
						detalle_obj = new HGInetFeAPI.ServicioNotaDebito.DocumentoDetalle();
					}

					//DocumentoDetalle detalle_obj = new DocumentoDetalle();


					detalle_obj.Codigo = id++;
					detalle_obj.ProductoCodigo = item.StrProducto;
					detalle_obj.ProductoNombre = item.TblProductos.StrDescripcion;
					detalle_obj.ProductoDescripcion = (!string.IsNullOrEmpty(item.StrDescripcion1)) ? item.StrDescripcion1 : "";
					detalle_obj.UnidadCodigo = item.TblProductos.TblUnidades.StrCodigoDIAN;

					detalle_obj.Cantidad = decimal.Round(item.IntCantidad, empresa.IntDecimalesCan);
					detalle_obj.ValorUnitario = decimal.Round(item.IntValorUnitario, 2, MidpointRounding.AwayFromZero);

					if (item.TblProductos.IntAIU == 4 && item.IntValorUnitario == 0)
					{
						detalle_obj.ProductoGratis = true;
						detalle_obj.ProductoGratisPrecioRef = "03";
					}

					detalle_obj.Aiu = item.TblProductos.IntAIU;


					if (transaccion.IntGratis != 0)
					{
						if (item.IntGratis == true)
						{
							detalle_obj.ProductoGratis = true;
							detalle_obj.ProductoGratisPrecioRef = "01";
						}
					}

					detalle_obj.ValorSubtotal = decimal.Round(item.IntValorTotal - item.IntValorDescuento, 2, MidpointRounding.AwayFromZero);
					detalle_obj.ImpoConsumoPorcentaje = decimal.Round((decimal)item.TblProductos.TblImpuesto1.intValor * 100, 2, MidpointRounding.AwayFromZero);
					detalle_obj.ValorImpuestoConsumo = decimal.Round(item.IntVrImpuesto1, 2, MidpointRounding.AwayFromZero);
					detalle_obj.IvaValor = decimal.Round(item.IntValorIva, 2, MidpointRounding.AwayFromZero);

					if (detalle_obj.IvaValor > 0)
					{
						detalle_obj.IvaPorcentaje = decimal.Round((decimal)item.TblProductos.TblIvas.intValor * 100, 2, MidpointRounding.AwayFromZero);
					}
					else
					{
						detalle_obj.IvaPorcentaje = decimal.Round(0, 2);
					}



					if (documento.IntRetFte > 0)
					{

						if (item.IntGratis == false)
						{
							detalle_obj.ReteFuentePorcentaje = decimal.Round((item.IntReteFte / detalle_obj.ValorSubtotal) * 100, 2, MidpointRounding.AwayFromZero);
						}
						else
						{
							detalle_obj.ReteFuentePorcentaje = decimal.Round((item.IntReteFte / item.IntVlrBaseImpto) * 100, 2, MidpointRounding.AwayFromZero);
						}

						detalle_obj.ReteFuenteValor = decimal.Round(item.IntReteFte, 2, MidpointRounding.AwayFromZero);
					}
					else
					{
						detalle_obj.ReteFuentePorcentaje = decimal.Round(0, 2);
						detalle_obj.ReteFuenteValor = decimal.Round(0, 2);
					}

					detalle_obj.DescuentoPorcentaje = decimal.Round(item.IntPorDescuento * 100, 6);
					detalle_obj.DescuentoValor = decimal.Round(item.IntValorDescuento, 2, MidpointRounding.AwayFromZero);
					detalle_obj.ProductoCodigoEAN = (!string.IsNullOrEmpty(item.TblProductos.Strauxiliar)) ? item.TblProductos.Strauxiliar : string.Empty;
					detalle_obj.CalculaIVA = CalculoIva;

					//Falta agregar -'se valida si la transaccion tiene marcado que maneja mandatario
					//Falta agregar campos adicionales happgi no tiene esto


					lista_detalle.Add(detalle_obj);


				}
			}
			catch (Exception)
			{

				throw;
			}

			//Falta agregar -'Se hace validacion si se maneja el Val1 para el calculo de AIU




			return lista_detalle;

		}


		public dynamic ConvertirFe_terceros(TblTerceros tercero_bd, int tipo_doc)
		{

			//Proceso para validar que tipo de documento se va a convertir
			var Tercero_obj = (dynamic)null;

			if (tipo_doc == 1)
			{
				Tercero_obj = new HGInetFeAPI.ServicioFactura.Tercero();
			}
			else if (tipo_doc == 3)
			{
				Tercero_obj = new HGInetFeAPI.ServicioNotaCredito.Tercero();
			}
			else if (tipo_doc == 2)
			{
				Tercero_obj = new HGInetFeAPI.ServicioNotaDebito.Tercero();
			}
			

			//HGInetFeAPI.ServicioFactura.Tercero Tercero_obj = new HGInetFeAPI.ServicioFactura.Tercero();

			try
			{
				//Validaciones
				if (tercero_bd.StrTipoId.Equals("CC") || tercero_bd.StrTipoId.Equals("NI"))
				{

					//valida que la identificacion no contenga caracteres especiales
					if (Cl_Texto.ValidarExpresion(Cl_Texto.TipoExpresion.Alfanumerico, tercero_bd.StrIdTercero) == false)
						throw new ApplicationException(string.Format("La identificación {0} no esta bien formado", tercero_bd.StrIdTercero));

					//valida que no contenga 0 al inicio
					if (Cl_Texto.ValidarExpresion(Cl_Texto.TipoExpresion.NumeroNotStartZero, tercero_bd.StrIdTercero) == false)
						throw new ApplicationException(string.Format("La identificación {0} no esta bien formado", tercero_bd.StrIdTercero));

					if (Cl_Texto.ValidarExpresion(Cl_Texto.TipoExpresion.Numero, tercero_bd.StrIdTercero) == false)
						throw new ApplicationException(string.Format("La identificación {0} no esta bien formado", tercero_bd.StrIdTercero));

				}

				Tercero_obj.Identificacion = tercero_bd.StrIdTercero;
				Tercero_obj.IdentificacionDv =(int)tercero_bd.IntDv;

				//Obtengo la identificacion completa para obtener el codigo
				string tipo_identificacion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetValueFromAmbiente<TipoIdentificacion>(tercero_bd.StrTipoId));
				Tercero_obj.TipoIdentificacion = (int)Cl_Enumeracion.GetValueFromDescription<TipoIdentificacion>(tipo_identificacion);

				//Tipo de persona en el ERP 1=Natural 2=Jurido
				//Tipo de persona en Fecturación E - 1=Jurido 2=Natura
				if (tercero_bd.IntTipoPersona == 1)
				{
					Tercero_obj.TipoPersona = 2;
				}
				else
				{
					Tercero_obj.TipoPersona = 1;
				}

				//Regimen de IVA para V1: 0 - Simplificado, 2 - Comun
				//Propiedad Regimen en V2 no se usa en el XML

				if (tercero_bd.IntRegimen == 2 || tercero_bd.IntRegimen == 4)
				{
					Tercero_obj.CodigoTributo = "01";
				}
				else if (tercero_bd.IntRegimen == 7)//51 - Agente retención impoconsumo de bienes inmuebles equivale en tributo a Impuesto Nacional al Consumo en V2
				{
					Tercero_obj.CodigoTributo = "04";
				}
				else
				{
					Tercero_obj.CodigoTributo = "01";
				}

				//Responsabilidades
				List<string> ListaResponsabilidades = new List<string>();

				if (tercero_bd.IntGranContribuyente == 1)
					ListaResponsabilidades.Add("O-13");

				if (tercero_bd.IntAutoRetenedor == 1)
					ListaResponsabilidades.Add("O-15");

				if (tercero_bd.IntRegimen == 2)
					ListaResponsabilidades.Add("O-48");

				if (tercero_bd.IntRegimen == 5)
					ListaResponsabilidades.Add("O-47");

				//****************Validar si no tiene ninguna Responsabilidad

				Tercero_obj.Responsabilidades = ListaResponsabilidades;


				//Ciudad
				if (tercero_bd.TblCiudades.StrCodigoPaisIso.Equals("CO"))
				{
					Tercero_obj.CodigoDepartamento = tercero_bd.TblCiudades.StrDepartamento;
					Tercero_obj.Departamento = tercero_bd.TblCiudades.StrDepartamento;//Cl_FuncionesBD.GetCampoTablaString("Tbldepartamento", "strDescripcion", " where stridCodigo = " & CiudadG.StrDepartamento)
					Tercero_obj.CodigoCiudad = tercero_bd.TblCiudades.StrDivipola;
					Tercero_obj.Ciudad = tercero_bd.TblCiudades.StrDescripcion;
				}
				else
				{
					Tercero_obj.CodigoDepartamento = string.Empty;
					Tercero_obj.Departamento = string.Empty;
					Tercero_obj.CodigoCiudad = string.Empty;
					Tercero_obj.Ciudad = string.Empty;
				}

				Tercero_obj.NombreComercial = tercero_bd.StrNombreComercial;
				Tercero_obj.CodigoPostal = tercero_bd.StrCodPostal;
				Tercero_obj.Direccion = tercero_bd.StrDireccion;
				Tercero_obj.Telefono = tercero_bd.StrTelefono;
				Tercero_obj.Email = tercero_bd.StrMailFE;
				Tercero_obj.PaginaWeb = tercero_bd.StrWeb;
				Tercero_obj.CodigoPais = tercero_bd.TblCiudades.StrCodigoPaisIso;
				Tercero_obj.RazonSocial = tercero_bd.StrNombre;
				Tercero_obj.PrimerApellido = tercero_bd.StrApellido1;
				Tercero_obj.SegundoApellido = tercero_bd.StrApellido2;
				Tercero_obj.PrimerNombre = tercero_bd.StrNombre1;
				Tercero_obj.SegundoNombre = tercero_bd.StrNombre2;


				if (!tercero_bd.StrActividadEco.Equals("0") && !tercero_bd.StrActividadEco.Equals("01"))
				{
					Tercero_obj.ActividadEconomica = tercero_bd.StrActividadEco;
				}

			}
			catch (Exception e)
			{
				string mensaje_error = string.Format("Información del tercero {0} presenta inconsistencia. {1}",tercero_bd.StrIdTercero, e.Message);


				if (e.InnerException == null)
				{
					mensaje_error = string.Format("{0}. {1}", mensaje_error, e.InnerException.Message);
				}

				throw new ApplicationException(mensaje_error, e.InnerException);
			}

			return Tercero_obj;
		}


	}
}
