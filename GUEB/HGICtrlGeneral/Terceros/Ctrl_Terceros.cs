using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGIData.ControllerSql;
using HGICtrlUtilidades;
using System.Data.SqlClient;

namespace HGICtrlGeneral.Terceros
{
	public class Ctrl_Terceros : BaseObject<TblTerceros>
	{

		#region Constructores 

		public Ctrl_Terceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTerceros> Consultar()
		{
			var datos = (from item in context.TblTerceros.AsNoTracking()									 
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Otiene todos los datos paginados
		/// </summary>
		/// <param name="desde"></param>
		/// <param name="hasta"></param>
		/// <returns></returns>
		public List<TblTerceros> ConsultarConPaginacion(int desde, int hasta)
		{
			var datos = (from item in context.TblTerceros
						 select item).OrderBy(x => x.StrIdTercero).Skip(desde).Take(hasta).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTerceros Consultar(string identificacion)
		{
			if (string.IsNullOrEmpty(identificacion))
				throw new ApplicationException("No se encontró el código.");

			Guid Id_seguridad = new Guid();
			try
			{
				Id_seguridad = new Guid(identificacion);
			}
			catch (Exception)
			{
			}

			var datos = (from item in context.TblTerceros
						 where item.StrIdTercero.Equals(identificacion) ||
							   item.IdSeguridad == Id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTerceros Insertar(TblTerceros objeto)
		{
			TblTerceros objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.StrSucursal = "0";
				objeto.StrProvTecnologico = "0";
				objeto.StrCategoriaPuntos = "0";
				objeto.StrVendedor = "0";
				objeto.IntTEstado = 1;
				objeto.IntTipoTercero = "0";
				objeto.IdSeguridad = Guid.NewGuid();

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdTercero);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTerceros Eliminar(TblTerceros objeto)
		{
			TblTerceros objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdTercero);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblTerceros Actualizar(TblTerceros objeto)
		{
			TblTerceros objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");



				objeto_retorno = Consultar(objeto.IdSeguridad.ToString());
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				//Falta poner los campos que se actualizan
				objeto_retorno.StrNombre = objeto.StrNombre;
				objeto_retorno.StrApellido1= objeto.StrApellido1;
				objeto_retorno.StrApellido2= objeto.StrApellido2;
				objeto_retorno.StrNombre1= objeto.StrNombre1;
				objeto_retorno.StrNombre2= objeto.StrNombre2;
				objeto_retorno.StrNombreComercial= objeto.StrNombreComercial;
				objeto_retorno.DatFechaIngreso= objeto.DatFechaIngreso;
				objeto_retorno.StrDireccion= objeto.StrDireccion;
				objeto_retorno.StrTelefono= objeto.StrTelefono;
				objeto_retorno.StrCelular= objeto.StrCelular;
				objeto_retorno.IntTipoPersona= objeto.IntTipoPersona;
				objeto_retorno.StrActividadEco= objeto.StrActividadEco;
				objeto_retorno.StrCiudad= objeto.StrCiudad;
				objeto_retorno.StrTipoId= objeto.StrTipoId;
				objeto_retorno.StrWeb= objeto.StrWeb;
				objeto_retorno.IntRegimen= objeto.IntRegimen;
				objeto_retorno.StrMailFE= objeto.StrMailFE;
				objeto_retorno.StrMail= objeto.StrMail;
				objeto_retorno.StrCodPostal= objeto.StrCodPostal;
				objeto_retorno.IntAutoRetenedor= objeto.IntAutoRetenedor;
				objeto_retorno.IntGranContribuyente= objeto.IntGranContribuyente;
				objeto_retorno.IntResp05= objeto.IntResp05;
				objeto_retorno.IntResp07= objeto.IntResp07;
				objeto_retorno.IntResp09= objeto.IntResp09;
				objeto_retorno.IntResp35= objeto.IntResp35;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdTercero);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



	}
}
