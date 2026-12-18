using UnityEngine;
using System;
using System.Collections.Generic;
namespace Helion {
public partial class Observatory{
    [Serializable] class Entry{
        public string date,title,photo;
        public int id;
    }
    [Serializable] class Journal{
        public List<Entry> entries=new();
    }
    Journal journal;
    const string JournalKey="helion.history.15";
    int EntryId(string label){
        int id=Array.IndexOf(data.names,label);
        if(id<0)id=Array.IndexOf(features,label);
        if(id>=0)return id;
        id=Array.IndexOf(program.topics,label);
        if(id<0)id=Array.IndexOf(data.labs,label);
        return id>=0?id+10:-1;
    }
    Journal Migrate(string legacy){
        var converted=new Journal();
        foreach(string text in legacy.Split('\n')){
            if(text.Length<17)continue;
            string label=text.Substring(16).Trim();
            converted.entries.Add(new Entry{date=text.Substring(0,5)+" "+text.Substring(8,5),title=label,id=EntryId(label)});
        }
        return converted;
    }
    List<Entry> History(){
        if(journal==null){
            var json=PlayerPrefs.GetString(JournalKey,"");
            if(json.Length>0)try{journal=JsonUtility.FromJson<Journal>(json);}catch(ArgumentException){}
            if(journal==null||journal.entries==null){
                journal=Migrate(PlayerPrefs.GetString("log",""));
                PlayerPrefs.SetString(JournalKey,JsonUtility.ToJson(journal));
            }
        }
        return journal.entries;
    }
    void Log(string s,string image=""){
        var list=History();
        var date=DateTime.Now.ToString("yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture);
        if(list.Count>0&&list[0].title==s&&s!="Fotografia"&&list[0].date.StartsWith(date.Substring(0,10),StringComparison.Ordinal))return;
        list.Insert(0,new Entry{date=date,title=s,id=EntryId(s),photo=image});
        if(list.Count>100)list.RemoveRange(100,list.Count-100);
        PlayerPrefs.SetString(JournalKey,JsonUtility.ToJson(journal));
    }
    void Revisit(int id){
        grid=false;
        if(id<10)Go("Atlas",id);
        else {lesson=id-10;Go("Laboratório");}
    }
    void Stages(int route){
        actions.Clear();Fill(-90,-80,580,H+160,coal);Key("left",41,42,Back);
        T(program.missions[route].title,80,14,295,54,22,paper,1);
        int row=0;
        foreach(int visit in program.missions[route].visits){
            int id=visit;
            RowItem(id<10?data.names[id]:program.topics[id-10],Get("v"+id)?"Rever":"Abrir",92+row++*54,()=>Revisit(id));
        }
    }
}
}