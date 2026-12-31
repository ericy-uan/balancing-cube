// Display scales keep small SI-valued inputs readable. Limits come from the engine.
const fields={
 supply:[
  ['voltage','Pack voltage','V',.1],
  ['amps','Current budget','A',.1],
 ],
 calibration:[
  ['torque','Torque cap','mN·m',1,1000],
  ['rpm','Speed cap','rpm',50],
  ['lag','Motor response','ms',.5,1,60],
  'Mechanical losses · resets run',
  ['drag','Viscous drag','µN·m·s/rad',.1,1e6,50],
  ['extraJ','Internal rotor inertia','g·cm²',1,1e7,1500],
  'Caps can reduce the available drive. The response, drag and internal rotor inertia need measurement. Zero extra inertia uses the CAD stack alone.'
 ],
 feedback:[
  'Stabilisation',
  ['yaw','Yaw damping','N·m·s/rad',.01,1,.5],
  ['integral','Integral bound','rad·s',.005,1,.3],
  ['trim','Attitude trim','°',.05],
  'Wheel feedback briefly leans the cube to shed momentum. Yaw damping acts on the vertex. Changes apply live.'
 ],
 imu:[
  'C58A · Control sampling',
  ['period','Update period','ms',1],
  ['delay','Measurement delay','ms',1],
  ['lowpass','Low-pass cutoff','Hz',1,1,150],
  'Sensor error',
  ['noise','Attitude noise σ','°',.01,1,1],
  ['bias','Attitude bias','°',.01],
  'These settings are estimates. Delay rounds to whole control intervals. Zero cutoff disables filtering. Noise repeats on reset.'
 ],
 plant:[
  'Table · resets run',
  ['floor','Surface friction','μ',.01],
  'Manual placement',
  ['angle','Initial lean','°',.1],
  ['azimuth','Impulse azimuth','°',1],
  'Mass centre adjustment',
  ['dx','X shift','mm',.1],['dy','Y shift','mm',.1],['dz','Z shift','mm',.1],
  'Changes here restart the run. Assist demo starts flat and releases 1° short of each target. Choose Edge or Vertex for manual placement.'
 ]
}
const gains=[
 ['kp','Kp','N·m/rad',.1],
 ['ki','Ki','N·m/(rad·s)',.1],
 ['kd','Kd','N·m·s/rad',.01],
 ['momentum','Wheel','µN·m·s/rad',10,1e6]
]
const $=id=>document.getElementById(id)
export function tabs(id,callback){
  for(const b of $(id).querySelectorAll('button'))b.onclick=()=>{
    select(id,b.dataset.value)
    callback(b.dataset.value)
  }
}
export function select(id,value){
  for(const b of $(id).querySelectorAll('button'))b.setAttribute('aria-pressed',b.dataset.value===value)
}
export function form(cfg,get,change){
  const {motor,pack,cad}=cfg
  $('packSpec').textContent=pack.nominal_V+' V · '+pack.continuous_A+' A continuous'
  $('bare').textContent=cad.component_g.Rotor.toFixed(2)+' g'
  $('stack').textContent=(cad.rotors.X.kg*1000).toFixed(2)+' g'
  $('resolution').textContent=motor.edges+' transitions per turn'
  const rows={continuous:'Continuous',rated:'Rated',efficiency:'Best efficiency',peak:'Peak'}
  for(const b of $('duty').querySelectorAll('button')){
    const key=b.dataset.value
    b.textContent=rows[key]+' · '+motor[key].watts+' W'
  }
  function specRow(values){
    const row=$('specRows').insertRow()
    for(const value of values)row.insertCell().textContent=value
  }
  specRow(['No load',motor.unloaded,0,'—','≤'+motor.no_load_A])
  for(const [key,label] of Object.entries(rows)){
    const point=motor[key]
    specRow([label,point.rpm??'—',Math.round(point.torque*1000),point.watts,point.amps])
  }
  tabs('duty',v=>change('duty',v))
  tabs('pages',v=>{
    for(const page of $('settings').children)page.hidden=page.id!==v
    $('settings').scrollTop=0
  })
  function bind(number,key,scale,step,slider,high,low){
    const [min,max]=cfg.limits[key].map(x=>x*scale)
    const value=()=>Number((get()[key]*scale).toPrecision(9))
    Object.assign(number,{id:key,type:'number',min,max,step:slider?'any':step,value:value()})
    if(slider){
      Object.assign(slider,{min:low??min,max:high??max,step,value:value()})
      const p=get()
      number.disabled=slider.disabled=(key==='floor'&&!p.contact)||(key==='angle'&&['demo','motor'].includes(p.mode))||
        (key==='azimuth'&&p.mode!=='vertex')||(key==='yaw'&&p.mode==='edge')
      slider.oninput=()=>{
        number.value=slider.value
        if(!cfg.reset.includes(key))change(key,+number.value/scale)
      }
      slider.onchange=()=>change(key,+slider.value/scale)
    }
    number.onchange=()=>{
      if(!number.value||!number.reportValidity()){number.value=value();return}
      if(slider)slider.value=number.value
      change(key,+number.value/scale)
      if(!slider)tuning()
    }
    number.onkeydown=e=>{if(e.key==='Enter')number.blur()}
  }
  function tuning(){
    const edited=gains.some(([k])=>[k,'edge_'+k].some(key=>get()[key]!==cfg.defaults[key]))
    $('restore').disabled=!edited
    $('tuneNote').textContent=edited?'Custom gains. The demo switches columns at each release.':
      'Tuned for the simulated cube. The demo uses X on the edge and all three wheels on the vertex.'
  }
  function renderGains(){
    const host=$('gainTable')
    host.innerHTML='<span>Feedback</span><span>Edge</span><span>Vertex</span>'
    for(const [key,name,unit,step,scale=1] of gains){
      const label=document.createElement('div')
      label.innerHTML=name+' <small>'+unit+'</small>'
      host.append(label)
      for(const prefix of ['edge_','']){
        const input=document.createElement('input')
        input.setAttribute('aria-label',(prefix?'Edge ':'Vertex ')+name+' in '+unit)
        bind(input,prefix+key,scale,step)
        host.append(input)
      }
    }
    tuning()
  }
  $('restore').onclick=()=>{
    for(const [key] of gains)for(const k of [key,'edge_'+key])change(k,cfg.defaults[k])
    renderGains()
  }
  function render(host,items){
    host.replaceChildren()
    for(const item of items){
      if(typeof item==='string'){
        const note=item.length>60
        const text=document.createElement(note?'p':'h3')
        text.textContent=item
        if(note)text.className='keynote'
        host.append(text)
        continue
      }
      const [key,name,unit,step,scale=1,high,low]=item
      const row=document.createElement('div')
      row.className='param'
      row.innerHTML='<div class="datum"><label for="'+key+'">'+name+'</label><span>'+unit+'</span><input></div><input type="range" aria-label="'+name+' slider">'
      const [number,slider]=row.querySelectorAll('input')
      bind(number,key,scale,step,slider,high,low)
      host.append(row)
    }
  }
  return ()=>{
    const p=get()
    select('mode',p.mode)
    select('duty',p.duty)
    $('contact').value=p.contact?'free':'pivot'
    $('contact').disabled=['demo','motor'].includes(p.mode)
    $('enabled').checked=p.enabled
    $('sequence').hidden=!['demo','motor'].includes(p.mode)
    $('inertia').textContent=((cad.rotors.X.axial_kgm2+p.extraJ)*1e6).toFixed(2)+' × 10⁻⁶ kg·m²'
    for(const [id,items] of Object.entries(fields))render($(id),items)
    renderGains()
  }
}
