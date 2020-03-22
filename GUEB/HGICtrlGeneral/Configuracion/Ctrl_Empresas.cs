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
	public class Ctrl_Empresas : BaseObject<TblEmpresas>
	{
		#region Constructores 
		public Ctrl_Empresas(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEmpresas Insertar(TblEmpresas objeto, int numero_empresa_licencia)
		{

			List<TblEmpresas> empresas = Consultar();

			int empresa_disponibles = empresas.Where(e => e.IntApl1.Equals(1)).Count();

			if ((empresa_disponibles + 1) > numero_empresa_licencia)
				throw new ApplicationException("Cantidad de Empresas no soportada por la licencia");

			TblEmpresas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.StrCargoCartera = "0";
				objeto.StrDetCarteraCtaDeterioro = "0";
				objeto.StrDetCarteraCtaGasto = "0";
				objeto.StrIvaGeneral = "0";
				objeto.StrPBalanzaComPesa = "";
				objeto.StrPBalanzaComLector = "";
				objeto.StrNombreActParametro1 = "";
				objeto.StrTitulo1 = "";
				objeto.StrBoton = string.Empty;

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdEmpresa);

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
		public TblEmpresas Actualizar(TblEmpresas objeto)
		{
			TblEmpresas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");



				objeto_retorno = Consultar(objeto.IntIdEmpresa);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");


				objeto_retorno.IntApl1 = objeto.IntApl1;
				objeto_retorno.IntApl2 = objeto.IntApl2;
				objeto_retorno.IntApl3 = objeto_retorno.IntApl3;
				objeto_retorno.IntApl4 = objeto_retorno.IntApl4;
				objeto_retorno.IntAutoRetenedor = objeto.IntAutoRetenedor;
				objeto_retorno.IntGranContribuyente = objeto.IntGranContribuyente;
				objeto_retorno.IntRegimen = objeto.IntRegimen;
				objeto_retorno.IntResp05 = objeto.IntResp05;
				objeto_retorno.IntResp07 = objeto.IntResp07;
				objeto_retorno.IntResp09 = objeto.IntResp09;
				objeto_retorno.IntResp35 = objeto.IntResp35;
				objeto_retorno.IntTipoPersona = objeto.IntTipoPersona;
				objeto_retorno.StrActividad = objeto.StrActividad;
				objeto_retorno.StrCiudad = objeto.StrCiudad;
				objeto_retorno.StrDireccion = objeto.StrDireccion;
				objeto_retorno.StrDV = objeto.StrDV;
				objeto_retorno.StrEan = objeto.StrEan;
				objeto_retorno.StrEmpresa = objeto.StrEmpresa;
				objeto_retorno.StrFax = objeto.StrFax;
				objeto_retorno.StrMail = objeto.StrMail;
				objeto_retorno.StrNit = objeto.StrNit;
				objeto_retorno.StrSerialCloudServices = objeto.StrSerialCloudServices;
				objeto_retorno.StrSerialFacturaE = objeto.StrSerialFacturaE;
				objeto_retorno.StrTelefono = objeto.StrTelefono;
				objeto_retorno.StrTipoId = objeto.StrTipoId;
				objeto_retorno.StrWeb = objeto.StrWeb;
				objeto_retorno.strResolContri = objeto.strResolContri;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdEmpresa);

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
		public TblEmpresas ActualizarLogo(int id_empresa, byte[] imagen)
		{

			var objeto_retorno = Consultar(id_empresa);

			objeto_retorno.Logo = imagen;
			this.Edit(objeto_retorno);

			return objeto_retorno;
		}


		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEmpresas Eliminar(TblEmpresas objeto)
		{
			TblEmpresas objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdEmpresa);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		#region Consultar

		/// <summary>
		/// Obtiene la lista de empresas.
		/// </summary>
		/// <returns></returns>
		public List<TblEmpresas> Consultar()
		{
			try
			{
				var datos_empresas = (from item in context.TblEmpresas
									  select item).ToList();

				return datos_empresas;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los datos de la compañía por código
		/// </summary>
		/// <param name="StrNit">identificación de la empresa</param>
		/// <returns></returns>
		public TblEmpresas Consultar(int IntIdEmpresa)
		{
			try
			{
				var datos_empresas = (from item in context.TblEmpresas
									  where item.IntIdEmpresa == IntIdEmpresa
									  select item).FirstOrDefault();

				return datos_empresas;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}
		#endregion
	}
}
