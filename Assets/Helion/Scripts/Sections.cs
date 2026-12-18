using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
namespace Helion {
public partial class Observatory{
 public ProgramData program;
 public GameObject modelPrefab;
 int wanted,activeSection=-1;
 bool routing;
 public bool ReadySection=>!routing&&activeSection==wanted;
 Gallery room;
 void Navigate(string destination){
    wanted=Gallery.Index(destination);
    if(!routing&&wanted!=activeSection)StartCoroutine(EnterRoom());
 }
 IEnumerator EnterRoom(){
    routing=true;
    while(activeSection!=wanted){
        int next=wanted;
        string route=Gallery.Routes[next];
        if(!Application.CanStreamedLevelBeLoaded(route)){Message("Área indisponível. Volte ao início.");break;}
        yield return SceneManager.LoadSceneAsync(route,LoadSceneMode.Additive);
        var scene=SceneManager.GetSceneByName(route);
        if(!scene.IsValid()||!scene.isLoaded){Message("Não foi possível abrir esta área.");break;}
        room=scene.GetRootGameObjects()[0].GetComponent<Gallery>();
        SceneManager.MoveGameObjectToScene(canvas.gameObject,scene);
        int old=activeSection;activeSection=next;
        if(old>=0)yield return SceneManager.UnloadSceneAsync(Gallery.Routes[old]);
    }
    routing=false;
 }
 void RouteHelp(){if(room)Message(room.guidance);}
}}
