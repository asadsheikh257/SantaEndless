"""Reuse the reviewed complete preview-envelope checks without repetitive video capture."""
from pathlib import Path
root=Path(__file__).resolve().parent
source=(root/'RegressionHarness.cs').read_text(encoding='utf-8-sig')
headers=source.splitlines()[0]
harness=source[source.index('public static class Harness {'):source.index('public static class ProductionRuns {')]
preview=source[source.index('public static class PreviewValidation {'):source.index('public static class LivePose {')]
preview=preview.replace('using var video=new NativeGameRecorder(label);','')
preview=preview.replace('R2_Final_Preview_Validation.json','PREVIEW_REGRESSION.json')
preview=preview.replace('if(key<5&&t>=length*key/4)','if(key<0)')
preview=preview.replace('images.Add(new{relative=Time.time-start,path=Harness.Shot(label+"_end")});','if(label=="TitleInfintyRunner_720_hero_final"||label=="GameSceneinfintyRunner_720_pause_final"||label=="GamePlayCurvedVariant2_1080_best_score_final")images.Add(new{relative=Time.time-start,path=Harness.Shot(label+"_end")});')
preview=preview.replace('bool complete=minX>=0&&minY>=0&&maxX<=1&&maxY<=1;','bool complete=minX>=0&&minY>=0&&maxX<=1&&maxY<=1;bool previewRendering=camera.enabled;')
preview=preview.replace('passed=complete&&band&&reserved&&correctState&&normalizedRange','previewRendering,passed=previewRendering&&complete&&band&&reserved&&correctState&&normalizedRange')
preview=preview.replace('await Harness.EnterGameRoute(scene);','await Harness.LoadGame(scene);')
batch='''
public static class PreviewRegressionBatch {
 public static async Task<object> Games(int start=0){var scenes=new[]{"GameSceneinfintyRunner","GameSceneNoEnemy","GamePlayCurvedVariant1","GamePlayCurvedVariant2","GamePlayCurvedVariant3"};for(int i=start;i<Math.Min(start+2,scenes.Length);i++)foreach(var size in new[]{new[]{720,1280},new[]{1080,2400}})await PreviewValidation.GamePanels(scenes[i],size[0],size[1]);return new{start,completed=Math.Min(2,scenes.Length-start)};}
}
'''
(root/'PreviewRegression.generated.cs').write_text(headers+'\n'+harness+preview+batch,encoding='utf-8')
