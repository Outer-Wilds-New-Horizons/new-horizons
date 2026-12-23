using NewHorizons.External.Modules.Volumes.VolumeInfos;
using Newtonsoft.Json;

namespace NewHorizons.External.Modules.Props.Dialogue
{
    [JsonObject]
    public class RemoteTriggerInfo : VolumeInfo
    {
        /// <summary>
        /// This condition must be met for the remote trigger volume to trigger.
        /// </summary>
        public string prereqCondition;
    }
}
