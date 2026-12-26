let nextId = 0;
const requests = new Map();
const events = new EventTarget();

window.chrome.webview.addEventListener('message', ({data}) => {
  if (data.id === 0) {
    events.dispatchEvent(new CustomEvent(data.type, {detail: data.payload}));
    return;
  }
  const request = requests.get(data.id);
  if (!request) return;
  requests.delete(data.id);
  if (data.ok) request.resolve(data.data);
  else request.reject(new Error(data.error));
});

export function call(type, payload = {}) {
  return new Promise((resolve, reject) => {
    const id = ++nextId;
    requests.set(id, {resolve, reject});
    window.chrome.webview.postMessage({id, type, payload});
  });
}

export function on(type, listener) {
  events.addEventListener(type, event => listener(event.detail));
}
