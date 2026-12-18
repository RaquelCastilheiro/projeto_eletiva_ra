#if UNITY_ANDROID
using UnityEditor.Android;
using System.IO;
using System.Xml.Linq;
using System.Linq;
namespace Helion {
public class DiaryProvider:IPostGenerateGradleAndroidProject{
 public int callbackOrder=>500;
 public void OnPostGenerateGradleAndroidProject(string path){
    string file=Path.Combine(path,"src/main/AndroidManifest.xml");
    XNamespace a="http://schemas.android.com/apk/res/android";
    var xml=XDocument.Load(file);
    var app=xml.Root.Element("application");
    if(!app.Elements("provider").Any(p=>(string)p.Attribute(a+"name")=="com.helionar.Share"))
        app.Add(new XElement("provider",new XAttribute(a+"name","com.helionar.Share"),
        new XAttribute(a+"authorities","com.helionar.solarsystem.diary"),
        new XAttribute(a+"exported","false"),new XAttribute(a+"grantUriPermissions","true")));
    xml.Save(file);
 }
}}
#endif