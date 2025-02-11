using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Cargo
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Funciones { get; set; }
        public string Perfil { get; set; }
        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblCargos">objeto de base de datos</param>
		/// <returns type="Cargo">objeto de servicios</returns>
		public Cargo Convertir(TblCargos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblCargos", "Cargo"));

                Cargo retorno = new Cargo();
                retorno.Codigo = objeto_bd.StrIdCargo;
                retorno.Nombre = objeto_bd.StrNombre;
                retorno.Funciones = objeto_bd.TxtFunciones;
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
        /// <param name="objeto_ws" type="Cargo">objeto de servicios</param>
        /// <returns type="TblCargos">objeto de base de datos</returns>
        public TblCargos Convertir(Cargo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Cargo", "Cargo"));

                //objeto_ws.Validar();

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
