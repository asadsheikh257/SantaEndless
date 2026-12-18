using System.Numerics;
using System.Runtime.InteropServices;
using System.Globalization;
using V=System.Numerics.Vector3;
using static System.Numerics.Vector3;

CultureInfo.DefaultThreadCurrentCulture=CultureInfo.InvariantCulture;
Parallel.ForEach(Directory.GetFiles(args[0],args.Length>1?args[1]:"*.bin").Order(), new ParallelOptions {MaxDegreeOfParallelism=4}, f=> new Capture().Read(f));

readonly record struct Face(int I,int J,int K){
 public bool Uses(int k)=>I==k||J==k||K==k;
 public V Normal(V[] a)=>Cross(a[J]-a[I],a[K]-a[I]);
}
struct Box{
 public V lo,hi;
 public void Add(V x){lo=Min(lo,x);hi=Max(hi,x);}
 public bool Hit(Box x)=>lo.X<=x.hi.X&&hi.X>=x.lo.X&&lo.Y<=x.hi.Y&&hi.Y>=x.lo.Y&&lo.Z<=x.hi.Z&&hi.Z>=x.lo.Z;
 public float Sq(V p)=>DistanceSquared(p,Clamp(p,lo,hi));
 public Box(V a){lo=hi=a;}
 public Box(Box a,Box b){lo=Min(a.lo,b.lo);hi=Max(a.hi,b.hi);}
}
class Tree{
 public V[] v;
 public Face[] tris;
 struct Node {public Box bounds;public int offset,count,child;}
 Node[] nodes;
 int next;
 public Tree(V[] p,IEnumerable<Face> source){
 v=p;tris=source.ToArray();nodes=new Node[2*tris.Length+1];if(tris.Length>0)Build(0,tris.Length);
 }
 Box Bounds(Face t){var b=new Box(v[t.I]);b.Add(v[t.J]);b.Add(v[t.K]);return b;}
 int Build(int i,int n){
 int k=next++;ref var a=ref nodes[k];a.offset=i;a.count=n;a.bounds=Bounds(tris[i]);for(int j=i+1;j<i+n;j++)a.bounds=new Box(a.bounds,Bounds(tris[j]));
 if(n<=6)return k;var size=a.bounds.hi-a.bounds.lo;int axis=size.X>size.Y?(size.X>size.Z?0:2):(size.Y>size.Z?1:2);
 float Key(Face f)=>v[f.I][axis]+v[f.J][axis]+v[f.K][axis];
 Array.Sort(tris,i,n,Comparer<Face>.Create((x,y)=>Key(x).CompareTo(Key(y))));
 a.count=0;Build(i,n/2);a.child=Build(i+n/2,n-n/2);return k;
 }
 public void Update(){
 for(int k=next-1;k>=0;k--){ref var a=ref nodes[k];if(a.count==0)a.bounds=new Box(nodes[k+1].bounds,nodes[a.child].bounds);
 else{int i=a.offset;a.bounds=Bounds(tris[i]);for(int j=i+1;j<i+a.count;j++)a.bounds=new Box(a.bounds,Bounds(tris[j]));}}
 }
 static bool Pierces(V a,V b,V x,V y,V z){
 V d=b-a,u=y-x,r=z-x,p=Cross(d,r);float det=Dot(u,p);if(Math.Abs(det)<1e-12f)return false;
 V s=a-x;float m=Dot(s,p)/det;if(m<0||m>1)return false;V q=Cross(s,u);float n=Dot(d,q)/det;if(n<0||m+n>1)return false;
 float t=Dot(r,q)/det;return t>1e-5f&&t<.99999f;
 }
 bool Crosses(Face a,Tree b,Face t){
 if(v==b.v&&(a.Uses(t.I)||a.Uses(t.J)||a.Uses(t.K)))return false;
 V x=v[a.I],y=v[a.J],z=v[a.K],l=b.v[t.I],m=b.v[t.J],n=b.v[t.K];
 return Pierces(x,y,l,m,n)||Pierces(y,z,l,m,n)||Pierces(z,x,l,m,n)||Pierces(l,m,x,y,z)||Pierces(m,n,x,y,z)||Pierces(n,l,x,y,z);
 }
 public int Count(Tree b,int i=0,int j=0){
 ref var u=ref nodes[i];ref var w=ref b.nodes[j];if(!u.bounds.Hit(w.bounds)||next==0||b.next==0)return 0;
 if(u.count==0&&(w.count!=0||(u.bounds.hi-u.bounds.lo).LengthSquared()>(w.bounds.hi-w.bounds.lo).LengthSquared()))return Count(b,i+1,j)+Count(b,u.child,j);
 if(w.count==0)return Count(b,i,j+1)+Count(b,i,w.child);
 int hits=0;for(int k=u.offset;k<u.offset+u.count;k++){Face t=tris[k];var bounds=Bounds(t);if(!bounds.Hit(w.bounds))continue;
 for(int h=w.offset;h<w.offset+w.count;h++){Face other=b.tris[h];if(bounds.Hit(b.Bounds(other))&&Crosses(t,b,other))hits++;}}
 return hits;
 }
 static float Sq(V p,V a,V b,V c){
 var ab=b-a;var ac=c-a;var ap=p-a;float d1=Dot(ab,ap),d2=Dot(ac,ap);if(d1<=0&&d2<=0)return ap.LengthSquared();
 var bp=p-b;float d3=Dot(ab,bp),d4=Dot(ac,bp);if(d3>=0&&d4<=d3)return bp.LengthSquared();
 float vc=d1*d4-d3*d2;if(vc<=0&&d1>=0&&d3<=0)return DistanceSquared(p,a+ab*(d1/(d1-d3)));
 var cp=p-c;float d5=Dot(ab,cp),d6=Dot(ac,cp);if(d6>=0&&d5<=d6)return cp.LengthSquared();
 float vb=d5*d2-d1*d6;if(vb<=0&&d2>=0&&d6<=0)return DistanceSquared(p,a+ac*(d2/(d2-d6)));
 float va=d3*d6-d5*d4;if(va<=0&&(d4-d3)>=0&&(d5-d6)>=0)return DistanceSquared(p,b+(c-b)*((d4-d3)/((d4-d3)+(d5-d6))));
 float inv=1/(va+vb+vc);return DistanceSquared(p,a+ab*(vb*inv)+ac*(vc*inv));
 }
 public float Nearest(V p,float best,int k=0){
 ref var n=ref nodes[k];if(n.bounds.Sq(p)>=best||next==0)return best;
 if(n.count==0){int a=k+1,b=n.child;if(nodes[b].bounds.Sq(p)<nodes[a].bounds.Sq(p))(a,b)=(b,a);return Nearest(p,Nearest(p,best,a),b);}
 for(int i=n.offset;i<n.offset+n.count;i++){var f=tris[i];var y=Sq(p,v[f.I],v[f.J],v[f.K]);if(y<best)best=y;}return best;
 }
 // Lowest downward-facing load surface vertically over this skin point.
 public float Gap(V p,float best=100,int k=0){
 ref var n=ref nodes[k];if(p.X<n.bounds.lo.X||p.X>n.bounds.hi.X||p.Z<n.bounds.lo.Z||p.Z>n.bounds.hi.Z||n.bounds.lo.Y-p.Y>=best||next==0)return best;
 if(n.count==0)return Gap(p,Gap(p,best,k+1),n.child);
 for(int i=n.offset;i<n.offset+n.count;i++){
 var f=tris[i];V a=v[f.I],b=v[f.J]-a,c=v[f.K]-a,d=p-a;float det=b.X*c.Z-b.Z*c.X;if(Math.Abs(det)<1e-10f)continue;
 float u=(d.X*c.Z-d.Z*c.X)/det;if(u<0||u>1)continue;float z=(b.X*d.Z-b.Z*d.X)/det;if(z<0||u+z>1)continue;
 best=Math.Min(best,b.Y*u+c.Y*z-d.Y);}
 return best;
 }
}
class Mesh{
 public V[] vertices;public Face[] tris;
 public byte[] region,digit;
 public Tree[] groups;
 public int[][] hands;
 public Tree all,bottom;
 public Mesh(BinaryReader r,int kind){
 vertices=new V[r.ReadInt32()];bool skin=kind==0;
 if(skin){region=new byte[vertices.Length];digit=new byte[vertices.Length];for(int k=0;k<region.Length;k++){region[k]=r.ReadByte();digit[k]=r.ReadByte();}}
 if(kind==1)Points(r);
 tris=new Face[r.ReadInt32()/3];for(int i=0;i<tris.Length;i++)tris[i]=new Face(r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
 if(kind==1){all=new Tree(vertices,tris);float lowest=vertices.Min(p=>p.Y);bottom=new Tree(vertices,tris.Where(f=> Math.Abs(Normalize(f.Normal(vertices)).Y)>.6f && Math.Max(vertices[f.K].Y,Math.Max(vertices[f.I].Y,vertices[f.J].Y))<lowest+.022f));}
 }
 public void Points(BinaryReader r){
 r.BaseStream.ReadExactly(MemoryMarshal.AsBytes(vertices.AsSpan()));
 if(region==null){if(all==null&&tris!=null)all=new Tree(vertices,tris);else all?.Update();return;}
 if(groups==null){
 groups=new Tree[5];hands=new int[2][];
 for(int i=0;i<5;i++){
 groups[i]=new Tree(vertices,tris.Where(t=>i==4?(region[t.I]==i&&region[t.J]==i&&region[t.K]==i):(region[t.I]==i||region[t.J]==i||region[t.K]==i)));
 if(i<2)hands[i]=Enumerable.Range(0,vertices.Length).Where(j=>region[j]==i).ToArray();
 }
 }else foreach(Tree t in groups)t.Update();
 }
}
class Capture{
 public void Read(string f){
 var watch=System.Diagnostics.Stopwatch.StartNew();
 using var r=new BinaryReader(File.OpenRead(f));string street=r.ReadString();int h=r.ReadInt32();string gift=r.ReadString();int guest=r.ReadInt32(),fps=r.ReadInt32(),rate=r.ReadInt32();
 var bodies=new[]{new Mesh(r,0),new Mesh(r,0)};var parts=Enumerable.Range(0,r.ReadInt32()).Select(i=>new Mesh(r,1)).ToArray();
 var bags=Enumerable.Range(0,r.ReadInt32()).Select(i=>new Mesh(r,2)).ToArray();
 var bottom=parts[0].bottom;if(bottom.tris.Length==0)throw new Exception(gift);
 var prev=new V[4];var loaded=new bool[4];var values=new float[4,14];
 using var w=new StreamWriter(Path.ChangeExtension(f,"csv"));
 w.WriteLine("street,house,receiver,gift,fps,rate,frame,t,lit,phase,actor,hand,expect,contact,base_mm,palm_mm,finger_mm,thumb_mm,nearest_mm,patch_n,patch_x_mm,patch_z_mm,slip_mm,reach,elbow_deg,hand_deg,arm_from_down_deg,wrist_step_deg,gift_cross,forearm_cross,coat_cross,opposite_cross,other_cross,sack_cross,torso_gift_cross,marker_error_mm,palm_up_dot,knock_pad_mm");
 int n=0;while(r.BaseStream.Position<r.BaseStream.Length){
 int frame=r.ReadInt32();float t=r.ReadSingle();float speed=r.ReadSingle();bool lit=r.ReadBoolean();
 for(int actor=0;actor<2;actor++){bodies[actor].Points(r);for(int j=0;j<2;j++)for(int k=0;k<14;k++)values[actor*2+j,k]=r.ReadSingle();}
 foreach(var b in bags)b.Points(r);
 for(int k=0;k<4;k++){
 int j=k%2;bool santa=k<2;var body=bodies[k/2];var a=body.groups;var b=bodies[1-k/2].groups;V wrist=new(values[k,5],values[k,6],values[k,7]);
 bool expect=santa?t<=6.62f&&(j==0||t<=-.43f||t>=4.06f):t>=6.12f;
 string phase=t<-.43f?"walk":t<.30f?"turn":t<2.8f?"knock":t<4.85f?"open":t<6.12f?"offer":t<6.62f?"shared":t<7.1f?"release":t<7.98f?"take":t<9.6f?"thanks":t<10.94f?"wave":t<12.1f?"retreat":"depart";
 float contact=100,palm=100,finger=100,thumb=100,close=1e5f;int patch=0;V best=Zero;
 foreach(int index in body.hands[j]){
 var p=body.vertices[index];int d=body.digit[index];float sep=bottom.Gap(p);
 if(d==1)thumb=Math.Min(thumb,sep);
 else{
 if(d==0)palm=Math.Min(palm,sep);else finger=Math.Min(finger,sep);
 if(sep<contact){best=p;contact=sep;}
 if(sep>=-.0001f&&sep<=.003f)patch++;
 }
 close=parts[0].all.Nearest(p,close);
 }
 int giftCross=0,armCross=0,torsoGift=0;foreach(var part in parts){giftCross+=a[j].Count(part.all);armCross+=a[j+2].Count(part.all);torsoGift+=a[4].Count(part.all);}
 int coat=a[j].Count(a[4])+a[j+2].Count(a[4]);int opp=a[j].Count(a[1-j])+a[j].Count(a[3-j])+a[j+2].Count(a[1-j])+a[j+2].Count(a[3-j]);
 int other=0;for(int u=0;u<5;u++)other+=a[j].Count(b[u])+a[j+2].Count(b[u]);
 int bag=0;foreach(var z in bags)bag+=a[j].Count(z.all)+a[j+2].Count(z.all);
 float slip=loaded[k]&&expect?new Vector2(wrist.X-prev[k].X,wrist.Z-prev[k].Z).Length()*1000:0;prev[k]=wrist;loaded[k]=expect;
 int touch=patch>0&&contact>=-.0001f&&palm<=.003f?1:0;
 string Mm(float x)=>x>=10?"":(x*1000).ToString("F3");
 w.WriteLine($"{street},{h},{guest},{gift},{fps},{speed},{frame},{t:F6},{(lit?1:0)},{phase},{(santa?"Santa":"Receiver")},{(j==0?"L":"R")},{(expect?1:0)},{touch},{Mm(contact)},{Mm(palm)},{Mm(finger)},{Mm(thumb)},{Mm(MathF.Sqrt(close))},{patch},{Mm(best.X)},{Mm(best.Z)},{slip:F3},{values[k,3]:F5},{values[k,1]:F2},{values[k,2]:F2},{values[k,0]:F2},{values[k,4]:F2},{giftCross},{armCross},{coat},{opp},{other},{bag},{torsoGift},{Mm(values[k,11])},{values[k,12]:F4},{(values[k,13]<0?"":Mm(values[k,13]))}");
 }n++;}
 Console.WriteLine($"{Path.GetFileName(f)} {n} frames {watch.Elapsed.TotalSeconds:F2}s");
 }
}
