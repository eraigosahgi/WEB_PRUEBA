using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Ciudad
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Zona { get; set; }
        public string Municipio { get; set; }
        public string Departamento { get; set; }
        public string Pais { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblCiudades">objeto de base de datos</param>
        /// <returns type="Ciudad">objeto de servicios</returns>
        //public Ciudad Convertir(TblCiudades objeto_bd)
        //      {
        //          try
        //          {
        //              if (objeto_bd == null)
        //                  throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblCiudades", "Ciudad"));

        //              Ciudad retorno = new Ciudad(
        //                  objeto_bd.StrIdCiudad,
        //                  objeto_bd.StrDescripcion,
        //                  objeto_bd.StrZona,
        //                  objeto_bd.StrMunicipio,
        //                  objeto_bd.StrDepartamento,
        //                  objeto_bd.StrPais);

        //              return retorno;
        //          }
        //          catch (Exception excepcion)
        //          {
        //              throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //          }
        //      }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Ciudad">objeto de servicios</param>
        /// <returns type="TblCiudades">objeto de base de datos</returns>
        public TblCiudades Convertir(Ciudad objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Ciudad", "Ciudad"));

                //objeto_ws.Validar();

                TblCiudades retorno = new TblCiudades();
                retorno.StrIdCiudad = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrZona = objeto_ws.Zona;
                retorno.StrMunicipio = objeto_ws.Municipio;
                retorno.StrDepartamento = objeto_ws.Departamento;
                retorno.StrPais = objeto_ws.Pais;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
