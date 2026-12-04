(function () {
    'use strict';

    angular.module('schoolApp').controller('RegisterController', ['AuthService', '$location',
        function (AuthService, $location) {
            var vm = this;

            vm.account = { name: '', dateOfBirth: null, designation: 'Student', email: '', password: '' };
            vm.error = null;
            vm.success = null;
            vm.busy = false;

            vm.register = function () {
                vm.error = null;
                vm.success = null;
                vm.busy = true;

                var payload = angular.copy(vm.account);
                if (payload.dateOfBirth instanceof Date) {
                    // send yyyy-MM-dd so the server does not shift the day by time zone
                    var d = payload.dateOfBirth;
                    payload.dateOfBirth = d.getFullYear() + '-' +
                        ('0' + (d.getMonth() + 1)).slice(-2) + '-' + ('0' + d.getDate()).slice(-2);
                }

                return AuthService.register(payload)
                    .then(function () {
                        vm.success = 'Account created. You can log in now.';
                        $location.path('/login');
                    }, function (message) {
                        vm.error = message;
                    })
                    .finally(function () {
                        vm.busy = false;
                    });
            };
        }]);
})();
