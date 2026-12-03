var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i2580 = root || request.c( 'UnityEngine.JointSpring' )
  var i2581 = data
  i2580.spring = i2581[0]
  i2580.damper = i2581[1]
  i2580.targetPosition = i2581[2]
  return i2580
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i2582 = root || request.c( 'UnityEngine.JointMotor' )
  var i2583 = data
  i2582.m_TargetVelocity = i2583[0]
  i2582.m_Force = i2583[1]
  i2582.m_FreeSpin = i2583[2]
  return i2582
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i2584 = root || request.c( 'UnityEngine.JointLimits' )
  var i2585 = data
  i2584.m_Min = i2585[0]
  i2584.m_Max = i2585[1]
  i2584.m_Bounciness = i2585[2]
  i2584.m_BounceMinVelocity = i2585[3]
  i2584.m_ContactDistance = i2585[4]
  i2584.minBounce = i2585[5]
  i2584.maxBounce = i2585[6]
  return i2584
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i2586 = root || request.c( 'UnityEngine.JointDrive' )
  var i2587 = data
  i2586.m_PositionSpring = i2587[0]
  i2586.m_PositionDamper = i2587[1]
  i2586.m_MaximumForce = i2587[2]
  i2586.m_UseAcceleration = i2587[3]
  return i2586
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i2588 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i2589 = data
  i2588.m_Spring = i2589[0]
  i2588.m_Damper = i2589[1]
  return i2588
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i2590 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i2591 = data
  i2590.m_Limit = i2591[0]
  i2590.m_Bounciness = i2591[1]
  i2590.m_ContactDistance = i2591[2]
  return i2590
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i2592 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i2593 = data
  i2592.m_ExtremumSlip = i2593[0]
  i2592.m_ExtremumValue = i2593[1]
  i2592.m_AsymptoteSlip = i2593[2]
  i2592.m_AsymptoteValue = i2593[3]
  i2592.m_Stiffness = i2593[4]
  return i2592
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i2594 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i2595 = data
  i2594.m_LowerAngle = i2595[0]
  i2594.m_UpperAngle = i2595[1]
  return i2594
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i2596 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i2597 = data
  i2596.m_MotorSpeed = i2597[0]
  i2596.m_MaximumMotorTorque = i2597[1]
  return i2596
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i2598 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i2599 = data
  i2598.m_DampingRatio = i2599[0]
  i2598.m_Frequency = i2599[1]
  i2598.m_Angle = i2599[2]
  return i2598
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i2600 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i2601 = data
  i2600.m_LowerTranslation = i2601[0]
  i2600.m_UpperTranslation = i2601[1]
  return i2600
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i2602 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i2603 = data
  i2602.name = i2603[0]
  i2602.width = i2603[1]
  i2602.height = i2603[2]
  i2602.mipmapCount = i2603[3]
  i2602.anisoLevel = i2603[4]
  i2602.filterMode = i2603[5]
  i2602.hdr = !!i2603[6]
  i2602.format = i2603[7]
  i2602.wrapMode = i2603[8]
  i2602.alphaIsTransparency = !!i2603[9]
  i2602.alphaSource = i2603[10]
  i2602.graphicsFormat = i2603[11]
  i2602.sRGBTexture = !!i2603[12]
  i2602.desiredColorSpace = i2603[13]
  i2602.wrapU = i2603[14]
  i2602.wrapV = i2603[15]
  return i2602
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i2604 = root || new pc.UnityMaterial()
  var i2605 = data
  i2604.name = i2605[0]
  request.r(i2605[1], i2605[2], 0, i2604, 'shader')
  i2604.renderQueue = i2605[3]
  i2604.enableInstancing = !!i2605[4]
  var i2607 = i2605[5]
  var i2606 = []
  for(var i = 0; i < i2607.length; i += 1) {
    i2606.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i2607[i + 0]) );
  }
  i2604.floatParameters = i2606
  var i2609 = i2605[6]
  var i2608 = []
  for(var i = 0; i < i2609.length; i += 1) {
    i2608.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i2609[i + 0]) );
  }
  i2604.colorParameters = i2608
  var i2611 = i2605[7]
  var i2610 = []
  for(var i = 0; i < i2611.length; i += 1) {
    i2610.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i2611[i + 0]) );
  }
  i2604.vectorParameters = i2610
  var i2613 = i2605[8]
  var i2612 = []
  for(var i = 0; i < i2613.length; i += 1) {
    i2612.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i2613[i + 0]) );
  }
  i2604.textureParameters = i2612
  var i2615 = i2605[9]
  var i2614 = []
  for(var i = 0; i < i2615.length; i += 1) {
    i2614.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i2615[i + 0]) );
  }
  i2604.materialFlags = i2614
  return i2604
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i2618 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i2619 = data
  i2618.name = i2619[0]
  i2618.value = i2619[1]
  return i2618
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i2622 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i2623 = data
  i2622.name = i2623[0]
  i2622.value = new pc.Color(i2623[1], i2623[2], i2623[3], i2623[4])
  return i2622
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i2626 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i2627 = data
  i2626.name = i2627[0]
  i2626.value = new pc.Vec4( i2627[1], i2627[2], i2627[3], i2627[4] )
  return i2626
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i2630 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i2631 = data
  i2630.name = i2631[0]
  request.r(i2631[1], i2631[2], 0, i2630, 'value')
  return i2630
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i2634 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i2635 = data
  i2634.name = i2635[0]
  i2634.enabled = !!i2635[1]
  return i2634
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i2636 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i2637 = data
  i2636.position = new pc.Vec3( i2637[0], i2637[1], i2637[2] )
  i2636.scale = new pc.Vec3( i2637[3], i2637[4], i2637[5] )
  i2636.rotation = new pc.Quat(i2637[6], i2637[7], i2637[8], i2637[9])
  return i2636
}

Deserializers["Saeeh.EggHud"] = function (request, data, root) {
  var i2638 = root || request.c( 'Saeeh.EggHud' )
  var i2639 = data
  var i2641 = i2639[0]
  var i2640 = []
  for(var i = 0; i < i2641.length; i += 2) {
  request.r(i2641[i + 0], i2641[i + 1], 2, i2640, '')
  }
  i2638.pocketIcons = i2640
  request.r(i2639[1], i2639[2], 0, i2638, 'speed')
  request.r(i2639[3], i2639[4], 0, i2638, 'sun')
  request.r(i2639[5], i2639[6], 0, i2638, 'firstPocketIcon')
  request.r(i2639[7], i2639[8], 0, i2638, 'dropControl')
  request.r(i2639[9], i2639[10], 0, i2638, 'guideBanner')
  request.r(i2639[11], i2639[12], 0, i2638, 'tutorialRunBar')
  request.r(i2639[13], i2639[14], 0, i2638, 'dailyBadge')
  request.r(i2639[15], i2639[16], 0, i2638, 'phaseFrame')
  request.r(i2639[17], i2639[18], 0, i2638, 'moveHand')
  request.r(i2639[19], i2639[20], 0, i2638, 'holdHand')
  request.r(i2639[21], i2639[22], 0, i2638, 'dropHand')
  request.r(i2639[23], i2639[24], 0, i2638, 'tapHand')
  request.r(i2639[25], i2639[26], 0, i2638, 'bagPanel')
  request.r(i2639[27], i2639[28], 0, i2638, 'blockPanel')
  var i2643 = i2639[29]
  var i2642 = []
  for(var i = 0; i < i2643.length; i += 2) {
  request.r(i2643[i + 0], i2643[i + 1], 2, i2642, '')
  }
  i2638.tabFaces = i2642
  var i2645 = i2639[30]
  var i2644 = []
  for(var i = 0; i < i2645.length; i += 2) {
  request.r(i2645[i + 0], i2645[i + 1], 2, i2644, '')
  }
  i2638.tabLabels = i2644
  var i2647 = i2639[31]
  var i2646 = []
  for(var i = 0; i < i2647.length; i += 2) {
  request.r(i2647[i + 0], i2647[i + 1], 2, i2646, '')
  }
  i2638.slotDragEvents = i2646
  request.r(i2639[32], i2639[33], 0, i2638, 'cardPrefab')
  request.r(i2639[34], i2639[35], 0, i2638, 'bagScroll')
  request.r(i2639[36], i2639[37], 0, i2638, 'dragPreview')
  request.r(i2639[38], i2639[39], 0, i2638, 'endWallLogo')
  request.r(i2639[40], i2639[41], 0, i2638, 'endWallTitle')
  request.r(i2639[42], i2639[43], 0, i2638, 'popupOpenClip')
  request.r(i2639[44], i2639[45], 0, i2638, 'popupAudio')
  var i2649 = i2639[46]
  var i2648 = []
  for(var i = 0; i < i2649.length; i += 1) {
    i2648.push( request.d('Saeeh.EggHud+PopupBinding', i2649[i + 0]) );
  }
  i2638.popupBindings = i2648
  request.r(i2639[47], i2639[48], 0, i2638, 'playworks')
  request.r(i2639[49], i2639[50], 0, i2638, 'root')
  request.r(i2639[51], i2639[52], 0, i2638, 'stats')
  request.r(i2639[53], i2639[54], 0, i2638, 'phase')
  request.r(i2639[55], i2639[56], 0, i2638, 'notice')
  request.r(i2639[57], i2639[58], 0, i2638, 'guide')
  request.r(i2639[59], i2639[60], 0, i2638, 'holdBar')
  var i2651 = i2639[61]
  var i2650 = []
  for(var i = 0; i < i2651.length; i += 2) {
  request.r(i2651[i + 0], i2651[i + 1], 2, i2650, '')
  }
  i2638.hudButtons = i2650
  request.r(i2639[62], i2639[63], 0, i2638, 'stick')
  request.r(i2639[64], i2639[65], 0, i2638, 'interact')
  request.r(i2639[66], i2639[67], 0, i2638, 'hatchIcon')
  request.r(i2639[68], i2639[69], 0, i2638, 'interactIcon')
  request.r(i2639[70], i2639[71], 0, i2638, 'lookArea')
  request.r(i2639[72], i2639[73], 0, i2638, 'chaseWarning')
  request.r(i2639[74], i2639[75], 0, i2638, 'chaseVignette')
  request.r(i2639[76], i2639[77], 0, i2638, 'runTitleFill')
  request.r(i2639[78], i2639[79], 0, i2638, 'chaseMusic')
  var i2653 = i2639[80]
  var i2652 = []
  for(var i = 0; i < i2653.length; i += 2) {
  request.r(i2653[i + 0], i2653[i + 1], 2, i2652, '')
  }
  i2638.bagTabs = i2652
  return i2638
}

Deserializers["Saeeh.EggHud+PopupBinding"] = function (request, data, root) {
  var i2662 = root || request.c( 'Saeeh.EggHud+PopupBinding' )
  var i2663 = data
  i2662.key = i2663[0]
  request.r(i2663[1], i2663[2], 0, i2662, 'panel')
  request.r(i2663[3], i2663[4], 0, i2662, 'background')
  request.r(i2663[5], i2663[6], 0, i2662, 'close')
  return i2662
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i2666 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i2667 = data
  request.r(i2667[0], i2667[1], 0, i2666, 'clip')
  request.r(i2667[2], i2667[3], 0, i2666, 'outputAudioMixerGroup')
  i2666.playOnAwake = !!i2667[4]
  i2666.loop = !!i2667[5]
  i2666.time = i2667[6]
  i2666.volume = i2667[7]
  i2666.pitch = i2667[8]
  i2666.enabled = !!i2667[9]
  return i2666
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i2668 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i2669 = data
  i2668.pivot = new pc.Vec2( i2669[0], i2669[1] )
  i2668.anchorMin = new pc.Vec2( i2669[2], i2669[3] )
  i2668.anchorMax = new pc.Vec2( i2669[4], i2669[5] )
  i2668.sizeDelta = new pc.Vec2( i2669[6], i2669[7] )
  i2668.anchoredPosition3D = new pc.Vec3( i2669[8], i2669[9], i2669[10] )
  i2668.rotation = new pc.Quat(i2669[11], i2669[12], i2669[13], i2669[14])
  i2668.scale = new pc.Vec3( i2669[15], i2669[16], i2669[17] )
  return i2668
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i2670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i2671 = data
  i2670.planeDistance = i2671[0]
  i2670.referencePixelsPerUnit = i2671[1]
  i2670.isFallbackOverlay = !!i2671[2]
  i2670.renderMode = i2671[3]
  i2670.renderOrder = i2671[4]
  i2670.sortingLayerName = i2671[5]
  i2670.sortingOrder = i2671[6]
  i2670.scaleFactor = i2671[7]
  request.r(i2671[8], i2671[9], 0, i2670, 'worldCamera')
  i2670.overrideSorting = !!i2671[10]
  i2670.pixelPerfect = !!i2671[11]
  i2670.targetDisplay = i2671[12]
  i2670.overridePixelPerfect = !!i2671[13]
  i2670.enabled = !!i2671[14]
  return i2670
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i2672 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i2673 = data
  i2672.m_UiScaleMode = i2673[0]
  i2672.m_ReferencePixelsPerUnit = i2673[1]
  i2672.m_ScaleFactor = i2673[2]
  i2672.m_ReferenceResolution = new pc.Vec2( i2673[3], i2673[4] )
  i2672.m_ScreenMatchMode = i2673[5]
  i2672.m_MatchWidthOrHeight = i2673[6]
  i2672.m_PhysicalUnit = i2673[7]
  i2672.m_FallbackScreenDPI = i2673[8]
  i2672.m_DefaultSpriteDPI = i2673[9]
  i2672.m_DynamicPixelsPerUnit = i2673[10]
  i2672.m_PresetInfoIsWorld = !!i2673[11]
  return i2672
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i2674 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i2675 = data
  i2674.m_IgnoreReversedGraphics = !!i2675[0]
  i2674.m_BlockingObjects = i2675[1]
  i2674.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i2675[2] )
  return i2674
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i2676 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i2677 = data
  i2676.cullTransparentMesh = !!i2677[0]
  return i2676
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i2678 = root || request.c( 'UnityEngine.UI.Image' )
  var i2679 = data
  request.r(i2679[0], i2679[1], 0, i2678, 'm_Sprite')
  i2678.m_Type = i2679[2]
  i2678.m_PreserveAspect = !!i2679[3]
  i2678.m_FillCenter = !!i2679[4]
  i2678.m_FillMethod = i2679[5]
  i2678.m_FillAmount = i2679[6]
  i2678.m_FillClockwise = !!i2679[7]
  i2678.m_FillOrigin = i2679[8]
  i2678.m_UseSpriteMesh = !!i2679[9]
  i2678.m_PixelsPerUnitMultiplier = i2679[10]
  request.r(i2679[11], i2679[12], 0, i2678, 'm_Material')
  i2678.m_Maskable = !!i2679[13]
  i2678.m_Color = new pc.Color(i2679[14], i2679[15], i2679[16], i2679[17])
  i2678.m_RaycastTarget = !!i2679[18]
  i2678.m_RaycastPadding = new pc.Vec4( i2679[19], i2679[20], i2679[21], i2679[22] )
  return i2678
}

Deserializers["PortableLookArea"] = function (request, data, root) {
  var i2680 = root || request.c( 'PortableLookArea' )
  var i2681 = data
  i2680.sensitivity = i2681[0]
  i2680.rightHalfOnly = !!i2681[1]
  return i2680
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i2682 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i2683 = data
  i2682.name = i2683[0]
  i2682.tagId = i2683[1]
  i2682.enabled = !!i2683[2]
  i2682.isStatic = !!i2683[3]
  i2682.layer = i2683[4]
  return i2682
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i2684 = root || request.c( 'UnityEngine.UI.Button' )
  var i2685 = data
  i2684.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2685[0], i2684.m_OnClick)
  i2684.m_Navigation = request.d('UnityEngine.UI.Navigation', i2685[1], i2684.m_Navigation)
  i2684.m_Transition = i2685[2]
  i2684.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2685[3], i2684.m_Colors)
  i2684.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2685[4], i2684.m_SpriteState)
  i2684.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2685[5], i2684.m_AnimationTriggers)
  i2684.m_Interactable = !!i2685[6]
  request.r(i2685[7], i2685[8], 0, i2684, 'm_TargetGraphic')
  return i2684
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i2686 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i2687 = data
  i2686.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2687[0], i2686.m_PersistentCalls)
  return i2686
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i2688 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i2689 = data
  var i2691 = i2689[0]
  var i2690 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i2691.length; i += 1) {
    i2690.add(request.d('UnityEngine.Events.PersistentCall', i2691[i + 0]));
  }
  i2688.m_Calls = i2690
  return i2688
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i2694 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i2695 = data
  request.r(i2695[0], i2695[1], 0, i2694, 'm_Target')
  i2694.m_TargetAssemblyTypeName = i2695[2]
  i2694.m_MethodName = i2695[3]
  i2694.m_Mode = i2695[4]
  i2694.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i2695[5], i2694.m_Arguments)
  i2694.m_CallState = i2695[6]
  return i2694
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i2696 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i2697 = data
  i2696.m_Mode = i2697[0]
  i2696.m_WrapAround = !!i2697[1]
  request.r(i2697[2], i2697[3], 0, i2696, 'm_SelectOnUp')
  request.r(i2697[4], i2697[5], 0, i2696, 'm_SelectOnDown')
  request.r(i2697[6], i2697[7], 0, i2696, 'm_SelectOnLeft')
  request.r(i2697[8], i2697[9], 0, i2696, 'm_SelectOnRight')
  return i2696
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i2698 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i2699 = data
  i2698.m_NormalColor = new pc.Color(i2699[0], i2699[1], i2699[2], i2699[3])
  i2698.m_HighlightedColor = new pc.Color(i2699[4], i2699[5], i2699[6], i2699[7])
  i2698.m_PressedColor = new pc.Color(i2699[8], i2699[9], i2699[10], i2699[11])
  i2698.m_SelectedColor = new pc.Color(i2699[12], i2699[13], i2699[14], i2699[15])
  i2698.m_DisabledColor = new pc.Color(i2699[16], i2699[17], i2699[18], i2699[19])
  i2698.m_ColorMultiplier = i2699[20]
  i2698.m_FadeDuration = i2699[21]
  return i2698
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i2700 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i2701 = data
  request.r(i2701[0], i2701[1], 0, i2700, 'm_HighlightedSprite')
  request.r(i2701[2], i2701[3], 0, i2700, 'm_PressedSprite')
  request.r(i2701[4], i2701[5], 0, i2700, 'm_SelectedSprite')
  request.r(i2701[6], i2701[7], 0, i2700, 'm_DisabledSprite')
  return i2700
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i2702 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i2703 = data
  i2702.m_NormalTrigger = i2703[0]
  i2702.m_HighlightedTrigger = i2703[1]
  i2702.m_PressedTrigger = i2703[2]
  i2702.m_SelectedTrigger = i2703[3]
  i2702.m_DisabledTrigger = i2703[4]
  return i2702
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i2704 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i2705 = data
  i2704.m_hasFontAssetChanged = !!i2705[0]
  request.r(i2705[1], i2705[2], 0, i2704, 'm_baseMaterial')
  i2704.m_maskOffset = new pc.Vec4( i2705[3], i2705[4], i2705[5], i2705[6] )
  i2704.m_text = i2705[7]
  i2704.m_isRightToLeft = !!i2705[8]
  request.r(i2705[9], i2705[10], 0, i2704, 'm_fontAsset')
  request.r(i2705[11], i2705[12], 0, i2704, 'm_sharedMaterial')
  var i2707 = i2705[13]
  var i2706 = []
  for(var i = 0; i < i2707.length; i += 2) {
  request.r(i2707[i + 0], i2707[i + 1], 2, i2706, '')
  }
  i2704.m_fontSharedMaterials = i2706
  request.r(i2705[14], i2705[15], 0, i2704, 'm_fontMaterial')
  var i2709 = i2705[16]
  var i2708 = []
  for(var i = 0; i < i2709.length; i += 2) {
  request.r(i2709[i + 0], i2709[i + 1], 2, i2708, '')
  }
  i2704.m_fontMaterials = i2708
  i2704.m_fontColor32 = UnityEngine.Color32.ConstructColor(i2705[17], i2705[18], i2705[19], i2705[20])
  i2704.m_fontColor = new pc.Color(i2705[21], i2705[22], i2705[23], i2705[24])
  i2704.m_enableVertexGradient = !!i2705[25]
  i2704.m_colorMode = i2705[26]
  i2704.m_fontColorGradient = request.d('TMPro.VertexGradient', i2705[27], i2704.m_fontColorGradient)
  request.r(i2705[28], i2705[29], 0, i2704, 'm_fontColorGradientPreset')
  request.r(i2705[30], i2705[31], 0, i2704, 'm_spriteAsset')
  i2704.m_tintAllSprites = !!i2705[32]
  request.r(i2705[33], i2705[34], 0, i2704, 'm_StyleSheet')
  i2704.m_TextStyleHashCode = i2705[35]
  i2704.m_overrideHtmlColors = !!i2705[36]
  i2704.m_faceColor = UnityEngine.Color32.ConstructColor(i2705[37], i2705[38], i2705[39], i2705[40])
  i2704.m_fontSize = i2705[41]
  i2704.m_fontSizeBase = i2705[42]
  i2704.m_fontWeight = i2705[43]
  i2704.m_enableAutoSizing = !!i2705[44]
  i2704.m_fontSizeMin = i2705[45]
  i2704.m_fontSizeMax = i2705[46]
  i2704.m_fontStyle = i2705[47]
  i2704.m_HorizontalAlignment = i2705[48]
  i2704.m_VerticalAlignment = i2705[49]
  i2704.m_textAlignment = i2705[50]
  i2704.m_characterSpacing = i2705[51]
  i2704.m_characterHorizontalScale = i2705[52]
  i2704.m_wordSpacing = i2705[53]
  i2704.m_lineSpacing = i2705[54]
  i2704.m_lineSpacingMax = i2705[55]
  i2704.m_paragraphSpacing = i2705[56]
  i2704.m_charWidthMaxAdj = i2705[57]
  i2704.m_TextWrappingMode = i2705[58]
  i2704.m_wordWrappingRatios = i2705[59]
  i2704.m_overflowMode = i2705[60]
  request.r(i2705[61], i2705[62], 0, i2704, 'm_linkedTextComponent')
  request.r(i2705[63], i2705[64], 0, i2704, 'parentLinkedComponent')
  i2704.m_enableKerning = !!i2705[65]
  var i2711 = i2705[66]
  var i2710 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i2711.length; i += 1) {
    i2710.add(i2711[i + 0]);
  }
  i2704.m_ActiveFontFeatures = i2710
  i2704.m_enableExtraPadding = !!i2705[67]
  i2704.checkPaddingRequired = !!i2705[68]
  i2704.m_isRichText = !!i2705[69]
  i2704.m_parseCtrlCharacters = !!i2705[70]
  i2704.m_isOrthographic = !!i2705[71]
  i2704.m_isCullingEnabled = !!i2705[72]
  i2704.m_horizontalMapping = i2705[73]
  i2704.m_verticalMapping = i2705[74]
  i2704.m_uvLineOffset = i2705[75]
  i2704.m_geometrySortingOrder = i2705[76]
  i2704.m_IsTextObjectScaleStatic = !!i2705[77]
  i2704.m_VertexBufferAutoSizeReduction = !!i2705[78]
  i2704.m_useMaxVisibleDescender = !!i2705[79]
  i2704.m_pageToDisplay = i2705[80]
  i2704.m_margin = new pc.Vec4( i2705[81], i2705[82], i2705[83], i2705[84] )
  i2704.m_isUsingLegacyAnimationComponent = !!i2705[85]
  i2704.m_isVolumetricText = !!i2705[86]
  request.r(i2705[87], i2705[88], 0, i2704, 'm_Material')
  i2704.m_EmojiFallbackSupport = !!i2705[89]
  i2704.m_Maskable = !!i2705[90]
  i2704.m_Color = new pc.Color(i2705[91], i2705[92], i2705[93], i2705[94])
  i2704.m_RaycastTarget = !!i2705[95]
  i2704.m_RaycastPadding = new pc.Vec4( i2705[96], i2705[97], i2705[98], i2705[99] )
  return i2704
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i2714 = root || request.c( 'TMPro.VertexGradient' )
  var i2715 = data
  i2714.topLeft = new pc.Color(i2715[0], i2715[1], i2715[2], i2715[3])
  i2714.topRight = new pc.Color(i2715[4], i2715[5], i2715[6], i2715[7])
  i2714.bottomLeft = new pc.Color(i2715[8], i2715[9], i2715[10], i2715[11])
  i2714.bottomRight = new pc.Color(i2715[12], i2715[13], i2715[14], i2715[15])
  return i2714
}

Deserializers["Saeeh.VirtualStick"] = function (request, data, root) {
  var i2718 = root || request.c( 'Saeeh.VirtualStick' )
  var i2719 = data
  request.r(i2719[0], i2719[1], 0, i2718, 'knob')
  request.r(i2719[2], i2719[3], 0, i2718, 'moveGuide')
  return i2718
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animation"] = function (request, data, root) {
  var i2720 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animation' )
  var i2721 = data
  i2720.playAutomatically = !!i2721[0]
  request.r(i2721[1], i2721[2], 0, i2720, 'clip')
  var i2723 = i2721[3]
  var i2722 = []
  for(var i = 0; i < i2723.length; i += 2) {
  request.r(i2723[i + 0], i2723[i + 1], 2, i2722, '')
  }
  i2720.clips = i2722
  i2720.wrapMode = i2721[4]
  i2720.enabled = !!i2721[5]
  return i2720
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i2726 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i2727 = data
  i2726.m_Alpha = i2727[0]
  i2726.m_Interactable = !!i2727[1]
  i2726.m_BlocksRaycasts = !!i2727[2]
  i2726.m_IgnoreParentGroups = !!i2727[3]
  i2726.enabled = !!i2727[4]
  return i2726
}

Deserializers["HandTutMoveJoyStick"] = function (request, data, root) {
  var i2728 = root || request.c( 'HandTutMoveJoyStick' )
  var i2729 = data
  request.r(i2729[0], i2729[1], 0, i2728, 'hand')
  request.r(i2729[2], i2729[3], 0, i2728, 'handGroup')
  request.r(i2729[4], i2729[5], 0, i2728, 'handAnim')
  request.r(i2729[6], i2729[7], 0, i2728, 'demoKnob')
  i2728.radius = i2729[8]
  i2728.startAngle = i2729[9]
  i2728.dragDuration = i2729[10]
  i2728.circleDuration = i2729[11]
  i2728.fadeDuration = i2729[12]
  i2728.loopDelay = i2729[13]
  return i2728
}

Deserializers["LookAreaPassthrough"] = function (request, data, root) {
  var i2730 = root || request.c( 'LookAreaPassthrough' )
  var i2731 = data
  request.r(i2731[0], i2731[1], 0, i2730, 'lookArea')
  return i2730
}

Deserializers["Saeeh.HoldButton"] = function (request, data, root) {
  var i2732 = root || request.c( 'Saeeh.HoldButton' )
  var i2733 = data
  i2732.Held = !!i2733[0]
  return i2732
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i2734 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i2735 = data
  request.r(i2735[0], i2735[1], 0, i2734, 'm_Texture')
  i2734.m_UVRect = UnityEngine.Rect.MinMaxRect(i2735[2], i2735[3], i2735[4], i2735[5])
  request.r(i2735[6], i2735[7], 0, i2734, 'm_Material')
  i2734.m_Maskable = !!i2735[8]
  i2734.m_Color = new pc.Color(i2735[9], i2735[10], i2735[11], i2735[12])
  i2734.m_RaycastTarget = !!i2735[13]
  i2734.m_RaycastPadding = new pc.Vec4( i2735[14], i2735[15], i2735[16], i2735[17] )
  return i2734
}

Deserializers["Saeeh.InventoryTabButton"] = function (request, data, root) {
  var i2736 = root || request.c( 'Saeeh.InventoryTabButton' )
  var i2737 = data
  request.r(i2737[0], i2737[1], 0, i2736, 'highlight')
  i2736.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2737[2], i2736.m_OnClick)
  i2736.m_Navigation = request.d('UnityEngine.UI.Navigation', i2737[3], i2736.m_Navigation)
  i2736.m_Transition = i2737[4]
  i2736.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2737[5], i2736.m_Colors)
  i2736.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2737[6], i2736.m_SpriteState)
  i2736.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2737[7], i2736.m_AnimationTriggers)
  i2736.m_Interactable = !!i2737[8]
  request.r(i2737[9], i2737[10], 0, i2736, 'm_TargetGraphic')
  return i2736
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i2738 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i2739 = data
  request.r(i2739[0], i2739[1], 0, i2738, 'm_Content')
  i2738.m_Horizontal = !!i2739[2]
  i2738.m_Vertical = !!i2739[3]
  i2738.m_MovementType = i2739[4]
  i2738.m_Elasticity = i2739[5]
  i2738.m_Inertia = !!i2739[6]
  i2738.m_DecelerationRate = i2739[7]
  i2738.m_ScrollSensitivity = i2739[8]
  request.r(i2739[9], i2739[10], 0, i2738, 'm_Viewport')
  request.r(i2739[11], i2739[12], 0, i2738, 'm_HorizontalScrollbar')
  request.r(i2739[13], i2739[14], 0, i2738, 'm_VerticalScrollbar')
  i2738.m_HorizontalScrollbarVisibility = i2739[15]
  i2738.m_VerticalScrollbarVisibility = i2739[16]
  i2738.m_HorizontalScrollbarSpacing = i2739[17]
  i2738.m_VerticalScrollbarSpacing = i2739[18]
  i2738.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i2739[19], i2738.m_OnValueChanged)
  return i2738
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i2740 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i2741 = data
  i2740.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2741[0], i2740.m_PersistentCalls)
  return i2740
}

Deserializers["UnityEngine.UI.RectMask2D"] = function (request, data, root) {
  var i2742 = root || request.c( 'UnityEngine.UI.RectMask2D' )
  var i2743 = data
  i2742.m_Padding = new pc.Vec4( i2743[0], i2743[1], i2743[2], i2743[3] )
  i2742.m_Softness = new pc.Vec2( i2743[4], i2743[5] )
  return i2742
}

Deserializers["UnityEngine.UI.GridLayoutGroup"] = function (request, data, root) {
  var i2744 = root || request.c( 'UnityEngine.UI.GridLayoutGroup' )
  var i2745 = data
  i2744.m_StartCorner = i2745[0]
  i2744.m_StartAxis = i2745[1]
  i2744.m_CellSize = new pc.Vec2( i2745[2], i2745[3] )
  i2744.m_Spacing = new pc.Vec2( i2745[4], i2745[5] )
  i2744.m_Constraint = i2745[6]
  i2744.m_ConstraintCount = i2745[7]
  i2744.m_Padding = UnityEngine.RectOffset.FromPaddings(i2745[8], i2745[9], i2745[10], i2745[11])
  i2744.m_ChildAlignment = i2745[12]
  return i2744
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i2746 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i2747 = data
  i2746.m_HorizontalFit = i2747[0]
  i2746.m_VerticalFit = i2747[1]
  return i2746
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i2748 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i2749 = data
  request.r(i2749[0], i2749[1], 0, i2748, 'm_HandleRect')
  i2748.m_Direction = i2749[2]
  i2748.m_Value = i2749[3]
  i2748.m_Size = i2749[4]
  i2748.m_NumberOfSteps = i2749[5]
  i2748.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i2749[6], i2748.m_OnValueChanged)
  i2748.m_Navigation = request.d('UnityEngine.UI.Navigation', i2749[7], i2748.m_Navigation)
  i2748.m_Transition = i2749[8]
  i2748.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2749[9], i2748.m_Colors)
  i2748.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2749[10], i2748.m_SpriteState)
  i2748.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2749[11], i2748.m_AnimationTriggers)
  i2748.m_Interactable = !!i2749[12]
  request.r(i2749[13], i2749[14], 0, i2748, 'm_TargetGraphic')
  return i2748
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i2750 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i2751 = data
  i2750.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2751[0], i2750.m_PersistentCalls)
  return i2750
}

Deserializers["UnityEngine.EventSystems.EventTrigger"] = function (request, data, root) {
  var i2752 = root || request.c( 'UnityEngine.EventSystems.EventTrigger' )
  var i2753 = data
  var i2755 = i2753[0]
  var i2754 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.EventSystems.EventTrigger+Entry')))
  for(var i = 0; i < i2755.length; i += 1) {
    i2754.add(request.d('UnityEngine.EventSystems.EventTrigger+Entry', i2755[i + 0]));
  }
  i2752.m_Delegates = i2754
  return i2752
}

Deserializers["UnityEngine.EventSystems.EventTrigger+Entry"] = function (request, data, root) {
  var i2758 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+Entry' )
  var i2759 = data
  i2758.eventID = i2759[0]
  i2758.callback = request.d('UnityEngine.EventSystems.EventTrigger+TriggerEvent', i2759[1], i2758.callback)
  return i2758
}

Deserializers["Saeeh.PlayNowPulse"] = function (request, data, root) {
  var i2760 = root || request.c( 'Saeeh.PlayNowPulse' )
  var i2761 = data
  return i2760
}

Deserializers["UnityEngine.UI.Slider"] = function (request, data, root) {
  var i2762 = root || request.c( 'UnityEngine.UI.Slider' )
  var i2763 = data
  request.r(i2763[0], i2763[1], 0, i2762, 'm_FillRect')
  request.r(i2763[2], i2763[3], 0, i2762, 'm_HandleRect')
  i2762.m_Direction = i2763[4]
  i2762.m_MinValue = i2763[5]
  i2762.m_MaxValue = i2763[6]
  i2762.m_WholeNumbers = !!i2763[7]
  i2762.m_Value = i2763[8]
  i2762.m_OnValueChanged = request.d('UnityEngine.UI.Slider+SliderEvent', i2763[9], i2762.m_OnValueChanged)
  i2762.m_Navigation = request.d('UnityEngine.UI.Navigation', i2763[10], i2762.m_Navigation)
  i2762.m_Transition = i2763[11]
  i2762.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2763[12], i2762.m_Colors)
  i2762.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2763[13], i2762.m_SpriteState)
  i2762.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2763[14], i2762.m_AnimationTriggers)
  i2762.m_Interactable = !!i2763[15]
  request.r(i2763[16], i2763[17], 0, i2762, 'm_TargetGraphic')
  return i2762
}

Deserializers["UnityEngine.UI.Slider+SliderEvent"] = function (request, data, root) {
  var i2764 = root || request.c( 'UnityEngine.UI.Slider+SliderEvent' )
  var i2765 = data
  i2764.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2765[0], i2764.m_PersistentCalls)
  return i2764
}

Deserializers["Saeeh.BagCardView"] = function (request, data, root) {
  var i2766 = root || request.c( 'Saeeh.BagCardView' )
  var i2767 = data
  request.r(i2767[0], i2767[1], 0, i2766, 'icon')
  request.r(i2767[2], i2767[3], 0, i2766, 'itemName')
  request.r(i2767[4], i2767[5], 0, i2766, 'weight')
  request.r(i2767[6], i2767[7], 0, i2766, 'button')
  request.r(i2767[8], i2767[9], 0, i2766, 'dragEvents')
  return i2766
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i2768 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i2769 = data
  i2768.name = i2769[0]
  i2768.halfPrecision = !!i2769[1]
  i2768.useSimplification = !!i2769[2]
  i2768.useUInt32IndexFormat = !!i2769[3]
  i2768.vertexCount = i2769[4]
  i2768.aabb = i2769[5]
  var i2771 = i2769[6]
  var i2770 = []
  for(var i = 0; i < i2771.length; i += 1) {
    i2770.push( !!i2771[i + 0] );
  }
  i2768.streams = i2770
  i2768.vertices = i2769[7]
  var i2773 = i2769[8]
  var i2772 = []
  for(var i = 0; i < i2773.length; i += 1) {
    i2772.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i2773[i + 0]) );
  }
  i2768.subMeshes = i2772
  var i2775 = i2769[9]
  var i2774 = []
  for(var i = 0; i < i2775.length; i += 16) {
    i2774.push( new pc.Mat4().setData(i2775[i + 0], i2775[i + 1], i2775[i + 2], i2775[i + 3],  i2775[i + 4], i2775[i + 5], i2775[i + 6], i2775[i + 7],  i2775[i + 8], i2775[i + 9], i2775[i + 10], i2775[i + 11],  i2775[i + 12], i2775[i + 13], i2775[i + 14], i2775[i + 15]) );
  }
  i2768.bindposes = i2774
  var i2777 = i2769[10]
  var i2776 = []
  for(var i = 0; i < i2777.length; i += 1) {
    i2776.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i2777[i + 0]) );
  }
  i2768.blendShapes = i2776
  return i2768
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i2782 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i2783 = data
  i2782.triangles = i2783[0]
  return i2782
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i2788 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i2789 = data
  i2788.name = i2789[0]
  var i2791 = i2789[1]
  var i2790 = []
  for(var i = 0; i < i2791.length; i += 1) {
    i2790.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i2791[i + 0]) );
  }
  i2788.frames = i2790
  return i2788
}

Deserializers["Saeeh.ModelView"] = function (request, data, root) {
  var i2792 = root || request.c( 'Saeeh.ModelView' )
  var i2793 = data
  var i2795 = i2793[0]
  var i2794 = []
  for(var i = 0; i < i2795.length; i += 2) {
  request.r(i2795[i + 0], i2795[i + 1], 2, i2794, '')
  }
  i2792.meshes = i2794
  var i2797 = i2793[1]
  var i2796 = []
  for(var i = 0; i < i2797.length; i += 2) {
  request.r(i2797[i + 0], i2797[i + 1], 2, i2796, '')
  }
  i2792.colliders = i2796
  var i2799 = i2793[2]
  var i2798 = []
  for(var i = 0; i < i2799.length; i += 2) {
  request.r(i2799[i + 0], i2799[i + 1], 2, i2798, '')
  }
  i2792.bodies = i2798
  request.r(i2793[3], i2793[4], 0, i2792, 'animator')
  request.r(i2793[5], i2793[6], 0, i2792, 'weaponHand')
  request.r(i2793[7], i2793[8], 0, i2792, 'leftHand')
  var i2801 = i2793[9]
  var i2800 = []
  for(var i = 0; i < i2801.length; i += 2) {
  request.r(i2801[i + 0], i2801[i + 1], 2, i2800, '')
  }
  i2792.trails = i2800
  request.r(i2793[10], i2793[11], 0, i2792, 'knockdownRecording')
  var i2803 = i2793[12]
  var i2802 = []
  for(var i = 0; i < i2803.length; i += 2) {
  request.r(i2803[i + 0], i2803[i + 1], 2, i2802, '')
  }
  i2792.knockdownBones = i2802
  return i2792
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i2814 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i2815 = data
  request.r(i2815[0], i2815[1], 0, i2814, 'animatorController')
  request.r(i2815[2], i2815[3], 0, i2814, 'avatar')
  i2814.updateMode = i2815[4]
  i2814.hasTransformHierarchy = !!i2815[5]
  i2814.applyRootMotion = !!i2815[6]
  var i2817 = i2815[7]
  var i2816 = []
  for(var i = 0; i < i2817.length; i += 2) {
  request.r(i2817[i + 0], i2817[i + 1], 2, i2816, '')
  }
  i2814.humanBones = i2816
  i2814.enabled = !!i2815[8]
  return i2814
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i2818 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i2819 = data
  request.r(i2819[0], i2819[1], 0, i2818, 'sharedMesh')
  var i2821 = i2819[2]
  var i2820 = []
  for(var i = 0; i < i2821.length; i += 2) {
  request.r(i2821[i + 0], i2821[i + 1], 2, i2820, '')
  }
  i2818.bones = i2820
  i2818.updateWhenOffscreen = !!i2819[3]
  i2818.localBounds = i2819[4]
  request.r(i2819[5], i2819[6], 0, i2818, 'rootBone')
  var i2823 = i2819[7]
  var i2822 = []
  for(var i = 0; i < i2823.length; i += 1) {
    i2822.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i2823[i + 0]) );
  }
  i2818.blendShapesWeights = i2822
  i2818.enabled = !!i2819[8]
  request.r(i2819[9], i2819[10], 0, i2818, 'sharedMaterial')
  var i2825 = i2819[11]
  var i2824 = []
  for(var i = 0; i < i2825.length; i += 2) {
  request.r(i2825[i + 0], i2825[i + 1], 2, i2824, '')
  }
  i2818.sharedMaterials = i2824
  i2818.receiveShadows = !!i2819[12]
  i2818.shadowCastingMode = i2819[13]
  i2818.sortingLayerID = i2819[14]
  i2818.sortingOrder = i2819[15]
  i2818.lightmapIndex = i2819[16]
  i2818.lightmapSceneIndex = i2819[17]
  i2818.lightmapScaleOffset = new pc.Vec4( i2819[18], i2819[19], i2819[20], i2819[21] )
  i2818.lightProbeUsage = i2819[22]
  i2818.reflectionProbeUsage = i2819[23]
  return i2818
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i2828 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i2829 = data
  i2828.weight = i2829[0]
  return i2828
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i2830 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i2831 = data
  request.r(i2831[0], i2831[1], 0, i2830, 'sharedMesh')
  return i2830
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i2832 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i2833 = data
  request.r(i2833[0], i2833[1], 0, i2832, 'additionalVertexStreams')
  i2832.enabled = !!i2833[2]
  request.r(i2833[3], i2833[4], 0, i2832, 'sharedMaterial')
  var i2835 = i2833[5]
  var i2834 = []
  for(var i = 0; i < i2835.length; i += 2) {
  request.r(i2835[i + 0], i2835[i + 1], 2, i2834, '')
  }
  i2832.sharedMaterials = i2834
  i2832.receiveShadows = !!i2833[6]
  i2832.shadowCastingMode = i2833[7]
  i2832.sortingLayerID = i2833[8]
  i2832.sortingOrder = i2833[9]
  i2832.lightmapIndex = i2833[10]
  i2832.lightmapSceneIndex = i2833[11]
  i2832.lightmapScaleOffset = new pc.Vec4( i2833[12], i2833[13], i2833[14], i2833[15] )
  i2832.lightProbeUsage = i2833[16]
  i2832.reflectionProbeUsage = i2833[17]
  return i2832
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.TrailRenderer"] = function (request, data, root) {
  var i2836 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.TrailRenderer' )
  var i2837 = data
  var i2839 = i2837[0]
  var i2838 = []
  for(var i = 0; i < i2839.length; i += 3) {
    i2838.push( new pc.Vec3( i2839[i + 0], i2839[i + 1], i2839[i + 2] ) );
  }
  i2836.positions = i2838
  i2836.positionCount = i2837[1]
  i2836.time = i2837[2]
  i2836.startWidth = i2837[3]
  i2836.endWidth = i2837[4]
  i2836.widthMultiplier = i2837[5]
  i2836.autodestruct = !!i2837[6]
  i2836.emitting = !!i2837[7]
  i2836.numCornerVertices = i2837[8]
  i2836.numCapVertices = i2837[9]
  i2836.minVertexDistance = i2837[10]
  i2836.colorGradient = i2837[11] ? new pc.ColorGradient(i2837[11][0], i2837[11][1], i2837[11][2]) : null
  i2836.startColor = new pc.Color(i2837[12], i2837[13], i2837[14], i2837[15])
  i2836.endColor = new pc.Color(i2837[16], i2837[17], i2837[18], i2837[19])
  i2836.generateLightingData = !!i2837[20]
  i2836.textureMode = i2837[21]
  i2836.alignment = i2837[22]
  i2836.widthCurve = new pc.AnimationCurve( { keys_flow: i2837[23] } )
  i2836.enabled = !!i2837[24]
  request.r(i2837[25], i2837[26], 0, i2836, 'sharedMaterial')
  var i2841 = i2837[27]
  var i2840 = []
  for(var i = 0; i < i2841.length; i += 2) {
  request.r(i2841[i + 0], i2841[i + 1], 2, i2840, '')
  }
  i2836.sharedMaterials = i2840
  i2836.receiveShadows = !!i2837[28]
  i2836.shadowCastingMode = i2837[29]
  i2836.sortingLayerID = i2837[30]
  i2836.sortingOrder = i2837[31]
  i2836.lightmapIndex = i2837[32]
  i2836.lightmapSceneIndex = i2837[33]
  i2836.lightmapScaleOffset = new pc.Vec4( i2837[34], i2837[35], i2837[36], i2837[37] )
  i2836.lightProbeUsage = i2837[38]
  i2836.reflectionProbeUsage = i2837[39]
  return i2836
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i2844 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i2845 = data
  i2844.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i2845[0], i2844.main)
  i2844.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i2845[1], i2844.colorBySpeed)
  i2844.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i2845[2], i2844.colorOverLifetime)
  i2844.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i2845[3], i2844.emission)
  i2844.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i2845[4], i2844.rotationBySpeed)
  i2844.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i2845[5], i2844.rotationOverLifetime)
  i2844.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i2845[6], i2844.shape)
  i2844.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i2845[7], i2844.sizeBySpeed)
  i2844.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i2845[8], i2844.sizeOverLifetime)
  i2844.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i2845[9], i2844.textureSheetAnimation)
  i2844.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i2845[10], i2844.velocityOverLifetime)
  i2844.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i2845[11], i2844.noise)
  i2844.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i2845[12], i2844.inheritVelocity)
  i2844.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i2845[13], i2844.forceOverLifetime)
  i2844.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i2845[14], i2844.limitVelocityOverLifetime)
  i2844.useAutoRandomSeed = !!i2845[15]
  i2844.randomSeed = i2845[16]
  return i2844
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i2846 = root || new pc.ParticleSystemMain()
  var i2847 = data
  i2846.duration = i2847[0]
  i2846.loop = !!i2847[1]
  i2846.prewarm = !!i2847[2]
  i2846.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[3], i2846.startDelay)
  i2846.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[4], i2846.startLifetime)
  i2846.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[5], i2846.startSpeed)
  i2846.startSize3D = !!i2847[6]
  i2846.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[7], i2846.startSizeX)
  i2846.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[8], i2846.startSizeY)
  i2846.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[9], i2846.startSizeZ)
  i2846.startRotation3D = !!i2847[10]
  i2846.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[11], i2846.startRotationX)
  i2846.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[12], i2846.startRotationY)
  i2846.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[13], i2846.startRotationZ)
  i2846.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2847[14], i2846.startColor)
  i2846.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2847[15], i2846.gravityModifier)
  i2846.simulationSpace = i2847[16]
  request.r(i2847[17], i2847[18], 0, i2846, 'customSimulationSpace')
  i2846.simulationSpeed = i2847[19]
  i2846.useUnscaledTime = !!i2847[20]
  i2846.scalingMode = i2847[21]
  i2846.playOnAwake = !!i2847[22]
  i2846.maxParticles = i2847[23]
  i2846.emitterVelocityMode = i2847[24]
  i2846.stopAction = i2847[25]
  return i2846
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i2848 = root || new pc.MinMaxCurve()
  var i2849 = data
  i2848.mode = i2849[0]
  i2848.curveMin = new pc.AnimationCurve( { keys_flow: i2849[1] } )
  i2848.curveMax = new pc.AnimationCurve( { keys_flow: i2849[2] } )
  i2848.curveMultiplier = i2849[3]
  i2848.constantMin = i2849[4]
  i2848.constantMax = i2849[5]
  return i2848
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i2850 = root || new pc.MinMaxGradient()
  var i2851 = data
  i2850.mode = i2851[0]
  i2850.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2851[1], i2850.gradientMin)
  i2850.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2851[2], i2850.gradientMax)
  i2850.colorMin = new pc.Color(i2851[3], i2851[4], i2851[5], i2851[6])
  i2850.colorMax = new pc.Color(i2851[7], i2851[8], i2851[9], i2851[10])
  return i2850
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i2852 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i2853 = data
  i2852.mode = i2853[0]
  var i2855 = i2853[1]
  var i2854 = []
  for(var i = 0; i < i2855.length; i += 1) {
    i2854.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i2855[i + 0]) );
  }
  i2852.colorKeys = i2854
  var i2857 = i2853[2]
  var i2856 = []
  for(var i = 0; i < i2857.length; i += 1) {
    i2856.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i2857[i + 0]) );
  }
  i2852.alphaKeys = i2856
  return i2852
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i2858 = root || new pc.ParticleSystemColorBySpeed()
  var i2859 = data
  i2858.enabled = !!i2859[0]
  i2858.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2859[1], i2858.color)
  i2858.range = new pc.Vec2( i2859[2], i2859[3] )
  return i2858
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i2862 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i2863 = data
  i2862.color = new pc.Color(i2863[0], i2863[1], i2863[2], i2863[3])
  i2862.time = i2863[4]
  return i2862
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i2866 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i2867 = data
  i2866.alpha = i2867[0]
  i2866.time = i2867[1]
  return i2866
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i2868 = root || new pc.ParticleSystemColorOverLifetime()
  var i2869 = data
  i2868.enabled = !!i2869[0]
  i2868.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2869[1], i2868.color)
  return i2868
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i2870 = root || new pc.ParticleSystemEmitter()
  var i2871 = data
  i2870.enabled = !!i2871[0]
  i2870.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2871[1], i2870.rateOverTime)
  i2870.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2871[2], i2870.rateOverDistance)
  var i2873 = i2871[3]
  var i2872 = []
  for(var i = 0; i < i2873.length; i += 1) {
    i2872.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i2873[i + 0]) );
  }
  i2870.bursts = i2872
  return i2870
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i2876 = root || new pc.ParticleSystemBurst()
  var i2877 = data
  i2876.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2877[0], i2876.count)
  i2876.cycleCount = i2877[1]
  i2876.minCount = i2877[2]
  i2876.maxCount = i2877[3]
  i2876.repeatInterval = i2877[4]
  i2876.time = i2877[5]
  return i2876
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i2878 = root || new pc.ParticleSystemRotationBySpeed()
  var i2879 = data
  i2878.enabled = !!i2879[0]
  i2878.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2879[1], i2878.x)
  i2878.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2879[2], i2878.y)
  i2878.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2879[3], i2878.z)
  i2878.separateAxes = !!i2879[4]
  i2878.range = new pc.Vec2( i2879[5], i2879[6] )
  return i2878
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i2880 = root || new pc.ParticleSystemRotationOverLifetime()
  var i2881 = data
  i2880.enabled = !!i2881[0]
  i2880.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[1], i2880.x)
  i2880.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[2], i2880.y)
  i2880.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[3], i2880.z)
  i2880.separateAxes = !!i2881[4]
  return i2880
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i2882 = root || new pc.ParticleSystemShape()
  var i2883 = data
  i2882.enabled = !!i2883[0]
  i2882.shapeType = i2883[1]
  i2882.randomDirectionAmount = i2883[2]
  i2882.sphericalDirectionAmount = i2883[3]
  i2882.randomPositionAmount = i2883[4]
  i2882.alignToDirection = !!i2883[5]
  i2882.radius = i2883[6]
  i2882.radiusMode = i2883[7]
  i2882.radiusSpread = i2883[8]
  i2882.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[9], i2882.radiusSpeed)
  i2882.radiusThickness = i2883[10]
  i2882.angle = i2883[11]
  i2882.length = i2883[12]
  i2882.boxThickness = new pc.Vec3( i2883[13], i2883[14], i2883[15] )
  i2882.meshShapeType = i2883[16]
  request.r(i2883[17], i2883[18], 0, i2882, 'mesh')
  request.r(i2883[19], i2883[20], 0, i2882, 'meshRenderer')
  request.r(i2883[21], i2883[22], 0, i2882, 'skinnedMeshRenderer')
  i2882.useMeshMaterialIndex = !!i2883[23]
  i2882.meshMaterialIndex = i2883[24]
  i2882.useMeshColors = !!i2883[25]
  i2882.normalOffset = i2883[26]
  i2882.arc = i2883[27]
  i2882.arcMode = i2883[28]
  i2882.arcSpread = i2883[29]
  i2882.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[30], i2882.arcSpeed)
  i2882.donutRadius = i2883[31]
  i2882.position = new pc.Vec3( i2883[32], i2883[33], i2883[34] )
  i2882.rotation = new pc.Vec3( i2883[35], i2883[36], i2883[37] )
  i2882.scale = new pc.Vec3( i2883[38], i2883[39], i2883[40] )
  return i2882
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i2884 = root || new pc.ParticleSystemSizeBySpeed()
  var i2885 = data
  i2884.enabled = !!i2885[0]
  i2884.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2885[1], i2884.x)
  i2884.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2885[2], i2884.y)
  i2884.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2885[3], i2884.z)
  i2884.separateAxes = !!i2885[4]
  i2884.range = new pc.Vec2( i2885[5], i2885[6] )
  return i2884
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i2886 = root || new pc.ParticleSystemSizeOverLifetime()
  var i2887 = data
  i2886.enabled = !!i2887[0]
  i2886.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2887[1], i2886.x)
  i2886.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2887[2], i2886.y)
  i2886.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2887[3], i2886.z)
  i2886.separateAxes = !!i2887[4]
  return i2886
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i2888 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i2889 = data
  i2888.enabled = !!i2889[0]
  i2888.mode = i2889[1]
  i2888.animation = i2889[2]
  i2888.numTilesX = i2889[3]
  i2888.numTilesY = i2889[4]
  i2888.useRandomRow = !!i2889[5]
  i2888.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[6], i2888.frameOverTime)
  i2888.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[7], i2888.startFrame)
  i2888.cycleCount = i2889[8]
  i2888.rowIndex = i2889[9]
  i2888.flipU = i2889[10]
  i2888.flipV = i2889[11]
  i2888.spriteCount = i2889[12]
  var i2891 = i2889[13]
  var i2890 = []
  for(var i = 0; i < i2891.length; i += 2) {
  request.r(i2891[i + 0], i2891[i + 1], 2, i2890, '')
  }
  i2888.sprites = i2890
  return i2888
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i2894 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i2895 = data
  i2894.enabled = !!i2895[0]
  i2894.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[1], i2894.x)
  i2894.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[2], i2894.y)
  i2894.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[3], i2894.z)
  i2894.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[4], i2894.radial)
  i2894.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[5], i2894.speedModifier)
  i2894.space = i2895[6]
  i2894.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[7], i2894.orbitalX)
  i2894.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[8], i2894.orbitalY)
  i2894.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[9], i2894.orbitalZ)
  i2894.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[10], i2894.orbitalOffsetX)
  i2894.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[11], i2894.orbitalOffsetY)
  i2894.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2895[12], i2894.orbitalOffsetZ)
  return i2894
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i2896 = root || new pc.ParticleSystemNoise()
  var i2897 = data
  i2896.enabled = !!i2897[0]
  i2896.separateAxes = !!i2897[1]
  i2896.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[2], i2896.strengthX)
  i2896.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[3], i2896.strengthY)
  i2896.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[4], i2896.strengthZ)
  i2896.frequency = i2897[5]
  i2896.damping = !!i2897[6]
  i2896.octaveCount = i2897[7]
  i2896.octaveMultiplier = i2897[8]
  i2896.octaveScale = i2897[9]
  i2896.quality = i2897[10]
  i2896.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[11], i2896.scrollSpeed)
  i2896.scrollSpeedMultiplier = i2897[12]
  i2896.remapEnabled = !!i2897[13]
  i2896.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[14], i2896.remapX)
  i2896.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[15], i2896.remapY)
  i2896.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[16], i2896.remapZ)
  i2896.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[17], i2896.positionAmount)
  i2896.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[18], i2896.rotationAmount)
  i2896.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[19], i2896.sizeAmount)
  return i2896
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i2898 = root || new pc.ParticleSystemInheritVelocity()
  var i2899 = data
  i2898.enabled = !!i2899[0]
  i2898.mode = i2899[1]
  i2898.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2899[2], i2898.curve)
  return i2898
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i2900 = root || new pc.ParticleSystemForceOverLifetime()
  var i2901 = data
  i2900.enabled = !!i2901[0]
  i2900.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2901[1], i2900.x)
  i2900.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2901[2], i2900.y)
  i2900.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2901[3], i2900.z)
  i2900.space = i2901[4]
  i2900.randomized = !!i2901[5]
  return i2900
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i2902 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i2903 = data
  i2902.enabled = !!i2903[0]
  i2902.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2903[1], i2902.limit)
  i2902.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2903[2], i2902.limitX)
  i2902.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2903[3], i2902.limitY)
  i2902.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2903[4], i2902.limitZ)
  i2902.dampen = i2903[5]
  i2902.separateAxes = !!i2903[6]
  i2902.space = i2903[7]
  i2902.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2903[8], i2902.drag)
  i2902.multiplyDragByParticleSize = !!i2903[9]
  i2902.multiplyDragByParticleVelocity = !!i2903[10]
  return i2902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i2904 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i2905 = data
  request.r(i2905[0], i2905[1], 0, i2904, 'mesh')
  i2904.meshCount = i2905[2]
  i2904.activeVertexStreamsCount = i2905[3]
  i2904.alignment = i2905[4]
  i2904.renderMode = i2905[5]
  i2904.sortMode = i2905[6]
  i2904.lengthScale = i2905[7]
  i2904.velocityScale = i2905[8]
  i2904.cameraVelocityScale = i2905[9]
  i2904.normalDirection = i2905[10]
  i2904.sortingFudge = i2905[11]
  i2904.minParticleSize = i2905[12]
  i2904.maxParticleSize = i2905[13]
  i2904.pivot = new pc.Vec3( i2905[14], i2905[15], i2905[16] )
  request.r(i2905[17], i2905[18], 0, i2904, 'trailMaterial')
  i2904.applyActiveColorSpace = !!i2905[19]
  i2904.enabled = !!i2905[20]
  request.r(i2905[21], i2905[22], 0, i2904, 'sharedMaterial')
  var i2907 = i2905[23]
  var i2906 = []
  for(var i = 0; i < i2907.length; i += 2) {
  request.r(i2907[i + 0], i2907[i + 1], 2, i2906, '')
  }
  i2904.sharedMaterials = i2906
  i2904.receiveShadows = !!i2905[24]
  i2904.shadowCastingMode = i2905[25]
  i2904.sortingLayerID = i2905[26]
  i2904.sortingOrder = i2905[27]
  i2904.lightmapIndex = i2905[28]
  i2904.lightmapSceneIndex = i2905[29]
  i2904.lightmapScaleOffset = new pc.Vec4( i2905[30], i2905[31], i2905[32], i2905[33] )
  i2904.lightProbeUsage = i2905[34]
  i2904.reflectionProbeUsage = i2905[35]
  return i2904
}

Deserializers["TrailUVScroll"] = function (request, data, root) {
  var i2908 = root || request.c( 'TrailUVScroll' )
  var i2909 = data
  request.r(i2909[0], i2909[1], 0, i2908, 'targetRenderer')
  i2908.materialId = i2909[2]
  i2908.scrollSpeedX = i2909[3]
  i2908.scrollSpeedY = i2909[4]
  return i2908
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i2910 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i2911 = data
  i2910.center = new pc.Vec3( i2911[0], i2911[1], i2911[2] )
  i2910.size = new pc.Vec3( i2911[3], i2911[4], i2911[5] )
  i2910.enabled = !!i2911[6]
  i2910.isTrigger = !!i2911[7]
  request.r(i2911[8], i2911[9], 0, i2910, 'material')
  return i2910
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SphereCollider"] = function (request, data, root) {
  var i2912 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SphereCollider' )
  var i2913 = data
  i2912.center = new pc.Vec3( i2913[0], i2913[1], i2913[2] )
  i2912.radius = i2913[3]
  i2912.enabled = !!i2913[4]
  i2912.isTrigger = !!i2913[5]
  request.r(i2913[6], i2913[7], 0, i2912, 'material')
  return i2912
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i2914 = root || request.c( 'TMPro.TextMeshPro' )
  var i2915 = data
  i2914._SortingLayer = i2915[0]
  i2914._SortingLayerID = i2915[1]
  i2914._SortingOrder = i2915[2]
  i2914.m_hasFontAssetChanged = !!i2915[3]
  request.r(i2915[4], i2915[5], 0, i2914, 'm_renderer')
  i2914.m_maskType = i2915[6]
  i2914.m_text = i2915[7]
  i2914.m_isRightToLeft = !!i2915[8]
  request.r(i2915[9], i2915[10], 0, i2914, 'm_fontAsset')
  request.r(i2915[11], i2915[12], 0, i2914, 'm_sharedMaterial')
  var i2917 = i2915[13]
  var i2916 = []
  for(var i = 0; i < i2917.length; i += 2) {
  request.r(i2917[i + 0], i2917[i + 1], 2, i2916, '')
  }
  i2914.m_fontSharedMaterials = i2916
  request.r(i2915[14], i2915[15], 0, i2914, 'm_fontMaterial')
  var i2919 = i2915[16]
  var i2918 = []
  for(var i = 0; i < i2919.length; i += 2) {
  request.r(i2919[i + 0], i2919[i + 1], 2, i2918, '')
  }
  i2914.m_fontMaterials = i2918
  i2914.m_fontColor32 = UnityEngine.Color32.ConstructColor(i2915[17], i2915[18], i2915[19], i2915[20])
  i2914.m_fontColor = new pc.Color(i2915[21], i2915[22], i2915[23], i2915[24])
  i2914.m_enableVertexGradient = !!i2915[25]
  i2914.m_colorMode = i2915[26]
  i2914.m_fontColorGradient = request.d('TMPro.VertexGradient', i2915[27], i2914.m_fontColorGradient)
  request.r(i2915[28], i2915[29], 0, i2914, 'm_fontColorGradientPreset')
  request.r(i2915[30], i2915[31], 0, i2914, 'm_spriteAsset')
  i2914.m_tintAllSprites = !!i2915[32]
  request.r(i2915[33], i2915[34], 0, i2914, 'm_StyleSheet')
  i2914.m_TextStyleHashCode = i2915[35]
  i2914.m_overrideHtmlColors = !!i2915[36]
  i2914.m_faceColor = UnityEngine.Color32.ConstructColor(i2915[37], i2915[38], i2915[39], i2915[40])
  i2914.m_fontSize = i2915[41]
  i2914.m_fontSizeBase = i2915[42]
  i2914.m_fontWeight = i2915[43]
  i2914.m_enableAutoSizing = !!i2915[44]
  i2914.m_fontSizeMin = i2915[45]
  i2914.m_fontSizeMax = i2915[46]
  i2914.m_fontStyle = i2915[47]
  i2914.m_HorizontalAlignment = i2915[48]
  i2914.m_VerticalAlignment = i2915[49]
  i2914.m_textAlignment = i2915[50]
  i2914.m_characterSpacing = i2915[51]
  i2914.m_characterHorizontalScale = i2915[52]
  i2914.m_wordSpacing = i2915[53]
  i2914.m_lineSpacing = i2915[54]
  i2914.m_lineSpacingMax = i2915[55]
  i2914.m_paragraphSpacing = i2915[56]
  i2914.m_charWidthMaxAdj = i2915[57]
  i2914.m_TextWrappingMode = i2915[58]
  i2914.m_wordWrappingRatios = i2915[59]
  i2914.m_overflowMode = i2915[60]
  request.r(i2915[61], i2915[62], 0, i2914, 'm_linkedTextComponent')
  request.r(i2915[63], i2915[64], 0, i2914, 'parentLinkedComponent')
  i2914.m_enableKerning = !!i2915[65]
  var i2921 = i2915[66]
  var i2920 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i2921.length; i += 1) {
    i2920.add(i2921[i + 0]);
  }
  i2914.m_ActiveFontFeatures = i2920
  i2914.m_enableExtraPadding = !!i2915[67]
  i2914.checkPaddingRequired = !!i2915[68]
  i2914.m_isRichText = !!i2915[69]
  i2914.m_parseCtrlCharacters = !!i2915[70]
  i2914.m_isOrthographic = !!i2915[71]
  i2914.m_isCullingEnabled = !!i2915[72]
  i2914.m_horizontalMapping = i2915[73]
  i2914.m_verticalMapping = i2915[74]
  i2914.m_uvLineOffset = i2915[75]
  i2914.m_geometrySortingOrder = i2915[76]
  i2914.m_IsTextObjectScaleStatic = !!i2915[77]
  i2914.m_VertexBufferAutoSizeReduction = !!i2915[78]
  i2914.m_useMaxVisibleDescender = !!i2915[79]
  i2914.m_pageToDisplay = i2915[80]
  i2914.m_margin = new pc.Vec4( i2915[81], i2915[82], i2915[83], i2915[84] )
  i2914.m_isUsingLegacyAnimationComponent = !!i2915[85]
  i2914.m_isVolumetricText = !!i2915[86]
  request.r(i2915[87], i2915[88], 0, i2914, 'm_Material')
  i2914.m_EmojiFallbackSupport = !!i2915[89]
  i2914.m_Maskable = !!i2915[90]
  i2914.m_Color = new pc.Color(i2915[91], i2915[92], i2915[93], i2915[94])
  i2914.m_RaycastTarget = !!i2915[95]
  i2914.m_RaycastPadding = new pc.Vec4( i2915[96], i2915[97], i2915[98], i2915[99] )
  return i2914
}

Deserializers["TreadmillSpeedBurstItem"] = function (request, data, root) {
  var i2922 = root || request.c( 'TreadmillSpeedBurstItem' )
  var i2923 = data
  request.r(i2923[0], i2923[1], 0, i2922, 'iconRenderer')
  request.r(i2923[2], i2923[3], 0, i2922, 'valueText')
  return i2922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i2924 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i2925 = data
  i2924.color = new pc.Color(i2925[0], i2925[1], i2925[2], i2925[3])
  request.r(i2925[4], i2925[5], 0, i2924, 'sprite')
  i2924.flipX = !!i2925[6]
  i2924.flipY = !!i2925[7]
  i2924.drawMode = i2925[8]
  i2924.size = new pc.Vec2( i2925[9], i2925[10] )
  i2924.tileMode = i2925[11]
  i2924.adaptiveModeThreshold = i2925[12]
  i2924.maskInteraction = i2925[13]
  i2924.spriteSortPoint = i2925[14]
  i2924.enabled = !!i2925[15]
  request.r(i2925[16], i2925[17], 0, i2924, 'sharedMaterial')
  var i2927 = i2925[18]
  var i2926 = []
  for(var i = 0; i < i2927.length; i += 2) {
  request.r(i2927[i + 0], i2927[i + 1], 2, i2926, '')
  }
  i2924.sharedMaterials = i2926
  i2924.receiveShadows = !!i2925[19]
  i2924.shadowCastingMode = i2925[20]
  i2924.sortingLayerID = i2925[21]
  i2924.sortingOrder = i2925[22]
  i2924.lightmapIndex = i2925[23]
  i2924.lightmapSceneIndex = i2925[24]
  i2924.lightmapScaleOffset = new pc.Vec4( i2925[25], i2925[26], i2925[27], i2925[28] )
  i2924.lightProbeUsage = i2925[29]
  i2924.reflectionProbeUsage = i2925[30]
  return i2924
}

Deserializers["Saeeh.WorldBillboard"] = function (request, data, root) {
  var i2928 = root || request.c( 'Saeeh.WorldBillboard' )
  var i2929 = data
  request.r(i2929[0], i2929[1], 0, i2928, 'text')
  request.r(i2929[2], i2929[3], 0, i2928, 'star')
  request.r(i2929[4], i2929[5], 0, i2928, 'labelRenderer')
  return i2928
}

Deserializers["EggWorldInfo"] = function (request, data, root) {
  var i2930 = root || request.c( 'EggWorldInfo' )
  var i2931 = data
  request.r(i2931[0], i2931[1], 0, i2930, 'titleText')
  request.r(i2931[2], i2931[3], 0, i2930, 'cooldownText')
  var i2933 = i2931[4]
  var i2932 = []
  for(var i = 0; i < i2933.length; i += 4) {
    i2932.push( new pc.Color(i2933[i + 0], i2933[i + 1], i2933[i + 2], i2933[i + 3]) );
  }
  i2930.rarityColors = i2932
  i2930.saturationBoost = i2931[5]
  i2930.tint = i2931[6]
  i2930.hueShift = i2931[7]
  return i2930
}

Deserializers["PetIncomePopup"] = function (request, data, root) {
  var i2936 = root || request.c( 'PetIncomePopup' )
  var i2937 = data
  request.r(i2937[0], i2937[1], 0, i2936, 'valueText')
  i2936.lifetime = i2937[2]
  i2936.riseDistance = i2937[3]
  i2936.fontSize = i2937[4]
  i2936.textColor = new pc.Color(i2937[5], i2937[6], i2937[7], i2937[8])
  return i2936
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i2938 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i2939 = data
  i2938.name = i2939[0]
  i2938.atlasId = i2939[1]
  i2938.mipmapCount = i2939[2]
  i2938.hdr = !!i2939[3]
  i2938.size = i2939[4]
  i2938.anisoLevel = i2939[5]
  i2938.filterMode = i2939[6]
  var i2941 = i2939[7]
  var i2940 = []
  for(var i = 0; i < i2941.length; i += 4) {
    i2940.push( UnityEngine.Rect.MinMaxRect(i2941[i + 0], i2941[i + 1], i2941[i + 2], i2941[i + 3]) );
  }
  i2938.rects = i2940
  i2938.wrapU = i2939[8]
  i2938.wrapV = i2939[9]
  return i2938
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i2944 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i2945 = data
  i2944.name = i2945[0]
  i2944.index = i2945[1]
  i2944.startup = !!i2945[2]
  return i2944
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i2946 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i2947 = data
  i2946.aspect = i2947[0]
  i2946.orthographic = !!i2947[1]
  i2946.orthographicSize = i2947[2]
  i2946.backgroundColor = new pc.Color(i2947[3], i2947[4], i2947[5], i2947[6])
  i2946.nearClipPlane = i2947[7]
  i2946.farClipPlane = i2947[8]
  i2946.fieldOfView = i2947[9]
  i2946.depth = i2947[10]
  i2946.clearFlags = i2947[11]
  i2946.cullingMask = i2947[12]
  i2946.rect = i2947[13]
  request.r(i2947[14], i2947[15], 0, i2946, 'targetTexture')
  i2946.usePhysicalProperties = !!i2947[16]
  i2946.focalLength = i2947[17]
  i2946.sensorSize = new pc.Vec2( i2947[18], i2947[19] )
  i2946.lensShift = new pc.Vec2( i2947[20], i2947[21] )
  i2946.gateFit = i2947[22]
  i2946.commandBufferCount = i2947[23]
  i2946.cameraType = i2947[24]
  i2946.enabled = !!i2947[25]
  return i2946
}

Deserializers["Saeeh.EggCamera"] = function (request, data, root) {
  var i2948 = root || request.c( 'Saeeh.EggCamera' )
  var i2949 = data
  request.r(i2949[0], i2949[1], 0, i2948, 'target')
  i2948.distance = i2949[2]
  i2948.pitch = i2949[3]
  i2948.yaw = i2949[4]
  request.r(i2949[5], i2949[6], 0, i2948, 'hud')
  request.r(i2949[7], i2949[8], 0, i2948, 'sceneCamera')
  request.r(i2949[9], i2949[10], 0, i2948, 'obstacles')
  i2948.safeArea = UnityEngine.Rect.MinMaxRect(i2949[11], i2949[12], i2949[13], i2949[14])
  i2948.mapArea = UnityEngine.Rect.MinMaxRect(i2949[15], i2949[16], i2949[17], i2949[18])
  return i2948
}

Deserializers["CameraObstacleAvoider"] = function (request, data, root) {
  var i2950 = root || request.c( 'CameraObstacleAvoider' )
  var i2951 = data
  i2950.obstacleMask = UnityEngine.LayerMask.FromIntegerValue( i2951[0] )
  i2950.obstacleTag = i2951[1]
  i2950.cameraRadius = i2951[2]
  i2950.obstaclePadding = i2951[3]
  i2950.minimumDistance = i2951[4]
  i2950.returnSharpness = i2951[5]
  return i2950
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i2952 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i2953 = data
  i2952.type = i2953[0]
  i2952.color = new pc.Color(i2953[1], i2953[2], i2953[3], i2953[4])
  i2952.cullingMask = i2953[5]
  i2952.intensity = i2953[6]
  i2952.range = i2953[7]
  i2952.spotAngle = i2953[8]
  i2952.shadows = i2953[9]
  i2952.shadowNormalBias = i2953[10]
  i2952.shadowBias = i2953[11]
  i2952.shadowStrength = i2953[12]
  i2952.shadowResolution = i2953[13]
  i2952.lightmapBakeType = i2953[14]
  i2952.renderMode = i2953[15]
  request.r(i2953[16], i2953[17], 0, i2952, 'cookie')
  i2952.cookieSize = i2953[18]
  i2952.shadowNearPlane = i2953[19]
  i2952.occlusionMaskChannel = i2953[20]
  i2952.isBaked = !!i2953[21]
  i2952.mixedLightingMode = i2953[22]
  i2952.enabled = !!i2953[23]
  return i2952
}

Deserializers["SkyCycle"] = function (request, data, root) {
  var i2954 = root || request.c( 'SkyCycle' )
  var i2955 = data
  i2954.timeOfDay = i2955[0]
  i2954.dayStartHour = i2955[1]
  i2954.dayEndHour = i2955[2]
  i2954.nightHour = i2955[3]
  i2954.duskSeconds = i2955[4]
  request.r(i2955[5], i2955[6], 0, i2954, 'sunLight')
  request.r(i2955[7], i2955[8], 0, i2954, 'skyboxMaterial')
  request.r(i2955[9], i2955[10], 0, i2954, 'petMaterial')
  i2954.sunYaw = i2955[11]
  i2954.orbitTilt = i2955[12]
  i2954.sunIntensity = i2955[13]
  i2954.moonIntensity = i2955[14]
  i2954.moonColor = new pc.Color(i2955[15], i2955[16], i2955[17], i2955[18])
  i2954.sunSizeDegrees = i2955[19]
  i2954.moonSizeDegrees = i2955[20]
  i2954.sunColor = i2955[21] ? new pc.ColorGradient(i2955[21][0], i2955[21][1], i2955[21][2]) : null
  i2954.skyTop = i2955[22] ? new pc.ColorGradient(i2955[22][0], i2955[22][1], i2955[22][2]) : null
  i2954.skyHorizon = i2955[23] ? new pc.ColorGradient(i2955[23][0], i2955[23][1], i2955[23][2]) : null
  i2954.skyBottom = i2955[24] ? new pc.ColorGradient(i2955[24][0], i2955[24][1], i2955[24][2]) : null
  i2954.ambientSky = i2955[25] ? new pc.ColorGradient(i2955[25][0], i2955[25][1], i2955[25][2]) : null
  i2954.ambientEquator = i2955[26] ? new pc.ColorGradient(i2955[26][0], i2955[26][1], i2955[26][2]) : null
  i2954.ambientGround = i2955[27] ? new pc.ColorGradient(i2955[27][0], i2955[27][1], i2955[27][2]) : null
  i2954.fogFollowsHorizon = !!i2955[28]
  i2954.petEmissionDay = i2955[29]
  i2954.petEmissionNight = i2955[30]
  i2954.cloudCover = i2955[31]
  i2954.cloudOpacity = i2955[32]
  i2954.cloudScale = i2955[33]
  i2954.cloudWind = new pc.Vec2( i2955[34], i2955[35] )
  i2954.cloudColor = i2955[36] ? new pc.ColorGradient(i2955[36][0], i2955[36][1], i2955[36][2]) : null
  return i2954
}

Deserializers["Saeeh.GameController"] = function (request, data, root) {
  var i2956 = root || request.c( 'Saeeh.GameController' )
  var i2957 = data
  request.r(i2957[0], i2957[1], 0, i2956, 'catalog')
  request.r(i2957[2], i2957[3], 0, i2956, 'world')
  request.r(i2957[4], i2957[5], 0, i2956, 'player')
  request.r(i2957[6], i2957[7], 0, i2956, 'hud')
  request.r(i2957[8], i2957[9], 0, i2956, 'sky')
  request.r(i2957[10], i2957[11], 0, i2956, 'treadmillBurst')
  request.r(i2957[12], i2957[13], 0, i2956, 'treadmillTrigger')
  request.r(i2957[14], i2957[15], 0, i2956, 'footsteps')
  request.r(i2957[16], i2957[17], 0, i2956, 'jumpSound')
  request.r(i2957[18], i2957[19], 0, i2956, 'attackSound')
  request.r(i2957[20], i2957[21], 0, i2956, 'warningSound')
  i2956.daySeconds = i2957[22]
  i2956.nightSeconds = i2957[23]
  i2956.nightHatchMultiplier = i2957[24]
  request.r(i2957[25], i2957[26], 0, i2956, 'gameplayCamera')
  request.r(i2957[27], i2957[28], 0, i2956, 'tutorialCamera')
  request.r(i2957[29], i2957[30], 0, i2956, 'nightWallTimer')
  request.r(i2957[31], i2957[32], 0, i2956, 'comeHome')
  request.r(i2957[33], i2957[34], 0, i2956, 'placeEgg')
  request.r(i2957[35], i2957[36], 0, i2956, 'hatchEgg')
  request.r(i2957[37], i2957[38], 0, i2956, 'upgradeSuccess')
  request.r(i2957[39], i2957[40], 0, i2956, 'upgradeFail')
  request.r(i2957[41], i2957[42], 0, i2956, 'crackEgg')
  request.r(i2957[43], i2957[44], 0, i2956, 'dayMusic')
  request.r(i2957[45], i2957[46], 0, i2956, 'nightMusic')
  request.r(i2957[47], i2957[48], 0, i2956, 'runMusic')
  request.r(i2957[49], i2957[50], 0, i2956, 'monsterSleep')
  request.r(i2957[51], i2957[52], 0, i2956, 'countdown')
  request.r(i2957[53], i2957[54], 0, i2956, 'countdownDone')
  request.r(i2957[55], i2957[56], 0, i2956, 'collectCoin')
  return i2956
}

Deserializers["Saeeh.EggWorld"] = function (request, data, root) {
  var i2958 = root || request.c( 'Saeeh.EggWorld' )
  var i2959 = data
  request.r(i2959[0], i2959[1], 0, i2958, 'catalog')
  var i2961 = i2959[2]
  var i2960 = []
  for(var i = 0; i < i2961.length; i += 2) {
  request.r(i2961[i + 0], i2961[i + 1], 2, i2960, '')
  }
  i2958.rivalPens = i2960
  request.r(i2959[3], i2959[4], 0, i2958, 'environmentRoot')
  request.r(i2959[5], i2959[6], 0, i2958, 'dynamicRoot')
  request.r(i2959[7], i2959[8], 0, i2958, 'penRoot')
  i2958.treadmillPosition = new pc.Vec3( i2959[9], i2959[10], i2959[11] )
  i2958.penPosition = new pc.Vec3( i2959[12], i2959[13], i2959[14] )
  i2958.playerSpawn = new pc.Vec3( i2959[15], i2959[16], i2959[17] )
  i2958.safeBoundaryZ = i2959[18]
  var i2963 = i2959[19]
  var i2962 = []
  for(var i = 0; i < i2963.length; i += 1) {
    i2962.push( request.d('Saeeh.EggZoneLayout', i2963[i + 0]) );
  }
  i2958.originalZones = i2962
  request.r(i2959[20], i2959[21], 0, i2958, 'nightWall')
  var i2965 = i2959[22]
  var i2964 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.WorldEgg')))
  for(var i = 0; i < i2965.length; i += 2) {
  request.r(i2965[i + 0], i2965[i + 1], 1, i2964, '')
  }
  i2958.eggs = i2964
  var i2967 = i2959[23]
  var i2966 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggActor')))
  for(var i = 0; i < i2967.length; i += 2) {
  request.r(i2967[i + 0], i2967[i + 1], 1, i2966, '')
  }
  i2958.actors = i2966
  var i2969 = i2959[24]
  var i2968 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggGuardian')))
  for(var i = 0; i < i2969.length; i += 2) {
  request.r(i2969[i + 0], i2969[i + 1], 1, i2968, '')
  }
  i2958.guardians = i2968
  request.r(i2959[25], i2959[26], 0, i2958, 'labelPrefab')
  request.r(i2959[27], i2959[28], 0, i2958, 'eggInfoPrefab')
  request.r(i2959[29], i2959[30], 0, i2958, 'incomePopupPrefab')
  i2958.penSurfaceY = i2959[31]
  request.r(i2959[32], i2959[33], 0, i2958, 'penPetInfo')
  request.r(i2959[34], i2959[35], 0, i2958, 'labelView')
  request.r(i2959[36], i2959[37], 0, i2958, 'penInfoView')
  request.r(i2959[38], i2959[39], 0, i2958, 'mapBindings')
  request.r(i2959[40], i2959[41], 0, i2958, 'tutorialDirection')
  request.r(i2959[42], i2959[43], 0, i2958, 'tutorialMarker')
  i2958.tutorialSafePoint = new pc.Vec3( i2959[44], i2959[45], i2959[46] )
  var i2971 = i2959[47]
  var i2970 = []
  for(var i = 0; i < i2971.length; i += 2) {
  request.r(i2971[i + 0], i2971[i + 1], 2, i2970, '')
  }
  i2958.rivalActors = i2970
  var i2973 = i2959[48]
  var i2972 = []
  for(var i = 0; i < i2973.length; i += 2) {
  request.r(i2973[i + 0], i2973[i + 1], 2, i2972, '')
  }
  i2958.residentViews = i2972
  var i2975 = i2959[49]
  var i2974 = []
  for(var i = 0; i < i2975.length; i += 2) {
  request.r(i2975[i + 0], i2975[i + 1], 2, i2974, '')
  }
  i2958.residentPets = i2974
  return i2958
}

Deserializers["Saeeh.EggZoneLayout"] = function (request, data, root) {
  var i2978 = root || request.c( 'Saeeh.EggZoneLayout' )
  var i2979 = data
  i2978.center = new pc.Vec3( i2979[0], i2979[1], i2979[2] )
  i2978.guardianHome = new pc.Vec3( i2979[3], i2979[4], i2979[5] )
  var i2981 = i2979[6]
  var i2980 = []
  for(var i = 0; i < i2981.length; i += 3) {
    i2980.push( new pc.Vec3( i2981[i + 0], i2981[i + 1], i2981[i + 2] ) );
  }
  i2978.nests = i2980
  var i2983 = i2979[7]
  var i2982 = []
  for(var i = 0; i < i2983.length; i += 2) {
  request.r(i2983[i + 0], i2983[i + 1], 2, i2982, '')
  }
  i2978.spawnPoints = i2982
  request.r(i2979[8], i2979[9], 0, i2978, 'guardian')
  request.r(i2979[10], i2979[11], 0, i2978, 'volume')
  request.r(i2979[12], i2979[13], 0, i2978, 'sleepEffect')
  request.r(i2979[14], i2979[15], 0, i2978, 'warningEffect')
  request.r(i2979[16], i2979[17], 0, i2978, 'warningBody')
  request.r(i2979[18], i2979[19], 0, i2978, 'recommendedSpeed')
  request.r(i2979[20], i2979[21], 0, i2978, 'recommendedCaption')
  request.r(i2979[22], i2979[23], 0, i2978, 'animator')
  return i2978
}

Deserializers["Saeeh.OriginalMapBindings"] = function (request, data, root) {
  var i2994 = root || request.c( 'Saeeh.OriginalMapBindings' )
  var i2995 = data
  request.r(i2995[0], i2995[1], 0, i2994, 'shops')
  request.r(i2995[2], i2995[3], 0, i2994, 'machine')
  request.r(i2995[4], i2995[5], 0, i2994, 'penUpgrade')
  request.r(i2995[6], i2995[7], 0, i2994, 'treadmillUpgrade')
  request.r(i2995[8], i2995[9], 0, i2994, 'treadmillBoardMesh')
  request.r(i2995[10], i2995[11], 0, i2994, 'treadmillNotification')
  var i2997 = i2995[12]
  var i2996 = []
  for(var i = 0; i < i2997.length; i += 2) {
  request.r(i2997[i + 0], i2997[i + 1], 2, i2996, '')
  }
  i2994.shopPoints = i2996
  var i2999 = i2995[13]
  var i2998 = []
  for(var i = 0; i < i2999.length; i += 2) {
  request.r(i2999[i + 0], i2999[i + 1], 2, i2998, '')
  }
  i2994.upgradeButtons = i2998
  var i3001 = i2995[14]
  var i3000 = []
  for(var i = 0; i < i3001.length; i += 2) {
  request.r(i3001[i + 0], i3001[i + 1], 2, i3000, '')
  }
  i2994.worldCanvases = i3000
  request.r(i2995[15], i2995[16], 0, i2994, 'speedBillboard')
  request.r(i2995[17], i2995[18], 0, i2994, 'fenceMesh')
  request.r(i2995[19], i2995[20], 0, i2994, 'fenceRenderer')
  request.r(i2995[21], i2995[22], 0, i2994, 'speedText')
  request.r(i2995[23], i2995[24], 0, i2994, 'treadmillLevel')
  request.r(i2995[25], i2995[26], 0, i2994, 'treadmillPrice')
  request.r(i2995[27], i2995[28], 0, i2994, 'penLevel')
  request.r(i2995[29], i2995[30], 0, i2994, 'penDetail')
  request.r(i2995[31], i2995[32], 0, i2994, 'penPrice')
  request.r(i2995[33], i2995[34], 0, i2994, 'treadmillModel')
  return i2994
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Rigidbody"] = function (request, data, root) {
  var i3004 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Rigidbody' )
  var i3005 = data
  i3004.mass = i3005[0]
  i3004.drag = i3005[1]
  i3004.angularDrag = i3005[2]
  i3004.useGravity = !!i3005[3]
  i3004.isKinematic = !!i3005[4]
  i3004.constraints = i3005[5]
  i3004.maxAngularVelocity = i3005[6]
  i3004.collisionDetectionMode = i3005[7]
  i3004.interpolation = i3005[8]
  return i3004
}

Deserializers["Saeeh.EndWallRing"] = function (request, data, root) {
  var i3006 = root || request.c( 'Saeeh.EndWallRing' )
  var i3007 = data
  request.r(i3007[0], i3007[1], 0, i3006, 'player')
  request.r(i3007[2], i3007[3], 0, i3006, 'hud')
  return i3006
}

Deserializers["TreadmillSpeedBurstEffect"] = function (request, data, root) {
  var i3008 = root || request.c( 'TreadmillSpeedBurstEffect' )
  var i3009 = data
  request.r(i3009[0], i3009[1], 0, i3008, 'iconMaterial')
  request.r(i3009[2], i3009[3], 0, i3008, 'burstItemPrefab')
  i3008.poolCapacity = i3009[4]
  i3008.playerOffset = new pc.Vec3( i3009[5], i3009[6], i3009[7] )
  i3008.coneAngle = i3009[8]
  i3008.minimumSpreadDistance = i3009[9]
  i3008.maximumSpreadDistance = i3009[10]
  i3008.spreadDuration = i3009[11]
  i3008.holdDuration = i3009[12]
  i3008.attractDuration = i3009[13]
  i3008.attractFadeStart = i3009[14]
  i3008.attractEndScale = i3009[15]
  request.r(i3009[16], i3009[17], 0, i3008, 'viewCamera')
  return i3008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterController"] = function (request, data, root) {
  var i3010 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterController' )
  var i3011 = data
  i3010.enabled = !!i3011[0]
  i3010.center = new pc.Vec3( i3011[1], i3011[2], i3011[3] )
  i3010.radius = i3011[4]
  i3010.height = i3011[5]
  i3010.minMoveDistance = i3011[6]
  i3010.skinWidth = i3011[7]
  i3010.enableOverlapRecovery = !!i3011[8]
  return i3010
}

Deserializers["Saeeh.EggActor"] = function (request, data, root) {
  var i3012 = root || request.c( 'Saeeh.EggActor' )
  var i3013 = data
  i3012.isBot = !!i3013[0]
  i3012.botIndex = i3013[1]
  request.r(i3013[2], i3013[3], 0, i3012, 'motor')
  request.r(i3013[4], i3013[5], 0, i3012, 'footstepDust')
  request.r(i3013[6], i3013[7], 0, i3012, 'landingDust')
  return i3012
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i3014 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i3015 = data
  request.r(i3015[0], i3015[1], 0, i3014, 'm_FirstSelected')
  i3014.m_sendNavigationEvents = !!i3015[2]
  i3014.m_DragThreshold = i3015[3]
  return i3014
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i3016 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i3017 = data
  i3016.m_HorizontalAxis = i3017[0]
  i3016.m_VerticalAxis = i3017[1]
  i3016.m_SubmitButton = i3017[2]
  i3016.m_CancelButton = i3017[3]
  i3016.m_InputActionsPerSecond = i3017[4]
  i3016.m_RepeatDelay = i3017[5]
  i3016.m_ForceModuleActive = !!i3017[6]
  i3016.m_SendPointerHoverToParent = !!i3017[7]
  return i3016
}

Deserializers["LunaController"] = function (request, data, root) {
  var i3018 = root || request.c( 'LunaController' )
  var i3019 = data
  request.r(i3019[0], i3019[1], 0, i3018, 'AppLogo')
  i3018.AppName = i3019[2]
  i3018.LimitTimePlay = !!i3019[3]
  i3018.TimePlay = i3019[4]
  i3018.CTAOnTutorialCompletion = !!i3019[5]
  i3018.CTAOnStealTap = !!i3019[6]
  i3018.CTAOnIncubateTap = !!i3019[7]
  i3018.CTAOnHatchTap = !!i3019[8]
  i3018.CTAOnEggHatch = !!i3019[9]
  i3018.CTAOnTutorialTreadmillRun = !!i3019[10]
  i3018.CTAOnMovement = !!i3019[11]
  i3018.MovementSeconds = i3019[12]
  var i3021 = i3019[13]
  var i3020 = []
  for(var i = 0; i < i3021.length; i += 2) {
  request.r(i3021[i + 0], i3021[i + 1], 2, i3020, '')
  }
  i3018.CTA = i3020
  request.r(i3019[14], i3019[15], 0, i3018, 'interactionButton')
  request.r(i3019[16], i3019[17], 0, i3018, 'endCard')
  return i3018
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i3022 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i3023 = data
  i3022.ambientIntensity = i3023[0]
  i3022.reflectionIntensity = i3023[1]
  i3022.ambientMode = i3023[2]
  i3022.ambientLight = new pc.Color(i3023[3], i3023[4], i3023[5], i3023[6])
  i3022.ambientSkyColor = new pc.Color(i3023[7], i3023[8], i3023[9], i3023[10])
  i3022.ambientGroundColor = new pc.Color(i3023[11], i3023[12], i3023[13], i3023[14])
  i3022.ambientEquatorColor = new pc.Color(i3023[15], i3023[16], i3023[17], i3023[18])
  i3022.fogColor = new pc.Color(i3023[19], i3023[20], i3023[21], i3023[22])
  i3022.fogEndDistance = i3023[23]
  i3022.fogStartDistance = i3023[24]
  i3022.fogDensity = i3023[25]
  i3022.fog = !!i3023[26]
  request.r(i3023[27], i3023[28], 0, i3022, 'skybox')
  i3022.fogMode = i3023[29]
  var i3025 = i3023[30]
  var i3024 = []
  for(var i = 0; i < i3025.length; i += 1) {
    i3024.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i3025[i + 0]) );
  }
  i3022.lightmaps = i3024
  i3022.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i3023[31], i3022.lightProbes)
  i3022.lightmapsMode = i3023[32]
  i3022.mixedBakeMode = i3023[33]
  i3022.environmentLightingMode = i3023[34]
  i3022.ambientProbe = new pc.SphericalHarmonicsL2(i3023[35])
  request.r(i3023[36], i3023[37], 0, i3022, 'customReflection')
  request.r(i3023[38], i3023[39], 0, i3022, 'defaultReflection')
  i3022.defaultReflectionMode = i3023[40]
  i3022.defaultReflectionResolution = i3023[41]
  i3022.sunLightObjectId = i3023[42]
  i3022.pixelLightCount = i3023[43]
  i3022.defaultReflectionHDR = !!i3023[44]
  i3022.hasLightDataAsset = !!i3023[45]
  i3022.hasManualGenerate = !!i3023[46]
  return i3022
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i3028 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i3029 = data
  request.r(i3029[0], i3029[1], 0, i3028, 'lightmapColor')
  request.r(i3029[2], i3029[3], 0, i3028, 'lightmapDirection')
  request.r(i3029[4], i3029[5], 0, i3028, 'shadowMask')
  return i3028
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i3030 = root || new UnityEngine.LightProbes()
  var i3031 = data
  return i3030
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i3036 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i3037 = data
  var i3039 = i3037[0]
  var i3038 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i3039.length; i += 1) {
    i3038.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i3039[i + 0]));
  }
  i3036.ShaderCompilationErrors = i3038
  i3036.name = i3037[1]
  i3036.guid = i3037[2]
  var i3041 = i3037[3]
  var i3040 = []
  for(var i = 0; i < i3041.length; i += 1) {
    i3040.push( i3041[i + 0] );
  }
  i3036.shaderDefinedKeywords = i3040
  var i3043 = i3037[4]
  var i3042 = []
  for(var i = 0; i < i3043.length; i += 1) {
    i3042.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i3043[i + 0]) );
  }
  i3036.passes = i3042
  var i3045 = i3037[5]
  var i3044 = []
  for(var i = 0; i < i3045.length; i += 1) {
    i3044.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i3045[i + 0]) );
  }
  i3036.usePasses = i3044
  var i3047 = i3037[6]
  var i3046 = []
  for(var i = 0; i < i3047.length; i += 1) {
    i3046.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i3047[i + 0]) );
  }
  i3036.defaultParameterValues = i3046
  request.r(i3037[7], i3037[8], 0, i3036, 'unityFallbackShader')
  i3036.readDepth = !!i3037[9]
  i3036.hasDepthOnlyPass = !!i3037[10]
  i3036.isCreatedByShaderGraph = !!i3037[11]
  i3036.disableBatching = !!i3037[12]
  i3036.compiled = !!i3037[13]
  return i3036
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i3050 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i3051 = data
  i3050.shaderName = i3051[0]
  i3050.errorMessage = i3051[1]
  return i3050
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i3056 = root || new pc.UnityShaderPass()
  var i3057 = data
  i3056.id = i3057[0]
  i3056.subShaderIndex = i3057[1]
  i3056.name = i3057[2]
  i3056.passType = i3057[3]
  i3056.grabPassTextureName = i3057[4]
  i3056.usePass = !!i3057[5]
  i3056.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[6], i3056.zTest)
  i3056.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[7], i3056.zWrite)
  i3056.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[8], i3056.culling)
  i3056.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i3057[9], i3056.blending)
  i3056.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i3057[10], i3056.alphaBlending)
  i3056.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[11], i3056.colorWriteMask)
  i3056.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[12], i3056.offsetUnits)
  i3056.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[13], i3056.offsetFactor)
  i3056.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[14], i3056.stencilRef)
  i3056.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[15], i3056.stencilReadMask)
  i3056.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3057[16], i3056.stencilWriteMask)
  i3056.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3057[17], i3056.stencilOp)
  i3056.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3057[18], i3056.stencilOpFront)
  i3056.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3057[19], i3056.stencilOpBack)
  var i3059 = i3057[20]
  var i3058 = []
  for(var i = 0; i < i3059.length; i += 1) {
    i3058.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i3059[i + 0]) );
  }
  i3056.tags = i3058
  var i3061 = i3057[21]
  var i3060 = []
  for(var i = 0; i < i3061.length; i += 1) {
    i3060.push( i3061[i + 0] );
  }
  i3056.passDefinedKeywords = i3060
  var i3063 = i3057[22]
  var i3062 = []
  for(var i = 0; i < i3063.length; i += 1) {
    i3062.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i3063[i + 0]) );
  }
  i3056.passDefinedKeywordGroups = i3062
  var i3065 = i3057[23]
  var i3064 = []
  for(var i = 0; i < i3065.length; i += 1) {
    i3064.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i3065[i + 0]) );
  }
  i3056.variants = i3064
  var i3067 = i3057[24]
  var i3066 = []
  for(var i = 0; i < i3067.length; i += 1) {
    i3066.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i3067[i + 0]) );
  }
  i3056.excludedVariants = i3066
  i3056.hasDepthReader = !!i3057[25]
  return i3056
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i3068 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i3069 = data
  i3068.val = i3069[0]
  i3068.name = i3069[1]
  return i3068
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i3070 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i3071 = data
  i3070.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3071[0], i3070.src)
  i3070.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3071[1], i3070.dst)
  i3070.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3071[2], i3070.op)
  return i3070
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i3072 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i3073 = data
  i3072.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3073[0], i3072.pass)
  i3072.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3073[1], i3072.fail)
  i3072.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3073[2], i3072.zFail)
  i3072.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3073[3], i3072.comp)
  return i3072
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i3076 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i3077 = data
  i3076.name = i3077[0]
  i3076.value = i3077[1]
  return i3076
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i3080 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i3081 = data
  var i3083 = i3081[0]
  var i3082 = []
  for(var i = 0; i < i3083.length; i += 1) {
    i3082.push( i3083[i + 0] );
  }
  i3080.keywords = i3082
  i3080.hasDiscard = !!i3081[1]
  return i3080
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i3086 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i3087 = data
  i3086.passId = i3087[0]
  i3086.subShaderIndex = i3087[1]
  var i3089 = i3087[2]
  var i3088 = []
  for(var i = 0; i < i3089.length; i += 1) {
    i3088.push( i3089[i + 0] );
  }
  i3086.keywords = i3088
  i3086.vertexProgram = i3087[3]
  i3086.fragmentProgram = i3087[4]
  i3086.exportedForWebGl2 = !!i3087[5]
  i3086.readDepth = !!i3087[6]
  return i3086
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i3092 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i3093 = data
  request.r(i3093[0], i3093[1], 0, i3092, 'shader')
  i3092.pass = i3093[2]
  return i3092
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i3096 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i3097 = data
  i3096.name = i3097[0]
  i3096.type = i3097[1]
  i3096.value = new pc.Vec4( i3097[2], i3097[3], i3097[4], i3097[5] )
  i3096.textureValue = i3097[6]
  i3096.shaderPropertyFlag = i3097[7]
  return i3096
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i3098 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i3099 = data
  i3098.name = i3099[0]
  request.r(i3099[1], i3099[2], 0, i3098, 'texture')
  i3098.aabb = i3099[3]
  i3098.vertices = i3099[4]
  i3098.triangles = i3099[5]
  i3098.textureRect = UnityEngine.Rect.MinMaxRect(i3099[6], i3099[7], i3099[8], i3099[9])
  i3098.packedRect = UnityEngine.Rect.MinMaxRect(i3099[10], i3099[11], i3099[12], i3099[13])
  i3098.border = new pc.Vec4( i3099[14], i3099[15], i3099[16], i3099[17] )
  i3098.transparency = i3099[18]
  i3098.bounds = i3099[19]
  i3098.pixelsPerUnit = i3099[20]
  i3098.textureWidth = i3099[21]
  i3098.textureHeight = i3099[22]
  i3098.nativeSize = new pc.Vec2( i3099[23], i3099[24] )
  i3098.pivot = new pc.Vec2( i3099[25], i3099[26] )
  i3098.textureRectOffset = new pc.Vec2( i3099[27], i3099[28] )
  return i3098
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i3100 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i3101 = data
  i3100.name = i3101[0]
  return i3100
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i3102 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i3103 = data
  i3102.name = i3103[0]
  i3102.wrapMode = i3103[1]
  i3102.isLooping = !!i3103[2]
  i3102.length = i3103[3]
  var i3105 = i3103[4]
  var i3104 = []
  for(var i = 0; i < i3105.length; i += 1) {
    i3104.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i3105[i + 0]) );
  }
  i3102.curves = i3104
  var i3107 = i3103[5]
  var i3106 = []
  for(var i = 0; i < i3107.length; i += 1) {
    i3106.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i3107[i + 0]) );
  }
  i3102.events = i3106
  i3102.halfPrecision = !!i3103[6]
  i3102._frameRate = i3103[7]
  i3102.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i3103[8], i3102.localBounds)
  i3102.hasMuscleCurves = !!i3103[9]
  var i3109 = i3103[10]
  var i3108 = []
  for(var i = 0; i < i3109.length; i += 1) {
    i3108.push( i3109[i + 0] );
  }
  i3102.clipMuscleConstant = i3108
  i3102.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i3103[11], i3102.clipBindingConstant)
  return i3102
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i3112 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i3113 = data
  i3112.path = i3113[0]
  i3112.hash = i3113[1]
  i3112.componentType = i3113[2]
  i3112.property = i3113[3]
  i3112.keys = i3113[4]
  var i3115 = i3113[5]
  var i3114 = []
  for(var i = 0; i < i3115.length; i += 1) {
    i3114.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i3115[i + 0]) );
  }
  i3112.objectReferenceKeys = i3114
  return i3112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i3118 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i3119 = data
  i3118.time = i3119[0]
  request.r(i3119[1], i3119[2], 0, i3118, 'value')
  return i3118
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i3122 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i3123 = data
  i3122.functionName = i3123[0]
  i3122.floatParameter = i3123[1]
  i3122.intParameter = i3123[2]
  i3122.stringParameter = i3123[3]
  request.r(i3123[4], i3123[5], 0, i3122, 'objectReferenceParameter')
  i3122.time = i3123[6]
  return i3122
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i3124 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i3125 = data
  i3124.center = new pc.Vec3( i3125[0], i3125[1], i3125[2] )
  i3124.extends = new pc.Vec3( i3125[3], i3125[4], i3125[5] )
  return i3124
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i3128 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i3129 = data
  var i3131 = i3129[0]
  var i3130 = []
  for(var i = 0; i < i3131.length; i += 1) {
    i3130.push( i3131[i + 0] );
  }
  i3128.genericBindings = i3130
  var i3133 = i3129[1]
  var i3132 = []
  for(var i = 0; i < i3133.length; i += 1) {
    i3132.push( i3133[i + 0] );
  }
  i3128.pptrCurveMapping = i3132
  return i3128
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i3134 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i3135 = data
  i3134.name = i3135[0]
  var i3137 = i3135[1]
  var i3136 = []
  for(var i = 0; i < i3137.length; i += 1) {
    i3136.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i3137[i + 0]) );
  }
  i3134.layers = i3136
  var i3139 = i3135[2]
  var i3138 = []
  for(var i = 0; i < i3139.length; i += 1) {
    i3138.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i3139[i + 0]) );
  }
  i3134.parameters = i3138
  i3134.animationClips = i3135[3]
  i3134.avatarUnsupported = i3135[4]
  return i3134
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i3142 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i3143 = data
  i3142.name = i3143[0]
  i3142.defaultWeight = i3143[1]
  i3142.blendingMode = i3143[2]
  i3142.avatarMask = i3143[3]
  i3142.syncedLayerIndex = i3143[4]
  i3142.syncedLayerAffectsTiming = !!i3143[5]
  i3142.syncedLayers = i3143[6]
  i3142.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i3143[7], i3142.stateMachine)
  return i3142
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i3144 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i3145 = data
  i3144.id = i3145[0]
  i3144.name = i3145[1]
  i3144.path = i3145[2]
  var i3147 = i3145[3]
  var i3146 = []
  for(var i = 0; i < i3147.length; i += 1) {
    i3146.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i3147[i + 0]) );
  }
  i3144.states = i3146
  var i3149 = i3145[4]
  var i3148 = []
  for(var i = 0; i < i3149.length; i += 1) {
    i3148.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i3149[i + 0]) );
  }
  i3144.machines = i3148
  var i3151 = i3145[5]
  var i3150 = []
  for(var i = 0; i < i3151.length; i += 1) {
    i3150.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i3151[i + 0]) );
  }
  i3144.entryStateTransitions = i3150
  var i3153 = i3145[6]
  var i3152 = []
  for(var i = 0; i < i3153.length; i += 1) {
    i3152.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i3153[i + 0]) );
  }
  i3144.exitStateTransitions = i3152
  var i3155 = i3145[7]
  var i3154 = []
  for(var i = 0; i < i3155.length; i += 1) {
    i3154.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i3155[i + 0]) );
  }
  i3144.anyStateTransitions = i3154
  i3144.defaultStateId = i3145[8]
  return i3144
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i3158 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i3159 = data
  i3158.id = i3159[0]
  i3158.name = i3159[1]
  i3158.cycleOffset = i3159[2]
  i3158.cycleOffsetParameter = i3159[3]
  i3158.cycleOffsetParameterActive = !!i3159[4]
  i3158.mirror = !!i3159[5]
  i3158.mirrorParameter = i3159[6]
  i3158.mirrorParameterActive = !!i3159[7]
  i3158.motionId = i3159[8]
  i3158.nameHash = i3159[9]
  i3158.fullPathHash = i3159[10]
  i3158.speed = i3159[11]
  i3158.speedParameter = i3159[12]
  i3158.speedParameterActive = !!i3159[13]
  i3158.tag = i3159[14]
  i3158.tagHash = i3159[15]
  i3158.writeDefaultValues = !!i3159[16]
  var i3161 = i3159[17]
  var i3160 = []
  for(var i = 0; i < i3161.length; i += 2) {
  request.r(i3161[i + 0], i3161[i + 1], 2, i3160, '')
  }
  i3158.behaviours = i3160
  var i3163 = i3159[18]
  var i3162 = []
  for(var i = 0; i < i3163.length; i += 1) {
    i3162.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i3163[i + 0]) );
  }
  i3158.transitions = i3162
  return i3158
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i3168 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i3169 = data
  i3168.fullPath = i3169[0]
  i3168.canTransitionToSelf = !!i3169[1]
  i3168.duration = i3169[2]
  i3168.exitTime = i3169[3]
  i3168.hasExitTime = !!i3169[4]
  i3168.hasFixedDuration = !!i3169[5]
  i3168.interruptionSource = i3169[6]
  i3168.offset = i3169[7]
  i3168.orderedInterruption = !!i3169[8]
  i3168.destinationStateId = i3169[9]
  i3168.isExit = !!i3169[10]
  i3168.mute = !!i3169[11]
  i3168.solo = !!i3169[12]
  var i3171 = i3169[13]
  var i3170 = []
  for(var i = 0; i < i3171.length; i += 1) {
    i3170.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i3171[i + 0]) );
  }
  i3168.conditions = i3170
  return i3168
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i3174 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i3175 = data
  i3174.mode = i3175[0]
  i3174.parameter = i3175[1]
  i3174.threshold = i3175[2]
  return i3174
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i3180 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i3181 = data
  i3180.destinationStateId = i3181[0]
  i3180.isExit = !!i3181[1]
  i3180.mute = !!i3181[2]
  i3180.solo = !!i3181[3]
  var i3183 = i3181[4]
  var i3182 = []
  for(var i = 0; i < i3183.length; i += 1) {
    i3182.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i3183[i + 0]) );
  }
  i3180.conditions = i3182
  return i3180
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i3186 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i3187 = data
  i3186.defaultBool = !!i3187[0]
  i3186.defaultFloat = i3187[1]
  i3186.defaultInt = i3187[2]
  i3186.name = i3187[3]
  i3186.nameHash = i3187[4]
  i3186.type = i3187[5]
  return i3186
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i3188 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i3189 = data
  i3188.name = i3189[0]
  i3188.bytes64 = i3189[1]
  i3188.data = i3189[2]
  return i3188
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i3190 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i3191 = data
  i3190.normalStyle = i3191[0]
  i3190.normalSpacingOffset = i3191[1]
  i3190.boldStyle = i3191[2]
  i3190.boldSpacing = i3191[3]
  i3190.italicStyle = i3191[4]
  i3190.tabSize = i3191[5]
  request.r(i3191[6], i3191[7], 0, i3190, 'atlas')
  i3190.m_SourceFontFileGUID = i3191[8]
  i3190.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i3191[9], i3190.m_CreationSettings)
  request.r(i3191[10], i3191[11], 0, i3190, 'm_SourceFontFile')
  i3190.m_SourceFontFilePath = i3191[12]
  i3190.m_AtlasPopulationMode = i3191[13]
  i3190.InternalDynamicOS = !!i3191[14]
  var i3193 = i3191[15]
  var i3192 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i3193.length; i += 1) {
    i3192.add(request.d('UnityEngine.TextCore.Glyph', i3193[i + 0]));
  }
  i3190.m_GlyphTable = i3192
  var i3195 = i3191[16]
  var i3194 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i3195.length; i += 1) {
    i3194.add(request.d('TMPro.TMP_Character', i3195[i + 0]));
  }
  i3190.m_CharacterTable = i3194
  var i3197 = i3191[17]
  var i3196 = []
  for(var i = 0; i < i3197.length; i += 2) {
  request.r(i3197[i + 0], i3197[i + 1], 2, i3196, '')
  }
  i3190.m_AtlasTextures = i3196
  i3190.m_AtlasTextureIndex = i3191[18]
  i3190.m_IsMultiAtlasTexturesEnabled = !!i3191[19]
  i3190.m_GetFontFeatures = !!i3191[20]
  i3190.m_ClearDynamicDataOnBuild = !!i3191[21]
  i3190.m_AtlasWidth = i3191[22]
  i3190.m_AtlasHeight = i3191[23]
  i3190.m_AtlasPadding = i3191[24]
  i3190.m_AtlasRenderMode = i3191[25]
  var i3199 = i3191[26]
  var i3198 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i3199.length; i += 1) {
    i3198.add(request.d('UnityEngine.TextCore.GlyphRect', i3199[i + 0]));
  }
  i3190.m_UsedGlyphRects = i3198
  var i3201 = i3191[27]
  var i3200 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i3201.length; i += 1) {
    i3200.add(request.d('UnityEngine.TextCore.GlyphRect', i3201[i + 0]));
  }
  i3190.m_FreeGlyphRects = i3200
  i3190.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i3191[28], i3190.m_FontFeatureTable)
  i3190.m_ShouldReimportFontFeatures = !!i3191[29]
  var i3203 = i3191[30]
  var i3202 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3203.length; i += 2) {
  request.r(i3203[i + 0], i3203[i + 1], 1, i3202, '')
  }
  i3190.m_FallbackFontAssetTable = i3202
  var i3205 = i3191[31]
  var i3204 = []
  for(var i = 0; i < i3205.length; i += 1) {
    i3204.push( request.d('TMPro.TMP_FontWeightPair', i3205[i + 0]) );
  }
  i3190.m_FontWeightTable = i3204
  var i3207 = i3191[32]
  var i3206 = []
  for(var i = 0; i < i3207.length; i += 1) {
    i3206.push( request.d('TMPro.TMP_FontWeightPair', i3207[i + 0]) );
  }
  i3190.fontWeights = i3206
  i3190.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i3191[33], i3190.m_fontInfo)
  var i3209 = i3191[34]
  var i3208 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i3209.length; i += 1) {
    i3208.add(request.d('TMPro.TMP_Glyph', i3209[i + 0]));
  }
  i3190.m_glyphInfoList = i3208
  i3190.m_KerningTable = request.d('TMPro.KerningTable', i3191[35], i3190.m_KerningTable)
  var i3211 = i3191[36]
  var i3210 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3211.length; i += 2) {
  request.r(i3211[i + 0], i3211[i + 1], 1, i3210, '')
  }
  i3190.fallbackFontAssets = i3210
  i3190.m_Version = i3191[37]
  i3190.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i3191[38], i3190.m_FaceInfo)
  request.r(i3191[39], i3191[40], 0, i3190, 'm_Material')
  return i3190
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i3212 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i3213 = data
  i3212.sourceFontFileName = i3213[0]
  i3212.sourceFontFileGUID = i3213[1]
  i3212.faceIndex = i3213[2]
  i3212.pointSizeSamplingMode = i3213[3]
  i3212.pointSize = i3213[4]
  i3212.padding = i3213[5]
  i3212.paddingMode = i3213[6]
  i3212.packingMode = i3213[7]
  i3212.atlasWidth = i3213[8]
  i3212.atlasHeight = i3213[9]
  i3212.characterSetSelectionMode = i3213[10]
  i3212.characterSequence = i3213[11]
  i3212.referencedFontAssetGUID = i3213[12]
  i3212.referencedTextAssetGUID = i3213[13]
  i3212.fontStyle = i3213[14]
  i3212.fontStyleModifier = i3213[15]
  i3212.renderMode = i3213[16]
  i3212.includeFontFeatures = !!i3213[17]
  return i3212
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i3216 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i3217 = data
  i3216.m_Index = i3217[0]
  i3216.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i3217[1], i3216.m_Metrics)
  i3216.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i3217[2], i3216.m_GlyphRect)
  i3216.m_Scale = i3217[3]
  i3216.m_AtlasIndex = i3217[4]
  i3216.m_ClassDefinitionType = i3217[5]
  return i3216
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i3218 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i3219 = data
  i3218.m_Width = i3219[0]
  i3218.m_Height = i3219[1]
  i3218.m_HorizontalBearingX = i3219[2]
  i3218.m_HorizontalBearingY = i3219[3]
  i3218.m_HorizontalAdvance = i3219[4]
  return i3218
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i3220 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i3221 = data
  i3220.m_X = i3221[0]
  i3220.m_Y = i3221[1]
  i3220.m_Width = i3221[2]
  i3220.m_Height = i3221[3]
  return i3220
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i3224 = root || request.c( 'TMPro.TMP_Character' )
  var i3225 = data
  i3224.m_ElementType = i3225[0]
  i3224.m_Unicode = i3225[1]
  i3224.m_GlyphIndex = i3225[2]
  i3224.m_Scale = i3225[3]
  return i3224
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i3230 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i3231 = data
  var i3233 = i3231[0]
  var i3232 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MultipleSubstitutionRecord')))
  for(var i = 0; i < i3233.length; i += 1) {
    i3232.add(request.d('TMPro.MultipleSubstitutionRecord', i3233[i + 0]));
  }
  i3230.m_MultipleSubstitutionRecords = i3232
  var i3235 = i3231[1]
  var i3234 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.LigatureSubstitutionRecord')))
  for(var i = 0; i < i3235.length; i += 1) {
    i3234.add(request.d('TMPro.LigatureSubstitutionRecord', i3235[i + 0]));
  }
  i3230.m_LigatureSubstitutionRecords = i3234
  var i3237 = i3231[2]
  var i3236 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i3237.length; i += 1) {
    i3236.add(request.d('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord', i3237[i + 0]));
  }
  i3230.m_GlyphPairAdjustmentRecords = i3236
  var i3239 = i3231[3]
  var i3238 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToBaseAdjustmentRecord')))
  for(var i = 0; i < i3239.length; i += 1) {
    i3238.add(request.d('TMPro.MarkToBaseAdjustmentRecord', i3239[i + 0]));
  }
  i3230.m_MarkToBaseAdjustmentRecords = i3238
  var i3241 = i3231[4]
  var i3240 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToMarkAdjustmentRecord')))
  for(var i = 0; i < i3241.length; i += 1) {
    i3240.add(request.d('TMPro.MarkToMarkAdjustmentRecord', i3241[i + 0]));
  }
  i3230.m_MarkToMarkAdjustmentRecords = i3240
  return i3230
}

Deserializers["TMPro.MultipleSubstitutionRecord"] = function (request, data, root) {
  var i3244 = root || request.c( 'TMPro.MultipleSubstitutionRecord' )
  var i3245 = data
  i3244.m_TargetGlyphID = i3245[0]
  i3244.m_SubstituteGlyphIDs = i3245[1]
  return i3244
}

Deserializers["TMPro.LigatureSubstitutionRecord"] = function (request, data, root) {
  var i3248 = root || request.c( 'TMPro.LigatureSubstitutionRecord' )
  var i3249 = data
  i3248.m_ComponentGlyphIDs = i3249[0]
  i3248.m_LigatureGlyphID = i3249[1]
  return i3248
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i3252 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord' )
  var i3253 = data
  i3252.m_FirstAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i3253[0], i3252.m_FirstAdjustmentRecord)
  i3252.m_SecondAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i3253[1], i3252.m_SecondAdjustmentRecord)
  i3252.m_FeatureLookupFlags = i3253[2]
  return i3252
}

Deserializers["TMPro.MarkToBaseAdjustmentRecord"] = function (request, data, root) {
  var i3256 = root || request.c( 'TMPro.MarkToBaseAdjustmentRecord' )
  var i3257 = data
  i3256.m_BaseGlyphID = i3257[0]
  i3256.m_BaseGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i3257[1], i3256.m_BaseGlyphAnchorPoint)
  i3256.m_MarkGlyphID = i3257[2]
  i3256.m_MarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i3257[3], i3256.m_MarkPositionAdjustment)
  return i3256
}

Deserializers["TMPro.MarkToMarkAdjustmentRecord"] = function (request, data, root) {
  var i3260 = root || request.c( 'TMPro.MarkToMarkAdjustmentRecord' )
  var i3261 = data
  i3260.m_BaseMarkGlyphID = i3261[0]
  i3260.m_BaseMarkGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i3261[1], i3260.m_BaseMarkGlyphAnchorPoint)
  i3260.m_CombiningMarkGlyphID = i3261[2]
  i3260.m_CombiningMarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i3261[3], i3260.m_CombiningMarkPositionAdjustment)
  return i3260
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i3266 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i3267 = data
  request.r(i3267[0], i3267[1], 0, i3266, 'regularTypeface')
  request.r(i3267[2], i3267[3], 0, i3266, 'italicTypeface')
  return i3266
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i3268 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i3269 = data
  i3268.Name = i3269[0]
  i3268.PointSize = i3269[1]
  i3268.Scale = i3269[2]
  i3268.CharacterCount = i3269[3]
  i3268.LineHeight = i3269[4]
  i3268.Baseline = i3269[5]
  i3268.Ascender = i3269[6]
  i3268.CapHeight = i3269[7]
  i3268.Descender = i3269[8]
  i3268.CenterLine = i3269[9]
  i3268.SuperscriptOffset = i3269[10]
  i3268.SubscriptOffset = i3269[11]
  i3268.SubSize = i3269[12]
  i3268.Underline = i3269[13]
  i3268.UnderlineThickness = i3269[14]
  i3268.strikethrough = i3269[15]
  i3268.strikethroughThickness = i3269[16]
  i3268.TabWidth = i3269[17]
  i3268.Padding = i3269[18]
  i3268.AtlasWidth = i3269[19]
  i3268.AtlasHeight = i3269[20]
  return i3268
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i3272 = root || request.c( 'TMPro.TMP_Glyph' )
  var i3273 = data
  i3272.id = i3273[0]
  i3272.x = i3273[1]
  i3272.y = i3273[2]
  i3272.width = i3273[3]
  i3272.height = i3273[4]
  i3272.xOffset = i3273[5]
  i3272.yOffset = i3273[6]
  i3272.xAdvance = i3273[7]
  i3272.scale = i3273[8]
  return i3272
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i3274 = root || request.c( 'TMPro.KerningTable' )
  var i3275 = data
  var i3277 = i3275[0]
  var i3276 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i3277.length; i += 1) {
    i3276.add(request.d('TMPro.KerningPair', i3277[i + 0]));
  }
  i3274.kerningPairs = i3276
  return i3274
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i3280 = root || request.c( 'TMPro.KerningPair' )
  var i3281 = data
  i3280.xOffset = i3281[0]
  i3280.m_FirstGlyph = i3281[1]
  i3280.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i3281[2], i3280.m_FirstGlyphAdjustments)
  i3280.m_SecondGlyph = i3281[3]
  i3280.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i3281[4], i3280.m_SecondGlyphAdjustments)
  i3280.m_IgnoreSpacingAdjustments = !!i3281[5]
  return i3280
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i3282 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i3283 = data
  i3282.m_FaceIndex = i3283[0]
  i3282.m_FamilyName = i3283[1]
  i3282.m_StyleName = i3283[2]
  i3282.m_PointSize = i3283[3]
  i3282.m_Scale = i3283[4]
  i3282.m_UnitsPerEM = i3283[5]
  i3282.m_LineHeight = i3283[6]
  i3282.m_AscentLine = i3283[7]
  i3282.m_CapLine = i3283[8]
  i3282.m_MeanLine = i3283[9]
  i3282.m_Baseline = i3283[10]
  i3282.m_DescentLine = i3283[11]
  i3282.m_SuperscriptOffset = i3283[12]
  i3282.m_SuperscriptSize = i3283[13]
  i3282.m_SubscriptOffset = i3283[14]
  i3282.m_SubscriptSize = i3283[15]
  i3282.m_UnderlineOffset = i3283[16]
  i3282.m_UnderlineThickness = i3283[17]
  i3282.m_StrikethroughOffset = i3283[18]
  i3282.m_StrikethroughThickness = i3283[19]
  i3282.m_TabWidth = i3283[20]
  return i3282
}

Deserializers["Saeeh.EggGameData"] = function (request, data, root) {
  var i3284 = root || request.c( 'Saeeh.EggGameData' )
  var i3285 = data
  var i3287 = i3285[0]
  var i3286 = []
  for(var i = 0; i < i3287.length; i += 2) {
  request.r(i3287[i + 0], i3287[i + 1], 2, i3286, '')
  }
  i3284.hudSprites = i3286
  var i3289 = i3285[1]
  var i3288 = []
  for(var i = 0; i < i3289.length; i += 2) {
  request.r(i3289[i + 0], i3289[i + 1], 2, i3288, '')
  }
  i3284.fenceMeshes = i3288
  var i3291 = i3285[2]
  var i3290 = []
  for(var i = 0; i < i3291.length; i += 2) {
  request.r(i3291[i + 0], i3291[i + 1], 2, i3290, '')
  }
  i3284.fenceMaterials = i3290
  request.r(i3285[3], i3285[4], 0, i3284, 'balanceJson')
  var i3293 = i3285[5]
  var i3292 = []
  for(var i = 0; i < i3293.length; i += 1) {
    i3292.push( request.d('Saeeh.PetArt', i3293[i + 0]) );
  }
  i3284.art = i3292
  var i3295 = i3285[6]
  var i3294 = []
  for(var i = 0; i < i3295.length; i += 1) {
    i3294.push( request.d('Saeeh.ItemArt', i3295[i + 0]) );
  }
  i3284.itemArt = i3294
  request.r(i3285[7], i3285[8], 0, i3284, 'playerModel')
  request.r(i3285[9], i3285[10], 0, i3284, 'treadmillModel')
  request.r(i3285[11], i3285[12], 0, i3284, 'nestModel')
  request.r(i3285[13], i3285[14], 0, i3284, 'labelFont')
  request.r(i3285[15], i3285[16], 0, i3284, 'rareEggEffect')
  request.r(i3285[17], i3285[18], 0, i3284, 'playerView')
  request.r(i3285[19], i3285[20], 0, i3284, 'treadmillView')
  request.r(i3285[21], i3285[22], 0, i3284, 'nestView')
  request.r(i3285[23], i3285[24], 0, i3284, 'sphere')
  request.r(i3285[25], i3285[26], 0, i3284, 'cube')
  request.r(i3285[27], i3285[28], 0, i3284, 'firstHatchFireworks')
  return i3284
}

Deserializers["Saeeh.PetArt"] = function (request, data, root) {
  var i3300 = root || request.c( 'Saeeh.PetArt' )
  var i3301 = data
  i3300.id = i3301[0]
  request.r(i3301[1], i3301[2], 0, i3300, 'pet')
  request.r(i3301[3], i3301[4], 0, i3300, 'egg')
  request.r(i3301[5], i3301[6], 0, i3300, 'petIcon')
  request.r(i3301[7], i3301[8], 0, i3300, 'eggIcon')
  i3300.verticalExtent = new pc.Vec2( i3301[9], i3301[10] )
  request.r(i3301[11], i3301[12], 0, i3300, 'petView')
  request.r(i3301[13], i3301[14], 0, i3300, 'eggView')
  return i3300
}

Deserializers["Saeeh.ItemArt"] = function (request, data, root) {
  var i3304 = root || request.c( 'Saeeh.ItemArt' )
  var i3305 = data
  i3304.id = i3305[0]
  request.r(i3305[1], i3305[2], 0, i3304, 'prefab')
  request.r(i3305[3], i3305[4], 0, i3304, 'view')
  return i3304
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i3306 = root || request.c( 'TMPro.TMP_Settings' )
  var i3307 = data
  i3306.assetVersion = i3307[0]
  i3306.m_TextWrappingMode = i3307[1]
  i3306.m_enableKerning = !!i3307[2]
  var i3309 = i3307[3]
  var i3308 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i3309.length; i += 1) {
    i3308.add(i3309[i + 0]);
  }
  i3306.m_ActiveFontFeatures = i3308
  i3306.m_enableExtraPadding = !!i3307[4]
  i3306.m_enableTintAllSprites = !!i3307[5]
  i3306.m_enableParseEscapeCharacters = !!i3307[6]
  i3306.m_EnableRaycastTarget = !!i3307[7]
  i3306.m_GetFontFeaturesAtRuntime = !!i3307[8]
  i3306.m_missingGlyphCharacter = i3307[9]
  i3306.m_ClearDynamicDataOnBuild = !!i3307[10]
  i3306.m_warningsDisabled = !!i3307[11]
  request.r(i3307[12], i3307[13], 0, i3306, 'm_defaultFontAsset')
  i3306.m_defaultFontAssetPath = i3307[14]
  i3306.m_defaultFontSize = i3307[15]
  i3306.m_defaultAutoSizeMinRatio = i3307[16]
  i3306.m_defaultAutoSizeMaxRatio = i3307[17]
  i3306.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i3307[18], i3307[19] )
  i3306.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i3307[20], i3307[21] )
  i3306.m_autoSizeTextContainer = !!i3307[22]
  i3306.m_IsTextObjectScaleStatic = !!i3307[23]
  var i3311 = i3307[24]
  var i3310 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3311.length; i += 2) {
  request.r(i3311[i + 0], i3311[i + 1], 1, i3310, '')
  }
  i3306.m_fallbackFontAssets = i3310
  i3306.m_matchMaterialPreset = !!i3307[25]
  i3306.m_HideSubTextObjects = !!i3307[26]
  request.r(i3307[27], i3307[28], 0, i3306, 'm_defaultSpriteAsset')
  i3306.m_defaultSpriteAssetPath = i3307[29]
  i3306.m_enableEmojiSupport = !!i3307[30]
  i3306.m_MissingCharacterSpriteUnicode = i3307[31]
  var i3313 = i3307[32]
  var i3312 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Asset')))
  for(var i = 0; i < i3313.length; i += 2) {
  request.r(i3313[i + 0], i3313[i + 1], 1, i3312, '')
  }
  i3306.m_EmojiFallbackTextAssets = i3312
  i3306.m_defaultColorGradientPresetsPath = i3307[33]
  request.r(i3307[34], i3307[35], 0, i3306, 'm_defaultStyleSheet')
  i3306.m_StyleSheetsResourcePath = i3307[36]
  request.r(i3307[37], i3307[38], 0, i3306, 'm_leadingCharacters')
  request.r(i3307[39], i3307[40], 0, i3306, 'm_followingCharacters')
  i3306.m_UseModernHangulLineBreakingRules = !!i3307[41]
  return i3306
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i3316 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i3317 = data
  request.r(i3317[0], i3317[1], 0, i3316, 'spriteSheet')
  var i3319 = i3317[2]
  var i3318 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i3319.length; i += 1) {
    i3318.add(request.d('TMPro.TMP_Sprite', i3319[i + 0]));
  }
  i3316.spriteInfoList = i3318
  var i3321 = i3317[3]
  var i3320 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i3321.length; i += 2) {
  request.r(i3321[i + 0], i3321[i + 1], 1, i3320, '')
  }
  i3316.fallbackSpriteAssets = i3320
  var i3323 = i3317[4]
  var i3322 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i3323.length; i += 1) {
    i3322.add(request.d('TMPro.TMP_SpriteCharacter', i3323[i + 0]));
  }
  i3316.m_SpriteCharacterTable = i3322
  var i3325 = i3317[5]
  var i3324 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i3325.length; i += 1) {
    i3324.add(request.d('TMPro.TMP_SpriteGlyph', i3325[i + 0]));
  }
  i3316.m_GlyphTable = i3324
  i3316.m_Version = i3317[6]
  i3316.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i3317[7], i3316.m_FaceInfo)
  request.r(i3317[8], i3317[9], 0, i3316, 'm_Material')
  return i3316
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i3328 = root || request.c( 'TMPro.TMP_Sprite' )
  var i3329 = data
  i3328.name = i3329[0]
  i3328.hashCode = i3329[1]
  i3328.unicode = i3329[2]
  i3328.pivot = new pc.Vec2( i3329[3], i3329[4] )
  request.r(i3329[5], i3329[6], 0, i3328, 'sprite')
  i3328.id = i3329[7]
  i3328.x = i3329[8]
  i3328.y = i3329[9]
  i3328.width = i3329[10]
  i3328.height = i3329[11]
  i3328.xOffset = i3329[12]
  i3328.yOffset = i3329[13]
  i3328.xAdvance = i3329[14]
  i3328.scale = i3329[15]
  return i3328
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i3334 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i3335 = data
  i3334.m_Name = i3335[0]
  i3334.m_ElementType = i3335[1]
  i3334.m_Unicode = i3335[2]
  i3334.m_GlyphIndex = i3335[3]
  i3334.m_Scale = i3335[4]
  return i3334
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i3338 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i3339 = data
  request.r(i3339[0], i3339[1], 0, i3338, 'sprite')
  i3338.m_Index = i3339[2]
  i3338.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i3339[3], i3338.m_Metrics)
  i3338.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i3339[4], i3338.m_GlyphRect)
  i3338.m_Scale = i3339[5]
  i3338.m_AtlasIndex = i3339[6]
  i3338.m_ClassDefinitionType = i3339[7]
  return i3338
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i3340 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i3341 = data
  var i3343 = i3341[0]
  var i3342 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i3343.length; i += 1) {
    i3342.add(request.d('TMPro.TMP_Style', i3343[i + 0]));
  }
  i3340.m_StyleList = i3342
  return i3340
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i3346 = root || request.c( 'TMPro.TMP_Style' )
  var i3347 = data
  i3346.m_Name = i3347[0]
  i3346.m_HashCode = i3347[1]
  i3346.m_OpeningDefinition = i3347[2]
  i3346.m_ClosingDefinition = i3347[3]
  i3346.m_OpeningTagArray = i3347[4]
  i3346.m_ClosingTagArray = i3347[5]
  return i3346
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i3348 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i3349 = data
  var i3351 = i3349[0]
  var i3350 = []
  for(var i = 0; i < i3351.length; i += 1) {
    i3350.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i3351[i + 0]) );
  }
  i3348.files = i3350
  i3348.componentToPrefabIds = i3349[1]
  return i3348
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i3354 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i3355 = data
  i3354.path = i3355[0]
  request.r(i3355[1], i3355[2], 0, i3354, 'unityObject')
  return i3354
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i3356 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i3357 = data
  var i3359 = i3357[0]
  var i3358 = []
  for(var i = 0; i < i3359.length; i += 1) {
    i3358.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i3359[i + 0]) );
  }
  i3356.scriptsExecutionOrder = i3358
  var i3361 = i3357[1]
  var i3360 = []
  for(var i = 0; i < i3361.length; i += 1) {
    i3360.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i3361[i + 0]) );
  }
  i3356.sortingLayers = i3360
  var i3363 = i3357[2]
  var i3362 = []
  for(var i = 0; i < i3363.length; i += 1) {
    i3362.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i3363[i + 0]) );
  }
  i3356.cullingLayers = i3362
  i3356.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i3357[3], i3356.timeSettings)
  i3356.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i3357[4], i3356.physicsSettings)
  i3356.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i3357[5], i3356.physics2DSettings)
  i3356.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3357[6], i3356.qualitySettings)
  i3356.enableRealtimeShadows = !!i3357[7]
  i3356.enableAutoInstancing = !!i3357[8]
  i3356.enableStaticBatching = !!i3357[9]
  i3356.enableDynamicBatching = !!i3357[10]
  i3356.usePreservativeDynamicBatching = !!i3357[11]
  i3356.lightmapEncodingQuality = i3357[12]
  i3356.desiredColorSpace = i3357[13]
  var i3365 = i3357[14]
  var i3364 = []
  for(var i = 0; i < i3365.length; i += 1) {
    i3364.push( i3365[i + 0] );
  }
  i3356.allTags = i3364
  return i3356
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i3368 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i3369 = data
  i3368.name = i3369[0]
  i3368.value = i3369[1]
  return i3368
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i3372 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i3373 = data
  i3372.id = i3373[0]
  i3372.name = i3373[1]
  i3372.value = i3373[2]
  return i3372
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i3376 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i3377 = data
  i3376.id = i3377[0]
  i3376.name = i3377[1]
  return i3376
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i3378 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i3379 = data
  i3378.fixedDeltaTime = i3379[0]
  i3378.maximumDeltaTime = i3379[1]
  i3378.timeScale = i3379[2]
  i3378.maximumParticleTimestep = i3379[3]
  return i3378
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i3380 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i3381 = data
  i3380.gravity = new pc.Vec3( i3381[0], i3381[1], i3381[2] )
  i3380.defaultSolverIterations = i3381[3]
  i3380.bounceThreshold = i3381[4]
  i3380.autoSyncTransforms = !!i3381[5]
  i3380.autoSimulation = !!i3381[6]
  var i3383 = i3381[7]
  var i3382 = []
  for(var i = 0; i < i3383.length; i += 1) {
    i3382.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i3383[i + 0]) );
  }
  i3380.collisionMatrix = i3382
  return i3380
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i3386 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i3387 = data
  i3386.enabled = !!i3387[0]
  i3386.layerId = i3387[1]
  i3386.otherLayerId = i3387[2]
  return i3386
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i3388 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i3389 = data
  request.r(i3389[0], i3389[1], 0, i3388, 'material')
  i3388.gravity = new pc.Vec2( i3389[2], i3389[3] )
  i3388.positionIterations = i3389[4]
  i3388.velocityIterations = i3389[5]
  i3388.velocityThreshold = i3389[6]
  i3388.maxLinearCorrection = i3389[7]
  i3388.maxAngularCorrection = i3389[8]
  i3388.maxTranslationSpeed = i3389[9]
  i3388.maxRotationSpeed = i3389[10]
  i3388.baumgarteScale = i3389[11]
  i3388.baumgarteTOIScale = i3389[12]
  i3388.timeToSleep = i3389[13]
  i3388.linearSleepTolerance = i3389[14]
  i3388.angularSleepTolerance = i3389[15]
  i3388.defaultContactOffset = i3389[16]
  i3388.autoSimulation = !!i3389[17]
  i3388.queriesHitTriggers = !!i3389[18]
  i3388.queriesStartInColliders = !!i3389[19]
  i3388.callbacksOnDisable = !!i3389[20]
  i3388.reuseCollisionCallbacks = !!i3389[21]
  i3388.autoSyncTransforms = !!i3389[22]
  var i3391 = i3389[23]
  var i3390 = []
  for(var i = 0; i < i3391.length; i += 1) {
    i3390.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i3391[i + 0]) );
  }
  i3388.collisionMatrix = i3390
  return i3388
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i3394 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i3395 = data
  i3394.enabled = !!i3395[0]
  i3394.layerId = i3395[1]
  i3394.otherLayerId = i3395[2]
  return i3394
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i3396 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i3397 = data
  var i3399 = i3397[0]
  var i3398 = []
  for(var i = 0; i < i3399.length; i += 1) {
    i3398.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3399[i + 0]) );
  }
  i3396.qualityLevels = i3398
  var i3401 = i3397[1]
  var i3400 = []
  for(var i = 0; i < i3401.length; i += 1) {
    i3400.push( i3401[i + 0] );
  }
  i3396.names = i3400
  i3396.shadows = i3397[2]
  i3396.anisotropicFiltering = i3397[3]
  i3396.antiAliasing = i3397[4]
  i3396.lodBias = i3397[5]
  i3396.shadowCascades = i3397[6]
  i3396.shadowDistance = i3397[7]
  i3396.shadowmaskMode = i3397[8]
  i3396.shadowProjection = i3397[9]
  i3396.shadowResolution = i3397[10]
  i3396.softParticles = !!i3397[11]
  i3396.softVegetation = !!i3397[12]
  i3396.activeColorSpace = i3397[13]
  i3396.desiredColorSpace = i3397[14]
  i3396.masterTextureLimit = i3397[15]
  i3396.maxQueuedFrames = i3397[16]
  i3396.particleRaycastBudget = i3397[17]
  i3396.pixelLightCount = i3397[18]
  i3396.realtimeReflectionProbes = !!i3397[19]
  i3396.shadowCascade2Split = i3397[20]
  i3396.shadowCascade4Split = new pc.Vec3( i3397[21], i3397[22], i3397[23] )
  i3396.streamingMipmapsActive = !!i3397[24]
  i3396.vSyncCount = i3397[25]
  i3396.asyncUploadBufferSize = i3397[26]
  i3396.asyncUploadTimeSlice = i3397[27]
  i3396.billboardsFaceCameraPosition = !!i3397[28]
  i3396.shadowNearPlaneOffset = i3397[29]
  i3396.streamingMipmapsMemoryBudget = i3397[30]
  i3396.maximumLODLevel = i3397[31]
  i3396.streamingMipmapsAddAllCameras = !!i3397[32]
  i3396.streamingMipmapsMaxLevelReduction = i3397[33]
  i3396.streamingMipmapsRenderersPerFrame = i3397[34]
  i3396.resolutionScalingFixedDPIFactor = i3397[35]
  i3396.streamingMipmapsMaxFileIORequests = i3397[36]
  i3396.currentQualityLevel = i3397[37]
  return i3396
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i3404 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i3405 = data
  i3404.name = i3405[0]
  var i3407 = i3405[1]
  var i3406 = []
  for(var i = 0; i < i3407.length; i += 1) {
    i3406.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i3407[i + 0]) );
  }
  i3404.tos = i3406
  var i3409 = i3405[2]
  var i3408 = []
  for(var i = 0; i < i3409.length; i += 1) {
    i3408.push( i3409[i + 0] );
  }
  i3404.constant = i3408
  i3404.isValid = !!i3405[3]
  i3404.isHuman = !!i3405[4]
  i3404.hasRootMotion = !!i3405[5]
  return i3404
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i3412 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i3413 = data
  i3412.hash = i3413[0]
  i3412.path = i3413[1]
  return i3412
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask"] = function (request, data, root) {
  var i3414 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask' )
  var i3415 = data
  i3414.name = i3415[0]
  var i3417 = i3415[1]
  var i3416 = []
  for(var i = 0; i < i3417.length; i += 1) {
    i3416.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement', i3417[i + 0]) );
  }
  i3414.elements = i3416
  i3414.mask = i3415[2]
  return i3414
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement"] = function (request, data, root) {
  var i3420 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement' )
  var i3421 = data
  i3420.path = i3421[0]
  i3420.weight = i3421[1]
  i3420.hash = i3421[2]
  return i3420
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i3422 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i3423 = data
  request.r(i3423[0], i3423[1], 0, i3422, 'm_ObjectArgument')
  i3422.m_ObjectArgumentAssemblyTypeName = i3423[2]
  i3422.m_IntArgument = i3423[3]
  i3422.m_FloatArgument = i3423[4]
  i3422.m_StringArgument = i3423[5]
  i3422.m_BoolArgument = !!i3423[6]
  return i3422
}

Deserializers["UnityEngine.EventSystems.EventTrigger+TriggerEvent"] = function (request, data, root) {
  var i3424 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+TriggerEvent' )
  var i3425 = data
  i3424.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i3425[0], i3424.m_PersistentCalls)
  return i3424
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i3428 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i3429 = data
  i3428.weight = i3429[0]
  i3428.vertices = i3429[1]
  i3428.normals = i3429[2]
  i3428.tangents = i3429[3]
  return i3428
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord"] = function (request, data, root) {
  var i3430 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord' )
  var i3431 = data
  i3430.m_GlyphIndex = i3431[0]
  i3430.m_GlyphValueRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphValueRecord', i3431[1], i3430.m_GlyphValueRecord)
  return i3430
}

Deserializers["TMPro.GlyphAnchorPoint"] = function (request, data, root) {
  var i3432 = root || request.c( 'TMPro.GlyphAnchorPoint' )
  var i3433 = data
  i3432.m_XCoordinate = i3433[0]
  i3432.m_YCoordinate = i3433[1]
  return i3432
}

Deserializers["TMPro.MarkPositionAdjustment"] = function (request, data, root) {
  var i3434 = root || request.c( 'TMPro.MarkPositionAdjustment' )
  var i3435 = data
  i3434.m_XPositionAdjustment = i3435[0]
  i3434.m_YPositionAdjustment = i3435[1]
  return i3434
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i3436 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i3437 = data
  i3436.xPlacement = i3437[0]
  i3436.yPlacement = i3437[1]
  i3436.xAdvance = i3437[2]
  i3436.yAdvance = i3437[3]
  return i3436
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphValueRecord"] = function (request, data, root) {
  var i3438 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphValueRecord' )
  var i3439 = data
  i3438.m_XPlacement = i3439[0]
  i3438.m_YPlacement = i3439[1]
  i3438.m_XAdvance = i3439[2]
  i3438.m_YAdvance = i3439[3]
  return i3438
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.Animation":{"playAutomatically":0,"clip":1,"clips":3,"wrapMode":4,"enabled":5},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Components.Animator":{"animatorController":0,"avatar":2,"updateMode":4,"hasTransformHierarchy":5,"applyRootMotion":6,"humanBones":7,"enabled":8},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer":{"sharedMesh":0,"bones":2,"updateWhenOffscreen":3,"localBounds":4,"rootBone":5,"blendShapesWeights":7,"enabled":8,"sharedMaterial":9,"sharedMaterials":11,"receiveShadows":12,"shadowCastingMode":13,"sortingLayerID":14,"sortingOrder":15,"lightmapIndex":16,"lightmapSceneIndex":17,"lightmapScaleOffset":18,"lightProbeUsage":22,"reflectionProbeUsage":23},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight":{"weight":0},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Components.TrailRenderer":{"positions":0,"positionCount":1,"time":2,"startWidth":3,"endWidth":4,"widthMultiplier":5,"autodestruct":6,"emitting":7,"numCornerVertices":8,"numCapVertices":9,"minVertexDistance":10,"colorGradient":11,"startColor":12,"endColor":16,"generateLightingData":20,"textureMode":21,"alignment":22,"widthCurve":23,"enabled":24,"sharedMaterial":25,"sharedMaterials":27,"receiveShadows":28,"shadowCastingMode":29,"sortingLayerID":30,"sortingOrder":31,"lightmapIndex":32,"lightmapSceneIndex":33,"lightmapScaleOffset":34,"lightProbeUsage":38,"reflectionProbeUsage":39},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.BoxCollider":{"center":0,"size":3,"enabled":6,"isTrigger":7,"material":8},"Luna.Unity.DTO.UnityEngine.Components.SphereCollider":{"center":0,"radius":3,"enabled":4,"isTrigger":5,"material":6},"Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer":{"color":0,"sprite":4,"flipX":6,"flipY":7,"drawMode":8,"size":9,"tileMode":11,"adaptiveModeThreshold":12,"maskInteraction":13,"spriteSortPoint":14,"enabled":15,"sharedMaterial":16,"sharedMaterials":18,"receiveShadows":19,"shadowCastingMode":20,"sortingLayerID":21,"sortingOrder":22,"lightmapIndex":23,"lightmapSceneIndex":24,"lightmapScaleOffset":25,"lightProbeUsage":29,"reflectionProbeUsage":30},"Luna.Unity.DTO.UnityEngine.Textures.Cubemap":{"name":0,"atlasId":1,"mipmapCount":2,"hdr":3,"size":4,"anisoLevel":5,"filterMode":6,"rects":7,"wrapU":8,"wrapV":9},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"isBaked":21,"mixedLightingMode":22,"enabled":23},"Luna.Unity.DTO.UnityEngine.Components.Rigidbody":{"mass":0,"drag":1,"angularDrag":2,"useGravity":3,"isKinematic":4,"constraints":5,"maxAngularVelocity":6,"collisionDetectionMode":7,"interpolation":8},"Luna.Unity.DTO.UnityEngine.Components.CharacterController":{"enabled":0,"center":1,"radius":4,"height":5,"minMoveDistance":6,"skinWidth":7,"enableOverlapRecovery":8},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip":{"name":0,"wrapMode":1,"isLooping":2,"length":3,"curves":4,"events":5,"halfPrecision":6,"_frameRate":7,"localBounds":8,"hasMuscleCurves":9,"clipMuscleConstant":10,"clipBindingConstant":11},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve":{"path":0,"hash":1,"componentType":2,"property":3,"keys":4,"objectReferenceKeys":5},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey":{"time":0,"value":1},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent":{"functionName":0,"floatParameter":1,"intParameter":2,"stringParameter":3,"objectReferenceParameter":4,"time":6},"Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds":{"center":0,"extends":3},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant":{"genericBindings":0,"pptrCurveMapping":1},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController":{"name":0,"layers":1,"parameters":2,"animationClips":3,"avatarUnsupported":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer":{"name":0,"defaultWeight":1,"blendingMode":2,"avatarMask":3,"syncedLayerIndex":4,"syncedLayerAffectsTiming":5,"syncedLayers":6,"stateMachine":7},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine":{"id":0,"name":1,"path":2,"states":3,"machines":4,"entryStateTransitions":5,"exitStateTransitions":6,"anyStateTransitions":7,"defaultStateId":8},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState":{"id":0,"name":1,"cycleOffset":2,"cycleOffsetParameter":3,"cycleOffsetParameterActive":4,"mirror":5,"mirrorParameter":6,"mirrorParameterActive":7,"motionId":8,"nameHash":9,"fullPathHash":10,"speed":11,"speedParameter":12,"speedParameterActive":13,"tag":14,"tagHash":15,"writeDefaultValues":16,"behaviours":17,"transitions":18},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition":{"fullPath":0,"canTransitionToSelf":1,"duration":2,"exitTime":3,"hasExitTime":4,"hasFixedDuration":5,"interruptionSource":6,"offset":7,"orderedInterruption":8,"destinationStateId":9,"isExit":10,"mute":11,"solo":12,"conditions":13},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition":{"mode":0,"parameter":1,"threshold":2},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition":{"destinationStateId":0,"isExit":1,"mute":2,"solo":3,"conditions":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter":{"defaultBool":0,"defaultFloat":1,"defaultInt":2,"name":3,"nameHash":4,"type":5},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar":{"name":0,"tos":1,"constant":2,"isValid":3,"isHuman":4,"hasRootMotion":5},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair":{"hash":0,"path":1},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask":{"name":0,"elements":1,"mask":2},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement":{"path":0,"weight":1,"hash":2},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"82":[83],"84":[83],"85":[83],"86":[83],"87":[83],"88":[83],"89":[41],"90":[61],"91":[73],"92":[73],"93":[73],"94":[73],"95":[73],"96":[73],"97":[98],"99":[98],"100":[98],"101":[98],"102":[98],"103":[98],"104":[98],"105":[98],"106":[98],"107":[98],"108":[98],"109":[98],"110":[98],"111":[61],"112":[45],"113":[114],"115":[114],"22":[17],"50":[116],"70":[75],"63":[61,64],"117":[17],"118":[61],"119":[61],"120":[65],"121":[17],"122":[26,17],"123":[45],"124":[26,17],"125":[17],"126":[17],"55":[45,17],"6":[17,26],"127":[128],"129":[128],"130":[128],"131":[17],"132":[17],"25":[22],"5":[26,17],"133":[17],"24":[22],"38":[17],"37":[17],"134":[17],"135":[17],"136":[17],"137":[17],"138":[17],"139":[17],"140":[17],"13":[26,17],"36":[17],"12":[17],"35":[17],"8":[17],"141":[26,17],"142":[17],"143":[76],"144":[76],"77":[76],"145":[76],"146":[61],"147":[61]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Transform","UnityEngine.MonoBehaviour","Saeeh.EggHud","UnityEngine.UI.Image","TMPro.TextMeshProUGUI","UnityEngine.GameObject","UnityEngine.UI.Slider","UnityEngine.UI.Button","UnityEngine.EventSystems.EventTrigger","Saeeh.BagCardView","UnityEngine.UI.ScrollRect","UnityEngine.UI.RawImage","UnityEngine.AudioClip","UnityEngine.AudioSource","LunaController","UnityEngine.RectTransform","Saeeh.InventoryTabButton","Saeeh.VirtualStick","Saeeh.HoldButton","PortableLookArea","UnityEngine.Canvas","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UnityEngine.CanvasRenderer","UnityEngine.Sprite","TMPro.TMP_FontAsset","UnityEngine.Material","HandTutMoveJoyStick","UnityEngine.Animation","UnityEngine.AnimationClip","UnityEngine.CanvasGroup","LookAreaPassthrough","UnityEngine.UI.Scrollbar","UnityEngine.UI.RectMask2D","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.ContentSizeFitter","Saeeh.PlayNowPulse","Saeeh.ModelView","UnityEngine.SkinnedMeshRenderer","UnityEngine.Animator","UnityEditor.Animations.AnimatorController","UnityEngine.Mesh","UnityEngine.MeshRenderer","UnityEngine.MeshFilter","UnityEngine.TrailRenderer","UnityEngine.ParticleSystemRenderer","UnityEngine.ParticleSystem","TrailUVScroll","UnityEngine.BoxCollider","UnityEngine.TextAsset","UnityEngine.Avatar","UnityEngine.SphereCollider","TMPro.TextMeshPro","TreadmillSpeedBurstItem","UnityEngine.SpriteRenderer","Saeeh.WorldBillboard","EggWorldInfo","PetIncomePopup","UnityEngine.Camera","UnityEngine.AudioListener","Saeeh.EggCamera","CameraObstacleAvoider","UnityEngine.Light","SkyCycle","Saeeh.GameController","Saeeh.EggGameData","Saeeh.EggWorld","Saeeh.EggActor","TreadmillSpeedBurstEffect","Saeeh.OriginalMapBindings","UnityEngine.Rigidbody","Saeeh.EndWallRing","UnityEngine.CharacterController","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.Cubemap","TMPro.TMP_Settings","TMPro.TMP_SpriteAsset","TMPro.TMP_StyleSheet","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.FlareLayer","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.ConstantForce","UnityEngine.FixedJoint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","UnityEngine.Renderer","UnityEngine.Rendering.UI.UIFoldout","UnityEngine.Rendering.Universal.PixelPerfectCamera","UnityEngine.Rendering.Universal.UniversalAdditionalCameraData","UnityEngine.Rendering.Universal.UniversalAdditionalLightData","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","TMPro.TextContainer","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","Unity.VisualScripting.ScriptMachine","Unity.VisualScripting.StateMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.Mask","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.Text","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "6000.0.78f1";

Deserializers.productName = "SAEEH_V01";

Deserializers.lunaInitializationTime = "11/25/2026 02:31:02";

Deserializers.lunaDaysRunning = "6.0";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "C1_2612_TamNTM_SAEEH_V02_DungNV";

Deserializers.lunaAppID = "44548";

Deserializers.projectId = "9585fa2e23a427b498f8c2bdf967c6a9";

Deserializers.packagesInfo = "com.unity.nuget.newtonsoft-json: 3.2.1\ncom.unity.render-pipelines.universal: 17.0.4\ncom.unity.timeline: 1.8.12\ncom.unity.ugui: 2.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "True";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1561";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4335";

Deserializers.runtimeAnalysisExcludedModules = "physics2d";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "True";

Deserializers.isLunaCompilerV2Used = "False";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "Android";

Deserializers.applicationIdentifier = "com.DefaultCompany.SAEEH_V01";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = false;

Deserializers.buildID = "3c022291-c23c-432d-af4c-10e50b72f425";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

