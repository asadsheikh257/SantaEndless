using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using SantaEndless.Gifts;
public static class FUEconomyCases
{
    public sealed class Memory:IGiftStore
    {
        public int Bank { get; set; }
        public string State { get; set; }="";
        public string Journal { get; set; }="";
        public Action<Memory> OnFlush;
        public void Flush(){OnFlush?.Invoke(this);}
        public Memory Copy()=>new Memory{Bank=Bank,State=State,Journal=Journal};
    }
    public static string Run()
    {
        string input="docs/GiftStreet/RunnerAndDeliveryV2/QA/GiftEconomyCases.csv";
        string output="docs/GiftStreet/RunnerAndDeliveryV2/ActualGiftStates.csv";
        var lines=File.ReadAllLines(input);string current=null;Memory m=null;GiftBook book=null;GiftVisit visit=null;
        var runs=new Dictionary<string,GiftRun>();int states=0;long generation=0;
        using(var file=new StreamWriter(output)){
            file.WriteLine("case_id,step,bank,street,bought,delivered,ready,saved,quarter,finale_pending,completed_streets,action,observed_state");
            foreach(string line in lines.Skip(1)){
                if(string.IsNullOrWhiteSpace(line))continue;var row=line.Split(',');
                // Only the seven input columns are read. Expected outputs are not seeded.
                string id=row[0],step=row[1],action=row[2],value=row[3],runId=row[4],route=row[5];bool ready=row[6]=="1";
                if(current!=id){current=id;runs.Clear();visit=null;m=null;book=null;}
                switch(action){
                    case "new":m=new Memory{Bank=int.Parse(value,CultureInfo.InvariantCulture)};book=new GiftBook(m);break;
                    case "migrate_v1":m=new Memory{Bank=777,State=value};book=new GiftBook(m);book.Read();break;
                    case "settle":
                        if(!runs.TryGetValue(runId,out var run)){run=new GiftRun(id+"/"+runId);runs.Add(runId,run);}
                        run.Result(book,route,int.Parse(value,CultureInfo.InvariantCulture),ready);break;
                    case "spend":m.Bank=checked(m.Bank-int.Parse(value,CultureInfo.InvariantCulture));break;
                    case "start":visit?.Cancel();visit=new GiftVisit(book,book.ActiveStreetId,++generation);break;
                    case "confirm":if(visit==null)throw new Exception("No explicitly dispatched visit");visit.Confirm(int.Parse(value,CultureInfo.InvariantCulture)-1);break;
                    case "skip":case "run_button":case "finale_end":if(visit==null)throw new Exception("No explicitly dispatched visit");visit.FinishPaid();visit=null;break;
                    case "relaunch":visit?.Cancel();visit=null;m=m.Copy();book=new GiftBook(m);break;
                    case "home":case "later":case "retry":visit?.Cancel();visit=null;break;
                    default:throw new Exception("Unknown QA action "+action);
                }
                var p=book.Read();file.WriteLine(string.Join(",",id,step,m.Bank,p.StreetIndex+1,p.Purchased,p.Delivered,p.Ready,p.Saved,p.Quarter,p.FinalePending?1:0,book.CompletedStreets,action,book.Encode()));states++;
            }
        }
        return states+" observed states exported from actual GiftBook/GiftRun/GiftVisit operations";
    }
}
