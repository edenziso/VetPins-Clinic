import {initializeApp,deleteApp} from 'firebase/app';
import {initializeAuth,inMemoryPersistence,createUserWithEmailAndPassword,signInWithEmailAndPassword,deleteUser} from 'firebase/auth';
import {getFirestore,getDoc,doc,runTransaction,serverTimestamp,deleteDoc} from 'firebase/firestore/lite';
import config from '../../firebase-config.json' with {type:'json'};
import assert from 'node:assert/strict';
const devices=[0,1,2].map(i=>{const app=initializeApp(config,'device'+i);return {app,auth:initializeAuth(app,{persistence:inMemoryPersistence}),db:getFirestore(app)}});
let a,b,ref;
const first=devices[0],second=devices[1],other=devices[2];
const name=()=>('vetpins-qa-'+crypto.randomUUID()+'@example.com');
try{
 const email=name(),pass=crypto.randomUUID();
 a=(await createUserWithEmailAndPassword(first.auth,email,pass)).user;
 ref=doc(first.db,'studentProgress',a.uid);
 const payload=JSON.stringify({version:1,values:[{key:'xp',number:16},{key:'missQA',number:1},{key:'dueQA',number:2}],attempt:{index:1,ids:['qa1','qa2']}});
 await runTransaction(first.db,async tx=>{assert.equal((await tx.get(ref)).exists(),false);tx.set(ref,{payload,revision:1,updatedAt:serverTimestamp(),writeId:crypto.randomUUID()})});
 await signInWithEmailAndPassword(second.auth,email,pass);
 const r=doc(second.db,'studentProgress',a.uid);
 assert.equal((await getDoc(r)).data().payload,payload);
 await runTransaction(second.db,async tx=>{assert.equal((await tx.get(r)).data().revision,1);tx.update(r,{revision:2,writeId:crypto.randomUUID(),updatedAt:serverTimestamp()})});
 assert.equal((await getDoc(ref)).data().revision,2);console.log('Two-way sync passed');
 b=(await createUserWithEmailAndPassword(other.auth,name(),crypto.randomUUID())).user;
 const foreign=doc(other.db,'studentProgress',a.uid);
 await assert.rejects(getDoc(foreign),e=>e.code==='permission-denied');
 await assert.rejects(deleteDoc(foreign),e=>e.code==='permission-denied');
 console.log('Account isolation passed');
} catch(e){console.error(e.code||e.name);process.exitCode=1}
finally{
 if(b){await deleteUser(b); console.log('Isolated QA account removed')}
 if(a){if(ref)await deleteDoc(ref);await deleteUser(a);console.log('QA record and owner removed')}
 await Promise.all(devices.map(d=>deleteApp(d.app)))
}
