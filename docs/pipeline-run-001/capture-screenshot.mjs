import { chromium } from 'playwright';
import { mkdir } from 'fs/promises';

await mkdir('screenshots', { recursive: true });
const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
await page.goto('http://127.0.0.1:4200/', { waitUntil: 'networkidle' });
await page.locator('.task-list li').first().waitFor({ timeout: 15000 });
await page.screenshot({ path: 'screenshots/01-board-all-tasks.png', fullPage: true });
await page.locator('select[name="filterStatus"]').selectOption('Done');
await page.waitForTimeout(500);
await page.screenshot({ path: 'screenshots/02-board-filter-status-done.png', fullPage: true });
await browser.close();