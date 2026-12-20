import fs from 'node:fs'
const pause=t=>new Promise(r=>setTimeout(r,t))
await pause(1800)
let page=(await (await fetch('http://127.0.0.1:9322/json/list')).json()).find(p=>p.url.includes('8798'))
const ws=new WebSocket(page.webSocketDebuggerUrl)
let id=1,pending=new Map(),ready=false
function send(method,params={}){return new Promise(resolve=>{pending.set(id,resolve);ws.send(JSON.stringify({id:id++,method,params}))})}
ws.onmessage=({data})=>{let m=JSON.parse(data);if(m.id){pending.get(m.id)?.(m.result);pending.delete(m.id)}else if(m.method==='Runtime.consoleAPICalled'||m.method==='Runtime.exceptionThrown'){let s=JSON.stringify(m.params.args||m.params.exceptionDetails);if(s.includes('VetPins ready'))ready=true;if(/VetPins|exception|failed|error|Mixed session|landmark/i.test(s))console.log(s.slice(0,160))}}
const mode=process.argv[2]
async function js(expression){let r=await send('Runtime.evaluate',{expression,returnByValue:true,awaitPromise:true});return r.result?.value}
async function snap(key){fs.writeFileSync('/private/tmp/'+mode+key+'.png',Buffer.from((await send('Page.captureScreenshot')).data,'base64'))}
async function click(x,y,wait=1350){
 for(let type of ['mouseMoved','mousePressed','mouseReleased']){
 await send('Input.dispatchMouseEvent',{type,x:x*8/9,y:y*8/9,button:'left',clickCount:1});await pause(150)}
 await pause(wait)
}
ws.onopen=async()=>{
 await send('Runtime.enable');await send('Emulation.setDeviceMetricsOverride',{width:1280,height:720,deviceScaleFactor:1,mobile:false})
 for(let i=0;!ready&&i<150;i++)await pause(250)
 await pause(1400);await snap(0);await click(720,680,2300)
 await snap(1)
 console.log(await js("document.querySelector('#account').innerText"))
 if(mode==='first')await js("document.getElementById('switch').click()")
 await js("document.querySelector('#address').value='testlearner@example.invalid';document.querySelector('#secret').value='local-Emulator-123';document.querySelector('form').requestSubmit()")
 await pause(3700);await snap(2)
 console.log(await js("document.querySelector('#account').innerText"))
 if(mode==='first'){
 await click(790,380,4400);await click(690,748,4100);await click(1140,327);await click(940,753,2500)
 }else{await click(724,748,4600)}
 await snap(3)
 await click(62,138);await click(752,634);await click(530,657);await snap(4)
 console.log(await js("document.getElementById('cloudState').textContent"))
 ws.close()
}
