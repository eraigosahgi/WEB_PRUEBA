using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Configuration;
using System.Data.Entity.Infrastructure;
using System.ComponentModel.DataAnnotations;
using HGICtrlUtilidades.Recursos;
using HGICtrlUtilidades;

namespace HGIDataMigraciones.Modelo
{
    /// <summary>
    /// Repositorio.Editar
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
    {

        /// <summary>
        /// edita un objeto
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Update)]
        public virtual T Edit(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "entity", typeof(T)));

                Type t = typeof(T);
                PropertyInfo[] keys = t.GetPropertiesInfo(this.context.FindPrimaryKey<T>());

                object[] values = keys.Select(p_ => p_.GetValue(entity, null)).ToArray();

                T attachedEntity = this.context.Set<T>().Find(values);
                if (attachedEntity != null)
                {

                    try
                    {
                        // En el insertar y editar se agrega validación para asignar Guid al campo IdSeguridad
                        if (((dynamic)entity).StrIdSeguridad == Guid.Empty)
                            ((dynamic)entity).StrIdSeguridad = Guid.NewGuid();
                    }
                    catch (Exception) { }

                    //try
                    //{   // Se agrega Fecha de actualización por defecto en todos los maestros.                      
                    //    ((dynamic)entity).FechaActualizacion = Fecha.GetFecha();
                    //}
                    //catch (Exception) { }
                    //try
                    //{   // Se agrega Usuario modificación
                    //    ((dynamic)entity).StrUsuarioModificacion = autenticacion.App_Usuario;
                    //}
                    //catch (Exception) { }
                    //try
                    //{
                    //    // Si existe algún archivo se debe guardar en fisico
                    //    if (!string.IsNullOrEmpty(((dynamic)entity).StrArchivo))
                    //    {
                    //        string valor_campo = ((dynamic)entity).StrArchivo;
                    //        if (!valor_campo.Contains("http"))
                    //        {
                    //            string RutaFisicaConfig = ConfigurationManager.AppSettings["RutaFisica"].ToString();
                    //            string nombre_tabla = t.Name;
                    //            string ruta_fisica = string.Format(@"{0}\Files\{1}\{2}\", RutaFisicaConfig, autenticacion.Empresa_Identificacion, nombre_tabla);
                    //            var ruta = string.Format(@"{0}/Files/{1}/{2}/Archivo{3}", autenticacion.App_Parametros.RutaPlataformaServicios, autenticacion.Empresa_Identificacion, nombre_tabla, ((dynamic)entity).StrIdSeguridad);
                    //            ArchivoExt archivo = ObtenerRuta(((dynamic)entity).StrArchivo);
                    //            Byte[] bytes = Convert.FromBase64String(archivo.archivo);
                    //            General_JheinyERP.General.Directorio.CrearDirectorio(ruta_fisica);
                    //            File.WriteAllBytes(string.Format(@"{0}\Archivo{1}.{2}", ruta_fisica, ((dynamic)entity).StrIdSeguridad, archivo.ext), bytes);
                    //            ((dynamic)entity).StrArchivo = string.Format("{0}.{1}", ruta, archivo.ext);
                    //        }
                    //    }
                    //}
                    //catch (Exception) { }
                    //try
                    //{
                    //    // Si existe alguna Imagen se debe guardar en fisico
                    //    if (!string.IsNullOrEmpty(((dynamic)entity).imagen))
                    //    {
                    //        string valor_campo = ((dynamic)entity).imagen;
                    //        if (!valor_campo.Contains("http"))
                    //        {
                    //            string RutaFisicaConfig = ConfigurationManager.AppSettings["RutaFisica"].ToString();
                    //            string nombre_tabla = t.Name;
                    //            string ruta_fisica = string.Format(@"{0}\Imagenes\{1}\{2}\", RutaFisicaConfig, autenticacion.Empresa_Identificacion, nombre_tabla);
                    //            var ruta = string.Format(@"{0}/Imagenes/{1}/{2}/Imagen{3}", autenticacion.App_Parametros.RutaPlataformaServicios, autenticacion.Empresa_Identificacion, nombre_tabla, ((dynamic)entity).StrIdSeguridad);
                    //            ArchivoExt archivo = ObtenerRuta(((dynamic)entity).imagen);
                    //            Byte[] bytes = Convert.FromBase64String(archivo.archivo);
                    //            General_JheinyERP.General.Directorio.CrearDirectorio(ruta_fisica);
                    //            File.WriteAllBytes(string.Format(@"{0}\Imagen{1}.{2}", ruta_fisica, ((dynamic)entity).StrIdSeguridad, archivo.ext), bytes);
                    //            ((dynamic)entity).imagen = string.Format("{0}.{1}", ruta, archivo.ext);
                    //        }
                    //        if (!string.IsNullOrEmpty(((dynamic)entity).imagen2))
                    //        {
                    //            valor_campo = ((dynamic)entity).imagen2;
                    //            if (!valor_campo.Contains("http"))
                    //            {
                    //                string RutaFisicaConfig = ConfigurationManager.AppSettings["RutaFisica"].ToString();
                    //                string nombre_tabla = t.Name;
                    //                string ruta_fisica = string.Format(@"{0}\Imagenes\{1}\{2}\", RutaFisicaConfig, autenticacion.Empresa_Identificacion, nombre_tabla);
                    //                var ruta = string.Format(@"{0}/Imagenes/{1}/{2}/Imagen{3}", autenticacion.App_Parametros.RutaPlataformaServicios, autenticacion.Empresa_Identificacion, nombre_tabla, ((dynamic)entity).StrIdSeguridad);
                    //                ArchivoExt archivo = ObtenerRuta(((dynamic)entity).imagen);
                    //                Byte[] bytes = Convert.FromBase64String(archivo.archivo);
                    //                General_JheinyERP.General.Directorio.CrearDirectorio(ruta_fisica);
                    //                File.WriteAllBytes(string.Format(@"{0}\Imagen{1}.{2}", ruta_fisica, ((dynamic)entity).StrIdSeguridad, archivo.ext), bytes);
                    //                ((dynamic)entity).imagen = string.Format("{0}.{1}", ruta, archivo.ext);
                    //            }
                    //        }
                    //    }
                    //}
                    //catch (Exception) { }                    
                    //try
                    //{
                    //    ((dynamic)entity).StrUsuarioAct = autenticacion.App_Usuario;
                    //}
                    //catch (Exception) { }

                    this.Validate(entity, Accion.actualizacion);
                    this.OnEditing(entity, attachedEntity);

                    var attachedEntry = this.context.Entry(attachedEntity);
                    attachedEntry.CurrentValues.SetValues(entity);

                    this.context.SaveChanges();
                    this.OnEdited(entity, attachedEntity);
                }
                else
                    throw new InvalidOperationException(string.Format(RecursoMensajes.EntityEditNoExistingError, t.Name));

                return entity;
            }
            catch (DbUpdateException exception)
            {

                foreach (var entry in exception.Entries)
                {
                    var errorres = String.Format("Error at: Type {0}", entry.Entity.GetType().Name);

                    if ((exception.InnerException is System.Data.Entity.Core.UpdateException) &&
                        (exception.InnerException.InnerException is System.Data.SqlClient.SqlException))
                    {
                        var updateException = (System.Data.Entity.Core.UpdateException)exception.InnerException;

                        var sqlException = (System.Data.SqlClient.SqlException)exception.InnerException.InnerException;
                        var result = new List<ValidationResult>();

                        for (int i = 0; i < sqlException.Errors.Count; i++)
                        {
                            errorres += String.Format("Error code: {0} ", sqlException.Errors[i].Number);
                            errorres += String.Format("Source: {0} ", sqlException.Errors[i].Source);
                            errorres += String.Format("Message: {0} ", sqlException.Errors[i].Message);
                            errorres += String.Format("State: {0} ", sqlException.Errors[i].State);
                            errorres += String.Format("Procedure: {0} ", sqlException.Errors[i].Procedure);

                            //retornar mensaje de error, se deben ir agregando todas las posibles causas de error, para no mostrarle al usuario el error de EF
                            if (sqlException.Errors[i].Message.Contains("duplicate"))
                            {
                                throw new Exception("Registro ya existe");
                            }
                            else
                            {
                                throw new Exception(sqlException.Errors[i].Message);
                            }
                        }
                    }
                }
            }
            return entity;
        }

        /// <summary>
        /// evento antes de editar el objeto
        /// </summary>
        public virtual void OnEditing(T entity, T attachedEntity)
        {
        }

        /// <summary>
        /// evento despues de editar el objeto
        /// </summary>
        public virtual void OnEdited(T entity, T attachedEntity)
        {
        }




    }
}
