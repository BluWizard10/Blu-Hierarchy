using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
#if VRC_SDK_VRCSDK3 // Prevent breaking script if VRC SDK does not exist in the project.
using VRC.SDK3.Dynamics.PhysBone.Components;
using VRC.SDK3.Dynamics.Contact.Components;
#endif

namespace BluWizard.Hierarchy
{
    internal static class ComponentIcons
    {
        private static readonly Dictionary<Type, Texture2D> s_CustomComponentIcons = new Dictionary<Type, Texture2D>();

        private struct IconEntry
        {
            public Texture2D dark;
            public Texture2D light;
            public bool isUdonSharp;
            public bool isPhysBoneCollider;
            public bool isContactReceiver;
            public bool isContactSender;
        }

        private static readonly Dictionary<Type, IconEntry> s_IconByType = new Dictionary<Type, IconEntry>();
        private static readonly Dictionary<MonoScript, Texture2D> s_UdonSharpIconByScript = new Dictionary<MonoScript, Texture2D>();
        private static readonly Dictionary<MonoScript, string> s_UdonSharpTooltipByScript = new Dictionary<MonoScript, string>();
        private static readonly Dictionary<Type, string> s_NicifiedNameByType = new Dictionary<Type, string>();

        private static bool s_PbcIconsLoaded;
        private static Texture2D s_PbcPlaneDark, s_PbcPlaneLight, s_PbcSphereDark, s_PbcSphereLight;
        private static bool s_CrIconsLoaded;
        private static Texture2D s_CrSphereDark, s_CrSphereLight, s_CrBoxDark, s_CrBoxLight;
        private static bool s_CsIconsLoaded;
        private static Texture2D s_CsSphereDark, s_CsSphereLight, s_CsBoxDark, s_CsBoxLight;

        private static readonly List<Component> s_ComponentBuffer = new List<Component>(16);
        private static readonly List<Type> s_TypeBuffer = new List<Type>(16);
        private static readonly List<int> s_GroupFirstBuffer = new List<int>(16);
        private static readonly List<int> s_GroupExtraBuffer = new List<int>(16);
        private static readonly List<float> s_CollapsedXBuffer = new List<float>(16);
        private static readonly GUIContent s_ScratchIconContent = new GUIContent();
        private static readonly GUIContent s_ScratchNameContent = new GUIContent();
        private static readonly GUIContent s_ScratchBadgeContent = new GUIContent();
        private static readonly GUIStyle s_IconOnlyStyle = new GUIStyle { imagePosition = ImagePosition.ImageOnly };
        private static readonly string[] s_BadgeTextCache = new string[32];
        private static GUIStyle s_BadgeStyle;
        public static bool ShouldDrawIconsNow => !EditorApplication.isPlaying || Settings.ShowIconsInPlayMode;

        public static void SetCustomIcon(Type componentType, Texture2D icon)
        {
            s_CustomComponentIcons[componentType] = icon;
        }

        public static Texture2D GetCustomIcon(Type componentType)
        {
            s_CustomComponentIcons.TryGetValue(componentType, out Texture2D icon);
            return icon;
        }

        private static IconEntry BuildIconEntry(Type t)
        {
            var entry = new IconEntry();
            string typeName = t.Name;

            // UdonSharp (base-type match) must be detected first so subclasses route to the MonoScript path.
            if (typeName == "UdonSharpBehaviour" || (t.BaseType != null && t.BaseType.Name == "UdonSharpBehaviour"))
            {
                entry.isUdonSharp = true;
                return entry;
            }

            switch (typeName)
            {
                /// <summary>
                /// VRChat Avatars SDK
                /// </summary>
                case "VRCAvatarDescriptor":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcAvatarDescriptor");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcAvatarDescriptor_L");
                    return entry;
                case "VRCPerPlatformOverrides":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPerPlatformOverrides");
                    entry.light = entry.dark;
                    return entry;
                case "VRCHeadChop":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcHeadChop");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcHeadChop_L");
                    return entry;
                case "VRCImpostorSettings":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcImpostorSettings");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcImpostorSettings_L");
                    return entry;
                case "VRCImpostorEnvironment":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcImpostorSettings");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcImpostorSettings_L");
                    return entry;
                case "VRCRaycast":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcRaycast");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcRaycast_L");
                    return entry;

                /// <summary>
                /// VRChat Worlds SDK
                /// </summary>
                case "VRCSceneDescriptor":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcSceneDescriptor");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcSceneDescriptor_L");
                    return entry;
                case "UdonBehaviour":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcUdonBehaviour");
                    entry.light = entry.dark;
                    return entry;
                case "VRCPickup":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPickup");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPickup_L");
                    return entry;
                case "VRCMirrorReflection":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcMirrorReflection");
                    entry.light = entry.dark;
                    return entry;
                case "VRCStation":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcStation");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcStation_L");
                    return entry;
                case "VRCObjectSync":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcObjectSync");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcObjectSync_L");
                    return entry;
                case "VRCObjectPool":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcObjectPool");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcObjectPool_L");
                    return entry;
                case "VRCPortalMarker":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPortalMarker");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPortalMarker_L");
                    return entry;
                case "VRCAvatarPedestal":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcAvatarPedestal");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcAvatarPedestal_L");
                    return entry;
                case "VRCAVProVideoPlayer":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcAVProVideoPlayer");
                    entry.light = entry.dark;
                    return entry;
                case "VRCAVProVideoScreen":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcAVProVideoScreen");
                    entry.light = entry.dark;
                    return entry;
                case "VRCAVProVideoSpeaker":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcAVProVideoSpeaker");
                    entry.light = entry.dark;
                    return entry;
                case "VRCUiShape":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcUiShape");
                    entry.light = entry.dark;
                    return entry;
                case "VRCUnityVideoPlayer":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcUnityVideoPlayer");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcUnityVideoPlayer_L");
                    return entry;
                case "VRCUrlInputField":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcURLInputField");
                    entry.light = entry.dark;
                    return entry;
                case "VRCCameraDollyAnimation":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcCameraDollyAnimation");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcCameraDollyAnimation_L");
                    return entry;
                case "VRCCameraDollyPath":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcCameraDollyPath");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcCameraDollyAnimation_L");
                    return entry;
                case "VRCCameraDollyPathPoint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcCameraDollyPoint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcCameraDollyPoint_L");
                    return entry;
                case "VRCBillboard":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcBillboard");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcBillboard_L");
                    return entry;
                case "VRCVelocityTracker":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcVelocityTracker");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcVelocityTracker_L");
                    return entry;
                case "VRCPlacementZone":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPlacementZone");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPlacementZone_L");
                    return entry;

                /// <summary>
                /// VRChat Base SDK
                /// </summary>
                case "PipelineManager":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPipelineManager");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPipelineManager_L");
                    return entry;
                case "VRCPhysBone":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPhysBone");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPhysBone_L");
                    return entry;
                case "VRCPhysBoneRoot":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPhysBoneRoot");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPhysBoneRoot_L");
                    return entry;
#if VRC_SDK_VRCSDK3
                case "VRCPhysBoneCollider":
                    entry.isPhysBoneCollider = true;
                    return entry;
                case "VRCContactReceiver":
                    entry.isContactReceiver = true;
                    return entry;
                case "VRCContactSender":
                    entry.isContactSender = true;
                    return entry;
#else
                case "VRCPhysBoneCollider":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPhysBoneCollider");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPhysBoneCollider_L");
                    return entry;
                case "VRCContactReceiver":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcContactReceiver");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcContactReceiver_L");
                    return entry;
                case "VRCContactSender":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcContactSender");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcContactSender_L");
                    return entry;
#endif
                case "VRCParentConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcParentConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcParentConstraint_L");
                    return entry;
                case "VRCPositionConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcPositionConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcPositionConstraint_L");
                    return entry;
                case "VRCRotationConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcRotationConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcRotationConstraint_L");
                    return entry;
                case "VRCScaleConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcScaleConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcScaleConstraint_L");
                    return entry;
                case "VRCAimConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcAimConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcAimConstraint_L");
                    return entry;
                case "VRCLookAtConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcLookAtConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcLookAtConstraint_L");
                    return entry;
                case "VRCSpatialAudioSource":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrcSpatialAudioSource");
                    entry.light = Resources.Load<Texture2D>("Icons/vrcSpatialAudioSource_L");
                    return entry;

                /// <summary>
                /// Third-Party Utilities
                /// </summary>
                
                // VRCFury
                case "VRCFury":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFury");
                    entry.light = entry.dark;
                    return entry;
                case "VRCFuryComponent":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFury");
                    entry.light = entry.dark;
                    return entry;
                case "VRCFuryGlobalCollider":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFuryGlobalCollider");
                    entry.light = Resources.Load<Texture2D>("Icons/VRCFuryGlobalCollider_L");
                    return entry;
                case "VRCFuryHapticPlug":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFurySPSPlug");
                    entry.light = Resources.Load<Texture2D>("Icons/VRCFurySPSPlug_L");
                    return entry;
                case "VRCFuryHapticSocket":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFurySPSSocket");
                    entry.light = entry.dark;
                    return entry;
                case "VRCFuryHapticTouchReceiver":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFuryHapticReceiver");
                    entry.light = Resources.Load<Texture2D>("Icons/VRCFuryHapticReceiver_L");
                    return entry;
                case "VRCFuryHapticTouchSender":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFuryHapticSender");
                    entry.light = Resources.Load<Texture2D>("Icons/VRCFuryHapticSender_L");
                    return entry;
                case "VRCFuryDebugInfo":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFuryDebugInfo");
                    entry.light = entry.dark;
                    return entry;
                case "VRCFuryTest":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFuryDebugInfo");
                    entry.light = entry.dark;
                    return entry;
                case "UdonDiInjectField":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFury");
                    entry.light = entry.dark;
                    return entry;
                case "UdonDiRegister":
                    entry.dark = Resources.Load<Texture2D>("Icons/VRCFury");
                    entry.light = entry.dark;
                    return entry;

                // Bakery
                case "BakeryPointLight":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryPointLight");
                    entry.light = entry.dark;
                    return entry;
                case "BakeryLightMesh":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryLightMesh");
                    entry.light = entry.dark;
                    return entry;
                case "BakeryDirectLight":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryDirectLight");
                    entry.light = entry.dark;
                    return entry;
                case "BakerySkyLight":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryDirectLight");
                    entry.light = entry.dark;
                    return entry;
                case "BakeryLightmapGroupSelector":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryGeneric");
                    entry.light = entry.dark;
                    return entry;
                case "BakeryLightmappedPrefab":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryGeneric");
                    entry.light = entry.dark;
                    return entry;
                case "BakeryPackAsSingleSquare":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryGeneric");
                    entry.light = entry.dark;
                    return entry;
                case "BakerySector":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryGeneric");
                    entry.light = entry.dark;
                    return entry;
                case "BakeryVolume":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryVolume");
                    entry.light = entry.dark;
                    return entry;
                case "ftLightmapsStorage":
                    entry.dark = Resources.Load<Texture2D>("Icons/bakeryGeneric");
                    entry.light = entry.dark;
                    return entry;

                // d4rk Optimizer
                case "d4rkAvatarOptimizer":
                    entry.dark = Resources.Load<Texture2D>("Icons/d4rkAvatarOptimizer");
                    entry.light = entry.dark;
                    return entry;

                // Gesture Manager
                case "GestureManager":
                    entry.dark = Resources.Load<Texture2D>("Icons/gestureManager");
                    entry.light = Resources.Load<Texture2D>("Icons/gestureManager_L");
                    return entry;
                
                // FaceEmo
                case "FaceEmoLauncherComponent":
                    entry.dark = Resources.Load<Texture2D>("Icons/FaceEmo");
                    entry.light = Resources.Load<Texture2D>("Icons/FaceEmo_L");
                    return entry;
                case "BlinkDisabler":
                    entry.dark = Resources.Load<Texture2D>("Icons/FaceEmo");
                    entry.light = Resources.Load<Texture2D>("Icons/FaceEmo_L");
                    return entry;
                case "TrackingControlDisabler":
                    entry.dark = Resources.Load<Texture2D>("Icons/FaceEmo");
                    entry.light = Resources.Load<Texture2D>("Icons/FaceEmo_L");
                    return entry;
                case "MenuRepositoryComponent":
                    entry.dark = Resources.Load<Texture2D>("Icons/FaceEmo");
                    entry.light = Resources.Load<Texture2D>("Icons/FaceEmo_L");
                    return entry;
                case "MenuRepositoryTestComponent":
                    entry.dark = Resources.Load<Texture2D>("Icons/FaceEmo");
                    entry.light = Resources.Load<Texture2D>("Icons/FaceEmo_L");
                    return entry;
                case "RestorationCheckpoint":
                    entry.dark = Resources.Load<Texture2D>("Icons/FaceEmo");
                    entry.light = Resources.Load<Texture2D>("Icons/FaceEmo_L");
                    return entry;

                /// <summary>
                /// Other Component Types
                /// </summary>
                
                // VRM
                case "VRMMeta":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrmMeta");
                    entry.light = Resources.Load<Texture2D>("Icons/vrmMeta_L");
                    return entry;
                case "VRMBlendShapeProxy":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrmBlendShapeProxy");
                    entry.light = Resources.Load<Texture2D>("Icons/vrmBlendShapeProxy_L");
                    return entry;
                case "VRMSpringBone":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrmSpringBone");
                    entry.light = Resources.Load<Texture2D>("Icons/vrmSpringBone_L");
                    return entry;
                case "VRMSpringBoneColliderGroup":
                    entry.dark = Resources.Load<Texture2D>("Icons/vrmSpringBoneColliderGroup");
                    entry.light = Resources.Load<Texture2D>("Icons/vrmSpringBoneColliderGroup_L");
                    return entry;

                // The infamous AWFUL-performing Dynamic Bone
                case "DynamicBone":
                    entry.dark = Resources.Load<Texture2D>("Icons/dynamicBone");
                    entry.light = Resources.Load<Texture2D>("Icons/dynamicBone_L");
                    return entry;
                case "DynamicBoneCollider":
                    entry.dark = Resources.Load<Texture2D>("Icons/dynamicBoneCollider");
                    entry.light = Resources.Load<Texture2D>("Icons/dynamicBoneCollider_L");
                    return entry;
                case "DynamicBoneColliderBase":
                    entry.dark = Resources.Load<Texture2D>("Icons/dynamicBoneCollider");
                    entry.light = Resources.Load<Texture2D>("Icons/dynamicBoneCollider_L");
                    return entry;
                case "DynamicBonePlaneCollider":
                    entry.dark = Resources.Load<Texture2D>("Icons/dynamicBonePlaneCollider");
                    entry.light = Resources.Load<Texture2D>("Icons/dynamicBonePlaneCollider_L");
                    return entry;
                
                // Known Resonite Components
                case "ResoniteBipedAvatarDescriptor":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "AvatarSetupTracker":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "AudioSourceConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "BoxColliderConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "CapsuleColliderConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "MeshColliderConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "SphereColliderConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "AnimatorConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "LightConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "MeshRendererConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "ParticleSystemConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "ReflectionProbeConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "SkinnedMeshRendererConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "TextRendererConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "PoiyomiConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "MToonConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "TestInvertConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "TestPanningConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "StandardConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "StandardSpecularConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "PanoramicSkyboxConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "ProceduralSkyboxConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "UnlitConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                case "UnlitTransparentConverter":
                    entry.dark = Resources.Load<Texture2D>("Icons/ydmResoniteComponent");
                    entry.light = Resources.Load<Texture2D>("icons/ydmResoniteComponent_L");
                    return entry;
                
                // Known BasisVR Components
                case "BasisAvatar":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisAvatar");
                    entry.light = entry.dark;
                    return entry;
                case "BasisScene":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisScene");
                    entry.light = entry.dark;
                    return entry;
                case "BasisProp":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisProp");
                    entry.light = entry.dark;
                    return entry;
                case "JiggleRig":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisJiggleRig");
                    entry.light = entry.dark;
                    return entry;
                case "BasisAuthoredMotion":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisAuthoredMotion");
                    entry.light = entry.dark;
                    return entry;
                case "BasisParentConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisParentConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/basisParentConstraint_L");
                    return entry;
                case "BasisPositionConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisPositionConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/basisPositionConstraint_L");
                    return entry;
                case "BasisRotationConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisRotationConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/basisRotationConstraint_L");
                    return entry;
                case "BasisScaleConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisScaleConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/basisScaleConstraint_L");
                    return entry;
                case "BasisAimConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisAimConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/basisAimConstraint_L");
                    return entry;
                case "BasisLookAtConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLookAtConstraint");
                    entry.light = Resources.Load<Texture2D>("Icons/basisLookAtConstraint_L");
                    return entry;
                case "BasisBlendConstraint":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisBlendConstraint");
                    entry.light = entry.dark;
                    return entry;
                case "BasisChainIK":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisChainIK");
                    entry.light = Resources.Load<Texture2D>("Icons/basisChainIK_L");
                    return entry;
                case "BasisAvatarPedestal":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisAvatarPedestal");
                    entry.light = entry.dark;
                    return entry;
                case "BasisDampedTransform":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMultiReferential":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisOverrideTransform":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisTwistChain":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisTwistCorrection":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisTwoBoneIK":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMediaPlayer":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisMediaPlayer");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMediaPlayerAudio":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisMediaAudio");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMediaPlayerDiagnostics":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMediaPlayerNetworking":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisLogo");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMediaPlayerPlaylist":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisMediaPlayer");
                    entry.light = entry.dark;
                    return entry;
                case "BasisMediaPlayerStreaming":
                    entry.dark = Resources.Load<Texture2D>("Icons/basisMediaPlayer");
                    entry.light = entry.dark;
                    return entry;
            }

            return entry;
        }

        private static IconEntry GetIconEntry(Type t)
        {
            if (s_IconByType.TryGetValue(t, out var entry)) return entry;
            entry = BuildIconEntry(t);
            s_IconByType[t] = entry;
            return entry;
        }

        private static void EnsurePhysBoneColliderIcons()
        {
            if (s_PbcIconsLoaded) return;
            s_PbcPlaneDark = Resources.Load<Texture2D>("Icons/vrcPhysBoneColliderPlane");
            s_PbcPlaneLight = Resources.Load<Texture2D>("Icons/vrcPhysBoneColliderPlane_L");
            s_PbcSphereDark = Resources.Load<Texture2D>("Icons/vrcPhysBoneCollider");
            s_PbcSphereLight = Resources.Load<Texture2D>("Icons/vrcPhysBoneCollider_L");
            s_PbcIconsLoaded = true;
        }

        private static void EnsureContactReceiverIcons()
        {
            if (s_CrIconsLoaded) return;
            s_CrSphereDark = Resources.Load<Texture2D>("Icons/vrcContactReceiver");
            s_CrSphereLight = Resources.Load<Texture2D>("Icons/vrcContactReceiver_L");
            s_CrBoxDark = Resources.Load<Texture2D>("Icons/vrcContactReceiverBox");
            s_CrBoxLight = Resources.Load<Texture2D>("Icons/vrcContactReceiverBox_L");
            s_CrIconsLoaded = true;
        }

        private static void EnsureContactSenderIcons()
        {
            if (s_CsIconsLoaded) return;
            s_CsSphereDark = Resources.Load<Texture2D>("Icons/vrcContactSender");
            s_CsSphereLight = Resources.Load<Texture2D>("Icons/vrcContactSender_L");
            s_CsBoxDark = Resources.Load<Texture2D>("Icons/vrcContactSenderBox");
            s_CsBoxLight = Resources.Load<Texture2D>("Icons/vrcContactSenderBox_L");
            s_CsIconsLoaded = true;
        }

        /// <summary>
        /// This Resolver has to make sure UdonSharpBehaviour components render correctly if the script
        /// doesn't supply it's own icon. VRChat has a very cursed way of managing UdonSharpBehaviours
        /// so this is my way of handling that.
        /// </summary>
        private static Texture2D ResolveUdonSharpIcon(MonoBehaviour mb, bool showTooltip, ref string tooltip)
        {
            var monoScript = MonoScript.FromMonoBehaviour(mb);
            if (monoScript == null) return Resources.Load<Texture2D>("Icons/vrcUdonSharpBehaviour");

            if (!s_UdonSharpIconByScript.TryGetValue(monoScript, out var icon))
            {
                var gc = EditorGUIUtility.ObjectContent(monoScript, typeof(MonoScript));
                var candidate = gc.image as Texture2D;
                icon = EditorUtil.IsDefaultCSharpScriptIcon(candidate) ? null : candidate;
                s_UdonSharpIconByScript[monoScript] = icon;
            }

            if (showTooltip)
            {
                if (!s_UdonSharpTooltipByScript.TryGetValue(monoScript, out var tip))
                {
                    var cls = monoScript.GetClass();
                    string className = cls != null ? cls.Name : monoScript.name;
                    tip = $"Udon Sharp Behaviour ({className})";
                    s_UdonSharpTooltipByScript[monoScript] = tip;
                }
                tooltip = tip;
            }

            return icon != null ? icon : Resources.Load<Texture2D>("Icons/vrcUdonSharpBehaviour");
        }

        /// <summary>
        /// This portion switches the Icon for specific VRChat SDK Components to reflect the shape their
        /// component reflects, such as Phys Bone Colliders and Contact Senders/Receivers.
        /// 
        /// If the VRChat SDK is not present, this Resolver will simply do nothing.
        /// </summary>
        private static Texture2D ResolveIconForComponent(Component component, Type t, bool isDarkTheme, ref string tooltip)
        {
            var entry = GetIconEntry(t);

            if (entry.isUdonSharp)
            {
                var mb = component as MonoBehaviour;
                if (mb != null) return ResolveUdonSharpIcon(mb, Settings.ShowTooltips, ref tooltip);
                return Resources.Load<Texture2D>("Icons/vrcUdonSharpBehaviour");
            }

#if VRC_SDK_VRCSDK3
            if (entry.isPhysBoneCollider)
            {
                EnsurePhysBoneColliderIcons();
                var physBoneCollider = component as VRCPhysBoneCollider;
                if (physBoneCollider != null)
                {
                    switch (physBoneCollider.shapeType)
                    {
                        case VRC.Dynamics.VRCPhysBoneColliderBase.ShapeType.Plane:
                            return isDarkTheme ? s_PbcPlaneDark : s_PbcPlaneLight;
                        case VRC.Dynamics.VRCPhysBoneColliderBase.ShapeType.Sphere:
                        case VRC.Dynamics.VRCPhysBoneColliderBase.ShapeType.Capsule:
                            return isDarkTheme ? s_PbcSphereDark : s_PbcSphereLight;
                    }
                }
            }

            if (entry.isContactReceiver)
            {
                EnsureContactReceiverIcons();
                var contactReceiver = component as VRCContactReceiver;
                if (contactReceiver != null)
                {
                    switch (contactReceiver.shapeType)
                    {
                        case VRC.Dynamics.ContactBase.ShapeType.Sphere:
                        case VRC.Dynamics.ContactBase.ShapeType.Capsule:
                            return isDarkTheme ? s_CrSphereDark : s_CrSphereLight;
#if BLU_VRC_CONTACT_BOX
                        case VRC.Dynamics.ContactBase.ShapeType.Box:
                            return isDarkTheme ? s_CrBoxDark : s_CrBoxLight;
#endif
                    }
                }
            }

            if (entry.isContactSender)
            {
                EnsureContactSenderIcons();
                var contactSender = component as VRCContactSender;
                if (contactSender != null)
                {
                    switch (contactSender.shapeType)
                    {
                        case VRC.Dynamics.ContactBase.ShapeType.Sphere:
                        case VRC.Dynamics.ContactBase.ShapeType.Capsule:
                            return isDarkTheme ? s_CsSphereDark : s_CsSphereLight;
#if BLU_VRC_CONTACT_BOX
                        case VRC.Dynamics.ContactBase.ShapeType.Box:
                            return isDarkTheme ? s_CsBoxDark : s_CsBoxLight;
#endif
                    }
                }
            }
#endif

            if (entry.dark != null || entry.light != null)
            {
                return isDarkTheme ? entry.dark : entry.light;
            }

            var custom = GetCustomIcon(t);
            if (custom != null) return custom;

            var iconContent = EditorGUIUtility.ObjectContent(component, t);
            return iconContent.image as Texture2D;
        }

        private static string GetNicifiedTypeName(Type t)
        {
            if (s_NicifiedNameByType.TryGetValue(t, out var name)) return name;
            name = ObjectNames.NicifyVariableName(t.Name);
            s_NicifiedNameByType[t] = name;
            return name;
        }

        // Created on first use: EditorStyles is only safe to touch during GUI.
        private static GUIStyle BadgeStyle
        {
            get
            {
                if (s_BadgeStyle == null)
                {
                    s_BadgeStyle = new GUIStyle(EditorStyles.miniLabel)
                    {
                        alignment = TextAnchor.MiddleLeft,
                        fontStyle = FontStyle.Bold,
                        padding = new RectOffset(1, 0, 0, 0),
                        margin = new RectOffset(0, 0, 0, 0),
                    };
                }
                return s_BadgeStyle;
            }
        }

        private static string GetBadgeText(int extraCount)
        {
            if (extraCount >= s_BadgeTextCache.Length) return "+" + extraCount;
            return s_BadgeTextCache[extraCount] ?? (s_BadgeTextCache[extraCount] = "+" + extraCount);
        }

        private static float PrepareBadge(int extraCount)
        {
            s_ScratchBadgeContent.text = GetBadgeText(extraCount);
            return BadgeStyle.CalcSize(s_ScratchBadgeContent).x;
        }

        private static bool BuildGroups()
        {
            s_GroupFirstBuffer.Clear();
            s_GroupExtraBuffer.Clear();
            bool hasDuplicates = false;
            int count = s_TypeBuffer.Count;

            for (int i = 0; i < count; i++)
            {
                Type t = s_TypeBuffer[i];
                int first = i;
                for (int j = 0; j < i; j++)
                {
                    if (s_TypeBuffer[j] == t) { first = j; break; }
                }

                s_GroupFirstBuffer.Add(first);
                s_GroupExtraBuffer.Add(0);

                if (first != i)
                {
                    s_GroupExtraBuffer[first]++;
                    hasDuplicates = true;
                }
            }

            return hasDuplicates;
        }

        public static void Draw(GameObject go, Rect selectionRect, float toggleOffset, bool drawIconsNow)
        {
            float iconSize = 16f;
            float currentX = selectionRect.xMax - iconSize - toggleOffset;
            bool isDarkTheme = EditorGUIUtility.isProSkin;

            // ---------- LAYER NAME PROCESS ----------
            currentX = Layers.Draw(go, selectionRect, currentX, iconSize, isDarkTheme);

            // ---------- COMPONENT ICON PROCESS ----------
            GUIStyle labelStyle = EditorStyles.label;
            s_ScratchNameContent.text = go.name;
            float nameWidth = labelStyle.CalcSize(s_ScratchNameContent).x;
            float minX = selectionRect.x + nameWidth + 8f;
            minX = Tags.GetFadeBoundary(go, selectionRect, nameWidth, minX);
            float fadeThreshold = minX + 16f;

            // Control Missing Scripts Process
            int missingCount;
            missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);

            if (missingCount > 0)
            {
                GUIContent warn = EditorGUIUtility.IconContent("console.warnicon");
                Rect missRect = new Rect(currentX, selectionRect.y, iconSize, iconSize);

                if (currentX >= minX)
                {
                    float alpha = 1f;
                    if (currentX < fadeThreshold) alpha = Mathf.InverseLerp(minX, fadeThreshold, currentX);

                    s_ScratchIconContent.image = warn.image;
                    s_ScratchIconContent.tooltip = $"Missing Script(s): {missingCount}";

                    Color prev = GUI.color;
                    GUI.color = new Color(prev.r, prev.g, prev.b, alpha);
                    GUI.Label(missRect, s_ScratchIconContent);
                    GUI.color = prev;
                    currentX -= iconSize + 2;
                }
            }

            // If we're not drawing icons now, skip component icons but keep missing script icon above.
            if (!drawIconsNow) return;

            // Early exit the entire draw in play mode when icons are disabled
            if (EditorApplication.isPlaying && !Settings.ShowIconsInPlayMode) return;

            bool showTooltips = Settings.ShowTooltips;
            bool showHidden = Settings.ShowHiddenComponents;
            bool showTransform = Settings.ShowTransformIcon;

            go.GetComponents(s_ComponentBuffer);

            // Keep only components that get an icon, so grouping counts exactly what's shown.
            s_TypeBuffer.Clear();
            for (int i = 0; i < s_ComponentBuffer.Count; )
            {
                Component c = s_ComponentBuffer[i];
                if (c == null
                    || (!showHidden && (c.hideFlags & HideFlags.HideInInspector) != 0)
                    || (c is Transform && !showTransform))
                {
                    s_ComponentBuffer.RemoveAt(i);
                    continue;
                }
                s_TypeBuffer.Add(c.GetType());
                i++;
            }

            int count = s_ComponentBuffer.Count;
            float slotStep = iconSize + 2;

            // Group Duplicate Components: components of the same type collapse into one icon with a "+N" badge, placed where the first of them sits. Hovering or selecting the row slides them back out to their true positions. Expansion goes from 0 (collapsed) to 1 (expanded).
            bool hasGroups = Settings.GroupDuplicateComponents && BuildGroups();
            float expansion = hasGroups ? RowHover.Expansion(go, selectionRect, Selection.Contains(go)) : 1f;

            // Collapsed layout: each group takes one slot plus its badge, and the rest of the group tucks behind its first icon.
            if (hasGroups)
            {
                s_CollapsedXBuffer.Clear();
                float x = currentX;
                for (int i = 0; i < count; i++)
                {
                    int first = s_GroupFirstBuffer[i];
                    if (first != i)
                    {
                        s_CollapsedXBuffer.Add(s_CollapsedXBuffer[first]);
                        continue;
                    }

                    int extra = s_GroupExtraBuffer[i];
                    float iconX = x - (extra > 0 ? PrepareBadge(extra) : 0f);
                    s_CollapsedXBuffer.Add(iconX);
                    x = iconX - slotStep;
                }
            }

            for (int ci = 0; ci < count; ci++)
            {
                Component component = s_ComponentBuffer[ci];
                Type componentType = s_TypeBuffer[ci];

                // The first icon of a group with duplicates, or one of the duplicates folded behind it.
                bool isGroupHead = hasGroups && s_GroupExtraBuffer[ci] > 0;
                bool isFolded = hasGroups && s_GroupFirstBuffer[ci] != ci;

                // Every icon slides between its collapsed position and its expanded (true) position.
                float expandedX = currentX - ci * slotStep;
                float x = hasGroups ? Mathf.Lerp(s_CollapsedXBuffer[ci], expandedX, expansion) : expandedX;

                // Skip Icon if overlapping name
                if (x < minX) continue;

                // Fade Out near the name, and fade folded icons in as they slide out from behind their group.
                float alpha = 1f;
                if (x < fadeThreshold) alpha = Mathf.InverseLerp(minX, fadeThreshold, x);
                if (isFolded) alpha *= expansion;
                if (alpha <= 0f) continue;

                Rect iconRect = new Rect(x, selectionRect.y, iconSize, iconSize);

                string tooltip = showTooltips ? GetNicifiedTypeName(componentType) : null;

                // Fetch Helper and resolve Component Icons
                Texture2D icon = ResolveIconForComponent(component, componentType, isDarkTheme, ref tooltip);

                if (icon == null)
                {
                    GUIContent iconContent = EditorGUIUtility.ObjectContent(component, componentType);
                    icon = iconContent.image as Texture2D;
                }

                // Same check the Inspector uses for the checkbox in a component's header: -1 = no checkbox (e.g. scripts without Start/Update/OnEnable), 0 = disabled, 1 = enabled.
                // Components without a checkbox can't be toggled and never look disabled.
                int enabledState = EditorUtility.GetObjectEnabled(component);
                bool canToggle = enabledState != -1;
                bool isEnabled = enabledState != 0;

                float disabledFactor = enabledState == 0 ? 0.5f : 1f;

                // Collapsed, a group only looks disabled when every component in it is disabled.
                if (isGroupHead && expansion < 1f)
                {
                    bool allDisabled = enabledState == 0;
                    for (int j = ci + 1; allDisabled && j < count; j++)
                    {
                        if (s_GroupFirstBuffer[j] == ci && EditorUtility.GetObjectEnabled(s_ComponentBuffer[j]) != 0)
                            allDisabled = false;
                    }
                    disabledFactor = Mathf.Lerp(allDisabled ? 0.5f : 1f, disabledFactor, expansion);
                }

                float finalAlpha = disabledFactor * alpha;

                // Draw icon with a tooltip; use Label when not toggleable, Button when toggleable
                Color prevColor = GUI.color;
                GUI.color = new Color(prevColor.r, prevColor.g, prevColor.b, finalAlpha);

                s_ScratchIconContent.image = icon;
                s_ScratchIconContent.tooltip = tooltip;

                // Grouped icons only become clickable once fully expanded, so a click lands on the icon it's aimed at.
                bool clickable = canToggle && (expansion >= 1f || !(isGroupHead || isFolded));

                if (clickable)
                {
                    if (GUI.Button(iconRect, s_ScratchIconContent, GUIStyle.none))
                    {
                        Undo.RecordObject(component, "Toggle Component");
                        EditorUtility.SetObjectEnabled(component, !isEnabled);
                        EditorUtility.SetDirty(component);
                    }
                }
                else
                {
                    GUI.Label(iconRect, s_ScratchIconContent, s_IconOnlyStyle);
                }

                // The "+N" badge rides along with its icon and fades out during the first half of the slide.
                float badgeAlpha = isGroupHead ? Mathf.Clamp01(1f - expansion * 2f) : 0f;
                if (badgeAlpha > 0f)
                {
                    float badgeWidth = PrepareBadge(s_GroupExtraBuffer[ci]);
                    GUI.color = new Color(prevColor.r, prevColor.g, prevColor.b, finalAlpha * badgeAlpha);
                    GUI.Label(new Rect(iconRect.xMax, selectionRect.y, badgeWidth, iconSize), s_ScratchBadgeContent, BadgeStyle);
                }

                GUI.color = prevColor;
            }

            s_ComponentBuffer.Clear();
            s_TypeBuffer.Clear();
        }
    }
}
