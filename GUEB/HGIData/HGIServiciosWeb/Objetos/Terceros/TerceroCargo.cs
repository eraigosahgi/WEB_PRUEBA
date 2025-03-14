using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class TerceroCargo
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Funciones { get; set; }
        public string Perfil { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="tercero_cargo">objeto de base de datos</param>
        /// <returns></returns>
        public TerceroCargo Convertir(TblCargos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TerceroCargo", "TblCargos"));

                TerceroCargo retorno = new TerceroCargo();
                retorno.Codigo = objeto_bd.StrIdCargo;
                retorno.Funciones = objeto_bd.TxtFunciones;
                retorno.Nombre = objeto_bd.StrNombre;
                retorno.Perfil = objeto_bd.TxtPerfil;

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
        /// <param name="TerceroCargo">objeto de base de datos</param>
        /// <returns></returns>
        public TblCargos Convertir(TerceroCargo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TerceroCargo"));

                TblCargos retorno = new TblCargos();
                retorno.StrIdCargo = objeto_ws.Codigo;
                retorno.StrNombre = objeto_ws.Nombre;
                retorno.TxtFunciones = objeto_ws.Funciones;
                retorno.TxtPerfil = objeto_ws.Perfil;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
