using UnityEngine;
namespace Helion {
public class Ephemeris:ScriptableObject {
 public string[] names={"Sol","Mercúrio","Vênus","Terra","Marte","Júpiter","Saturno","Urano","Netuno","Lua"};
 public string[] maps={"sun","mercury","venus_atmosphere","earth_daymap","mars","jupiter","saturn","uranus","neptune","moon"};
 public float[] period={1,88,224.7f,365.26f,687,4333,10759,30687,60190,27.32f};
 public float[] axis={7,.03f,177.4f,23.44f,25.2f,3.1f,26.7f,97.8f,28.3f,6.7f};
 public float[] ecc={0,.206f,.007f,.017f,.093f,.049f,.057f,.046f,.011f,.055f};
 public float[] hours={609,1407.6f,5832,23.93f,24.62f,9.93f,10.7f,17.24f,16.11f,655.7f};
 public float[] diameter={1392700,4879,12104,12756,6792,142984,120536,51118,49528,3475};
 public float[] gravity={274,3.7f,8.87f,9.81f,3.71f,24.79f,10.44f,8.69f,11.15f,1.62f};
 public string[] mass={"1,99E30","3,30E23","4,87E24","5,97E24","6,42E23","1,90E27","5,68E26","8,68E25","1,02E26","7,35E22"};
 public int[] temp={5500,167,464,15,-65,-110,-140,-195,-200,-20};
 public float[] distance={0,57.9f,108.2f,149.6f,227.9f,778.6f,1433,2872,4495,149.6f};
 public string[] detail={
 "Estrela   /   Hidrogênio e hélio\nA granulação revela o movimento do plasma.",
 "Rochoso   /   Exosfera tênue\nCrateras registram impactos antigos.",
 "Rochoso   /   Atmosfera rica em CO₂\nAs nuvens escondem uma superfície muito quente.",
 "Rochoso   /   Nitrogênio e oxigênio\nO gelo polar reflete parte da luz solar.",
 "Rochoso   /   Atmosfera fina de CO₂\nO Olympus Mons é um vulcão de escudo.",
 "Gigante gasoso   /   Hidrogênio e hélio\nA Grande Mancha Vermelha é uma tempestade.",
 "Gigante gasoso   /   Hidrogênio e hélio\nOs anéis contêm inúmeros fragmentos de gelo.",
 "Gigante de gelo   /   Hidrogênio, hélio e metano\nSeu eixo quase se deita no plano orbital.",
 "Gigante de gelo   /   Hidrogênio, hélio e metano\nVentos intensos cruzam a atmosfera.",
 "Satélite rochoso   /   Exosfera tênue\nA rotação sincronizada mantém a mesma face voltada para a Terra."};
 public static Vector3 Orbit(float turns,float a,float e){
 float m=2*Mathf.PI*Mathf.Repeat(turns,1),E=m;
 for(int j=0;j<5;j++)E-=(E-e*Mathf.Sin(E)-m)/(1-e*Mathf.Cos(E));
 return new Vector3(a*(Mathf.Cos(E)-e),0,-a*Mathf.Sqrt(1-e*e)*Mathf.Sin(E));}
 public string Values(int i)=>diameter[i]+" km     "+mass[i]+" kg\n"+gravity[i]+" m/s²     ~"+temp[i]+" °C\n"+hours[i]+" h de rotação\n"+(i==0?"Fotosfera":period[i]+(i==9?" dias em torno da Terra":" dias por volta"))+"\n"+distance[i]+" milhões de km do Sol";
 public string[] missions={"Os mundos rochosos","Gigantes do Sistema Solar","A dança da Terra","Além dos anéis","Sombras no espaço"};
 public string[] labs={"Estações do ano","Fases da Lua","Eclipse solar","Eclipse lunar","Rotação e translação","Gravidade","Diâmetros","Inclinação axial"};
 public string[] notes={"A inclinação da Terra muda a luz que chega a cada hemisfério ao longo do ano.","Da Terra, vemos uma parte diferente da face iluminada da Lua a cada fase.","A Lua passa entre o Sol e a Terra. Sua sombra cobre parte da superfície terrestre.","A Terra passa entre o Sol e a Lua, projetando sua sombra sobre a Lua.","A Terra gira sobre seu eixo enquanto completa uma volta ao redor do Sol em cerca de um ano.","A massa é a mesma. O peso varia com a gravidade.","Os diâmetros estão na mesma escala.","O traço atravessa os dois polos e mostra o eixo de rotação. O da Terra se inclina cerca de 23,4°."};
}}