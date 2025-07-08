using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_AdmonTurno : BaseObject<TblCambioTurno>
    {
        #region Constructores 

        public Ctrl_AdmonTurno(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el cambio de turno
        /// </summary>
        /// <param name="lista_cambios_turno"></param>
        /// <returns></returns>
        public List<CambioTurno> Actualizar(List<CambioTurno> lista_cambios_turno)
        {
            try
            {
                foreach (CambioTurno item in lista_cambios_turno)
                {
                    try
                    {
                        CambioTurno cambio_turno = new CambioTurno();
                        Ctrl_Turnos ctrl_Turnos = new Ctrl_Turnos(autenticacion);

                        // valida los datos del vendedor
                        cambio_turno = ctrl_Turnos.Validar(item, Crud.Actualizar);

                        // convertir el objeto a base de datos
                        TblCambioTurno tbl_cambio_turno = cambio_turno.Convertir(cambio_turno);

                        // actualiza el registro en la base de datos    
                        this.Edit(tbl_cambio_turno);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return lista_cambios_turno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina cambio de turno
        /// </summary>
        /// <param name="fecha">fecha</param>
        /// <param name="codigo_turno">codigo_turno</param>
        /// <param name="codigo_caja">codigo_caja</param>
        /// <param name="dispensador">dispensador</param>
        /// <param name="codigo_producto">cod
        /// <returns>Bool</returns>
        public bool Eliminar(DateTime fecha, int codigo_turno, string codigo_caja, string dispensador, string codigo_producto)
        {
            try
            {
                Ctrl_Turnos ctrl_Turnos = new Ctrl_Turnos(autenticacion);
                TblCambioTurno cambio_turno = ctrl_Turnos.ObtenerTurno(fecha, codigo_turno, codigo_caja, dispensador, codigo_producto);
                
                if (cambio_turno != null)
                {
                    if (cambio_turno.IntCerrado == 1)
                        throw new ApplicationException("Ya se realizó la liquidación de este turno.");
                }
                else
                    throw new ApplicationException("El turno no se encuentra registrado.");

                this.Delete(cambio_turno);

                return true;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
