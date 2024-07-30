using HgiCrmPuntos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.ComponentModel;
using HgiCrmPuntos.Enumerables;
using LibreriaGlobalHGInet.Properties;

namespace HgiCrmPuntos.PuntosColombia
{
    public class Ctrl_PuntosColombia
    {
        public string pcGrantType = "client_credentials";
        public Int32 TimeoutPeticion = 10000;
        #region Generar Token de Autenticación		
        /// <summary>
        /// Obtener Token 
        /// </summary>
        /// <param name="pcUrl"></param>
        /// <param name="pcClientId"></param>
        /// <param name="pcClientSecret"></param>		
        /// <param name="ptTkOut"></param>
        /// <param name="ptTkErr"></param>
        /// <returns></returns>
        public bool GenerarToken(string pcUrl, string pcClientId, string pcClientSecret, out TokenOut ptTkOut, out TokenErr ptTkErr)
        {

            bool vbRetorno = false;
            ptTkOut = new TokenOut();
            ptTkErr = new TokenErr();
            try
            {
                string vcData = $"client_id={pcClientId}&client_secret={pcClientSecret}&grant_type={pcGrantType}";
                byte[] vtDataStream = Encoding.UTF8.GetBytes(vcData);

                HttpWebRequest vtRequest = (HttpWebRequest)WebRequest.Create(pcUrl);

                vtRequest.Method = "POST";
                vtRequest.Accept = "application/json; charset=utf-8";
                vtRequest.Timeout = TimeoutPeticion;
                vtRequest.ContentType = "application/x-www-form-urlencoded";
                vtRequest.ContentLength = vtDataStream.Length;

                Stream newStream = vtRequest.GetRequestStream();

                // Enviamos los datos
                newStream.Write(vtDataStream, 0, vtDataStream.Length);
                newStream.Close();

                HttpWebResponse vtHttpResponse = (HttpWebResponse)vtRequest.GetResponse();

                if (vtHttpResponse.StatusCode == HttpStatusCode.OK)
                {

                    using (StreamReader vtStreamReader = new StreamReader(vtHttpResponse.GetResponseStream()))
                    {
                        string vcResult = null;
                        vcResult = vtStreamReader.ReadToEnd();

                        DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(TokenOut));
                        MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                        ptTkOut = (TokenOut)vtDeserializador.ReadObject(vtMemoryStream);

                        if (ptTkOut != null && !String.IsNullOrWhiteSpace(ptTkOut.access_token))
                        {
                            vbRetorno = true;
                        }
                        else  //si no deserializo puede que el json sea de error.
                        {
                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));
                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(TokenErr));
                            ptTkErr = (TokenErr)vtDeserializadorError.ReadObject(vtMemoryStream);
                            vtMemoryStream.Close();
                        }
                        vtMemoryStream.Close();
                    }

                }
                vtHttpResponse.Close();

            }
            catch (WebException ex)
            {

                Exception vtEx = (Exception)ex;

                //MessageBox.Show($"GetToken ex {vtEx.Message}");

                try
                {

                    if (ex != null && ex.Response != null)
                    {
                        using (var vtStreamReader = new StreamReader(ex.Response.GetResponseStream()))
                        {
                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();

                            MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(TokenErr));
                            ptTkErr = (TokenErr)vtDeserializadorError.ReadObject(vtMemoryStream);
                            vtMemoryStream.Close();
                        }
                        
                    }
                    else
                    {
                        ptTkErr.error = ex.Message;
                        ptTkErr.error_description = ex.Message;
                        vbRetorno = false;
                    }

                }
                catch (Exception ex2)
                {
                    vbRetorno = false;
                    throw (ex2);
                }
            }
            catch (Exception ex)
            {
                vbRetorno= false;
                throw (ex);
            }
            return vbRetorno;
        }
        #endregion

        #region Identificación (beginidentityvalidation)
        /// <summary>
        /// Envia codigo de redención al cliente, retorna verdadero
        /// </summary>        
        /// <param name="Datos">Objeto Beginidentityvalidation para el envio del codigo al cliente</param>
        /// <param name="url">url base de puntos colombia</param>
        /// <param name="tipoNotificacion">Tipo de Notificación, sms o email</param>
        /// <param name="rutaCertificado">Ruta del certificado de x509</param>
        /// <param name="ClaveCertificado">Clave del certificado x509</param>
        /// <param name="TokenGlobal">Token de autenticación</param>
        /// <param name="PCError">Objeto tipo error</param>
        /// <returns></returns>
        public bool EnviarCodigo(Beginidentityvalidation Datos, string url, string tipoNotificacion, string rutaCertificado, string ClaveCertificado, string TokenGlobal, out PCErrorEnviaCodigo PCError)
        {
            PCError = new PCErrorEnviaCodigo();

            try
            {
                url = string.Format("{0}/pos-management/v1/accounts/me/beginidentityvalidation", url);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

                HttpWebRequest vtRequest = (HttpWebRequest)WebRequest.Create(url);

                X509Certificate2 vtCertClave = new X509Certificate2(rutaCertificado, ClaveCertificado);
                vtRequest.ClientCertificates.Add(vtCertClave);

                vtRequest.Method = "POST";
                vtRequest.Accept = "application/json; charset=utf-8";
                //vtRequest.Accept = "gzip";
                vtRequest.Timeout = TimeoutPeticion;
                vtRequest.Headers.Add("Authorization", "Bearer " + TokenGlobal);
                vtRequest.Headers.Add("ca-channel", "L");



                var postData = JsonConvert.SerializeObject(Datos);
                var data = Encoding.ASCII.GetBytes(postData);

                using (var stream = vtRequest.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                HttpWebResponse vtHttpResponse = (HttpWebResponse)vtRequest.GetResponse();
                vtHttpResponse.Close();

                if (vtHttpResponse.StatusCode == HttpStatusCode.OK)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                
            }

            catch (WebException ex)
            {
                Exception vtEx = (Exception)ex;
                try
                {

                    if (ex != null && ex.Response != null)
                    {
                        HttpWebResponse responseExc = (HttpWebResponse)ex.Response;
                        

                        using (var vtStreamReader = new StreamReader(ex.Response.GetResponseStream()))
                        {
                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();

                            if (string.IsNullOrEmpty(vcResult))
                            {
                                PCError.resultMsg = ex.Message;
                                PCError.resultCode = ex.Message;
                            }
                            else
                            {

                                MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                                vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                                DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCErrorEnviaCodigo));
                                PCError = (PCErrorEnviaCodigo)vtDeserializadorError.ReadObject(vtMemoryStream);
                                vtMemoryStream.Close();
                            }
                            vtStreamReader.Close();
                        }                        
                        responseExc.Close();
                    }
                    else
                    {
                        PCError.resultCode = ex.Message;
                        PCError.resultMsg = ex.Message;
                        return false;
                    }

                }
                catch (Exception ex2)
                {
                    return false;
                    throw (ex2);
                }

            }
            catch (Exception ex)
            {
                return false;
                throw (ex);                
            }
            return true;
        }
        #endregion

        #region Obtener Balance
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="url">Url Puntos Colombia</param>
        /// <param name="clientid">ClientID de Puntos Colombia</param>
        /// <param name="clientsecret">ClientSecret de Puntos Colombia</param>
        /// <param name="rutaCertificado"> Ruta Fisica del certificado de Puntos Colombia</param>
        /// <param name="ClaveCertificado">Clave del Certificado de Puntos Colombia</param>
        /// <returns></returns>
        public bool ObtenerBalance(string tercero, string tipoDocumento, string PartnerCode, string url, string clientid, string clientsecret, string rutaCertificado, string ClaveCertificado, out string TokenGlobal, out AccountBalanceOut Balance, out PCError BalanceErrorOut)
        {

            Balance = new AccountBalanceOut();
            TokenOut TokenOut;
            TokenErr TokenErrorOut;

            AccountBalanceOut BalanceOut;
            BalanceErrorOut = new PCError();

            bool Token = GenerarToken(string.Format("{0}/auth/oauth/v2/token", url), clientid, clientsecret, out TokenOut, out TokenErrorOut);
            TokenGlobal = TokenOut.access_token;
            if (!Token)
            {
                BalanceErrorOut.errorCode = TokenErrorOut.error;
                BalanceErrorOut.errorMsg = TokenErrorOut.error_description;
                TokenOut = null;
                return false;
            }            
            //Si genero token con exito, entonces, busca el balance
            if (Token)
            {
                bool vbObtuvoEstadoCuenta = ObtenerDetalleBalance(url, ref TokenOut, tercero, tipoDocumento, PartnerCode, rutaCertificado, ClaveCertificado, out BalanceOut, out BalanceErrorOut);

                if (vbObtuvoEstadoCuenta)
                {
                    Balance = BalanceOut;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                BalanceErrorOut.errorCode = "Verifique la conexión a internet y los parametros de configuración de Puntos Colombia";
                BalanceErrorOut.errorMsg = "Verifique la conexión a internet y los parametros de configuración de Puntos Colombia";
                return false;
            }

        }
        #endregion

        #region Detalle del Balance 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url">Url base de Puntos Colombia</param>
        /// <param name="token">Objeto de tipo token </param>
        /// <param name="tercero">tercero</param>
        /// <param name="tipodoc"> tipo documento, Cedula de Ciudadania, Extrangeria, etc</param>
        /// <param name="pcPartnerCode">Codigo empresa</param>
        /// <param name="rutaCertificado">Ruta fisica del certificado de Puntos Colombia</param>
        /// <param name="ClaveCertificado">Clave del certificado</param>
        /// <param name="ptAccOut">Objeto de Salida del Balance</param>
        /// <param name="ptAccErr">Objeto tipo error(En caso de que se genere un error)</param>
        /// <returns></returns>
        public bool ObtenerDetalleBalance(string url, ref TokenOut token, string tercero, string tipodoc, string pcPartnerCode, string rutaCertificado, string ClaveCertificado, out AccountBalanceOut ptAccOut, out PCError ptAccErr)
        {

            bool vbRetorno = false;
            string vcUrl = $"{url}/pos-management/v1/accounts/{tercero}/balance?DocumentType={tipodoc}&partnerCode={pcPartnerCode}";

            ptAccOut = new AccountBalanceOut();
            ptAccErr = new PCError();

            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

                HttpWebRequest vtRequest = (HttpWebRequest)WebRequest.Create(vcUrl);
                try
                {
                    X509Certificate2 vtCertClave = new X509Certificate2(rutaCertificado, ClaveCertificado);
                    vtRequest.ClientCertificates.Add(vtCertClave);
                }
                catch (Exception)
                {
                    throw new ApplicationException("Verifique ruta del certificado de Puntos Colombia");
                }

                vtRequest.Method = "GET";
                vtRequest.Accept = "application/json; charset=utf-8";
                vtRequest.Timeout = TimeoutPeticion;
                vtRequest.Headers.Add("Authorization", "Bearer " + token.access_token);
                vtRequest.Headers.Add("ca-channel", "L");
                
                var vtHttpResponse = (HttpWebResponse)vtRequest.GetResponse();
                

                if (vtHttpResponse.StatusCode == HttpStatusCode.OK)
                {

                    using (var vtStreamReader = new StreamReader(vtHttpResponse.GetResponseStream()))
                    {
                        string vcResult = null;
                        vcResult = vtStreamReader.ReadToEnd();

                        MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                        DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(AccountBalanceOut));
                        ptAccOut = (AccountBalanceOut)vtDeserializador.ReadObject(vtMemoryStream);

                        if (ptAccOut != null && ptAccOut.documentNo != null)
                        {
                            vbRetorno = true;

                        }
                        else  //si no deserializo puede que el json sea de error.
                        {
                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCError));
                            ptAccErr = (PCError)vtDeserializadorError.ReadObject(vtMemoryStream);
                            vtMemoryStream.Close();
                        }
                        vtMemoryStream.Close();
                    }
                }
                
                vtHttpResponse.Close();
            }
            catch (WebException ex)
            {
                Exception vtEx = (Exception)ex;

                //MessageBox.Show($"GetBalance ex {vtEx.Message}");

                try
                {

                    if (ex != null && ex.Response != null)
                    {

                        using (var vtStreamReader = new StreamReader(ex.Response.GetResponseStream()))
                        {
                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();

                            if (string.IsNullOrEmpty(vcResult))
                            {
                                ptAccErr.errorMsg = "";
                                ptAccErr.errorCode = ex.Message;
                            }
                            else
                            {

                                MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                                vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));
                                DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCError));
                                ptAccErr = (PCError)vtDeserializadorError.ReadObject(vtMemoryStream);
                                //Se hace nueva validación ya que la respuesta la hace con un objeto distinto.
                                //Por lo que se debe serializar en el otro objeto y luego pasarlo al original
                                if (string.IsNullOrEmpty(ptAccErr.errorMsg))
                                {

                                    vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));
                                    vtDeserializadorError = new DataContractJsonSerializer(typeof(PCErrorResult));
                                    PCErrorResult ptAccErr2 = (PCErrorResult)vtDeserializadorError.ReadObject(vtMemoryStream);

                                    ptAccErr.errorCode = ptAccErr2.resultCode;
                                    ptAccErr.errorMsg = ptAccErr2.resultMsg;
                                }

                                vtStreamReader.Close();
                                vtMemoryStream.Close();
                                vbRetorno = false;


                            }
                            vtStreamReader.Close();
                        }
                    }
                    else
                    {
                        ptAccErr.errorCode = ex.Message;
                        ptAccErr.errorMsg = ex.Message;
                        vbRetorno = false;
                    }


                }
                catch (Exception ex2)
                {
                    vbRetorno = false;
                    throw (ex2);
                }

            }
            catch (Exception ex)
            {
                ptAccErr.errorMsg = ex.Message;
                ptAccErr.errorCode = ex.Message;
                vbRetorno = false;
            }

            return vbRetorno;
        }

        #endregion

        #region Redimir
        /// <summary>
        /// Ejecuta el proceso de redención en Puntos Colombia
        /// </summary>
        /// <param name="Datos">Objeto de redención de puntos colombia</param>
        /// <param name="url">Url base de puntos colombia</param>
        /// <param name="rutaCertificado">Ruta del certificado x509 de puntos colombia</param>
        /// <param name="ClaveCertificado">Clave del certificado x509 de puntos colombia</param>
        /// <param name="TokenGlobal">Token de autenticación</param>
        /// <param name="PCError">Objeto error</param>
        /// <param name="PCredencion">Objeto de respuesta</param>
        /// <returns></returns>
        public bool Redimir(Processredemptionwithcode Datos, string url, string rutaCertificado, string ClaveCertificado, string TokenGlobal, out PCErrorResult PCError, out Outprocessredemptionwithcode PCredencion)
        {
            PCredencion = new Outprocessredemptionwithcode();
            PCError = new PCErrorResult();
            try
            {

                url = string.Format("{0}/pos-management/v1/transactions/processredemptionwithcode", url);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

                HttpWebRequest vtRequest = (HttpWebRequest)WebRequest.Create(url);

                try
                {
                    X509Certificate2 vtCertClave = new X509Certificate2(rutaCertificado, ClaveCertificado);
                    vtRequest.ClientCertificates.Add(vtCertClave);
                }
                catch (Exception)
                {
                    throw new ApplicationException("Verifique ruta del certificado de Puntos Colombia");
                }


                vtRequest.Method = "POST";
                vtRequest.ContentType = "application/json";
                vtRequest.Timeout = TimeoutPeticion;
                vtRequest.Headers.Add("Authorization", "Bearer " + TokenGlobal);
                vtRequest.Headers.Add("ca-channel", "L");

                var postData = JsonConvert.SerializeObject(Datos);
                var data = Encoding.ASCII.GetBytes(postData);

                using (var stream = vtRequest.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                HttpWebResponse vtHttpResponse = (HttpWebResponse)vtRequest.GetResponse();

                if (vtHttpResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (var vtStreamReader = new StreamReader(vtHttpResponse.GetResponseStream()))
                    {
                        string vcResult = null;
                        vcResult = vtStreamReader.ReadToEnd();

                        MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                        DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(Outprocessredemptionwithcode));
                        PCredencion = (Outprocessredemptionwithcode)vtDeserializador.ReadObject(vtMemoryStream);

                        if (PCredencion != null && PCredencion.mainPointsBurned > 0)
                        {
                            vtMemoryStream.Close();
                            vtHttpResponse.Close();
                            return true;

                        }
                        else  //si no deserializo puede que el json sea de error.
                        {
                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCErrorResult));
                            PCError = (PCErrorResult)vtDeserializadorError.ReadObject(vtMemoryStream);
                            vtMemoryStream.Close();
                        }
                        vtMemoryStream.Close();
                    }

                }
                else
                {
                    vtHttpResponse.Close();
                    return false;
                }
                vtHttpResponse.Close();
            }
            catch (WebException ex)
            {
                Exception vtEx = (Exception)ex;
                try
                {

                    if (ex != null && ex.Response != null)
                    {
                        HttpWebResponse responseExc = (HttpWebResponse)ex.Response;
                        responseExc.Close();

                        using (var vtStreamReader = new StreamReader(ex.Response.GetResponseStream()))
                        {
                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();

                            MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCErrorResult));
                            PCError = (PCErrorResult)vtDeserializadorError.ReadObject(vtMemoryStream);
                            vtMemoryStream.Close();
                            vtStreamReader.Close();
                            return false;
                        }
                        
                    }
                    else
                    {
                        PCError.resultCode = ex.Message;
                        PCError.resultMsg = ex.Message;
                        return false;
                    }

                }
                catch (Exception)
                {
                    PCError.resultCode = ex.Message;
                    PCError.resultMsg = ex.Message;
                    return false;
                }

            }
            catch (Exception ex)
            {
                PCError.resultCode = ex.Message;
                PCError.resultMsg = ex.Message;
                return false;
            }
            return true;
        }
        #endregion

        #region Acumular
        /// <summary>
        /// Ejecuta el proceso de Acumular en Puntos Colombia
        /// </summary>
        /// <param name="Datos">Objeto de redención de puntos colombia</param>
        /// <param name="url">Url base de puntos colombia</param>
        /// <param name="rutaCertificado">Ruta del certificado x509 de puntos colombia</param>
        /// <param name="ClaveCertificado">Clave del certificado x509 de puntos colombia</param>
        /// <param name="TokenGlobal">Token de autenticación</param>
        /// <param name="PCError">Objeto error</param>
        /// <param name="PCAcumulacion">Objeto de respuesta</param>
        /// <returns></returns>
        public bool Acumular(Processsale Datos, string url, string rutaCertificado, string ClaveCertificado, string TokenGlobal, out PCError PCError, out OutProcessSale PCAcumulacion)
        {
            PCAcumulacion = new OutProcessSale();
            PCError = new PCError();
            try
            {

                url = string.Format("{0}/pos-management/v1/transactions/processsale", url);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

                HttpWebRequest vtRequest = (HttpWebRequest)WebRequest.Create(url);                

                try
                {
                    X509Certificate2 vtCertClave = new X509Certificate2(rutaCertificado, ClaveCertificado);
                    vtRequest.ClientCertificates.Add(vtCertClave);
                }
                catch (Exception)
                {
                    throw new ApplicationException("Verifique ruta del certificado de Puntos Colombia");
                }



                vtRequest.Method = "POST";
                vtRequest.ContentType = "application/json";

                vtRequest.Headers.Add("Authorization", "Bearer " + TokenGlobal);
                vtRequest.Headers.Add("ca-channel", "L");

                var postData = JsonConvert.SerializeObject(Datos);
                var data = Encoding.ASCII.GetBytes(postData);

                using (var stream = vtRequest.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                HttpWebResponse vtHttpResponse = (HttpWebResponse)vtRequest.GetResponse();

                if (vtHttpResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (var vtStreamReader = new StreamReader(vtHttpResponse.GetResponseStream()))
                    {
                        string vcResult = null;
                        vcResult = vtStreamReader.ReadToEnd();

                        MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                        DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(OutProcessSale));
                        PCAcumulacion = (OutProcessSale)vtDeserializador.ReadObject(vtMemoryStream);
                        vtMemoryStream.Close();
                        if (PCAcumulacion != null)
                        {
                            vtHttpResponse.Close();
                            return true;
                        }
                        else  //si no deserializo puede que el json sea de error.
                        {
                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCError));
                            PCError = (PCError)vtDeserializadorError.ReadObject(vtMemoryStream);

                        }
                        vtMemoryStream.Close();
                        vtStreamReader.Close();
                    }

                }
                else
                {
                    vtHttpResponse.Close();
                    return false;
                }
                vtHttpResponse.Close();
            }

            catch (WebException ex)
            {
                Exception vtEx = (Exception)ex;
                try
                {

                    if (ex != null && ex.Response != null)
                    {
                        HttpWebResponse responseExc = (HttpWebResponse)ex.Response;


                        using (var vtStreamReader = new StreamReader(ex.Response.GetResponseStream()))
                        {
                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();

                            MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCError));
                            PCError = (PCError)vtDeserializadorError.ReadObject(vtMemoryStream);
                            return false;
                        }
                    }
                    else
                    {
                        PCError.errorCode = ex.Message;
                        PCError.errorMsg = ex.Message;
                        return false;
                    }

                }
                catch (Exception ex2)
                {
                    return false;
                    throw (ex2);
                    
                }

            }
            catch (Exception ex)
            {
                return false;
                throw (ex);                
            }
            return true;
        }
        #endregion

        #region Cancelar
        public bool Cancelar(Cancel Datos, string url, string rutaCertificado, string ClaveCertificado, string TokenGlobal, out PCError PCError, out OutCancel PCOutCancel)
        {
            PCOutCancel = new OutCancel();
            PCError = new PCError();
            try
            {

                url = string.Format("{0}/pos-management/v1/transactions/cancel", url);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

                HttpWebRequest vtRequest = (HttpWebRequest)WebRequest.Create(url);

                try
                {
                    X509Certificate2 vtCertClave = new X509Certificate2(rutaCertificado, ClaveCertificado);
                    vtRequest.ClientCertificates.Add(vtCertClave);
                }
                catch (Exception)
                {
                    throw new ApplicationException("Verifique ruta del certificado de Puntos Colombia");
                }

                vtRequest.Method = "POST";
                vtRequest.ContentType = "application/json";
                vtRequest.Timeout = TimeoutPeticion;
                vtRequest.Headers.Add("Authorization", "Bearer " + TokenGlobal);
                vtRequest.Headers.Add("ca-channel", "L");

                var postData = JsonConvert.SerializeObject(Datos);
                var data = Encoding.ASCII.GetBytes(postData);

                using (var stream = vtRequest.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                HttpWebResponse vtHttpResponse = (HttpWebResponse)vtRequest.GetResponse();

                if (vtHttpResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (var vtStreamReader = new StreamReader(vtHttpResponse.GetResponseStream()))
                    {
                        string vcResult = null;
                        vcResult = vtStreamReader.ReadToEnd();

                        MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                        DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(OutCancel));
                        PCOutCancel = (OutCancel)vtDeserializador.ReadObject(vtMemoryStream);

                        if (PCOutCancel != null)
                        {
                            vtMemoryStream.Close();
                            return true;
                        }
                        else  //si no deserializo puede que el json sea de error.
                        {
                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCError));
                            PCError = (PCError)vtDeserializadorError.ReadObject(vtMemoryStream);
                        }
                        vtMemoryStream.Close();
                    }

                }
                else
                {
                    vtHttpResponse.Close();
                    return false;
                }
                vtHttpResponse.Close();
            }

            catch (WebException ex)
            {
                Exception vtEx = (Exception)ex;
                try
                {

                    if (ex != null && ex.Response != null)
                    {
                        HttpWebResponse responseExc = (HttpWebResponse)ex.Response;


                        using (var vtStreamReader = new StreamReader(ex.Response.GetResponseStream()))
                        {
                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();

                            MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                            DataContractJsonSerializer vtDeserializadorError = new DataContractJsonSerializer(typeof(PCError));
                            PCError = (PCError)vtDeserializadorError.ReadObject(vtMemoryStream);
                            vtMemoryStream.Close();
                            responseExc.Close();
                            return false;
                        }                        
                    }
                    else
                    {
                        PCError.errorCode = ex.Message;
                        PCError.errorMsg = ex.Message;
                        return false;
                    }

                }
                catch (Exception ex2)
                {
                    return false;
                    throw (ex2);
                }

            }
            catch (Exception ex)
            {
                return false;
                throw (ex);
            }
            return true;
        }
        #endregion

        #region Funciones bascias
        /// <summary>
        /// Retorna el tercero sin las letras E, CD,etc
        /// </summary>
        /// <param name="strTerceroHGI">Tercero que maneja HGI</param>
        /// <returns>Retorna el tercero sin letras</returns>
        public string ObtenerTerceroPC(string strTerceroHGI)
        {
            Match numero_doc = Regex.Match(strTerceroHGI, "\\d+");
            return numero_doc.Value.ToString();
        }


        public string GetDescriptionFromName<T>(string description)
        {
            var type = typeof(T);
            if (!type.IsEnum) throw new InvalidOperationException();
            foreach (var field in type.GetFields())
            {
                var attribute = Attribute.GetCustomAttribute(field,
                    typeof(DescriptionAttribute)) as DescriptionAttribute;
                if (attribute != null)
                {
                    if (field.Name == description)
                        return attribute.Description;
                }
                else
                {
                    if (field.Name == description)
                        return "";
                }
            }
            throw new ArgumentException(RecursoMensajes.ObjectNotExist, description);
        }

        /// <summary>
        /// Retorna la descripción del tipo de documento
        /// </summary>
        /// <param name="Tipo">Id del tipo de documento</param>
        /// <returns></returns>
        public string GetDescripcionTD(int Tipo)
        {
            switch (Tipo)
            {
                case 1:
                    return "NI - Numero de Identificación Tributaria";
                case 2:
                    return "CC - Cedula de Ciudadania";
                case 3:
                    return "CE - Cedula de Extranjería";
                case 4:
                    return "TI - Tarjeta de Identidad";
                case 5:
                    return "TE - Tarjeta de Extranjería";
                case 6:
                    return "RC - Registro Civil";
                case 7:
                    return "PA - Pasaporte";
                case 8:
                    return "CD - Carné Diplomatico";
                case 9:
                    return "DE - Tipo de Documento Extranjero";
                case 10:
                    return "DI - Uso definido por la DIAN";
                case 11:
                    return "PE - Permiso Especial de Permanencia";
            }
            return "DESCONOCIDO";
        }


        public string GetStatusPC(string status)
        {
            switch (status)
            {
                case "M":
                    return "Migrado";
                case "B":
                    return "Bloqueado";
                case "A":
                    return "Activo";
                case "T":
                    return "Por Cerrar";
                case "F":
                    return "Cerrado por Fraude";
                case "P":
                    return "Pendiente";
                case "C":
                    return "Cerrado";
                default:
                    return "Desconocido";
            }
        }
        #endregion

        #region Validacion de operaciones PC

        /// <summary>
        /// Validacion de propiedades del objeto
        /// </summary>
        /// <returns></returns>
        public OperacionesPC ValidarOperacionesPC(string StatusCuenta, string SUsuario)
        {
            OperacionesPC Datos = new OperacionesPC();
            Datos.Acumular = true;


            switch (StatusCuenta)
            {
                case "P":
                    Datos.Acumular = V_Acumulacion(SUsuario);
                    Datos.AnularAcumulacion = true;
                    Datos.Redimir = false;
                    Datos.AnularRedencion = false;

                    return Datos;

                case "M":
                    Datos.Acumular = V_Acumulacion(SUsuario);
                    Datos.AnularAcumulacion = true;
                    Datos.Redimir = false;
                    Datos.AnularRedencion = false;

                    return Datos;

                case "A":
                    Datos.Acumular = V_Acumulacion(SUsuario);
                    Datos.AnularAcumulacion = true;
                    Datos.Redimir = V_Redencion(SUsuario);
                    Datos.AnularRedencion = true;

                    return Datos;

                case "B":
                    Datos.Acumular = V_Acumulacion(SUsuario);
                    Datos.AnularAcumulacion = true;
                    Datos.Redimir = false;
                    Datos.AnularRedencion = true;

                    return Datos;

                case "T":
                    Datos.Acumular = V_Acumulacion(SUsuario);
                    Datos.AnularAcumulacion = true;
                    Datos.Redimir = V_Redencion(SUsuario);
                    Datos.AnularRedencion = true;

                    return Datos;

                case "C":
                    Datos.Acumular = false;
                    Datos.AnularAcumulacion = false;
                    Datos.Redimir = false;
                    Datos.AnularRedencion = false;
                    return Datos;

                case "F":
                    Datos.Acumular = false;
                    Datos.AnularAcumulacion = false;
                    Datos.Redimir = false;
                    Datos.AnularRedencion = false;
                    return Datos;

                default:
                    Datos.Acumular = false;
                    Datos.AnularAcumulacion = false;
                    Datos.Redimir = false;
                    Datos.AnularRedencion = false;
                    return Datos;

            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name = "StatusUsuario" ></ param >
        /// < returns ></ returns >
        public bool V_Acumulacion(string StatusUsuario)
        {
            if (StatusUsuario == "C")//Cerrada
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Valida el estatus de la redención
        /// </summary>
        /// <param name="StatusUsuario"></param>
        /// <returns></returns>
        public bool V_Redencion(string StatusUsuario)
        {
            if (StatusUsuario == "A")//Activo
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion
    }
}



