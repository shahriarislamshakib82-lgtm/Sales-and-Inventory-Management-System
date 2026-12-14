// POS Cart State
const posCart = {};
let taxRate = 0;

function initPOS(tax) {
    taxRate = parseFloat(tax) || 0;
}

// Add product to cart by id, name, price, stock
function posAddProduct(id, name, price, stock, imageUrl) {
    id = String(id);
    if (posCart[id]) {
        if (posCart[id].qty >= stock) { showPosMsg('Max stock reached for ' + name, 'error'); return; }
        posCart[id].qty++;
    } else {
        posCart[id] = { name, price: parseFloat(price), qty: 1, stock: parseInt(stock), discount: 0, imageUrl };
    }
    renderPosCart();
}

function posChangeQty(id, delta) {
    id = String(id);
    if (!posCart[id]) return;
    posCart[id].qty = Math.max(1, Math.min(posCart[id].qty + delta, posCart[id].stock));
    renderPosCart();
}

function posRemove(id) {
    delete posCart[String(id)];
    renderPosCart();
}

function renderPosCart() {
    const container = document.getElementById('posCartItems');
    const entries = Object.entries(posCart);
    if (!container) return;

    if (entries.length === 0) {
        container.innerHTML = '<div style="text-align:center;padding:2rem;color:#94a3b8;"><i class="bi bi-cart3" style="font-size:2rem;display:block;margin-bottom:.5rem;"></i>Cart is empty</div>';
        updatePosTotals(0, 0, 0);
        return;
    }

    let html = '';
    let subtotal = 0;
    for (const [id, item] of entries) {
        const lineTotal = item.price * item.qty - item.discount;
        subtotal += lineTotal;
        html += `
        <div class="pos-cart-item" data-id="${id}">
            <div class="pos-cart-img">
                ${item.imageUrl ? `<img src="${item.imageUrl}" style="width:36px;height:36px;border-radius:6px;object-fit:cover;">` : `<div style="width:36px;height:36px;border-radius:6px;background:#e2e8f0;display:flex;align-items:center;justify-content:center;font-weight:700;color:#64748b;font-size:.8rem;">${item.name[0]}</div>`}
            </div>
            <div style="flex:1;min-width:0;">
                <div style="font-weight:600;font-size:.85rem;color:#1e293b;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">${item.name}</div>
                <div style="font-size:.78rem;color:#64748b;">৳${item.price.toFixed(2)} each</div>
            </div>
            <div style="display:flex;align-items:center;gap:.3rem;flex-shrink:0;">
                <button onclick="posChangeQty('${id}',-1)" style="width:24px;height:24px;border:1px solid #e2e8f0;background:#f8fafc;border-radius:5px;cursor:pointer;font-weight:700;">−</button>
                <span style="min-width:22px;text-align:center;font-size:.85rem;font-weight:600;">${item.qty}</span>
                <button onclick="posChangeQty('${id}',1)" style="width:24px;height:24px;border:1px solid #e2e8f0;background:#f8fafc;border-radius:5px;cursor:pointer;font-weight:700;">+</button>
                <button onclick="posRemove('${id}')" style="width:24px;height:24px;border:none;background:none;color:#ef4444;cursor:pointer;font-size:.9rem;"><i class="bi bi-x-lg"></i></button>
            </div>
            <div style="min-width:60px;text-align:right;font-weight:700;font-size:.88rem;color:#1e293b;">৳${lineTotal.toFixed(2)}</div>
        </div>`;
    }
    container.innerHTML = html;

    const discount = parseFloat(document.getElementById('posDiscount')?.value || 0) || 0;
    const taxAmt = (subtotal - discount) * taxRate / 100;
    const total = subtotal - discount + taxAmt;
    updatePosTotals(subtotal, taxAmt, total);
}

function updatePosTotals(subtotal, tax, total) {
    const set = (id, val) => { const el = document.getElementById(id); if (el) el.textContent = '৳' + val.toFixed(2); };
    set('posSubtotal', subtotal);
    set('posTax', tax);
    set('posTotal', total);
    calcChange();
}

function calcChange() {
    const totalEl = document.getElementById('posTotal');
    const paidEl  = document.getElementById('posAmountPaid');
    const changeEl = document.getElementById('posChange');
    if (!totalEl || !paidEl || !changeEl) return;
    const total = parseFloat(totalEl.textContent.replace('৳','')) || 0;
    const paid  = parseFloat(paidEl.value) || 0;
    const change = paid - total;
    changeEl.textContent = '৳' + Math.max(0, change).toFixed(2);
    changeEl.style.color = change >= 0 ? '#10b981' : '#ef4444';
}

async function posCheckout() {
    const entries = Object.entries(posCart);
    if (entries.length === 0) { showPosMsg('Cart is empty', 'error'); return; }

    const discount = parseFloat(document.getElementById('posDiscount')?.value || 0) || 0;
    const amountPaid = parseFloat(document.getElementById('posAmountPaid')?.value || 0) || 0;
    const paymentMethod = parseInt(document.getElementById('posPaymentMethod')?.value || 1);

    const payload = {
        items: entries.map(([id, item]) => ({ productId: parseInt(id), quantity: item.qty, discount: item.discount })),
        paymentMethod,
        amountPaid
    };

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    const btn = document.getElementById('posCheckoutBtn');
    if (btn) { btn.disabled = true; btn.textContent = 'Processing...'; }

    try {
        const res = await fetch('/POS/Checkout', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
            body: JSON.stringify(payload)
        });
        if (!res.ok) { const e = await res.json().catch(()=>({message:'Checkout failed'})); showPosMsg(e.message || 'Checkout failed', 'error'); return; }
        const data = await res.json();
        location.href = data.redirect;
    } catch(e) {
        showPosMsg('Network error. Please try again.', 'error');
    } finally {
        if (btn) { btn.disabled = false; btn.textContent = 'Checkout'; }
    }
}

function showPosMsg(msg, type) {
    const w = document.getElementById('jsToastWrap');
    if (!w) { alert(msg); return; }
    const d = document.createElement('div');
    d.className = 'toast-item ' + (type || 'success');
    d.innerHTML = `<i class="bi bi-${type==='error'?'exclamation-triangle-fill':'check-circle-fill'}"></i>${msg}`;
    w.appendChild(d);
    setTimeout(() => d.remove(), 4000);
}

// Barcode scanner: auto-submit after ~300ms pause
let barcodeBuffer = '', barcodeTimer = null;
document.addEventListener('keydown', e => {
    const active = document.activeElement;
    const isInput = active && (active.tagName === 'INPUT' || active.tagName === 'TEXTAREA');
    if (isInput && active.id !== 'barcodeInput') return;
    if (e.key === 'Enter' && barcodeBuffer.length > 3) {
        lookupBarcode(barcodeBuffer);
        barcodeBuffer = '';
        clearTimeout(barcodeTimer);
        return;
    }
    if (e.key.length === 1) {
        barcodeBuffer += e.key;
        clearTimeout(barcodeTimer);
        barcodeTimer = setTimeout(() => { barcodeBuffer = ''; }, 300);
    }
});

async function lookupBarcode(barcode) {
    const res = await fetch('/POS/FindByBarcode?barcode=' + encodeURIComponent(barcode));
    if (!res.ok) { showPosMsg('Product not found: ' + barcode, 'error'); return; }
    const p = await res.json();
    posAddProduct(p.id, p.name, p.salePrice, p.stockQuantity, null);
}
