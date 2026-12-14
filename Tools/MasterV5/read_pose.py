from pathlib import Path
p=Path('Tools/MasterV5/InspectMagePose.cs');s=p.read_text(encoding='utf-8').replace('return new{rest','return Newtonsoft.Json.JsonConvert.SerializeObject(new{rest').replace('avatar=a.avatar.name};','avatar=a.avatar.name});');p.write_text(s,encoding='utf-8')
