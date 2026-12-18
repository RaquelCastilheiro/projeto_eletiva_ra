using UnityEngine;
namespace Helion {
public class Gallery:MonoBehaviour {
 public string title;
 public string guidance;
 public static readonly string[] Routes={"HelionHome","HelionARExplorer","HelionAtlas","HelionLaboratory","HelionExpeditions","HelionJournal"};
 public static readonly string[] Pages={"Início","Mesa","Atlas","Laboratório","Expedições","Diário"};
 public static int Index(string s)=>s=="RA"?1:s=="Comparar"?2:Mathf.Max(0,System.Array.IndexOf(Pages,s));
}}
