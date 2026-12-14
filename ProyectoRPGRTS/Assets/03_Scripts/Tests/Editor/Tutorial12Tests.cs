using System.Linq;using NUnit.Framework;using UnityEngine;
namespace Aethernia.Tests.Editor
{
 public sealed class Tutorial12Tests
 {
  [Test]public void OmittingALessonDoesNotCompleteTheStoryOrClaimLearning(){var s=new PrototypeState();int gold=s.Gold,xp=s.Experience;Assert.IsTrue(TutorialLessons.Record(s,"omit","walk"));Assert.IsFalse(TutorialLessons.Done(s,"walk"));Assert.IsTrue(TutorialLessons.Omitted(s,"walk"));Assert.AreEqual(gold,s.Gold);Assert.AreEqual(xp,s.Experience);Assert.IsTrue(s.Facts.All(x=>x.StartsWith(TutorialLessons.Prefix)));Assert.IsFalse(TutorialLessons.Record(s,"omit","walk"));}
  [Test]public void LessonKeysAreUniqueAndCompatibleWithExistingFactValidation(){var all=TutorialLessons.All;Assert.AreEqual(all.Length,all.Select(x=>x.Id).Distinct().Count());Assert.IsTrue(all.All(x=>(TutorialLessons.Prefix+"done:"+x.Id).Length<=128&&!string.IsNullOrEmpty(x.Signal)));Assert.IsTrue(all.Any(x=>x.Context==LessonContext.Rts));Assert.IsTrue(all.Any(x=>x.Context==LessonContext.Combat));}
  [Test]public void ARecordedActionAndOmissionRemainDistinctPersistableFacts(){var s=new PrototypeState();TutorialLessons.Record(s,"omit","attack");Assert.IsFalse(TutorialLessons.Done(s,"attack"));TutorialLessons.Record(s,"done","attack");Assert.IsTrue(TutorialLessons.Done(s,"attack"));Assert.AreEqual(2,s.Facts.Count);}
  [Test]public void D20HasTwentyOutwardFacesAndNoDegenerateTriangles(){var mesh=CombatDiceView.CreateDie(out var centres,out var normals);try{Assert.AreEqual(20,mesh.triangles.Length/3);Assert.AreEqual(20,centres.Length);for(int i=0;i<20;i++){Assert.That(normals[i].sqrMagnitude,Is.EqualTo(1).Within(.0001));Assert.Greater(Vector3.Dot(centres[i],normals[i]),.5f);for(int j=0;j<i;j++)Assert.Less(Vector3.Dot(normals[i],normals[j]),.999f);}}finally{Object.DestroyImmediate(mesh);}}
 }
}
