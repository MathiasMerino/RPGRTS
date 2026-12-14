"""Original modular geometry, metres. Staging only; never edits Assets or source models."""
from pathlib import Path
import math,json,hashlib,sys
ROOT=Path(__file__).resolve().parents[2]
assert ROOT==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME")
OUT=Path(__file__).parent/"Staging"/"Models"
class Mesh:
    def __init__(self,name):self.name=name;self.v=[];self.t=[];self.uv=[];self.groups=[]
    def point(self,p,uv):self.v.append(p);self.uv.append(uv);return len(self.v)
    def face(self,a,b,c,mat):self.t.append((a,b,c));self.groups.append(mat)
    def stone(self,c,size,mat="stone",phase=0):
        # Eight-sided masonry: bevels, tapered top and uneven silhouette.
        x,y,z=c;sx,sy,sz=size
        ring=[(-.38,-.5),(.38,-.5),(.5,-.38),(.5,.38),(.38,.5),(-.38,.5),(-.5,.38),(-.5,-.38)]
        ids=[]
        for k in range(2):
            for i,(a,b) in enumerate(ring):
                jitter=1+.035*math.sin(i*2.71+phase)
                ids.append(self.point((x+a*sx*jitter,y+k*sy+.012*math.sin(i+phase)*k,z+b*sz*jitter),(a*sx,b*sz)))
        for i in range(8):
            j=(i+1)%8
            self.face(ids[i],ids[8+j],ids[j],mat);self.face(ids[i],ids[8+i],ids[8+j],mat)
        for i in range(1,7):
            self.face(ids[0],ids[i],ids[i+1],mat);self.face(ids[8],ids[8+i+1],ids[8+i],mat)
    def beam(self,a,b,r,mat="wood",sides=8):
        d=[b[i]-a[i] for i in range(3)];length=math.sqrt(sum(x*x for x in d));d=[x/length for x in d]
        q=(0,1,0) if abs(d[1])<.9 else (1,0,0)
        u=(d[1]*q[2]-d[2]*q[1],d[2]*q[0]-d[0]*q[2],d[0]*q[1]-d[1]*q[0])
        n=math.sqrt(sum(x*x for x in u));u=tuple(x/n for x in u)
        v=(d[1]*u[2]-d[2]*u[1],d[2]*u[0]-d[0]*u[2],d[0]*u[1]-d[1]*u[0])
        ids=[]
        for k,p in enumerate((a,b)):
            for j in range(sides):
                angle=j*2*math.pi/sides
                ids.append(self.point(tuple(p[i]+r*(u[i]*math.cos(angle)+v[i]*math.sin(angle)) for i in range(3)),(j/sides,k*length)))
        for j in range(sides):
            n=(j+1)%sides
            self.face(ids[j],ids[n],ids[sides+n],mat);self.face(ids[j],ids[sides+n],ids[sides+j],mat)
        for j in range(1,sides-1):
            self.face(ids[0],ids[j+1],ids[j],mat);self.face(ids[sides],ids[sides+j],ids[sides+j+1],mat)
    def save(self):
        lines=["# Aethernia original geometry; 1 unit = 1 metre","mtllib Slice10.mtl","o "+self.name]
        lines += ["v %.6f %.6f %.6f"%p for p in self.v]
        lines += ["vt %.6f %.6f"%uv for uv in self.uv]
        last=None
        for (a,b,c),mat in zip(self.t,self.groups):
            if mat!=last:lines.append("usemtl "+mat);last=mat
            lines.append(f"f {a}/{a} {b}/{b} {c}/{c}")
        data=("\n".join(lines)+"\n").encode()
        target=OUT/(self.name+".obj")
        if target.exists() and target.read_bytes()!=data and "--replace-staged" not in sys.argv:raise RuntimeError("Staged model already differs; back up explicitly before replacing "+str(target))
        target.write_bytes(data)
        lo=[min(p[i] for p in self.v) for i in range(3)];hi=[max(p[i] for p in self.v) for i in range(3)]
        assert all(math.isfinite(c) for p in self.v for c in p)
        assert all(1<=i<=len(self.v) for t in self.t for i in t)
        # Reject degenerate faces before Unity import.
        for t in self.t:
            a,b,c=[self.v[i-1] for i in t]
            u=[b[i]-a[i] for i in range(3)];v=[c[i]-a[i] for i in range(3)]
            cross=(u[1]*v[2]-u[2]*v[1],u[2]*v[0]-u[0]*v[2],u[0]*v[1]-u[1]*v[0])
            assert sum(x*x for x in cross)>1e-15,(self.name,t)
        return dict(file=target.name,vertices=len(self.v),triangles=len(self.t),size_m=[round(hi[i]-lo[i],3) for i in range(3)],materials=sorted(set(self.groups)),sha256=hashlib.sha256(data).hexdigest())

def modules():
    wall=Mesh("RetainingWall_2m")
    for row in range(3):
        for j in range(5):
            x=-.8+j*.4+(.08 if row%2 else 0)
            wall.stone((x,row*.27,0),(.39,.265,.42),phase=row*5+j)
    for j in range(4):wall.stone((-.75+j*.5,.81,0),(.49,.13,.50),phase=40+j)
    yield wall
    bridge=Mesh("TimberFootbridge_3m")
    for j in range(19):
        z=-1.5+j/6
        y=.11*(1-(z/1.5)**2)
        bridge.stone((0,y,z),(1.4,.07,.151),"wood",j*.4)
    for x in [-.64,.64]:
        for z in [-1.45,0,1.45]:
            y=.11*(1-(z/1.5)**2)
            bridge.beam((x,y,z),(x,y+.76,z),.045)
        bridge.beam((x,.67,-1.45),(x,.83,0),.035)
        bridge.beam((x,.83,0),(x,.67,1.45),.035)
    yield bridge
    edge=Mesh("PathBorder_1m")
    for j in range(4):edge.stone((-.375+j*.25,0,.01*math.sin(j)),(.24,.12,.21),phase=j)
    yield edge
    crop=Mesh("LeafCrop_45cm")
    for leaf in range(9):
        angle=leaf*math.pi*2/9
        base=len(crop.v)+1
        for j in range(6):
            t=j/5;width=.10*math.sin(math.pi*t)+.008
            radial=.20*t
            y=.02+.29*math.sin(t*1.4)-.09*t*t
            for k in range(3):
                side=(k-1)*width
                crop.point((math.cos(angle)*radial-math.sin(angle)*side,y+.03*(1-abs(k-1))*math.sin(t*math.pi),math.sin(angle)*radial+math.cos(angle)*side),(k/2,t))
        for j in range(5):
            for k in range(2):
                a=base+j*3+k;b=a+1;c=a+3;d=c+1
                mat="crop_light" if leaf%3 else "crop"
                for t in [(a,c,b),(b,c,d),(b,c,a),(d,c,b)]:crop.face(*t,mat)
    yield crop
    bed=Mesh("RaisedCropBed_4x3m")
    nx,nz=32,24
    for z in range(nz+1):
        for x in range(nx+1):
            xx=x/nx*4-2;zz=z/nz*3-1.5
            fade=max(0,min(1,(2-abs(xx))*4,(1.5-abs(zz))*4))
            yy=fade*(.07+.07*(.5+.5*math.cos(zz*math.pi*4)))
            bed.point((xx,yy,zz),(xx,zz))
    for z in range(nz):
        for x in range(nx):
            a=z*(nx+1)+x+1;b=a+1;c=a+nx+1;d=c+1
            bed.face(a,c,b,"soil");bed.face(b,c,d,"soil")
    yield bed

def main():
    OUT.mkdir(parents=True,exist_ok=True)
    mtl=""
    for name,rgb in dict(stone=(.48,.46,.38),wood=(.36,.22,.105),soil=(.25,.17,.095),crop=(.19,.39,.075),crop_light=(.35,.53,.13)).items():
        mtl+=f"newmtl {name}\nKd {rgb[0]} {rgb[1]} {rgb[2]}\nKs 0.02 0.02 0.02\nNs 8\n\n"
    (OUT/"Slice10.mtl").write_text(mtl,encoding="utf-8")
    results=[m.save() for m in modules()]
    (OUT.parent/"geometry-audit.json").write_text(json.dumps({"units":"metres","tool":"Python standard library; not Blender or Tripo","imported_in_unity":False,"geometry":results},indent=2),encoding="utf-8")
    print(json.dumps({"status":"PASS_GEOMETRY_STATIC","models":len(results),"triangles":sum(m["triangles"] for m in results),"output":str(OUT),"unity_import":"NOT_RUN"}))
if __name__=="__main__":main()
