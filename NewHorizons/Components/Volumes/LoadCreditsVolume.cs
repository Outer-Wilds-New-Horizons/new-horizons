using NewHorizons.External.Modules;
using OWML.Common;
using UnityEngine;


namespace NewHorizons.Components.Volumes
{
    internal class LoadCreditsVolume : BaseVolume
    {
        public GameOverModule gameOver;
        public DeathType? deathType;
        public IModBehaviour mod;

        public bool IsEnabled()
        {
            return enabled && (string.IsNullOrEmpty(gameOver.condition) || DialogueConditionManager.SharedInstance.GetConditionState(gameOver.condition));
        }

        public override void OnTriggerVolumeEntry(GameObject hitObj)
        {
            if (hitObj.CompareTag("PlayerDetector") && IsEnabled())
            {
                NHGameOverManager.Instance.StartGameOverSequence(gameOver, deathType, mod);
            }
        }

        public override void OnTriggerVolumeExit(GameObject hitObj) { }
    }
}
