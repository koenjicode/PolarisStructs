"""Makes unique byte signatures for PolarisStructs from the Ghidra project.

Disassembly comes from the GhidraMCP backend through reverse_engineering/ghidra/tools/gmcp.py; uniqueness is
checked against the .text section of the exe on disk, which is what InteropGenerator's resolver scans.

Usage (any Python with pefile; the Ghidra headless server must be running):
  python sigmaker.py func  +191AD40         signature at a function's start (falls back to a call site)
  python sigmaker.py global +9BDC458        signature at an instruction that references a global, with the
                                            offset of its rip-relative operand for [StaticAddress]
  python sigmaker.py check "48 8B 05 ?? ..." count matches of an existing signature

Addresses are RVAs (+XXXX) or Ghidra addresses (0x14XXXXXXX). Rel32 call/jump targets and rip-relative
displacements are wildcarded; everything else is kept, as in FFXIVClientStructs.
"""
import os
import re
import subprocess
import sys

import pefile

HERE = os.path.dirname(os.path.abspath(__file__))
RE_ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..', '..', 'reverse_engineering'))
EXE = os.path.join(RE_ROOT, 'Polaris-Win64-Shipping.exe')
GMCP = os.path.join(RE_ROOT, 'ghidra', 'tools', 'gmcp.py')
GMCP_PY = os.path.join(RE_ROOT, 'ghidra', 'tools', '.venv', 'Scripts', 'python.exe')
IMAGE_BASE = 0x140000000
MAX_LEN = 64  # bytes; longer signatures are brittle across patches
MIN_LEN = 16  # bytes; shorter ones may match a different function after a patch

_text = None


def text_section():
    global _text
    if _text is None:
        pe = pefile.PE(EXE, fast_load=True)
        sec = next(s for s in pe.sections if s.Name.rstrip(b'\0') == b'.text')
        _text = (sec.VirtualAddress, sec.get_data())
    return _text


def to_va(addr):
    addr = addr.strip()
    if addr.startswith('+'):
        return IMAGE_BASE + int(addr[1:], 16)
    return int(addr, 16)


def gmcp(*args):
    out = subprocess.run([GMCP_PY, GMCP, *args], capture_output=True, text=True, check=True).stdout
    return out


LINE = re.compile(r'address=([0-9a-f]+)\s+bytes=([0-9a-f]+)\s+instruction=(.*?)\s+comment=')


def disassemble(func_va, limit=400):
    """Instructions of the function containing func_va: (va, bytes, text)."""
    out = []
    for m in LINE.finditer(gmcp('dis', hex(func_va), str(limit))):
        out.append((int(m.group(1), 16), bytes.fromhex(m.group(2)), m.group(3)))
    return out


def masked(insn):
    """Byte list for one instruction with relative operands replaced by None."""
    va, raw, text = insn
    pattern = list(raw)
    end = va + len(raw)
    for target in re.findall(r'0x(14[0-9a-f]{7})\b', text):
        rel = int(target, 16) - end
        if not -2**31 <= rel < 2**31:
            continue
        needle = (rel & 0xFFFFFFFF).to_bytes(4, 'little')
        pos = raw.rfind(needle)
        if pos >= 0:
            pattern[pos:pos + 4] = [None] * 4
    return pattern


def disp_offset(insn, target_va):
    """Offset of the rel32 that points at target_va inside the instruction, if it is the last field."""
    va, raw, _ = insn
    rel = target_va - (va + len(raw))
    needle = (rel & 0xFFFFFFFF).to_bytes(4, 'little')
    pos = raw.rfind(needle)
    return pos if pos >= 0 and pos + 4 == len(raw) else None


def to_regex(pattern):
    return re.compile(b''.join(b'.' if b is None else re.escape(bytes([b])) for b in pattern), re.DOTALL)


def count(pattern, stop=2):
    _, data = text_section()
    n = 0
    for _ in to_regex(pattern).finditer(data):
        n += 1
        if n >= stop:
            break
    return n


def fmt(pattern):
    return ' '.join('??' if b is None else f'{b:02X}' for b in pattern)


def grow(insns, start_index):
    """Shortest unique pattern from insns[start_index], whole instructions at a time."""
    pattern = []
    for insn in insns[start_index:]:
        pattern += masked(insn)
        if len(pattern) > MAX_LEN:
            return None
        if pattern[0] is not None and len(pattern) >= MIN_LEN and count(pattern) == 1:
            return pattern
    return None


def func_sig(func_va):
    insns = disassemble(func_va)
    if not insns or insns[0][0] != func_va:
        sys.exit(f'{hex(func_va)} is not a function start in Ghidra')
    pattern = grow(insns, 0)
    if pattern:
        return f'[MemberFunction("{fmt(pattern)}")]'
    # Fall back to a call site: E8 rel32 followed by unique bytes, follow offset 1.
    for line in gmcp('xto', hex(func_va), '50').splitlines():
        m = re.search(r'from[=: ]+(?:0x)?([0-9a-f]{9})', line)
        if not m:
            continue
        site = int(m.group(1), 16)
        caller = disassemble(site, 2000)
        idx = next((i for i, x in enumerate(caller) if x[0] == site), None)
        if idx is None or caller[idx][1][0] not in (0xE8, 0xE9):
            continue
        p = grow(caller, idx)
        if p:
            return f'[MemberFunction("{fmt(p)}", 1)]  // call site in {hex(caller[0][0] - IMAGE_BASE)}'
    return None


def global_sig(global_va):
    best = None
    tried = 0
    for line in gmcp('xto', hex(global_va), '200').splitlines():
        if tried >= 40:
            break
        tried += 1
        m = re.search(r'from[=: ]+(?:0x)?([0-9a-f]{9})', line)
        if not m:
            continue
        site = int(m.group(1), 16)
        try:
            insns = disassemble(site, 2000)
        except subprocess.CalledProcessError:
            continue
        idx = next((i for i, x in enumerate(insns) if x[0] == site), None)
        if idx is None:
            continue
        off = disp_offset(insns[idx], global_va)
        if off is None:
            continue
        p = grow(insns, idx)
        if p and (best is None or len(best[0]) > len(p)):
            best = (p, off, insns[idx][2])
            if len(p) <= 16:
                break
    if not best:
        return None
    p, off, text = best
    return f'[StaticAddress("{fmt(p)}", {off})]  // {text}'


def main():
    if len(sys.argv) < 3:
        sys.exit(__doc__)
    cmd, arg = sys.argv[1], sys.argv[2]
    if cmd == 'func':
        print(func_sig(to_va(arg)) or 'no unique signature found')
    elif cmd == 'global':
        print(global_sig(to_va(arg)) or 'no unique signature found')
    elif cmd == 'check':
        p = [None if t in ('?', '??') else int(t, 16) for t in arg.split()]
        print(count(p, 10), 'match(es)')
    else:
        sys.exit(__doc__)


if __name__ == '__main__':
    main()
