using MelonLoader;
using UnityEngine;
using HarmonyLib;
using Il2Cpp;
using System;
using UnityEngine.XR;
using Il2CppHurricaneVR.Framework.Core;
using Il2CppHurricaneVR.Framework.Core.Grabbers;
using Il2CppHurricaneVR.Framework.Core.HandPoser;
using Il2CppHurricaneVR.Framework.Shared;
using Il2CppHurricaneVR.Framework.Weapons.Guns;
using System.Collections.Generic;
using MyTrueGear;
using Il2CppHurricaneVR.Framework.Weapons.Bow;

namespace SurvivalNation_TrueGear
{
    public class Mod : MelonMod
    {
        private static TrueGearMod _TrueGear;

        public override void OnInitializeMelon()
        {
            HarmonyLib.Harmony.CreateAndPatchAll(typeof(Mod));
            _TrueGear = new TrueGearMod();
            // MelonLogger.Msg("OnLateInitializeMelon");
        }

        public static KeyValuePair<float, float> GetEnemyDirection(Transform player, Transform enemy)
        {
            Vector3 toEnemy = enemy.position - player.position;
            toEnemy.y = 0; // 忽略垂直方向

            if (toEnemy == Vector3.zero)
                return new KeyValuePair<float, float>(0, 0); ; // 敌人与玩家重合时的处理

            Vector3 playerForward = player.forward;
            playerForward.y = 0;
            playerForward.Normalize();
            toEnemy.Normalize();
            // 计算顺时针角度（-180 到 180）
            float clockwiseAngle = Vector3.SignedAngle(playerForward, toEnemy, Vector3.up);
            // 转换为逆时针角度（0 到 360）
            float counterClockwiseAngle = (360 - clockwiseAngle) % 360;
            float verticalDifference = enemy.position.y - player.position.y;
            return new KeyValuePair<float, float>(counterClockwiseAngle, verticalDifference);
        }


        [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealth), "ApplyDamage")]
        private static void PlayerHealth_ApplyDamage_Postfix(PlayerHealth __instance, DamageInfo damageInfo)
        {
            if (__instance.playerModelsController.playerController != localPlayerController)
            {
                return;
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg(damageInfo.damage);
            // MelonLogger.Msg(damageInfo.damageType);
            if ( damageInfo.damageType == DamageType.Bleed || damageInfo.damageType == DamageType.AcidBurn)
            {
                // MelonLogger.Msg("OverTimeDamage");
                _TrueGear.Play("OverTimeDamage");
                return;
            }
            else if (damageInfo.damageType == DamageType.Hunger)
            {
                // MelonLogger.Msg("HungerDamage");
                _TrueGear.Play("HungerDamage");
                return;
            }
            else if (damageInfo.damageType == DamageType.Thirst)
            {
                // MelonLogger.Msg("ThirstDamage");
                _TrueGear.Play("ThirstDamage");
                return;
            }
            else if (damageInfo.damageType == DamageType.Poisoning)
            {
                // MelonLogger.Msg("PoisonDamage");
                _TrueGear.Play("PoisonDamage");
                return;
            }
            var angle = GetEnemyDirection(__instance.playerModelsController.transform, damageInfo.from);
            // MelonLogger.Msg(__instance.playerModelsController.transform.name);
            // MelonLogger.Msg(damageInfo.from.name);
            _TrueGear.PlayAngle("DefaultDamage",angle.Key,angle.Value);
            // MelonLogger.Msg($"Angle :{angle.Key}");
        }

        [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "PassOut")]
        private static void PlayerController_PassOut_Postfix(PlayerController __instance )
        {
            if (__instance.playerModelsController.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("PassOut");
        }

        [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "Died")]
        private static void PlayerController_Died_Postfix(PlayerController __instance)
        {
            if (__instance.playerModelsController.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("Died");
            _TrueGear.StopHeartBeat();
            _TrueGear.Play("PlayerDeath");
        }

        //[HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "Crouch")]
        //private static void PlayerController_Crouch_Postfix(PlayerController __instance)
        //{
        //    if (__instance.playerModelsController.playerController != localPlayerController)
        //    {
        //        return;
        //    }
        //    // MelonLogger.Msg("------------------------------------------------");
        //    // MelonLogger.Msg("Crouch");
        //    _TrueGear.Play("Crouch");
        //}

        private static PlayerController localPlayerController;
        [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "LoadLocalPlayer")]
        private static void PlayerController_LoadLocalPlayer_Postfix(PlayerController __instance)
        {
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("LoadLocalPlayer");
            localPlayerController = __instance;
            // MelonLogger.Msg(__instance.PlayerName);
        }

        private static bool lastToDominantHand = false;
        [HarmonyPostfix, HarmonyPatch(typeof(InventoryController), "EquipItem")]
        private static void InventoryController_EquipItem_Postfix(InventoryController __instance, ItemBehavior item, bool toDominantHand)
        {
            if (__instance.playerController != localPlayerController)
            {
                return;
            }
            lastToDominantHand = toDominantHand;
            shootTime = Time.time;
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("EquipItem");
            // MelonLogger.Msg(toDominantHand);
            if (isEquipmentSlot)
            {
                // MelonLogger.Msg("EquipmentSlotOutputItem");
                _TrueGear.Play("EquipmentSlotOutputItem");
            }
            else
            {
                // MelonLogger.Msg("BackSlotOutputItem");
                _TrueGear.Play("BackSlotOutputItem");
            }
            
        }


        [HarmonyPostfix, HarmonyPatch(typeof(InventoryController), "UnequipItem", new Type[] { typeof(bool), typeof(bool) })]
        private static void InventoryController_UnequipItem2_Postfix(InventoryController __instance, bool inDominantHand, bool shouldBeVisable)
        {
            if (__instance.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("UnequipItem2");
            _TrueGear.Play("BackSlotInputItem");
            // MelonLogger.Msg(inDominantHand);
            // MelonLogger.Msg(shouldBeVisable);
        }

        [HarmonyPostfix, HarmonyPatch(typeof(InventoryController), "DropItem")]
        private static void InventoryController_DropItem_Postfix(InventoryController __instance )
        {
            if (__instance.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("DropItem");
            _TrueGear.Play("BackSlotOutputItem");
        }


        [HarmonyPostfix, HarmonyPatch(typeof(PlayerHeartBeatingController), "UpdateLowHPSound")]
        private static void PlayerHeartBeatingController_UpdateLowHPSound_Postfix(PlayerHeartBeatingController __instance, bool isLowHp)
        {
            if (__instance.playerHealth.playerModelsController.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("UpdateLowHPSound");
            if (isLowHp)
            {
                // MelonLogger.Msg("StartHeartBeat");
                _TrueGear.StartHeartBeat();
            }
            else
            {
                // MelonLogger.Msg("StopHeartBeat");
                _TrueGear.StopHeartBeat();
            }
            // MelonLogger.Msg(isLowHp);
        }


        [HarmonyPostfix, HarmonyPatch(typeof(HVRGrabbable), "OnGrabbed")]
        private static void HVRGrabbable_OnGrabbed_Postfix(HVRGrabbable __instance, HVRGrabberBase grabber)
        {
            if(grabber.transform.parent.gameObject.GetComponent<PlayerController>() != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("OnGrabbed");
            if (__instance.IsLeftHandGrabbed)
            {
                // MelonLogger.Msg("LeftHandGrabItem");
                _TrueGear.Play("LeftHandGrabItem");
            }
            if (__instance.IsRightHandGrabbed)
            {
                // MelonLogger.Msg("RightHandGrabItem");
                _TrueGear.Play("RightHandGrabItem");
            }
            if(__instance.name.Contains("Magazine"))
            {
                if (__instance.IsLeftHandGrabbed || __instance.IsRightHandGrabbed)
                {
                    if (grabber.transform.parent.gameObject.GetComponent<PlayerController>().IsRightHandDominant)
                    {
                        // MelonLogger.Msg("LeftBellySlotOutputItem");
                        _TrueGear.Play("LeftBellySlotOutputItem");
                    }
                    else
                    {
                        // MelonLogger.Msg("RightBellySlotOutputItem");
                        _TrueGear.Play("RightBellySlotOutputItem");
                    }
                }
            }
            else if (__instance.name.Contains("QuiverArrow"))
            {
                if (__instance.IsLeftHandGrabbed || __instance.IsRightHandGrabbed)
                {
                    if (!grabber.transform.parent.gameObject.GetComponent<PlayerController>().IsRightHandDominant)
                    {
                        // MelonLogger.Msg("LeftBellySlotOutputItem");
                        _TrueGear.Play("LeftBellySlotOutputItem");
                    }
                    else
                    {
                        // MelonLogger.Msg("RightBellySlotOutputItem");
                        _TrueGear.Play("RightBellySlotOutputItem");
                    }
                }
            }
            // MelonLogger.Msg(__instance.GetInstanceID());
            // MelonLogger.Msg(__instance.IsLeftHandGrabbed);
            // MelonLogger.Msg(__instance.IsRightHandGrabbed);
            // MelonLogger.Msg(grabber.name);
            // MelonLogger.Msg(__instance.name);
        }

        [HarmonyPrefix, HarmonyPatch(typeof(HVRGrabbable), "OnReleased")]
        private static void HVRGrabbable_OnReleased_Prefix(HVRGrabbable __instance, HVRGrabberBase grabber)
        {
            try
            {
                if (grabber == null)
                {
                    return;
                }
                if (grabber.transform.parent.gameObject.GetComponent<PlayerController>() != localPlayerController)
                {
                    return;
                }
                // MelonLogger.Msg("------------------------------------------------");
                // MelonLogger.Msg("OnReleased");
                if (grabber.name.Contains("Left"))
                {
                    // MelonLogger.Msg("LeftHandReleaseItem");
                }
                else if (grabber.name.Contains("Right"))
                {
                    // MelonLogger.Msg("RightHandReleaseItem");
                }
                if (__instance.name.Contains("Magazine"))
                {
                    if (Time.time - spawnAmmoTime > 0.1f)
                    {
                        if (grabber.transform.parent.gameObject.GetComponent<PlayerController>().IsRightHandDominant)
                        {
                            // MelonLogger.Msg("LeftBellySlotInputItem");
                            _TrueGear.Play("LeftBellySlotInputItem");
                        }
                        else
                        {
                            // MelonLogger.Msg("RightBellySlotInputItem");
                            _TrueGear.Play("RightBellySlotInputItem");
                        }
                    }
                }
                else if(__instance.name.Contains("QuiverArrow"))
                {
                    if (!grabber.transform.parent.gameObject.GetComponent<PlayerController>().IsRightHandDominant)
                    {
                        // MelonLogger.Msg("LeftBellySlotInputItem");
                        _TrueGear.Play("LeftBellySlotInputItem");
                    }
                    else
                    {
                        // MelonLogger.Msg("RightBellySlotInputItem");
                        _TrueGear.Play("RightBellySlotInputItem");
                    }
                }
                

                // MelonLogger.Msg(__instance.name);
                // MelonLogger.Msg(grabber.name);
                // MelonLogger.Msg(grabber.transform.parent.gameObject.GetComponent<PlayerController>() == localPlayerController);
            }
            catch { }
            
        }

        private static float shootTime = 0;
        [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "Recoil")]
        private static void HVRGunBase_Recoil_Postfix(HVRGunBase __instance)
        {
            if (!__instance.player.IsLocalPlayer)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("Recoil");
            if (isTwoHandGun)
            {
                if (__instance.name.Contains("Shotgun"))
                {
                    // MelonLogger.Msg("LeftHandShotgunShoot");
                    // MelonLogger.Msg("RightHandShotgunShoot");
                    _TrueGear.Play("LeftHandShotgunShoot");
                    _TrueGear.Play("RightHandShotgunShoot");
                }
                else if (__instance.name.Contains("Rifle"))
                {
                    // MelonLogger.Msg("LeftHandRifleShoot");
                    // MelonLogger.Msg("RightHandRifleShoot");
                    _TrueGear.Play("LeftHandRifleShoot");
                    _TrueGear.Play("RightHandRifleShoot");
                }
                else
                {
                    // MelonLogger.Msg("LeftHandPistolShoot");
                    // MelonLogger.Msg("RightHandPistolShoot");
                    _TrueGear.Play("LeftHandPistolShoot");
                    _TrueGear.Play("RightHandPistolShoot");
                }
            }
            else if (isRightHandGun)
            {
                if (__instance.name.Contains("Shotgun"))
                {
                    // MelonLogger.Msg("RightHandShotgunShoot");
                    _TrueGear.Play("RightHandShotgunShoot");
                }
                else if (__instance.name.Contains("Rifle"))
                {
                    // MelonLogger.Msg("RightHandRifleShoot");
                    _TrueGear.Play("RightHandRifleShoot");
                }
                else
                {
                    // MelonLogger.Msg("RightHandPistolShoot");
                    _TrueGear.Play("RightHandPistolShoot");
                }
            }
            else
            {
                if (__instance.name.Contains("Shotgun"))
                {
                    // MelonLogger.Msg("LeftHandShotgunShoot");
                    _TrueGear.Play("LeftHandShotgunShoot");
                }
                else if (__instance.name.Contains("Rifle"))
                {
                    // MelonLogger.Msg("LeftHandRifleShoot");
                    _TrueGear.Play("LeftHandRifleShoot");
                }
                else
                {
                    // MelonLogger.Msg("LeftHandPistolShoot");
                    _TrueGear.Play("LeftHandPistolShoot");
                }
            }
            shootTime = Time.time;
            // MelonLogger.Msg(__instance.name);
            // MelonLogger.Msg(__instance.GetInstanceID());
            // MelonLogger.Msg(__instance.player.IsLocalPlayer);
            // MelonLogger.Msg(__instance.isLocalPlayerGun);
        }

        private static bool isRightHandGun = true;
        private static bool isTwoHandGun = false;
        [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "OnHandGrabbed")]
        private static void HVRGunBase_OnHandGrabbed_Postfix(HVRGunBase __instance, HVRHandGrabber hand)
        {
            if (!__instance.player.IsLocalPlayer)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("HVRGunBaseOnHandGrabbed");
            // MelonLogger.Msg(hand.HandSide);
            if (hand.HandSide == HVRHandSide.Left)
            {
                isRightHandGun = false;
            }
            else
            {
                isRightHandGun = true;
            }
            // MelonLogger.Msg(__instance.player.IsLocalPlayer);
            // MelonLogger.Msg(__instance.isLocalPlayerGun);
        }

        //[HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "OnHandReleased")]
        //private static void HVRGunBase_OnHandReleased_Postfix(HVRGunBase __instance, HVRHandGrabber arg0)
        //{
        //    // MelonLogger.Msg("------------------------------------------------");
        //    // MelonLogger.Msg("HVRGunBaseOnHandReleased");
        //    // MelonLogger.Msg(arg0.HandSide);
        //    // MelonLogger.Msg(__instance.player.IsLocalPlayer);
        //    // MelonLogger.Msg(__instance.isLocalPlayerGun);
        //}

        [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "OnStabilizerGrabbed")]
        private static void HVRGunBase_OnStabilizerGrabbed_Postfix(HVRGunBase __instance )
        {
            if (!__instance.player.IsLocalPlayer)
            {
                return;
            }
            isTwoHandGun = true;
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("HVRGunBaseOnStabilizerGrabbed");
            // MelonLogger.Msg(__instance.player.IsLocalPlayer);
            // MelonLogger.Msg(__instance.isLocalPlayerGun);
        }

        [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "OnStabilizerReleased")]
        private static void HVRGunBase_OnStabilizerReleased_Postfix(HVRGunBase __instance)
        {
            if (!__instance.player.IsLocalPlayer)
            {
                return;
            }
            isTwoHandGun = false;
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("HVRGunBaseOnStabilizerReleased");
            // MelonLogger.Msg(__instance.player.IsLocalPlayer);
            // MelonLogger.Msg(__instance.isLocalPlayerGun);
        }


        [HarmonyPostfix, HarmonyPatch(typeof(HandsHapticController), "SendHapticImpulse",new Type[] { typeof(InputDeviceCharacteristics), typeof(float), typeof(float) })]
        private static void HandsHapticController_SendHapticImpulse1_Postfix(InputDeviceCharacteristics inputDevice, float amplitude, float duration)
        {
            if ((amplitude == 0.4f && duration == 0.02f) || (amplitude == 0.1f && duration == 0.05f))
            {
                return; 
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("SendHapticImpulse1");
            if (inputDevice == InputDeviceCharacteristics.Left)
            {
                // MelonLogger.Msg("LeftHandHaptic");
                _TrueGear.Play("LeftHandHaptic");
            }
            else if (inputDevice == InputDeviceCharacteristics.Right)
            {
                // MelonLogger.Msg("RightHandHaptic");
                _TrueGear.Play("RightHandHaptic");
            }
            // MelonLogger.Msg(inputDevice);
            // MelonLogger.Msg(amplitude);
            // MelonLogger.Msg(duration);
        }



        [HarmonyPostfix, HarmonyPatch(typeof(WeaponBehavior), "Start")]
        private static void WeaponBehavior_Start_Postfix(WeaponBehavior __instance)
        {
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("Start");
            __instance.OnHit -= WeaponHit(__instance);
            __instance.OnHit += WeaponHit(__instance);
        }

        private static Action WeaponHit(WeaponBehavior __instance)
        {
            return () =>
            {
                if (__instance.playerController != localPlayerController)
                {
                    return;
                }
                // MelonLogger.Msg("------------------------------------------------");
                // MelonLogger.Msg("WeaponHit");
                if (__instance.isUsingBothHands)
                {
                    // MelonLogger.Msg("LeftHandMeleeHit");
                    // MelonLogger.Msg("RightHandMeleeHit");
                    _TrueGear.Play("LeftHandMeleeHit");
                    _TrueGear.Play("RightHandMeleeHit");
                }
                else if (lastToDominantHand == __instance.playerController.IsRightHandDominant)
                {
                    // MelonLogger.Msg("RightHandMeleeHit");
                    _TrueGear.Play("RightHandMeleeHit");
                }
                else
                {
                    // MelonLogger.Msg("LeftHandMeleeHit");
                    _TrueGear.Play("LeftHandMeleeHit");
                }
                // MelonLogger.Msg(__instance.isUsingBothHands);
                // MelonLogger.Msg(__instance.playerController.playerName);
                // MelonLogger.Msg(__instance.name);
                // MelonLogger.Msg(__instance.GetInstanceID());
            };
        }



        [HarmonyPostfix, HarmonyPatch(typeof(BackpackController), "OnEnable")]
        private static void BackpackController_OnEnable_Postfix(BackpackController __instance)
        {
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("OnEnable");
            __instance.OnItemAdd -= BackpackAddItem();
            __instance.OnItemAdd += BackpackAddItem();
        }

        [HarmonyPostfix, HarmonyPatch(typeof(BackpackController), "OnDisable")]
        private static void BackpackController_OnDisable_Postfix(BackpackController __instance)
        {
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("OnDisable");
            __instance.OnItemAdd -= BackpackAddItem();
        }

        private static Action<Item, int, RarityType, RewardModifiers> BackpackAddItem()
        {
            return (Item item, int i, RarityType modifiers, RewardModifiers rarity) =>
            {
                // MelonLogger.Msg("------------------------------------------------");
                // MelonLogger.Msg("BackpackAddItem");
                _TrueGear.Play("BackSlotInputItem");
                // MelonLogger.Msg(item.name);
                // MelonLogger.Msg(i);
                // MelonLogger.Msg(modifiers);
                // MelonLogger.Msg(rarity);
            };
        }

      

        [HarmonyPostfix, HarmonyPatch(typeof(ItemConsumer), "OnItemEffectApplied")]
        private static void ItemConsumer_OnItemEffectApplied_Postfix(ItemConsumer __instance)
        {
            if (__instance.inventoryController.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("OnItemEffectApplied");
            if (__instance.currentlyConsumed.name.Contains("ConsumableCanteen") || __instance.currentlyConsumed.name.Contains("SodaCan"))
            {
                // MelonLogger.Msg("Drink");
                _TrueGear.Play("Drink");
            }
            else
            {
                // MelonLogger.Msg("Eat");
                _TrueGear.Play("Eat");
            }
            // MelonLogger.Msg(__instance.currentlyConsumed.name);
            // MelonLogger.Msg(__instance.inventoryController.playerController.PlayerName);
        }



   

        [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealth), "Change")]
        private static void PlayerHealth_Change_Postfix(PlayerHealth __instance, float percent)
        {
            if (__instance.playerModelsController.playerController != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("Change");
            _TrueGear.Play("Healing");
            // MelonLogger.Msg(percent);
        }





        private static float spawnAmmoTime = 0;
        [HarmonyPostfix, HarmonyPatch(typeof(HVRMagazineSlotController), "SpawnAmmo")]
        private static void HVRMagazineSlotController_SpawnAmmo_Postfix(HVRMagazineSlotController __instance)
        {
            if (!__instance.hvrGun.player.IsLocalPlayer)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("SpawnAmmo");
            if (isRightHandGun)
            {
                // MelonLogger.Msg("RightHandInsertAmmo");
                _TrueGear.Play("RightHandInsertAmmo");
            }
            else
            {
                // MelonLogger.Msg("LeftHandInsertAmmo");
                _TrueGear.Play("LeftHandInsertAmmo");
            }
            spawnAmmoTime = Time.time;
        }


        [HarmonyPostfix, HarmonyPatch(typeof(HVRBowBase), "PlayStringSFX")]
        private static void HVRBowBase_PlayStringSFX_Postfix(HVRBowBase __instance, float nockDistance)
        {
            if (__instance.transform.parent.parent.gameObject.GetComponent<PlayerController>() != localPlayerController)
            {
                return;
            }
            if (nockDistance < 0.1f)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("PlayStringSFX");
            _TrueGear.Play("PullString");
            // MelonLogger.Msg(nockDistance);
        }

        private static bool isRightHandBow = true;
        [HarmonyPostfix, HarmonyPatch(typeof(HVRBowBase), "OnHandGrabbed")]
        private static void HVRBowBase_OnHandGrabbed_Postfix(HVRBowBase __instance, HVRHandGrabber hand)
        {
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("HVRBowBaseOnHandGrabbed");
            // MelonLogger.Msg(hand.HandSide);
            if (hand.HandSide == HVRHandSide.Left)
            {
                isRightHandBow = false;
            }
            else
            {
                isRightHandBow = true;
            }
        }

        [HarmonyPostfix, HarmonyPatch(typeof(HVRWenklyPhysicsBow), "ShootArrow" ,new Type[] { typeof(Vector3) })]
        private static void HVRWenklyPhysicsBow_ShootArrow1_Postfix(HVRWenklyPhysicsBow __instance)
        {
            if (__instance.Owner.gameObject.GetComponent<PlayerController>() != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("HVRWenklyPhysicsBowShootArrow1");
            if (isRightHandBow)
            {
                // MelonLogger.Msg("RightHandBowShoot");
                _TrueGear.Play("RightHandBowShoot");
            }
            else
            {
                // MelonLogger.Msg("LeftHandBowShoot");
                _TrueGear.Play("LeftHandBowShoot");
            }
        }



        [HarmonyPostfix, HarmonyPatch(typeof(Lighter), "TryLightUp")]
        private static void Lighter_TryLightUp_Postfix(Lighter __instance )
        {
            if (__instance.currentGrabber.transform.parent.gameObject.GetComponent<PlayerController>() != localPlayerController)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("TryLightUp");
            if (__instance.currentGrabber.HandSide == HVRHandSide.Left)
            {
                // MelonLogger.Msg("LeftHandHptic");
                _TrueGear.Play("LeftHandHptic");
            }
            else
            {
                // MelonLogger.Msg("RightHandHptic");
                _TrueGear.Play("RightHandHptic");
            }
            // MelonLogger.Msg(__instance.currentGrabber.HandSide);
            // MelonLogger.Msg(__instance.currentGrabber);
            
        }

        [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "EjectAmmo")]
        private static void HVRGunBase_EjectAmmo_Postfix(HVRGunBase __instance )
        {
            if (!__instance.Player.IsLocalPlayer)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("EjectAmmo");
            if (isRightHandGun)
            {
                // MelonLogger.Msg("RightHandEjectAmmo");
                _TrueGear.Play("RightHandEjectAmmo");
            }
            else
            {
                // MelonLogger.Msg("LeftHandEjectAmmo");
                _TrueGear.Play("LeftHandEjectAmmo");
            }
        }

        [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "TryChamberRound")]
        private static void HVRGunBase_TryChamberRound_Postfix(HVRGunBase __instance)
        {
            if (!__instance.Player.IsLocalPlayer)
            {
                return;
            }
            if (Time.time - shootTime < 0.1f)
            {
                return;
            }
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("TryChamberRound");
            if (isRightHandGun)
            {
                // MelonLogger.Msg("RightHandChamber");
                _TrueGear.Play("RightHandChamber");
            }
            else
            {
                // MelonLogger.Msg("LeftHandChamber");
                _TrueGear.Play("LeftHandChamber");
            }
            
        }

    

        private static bool isEquipmentSlot = false;

        [HarmonyPrefix, HarmonyPatch(typeof(EquipmentSlotButton), "ChooseWeapon")]
        private static void EquipmentSlotButton_ChooseWeapon_Prefix(EquipmentSlotButton __instance)
        {
            // MelonLogger.Msg("------------------------------------------------");
            // MelonLogger.Msg("ChooseWeapon");
            isEquipmentSlot = true;
        }

        

    }
}
