from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r.resolve()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Chapter01/Chapter01Flow.cs'
s=p.read_text(encoding='utf-8-sig')
a='            var levels = State.HeroLevel - oldLevel;\n            noticeStarted = Time.unscaledTime;'
b='''            var levels = State.HeroLevel - oldLevel;
            // Kingdom milestone already presents this level event; retain its existing banner and sound.
            if(levels>0&&flow.GetComponent<KingdomManagementWorld>()!=null)
            {noticeStarted=-100;if(notice!=null)notice.gameObject.SetActive(false);return;}
            noticeStarted = Time.unscaledTime;'''
assert a in s;s=s.replace(a,b,1);p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Tests/Editor/Chapter01Tests.cs';s=p.read_text(encoding='utf-8-sig')
a='            yield return Until(() => chapter.NoticeVisible, 2, "visible level notice");'
b='''            var milestones=flow.GetComponent<KingdomManagementWorld>();
            yield return Until(() => milestones!=null?milestones.NoticeVisible:chapter.NoticeVisible, 2, "visible level notice");
            if(milestones!=null)Assert.IsFalse(chapter.NoticeVisible,"only the existing kingdom banner presents a level-up");'''
assert a in s;s=s.replace(a,b,1);p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/EnemyCombatVisual.cs';s=p.read_text(encoding='utf-8-sig')
a='                animator.SetInteger("Locomotion",moving||navigating?1:0);if(profile.UseGaitRate)animator.SetFloat("GaitRate",1);'
b='''                // The shared controller blends with Speed; the integer alone leaves the skeleton in Idle.
                var speed=moving?pathLength/.35f:navigating?unit.PresentationVelocity.magnitude:0;
                var gait=speed>.05f&&profile.HasClip(CharacterMotion.Walk)?1:0;
                if(gait>0&&speed>=profile.RunSpeed&&profile.HasClip(CharacterMotion.Run))gait=2;
                animator.SetFloat("Speed",speed);animator.SetInteger("Locomotion",gait);
                if(profile.UseGaitRate)animator.SetFloat("GaitRate",gait==0?1:Mathf.Clamp(speed/(gait==2?profile.RunReferenceSpeed:profile.WalkReferenceSpeed),.25f,1.5f));'''
assert a in s;s=s.replace(a,b,1);p.write_text(s,encoding='utf-8')
print('Chapter duplicate level banner suppressed when kingdom presenter exists; enemy actual movement speed drives existing Walk/Run blend.')
