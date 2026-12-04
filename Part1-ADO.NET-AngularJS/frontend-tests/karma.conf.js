// Karma = the test runner. It opens Chrome (headless), loads AngularJS, the app
// and the Jasmine specs, runs them, and prints the results.

var web = '../SchoolPortal.Api/wwwroot/';

module.exports = function (config) {
    var preprocessors = {};
    preprocessors[web + 'views/*.html'] = ['ng-html2js'];

    config.set({
        basePath: '',
        frameworks: ['jasmine'],

        files: [
            'node_modules/angular/angular.js',
            'node_modules/angular-route/angular-route.js',
            'node_modules/angular-mocks/angular-mocks.js',
            web + 'app/app.module.js',      // module must load before the rest
            web + 'app/**/*.js',
            web + 'views/*.html',           // turned into the 'templates' module below
            'specs/helpers.js',
            'specs/**/*.spec.js'
        ],

        preprocessors: preprocessors,

        // Puts the HTML views into $templateCache as 'views/xxx.html'
        ngHtml2JsPreprocessor: {
            moduleName: 'templates',
            cacheIdFromPath: function (filepath) {
                return filepath.replace(/\\/g, '/').replace(/^.*wwwroot\//, '');
            }
        },

        reporters: ['spec'],
        browsers: ['ChromeHeadless'],
        singleRun: true
    });
};
