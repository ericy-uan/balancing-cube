"""Loopback-only simulator. Physics advances on request, in fixed 0.5 ms increments."""
import argparse
from http.server import BaseHTTPRequestHandler,ThreadingHTTPServer
import json
from threading import Lock
import webbrowser
from controller import Run
from plant import DEFAULTS, RESET, LIMITS, CAD, MOTOR, PACK, HERE, mj, validated

WEB=HERE/'web'
TYPES={'.html':'text/html; charset=utf-8','.css':'text/css','.js':'text/javascript',
       '.gz':'application/json','.woff2':'font/woff2','.svg':'image/svg+xml'}
ASSETS={'/'+f.name:f for f in WEB.iterdir() if f.is_file() and f.suffix in TYPES}
lock=Lock()

def command(server,body):
    if not isinstance(body,dict) or not body.keys()<={'reset','settings','steps','impulse'}:
        raise ValueError('Invalid control request')
    settings=validated(body.get('settings',{}))
    steps=body.get('steps',0)
    impulse=body.get('impulse',0.)
    reset=body.get('reset',False)
    if type(steps) is not int or not 0<=steps<=400 or type(reset) is not bool:
        raise ValueError('Invalid step or reset request')
    if type(impulse) not in (float,int) or not -.1<=impulse<=.1:
        raise ValueError('Impulse must be within ±0.1 N m s')
    if reset:server.run=Run(settings)
    r=server.run
    if not reset and settings:r.configure(settings)
    if impulse and r.motor_only:raise ValueError('Motor-only experiments do not allow external impulses')
    if impulse and not r.stop:r.push(r.axis*impulse)
    # Uniform 10 ms data samples survive slow rendering. Always include the newest state.
    samples=[r.state()] if reset else []
    while steps and not r.stop:
        n=min(steps,20-r.tick%20)
        r.step(n)
        if r.tick%20==0:samples.append(r.state())
        steps-=n
    return dict(frame=r.state(),samples=samples)

class Handler(BaseHTTPRequestHandler):
    def log_message(self,*args):pass
    def send(self,status,data,kind='application/json',compressed=False):
        raw=data if isinstance(data,bytes) else json.dumps(data,allow_nan=False).encode('utf8')
        self.send_response(status)
        self.send_header('Content-Type',kind)
        self.send_header('Content-Length',str(len(raw)))
        if compressed:self.send_header('Content-Encoding','gzip')
        self.send_header('Cache-Control','no-store')
        self.send_header('X-Content-Type-Options','nosniff')
        self.send_header('Content-Security-Policy',"default-src 'self'; style-src 'self' 'unsafe-inline'; object-src 'none'; frame-ancestors 'none'; base-uri 'none'")
        self.end_headers()
        self.wfile.write(raw)

    def do_GET(self):
        if self.headers.get('Host')!=self.server.host:return self.send(403,{})
        if self.path=='/config':
            return self.send(200,dict(defaults=DEFAULTS,limits=LIMITS,reset=sorted(RESET),
                                    cad=CAD,motor=MOTOR,pack=PACK,engine=mj.__version__,dt=self.server.run.dt))
        file=ASSETS.get('/index.html' if self.path=='/' else self.path)
        if not file:return self.send(404,{})
        self.send(200,file.read_bytes(),TYPES[file.suffix],file.suffix=='.gz')

    def do_POST(self):
        if (self.path!='/run' or self.headers.get('Host')!=self.server.host
            or self.headers.get('Origin')!='http://'+self.server.host
            or self.headers.get_content_type()!='application/json'):return self.send(403,{})
        try:
            n=int(self.headers.get('Content-Length','0'))
            if not 0<n<8192:raise ValueError('Request size invalid')
            data=json.loads(self.rfile.read(n))
            with lock:result=command(self.server,data)
            self.send(200,result)
        except (ValueError,ArithmeticError,TypeError,RecursionError) as e:
            self.send(400,dict(error=str(e)[:150]))

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--port',type=int,default=0)
    parser.add_argument('--no-browser',action='store_true')
    args=parser.parse_args()
    with ThreadingHTTPServer(('127.0.0.1',args.port),Handler) as server:
        server.host='127.0.0.1:'+str(server.server_port)
        server.run=Run()
        url='http://'+server.host+'/'
        print('Balancing cube lab at',url,'  |  Ctrl+C to close',flush=True)
        if not args.no_browser:webbrowser.open(url)
        try:server.serve_forever()
        except KeyboardInterrupt:pass
