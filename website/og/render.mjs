// Renders og/og.html to src/assets/og.png (1200x630) with headless Edge or Chrome.
// `node og/render.mjs github` renders og/github.html to docs/images/social-preview.png (1280x640).
import { execFileSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { fileURLToPath, pathToFileURL } from 'node:url';

const browsers = [
  process.env.CHROME,
  'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
  'C:/Program Files/Google/Chrome/Application/chrome.exe',
  '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
  '/usr/bin/google-chrome',
  '/usr/bin/chromium',
].filter(Boolean);
const browser = browsers.find(existsSync);
if (!browser) throw new Error('No Chrome or Edge found; set CHROME to its path.');

const targets = {
  og: { html: 'og.html', out: '../src/assets/og.png', size: '1200,630' },
  github: { html: 'github.html', out: '../../docs/images/social-preview.png', size: '1280,640' },
};
const target = targets[process.argv[2] ?? 'og'];
if (!target) throw new Error(`Unknown target; use one of: ${Object.keys(targets).join(', ')}`);

const html = pathToFileURL(fileURLToPath(new URL(target.html, import.meta.url))).href;
const out = fileURLToPath(new URL(target.out, import.meta.url));
execFileSync(browser, [
  '--headless', '--disable-gpu', '--hide-scrollbars', '--force-device-scale-factor=1',
  `--window-size=${target.size}`, '--virtual-time-budget=2000', `--screenshot=${out}`, html,
], { stdio: 'inherit' });
console.log(`Wrote ${out}`);
