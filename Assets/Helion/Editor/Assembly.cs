using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using Unity.XR.CoreUtils;
using System.Linq;
namespace Helion {
public static class Assembly {
 const string path="Assets/Helion/HelionBootstrap.unity";
 public static void Prepare(){
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
 var a=new GameObject("HELION").AddComponent<Observatory>();
 string file="Assets/Helion/Almanaque.asset";
 a.data=AssetDatabase.LoadAssetAtPath<Ephemeris>(file);
 if(!a.data){a.data=ScriptableObject.CreateInstance<Ephemeris>();AssetDatabase.CreateAsset(a.data,file);}
 string cfg="Assets/Helion/Data/Program.asset";
 a.program=AssetDatabase.LoadAssetAtPath<ProgramData>(cfg);
 if(!a.program){
    var plan=ScriptableObject.CreateInstance<ProgramData>();
    plan.topics=a.data.labs;plan.notes=a.data.notes;
    plan.speeds=new[]{.25f,.5f,1,2,5,10,25,50,100};
    string[] tasks={"Visite Mercúrio, Vênus, Terra e Marte.","Veja Júpiter, Saturno, Urano e Netuno.","Avance pelas estações no laboratório.","Compare o gelo de Saturno com as rochas da Lua.","Alinhe o Sol, a Terra e a Lua nos dois eclipses."};
    int[][] goals={new[]{1,2,3,4},new[]{5,6,7,8},new[]{10},new[]{6,9},new[]{12,13}};
    plan.missions=Enumerable.Range(0,5).Select(i=>new Assignment{title=a.data.missions[i],goal=tasks[i],visits=goals[i]}).ToArray();
    AssetDatabase.CreateAsset(plan,cfg);a.program=plan;
 }
 var shell=new GameObject("Globo",typeof(MeshRenderer),typeof(MeshFilter));
 a.modelPrefab=PrefabUtility.SaveAsPrefabAsset(shell,"Assets/Helion/Prefabs/Globo.prefab");
 Object.DestroyImmediate(shell);
 a.studio=new GameObject("Estúdio",typeof(AudioListener)).AddComponent<Camera>();a.studio.orthographic=true;a.studio.transform.position=Vector3.back*3;a.studio.clearFlags=CameraClearFlags.SolidColor;
 var session=new GameObject("Sessão");session.SetActive(false);session.AddComponent<ARInputManager>();a.session=session.AddComponent<ARSession>();
 var root=new GameObject("Referencial");root.SetActive(false);var origin=root.AddComponent<XROrigin>();
 var offset=new GameObject("Piso");offset.transform.SetParent(root.transform,false);origin.CameraFloorOffsetObject=offset;origin.CameraYOffset=0;
 var eye=new GameObject("Câmera RA",typeof(AudioListener));eye.tag="MainCamera";eye.transform.SetParent(offset.transform,false);
 a.lens=eye.AddComponent<Camera>();a.lens.nearClipPlane=.025f;a.lens.farClipPlane=40;origin.Camera=a.lens;
 eye.AddComponent<ARCameraManager>();eye.AddComponent<ARCameraBackground>();// The virtual exhibit stays fully visible despite noisy depth estimates near the floor.
 var pose=eye.AddComponent<TrackedPoseDriver>();
 pose.positionInput=new InputActionProperty(new InputAction("Position",InputActionType.Value,"<HandheldARInputDevice>/devicePosition",expectedControlType:"Vector3"));
 pose.rotationInput=new InputActionProperty(new InputAction("Rotation",InputActionType.Value,"<HandheldARInputDevice>/deviceRotation",expectedControlType:"Quaternion"));pose.ignoreTrackingState=true;
 a.planes=root.AddComponent<ARPlaneManager>();a.planes.requestedDetectionMode=PlaneDetectionMode.Horizontal;
 a.rays=root.AddComponent<ARRaycastManager>();a.anchors=root.AddComponent<ARAnchorManager>();
 EditorSceneManager.SaveScene(scene,path);var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>{new EditorBuildSettingsScene(path,true)};
 string[] guides={"Toque no astro para abrir a ficha.","Arraste o nome para trocar de astro. Com dois dedos, mova a vista ampliada.","Gire o modelo com um dedo.","Use as setas para mudar o experimento.","Toque numa expedição para abrir a próxima etapa.","Seu histórico fica neste aparelho."};
 for(int i=0;i<Gallery.Routes.Length;i++){
    var section=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
    SceneManagementHelper(section,i,guides[i]);
    string fileName="Assets/Helion/Scenes/"+Gallery.Routes[i]+".unity";
    EditorSceneManager.SaveScene(section,fileName);EditorSceneManager.CloseScene(section,true);
    scenes.Add(new EditorBuildSettingsScene(fileName,true));
 }
 EditorBuildSettings.scenes=scenes.ToArray();
 PlayerSettings.bundleVersion="1.5";PlayerSettings.Android.bundleVersionCode=6;
 PlayerSettings.productName="HELION AR";PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.helionar.solarsystem");
 PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
 PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
 PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
 var target=UnityEditor.Build.NamedBuildTarget.Android;
 Texture2D Pic(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Helion/Resources/"+n+".png");
 foreach(var kind in PlayerSettings.GetSupportedIconKinds(target)){
 var icons=PlayerSettings.GetPlatformIcons(target,kind);
 foreach(var icon in icons){icon.SetTexture(Pic(icon.maxLayerCount>1?"back":"icon"),0);if(icon.maxLayerCount>1)icon.SetTexture(Pic("fore"),1);}
 PlayerSettings.SetPlatformIcons(target,kind,icons);}
 AssetDatabase.SaveAssets();}
 static void SceneManagementHelper(UnityEngine.SceneManagement.Scene target,int index,string guide){
 var room=new GameObject(Gallery.Routes[index]).AddComponent<Gallery>();
 UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(room.gameObject,target);
 room.title=Gallery.Pages[index];room.guidance=guide;
 }
 public static void Build(){
 Prepare();
 var r=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes.Select(s=>s.path).ToArray(),"Builds/HELION_AR.apk",BuildTarget.Android,BuildOptions.None);
 if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Falha de build");}
}}