using BepInEx;
using R2API.Utils;
using RoR2.ContentManagement;
using RoR2.Skills;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using RoR2BepInExPack.GameAssetPaths.Version_1_39_0;

namespace SuppressSkillActivation
{
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
    [BepInPlugin(guid, modName, version)]
    public class SuppressSkillActivationPlugin : BaseUnityPlugin
    {
        public const string guid = "com." + teamName + "." + modName;
        public const string teamName = "RiskOfBrainrot";
        public const string modName = "SuppressSkillActivation";
        public const string version = "1.0.0";

        void Awake()
        {
            LoadAsync<SkillDef>(RoR2_Base_Mage.MageBodyWall_asset, SuppressSkillActivation);
            LoadAsync<SkillDef>(RoR2_Base_Captain.CallAirstrike_asset, SuppressSkillActivation);
            LoadAsync<SkillDef>(RoR2_Base_Captain.CallAirstrikeAlt_asset, SuppressSkillActivation);
            LoadAsync<SkillDef>(RoR2_Base_Engi.EngiHarpoons_asset, SuppressSkillActivation);
            On.EntityStates.Mage.Weapon.PrepWall.OnExit += PrepWall_OnExit;
            On.EntityStates.Engi.EngiMissilePainter.Fire.FireMissile += Fire_FireMissile;
            On.EntityStates.Captain.Weapon.CallAirstrikeBase.OnEnter += CallAirstrikeBase_OnEnter;
        }

        static void SuppressSkillActivation(SkillDef skill)
        {
            skill.suppressSkillActivation = false;
        }

        private void CallAirstrikeBase_OnEnter(On.EntityStates.Captain.Weapon.CallAirstrikeBase.orig_OnEnter orig, EntityStates.Captain.Weapon.CallAirstrikeBase self)
        {
            orig(self);
            self.characterBody.OnSkillActivated(self.skillLocator.utility);
        }

        private void Fire_FireMissile(On.EntityStates.Engi.EngiMissilePainter.Fire.orig_FireMissile orig, EntityStates.Engi.EngiMissilePainter.Fire self, RoR2.HurtBox target, Vector3 position)
        {
            orig(self, target, position);
            self.characterBody.OnSkillActivated(self.skillLocator.utility);
        }

        private void PrepWall_OnExit(On.EntityStates.Mage.Weapon.PrepWall.orig_OnExit orig, EntityStates.Mage.Weapon.PrepWall self)
        {
            orig(self);
            if (self.goodPlacement)
            {
                self.characterBody.OnSkillActivated(self.skillLocator.utility);
            }
        }

        public static AssetReferenceT<T> LoadAsync<T>(string guid, Action<T> callback) where T : UnityEngine.Object
        {
            void onCompleted(AsyncOperationHandle<T> handle)
            {
                if (!(handle.Result is T) || handle.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"Failed to load asset [{handle.DebugName}] : {handle.OperationException}");
                    return;
                }

                callback(handle.Result);
            }

            AssetReferenceT<T> ref1 = new AssetReferenceT<T>(guid);
            AsyncOperationHandle<T> handle = AssetAsyncReferenceManager<T>.LoadAsset(ref1);

            if (callback == null)
            {
                return ref1;
            }

            if (handle.IsDone)
            {
                onCompleted(handle);
                return ref1;
            }

            handle.Completed += onCompleted;
            return ref1;
        }
    }
}
