using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_ProcesosAdmin : BaseObject<TblDetalleDocumentos>
	{
		#region Constructores 

		public Ctrl_ProcesosAdmin(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		public async Task ProcesosInventario(string codigo_Producto, TblDocumentos documento)
		{
			var Tarea = TareaProcesosInventario(codigo_Producto, documento);
			await Task.WhenAny(Tarea);
		}

		public async Task TareaProcesosInventario(string codigo_Producto, TblDocumentos documento)
		{

			await Task.Factory.StartNew(() =>
			{
				HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
				proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				byte origen = 0;
				if (codigo_Producto.Equals("1"))
					origen = 2;

				proceso_admin.GeneraInventarioPeriodo(documento.IntAno, documento.IntPeriodo, codigo_Producto, origen, 0, 0, documento.DatFecha, documento.IntTransaccion, documento.IntDocumento, false, 0, 0);
			});
		}

		public int ValidaCantidad(string codigo_transaccion,byte valida_maximo, byte valida_minimo, byte MintTipoTransaccion, byte MintControlExistencias, byte MBytManejaEnsamble, string PProducto, string PUnidad, string PLote, string PTalla, string PColor,string PBodega, string PCantidad, int PCantidadMinima, string PstrUbicacion, ref string Mensaje)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			int respuesta = 0;

			respuesta = proceso_admin.ValidaCantidad(codigo_transaccion, valida_maximo, valida_minimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto, PUnidad, PLote, PTalla, PColor,ref PBodega,ref PCantidad, PCantidadMinima, PstrUbicacion,ref Mensaje);


			return respuesta;

		}


	}
}
