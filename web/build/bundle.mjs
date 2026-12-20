import {build} from 'esbuild'
import {existsSync,readFileSync,writeFileSync} from 'node:fs'
const test=process.argv.includes('--test')
const path=test?'web/tests/site':'Hosting/public'
// Restore accounts by creating accounts.enabled before rebuilding Unity and packaging.
if(!existsSync("accounts.enabled")){
 writeFileSync(path+"/index.html",readFileSync("base.html"))
 process.exit(0)
}
const result=await build({entryPoints:['web/sync.js'],bundle:true,format:'esm',minify:true,define:{EMULATED:String(test)},entryNames:'sync-[hash]',outdir:path+'/Build',metafile:true})
const file=Object.keys(result.metafile.outputs).find(s=>s.endsWith('.js')).slice(path.length+1)
const html=readFileSync('base.html','utf8')
const template=readFileSync('web/account.html','utf8').replace('SYNC_FILE',file)
writeFileSync(path+'/index.html',html.replace('<script> ', '<script>').replace('<script>',template+'<script>').replace('.then(()=>{document.querySelector(\'#loading\')','.then(game=>{window.clinicGame=game;document.querySelector(\'#loading\')'))
