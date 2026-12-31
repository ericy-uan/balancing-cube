// Display scales keep small SI-valued inputs readable. Limits come from the engine.
const fields={
 gains:[
  'Attitude feedback',
  ['kp','Proportional · Kp','N·m/rad',.1,1,20],
  ['ki','Integral · Ki','N·m/(rad·s)',.01,1,5],
  ['kd','Derivative · Kd','N·m·s/rad',.01,1,3],
  'Stabilisation',
  ['momentum','Wheel speed','µN·m·s/rad',1,1e6,500,-500],
  ['yaw','Yaw damping','N·m·s/rad',.01,1,.5],
  ['integral','Integral bound','rad·s',.005,1,.3],
  ['trim','Attitude trim','°',.05],
  'Wheel speed feedback lets the controller lean briefly to reduce stored momentum. Yaw damping acts in vertex mode. Edge control drives X only.'
 ],
 motor:[
  'Motor response',
  ['torque','Peak torque','N·m',.005,1,.8],
  ['rpm','No-load speed','rpm',50,1,8000],
  ['lag','Time constant','ms',.5,1,60],
  'Mechanical losses · resets run',
  ['drag','Viscous drag','µN·m·s/rad',.1,1e6,50],
  ['extraJ','Reflected inertia','g·cm²',1,1e7,1500],
  'Torque falls linearly with drive speed. Opposing torque is bounded. These scenario inputs need measured BM50 response and loss data.'
 ],
 sensor:[
  'Control sampling',
  ['period','Update period','ms',1],
  ['delay','Measurement delay','ms',1],
  ['lowpass','Low-pass cutoff','Hz',1,1,150],
  'Sensor error',
  ['noise','Attitude noise σ','°',.01,1,1],
  ['bias','Attitude bias','°',.01],
  'Delay rounds to whole control intervals. Set cutoff to zero for unfiltered data. Noise repeats from the same seed on reset. Bias acts along the impulse axis.'
 ],
 plant:[
  'Manual placement · resets run',
  ['angle','Initial lean','°',.1],
  ['azimuth','Impulse azimuth','°',1],
  ['floor','Floor friction','μ',.01],
  ['gravity','Gravity','m/s²',.00001],
  'Mass centre adjustment',
  ['dx','X shift','mm',.1],['dy','Y shift','mm',.1],['dz','Z shift','mm',.1],
  'Changes here restart the run. The centre shift moves the fixed mass distribution while retaining the three rotor masses. Azimuth only affects a vertex.'
 ]
}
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
  let page='gains'
  function render(){
    const host=$('settings')
    host.replaceChildren()
    for(const item of fields[page]){
      if(typeof item==='string'){
        const note=item.length>60
        const text=document.createElement(note?'p':'h3')
        text.textContent=item
        if(note)text.className='keynote'
        host.append(text)
        continue
      }
      const [key,name,unit,step,scale=1,high,low]=item
      const [a,b]=cfg.limits[key].map(x=>x*scale)
      const row=document.createElement('div')
      row.className='param'
      row.innerHTML='<div class="datum"><label for="'+key+'">'+name+'</label><span>'+unit+'</span><input type="number" id="'+key+'"></div><input type="range" aria-label="'+name+' slider">'
      const [number,slider]=row.querySelectorAll('input')
      Object.assign(number,{min:a,max:b,step:'any'})
      Object.assign(slider,{min:low??a,max:high??b,step})
      const value=()=>Number((get()[key]*scale).toPrecision(9))
      const inactive=(key==='floor'&&!get().contact)||(get().mode==='edge'&&['azimuth','yaw'].includes(key))
      number.disabled=slider.disabled=inactive
      number.value=slider.value=value()
      slider.oninput=()=>{
        number.value=slider.value
        if(!cfg.reset.includes(key))change(key,+number.value/scale)
      }
      slider.onchange=()=>change(key,+slider.value/scale)
      number.onchange=()=>{
        if(!number.value||!number.reportValidity()){number.value=value();return}
        slider.value=number.value
        change(key,+number.value/scale)
      }
      number.onkeydown=e=>{if(e.key==='Enter')number.blur()}
      host.append(row)
    }
  }
  tabs('pages',v=>{page=v;render();$('settings').scrollTop=0})
  return ()=>{
    select('mode',get().mode)
    $('contact').value=get().contact?'free':'pivot'
    $('enabled').checked=get().enabled
    render()
  }
}
