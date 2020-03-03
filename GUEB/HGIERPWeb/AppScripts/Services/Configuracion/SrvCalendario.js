var AppSrvCalendario = angular.module('AppSrvCalendario', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvCalendario', function ($http, $location, $q) {


});