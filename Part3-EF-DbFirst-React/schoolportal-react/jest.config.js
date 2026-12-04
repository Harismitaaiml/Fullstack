module.exports = {
    testEnvironment: 'jsdom',
    setupFilesAfterEnv: ['<rootDir>/src/setupTests.js'],
    testMatch: ['<rootDir>/src/**/__tests__/**/*.test.{js,jsx}'],
    moduleNameMapper: {
        '\\.css$': '<rootDir>/src/test/styleMock.js',
        '^axios$': 'axios/dist/node/axios.cjs'
    }
};
