using HGICtrlGeneral.Ecommerce;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Ecommerce
{
	public class Ctrl_EcommerceComprador : BaseObject<TblEcommerceComprador>
	{
		#region Constructores 

		public Ctrl_EcommerceComprador(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Consultar
		/// <summary>
		/// Obtiene todos los datos
		/// <returns>objetos</returns>
		public List<TblEcommerceComprador> Consultar()
		{
			var datos = (from item in context.TblEcommerceComprador.AsNoTracking()
						 select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene la cuenta contable por código
		/// <returns>objeto</returns>
		public TblEcommerceComprador Consultar(Guid codigo)
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblEcommerceComprador.AsNoTracking()
						 where item.Guid == codigo
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obitne un comprador 
		/// </summary>
		/// <param name="tipo_identificacion">tipo_identificacion</param>
		/// <param name="identificacion">identificacion</param>
		/// <returns>TblEcommerceComprador</returns>
		public TblEcommerceComprador Consultar(string tipo_identificacion, string identificacion)
		{

			var datos = (from comprador in context.TblEcommerceComprador
						 where comprador.StrTipoId.Equals(tipo_identificacion)
						 && comprador.IntIdentificacion.Equals(identificacion)
						 select comprador).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// obtiene un comprador desde la tabla de documentos ecommerce
		/// </summary>
		/// <param name="id_seguridad">id de segurdiad del documento ecommerce</param>
		/// <returns>TblEcommerceComprador</returns>
		public TblEcommerceComprador ConsultarCompradorEnDocumento(Guid id_seguridad)
		{
			TblEcommerceComprador comprador = null;

			try
			{
				if (id_seguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

				TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

				if (tabla_doc == null)
					throw new ApplicationException("No se encontro documento con el id indicado");

				comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(tabla_doc.StrDataComprador);

				return comprador;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (comprador != null)
					mensaje_adicional = string.Format("Identificacion '{0}'", comprador.IntIdentificacion);
			}

			return comprador;
		} 
		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceComprador Insertar(TblEcommerceComprador objeto)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Identificacion '{0}'", objeto.IntIdentificacion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// inserta un comprador desde la tabla de documentos ecommerce
		/// </summary>
		/// <param name="id_seguridad">id de segurdiad del documento ecommerce</param>
		/// <returns></returns>
		public TblEcommerceComprador InsertarDesdeDoc(Guid id_seguridad)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (id_seguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

				TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

				if (tabla_doc == null)
					throw new ApplicationException("No se encontro documento con el id indicado");

				TblEcommerceComprador comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(tabla_doc.StrDataComprador);

				comprador.Guid = Guid.NewGuid();
				comprador.DatFecha = Cl_Fecha.GetFecha();
				objeto_retorno = this.Add(comprador);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto_retorno != null)
					mensaje_adicional = string.Format("Identificacion '{0}'", objeto_retorno.IntIdentificacion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceComprador Eliminar(TblEcommerceComprador objeto)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Id Seguridad '{0}'", objeto.Guid);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceComprador Actualizar(TblEcommerceComprador objeto)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Id Seguridad '{0}'", objeto.Guid);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


	}
}
