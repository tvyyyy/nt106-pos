import {call, on} from './bridge.js';

const labels = {
  name: ['Họ và tên', 'Nguyễn Minh An', 'text', 100],
  phone: ['Số điện thoại', 'Số điện thoại của bạn', 'tel', 11],
  email: ['Email', 'ban@example.com', 'email', 150],
  password: ['Mật khẩu', 'Nhập mật khẩu', 'password', 1024],
  otp: ['Mã xác nhận', '6 chữ số trong email', 'text', 6]
};
const pages = {
  login: ['Đăng nhập', 'Đăng nhập', ['email','password']],
  register: ['Tạo tài khoản', 'Đăng ký', ['name','email','phone','password']],
  forgot: ['Quên mật khẩu', 'Gửi mã xác nhận', ['email']],
  reset: ['Đặt lại mật khẩu', 'Đổi mật khẩu', ['email','otp','password']]
};

export function start(admin, signedIn) {
  const get = id => document.getElementById(id);
  const form = document.querySelector('form');
  const fields = get('fields'), submit = get('submit'), remember = get('remember');
  const message = get('message'), toggle = get('switch');
  let mode, saved = '', busy = false;

  function draw(page, note = '', email = form.elements.email?.value ?? saved) {
    mode = page;
    const [heading, action, names] = pages[page];
    form.querySelector('h1').textContent = heading;
    fields.replaceChildren();
    for (const key of names) {
      const [caption, hint, type, maxLength] = labels[key];
      const label = document.createElement('label');
      label.textContent = caption;
      const input = document.createElement('input');
      Object.assign(input, {name:key, type, placeholder:hint, maxLength, autocomplete:'off'});
      if (key === 'email') input.value = email;
      if (key === 'password' && page !== 'login') input.placeholder = 'Từ 8 ký tự, có chữ hoa, thường, số và ký hiệu';
      label.append(input);
      fields.append(label);
    }
    get('options').hidden = page !== 'login';
    if (toggle) toggle.textContent = page === 'login' ? 'Tạo tài khoản' : 'Về đăng nhập';
    submit.textContent = action;
    submit.disabled = false;
    message.textContent = note;
    if (remember && page === 'login') {
      remember.checked = Boolean(saved && email === saved);
      form.elements.email.oninput = refreshHint;
      refreshHint();
    }
    form.getAnimations().forEach(a => a.cancel());
    if (!matchMedia('(prefers-reduced-motion: reduce)').matches)
      form.animate([{opacity:0,transform:'translateY(6px)'},{opacity:1,transform:'none'}], {duration:190});
  }

  function refreshHint() {
    form.elements.password.placeholder = saved && remember.checked && form.elements.email.value === saved
      ? 'Đã lưu trên máy này' : 'Nhập mật khẩu';
  }
  if (remember) remember.onchange = async () => {
    if (!remember.checked) {
      saved = '';
      try { await call('forget'); } catch (ex) { message.textContent = ex.message; }
    }
    if (mode === 'login') refreshHint();
  };
  if (toggle) toggle.onclick = () => draw(mode === 'login' ? 'register' : 'login');
  get('forgot').onclick = () => {
    if (admin) message.textContent = 'Vui lòng liên hệ quản trị viên hệ thống để đặt lại mật khẩu.';
    else draw('forgot');
  };
  form.onsubmit = async event => {
    event.preventDefault();
    if (busy) return;
    busy = true;
    const input = Object.fromEntries(new FormData(form));
    if (mode === 'login') input.remember = Boolean(remember?.checked);
    message.textContent = '';
    submit.textContent = 'Đang xử lý…';
    for (const control of get('auth').querySelectorAll('button,input')) control.disabled = true;
    try {
      const result = await call(mode, input);
      if (mode === 'login') {
        form.elements.password.value = '';
        saved = input.remember ? input.email : '';
        if (remember) refreshHint();
        await signedIn(result);
      } else if (mode === 'forgot') draw('reset', 'Kiểm tra email và thư rác để lấy mã xác nhận.');
      else {
        if (mode === 'reset' && input.email === saved) saved = '';
        draw('login', mode === 'register' ? 'Đã tạo tài khoản. Mời bạn đăng nhập.' : 'Đã đổi mật khẩu.');
      }
    } catch (ex) { message.textContent = ex.message; }
    finally {
      busy = false;
      for (const control of get('auth').querySelectorAll('button,input')) control.disabled = false;
      submit.textContent = pages[mode][1];
    }
  };
  on('logout', () => draw('login'));
  draw('login');
  if (!admin) call('remembered').then(({email}) => {
    if (email && mode === 'login' && !busy && !form.elements.email.value && !form.elements.password.value) {
      saved = email;
      draw('login','',email);
    }
  }).catch(() => { message.textContent = 'Không đọc được thông tin đã lưu. Vui lòng đăng nhập lại.'; });
}
