import * as T from 'three'
import {OrbitControls} from 'three/addons/controls/OrbitControls.js'

export async function createView(host, cad, onRender) {
  const response = await fetch('/assembly.json.gz')
  if (!response.ok) throw Error('CAD mesh could not be loaded')
  const scene = await response.json()
  if (scene.instances.length !== cad.count || scene.unit !== 'mm') throw Error('CAD mesh and mass files disagree')
  const world = new T.Scene()
  const camera = new T.OrthographicCamera(-200,200,200,-200,1,4000)
  camera.up.set(0,0,1)
  const renderer = new T.WebGLRenderer({antialias:true,alpha:true,preserveDrawingBuffer:false})
  let moving=false
  renderer.shadowMap.enabled=true
  renderer.shadowMap.type=T.PCFShadowMap
  renderer.shadowMap.autoUpdate=false
  const canvas=renderer.domElement
  canvas.setAttribute('aria-label','CAD cube in the simulated pose. Drag to orbit and scroll to zoom.')
  host.prepend(canvas)
  const controls=new OrbitControls(camera,canvas)
  controls.enablePan=false
  controls.minZoom=.35
  controls.maxZoom=6
  const cube=new T.Group()
  world.add(cube)
  const lights=[
    [new T.HemisphereLight(0xf7fcff,0xc9dae7,1.78),[0,0,1]],
    [new T.DirectionalLight(0xfff8ed,2.15),[320,-390,740]],
    [new T.DirectionalLight(0xe3f3ff,1.5),[-440,150,350]],
    [new T.DirectionalLight(0xfff5e7,.7),[-100,360,-300]]
  ]
  for (const [light,pos] of lights) {
    world.add(light)
    light.position.set(...pos)
  }
  const key=lights[1][0]
  key.castShadow=true
  key.shadow.mapSize.set(1024,1024)
  Object.assign(key.shadow.camera,{left:-360,right:360,top:360,bottom:-360,far:1800})
  key.shadow.normalBias=.65
  key.shadow.bias=-.0002
  key.shadow.radius=6
  const floor=new T.Mesh(new T.PlaneGeometry(1800,1800),new T.ShadowMaterial({opacity:.22,color:0x23394a}))
  floor.receiveShadow=true
  world.add(floor)
  const grid=new T.GridHelper(2200,88,0x99aeb7,0xb8cad3)
  grid.rotation.x=Math.PI/2
  grid.position.z=-.15
  grid.material.opacity=.33
  grid.material.transparent=true
  world.add(grid)
  const ground=new T.Group()
  const contactInk=new T.MeshBasicMaterial({color:0x18795e,side:T.DoubleSide})
  const points=Array.from({length:4},()=>new T.Mesh(new T.RingGeometry(5,7,48),contactInk))
  ground.add(...points)
  world.add(ground)
  const bearings={},groups={},markers=[],parts=[],geos={},materials={}
  const colors=['#eb6522','#009684','#286bd2']
  for(const [i,a] of Array.from('XYZ').entries()){
    const axis=new T.Vector3().setComponent(i,1)
    const pivot=new T.Vector3(...cad.rotors[a].bearing_m).multiplyScalar(1000)
    const group=new T.Group()
    group.position.copy(pivot)
    bearings[a]=pivot
    groups[a]={axis,group}
    cube.add(group)
    // Indicators sit just over the machined rim, independent of the camera.
    const marker=new T.Group()
    marker.position.copy(axis).multiplyScalar(16.65)
    marker.quaternion.setFromUnitVectors(new T.Vector3(0,0,1),axis)
    const ink=new T.MeshBasicMaterial({color:colors[i],side:T.DoubleSide})
    const white=new T.MeshBasicMaterial({color:0xffffff,side:T.DoubleSide})
    marker.add(new T.Mesh(new T.RingGeometry(42.4,48.9,128),ink))
    for(let j=0;j<12;j++){
      const width=j===0?.4:.038
      const tick=new T.Mesh(new T.RingGeometry(j===0?42.4:46.5,48.9,12,1,j*Math.PI/6-width/2,width),white)
      tick.position.z=.08
      marker.add(tick)
    }
    markers.push(marker)
    group.add(marker)
  }
  for (const [k,d] of Object.entries(scene.definitions)){
    const geo=new T.BufferGeometry()
    geo.setAttribute('position',new T.Float32BufferAttribute(d.xyz,3))
    geo.setIndex(d.index)
    geo.computeVertexNormals()
    geos[k]=geo
    const metal=['Rotor','Hub','Nut','CS8','CS25','CS6','Cap','Shaft','SwitchNut'].includes(k)
    materials[k]=new T.MeshStandardMaterial({
      color:'#'+d.color.slice(0,6),roughness:metal?.36:.64,metalness:metal?.34:.02,
      transparent:k==='Window',opacity:k==='Window'?.105:1,depthWrite:k!=='Window',
      side:k==='Window'?T.DoubleSide:T.FrontSide
    })
    if(k==='Shield')materials[k].color.set('#344956')
    if(k==='Rotor')materials[k].color.set('#d8e5ed')
  }
  for(const p of scene.instances){
    const mesh=new T.Mesh(geos[p.key],materials[p.key])
    mesh.name=p.name
    mesh.applyMatrix4(new T.Matrix4().set(...p.matrix))
    if(p.spin){
      mesh.position.sub(bearings[p.spin])
      groups[p.spin].group.add(mesh)
    }else cube.add(mesh)
    mesh.castShadow=p.key!=='Window'
    mesh.receiveShadow=p.key!=='Window'
    parts.push({mesh,key:p.key,offset:new T.Vector3(...p.spread),at:mesh.position.clone(),spin:p.spin})
  }
  let exploded=false, labels=true, last
  const labelEls=Array.from(host.querySelectorAll('.axisLabel'))
  const center=new T.Vector3()
  const com=new T.Mesh(new T.SphereGeometry(3.6,18,12),new T.MeshBasicMaterial({color:0xdb2d4c,depthTest:false}))
  com.renderOrder=10
  com.visible=false
  world.add(com)
  function draw(){
    if(!last)return
    const q=last.q
    camera.updateMatrixWorld()
    cube.position.fromArray(last.position).multiplyScalar(1000)
    cube.quaternion.set(q[1],q[2],q[3],q[0])
    com.position.fromArray(last.com).multiplyScalar(1000)
    for(const [i,point] of points.entries()){
      point.visible=!!last.feet[i]
      if(point.visible)point.position.set(last.feet[i][0]*1000,last.feet[i][1]*1000,.15)
    }
    for(const [i,a] of Array.from('XYZ').entries()){
      const {axis,group}=groups[a]
      group.quaternion.setFromAxisAngle(axis,last.wheels[i])
      const visible=labels && axis.clone().applyQuaternion(cube.quaternion).dot(camera.position.clone().sub(controls.target))>5
      labelEls[i].hidden=!visible
      if(visible){
        const pt=axis.clone().multiplyScalar(exploded?155:20).add(bearings[a])
        pt.applyQuaternion(cube.quaternion).add(cube.position).project(camera)
        labelEls[i].style.left=((1+pt.x)*50)+'%'
        labelEls[i].style.top=((1-pt.y)*canvas.clientHeight/2)+'px'
      }
    }
    if(!moving||last.assist>0||renderer.info.render.frame%12===0)renderer.shadowMap.needsUpdate=true
    renderer.render(world,camera)
    onRender?.(renderer.info.render.triangles)
  }
  function resize(){
    const w=host.clientWidth
    const h=host.clientHeight-(w<=640?84:0)
    if(!w||!h)return
    const half=(exploded?382:150)*Math.max(1,h/w)
    Object.assign(camera,{left:-half*w/h,right:half*w/h,top:half,bottom:-half})
    camera.updateProjectionMatrix()
    // Cap fill cost during motion on large displays, restore detail when paused.
    const scale=Math.min(devicePixelRatio,Math.sqrt((moving?850000:3200000)/(w*h)))
    if(Math.abs(renderer.getPixelRatio()-scale)>.0001)renderer.setPixelRatio(scale)
    renderer.setSize(w,h)
    draw()
  }
  function home(){
    controls.target.copy(center)
    camera.position.copy(center).add(new T.Vector3(540,740,610))
    camera.zoom=1
    controls.update()
    resize()
  }
  function setExploded(value){
    exploded=value
    for(const p of parts)if(!p.spin)p.mesh.position.copy(p.at).addScaledVector(p.offset,value?1:0)
    for(const [a,t] of Object.entries(groups))t.group.position.copy(bearings[a]).addScaledVector(t.axis,value?135:0)
    floor.visible=grid.visible=ground.visible=!value
    home()
  }
  controls.addEventListener('change',draw)
  new ResizeObserver(resize).observe(host)
  home()
  return {
    frame(s,reset=false){
      last=s
      center.fromArray(s.position).multiplyScalar(1000)
      if(reset)home()
      else {
        // Follow translation without undoing the user's orbit or zoom.
        camera.position.sub(controls.target).add(center)
        controls.target.copy(center)
        draw()
      }
    },
    home, setExploded,
    motion(value){if(moving!==value){moving=value;resize()}},
    parts(drives,covers){
      for(const p of parts){
        const cover=['LogicCover','PowerCover','RearCover','Window','Shield','Carrier'].includes(p.key)
        p.mesh.visible=drives?!!p.spin||p.key==='Motor':covers||!cover
      }
      renderer.shadowMap.needsUpdate=true
      draw()
    },
    labels(value){labels=value;markers.forEach(m=>m.visible=value);draw()},
    mass(value){com.visible=value;draw()}
  }
}
