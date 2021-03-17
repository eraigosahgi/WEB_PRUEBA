using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Configuracion
{
	public class Ctrl_Conceptos : BaseObject<TblConceptosNom>
	{
		#region Constructores

		public Ctrl_Conceptos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar

		public TblConceptosNom Insertar(TblConceptosNom objeto)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Completar(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdConcepto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Actualiza un registro en base de datos
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblConceptosNom Actualizar(TblConceptosNom objeto)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdConcepto);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdConcepto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		/// <summary>
		/// Elimina un registro de TblConceptosNom
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblConceptosNom Eliminar(Guid IdSeguridad)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (IdSeguridad != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene la lista de conceptos
		/// </summary>
		/// <returns></returns>
		public List<TblConceptosNom> Consultar()
		{
			try
			{
				var datos = (from item in context.TblConceptosNom
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNom Consultar(string StrIdConcepto)
		{
			try
			{
				var datos = (from item in context.TblConceptosNom
							 where item.StrIdConcepto.Equals(StrIdConcepto)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNom Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblConceptosNom
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

		#region Completar

		private TblConceptosNom Completar(TblConceptosNom objeto)
		{
			return objeto;
		}

		#endregion

	}
}
