using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_Comprobantes : BaseObject<TblComprobantes>
	{


		#region Constructores 

		public Ctrl_Comprobantes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblComprobantes Insertar(TblComprobantes objeto)
		{
			TblComprobantes objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Convertir(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{


				if (e.InnerException.InnerException.Message.Contains("PK_TblRetRegimen"))
				{
					throw new ApplicationException("Impuesto duplicado");
				}
				else
				{
					string mensaje_adicional = string.Empty;

					if (objeto != null)
						mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdComprobante);

					ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				}
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblComprobantes Eliminar(TblComprobantes objeto)
		{
			TblComprobantes objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdComprobante);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblComprobantes> Consultar()
		{
			var datos = (from item in context.TblComprobantes
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblComprobantes Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblComprobantes
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.StrIdComprobante.Equals(codigo)
				select item).FirstOrDefault();

			if (datos.IntManConsecutivo == null)
				datos.IntManConsecutivo = 0;

			return datos;
		}


		#endregion

		#region Convertir


		public TblComprobantes Convertir(TblComprobantes objeto)
		{
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//General
				objeto.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.IntConsecutivo = 0;
				objeto.IntInicial = 0;
				objeto.IntFinal = 0;
				objeto.IntDiferencia = 0;
				objeto.IntContFecha = 0;
				objeto.IdSeguridad = Guid.NewGuid();


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}'", objeto.StrIdComprobante);

				Cl_RegistroLog.Guardar(objeto.StrIdComprobante, "Comprobantes", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}

		#endregion
	}
}
