// Usage: node extract.js sheet.png outDir name1,name2,...  [mergeRadius] [minArea]
// Splits a transparent sheet into objects: connected alpha components, merged when closer than mergeRadius
// (so pebbles/grass stay with their rock). Objects sorted in reading order (rows by centre y), saved trimmed.
const fs = require('fs'), zlib = require('zlib'), path = require('path');

function decode(buf) {
  let p = 8, w, h, bd, ct, idat = [];
  while (p < buf.length) {
    const len = buf.readUInt32BE(p), type = buf.toString('ascii', p + 4, p + 8), d = buf.slice(p + 8, p + 8 + len);
    if (type === 'IHDR') { w = d.readUInt32BE(0); h = d.readUInt32BE(4); bd = d[8]; ct = d[9]; if (d[12]) throw 'interlaced'; }
    else if (type === 'IDAT') idat.push(d);
    p += 12 + len;
  }
  if (bd !== 8) throw 'bitdepth ' + bd;
  const bpp = { 6: 4, 2: 3, 0: 1, 4: 2 }[ct]; if (!bpp) throw 'colortype ' + ct;
  const raw = zlib.inflateSync(Buffer.concat(idat)), stride = w * bpp, out = Buffer.alloc(w * h * 4);
  let prev = Buffer.alloc(stride), cur = Buffer.alloc(stride);
  for (let y = 0; y < h; y++) {
    const f = raw[y * (stride + 1)], line = raw.slice(y * (stride + 1) + 1, (y + 1) * (stride + 1));
    for (let i = 0; i < stride; i++) {
      const a = i >= bpp ? cur[i - bpp] : 0, b = prev[i], c = i >= bpp ? prev[i - bpp] : 0;
      let v = line[i];
      if (f === 1) v += a; else if (f === 2) v += b; else if (f === 3) v += (a + b) >> 1;
      else if (f === 4) { const pp = a + b - c, pa = Math.abs(pp - a), pb = Math.abs(pp - b), pc = Math.abs(pp - c); v += pa <= pb && pa <= pc ? a : pb <= pc ? b : c; }
      cur[i] = v & 255;
    }
    for (let x = 0; x < w; x++) {
      const o = (y * w + x) * 4, s = x * bpp;
      if (bpp === 4) cur.copy(out, o, s, s + 4);
      else if (bpp === 3) { out[o] = cur[s]; out[o + 1] = cur[s + 1]; out[o + 2] = cur[s + 2]; out[o + 3] = 255; }
      else if (bpp === 2) { out[o] = out[o + 1] = out[o + 2] = cur[s]; out[o + 3] = cur[s + 1]; }
      else { out[o] = out[o + 1] = out[o + 2] = cur[s]; out[o + 3] = 255; }
    }
    [prev, cur] = [cur, prev];
  }
  return { w, h, data: out };
}

const crcTable = new Int32Array(256).map((_, n) => { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; return c; });
function crc(b) { let c = -1; for (const x of b) c = crcTable[(c ^ x) & 255] ^ (c >>> 8); return (c ^ -1) >>> 0; }
function chunk(t, d) { const l = Buffer.alloc(4); l.writeUInt32BE(d.length); const td = Buffer.concat([Buffer.from(t), d]); const c = Buffer.alloc(4); c.writeUInt32BE(crc(td)); return Buffer.concat([l, td, c]); }
function encode(w, h, data) {
  const raw = Buffer.alloc((w * 4 + 1) * h);
  for (let y = 0; y < h; y++) data.copy(raw, y * (w * 4 + 1) + 1, y * w * 4, (y + 1) * w * 4);
  const ih = Buffer.alloc(13); ih.writeUInt32BE(w); ih.writeUInt32BE(h, 4); ih[8] = 8; ih[9] = 6;
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', ih), chunk('IDAT', zlib.deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]);
}

const [sheet, outDir, namesArg, rArg, minArg] = process.argv.slice(2);
const names = namesArg.split(','), R = +(rArg || 8), MIN = +(minArg || 400);
const { w, h, data } = decode(fs.readFileSync(sheet));
const solid = new Uint8Array(w * h);
for (let i = 0; i < w * h; i++) solid[i] = data[i * 4 + 3] > 24 ? 1 : 0;
// dilate by R (separable box) to merge nearby fragments
const tmp = new Uint8Array(w * h), dil = new Uint8Array(w * h);
for (let y = 0; y < h; y++) { let run = 0; for (let x = -R; x < w; x++) { if (x + R < w && solid[y * w + x + R]) run++; if (x - R - 1 >= 0 && solid[y * w + x - R - 1]) run--; if (x >= 0) tmp[y * w + x] = run > 0; } }
for (let x = 0; x < w; x++) { let run = 0; for (let y = -R; y < h; y++) { if (y + R < h && tmp[(y + R) * w + x]) run++; if (y - R - 1 >= 0 && tmp[(y - R - 1) * w + x]) run--; if (y >= 0) dil[y * w + x] = run > 0; } }
const label = new Int32Array(w * h).fill(-1), comps = [];
for (let i = 0; i < w * h; i++) {
  if (!dil[i] || label[i] >= 0) continue;
  const id = comps.length, st = [i]; label[i] = id;
  let x0 = w, y0 = h, x1 = 0, y1 = 0, area = 0;
  while (st.length) {
    const j = st.pop(), x = j % w, y = (j / w) | 0;
    if (solid[j]) { area++; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
    for (const k of [j - 1, j + 1, j - w, j + w]) {
      if (k < 0 || k >= w * h || Math.abs((k % w) - x) > 1) continue;
      if (dil[k] && label[k] < 0) { label[k] = id; st.push(k); }
    }
  }
  comps.push({ id, x0, y0, x1, y1, area });
}
let objs = comps.filter(c => c.area >= MIN && !(c.x0 === 0 || c.y0 === 0 || c.x1 === w - 1 || c.y1 === h - 1) || c.area >= MIN * 20);
objs = objs.filter(c => c.area >= MIN);
// reading order: group into rows by vertical overlap
objs.sort((a, b) => a.y0 - b.y0);
const rows = [];
for (const o of objs) { const r = rows.find(r => o.y0 < r.y1 && o.y1 > r.y0); if (r) { r.items.push(o); r.y0 = Math.min(r.y0, o.y0); r.y1 = Math.max(r.y1, o.y1); } else rows.push({ y0: o.y0, y1: o.y1, items: [o] }); }
const ordered = rows.flatMap(r => r.items.sort((a, b) => a.x0 - b.x0));
console.log(`${path.basename(sheet)}: ${ordered.length} objects`, ordered.map(o => `${o.x1 - o.x0 + 1}x${o.y1 - o.y0 + 1}@${o.x0},${o.y0}`).join(' '));
fs.mkdirSync(outDir, { recursive: true });
ordered.forEach((o, n) => {
  if (n >= names.length || !names[n]) return;
  const pad = 4, X0 = Math.max(0, o.x0 - pad), Y0 = Math.max(0, o.y0 - pad), X1 = Math.min(w - 1, o.x1 + pad), Y1 = Math.min(h - 1, o.y1 + pad);
  const cw = X1 - X0 + 1, chh = Y1 - Y0 + 1, buf = Buffer.alloc(cw * chh * 4);
  for (let y = 0; y < chh; y++) for (let x = 0; x < cw; x++) {
    const si = (Y0 + y) * w + X0 + x;
    if (label[si] !== o.id) continue;
    data.copy(buf, (y * cw + x) * 4, si * 4, si * 4 + 4);
  }
  fs.writeFileSync(path.join(outDir, names[n] + '.png'), encode(cw, chh, buf));
});
