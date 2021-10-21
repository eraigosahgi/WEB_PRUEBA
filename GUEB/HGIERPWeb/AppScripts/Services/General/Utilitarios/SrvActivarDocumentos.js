app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvActivarDocumentos', function ($http, $location, $q) {


});