using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Ecommerce;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class EcommerceDocApiController : ApiController
	{

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/Insertar")]
		public HttpResponseMessage Insertar(TblEcommerceDoc EcommerceDoc)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				var resultado = _ecommerceDoc.Insertar(EcommerceDoc);



				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/ConfirmarCompra")]
		public HttpResponseMessage ConfirmarCompra(Guid id_seguridad)
		{

			try
			{

				if (id_seguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				//Prueba insertando el documento en la tabla de comprador
				Ctrl_EcommerceComprador _comprador = new Ctrl_EcommerceComprador(auth);

				//Consulto el Comprador que esta en json con el id de seguridad de la tabla EcommerceDoc
				TblEcommerceComprador comprador = _comprador.ConsultarCompradorEnDocumento(id_seguridad);

				//Si no existe en la tabla de comprador, entonces creamos el comprador

				if (comprador == null)
					throw new ApplicationException("No se encontro el comprador en ecommerce");


				//Consulto el comprador en la tabla EcommerceComprador
				comprador = _comprador.Consultar(comprador.StrTipoId, comprador.IntIdentificacion);

				//Insertamos el comprador ya que si existe en Json, pero no existe como comprador en la tabla Ecommerce Comprador
				if (comprador == null)
				{
					comprador = _comprador.InsertarDesdeDoc(id_seguridad);
				}

				if (comprador == null)
					throw new ApplicationException("No se encontro el comprador en ecommerce");

				Ctrl_Terceros _terceros = new Ctrl_Terceros(auth);

				TblTerceros tercero = new TblTerceros();

				//Consultamos los parametros de Ecommerce de la compañia
				Ctrl_Compania compania = new Ctrl_Compania(auth);
				TblParametrosCia paramtros = compania.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				bool compra_con_tercero_generico = false;
				//Validamos si el comprador esta validado como tercero
				if (comprador.BitValidadoTercero)
				{
					//Consultamos el tercero con los datos del comprador
					tercero = _terceros.Consultar(comprador.IntIdentificacion);

					if (tercero == null)
					{
						//Si no existe en la tabla de terceros, entonces consultamos el generico que esta configurado en la tabla de parametros de la compañia
						tercero = _terceros.Consultar(paramtros.StrTerceroDoc);
						compra_con_tercero_generico = true;
					}
				}
				else
				{
					//Si no esta validado como tercero, entonces consultamos el generico que esta configurado en la tabla de parametros de la compañia
					tercero = _terceros.Consultar(paramtros.StrTerceroDoc);
					compra_con_tercero_generico = true;
				}
				//Luego creamos la instancia del documento que vamos a crear
				Ctrl_Documentos _documento = new Ctrl_Documentos(auth);
				TblDocumentos documento = new TblDocumentos();

				documento.IntTransaccion = paramtros.StrTransaccionDoc;
				documento.StrTercero = paramtros.StrTerceroDoc;
				documento.DatFecha = Cl_Fecha.GetFecha();
				documento.DatFecha1 = Cl_Fecha.GetFecha();
				documento.DatFecha2 = Cl_Fecha.GetFecha();
				documento.DatFecha3 = Cl_Fecha.GetFecha();
				documento.DatFecha4 = Cl_Fecha.GetFecha();
				documento.DatFechaGra = Cl_Fecha.GetFecha();
				documento.DatFeclDescuentoFin = Cl_Fecha.GetFecha();
				documento.DatVencimiento = Cl_Fecha.GetFecha();
				documento.StrMoneda = "01";

				documento.IntTranAux = "0";

				if (compra_con_tercero_generico)
				{
					documento.StrObservaciones = string.Format(" Datos del Comprador{0} Identificación:{1} {2} Nombre:{3} ", System.Environment.NewLine, comprador.IntIdentificacion, System.Environment.NewLine, comprador.StrNombres);
				}


				documento = _documento.Insertar(documento);

				if (documento != null)
				{
					//Obtenermos la lista de detalle de documento del carro de compras que esta en json en la tabla EcommerceDoc
					List<TblDetalleDocumentos> lista_detalle_documento = _ecommerceDoc.ObtenerDocumentoEcommerceDoc(id_seguridad);

					Ctrl_DocumentosDetalle _detalleDocumento = new Ctrl_DocumentosDetalle(auth);
					foreach (TblDetalleDocumentos detalle in lista_detalle_documento)
					{
						detalle.IntEmpresa = documento.IntEmpresa;
						detalle.IntTransaccion = documento.IntTransaccion;
						detalle.IntDocumento = documento.IntDocumento;
						_detalleDocumento.Insertar(detalle);
					}

					//Proceso que hace ERP
					_documento.TotalesDocumento(ref documento);
				}







				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, documento);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}










	}
}
