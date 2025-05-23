using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using HGIData.HGIServiciosWeb;

namespace HGICtrlGeneral.Localizacion
{
    public class Ctrl_Ciudades : BaseObject<TblCiudades>
    {
        #region Constructores 

        public Ctrl_Ciudades(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCiudades Insertar(TblCiudades objeto)
        {
            TblCiudades objeto_retorno = null;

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
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCiudades Actualizar(TblCiudades objeto)
        {
            TblCiudades objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");



                objeto_retorno = Consultar(objeto.StrIdCiudad);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.StrIdCiudad = objeto.StrIdCiudad;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrZona = objeto.StrZona;
                objeto_retorno.StrDivipola = objeto.StrDivipola;
                objeto_retorno.StrMunicipio = objeto.StrMunicipio;
                objeto_retorno.StrDepartamento = objeto.StrDepartamento;
                objeto_retorno.StrPais = objeto.StrPais;
                objeto_retorno.StrCodigoPaisIso = objeto.StrCodigoPaisIso;

                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCiudades Eliminar(TblCiudades objeto)
        {
            TblCiudades objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene la lista de Ciudades.
        /// </summary>
        /// <returns></returns>
        public List<TblCiudades> Consultar()
        {
            try
            {
                var datos = (from item in context.TblCiudades
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de ciudades o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblCiudades</returns>

        public List<TblCiudades> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCiudades
                         where (item.StrIdCiudad.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de las Ciudades.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblCiudades, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene los datos de la ciudad por código
        /// </summary>
        /// <param name="StrNit">identificación de la Ciudad</param>
        /// <returns></returns>
        public TblCiudades Consultar(string StrIdCiudad)
        {
            try
            {
                var datos = (from item in context.TblCiudades
                             where item.StrIdCiudad.Equals(StrIdCiudad)
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }




        /// <summary>
        /// Obtiene los datos de la ciudad por departamento
        /// </summary>
        /// <param name="departamento">departamento</param>
        /// <returns></returns>
        public List<TblCiudades> ConsultarPorDepartamento(string departamento)
        {
            try
            {
                var datos = (from item in context.TblCiudades
                             where item.StrDepartamento.Equals(departamento)
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion


        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el objeto de base de datos convertido a objeto de servicios de ciudades
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns>Objeto de base de datos convertido a objeto de servicios de ciudades</returns>
        public Ciudad ConsultarObjeto(string codigo)
        {
            try
            {
                Ciudad ciudad = new Ciudad();

                if (!string.IsNullOrWhiteSpace(codigo))
                    ciudad = ciudad.Convertir(Consultar(codigo));

                return ciudad;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
