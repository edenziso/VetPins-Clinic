import {initializeApp} from 'firebase/app';
import {initializeAuth,browserSessionPersistence,createUserWithEmailAndPassword,signInWithEmailAndPassword,signOut,sendPasswordResetEmail,connectAuthEmulator} from 'firebase/auth';
import {getFirestore,getDoc,doc,runTransaction,serverTimestamp,connectFirestoreEmulator} from 'firebase/firestore/lite';
import config from '../firebase-config.json';

const app=initializeApp(EMULATED?{...config,projectId:'demo-vetpins',apiKey:'fake-api-key'}:config);
const auth=initializeAuth(app,{persistence:browserSessionPersistence});
const db=getFirestore(app);
if(EMULATED){
 connectAuthEmulator(auth,'http://127.0.0.1:9099',{disableWarnings:true});
 connectFirestoreEmulator(db,'127.0.0.1',8087);
}
const empty=()=>({version:1,values:[]});
let ref,revision=0,cacheKey,pending,running,timeout,conflict=false,connected=false;
const dialog=document.querySelector('#account'),body=dialog.querySelector('section'),note=dialog.querySelector('output'),badge=document.querySelector('#cloudState');
const btn=(id,label,kind='')=>'<button type="button" class="'+kind+'" id="'+id+'">'+label+'</button>';
const get=id=>document.getElementById(id);
function show(title,content){
 dialog.querySelector('h2').textContent=title;
 body.innerHTML=content;
 note.textContent='';
 if(!dialog.open)dialog.showModal();
}
function status(s){
 badge.textContent=s;
 badge.hidden=!s;
 if(s==='Saved')setTimeout(()=>{if(badge.textContent==='Saved')badge.hidden=true},2500);
}
function tell(text){note.textContent=text}
function finish(data){
 dialog.close();
 body.replaceChildren();
 document.querySelector('canvas').focus();
 window.clinicGame.SendMessage('VetPins','OpenProfile',data);
}
function validate(text){
 const p=JSON.parse(text);
 if(p.version!==1||!Array.isArray(p.values)||new Set(p.values.map(v=>v.key)).size!==p.values.length)throw Error('invalid');
 if(p.attempt?.ids?.length){
  const a=p.attempt,n=a.ids.length;
  if(n>300||a.index<0||a.index>=n||[a.answers,a.flags,a.choices].some(x=>x?.length!==n))throw Error('invalid');
 }
 return p;
}
function remember(){
 try{
  if(pending)localStorage.setItem(cacheKey,JSON.stringify(pending));
  else localStorage.removeItem(cacheKey);
 }catch{status('Keep this tab open until saved')}
}
function queue(payload){
 if(!connected)return;
 pending={payload,base:revision,id:crypto.randomUUID()};
 remember();
 status(conflict?'Another device saved · open My account':'Saving…');
 clearTimeout(timeout);
 timeout=setTimeout(flush,750);
}
async function flush(){
 clearTimeout(timeout);
 if(running)return running;
 if(!pending||conflict)return;
 running=(async()=>{
  try{
   while(pending){
    const item=pending;
    const next=await runTransaction(db,async tx=>{
     const old=(await tx.get(ref)).data();
     if(old?.writeId===item.id)return old.revision;
     if((old?.revision??0)!==item.base)throw Error('conflict');
     tx.set(ref,{payload:item.payload,revision:item.base+1,updatedAt:serverTimestamp(),writeId:item.id});
     return item.base+1;
    });
    revision=next;
    if(item===pending)pending=null;
    else pending.base=next;
    remember();
   }
   status('Saved');
  }catch(e){
   if(e.message==='conflict'){
    conflict=true;
    status('Newer save · open My account');
   }else{
    status('Not synced · retrying');
    timeout=setTimeout(flush,15000);
   }
  }finally{running=null}
 })();
 return running;
}
window.addEventListener('online',flush);
window.addEventListener('pagehide',flush);
document.addEventListener('visibilitychange',()=>{if(document.hidden)flush()});
window.addEventListener('beforeunload',e=>{if(pending){e.preventDefault();e.returnValue=''}});
window.vetSave=queue;

async function disconnect(){
 await flush();
 if(pending){tell('Save pending. Reconnect or resolve the newer save first.');return}
 await signOut(auth); location.reload();
}
function account(){
 show('My account','<p id="email"></p><p id="saved"></p>'+btn('back','Back to clinic','primary')+btn('logout','Sign out'));
 get('email').textContent=auth.currentUser.email;
 get('back').onclick=()=>finish('cancel');
 get('logout').onclick=disconnect;
 if(conflict){resolveConflict(true);return}
 get('saved').textContent=pending?'Saving…':'Saved to Firebase';
 flush().then(()=>{if(conflict)resolveConflict(true);else if(get('saved'))get('saved').textContent=pending?'Not synced yet. Keep this tab open.':'Saved to Firebase'});
}
function resolveConflict(active){
 show('Choose your progress','<p>Another device saved changes. The two versions cannot be merged automatically.</p>'+btn('latest','Use cloud save','primary')+btn('mine','Replace cloud save with this device')+btn('back',active?'Back to clinic':'Sign out'));
 get('back').onclick=active?()=>finish('cancel'):async()=>{await signOut(auth);location.reload()};
 get('latest').onclick=()=>{if(confirm('Discard the unsynced changes on this device?')){pending=null;remember();location.reload()}};
 get('mine').onclick=async()=>{
  if(!confirm('Replace the latest cloud progress with the progress on this device?'))return;
  try{
   const snapshot=await getDoc(ref);
   pending.base=revision=snapshot.data()?.revision??0;
   const data=pending.payload;
   conflict=false;remember();await flush();
   if(pending){tell('Unable to save. Please retry.');return}
   finish(active?'cancel':data);
  }catch{tell('Could not load the latest progress. Please retry.')}
 };
}
async function load(local){
 const uid=auth.currentUser.uid;
 ref=doc(db,'studentProgress',uid);
 cacheKey='vetpins.pending.'+uid;
 const snapshot=await getDoc(ref);
 const saved=snapshot.data();
 revision=saved?.revision??0;
 let cached;
 try{cached=JSON.parse(localStorage.getItem(cacheKey))}catch{}
 if(cached&&cached.id!==saved?.writeId){
  validate(cached.payload);pending=cached;connected=true;
  if(cached.base!==revision){conflict=true;resolveConflict(false);return}
  const restored=cached.payload;flush();finish(restored);return;
 }
 if(saved){
  validate(saved.payload);connected=true;remember();finish(saved.payload);return;
 }
 function start(data){connected=true;queue(data);finish(data)}
 if(local?.values?.some(v=>v.key==='xp'||v.key.startsWith('seen'))){
  show('Your first sign-in','<p>Does the guest progress on this browser belong to you? Import only your own study history.</p>'+btn('import','Import my guest progress','primary')+btn('fresh','Start with an empty profile'));
  get('import').onclick=()=>start(JSON.stringify(local));
  get('fresh').onclick=()=>start(JSON.stringify(empty()));
 }else start(JSON.stringify(empty()));
}
async function safeLoad(local){
 show('My account','<p>Loading your progress…</p>');
 try{await load(local)}catch{
  show('Progress unavailable','<p>Your cloud data has not been replaced. Check your connection and try again.</p>'+btn('again','Retry','primary')+btn('logout','Sign out'));
  get('again').onclick=()=>safeLoad(local);get('logout').onclick=disconnect;
 }
}
function login(local,signup=false){
 const action=signup?'Create account':'Sign in';
 show(action,'<p>Sync your pins, mistakes and study plan across devices.</p><form><label>Email<input id="address" type="email" required autocomplete="username" maxlength="254"></label><label>Password<input id="secret" type="password" autocomplete="'+(signup?'new-password':'current-password')+'" minlength="'+(signup?8:1)+'" required placeholder="'+(signup?'At least 8 characters':'Your password')+'"></label><button class="primary">'+action+'</button></form>'+btn('switch',signup?'I already have an account':'Create account')+(!signup?btn('reset','Forgot password?'):'')+btn('guest','Continue as guest · this browser only','link'));
 const address=get('address'),secret=get('secret');
 get('guest').onclick=()=>finish('guest');
 get('switch').onclick=()=>login(local,!signup);
 const lock=value=>body.querySelectorAll('button,input').forEach(b=>b.disabled=value);
 if(!signup)get('reset').onclick=async()=>{
  if(!address.reportValidity())return;
  lock(true);
  try{await sendPasswordResetEmail(auth,address.value.trim());tell('If your account exists, check your email for a reset link.')}catch{tell('Could not request a reset. Please try again later.')}
  lock(false);
 };
 body.querySelector('form').onsubmit=async e=>{
  e.preventDefault();lock(true);tell('Connecting…');
  try{await (signup?createUserWithEmailAndPassword:signInWithEmailAndPassword)(auth,address.value.trim(),secret.value)}
  catch(error){lock(false);tell(error.code==='auth/invalid-credential'?'Check your email and password or create an account.':error.code==='auth/email-already-in-use'?'Try signing in or resetting your password.':'Could not connect. Retry or continue as guest.');return}
  await safeLoad(local);
 };
}
dialog.addEventListener('cancel',e=>e.preventDefault());
export async function open(snapshot){
 if(connected){account();return}
 const local=JSON.parse(snapshot);
 await auth.authStateReady();
 if(auth.currentUser)await safeLoad(local);
 else login(local);
}
