// Diagnostic geometry only. Never import into Assets or execute in timed profiling.
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
public static class FUGeometry {
 public struct Tri {
  public Vector3 a,b,c;public int ia,ib,ic,id;public Bounds bounds;
  public Tri(Vector3 a,Vector3 b,Vector3 c,int ia,int ib,int ic,int id){this.a=a;this.b=b;this.c=c;this.ia=ia;this.ib=ib;this.ic=ic;this.id=id;bounds=new Bounds(a,Vector3.zero);bounds.Encapsulate(b);bounds.Encapsulate(c);}
 }
 sealed class Node {public Bounds bounds;public Node left,right;public int start,count;}
 public sealed class Surface {
  public string name;public Tri[] tris;readonly int[] order;readonly Node tree;public bool closed;public Bounds bounds;
  public Surface(string name,IEnumerable<Tri> source,bool testClosed=false){this.name=name;tris=source.ToArray();order=Enumerable.Range(0,tris.Length).ToArray();if(tris.Length>0){tree=Build(0,order.Length);bounds=tree.bounds;}if(testClosed)closed=Closed(tris);}
  Node Build(int start,int count){var n=new Node{start=start,count=count,bounds=tris[order[start]].bounds};for(int i=1;i<count;i++)n.bounds.Encapsulate(tris[order[start+i]].bounds);if(count<=8)return n;var s=n.bounds.size;int axis=s.x>s.y?(s.x>s.z?0:2):(s.y>s.z?1:2);Array.Sort(order,start,count,Comparer<int>.Create((i,j)=>tris[i].bounds.center[axis].CompareTo(tris[j].bounds.center[axis])));int half=count/2;n.left=Build(start,half);n.right=Build(start+half,count-half);n.count=0;return n;}
  public IEnumerable<Tri> Near(Bounds b){if(tree==null)yield break;var stack=new Stack<Node>();stack.Push(tree);while(stack.Count>0){var n=stack.Pop();if(!n.bounds.Intersects(b))continue;if(n.count>0){for(int i=0;i<n.count;i++){var t=tris[order[n.start+i]];if(t.bounds.Intersects(b))yield return t;}}else{stack.Push(n.left);stack.Push(n.right);}}}
  public float Nearest(Vector3 p){if(tree==null)return float.PositiveInfinity;float best=float.PositiveInfinity;var stack=new Stack<Node>();stack.Push(tree);while(stack.Count>0){var n=stack.Pop();if(n.bounds.SqrDistance(p)>=best)continue;if(n.count>0){for(int i=0;i<n.count;i++){var t=tris[order[n.start+i]];best=Mathf.Min(best,(Closest(p,t.a,t.b,t.c)-p).sqrMagnitude);}}else{stack.Push(n.left);stack.Push(n.right);}}return Mathf.Sqrt(best);}
  public bool Inside(Vector3 p){
   if(!closed||!bounds.Contains(p))return false;int votes=0;
   foreach(var direction in new[]{new Vector3(.9731f,.1637f,.2093f).normalized,new Vector3(-.1827f,.9539f,.2381f).normalized,new Vector3(.2161f,-.1733f,.9609f).normalized}){
    var hits=new List<float>();var ray=new Ray(p,direction);var stack=new Stack<Node>();stack.Push(tree);
    while(stack.Count>0){var n=stack.Pop();if(!n.bounds.IntersectRay(ray))continue;if(n.count>0){for(int i=0;i<n.count;i++)if(RayTriangle(p,direction,tris[order[n.start+i]],out float hit)&&hit>0.000001f)hits.Add(hit);}else{stack.Push(n.left);stack.Push(n.right);}}
    hits.Sort();int unique=0;float last=-1;foreach(float v in hits)if(last<0||v-last>.00002f){unique++;last=v;}if(unique%2==1)votes++;
   }return votes>=2;
  }
 }
 static string Key(Vector3 p)=>Mathf.RoundToInt(p.x*10000)+"/"+Mathf.RoundToInt(p.y*10000)+"/"+Mathf.RoundToInt(p.z*10000);
 static bool Closed(Tri[] tris){if(tris.Length<4)return false;var edges=new Dictionary<string,int>();var bound=tris[0].bounds;foreach(var t in tris){bound.Encapsulate(t.bounds);var v=new[]{Key(t.a),Key(t.b),Key(t.c)};for(int i=0;i<3;i++){var a=v[i];var b=v[(i+1)%3];var edge=string.CompareOrdinal(a,b)<0?a+":"+b:b+":"+a;edges[edge]=edges.TryGetValue(edge,out int n)?n+1:1;}}return bound.size.x>.0002f&&bound.size.y>.0002f&&bound.size.z>.0002f&&edges.Values.All(n=>n==2);}
 public static Surface[] Parts(string name,Vector3[] vertices,int[] indices){
  var canonical=new Dictionary<string,int>();var ids=new int[vertices.Length];for(int i=0;i<ids.Length;i++){var key=Key(vertices[i]);if(!canonical.TryGetValue(key,out int id)){id=canonical.Count;canonical.Add(key,id);}ids[i]=id;}
  int n=indices.Length/3;var parent=Enumerable.Range(0,n).ToArray();int Root(int i){while(parent[i]!=i){parent[i]=parent[parent[i]];i=parent[i];}return i;}
  var touch=new Dictionary<int,int>();for(int t=0;t<n;t++)for(int j=0;j<3;j++){int v=ids[indices[t*3+j]];if(touch.TryGetValue(v,out int previous))parent[Root(t)]=Root(previous);else touch[v]=t;}
  var groups=new Dictionary<int,List<Tri>>();for(int t=0;t<n;t++){int group=Root(t);if(!groups.TryGetValue(group,out var list)){list=new List<Tri>();groups[group]=list;}int a=indices[t*3],b=indices[t*3+1],c=indices[t*3+2];list.Add(new Tri(vertices[a],vertices[b],vertices[c],a,b,c,t));}
  return groups.Select((g,i)=>new Surface(name+"/part"+i,g.Value,true)).ToArray();
 }
 public static bool RayTriangle(Vector3 origin,Vector3 direction,Tri t,out float distance){
  var ab=t.b-t.a;var ac=t.c-t.a;var p=Vector3.Cross(direction,ac);float det=Vector3.Dot(ab,p);distance=0;if(Mathf.Abs(det)<.000000000001f)return false;float inv=1/det;var s=origin-t.a;float u=Vector3.Dot(s,p)*inv;if(u<-.000001f||u>1.000001f)return false;var q=Vector3.Cross(s,ab);float v=Vector3.Dot(direction,q)*inv;if(v<-.000001f||u+v>1.000001f)return false;distance=Vector3.Dot(ac,q)*inv;return true;
 }
 static bool Segment(Vector3 a,Vector3 b,Tri target){var v=b-a;if(!RayTriangle(a,v,target,out float t))return false;return t>.00001f&&t<.99999f;}
 public static bool Cross(Tri a,Tri b,bool sameBody=false){
  if(!a.bounds.Intersects(b.bounds))return false;
  if(sameBody&&(a.ia==b.ia||a.ia==b.ib||a.ia==b.ic||a.ib==b.ia||a.ib==b.ib||a.ib==b.ic||a.ic==b.ia||a.ic==b.ib||a.ic==b.ic))return false;
  // Parallel/coplanar supporting contacts are not assigned a penetration depth.
  if(Vector3.Cross(Vector3.Cross(a.b-a.a,a.c-a.a).normalized,Vector3.Cross(b.b-b.a,b.c-b.a).normalized).sqrMagnitude<.0000000001f)return false;
  return Segment(a.a,a.b,b)||Segment(a.b,a.c,b)||Segment(a.c,a.a,b)||Segment(b.a,b.b,a)||Segment(b.b,b.c,a)||Segment(b.c,b.a,a);
 }
 public static Vector3 Closest(Vector3 p,Vector3 a,Vector3 b,Vector3 c){
  var ab=b-a;var ac=c-a;var ap=p-a;float d1=Vector3.Dot(ab,ap),d2=Vector3.Dot(ac,ap);if(d1<=0&&d2<=0)return a;var bp=p-b;float d3=Vector3.Dot(ab,bp),d4=Vector3.Dot(ac,bp);if(d3>=0&&d4<=d3)return b;float vc=d1*d4-d3*d2;if(vc<=0&&d1>=0&&d3<=0)return a+d1/(d1-d3)*ab;var cp=p-c;float d5=Vector3.Dot(ab,cp),d6=Vector3.Dot(ac,cp);if(d6>=0&&d5<=d6)return c;float vb=d5*d2-d1*d6;if(vb<=0&&d2>=0&&d6<=0)return a+d2/(d2-d6)*ac;float va=d3*d6-d5*d4;if(va<=0&&(d4-d3)>=0&&(d5-d6)>=0)return b+(d4-d3)/((d4-d3)+(d5-d6))*(c-b);float inverse=1/(va+vb+vc);return a+ab*(vb*inverse)+ac*(vc*inverse);
 }
}
