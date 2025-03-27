using FworkHgi;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Informes
{
    public class Ctrl_Inventarios : BaseObject<TblProductos>
    {

        #region Constructores 

        public Ctrl_Inventarios(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Obtener

        public List<Sp_Inventario_Result> Consultar(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {

                DateTime fecha_actual = Cl_Fecha.GetFecha();

                var saldos = (from saldo in context.Sp_Inventario(autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString(), fecha_actual.Year, fecha_actual.Month, codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, "*", "*")
                              select saldo).ToList();


                return saldos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal ConsultarXProducto(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {

                DateTime fecha_actual = Cl_Fecha.GetFecha();

                var saldos = (from saldo in context.Sp_Inventario(autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString(), fecha_actual.Year, fecha_actual.Month, codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, "*", "*")
                              select saldo).FirstOrDefault().IntCantidadFinal.Value;


                return saldos;
            }
            catch (Exception ex)
            {
                string e = ex.Message;
                return 0;
            }
        }



        public decimal ConsultarInventario(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color, short Pxlotes)
        {
            try
            {

                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

                decimal Saldo = ctrl_erp.GetInventarioSaldo(codigo_producto, codigo_lote, codigo_talla, codigo_color, codigo_bodega, "0", Pxlotes, Pxlotes, Pxlotes, true);

                decimal respuesta = Convert.ToDecimal(Saldo);

                return respuesta;

                //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                //return Cl_FuncionesBD.GetInventarioSaldo(codigo_producto, codigo_lote, codigo_talla, codigo_color, codigo_bodega, "0", false, false, false, true, ref obj_variables_globales);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion




    }
}
