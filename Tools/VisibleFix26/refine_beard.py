from pathlib import Path
p=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME\Tools\VisibleFix26\derive_characters.py')
s=p.read_text()
a=s.index('  # Layered strands');b=s.index(" if cls=='guard':",a)
s=s[:a]+'''  # Rounded jaw-following tufts, tapered in depth and width instead of a flat panel.
  verts=[];faces=[]
  for strand in range(13):
   ratio=(strand-6)/6; x=ratio*.083
   top=head+Vector((x,-.132+.04*abs(ratio),-.018+.04*abs(ratio)**1.5))
   length=.06+.135*(1-abs(ratio)**1.2); n=len(verts)
   for ring in range(5):
    t=ring/4; radius=(.011+.005*math.sin(t*math.pi))*(1-t*.88)
    center=top+Vector((-x*.16*t,-.018*math.sin(t*math.pi),-length*t))
    for side in range(8):
     theta=side*math.tau/8
     verts.append(center+Vector((math.cos(theta)*radius,math.sin(theta)*radius*.70,0)))
   for ring in range(4):
    for side in range(8):
     i=n+ring*8+side; j=n+ring*8+(side+1)%8
     faces.append((i,j,j+8,i+8))
  part('Dwarf_layered_beard',verts,faces,'Head',hair)
''' +s[b:]
p.write_text(s,encoding='utf-8')
