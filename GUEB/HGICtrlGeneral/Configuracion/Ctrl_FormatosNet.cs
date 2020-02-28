using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
	public class Ctrl_FormatosNet : BaseObject<TblFormatosNet>
	{
		#region Constructores 
		public Ctrl_FormatosNet(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion


		#region Insertar
		#endregion



		#region Actualizar
		#endregion



		#region Eliminar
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
