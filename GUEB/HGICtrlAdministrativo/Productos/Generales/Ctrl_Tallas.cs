using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Tallas : BaseObject<TblTallas>
	{
		#region Contructor
		public Ctrl_Tallas(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblTallas> Consultar()
		{
			var datos = (from item in context.TblTallas
						 select item).ToList();

			return datos;
		}

		public TblTallas Consultar(string StrIdTalla)
		{
			var datos = (from item in context.TblTallas
						 where item.StrIdTalla.Equals(StrIdTalla)
						 select item).FirstOrDefault();

			return datos;
		}

		public TblTallas Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblTallas
						 where item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTallas Insertar(TblTallas objeto)
		{
			TblTallas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				#region Validar Edición 
				//Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
				//es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
				//if (autenticacion.App_Edicion_Codigo < 1)
				//{							
				objeto.IdSeguridad = Guid.NewGuid();

				//}
				#endregion


				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				throw e;
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblTallas Actualizar(TblTallas objeto)
		{
			TblTallas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdTalla);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");


				#region Validar Edición 
				//Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
				//es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
				//if (autenticacion.App_Edicion_Codigo >= 1)
				//{				
				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.IdSeguridad = objeto.IdSeguridad;
				objeto_retorno.IntOrden = objeto.IntOrden;
				//}

				#endregion
				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				throw e;
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTallas Eliminar(TblTallas objeto)
		{
			TblTallas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				throw e;
			}

			return objeto_retorno;
		}
	}
}
