from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Combat/TacticalBoard.cs';s=p.read_text(encoding='utf-8-sig');s=s.replace('private Vector2Int origin;','private readonly List<(Vector3 Point,bool Occupied)> unavailable=new();\n        public IEnumerable<(Vector3 Point,bool Occupied)> Unavailable=>unavailable;\n        private Vector2Int origin;');s=s.replace('            steps.Clear();','            unavailable.Clear();\n            steps.Clear();',1)
a=s.index('\n        public bool Path(');end=s.rfind('        }',0,a);s=s[:end]+'''            // Only paint sampled walkable floor: never advertise walls as destinations.
            int radius=Mathf.Min(7,Mathf.CeilToInt(budget)+1);
            for(int z=-radius;z<=radius;z++)for(int x=-radius;x<=radius;x++){
                var cell=origin+new Vector2Int(x,z);if(cell==origin||steps.ContainsKey(cell))continue;
                var nominal=new Vector3(cell.x,start.y,cell.y);
                if(NavMesh.SamplePosition(nominal,out var floor,.22f,filter)&&HorizontalDistance(nominal,floor.position)<.1f&&Mathf.Abs(floor.position.y-start.y)<1.2f)unavailable.Add((floor.position,occupied.Contains(cell)));
            }
''' +s[end:];p.write_text(s,encoding='utf-8')
p=b/'Combat/TurnEncounter.Grid.cs';s=p.read_text(encoding='utf-8-sig').replace('        internal bool GridRoute(', '        internal IEnumerable<(Vector3 Point,bool Occupied)> GridUnavailable=>board.Unavailable;\n\n        internal bool GridRoute(');p.write_text(s,encoding='utf-8')
p=b/'UI/TacticalGridView.cs';s=p.read_text(encoding='utf-8-sig');needle='            for(var i=count;i<outlines.Count;i++)Hide(outlines[i]);';s=s.replace(needle,'''            if(shared!=null&&grid)foreach(var cell in encounter.GridUnavailable){
                if(count>=outlines.Count)outlines.Add(NewLine("Contorno de casilla no disponible"));
                var line=outlines[count++];line.loop=true;line.positionCount=4;
                for(int i=0;i<Corners.Length;i++)positions[i]=cell.Point+Corners[i];line.SetPositions(positions);
                Paint(line,cell.Occupied?new Color(.95f,.29f,.22f,.7f):new Color(.5f,.55f,.6f,.22f),.018f);
            }
''' +needle,1);s=s.replace('Casilla ocupada o fuera de alcance','Casilla ocupada o fuera de alcance').replace('"Clic derecho · casillas de 1 m"','"1 m · dorado: libre / rojo: ocupado / gris: fuera de alcance"');p.write_text(s,encoding='utf-8')
