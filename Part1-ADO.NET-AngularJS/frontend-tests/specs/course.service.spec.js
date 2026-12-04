describe('CourseService', function () {
    var CourseService, $httpBackend;

    beforeEach(module('schoolApp', 'templates'));

    beforeEach(inject(function (_CourseService_, _$httpBackend_) {
        CourseService = _CourseService_;
        $httpBackend = _$httpBackend_;
        loginAs('Teacher');
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        clearSession();
    });

    it('returns the course list on success (and sends the JWT)', function () {
        var result;
        $httpBackend.expectGET('/api/ado/courses', function (headers) {
            return headers.Authorization === 'Bearer test-token-Teacher';
        }).respond(200, SAMPLE_COURSES);

        CourseService.getAll().then(function (courses) { result = courses; });
        $httpBackend.flush();

        expect(result.length).toBe(2);
        expect(result[0].title).toBe('Database Systems');
    });

    it('POSTs a new course with the right body', function () {
        var body = { title: 'Physics', description: 'Mechanics', credits: 4 };
        $httpBackend.expectPOST('/api/ado/courses', body).respond(201, angular.extend({ courseId: 9 }, body));

        var created;
        CourseService.create(body).then(function (c) { created = c; });
        $httpBackend.flush();

        expect(created.courseId).toBe(9);
    });

    it('turns a 500 error into the server message', function () {
        var error;
        $httpBackend.expectGET('/api/ado/courses')
            .respond(500, { message: 'A database error occurred. Please try again later.' });

        CourseService.getAll().catch(function (msg) { error = msg; });
        $httpBackend.flush();

        expect(error).toBe('A database error occurred. Please try again later.');
    });

    it('turns a 403 into a permission message', function () {
        var error;
        $httpBackend.expectDELETE('/api/ado/courses/1').respond(403);

        CourseService.remove(1).catch(function (msg) { error = msg; });
        $httpBackend.flush();

        expect(error).toBe('You do not have permission to do that.');
    });
});
