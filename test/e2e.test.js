import test from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, existsSync, readFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

// Genera proyectos de verdad (necesita .NET 10 e internet): solo con E2E=1.
const skip = !process.env.E2E;
const script = fileURLToPath(new URL('../bin/generate.sh', import.meta.url));
const generate = (...extra) => {
  const cwd = mkdtempSync(join(tmpdir(), 'ddd-e2e-'));
  const result = spawnSync('bash', [script, 'mi-app', 'mi-app', 'none', 'no', 'no', 'none', 'no', ...extra], { cwd, encoding: 'utf8' });
  return { cwd, result, path: (...p) => join(cwd, 'mi-app', ...p) };
};

test('Sencillo omite ArchitectureTests y etiqueta el modo', { skip, timeout: 600000 }, () => {
  const { result, path } = generate('no', 'simple');
  assert.equal(result.status, 0, result.stderr);
  assert.equal(existsSync(path('tests', 'MiApp.ArchitectureTests')), false);
  for (const t of ['Domain.UnitTests', 'Application.UnitTests', 'IntegrationTests']) {
    assert.equal(existsSync(path('tests', `MiApp.${t}`)), true, t);
  }
  assert.doesNotMatch(readFileSync(path('mi-app.sln'), 'utf8'), /ArchitectureTests/);
  assert.match(readFileSync(path('README.md'), 'utf8'), /Generado con el modo Sencillo\./);
});

test('Personalizado conserva ArchitectureTests', { skip, timeout: 600000 }, () => {
  const { result, path } = generate('yes', 'custom');
  assert.equal(result.status, 0, result.stderr);
  assert.equal(existsSync(path('tests', 'MiApp.ArchitectureTests')), true);
  assert.match(readFileSync(path('README.md'), 'utf8'), /Generado con el modo Personalizado\./);
});
