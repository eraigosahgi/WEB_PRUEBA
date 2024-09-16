using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Ecommerce
{
	public class Ctrl_EcommerceEntrega : BaseObject<TblEcommerceEntrega>
	{
		#region Constructores
		public Ctrl_EcommerceEntrega(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		public TblEcommerceEntrega Insertar(TblEcommerceEntrega objeto)
		{
			TblEcommerceEntrega objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.Guid = Guid.NewGuid();
				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.Guid);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}
			return objeto_retorno;
		}

		#endregion

		#region Actualizar

		public TblEcommerceEntrega Actualizar(TblEcommerceEntrega objeto, Guid IdSeguridad)
		{
			TblEcommerceEntrega objeto_retorno = null;
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.Guid);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		public TblEcommerceEntrega Eliminar(TblEcommerceEntrega objeto)
		{
			TblEcommerceEntrega objeto_retorno = null;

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

		public bool EliminarPorCompra(Guid id_asociado, short tipo_dependencia)
		{
			TblTransportadoras objeto_retorno = null;
			try
			{
				List<TblEcommerceEntrega> datos = Consultar(id_asociado, tipo_dependencia);

				foreach (var item in datos)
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

		#endregion

		#region Consultar

		public List<TblEcommerceEntrega> Consultar()
		{
			var datos = (from item in context.TblEcommerceEntrega
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene un envío por codigo de seguridad
		/// </summary>
		/// <param name="id_seguridad"></param>
		/// <returns></returns>
		public TblEcommerceEntrega Consultar(Guid id_seguridad)
		{
			var datos = (from item in context.TblEcommerceEntrega
						 where item.Guid == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		public List<TblEcommerceEntrega> ConsultarPorComprador(Guid id_comprador)
		{
			var datos = (from item in context.TblEcommerceEntrega
						 where item.IdComprador == id_comprador
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene los envíos por rango de fechas de entrega
		/// </summary>
		/// <param name="fecha_inicial"></param>
		/// <param name="fecha_final"></param>
		/// <returns></returns>
		public List<TblEcommerceEntrega> Consultar(DateTime fecha_inicial, DateTime fecha_final)
		{

			fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

			var datos = (from item in context.TblEcommerceEntrega
						 where (item.DatFechaEntrega >= fecha_inicial && item.DatFechaEntrega <= fecha_final)
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// obtiene las entregas de una compra
		/// </summary>
		/// <param name="id_asociado"></param>
		/// <param name="tipo_dependencia"></param>
		/// <returns></returns>
		public List<TblEcommerceEntrega> Consultar(Guid id_asociado, short tipo_dependencia)
		{
			var datos = (from item in context.TblEcommerceEntrega
						 where item.IdEcommerceDoc == id_asociado
						 && item.IntTipoDependencia == tipo_dependencia
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// OBtiene las entregas pendientes por programar
		/// </summary>
		/// <param name="id_asociado"></param>
		/// <param name="tipo_dependencia"></param>
		/// <returns></returns>
		public List<TblEcommerceEntrega> ConsultarPendientes(Guid id_asociado, short tipo_dependencia)
		{
			var datos = (from item in context.TblEcommerceEntrega
						 where item.IdEcommerceDoc == id_asociado
						 && item.IntTipoDependencia == tipo_dependencia
						 //&& (item.StrNumeroGuia == null || item.StrNumeroGuia == "")
						 && (item.StrGuiaTransportadora == null || item.StrGuiaTransportadora == "")
						 select item).ToList();

			return datos;
		}

		#endregion

	}
}
