from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
p=r/'Tools/Refinement112/Invoke-WindowsQA.ps1';t=p.read_text(encoding='utf-8-sig');t=t.replace("[string]$Executable)","[string]$Executable,[string]$BuildReceipt='windows-build.json',[string]$ReceiptPrefix='')")
t=t.replace("'Logs/Refinement112/windows-build.json'","('Logs/Refinement112/'+$BuildReceipt)");t=t.replace("$key=if($Executable){'portable-'+$Mode.ToLower()}else{$Mode.ToLower()}","$key=$ReceiptPrefix+$(if($Executable){'portable-'+$Mode.ToLower()}else{$Mode.ToLower()})")
p.write_text(t,encoding='utf-8')
t=(r/'Tools/Refinement112/BuildWindows.cs').read_text(encoding='utf-8-sig').replace('R112BuildWindows','R112BuildWindowsR2').replace('AetherniaAlpha043Windows','AetherniaAlpha043R2Windows').replace('windows-build.json','windows-build-r2.json').replace('build-messages.txt','build-messages-r2.txt').replace('V11.2 — clue','V11.2 R2 — legacy compatibility, clue')
t=t.replace('var scenes=new[]','if((bool?)JObject.Parse(File.ReadAllText("Logs/Refinement112/legacy-prepare-result.json"))["success"]!=true)throw new Exception("Legacy dispatch gate required");var scenes=new[]')
(r/'Tools/Refinement112/BuildWindowsR2.cs').write_text(t,encoding='utf-8')
print('R2 output and receipts isolated; R1 artifacts preserved.')
