using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Colores : BaseObject<TblColores>
	{
		#region Contructor
		public Ctrl_Colores(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblColores> Consultar()
		{
			var datos = (from item in context.TblColores
						 select item).ToList();

			return datos;
		}

		public TblColores Consultar(string StrIdColor)
		{
			var datos = (from item in context.TblColores
						 where item.StrIdColor.Equals(StrIdColor)
						 select item).FirstOrDefault();

			return datos;
		}

		public TblColores Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblColores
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
		public TblColores Insertar(TblColores objeto)
		{
			TblColores objeto_retorno = null;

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
		public TblColores Actualizar(TblColores objeto)
		{
			TblColores objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdColor);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");


				#region Validar Edición 
				//Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
				//es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
				//if (autenticacion.App_Edicion_Codigo >= 1)
				//{				
				objeto_retorno.Color = objeto.Color;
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
		public TblColores Eliminar(TblColores objeto)
		{
			TblColores objeto_retorno = null;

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
