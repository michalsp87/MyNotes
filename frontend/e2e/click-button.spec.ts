import { test, expect } from '@playwright/test';

test('Count should be increased by 1 after clicking the button', async ({ page }) => {
  await page.goto('/');

  const button = page.getByRole('button', { name: /count is \d+/i });
  await expect(button).toBeVisible();

  const before = Number((await button.textContent())?.match(/\d+/)?.[0]);

  await button.click();

  await expect(button).toHaveText(`Count is ${before + 1}`);
});