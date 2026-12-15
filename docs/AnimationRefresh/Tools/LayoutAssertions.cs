public static class LayoutAssertions
{
 static UnityEngine.Rect Bounds(UnityEngine.RectTransform rect){var p=new UnityEngine.Vector3[4];rect.GetWorldCorners(p);return UnityEngine.Rect.MinMaxRect(p.Min(v=>v.x),p.Min(v=>v.y),p.Max(v=>v.x),p.Max(v=>v.y));}
 static bool Inside(UnityEngine.Rect outer,UnityEngine.Rect inner,float pad=1)=>inner.xMin>=outer.xMin-pad&&inner.xMax<=outer.xMax+pad&&inner.yMin>=outer.yMin-pad&&inner.yMax<=outer.yMax+pad;
 static bool ScrollClipped(UnityEngine.Component c){foreach(var scroll in c.GetComponentsInParent<UnityEngine.UI.ScrollRect>(true))if(scroll.viewport&&!Inside(Bounds(scroll.viewport),Bounds((UnityEngine.RectTransform)c.transform),1))return true;return false;}
 static bool Hit(UnityEngine.UI.Selectable s){var r=(UnityEngine.RectTransform)s.transform;var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();foreach(float x in new[]{.2f,.5f,.8f})foreach(float y in new[]{.2f,.5f,.8f}){var p=UnityEngine.RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(new UnityEngine.Vector3(r.rect.xMin+r.rect.width*x,r.rect.yMin+r.rect.height*y)));hits.Clear();UnityEngine.EventSystems.EventSystem.current.RaycastAll(new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){position=p},hits);if(hits.Count>0&&(hits[0].gameObject==s.gameObject||hits[0].gameObject.transform.IsChildOf(s.transform)))return true;}return false;}
 public static object Validate(string label,string expected,bool strict=true)
 {
  var s=CaptureSupport.Screen;var failures=new System.Collections.Generic.List<string>();var ignored=new System.Collections.Generic.List<string>();var texts=new System.Collections.Generic.List<object>();var controls=new System.Collections.Generic.List<object>();var sliders=new System.Collections.Generic.List<object>();
  UnityEngine.Canvas.ForceUpdateCanvases();var safe=s.GetComponent<SantaEndless.UI.SantaSafeArea>();var content=Bounds(safe.contentRoot);var screen=new UnityEngine.Rect(0,0,UnityEngine.Screen.width,UnityEngine.Screen.height);
  if(s.CurrentPanel!=expected)failures.Add("Expected "+expected+" but actual "+s.CurrentPanel);
  int foreground=s.panels.Count(p=>p.gameObject.activeInHierarchy);if(foreground!=1)failures.Add("Foreground panels="+foreground);
  if(System.Math.Abs(safe.reservedTop-90)>.01)failures.Add("Top reservation changed");
  if(safe.contentRoot.offsetMin!=UnityEngine.Vector2.zero||System.Math.Abs(safe.contentRoot.offsetMax.y+90)>.01||System.Math.Abs(safe.contentRoot.offsetMax.x)>.01)failures.Add("Top reservation must be applied exactly once by content offsets");
  foreach(var t in s.GetComponentsInChildren<TMPro.TMP_Text>(false).Where(t=>t.isActiveAndEnabled)){
   t.ForceMeshUpdate();bool clipped=ScrollClipped(t);var b=t.textBounds;float pad=2.5f;bool inkFit=b.min.x>=t.rectTransform.rect.xMin-pad&&b.max.x<=t.rectTransform.rect.xMax+pad&&b.min.y>=t.rectTransform.rect.yMin-pad&&b.max.y<=t.rectTransform.rect.yMax+pad;
   texts.Add(new{t.name,t.text,t.isTextOverflowing,inkFit,clipped,t.fontSize,width=t.rectTransform.rect.width,height=t.rectTransform.rect.height});
   if(clipped){ignored.Add("Legitimate scroll clipping: "+t.name);continue;}
   if(t.isTextOverflowing)failures.Add("TMP overflow/truncation "+t.name+": "+t.text);
   if(!string.IsNullOrEmpty(t.text)&&!inkFit)failures.Add("Text ink outside own rect: "+t.name);
   if(!string.IsNullOrEmpty(t.text)&&!Inside(screen,Bounds(t.rectTransform),1))failures.Add("Off-screen text rect: "+t.name);
  }
  var selectable=s.GetComponentsInChildren<UnityEngine.UI.Selectable>(false).Where(c=>c.isActiveAndEnabled).ToArray();
  foreach(var c in selectable){var b=Bounds((UnityEngine.RectTransform)c.transform);bool clipped=ScrollClipped(c),fit=Inside(screen,b),below=b.yMax<=content.yMax+1,hit=!c.IsInteractable()||clipped||Hit(c);controls.Add(new{c.name,clipped,fit,below,hit,interactable=c.IsInteractable(),width=b.width,height=b.height});if(clipped){ignored.Add("Scroll control: "+c.name);continue;}if(!fit)failures.Add("Off-screen control: "+c.name);if(!below)failures.Add("Reserved-space control: "+c.name);if(!hit)failures.Add("Unreachable control: "+c.name);}
  for(int i=0;i<selectable.Length;i++)for(int j=i+1;j<selectable.Length;j++){var a=selectable[i];var b=selectable[j];if(a.transform.IsChildOf(b.transform)||b.transform.IsChildOf(a.transform)||ScrollClipped(a)||ScrollClipped(b))continue;var aa=Bounds((UnityEngine.RectTransform)a.transform);var bb=Bounds((UnityEngine.RectTransform)b.transform);float overlapX=UnityEngine.Mathf.Min(aa.xMax,bb.xMax)-UnityEngine.Mathf.Max(aa.xMin,bb.xMin),overlapY=UnityEngine.Mathf.Min(aa.yMax,bb.yMax)-UnityEngine.Mathf.Max(aa.yMin,bb.yMin);if(overlapX>1&&overlapY>1)failures.Add("Interactive overlap: "+a.name+" / "+b.name);}
  foreach(var slider in s.GetComponentsInChildren<UnityEngine.UI.Slider>(false)){
   var track=slider.transform.Find("slider_track");if(!track){failures.Add("Missing slider track");continue;}var tb=Bounds((UnityEngine.RectTransform)track);var fb=Bounds(slider.fillRect);var hb=Bounds(slider.handleRect);bool bounded=fb.height<=tb.height+1&&fb.yMin>=tb.yMin-1&&fb.yMax<=tb.yMax+1&&fb.xMin>=tb.xMin-1&&fb.xMax<=tb.xMax+1;bool centered=System.Math.Abs(hb.center.y-tb.center.y)<1;sliders.Add(new{slider.name,slider.value,trackHeight=tb.height,fillHeight=fb.height,handleHeight=hb.height,bounded,centered});if(!bounded||!centered)failures.Add("Slider fill/handle geometry: "+slider.name);
  }
  var report=new{label,expected,actual=s.CurrentPanel,width=UnityEngine.Screen.width,height=UnityEngine.Screen.height,foreground,reserved=safe.reservedTop,content=new{xMin=content.xMin,xMax=content.xMax,yMin=content.yMin,yMax=content.yMax},failures,ignored,texts,controls,sliders,status=failures.Count==0?"PASS":"FAIL"};
  System.IO.File.WriteAllText(Harness.Doc+"/Evidence/"+label+".layout.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
  if(strict&&failures.Count>0)throw new System.Exception("Layout "+label+": "+string.Join("; ",failures));return report;
 }
}
