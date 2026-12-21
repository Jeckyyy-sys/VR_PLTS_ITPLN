using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class ElectricalLoadVisual:MonoBehaviour {
 public ElectricalNetworkSimulation network;
 public Transform fan;
 public Light lamp;
 float Fraction(int index){
  if(!network || network.branches==null || index>=network.branches.Length)return 0;
  var b=network.branches[index];
  return b==null?0:Mathf.Clamp01(b.Watts/Mathf.Max(1,b.demandWatts));
 }
 void LateUpdate(){
  if(fan)fan.Rotate(0,0,-720*Time.deltaTime*Fraction(1),Space.Self);
  if(lamp)lamp.intensity=2*Fraction(0);
 }
}
}
