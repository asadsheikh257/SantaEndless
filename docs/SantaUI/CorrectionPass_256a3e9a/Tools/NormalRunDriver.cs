public static class NormalRunDriver
{
 static D3Controller player;
 static readonly UnityEngine.Collider[] hits=new UnityEngine.Collider[64];
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState none=new UnityEngine.InputSystem.LowLevel.KeyboardState();
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState left=new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.A);
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState right=new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.D);
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState jump=new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.W);
 static int lastPulse=-100;
 static bool Blocked(float x){var p=player.transform.position;int count=UnityEngine.Physics.OverlapBoxNonAlloc(new UnityEngine.Vector3(x,.5f,p.z+5),new UnityEngine.Vector3(.28f,.4f,2.5f),hits,UnityEngine.Quaternion.identity,~0,UnityEngine.QueryTriggerInteraction.Collide);for(int i=0;i<count;i++){var c=hits[i];if(!c||c.transform.IsChildOf(player.transform))continue;var item=c.GetComponentInParent<D3Item>();if(item&&item.typeItem==D3Item.TypeItem.Obstacle)return true;}return false;}
 static void Input(){if(UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||!player||!D3GameAttribute.gameAttribute||D3GameAttribute.gameAttribute.pause)return;var state=none;int frame=UnityEngine.Time.frameCount;if(frame-lastPulse>12&&Blocked(player.transform.position.x)){float x=player.transform.position.x;if(x>-.5f&&!Blocked(-2)){state=left;lastPulse=frame;}else if(x<.5f&&!Blocked(2)){state=right;lastPulse=frame;}else if(!player.isRoll){state=jump;lastPulse=frame;}}UnityEngine.InputSystem.LowLevel.InputState.Change(UnityEngine.InputSystem.Keyboard.current,state);}
 public static void Start(){Stop();player=D3Controller.instace;lastPulse=-100;UnityEngine.InputSystem.InputSystem.onAfterUpdate+=Input;}
 public static void Stop(){UnityEngine.InputSystem.InputSystem.onAfterUpdate-=Input;player=null;System.Array.Clear(hits,0,hits.Length);}
}
