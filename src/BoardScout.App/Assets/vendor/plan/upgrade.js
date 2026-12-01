// The upgrade planner on the Overview board: what fits where, and the board as it would look after a plan.
// Pure functions over the Overview's parts (the same list both the 2D and the 3D board draw), so the plan can be
// tried on any board BoardScout reads. A board BoardScout knows slot by slot (BoardProfiles) also has its free
// slots and shared lanes; on any other board only the parts it can see, and the memory slots, take part.
// Nothing here touches the computer: a plan is a list of moves, replayed over the real parts each time.
(function (root) {
  'use strict';

  // Parts anyone can try, on any board, besides the planner's suggestions: each stands for a kind of part.
  const SPARES = [
    { kind: 'gpu', name: 'Graphics card', why: 'Any desktop graphics card, to see which slots can take one.', lanes: 16, spare: true },
    { kind: 'nvme', name: 'M.2 NVMe SSD', why: 'A fast SSD stick, to see which M.2 sockets and slots suit it.', lanes: 4, spare: true },
    { kind: 'dimm', name: 'Memory stick', why: 'One more stick of memory, to see which slots to fill first.', spare: true },
    { kind: 'disk', name: 'SATA SSD or hard drive', why: 'A 2.5- or 3.5-inch drive on a SATA cable.', spare: true },
    { kind: 'cooler', name: '240 mm water cooler', why: 'A pump on the processor and a radiator in the case.', spare: true }
  ];

  const lanesOf = p => p.width || (/x(\d+)/.exec(p.detail || '') ? +/x(\d+)/.exec(p.detail)[1] : null);
  const isOff = p => p.tone === 'off';
  const holds = p => !p.empty && !isOff(p);

  // What a slot takes: card (an expansion slot), m2 (an M.2 Key M socket), keye (Wi-Fi only), dimm, sata, cpu.
  function takes(p) {
    if (p.kind === 'cpu') return 'cpu';
    if (p.kind === 'dimm') return 'dimm';
    if (p.zone === 'slots') return 'card';
    if (p.zone === 'm2') return p.kind === 'wifi' ? 'keye' : 'm2';
    if (p.zone === 'sata' && (p.kind === 'port' || p.kind === 'disk' || p.kind === 'optical')) return 'sata';
    return null;
  }
  // What a part is, as something that goes into a slot.
  function what(kind) { return kind === 'gpu' ? 'card' : kind === 'nvme' ? 'm2' : kind === 'dimm' ? 'dimm' : kind === 'disk' || kind === 'optical' ? 'sata' : kind; }

  /** Whether a part on the board can be picked up and moved. */
  function movable(p) {
    if (!holds(p)) return false;
    return (p.kind === 'gpu' && p.zone === 'slots') || p.kind === 'nvme' || p.kind === 'dimm' || p.kind === 'disk';
  }

  // The slot a part sits in, without the part: what's left when it comes out.
  function emptied(p, why) {
    const kind = p.kind === 'dimm' ? 'dimm' : p.zone === 'sata' ? 'port' : 'slot';
    return {
      id: p.id, zone: p.zone, kind, name: 'Open', detail: p.detail, tone: 'open', empty: true, facts: [],
      silk: p.silk, side: p.side, width: p.width, shares: p.shares, plan: 'emptied', note: why || null
    };
  }
  // A part (from the board or the tray) seated in a slot.
  function seat(c, slot, words) {
    return {
      id: slot.id, zone: slot.zone, kind: c.kind, name: c.name, detail: slot.detail,
      tone: c.tone === 'warn' ? 'warn' : 'good', empty: false, facts: c.facts || [], live: c.live || null, node: c.node || null,
      silk: slot.silk, side: slot.side, width: c.kind === 'dimm' ? null : slot.width || null,
      span: c.kind === 'gpu' ? Math.max(16, lanesOf(slot) || 0) : null, shares: slot.shares,
      plan: c.isNew ? 'new' : 'moved', note: words || null, cooler: c.cooler || null
    };
  }
  function contentOf(p) {
    return { kind: p.kind, name: p.name, facts: p.facts, live: p.live, node: p.node, tone: p.tone, isNew: p.plan === 'new', cooler: p.cooler };
  }
  function pickContent(pick) {
    return { kind: pick.kind, name: pick.name, isNew: true, facts: [{ label: 'Planned', value: pick.why || 'A part to try' }] };
  }

  const where = p => p.silk || (p.kind === 'dimm' ? p.detail : null) || p.name;
  const dimmName = /^[A-D][12]$/i;

  /**
   * How well a part fits a slot: { level, words }. level is best, ok, slow (fits, but runs slower or turns
   * something off), swap (trades places with what's there), or no. Null when the part is already there.
   */
  function fit(c, slot, parts) {
    if (!c || !slot) return null;
    if (c.fromId && c.fromId === slot.id) return null;
    const kind = what(c.kind), takesWhat = takes(slot), at = where(slot);
    const taken = holds(slot);

    if (c.kind === 'cooler') {
      if (takesWhat !== 'cpu') return { level: 'no', words: 'A cooler goes on the processor.' };
      const room = /water|liquid/i.test(c.name)
        ? 'The pump sits on the processor. Check the case has room for the radiator before buying'
        : 'Sits on the processor. Check it fits inside the case before buying';
      return { level: 'best', words: `${room}${slot.cooler ? '; it replaces the planned ' + slot.cooler : ''}.` };
    }
    if (c.kind === 'cpu') {
      if (takesWhat !== 'cpu') return { level: 'no', words: 'A processor only goes in the socket.' };
      return { level: 'swap', words: `Replaces the ${slot.name} in ${slot.silk || 'the socket'}. Check the board's CPU support list: it may need a BIOS update first.` };
    }
    if (taken && slot.kind !== c.kind) return { level: 'no', words: `${at} holds ${slot.name}. Take it out first.` };
    const swapWords = taken ? (c.isNew ? ` Replaces ${slot.name}.` : ` Trades places with ${slot.name}.`) : '';
    const lift = level => taken ? (level === 'no' ? 'no' : level === 'best' || level === 'ok' ? 'swap' : level) : level;

    if (kind === 'card') {
      if (takesWhat !== 'card') return { level: 'no', words: takesWhat === 'm2' || takesWhat === 'keye' ? 'That is an M.2 socket; a graphics card needs an expansion slot.' : "A graphics card doesn't go there." };
      const lanes = lanesOf(slot);
      if (lanes === 1) return { level: 'no', words: `${at} is a short x1 slot: a graphics card won't fit in it.` };
      if (slot.side === 'chipset') {
        const long = /x16 slot|full length/i.test((slot.detail || '') + ' ' + (slot.facts || []).map(f => f.value).join(' '));
        return { level: lift('slow'), words: `Fits${long ? '' : ' if the slot is full length'}, but it only gets ${lanes ? lanes + ' lanes' : 'a few lanes'} through the chipset, shared with USB and SATA. Expect lower frame rates.${swapWords}` };
      }
      if (slot.side === 'cpu') return { level: lift('best'), words: `The right slot: full speed, wired straight to the processor.${swapWords}` };
      return { level: lift('ok'), words: `Should fit. BoardScout can't tell how many lanes ${at} gets.${swapWords}` };
    }

    if (kind === 'm2') {
      if (takesWhat === 'keye') return { level: 'no', words: `${at} is a Key E socket for Wi-Fi cards. An SSD won't fit.` };
      if (takesWhat === 'card') {
        const lanes = lanesOf(slot);
        if (lanes === 1) return { level: lift('slow'), words: `Works on an M.2 adapter card, but one lane holds a fast SSD to about a quarter of its speed.${swapWords}` };
        return { level: lift('ok'), words: `Works on an M.2 adapter card${lanes ? `, with ${lanes} lanes` : ''}.${swapWords}` };
      }
      if (takesWhat !== 'm2') return { level: 'no', words: 'An M.2 SSD goes in an M.2 socket or on an adapter card.' };
      const off = (slot.shares || []).map(s => parts.find(p => p.silk === s)).filter(Boolean);
      const lost = off.filter(p => p.kind === 'disk' || p.kind === 'optical');
      const shareWords = off.length ? ` It turns ${off.map(p => p.silk).join(' and ')} off.` : '';
      const lostWords = lost.length ? ` Your ${lost.map(p => p.name).join(' and ')} on ${lost.map(p => p.silk).join(' and ')} would stop working.` : '';
      if (lost.length) return { level: lift('slow'), words: `Fits, but it shares lanes.${shareWords}${lostWords}${swapWords}` };
      if (slot.side === 'cpu') return { level: lift('best'), words: `The fastest SSD spot: wired straight to the processor.${swapWords}` };
      if (lanesOf(slot) === 2) return { level: lift('slow'), words: `Only two lanes: about half what a fast SSD can do.${shareWords}${swapWords}` };
      return { level: lift('ok'), words: `Through the chipset: fast, and shared with USB and SATA.${shareWords}${swapWords}` };
    }

    if (kind === 'dimm') {
      if (takesWhat !== 'dimm') return { level: 'no', words: 'Memory goes in a memory slot.' };
      const dimms = parts.filter(p => p.kind === 'dimm');
      const filled = dimms.filter(p => !p.empty && p.id !== c.fromId).length + (taken ? 0 : 1);
      const sizes = new Set(dimms.filter(p => !p.empty && p.id !== c.fromId && p.id !== slot.id).map(p => p.name));
      const mixed = sizes.size && !sizes.has(c.name) ? ` Mixing sizes works, but matched sticks are safer.` : '';
      const names = dimms.map(p => p.detail || '');
      const pairable = dimms.length === 4 && names.every(n => dimmName.test(n));
      if (pairable && filled <= 2) {
        const best = /^[AB]2$/i.test(slot.detail || '');
        return { level: lift(best ? 'best' : 'ok'), words: (best ? `The recommended slot: with two sticks, use A2 and B2.` : `Works, but with two sticks the board wants A2 and B2.`) + mixed + swapWords };
      }
      return { level: lift('ok'), words: `Fits.${filled === dimms.length ? ' That fills every slot.' : ''}${mixed}${swapWords}` };
    }

    if (kind === 'sata') {
      if (takesWhat !== 'sata') return { level: 'no', words: 'A SATA drive plugs into a SATA port.' };
      if (isOff(slot)) return { level: 'no', words: slot.note || `${at} is turned off.` };
      return { level: lift('ok'), words: `A free SATA port, about 550 MB/s for an SSD.${swapWords}` };
    }
    return { level: 'no', words: "That doesn't go there." };
  }

  // Ports a slot shares lanes with: off while it holds a drive, back on when it doesn't.
  function applyShares(parts) {
    for (const slot of parts) {
      if (!slot.shares?.length) continue;
      const drive = holds(slot) && (slot.kind === 'nvme');
      for (const silk of slot.shares) {
        const i = parts.findIndex(p => p.silk === silk);
        if (i < 0) continue;
        const port = parts[i];
        if (drive && port.empty && !isOff(port))
          parts[i] = { ...port, name: 'Off', tone: 'off', detail: `Shared with ${slot.silk}`, plan: 'off', note: `Off while ${slot.silk} holds a drive: the two share lanes.` };
        else if (drive && holds(port))
          parts[i] = { ...port, tone: 'warn', plan: 'off', note: `Turned off while ${slot.silk} holds a drive: this drive would stop working.` };
        else if (!drive && isOff(port))
          parts[i] = { ...port, name: 'Open', tone: 'open', empty: true, detail: 'SATA 6 Gb/s', plan: 'freed', note: `Free again with ${slot.silk} empty.` };
      }
    }
    return parts;
  }

  /**
   * The board after a plan. ops: [{ from: slotId } or { pick: n }, to: slotId]. picks: the tray's parts.
   * Returns { parts, steps: [{ words, level }], out: [names taken out] }. A move that no longer fits (the
   * board changed since) is skipped.
   */
  function apply(source, ops, picks) {
    let parts = source.map(p => ({ ...p }));
    const steps = [], out = [];
    for (const [n, op] of (ops || []).entries()) {
      const to = parts.findIndex(p => p.id === op.to);
      if (to < 0) continue;
      const slot = parts[to];
      if (op.pick != null) {
        const pick = picks[op.pick];
        if (!pick) continue;
        const c = pickContent(pick);
        const f = fit(c, slot, parts);
        if (!f || f.level === 'no') continue;
        if (pick.kind === 'cooler') {
          parts[to] = { ...slot, cooler: pick.name, plan: slot.plan || 'cooler' };
          steps.push({ words: `Add ${pick.name} on the processor`, level: f.level, op: n });
          continue;
        }
        if (holds(slot)) out.push(slot.name);
        parts[to] = pick.kind === 'cpu'
          ? { ...slot, name: pick.name, detail: 'Planned upgrade', facts: c.facts, live: null, plan: 'new', note: f.words, tone: 'good' }
          : seat(c, slot, f.words);
        steps.push({ words: `Put ${pick.name} in ${where(slot)}`, level: f.level, op: n });
      } else {
        const from = parts.findIndex(p => p.id === op.from);
        if (from < 0 || from === to) continue;
        const part = parts[from];
        if (!movable(part)) continue;
        const c = { ...contentOf(part), fromId: part.id };
        const f = fit(c, slot, parts);
        if (!f || f.level === 'no') continue;
        if (holds(slot)) {
          // Trade places: each goes where the other was.
          const back = fit({ ...contentOf(slot), fromId: slot.id }, part, parts);
          parts[to] = seat(c, slot, f.words);
          parts[from] = seat(contentOf(slot), part, back?.words);
          steps.push({ words: `Swap ${part.name} (${where(part)}) and ${slot.name} (${where(slot)})`, level: f.level, op: n });
        } else {
          parts[to] = seat(c, slot, f.words);
          parts[from] = emptied(part, `${part.name} moved to ${where(slot)}.`);
          steps.push({ words: `Move ${part.name} from ${where(part)} to ${where(slot)}`, level: f.level, op: n });
        }
      }
      parts = applyShares(parts);
    }
    return { parts, steps, out };
  }

  /** How many of a tray part the plan already uses. */
  function used(ops, n) { return (ops || []).filter(o => o.pick === n).length; }

  // ---- Power -------------------------------------------------------------------------------------------------
  // What a set of parts draws at full load, from typical published figures (a card's board power, a processor's
  // rated power), and the power supply size that leaves headroom. A best guess: the card maker's own advice wins.
  const GPU_W = [[/5090/, 575], [/5080/, 360], [/5070\s*Ti/i, 300], [/5070/, 250], [/5060\s*Ti/i, 180], [/5060/, 145],
    [/4090/, 450], [/4080/, 320], [/4070\s*Ti/i, 285], [/4070\s*Super/i, 220], [/4070/, 200], [/4060\s*Ti/i, 165], [/4060/, 115],
    [/3090\s*Ti/i, 450], [/3090/, 350], [/3080\s*Ti/i, 350], [/3080/, 320], [/3070\s*Ti/i, 290], [/3070/, 220],
    [/3060\s*Ti/i, 200], [/3060/, 170], [/3050/, 130], [/7900\s*XTX/i, 355], [/7900/, 315], [/9070\s*XT/i, 304], [/9070/, 220],
    [/7800/, 263], [/7700/, 245], [/7600/, 165]];
  const CPU_W = [[/(7950|7900|9950|9900)X\b/i, 170], [/1[234]900K/i, 253], [/\d{4,5}K\b/i, 181], [/X3D/i, 120],
    [/\d{4}G\b/i, 65], [/\d{4}X\b/i, 105], [/Ryzen|Core/i, 65]];
  const SIZES = [450, 550, 650, 750, 850, 1000, 1200, 1600];
  const lookup = (table, name) => (table.find(([re]) => re.test(name || '')) || [])[1];
  function power(parts) {
    let total = 50, guessed = false, card = 0;   // 50 W: the board, fans, and USB
    for (const p of parts) {
      if (!holds(p)) continue;
      if (p.kind === 'cpu') {
        const w = lookup(CPU_W, p.name);
        total += w ?? 105; guessed ||= w == null;
        if (/water|liquid/i.test(p.cooler || '')) total += 5;
      } else if (p.kind === 'gpu' && p.zone === 'slots') {
        const w = lookup(GPU_W, p.name);
        total += w ?? 200; guessed ||= w == null; card = Math.max(card, w ?? 200);
      } else if (p.kind === 'nvme') total += 7;
      else if (p.kind === 'disk') total += 8;
      else if (p.kind === 'dimm') total += 4;
    }
    const advise = SIZES.find(s => s >= total * 1.3) || 1600;
    return { total: Math.round(total / 5) * 5, advise, guessed, card };
  }

  const api = { SPARES, movable, takes, fit, apply, used, contentOf, pickContent, power };
  root.UpgradePlan = api;
  if (typeof module === 'object' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
