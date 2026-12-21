/*
 * The script-harness test area (Software Architecture Document, Implementation View —
 * "Script harness — executes the page script (AC-005)"): CLS-011 ClockingPressScript
 * (src/Portal.Web/wwwroot/js/clocking-retry.js) is EXECUTED here against a staged clocking
 * page — a stub DOM, a stub localStorage, a stub fetch and a virtual clock — and its
 * behaviour is asserted (Implementation Model#F9). Nothing is checked by reading its source.
 *
 * Run by tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs through Node (the CI
 * test job installs Node 22 for this harness — .github/workflows/ci.yml).
 * Prints one JSON document: { "scenarios": [{ "name", "passed", "error" }] }.
 */
import assert from 'node:assert/strict';
import { randomUUID } from 'node:crypto';
import { readFileSync } from 'node:fs';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import vm from 'node:vm';

const here = dirname(fileURLToPath(import.meta.url));
const repoRoot = resolve(here, '..', '..');
const scriptPath = resolve(repoRoot, 'src', 'Portal.Web', 'wwwroot', 'js', 'clocking-retry.js');
const source = readFileSync(scriptPath, 'utf8');

/** 2026-06-22T06:02:00Z is 08:02 in Europe/Madrid (CON-008, FR-009 example time). */
const PRESS_NOW_MS = Date.UTC(2026, 5, 22, 6, 2, 0);
const STORAGE_KEY = 'portal.clocking.pendingPress';

function accepted(recordedAtUtc) {
    return {
        status: 200,
        body: {
            recordedAtUtc: recordedAtUtc || '2026-06-22T06:02:00.000Z',
            calendarDate: '2026-06-22',
            wasDuplicate: false
        }
    };
}

function offline() {
    return { networkError: true };
}

function refused(status, error) {
    return { status: status, body: { error: error } };
}

function createClockPage(options) {
    const settings = options || {};
    const store = new Map();
    if (settings.seed) {
        store.set(STORAGE_KEY, JSON.stringify(settings.seed));
    }

    let nowMs = PRESS_NOW_MS;
    let timerSeq = 1;
    const timers = [];
    const fetchCalls = [];
    const queue = (settings.responses || []).slice();
    let fallback = accepted();

    const message = { textContent: '' };
    const button = {
        id: 'clocking-button',
        disabled: false,
        attributes: { 'data-clocking-kind': 'ClockIn', 'data-clocking-endpoint': '/api/clocking/press' },
        listeners: [],
        getAttribute: function (name) {
            return Object.prototype.hasOwnProperty.call(this.attributes, name) ? this.attributes[name] : null;
        },
        addEventListener: function (type, handler) {
            if (type === 'click') {
                this.listeners.push(handler);
            }
        },
        click: function () {
            this.listeners.forEach(function (handler) { handler(); });
        }
    };

    const RealDate = Date;
    class FakeDate extends RealDate {
        constructor(...args) {
            if (args.length === 0) {
                super(nowMs);
            } else {
                super(...args);
            }
        }

        static now() {
            return nowMs;
        }
    }

    const sandbox = {
        console: console,
        Date: FakeDate,
        setTimeout: function (fn, ms) {
            const id = timerSeq++;
            timers.push({ id: id, due: nowMs + (ms || 0), fn: fn });
            return id;
        },
        clearTimeout: function (id) {
            const index = timers.findIndex(function (timer) { return timer.id === id; });
            if (index >= 0) {
                timers.splice(index, 1);
            }
        },
        localStorage: {
            getItem: function (key) { return store.has(key) ? store.get(key) : null; },
            setItem: function (key, value) { store.set(key, String(value)); },
            removeItem: function (key) { store.delete(key); }
        },
        crypto: { randomUUID: function () { return randomUUID(); } },
        fetch: function (endpoint, init) {
            fetchCalls.push({ endpoint: endpoint, method: init.method, body: JSON.parse(init.body) });
            const next = queue.length > 0 ? queue.shift() : fallback;
            if (next.networkError) {
                return Promise.reject(new Error('the corporate network is down'));
            }

            return Promise.resolve({
                ok: next.status >= 200 && next.status < 300,
                status: next.status,
                json: function () { return Promise.resolve(next.body); }
            });
        },
        document: {
            readyState: 'complete',
            getElementById: function (id) {
                if (id === 'clocking-button') { return button; }
                if (id === 'clocking-message') { return message; }
                return null;
            },
            addEventListener: function () { }
        }
    };
    sandbox.window = sandbox;

    const context = vm.createContext(sandbox);
    vm.runInContext(source, context, { filename: scriptPath });

    async function flush() {
        await new Promise(function (resolveFlush) { setImmediate(resolveFlush); });
    }

    async function advance(ms) {
        nowMs += ms;
        for (;;) {
            const due = timers.filter(function (timer) { return timer.due <= nowMs; })
                .sort(function (a, b) { return a.due - b.due; })[0];
            if (!due) {
                break;
            }

            timers.splice(timers.indexOf(due), 1);
            due.fn();
            await flush();
        }

        await flush();
    }

    return {
        store: store,
        message: message,
        button: button,
        fetchCalls: fetchCalls,
        timers: timers,
        now: function () { return nowMs; },
        flush: flush,
        advance: advance,
        setFallback: function (response) { fallback = response; },
        pending: function () {
            const raw = store.get(STORAGE_KEY);
            return raw ? JSON.parse(raw) : null;
        }
    };
}

const scenarios = [];

async function scenario(name, run) {
    try {
        await run();
        scenarios.push({ name: name, passed: true, error: null });
    } catch (error) {
        scenarios.push({ name: name, passed: false, error: String((error && error.stack) || error) });
    }
}

await scenario('a press is held in localStorage and confirmed with the Madrid time', async function () {
    const page = createClockPage({ responses: [accepted()] });

    page.button.click();

    const pending = page.pending();
    assert.ok(pending, 'the press must be held in localStorage at the moment of the press (AC-005)');
    assert.equal(pending.kind, 'ClockIn');
    assert.equal(pending.pressedAtUtc, '2026-06-22T06:02:00.000Z', 'the press time, not the receipt time');
    assert.equal(pending.idempotencyKey.length, 36);

    await page.flush();

    assert.equal(page.pending(), null, 'a delivered press is cleared from localStorage');
    assert.equal(page.message.textContent, 'Recorded at 08:02 (Europe/Madrid)');
    assert.equal(page.button.disabled, false);
});

await scenario('an offline press is retried with the same key and the same press timestamp', async function () {
    const page = createClockPage({ responses: [offline(), offline(), accepted()] });

    page.button.click();
    await page.flush();
    assert.equal(page.message.textContent, 'No connection. Retrying your clocking.');
    assert.equal(page.pending() !== null, true, 'the press stays held while the network is down');

    await page.advance(5000);
    await page.advance(5000);

    assert.equal(page.fetchCalls.length, 3);
    const keys = new Set(page.fetchCalls.map(function (call) { return call.body.idempotencyKey; }));
    const stamps = new Set(page.fetchCalls.map(function (call) { return call.body.pressedAtUtc; }));
    assert.equal(keys.size, 1, 'every retry carries the same idempotency key');
    assert.equal(stamps.size, 1, 'every retry carries the same press timestamp');
    assert.equal(page.pending(), null);
    assert.equal(page.message.textContent, 'Recorded at 08:02 (Europe/Madrid)');
});

await scenario('the retry window expires to the report it to HR message', async function () {
    const page = createClockPage();
    page.setFallback(offline());

    page.button.click();
    await page.flush();
    const startedAt = page.now();

    for (let step = 0; step < 70 && page.timers.length > 0; step++) {
        await page.advance(5000);
    }

    assert.equal(page.message.textContent, 'The clocking could not be sent within 5 minutes. Report it to HR.');
    assert.equal(page.pending(), null);
    assert.equal(page.timers.length, 0, 'the browser stops retrying after 5 minutes');
    assert.ok(page.now() - startedAt >= 300000, 'the window is 5 minutes');
    assert.ok(page.fetchCalls.length <= 62, 'the retry stops after 5 minutes; attempts=' + page.fetchCalls.length);
});

await scenario('a pending press restored on the next page load is delivered with the same key and timestamp', async function () {
    const seed = {
        kind: 'ClockIn',
        endpoint: '/api/clocking/press',
        pressedAtUtc: '2026-06-22T06:00:00.000Z',
        idempotencyKey: '11111111-1111-4111-8111-111111111111',
        firstAttemptUtc: PRESS_NOW_MS - 30000
    };

    const page = createClockPage({ seed: seed, responses: [accepted('2026-06-22T06:00:00.000Z')] });
    await page.flush();

    assert.equal(page.fetchCalls.length, 1);
    assert.equal(page.fetchCalls[0].body.idempotencyKey, seed.idempotencyKey);
    assert.equal(page.fetchCalls[0].body.pressedAtUtc, seed.pressedAtUtc);
    assert.equal(page.pending(), null);
    assert.equal(page.message.textContent, 'Recorded at 08:00 (Europe/Madrid)');
    assert.equal(page.button.disabled, false);
});

await scenario('a permanent 4xx refusal is not retried and clears the pending press', async function () {
    const page = createClockPage({
        responses: [refused(409, 'A ClockOut requires a ClockIn on the same calendar date (CON-001).')]
    });

    page.button.click();
    await page.flush();

    assert.equal(page.fetchCalls.length, 1, 'a refused press is posted once');
    assert.equal(page.timers.length, 0, 'a refused press is never retried');
    assert.equal(page.pending(), null, 'the refused press is cleared from localStorage');
    assert.equal(page.message.textContent, 'A ClockOut requires a ClockIn on the same calendar date (CON-001).');
    assert.equal(page.button.disabled, false);
});

await scenario('a 5xx answer is retried like a network failure', async function () {
    const page = createClockPage({ responses: [{ status: 503, body: { error: 'unavailable' } }, accepted()] });

    page.button.click();
    await page.flush();

    assert.equal(page.message.textContent, 'No connection. Retrying your clocking.');
    assert.equal(page.timers.length, 1);

    await page.advance(5000);

    assert.equal(page.fetchCalls.length, 2);
    assert.equal(page.message.textContent, 'Recorded at 08:02 (Europe/Madrid)');
    assert.equal(page.pending(), null);
});

process.stdout.write(JSON.stringify({ scenarios: scenarios }, null, 2) + '\n');
process.exitCode = scenarios.every(function (entry) { return entry.passed; }) ? 0 : 1;
