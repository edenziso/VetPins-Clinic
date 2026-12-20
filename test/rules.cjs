const assert=require('node:assert/strict')
async function main(){
 const create=async()=>{const r=await fetch('http://127.0.0.1:9099/identitytoolkit.googleapis.com/v1/accounts:signUp?key=fake-api-key',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email:crypto.randomUUID()+'@example.invalid',password:crypto.randomUUID(),returnSecureToken:true})});return r.json()}
 const a=await create(),b=await create()
 assert(a.idToken&&b.idToken)
 const url='http://127.0.0.1:8087/v1/projects/demo-vetpins/databases/(default)/documents/studentProgress'
 async function call(user,method,path,expected,revision){
 const r=await fetch(url+path,{method,headers:{'Content-Type':'application/json',...(user&&{Authorization:'Bearer '+user.idToken})},body:revision?JSON.stringify({fields:{payload:{stringValue:'{}'},revision:{integerValue:revision},writeId:{stringValue:crypto.randomUUID()},updatedAt:{timestampValue:new Date().toISOString()}}}):undefined})
 console.log(method,r.status);assert.equal(r.status,expected)}
 let path='/'+a.localId
 await call(null,'GET',path,403);await call(b,'GET',path,403);await call(a,'GET',path,404);await call(b,'PATCH',path,403,1);await call(a,'GET','',403);await call(b,'DELETE',path,403)
}
main()
