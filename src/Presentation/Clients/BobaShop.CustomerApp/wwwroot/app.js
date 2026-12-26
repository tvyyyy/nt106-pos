import {start} from './shared/auth.js';
import {call} from './shared/bridge.js';

const get = id => document.getElementById(id);
const money = new Intl.NumberFormat('vi-VN', {style:'currency',currency:'VND'});
const catalog = get('catalog'), tabs = get('tabs'), modal = get('choose');
let items = [], category = 0, revision = 0, notice, timer;

function element(tag, text, className) {
  const node = document.createElement(tag);
  if (text != null) node.textContent = text;
  if (className) node.className = className;
  return node;
}
function button(text, fn) {
  const node = element('button', text);
  node.onclick = async () => {
    try { await fn(); } catch (ex) { warn(ex); }
  };
  return node;
}
function warn(ex) {
  const alert = get('alert');
  alert.textContent = ex.message;
  alert.hidden = false;
  clearTimeout(notice);
  notice = setTimeout(() => alert.hidden = true, 4500);
}
function photo(item) {
  const image = element('img');
  image.alt = '';
  image.loading = 'lazy';
  image.src = item?.image ? 'products/' + encodeURIComponent(item.image) : 'shared/logo.png';
  image.onerror = () => { image.onerror = null; image.src = 'shared/logo.png'; };
  return image;
}
function renderBill(bill) {
  get('count').textContent = '(' + bill.totalQuantity + ')';
  get('total').textContent = money.format(bill.selectedSubtotal);
  get('checkout').disabled = !bill.items.some(i => i.isSelected);
  const lines = get('lines');
  lines.replaceChildren();
  if (!bill.items.length) lines.append(element('p','Chọn một món để bắt đầu.','empty'));
  bill.items.forEach((item,index) => {
    const change = async action => renderBill(await call('change',{index,action}));
    const row = element('div',null,'row');
    const check = element('input');
    check.type = 'checkbox';
    check.checked = item.isSelected;
    check.setAttribute('aria-label','Chọn ' + item.productName);
    check.onchange = () => change('toggle').catch(ex => { check.checked = item.isSelected; warn(ex); });
    const info = element('div');
    const step = element('div',null,'step');
    step.append(button('−',() => change('minus')),element('span',item.quantity),button('+',() => change('plus')));
    info.append(element('strong',item.productName),
      element('p', 'Cỡ ' + item.size + ', ' + item.sugarLevel + ' đường, ' + item.iceLevel + ' đá'),step);
    row.append(check,photo(items.find(p => p.productId === item.productID)),info,element('b',money.format(item.totalPrice)));
    lines.append(row);
  });
}

function choose(item) {
  get('name').textContent = item.productName;
  get('description').textContent = item.description || '';
  const options = {id:item.productId,size:'S',sugar:'100%',ice:'100%',quantity:1};
  const choices = get('choices');
  choices.replaceChildren();
  for (const [key,label,values] of [
    ['size','Cỡ',['S','M','L']],['sugar','Đường',['0%','50%','70%','100%']],['ice','Đá',['0%','50%','70%','100%']]
  ]) {
    const group = element('div',null,'group');
    group.append(element('strong',label));
    for (const value of values) {
      const option = button(value,() => {
        options[key] = value;
        for (const sibling of group.querySelectorAll('button')) sibling.setAttribute('aria-pressed',sibling === option);
      });
      option.setAttribute('aria-pressed',options[key] === value);
      group.append(option);
    }
    choices.append(group);
  }
  const quantity = element('span',1);
  const count = element('div',null,'group');
  count.append(element('strong','Số ly'),button('−',() => {
    if (options.quantity > 1) quantity.textContent = --options.quantity;
  }),quantity,button('+',() => {
    if (options.quantity < 99) quantity.textContent = ++options.quantity;
  }));
  choices.append(count);
  for (const action of ['add','details']) get(action).onclick = async () => {
    modal.close();
    try {
      renderBill(await call(action,options));
      if (action === 'add' && !matchMedia('(prefers-reduced-motion: reduce)').matches)
        get('count').animate([{transform:'scale(1.3)'},{transform:'scale(1)'}],{duration:220});
    } catch (ex) { warn(ex); }
  };
  modal.showModal();
}
get('close').onclick = () => modal.close();

function render(list) {
  catalog.replaceChildren();
  if (!list.length) catalog.append(element('p',items.length ? 'Không tìm thấy món phù hợp.' : 'Chưa có món đang bán.','empty'));
  for (const item of list) {
    const card = button('',() => choose(item));
    card.className = 'drink';
    const caption = element('div');
    caption.append(element('strong',item.productName),element('p',money.format(item.price)));
    card.append(photo(item),caption,element('span','+'));
    catalog.append(card);
  }
}
async function filter() {
  const current = ++revision;
  try {
    const ids = new Set(await call('filter',{query:get('query').value,category}));
    if (current === revision) render(items.filter(i => ids.has(i.productId)));
  } catch (ex) { warn(ex); }
}
get('query').oninput = () => {
  clearTimeout(timer);
  timer = setTimeout(filter,120);
};
async function load() {
  const current = ++revision;
  catalog.replaceChildren(...Array.from({length:6},() => element('div',null,'skeleton')));
  tabs.replaceChildren();
  get('query').disabled = true;
  get('query').value = '';
  category = 0;
  try {
    const menu = await call('menu');
    if (current !== revision) return;
    items = menu.items;
    for (const group of [{categoryId:0,categoryName:'Tất cả'},...menu.categories]) {
      const tab = button(group.categoryName,async () => {
        category = group.categoryId;
        for (const other of tabs.children) other.setAttribute('aria-pressed',other === tab);
        tab.scrollIntoView({inline:'nearest',block:'nearest'});
        await filter();
      });
      tab.setAttribute('aria-pressed',group.categoryId === category);
      tabs.append(tab);
    }
    render(items);
    renderBill(menu.bill);
    get('query').disabled = false;
  } catch (ex) {
    catalog.replaceChildren(element('p',ex.message,'empty'),button('Thử lại',load));
  }
}
get('menu').onclick = load;
for (const item of document.querySelectorAll('[data-open]')) {
  item.onclick = async () => {
    item.disabled = true;
    try { renderBill(await call(item.dataset.open)); }
    catch (ex) { warn(ex); }
    finally { item.disabled = false; }
  };
}
get('logout').onclick = async () => {
  try {
    await call('logout');
    ++revision;
    clearTimeout(timer);
    items = [];
    get('store').hidden = true;
    get('auth').hidden = false;
    get('alert').hidden = true;
    renderBill({totalQuantity:0,selectedSubtotal:0,items:[]});
  } catch (ex) { warn(ex); }
};
start(false, async user => {
  get('profile').textContent = user.fullName || 'Hồ sơ';
  get('auth').hidden = true;
  get('store').hidden = false;
  await load();
});
