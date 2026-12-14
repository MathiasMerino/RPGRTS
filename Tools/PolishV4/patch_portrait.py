from pathlib import Path
r=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=r/'Presentation/CharacterVisualCatalog.cs';s=p.read_text(encoding='utf8');needle='public RacialEntry[] RacialVariants=Array.Empty<RacialEntry>();';s=s.replace('public GameObject Prefab; }\n        public RacialEntry[]','public GameObject Prefab; public Texture2D PortraitArt; }\n        public RacialEntry[]');assert 'public Texture2D PortraitArt' in s;s=s.replace(needle,needle+'''
        public Texture2D FindPortraitArt(string id,string race,out Rect uv)
        {
            foreach(var entry in RacialVariants)if(entry.ClassId==id&&entry.RaceId==race&&entry.PortraitArt!=null)
            {uv=new Rect(0,0,1,1);return entry.PortraitArt;}
            var shared=FindEntry(id);uv=shared?.ReferenceUv??new Rect(0,0,1,1);return shared?.ReferenceArt;
        }''');p.write_text(s,encoding='utf8')
p=r/'UI/MedievalHudView.cs';s=p.read_text(encoding='utf8');needle='''var art=Catalog.FindEntry(p.Id);
            if(art!=null&&art.ReferenceArt!=null)
            { Portrait.texture=art.ReferenceArt;Portrait.uvRect=art.ReferenceUv;PortraitAspect.aspectRatio=art.ReferenceArt.width*art.ReferenceUv.width/(art.ReferenceArt.height*art.ReferenceUv.height); }''';assert needle in s;s=s.replace(needle,'''var art=Catalog.FindPortraitArt(p.Id,s.RaceId,out var portraitUv);
            if(art!=null)
            { Portrait.texture=art;Portrait.uvRect=portraitUv;PortraitAspect.aspectRatio=art.width*portraitUv.width/(art.height*portraitUv.height); }''');p.write_text(s,encoding='utf8')
print('Optional racial portrait uses existing catalogue/HUD; class portraits retained as fallback.')
