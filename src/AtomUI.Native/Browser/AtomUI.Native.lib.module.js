const editors = new WeakMap();
let synchronousQueue = false;
let active = false;
let generation = 0;
let domKey = false;

export async function onRuntimeReady(runtime) {
    if (globalThis.atomuiNativeBrowserInput) {
        return;
    }

    const { InputHelper, InputQueue } = await import('./_content/Avalonia.Browser/avalonia.js');
    const exports = await runtime.getAssemblyExports('Avalonia.Browser.dll');
    const commit = exports?.Avalonia?.Browser?.Interop?.InputHelper?.OnCompositionEnd;
    if (typeof commit !== 'function' ||
        typeof InputQueue?.attach !== 'function' ||
        typeof InputQueue?.postKey !== 'function' ||
        typeof InputQueue?.flush !== 'function' ||
        typeof InputHelper?.subscribeInputEvents !== 'function' ||
        typeof InputHelper?.clearInput !== 'function') {
        return;
    }

    const attach = InputQueue.attach;
    InputQueue.attach = function (address, threadingEnabled) {
        attach.call(this, address, threadingEnabled);
        synchronousQueue = threadingEnabled === false;
    };

    const subscribe = InputHelper.subscribeInputEvents;
    InputHelper.subscribeInputEvents = function (host, topLevelId) {
        const input = host.querySelector(':scope > input.avalonia-input-element');
        if (!input || !synchronousQueue) {
            return subscribe.call(this, host, topLevelId);
        }

        // Target listeners run before Avalonia's listeners on the containing host.
        const controller = new AbortController();
        const options = { signal: controller.signal };
        const state = { composing: false, pairedEnd: null, generation };
        editors.set(input, state);

        input.addEventListener('compositionstart', () => {
            if (isActive(state)) {
                state.composing = true;
                state.pairedEnd = null;
            }
        }, options);

        input.addEventListener('compositionend', event => {
            if (!isActive(state)) {
                return;
            }
            if (!state.composing) {
                // A preceding insertText already committed this composition.
                event.stopPropagation();
                return;
            }

            state.composing = false;
            if (event.data) {
                const paired = state.pairedEnd = { text: event.data };
                setTimeout(() => {
                    if (state.pairedEnd === paired) {
                        state.pairedEnd = null;
                    }
                }, 0);
            }
        }, options);

        input.addEventListener('input', event => {
            if (!isActive(state) || !input.matches(':focus') || event.isComposing ||
                event.inputType !== 'insertText' || !event.data) {
                return;
            }

            const paired = state.pairedEnd;
            state.pairedEnd = null;
            if (paired?.text === event.data) {
                return;
            }

            state.composing = false;
            InputQueue.flush();
            void commit(topLevelId, event.timeStamp, event.data);
        }, options);

        input.addEventListener('blur', event => {
            if (isActive(state) && state.composing) {
                InputQueue.flush();
                void commit(topLevelId, event.timeStamp, '');
            }
            reset(state);
        }, options);

        const unsubscribe = subscribe.call(this, host, topLevelId);
        return () => {
            controller.abort();
            editors.delete(input);
            unsubscribe();
        };
    };

    const clearInput = InputHelper.clearInput;
    InputHelper.clearInput = function (input) {
        reset(editors.get(input));
        clearInput.call(this, input);
    };

    const postKey = InputQueue.postKey;
    InputQueue.postKey = function (type, id, event) {
        const state = editors.get(event.target);
        if (!isActive(state)) {
            return postKey.call(this, type, id, event);
        }
        if (event.isComposing || state.composing) {
            return false;
        }

        const previous = domKey;
        domKey = event.type === 'keydown';
        if (domKey) {
            state.pairedEnd = null;
        }
        try {
            return postKey.call(this, type, id, event);
        } finally {
            domKey = previous;
        }
    };

    globalThis.atomuiNativeBrowserInput = {
        get canActivate() { return synchronousQueue && !active; },
        get ownsDomText() { return active && domKey; },
        set active(value) {
            active = value;
            generation++;
        }
    };
}

function reset(state) {
    if (state) {
        state.composing = false;
        state.pairedEnd = null;
        state.generation = generation;
    }
}

function isActive(state) {
    if (!active || !state) {
        return false;
    }
    if (state.generation !== generation) {
        reset(state);
    }
    return true;
}
