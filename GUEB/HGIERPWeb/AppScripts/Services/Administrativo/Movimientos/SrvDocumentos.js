var AppSrvDocumentos = angular.module('AppSrvDocumentos', ['dx'])
    .config(function ($httpProvider) {
        $httpProvider.interceptors.push(myInterceptorToken);
    })
    .service('SrvDocumentos', function ($http, $location, $q) {

        //Obtener todos los Documentos
        this.Obtener = function () {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/Consultar').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //ConsultarQrySaldoPedidos
        this.ConsultarQrySaldoPedidos = function (bodega, tercero, transaccion) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarQrySaldoPedidos?bodega=' + bodega + '&tercero=' + tercero + '&transaccion=' + transaccion).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Obtener todos los Documentos
        this.ObtenerGeneral = function (codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultaGeneral?codigo_transaccion=' + codigo_transaccion + '&fecha_inicial=' + fecha_inicial + '&fecha_final=' + fecha_final + '&numero_documento=' + numero_documento + '&tercero=' + tercero).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Obtener documento
        this.ObtenerPorDocumento = function (codigo_transaccion, codigo_documento, codigo_caja = null) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarPorDocumento?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&codigo_caja=' + codigo_caja).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ObtenerPorDocumentoPOS = function (codigo_transaccion, codigo_documento, codigo_caja = null) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarPorDocumento', {
                params: {
                    codigo_transaccion: codigo_transaccion,
                    codigo_documento: codigo_documento,
                    codigo_caja: codigo_caja
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        this.ObtenerConceptoClase = function (codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarConceptoClase?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento).then(function (response) {
                return response.data;
            }, function (response) {
                return $q.reject(response.data);
            });
        }

        //Obtener documento
        this.ObtenerDocTrxSinPermiso = function (codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarPorDocumento?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Obtener documento
        this.ObtenerPorIdSeguridad = function (id_seguridad) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarPorDocumento?id_seguridad=' + id_seguridad).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ObtenerPorIdSeguridadPOS = function (id_seguridad) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarPorDocumento', {
                params: {
                    id_seguridad: id_seguridad
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // quítalo o cámbialo si no corresponde
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //RecalcularValores
        this.RecalcularValores = function (id_seguridad) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/RecalcularValores?id_seguridad=' + id_seguridad).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.RecalcularValoresPOS = function (id_seguridad) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/RecalcularValores', {
                params: {
                    id_seguridad: id_seguridad
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        this.TotalizarDocumentoPOS = function (id_seguridad, procesa_inv) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/TotalizarDocumento', {
                params: {
                    id_seguridad: id_seguridad,
                    procesa_inv: procesa_inv
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Pausar documento y obtener temporal disponible
        this.PausarDocumentoPOS = function (transaccion) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/PausarDocumentoPOS', {
                params: {
                    transaccion: transaccion,
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Ontener todos los Documentos sin permisos
        this.ObtenerSinPermiso = function () {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/Consultar?valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Guardar Documento
        this.Guardar = function (datos, valida_pv) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Insertar?valida_pv=' + valida_pv, data: datos, method: 'Post' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.GuardarPOS = function (datos, valida_pv) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Insertar?valida_pv=' + valida_pv,
                data: datos,
                method: 'Post'
                , headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Guardar Documento
        this.GuardarDesdeDetallePago = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/InsertarDesdeDetallePago/', data: datos, method: 'Post' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Editar  Documento
        this.EditarPOS = function (datos) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Actualizar/',
                data: datos,
                method: 'Put'
                , headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.Editar = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Eliminar Documento
        this.Eliminar = function (IdSeguridadDoc) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Eliminar?doc_idSeguridad=' + IdSeguridadDoc, method: 'DELETE' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.EliminarPOS = function (IdSeguridadDoc) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Eliminar?doc_idSeguridad=' + IdSeguridadDoc,
                method: 'DELETE'
                , headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Validar Documentos
        this.ValidarDocRef = function (transaccion_ref, documento_ref, transaccion, tipoDoc, reversaCartera, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ValidarDocRef?transaccion_ref=' + transaccion_ref + '&documento_ref=' + documento_ref + '&transaccion=' + transaccion + '&tipoDoc=' + tipoDoc + '&reversaCartera=' + reversaCartera + '&tercero=' + tercero).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ValidarDocRefPOS = function (transaccion_ref, documento_ref, transaccion, tipoDoc, reversaCartera, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ValidarDocRef', {
                params: {
                    transaccion_ref: transaccion_ref,
                    documento_ref: documento_ref,
                    transaccion: transaccion,
                    tipoDoc: tipoDoc,
                    reversaCartera: reversaCartera,
                    tercero: tercero
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // ajusta si no es flujo POS
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //**********************************************************************************************************************************************************
        this.ObtenerAnticipos = function (codigo_transaccion, codigo_tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarAnticiposTercero?codigo_transaccion=' + codigo_transaccion + '&codigo_tercero=' + codigo_tercero).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ObtenerAnticiposPOS = function (codigo_transaccion, codigo_tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarAnticiposTercero', {
                params: {
                    codigo_transaccion: codigo_transaccion,
                    codigo_tercero: codigo_tercero
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // quítalo o cámbialo si no aplica en tu escenario
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        this.InsertarAnticipos = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/InsertarPagosAnticipo/', data: datos, method: 'Post' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.InsertarAnticiposPOS = function (datos) {
            return $http.post(sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/InsertarPagosAnticipo/', datos, {
                headers: {
                    'X-HGI-Contexto': 'pos' // elimínalo o cámbialo si no corresponde
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //**********************************************************************************************************************************************************
        this.ObtenerPuntosAcum = function (tercero, valida_permiso) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerPuntosAcum?tercero=' + tercero + '&valida_permiso=' + valida_permiso).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        this.ObtenerPuntosRedim = function (tercero, valida_permiso) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerPuntosRedim?tercero=' + tercero + '&valida_permiso=' + valida_permiso).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        this.ObtenerPuntosDoc = function (transaccion, documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerPuntosDoc?transaccion=' + transaccion + '&documento=' + documento).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ObtenerPuntosDocPOS = function (transaccion, documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerPuntosDoc', {
                params: {
                    transaccion: transaccion,
                    documento: documento
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // elimina o ajusta si no aplica en tu flujo
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Inserta Pago Puntos
        this.InsertarPagoPuntos = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/InsertarPagoPuntos', data: datos, method: 'Post' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.InsertarPagoPuntosPOS = function (datos) {
            return $http.post(sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/InsertarPagoPuntos', datos, {
                headers: {
                    'X-HGI-Contexto': 'pos' // ajusta o elimina si no aplica
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };

        //**********************************************************************************************************************************************************
        //Guardar Detalle del Documento
        this.GuardarDetalle = function (datos, obtiene_detalle, totalizar_documento) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/Insertar?obtiene_detalle=' + obtiene_detalle + '&totalizar_documento=' + totalizar_documento,
                data: datos,
                method: 'Post'
            }).then(function (response) {
                return response.data;
                imagen_de_carga = true;
            }, function (response) {
                imagen_de_carga = true;
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        //Guardar Detalle del Documento
        this.GuardarDetallePOS = function (datos, obtiene_detalle, totalizar_documento) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/Insertar?obtiene_detalle=' + obtiene_detalle + '&totalizar_documento=' + totalizar_documento,
                data: datos,
                method: 'Post'
                , headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
                imagen_de_carga = true;
            }, function (response) {
                imagen_de_carga = true;
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Editar  Documento
        this.EditarDetalle = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
                return response.data;
                imagen_de_carga = true;
            }, function (response) {
                imagen_de_carga = true;
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.EditarDetallePOS = function (datos) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/Actualizar/',
                data: datos,
                method: 'Put'
                , headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
                imagen_de_carga = true;
            }, function (response) {
                imagen_de_carga = true;
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Eliminar Detalle del Documento
        this.EliminarDetalle = function (IdSeguridad) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.EliminarDetallePOS = function (IdSeguridad) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/Eliminar?IdSeguridad=' + IdSeguridad,
                method: 'DELETE'
                , headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }



        //Consultar Ultima Serie
        this.ObtenerUltimaSerie = function (codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/ConsultarUltimaSerie?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Validar Valor Unitario
        this.ValidaVlrUnitario = function (transaccion, producto, bodega, tercero, fecha, valor_unitario) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/ValidaVlrUnitario?transaccion=' + transaccion + '&producto=' + producto + '&bodega=' + bodega + '&tercero=' + tercero + '&fecha=' + fecha + '&valor_unitario=' + valor_unitario).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Validar Cantidad
        this.ValidarCantidad = function (transaccion, producto, bodega, lote, talla, color, cantidad) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/ValidarCantidad?transaccion=' + transaccion + '&producto=' + producto + '&bodega=' + bodega + '&lote=' + lote + '&talla=' + talla + '&color=' + color + '&cantidad=' + cantidad).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Cargar detalle en nota credito
        this.CargarNotaCredito = function (transaccion, documento, tercero, transaccion_ref, documento_ref, caja) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/CargarNotaCredito?transaccion=' + transaccion + '&documento=' + documento + '&tercero=' + tercero + '&transaccion_ref=' + transaccion_ref + '&documento_ref=' + documento_ref + '&caja=' + caja).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.CargarNotaCreditoPOS = function (transaccion, documento, tercero, transaccion_ref, documento_ref, caja) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/CargarNotaCredito', {
                params: {
                    transaccion: transaccion,
                    documento: documento,
                    tercero: tercero,
                    transaccion_ref: transaccion_ref,
                    documento_ref: documento_ref,
                    caja: caja
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };

        //Cargar Pedido
        this.CargarPedido = function (transaccion_pedido, pedido, bodega, key_code, transaccion, documento, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/CargarPedido?transaccion_pedido=' + transaccion_pedido + '&pedido=' + pedido + '&bodega=' + bodega + '&key_code=' + key_code + '&transaccion=' + transaccion + '&documento=' + documento + '&tercero=' + tercero + '&bodega=' + bodega).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.CargarPedidoPOS = function (transaccion_pedido, pedido, bodega, key_code, transaccion, documento, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/CargarPedido', {
                params: {
                    transaccion_pedido: transaccion_pedido,
                    pedido: pedido,
                    bodega: bodega,          // estaba duplicado en la URL original; aquí va solo una vez
                    key_code: key_code,
                    transaccion: transaccion,
                    documento: documento,
                    tercero: tercero
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Cargar Encabzado Pedido
        this.CargarEncabezadoPedido = function (transaccion_pedido, pedido, bodega, key_code, transaccion, documento, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/CargarPedido?transaccion_pedido=' + transaccion_pedido + '&pedido=' + pedido + '&bodega=' + bodega + '&key_code=' + key_code + '&transaccion=' + transaccion + '&documento=' + documento + '&tercero=' + tercero + '&bodega=' + bodega).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.CargarEncabezadoPedidoPOS = function (transaccion_pedido, pedido, bodega, key_code, transaccion, documento, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/CargarPedido', {
                params: {
                    transaccion_pedido: transaccion_pedido,
                    pedido: pedido,
                    bodega: bodega,          // estaba duplicado en la URL original; aquí va solo una vez
                    key_code: key_code,
                    transaccion: transaccion,
                    documento: documento,
                    tercero: tercero
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Cargar Documento
        this.CargarDocumentoF8 = function (transaccion, documento_nuevo, transaccion_carga, documento_cargar) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/CargarDocumentoF8?transaccion=' + transaccion + '&documento_nuevo=' + documento_nuevo + '&transaccion_carga=' + transaccion_carga + '&documento_cargar=' + documento_cargar).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.CargarDocumentoF8POS = function (transaccion, documento_nuevo, transaccion_carga, documento_cargar) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/CargarDocumentoF8', {
                params: {
                    transaccion: transaccion,
                    documento_nuevo: documento_nuevo,
                    transaccion_carga: transaccion_carga,
                    documento_cargar: documento_cargar
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // elimina o cambia si no aplica
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Obtener Pago POS
        this.ObtenerPorDocumentoPagoPos = function (codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarPorDocumentoPagoPos', {
                params: {
                    codigo_transaccion: codigo_transaccion,
                    codigo_documento: codigo_documento,
                    valida_permiso: false
                },
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Obtener Documentos Pendientes POS
        this.ObtenerDocPendientes = function (caja_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerDocPendientes?caja_documento=' + caja_documento + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ObtenerDocPendientesPOS = function (caja_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerDocPendientes', {
                params: {
                    caja_documento: caja_documento,
                    valida_permiso: false
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // quítalo o cámbialo si no aplica a tu flujo
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Obtener Documentos Pendientes POS
        this.ObtenerDocTempSinDetalle = function (caja_documento, codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerDocTempSinDetalle?caja_documento=' + caja_documento + '&codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.ObtenerDocTempSinDetallePOS = function (caja_documento, codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ObtenerDocTempSinDetalle', {
                params: {
                    caja_documento: caja_documento,
                    codigo_transaccion: codigo_transaccion,
                    codigo_documento: codigo_documento,
                    valida_permiso: false
                },
                headers: {
                    'X-HGI-Contexto': 'pos' // quítalo o cámbialo si no aplica
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Guardar Detalle del Pago del Documento
        this.GuardarPago = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/Insertar/', data: datos, method: 'Post' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.GuardarPagoPOS = function (datos) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/Insertar/',
                data: datos,
                method: 'Post',
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Editar Documento de Pago
        this.EditarPago = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        this.EditarPagoPOS = function (datos) {
            return $http.put(sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/Actualizar/', datos, {
                headers: {
                    'X-HGI-Contexto': 'pos' // elimina o ajusta si no aplica
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        };


        //Editar Documento de Pago Pos
        this.EditarPagoNew = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/ActualizarNew/', data: datos, method: 'Put' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Eliminar Detalle del Documento
        this.EliminarPagoPos = function (IdSeguridad) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/EliminarPagoPos?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }
        //Eliminar Detalle del Documento
        this.EliminarPagoPosPOS = function (IdSeguridad) {
            return $http({
                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/EliminarPagoPos?IdSeguridad=' + IdSeguridad,
                method: 'DELETE',
                headers: {
                    'X-HGI-Contexto': 'pos'
                }
            }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Eliminar Detalle del Documento
        this.EliminarPagoPosNew = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosPago/EliminarPagoPosNew', data: datos, method: 'DELETE' }).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Eliminar Detalle del Documento
        this.AjusteDocumento = function (id_seguridad) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/AjusteDocumento?doc_idSeguridad=' + id_seguridad).then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Obtener Detalle Documento 
        this.ObtenerDetalleDocumento = function (codigo_transaccion, codigo_documento) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/ConsultarDetalleDocumento?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }


    });