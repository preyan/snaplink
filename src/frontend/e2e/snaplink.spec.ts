import { test, expect } from '@playwright/test';

test.beforeEach(async ({ page }) => {
  await page.route('http://localhost:5265/api/links?**', async (route) => {
    if (route.request().method() === 'GET') {
      await route.fulfill({ json: { items: [], page: 1, pageSize: 20, totalCount: 0 } });
    } else {
      await route.continue();
    }
  });
  await page.route('http://localhost:5265/api/links', async (route) => {
    if (route.request().method() === 'POST') {
      await route.fulfill({
        status: 201,
        json: { id: 1, shortCode: 'test1', shortUrl: '/test1', longUrl: 'https://example.com/', createdAt: new Date().toISOString(), clickCount: 0 }
      });
    } else {
      await route.fulfill({ json: { items: [], page: 1, pageSize: 20, totalCount: 0 } });
    }
  });
});

test('home loads and validates URL', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByRole('heading', { name: 'Shorten a link' })).toBeVisible();
  await page.getByLabel('Long URL').fill('javascript:alert(1)');
  await page.getByRole('button', { name: 'Shorten link' }).click();
  await expect(page.getByRole('alert')).toBeVisible();
});

test('QR modal opens and closes', async ({ page }) => {
  await page.route('http://localhost:5265/api/links?**', async (route) => route.fulfill({
    json: {
      items: [{ id: 1, shortCode: 'test1', shortUrl: '/test1', longUrl: 'https://example.com', createdAt: new Date().toISOString(), clickCount: 0 }],
      page: 1,
      pageSize: 20,
      totalCount: 1
    }
  }));
  await page.goto('/');
  await page.getByRole('button', { name: 'QR' }).click();
  await expect(page.getByRole('dialog', { name: 'QR code' })).toBeVisible();
  await page.getByRole('button', { name: 'Close QR modal' }).click();
  await expect(page.getByRole('dialog', { name: 'QR code' })).toBeHidden();
});
