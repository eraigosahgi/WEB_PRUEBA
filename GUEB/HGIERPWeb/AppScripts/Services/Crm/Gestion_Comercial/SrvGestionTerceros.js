app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvGestionTerceros', function ($http, $location, $q) {

    // Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/GestionTerceros/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de Oportunidades
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/GestionTerceros/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener documentos por tercero
    this.ObtenerDocumentosTercero = function (codigo_Tercero, factura) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/GestionTerceros/ConsultarDocumentosGTercero?codigo_Tercero=' + codigo_Tercero + '&factura=' + factura).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener pagos por tercero
    this.ConsultarPagosGestionTerceros = function (codigo_transaccion, codigo_documento) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PagoGestionTerceros/ConsultarPagosGestionTerceros?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&valida_permiso=false').then(function (response) {
            return response.data;
          
        }, function (response) {
            ErrorGeneral(response.data); 
            return $q.reject(response.data);
        });
    }

    //Consultar datos de dat grid Gestion    
    this.ConsultarDocumentosGestion = function (codigo_transaccion, codigo_documento) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentoGestion/ConsultarDocumentosGestion?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&valida_permiso=false').then(function (response){
            return response.data;

        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar detalle de dat grid Gestion
    this.ActualizarDocumentosGestione = function (datos, codigo_transaccion, codigo_documento) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentoGestion/ActualizarDocumentoGestion?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&valida_permiso=false', data: datos, method: 'Put' }).then(function (response) {
      
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar detalle  de dat grid Gestion
     this.InsertarDocumentoGestion = function (datos) {
         return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentoGestion/InsertarDocumentoGestion', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
     }

    //Eliminar detalle  de dat grid Gestion
     this.EliminarDocumentoGestion = function (IdSeguridad) {
         return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentoGestion/EliminarDocumentoGestion?idSeguridad=' + IdSeguridad, method: 'Delete' }).then(function (response) {
             return response.data;
         }, function (response) {
             ErrorGeneral(response.data);
             return $q.reject(response.data);
         });
     }

    //Consultar Historico
     this.ObtenerDatosHistoricos = function (PTercero, valida_permiso) {
         return $http.get(`${sessionStorage.getItem("RutaServicios")}/api/GestionTerceros/obtenerDatosHistorico?PTercero=${PTercero}&valida_permiso=${valida_permiso}`).then(function (response) {
                 return response.data;
             }, function (response) {
                 ErrorGeneral(response.data);
                 return $q.reject(response.data);                                                                                                                                                                                                                                                                                                    
             });
     };

});
