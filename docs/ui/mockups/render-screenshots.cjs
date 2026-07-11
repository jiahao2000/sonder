const { chromium } = require('playwright');
const path = require('path');

const screens = [
  ['main', '01-main-menu.png'],
  ['explore', '02-exploration-hud.png'],
  ['capture', '03-fragment-capture.png'],
  ['arrange', '04-arrangement-board.png'],
  ['insight', '05-insight-narration.png'],
  ['map', '06-city-star-map.png'],
  ['pause', '07-pause-menu.png'],
  ['settings', '08-settings-and-saves.png'],
];

(async () => {
  const browser = await chromium.launch({ headless: true });
  const page = await browser.newPage({ viewport: { width: 1280, height: 820 }, deviceScaleFactor: 1 });
  const source = `file://${path.resolve(__dirname, 'sonder-ui-mockups.fragment.html')}`;

  for (const [screen, filename] of screens) {
    await page.goto(source, { waitUntil: 'load' });
    await page.evaluate((name) => {
      document.querySelectorAll('[data-view]').forEach((view) => view.classList.toggle('active', view.dataset.view === name));
      document.querySelectorAll('[data-screen]').forEach((button) => button.setAttribute('aria-pressed', String(button.dataset.screen === name)));
    }, screen);
    await page.locator('.game-screen').screenshot({ path: path.resolve(__dirname, 'png', filename) });
  }

  await browser.close();
})();
