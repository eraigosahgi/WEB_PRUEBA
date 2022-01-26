using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos.Envios;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Transportadoras : BaseObject<TblTransportadoras>
	{
		#region Constructores
		public Ctrl_Transportadoras(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		/// <summary>
		/// Inserta en base de datos las transportadoras desde mipaquete.com
		/// </summary>
		/// <returns></returns>
		public List<TblTransportadoras> InsertarMiPaquete()
		{
			List<TblTransportadoras> lista_retorno = new List<TblTransportadoras>();
			try
			{
				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				ApiKeyResponse api_key = cl_envio.GenerarApiKey(Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios"));

				List<getDeliveryCompanies> lista_transportadoras = cl_envio.getDeliveryCompanies(api_key);

				foreach (var item in lista_transportadoras)
				{
					TblTransportadoras transportadora = new TblTransportadoras();
					transportadora.IdSeguridad = Guid.NewGuid();
					transportadora.StrCodigo = item._id;
					transportadora.StrNombre = item.name;
					transportadora.StrLogo = item.image;
					transportadora = this.Add(transportadora);
					lista_retorno.Add(transportadora);
				}
			}
			catch (Exception e)
			{
				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR);
			}
			return lista_retorno;
		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Elimina las transportadoras en base de datos y las inserta desde mipaquete.com
		/// </summary>
		/// <returns></returns>
		public List<TblTransportadoras> ActualizarMiPaquete()
		{
			List<TblTransportadoras> lista_retorno = new List<TblTransportadoras>();
			try
			{
				Eliminar();
				lista_retorno = InsertarMiPaquete();
			}
			catch (Exception e)
			{
				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR);
			}

			return lista_retorno;
		}

		#endregion

		#region Eliminar

		public bool Eliminar()
		{
			try
			{
				List<TblTransportadoras> lista_transportadoras = Consultar();

				foreach (TblTransportadoras item in lista_transportadoras)
				{
					this.Delete(item);
				}
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return true;
		}

		public TblTransportadoras Eliminar(TblTransportadoras objeto)
		{
			TblTransportadoras objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		public List<TblTransportadoras> Consultar()
		{
			var datos = (from item in context.TblTransportadoras
						 select item).ToList();

			return datos;
		}

		public TblTransportadoras Consultar(Guid id_seguridad)
		{
			var datos = (from item in context.TblTransportadoras
						 where item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

	}
}
