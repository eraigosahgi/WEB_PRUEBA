using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
	public class Ctrl_FormatosNet : BaseObject<TblFormatosNet>
	{
		#region Constructores 
		public Ctrl_FormatosNet(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion


		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblFormatosNet Insertar(TblFormatosNet objeto)
		{
			TblFormatosNet objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion


		#region Actualizar

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblFormatosNet Actualizar(TblFormatosNet objeto)
		{
			TblFormatosNet objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion


		#region Eliminar

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblFormatosNet Eliminar(Guid IdSeguridad)
		{
			TblFormatosNet objeto_retorno = null;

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
		/// Obtiene la lista de formatos.
		/// </summary>
		/// <returns></returns>
		public List<TblFormatosNet> Consultar()
		{
			try
			{
				var datos = (from item in context.TblFormatosNet
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los datos del formato por código.
		/// </summary>
		/// <param name="codigo"></param>
		/// <returns></returns>
		public TblFormatosNet Consultar(int codigo)
		{
			try
			{
				if (codigo == null)
					throw new ApplicationException("No se encontró el código.");

				var datos = (from item in context.TblFormatosNet
							 where item.IntIdFormato == codigo
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene el formato de base de datos por id de seguridad.
		/// </summary>
		/// <param name="idSeguridad"></param>
		/// <returns></returns>
		public TblFormatosNet Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblFormatosNet
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		/// <summary>
		/// Obtiene los formatos por código y tipo
		/// </summary>
		/// <param name="codigo"></param>
		/// <param name="tipo"></param>
		/// <returns></returns>
		public List<TblFormatosNet> Consultar(string codigo, string tipo)
		{
			try
			{
				if (codigo == null)
					throw new ApplicationException("No se encontró el código.");

				if (string.IsNullOrWhiteSpace(tipo))
					tipo = "*";

				int codigo_formato = 0;
				int.TryParse(codigo, out codigo_formato);

				List<string> lista_tipos = Cl_Coleccion.ConvertirLista(tipo, ',');

				var datos = (from item in context.TblFormatosNet
							 where (item.IntIdFormato == codigo_formato || codigo.Equals("*"))
							  && (lista_tipos.Contains(item.IntTipo.ToString()) || tipo.Equals("*"))
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}



		#endregion
	}
}
