from pathlib import Path
p=Path('Tools/PolishV5/FixMageCape.cs');s=p.read_text()
needle='var rows=new List<object>();'
s=s.replace(needle,'lower.Clear();head.Clear();for(int i=0;i<pos.Length;i++)if(Region(pos[i]))(pos[i].y>1.58f?head:lower).Add(UV(uv[i]));'+needle)
p.write_text(s)
