/* Key of C# · interactive parts
   Sections: helpers, copy buttons, pipeline explorer (PIPE), memory stepper (STEP),
   LINQ flow (FLOW), quizzes (QUIZ), progress, course score, hero, theme. */
(function(){
'use strict';
const $=(s,r=document)=>r.querySelector(s), $$=(s,r=document)=>[...r.querySelectorAll(s)];
const esc=s=>String(s).replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const store={get(k,d){try{const v=JSON.parse(localStorage.getItem(k));return v??d}catch(e){return d}},set(k,v){try{localStorage.setItem(k,JSON.stringify(v))}catch(e){}}};
const calm=!window.matchMedia||matchMedia('(prefers-reduced-motion: reduce)').matches;

/* ---------- tiny highlighter for widget code (C#, IL, x64, JSON) ---------- */
const KW=new Set('abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using var virtual void volatile while record init required async await yield get set value'.split(' '));
const IL=new Set('ldstr call ret nop ldloc ldarg stloc box unbox unbox.any newobj ldfld stfld ldc.i4 ldc.i4.1 ldc.i4.s .method .entrypoint .maxstack sub mov add callvirt'.split(' '));
function hl(src){
  const re=/(\/\/[^\n]*|;[^\n]*$)|("(?:[^"\\\n]|\\.)*"|\$"(?:[^"\\\n]|\\.)*")|(\b\d[\w.]*\b)|([A-Za-z_.<>$'][\w.<>$']*)|([\s\S])/gm;
  let out='',m;
  while((m=re.exec(src))){
    if(m[1]){ // comment: // in C#, ; in assembly (only when the line looks like asm)
      if(m[1][0]===';'&&/"/.test(m[1])){out+=esc(m[1]);continue}
      out+=`<span class="hc">${esc(m[1])}</span>`;
    }else if(m[2])out+=`<span class="hs">${esc(m[2])}</span>`;
    else if(m[3])out+=`<span class="hn">${esc(m[3])}</span>`;
    else if(m[4]){const w=m[4];
      if(KW.has(w))out+=`<span class="hk">${esc(w)}</span>`;
      else if(IL.has(w))out+=`<span class="ho">${esc(w)}</span>`;
      else if(/^[A-Z][a-z]/.test(w))out+=`<span class="ht">${esc(w)}</span>`;
      else out+=esc(w);
    }else out+=esc(m[5]);
  }
  return out;
}

/* ---------- copy buttons on every code block ---------- */
const LANG={text:'Output',asm:'IL',csharp:'C#',cs:'C#',shell:'Terminal',sh:'Terminal',bash:'Terminal',json:'JSON',xml:'XML',il:'IL'};
$$('pre.astro-code').forEach(pre=>{
  const cb=document.createElement('div');cb.className='cb';
  pre.parentNode.insertBefore(cb,pre);cb.appendChild(pre);
  const lg=pre.dataset.language;
  if(lg&&LANG[lg]){const t=document.createElement('span');t.className='lang';t.textContent=LANG[lg];cb.appendChild(t)}
  const b=document.createElement('button');b.type='button';b.className='copy';b.textContent='Copy';cb.appendChild(b);
});
document.addEventListener('click',e=>{
  const b=e.target.closest('.copy');if(!b)return;
  const pre=b.parentNode.querySelector('pre');if(!pre)return;
  const done=()=>{b.textContent='Copied';setTimeout(()=>b.textContent='Copy',1400)};
  if(navigator.clipboard)navigator.clipboard.writeText(pre.innerText).then(done,()=>{});
});

/* ---------- pipeline explorer: lesson "hello" ---------- */
const PIPE=[
 {t:'Program.cs',w:'you write',h:'Your source code',p:'One line is a whole program. With top-level statements you don\'t write a class or a Main method; the compiler adds them.',f:'Program.cs',a:'Console.WriteLine("Hello, C#!");'},
 {t:'Roslyn',w:'dotnet build',h:'The C# compiler',p:'Roslyn checks your code and fills in what you left out. This is roughly the class it writes around your top-level statement.',f:'What the compiler sees',a:'internal class Program\n{\n    private static void <Main>$(string[] args)\n    {\n        Console.WriteLine("Hello, C#!");\n    }\n}'},
 {t:'hello.dll',w:'IL + metadata',h:'Intermediate Language',p:'The compiler does not make machine code. It writes IL, a compact instruction set for a stack machine, plus metadata describing every type and method. The same .dll runs on Windows, Linux and macOS, on Intel or ARM.',f:'IL inside hello.dll (Release build)',a:'.method private static void \'<Main>$\'(string[] args)\n{\n  .entrypoint\n  .maxstack 8\n  ldstr "Hello, C#!"\n  call void [System.Console]System.Console::WriteLine(string)\n  ret\n}'},
 {t:'Runtime',w:'dotnet run',h:'The host starts the CLR',p:'The dotnet host reads hello.runtimeconfig.json, finds a matching .NET runtime, starts the CLR (the Common Language Runtime) and loads your assembly and the base library assemblies it uses.',f:'hello.runtimeconfig.json',a:'{\n  "runtimeOptions": {\n    "tfm": "net10.0",\n    "framework": {\n      "name": "Microsoft.NETCore.App",\n      "version": "10.0.0"\n    }\n  }\n}'},
 {t:'JIT',w:'first call',h:'Just-in-time compilation',p:'Just before <Main>$ runs for the first time, the JIT compiler turns its IL into machine code for this exact CPU. Methods that run a lot are compiled again later with more optimisation; the Core movement shows how.',f:'Roughly what the JIT writes on x64',a:'sub  rsp, 28h\nmov  rcx, 1F2C3A01020h   ; the "Hello, C#!" string object\ncall System.Console:WriteLine(System.String)\nnop\nadd  rsp, 28h\nret'},
 {t:'Output',w:'your terminal',h:'It runs',p:'The machine code calls into Console, which writes to the terminal. When Main returns, the runtime shuts down and the process exits with code 0.',f:'Terminal',a:'$ dotnet run\nHello, C#!'},
];
function pipe(el){
  el.classList.add('wg');
  el.innerHTML=`<div class="wg-h"><span><b>From source to running code</b></span><span>pick a note</span></div><div class="pipe-row" role="group" aria-label="Stages">${PIPE.map((s,i)=>`<button type="button" aria-pressed="${i?'false':'true'}" data-i="${i}"><span class="hd"></span>${esc(s.t)}<span class="who">${esc(s.w)}</span></button>`).join('')}</div><div class="pipe-body"><div class="exp"></div><div class="art"></div></div>`;
  const show=i=>{const s=PIPE[i];
    $$('.pipe-row button',el).forEach((b,j)=>b.setAttribute('aria-pressed',String(i===j)));
    $('.exp',el).innerHTML=`<h4>${i+1}. ${esc(s.h)}</h4><p>${esc(s.p)}</p>`;
    $('.art',el).innerHTML=`<div class="fn">${esc(s.f)}</div><pre><code>${hl(s.a)}</code></pre>`;
  };
  $('.pipe-row',el).addEventListener('click',e=>{const b=e.target.closest('button');if(b)show(+b.dataset.i)});
  show(0);
}

/* ---------- memory stepper: lesson "value-reference" ---------- */
const R=(c,id)=>`<span class="ref ${c}">→ ${id}</span>`;
const STEP={mem:{
 code:['struct Point { public int X, Y; }','class Player { public string Name; public int Hp; }','','var a = new Point { X = 1, Y = 2 };','var b = a;              // copies all of a','b.X = 99;','var p = new Player { Name = "Ana", Hp = 100 };','var q = p;              // copies the reference','q.Hp = 50;','Console.WriteLine($"{a.X} {p.Hp}");','object o = a.X;         // boxing','int back = (int)o;      // unboxing'],
 steps:(()=>{
  const A=(hp,f)=>({id:'A',c:'r1',t:'Player',f:[['Name',R('r2','B')],['Hp',hp]],fresh:f});
  const B=f=>({id:'B',c:'r2',t:'string',f:[['chars','"Ana"']],fresh:f});
  const C=f=>({id:'C',c:'r3',t:'Int32 (boxed)',f:[['value','1']],fresh:f});
  const sa=['a','X=1, Y=2'],sb=['b','X=1, Y=2'],sb2=['b','X=99, Y=2'],sp=['p',R('r1','A')],sq=['q',R('r1','A')];
  return [
  {l:3,s:[[...sa,1]],h:[],n:'<b>a</b> is a <code>struct</code>, a value type. Its two ints live right inside the variable, here in Main\'s stack frame. Nothing goes on the heap.'},
  {l:4,s:[sa,[...sb,1]],h:[],n:'<code>b = a</code> copies all of a\'s bytes. a and b are now two separate Points that happen to hold the same numbers.'},
  {l:5,s:[sa,[...sb2,1]],h:[],n:'Changing <b>b</b> leaves <b>a</b> alone. That\'s value semantics: every copy is independent.'},
  {l:6,s:[sa,sb2,[...sp,1]],h:[A('100',1),B(1)],n:'<code>new Player</code> allocates an object on the managed heap. <b>p</b> holds only a reference to it, an 8-byte address. Every heap object starts with a header and a pointer to its type. The string "Ana" is a separate object.'},
  {l:7,s:[sa,sb2,sp,[...sq,1]],h:[A('100'),B()],n:'<code>q = p</code> copies the reference, not the object. Both variables now point at the same Player.'},
  {l:8,s:[sa,sb2,sp,sq],h:[A('50',1),B()],n:'Changing <b>Hp</b> through q changes the one shared object, so p sees 50 too. That\'s reference semantics.'},
  {l:9,s:[sa,sb2,sp,sq],h:[A('50'),B()],o:'1 50',n:'a.X is still 1 and p.Hp is now 50, exactly as the two kinds of copy predicted.'},
  {l:10,s:[sa,sb2,sp,sq,['o',R('r3','C'),1]],h:[A('50'),B(),C(1)],o:'1 50',n:'An <code>object</code> variable can only hold a reference, so assigning an int to it <b>boxes</b> it: the runtime allocates a small heap object (24 bytes on 64-bit) and copies the 1 into it.'},
  {l:11,s:[sa,sb2,sp,sq,['o',R('r3','C')],['back','1',1]],h:[A('50'),B(),C()],o:'1 50',n:'<b>Unboxing</b> checks that the box really holds an int, then copies the value back out. The box itself stays on the heap.'},
  {l:-1,s:[],h:[{...A('50'),gone:1},{...B(),gone:1},{...C(),gone:1}],o:'1 50',n:'When Main returns, its stack frame disappears at once. Nothing points at A, B or C any more, so the garbage collector will reclaim them during a later collection. You never free them yourself.'},
 ]})()}};
function stepper(el){
  const d=STEP[el.dataset.s];if(!d)return;
  el.classList.add('wg');
  el.innerHTML=`<div class="wg-h"><span><b>Step through it</b></span><div class="ctl"><button type="button" class="pv">← Back</button><span class="pos"></span><button type="button" class="nx">Next →</button></div></div><div class="st-body"><div class="st-code"><pre><code>${d.code.map(l=>`<span class="cl">${hl(l)||' '}</span>`).join('\n')}</code></pre></div><div class="st-mem"><div><h5>Stack · Main</h5><div class="stk"></div></div><div><h5>Managed heap</h5><div class="hp"></div></div></div></div><div class="st-out"></div><div class="note" aria-live="polite"></div>`;
  let i=0;
  const show=()=>{const s=d.steps[i];
    $$('.cl',el).forEach((c,j)=>c.classList.toggle('cur',j===s.l));
    $('.stk',el).innerHTML=s.s.length?s.s.map(([n,v,f])=>`<div class="slot${f?' fresh':''}"><span>${esc(n)}</span><span class="v">${v}</span></div>`).join(''):'<p class="empty">Frame gone</p>';
    $('.hp',el).innerHTML=s.h.length?s.h.map(o=>`<div class="obj${o.fresh?' fresh':''}${o.gone?' gone':''}"><div class="oh"><span class="ref ${o.c}">${o.id}</span><span>${esc(o.t)}</span></div><div class="hdr">header · type pointer</div>${o.f.map(([n,v])=>`<div class="slot"><span>${esc(n)}</span><span class="v">${v}</span></div>`).join('')}</div>`).join(''):'<p class="empty">Nothing yet</p>';
    $('.st-out',el).textContent=s.o||'';
    $('.note',el).innerHTML=s.n;
    $('.pos',el).textContent=`${i+1} / ${d.steps.length}`;
    $('.pv',el).disabled=i===0;$('.nx',el).disabled=i===d.steps.length-1;
  };
  $('.pv',el).onclick=()=>{if(i>0){i--;show()}};
  $('.nx',el).onclick=()=>{if(i<d.steps.length-1){i++;show()}};
  show();
}

/* ---------- LINQ flow: lesson "linq" ---------- */
const FLOW={take:{
 q:'string[] games = ["Celeste", "Doom", "Hades", "Inside", "Portal"];\n\nvar q = games.Where(g => g.Length > 5)\n             .Select(g => g.ToUpper())\n             .Take(2);\n\nforeach (var name in q) Console.WriteLine(name);',
 items:['Celeste','Doom','Hades','Inside','Portal'],
 // src: state of each source item: w waiting, r being read, x rejected, p passed on
 steps:[
  {src:'wwwww',wh:[],se:[],tk:[],o:'',n:'Building <b>q</b> runs nothing at all. q is just a recipe: Take wraps Select, which wraps Where, which wraps the array. Nothing has been read yet.'},
  {src:'rwwww',wh:[['Celeste · 7 letters','here']],se:[],tk:[],o:'',n:'<code>foreach</code> asks Take for an item. Take asks Select, Select asks Where, and Where reads the first game from the array. Its length is 7, so the test passes.'},
  {src:'pwwww',wh:[],se:[['CELESTE','here']],tk:[],o:'',n:'Where hands "Celeste" up to Select, which turns it into "CELESTE".'},
  {src:'pwwww',wh:[],se:[],tk:[['CELESTE · 1 of 2','out']],o:'CELESTE',n:'Take counts it (1 of 2) and passes it to the loop, which prints it. Only now has one item gone all the way through.'},
  {src:'prwww',wh:[['Doom · 4 letters','no']],se:[],tk:[['CELESTE','out']],o:'CELESTE',n:'The loop asks for the next item. Where reads "Doom": 4 is not more than 5, so Where drops it and reads again straight away.'},
  {src:'pxrww',wh:[['Hades · 5 letters','no']],se:[],tk:[['CELESTE','out']],o:'CELESTE',n:'"Hades" has exactly 5 letters, and 5 is not more than 5. Dropped too. Where keeps reading until something passes.'},
  {src:'pxxrw',wh:[['Inside · 6 letters','here']],se:[],tk:[['CELESTE','out']],o:'CELESTE',n:'"Inside" has 6 letters, so it passes.'},
  {src:'pxxpw',wh:[],se:[['INSIDE','here']],tk:[['CELESTE','out']],o:'CELESTE',n:'Select makes it "INSIDE".'},
  {src:'pxxpw',wh:[],se:[],tk:[['CELESTE','out'],['INSIDE · 2 of 2','out']],o:'CELESTE\nINSIDE',n:'Take counts 2 of 2 and the loop prints it.'},
  {src:'pxxpw',wh:[],se:[],tk:[['CELESTE','out'],['INSIDE','out']],o:'CELESTE\nINSIDE',n:'The loop asks once more. Take has already given 2 items, so it says "no more" <b>without asking Select at all</b>. "Portal" is never read. Lazy pipelines only do the work someone asks for.'},
 ]}};
function flow(el){
  const d=FLOW[el.dataset.f];if(!d)return;
  el.classList.add('wg');
  el.innerHTML=`<div class="wg-h"><span><b>Watch the items flow</b></span><div class="ctl"><button type="button" class="pv">← Back</button><span class="pos"></span><button type="button" class="nx">Next →</button></div></div><div class="fl-q"><pre style="margin:0;font:500 13px/1.7 var(--ff-m);overflow-x:auto"><code>${hl(d.q)}</code></pre></div><div class="fl-lanes"><div class="lane"><h5>games<small>the array</small></h5><div class="l0"></div></div><div class="lane"><h5>Where<small>Length &gt; 5</small></h5><div class="l1"></div></div><div class="lane"><h5>Select<small>ToUpper()</small></h5><div class="l2"></div></div><div class="lane"><h5>Take(2)<small>then foreach</small></h5><div class="l3"></div></div></div><div class="st-out"></div><div class="note" aria-live="polite"></div>`;
  const cls={w:'wait',r:'here',x:'no',p:'out'},lbl={w:'not read',r:'reading',x:'dropped',p:'passed'};
  const lane=a=>a.map(([t,c])=>`<div class="fi ${c}">${esc(t)}</div>`).join('')||'<p class="empty" style="font:italic 400 13px var(--ff-d);color:var(--mute);margin:4px 0">idle</p>';
  let i=0;
  const show=()=>{const s=d.steps[i];
    $('.l0',el).innerHTML=d.items.map((t,j)=>`<div class="fi ${cls[s.src[j]]}"><span>${esc(t)}</span><span>${lbl[s.src[j]]}</span></div>`).join('');
    $('.l1',el).innerHTML=lane(s.wh);$('.l2',el).innerHTML=lane(s.se);$('.l3',el).innerHTML=lane(s.tk);
    $('.st-out',el).textContent=s.o;$('.note',el).innerHTML=s.n;
    $('.pos',el).textContent=`${i+1} / ${d.steps.length}`;
    $('.pv',el).disabled=i===0;$('.nx',el).disabled=i===d.steps.length-1;
  };
  $('.pv',el).onclick=()=>{if(i>0){i--;show()}};
  $('.nx',el).onclick=()=>{if(i<d.steps.length-1){i++;show()}};
  show();
}

/* ---------- quizzes: [question, options, index of right answer, explanation] ---------- */
const QUIZ={
 hello:[
  ['What does the C# compiler make from Program.cs?',['Machine code for your CPU','IL and metadata inside a .dll','A copy of the .cs file without comments','JavaScript for the browser'],1,'Roslyn writes IL (Intermediate Language) plus metadata. Machine code comes later, from the JIT, on the computer that runs it.'],
  ['When does a normal .NET method become machine code?',['When you run dotnet build','The first time the method is called','Every time the method is called','Never: the IL is always interpreted'],1,'The JIT compiles each method just before its first call and reuses the result. Hot methods can be recompiled later with more optimisation. NativeAOT is the exception: it compiles everything ahead of time.'],
  ['You write one line with no class and no Main. What happens?',['The compiler generates a Program class and an entry method for you','The code runs outside of any method','It only works in a script file','You get a compile error'],0,'That is a top-level statement. The compiler wraps it in a generated class with an entry method named <Main>$.'],
  ['Which command creates a new console project?',['dotnet new console','dotnet create app','csc --new','nuget init'],0,'dotnet new console makes a folder with a .csproj and a Program.cs. Then dotnet run builds and runs it.'],
 ],
 linq:[
  ['When does var q = games.Where(g => g.Length > 5) run the test?',['Straight away, over every item','Only when something enumerates q','On a background thread','At compile time'],1,'Where is deferred. It returns an object that remembers the source and the lambda; the lambda runs when a foreach, ToList, Count or similar pulls items through.'],
  ['In the walkthrough, why was "Portal" never read?',['Its name is too short','Take(2) already had two items, so it stopped asking','Select skipped it','Arrays only allow four reads'],1,'Take stops pulling once it has produced its count. Nothing upstream runs again, so the rest of the array is never touched.'],
  ['You call q.Count() and then foreach over q. How often does the whole pipeline run?',['Once: Count stores the results','Twice: each enumeration starts again from the array','Never: Count doesn\'t enumerate','Only for Count'],1,'Every enumeration of a deferred query re-runs it from the source. If you need the results more than once, call ToList() or ToArray() once and reuse that.'],
  ['Which of these runs immediately?',['Select','Where','OrderBy','ToList'],3,'ToList enumerates the query and copies the results into a new list right away. Select, Where and OrderBy are all deferred (OrderBy reads everything only once you start enumerating it).'],
 ],
 mem:[
  ['a is a struct. You write var b = a; then b.X = 99. What is a.X now?',['99','Still its old value','It doesn\'t compile','null'],1,'Assigning a struct copies all of its fields. a and b are independent.'],
  ['p is a class instance. You write var q = p; then q.Hp = 50. What is p.Hp?',['Still 100','50','0','It throws'],1,'Assigning a class variable copies the reference. p and q point at the same object.'],
  ['Which line allocates on the managed heap? (Point is a struct.)',['int n = 5;','object o = n;','var pt = new Point();','int m = n;'],1,'object o = n boxes the int into a new heap object. new on a struct does not allocate on the heap; it just initialises the value where it lives.'],
  ['A class has a field of struct type Point. Where do that Point\'s X and Y live?',['Always on the stack','Inline, inside the class object on the heap','In a separate box on the heap','In the method table'],1,'Value types live wherever they are declared. As a local they usually sit on the stack (or in a register); as a field they are stored inline inside the object that contains them.'],
 ]};
function quiz(el){
  // data-json (from the Quiz component: {q,o,a,w}) or data-q (a set in QUIZ above: [q,o,a,w])
  const qs=el.dataset.json?JSON.parse(el.dataset.json).map(x=>[x.q,x.o,x.a,x.w]):QUIZ[el.dataset.q];if(!qs)return;
  let right=0,answered=0;
  el.innerHTML=qs.map((q,i)=>`<div class="qq" data-i="${i}"><p class="q"><span class="qn">${i+1}.</span>${esc(q[0])}</p><div class="opts">${q[1].map((o,j)=>`<button type="button" data-j="${j}">${esc(o)}</button>`).join('')}</div><p class="fb" aria-live="polite"></p></div>`).join('')+'<p class="qscore" aria-live="polite"></p>';
  el.addEventListener('click',e=>{
    const b=e.target.closest('.opts button');if(!b||b.disabled)return;
    const box=b.closest('.qq'),q=qs[+box.dataset.i],j=+b.dataset.j,ok=j===q[2];
    $$('button',box).forEach((x,k)=>{x.disabled=true;if(k===q[2])x.classList.add('right')});
    if(!ok)b.classList.add('wrong');
    $('.fb',box).innerHTML=`<b class="${ok?'ok':'no'}">${ok?'Right.':'Not quite.'}</b> ${esc(q[3])}`;
    answered++;if(ok)right++;
    if(answered===qs.length)$('.qscore',el).textContent=`${right} of ${qs.length} right.${right===qs.length?' Bravo.':' Read the explanations above, then try the exercises.'}`;
  });
}


/* ---------- runnable programs: sent to Compiler Explorer (godbolt.org), which builds and runs them on .NET 10 ---------- */
const CE={id:'dotnet100csharpcoreclr',lang:'csharp'};
// A .NET 10 project turns on nullable checks and adds these usings for you; Compiler Explorer doesn't, so we add them.
const PRE='#nullable enable\nusing System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Net.Http; using System.Threading; using System.Threading.Tasks;\n',PRE_LINES=2;
const fixLines=t=>t.replace(/<source>\((\d+),(\d+)\)/g,(m,l,c)=>`Program.cs(${Math.max(1,+l-PRE_LINES)},${c})`).replace(/<source>/g,'Program.cs');
function runner(el){
  const blocks=$$('.cb',el);if(!blocks.length)return;
  const codeEl=$('code',blocks[0]),orig=codeEl.textContent;
  let out=blocks[1];
  if(out){out.classList.add('out');$('.copy',out)?.remove();const lg=$('.lang',out);if(lg)lg.textContent='Output';else{const t=document.createElement('span');t.className='lang';t.textContent='Output';out.appendChild(t)}}
  else{out=document.createElement('div');out.className='cb out';out.innerHTML='<pre class="astro-code"><code></code></pre><span class="lang">Output</span>';blocks[0].after(out)}
  const outCode=$('code',out)||$('pre',out);
  const bar=document.createElement('div');bar.className='run-b';
  bar.innerHTML='<button type="button" class="btn pri rb">Run it</button><button type="button" class="btn eb">Edit</button><button type="button" class="btn xb" hidden>Reset</button><a class="ce" target="_blank" rel="noopener">Open in Compiler Explorer ↗</a><span class="rs" aria-live="polite"></span>';
  blocks[0].after(bar);
  const [rb,eb,xb]=$$('button',bar),st=$('.rs',bar),ce=$('.ce',bar);
  const src=()=>{const t=codeEl.innerText;return(t&&t.trim()?t:codeEl.textContent).replace(/\u00a0/g,' ')};
  const link=()=>{const state={sessions:[{id:1,language:CE.lang,source:'// In a .NET project these two lines are added for you.\n'+PRE+'\n'+src(),compilers:[{id:CE.id,options:''}],executors:[{compiler:{id:CE.id,options:'',libs:[]},stdin:(el.dataset.stdin||'').replace(/\\n/g,'\n')}]}]};
    ce.href='https://godbolt.org/clientstate/'+btoa(unescape(encodeURIComponent(JSON.stringify(state))));};
  ce.addEventListener('mousedown',link);ce.addEventListener('focus',link);link();
  eb.addEventListener('click',()=>{const on=codeEl.isContentEditable;codeEl.contentEditable=on?'false':'plaintext-only';
    if(codeEl.contentEditable!=='plaintext-only'&&!on)codeEl.contentEditable='true';
    eb.textContent=on?'Edit':'Done editing';xb.hidden=false;if(!on)codeEl.focus();el.classList.toggle('editing',!on)});
  codeEl.addEventListener('keydown',e=>{if(e.key==='Tab'){e.preventDefault();document.execCommand('insertText',false,'    ')}});
  xb.addEventListener('click',()=>{codeEl.textContent=orig;codeEl.contentEditable='false';el.classList.remove('editing');eb.textContent='Edit';xb.hidden=true});
  rb.addEventListener('click',async()=>{
    rb.disabled=true;st.textContent='Building and running on Compiler Explorer…';out.classList.remove('err');
    try{
      const r=await fetch(`https://godbolt.org/api/compiler/${CE.id}/compile`,{method:'POST',headers:{'Content-Type':'application/json',Accept:'application/json'},
        body:JSON.stringify({source:PRE+src(),lang:CE.lang,allowStoreCodeDebug:false,options:{userArguments:'',executeParameters:{args:[],stdin:(el.dataset.stdin||'').replace(/\\n/g,'\n')},compilerOptions:{executorRequest:true},filters:{execute:true},tools:[],libraries:[]}})});
      if(!r.ok)throw new Error('HTTP '+r.status);
      const j=await r.json(),t=a=>fixLines((a||[]).map(x=>x.text).join('\n').replace(/\x1b\[[0-9;]*[A-Za-z]/g,''));
      const build=j.buildResult||{},bErr=t(build.stderr)||t(build.stdout);
      let text='';
      if(j.didExecute===false||(build.code&&build.code!==0)){text=bErr||t(j.stderr)||'The program did not build.';out.classList.add('err');st.textContent='It did not build. The messages are below.'}
      else{text=t(j.stdout);const e=t(j.stderr);if(e)text+=(text?'\n':'')+e;
        st.textContent=`Exit code ${j.code}`+(j.code?' (not 0, so the program reported an error or crashed)':'')+'.';if(j.code)out.classList.add('err')}
      outCode.textContent=text.replace(/\/app\//g,'')||'(no output)';out.dataset.live='1';
    }catch(e){st.textContent='Compiler Explorer could not be reached just now. The output shown is from our own run.'}
    rb.disabled=false;
  });
}
$$('.run').forEach(runner);
$$('.pipe').forEach(pipe);$$('.stepper').forEach(stepper);$$('.flow').forEach(flow);$$('.quiz').forEach(quiz);

/* ---------- progress ---------- */
const KEY='koc-done';
let done=new Set(store.get(KEY,[]));
function sync(){
  $$('.done[data-m]').forEach(b=>{const on=done.has(b.dataset.m);b.setAttribute('aria-pressed',String(on));b.textContent=on?'Done ✓':'Mark done';const m=b.closest('.mod');if(m)m.classList.toggle('is-done',on)});
  $$('.track').forEach(t=>{const ids=$$('.mod',t).map(m=>m.id.slice(2)),n=ids.filter(id=>done.has(id)).length;
    const bar=$('.prog .bar i',t),c=$('.prog .cnt',t);if(bar)bar.style.width=(ids.length?100*n/ids.length:0)+'%';if(c)c.textContent=`${n} of ${ids.length} done`});
  const tot=$('#tot');if(tot)tot.textContent=`${done.size} / ${tot.dataset.total} done`;
  $$('#score .nt').forEach(a=>a.classList.toggle('done',done.has(a.dataset.m)));
}
document.addEventListener('click',e=>{
  const b=e.target.closest('.done[data-m]');if(!b)return;
  const id=b.dataset.m;done.has(id)?done.delete(id):done.add(id);store.set(KEY,[...done]);sync();
});
window.addEventListener('storage',e=>{if(e.key===KEY){done=new Set(store.get(KEY,[]));sync()}});

/* ---------- the course score (home page) ---------- */
const svg=$('#score');
if(svg){
  const NS='http://www.w3.org/2000/svg',mk=(t,a,p)=>{const e=document.createElementNS(NS,t);for(const k in a)e.setAttribute(k,a[k]);if(p)p.appendChild(e);return e};
  const tracks=$$('.track').map(s=>({id:s.id.slice(6),num:$('.roman',s).textContent,name:$('h2',s).textContent,mods:$$('.mod',s).map(m=>({id:m.id.slice(2),t:$('h3',m).textContent,lv:m.dataset.lv,r:m.classList.contains('ready')}))}));
  const W=1000,H0=24,SH=104,G=9,X0=150,X1=980,BASE={b:1,i:3,a:5,x:7};
  const H=H0+tracks.length*SH+8;
  svg.setAttribute('viewBox',`0 0 ${W} ${H}`);
  tracks.forEach((t,ti)=>{
    const g=mk('g',{class:'g-'+t.id},svg),top=H0+ti*SH+18,bot=top+4*G;
    for(let k=0;k<5;k++)mk('line',{class:'stl',x1:X0-24,x2:X1+8,y1:top+k*G,y2:top+k*G},g);
    mk('line',{class:'bar',x1:X0-24,x2:X0-24,y1:top,y2:bot},g);
    mk('line',{class:'bar',x1:X1+8,x2:X1+8,y1:top,y2:bot,'stroke-width':ti===tracks.length-1?4:1.4},g);
    const mv=mk('text',{class:'mv',x:22,y:top+24},g);mv.textContent=t.num;
    const mn=mk('text',{class:'mvn',x:22,y:top+44},g);mn.textContent=t.name.split(':')[0];
    const sp=Math.min(60,(X1-X0)/t.mods.length);
    t.mods.forEach((m,i)=>{
      const step=BASE[m.lv]+((i*5+ti*3)%3)-1,x=X0+sp*i+sp/2-10,y=bot-step*G/2;
      const a=mk('a',{class:'nt',href:'#m-'+m.id,'data-m':m.id},g);
      mk('title',{},a).textContent=`${t.num}.${m.id.slice(1)} ${m.t}${m.r?' (lesson ready)':''}`;
      if(m.r)mk('circle',{class:'rdy',cx:x,cy:y,r:13},a);
      // ledger lines for notes above or below the staff
      for(let s=-2;s>=step;s-=2)mk('line',{class:'stl',x1:x-11,x2:x+11,y1:bot-s*G/2,y2:bot-s*G/2},a);
      for(let s=10;s<=step;s+=2)mk('line',{class:'stl',x1:x-11,x2:x+11,y1:bot-s*G/2,y2:bot-s*G/2},a);
      mk('ellipse',{cx:x,cy:y,rx:7.2,ry:5.2,transform:`rotate(-20 ${x} ${y})`},a);
      if(step<4)mk('line',{x1:x+6.4,x2:x+6.4,y1:y-1,y2:y-30},a);else mk('line',{x1:x-6.4,x2:x-6.4,y1:y+1,y2:y+30},a);
      mk('text',{x:x,y:bot+30,'text-anchor':'middle'},a).textContent=m.id.slice(1);
    });
  });
  if(!calm){const ph=mk('line',{class:'ph',x1:X0,x2:X0,y1:H0,y2:H-8},svg);
    mk('animateTransform',{attributeName:'transform',type:'translate',from:'0 0',to:`${X1-X0} 0`,dur:'14s',repeatCount:'indefinite'},ph);}
  svg.addEventListener('click',e=>{const a=e.target.closest('.nt');if(!a)return;e.preventDefault();const m=document.getElementById('m-'+a.dataset.m);if(m){m.scrollIntoView({behavior:calm?'auto':'smooth',block:'center'});m.classList.remove('fresh');void m.offsetWidth;m.classList.add('fresh');history.replaceState(null,'','#m-'+a.dataset.m)}});
}
sync();

/* ---------- hero: play the three staves ---------- */
const sheet=$('#sheet');
if(sheet&&!calm){
  sheet.classList.add('anim');
  const lines=$$('.ln',sheet);let i=0;
  const tick=()=>{if(i<lines.length){lines[i++].classList.add('on');setTimeout(tick,i===1||i===4?900:520)}else setTimeout(()=>{lines.forEach(l=>l.classList.remove('on'));i=0;setTimeout(tick,700)},6000)};
  setTimeout(tick,400);
}

/* ---------- theme ---------- */
const tg=$('#theme'),root=document.documentElement;
const setLabel=()=>{if(tg)tg.setAttribute('aria-label',root.dataset.theme==='dark'?'Switch to light mode':'Switch to dark mode')};
setLabel();
if(tg)tg.addEventListener('click',()=>{const t=root.dataset.theme==='dark'?'light':'dark';root.dataset.theme=t;try{localStorage.setItem('koc-theme',t)}catch(e){}const m=$('meta[name=theme-color]');if(m)m.content=t==='dark'?'#120c1f':'#f3eee2';setLabel()});
  // YouTube: load the player only when the reader presses play
  document.querySelectorAll('.video[data-yt]').forEach(function (v) {
    var btn = v.querySelector('.yt-face'); if (!btn) return;
    btn.addEventListener('click', function () {
      var f = document.createElement('iframe');
      f.src = 'https://www.youtube.com/embed/' + encodeURIComponent(v.dataset.yt) + '?autoplay=1&rel=0';
      f.referrerPolicy = 'strict-origin-when-cross-origin';
      f.title = btn.getAttribute('aria-label').replace(/^Play the video: /, '');
      f.allow = 'accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture';
      f.allowFullscreen = true;
      btn.replaceWith(f);
    });
  });
})();
