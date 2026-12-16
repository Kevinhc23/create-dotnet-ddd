#!/usr/bin/env node
import { createInterface, emitKeypressEvents } from 'node:readline';
import { stdin, stdout } from 'node:process';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { existsSync } from 'node:fs';
import { resolve } from 'node:path';
import { parseArgs, buildConfig, missingQuestions, validName } from './modes.js';
function requireTTY() {
  if (!stdin.isTTY || !stdout.isTTY) throw new Error('Ejecuta el generador en una terminal interactiva.');
}
function ask(question, validate, hint='', fallback='') {
  requireTTY();
  const rl = createInterface({ input: stdin, output: stdout });
  return new Promise((resolve) => {
    const loop = () => rl.question(question + (fallback ? ` (Enter = ${fallback})` : '') + ': ', value => {
      const v = value.trim() || fallback;
      if (!validate(v)) { console.log(`Valor inválido. ${hint || 'Intenta nuevamente.'}`); return loop(); }
      rl.close(); resolve(v);
    });
    rl.on('SIGINT', () => process.exit(130)); loop();
  });
}
async function select(question, choices) {
  requireTTY();
  let active = 0;
  emitKeypressEvents(stdin);
  return new Promise(resolve => {
    const render = (first = false) => {
      if (!first) stdout.write(`\x1b[${choices.length+1}A`);
      stdout.write('\x1b[2K'+question+'\n');
      choices.forEach((c,i)=>stdout.write('\x1b[2K'+(i===active?'\x1b[36m❯ ':'  ')+c.label+'\x1b[0m\n'));
    };
    const cleanup = () => { stdin.off('keypress', keypress); stdin.setRawMode(false); stdin.pause(); stdout.write('\x1b[?25h'); };
    const keypress = (_, key={}) => {
      if (key.ctrl && key.name==='c' || key.name==='escape') { cleanup(); process.exit(130); }
      if (key.name==='up') active=(active+choices.length-1)%choices.length;
      else if (key.name==='down') active=(active+1)%choices.length;
      else if (key.name==='return' || key.name==='enter') { cleanup(); resolve(choices[active].value); return; }
      else return;
      render();
    };
    stdin.setRawMode(true); stdin.resume(); stdout.write('\x1b[?25l'); stdin.on('keypress',keypress); render(true);
  });
}
const opt = (label,value=label) => ({label,value});
const yesNo = [opt('Sí','yes'),opt('No','no')];
const MODE_CHOICES = [
  opt('Sencillo      capas DDD, en memoria, sin Docker ni CI','simple'),
  opt('Completo      PostgreSQL, MediatR, Docker y GitHub Actions','full'),
  opt('Personalizado eliges cada opción','custom'),
];
const QUESTIONS = {
  database: ['Base de datos',[opt('PostgreSQL','postgres'),opt('SQL Server','sqlserver'),opt('Ninguna (en memoria)','none')]],
  mediatr: ['MediatR (CQRS)',[opt('No','no'),opt('Sí','yes')]],
  pipeline: ['CI/CD',[opt('Azure DevOps','azure'),opt('GitHub Actions','github'),opt('Ninguno','none')]],
  docker: ['Docker y Compose',yesNo],
  open: ['Abrir VS Code al terminar',yesNo],
};
const HELP = `create-dotnet-ddd — generador interactivo de proyectos .NET 10 con DDD.

Uso: create-dotnet-ddd [nombre] [opciones]

Modos (--mode=):
  simple   Capas DDD, en memoria, sin Docker ni CI
  full     PostgreSQL, MediatR, Docker y GitHub Actions
  custom   Eliges cada opción (se pregunta una a una)

Opciones (todas con la forma --opción=valor):
  --db=none|postgres|sqlserver   --mediatr=yes|no   --ci=azure|github|none
  --docker=yes|no                --open=yes|no
  --yes       No preguntar: lo que falte usa los valores base
  --dry-run   Muestra la configuración y no genera nada
  --help      Muestra esta ayuda

La carpeta del proyecto se llama igual que el nombre.
Requiere Bash, Python 3.9+, SDK .NET 10 y Node 22+.`;
const taken = v => existsSync(resolve(v));
async function main(){
  const parsed=parseArgs(process.argv.slice(2));
  if(parsed.help) { console.log(HELP); return; }
  const interactive=Boolean(stdin.isTTY&&stdout.isTTY);
  if(interactive&&!parsed.dryRun) console.log('\n\x1b[36mCreate .NET DDD\x1b[0m — usa ↑ ↓ y Enter\n');
  if(parsed.name===undefined){
    if(!interactive&&parsed.yes) throw new Error('Indica el nombre de la solución.');
    parsed.name=await ask('Nombre de la solución',v=>validName(v)&&!taken(v),'Debe empezar por letra; usa letras, números, puntos o guiones, y una carpeta que no exista.');
  } else {
    buildConfig(parsed);
    if(taken(parsed.name)) throw new Error(`La carpeta ${parsed.name} ya existe.`);
  }
  if(!parsed.mode&&!parsed.yes) parsed.mode=await select('Modo',MODE_CHOICES);
  if((parsed.mode??'custom')==='custom'&&!parsed.yes){
    for(const key of missingQuestions(parsed)) parsed.options[key]=await select(...QUESTIONS[key]);
  }
  const config=buildConfig(parsed);
  if(parsed.dryRun) { console.log(JSON.stringify(config)); return; }
  console.log(`\nGenerando ${config.name}...\n`);
  const result=spawnSync('bash',[fileURLToPath(new URL('./generate.sh',import.meta.url)),config.name,config.name,config.pipeline,config.docker,config.open,config.database,config.mediatr,config.architecture,config.mode],{stdio:'inherit'});
  if(result.error) throw result.error;
  if(result.status!==0) throw new Error('Generación incompleta. Revisa los mensajes anteriores; no se elimina la carpeta generada.');
}
main().catch(e=>{console.error(e.message);process.exitCode=1;});
