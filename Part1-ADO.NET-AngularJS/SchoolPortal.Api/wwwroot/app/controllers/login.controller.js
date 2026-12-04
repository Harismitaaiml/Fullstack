(function () {
    'use strict';

    angular.module('schoolApp').controller('LoginController', ['AuthService', '$location',
        function (AuthService, $location) {
            var vm = this;

            vm.credentials = { email: '', password: '' };
            vm.error = null;
            vm.busy = false;

            vm.login = function () {
                vm.error = null;
                vm.busy = true;

                return AuthService.login(vm.credentials.email, vm.credentials.password)
                    .then(function () {
                        $location.path('/courses');
                    }, function (message) {
                        vm.error = message;
                    })
                    .finally(function () {
                        vm.busy = false;
                    });
            };
        }]);
})();
