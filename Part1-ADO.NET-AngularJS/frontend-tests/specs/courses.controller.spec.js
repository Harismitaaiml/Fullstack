describe('CoursesController', function () {
    var $controller, $httpBackend, $rootScope, $compile, $templateCache;

    beforeEach(module('schoolApp', 'templates'));

    beforeEach(inject(function (_$controller_, _$httpBackend_, _$rootScope_, _$compile_, _$templateCache_) {
        $controller = _$controller_;
        $httpBackend = _$httpBackend_;
        $rootScope = _$rootScope_;
        $compile = _$compile_;
        $templateCache = _$templateCache_;
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        clearSession();
    });

    /** Creates the controller, renders views/courses.html with it, and flushes the initial load. */
    function render() {
        var scope = $rootScope.$new();
        scope.vm = $controller('CoursesController');
        var element = $compile('<div>' + $templateCache.get('views/courses.html') + '</div>')(scope);
        $httpBackend.flush();
        scope.$digest();
        return { vm: scope.vm, el: element[0] };
    }

    // ---------- API response handling ----------

    it('loads the courses when the page opens (successful response)', function () {
        loginAs('Student');
        $httpBackend.expectGET('/api/ado/courses').respond(200, SAMPLE_COURSES);

        var view = render();

        expect(view.vm.courses.length).toBe(2);
        expect(view.vm.error).toBeNull();
        expect(view.vm.loading).toBe(false);
        expect(view.el.querySelectorAll('.course-row').length).toBe(2);
    });

    it('shows an error and an empty list when the API fails', function () {
        loginAs('Student');
        $httpBackend.expectGET('/api/ado/courses').respond(500, { message: 'A database error occurred. Please try again later.' });

        var view = render();

        expect(view.vm.courses.length).toBe(0);
        expect(view.vm.error).toBe('A database error occurred. Please try again later.');
        expect(view.el.querySelector('#courses-error').textContent).toContain('database error');
    });

    it('Teacher: saving a new course POSTs it and reloads the list', function () {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/ado/courses').respond(200, []);
        var view = render();

        view.vm.form = { title: 'Physics', description: '', credits: 4 };
        $httpBackend.expectPOST('/api/ado/courses', view.vm.form).respond(201, { courseId: 3 });
        $httpBackend.expectGET('/api/ado/courses').respond(200, [{ courseId: 3, title: 'Physics', credits: 4 }]);
        view.vm.save();
        $httpBackend.flush();

        expect(view.vm.courses.length).toBe(1);
        expect(view.vm.form.title).toBe('');   // form reset
    });

    it('Teacher: a failed delete shows the error message', function () {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/ado/courses').respond(200, SAMPLE_COURSES);
        var view = render();

        $httpBackend.expectDELETE('/api/ado/courses/1').respond(404);
        view.vm.remove(SAMPLE_COURSES[0]);
        $httpBackend.flush();

        expect(view.vm.error).toBe('That course no longer exists.');
    });

    // ---------- Role-based UI (Student vs Teacher) ----------

    it('Student: sees a read-only view with no add form or edit/delete buttons', function () {
        loginAs('Student');
        $httpBackend.expectGET('/api/ado/courses').respond(200, SAMPLE_COURSES);

        var view = render();

        expect(view.vm.isTeacher).toBe(false);
        expect(view.el.querySelector('#course-form')).toBeNull();
        expect(view.el.querySelectorAll('.btn-edit').length).toBe(0);
        expect(view.el.querySelectorAll('.btn-delete').length).toBe(0);
        expect(view.el.querySelector('#readonly-note')).not.toBeNull();
    });

    it('Teacher: sees the add form and edit/delete buttons on every row', function () {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/ado/courses').respond(200, SAMPLE_COURSES);

        var view = render();

        expect(view.vm.isTeacher).toBe(true);
        expect(view.el.querySelector('#course-form')).not.toBeNull();
        expect(view.el.querySelectorAll('.btn-edit').length).toBe(2);
        expect(view.el.querySelectorAll('.btn-delete').length).toBe(2);
        expect(view.el.querySelector('#readonly-note')).toBeNull();
    });

    it('Student: calling remove() does nothing (no HTTP request is sent)', function () {
        loginAs('Student');
        $httpBackend.expectGET('/api/ado/courses').respond(200, SAMPLE_COURSES);
        var view = render();

        view.vm.remove(SAMPLE_COURSES[0]);
        // afterEach verifyNoOutstandingRequest() proves no DELETE was sent
        expect(view.vm.courses.length).toBe(2);
    });
});
