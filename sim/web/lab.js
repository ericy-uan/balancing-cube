import {createView} from './view.js'
import {monitor,download} from './chart.js'
import {form,tabs,select} from './controls.js'

const $=id=>document.getElementById(id)
const notice=document.querySelector('.notice')
function alertUser(text=''){
  notice.hidden=!text
  notice.textContent=text
}
async function openLab(){
  const cfg=await (await fetch('/config')).json()
  if(!cfg.motor)throw Error('This server is out of date. Open Start simulator.cmd for the new lab.')
  const defaults=cfg.defaults
  let settings={...defaults}
  $('engine').textContent='MuJoCo '+cfg.engine+' · '+cfg.dt*1000+' ms'
  $('spec').textContent='150 mm  /  '+cfg.cad.total.kg.toFixed(3)+' kg  /  '+cfg.cad.count+' parts  /  C58A + E626S'
  const plot=monitor()
  const view=await createView($('viewport'),cfg.cad)
  let running=false, busy=false, requestedReset=true, edits={}, impulse=0, step=0
  let frame=null, previous=performance.now(), pending=0
  const stages=[...$('sequence').querySelectorAll('li')]
  function sequence(){
    const {phase,missed,assist,contacts,tilt}=frame
    if(settings.mode==='motor'){
      for(const el of stages){if(el.dataset.phase==='flat')el.setAttribute('aria-current','step');else el.removeAttribute('aria-current')}
      const labels={flat:'Ready for unassisted test',spin_up:'Spinning X wheel',brake:'Electrical braking',settle:'Settling',motor_done:frame.contacts===4?'Complete: no lift-off':'Test complete'}
      $('phase').textContent=labels[phase]||phase
      $('phase').dataset.kind=phase==='motor_done'?'hold':'lift'
      $('assist').textContent='Peak tilt '+(frame.peakInclination<.001?'<0.001':frame.peakInclination.toFixed(3))+' deg; no external torque'
      return
    }
    const lifting=phase.startsWith('lift')
    const stage=phase.replace('lift_','')
    for(const el of stages){
      if(stage===el.dataset.phase)el.setAttribute('aria-current','step')
      else el.removeAttribute('aria-current')
    }
    const lost=missed||(!lifting&&phase!=='flat'&&(tilt>5||contacts>(phase==='edge'?2:1)))
    const label=stage==='edge'?'Edge':'Vertex'
    const text=phase==='flat'?'Hand lifts · Wheels balance':
      lost?label+' lost · Reset to retry':
      lifting?'Assisted lift to '+stage:
      !settings.enabled?'Released · Open loop':
      tilt>.25?'Catching '+stage:label+' balance · '+(phase==='edge'?'X wheel':'X, Y, Z wheels')
    if($('phase').textContent!==text)$('phase').textContent=text
    $('phase').dataset.kind=lost?'lost':lifting?'lift':'hold'
    $('assist').textContent=lifting?assist.toFixed(2)+' N·m external':''
  }
  function status(){
    const lost=frame?.stop
    const limited=frame?.saturation&&settings.enabled
    const demo=settings.mode==='demo', motor=settings.mode==='motor'
    const cut=settings.voltage<=cfg.pack.cutoff_V
    const over=frame?.speedLimit>0&&frame.rpm.some(v=>Math.abs(v)>frame.speedLimit+1)
    const warn=cut?'Battery cutoff':over?'Over speed cap':limited?'Torque limited':''
    $('status').textContent=lost?'Pivot lost':warn||(running?settings.enabled?'Running':'Open loop':frame?.t?'Paused':'Ready')
    $('status').dataset.kind=lost?'lost':warn?'limit':running?'running':'paused'
    $('playText').textContent=running?'Pause':lost?'Retry':(demo||motor)&&!frame?.t?(motor?'Run test':'Run demo'):motor&&frame?.phase==='motor_done'?'Retry':'Run'
    $('playIcon').textContent=running?'Ⅱ':'▶'
    $('play').disabled=!frame
    $('step').disabled=running||lost||(motor&&frame?.phase==='motor_done')
    $('negative').disabled=$('positive').disabled=lost||motor||(demo&&!['edge','vertex'].includes(frame?.phase))
    if((demo||motor)&&frame)sequence()
  }
  function run(flag){
    running=flag
    view.motion(flag)
    previous=performance.now()
    pending=0
    status()
  }
  function reset(){
    run(false)
    edits={};impulse=0;step=0;requestedReset=true
    alertUser()
  }
  function update(key,value){
    if(settings[key]===value)return
    settings[key]=value
    if(key==='mode'&&['demo','motor'].includes(value))settings.contact=true
    if(cfg.reset.includes(key)){reset();renderSettings()}
    else edits[key]=value
  }
  const renderSettings=form(cfg,()=>settings,update)
  renderSettings()
  tabs('mode',value=>update('mode',value))
  tabs('chartTabs',plot.signal)
  $('enabled').onchange=e=>update('enabled',e.target.checked)
  $('contact').onchange=e=>update('contact',e.target.value==='free')
  $('play').onclick=()=>{if(frame?.stop||frame?.phase==='motor_done')reset();run(!running)}
  $('reset').onclick=reset
  $('step').onclick=()=>{step=20}
  $('about').onclick=()=>$('info').showModal()
  $('ratings').onclick=()=>$('motorInfo').showModal()
  $('home').onclick=view.home
  function toggle(id,fn){
    $(id).onclick=e=>{
      const b=e.currentTarget
      const v=b.getAttribute('aria-pressed')!=='true'
      b.setAttribute('aria-pressed',v)
      fn(v)
    }
  }
  toggle('covers',value=>view.parts(false,value))
  toggle('drives',value=>{
    $('covers').disabled=value
    view.parts(value,$('covers').getAttribute('aria-pressed')==='true')
  })
  toggle('labels',view.labels)
  toggle('com',view.mass)
  toggle('explode',value=>{
    view.setExploded(value)
    $('viewNote').textContent=value?'Exploded view · Physics uses fitted positions':'Drag to orbit · Scroll to zoom'
  })
  for(const [id,sign] of [['negative',-1],['positive',1]])$(id).onclick=()=>{
    if(!$('kick').reportValidity())return
    impulse=sign*Number($('kick').value)/1000
    if(!running)run(true)
  }
  $('defaults').onclick=()=>{settings={...defaults};renderSettings();reset()}
  $('save').onclick=()=>download('cube-'+settings.mode+'-preset.json',
     JSON.stringify({format:'BC-150-2',settings},null,2),'application/json')
  $('load').onclick=()=>$('file').click()
  $('file').onchange=async e=>{
    const file=e.target.files[0];e.target.value=''
    if(!file)return
    try{
      if(file.size>8192)throw Error()
      const data=JSON.parse(await file.text())
      let p=data.settings
      const legacy=data.format==='BC-150-1'
      if(legacy){
        if(p.gravity!==9.80665||!['edge','vertex'].includes(p.mode))throw Error()
        delete p.gravity
        for(const k of ['kp','ki','kd','momentum'])p['edge_'+k]=p[k]
        p.voltage=defaults.voltage;p.amps=defaults.amps;p.duty=defaults.duty
        for(const k of ['torque','rpm'])if(typeof p[k]==='number')p[k]=Math.min(p[k],defaults[k])
      }else if(data.format!=='BC-150-2')throw Error()
      if(Object.keys(p).length!==Object.keys(defaults).length)throw Error()
      for(const [k,v] of Object.entries(defaults)){
        const n=p[k],bounds=cfg.limits[k]
        if(typeof n!==typeof v||(bounds&&(!Number.isFinite(n)||n<bounds[0]||n>bounds[1])))throw Error()
      }
      if(!['demo','motor','edge','vertex'].includes(p.mode)||(['demo','motor'].includes(p.mode)&&!p.contact)||
         !['continuous','rated'].includes(p.duty))throw Error()
      settings=p;renderSettings();reset()
      if(legacy)alertUser('Legacy preset loaded with BM50 continuous limits and nominal battery voltage.')
    }catch{alertUser('Invalid BC-150 preset. The previous settings are unchanged.')}
  }
  document.addEventListener('keydown',e=>{
    if(e.ctrlKey||e.metaKey||e.altKey||document.querySelector('dialog[open]')||/INPUT|SELECT|TEXTAREA/.test(e.target.tagName))return
    const id={' ':'play',r:'reset',h:'home',e:'explode',w:'drives','.':'step',arrowleft:'negative',arrowright:'positive'}[e.key.toLowerCase()]
    if(id&&!e.repeat){e.preventDefault();$(id).click()}
  })
  document.addEventListener('visibilitychange',()=>{if(document.hidden)run(false)})
  async function advance(){
    if(busy)return
    const now=performance.now()
    if(running)pending=Math.min(.2,pending+(now-previous)*.001*Number($('speed').value))
    previous=now
    const n=running?Math.floor(pending/cfg.dt):step
    if(!requestedReset&&!impulse&&!n&&!Object.keys(edits).length)return
    const resetNow=requestedReset
    const request={steps:n,reset:resetNow,settings:resetNow?{...settings}:edits,impulse}
    if(running)pending=Math.max(0,pending-n*cfg.dt)
    if(impulse)plot.impulse(frame?.t??0)
    requestedReset=false;edits={};impulse=0;step=0
    busy=true
    try{
      const response=await fetch('/run',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(request)})
      const data=await response.json()
      if(!response.ok)throw Error(data.error||'Control request rejected')
      if(requestedReset)return
      if(resetNow&&frame?.phase!==data.frame.phase){
        const signal=['demo','motor'].includes(settings.mode)?'inclination':'tilt'
        select('chartTabs',signal)
        plot.signal(signal)
      }
      frame=data.frame
      view.frame(frame,resetNow)
      plot.update(frame,data.samples,resetNow,settings)
      if(frame.stop){run(false);alertUser('Another face reached the table. Reset or switch to table contact.')}
      else if(frame.phase==='motor_done'&&settings.mode==='motor'&&running){run(false)}
      else status()
    }catch(e){
      run(false)
      alertUser('Simulation paused. '+e.message)
    }finally{busy=false}
  }
  function tick(){advance();requestAnimationFrame(tick)}
  tick()
}
openLab().catch(err=>{alertUser('Could not start the lab. '+err.message);$('status').textContent='Offline';console.error(err)})
