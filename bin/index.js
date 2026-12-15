#!/usr/bin/env node
import { createInterface, emitKeypressEvents } from 'node:readline';
import { stdin, stdout } from 'node:process';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { existsSync } from 'node:fs';
import { resolve } from 'node:path';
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
const validName = v=>/^[A-Za-z][A-Za-z0-9]*(\.[A-Za-z][A-Za-z0-9]*|-[A-Za-z0-9]+)*$/.test(v) && !v.split('.').some(x=>['class','namespace','public','internal','string','int','void','event','base','new','object','using','return','record','struct','interface','static','private','protected','null','true','false','var','async','await','Product','Money','Guard','Program','System','Microsoft','MediatR'].includes(x));
const validRepo = v=>/^[A-Za-z0-9][A-Za-z0-9._-]*$/.test(v)&&!existsSync(resolve(v));
const yesNo = [opt('Sí','yes'),opt('No','no')];
async function main(){
  if(process.argv.includes('--help')) { console.log('create-dotnet-ddd — generador interactivo .NET 10. Requiere Bash, Python 3.9+, SDK .NET 10 y Node 22+.'); return; }
  console.log('\n\x1b[36mCreate .NET DDD\x1b[0m — usa ↑ ↓ y Enter\n');
  const name=await ask('Nombre de la solución',validName,'Debe empezar por letra; usa letras, números, puntos o guiones.');
  const repo=await ask('Carpeta del repositorio',validRepo,'Usa letras, números, puntos, guiones o _, y una carpeta que no exista.',name);
  const database=await select('Base de datos',[opt('PostgreSQL','postgres'),opt('SQL Server','sqlserver'),opt('Ninguna (en memoria)','none')]);
  const mediatr=await select('MediatR (CQRS)',[opt('No','no'),opt('Sí','yes')]);
  const pipeline=await select('CI/CD',[opt('Azure DevOps','azure'),opt('GitHub Actions','github'),opt('Ninguno','none')]);
  const docker=await select('Docker y Compose',yesNo);
  const open=await select('Abrir VS Code al terminar',yesNo);
  console.log(`\nGenerando ${name} en ${repo}...\n`);
  const result=spawnSync('bash',[fileURLToPath(new URL('./generate.sh',import.meta.url)),name,repo,pipeline,docker,open,database,mediatr],{stdio:'inherit'});
  if(result.error) throw result.error;
  if(result.status!==0) throw new Error('Generación incompleta. Revisa los mensajes anteriores; no se elimina la carpeta generada.');
}
main().catch(e=>{console.error(e.message);process.exitCode=1;});
