
var AppSrvMenu = angular.module('AppSrvMenu', ['dx'])
 .config(function ($httpProvider) {
 	$httpProvider.interceptors.push(myInterceptorToken);
 })
.service('SrvMenu', function ($location, $q,$http) {
	this.AlmacenarMenu = function () {
		//Impresión de campos		
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ObtenerMenu?Usuario=jflores').then(function (response) {
			return sessionStorage.setItem("Menu",response.data);
		});
	}

	this.ObtenerMenu = function () {
		//Impresión de campos
		return $.when().then(function () {
			//return $http.get(sessionStorage.getItem("RutaWApi") + '/api/ObtenerMenu?Usuario=jflores2').then(function (response) {
			return sessionStorage.getItem("Menu");//response.data;
		});
	}

});

AppSrvMenu.directive('hgiMenu', function ($compile) {
	return {
		compile: function compile(tElement, tAttrs, transclude) {
			return {
				post: function preLink(scope, elem, iAttrs, controller) {
					var scopePropName = iAttrs['hgiMenu'];
					var linkingFunc = $compile(scope[scopePropName]);
					linkingFunc(scope, function (newElem) {
						elem.replaceWith(newElem);
					});
				}
			};
		}
	}
});
