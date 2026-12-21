/*
 * Clocking page-level script — CLS-011 ClockingPressScript, COMP-001 (CON-012, AC-005, SS-08).
 *
 * Plain browser APIs only: no client-side framework and no client-side router (CON-012).
 * On a press the script stamps the press time and generates a UUID v4 idempotency key, holds
 * the press in localStorage and retries the POST for up to 5 minutes with the same timestamp
 * and the same key. The server accepts the client timestamp and rejects a duplicate by key,
 * so a retry never records a second clocking (AC-005, CON-001, R008).
 *
 * The answer is branched by its class (Implementation Model#F8): a 4xx answer is the server's
 * decision on this press and is permanent — the pending press is cleared, the server message
 * is shown once and nothing is retried; only a network failure or a 5xx answer enters the
 * five-minute retry window that ends with the notice to report the clocking to HR.
 */
(function () {
    'use strict';

    var STORAGE_KEY = 'portal.clocking.pendingPress';
    var RETRY_INTERVAL_MS = 5000;
    var RETRY_WINDOW_MS = 5 * 60 * 1000;

    function readPending() {
        try {
            var raw = window.localStorage.getItem(STORAGE_KEY);
            return raw ? JSON.parse(raw) : null;
        } catch (error) {
            return null;
        }
    }

    function writePending(press) {
        try {
            window.localStorage.setItem(STORAGE_KEY, JSON.stringify(press));
        } catch (error) {
            /* storage unavailable — the press is still attempted once */
        }
    }

    function clearPending() {
        try {
            window.localStorage.removeItem(STORAGE_KEY);
        } catch (error) {
            /* storage unavailable */
        }
    }

    function newIdempotencyKey() {
        if (window.crypto && typeof window.crypto.randomUUID === 'function') {
            return window.crypto.randomUUID();
        }

        var bytes = new Uint8Array(16);
        window.crypto.getRandomValues(bytes);
        bytes[6] = (bytes[6] & 0x0f) | 0x40;
        bytes[8] = (bytes[8] & 0x3f) | 0x80;

        var hex = [];
        for (var i = 0; i < bytes.length; i++) {
            hex.push(('0' + bytes[i].toString(16)).slice(-2));
        }

        return hex.slice(0, 4).join('') + '-' + hex.slice(4, 6).join('') + '-' +
            hex.slice(6, 8).join('') + '-' + hex.slice(8, 10).join('') + '-' +
            hex.slice(10, 16).join('');
    }

    function showMessage(text) {
        var target = document.getElementById('clocking-message');
        if (target) {
            target.textContent = text;
        }
    }

    function formatMadrid(utcIso) {
        return new Date(utcIso).toLocaleTimeString('en-GB', {
            timeZone: 'Europe/Madrid',
            hour: '2-digit',
            minute: '2-digit'
        });
    }

    function readServerMessage(response) {
        try {
            return response.json().then(function (body) {
                return body && typeof body.error === 'string' && body.error ? body.error : null;
            }, function () {
                return null;
            });
        } catch (error) {
            return Promise.resolve(null);
        }
    }

    function postPress(press) {
        return window.fetch(press.endpoint, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                kind: press.kind,
                pressedAtUtc: press.pressedAtUtc,
                idempotencyKey: press.idempotencyKey
            })
        }).then(function (response) {
            if (response.ok) {
                return response.json().then(function (recorded) {
                    return { outcome: 'recorded', recorded: recorded };
                });
            }

            /** 4xx: the server refused this press (400 malformed, 403, 409 CON-001) — permanent. */
            if (response.status >= 400 && response.status < 500) {
                return readServerMessage(response).then(function (message) {
                    return { outcome: 'refused', status: response.status, message: message };
                });
            }

            /** 5xx: the server could not answer — the retry window applies. */
            return { outcome: 'transient', status: response.status };
        }, function () {
            /** the corporate network is down — the retry window applies (AC-005). */
            return { outcome: 'transient', offline: true };
        });
    }

    function deliver(press, onDone) {
        postPress(press).then(function (answer) {
            if (answer.outcome === 'recorded') {
                clearPending();
                showMessage('Recorded at ' + formatMadrid(answer.recorded.recordedAtUtc) + ' (Europe/Madrid)');
                onDone();
                return;
            }

            if (answer.outcome === 'refused') {
                clearPending();
                showMessage(answer.message || 'The clocking was refused by the server.');
                onDone();
                return;
            }

            if (Date.now() - press.firstAttemptUtc >= RETRY_WINDOW_MS) {
                clearPending();
                showMessage('The clocking could not be sent within 5 minutes. Report it to HR.');
                onDone();
                return;
            }

            showMessage('No connection. Retrying your clocking.');
            window.setTimeout(function () {
                deliver(press, onDone);
            }, RETRY_INTERVAL_MS);
        });
    }

    function onButtonPress(button) {
        var press = {
            kind: button.getAttribute('data-clocking-kind'),
            endpoint: button.getAttribute('data-clocking-endpoint'),
            pressedAtUtc: new Date().toISOString(),
            idempotencyKey: newIdempotencyKey(),
            firstAttemptUtc: Date.now()
        };

        writePending(press);
        button.disabled = true;
        deliver(press, function () {
            button.disabled = false;
        });
    }

    function init() {
        var button = document.getElementById('clocking-button');

        if (button) {
            button.addEventListener('click', function () {
                onButtonPress(button);
            });
        }

        var pending = readPending();
        if (!pending) {
            return;
        }

        if (Date.now() - pending.firstAttemptUtc < RETRY_WINDOW_MS) {
            if (button) {
                button.disabled = true;
            }
            deliver(pending, function () {
                if (button) {
                    button.disabled = false;
                }
            });
        } else {
            clearPending();
            showMessage('A previous clocking could not be sent within 5 minutes. Report it to HR.');
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
