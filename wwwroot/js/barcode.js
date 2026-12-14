let scanBuffer = "";
let scanTimer = null;
document.addEventListener("keydown", async (e) => {
  if (e.key === "Enter" && scanBuffer.length > 3) {
    const code = scanBuffer;
    scanBuffer = "";
    try {
      const res = await fetch(`/POS/FindByBarcode?barcode=${encodeURIComponent(code)}`);
      if (res.ok) {
        const product = await res.json();
        const btn = document.querySelector(`.pos-product[data-id='${product.id}']`);
        btn?.click();
      }
    } catch {}
  } else if (e.key.length === 1) {
    scanBuffer += e.key;
    clearTimeout(scanTimer);
    scanTimer = setTimeout(() => (scanBuffer = ""), 120);
  }
});
