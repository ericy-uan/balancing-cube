const colors=['#bf5218','#068476','#2668c7']
const suffix={tilt:'°',rpm:' rpm',rate:'°/s',torque:' N·m'}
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
  let signal='tilt', records=[], events=[]
  $('wheels').innerHTML=Array.from('XYZ',(a,i)=>
    '<div class="rotor '+a.toLowerCase()+'"><span class="axis">'+a+' axis</span>'+
    '<span class="num"><strong id="rpm'+i+'">0</strong> <small>rpm</small></span>'+
    '<span class="num"><span id="tau'+i+'">0</span> <small>mN·m</small></span></div>').join('')
  function draw(){
    const w=plot.clientWidth,h=plot.clientHeight,dpr=Math.min(window.devicePixelRatio,2)
    if(!w||h<32||!records.length)return
    plot.width=w*dpr;plot.height=h*dpr;ctx.scale(dpr,dpr)
    const samples=records.slice(-801)
    const end=Math.max(8,samples.at(-1).t)
    const series=samples.map(r=>signal==='tilt'?[r.tilt]:r[signal])
    const peak=Math.max(signal==='tilt'?.01:signal==='torque'?.005:1,...series.flat().map(Math.abs))
    const step=10**Math.floor(Math.log10(peak))
    const max=Math.ceil(peak/step*2)*step/2
    const min=signal==='tilt'?0:-max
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
    for(const time of events.slice(-100))if(time>=end-8){
      ctx.strokeStyle='#b88947';ctx.setLineDash([3,4])
      ctx.beginPath();ctx.moveTo(x(time),top);ctx.lineTo(x(time),bottom);ctx.stroke()
    }
    ctx.setLineDash([])
    for(let channel=0;channel<series[0].length;channel++){
      ctx.strokeStyle=signal==='tilt'?'#10604c':colors[channel]
      ctx.lineWidth=1.8;ctx.lineJoin='round'
      ctx.beginPath()
      for(let i=0;i<samples.length;i++)ctx.lineTo(x(samples[i].t),y(series[i][channel]))
      ctx.stroke()
      if(signal==='tilt'){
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
    const header='time_s,tilt_deg,signed_lean_deg,wx_deg_s,wy_deg_s,wz_deg_s,x_rpm,y_rpm,z_rpm,x_Nm,y_Nm,z_Nm,x_rad,y_rad,z_rad,X_m,Y_m,Z_m,qw,qx,qy,qz,saturated,contacts'
    const rows=records.map(r=>[r.t,r.tilt,r.lean,...r.rate,...r.rpm,...r.torque,...r.wheels,...r.position,...r.q,+r.saturation,r.contacts].join(','))
    download('cube-run.csv',[header,...rows].join('\n'),'text/csv')
  }
  new ResizeObserver(draw).observe(plot)
  return {
    signal(name){signal=name;draw()},
    impulse(t){events.push(t);draw()},
    update(r,samples,reset){
      if(reset){records=[r];events=[]}
      else records.push(...samples)
      for(let i=0;i<3;i++){
        $('rpm'+i).textContent=Math.round(r.rpm[i]).toLocaleString('en-GB')
        $('tau'+i).textContent=(1000*r.torque[i]).toFixed(1)
      }
      $('time').textContent=r.t.toFixed(3)+' s'
      $('tilt').textContent=r.tilt.toFixed(3)
      draw()
    }
  }
}
