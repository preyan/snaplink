const tseslint = require('typescript-eslint');
const angularTemplate = require('@angular-eslint/eslint-plugin-template');
const angularTemplateParser = require('@angular-eslint/template-parser');

module.exports = [
  ...tseslint.configs.recommended,
  {
    files: ['**/*.ts'],
    rules: {}
  },
  {
    files: ['**/*.html'],
    languageOptions: { parser: angularTemplateParser },
    plugins: { '@angular-eslint': angularTemplate },
    rules: {}
  }
];
