from pathlib import Path

import numpy as np
from PIL import Image

# Local A01 ground decal. The path coordinates are also used by Casa1GroundAuthor.
SOURCE = Path('ProyectoRPGRTS/Assets/06_Environment')
DESTINATION = Path('ProyectoRPGRTS/Assets/LocalOnly/TripoEnvironment/A01/Ground')
PATH = np.array([(0, -2.25), (0.15, -2.85), (1.10, -3.16), (2.35, -3.18), (3.65, -3.09), (5.8, -3.0)])
SIZE = 1024


def smoothstep(lo, hi, data):
    t = np.clip((data-lo)/(hi-lo), 0, 1)
    return t*t*(3-2*t)


def tiled(path, tiles):
    size = (SIZE+tiles-1)//tiles
    tex = np.asarray(Image.open(SOURCE/path).convert('RGB').resize((size,size), Image.Resampling.LANCZOS), dtype=np.float32)/255
    return np.tile(tex,(tiles,tiles,1))[:SIZE,:SIZE]


def noise(rng, scale):
    tile = rng.integers(0, 256, (scale, scale), dtype=np.uint8)
    return np.asarray(Image.fromarray(tile).resize((SIZE,SIZE), Image.Resampling.BICUBIC), dtype=np.float32)/255-.5


def save(path, channels):
    if path.exists():
        raise FileExistsError(f'Back up the current map before regenerating it: {path}')
    Image.fromarray(np.uint8(np.clip(channels,0,1)*255)).save(path, optimize=True)


def main():
    DESTINATION.mkdir(parents=True, exist_ok=True)
    rng = np.random.default_rng(1301)
    z, x = np.meshgrid(np.linspace(5.2,-5.8,SIZE), np.linspace(-5.4,6.6,SIZE), indexing='ij')
    coarse, mid, small, fine = (noise(rng, size) for size in (9,30,95,280))
    distance = np.full((SIZE,SIZE), np.inf)
    for a,b in zip(PATH[:-1],PATH[1:]):
        dx,dz = b-a
        t = np.clip(((x-a[0])*dx+(z-a[1])*dz)/(dx*dx+dz*dz),0,1)
        distance = np.minimum(distance,np.hypot(x-(a[0]+t*dx),z-(a[1]+t*dz)))
    around_house = np.maximum(abs(x)-2.12,abs(z)-2.28)
    wear = 1-smoothstep(.42,.95,distance+mid*.60+small*.16)
    damp = (1-smoothstep(.02,.90,around_house+mid*.40))*.8
    soil = np.maximum(wear, damp)
    grass = tiled('VillageE07/Textures/Grass_Albedo.png',7)*np.array([.90,.94,.77])
    earth = tiled('Medieval/Textures/Earth_Albedo.png',6)*np.array([.78,.75,.66])
    grass *= (1+.24*coarse+.18*mid+.10*small)[:,:,None]
    earth *= (1+.17*coarse+.18*mid+.13*small)[:,:,None]
    colour = grass*(1-soil[:,:,None])+earth*soil[:,:,None]
    radius = np.hypot((x-.45)/5.60, (z+.36)/5.03)+.12*mid+.038*small
    coverage = 1-smoothstep(.78,1.03,radius)
    alpha = (coverage > .49+fine*.83).astype(np.float32)
    save(DESTINATION/'Ground_Base.png',np.dstack((colour, alpha)))
    height = (grass.mean(axis=2)*(1-soil)+earth.mean(axis=2)*soil)*.023+mid*.007+small*.009
    row,col = np.gradient(height)
    normal = np.dstack((-col*58,row*58,np.ones_like(row)))
    normal /= np.linalg.norm(normal,axis=2,keepdims=True)
    save(DESTINATION/'Ground_Normal.png', normal*.5+.5)


if __name__ == '__main__':
    main()

