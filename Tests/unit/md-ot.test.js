import fs from 'node:fs';
import vm from 'node:vm';

function loadMdOt() {
  const source = fs.readFileSync('js/md-ot.js', 'utf8');
  vm.runInThisContext(source, { filename: 'js/md-ot.js' });
  return window.MdOt;
}

function rng(seed) {
  let s = seed >>> 0;
  return () => {
    s = (s * 1664525 + 1013904223) >>> 0;
    return s / 4294967296;
  };
}

function randomText(next, alphabet, len) {
  let out = '';
  for (let i = 0; i < len; i += 1) out += alphabet[Math.floor(next() * alphabet.length)];
  return out;
}

function mutate(next, doc, alphabet) {
  const pos = Math.floor(next() * (doc.length + 1));
  const mode = Math.floor(next() * 3);
  if (mode === 0) {
    return doc.slice(0, pos) + alphabet[Math.floor(next() * alphabet.length)] + doc.slice(pos);
  }
  if (mode === 1 && doc.length > 0) {
    const delPos = Math.min(pos, doc.length - 1);
    const len = Math.min(1 + Math.floor(next() * 2), doc.length - delPos);
    return doc.slice(0, delPos) + doc.slice(delPos + len);
  }
  const cutPos = Math.min(pos, doc.length);
  const cutLen = Math.min(Math.floor(next() * 3), doc.length - cutPos);
  const removed = doc.slice(0, cutPos) + doc.slice(cutPos + cutLen);
  const insertPos = Math.min(pos, removed.length);
  return removed.slice(0, insertPos) + alphabet[Math.floor(next() * alphabet.length)] + removed.slice(insertPos);
}

describe('MdOt text operations', () => {
  const MdOt = loadMdOt();

  it('diff and apply round-trip random texts', () => {
    const next = rng(20261220);
    const alphabet = 'ab \n中';
    for (let t = 0; t < 300; t += 1) {
      const a = randomText(next, alphabet, Math.floor(next() * 12));
      const b = randomText(next, alphabet, Math.floor(next() * 12));
      expect(MdOt.apply(a, MdOt.diff(a, b))).toBe(b);
    }
  });

  it('transform converges for concurrent inserts at the same position', () => {
    const doc = 'abc';
    const a = MdOt.diff(doc, 'aXbc');
    const b = MdOt.diff(doc, 'aYbc');
    const [ap, bp] = MdOt.transform(a, b);
    const r1 = MdOt.apply(MdOt.apply(doc, a), bp);
    const r2 = MdOt.apply(MdOt.apply(doc, b), ap);
    expect(r1).toBe(r2);
    expect(r1).toBe('aXYbc');
  });

  it('transform converges for random concurrent edits', () => {
    const next = rng(1216);
    const alphabet = 'abc 中';
    for (let t = 0; t < 500; t += 1) {
      const doc = randomText(next, alphabet, 1 + Math.floor(next() * 9));
      const a = MdOt.diff(doc, mutate(next, doc, alphabet));
      const b = MdOt.diff(doc, mutate(next, doc, alphabet));
      const [ap, bp] = MdOt.transform(a, b);
      const r1 = MdOt.apply(MdOt.apply(doc, a), bp);
      const r2 = MdOt.apply(MdOt.apply(doc, b), ap);
      expect(r1).toBe(r2);
    }
  });

  it('normalizes trailing retain and rejects overrun', () => {
    expect(MdOt.apply('abcde', MdOt.normalize([2], 5))).toBe('abcde');
    expect(MdOt.normalize([-6], 5)).toBeNull();
  });

  it('server-compatible wire format applies', () => {
    expect(MdOt.apply('abcdef', [2, -1, 'X', 3])).toBe('abXdef');
    expect(MdOt.isNoop([5])).toBe(true);
    expect(MdOt.isNoop(['x'])).toBe(false);
  });
});
