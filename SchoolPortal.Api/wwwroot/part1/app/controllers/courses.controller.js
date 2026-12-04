(function () {
    'use strict';

    /**
     * CoursesController
     *  - Students: see the list only (read-only)
     *  - Teachers: also get the add / edit / delete controls
     */
    angular.module('schoolApp').controller('CoursesController', ['CourseService', 'AuthService',
        function (CourseService, AuthService) {
            var vm = this;

            vm.courses = [];
            vm.error = null;
            vm.loading = false;
            vm.isTeacher = AuthService.isTeacher();
            vm.form = emptyForm();
            vm.editingId = null;

            function emptyForm() {
                return { title: '', description: '', credits: 3 };
            }

            vm.totalCredits = function () {
                return vm.courses.reduce(function (sum, c) { return sum + (Number(c.credits) || 0); }, 0);
            };

            vm.load = function () {
                vm.loading = true;
                vm.error = null;
                return CourseService.getAll()
                    .then(function (courses) {
                        vm.courses = courses;
                    }, function (message) {
                        vm.courses = [];
                        vm.error = message;
                    })
                    .finally(function () {
                        vm.loading = false;
                    });
            };

            vm.save = function () {
                if (!vm.isTeacher) { return; }
                vm.error = null;

                var request = vm.editingId
                    ? CourseService.update(vm.editingId, vm.form)
                    : CourseService.create(vm.form);

                return request.then(function () {
                    vm.cancelEdit();
                    return vm.load();
                }, function (message) {
                    vm.error = message;
                });
            };

            vm.edit = function (course) {
                if (!vm.isTeacher) { return; }
                vm.editingId = course.courseId;
                vm.form = { title: course.title, description: course.description, credits: course.credits };
            };

            vm.cancelEdit = function () {
                vm.editingId = null;
                vm.form = emptyForm();
            };

            vm.remove = function (course) {
                if (!vm.isTeacher) { return; }
                vm.error = null;
                return CourseService.remove(course.courseId).then(function () {
                    return vm.load();
                }, function (message) {
                    vm.error = message;
                });
            };

            vm.load();
        }]);
})();
