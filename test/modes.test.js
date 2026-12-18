import test from 'node:test';
import assert from 'node:assert/strict';
import { parseArgs, buildConfig, missingQuestions, validName } from '../bin/modes.js';

test('parseArgs lee nombre, modo y opciones', () => {
  assert.deepEqual(parseArgs(['mi-app', '--mode=simple', '--db=postgres', '--ci=github', '--open=no']), {
    name: 'mi-app', mode: 'simple', yes: false, dryRun: false, help: false,
    options: { database: 'postgres', pipeline: 'github', open: 'no' },
  });
});

test('parseArgs lee --yes, --dry-run y --help', () => {
  const p = parseArgs(['--yes', '--dry-run', '--help']);
  assert.equal(p.yes, true);
  assert.equal(p.dryRun, true);
  assert.equal(p.help, true);
});

test('parseArgs rechaza modo inválido', () => assert.throws(() => parseArgs(['--mode=bogus']), /simple, full, custom/));
test('parseArgs rechaza base de datos inválida', () => assert.throws(() => parseArgs(['--db=mysql']), /none, postgres, sqlserver/));
test('parseArgs rechaza flag sin valor', () => assert.throws(() => parseArgs(['--mediatr']), /--mediatr/));
test('parseArgs rechaza flag desconocido', () => assert.throws(() => parseArgs(['--nope=1']), /desconocid/));
test('parseArgs rechaza dos nombres', () => assert.throws(() => parseArgs(['a', 'b']), /un solo nombre/));

test('buildConfig simple', () => {
  const c = buildConfig({ name: 'x', mode: 'simple', options: {} });
  assert.deepEqual(
    [c.database, c.mediatr, c.pipeline, c.docker, c.open, c.architecture],
    ['none', 'no', 'none', 'no', 'yes', 'no'],
  );
});

test('buildConfig full con override', () => {
  const c = buildConfig({ name: 'x', mode: 'full', options: { database: 'sqlserver' } });
  assert.deepEqual(
    [c.database, c.mediatr, c.pipeline, c.docker, c.architecture],
    ['sqlserver', 'yes', 'github', 'yes', 'yes'],
  );
});

test('buildConfig sin modo es custom con valores base', () => {
  const c = buildConfig({ name: 'x', options: {} });
  assert.equal(c.mode, 'custom');
  assert.equal(c.database, 'none');
  assert.equal(c.architecture, 'yes');
});

test('buildConfig exige nombre válido', () => {
  assert.throws(() => buildConfig({ options: {} }), /nombre/);
  assert.throws(() => buildConfig({ name: 'class', options: {} }));
});

test('validName', () => {
  assert.equal(validName('mi-app'), true);
  assert.equal(validName('Acme.Shop'), true);
  assert.equal(validName('Product'), false);
  assert.equal(validName('1app'), false);
});

test('missingQuestions devuelve las opciones sin valor', () => {
  assert.deepEqual(missingQuestions({ options: { database: 'none', docker: 'no' } }), ['mediatr', 'pipeline', 'open']);
});
