(function () {
    'use strict';

    angular.module('schoolApp').controller('NavController', ['AuthService', '$location',
        function (AuthService, $location) {
            var vm = this;

            vm.isLoggedIn = function () { return AuthService.isLoggedIn(); };
            vm.role = function () { return AuthService.getRole(); };
            vm.userName = function () {
                var u = AuthService.getUser();
                return u ? u.name : '';
            };
            vm.initials = function () {
                return vm.userName().split(' ').filter(Boolean).slice(0, 2)
                    .map(function (p) { return p[0].toUpperCase(); }).join('');
            };
            vm.logout = function () {
                AuthService.logout();
                $location.path('/login');
            };
        }]);
})();
