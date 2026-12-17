using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
public static class FUDeliveryFinal {
 static void Check(string file){var lines=File.ReadAllLines(FU.D+file);var header=lines[0].Split(',');var flags=new[]{"inside_closed_components","proper_gift_triangle_crossings","own_torso_triangle_crossings","other_actor_hand_crossings","own_opposite_hand_or_forearm_crossings","own_torso_interior_crossings"}.Select(x=>Array.IndexOf(header,x)).ToArray();if(flags.Any(x=>x<0)||lines.Skip(1).Any(l=>{var r=l.Split(',');return flags.Any(i=>int.Parse(r[i])>0);}))throw new Exception("Unresolved actual contact in "+file);}
 public static async Task<string> Run(){await FUStreetFilms.Focus();Check("After/House7Contact.csv");await FUAfterContacts.Run();Check("After/HANDOFF.csv");foreach(int street in new[]{0,1})foreach(bool fast in new[]{false,true}){if(street==0){if(fast)await FUStreetFilms.FirstFast();else await FUStreetFilms.FirstNormal();}else{if(fast)await FUStreetFilms.SecondFast();else await FUStreetFilms.SecondNormal();}Check("After/"+(street==0?"GiftStreet":"LanternLane")+(fast?"_2x":"_1x")+"-CONTACT.csv");}await FUEconomyFilm.Run();await FUFinaleSweep.Run();await FUFinalContract.Run();return "All delivery recordings and actual-mesh contact checks repeated after final withdrawal fit";}
}
