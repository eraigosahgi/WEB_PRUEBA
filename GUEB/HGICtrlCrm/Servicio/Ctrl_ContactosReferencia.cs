using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlCrm.Servicio
{
    public class Ctrl_ContactosReferencia : BaseObject<TblContactosReferencia>
    {
        #region Constructores    
        public Ctrl_ContactosReferencia(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar
        /// <summary>
		/// Obtiene lista de referencias del tercero
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns>Lista de referencias</returns>
		public LoadResult ObtenerLista(DataSourceLoadOptions loadOptions, string codigo_tercero, string codigo_referencia)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;

                List<ContactosTercero> listaContactosTercero = (from c in context.TblContactos
                            join r in context.TblContactosReferencia on c.StrTercero equals r.StrTercero
                            where c.StrTercero.Equals(codigo_tercero) && r.StrReferencia.Equals(codigo_referencia)

                            select new ContactosTercero
                            {
                                //StrIdContacto = ContactosTercero.StrIdContacto,
                                StrTercero = r.StrTercero,
                                //StrTercero = contacto.StrTercero,
                                StrApellidos = c.StrApellidos,
                                StrNombres = c.StrNombres,
                                //DatFechaNac = contactos.DatFechaNac,
                                //StrCargo = contactos.StrCargo,
                                //StrProfesion = contactos.StrProfesion,
                                //StrParentesco = contactos.StrParentesco,
                                //StrMail = contactos.StrMail,
                                //StrTelefono = contactos.StrTelefono,
                                //StrExtension = contactos.StrExtension,
                                //StrCelular = contactos.StrCelular,
                                //DatFechaAct = contactos.DatFechaAct,
                                //IntPerfil = contactos.IntPerfil,
                                //StrDireccion = contactos.StrDireccion,
                                //StrCiudad = contactos.StrCiudad,
                                tipo = "Lista de contactos",
                                IdSeguridad = c.IdSeguridad,


                            }).Distinct().ToList();
                
                // Realizar consulta
                resultado = DataSourceLoader.Load(listaContactosTercero, loadOptions);

                // Devolver resultado
                return resultado;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }
        #endregion Consultar
    }

    public class  ContactosTercero
    {   
        public string StrTercero { get; set; }
        public string StrApellidos { get; set; }
        public string StrNombres { get; set; }
        public string tipo { get; set; }
        public Guid IdSeguridad { get; set; }
    }
}
