using UnityEngine;
using WeaponSystem.Receiver;
using WeaponSystem.Receiver.ReceiverFactory;

[CreateAssetMenu(fileName = "AutomaticReceiverFactory_SO", menuName = "Scriptable Objects/AutomaticReceiverFactory_SO")]
public class AutomaticReceiverFactory_SO : AReceiverFactory_SO
{
    public override IReceiver CreateReceiver()
    {
        //return new AutomaticReciever();
    }
}
