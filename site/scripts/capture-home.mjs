import { chromium } from 'playwright'
import { mkdir } from 'node:fs/promises'

await mkdir('site/artifacts', { recursive: true })
const browser = await chromium.launch({ headless: true, executablePath: 'C:/Users/leona/AppData/Local/ms-playwright/chromium-1223/chrome-win64/chrome.exe' })
for (const width of [360, 390, 768, 1024, 1440]) {
  const page = await browser.newPage({ viewport: { width, height: 1000 }, deviceScaleFactor: 1 })
  await page.goto('http://127.0.0.1:3000/', { waitUntil: 'networkidle' })
  const overflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 1)
  if (overflow) throw new Error(`overflow horizontal em ${width}px`)
  await page.emulateMedia({ reducedMotion: 'reduce' })
  await page.keyboard.press('Tab')
  const focusVisible = await page.evaluate(() => document.activeElement?.getBoundingClientRect().width > 0)
  if (!focusVisible) throw new Error(`foco de teclado não visível em ${width}px`)
  if (width === 390 || width === 1440) {
    await page.screenshot({ path: `site/artifacts/home-${width}.png`, fullPage: true })
  }
  await page.close()
}
await browser.close()
