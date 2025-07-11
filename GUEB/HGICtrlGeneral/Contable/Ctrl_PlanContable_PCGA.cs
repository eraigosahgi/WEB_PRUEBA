using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIData.Objetos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Contable
{
    public class Ctrl_PlanContable_PCGA : BaseObject<TblPlanContablePCGA>
    {
        #region Constructores 

        public Ctrl_PlanContable_PCGA(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// Obtiene todos los datos
        /// <returns>objetos</returns>
        public List<TblPlanContablePCGA> Consultar()
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblPlanContablePCGA.AsNoTracking()
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la cuenta contable por código
        /// <returns>objeto</returns>
        public TblPlanContablePCGA Consultar(string codigo)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblPlanContablePCGA.AsNoTracking()
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.StrIdCuenta.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }
        
        /// <summary>
        /// Obtiene la cuenta contable por id de seguridad
        /// <returns>objeto</returns>
        public TblPlanContablePCGA Consultar(Guid id_seguridad)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblPlanContablePCGA.AsNoTracking()
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IdSeguridad.Equals(id_seguridad)
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPlanContablePCGA Insertar(TblPlanContablePCGA objeto)
        {
            TblPlanContablePCGA objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPlanContablePCGA Eliminar(TblPlanContablePCGA objeto)
        {
            TblPlanContablePCGA objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPlanContablePCGA Actualizar(TblPlanContablePCGA objeto)
        {
            TblPlanContablePCGA objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Edit(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #region Servicios web
        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene la Cuenta PCGA
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>CuentaPCGA</returns>
        public TblPlanContablePCGA ObtenerCuentaPCGA(string codigo, short estado)
        {
            try
            {
                TblPlanContablePCGA cuenta = (from pcga in context.TblPlanContablePCGA
                                              where (pcga.StrIdCuenta.Equals(codigo) || codigo.Equals("*"))
                                              && pcga.IntEstado == estado
                                              select pcga).FirstOrDefault();

                return cuenta;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de plan contable PCGA o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblPlanContableNIIF</returns>
        public List<TblPlanContablePCGA> ConsultarCodigo(string codigo)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo))
                    throw new ApplicationException("No se encontró el código.");

                var datos = (from item in context.TblPlanContablePCGA
                             where (item.StrIdCuenta.Equals(codigo) || codigo.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Valida que la cuenta PCGA sea de nivel detalle
        /// </summary>
        /// <param name="numero_cuenta">numero_cuenta</param>
        /// <returns>Cuenta PCGA validada</returns>
        public bool ValidarNivelDetalle(string numero_cuenta)
        {
            try
            {
                if (numero_cuenta.Equals("0") || numero_cuenta.Equals("="))
                    return true;
                else if (string.IsNullOrWhiteSpace(numero_cuenta))
                    return false;
                else if (numero_cuenta.Length == 1)
                    return false;

                var cuenta = from pcga in this.context.TblPlanContablePCGA // cambie la vista por QryPlanContableNDPCGA la tabla para poder seguir editando
                             where pcga.StrIdCuenta.Equals(numero_cuenta)
                             select pcga;

                if (cuenta.Any())
                    return false;
                else
                    return true;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        #endregion

    }
}
