using HGICtrlGeneral.Contable;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Ecommerce
{
	public class Ctrl_EcommerceDoc : BaseObject<TblEcommerceDoc>
	{

		#region Constructores		
		public Ctrl_EcommerceDoc(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblEcommerceDoc> Consultar()
		{
			var datos = (from item in context.TblEcommerceDoc
						 select item).ToList();

			return datos;
		}


		public TblEcommerceDoc Consultar(Guid id_seguridad)
		{
			var datos = (from item in context.TblEcommerceDoc
						 where item.Guid==id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceDoc Insertar(TblEcommerceDoc objeto)
		{
			TblEcommerceDoc objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto.Guid = Guid.NewGuid();
				objeto.DatFecha = Cl_Fecha.GetFecha();
				objeto.IntDocumento = 0;
				objeto.IntTransaccion = "03";
				

				objeto_retorno = this.Add(objeto);
				
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

	
	}
}
