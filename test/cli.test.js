import test from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, mkdirSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

const bin = fileURLToPath(new URL('../bin/index.js', import.meta.url));
const cwd = mkdtempSync(join(tmpdir(), 'ddd-cli-'));
mkdirSync(join(cwd, 'taken'));
// stdio por tubería: el proceso hijo no tiene TTY.
const run = (...args) => spawnSync(process.execPath, [bin, ...args], { cwd, encoding: 'utf8' });

test('--mode=simple --dry-run imprime la configuración de Sencillo', () => {
  const r = run('mi-app', '--mode=simple', '--dry-run');
  assert.equal(r.status, 0, r.stderr);
  const c = JSON.parse(r.stdout);
  assert.deepEqual([c.mode, c.database, c.architecture], ['simple', 'none', 'no']);
});

test('--mode=full admite sobreescribir la base de datos', () => {
  const c = JSON.parse(run('mi-app', '--mode=full', '--db=sqlserver', '--dry-run').stdout);
  assert.deepEqual([c.database, c.mediatr], ['sqlserver', 'yes']);
});

test('--yes sin modo equivale a Personalizado con valores base', () => {
  const c = JSON.parse(run('mi-app', '--yes', '--dry-run').stdout);
  assert.deepEqual([c.mode, c.architecture], ['custom', 'yes']);
});

test('modo inválido falla con los valores válidos', () => {
  const r = run('mi-app', '--mode=bogus');
  assert.equal(r.status, 1);
  assert.match(r.stderr, /simple, full/);
});

test('base de datos inválida falla con los valores válidos', () => {
  const r = run('mi-app', '--db=mysql', '--yes');
  assert.equal(r.status, 1);
  assert.match(r.stderr, /none, postgres/);
});

test('una carpeta existente falla antes de generar', () => {
  const r = run('taken', '--yes', '--dry-run');
  assert.equal(r.status, 1);
  assert.match(r.stderr, /ya existe/);
});

test('sin nombre y sin terminal pide el nombre', () => {
  const r = run('--yes', '--dry-run');
  assert.equal(r.status, 1);
  assert.match(r.stderr, /nombre/);
});

test('sin flags y sin terminal explica que hace falta una terminal interactiva', () => {
  const r = run();
  assert.equal(r.status, 1);
  assert.match(r.stderr, /terminal interactiva/);
  assert.doesNotMatch(r.stderr, /\n\s+at /);
});

test('--mode=custom sin --yes y sin terminal necesita terminal interactiva', () => {
  const r = run('mi-app', '--mode=custom', '--dry-run');
  assert.equal(r.status, 1);
  assert.match(r.stderr, /terminal interactiva/);
});

test('--help documenta modos y flags', () => {
  const r = run('--help');
  assert.equal(r.status, 0);
  assert.match(r.stdout, /--mode/);
  assert.match(r.stdout, /--yes/);
});
