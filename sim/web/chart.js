const colors=['#bf5218','#068476','#2668c7']
const suffix={inclination:'°',tilt:'°',rpm:' rpm',rate:'°/s',torque:' N·m'}
const $=id=>document.getElementById(id)
export function download(name,content,type) {
  const link=document.createElement('a')
  link.href=URL.createObjectURL(new Blob([content],{type}))
  link.download=name
  link.click()
  setTimeout(()=>URL.revokeObjectURL(link.href),2000)
}

export function monitor() {
  const plot=$('chart')
  const ctx=plot.getContext('2d')
  let signal='inclination', records=[], events=[]
  const holes=Array.from({length:6},(_,j)=>'<circle transform="rotate('+(30+60*j)+')" cx="31" r="9.2"/>').join('')
  $('wheels').innerHTML=Array.from('XYZ',(a,i)=>
    '<div class="rotor '+a.toLowerCase()+'"><span class="axis">'+
    '<svg id="disc'+i+'" aria-hidden="true" viewBox="-52 -52 104 104"><circle r="50" fill="currentColor"/>'+
    '<g fill="white">'+holes+'<circle r="12"/><path d="M40 -5h10v10H40Z"/></g></svg>'+a+'</span>'+
    '<span class="num"><strong id="rpm'+i+'">0</strong> <small>rpm</small></span>'+
    '<span class="num"><span id="tau'+i+'">0</span> <small>mN·m</small></span>'+
    '<div class="bar" title="Signed torque as a share of the motor cap"><i id="bar'+i+'"></i></div></div>').join('')
  function draw(){
    const w=plot.clientWidth,h=plot.clientHeight,dpr=Math.min(window.devicePixelRatio,2)
    if(!w||h<32||!records.length)return
    plot.width=w*dpr;plot.height=h*dpr;ctx.scale(dpr,dpr)
    const samples=records.slice(-801)
    const end=Math.max(8,samples.at(-1).t)
    const angle=signal==='tilt'||signal==='inclination'
    const series=samples.map(r=>angle?[r[signal]]:r[signal])
    const peak=Math.max(signal==='inclination'?60:signal==='tilt'?.01:signal==='torque'?.005:1,...series.flat().map(Math.abs))
    const step=10**Math.floor(Math.log10(peak))
    const max=Math.ceil(peak/step*2)*step/2
    const min=angle?0:-max
    const left=w<500?76:92,right=w-24,top=12,bottom=h-24
    const x=t=>left+(t-end+8)/8*(right-left)
    const y=s=>top+(max-s)/(max-min)*(bottom-top)
    ctx.font='11px Mono,monospace'
    ctx.textAlign='right';ctx.textBaseline='middle';ctx.fillStyle='#52666f'
    ctx.lineWidth=1
    for(const mark of [min,(min+max)/2,max]) {
      ctx.strokeStyle='#dfe7e7'
      ctx.beginPath();ctx.moveTo(left,y(mark));ctx.lineTo(right,y(mark));ctx.stroke()
      ctx.fillText(Number(mark.toPrecision(3))+suffix[signal],left-8,y(mark))
    }
    ctx.textAlign='center'
    for(let i=0;i<=8;i+=w<500?2:1) {
      const t=end-8+i
      ctx.fillText((+t.toFixed(1))+'s',x(t),h-10)
    }
    ctx.save();ctx.beginPath();ctx.rect(left,top-2,right-left,bottom-top+4);ctx.clip()
    ctx.fillStyle='#ce851311'
    for(let i=1;i<samples.length;i++)if(samples[i].assist>0)
      ctx.fillRect(x(samples[i-1].t),top,x(samples[i].t)-x(samples[i-1].t),bottom-top)
    for(const time of events.slice(-100))if(time>=end-8){
      ctx.strokeStyle='#b88947';ctx.setLineDash([3,4])
      ctx.beginPath();ctx.moveTo(x(time),top);ctx.lineTo(x(time),bottom);ctx.stroke()
    }
    ctx.setLineDash([])
    for(let channel=0;channel<series[0].length;channel++){
      ctx.strokeStyle=angle?'#10604c':colors[channel]
      ctx.lineWidth=1.8;ctx.lineJoin='round'
      ctx.beginPath()
      for(let i=0;i<samples.length;i++)ctx.lineTo(x(samples[i].t),y(series[i][channel]))
      ctx.stroke()
      if(angle){
        const gradient=ctx.createLinearGradient(0,top,0,bottom)
        gradient.addColorStop(0,'#318e721f');gradient.addColorStop(1,'#318e7203')
        ctx.lineTo(x(samples.at(-1).t),bottom);ctx.lineTo(x(samples[0].t),bottom)
        ctx.closePath();ctx.fillStyle=gradient;ctx.fill()
      }
      ctx.fillStyle=ctx.strokeStyle;ctx.beginPath()
      ctx.arc(x(samples.at(-1).t),y(series.at(-1)[channel]),2.5,0,2*Math.PI);ctx.fill()
    }
    ctx.restore()
  }
  $('csv').onclick=()=>{
    const header='time_s,tilt_deg,signed_lean_deg,wx_deg_s,wy_deg_s,wz_deg_s,x_rpm,y_rpm,z_rpm,x_Nm,y_Nm,z_Nm,x_rad,y_rad,z_rad,X_m,Y_m,Z_m,qw,qx,qy,qz,saturated,contacts,phase,external_Nm,angle_from_flat_deg,estimated_A,x_J,y_J,z_J,drive_limit_rpm,torque_limit_Nm,missed_edge,x_encoder_rpm,y_encoder_rpm,z_encoder_rpm,power_limit_W,peak_inclination_deg'
    const rows=records.map(r=>[r.t,r.tilt,r.lean,...r.rate,...r.rpm,...r.torque,...r.wheels,...r.position,...r.q,+r.saturation,r.contacts,r.phase,r.assist,r.inclination,r.amps,...r.energy,r.speedLimit,r.torqueLimit,+r.missed,...r.encoder,r.powerLimit,r.peakInclination].join(','))
    download('cube-run.csv',[header,...rows].join('\n'),'text/csv')
  }
  new ResizeObserver(draw).observe(plot)
  return {
    signal(name){signal=name;draw()},
    impulse(t){events.push(t);draw()},
    update(r,samples,reset,p){
      if(reset){records=samples;events=[]}
      else records.push(...samples)
      for(let i=0;i<3;i++){
        $('rpm'+i).textContent=Math.round(r.rpm[i])||0
        $('tau'+i).textContent=(1000*r.torque[i]).toFixed(1)
        $('disc'+i).style.transform='rotate('+(-r.wheels[i])+'rad)'
        const share=r.torqueLimit?r.torque[i]/r.torqueLimit:0
        $('bar'+i).style.transform='scaleX('+share+')'
      }
      $('time').textContent=r.t.toFixed(3)+' s'
      const demo=['demo','motor'].includes(p.mode)
      $('angleValue').textContent=demo?r.inclination.toFixed(2):r.tilt.toFixed(3)
      $('angleLabel').textContent=demo?'Angle from flat':'Balance error'
      $('error').textContent=demo&&['edge','vertex'].includes(r.phase)?r.tilt.toFixed(3)+'° error':''
      $('torqueLimit').textContent=(1000*r.torqueLimit).toFixed(1)+' mN·m'
      $('powerLimit').textContent=r.powerLimit.toFixed(1)+' W'
      $('measured').textContent=r.encoder.map(Math.round).join(' / ')+' rpm'
      $('speedLimit').textContent=Math.round(r.speedLimit).toLocaleString('en-GB')+' rpm'
      $('energy').textContent=r.energy.reduce((a,b)=>a+b).toFixed(3)+' J'
      $('current').textContent=r.amps.toFixed(2)+' / '+p.amps.toFixed(1)+' A'
      $('load').value=p.amps?r.amps/p.amps:0
      draw()
    }
  }
}
