using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class ElectricalLoadVisual:MonoBehaviour {
 public ElectricalNetworkSimulation network;
 public Transform fan;
 public Light lamp;
 void Update(){if(!network)return;if(fan)fan.Rotate(0,0,-720*Time.deltaTime*Mathf.Clamp01(network.branches[1].Watts/Mathf.Max(1,network.branches[1].demandWatts)),Space.Self);if(lamp)lamp.intensity=2*Mathf.Clamp01(network.branches[0].Watts/Mathf.Max(1,network.branches[0].demandWatts));}
}
}
