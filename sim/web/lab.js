import {createView} from './view.js'
import {monitor,download} from './chart.js'
import {form,tabs} from './controls.js'

const $=id=>document.getElementById(id)
const notice=document.querySelector('.notice')
function alertUser(text=''){
  notice.hidden=!text
  notice.textContent=text
}
async function openLab(){
  const cfg=await (await fetch('/config')).json()
  const defaults={...cfg.defaults,contact:true}
  let settings={...defaults}
  $('engine').textContent='MuJoCo '+cfg.engine+' · '+cfg.dt*1000+' ms'
  $('spec').textContent='150 mm  /  '+cfg.cad.total.kg.toFixed(3)+' kg  /  '+cfg.cad.count+' parts  /  J = '+(cfg.cad.rotors.X.axial_kgm2*1e6).toFixed(2)+' × 10⁻⁶ kg·m²'
  const plot=monitor()
  const view=await createView($('viewport'),cfg.cad)
  let running=false, busy=false, requestedReset=true, edits={}, impulse=0, step=0
  let frame=null, previous=performance.now(), pending=0
  function status(){
    const lost=frame?.stop
    const limited=frame?.saturation&&settings.enabled
    $('status').textContent=lost?'Pivot lost':limited?'Torque limited':running?settings.enabled?'Running':'Open loop':'Paused'
    $('status').dataset.kind=lost?'lost':limited?'limit':running?'running':'paused'
    $('playText').textContent=running?'Pause':lost?'Retry':'Run'
    $('playIcon').textContent=running?'Ⅱ':'▶'
    $('play').disabled=!frame
    $('step').disabled=running||lost
    $('negative').disabled=$('positive').disabled=lost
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
    if(cfg.reset.includes(key)){reset();renderSettings()}
    else edits[key]=value
  }
  const renderSettings=form(cfg,()=>settings,update)
  renderSettings()
  tabs('mode',value=>update('mode',value))
  tabs('chartTabs',plot.signal)
  $('enabled').onchange=e=>update('enabled',e.target.checked)
  $('contact').onchange=e=>update('contact',e.target.value==='free')
  $('play').onclick=()=>{if(frame?.stop)reset();run(!running)}
  $('reset').onclick=reset
  $('step').onclick=()=>{step=20}
  $('about').onclick=()=>$('info').showModal()
  $('home').onclick=view.home
  function toggle(id,fn){
    $(id).onclick=e=>{
      const b=e.currentTarget
      const v=b.getAttribute('aria-pressed')!=='true'
      b.setAttribute('aria-pressed',v)
      fn(v)
    }
  }
  toggle('covers',view.covers)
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
     JSON.stringify({format:'BC-150-1',settings},null,2),'application/json')
  $('load').onclick=()=>$('file').click()
  $('file').onchange=async e=>{
    const file=e.target.files[0];e.target.value=''
    if(!file)return
    try{
      if(file.size>8192)throw Error()
      const data=JSON.parse(await file.text()),p=data.settings
      if(data.format!=='BC-150-1'||Object.keys(p).length!==Object.keys(defaults).length)throw Error()
      for(const [k,v] of Object.entries(defaults)){
        const n=p[k],bounds=cfg.limits[k]
        if(typeof n!==typeof v||(bounds&&(!Number.isFinite(n)||n<bounds[0]||n>bounds[1])))throw Error()
      }
      if(!['edge','vertex'].includes(p.mode))throw Error()
      settings=p;renderSettings();reset()
    }catch{alertUser('Invalid BC-150 preset. The previous settings are unchanged.')}
  }
  document.addEventListener('keydown',e=>{
    if(e.ctrlKey||e.metaKey||e.altKey||$('info').open||/INPUT|SELECT|TEXTAREA/.test(e.target.tagName))return
    const id={' ':'play',r:'reset',h:'home',e:'explode','.':'step',arrowleft:'negative',arrowright:'positive'}[e.key.toLowerCase()]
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
      frame=data.frame
      view.frame(frame,resetNow)
      plot.update(frame,data.samples,resetNow)
      if(frame.stop){run(false);alertUser('Another face reached the floor. Reset or switch to floor contact.')}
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
