from pathlib import Path
import math
import numpy as np
from PIL import Image, ImageDraw

ROOT = Path('ProyectoRPGRTS/Assets')
OUT = ROOT/'23_Production2/Environment/WorldRebuild/Textures'
OUT.mkdir(parents=True, exist_ok=True)
SIZE = 2048
ROUTES = [([(-55,-5),(-47,-.5),(-37,1),(-28,1.5),(-19,2.5),(-12,1.2),(-7,-1),(-3,-1),(2,-3),(9,-4),(16,-3),(26,-4)],1.8),([(-18,-20),(-16,-16),(-21,-11),(-23,-5),(-20,0),(-18,2)],1.05),([(-23,-19),(-17,-12),(-15,-10),(-11,-10),(-7,-7),(-7,-1)],1.15),([(-3,-1),(-1,4),(1,8),(-1,12),(0,23)],1.25),([(-9,15),(-10,8),(-12,2),(-8,-6),(-8,-14),(-9,-24)],1.15),([(1,-1),(3,-6),(7,-10),(10,-14),(8,-24)],1.25),([(-44,-9),(-46,-3),(-47,1),(-46,10)],1.65)]


def tile(rel, count_x, count_y):
    src=Image.open(ROOT/'06_Environment'/rel).convert('RGB').resize((math.ceil(SIZE/count_x),math.ceil(SIZE/count_y)),Image.Resampling.LANCZOS)
    return np.tile(np.asarray(src,dtype=np.float32)/255,(count_y,count_x,1))[:SIZE,:SIZE]


def noise(rng, sx, sy):
    return np.asarray(Image.fromarray(rng.integers(0,256,(sy,sx),dtype=np.uint8)).resize((SIZE,SIZE),Image.Resampling.BICUBIC),dtype=np.float32)/255-.5


def smooth(a,b,x):
    t=np.clip((x-a)/(b-a),0,1)
    return t*t*(3-2*t)


def save(name,data):
    f=OUT/name
    if f.exists(): raise FileExistsError(f)
    Image.fromarray(np.uint8(np.clip(data,0,1)*255)).save(f)


def ground():
    rng=np.random.default_rng(13463)
    z,x=np.meshgrid(np.linspace(30,-30,SIZE,dtype=np.float32),np.linspace(-62,30,SIZE,dtype=np.float32),indexing='ij')
    low, mid, high = [noise(rng,n,round(n*.65)) for n in (21,92,500)]
    distance=np.full_like(x,1e3)
    for points,width in ROUTES:
        for a,b in zip(points,points[1:]):
            dx,dz=b[0]-a[0],b[1]-a[1]
            t=np.clip(((x-a[0])*dx+(z-a[1])*dz)/(dx*dx+dz*dz),0,1)
            distance=np.minimum(distance,np.hypot(x-a[0]-t*dx,z-a[1]-t*dz)-width)
    for cx,cz,sx,sz in [(-3,-1,5.5,4.1),(-15,-7,3.2,3.3),(2,-8,3.3,2.4),(-45,-6,5.5,3.7),(-16,-16,2.8,2.1)]:
        distance=np.minimum(distance,(np.hypot((x-cx)/sx,(z-cz)/sz)-1)*min(sx,sz))
    soil=np.maximum(1-smooth(-.40,.78,distance+.63*mid+.21*high),smooth(.15,.46,low+.23*mid)*.43)
    g=tile('VillageE07/Textures/Grass_Albedo.png',51,32)*np.array([.91,1.02,.77],dtype=np.float32)
    e=tile('Medieval/Textures/Earth_Albedo.png',48,31)*np.array([1.23,1.09,.93],dtype=np.float32)
    g*= (1+low*.39+mid*.29+high*.12)[:,:,None]
    e*= (1+low*.32+mid*.29+high*.12)[:,:,None]
    color=g*(1-soil[:,:,None])+e*soil[:,:,None]
    save('Valley_Base.png',color)
    h=(g.mean(2)*(1-soil)+e.mean(2)*soil)*.04+mid*.022+high*.012
    row,col=np.gradient(h)
    normal=np.dstack((-col*48,row*48,np.ones_like(row)))
    normal/=np.linalg.norm(normal,axis=2,keepdims=True)
    save('Valley_Normal.png',normal*.5+.5)


def leaves():
    import random
    rng=random.Random(428)
    img=Image.new('RGBA',(512,512),(48,64,17,0)); d=ImageDraw.Draw(img)
    for _ in range(112):
        angle=rng.random()*math.tau
        r=math.sqrt(rng.random())
        x=255+math.cos(angle)*r*222
        y=248+math.sin(angle)*r*213
        length=rng.uniform(13,52); width=length*rng.uniform(.28,.54)
        angle+=rng.uniform(-1.4,1.4)
        ax,ay=math.cos(angle),math.sin(angle)
        def p(u,v):return (x+ax*u-ay*v,y+ay*u+ax*v)
        shade=rng.uniform(.73,1.20)
        c=tuple(round(s*shade) for s in rng.choice([(122,140,45),(157,155,47),(87,110,31),(98,127,42),(167,140,42)]))
        poly=[p(-length,0),p(-length*.64,-width*.68),p(-length*.17,-width),p(length*.36,-width*.7),p(length*.81,0),p(length*.34,width*.61),p(-length*.18,width),p(-length*.68,width*.61)]
        d.polygon(poly,fill=(*c,255))
        d.polygon([p(-length,0),p(length*.81,0),*poly[5:]],fill=tuple(round(k*.79) for k in c)+(255,))
        d.line((p(-length*.84,0),p(length*.73,0)),fill=tuple(min(255,round(k*1.17)) for k in c)+(255,),width=2)
    f=OUT/'Oak_Leaves.png'
    if f.exists(): raise FileExistsError(f)
    img.save(f)

if __name__=='__main__':
    ground()
    leaves()
