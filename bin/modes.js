export const MODES = ['simple', 'full', 'custom'];
export const OPTION_KEYS = ['database', 'mediatr', 'pipeline', 'docker', 'open'];

export const PRESETS = {
  simple: { database: 'none', mediatr: 'no', pipeline: 'none', docker: 'no', open: 'yes', architecture: 'no' },
  full: { database: 'postgres', mediatr: 'yes', pipeline: 'github', docker: 'yes', open: 'yes', architecture: 'yes' },
};
export const DEFAULTS = { ...PRESETS.simple, architecture: 'yes' };

const reserved = ['class', 'namespace', 'public', 'internal', 'string', 'int', 'void', 'event', 'base', 'new', 'object', 'using', 'return', 'record', 'struct', 'interface', 'static', 'private', 'protected', 'null', 'true', 'false', 'var', 'async', 'await', 'Product', 'Money', 'Guard', 'Program', 'System', 'Microsoft', 'MediatR'];
export const validName = v =>
  /^[A-Za-z][A-Za-z0-9]*(\.[A-Za-z][A-Za-z0-9]*|-[A-Za-z0-9]+)*$/.test(v) && !v.split('.').some(x => reserved.includes(x));

// flag -> clave de configuración y valores admitidos
const FLAGS = {
  mode: { key: 'mode', values: MODES },
  db: { key: 'database', values: ['none', 'postgres', 'sqlserver'] },
  mediatr: { key: 'mediatr', values: ['yes', 'no'] },
  ci: { key: 'pipeline', values: ['azure', 'github', 'none'] },
  docker: { key: 'docker', values: ['yes', 'no'] },
  open: { key: 'open', values: ['yes', 'no'] },
};

export function parseArgs(argv) {
  const parsed = { yes: false, dryRun: false, help: false, options: {} };
  for (const arg of argv) {
    if (arg === '--yes') parsed.yes = true;
    else if (arg === '--dry-run') parsed.dryRun = true;
    else if (arg === '--help') parsed.help = true;
    else if (arg.startsWith('--')) {
      const [flag, ...rest] = arg.slice(2).split('=');
      const spec = FLAGS[flag];
      if (!spec) throw new Error(`Opción desconocida: --${flag}. Usa --help para ver las disponibles.`);
      if (!rest.length) throw new Error(`--${flag} necesita un valor: --${flag}=${spec.values[0]}.`);
      const value = rest.join('=');
      if (!spec.values.includes(value)) {
        throw new Error(`Valor no válido para --${flag}: ${value}. Valores válidos: ${spec.values.join(', ')}.`);
      }
      if (spec.key === 'mode') parsed.mode = value; else parsed.options[spec.key] = value;
    } else if (parsed.name === undefined) parsed.name = arg;
    else throw new Error('Indica un solo nombre de solución.');
  }
  return parsed;
}

export function buildConfig(parsed) {
  if (!parsed.name) throw new Error('Indica el nombre de la solución.');
  if (!validName(parsed.name)) throw new Error('Nombre no válido: debe empezar por letra; usa letras, números, puntos o guiones, sin palabras reservadas.');
  const mode = parsed.mode ?? 'custom';
  const base = mode === 'custom' ? DEFAULTS : PRESETS[mode];
  return { name: parsed.name, mode, ...base, ...parsed.options };
}

export const missingQuestions = parsed => OPTION_KEYS.filter(key => parsed.options[key] === undefined);
