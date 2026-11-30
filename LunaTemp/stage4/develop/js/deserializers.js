var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i2574 = root || request.c( 'UnityEngine.JointSpring' )
  var i2575 = data
  i2574.spring = i2575[0]
  i2574.damper = i2575[1]
  i2574.targetPosition = i2575[2]
  return i2574
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i2576 = root || request.c( 'UnityEngine.JointMotor' )
  var i2577 = data
  i2576.m_TargetVelocity = i2577[0]
  i2576.m_Force = i2577[1]
  i2576.m_FreeSpin = i2577[2]
  return i2576
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i2578 = root || request.c( 'UnityEngine.JointLimits' )
  var i2579 = data
  i2578.m_Min = i2579[0]
  i2578.m_Max = i2579[1]
  i2578.m_Bounciness = i2579[2]
  i2578.m_BounceMinVelocity = i2579[3]
  i2578.m_ContactDistance = i2579[4]
  i2578.minBounce = i2579[5]
  i2578.maxBounce = i2579[6]
  return i2578
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i2580 = root || request.c( 'UnityEngine.JointDrive' )
  var i2581 = data
  i2580.m_PositionSpring = i2581[0]
  i2580.m_PositionDamper = i2581[1]
  i2580.m_MaximumForce = i2581[2]
  i2580.m_UseAcceleration = i2581[3]
  return i2580
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i2582 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i2583 = data
  i2582.m_Spring = i2583[0]
  i2582.m_Damper = i2583[1]
  return i2582
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i2584 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i2585 = data
  i2584.m_Limit = i2585[0]
  i2584.m_Bounciness = i2585[1]
  i2584.m_ContactDistance = i2585[2]
  return i2584
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i2586 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i2587 = data
  i2586.m_ExtremumSlip = i2587[0]
  i2586.m_ExtremumValue = i2587[1]
  i2586.m_AsymptoteSlip = i2587[2]
  i2586.m_AsymptoteValue = i2587[3]
  i2586.m_Stiffness = i2587[4]
  return i2586
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i2588 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i2589 = data
  i2588.m_LowerAngle = i2589[0]
  i2588.m_UpperAngle = i2589[1]
  return i2588
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i2590 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i2591 = data
  i2590.m_MotorSpeed = i2591[0]
  i2590.m_MaximumMotorTorque = i2591[1]
  return i2590
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i2592 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i2593 = data
  i2592.m_DampingRatio = i2593[0]
  i2592.m_Frequency = i2593[1]
  i2592.m_Angle = i2593[2]
  return i2592
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i2594 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i2595 = data
  i2594.m_LowerTranslation = i2595[0]
  i2594.m_UpperTranslation = i2595[1]
  return i2594
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i2596 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i2597 = data
  i2596.name = i2597[0]
  i2596.width = i2597[1]
  i2596.height = i2597[2]
  i2596.mipmapCount = i2597[3]
  i2596.anisoLevel = i2597[4]
  i2596.filterMode = i2597[5]
  i2596.hdr = !!i2597[6]
  i2596.format = i2597[7]
  i2596.wrapMode = i2597[8]
  i2596.alphaIsTransparency = !!i2597[9]
  i2596.alphaSource = i2597[10]
  i2596.graphicsFormat = i2597[11]
  i2596.sRGBTexture = !!i2597[12]
  i2596.desiredColorSpace = i2597[13]
  i2596.wrapU = i2597[14]
  i2596.wrapV = i2597[15]
  return i2596
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i2598 = root || new pc.UnityMaterial()
  var i2599 = data
  i2598.name = i2599[0]
  request.r(i2599[1], i2599[2], 0, i2598, 'shader')
  i2598.renderQueue = i2599[3]
  i2598.enableInstancing = !!i2599[4]
  var i2601 = i2599[5]
  var i2600 = []
  for(var i = 0; i < i2601.length; i += 1) {
    i2600.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i2601[i + 0]) );
  }
  i2598.floatParameters = i2600
  var i2603 = i2599[6]
  var i2602 = []
  for(var i = 0; i < i2603.length; i += 1) {
    i2602.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i2603[i + 0]) );
  }
  i2598.colorParameters = i2602
  var i2605 = i2599[7]
  var i2604 = []
  for(var i = 0; i < i2605.length; i += 1) {
    i2604.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i2605[i + 0]) );
  }
  i2598.vectorParameters = i2604
  var i2607 = i2599[8]
  var i2606 = []
  for(var i = 0; i < i2607.length; i += 1) {
    i2606.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i2607[i + 0]) );
  }
  i2598.textureParameters = i2606
  var i2609 = i2599[9]
  var i2608 = []
  for(var i = 0; i < i2609.length; i += 1) {
    i2608.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i2609[i + 0]) );
  }
  i2598.materialFlags = i2608
  return i2598
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i2612 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i2613 = data
  i2612.name = i2613[0]
  i2612.value = i2613[1]
  return i2612
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i2616 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i2617 = data
  i2616.name = i2617[0]
  i2616.value = new pc.Color(i2617[1], i2617[2], i2617[3], i2617[4])
  return i2616
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i2620 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i2621 = data
  i2620.name = i2621[0]
  i2620.value = new pc.Vec4( i2621[1], i2621[2], i2621[3], i2621[4] )
  return i2620
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i2624 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i2625 = data
  i2624.name = i2625[0]
  request.r(i2625[1], i2625[2], 0, i2624, 'value')
  return i2624
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i2628 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i2629 = data
  i2628.name = i2629[0]
  i2628.enabled = !!i2629[1]
  return i2628
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i2630 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i2631 = data
  i2630.position = new pc.Vec3( i2631[0], i2631[1], i2631[2] )
  i2630.scale = new pc.Vec3( i2631[3], i2631[4], i2631[5] )
  i2630.rotation = new pc.Quat(i2631[6], i2631[7], i2631[8], i2631[9])
  return i2630
}

Deserializers["Saeeh.EggHud"] = function (request, data, root) {
  var i2632 = root || request.c( 'Saeeh.EggHud' )
  var i2633 = data
  var i2635 = i2633[0]
  var i2634 = []
  for(var i = 0; i < i2635.length; i += 2) {
  request.r(i2635[i + 0], i2635[i + 1], 2, i2634, '')
  }
  i2632.pocketIcons = i2634
  request.r(i2633[1], i2633[2], 0, i2632, 'speed')
  request.r(i2633[3], i2633[4], 0, i2632, 'sun')
  request.r(i2633[5], i2633[6], 0, i2632, 'firstPocketIcon')
  request.r(i2633[7], i2633[8], 0, i2632, 'dropControl')
  request.r(i2633[9], i2633[10], 0, i2632, 'guideBanner')
  request.r(i2633[11], i2633[12], 0, i2632, 'tutorialRunBar')
  request.r(i2633[13], i2633[14], 0, i2632, 'dailyBadge')
  request.r(i2633[15], i2633[16], 0, i2632, 'phaseFrame')
  request.r(i2633[17], i2633[18], 0, i2632, 'tutorialHand')
  request.r(i2633[19], i2633[20], 0, i2632, 'bagPanel')
  request.r(i2633[21], i2633[22], 0, i2632, 'blockPanel')
  var i2637 = i2633[23]
  var i2636 = []
  for(var i = 0; i < i2637.length; i += 2) {
  request.r(i2637[i + 0], i2637[i + 1], 2, i2636, '')
  }
  i2632.tabFaces = i2636
  var i2639 = i2633[24]
  var i2638 = []
  for(var i = 0; i < i2639.length; i += 2) {
  request.r(i2639[i + 0], i2639[i + 1], 2, i2638, '')
  }
  i2632.tabLabels = i2638
  var i2641 = i2633[25]
  var i2640 = []
  for(var i = 0; i < i2641.length; i += 2) {
  request.r(i2641[i + 0], i2641[i + 1], 2, i2640, '')
  }
  i2632.slotDragEvents = i2640
  request.r(i2633[26], i2633[27], 0, i2632, 'cardPrefab')
  request.r(i2633[28], i2633[29], 0, i2632, 'bagScroll')
  request.r(i2633[30], i2633[31], 0, i2632, 'dragPreview')
  request.r(i2633[32], i2633[33], 0, i2632, 'endWallLogo')
  request.r(i2633[34], i2633[35], 0, i2632, 'endWallTitle')
  request.r(i2633[36], i2633[37], 0, i2632, 'popupOpenClip')
  request.r(i2633[38], i2633[39], 0, i2632, 'popupAudio')
  var i2643 = i2633[40]
  var i2642 = []
  for(var i = 0; i < i2643.length; i += 1) {
    i2642.push( request.d('Saeeh.EggHud+PopupBinding', i2643[i + 0]) );
  }
  i2632.popupBindings = i2642
  request.r(i2633[41], i2633[42], 0, i2632, 'playworks')
  request.r(i2633[43], i2633[44], 0, i2632, 'root')
  request.r(i2633[45], i2633[46], 0, i2632, 'stats')
  request.r(i2633[47], i2633[48], 0, i2632, 'phase')
  request.r(i2633[49], i2633[50], 0, i2632, 'notice')
  request.r(i2633[51], i2633[52], 0, i2632, 'guide')
  request.r(i2633[53], i2633[54], 0, i2632, 'holdBar')
  var i2645 = i2633[55]
  var i2644 = []
  for(var i = 0; i < i2645.length; i += 2) {
  request.r(i2645[i + 0], i2645[i + 1], 2, i2644, '')
  }
  i2632.hudButtons = i2644
  request.r(i2633[56], i2633[57], 0, i2632, 'stick')
  request.r(i2633[58], i2633[59], 0, i2632, 'interact')
  request.r(i2633[60], i2633[61], 0, i2632, 'lookArea')
  request.r(i2633[62], i2633[63], 0, i2632, 'chaseWarning')
  request.r(i2633[64], i2633[65], 0, i2632, 'chaseVignette')
  request.r(i2633[66], i2633[67], 0, i2632, 'runTitleFill')
  request.r(i2633[68], i2633[69], 0, i2632, 'chaseMusic')
  var i2647 = i2633[70]
  var i2646 = []
  for(var i = 0; i < i2647.length; i += 2) {
  request.r(i2647[i + 0], i2647[i + 1], 2, i2646, '')
  }
  i2632.bagTabs = i2646
  return i2632
}

Deserializers["Saeeh.EggHud+PopupBinding"] = function (request, data, root) {
  var i2656 = root || request.c( 'Saeeh.EggHud+PopupBinding' )
  var i2657 = data
  i2656.key = i2657[0]
  request.r(i2657[1], i2657[2], 0, i2656, 'panel')
  request.r(i2657[3], i2657[4], 0, i2656, 'background')
  request.r(i2657[5], i2657[6], 0, i2656, 'close')
  return i2656
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i2660 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i2661 = data
  request.r(i2661[0], i2661[1], 0, i2660, 'clip')
  request.r(i2661[2], i2661[3], 0, i2660, 'outputAudioMixerGroup')
  i2660.playOnAwake = !!i2661[4]
  i2660.loop = !!i2661[5]
  i2660.time = i2661[6]
  i2660.volume = i2661[7]
  i2660.pitch = i2661[8]
  i2660.enabled = !!i2661[9]
  return i2660
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i2662 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i2663 = data
  i2662.pivot = new pc.Vec2( i2663[0], i2663[1] )
  i2662.anchorMin = new pc.Vec2( i2663[2], i2663[3] )
  i2662.anchorMax = new pc.Vec2( i2663[4], i2663[5] )
  i2662.sizeDelta = new pc.Vec2( i2663[6], i2663[7] )
  i2662.anchoredPosition3D = new pc.Vec3( i2663[8], i2663[9], i2663[10] )
  i2662.rotation = new pc.Quat(i2663[11], i2663[12], i2663[13], i2663[14])
  i2662.scale = new pc.Vec3( i2663[15], i2663[16], i2663[17] )
  return i2662
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i2664 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i2665 = data
  i2664.planeDistance = i2665[0]
  i2664.referencePixelsPerUnit = i2665[1]
  i2664.isFallbackOverlay = !!i2665[2]
  i2664.renderMode = i2665[3]
  i2664.renderOrder = i2665[4]
  i2664.sortingLayerName = i2665[5]
  i2664.sortingOrder = i2665[6]
  i2664.scaleFactor = i2665[7]
  request.r(i2665[8], i2665[9], 0, i2664, 'worldCamera')
  i2664.overrideSorting = !!i2665[10]
  i2664.pixelPerfect = !!i2665[11]
  i2664.targetDisplay = i2665[12]
  i2664.overridePixelPerfect = !!i2665[13]
  i2664.enabled = !!i2665[14]
  return i2664
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i2666 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i2667 = data
  i2666.m_UiScaleMode = i2667[0]
  i2666.m_ReferencePixelsPerUnit = i2667[1]
  i2666.m_ScaleFactor = i2667[2]
  i2666.m_ReferenceResolution = new pc.Vec2( i2667[3], i2667[4] )
  i2666.m_ScreenMatchMode = i2667[5]
  i2666.m_MatchWidthOrHeight = i2667[6]
  i2666.m_PhysicalUnit = i2667[7]
  i2666.m_FallbackScreenDPI = i2667[8]
  i2666.m_DefaultSpriteDPI = i2667[9]
  i2666.m_DynamicPixelsPerUnit = i2667[10]
  i2666.m_PresetInfoIsWorld = !!i2667[11]
  return i2666
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i2668 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i2669 = data
  i2668.m_IgnoreReversedGraphics = !!i2669[0]
  i2668.m_BlockingObjects = i2669[1]
  i2668.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i2669[2] )
  return i2668
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i2670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i2671 = data
  i2670.cullTransparentMesh = !!i2671[0]
  return i2670
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i2672 = root || request.c( 'UnityEngine.UI.Image' )
  var i2673 = data
  request.r(i2673[0], i2673[1], 0, i2672, 'm_Sprite')
  i2672.m_Type = i2673[2]
  i2672.m_PreserveAspect = !!i2673[3]
  i2672.m_FillCenter = !!i2673[4]
  i2672.m_FillMethod = i2673[5]
  i2672.m_FillAmount = i2673[6]
  i2672.m_FillClockwise = !!i2673[7]
  i2672.m_FillOrigin = i2673[8]
  i2672.m_UseSpriteMesh = !!i2673[9]
  i2672.m_PixelsPerUnitMultiplier = i2673[10]
  request.r(i2673[11], i2673[12], 0, i2672, 'm_Material')
  i2672.m_Maskable = !!i2673[13]
  i2672.m_Color = new pc.Color(i2673[14], i2673[15], i2673[16], i2673[17])
  i2672.m_RaycastTarget = !!i2673[18]
  i2672.m_RaycastPadding = new pc.Vec4( i2673[19], i2673[20], i2673[21], i2673[22] )
  return i2672
}

Deserializers["PortableLookArea"] = function (request, data, root) {
  var i2674 = root || request.c( 'PortableLookArea' )
  var i2675 = data
  i2674.sensitivity = i2675[0]
  i2674.rightHalfOnly = !!i2675[1]
  return i2674
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i2676 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i2677 = data
  i2676.name = i2677[0]
  i2676.tagId = i2677[1]
  i2676.enabled = !!i2677[2]
  i2676.isStatic = !!i2677[3]
  i2676.layer = i2677[4]
  return i2676
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i2678 = root || request.c( 'UnityEngine.UI.Button' )
  var i2679 = data
  i2678.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2679[0], i2678.m_OnClick)
  i2678.m_Navigation = request.d('UnityEngine.UI.Navigation', i2679[1], i2678.m_Navigation)
  i2678.m_Transition = i2679[2]
  i2678.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2679[3], i2678.m_Colors)
  i2678.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2679[4], i2678.m_SpriteState)
  i2678.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2679[5], i2678.m_AnimationTriggers)
  i2678.m_Interactable = !!i2679[6]
  request.r(i2679[7], i2679[8], 0, i2678, 'm_TargetGraphic')
  return i2678
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i2680 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i2681 = data
  i2680.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2681[0], i2680.m_PersistentCalls)
  return i2680
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i2682 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i2683 = data
  var i2685 = i2683[0]
  var i2684 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i2685.length; i += 1) {
    i2684.add(request.d('UnityEngine.Events.PersistentCall', i2685[i + 0]));
  }
  i2682.m_Calls = i2684
  return i2682
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i2688 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i2689 = data
  request.r(i2689[0], i2689[1], 0, i2688, 'm_Target')
  i2688.m_TargetAssemblyTypeName = i2689[2]
  i2688.m_MethodName = i2689[3]
  i2688.m_Mode = i2689[4]
  i2688.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i2689[5], i2688.m_Arguments)
  i2688.m_CallState = i2689[6]
  return i2688
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i2690 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i2691 = data
  i2690.m_Mode = i2691[0]
  i2690.m_WrapAround = !!i2691[1]
  request.r(i2691[2], i2691[3], 0, i2690, 'm_SelectOnUp')
  request.r(i2691[4], i2691[5], 0, i2690, 'm_SelectOnDown')
  request.r(i2691[6], i2691[7], 0, i2690, 'm_SelectOnLeft')
  request.r(i2691[8], i2691[9], 0, i2690, 'm_SelectOnRight')
  return i2690
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i2692 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i2693 = data
  i2692.m_NormalColor = new pc.Color(i2693[0], i2693[1], i2693[2], i2693[3])
  i2692.m_HighlightedColor = new pc.Color(i2693[4], i2693[5], i2693[6], i2693[7])
  i2692.m_PressedColor = new pc.Color(i2693[8], i2693[9], i2693[10], i2693[11])
  i2692.m_SelectedColor = new pc.Color(i2693[12], i2693[13], i2693[14], i2693[15])
  i2692.m_DisabledColor = new pc.Color(i2693[16], i2693[17], i2693[18], i2693[19])
  i2692.m_ColorMultiplier = i2693[20]
  i2692.m_FadeDuration = i2693[21]
  return i2692
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i2694 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i2695 = data
  request.r(i2695[0], i2695[1], 0, i2694, 'm_HighlightedSprite')
  request.r(i2695[2], i2695[3], 0, i2694, 'm_PressedSprite')
  request.r(i2695[4], i2695[5], 0, i2694, 'm_SelectedSprite')
  request.r(i2695[6], i2695[7], 0, i2694, 'm_DisabledSprite')
  return i2694
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i2696 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i2697 = data
  i2696.m_NormalTrigger = i2697[0]
  i2696.m_HighlightedTrigger = i2697[1]
  i2696.m_PressedTrigger = i2697[2]
  i2696.m_SelectedTrigger = i2697[3]
  i2696.m_DisabledTrigger = i2697[4]
  return i2696
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i2698 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i2699 = data
  i2698.m_hasFontAssetChanged = !!i2699[0]
  request.r(i2699[1], i2699[2], 0, i2698, 'm_baseMaterial')
  i2698.m_maskOffset = new pc.Vec4( i2699[3], i2699[4], i2699[5], i2699[6] )
  i2698.m_text = i2699[7]
  i2698.m_isRightToLeft = !!i2699[8]
  request.r(i2699[9], i2699[10], 0, i2698, 'm_fontAsset')
  request.r(i2699[11], i2699[12], 0, i2698, 'm_sharedMaterial')
  var i2701 = i2699[13]
  var i2700 = []
  for(var i = 0; i < i2701.length; i += 2) {
  request.r(i2701[i + 0], i2701[i + 1], 2, i2700, '')
  }
  i2698.m_fontSharedMaterials = i2700
  request.r(i2699[14], i2699[15], 0, i2698, 'm_fontMaterial')
  var i2703 = i2699[16]
  var i2702 = []
  for(var i = 0; i < i2703.length; i += 2) {
  request.r(i2703[i + 0], i2703[i + 1], 2, i2702, '')
  }
  i2698.m_fontMaterials = i2702
  i2698.m_fontColor32 = UnityEngine.Color32.ConstructColor(i2699[17], i2699[18], i2699[19], i2699[20])
  i2698.m_fontColor = new pc.Color(i2699[21], i2699[22], i2699[23], i2699[24])
  i2698.m_enableVertexGradient = !!i2699[25]
  i2698.m_colorMode = i2699[26]
  i2698.m_fontColorGradient = request.d('TMPro.VertexGradient', i2699[27], i2698.m_fontColorGradient)
  request.r(i2699[28], i2699[29], 0, i2698, 'm_fontColorGradientPreset')
  request.r(i2699[30], i2699[31], 0, i2698, 'm_spriteAsset')
  i2698.m_tintAllSprites = !!i2699[32]
  request.r(i2699[33], i2699[34], 0, i2698, 'm_StyleSheet')
  i2698.m_TextStyleHashCode = i2699[35]
  i2698.m_overrideHtmlColors = !!i2699[36]
  i2698.m_faceColor = UnityEngine.Color32.ConstructColor(i2699[37], i2699[38], i2699[39], i2699[40])
  i2698.m_fontSize = i2699[41]
  i2698.m_fontSizeBase = i2699[42]
  i2698.m_fontWeight = i2699[43]
  i2698.m_enableAutoSizing = !!i2699[44]
  i2698.m_fontSizeMin = i2699[45]
  i2698.m_fontSizeMax = i2699[46]
  i2698.m_fontStyle = i2699[47]
  i2698.m_HorizontalAlignment = i2699[48]
  i2698.m_VerticalAlignment = i2699[49]
  i2698.m_textAlignment = i2699[50]
  i2698.m_characterSpacing = i2699[51]
  i2698.m_characterHorizontalScale = i2699[52]
  i2698.m_wordSpacing = i2699[53]
  i2698.m_lineSpacing = i2699[54]
  i2698.m_lineSpacingMax = i2699[55]
  i2698.m_paragraphSpacing = i2699[56]
  i2698.m_charWidthMaxAdj = i2699[57]
  i2698.m_TextWrappingMode = i2699[58]
  i2698.m_wordWrappingRatios = i2699[59]
  i2698.m_overflowMode = i2699[60]
  request.r(i2699[61], i2699[62], 0, i2698, 'm_linkedTextComponent')
  request.r(i2699[63], i2699[64], 0, i2698, 'parentLinkedComponent')
  i2698.m_enableKerning = !!i2699[65]
  var i2705 = i2699[66]
  var i2704 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i2705.length; i += 1) {
    i2704.add(i2705[i + 0]);
  }
  i2698.m_ActiveFontFeatures = i2704
  i2698.m_enableExtraPadding = !!i2699[67]
  i2698.checkPaddingRequired = !!i2699[68]
  i2698.m_isRichText = !!i2699[69]
  i2698.m_parseCtrlCharacters = !!i2699[70]
  i2698.m_isOrthographic = !!i2699[71]
  i2698.m_isCullingEnabled = !!i2699[72]
  i2698.m_horizontalMapping = i2699[73]
  i2698.m_verticalMapping = i2699[74]
  i2698.m_uvLineOffset = i2699[75]
  i2698.m_geometrySortingOrder = i2699[76]
  i2698.m_IsTextObjectScaleStatic = !!i2699[77]
  i2698.m_VertexBufferAutoSizeReduction = !!i2699[78]
  i2698.m_useMaxVisibleDescender = !!i2699[79]
  i2698.m_pageToDisplay = i2699[80]
  i2698.m_margin = new pc.Vec4( i2699[81], i2699[82], i2699[83], i2699[84] )
  i2698.m_isUsingLegacyAnimationComponent = !!i2699[85]
  i2698.m_isVolumetricText = !!i2699[86]
  request.r(i2699[87], i2699[88], 0, i2698, 'm_Material')
  i2698.m_EmojiFallbackSupport = !!i2699[89]
  i2698.m_Maskable = !!i2699[90]
  i2698.m_Color = new pc.Color(i2699[91], i2699[92], i2699[93], i2699[94])
  i2698.m_RaycastTarget = !!i2699[95]
  i2698.m_RaycastPadding = new pc.Vec4( i2699[96], i2699[97], i2699[98], i2699[99] )
  return i2698
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i2708 = root || request.c( 'TMPro.VertexGradient' )
  var i2709 = data
  i2708.topLeft = new pc.Color(i2709[0], i2709[1], i2709[2], i2709[3])
  i2708.topRight = new pc.Color(i2709[4], i2709[5], i2709[6], i2709[7])
  i2708.bottomLeft = new pc.Color(i2709[8], i2709[9], i2709[10], i2709[11])
  i2708.bottomRight = new pc.Color(i2709[12], i2709[13], i2709[14], i2709[15])
  return i2708
}

Deserializers["Saeeh.VirtualStick"] = function (request, data, root) {
  var i2712 = root || request.c( 'Saeeh.VirtualStick' )
  var i2713 = data
  request.r(i2713[0], i2713[1], 0, i2712, 'knob')
  return i2712
}

Deserializers["LookAreaPassthrough"] = function (request, data, root) {
  var i2714 = root || request.c( 'LookAreaPassthrough' )
  var i2715 = data
  request.r(i2715[0], i2715[1], 0, i2714, 'lookArea')
  return i2714
}

Deserializers["Saeeh.HoldButton"] = function (request, data, root) {
  var i2716 = root || request.c( 'Saeeh.HoldButton' )
  var i2717 = data
  i2716.Held = !!i2717[0]
  return i2716
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i2718 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i2719 = data
  request.r(i2719[0], i2719[1], 0, i2718, 'm_Texture')
  i2718.m_UVRect = UnityEngine.Rect.MinMaxRect(i2719[2], i2719[3], i2719[4], i2719[5])
  request.r(i2719[6], i2719[7], 0, i2718, 'm_Material')
  i2718.m_Maskable = !!i2719[8]
  i2718.m_Color = new pc.Color(i2719[9], i2719[10], i2719[11], i2719[12])
  i2718.m_RaycastTarget = !!i2719[13]
  i2718.m_RaycastPadding = new pc.Vec4( i2719[14], i2719[15], i2719[16], i2719[17] )
  return i2718
}

Deserializers["Saeeh.InventoryTabButton"] = function (request, data, root) {
  var i2720 = root || request.c( 'Saeeh.InventoryTabButton' )
  var i2721 = data
  request.r(i2721[0], i2721[1], 0, i2720, 'highlight')
  i2720.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2721[2], i2720.m_OnClick)
  i2720.m_Navigation = request.d('UnityEngine.UI.Navigation', i2721[3], i2720.m_Navigation)
  i2720.m_Transition = i2721[4]
  i2720.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2721[5], i2720.m_Colors)
  i2720.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2721[6], i2720.m_SpriteState)
  i2720.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2721[7], i2720.m_AnimationTriggers)
  i2720.m_Interactable = !!i2721[8]
  request.r(i2721[9], i2721[10], 0, i2720, 'm_TargetGraphic')
  return i2720
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i2722 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i2723 = data
  request.r(i2723[0], i2723[1], 0, i2722, 'm_Content')
  i2722.m_Horizontal = !!i2723[2]
  i2722.m_Vertical = !!i2723[3]
  i2722.m_MovementType = i2723[4]
  i2722.m_Elasticity = i2723[5]
  i2722.m_Inertia = !!i2723[6]
  i2722.m_DecelerationRate = i2723[7]
  i2722.m_ScrollSensitivity = i2723[8]
  request.r(i2723[9], i2723[10], 0, i2722, 'm_Viewport')
  request.r(i2723[11], i2723[12], 0, i2722, 'm_HorizontalScrollbar')
  request.r(i2723[13], i2723[14], 0, i2722, 'm_VerticalScrollbar')
  i2722.m_HorizontalScrollbarVisibility = i2723[15]
  i2722.m_VerticalScrollbarVisibility = i2723[16]
  i2722.m_HorizontalScrollbarSpacing = i2723[17]
  i2722.m_VerticalScrollbarSpacing = i2723[18]
  i2722.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i2723[19], i2722.m_OnValueChanged)
  return i2722
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i2724 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i2725 = data
  i2724.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2725[0], i2724.m_PersistentCalls)
  return i2724
}

Deserializers["UnityEngine.UI.RectMask2D"] = function (request, data, root) {
  var i2726 = root || request.c( 'UnityEngine.UI.RectMask2D' )
  var i2727 = data
  i2726.m_Padding = new pc.Vec4( i2727[0], i2727[1], i2727[2], i2727[3] )
  i2726.m_Softness = new pc.Vec2( i2727[4], i2727[5] )
  return i2726
}

Deserializers["UnityEngine.UI.GridLayoutGroup"] = function (request, data, root) {
  var i2728 = root || request.c( 'UnityEngine.UI.GridLayoutGroup' )
  var i2729 = data
  i2728.m_StartCorner = i2729[0]
  i2728.m_StartAxis = i2729[1]
  i2728.m_CellSize = new pc.Vec2( i2729[2], i2729[3] )
  i2728.m_Spacing = new pc.Vec2( i2729[4], i2729[5] )
  i2728.m_Constraint = i2729[6]
  i2728.m_ConstraintCount = i2729[7]
  i2728.m_Padding = UnityEngine.RectOffset.FromPaddings(i2729[8], i2729[9], i2729[10], i2729[11])
  i2728.m_ChildAlignment = i2729[12]
  return i2728
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i2730 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i2731 = data
  i2730.m_HorizontalFit = i2731[0]
  i2730.m_VerticalFit = i2731[1]
  return i2730
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i2732 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i2733 = data
  request.r(i2733[0], i2733[1], 0, i2732, 'm_HandleRect')
  i2732.m_Direction = i2733[2]
  i2732.m_Value = i2733[3]
  i2732.m_Size = i2733[4]
  i2732.m_NumberOfSteps = i2733[5]
  i2732.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i2733[6], i2732.m_OnValueChanged)
  i2732.m_Navigation = request.d('UnityEngine.UI.Navigation', i2733[7], i2732.m_Navigation)
  i2732.m_Transition = i2733[8]
  i2732.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2733[9], i2732.m_Colors)
  i2732.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2733[10], i2732.m_SpriteState)
  i2732.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2733[11], i2732.m_AnimationTriggers)
  i2732.m_Interactable = !!i2733[12]
  request.r(i2733[13], i2733[14], 0, i2732, 'm_TargetGraphic')
  return i2732
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i2734 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i2735 = data
  i2734.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2735[0], i2734.m_PersistentCalls)
  return i2734
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i2736 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i2737 = data
  i2736.m_Alpha = i2737[0]
  i2736.m_Interactable = !!i2737[1]
  i2736.m_BlocksRaycasts = !!i2737[2]
  i2736.m_IgnoreParentGroups = !!i2737[3]
  i2736.enabled = !!i2737[4]
  return i2736
}

Deserializers["UnityEngine.EventSystems.EventTrigger"] = function (request, data, root) {
  var i2738 = root || request.c( 'UnityEngine.EventSystems.EventTrigger' )
  var i2739 = data
  var i2741 = i2739[0]
  var i2740 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.EventSystems.EventTrigger+Entry')))
  for(var i = 0; i < i2741.length; i += 1) {
    i2740.add(request.d('UnityEngine.EventSystems.EventTrigger+Entry', i2741[i + 0]));
  }
  i2738.m_Delegates = i2740
  return i2738
}

Deserializers["UnityEngine.EventSystems.EventTrigger+Entry"] = function (request, data, root) {
  var i2744 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+Entry' )
  var i2745 = data
  i2744.eventID = i2745[0]
  i2744.callback = request.d('UnityEngine.EventSystems.EventTrigger+TriggerEvent', i2745[1], i2744.callback)
  return i2744
}

Deserializers["Saeeh.PlayNowPulse"] = function (request, data, root) {
  var i2746 = root || request.c( 'Saeeh.PlayNowPulse' )
  var i2747 = data
  return i2746
}

Deserializers["UnityEngine.UI.Slider"] = function (request, data, root) {
  var i2748 = root || request.c( 'UnityEngine.UI.Slider' )
  var i2749 = data
  request.r(i2749[0], i2749[1], 0, i2748, 'm_FillRect')
  request.r(i2749[2], i2749[3], 0, i2748, 'm_HandleRect')
  i2748.m_Direction = i2749[4]
  i2748.m_MinValue = i2749[5]
  i2748.m_MaxValue = i2749[6]
  i2748.m_WholeNumbers = !!i2749[7]
  i2748.m_Value = i2749[8]
  i2748.m_OnValueChanged = request.d('UnityEngine.UI.Slider+SliderEvent', i2749[9], i2748.m_OnValueChanged)
  i2748.m_Navigation = request.d('UnityEngine.UI.Navigation', i2749[10], i2748.m_Navigation)
  i2748.m_Transition = i2749[11]
  i2748.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2749[12], i2748.m_Colors)
  i2748.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2749[13], i2748.m_SpriteState)
  i2748.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2749[14], i2748.m_AnimationTriggers)
  i2748.m_Interactable = !!i2749[15]
  request.r(i2749[16], i2749[17], 0, i2748, 'm_TargetGraphic')
  return i2748
}

Deserializers["UnityEngine.UI.Slider+SliderEvent"] = function (request, data, root) {
  var i2750 = root || request.c( 'UnityEngine.UI.Slider+SliderEvent' )
  var i2751 = data
  i2750.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2751[0], i2750.m_PersistentCalls)
  return i2750
}

Deserializers["Saeeh.BagCardView"] = function (request, data, root) {
  var i2752 = root || request.c( 'Saeeh.BagCardView' )
  var i2753 = data
  request.r(i2753[0], i2753[1], 0, i2752, 'icon')
  request.r(i2753[2], i2753[3], 0, i2752, 'itemName')
  request.r(i2753[4], i2753[5], 0, i2752, 'weight')
  request.r(i2753[6], i2753[7], 0, i2752, 'button')
  request.r(i2753[8], i2753[9], 0, i2752, 'dragEvents')
  return i2752
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i2754 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i2755 = data
  i2754.name = i2755[0]
  i2754.halfPrecision = !!i2755[1]
  i2754.useSimplification = !!i2755[2]
  i2754.useUInt32IndexFormat = !!i2755[3]
  i2754.vertexCount = i2755[4]
  i2754.aabb = i2755[5]
  var i2757 = i2755[6]
  var i2756 = []
  for(var i = 0; i < i2757.length; i += 1) {
    i2756.push( !!i2757[i + 0] );
  }
  i2754.streams = i2756
  i2754.vertices = i2755[7]
  var i2759 = i2755[8]
  var i2758 = []
  for(var i = 0; i < i2759.length; i += 1) {
    i2758.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i2759[i + 0]) );
  }
  i2754.subMeshes = i2758
  var i2761 = i2755[9]
  var i2760 = []
  for(var i = 0; i < i2761.length; i += 16) {
    i2760.push( new pc.Mat4().setData(i2761[i + 0], i2761[i + 1], i2761[i + 2], i2761[i + 3],  i2761[i + 4], i2761[i + 5], i2761[i + 6], i2761[i + 7],  i2761[i + 8], i2761[i + 9], i2761[i + 10], i2761[i + 11],  i2761[i + 12], i2761[i + 13], i2761[i + 14], i2761[i + 15]) );
  }
  i2754.bindposes = i2760
  var i2763 = i2755[10]
  var i2762 = []
  for(var i = 0; i < i2763.length; i += 1) {
    i2762.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i2763[i + 0]) );
  }
  i2754.blendShapes = i2762
  return i2754
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i2768 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i2769 = data
  i2768.triangles = i2769[0]
  return i2768
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i2774 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i2775 = data
  i2774.name = i2775[0]
  var i2777 = i2775[1]
  var i2776 = []
  for(var i = 0; i < i2777.length; i += 1) {
    i2776.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i2777[i + 0]) );
  }
  i2774.frames = i2776
  return i2774
}

Deserializers["Saeeh.ModelView"] = function (request, data, root) {
  var i2778 = root || request.c( 'Saeeh.ModelView' )
  var i2779 = data
  var i2781 = i2779[0]
  var i2780 = []
  for(var i = 0; i < i2781.length; i += 2) {
  request.r(i2781[i + 0], i2781[i + 1], 2, i2780, '')
  }
  i2778.meshes = i2780
  var i2783 = i2779[1]
  var i2782 = []
  for(var i = 0; i < i2783.length; i += 2) {
  request.r(i2783[i + 0], i2783[i + 1], 2, i2782, '')
  }
  i2778.colliders = i2782
  var i2785 = i2779[2]
  var i2784 = []
  for(var i = 0; i < i2785.length; i += 2) {
  request.r(i2785[i + 0], i2785[i + 1], 2, i2784, '')
  }
  i2778.bodies = i2784
  request.r(i2779[3], i2779[4], 0, i2778, 'animator')
  request.r(i2779[5], i2779[6], 0, i2778, 'weaponHand')
  request.r(i2779[7], i2779[8], 0, i2778, 'leftHand')
  var i2787 = i2779[9]
  var i2786 = []
  for(var i = 0; i < i2787.length; i += 2) {
  request.r(i2787[i + 0], i2787[i + 1], 2, i2786, '')
  }
  i2778.trails = i2786
  request.r(i2779[10], i2779[11], 0, i2778, 'knockdownRecording')
  var i2789 = i2779[12]
  var i2788 = []
  for(var i = 0; i < i2789.length; i += 2) {
  request.r(i2789[i + 0], i2789[i + 1], 2, i2788, '')
  }
  i2778.knockdownBones = i2788
  return i2778
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i2800 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i2801 = data
  request.r(i2801[0], i2801[1], 0, i2800, 'animatorController')
  request.r(i2801[2], i2801[3], 0, i2800, 'avatar')
  i2800.updateMode = i2801[4]
  i2800.hasTransformHierarchy = !!i2801[5]
  i2800.applyRootMotion = !!i2801[6]
  var i2803 = i2801[7]
  var i2802 = []
  for(var i = 0; i < i2803.length; i += 2) {
  request.r(i2803[i + 0], i2803[i + 1], 2, i2802, '')
  }
  i2800.humanBones = i2802
  i2800.enabled = !!i2801[8]
  return i2800
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i2804 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i2805 = data
  request.r(i2805[0], i2805[1], 0, i2804, 'sharedMesh')
  var i2807 = i2805[2]
  var i2806 = []
  for(var i = 0; i < i2807.length; i += 2) {
  request.r(i2807[i + 0], i2807[i + 1], 2, i2806, '')
  }
  i2804.bones = i2806
  i2804.updateWhenOffscreen = !!i2805[3]
  i2804.localBounds = i2805[4]
  request.r(i2805[5], i2805[6], 0, i2804, 'rootBone')
  var i2809 = i2805[7]
  var i2808 = []
  for(var i = 0; i < i2809.length; i += 1) {
    i2808.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i2809[i + 0]) );
  }
  i2804.blendShapesWeights = i2808
  i2804.enabled = !!i2805[8]
  request.r(i2805[9], i2805[10], 0, i2804, 'sharedMaterial')
  var i2811 = i2805[11]
  var i2810 = []
  for(var i = 0; i < i2811.length; i += 2) {
  request.r(i2811[i + 0], i2811[i + 1], 2, i2810, '')
  }
  i2804.sharedMaterials = i2810
  i2804.receiveShadows = !!i2805[12]
  i2804.shadowCastingMode = i2805[13]
  i2804.sortingLayerID = i2805[14]
  i2804.sortingOrder = i2805[15]
  i2804.lightmapIndex = i2805[16]
  i2804.lightmapSceneIndex = i2805[17]
  i2804.lightmapScaleOffset = new pc.Vec4( i2805[18], i2805[19], i2805[20], i2805[21] )
  i2804.lightProbeUsage = i2805[22]
  i2804.reflectionProbeUsage = i2805[23]
  return i2804
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i2814 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i2815 = data
  i2814.weight = i2815[0]
  return i2814
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i2816 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i2817 = data
  request.r(i2817[0], i2817[1], 0, i2816, 'sharedMesh')
  return i2816
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i2818 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i2819 = data
  request.r(i2819[0], i2819[1], 0, i2818, 'additionalVertexStreams')
  i2818.enabled = !!i2819[2]
  request.r(i2819[3], i2819[4], 0, i2818, 'sharedMaterial')
  var i2821 = i2819[5]
  var i2820 = []
  for(var i = 0; i < i2821.length; i += 2) {
  request.r(i2821[i + 0], i2821[i + 1], 2, i2820, '')
  }
  i2818.sharedMaterials = i2820
  i2818.receiveShadows = !!i2819[6]
  i2818.shadowCastingMode = i2819[7]
  i2818.sortingLayerID = i2819[8]
  i2818.sortingOrder = i2819[9]
  i2818.lightmapIndex = i2819[10]
  i2818.lightmapSceneIndex = i2819[11]
  i2818.lightmapScaleOffset = new pc.Vec4( i2819[12], i2819[13], i2819[14], i2819[15] )
  i2818.lightProbeUsage = i2819[16]
  i2818.reflectionProbeUsage = i2819[17]
  return i2818
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.TrailRenderer"] = function (request, data, root) {
  var i2822 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.TrailRenderer' )
  var i2823 = data
  var i2825 = i2823[0]
  var i2824 = []
  for(var i = 0; i < i2825.length; i += 3) {
    i2824.push( new pc.Vec3( i2825[i + 0], i2825[i + 1], i2825[i + 2] ) );
  }
  i2822.positions = i2824
  i2822.positionCount = i2823[1]
  i2822.time = i2823[2]
  i2822.startWidth = i2823[3]
  i2822.endWidth = i2823[4]
  i2822.widthMultiplier = i2823[5]
  i2822.autodestruct = !!i2823[6]
  i2822.emitting = !!i2823[7]
  i2822.numCornerVertices = i2823[8]
  i2822.numCapVertices = i2823[9]
  i2822.minVertexDistance = i2823[10]
  i2822.colorGradient = i2823[11] ? new pc.ColorGradient(i2823[11][0], i2823[11][1], i2823[11][2]) : null
  i2822.startColor = new pc.Color(i2823[12], i2823[13], i2823[14], i2823[15])
  i2822.endColor = new pc.Color(i2823[16], i2823[17], i2823[18], i2823[19])
  i2822.generateLightingData = !!i2823[20]
  i2822.textureMode = i2823[21]
  i2822.alignment = i2823[22]
  i2822.widthCurve = new pc.AnimationCurve( { keys_flow: i2823[23] } )
  i2822.enabled = !!i2823[24]
  request.r(i2823[25], i2823[26], 0, i2822, 'sharedMaterial')
  var i2827 = i2823[27]
  var i2826 = []
  for(var i = 0; i < i2827.length; i += 2) {
  request.r(i2827[i + 0], i2827[i + 1], 2, i2826, '')
  }
  i2822.sharedMaterials = i2826
  i2822.receiveShadows = !!i2823[28]
  i2822.shadowCastingMode = i2823[29]
  i2822.sortingLayerID = i2823[30]
  i2822.sortingOrder = i2823[31]
  i2822.lightmapIndex = i2823[32]
  i2822.lightmapSceneIndex = i2823[33]
  i2822.lightmapScaleOffset = new pc.Vec4( i2823[34], i2823[35], i2823[36], i2823[37] )
  i2822.lightProbeUsage = i2823[38]
  i2822.reflectionProbeUsage = i2823[39]
  return i2822
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i2830 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i2831 = data
  i2830.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i2831[0], i2830.main)
  i2830.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i2831[1], i2830.colorBySpeed)
  i2830.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i2831[2], i2830.colorOverLifetime)
  i2830.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i2831[3], i2830.emission)
  i2830.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i2831[4], i2830.rotationBySpeed)
  i2830.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i2831[5], i2830.rotationOverLifetime)
  i2830.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i2831[6], i2830.shape)
  i2830.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i2831[7], i2830.sizeBySpeed)
  i2830.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i2831[8], i2830.sizeOverLifetime)
  i2830.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i2831[9], i2830.textureSheetAnimation)
  i2830.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i2831[10], i2830.velocityOverLifetime)
  i2830.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i2831[11], i2830.noise)
  i2830.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i2831[12], i2830.inheritVelocity)
  i2830.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i2831[13], i2830.forceOverLifetime)
  i2830.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i2831[14], i2830.limitVelocityOverLifetime)
  i2830.useAutoRandomSeed = !!i2831[15]
  i2830.randomSeed = i2831[16]
  return i2830
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i2832 = root || new pc.ParticleSystemMain()
  var i2833 = data
  i2832.duration = i2833[0]
  i2832.loop = !!i2833[1]
  i2832.prewarm = !!i2833[2]
  i2832.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[3], i2832.startDelay)
  i2832.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[4], i2832.startLifetime)
  i2832.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[5], i2832.startSpeed)
  i2832.startSize3D = !!i2833[6]
  i2832.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[7], i2832.startSizeX)
  i2832.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[8], i2832.startSizeY)
  i2832.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[9], i2832.startSizeZ)
  i2832.startRotation3D = !!i2833[10]
  i2832.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[11], i2832.startRotationX)
  i2832.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[12], i2832.startRotationY)
  i2832.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[13], i2832.startRotationZ)
  i2832.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2833[14], i2832.startColor)
  i2832.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2833[15], i2832.gravityModifier)
  i2832.simulationSpace = i2833[16]
  request.r(i2833[17], i2833[18], 0, i2832, 'customSimulationSpace')
  i2832.simulationSpeed = i2833[19]
  i2832.useUnscaledTime = !!i2833[20]
  i2832.scalingMode = i2833[21]
  i2832.playOnAwake = !!i2833[22]
  i2832.maxParticles = i2833[23]
  i2832.emitterVelocityMode = i2833[24]
  i2832.stopAction = i2833[25]
  return i2832
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i2834 = root || new pc.MinMaxCurve()
  var i2835 = data
  i2834.mode = i2835[0]
  i2834.curveMin = new pc.AnimationCurve( { keys_flow: i2835[1] } )
  i2834.curveMax = new pc.AnimationCurve( { keys_flow: i2835[2] } )
  i2834.curveMultiplier = i2835[3]
  i2834.constantMin = i2835[4]
  i2834.constantMax = i2835[5]
  return i2834
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i2836 = root || new pc.MinMaxGradient()
  var i2837 = data
  i2836.mode = i2837[0]
  i2836.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2837[1], i2836.gradientMin)
  i2836.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2837[2], i2836.gradientMax)
  i2836.colorMin = new pc.Color(i2837[3], i2837[4], i2837[5], i2837[6])
  i2836.colorMax = new pc.Color(i2837[7], i2837[8], i2837[9], i2837[10])
  return i2836
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i2838 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i2839 = data
  i2838.mode = i2839[0]
  var i2841 = i2839[1]
  var i2840 = []
  for(var i = 0; i < i2841.length; i += 1) {
    i2840.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i2841[i + 0]) );
  }
  i2838.colorKeys = i2840
  var i2843 = i2839[2]
  var i2842 = []
  for(var i = 0; i < i2843.length; i += 1) {
    i2842.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i2843[i + 0]) );
  }
  i2838.alphaKeys = i2842
  return i2838
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i2844 = root || new pc.ParticleSystemColorBySpeed()
  var i2845 = data
  i2844.enabled = !!i2845[0]
  i2844.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2845[1], i2844.color)
  i2844.range = new pc.Vec2( i2845[2], i2845[3] )
  return i2844
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i2848 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i2849 = data
  i2848.color = new pc.Color(i2849[0], i2849[1], i2849[2], i2849[3])
  i2848.time = i2849[4]
  return i2848
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i2852 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i2853 = data
  i2852.alpha = i2853[0]
  i2852.time = i2853[1]
  return i2852
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i2854 = root || new pc.ParticleSystemColorOverLifetime()
  var i2855 = data
  i2854.enabled = !!i2855[0]
  i2854.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2855[1], i2854.color)
  return i2854
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i2856 = root || new pc.ParticleSystemEmitter()
  var i2857 = data
  i2856.enabled = !!i2857[0]
  i2856.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2857[1], i2856.rateOverTime)
  i2856.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2857[2], i2856.rateOverDistance)
  var i2859 = i2857[3]
  var i2858 = []
  for(var i = 0; i < i2859.length; i += 1) {
    i2858.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i2859[i + 0]) );
  }
  i2856.bursts = i2858
  return i2856
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i2862 = root || new pc.ParticleSystemBurst()
  var i2863 = data
  i2862.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2863[0], i2862.count)
  i2862.cycleCount = i2863[1]
  i2862.minCount = i2863[2]
  i2862.maxCount = i2863[3]
  i2862.repeatInterval = i2863[4]
  i2862.time = i2863[5]
  return i2862
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i2864 = root || new pc.ParticleSystemRotationBySpeed()
  var i2865 = data
  i2864.enabled = !!i2865[0]
  i2864.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2865[1], i2864.x)
  i2864.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2865[2], i2864.y)
  i2864.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2865[3], i2864.z)
  i2864.separateAxes = !!i2865[4]
  i2864.range = new pc.Vec2( i2865[5], i2865[6] )
  return i2864
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i2866 = root || new pc.ParticleSystemRotationOverLifetime()
  var i2867 = data
  i2866.enabled = !!i2867[0]
  i2866.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2867[1], i2866.x)
  i2866.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2867[2], i2866.y)
  i2866.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2867[3], i2866.z)
  i2866.separateAxes = !!i2867[4]
  return i2866
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i2868 = root || new pc.ParticleSystemShape()
  var i2869 = data
  i2868.enabled = !!i2869[0]
  i2868.shapeType = i2869[1]
  i2868.randomDirectionAmount = i2869[2]
  i2868.sphericalDirectionAmount = i2869[3]
  i2868.randomPositionAmount = i2869[4]
  i2868.alignToDirection = !!i2869[5]
  i2868.radius = i2869[6]
  i2868.radiusMode = i2869[7]
  i2868.radiusSpread = i2869[8]
  i2868.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2869[9], i2868.radiusSpeed)
  i2868.radiusThickness = i2869[10]
  i2868.angle = i2869[11]
  i2868.length = i2869[12]
  i2868.boxThickness = new pc.Vec3( i2869[13], i2869[14], i2869[15] )
  i2868.meshShapeType = i2869[16]
  request.r(i2869[17], i2869[18], 0, i2868, 'mesh')
  request.r(i2869[19], i2869[20], 0, i2868, 'meshRenderer')
  request.r(i2869[21], i2869[22], 0, i2868, 'skinnedMeshRenderer')
  i2868.useMeshMaterialIndex = !!i2869[23]
  i2868.meshMaterialIndex = i2869[24]
  i2868.useMeshColors = !!i2869[25]
  i2868.normalOffset = i2869[26]
  i2868.arc = i2869[27]
  i2868.arcMode = i2869[28]
  i2868.arcSpread = i2869[29]
  i2868.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2869[30], i2868.arcSpeed)
  i2868.donutRadius = i2869[31]
  i2868.position = new pc.Vec3( i2869[32], i2869[33], i2869[34] )
  i2868.rotation = new pc.Vec3( i2869[35], i2869[36], i2869[37] )
  i2868.scale = new pc.Vec3( i2869[38], i2869[39], i2869[40] )
  return i2868
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i2870 = root || new pc.ParticleSystemSizeBySpeed()
  var i2871 = data
  i2870.enabled = !!i2871[0]
  i2870.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2871[1], i2870.x)
  i2870.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2871[2], i2870.y)
  i2870.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2871[3], i2870.z)
  i2870.separateAxes = !!i2871[4]
  i2870.range = new pc.Vec2( i2871[5], i2871[6] )
  return i2870
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i2872 = root || new pc.ParticleSystemSizeOverLifetime()
  var i2873 = data
  i2872.enabled = !!i2873[0]
  i2872.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2873[1], i2872.x)
  i2872.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2873[2], i2872.y)
  i2872.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2873[3], i2872.z)
  i2872.separateAxes = !!i2873[4]
  return i2872
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i2874 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i2875 = data
  i2874.enabled = !!i2875[0]
  i2874.mode = i2875[1]
  i2874.animation = i2875[2]
  i2874.numTilesX = i2875[3]
  i2874.numTilesY = i2875[4]
  i2874.useRandomRow = !!i2875[5]
  i2874.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2875[6], i2874.frameOverTime)
  i2874.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2875[7], i2874.startFrame)
  i2874.cycleCount = i2875[8]
  i2874.rowIndex = i2875[9]
  i2874.flipU = i2875[10]
  i2874.flipV = i2875[11]
  i2874.spriteCount = i2875[12]
  var i2877 = i2875[13]
  var i2876 = []
  for(var i = 0; i < i2877.length; i += 2) {
  request.r(i2877[i + 0], i2877[i + 1], 2, i2876, '')
  }
  i2874.sprites = i2876
  return i2874
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i2880 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i2881 = data
  i2880.enabled = !!i2881[0]
  i2880.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[1], i2880.x)
  i2880.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[2], i2880.y)
  i2880.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[3], i2880.z)
  i2880.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[4], i2880.radial)
  i2880.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[5], i2880.speedModifier)
  i2880.space = i2881[6]
  i2880.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[7], i2880.orbitalX)
  i2880.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[8], i2880.orbitalY)
  i2880.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[9], i2880.orbitalZ)
  i2880.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[10], i2880.orbitalOffsetX)
  i2880.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[11], i2880.orbitalOffsetY)
  i2880.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2881[12], i2880.orbitalOffsetZ)
  return i2880
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i2882 = root || new pc.ParticleSystemNoise()
  var i2883 = data
  i2882.enabled = !!i2883[0]
  i2882.separateAxes = !!i2883[1]
  i2882.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[2], i2882.strengthX)
  i2882.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[3], i2882.strengthY)
  i2882.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[4], i2882.strengthZ)
  i2882.frequency = i2883[5]
  i2882.damping = !!i2883[6]
  i2882.octaveCount = i2883[7]
  i2882.octaveMultiplier = i2883[8]
  i2882.octaveScale = i2883[9]
  i2882.quality = i2883[10]
  i2882.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[11], i2882.scrollSpeed)
  i2882.scrollSpeedMultiplier = i2883[12]
  i2882.remapEnabled = !!i2883[13]
  i2882.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[14], i2882.remapX)
  i2882.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[15], i2882.remapY)
  i2882.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[16], i2882.remapZ)
  i2882.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[17], i2882.positionAmount)
  i2882.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[18], i2882.rotationAmount)
  i2882.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2883[19], i2882.sizeAmount)
  return i2882
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i2884 = root || new pc.ParticleSystemInheritVelocity()
  var i2885 = data
  i2884.enabled = !!i2885[0]
  i2884.mode = i2885[1]
  i2884.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2885[2], i2884.curve)
  return i2884
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i2886 = root || new pc.ParticleSystemForceOverLifetime()
  var i2887 = data
  i2886.enabled = !!i2887[0]
  i2886.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2887[1], i2886.x)
  i2886.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2887[2], i2886.y)
  i2886.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2887[3], i2886.z)
  i2886.space = i2887[4]
  i2886.randomized = !!i2887[5]
  return i2886
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i2888 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i2889 = data
  i2888.enabled = !!i2889[0]
  i2888.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[1], i2888.limit)
  i2888.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[2], i2888.limitX)
  i2888.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[3], i2888.limitY)
  i2888.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[4], i2888.limitZ)
  i2888.dampen = i2889[5]
  i2888.separateAxes = !!i2889[6]
  i2888.space = i2889[7]
  i2888.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2889[8], i2888.drag)
  i2888.multiplyDragByParticleSize = !!i2889[9]
  i2888.multiplyDragByParticleVelocity = !!i2889[10]
  return i2888
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i2890 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i2891 = data
  request.r(i2891[0], i2891[1], 0, i2890, 'mesh')
  i2890.meshCount = i2891[2]
  i2890.activeVertexStreamsCount = i2891[3]
  i2890.alignment = i2891[4]
  i2890.renderMode = i2891[5]
  i2890.sortMode = i2891[6]
  i2890.lengthScale = i2891[7]
  i2890.velocityScale = i2891[8]
  i2890.cameraVelocityScale = i2891[9]
  i2890.normalDirection = i2891[10]
  i2890.sortingFudge = i2891[11]
  i2890.minParticleSize = i2891[12]
  i2890.maxParticleSize = i2891[13]
  i2890.pivot = new pc.Vec3( i2891[14], i2891[15], i2891[16] )
  request.r(i2891[17], i2891[18], 0, i2890, 'trailMaterial')
  i2890.applyActiveColorSpace = !!i2891[19]
  i2890.enabled = !!i2891[20]
  request.r(i2891[21], i2891[22], 0, i2890, 'sharedMaterial')
  var i2893 = i2891[23]
  var i2892 = []
  for(var i = 0; i < i2893.length; i += 2) {
  request.r(i2893[i + 0], i2893[i + 1], 2, i2892, '')
  }
  i2890.sharedMaterials = i2892
  i2890.receiveShadows = !!i2891[24]
  i2890.shadowCastingMode = i2891[25]
  i2890.sortingLayerID = i2891[26]
  i2890.sortingOrder = i2891[27]
  i2890.lightmapIndex = i2891[28]
  i2890.lightmapSceneIndex = i2891[29]
  i2890.lightmapScaleOffset = new pc.Vec4( i2891[30], i2891[31], i2891[32], i2891[33] )
  i2890.lightProbeUsage = i2891[34]
  i2890.reflectionProbeUsage = i2891[35]
  return i2890
}

Deserializers["TrailUVScroll"] = function (request, data, root) {
  var i2894 = root || request.c( 'TrailUVScroll' )
  var i2895 = data
  request.r(i2895[0], i2895[1], 0, i2894, 'targetRenderer')
  i2894.materialId = i2895[2]
  i2894.scrollSpeedX = i2895[3]
  i2894.scrollSpeedY = i2895[4]
  return i2894
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i2896 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i2897 = data
  i2896.center = new pc.Vec3( i2897[0], i2897[1], i2897[2] )
  i2896.size = new pc.Vec3( i2897[3], i2897[4], i2897[5] )
  i2896.enabled = !!i2897[6]
  i2896.isTrigger = !!i2897[7]
  request.r(i2897[8], i2897[9], 0, i2896, 'material')
  return i2896
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SphereCollider"] = function (request, data, root) {
  var i2898 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SphereCollider' )
  var i2899 = data
  i2898.center = new pc.Vec3( i2899[0], i2899[1], i2899[2] )
  i2898.radius = i2899[3]
  i2898.enabled = !!i2899[4]
  i2898.isTrigger = !!i2899[5]
  request.r(i2899[6], i2899[7], 0, i2898, 'material')
  return i2898
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i2900 = root || request.c( 'TMPro.TextMeshPro' )
  var i2901 = data
  i2900._SortingLayer = i2901[0]
  i2900._SortingLayerID = i2901[1]
  i2900._SortingOrder = i2901[2]
  i2900.m_hasFontAssetChanged = !!i2901[3]
  request.r(i2901[4], i2901[5], 0, i2900, 'm_renderer')
  i2900.m_maskType = i2901[6]
  i2900.m_text = i2901[7]
  i2900.m_isRightToLeft = !!i2901[8]
  request.r(i2901[9], i2901[10], 0, i2900, 'm_fontAsset')
  request.r(i2901[11], i2901[12], 0, i2900, 'm_sharedMaterial')
  var i2903 = i2901[13]
  var i2902 = []
  for(var i = 0; i < i2903.length; i += 2) {
  request.r(i2903[i + 0], i2903[i + 1], 2, i2902, '')
  }
  i2900.m_fontSharedMaterials = i2902
  request.r(i2901[14], i2901[15], 0, i2900, 'm_fontMaterial')
  var i2905 = i2901[16]
  var i2904 = []
  for(var i = 0; i < i2905.length; i += 2) {
  request.r(i2905[i + 0], i2905[i + 1], 2, i2904, '')
  }
  i2900.m_fontMaterials = i2904
  i2900.m_fontColor32 = UnityEngine.Color32.ConstructColor(i2901[17], i2901[18], i2901[19], i2901[20])
  i2900.m_fontColor = new pc.Color(i2901[21], i2901[22], i2901[23], i2901[24])
  i2900.m_enableVertexGradient = !!i2901[25]
  i2900.m_colorMode = i2901[26]
  i2900.m_fontColorGradient = request.d('TMPro.VertexGradient', i2901[27], i2900.m_fontColorGradient)
  request.r(i2901[28], i2901[29], 0, i2900, 'm_fontColorGradientPreset')
  request.r(i2901[30], i2901[31], 0, i2900, 'm_spriteAsset')
  i2900.m_tintAllSprites = !!i2901[32]
  request.r(i2901[33], i2901[34], 0, i2900, 'm_StyleSheet')
  i2900.m_TextStyleHashCode = i2901[35]
  i2900.m_overrideHtmlColors = !!i2901[36]
  i2900.m_faceColor = UnityEngine.Color32.ConstructColor(i2901[37], i2901[38], i2901[39], i2901[40])
  i2900.m_fontSize = i2901[41]
  i2900.m_fontSizeBase = i2901[42]
  i2900.m_fontWeight = i2901[43]
  i2900.m_enableAutoSizing = !!i2901[44]
  i2900.m_fontSizeMin = i2901[45]
  i2900.m_fontSizeMax = i2901[46]
  i2900.m_fontStyle = i2901[47]
  i2900.m_HorizontalAlignment = i2901[48]
  i2900.m_VerticalAlignment = i2901[49]
  i2900.m_textAlignment = i2901[50]
  i2900.m_characterSpacing = i2901[51]
  i2900.m_characterHorizontalScale = i2901[52]
  i2900.m_wordSpacing = i2901[53]
  i2900.m_lineSpacing = i2901[54]
  i2900.m_lineSpacingMax = i2901[55]
  i2900.m_paragraphSpacing = i2901[56]
  i2900.m_charWidthMaxAdj = i2901[57]
  i2900.m_TextWrappingMode = i2901[58]
  i2900.m_wordWrappingRatios = i2901[59]
  i2900.m_overflowMode = i2901[60]
  request.r(i2901[61], i2901[62], 0, i2900, 'm_linkedTextComponent')
  request.r(i2901[63], i2901[64], 0, i2900, 'parentLinkedComponent')
  i2900.m_enableKerning = !!i2901[65]
  var i2907 = i2901[66]
  var i2906 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i2907.length; i += 1) {
    i2906.add(i2907[i + 0]);
  }
  i2900.m_ActiveFontFeatures = i2906
  i2900.m_enableExtraPadding = !!i2901[67]
  i2900.checkPaddingRequired = !!i2901[68]
  i2900.m_isRichText = !!i2901[69]
  i2900.m_parseCtrlCharacters = !!i2901[70]
  i2900.m_isOrthographic = !!i2901[71]
  i2900.m_isCullingEnabled = !!i2901[72]
  i2900.m_horizontalMapping = i2901[73]
  i2900.m_verticalMapping = i2901[74]
  i2900.m_uvLineOffset = i2901[75]
  i2900.m_geometrySortingOrder = i2901[76]
  i2900.m_IsTextObjectScaleStatic = !!i2901[77]
  i2900.m_VertexBufferAutoSizeReduction = !!i2901[78]
  i2900.m_useMaxVisibleDescender = !!i2901[79]
  i2900.m_pageToDisplay = i2901[80]
  i2900.m_margin = new pc.Vec4( i2901[81], i2901[82], i2901[83], i2901[84] )
  i2900.m_isUsingLegacyAnimationComponent = !!i2901[85]
  i2900.m_isVolumetricText = !!i2901[86]
  request.r(i2901[87], i2901[88], 0, i2900, 'm_Material')
  i2900.m_EmojiFallbackSupport = !!i2901[89]
  i2900.m_Maskable = !!i2901[90]
  i2900.m_Color = new pc.Color(i2901[91], i2901[92], i2901[93], i2901[94])
  i2900.m_RaycastTarget = !!i2901[95]
  i2900.m_RaycastPadding = new pc.Vec4( i2901[96], i2901[97], i2901[98], i2901[99] )
  return i2900
}

Deserializers["TreadmillSpeedBurstItem"] = function (request, data, root) {
  var i2908 = root || request.c( 'TreadmillSpeedBurstItem' )
  var i2909 = data
  request.r(i2909[0], i2909[1], 0, i2908, 'iconRenderer')
  request.r(i2909[2], i2909[3], 0, i2908, 'valueText')
  return i2908
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i2910 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i2911 = data
  i2910.color = new pc.Color(i2911[0], i2911[1], i2911[2], i2911[3])
  request.r(i2911[4], i2911[5], 0, i2910, 'sprite')
  i2910.flipX = !!i2911[6]
  i2910.flipY = !!i2911[7]
  i2910.drawMode = i2911[8]
  i2910.size = new pc.Vec2( i2911[9], i2911[10] )
  i2910.tileMode = i2911[11]
  i2910.adaptiveModeThreshold = i2911[12]
  i2910.maskInteraction = i2911[13]
  i2910.spriteSortPoint = i2911[14]
  i2910.enabled = !!i2911[15]
  request.r(i2911[16], i2911[17], 0, i2910, 'sharedMaterial')
  var i2913 = i2911[18]
  var i2912 = []
  for(var i = 0; i < i2913.length; i += 2) {
  request.r(i2913[i + 0], i2913[i + 1], 2, i2912, '')
  }
  i2910.sharedMaterials = i2912
  i2910.receiveShadows = !!i2911[19]
  i2910.shadowCastingMode = i2911[20]
  i2910.sortingLayerID = i2911[21]
  i2910.sortingOrder = i2911[22]
  i2910.lightmapIndex = i2911[23]
  i2910.lightmapSceneIndex = i2911[24]
  i2910.lightmapScaleOffset = new pc.Vec4( i2911[25], i2911[26], i2911[27], i2911[28] )
  i2910.lightProbeUsage = i2911[29]
  i2910.reflectionProbeUsage = i2911[30]
  return i2910
}

Deserializers["Saeeh.WorldBillboard"] = function (request, data, root) {
  var i2914 = root || request.c( 'Saeeh.WorldBillboard' )
  var i2915 = data
  request.r(i2915[0], i2915[1], 0, i2914, 'text')
  request.r(i2915[2], i2915[3], 0, i2914, 'star')
  request.r(i2915[4], i2915[5], 0, i2914, 'labelRenderer')
  return i2914
}

Deserializers["EggWorldInfo"] = function (request, data, root) {
  var i2916 = root || request.c( 'EggWorldInfo' )
  var i2917 = data
  request.r(i2917[0], i2917[1], 0, i2916, 'titleText')
  request.r(i2917[2], i2917[3], 0, i2916, 'cooldownText')
  var i2919 = i2917[4]
  var i2918 = []
  for(var i = 0; i < i2919.length; i += 4) {
    i2918.push( new pc.Color(i2919[i + 0], i2919[i + 1], i2919[i + 2], i2919[i + 3]) );
  }
  i2916.rarityColors = i2918
  i2916.saturationBoost = i2917[5]
  i2916.tint = i2917[6]
  i2916.hueShift = i2917[7]
  return i2916
}

Deserializers["PetIncomePopup"] = function (request, data, root) {
  var i2922 = root || request.c( 'PetIncomePopup' )
  var i2923 = data
  request.r(i2923[0], i2923[1], 0, i2922, 'valueText')
  i2922.lifetime = i2923[2]
  i2922.riseDistance = i2923[3]
  i2922.fontSize = i2923[4]
  i2922.textColor = new pc.Color(i2923[5], i2923[6], i2923[7], i2923[8])
  return i2922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i2924 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i2925 = data
  i2924.name = i2925[0]
  i2924.atlasId = i2925[1]
  i2924.mipmapCount = i2925[2]
  i2924.hdr = !!i2925[3]
  i2924.size = i2925[4]
  i2924.anisoLevel = i2925[5]
  i2924.filterMode = i2925[6]
  var i2927 = i2925[7]
  var i2926 = []
  for(var i = 0; i < i2927.length; i += 4) {
    i2926.push( UnityEngine.Rect.MinMaxRect(i2927[i + 0], i2927[i + 1], i2927[i + 2], i2927[i + 3]) );
  }
  i2924.rects = i2926
  i2924.wrapU = i2925[8]
  i2924.wrapV = i2925[9]
  return i2924
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i2930 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i2931 = data
  i2930.name = i2931[0]
  i2930.index = i2931[1]
  i2930.startup = !!i2931[2]
  return i2930
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i2932 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i2933 = data
  i2932.aspect = i2933[0]
  i2932.orthographic = !!i2933[1]
  i2932.orthographicSize = i2933[2]
  i2932.backgroundColor = new pc.Color(i2933[3], i2933[4], i2933[5], i2933[6])
  i2932.nearClipPlane = i2933[7]
  i2932.farClipPlane = i2933[8]
  i2932.fieldOfView = i2933[9]
  i2932.depth = i2933[10]
  i2932.clearFlags = i2933[11]
  i2932.cullingMask = i2933[12]
  i2932.rect = i2933[13]
  request.r(i2933[14], i2933[15], 0, i2932, 'targetTexture')
  i2932.usePhysicalProperties = !!i2933[16]
  i2932.focalLength = i2933[17]
  i2932.sensorSize = new pc.Vec2( i2933[18], i2933[19] )
  i2932.lensShift = new pc.Vec2( i2933[20], i2933[21] )
  i2932.gateFit = i2933[22]
  i2932.commandBufferCount = i2933[23]
  i2932.cameraType = i2933[24]
  i2932.enabled = !!i2933[25]
  return i2932
}

Deserializers["Saeeh.EggCamera"] = function (request, data, root) {
  var i2934 = root || request.c( 'Saeeh.EggCamera' )
  var i2935 = data
  request.r(i2935[0], i2935[1], 0, i2934, 'target')
  i2934.distance = i2935[2]
  i2934.pitch = i2935[3]
  i2934.yaw = i2935[4]
  request.r(i2935[5], i2935[6], 0, i2934, 'hud')
  request.r(i2935[7], i2935[8], 0, i2934, 'sceneCamera')
  request.r(i2935[9], i2935[10], 0, i2934, 'obstacles')
  i2934.safeArea = UnityEngine.Rect.MinMaxRect(i2935[11], i2935[12], i2935[13], i2935[14])
  i2934.mapArea = UnityEngine.Rect.MinMaxRect(i2935[15], i2935[16], i2935[17], i2935[18])
  return i2934
}

Deserializers["CameraObstacleAvoider"] = function (request, data, root) {
  var i2936 = root || request.c( 'CameraObstacleAvoider' )
  var i2937 = data
  i2936.obstacleMask = UnityEngine.LayerMask.FromIntegerValue( i2937[0] )
  i2936.obstacleTag = i2937[1]
  i2936.cameraRadius = i2937[2]
  i2936.obstaclePadding = i2937[3]
  i2936.minimumDistance = i2937[4]
  i2936.returnSharpness = i2937[5]
  return i2936
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i2938 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i2939 = data
  i2938.type = i2939[0]
  i2938.color = new pc.Color(i2939[1], i2939[2], i2939[3], i2939[4])
  i2938.cullingMask = i2939[5]
  i2938.intensity = i2939[6]
  i2938.range = i2939[7]
  i2938.spotAngle = i2939[8]
  i2938.shadows = i2939[9]
  i2938.shadowNormalBias = i2939[10]
  i2938.shadowBias = i2939[11]
  i2938.shadowStrength = i2939[12]
  i2938.shadowResolution = i2939[13]
  i2938.lightmapBakeType = i2939[14]
  i2938.renderMode = i2939[15]
  request.r(i2939[16], i2939[17], 0, i2938, 'cookie')
  i2938.cookieSize = i2939[18]
  i2938.shadowNearPlane = i2939[19]
  i2938.occlusionMaskChannel = i2939[20]
  i2938.isBaked = !!i2939[21]
  i2938.mixedLightingMode = i2939[22]
  i2938.enabled = !!i2939[23]
  return i2938
}

Deserializers["SkyCycle"] = function (request, data, root) {
  var i2940 = root || request.c( 'SkyCycle' )
  var i2941 = data
  i2940.timeOfDay = i2941[0]
  i2940.dayStartHour = i2941[1]
  i2940.dayEndHour = i2941[2]
  i2940.nightHour = i2941[3]
  i2940.duskSeconds = i2941[4]
  request.r(i2941[5], i2941[6], 0, i2940, 'sunLight')
  request.r(i2941[7], i2941[8], 0, i2940, 'skyboxMaterial')
  request.r(i2941[9], i2941[10], 0, i2940, 'petMaterial')
  i2940.sunYaw = i2941[11]
  i2940.orbitTilt = i2941[12]
  i2940.sunIntensity = i2941[13]
  i2940.moonIntensity = i2941[14]
  i2940.moonColor = new pc.Color(i2941[15], i2941[16], i2941[17], i2941[18])
  i2940.sunSizeDegrees = i2941[19]
  i2940.moonSizeDegrees = i2941[20]
  i2940.sunColor = i2941[21] ? new pc.ColorGradient(i2941[21][0], i2941[21][1], i2941[21][2]) : null
  i2940.skyTop = i2941[22] ? new pc.ColorGradient(i2941[22][0], i2941[22][1], i2941[22][2]) : null
  i2940.skyHorizon = i2941[23] ? new pc.ColorGradient(i2941[23][0], i2941[23][1], i2941[23][2]) : null
  i2940.skyBottom = i2941[24] ? new pc.ColorGradient(i2941[24][0], i2941[24][1], i2941[24][2]) : null
  i2940.ambientSky = i2941[25] ? new pc.ColorGradient(i2941[25][0], i2941[25][1], i2941[25][2]) : null
  i2940.ambientEquator = i2941[26] ? new pc.ColorGradient(i2941[26][0], i2941[26][1], i2941[26][2]) : null
  i2940.ambientGround = i2941[27] ? new pc.ColorGradient(i2941[27][0], i2941[27][1], i2941[27][2]) : null
  i2940.fogFollowsHorizon = !!i2941[28]
  i2940.petEmissionDay = i2941[29]
  i2940.petEmissionNight = i2941[30]
  i2940.cloudCover = i2941[31]
  i2940.cloudOpacity = i2941[32]
  i2940.cloudScale = i2941[33]
  i2940.cloudWind = new pc.Vec2( i2941[34], i2941[35] )
  i2940.cloudColor = i2941[36] ? new pc.ColorGradient(i2941[36][0], i2941[36][1], i2941[36][2]) : null
  return i2940
}

Deserializers["Saeeh.GameController"] = function (request, data, root) {
  var i2942 = root || request.c( 'Saeeh.GameController' )
  var i2943 = data
  request.r(i2943[0], i2943[1], 0, i2942, 'catalog')
  request.r(i2943[2], i2943[3], 0, i2942, 'world')
  request.r(i2943[4], i2943[5], 0, i2942, 'player')
  request.r(i2943[6], i2943[7], 0, i2942, 'hud')
  request.r(i2943[8], i2943[9], 0, i2942, 'sky')
  request.r(i2943[10], i2943[11], 0, i2942, 'treadmillBurst')
  request.r(i2943[12], i2943[13], 0, i2942, 'treadmillTrigger')
  request.r(i2943[14], i2943[15], 0, i2942, 'footsteps')
  request.r(i2943[16], i2943[17], 0, i2942, 'jumpSound')
  request.r(i2943[18], i2943[19], 0, i2942, 'attackSound')
  request.r(i2943[20], i2943[21], 0, i2942, 'warningSound')
  i2942.daySeconds = i2943[22]
  i2942.nightSeconds = i2943[23]
  i2942.nightHatchMultiplier = i2943[24]
  request.r(i2943[25], i2943[26], 0, i2942, 'gameplayCamera')
  request.r(i2943[27], i2943[28], 0, i2942, 'nightWallTimer')
  request.r(i2943[29], i2943[30], 0, i2942, 'comeHome')
  request.r(i2943[31], i2943[32], 0, i2942, 'placeEgg')
  request.r(i2943[33], i2943[34], 0, i2942, 'hatchEgg')
  request.r(i2943[35], i2943[36], 0, i2942, 'upgradeSuccess')
  request.r(i2943[37], i2943[38], 0, i2942, 'upgradeFail')
  request.r(i2943[39], i2943[40], 0, i2942, 'crackEgg')
  request.r(i2943[41], i2943[42], 0, i2942, 'dayMusic')
  request.r(i2943[43], i2943[44], 0, i2942, 'nightMusic')
  request.r(i2943[45], i2943[46], 0, i2942, 'runMusic')
  request.r(i2943[47], i2943[48], 0, i2942, 'monsterSleep')
  request.r(i2943[49], i2943[50], 0, i2942, 'countdown')
  request.r(i2943[51], i2943[52], 0, i2942, 'countdownDone')
  request.r(i2943[53], i2943[54], 0, i2942, 'collectCoin')
  return i2942
}

Deserializers["Saeeh.EggWorld"] = function (request, data, root) {
  var i2944 = root || request.c( 'Saeeh.EggWorld' )
  var i2945 = data
  request.r(i2945[0], i2945[1], 0, i2944, 'catalog')
  var i2947 = i2945[2]
  var i2946 = []
  for(var i = 0; i < i2947.length; i += 2) {
  request.r(i2947[i + 0], i2947[i + 1], 2, i2946, '')
  }
  i2944.rivalPens = i2946
  request.r(i2945[3], i2945[4], 0, i2944, 'environmentRoot')
  request.r(i2945[5], i2945[6], 0, i2944, 'dynamicRoot')
  request.r(i2945[7], i2945[8], 0, i2944, 'penRoot')
  i2944.treadmillPosition = new pc.Vec3( i2945[9], i2945[10], i2945[11] )
  i2944.penPosition = new pc.Vec3( i2945[12], i2945[13], i2945[14] )
  i2944.playerSpawn = new pc.Vec3( i2945[15], i2945[16], i2945[17] )
  i2944.safeBoundaryZ = i2945[18]
  var i2949 = i2945[19]
  var i2948 = []
  for(var i = 0; i < i2949.length; i += 1) {
    i2948.push( request.d('Saeeh.EggZoneLayout', i2949[i + 0]) );
  }
  i2944.originalZones = i2948
  request.r(i2945[20], i2945[21], 0, i2944, 'nightWall')
  var i2951 = i2945[22]
  var i2950 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.WorldEgg')))
  for(var i = 0; i < i2951.length; i += 2) {
  request.r(i2951[i + 0], i2951[i + 1], 1, i2950, '')
  }
  i2944.eggs = i2950
  var i2953 = i2945[23]
  var i2952 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggActor')))
  for(var i = 0; i < i2953.length; i += 2) {
  request.r(i2953[i + 0], i2953[i + 1], 1, i2952, '')
  }
  i2944.actors = i2952
  var i2955 = i2945[24]
  var i2954 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggGuardian')))
  for(var i = 0; i < i2955.length; i += 2) {
  request.r(i2955[i + 0], i2955[i + 1], 1, i2954, '')
  }
  i2944.guardians = i2954
  request.r(i2945[25], i2945[26], 0, i2944, 'labelPrefab')
  request.r(i2945[27], i2945[28], 0, i2944, 'eggInfoPrefab')
  request.r(i2945[29], i2945[30], 0, i2944, 'incomePopupPrefab')
  i2944.penSurfaceY = i2945[31]
  request.r(i2945[32], i2945[33], 0, i2944, 'penPetInfo')
  request.r(i2945[34], i2945[35], 0, i2944, 'labelView')
  request.r(i2945[36], i2945[37], 0, i2944, 'penInfoView')
  request.r(i2945[38], i2945[39], 0, i2944, 'mapBindings')
  request.r(i2945[40], i2945[41], 0, i2944, 'tutorialDirection')
  request.r(i2945[42], i2945[43], 0, i2944, 'tutorialMarker')
  var i2957 = i2945[44]
  var i2956 = []
  for(var i = 0; i < i2957.length; i += 2) {
  request.r(i2957[i + 0], i2957[i + 1], 2, i2956, '')
  }
  i2944.rivalActors = i2956
  var i2959 = i2945[45]
  var i2958 = []
  for(var i = 0; i < i2959.length; i += 2) {
  request.r(i2959[i + 0], i2959[i + 1], 2, i2958, '')
  }
  i2944.residentViews = i2958
  var i2961 = i2945[46]
  var i2960 = []
  for(var i = 0; i < i2961.length; i += 2) {
  request.r(i2961[i + 0], i2961[i + 1], 2, i2960, '')
  }
  i2944.residentPets = i2960
  return i2944
}

Deserializers["Saeeh.EggZoneLayout"] = function (request, data, root) {
  var i2964 = root || request.c( 'Saeeh.EggZoneLayout' )
  var i2965 = data
  i2964.center = new pc.Vec3( i2965[0], i2965[1], i2965[2] )
  i2964.guardianHome = new pc.Vec3( i2965[3], i2965[4], i2965[5] )
  var i2967 = i2965[6]
  var i2966 = []
  for(var i = 0; i < i2967.length; i += 3) {
    i2966.push( new pc.Vec3( i2967[i + 0], i2967[i + 1], i2967[i + 2] ) );
  }
  i2964.nests = i2966
  var i2969 = i2965[7]
  var i2968 = []
  for(var i = 0; i < i2969.length; i += 2) {
  request.r(i2969[i + 0], i2969[i + 1], 2, i2968, '')
  }
  i2964.spawnPoints = i2968
  request.r(i2965[8], i2965[9], 0, i2964, 'guardian')
  request.r(i2965[10], i2965[11], 0, i2964, 'volume')
  request.r(i2965[12], i2965[13], 0, i2964, 'sleepEffect')
  request.r(i2965[14], i2965[15], 0, i2964, 'warningEffect')
  request.r(i2965[16], i2965[17], 0, i2964, 'warningBody')
  request.r(i2965[18], i2965[19], 0, i2964, 'recommendedSpeed')
  request.r(i2965[20], i2965[21], 0, i2964, 'recommendedCaption')
  request.r(i2965[22], i2965[23], 0, i2964, 'animator')
  return i2964
}

Deserializers["Saeeh.OriginalMapBindings"] = function (request, data, root) {
  var i2980 = root || request.c( 'Saeeh.OriginalMapBindings' )
  var i2981 = data
  request.r(i2981[0], i2981[1], 0, i2980, 'shops')
  request.r(i2981[2], i2981[3], 0, i2980, 'machine')
  request.r(i2981[4], i2981[5], 0, i2980, 'penUpgrade')
  request.r(i2981[6], i2981[7], 0, i2980, 'treadmillUpgrade')
  var i2983 = i2981[8]
  var i2982 = []
  for(var i = 0; i < i2983.length; i += 2) {
  request.r(i2983[i + 0], i2983[i + 1], 2, i2982, '')
  }
  i2980.shopPoints = i2982
  var i2985 = i2981[9]
  var i2984 = []
  for(var i = 0; i < i2985.length; i += 2) {
  request.r(i2985[i + 0], i2985[i + 1], 2, i2984, '')
  }
  i2980.upgradeButtons = i2984
  var i2987 = i2981[10]
  var i2986 = []
  for(var i = 0; i < i2987.length; i += 2) {
  request.r(i2987[i + 0], i2987[i + 1], 2, i2986, '')
  }
  i2980.worldCanvases = i2986
  request.r(i2981[11], i2981[12], 0, i2980, 'speedBillboard')
  request.r(i2981[13], i2981[14], 0, i2980, 'fenceMesh')
  request.r(i2981[15], i2981[16], 0, i2980, 'fenceRenderer')
  request.r(i2981[17], i2981[18], 0, i2980, 'speedText')
  request.r(i2981[19], i2981[20], 0, i2980, 'treadmillLevel')
  request.r(i2981[21], i2981[22], 0, i2980, 'treadmillPrice')
  request.r(i2981[23], i2981[24], 0, i2980, 'penLevel')
  request.r(i2981[25], i2981[26], 0, i2980, 'penDetail')
  request.r(i2981[27], i2981[28], 0, i2980, 'penPrice')
  request.r(i2981[29], i2981[30], 0, i2980, 'treadmillModel')
  return i2980
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.LineRenderer"] = function (request, data, root) {
  var i2990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.LineRenderer' )
  var i2991 = data
  i2990.textureMode = i2991[0]
  i2990.alignment = i2991[1]
  i2990.widthCurve = new pc.AnimationCurve( { keys_flow: i2991[2] } )
  i2990.colorGradient = i2991[3] ? new pc.ColorGradient(i2991[3][0], i2991[3][1], i2991[3][2]) : null
  var i2993 = i2991[4]
  var i2992 = []
  for(var i = 0; i < i2993.length; i += 3) {
    i2992.push( new pc.Vec3( i2993[i + 0], i2993[i + 1], i2993[i + 2] ) );
  }
  i2990.positions = i2992
  i2990.positionCount = i2991[5]
  i2990.widthMultiplier = i2991[6]
  i2990.startWidth = i2991[7]
  i2990.endWidth = i2991[8]
  i2990.numCornerVertices = i2991[9]
  i2990.numCapVertices = i2991[10]
  i2990.useWorldSpace = !!i2991[11]
  i2990.loop = !!i2991[12]
  i2990.startColor = new pc.Color(i2991[13], i2991[14], i2991[15], i2991[16])
  i2990.endColor = new pc.Color(i2991[17], i2991[18], i2991[19], i2991[20])
  i2990.generateLightingData = !!i2991[21]
  i2990.enabled = !!i2991[22]
  request.r(i2991[23], i2991[24], 0, i2990, 'sharedMaterial')
  var i2995 = i2991[25]
  var i2994 = []
  for(var i = 0; i < i2995.length; i += 2) {
  request.r(i2995[i + 0], i2995[i + 1], 2, i2994, '')
  }
  i2990.sharedMaterials = i2994
  i2990.receiveShadows = !!i2991[26]
  i2990.shadowCastingMode = i2991[27]
  i2990.sortingLayerID = i2991[28]
  i2990.sortingOrder = i2991[29]
  i2990.lightmapIndex = i2991[30]
  i2990.lightmapSceneIndex = i2991[31]
  i2990.lightmapScaleOffset = new pc.Vec4( i2991[32], i2991[33], i2991[34], i2991[35] )
  i2990.lightProbeUsage = i2991[36]
  i2990.reflectionProbeUsage = i2991[37]
  return i2990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Rigidbody"] = function (request, data, root) {
  var i2996 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Rigidbody' )
  var i2997 = data
  i2996.mass = i2997[0]
  i2996.drag = i2997[1]
  i2996.angularDrag = i2997[2]
  i2996.useGravity = !!i2997[3]
  i2996.isKinematic = !!i2997[4]
  i2996.constraints = i2997[5]
  i2996.maxAngularVelocity = i2997[6]
  i2996.collisionDetectionMode = i2997[7]
  i2996.interpolation = i2997[8]
  return i2996
}

Deserializers["Saeeh.EndWallRing"] = function (request, data, root) {
  var i2998 = root || request.c( 'Saeeh.EndWallRing' )
  var i2999 = data
  request.r(i2999[0], i2999[1], 0, i2998, 'player')
  request.r(i2999[2], i2999[3], 0, i2998, 'hud')
  return i2998
}

Deserializers["TreadmillSpeedBurstEffect"] = function (request, data, root) {
  var i3000 = root || request.c( 'TreadmillSpeedBurstEffect' )
  var i3001 = data
  request.r(i3001[0], i3001[1], 0, i3000, 'iconMaterial')
  request.r(i3001[2], i3001[3], 0, i3000, 'burstItemPrefab')
  i3000.poolCapacity = i3001[4]
  i3000.playerOffset = new pc.Vec3( i3001[5], i3001[6], i3001[7] )
  i3000.coneAngle = i3001[8]
  i3000.minimumSpreadDistance = i3001[9]
  i3000.maximumSpreadDistance = i3001[10]
  i3000.spreadDuration = i3001[11]
  i3000.holdDuration = i3001[12]
  i3000.attractDuration = i3001[13]
  i3000.attractFadeStart = i3001[14]
  i3000.attractEndScale = i3001[15]
  request.r(i3001[16], i3001[17], 0, i3000, 'viewCamera')
  return i3000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterController"] = function (request, data, root) {
  var i3002 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterController' )
  var i3003 = data
  i3002.enabled = !!i3003[0]
  i3002.center = new pc.Vec3( i3003[1], i3003[2], i3003[3] )
  i3002.radius = i3003[4]
  i3002.height = i3003[5]
  i3002.minMoveDistance = i3003[6]
  i3002.skinWidth = i3003[7]
  i3002.enableOverlapRecovery = !!i3003[8]
  return i3002
}

Deserializers["Saeeh.EggActor"] = function (request, data, root) {
  var i3004 = root || request.c( 'Saeeh.EggActor' )
  var i3005 = data
  i3004.isBot = !!i3005[0]
  i3004.botIndex = i3005[1]
  request.r(i3005[2], i3005[3], 0, i3004, 'motor')
  request.r(i3005[4], i3005[5], 0, i3004, 'footstepDust')
  request.r(i3005[6], i3005[7], 0, i3004, 'landingDust')
  return i3004
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i3006 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i3007 = data
  request.r(i3007[0], i3007[1], 0, i3006, 'm_FirstSelected')
  i3006.m_sendNavigationEvents = !!i3007[2]
  i3006.m_DragThreshold = i3007[3]
  return i3006
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i3008 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i3009 = data
  i3008.m_HorizontalAxis = i3009[0]
  i3008.m_VerticalAxis = i3009[1]
  i3008.m_SubmitButton = i3009[2]
  i3008.m_CancelButton = i3009[3]
  i3008.m_InputActionsPerSecond = i3009[4]
  i3008.m_RepeatDelay = i3009[5]
  i3008.m_ForceModuleActive = !!i3009[6]
  i3008.m_SendPointerHoverToParent = !!i3009[7]
  return i3008
}

Deserializers["LunaController"] = function (request, data, root) {
  var i3010 = root || request.c( 'LunaController' )
  var i3011 = data
  request.r(i3011[0], i3011[1], 0, i3010, 'AppLogo')
  i3010.AppName = i3011[2]
  i3010.LimitTimePlay = !!i3011[3]
  i3010.TimePlay = i3011[4]
  i3010.CTAOnTutorialCompletion = !!i3011[5]
  i3010.CTAOnStealTap = !!i3011[6]
  i3010.CTAOnIncubateTap = !!i3011[7]
  i3010.CTAOnHatchTap = !!i3011[8]
  i3010.CTAOnEggHatch = !!i3011[9]
  i3010.CTAOnTutorialTreadmillRun = !!i3011[10]
  i3010.CTAOnMovement = !!i3011[11]
  i3010.MovementSeconds = i3011[12]
  var i3013 = i3011[13]
  var i3012 = []
  for(var i = 0; i < i3013.length; i += 2) {
  request.r(i3013[i + 0], i3013[i + 1], 2, i3012, '')
  }
  i3010.CTA = i3012
  request.r(i3011[14], i3011[15], 0, i3010, 'interactionButton')
  request.r(i3011[16], i3011[17], 0, i3010, 'endCard')
  return i3010
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i3014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i3015 = data
  i3014.ambientIntensity = i3015[0]
  i3014.reflectionIntensity = i3015[1]
  i3014.ambientMode = i3015[2]
  i3014.ambientLight = new pc.Color(i3015[3], i3015[4], i3015[5], i3015[6])
  i3014.ambientSkyColor = new pc.Color(i3015[7], i3015[8], i3015[9], i3015[10])
  i3014.ambientGroundColor = new pc.Color(i3015[11], i3015[12], i3015[13], i3015[14])
  i3014.ambientEquatorColor = new pc.Color(i3015[15], i3015[16], i3015[17], i3015[18])
  i3014.fogColor = new pc.Color(i3015[19], i3015[20], i3015[21], i3015[22])
  i3014.fogEndDistance = i3015[23]
  i3014.fogStartDistance = i3015[24]
  i3014.fogDensity = i3015[25]
  i3014.fog = !!i3015[26]
  request.r(i3015[27], i3015[28], 0, i3014, 'skybox')
  i3014.fogMode = i3015[29]
  var i3017 = i3015[30]
  var i3016 = []
  for(var i = 0; i < i3017.length; i += 1) {
    i3016.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i3017[i + 0]) );
  }
  i3014.lightmaps = i3016
  i3014.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i3015[31], i3014.lightProbes)
  i3014.lightmapsMode = i3015[32]
  i3014.mixedBakeMode = i3015[33]
  i3014.environmentLightingMode = i3015[34]
  i3014.ambientProbe = new pc.SphericalHarmonicsL2(i3015[35])
  request.r(i3015[36], i3015[37], 0, i3014, 'customReflection')
  request.r(i3015[38], i3015[39], 0, i3014, 'defaultReflection')
  i3014.defaultReflectionMode = i3015[40]
  i3014.defaultReflectionResolution = i3015[41]
  i3014.sunLightObjectId = i3015[42]
  i3014.pixelLightCount = i3015[43]
  i3014.defaultReflectionHDR = !!i3015[44]
  i3014.hasLightDataAsset = !!i3015[45]
  i3014.hasManualGenerate = !!i3015[46]
  return i3014
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i3020 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i3021 = data
  request.r(i3021[0], i3021[1], 0, i3020, 'lightmapColor')
  request.r(i3021[2], i3021[3], 0, i3020, 'lightmapDirection')
  request.r(i3021[4], i3021[5], 0, i3020, 'shadowMask')
  return i3020
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i3022 = root || new UnityEngine.LightProbes()
  var i3023 = data
  return i3022
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i3028 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i3029 = data
  var i3031 = i3029[0]
  var i3030 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i3031.length; i += 1) {
    i3030.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i3031[i + 0]));
  }
  i3028.ShaderCompilationErrors = i3030
  i3028.name = i3029[1]
  i3028.guid = i3029[2]
  var i3033 = i3029[3]
  var i3032 = []
  for(var i = 0; i < i3033.length; i += 1) {
    i3032.push( i3033[i + 0] );
  }
  i3028.shaderDefinedKeywords = i3032
  var i3035 = i3029[4]
  var i3034 = []
  for(var i = 0; i < i3035.length; i += 1) {
    i3034.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i3035[i + 0]) );
  }
  i3028.passes = i3034
  var i3037 = i3029[5]
  var i3036 = []
  for(var i = 0; i < i3037.length; i += 1) {
    i3036.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i3037[i + 0]) );
  }
  i3028.usePasses = i3036
  var i3039 = i3029[6]
  var i3038 = []
  for(var i = 0; i < i3039.length; i += 1) {
    i3038.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i3039[i + 0]) );
  }
  i3028.defaultParameterValues = i3038
  request.r(i3029[7], i3029[8], 0, i3028, 'unityFallbackShader')
  i3028.readDepth = !!i3029[9]
  i3028.hasDepthOnlyPass = !!i3029[10]
  i3028.isCreatedByShaderGraph = !!i3029[11]
  i3028.disableBatching = !!i3029[12]
  i3028.compiled = !!i3029[13]
  return i3028
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i3042 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i3043 = data
  i3042.shaderName = i3043[0]
  i3042.errorMessage = i3043[1]
  return i3042
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i3048 = root || new pc.UnityShaderPass()
  var i3049 = data
  i3048.id = i3049[0]
  i3048.subShaderIndex = i3049[1]
  i3048.name = i3049[2]
  i3048.passType = i3049[3]
  i3048.grabPassTextureName = i3049[4]
  i3048.usePass = !!i3049[5]
  i3048.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[6], i3048.zTest)
  i3048.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[7], i3048.zWrite)
  i3048.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[8], i3048.culling)
  i3048.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i3049[9], i3048.blending)
  i3048.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i3049[10], i3048.alphaBlending)
  i3048.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[11], i3048.colorWriteMask)
  i3048.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[12], i3048.offsetUnits)
  i3048.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[13], i3048.offsetFactor)
  i3048.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[14], i3048.stencilRef)
  i3048.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[15], i3048.stencilReadMask)
  i3048.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3049[16], i3048.stencilWriteMask)
  i3048.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3049[17], i3048.stencilOp)
  i3048.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3049[18], i3048.stencilOpFront)
  i3048.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3049[19], i3048.stencilOpBack)
  var i3051 = i3049[20]
  var i3050 = []
  for(var i = 0; i < i3051.length; i += 1) {
    i3050.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i3051[i + 0]) );
  }
  i3048.tags = i3050
  var i3053 = i3049[21]
  var i3052 = []
  for(var i = 0; i < i3053.length; i += 1) {
    i3052.push( i3053[i + 0] );
  }
  i3048.passDefinedKeywords = i3052
  var i3055 = i3049[22]
  var i3054 = []
  for(var i = 0; i < i3055.length; i += 1) {
    i3054.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i3055[i + 0]) );
  }
  i3048.passDefinedKeywordGroups = i3054
  var i3057 = i3049[23]
  var i3056 = []
  for(var i = 0; i < i3057.length; i += 1) {
    i3056.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i3057[i + 0]) );
  }
  i3048.variants = i3056
  var i3059 = i3049[24]
  var i3058 = []
  for(var i = 0; i < i3059.length; i += 1) {
    i3058.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i3059[i + 0]) );
  }
  i3048.excludedVariants = i3058
  i3048.hasDepthReader = !!i3049[25]
  return i3048
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i3060 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i3061 = data
  i3060.val = i3061[0]
  i3060.name = i3061[1]
  return i3060
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i3062 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i3063 = data
  i3062.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3063[0], i3062.src)
  i3062.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3063[1], i3062.dst)
  i3062.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3063[2], i3062.op)
  return i3062
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i3064 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i3065 = data
  i3064.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3065[0], i3064.pass)
  i3064.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3065[1], i3064.fail)
  i3064.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3065[2], i3064.zFail)
  i3064.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3065[3], i3064.comp)
  return i3064
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i3068 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i3069 = data
  i3068.name = i3069[0]
  i3068.value = i3069[1]
  return i3068
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i3072 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i3073 = data
  var i3075 = i3073[0]
  var i3074 = []
  for(var i = 0; i < i3075.length; i += 1) {
    i3074.push( i3075[i + 0] );
  }
  i3072.keywords = i3074
  i3072.hasDiscard = !!i3073[1]
  return i3072
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i3078 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i3079 = data
  i3078.passId = i3079[0]
  i3078.subShaderIndex = i3079[1]
  var i3081 = i3079[2]
  var i3080 = []
  for(var i = 0; i < i3081.length; i += 1) {
    i3080.push( i3081[i + 0] );
  }
  i3078.keywords = i3080
  i3078.vertexProgram = i3079[3]
  i3078.fragmentProgram = i3079[4]
  i3078.exportedForWebGl2 = !!i3079[5]
  i3078.readDepth = !!i3079[6]
  return i3078
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i3084 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i3085 = data
  request.r(i3085[0], i3085[1], 0, i3084, 'shader')
  i3084.pass = i3085[2]
  return i3084
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i3088 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i3089 = data
  i3088.name = i3089[0]
  i3088.type = i3089[1]
  i3088.value = new pc.Vec4( i3089[2], i3089[3], i3089[4], i3089[5] )
  i3088.textureValue = i3089[6]
  i3088.shaderPropertyFlag = i3089[7]
  return i3088
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i3090 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i3091 = data
  i3090.name = i3091[0]
  request.r(i3091[1], i3091[2], 0, i3090, 'texture')
  i3090.aabb = i3091[3]
  i3090.vertices = i3091[4]
  i3090.triangles = i3091[5]
  i3090.textureRect = UnityEngine.Rect.MinMaxRect(i3091[6], i3091[7], i3091[8], i3091[9])
  i3090.packedRect = UnityEngine.Rect.MinMaxRect(i3091[10], i3091[11], i3091[12], i3091[13])
  i3090.border = new pc.Vec4( i3091[14], i3091[15], i3091[16], i3091[17] )
  i3090.transparency = i3091[18]
  i3090.bounds = i3091[19]
  i3090.pixelsPerUnit = i3091[20]
  i3090.textureWidth = i3091[21]
  i3090.textureHeight = i3091[22]
  i3090.nativeSize = new pc.Vec2( i3091[23], i3091[24] )
  i3090.pivot = new pc.Vec2( i3091[25], i3091[26] )
  i3090.textureRectOffset = new pc.Vec2( i3091[27], i3091[28] )
  return i3090
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i3092 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i3093 = data
  i3092.name = i3093[0]
  return i3092
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i3094 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i3095 = data
  i3094.name = i3095[0]
  i3094.wrapMode = i3095[1]
  i3094.isLooping = !!i3095[2]
  i3094.length = i3095[3]
  var i3097 = i3095[4]
  var i3096 = []
  for(var i = 0; i < i3097.length; i += 1) {
    i3096.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i3097[i + 0]) );
  }
  i3094.curves = i3096
  var i3099 = i3095[5]
  var i3098 = []
  for(var i = 0; i < i3099.length; i += 1) {
    i3098.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i3099[i + 0]) );
  }
  i3094.events = i3098
  i3094.halfPrecision = !!i3095[6]
  i3094._frameRate = i3095[7]
  i3094.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i3095[8], i3094.localBounds)
  i3094.hasMuscleCurves = !!i3095[9]
  var i3101 = i3095[10]
  var i3100 = []
  for(var i = 0; i < i3101.length; i += 1) {
    i3100.push( i3101[i + 0] );
  }
  i3094.clipMuscleConstant = i3100
  i3094.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i3095[11], i3094.clipBindingConstant)
  return i3094
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i3104 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i3105 = data
  i3104.path = i3105[0]
  i3104.hash = i3105[1]
  i3104.componentType = i3105[2]
  i3104.property = i3105[3]
  i3104.keys = i3105[4]
  var i3107 = i3105[5]
  var i3106 = []
  for(var i = 0; i < i3107.length; i += 1) {
    i3106.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i3107[i + 0]) );
  }
  i3104.objectReferenceKeys = i3106
  return i3104
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i3110 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i3111 = data
  i3110.time = i3111[0]
  request.r(i3111[1], i3111[2], 0, i3110, 'value')
  return i3110
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i3114 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i3115 = data
  i3114.functionName = i3115[0]
  i3114.floatParameter = i3115[1]
  i3114.intParameter = i3115[2]
  i3114.stringParameter = i3115[3]
  request.r(i3115[4], i3115[5], 0, i3114, 'objectReferenceParameter')
  i3114.time = i3115[6]
  return i3114
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i3116 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i3117 = data
  i3116.center = new pc.Vec3( i3117[0], i3117[1], i3117[2] )
  i3116.extends = new pc.Vec3( i3117[3], i3117[4], i3117[5] )
  return i3116
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i3120 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i3121 = data
  var i3123 = i3121[0]
  var i3122 = []
  for(var i = 0; i < i3123.length; i += 1) {
    i3122.push( i3123[i + 0] );
  }
  i3120.genericBindings = i3122
  var i3125 = i3121[1]
  var i3124 = []
  for(var i = 0; i < i3125.length; i += 1) {
    i3124.push( i3125[i + 0] );
  }
  i3120.pptrCurveMapping = i3124
  return i3120
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i3126 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i3127 = data
  i3126.name = i3127[0]
  var i3129 = i3127[1]
  var i3128 = []
  for(var i = 0; i < i3129.length; i += 1) {
    i3128.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i3129[i + 0]) );
  }
  i3126.layers = i3128
  var i3131 = i3127[2]
  var i3130 = []
  for(var i = 0; i < i3131.length; i += 1) {
    i3130.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i3131[i + 0]) );
  }
  i3126.parameters = i3130
  i3126.animationClips = i3127[3]
  i3126.avatarUnsupported = i3127[4]
  return i3126
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i3134 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i3135 = data
  i3134.name = i3135[0]
  i3134.defaultWeight = i3135[1]
  i3134.blendingMode = i3135[2]
  i3134.avatarMask = i3135[3]
  i3134.syncedLayerIndex = i3135[4]
  i3134.syncedLayerAffectsTiming = !!i3135[5]
  i3134.syncedLayers = i3135[6]
  i3134.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i3135[7], i3134.stateMachine)
  return i3134
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i3136 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i3137 = data
  i3136.id = i3137[0]
  i3136.name = i3137[1]
  i3136.path = i3137[2]
  var i3139 = i3137[3]
  var i3138 = []
  for(var i = 0; i < i3139.length; i += 1) {
    i3138.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i3139[i + 0]) );
  }
  i3136.states = i3138
  var i3141 = i3137[4]
  var i3140 = []
  for(var i = 0; i < i3141.length; i += 1) {
    i3140.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i3141[i + 0]) );
  }
  i3136.machines = i3140
  var i3143 = i3137[5]
  var i3142 = []
  for(var i = 0; i < i3143.length; i += 1) {
    i3142.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i3143[i + 0]) );
  }
  i3136.entryStateTransitions = i3142
  var i3145 = i3137[6]
  var i3144 = []
  for(var i = 0; i < i3145.length; i += 1) {
    i3144.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i3145[i + 0]) );
  }
  i3136.exitStateTransitions = i3144
  var i3147 = i3137[7]
  var i3146 = []
  for(var i = 0; i < i3147.length; i += 1) {
    i3146.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i3147[i + 0]) );
  }
  i3136.anyStateTransitions = i3146
  i3136.defaultStateId = i3137[8]
  return i3136
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i3150 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i3151 = data
  i3150.id = i3151[0]
  i3150.name = i3151[1]
  i3150.cycleOffset = i3151[2]
  i3150.cycleOffsetParameter = i3151[3]
  i3150.cycleOffsetParameterActive = !!i3151[4]
  i3150.mirror = !!i3151[5]
  i3150.mirrorParameter = i3151[6]
  i3150.mirrorParameterActive = !!i3151[7]
  i3150.motionId = i3151[8]
  i3150.nameHash = i3151[9]
  i3150.fullPathHash = i3151[10]
  i3150.speed = i3151[11]
  i3150.speedParameter = i3151[12]
  i3150.speedParameterActive = !!i3151[13]
  i3150.tag = i3151[14]
  i3150.tagHash = i3151[15]
  i3150.writeDefaultValues = !!i3151[16]
  var i3153 = i3151[17]
  var i3152 = []
  for(var i = 0; i < i3153.length; i += 2) {
  request.r(i3153[i + 0], i3153[i + 1], 2, i3152, '')
  }
  i3150.behaviours = i3152
  var i3155 = i3151[18]
  var i3154 = []
  for(var i = 0; i < i3155.length; i += 1) {
    i3154.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i3155[i + 0]) );
  }
  i3150.transitions = i3154
  return i3150
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i3160 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i3161 = data
  i3160.fullPath = i3161[0]
  i3160.canTransitionToSelf = !!i3161[1]
  i3160.duration = i3161[2]
  i3160.exitTime = i3161[3]
  i3160.hasExitTime = !!i3161[4]
  i3160.hasFixedDuration = !!i3161[5]
  i3160.interruptionSource = i3161[6]
  i3160.offset = i3161[7]
  i3160.orderedInterruption = !!i3161[8]
  i3160.destinationStateId = i3161[9]
  i3160.isExit = !!i3161[10]
  i3160.mute = !!i3161[11]
  i3160.solo = !!i3161[12]
  var i3163 = i3161[13]
  var i3162 = []
  for(var i = 0; i < i3163.length; i += 1) {
    i3162.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i3163[i + 0]) );
  }
  i3160.conditions = i3162
  return i3160
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i3166 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i3167 = data
  i3166.mode = i3167[0]
  i3166.parameter = i3167[1]
  i3166.threshold = i3167[2]
  return i3166
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i3172 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i3173 = data
  i3172.destinationStateId = i3173[0]
  i3172.isExit = !!i3173[1]
  i3172.mute = !!i3173[2]
  i3172.solo = !!i3173[3]
  var i3175 = i3173[4]
  var i3174 = []
  for(var i = 0; i < i3175.length; i += 1) {
    i3174.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i3175[i + 0]) );
  }
  i3172.conditions = i3174
  return i3172
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i3178 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i3179 = data
  i3178.defaultBool = !!i3179[0]
  i3178.defaultFloat = i3179[1]
  i3178.defaultInt = i3179[2]
  i3178.name = i3179[3]
  i3178.nameHash = i3179[4]
  i3178.type = i3179[5]
  return i3178
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i3180 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i3181 = data
  i3180.name = i3181[0]
  i3180.bytes64 = i3181[1]
  i3180.data = i3181[2]
  return i3180
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i3182 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i3183 = data
  i3182.normalStyle = i3183[0]
  i3182.normalSpacingOffset = i3183[1]
  i3182.boldStyle = i3183[2]
  i3182.boldSpacing = i3183[3]
  i3182.italicStyle = i3183[4]
  i3182.tabSize = i3183[5]
  request.r(i3183[6], i3183[7], 0, i3182, 'atlas')
  i3182.m_SourceFontFileGUID = i3183[8]
  i3182.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i3183[9], i3182.m_CreationSettings)
  request.r(i3183[10], i3183[11], 0, i3182, 'm_SourceFontFile')
  i3182.m_SourceFontFilePath = i3183[12]
  i3182.m_AtlasPopulationMode = i3183[13]
  i3182.InternalDynamicOS = !!i3183[14]
  var i3185 = i3183[15]
  var i3184 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i3185.length; i += 1) {
    i3184.add(request.d('UnityEngine.TextCore.Glyph', i3185[i + 0]));
  }
  i3182.m_GlyphTable = i3184
  var i3187 = i3183[16]
  var i3186 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i3187.length; i += 1) {
    i3186.add(request.d('TMPro.TMP_Character', i3187[i + 0]));
  }
  i3182.m_CharacterTable = i3186
  var i3189 = i3183[17]
  var i3188 = []
  for(var i = 0; i < i3189.length; i += 2) {
  request.r(i3189[i + 0], i3189[i + 1], 2, i3188, '')
  }
  i3182.m_AtlasTextures = i3188
  i3182.m_AtlasTextureIndex = i3183[18]
  i3182.m_IsMultiAtlasTexturesEnabled = !!i3183[19]
  i3182.m_GetFontFeatures = !!i3183[20]
  i3182.m_ClearDynamicDataOnBuild = !!i3183[21]
  i3182.m_AtlasWidth = i3183[22]
  i3182.m_AtlasHeight = i3183[23]
  i3182.m_AtlasPadding = i3183[24]
  i3182.m_AtlasRenderMode = i3183[25]
  var i3191 = i3183[26]
  var i3190 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i3191.length; i += 1) {
    i3190.add(request.d('UnityEngine.TextCore.GlyphRect', i3191[i + 0]));
  }
  i3182.m_UsedGlyphRects = i3190
  var i3193 = i3183[27]
  var i3192 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i3193.length; i += 1) {
    i3192.add(request.d('UnityEngine.TextCore.GlyphRect', i3193[i + 0]));
  }
  i3182.m_FreeGlyphRects = i3192
  i3182.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i3183[28], i3182.m_FontFeatureTable)
  i3182.m_ShouldReimportFontFeatures = !!i3183[29]
  var i3195 = i3183[30]
  var i3194 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3195.length; i += 2) {
  request.r(i3195[i + 0], i3195[i + 1], 1, i3194, '')
  }
  i3182.m_FallbackFontAssetTable = i3194
  var i3197 = i3183[31]
  var i3196 = []
  for(var i = 0; i < i3197.length; i += 1) {
    i3196.push( request.d('TMPro.TMP_FontWeightPair', i3197[i + 0]) );
  }
  i3182.m_FontWeightTable = i3196
  var i3199 = i3183[32]
  var i3198 = []
  for(var i = 0; i < i3199.length; i += 1) {
    i3198.push( request.d('TMPro.TMP_FontWeightPair', i3199[i + 0]) );
  }
  i3182.fontWeights = i3198
  i3182.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i3183[33], i3182.m_fontInfo)
  var i3201 = i3183[34]
  var i3200 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i3201.length; i += 1) {
    i3200.add(request.d('TMPro.TMP_Glyph', i3201[i + 0]));
  }
  i3182.m_glyphInfoList = i3200
  i3182.m_KerningTable = request.d('TMPro.KerningTable', i3183[35], i3182.m_KerningTable)
  var i3203 = i3183[36]
  var i3202 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3203.length; i += 2) {
  request.r(i3203[i + 0], i3203[i + 1], 1, i3202, '')
  }
  i3182.fallbackFontAssets = i3202
  i3182.m_Version = i3183[37]
  i3182.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i3183[38], i3182.m_FaceInfo)
  request.r(i3183[39], i3183[40], 0, i3182, 'm_Material')
  return i3182
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i3204 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i3205 = data
  i3204.sourceFontFileName = i3205[0]
  i3204.sourceFontFileGUID = i3205[1]
  i3204.faceIndex = i3205[2]
  i3204.pointSizeSamplingMode = i3205[3]
  i3204.pointSize = i3205[4]
  i3204.padding = i3205[5]
  i3204.paddingMode = i3205[6]
  i3204.packingMode = i3205[7]
  i3204.atlasWidth = i3205[8]
  i3204.atlasHeight = i3205[9]
  i3204.characterSetSelectionMode = i3205[10]
  i3204.characterSequence = i3205[11]
  i3204.referencedFontAssetGUID = i3205[12]
  i3204.referencedTextAssetGUID = i3205[13]
  i3204.fontStyle = i3205[14]
  i3204.fontStyleModifier = i3205[15]
  i3204.renderMode = i3205[16]
  i3204.includeFontFeatures = !!i3205[17]
  return i3204
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i3208 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i3209 = data
  i3208.m_Index = i3209[0]
  i3208.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i3209[1], i3208.m_Metrics)
  i3208.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i3209[2], i3208.m_GlyphRect)
  i3208.m_Scale = i3209[3]
  i3208.m_AtlasIndex = i3209[4]
  i3208.m_ClassDefinitionType = i3209[5]
  return i3208
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i3210 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i3211 = data
  i3210.m_Width = i3211[0]
  i3210.m_Height = i3211[1]
  i3210.m_HorizontalBearingX = i3211[2]
  i3210.m_HorizontalBearingY = i3211[3]
  i3210.m_HorizontalAdvance = i3211[4]
  return i3210
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i3212 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i3213 = data
  i3212.m_X = i3213[0]
  i3212.m_Y = i3213[1]
  i3212.m_Width = i3213[2]
  i3212.m_Height = i3213[3]
  return i3212
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i3216 = root || request.c( 'TMPro.TMP_Character' )
  var i3217 = data
  i3216.m_ElementType = i3217[0]
  i3216.m_Unicode = i3217[1]
  i3216.m_GlyphIndex = i3217[2]
  i3216.m_Scale = i3217[3]
  return i3216
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i3222 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i3223 = data
  var i3225 = i3223[0]
  var i3224 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MultipleSubstitutionRecord')))
  for(var i = 0; i < i3225.length; i += 1) {
    i3224.add(request.d('TMPro.MultipleSubstitutionRecord', i3225[i + 0]));
  }
  i3222.m_MultipleSubstitutionRecords = i3224
  var i3227 = i3223[1]
  var i3226 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.LigatureSubstitutionRecord')))
  for(var i = 0; i < i3227.length; i += 1) {
    i3226.add(request.d('TMPro.LigatureSubstitutionRecord', i3227[i + 0]));
  }
  i3222.m_LigatureSubstitutionRecords = i3226
  var i3229 = i3223[2]
  var i3228 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i3229.length; i += 1) {
    i3228.add(request.d('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord', i3229[i + 0]));
  }
  i3222.m_GlyphPairAdjustmentRecords = i3228
  var i3231 = i3223[3]
  var i3230 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToBaseAdjustmentRecord')))
  for(var i = 0; i < i3231.length; i += 1) {
    i3230.add(request.d('TMPro.MarkToBaseAdjustmentRecord', i3231[i + 0]));
  }
  i3222.m_MarkToBaseAdjustmentRecords = i3230
  var i3233 = i3223[4]
  var i3232 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToMarkAdjustmentRecord')))
  for(var i = 0; i < i3233.length; i += 1) {
    i3232.add(request.d('TMPro.MarkToMarkAdjustmentRecord', i3233[i + 0]));
  }
  i3222.m_MarkToMarkAdjustmentRecords = i3232
  return i3222
}

Deserializers["TMPro.MultipleSubstitutionRecord"] = function (request, data, root) {
  var i3236 = root || request.c( 'TMPro.MultipleSubstitutionRecord' )
  var i3237 = data
  i3236.m_TargetGlyphID = i3237[0]
  i3236.m_SubstituteGlyphIDs = i3237[1]
  return i3236
}

Deserializers["TMPro.LigatureSubstitutionRecord"] = function (request, data, root) {
  var i3240 = root || request.c( 'TMPro.LigatureSubstitutionRecord' )
  var i3241 = data
  i3240.m_ComponentGlyphIDs = i3241[0]
  i3240.m_LigatureGlyphID = i3241[1]
  return i3240
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i3244 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord' )
  var i3245 = data
  i3244.m_FirstAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i3245[0], i3244.m_FirstAdjustmentRecord)
  i3244.m_SecondAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i3245[1], i3244.m_SecondAdjustmentRecord)
  i3244.m_FeatureLookupFlags = i3245[2]
  return i3244
}

Deserializers["TMPro.MarkToBaseAdjustmentRecord"] = function (request, data, root) {
  var i3248 = root || request.c( 'TMPro.MarkToBaseAdjustmentRecord' )
  var i3249 = data
  i3248.m_BaseGlyphID = i3249[0]
  i3248.m_BaseGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i3249[1], i3248.m_BaseGlyphAnchorPoint)
  i3248.m_MarkGlyphID = i3249[2]
  i3248.m_MarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i3249[3], i3248.m_MarkPositionAdjustment)
  return i3248
}

Deserializers["TMPro.MarkToMarkAdjustmentRecord"] = function (request, data, root) {
  var i3252 = root || request.c( 'TMPro.MarkToMarkAdjustmentRecord' )
  var i3253 = data
  i3252.m_BaseMarkGlyphID = i3253[0]
  i3252.m_BaseMarkGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i3253[1], i3252.m_BaseMarkGlyphAnchorPoint)
  i3252.m_CombiningMarkGlyphID = i3253[2]
  i3252.m_CombiningMarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i3253[3], i3252.m_CombiningMarkPositionAdjustment)
  return i3252
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i3258 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i3259 = data
  request.r(i3259[0], i3259[1], 0, i3258, 'regularTypeface')
  request.r(i3259[2], i3259[3], 0, i3258, 'italicTypeface')
  return i3258
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i3260 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i3261 = data
  i3260.Name = i3261[0]
  i3260.PointSize = i3261[1]
  i3260.Scale = i3261[2]
  i3260.CharacterCount = i3261[3]
  i3260.LineHeight = i3261[4]
  i3260.Baseline = i3261[5]
  i3260.Ascender = i3261[6]
  i3260.CapHeight = i3261[7]
  i3260.Descender = i3261[8]
  i3260.CenterLine = i3261[9]
  i3260.SuperscriptOffset = i3261[10]
  i3260.SubscriptOffset = i3261[11]
  i3260.SubSize = i3261[12]
  i3260.Underline = i3261[13]
  i3260.UnderlineThickness = i3261[14]
  i3260.strikethrough = i3261[15]
  i3260.strikethroughThickness = i3261[16]
  i3260.TabWidth = i3261[17]
  i3260.Padding = i3261[18]
  i3260.AtlasWidth = i3261[19]
  i3260.AtlasHeight = i3261[20]
  return i3260
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i3264 = root || request.c( 'TMPro.TMP_Glyph' )
  var i3265 = data
  i3264.id = i3265[0]
  i3264.x = i3265[1]
  i3264.y = i3265[2]
  i3264.width = i3265[3]
  i3264.height = i3265[4]
  i3264.xOffset = i3265[5]
  i3264.yOffset = i3265[6]
  i3264.xAdvance = i3265[7]
  i3264.scale = i3265[8]
  return i3264
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i3266 = root || request.c( 'TMPro.KerningTable' )
  var i3267 = data
  var i3269 = i3267[0]
  var i3268 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i3269.length; i += 1) {
    i3268.add(request.d('TMPro.KerningPair', i3269[i + 0]));
  }
  i3266.kerningPairs = i3268
  return i3266
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i3272 = root || request.c( 'TMPro.KerningPair' )
  var i3273 = data
  i3272.xOffset = i3273[0]
  i3272.m_FirstGlyph = i3273[1]
  i3272.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i3273[2], i3272.m_FirstGlyphAdjustments)
  i3272.m_SecondGlyph = i3273[3]
  i3272.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i3273[4], i3272.m_SecondGlyphAdjustments)
  i3272.m_IgnoreSpacingAdjustments = !!i3273[5]
  return i3272
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i3274 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i3275 = data
  i3274.m_FaceIndex = i3275[0]
  i3274.m_FamilyName = i3275[1]
  i3274.m_StyleName = i3275[2]
  i3274.m_PointSize = i3275[3]
  i3274.m_Scale = i3275[4]
  i3274.m_UnitsPerEM = i3275[5]
  i3274.m_LineHeight = i3275[6]
  i3274.m_AscentLine = i3275[7]
  i3274.m_CapLine = i3275[8]
  i3274.m_MeanLine = i3275[9]
  i3274.m_Baseline = i3275[10]
  i3274.m_DescentLine = i3275[11]
  i3274.m_SuperscriptOffset = i3275[12]
  i3274.m_SuperscriptSize = i3275[13]
  i3274.m_SubscriptOffset = i3275[14]
  i3274.m_SubscriptSize = i3275[15]
  i3274.m_UnderlineOffset = i3275[16]
  i3274.m_UnderlineThickness = i3275[17]
  i3274.m_StrikethroughOffset = i3275[18]
  i3274.m_StrikethroughThickness = i3275[19]
  i3274.m_TabWidth = i3275[20]
  return i3274
}

Deserializers["Saeeh.EggGameData"] = function (request, data, root) {
  var i3276 = root || request.c( 'Saeeh.EggGameData' )
  var i3277 = data
  var i3279 = i3277[0]
  var i3278 = []
  for(var i = 0; i < i3279.length; i += 2) {
  request.r(i3279[i + 0], i3279[i + 1], 2, i3278, '')
  }
  i3276.hudSprites = i3278
  var i3281 = i3277[1]
  var i3280 = []
  for(var i = 0; i < i3281.length; i += 2) {
  request.r(i3281[i + 0], i3281[i + 1], 2, i3280, '')
  }
  i3276.fenceMeshes = i3280
  var i3283 = i3277[2]
  var i3282 = []
  for(var i = 0; i < i3283.length; i += 2) {
  request.r(i3283[i + 0], i3283[i + 1], 2, i3282, '')
  }
  i3276.fenceMaterials = i3282
  request.r(i3277[3], i3277[4], 0, i3276, 'balanceJson')
  var i3285 = i3277[5]
  var i3284 = []
  for(var i = 0; i < i3285.length; i += 1) {
    i3284.push( request.d('Saeeh.PetArt', i3285[i + 0]) );
  }
  i3276.art = i3284
  var i3287 = i3277[6]
  var i3286 = []
  for(var i = 0; i < i3287.length; i += 1) {
    i3286.push( request.d('Saeeh.ItemArt', i3287[i + 0]) );
  }
  i3276.itemArt = i3286
  request.r(i3277[7], i3277[8], 0, i3276, 'playerModel')
  request.r(i3277[9], i3277[10], 0, i3276, 'treadmillModel')
  request.r(i3277[11], i3277[12], 0, i3276, 'nestModel')
  request.r(i3277[13], i3277[14], 0, i3276, 'labelFont')
  request.r(i3277[15], i3277[16], 0, i3276, 'rareEggEffect')
  request.r(i3277[17], i3277[18], 0, i3276, 'playerView')
  request.r(i3277[19], i3277[20], 0, i3276, 'treadmillView')
  request.r(i3277[21], i3277[22], 0, i3276, 'nestView')
  request.r(i3277[23], i3277[24], 0, i3276, 'sphere')
  request.r(i3277[25], i3277[26], 0, i3276, 'cube')
  request.r(i3277[27], i3277[28], 0, i3276, 'firstHatchFireworks')
  return i3276
}

Deserializers["Saeeh.PetArt"] = function (request, data, root) {
  var i3292 = root || request.c( 'Saeeh.PetArt' )
  var i3293 = data
  i3292.id = i3293[0]
  request.r(i3293[1], i3293[2], 0, i3292, 'pet')
  request.r(i3293[3], i3293[4], 0, i3292, 'egg')
  request.r(i3293[5], i3293[6], 0, i3292, 'petIcon')
  request.r(i3293[7], i3293[8], 0, i3292, 'eggIcon')
  i3292.verticalExtent = new pc.Vec2( i3293[9], i3293[10] )
  request.r(i3293[11], i3293[12], 0, i3292, 'petView')
  request.r(i3293[13], i3293[14], 0, i3292, 'eggView')
  return i3292
}

Deserializers["Saeeh.ItemArt"] = function (request, data, root) {
  var i3296 = root || request.c( 'Saeeh.ItemArt' )
  var i3297 = data
  i3296.id = i3297[0]
  request.r(i3297[1], i3297[2], 0, i3296, 'prefab')
  request.r(i3297[3], i3297[4], 0, i3296, 'view')
  return i3296
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i3298 = root || request.c( 'TMPro.TMP_Settings' )
  var i3299 = data
  i3298.assetVersion = i3299[0]
  i3298.m_TextWrappingMode = i3299[1]
  i3298.m_enableKerning = !!i3299[2]
  var i3301 = i3299[3]
  var i3300 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i3301.length; i += 1) {
    i3300.add(i3301[i + 0]);
  }
  i3298.m_ActiveFontFeatures = i3300
  i3298.m_enableExtraPadding = !!i3299[4]
  i3298.m_enableTintAllSprites = !!i3299[5]
  i3298.m_enableParseEscapeCharacters = !!i3299[6]
  i3298.m_EnableRaycastTarget = !!i3299[7]
  i3298.m_GetFontFeaturesAtRuntime = !!i3299[8]
  i3298.m_missingGlyphCharacter = i3299[9]
  i3298.m_ClearDynamicDataOnBuild = !!i3299[10]
  i3298.m_warningsDisabled = !!i3299[11]
  request.r(i3299[12], i3299[13], 0, i3298, 'm_defaultFontAsset')
  i3298.m_defaultFontAssetPath = i3299[14]
  i3298.m_defaultFontSize = i3299[15]
  i3298.m_defaultAutoSizeMinRatio = i3299[16]
  i3298.m_defaultAutoSizeMaxRatio = i3299[17]
  i3298.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i3299[18], i3299[19] )
  i3298.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i3299[20], i3299[21] )
  i3298.m_autoSizeTextContainer = !!i3299[22]
  i3298.m_IsTextObjectScaleStatic = !!i3299[23]
  var i3303 = i3299[24]
  var i3302 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3303.length; i += 2) {
  request.r(i3303[i + 0], i3303[i + 1], 1, i3302, '')
  }
  i3298.m_fallbackFontAssets = i3302
  i3298.m_matchMaterialPreset = !!i3299[25]
  i3298.m_HideSubTextObjects = !!i3299[26]
  request.r(i3299[27], i3299[28], 0, i3298, 'm_defaultSpriteAsset')
  i3298.m_defaultSpriteAssetPath = i3299[29]
  i3298.m_enableEmojiSupport = !!i3299[30]
  i3298.m_MissingCharacterSpriteUnicode = i3299[31]
  var i3305 = i3299[32]
  var i3304 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Asset')))
  for(var i = 0; i < i3305.length; i += 2) {
  request.r(i3305[i + 0], i3305[i + 1], 1, i3304, '')
  }
  i3298.m_EmojiFallbackTextAssets = i3304
  i3298.m_defaultColorGradientPresetsPath = i3299[33]
  request.r(i3299[34], i3299[35], 0, i3298, 'm_defaultStyleSheet')
  i3298.m_StyleSheetsResourcePath = i3299[36]
  request.r(i3299[37], i3299[38], 0, i3298, 'm_leadingCharacters')
  request.r(i3299[39], i3299[40], 0, i3298, 'm_followingCharacters')
  i3298.m_UseModernHangulLineBreakingRules = !!i3299[41]
  return i3298
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i3308 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i3309 = data
  request.r(i3309[0], i3309[1], 0, i3308, 'spriteSheet')
  var i3311 = i3309[2]
  var i3310 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i3311.length; i += 1) {
    i3310.add(request.d('TMPro.TMP_Sprite', i3311[i + 0]));
  }
  i3308.spriteInfoList = i3310
  var i3313 = i3309[3]
  var i3312 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i3313.length; i += 2) {
  request.r(i3313[i + 0], i3313[i + 1], 1, i3312, '')
  }
  i3308.fallbackSpriteAssets = i3312
  var i3315 = i3309[4]
  var i3314 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i3315.length; i += 1) {
    i3314.add(request.d('TMPro.TMP_SpriteCharacter', i3315[i + 0]));
  }
  i3308.m_SpriteCharacterTable = i3314
  var i3317 = i3309[5]
  var i3316 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i3317.length; i += 1) {
    i3316.add(request.d('TMPro.TMP_SpriteGlyph', i3317[i + 0]));
  }
  i3308.m_GlyphTable = i3316
  i3308.m_Version = i3309[6]
  i3308.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i3309[7], i3308.m_FaceInfo)
  request.r(i3309[8], i3309[9], 0, i3308, 'm_Material')
  return i3308
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i3320 = root || request.c( 'TMPro.TMP_Sprite' )
  var i3321 = data
  i3320.name = i3321[0]
  i3320.hashCode = i3321[1]
  i3320.unicode = i3321[2]
  i3320.pivot = new pc.Vec2( i3321[3], i3321[4] )
  request.r(i3321[5], i3321[6], 0, i3320, 'sprite')
  i3320.id = i3321[7]
  i3320.x = i3321[8]
  i3320.y = i3321[9]
  i3320.width = i3321[10]
  i3320.height = i3321[11]
  i3320.xOffset = i3321[12]
  i3320.yOffset = i3321[13]
  i3320.xAdvance = i3321[14]
  i3320.scale = i3321[15]
  return i3320
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i3326 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i3327 = data
  i3326.m_Name = i3327[0]
  i3326.m_ElementType = i3327[1]
  i3326.m_Unicode = i3327[2]
  i3326.m_GlyphIndex = i3327[3]
  i3326.m_Scale = i3327[4]
  return i3326
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i3330 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i3331 = data
  request.r(i3331[0], i3331[1], 0, i3330, 'sprite')
  i3330.m_Index = i3331[2]
  i3330.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i3331[3], i3330.m_Metrics)
  i3330.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i3331[4], i3330.m_GlyphRect)
  i3330.m_Scale = i3331[5]
  i3330.m_AtlasIndex = i3331[6]
  i3330.m_ClassDefinitionType = i3331[7]
  return i3330
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i3332 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i3333 = data
  var i3335 = i3333[0]
  var i3334 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i3335.length; i += 1) {
    i3334.add(request.d('TMPro.TMP_Style', i3335[i + 0]));
  }
  i3332.m_StyleList = i3334
  return i3332
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i3338 = root || request.c( 'TMPro.TMP_Style' )
  var i3339 = data
  i3338.m_Name = i3339[0]
  i3338.m_HashCode = i3339[1]
  i3338.m_OpeningDefinition = i3339[2]
  i3338.m_ClosingDefinition = i3339[3]
  i3338.m_OpeningTagArray = i3339[4]
  i3338.m_ClosingTagArray = i3339[5]
  return i3338
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i3340 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i3341 = data
  var i3343 = i3341[0]
  var i3342 = []
  for(var i = 0; i < i3343.length; i += 1) {
    i3342.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i3343[i + 0]) );
  }
  i3340.files = i3342
  i3340.componentToPrefabIds = i3341[1]
  return i3340
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i3346 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i3347 = data
  i3346.path = i3347[0]
  request.r(i3347[1], i3347[2], 0, i3346, 'unityObject')
  return i3346
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i3348 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i3349 = data
  var i3351 = i3349[0]
  var i3350 = []
  for(var i = 0; i < i3351.length; i += 1) {
    i3350.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i3351[i + 0]) );
  }
  i3348.scriptsExecutionOrder = i3350
  var i3353 = i3349[1]
  var i3352 = []
  for(var i = 0; i < i3353.length; i += 1) {
    i3352.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i3353[i + 0]) );
  }
  i3348.sortingLayers = i3352
  var i3355 = i3349[2]
  var i3354 = []
  for(var i = 0; i < i3355.length; i += 1) {
    i3354.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i3355[i + 0]) );
  }
  i3348.cullingLayers = i3354
  i3348.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i3349[3], i3348.timeSettings)
  i3348.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i3349[4], i3348.physicsSettings)
  i3348.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i3349[5], i3348.physics2DSettings)
  i3348.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3349[6], i3348.qualitySettings)
  i3348.enableRealtimeShadows = !!i3349[7]
  i3348.enableAutoInstancing = !!i3349[8]
  i3348.enableStaticBatching = !!i3349[9]
  i3348.enableDynamicBatching = !!i3349[10]
  i3348.usePreservativeDynamicBatching = !!i3349[11]
  i3348.lightmapEncodingQuality = i3349[12]
  i3348.desiredColorSpace = i3349[13]
  var i3357 = i3349[14]
  var i3356 = []
  for(var i = 0; i < i3357.length; i += 1) {
    i3356.push( i3357[i + 0] );
  }
  i3348.allTags = i3356
  return i3348
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i3360 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i3361 = data
  i3360.name = i3361[0]
  i3360.value = i3361[1]
  return i3360
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i3364 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i3365 = data
  i3364.id = i3365[0]
  i3364.name = i3365[1]
  i3364.value = i3365[2]
  return i3364
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i3368 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i3369 = data
  i3368.id = i3369[0]
  i3368.name = i3369[1]
  return i3368
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i3370 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i3371 = data
  i3370.fixedDeltaTime = i3371[0]
  i3370.maximumDeltaTime = i3371[1]
  i3370.timeScale = i3371[2]
  i3370.maximumParticleTimestep = i3371[3]
  return i3370
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i3372 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i3373 = data
  i3372.gravity = new pc.Vec3( i3373[0], i3373[1], i3373[2] )
  i3372.defaultSolverIterations = i3373[3]
  i3372.bounceThreshold = i3373[4]
  i3372.autoSyncTransforms = !!i3373[5]
  i3372.autoSimulation = !!i3373[6]
  var i3375 = i3373[7]
  var i3374 = []
  for(var i = 0; i < i3375.length; i += 1) {
    i3374.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i3375[i + 0]) );
  }
  i3372.collisionMatrix = i3374
  return i3372
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i3378 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i3379 = data
  i3378.enabled = !!i3379[0]
  i3378.layerId = i3379[1]
  i3378.otherLayerId = i3379[2]
  return i3378
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i3380 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i3381 = data
  request.r(i3381[0], i3381[1], 0, i3380, 'material')
  i3380.gravity = new pc.Vec2( i3381[2], i3381[3] )
  i3380.positionIterations = i3381[4]
  i3380.velocityIterations = i3381[5]
  i3380.velocityThreshold = i3381[6]
  i3380.maxLinearCorrection = i3381[7]
  i3380.maxAngularCorrection = i3381[8]
  i3380.maxTranslationSpeed = i3381[9]
  i3380.maxRotationSpeed = i3381[10]
  i3380.baumgarteScale = i3381[11]
  i3380.baumgarteTOIScale = i3381[12]
  i3380.timeToSleep = i3381[13]
  i3380.linearSleepTolerance = i3381[14]
  i3380.angularSleepTolerance = i3381[15]
  i3380.defaultContactOffset = i3381[16]
  i3380.autoSimulation = !!i3381[17]
  i3380.queriesHitTriggers = !!i3381[18]
  i3380.queriesStartInColliders = !!i3381[19]
  i3380.callbacksOnDisable = !!i3381[20]
  i3380.reuseCollisionCallbacks = !!i3381[21]
  i3380.autoSyncTransforms = !!i3381[22]
  var i3383 = i3381[23]
  var i3382 = []
  for(var i = 0; i < i3383.length; i += 1) {
    i3382.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i3383[i + 0]) );
  }
  i3380.collisionMatrix = i3382
  return i3380
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i3386 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i3387 = data
  i3386.enabled = !!i3387[0]
  i3386.layerId = i3387[1]
  i3386.otherLayerId = i3387[2]
  return i3386
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i3388 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i3389 = data
  var i3391 = i3389[0]
  var i3390 = []
  for(var i = 0; i < i3391.length; i += 1) {
    i3390.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3391[i + 0]) );
  }
  i3388.qualityLevels = i3390
  var i3393 = i3389[1]
  var i3392 = []
  for(var i = 0; i < i3393.length; i += 1) {
    i3392.push( i3393[i + 0] );
  }
  i3388.names = i3392
  i3388.shadows = i3389[2]
  i3388.anisotropicFiltering = i3389[3]
  i3388.antiAliasing = i3389[4]
  i3388.lodBias = i3389[5]
  i3388.shadowCascades = i3389[6]
  i3388.shadowDistance = i3389[7]
  i3388.shadowmaskMode = i3389[8]
  i3388.shadowProjection = i3389[9]
  i3388.shadowResolution = i3389[10]
  i3388.softParticles = !!i3389[11]
  i3388.softVegetation = !!i3389[12]
  i3388.activeColorSpace = i3389[13]
  i3388.desiredColorSpace = i3389[14]
  i3388.masterTextureLimit = i3389[15]
  i3388.maxQueuedFrames = i3389[16]
  i3388.particleRaycastBudget = i3389[17]
  i3388.pixelLightCount = i3389[18]
  i3388.realtimeReflectionProbes = !!i3389[19]
  i3388.shadowCascade2Split = i3389[20]
  i3388.shadowCascade4Split = new pc.Vec3( i3389[21], i3389[22], i3389[23] )
  i3388.streamingMipmapsActive = !!i3389[24]
  i3388.vSyncCount = i3389[25]
  i3388.asyncUploadBufferSize = i3389[26]
  i3388.asyncUploadTimeSlice = i3389[27]
  i3388.billboardsFaceCameraPosition = !!i3389[28]
  i3388.shadowNearPlaneOffset = i3389[29]
  i3388.streamingMipmapsMemoryBudget = i3389[30]
  i3388.maximumLODLevel = i3389[31]
  i3388.streamingMipmapsAddAllCameras = !!i3389[32]
  i3388.streamingMipmapsMaxLevelReduction = i3389[33]
  i3388.streamingMipmapsRenderersPerFrame = i3389[34]
  i3388.resolutionScalingFixedDPIFactor = i3389[35]
  i3388.streamingMipmapsMaxFileIORequests = i3389[36]
  i3388.currentQualityLevel = i3389[37]
  return i3388
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i3396 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i3397 = data
  i3396.name = i3397[0]
  var i3399 = i3397[1]
  var i3398 = []
  for(var i = 0; i < i3399.length; i += 1) {
    i3398.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i3399[i + 0]) );
  }
  i3396.tos = i3398
  var i3401 = i3397[2]
  var i3400 = []
  for(var i = 0; i < i3401.length; i += 1) {
    i3400.push( i3401[i + 0] );
  }
  i3396.constant = i3400
  i3396.isValid = !!i3397[3]
  i3396.isHuman = !!i3397[4]
  i3396.hasRootMotion = !!i3397[5]
  return i3396
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i3404 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i3405 = data
  i3404.hash = i3405[0]
  i3404.path = i3405[1]
  return i3404
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask"] = function (request, data, root) {
  var i3406 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask' )
  var i3407 = data
  i3406.name = i3407[0]
  var i3409 = i3407[1]
  var i3408 = []
  for(var i = 0; i < i3409.length; i += 1) {
    i3408.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement', i3409[i + 0]) );
  }
  i3406.elements = i3408
  i3406.mask = i3407[2]
  return i3406
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement"] = function (request, data, root) {
  var i3412 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement' )
  var i3413 = data
  i3412.path = i3413[0]
  i3412.weight = i3413[1]
  i3412.hash = i3413[2]
  return i3412
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i3414 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i3415 = data
  request.r(i3415[0], i3415[1], 0, i3414, 'm_ObjectArgument')
  i3414.m_ObjectArgumentAssemblyTypeName = i3415[2]
  i3414.m_IntArgument = i3415[3]
  i3414.m_FloatArgument = i3415[4]
  i3414.m_StringArgument = i3415[5]
  i3414.m_BoolArgument = !!i3415[6]
  return i3414
}

Deserializers["UnityEngine.EventSystems.EventTrigger+TriggerEvent"] = function (request, data, root) {
  var i3416 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+TriggerEvent' )
  var i3417 = data
  i3416.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i3417[0], i3416.m_PersistentCalls)
  return i3416
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i3420 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i3421 = data
  i3420.weight = i3421[0]
  i3420.vertices = i3421[1]
  i3420.normals = i3421[2]
  i3420.tangents = i3421[3]
  return i3420
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord"] = function (request, data, root) {
  var i3422 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord' )
  var i3423 = data
  i3422.m_GlyphIndex = i3423[0]
  i3422.m_GlyphValueRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphValueRecord', i3423[1], i3422.m_GlyphValueRecord)
  return i3422
}

Deserializers["TMPro.GlyphAnchorPoint"] = function (request, data, root) {
  var i3424 = root || request.c( 'TMPro.GlyphAnchorPoint' )
  var i3425 = data
  i3424.m_XCoordinate = i3425[0]
  i3424.m_YCoordinate = i3425[1]
  return i3424
}

Deserializers["TMPro.MarkPositionAdjustment"] = function (request, data, root) {
  var i3426 = root || request.c( 'TMPro.MarkPositionAdjustment' )
  var i3427 = data
  i3426.m_XPositionAdjustment = i3427[0]
  i3426.m_YPositionAdjustment = i3427[1]
  return i3426
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i3428 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i3429 = data
  i3428.xPlacement = i3429[0]
  i3428.yPlacement = i3429[1]
  i3428.xAdvance = i3429[2]
  i3428.yAdvance = i3429[3]
  return i3428
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphValueRecord"] = function (request, data, root) {
  var i3430 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphValueRecord' )
  var i3431 = data
  i3430.m_XPlacement = i3431[0]
  i3430.m_YPlacement = i3431[1]
  i3430.m_XAdvance = i3431[2]
  i3430.m_YAdvance = i3431[3]
  return i3430
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Components.Animator":{"animatorController":0,"avatar":2,"updateMode":4,"hasTransformHierarchy":5,"applyRootMotion":6,"humanBones":7,"enabled":8},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer":{"sharedMesh":0,"bones":2,"updateWhenOffscreen":3,"localBounds":4,"rootBone":5,"blendShapesWeights":7,"enabled":8,"sharedMaterial":9,"sharedMaterials":11,"receiveShadows":12,"shadowCastingMode":13,"sortingLayerID":14,"sortingOrder":15,"lightmapIndex":16,"lightmapSceneIndex":17,"lightmapScaleOffset":18,"lightProbeUsage":22,"reflectionProbeUsage":23},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight":{"weight":0},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Components.TrailRenderer":{"positions":0,"positionCount":1,"time":2,"startWidth":3,"endWidth":4,"widthMultiplier":5,"autodestruct":6,"emitting":7,"numCornerVertices":8,"numCapVertices":9,"minVertexDistance":10,"colorGradient":11,"startColor":12,"endColor":16,"generateLightingData":20,"textureMode":21,"alignment":22,"widthCurve":23,"enabled":24,"sharedMaterial":25,"sharedMaterials":27,"receiveShadows":28,"shadowCastingMode":29,"sortingLayerID":30,"sortingOrder":31,"lightmapIndex":32,"lightmapSceneIndex":33,"lightmapScaleOffset":34,"lightProbeUsage":38,"reflectionProbeUsage":39},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.BoxCollider":{"center":0,"size":3,"enabled":6,"isTrigger":7,"material":8},"Luna.Unity.DTO.UnityEngine.Components.SphereCollider":{"center":0,"radius":3,"enabled":4,"isTrigger":5,"material":6},"Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer":{"color":0,"sprite":4,"flipX":6,"flipY":7,"drawMode":8,"size":9,"tileMode":11,"adaptiveModeThreshold":12,"maskInteraction":13,"spriteSortPoint":14,"enabled":15,"sharedMaterial":16,"sharedMaterials":18,"receiveShadows":19,"shadowCastingMode":20,"sortingLayerID":21,"sortingOrder":22,"lightmapIndex":23,"lightmapSceneIndex":24,"lightmapScaleOffset":25,"lightProbeUsage":29,"reflectionProbeUsage":30},"Luna.Unity.DTO.UnityEngine.Textures.Cubemap":{"name":0,"atlasId":1,"mipmapCount":2,"hdr":3,"size":4,"anisoLevel":5,"filterMode":6,"rects":7,"wrapU":8,"wrapV":9},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"isBaked":21,"mixedLightingMode":22,"enabled":23},"Luna.Unity.DTO.UnityEngine.Components.LineRenderer":{"textureMode":0,"alignment":1,"widthCurve":2,"colorGradient":3,"positions":4,"positionCount":5,"widthMultiplier":6,"startWidth":7,"endWidth":8,"numCornerVertices":9,"numCapVertices":10,"useWorldSpace":11,"loop":12,"startColor":13,"endColor":17,"generateLightingData":21,"enabled":22,"sharedMaterial":23,"sharedMaterials":25,"receiveShadows":26,"shadowCastingMode":27,"sortingLayerID":28,"sortingOrder":29,"lightmapIndex":30,"lightmapSceneIndex":31,"lightmapScaleOffset":32,"lightProbeUsage":36,"reflectionProbeUsage":37},"Luna.Unity.DTO.UnityEngine.Components.Rigidbody":{"mass":0,"drag":1,"angularDrag":2,"useGravity":3,"isKinematic":4,"constraints":5,"maxAngularVelocity":6,"collisionDetectionMode":7,"interpolation":8},"Luna.Unity.DTO.UnityEngine.Components.CharacterController":{"enabled":0,"center":1,"radius":4,"height":5,"minMoveDistance":6,"skinWidth":7,"enableOverlapRecovery":8},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip":{"name":0,"wrapMode":1,"isLooping":2,"length":3,"curves":4,"events":5,"halfPrecision":6,"_frameRate":7,"localBounds":8,"hasMuscleCurves":9,"clipMuscleConstant":10,"clipBindingConstant":11},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve":{"path":0,"hash":1,"componentType":2,"property":3,"keys":4,"objectReferenceKeys":5},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey":{"time":0,"value":1},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent":{"functionName":0,"floatParameter":1,"intParameter":2,"stringParameter":3,"objectReferenceParameter":4,"time":6},"Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds":{"center":0,"extends":3},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant":{"genericBindings":0,"pptrCurveMapping":1},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController":{"name":0,"layers":1,"parameters":2,"animationClips":3,"avatarUnsupported":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer":{"name":0,"defaultWeight":1,"blendingMode":2,"avatarMask":3,"syncedLayerIndex":4,"syncedLayerAffectsTiming":5,"syncedLayers":6,"stateMachine":7},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine":{"id":0,"name":1,"path":2,"states":3,"machines":4,"entryStateTransitions":5,"exitStateTransitions":6,"anyStateTransitions":7,"defaultStateId":8},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState":{"id":0,"name":1,"cycleOffset":2,"cycleOffsetParameter":3,"cycleOffsetParameterActive":4,"mirror":5,"mirrorParameter":6,"mirrorParameterActive":7,"motionId":8,"nameHash":9,"fullPathHash":10,"speed":11,"speedParameter":12,"speedParameterActive":13,"tag":14,"tagHash":15,"writeDefaultValues":16,"behaviours":17,"transitions":18},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition":{"fullPath":0,"canTransitionToSelf":1,"duration":2,"exitTime":3,"hasExitTime":4,"hasFixedDuration":5,"interruptionSource":6,"offset":7,"orderedInterruption":8,"destinationStateId":9,"isExit":10,"mute":11,"solo":12,"conditions":13},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition":{"mode":0,"parameter":1,"threshold":2},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition":{"destinationStateId":0,"isExit":1,"mute":2,"solo":3,"conditions":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter":{"defaultBool":0,"defaultFloat":1,"defaultInt":2,"name":3,"nameHash":4,"type":5},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar":{"name":0,"tos":1,"constant":2,"isValid":3,"isHuman":4,"hasRootMotion":5},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair":{"hash":0,"path":1},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask":{"name":0,"elements":1,"mask":2},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement":{"path":0,"weight":1,"hash":2},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"80":[81],"82":[81],"83":[81],"84":[81],"85":[81],"86":[81],"87":[38],"88":[58],"89":[71],"90":[71],"91":[71],"92":[71],"93":[71],"94":[71],"95":[96],"97":[96],"98":[96],"99":[96],"100":[96],"101":[96],"102":[96],"103":[96],"104":[96],"105":[96],"106":[96],"107":[96],"108":[96],"109":[58],"110":[42],"111":[112],"113":[112],"22":[9],"47":[114],"67":[73],"60":[58,61],"115":[9],"116":[58],"117":[58],"118":[62],"119":[9],"120":[26,9],"121":[42],"122":[26,9],"123":[9],"124":[9],"52":[42,9],"6":[9,26],"125":[126],"127":[126],"128":[126],"129":[9],"130":[9],"25":[22],"5":[26,9],"131":[9],"24":[22],"34":[9],"33":[9],"132":[9],"133":[9],"134":[9],"135":[9],"136":[9],"137":[9],"138":[9],"14":[26,9],"32":[9],"13":[9],"31":[9],"8":[9],"139":[26,9],"140":[9],"141":[74],"142":[74],"75":[74],"143":[74],"144":[58],"145":[58]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Transform","UnityEngine.MonoBehaviour","Saeeh.EggHud","UnityEngine.UI.Image","TMPro.TextMeshProUGUI","UnityEngine.GameObject","UnityEngine.UI.Slider","UnityEngine.RectTransform","UnityEngine.UI.Button","UnityEngine.EventSystems.EventTrigger","Saeeh.BagCardView","UnityEngine.UI.ScrollRect","UnityEngine.UI.RawImage","UnityEngine.AudioClip","UnityEngine.AudioSource","LunaController","Saeeh.InventoryTabButton","Saeeh.VirtualStick","Saeeh.HoldButton","PortableLookArea","UnityEngine.Canvas","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UnityEngine.CanvasRenderer","UnityEngine.Sprite","TMPro.TMP_FontAsset","UnityEngine.Material","LookAreaPassthrough","UnityEngine.UI.Scrollbar","UnityEngine.UI.RectMask2D","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.ContentSizeFitter","UnityEngine.CanvasGroup","Saeeh.PlayNowPulse","Saeeh.ModelView","UnityEngine.SkinnedMeshRenderer","UnityEngine.Animator","UnityEditor.Animations.AnimatorController","UnityEngine.Mesh","UnityEngine.MeshRenderer","UnityEngine.MeshFilter","UnityEngine.TrailRenderer","UnityEngine.ParticleSystemRenderer","UnityEngine.ParticleSystem","TrailUVScroll","UnityEngine.BoxCollider","UnityEngine.TextAsset","UnityEngine.Avatar","UnityEngine.SphereCollider","TMPro.TextMeshPro","TreadmillSpeedBurstItem","UnityEngine.SpriteRenderer","Saeeh.WorldBillboard","EggWorldInfo","PetIncomePopup","UnityEngine.Camera","UnityEngine.AudioListener","Saeeh.EggCamera","CameraObstacleAvoider","UnityEngine.Light","SkyCycle","Saeeh.GameController","Saeeh.EggGameData","Saeeh.EggWorld","Saeeh.EggActor","TreadmillSpeedBurstEffect","Saeeh.OriginalMapBindings","UnityEngine.LineRenderer","UnityEngine.Rigidbody","Saeeh.EndWallRing","UnityEngine.CharacterController","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.Cubemap","TMPro.TMP_Settings","TMPro.TMP_SpriteAsset","TMPro.TMP_StyleSheet","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.FlareLayer","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.ConstantForce","UnityEngine.FixedJoint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","UnityEngine.Renderer","UnityEngine.Rendering.UI.UIFoldout","UnityEngine.Rendering.Universal.PixelPerfectCamera","UnityEngine.Rendering.Universal.UniversalAdditionalCameraData","UnityEngine.Rendering.Universal.UniversalAdditionalLightData","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","TMPro.TextContainer","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","Unity.VisualScripting.ScriptMachine","Unity.VisualScripting.StateMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.Mask","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.Text","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "6000.0.78f1";

Deserializers.productName = "SAEEH_V01";

Deserializers.lunaInitializationTime = "11/25/2026 02:31:02";

Deserializers.lunaDaysRunning = "5.1";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "C1_2611_TamNTM_SAEEH_V01_DungNV";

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

Deserializers.runtimeAnalysisExcludedClassesCount = "1566";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4329";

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

Deserializers.buildID = "564a41e4-cf5c-4508-9200-9ab3b5c548af";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

