using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TiempoLaborado
    {
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public string CodigoEmpleado { get; set; }
        public System.DateTime FechaHoraInicial { get; set; }
        public System.DateTime FechaHoraFinal { get; set; }
        public int Id { get; set; }
        public Error Error { get; set; }
        public Empleado Empleado { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblTurnos">objeto de base de datos</param>
        /// <returns type="turno">objeto de servicios</returns>
        public TiempoLaborado Convertir(TblTiempoLaborado objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TiempoLaborado", "TblTiempoLaborado"));

                TiempoLaborado retorno = new TiempoLaborado();

                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.CodigoEmpleado = objeto_bd.StrEmpleado;
                retorno.FechaHoraInicial = objeto_bd.DatHoraI;
                retorno.FechaHoraFinal = objeto_bd.DatHoraF;
                retorno.Id = objeto_bd.IntId;

                // valida la existencia del empleado
                if (!string.IsNullOrWhiteSpace(objeto_bd.StrEmpleado))
                {
                    //if (objeto_bd.TblEmpleados != null)
                    //{
                    //    EmpleadoBD _empleado = new EmpleadoBD();
                    //    _empleado.Model_db = this.Model_db;

                    //    TblEmpleados empleado = this.Obtener<TblEmpleados>("StrIdEmpleado", objeto_bd.StrEmpleado);

                    //    if (empleado == null)
                    //        throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código del empleado", objeto_bd.StrEmpleado));

                    //    retorno.Empleado = EmpleadoBD.Convertir(empleado);
                    //}
                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "StrIdEmpleado", "string"));

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="TiempoLaborado">objeto de servicios</param>
        /// <returns type="TblTiempoLaborado">objeto de base de datos</returns>
        public TblTiempoLaborado Convertir(TiempoLaborado objeto_ws, bool _objeto_completo)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TiempoLaborado"));

                //objeto_ws.Validar();

                TblTiempoLaborado retorno = new TblTiempoLaborado();

                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.StrEmpleado = objeto_ws.CodigoEmpleado;
                retorno.DatHoraI = objeto_ws.FechaHoraInicial;
                retorno.DatHoraF = objeto_ws.FechaHoraFinal;
                retorno.IntId = objeto_ws.Id;

                // valida la existencia del empleado
                if (objeto_ws.Empleado != null && _objeto_completo)
                {
                    if (!string.IsNullOrWhiteSpace(objeto_ws.CodigoEmpleado))
                    {
                        //EmpleadoBD _empleado = new EmpleadoBD();
                        //_empleado.Model_db = this.Model_db;

                        //TblEmpleados empleado = this.Obtener<TblEmpleados>("StrIdEmpleado", objeto_ws.Empleado.Codigo);

                        //if (empleado == null)
                        //    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código del empleado", objeto_ws.Empleado.Codigo));

                        //retorno.StrEmpleado = objeto_ws.Empleado.Codigo;
                        //if (_objeto_completo == true)
                        //    retorno.TblEmpleados = empleado;
                    }
                    else
                        throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "StrIdEmpleado", "string"));
                }
                else if (objeto_ws.Empleado == null && _objeto_completo)
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Empleado", "Empleado"));

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
