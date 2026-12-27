import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  trace: 'on-first-retry',
  use: { ...devices['Desktop Chrome'], baseURL: 'http://localhost:4200' },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: {
    command: 'npm start',
    url: 'http://localhost:4200',
    reuseExistingServer: !process.env['CI'],
    timeout: 120_000
  }
});
