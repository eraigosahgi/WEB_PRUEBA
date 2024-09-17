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
	public class Ctrl_PlantillasCorreo : BaseObject<TblPlantillaCorreo>
	{
		#region Constructores
		public Ctrl_PlantillasCorreo(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblPlantillaCorreo Insertar(TblPlantillaCorreo objeto)
		{
			TblPlantillaCorreo objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.IdSeguridad = Guid.NewGuid();

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}
		#endregion

		#region Actualizar
		public TblPlantillaCorreo Actualizar(TblPlantillaCorreo objeto)
		{
			TblPlantillaCorreo objeto_retorno = null;
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno.IntTipoPlantilla = objeto.IntTipoPlantilla;
				objeto_retorno.StrTitulo = objeto.StrTitulo;
				objeto_retorno.StrMensaje = objeto.StrMensaje;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}
			return objeto_retorno;
		}
		#endregion

		#region Eliminar
		public TblPlantillaCorreo Eliminar(Guid IdSeguridad)
		{
			TblPlantillaCorreo objeto_retorno = null;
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

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}
			return objeto_retorno;
		}
		#endregion

		#region Consultar
		public List<TblPlantillaCorreo> Consultar()
		{
			var datos = (from item in context.TblPlantillaCorreo
						 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}

		public List<TblPlantillaCorreo> Consultar(short tipo)
		{
			var datos = (from item in context.TblPlantillaCorreo
						 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IntTipoPlantilla == tipo
						 select item).ToList();

			return datos;
		}

		public TblPlantillaCorreo Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblPlantillaCorreo
						 where item.IdSeguridad.Equals(IdSeguridad)
						 select item).ToList();

			return datos.FirstOrDefault();
		}
		#endregion
	}
}
