var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i296 = root || request.c( 'UnityEngine.JointSpring' )
  var i297 = data
  i296.spring = i297[0]
  i296.damper = i297[1]
  i296.targetPosition = i297[2]
  return i296
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i298 = root || request.c( 'UnityEngine.JointMotor' )
  var i299 = data
  i298.m_TargetVelocity = i299[0]
  i298.m_Force = i299[1]
  i298.m_FreeSpin = i299[2]
  return i298
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i300 = root || request.c( 'UnityEngine.JointLimits' )
  var i301 = data
  i300.m_Min = i301[0]
  i300.m_Max = i301[1]
  i300.m_Bounciness = i301[2]
  i300.m_BounceMinVelocity = i301[3]
  i300.m_ContactDistance = i301[4]
  i300.minBounce = i301[5]
  i300.maxBounce = i301[6]
  return i300
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i302 = root || request.c( 'UnityEngine.JointDrive' )
  var i303 = data
  i302.m_PositionSpring = i303[0]
  i302.m_PositionDamper = i303[1]
  i302.m_MaximumForce = i303[2]
  i302.m_UseAcceleration = i303[3]
  return i302
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i304 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i305 = data
  i304.m_Spring = i305[0]
  i304.m_Damper = i305[1]
  return i304
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i306 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i307 = data
  i306.m_Limit = i307[0]
  i306.m_Bounciness = i307[1]
  i306.m_ContactDistance = i307[2]
  return i306
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i308 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i309 = data
  i308.m_ExtremumSlip = i309[0]
  i308.m_ExtremumValue = i309[1]
  i308.m_AsymptoteSlip = i309[2]
  i308.m_AsymptoteValue = i309[3]
  i308.m_Stiffness = i309[4]
  return i308
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i310 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i311 = data
  i310.m_LowerAngle = i311[0]
  i310.m_UpperAngle = i311[1]
  return i310
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i312 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i313 = data
  i312.m_MotorSpeed = i313[0]
  i312.m_MaximumMotorTorque = i313[1]
  return i312
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i314 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i315 = data
  i314.m_DampingRatio = i315[0]
  i314.m_Frequency = i315[1]
  i314.m_Angle = i315[2]
  return i314
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i316 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i317 = data
  i316.m_LowerTranslation = i317[0]
  i316.m_UpperTranslation = i317[1]
  return i316
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i318 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i319 = data
  i318.name = i319[0]
  i318.width = i319[1]
  i318.height = i319[2]
  i318.mipmapCount = i319[3]
  i318.anisoLevel = i319[4]
  i318.filterMode = i319[5]
  i318.hdr = !!i319[6]
  i318.format = i319[7]
  i318.wrapMode = i319[8]
  i318.alphaIsTransparency = !!i319[9]
  i318.alphaSource = i319[10]
  i318.graphicsFormat = i319[11]
  i318.sRGBTexture = !!i319[12]
  i318.desiredColorSpace = i319[13]
  i318.wrapU = i319[14]
  i318.wrapV = i319[15]
  return i318
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i320 = root || new pc.UnityMaterial()
  var i321 = data
  i320.name = i321[0]
  request.r(i321[1], i321[2], 0, i320, 'shader')
  i320.renderQueue = i321[3]
  i320.enableInstancing = !!i321[4]
  var i323 = i321[5]
  var i322 = []
  for(var i = 0; i < i323.length; i += 1) {
    i322.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i323[i + 0]) );
  }
  i320.floatParameters = i322
  var i325 = i321[6]
  var i324 = []
  for(var i = 0; i < i325.length; i += 1) {
    i324.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i325[i + 0]) );
  }
  i320.colorParameters = i324
  var i327 = i321[7]
  var i326 = []
  for(var i = 0; i < i327.length; i += 1) {
    i326.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i327[i + 0]) );
  }
  i320.vectorParameters = i326
  var i329 = i321[8]
  var i328 = []
  for(var i = 0; i < i329.length; i += 1) {
    i328.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i329[i + 0]) );
  }
  i320.textureParameters = i328
  var i331 = i321[9]
  var i330 = []
  for(var i = 0; i < i331.length; i += 1) {
    i330.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i331[i + 0]) );
  }
  i320.materialFlags = i330
  return i320
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i334 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i335 = data
  i334.name = i335[0]
  i334.value = i335[1]
  return i334
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i338 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i339 = data
  i338.name = i339[0]
  i338.value = new pc.Color(i339[1], i339[2], i339[3], i339[4])
  return i338
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i342 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i343 = data
  i342.name = i343[0]
  i342.value = new pc.Vec4( i343[1], i343[2], i343[3], i343[4] )
  return i342
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i346 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i347 = data
  i346.name = i347[0]
  request.r(i347[1], i347[2], 0, i346, 'value')
  return i346
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i350 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i351 = data
  i350.name = i351[0]
  i350.enabled = !!i351[1]
  return i350
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i352 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i353 = data
  i352.name = i353[0]
  i352.index = i353[1]
  i352.startup = !!i353[2]
  return i352
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i354 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i355 = data
  i354.aspect = i355[0]
  i354.orthographic = !!i355[1]
  i354.orthographicSize = i355[2]
  i354.backgroundColor = new pc.Color(i355[3], i355[4], i355[5], i355[6])
  i354.nearClipPlane = i355[7]
  i354.farClipPlane = i355[8]
  i354.fieldOfView = i355[9]
  i354.depth = i355[10]
  i354.clearFlags = i355[11]
  i354.cullingMask = i355[12]
  i354.rect = i355[13]
  request.r(i355[14], i355[15], 0, i354, 'targetTexture')
  i354.usePhysicalProperties = !!i355[16]
  i354.focalLength = i355[17]
  i354.sensorSize = new pc.Vec2( i355[18], i355[19] )
  i354.lensShift = new pc.Vec2( i355[20], i355[21] )
  i354.gateFit = i355[22]
  i354.commandBufferCount = i355[23]
  i354.cameraType = i355[24]
  i354.enabled = !!i355[25]
  return i354
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i356 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i357 = data
  i356.name = i357[0]
  i356.tagId = i357[1]
  i356.enabled = !!i357[2]
  i356.isStatic = !!i357[3]
  i356.layer = i357[4]
  return i356
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i358 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i359 = data
  request.r(i359[0], i359[1], 0, i358, 'm_FirstSelected')
  i358.m_sendNavigationEvents = !!i359[2]
  i358.m_DragThreshold = i359[3]
  return i358
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i360 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i361 = data
  i360.m_HorizontalAxis = i361[0]
  i360.m_VerticalAxis = i361[1]
  i360.m_SubmitButton = i361[2]
  i360.m_CancelButton = i361[3]
  i360.m_InputActionsPerSecond = i361[4]
  i360.m_RepeatDelay = i361[5]
  i360.m_ForceModuleActive = !!i361[6]
  i360.m_SendPointerHoverToParent = !!i361[7]
  return i360
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i362 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i363 = data
  i362.pivot = new pc.Vec2( i363[0], i363[1] )
  i362.anchorMin = new pc.Vec2( i363[2], i363[3] )
  i362.anchorMax = new pc.Vec2( i363[4], i363[5] )
  i362.sizeDelta = new pc.Vec2( i363[6], i363[7] )
  i362.anchoredPosition3D = new pc.Vec3( i363[8], i363[9], i363[10] )
  i362.rotation = new pc.Quat(i363[11], i363[12], i363[13], i363[14])
  i362.scale = new pc.Vec3( i363[15], i363[16], i363[17] )
  return i362
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i364 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i365 = data
  i364.planeDistance = i365[0]
  i364.referencePixelsPerUnit = i365[1]
  i364.isFallbackOverlay = !!i365[2]
  i364.renderMode = i365[3]
  i364.renderOrder = i365[4]
  i364.sortingLayerName = i365[5]
  i364.sortingOrder = i365[6]
  i364.scaleFactor = i365[7]
  request.r(i365[8], i365[9], 0, i364, 'worldCamera')
  i364.overrideSorting = !!i365[10]
  i364.pixelPerfect = !!i365[11]
  i364.targetDisplay = i365[12]
  i364.overridePixelPerfect = !!i365[13]
  i364.enabled = !!i365[14]
  return i364
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i366 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i367 = data
  i366.m_UiScaleMode = i367[0]
  i366.m_ReferencePixelsPerUnit = i367[1]
  i366.m_ScaleFactor = i367[2]
  i366.m_ReferenceResolution = new pc.Vec2( i367[3], i367[4] )
  i366.m_ScreenMatchMode = i367[5]
  i366.m_MatchWidthOrHeight = i367[6]
  i366.m_PhysicalUnit = i367[7]
  i366.m_FallbackScreenDPI = i367[8]
  i366.m_DefaultSpriteDPI = i367[9]
  i366.m_DynamicPixelsPerUnit = i367[10]
  i366.m_PresetInfoIsWorld = !!i367[11]
  return i366
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i368 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i369 = data
  i368.m_IgnoreReversedGraphics = !!i369[0]
  i368.m_BlockingObjects = i369[1]
  i368.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i369[2] )
  return i368
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i370 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i371 = data
  i370.cullTransparentMesh = !!i371[0]
  return i370
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i372 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i373 = data
  request.r(i373[0], i373[1], 0, i372, 'm_Texture')
  i372.m_UVRect = UnityEngine.Rect.MinMaxRect(i373[2], i373[3], i373[4], i373[5])
  request.r(i373[6], i373[7], 0, i372, 'm_Material')
  i372.m_Maskable = !!i373[8]
  i372.m_Color = new pc.Color(i373[9], i373[10], i373[11], i373[12])
  i372.m_RaycastTarget = !!i373[13]
  i372.m_RaycastPadding = new pc.Vec4( i373[14], i373[15], i373[16], i373[17] )
  return i372
}

Deserializers["UnityEngine.UI.AspectRatioFitter"] = function (request, data, root) {
  var i374 = root || request.c( 'UnityEngine.UI.AspectRatioFitter' )
  var i375 = data
  i374.m_AspectMode = i375[0]
  i374.m_AspectRatio = i375[1]
  return i374
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i376 = root || request.c( 'UnityEngine.UI.Image' )
  var i377 = data
  request.r(i377[0], i377[1], 0, i376, 'm_Sprite')
  i376.m_Type = i377[2]
  i376.m_PreserveAspect = !!i377[3]
  i376.m_FillCenter = !!i377[4]
  i376.m_FillMethod = i377[5]
  i376.m_FillAmount = i377[6]
  i376.m_FillClockwise = !!i377[7]
  i376.m_FillOrigin = i377[8]
  i376.m_UseSpriteMesh = !!i377[9]
  i376.m_PixelsPerUnitMultiplier = i377[10]
  request.r(i377[11], i377[12], 0, i376, 'm_Material')
  i376.m_Maskable = !!i377[13]
  i376.m_Color = new pc.Color(i377[14], i377[15], i377[16], i377[17])
  i376.m_RaycastTarget = !!i377[18]
  i376.m_RaycastPadding = new pc.Vec4( i377[19], i377[20], i377[21], i377[22] )
  return i376
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i378 = root || request.c( 'UnityEngine.UI.Text' )
  var i379 = data
  i378.m_FontData = request.d('UnityEngine.UI.FontData', i379[0], i378.m_FontData)
  i378.m_Text = i379[1]
  request.r(i379[2], i379[3], 0, i378, 'm_Material')
  i378.m_Maskable = !!i379[4]
  i378.m_Color = new pc.Color(i379[5], i379[6], i379[7], i379[8])
  i378.m_RaycastTarget = !!i379[9]
  i378.m_RaycastPadding = new pc.Vec4( i379[10], i379[11], i379[12], i379[13] )
  return i378
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i380 = root || request.c( 'UnityEngine.UI.FontData' )
  var i381 = data
  request.r(i381[0], i381[1], 0, i380, 'm_Font')
  i380.m_FontSize = i381[2]
  i380.m_FontStyle = i381[3]
  i380.m_BestFit = !!i381[4]
  i380.m_MinSize = i381[5]
  i380.m_MaxSize = i381[6]
  i380.m_Alignment = i381[7]
  i380.m_AlignByGeometry = !!i381[8]
  i380.m_RichText = !!i381[9]
  i380.m_HorizontalOverflow = i381[10]
  i380.m_VerticalOverflow = i381[11]
  i380.m_LineSpacing = i381[12]
  return i380
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i382 = root || request.c( 'UnityEngine.UI.Button' )
  var i383 = data
  i382.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i383[0], i382.m_OnClick)
  i382.m_Navigation = request.d('UnityEngine.UI.Navigation', i383[1], i382.m_Navigation)
  i382.m_Transition = i383[2]
  i382.m_Colors = request.d('UnityEngine.UI.ColorBlock', i383[3], i382.m_Colors)
  i382.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i383[4], i382.m_SpriteState)
  i382.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i383[5], i382.m_AnimationTriggers)
  i382.m_Interactable = !!i383[6]
  request.r(i383[7], i383[8], 0, i382, 'm_TargetGraphic')
  return i382
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i384 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i385 = data
  i384.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i385[0], i384.m_PersistentCalls)
  return i384
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i386 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i387 = data
  var i389 = i387[0]
  var i388 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i389.length; i += 1) {
    i388.add(request.d('UnityEngine.Events.PersistentCall', i389[i + 0]));
  }
  i386.m_Calls = i388
  return i386
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i392 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i393 = data
  request.r(i393[0], i393[1], 0, i392, 'm_Target')
  i392.m_TargetAssemblyTypeName = i393[2]
  i392.m_MethodName = i393[3]
  i392.m_Mode = i393[4]
  i392.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i393[5], i392.m_Arguments)
  i392.m_CallState = i393[6]
  return i392
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i394 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i395 = data
  i394.m_Mode = i395[0]
  i394.m_WrapAround = !!i395[1]
  request.r(i395[2], i395[3], 0, i394, 'm_SelectOnUp')
  request.r(i395[4], i395[5], 0, i394, 'm_SelectOnDown')
  request.r(i395[6], i395[7], 0, i394, 'm_SelectOnLeft')
  request.r(i395[8], i395[9], 0, i394, 'm_SelectOnRight')
  return i394
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i396 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i397 = data
  i396.m_NormalColor = new pc.Color(i397[0], i397[1], i397[2], i397[3])
  i396.m_HighlightedColor = new pc.Color(i397[4], i397[5], i397[6], i397[7])
  i396.m_PressedColor = new pc.Color(i397[8], i397[9], i397[10], i397[11])
  i396.m_SelectedColor = new pc.Color(i397[12], i397[13], i397[14], i397[15])
  i396.m_DisabledColor = new pc.Color(i397[16], i397[17], i397[18], i397[19])
  i396.m_ColorMultiplier = i397[20]
  i396.m_FadeDuration = i397[21]
  return i396
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i398 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i399 = data
  request.r(i399[0], i399[1], 0, i398, 'm_HighlightedSprite')
  request.r(i399[2], i399[3], 0, i398, 'm_PressedSprite')
  request.r(i399[4], i399[5], 0, i398, 'm_SelectedSprite')
  request.r(i399[6], i399[7], 0, i398, 'm_DisabledSprite')
  return i398
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i400 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i401 = data
  i400.m_NormalTrigger = i401[0]
  i400.m_HighlightedTrigger = i401[1]
  i400.m_PressedTrigger = i401[2]
  i400.m_SelectedTrigger = i401[3]
  i400.m_DisabledTrigger = i401[4]
  return i400
}

Deserializers["BlockButtonPress"] = function (request, data, root) {
  var i402 = root || request.c( 'BlockButtonPress' )
  var i403 = data
  request.r(i403[0], i403[1], 0, i402, 'visual')
  var i405 = i403[2]
  var i404 = []
  for(var i = 0; i < i405.length; i += 2) {
  request.r(i405[i + 0], i405[i + 1], 2, i404, '')
  }
  i402.blockIcons = i404
  return i402
}

Deserializers["BlockTapGuide"] = function (request, data, root) {
  var i408 = root || request.c( 'BlockTapGuide' )
  var i409 = data
  request.r(i409[0], i409[1], 0, i408, 'hand')
  var i411 = i409[2]
  var i410 = []
  for(var i = 0; i < i411.length; i += 2) {
  request.r(i411[i + 0], i411[i + 1], 2, i410, '')
  }
  i408.portraitBlocks = i410
  var i413 = i409[3]
  var i412 = []
  for(var i = 0; i < i413.length; i += 2) {
  request.r(i413[i + 0], i413[i + 1], 2, i412, '')
  }
  i408.landscapeBlocks = i412
  return i408
}

Deserializers["GameController"] = function (request, data, root) {
  var i416 = root || request.c( 'GameController' )
  var i417 = data
  request.r(i417[0], i417[1], 0, i416, 'settings')
  request.r(i417[2], i417[3], 0, i416, 'build')
  request.r(i417[4], i417[5], 0, i416, 'xpBar')
  request.r(i417[6], i417[7], 0, i416, 'xpFill')
  request.r(i417[8], i417[9], 0, i416, 'xpGainTemplate')
  request.r(i417[10], i417[11], 0, i416, 'levelTwoLabel')
  var i419 = i417[12]
  var i418 = []
  for(var i = 0; i < i419.length; i += 2) {
  request.r(i419[i + 0], i419[i + 1], 2, i418, '')
  }
  i416.blockButtons = i418
  request.r(i417[13], i417[14], 0, i416, 'effectLayer')
  request.r(i417[15], i417[16], 0, i416, 'blockTemplate')
  request.r(i417[17], i417[18], 0, i416, 'sparkleTemplate')
  request.r(i417[19], i417[20], 0, i416, 'impactDotTemplate')
  request.r(i417[21], i417[22], 0, i416, 'impactBurstTemplate')
  request.r(i417[23], i417[24], 0, i416, 'nextBuildButton')
  request.r(i417[25], i417[26], 0, i416, 'tapToBuildPrompt')
  request.r(i417[27], i417[28], 0, i416, 'tapGuide')
  var i421 = i417[29]
  var i420 = []
  for(var i = 0; i < i421.length; i += 2) {
  request.r(i421[i + 0], i421[i + 1], 2, i420, '')
  }
  i416.clickSoundButtons = i420
  request.r(i417[30], i417[31], 0, i416, 'buttonClickSound')
  request.r(i417[32], i417[33], 0, i416, 'blockReceivedSound')
  request.r(i417[34], i417[35], 0, i416, 'buildCompleteSound')
  return i416
}

Deserializers["LayoutController"] = function (request, data, root) {
  var i424 = root || request.c( 'LayoutController' )
  var i425 = data
  request.r(i425[0], i425[1], 0, i424, 'content')
  var i427 = i425[2]
  var i426 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.GameObject')))
  for(var i = 0; i < i427.length; i += 2) {
  request.r(i427[i + 0], i427[i + 1], 1, i426, '')
  }
  i424.UIPor = i426
  var i429 = i425[3]
  var i428 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.GameObject')))
  for(var i = 0; i < i429.length; i += 2) {
  request.r(i429[i + 0], i429[i + 1], 1, i428, '')
  }
  i424.UILand = i428
  return i424
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i432 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i433 = data
  request.r(i433[0], i433[1], 0, i432, 'clip')
  request.r(i433[2], i433[3], 0, i432, 'outputAudioMixerGroup')
  i432.playOnAwake = !!i433[4]
  i432.loop = !!i433[5]
  i432.time = i433[6]
  i432.volume = i433[7]
  i432.pitch = i433[8]
  i432.enabled = !!i433[9]
  return i432
}

Deserializers["LunaController"] = function (request, data, root) {
  var i434 = root || request.c( 'LunaController' )
  var i435 = data
  i434.LimitTimePlay = !!i435[0]
  i434.TimePlay = i435[1]
  i434.CompleteCount = i435[2]
  i434.CountPlay = i435[3]
  request.r(i435[4], i435[5], 0, i434, 'BGM')
  i434.BGMVolume = i435[6]
  request.r(i435[7], i435[8], 0, i434, 'BGTexture')
  request.r(i435[9], i435[10], 0, i434, 'BuildTexture')
  i434.ShadowColor = new pc.Color(i435[11], i435[12], i435[13], i435[14])
  request.r(i435[15], i435[16], 0, i434, 'LogoTexture')
  request.r(i435[17], i435[18], 0, i434, 'bgmSource')
  request.r(i435[19], i435[20], 0, i434, 'BGImage')
  var i437 = i435[21]
  var i436 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.RawImage')))
  for(var i = 0; i < i437.length; i += 2) {
  request.r(i437[i + 0], i437[i + 1], 1, i436, '')
  }
  i434.logoImage = i436
  request.r(i435[22], i435[23], 0, i434, 'shadowImage')
  request.r(i435[24], i435[25], 0, i434, 'buildImage')
  request.r(i435[26], i435[27], 0, i434, 'endCard')
  var i439 = i435[28]
  var i438 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.Button')))
  for(var i = 0; i < i439.length; i += 2) {
  request.r(i439[i + 0], i439[i + 1], 1, i438, '')
  }
  i434.CTA = i438
  return i434
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i444 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i445 = data
  i444.ambientIntensity = i445[0]
  i444.reflectionIntensity = i445[1]
  i444.ambientMode = i445[2]
  i444.ambientLight = new pc.Color(i445[3], i445[4], i445[5], i445[6])
  i444.ambientSkyColor = new pc.Color(i445[7], i445[8], i445[9], i445[10])
  i444.ambientGroundColor = new pc.Color(i445[11], i445[12], i445[13], i445[14])
  i444.ambientEquatorColor = new pc.Color(i445[15], i445[16], i445[17], i445[18])
  i444.fogColor = new pc.Color(i445[19], i445[20], i445[21], i445[22])
  i444.fogEndDistance = i445[23]
  i444.fogStartDistance = i445[24]
  i444.fogDensity = i445[25]
  i444.fog = !!i445[26]
  request.r(i445[27], i445[28], 0, i444, 'skybox')
  i444.fogMode = i445[29]
  var i447 = i445[30]
  var i446 = []
  for(var i = 0; i < i447.length; i += 1) {
    i446.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i447[i + 0]) );
  }
  i444.lightmaps = i446
  i444.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i445[31], i444.lightProbes)
  i444.lightmapsMode = i445[32]
  i444.mixedBakeMode = i445[33]
  i444.environmentLightingMode = i445[34]
  i444.ambientProbe = new pc.SphericalHarmonicsL2(i445[35])
  request.r(i445[36], i445[37], 0, i444, 'customReflection')
  request.r(i445[38], i445[39], 0, i444, 'defaultReflection')
  i444.defaultReflectionMode = i445[40]
  i444.defaultReflectionResolution = i445[41]
  i444.sunLightObjectId = i445[42]
  i444.pixelLightCount = i445[43]
  i444.defaultReflectionHDR = !!i445[44]
  i444.hasLightDataAsset = !!i445[45]
  i444.hasManualGenerate = !!i445[46]
  return i444
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i450 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i451 = data
  request.r(i451[0], i451[1], 0, i450, 'lightmapColor')
  request.r(i451[2], i451[3], 0, i450, 'lightmapDirection')
  request.r(i451[4], i451[5], 0, i450, 'shadowMask')
  return i450
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i452 = root || new UnityEngine.LightProbes()
  var i453 = data
  return i452
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i460 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i461 = data
  var i463 = i461[0]
  var i462 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i463.length; i += 1) {
    i462.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i463[i + 0]));
  }
  i460.ShaderCompilationErrors = i462
  i460.name = i461[1]
  i460.guid = i461[2]
  var i465 = i461[3]
  var i464 = []
  for(var i = 0; i < i465.length; i += 1) {
    i464.push( i465[i + 0] );
  }
  i460.shaderDefinedKeywords = i464
  var i467 = i461[4]
  var i466 = []
  for(var i = 0; i < i467.length; i += 1) {
    i466.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i467[i + 0]) );
  }
  i460.passes = i466
  var i469 = i461[5]
  var i468 = []
  for(var i = 0; i < i469.length; i += 1) {
    i468.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i469[i + 0]) );
  }
  i460.usePasses = i468
  var i471 = i461[6]
  var i470 = []
  for(var i = 0; i < i471.length; i += 1) {
    i470.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i471[i + 0]) );
  }
  i460.defaultParameterValues = i470
  request.r(i461[7], i461[8], 0, i460, 'unityFallbackShader')
  i460.readDepth = !!i461[9]
  i460.hasDepthOnlyPass = !!i461[10]
  i460.isCreatedByShaderGraph = !!i461[11]
  i460.disableBatching = !!i461[12]
  i460.compiled = !!i461[13]
  return i460
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i474 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i475 = data
  i474.shaderName = i475[0]
  i474.errorMessage = i475[1]
  return i474
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i480 = root || new pc.UnityShaderPass()
  var i481 = data
  i480.id = i481[0]
  i480.subShaderIndex = i481[1]
  i480.name = i481[2]
  i480.passType = i481[3]
  i480.grabPassTextureName = i481[4]
  i480.usePass = !!i481[5]
  i480.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[6], i480.zTest)
  i480.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[7], i480.zWrite)
  i480.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[8], i480.culling)
  i480.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i481[9], i480.blending)
  i480.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i481[10], i480.alphaBlending)
  i480.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[11], i480.colorWriteMask)
  i480.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[12], i480.offsetUnits)
  i480.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[13], i480.offsetFactor)
  i480.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[14], i480.stencilRef)
  i480.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[15], i480.stencilReadMask)
  i480.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i481[16], i480.stencilWriteMask)
  i480.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i481[17], i480.stencilOp)
  i480.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i481[18], i480.stencilOpFront)
  i480.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i481[19], i480.stencilOpBack)
  var i483 = i481[20]
  var i482 = []
  for(var i = 0; i < i483.length; i += 1) {
    i482.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i483[i + 0]) );
  }
  i480.tags = i482
  var i485 = i481[21]
  var i484 = []
  for(var i = 0; i < i485.length; i += 1) {
    i484.push( i485[i + 0] );
  }
  i480.passDefinedKeywords = i484
  var i487 = i481[22]
  var i486 = []
  for(var i = 0; i < i487.length; i += 1) {
    i486.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i487[i + 0]) );
  }
  i480.passDefinedKeywordGroups = i486
  var i489 = i481[23]
  var i488 = []
  for(var i = 0; i < i489.length; i += 1) {
    i488.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i489[i + 0]) );
  }
  i480.variants = i488
  var i491 = i481[24]
  var i490 = []
  for(var i = 0; i < i491.length; i += 1) {
    i490.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i491[i + 0]) );
  }
  i480.excludedVariants = i490
  i480.hasDepthReader = !!i481[25]
  return i480
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i492 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i493 = data
  i492.val = i493[0]
  i492.name = i493[1]
  return i492
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i494 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i495 = data
  i494.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i495[0], i494.src)
  i494.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i495[1], i494.dst)
  i494.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i495[2], i494.op)
  return i494
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i496 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i497 = data
  i496.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i497[0], i496.pass)
  i496.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i497[1], i496.fail)
  i496.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i497[2], i496.zFail)
  i496.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i497[3], i496.comp)
  return i496
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i500 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i501 = data
  i500.name = i501[0]
  i500.value = i501[1]
  return i500
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i504 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i505 = data
  var i507 = i505[0]
  var i506 = []
  for(var i = 0; i < i507.length; i += 1) {
    i506.push( i507[i + 0] );
  }
  i504.keywords = i506
  i504.hasDiscard = !!i505[1]
  return i504
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i510 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i511 = data
  i510.passId = i511[0]
  i510.subShaderIndex = i511[1]
  var i513 = i511[2]
  var i512 = []
  for(var i = 0; i < i513.length; i += 1) {
    i512.push( i513[i + 0] );
  }
  i510.keywords = i512
  i510.vertexProgram = i511[3]
  i510.fragmentProgram = i511[4]
  i510.exportedForWebGl2 = !!i511[5]
  i510.readDepth = !!i511[6]
  return i510
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i516 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i517 = data
  request.r(i517[0], i517[1], 0, i516, 'shader')
  i516.pass = i517[2]
  return i516
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i520 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i521 = data
  i520.name = i521[0]
  i520.type = i521[1]
  i520.value = new pc.Vec4( i521[2], i521[3], i521[4], i521[5] )
  i520.textureValue = i521[6]
  i520.shaderPropertyFlag = i521[7]
  return i520
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i522 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i523 = data
  i522.name = i523[0]
  request.r(i523[1], i523[2], 0, i522, 'texture')
  i522.aabb = i523[3]
  i522.vertices = i523[4]
  i522.triangles = i523[5]
  i522.textureRect = UnityEngine.Rect.MinMaxRect(i523[6], i523[7], i523[8], i523[9])
  i522.packedRect = UnityEngine.Rect.MinMaxRect(i523[10], i523[11], i523[12], i523[13])
  i522.border = new pc.Vec4( i523[14], i523[15], i523[16], i523[17] )
  i522.transparency = i523[18]
  i522.bounds = i523[19]
  i522.pixelsPerUnit = i523[20]
  i522.textureWidth = i523[21]
  i522.textureHeight = i523[22]
  i522.nativeSize = new pc.Vec2( i523[23], i523[24] )
  i522.pivot = new pc.Vec2( i523[25], i523[26] )
  i522.textureRectOffset = new pc.Vec2( i523[27], i523[28] )
  return i522
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i524 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i525 = data
  i524.name = i525[0]
  return i524
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i526 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i527 = data
  i526.name = i527[0]
  i526.ascent = i527[1]
  i526.originalLineHeight = i527[2]
  i526.fontSize = i527[3]
  var i529 = i527[4]
  var i528 = []
  for(var i = 0; i < i529.length; i += 1) {
    i528.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i529[i + 0]) );
  }
  i526.characterInfo = i528
  request.r(i527[5], i527[6], 0, i526, 'texture')
  i526.originalFontSize = i527[7]
  return i526
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i532 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i533 = data
  i532.index = i533[0]
  i532.advance = i533[1]
  i532.bearing = i533[2]
  i532.glyphWidth = i533[3]
  i532.glyphHeight = i533[4]
  i532.minX = i533[5]
  i532.maxX = i533[6]
  i532.minY = i533[7]
  i532.maxY = i533[8]
  i532.uvBottomLeftX = i533[9]
  i532.uvBottomLeftY = i533[10]
  i532.uvBottomRightX = i533[11]
  i532.uvBottomRightY = i533[12]
  i532.uvTopLeftX = i533[13]
  i532.uvTopLeftY = i533[14]
  i532.uvTopRightX = i533[15]
  i532.uvTopRightY = i533[16]
  return i532
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i534 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i535 = data
  var i537 = i535[0]
  var i536 = []
  for(var i = 0; i < i537.length; i += 1) {
    i536.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i537[i + 0]) );
  }
  i534.files = i536
  i534.componentToPrefabIds = i535[1]
  return i534
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i540 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i541 = data
  i540.path = i541[0]
  request.r(i541[1], i541[2], 0, i540, 'unityObject')
  return i540
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i542 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i543 = data
  var i545 = i543[0]
  var i544 = []
  for(var i = 0; i < i545.length; i += 1) {
    i544.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i545[i + 0]) );
  }
  i542.scriptsExecutionOrder = i544
  var i547 = i543[1]
  var i546 = []
  for(var i = 0; i < i547.length; i += 1) {
    i546.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i547[i + 0]) );
  }
  i542.sortingLayers = i546
  var i549 = i543[2]
  var i548 = []
  for(var i = 0; i < i549.length; i += 1) {
    i548.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i549[i + 0]) );
  }
  i542.cullingLayers = i548
  i542.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i543[3], i542.timeSettings)
  i542.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i543[4], i542.physicsSettings)
  i542.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i543[5], i542.physics2DSettings)
  i542.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i543[6], i542.qualitySettings)
  i542.enableRealtimeShadows = !!i543[7]
  i542.enableAutoInstancing = !!i543[8]
  i542.enableStaticBatching = !!i543[9]
  i542.enableDynamicBatching = !!i543[10]
  i542.usePreservativeDynamicBatching = !!i543[11]
  i542.lightmapEncodingQuality = i543[12]
  i542.desiredColorSpace = i543[13]
  var i551 = i543[14]
  var i550 = []
  for(var i = 0; i < i551.length; i += 1) {
    i550.push( i551[i + 0] );
  }
  i542.allTags = i550
  return i542
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i554 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i555 = data
  i554.name = i555[0]
  i554.value = i555[1]
  return i554
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i558 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i559 = data
  i558.id = i559[0]
  i558.name = i559[1]
  i558.value = i559[2]
  return i558
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i562 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i563 = data
  i562.id = i563[0]
  i562.name = i563[1]
  return i562
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i564 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i565 = data
  i564.fixedDeltaTime = i565[0]
  i564.maximumDeltaTime = i565[1]
  i564.timeScale = i565[2]
  i564.maximumParticleTimestep = i565[3]
  return i564
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i566 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i567 = data
  i566.gravity = new pc.Vec3( i567[0], i567[1], i567[2] )
  i566.defaultSolverIterations = i567[3]
  i566.bounceThreshold = i567[4]
  i566.autoSyncTransforms = !!i567[5]
  i566.autoSimulation = !!i567[6]
  var i569 = i567[7]
  var i568 = []
  for(var i = 0; i < i569.length; i += 1) {
    i568.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i569[i + 0]) );
  }
  i566.collisionMatrix = i568
  return i566
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i572 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i573 = data
  i572.enabled = !!i573[0]
  i572.layerId = i573[1]
  i572.otherLayerId = i573[2]
  return i572
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i574 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i575 = data
  request.r(i575[0], i575[1], 0, i574, 'material')
  i574.gravity = new pc.Vec2( i575[2], i575[3] )
  i574.positionIterations = i575[4]
  i574.velocityIterations = i575[5]
  i574.velocityThreshold = i575[6]
  i574.maxLinearCorrection = i575[7]
  i574.maxAngularCorrection = i575[8]
  i574.maxTranslationSpeed = i575[9]
  i574.maxRotationSpeed = i575[10]
  i574.baumgarteScale = i575[11]
  i574.baumgarteTOIScale = i575[12]
  i574.timeToSleep = i575[13]
  i574.linearSleepTolerance = i575[14]
  i574.angularSleepTolerance = i575[15]
  i574.defaultContactOffset = i575[16]
  i574.autoSimulation = !!i575[17]
  i574.queriesHitTriggers = !!i575[18]
  i574.queriesStartInColliders = !!i575[19]
  i574.callbacksOnDisable = !!i575[20]
  i574.reuseCollisionCallbacks = !!i575[21]
  i574.autoSyncTransforms = !!i575[22]
  var i577 = i575[23]
  var i576 = []
  for(var i = 0; i < i577.length; i += 1) {
    i576.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i577[i + 0]) );
  }
  i574.collisionMatrix = i576
  return i574
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i580 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i581 = data
  i580.enabled = !!i581[0]
  i580.layerId = i581[1]
  i580.otherLayerId = i581[2]
  return i580
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i582 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i583 = data
  var i585 = i583[0]
  var i584 = []
  for(var i = 0; i < i585.length; i += 1) {
    i584.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i585[i + 0]) );
  }
  i582.qualityLevels = i584
  var i587 = i583[1]
  var i586 = []
  for(var i = 0; i < i587.length; i += 1) {
    i586.push( i587[i + 0] );
  }
  i582.names = i586
  i582.shadows = i583[2]
  i582.anisotropicFiltering = i583[3]
  i582.antiAliasing = i583[4]
  i582.lodBias = i583[5]
  i582.shadowCascades = i583[6]
  i582.shadowDistance = i583[7]
  i582.shadowmaskMode = i583[8]
  i582.shadowProjection = i583[9]
  i582.shadowResolution = i583[10]
  i582.softParticles = !!i583[11]
  i582.softVegetation = !!i583[12]
  i582.activeColorSpace = i583[13]
  i582.desiredColorSpace = i583[14]
  i582.masterTextureLimit = i583[15]
  i582.maxQueuedFrames = i583[16]
  i582.particleRaycastBudget = i583[17]
  i582.pixelLightCount = i583[18]
  i582.realtimeReflectionProbes = !!i583[19]
  i582.shadowCascade2Split = i583[20]
  i582.shadowCascade4Split = new pc.Vec3( i583[21], i583[22], i583[23] )
  i582.streamingMipmapsActive = !!i583[24]
  i582.vSyncCount = i583[25]
  i582.asyncUploadBufferSize = i583[26]
  i582.asyncUploadTimeSlice = i583[27]
  i582.billboardsFaceCameraPosition = !!i583[28]
  i582.shadowNearPlaneOffset = i583[29]
  i582.streamingMipmapsMemoryBudget = i583[30]
  i582.maximumLODLevel = i583[31]
  i582.streamingMipmapsAddAllCameras = !!i583[32]
  i582.streamingMipmapsMaxLevelReduction = i583[33]
  i582.streamingMipmapsRenderersPerFrame = i583[34]
  i582.resolutionScalingFixedDPIFactor = i583[35]
  i582.streamingMipmapsMaxFileIORequests = i583[36]
  i582.currentQualityLevel = i583[37]
  return i582
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i590 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i591 = data
  request.r(i591[0], i591[1], 0, i590, 'm_ObjectArgument')
  i590.m_ObjectArgumentAssemblyTypeName = i591[2]
  i590.m_IntArgument = i591[3]
  i590.m_FloatArgument = i591[4]
  i590.m_StringArgument = i591[5]
  i590.m_BoolArgument = !!i591[6]
  return i590
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37}}

Deserializers.requiredComponents = {"29":[30],"31":[30],"32":[30],"33":[30],"34":[30],"35":[30],"36":[37],"38":[1],"39":[40],"41":[40],"42":[40],"43":[40],"44":[40],"45":[40],"46":[47],"48":[47],"49":[47],"50":[47],"51":[47],"52":[47],"53":[47],"54":[47],"55":[47],"56":[47],"57":[47],"58":[47],"59":[47],"60":[1],"61":[62],"63":[64],"65":[64],"7":[6],"66":[67],"68":[1],"69":[70],"71":[6],"72":[10,6],"73":[62],"74":[10,6],"75":[6],"76":[6],"77":[62,6],"78":[6,10],"79":[80],"81":[80],"82":[80],"83":[6],"84":[6],"9":[7],"13":[10,6],"12":[6],"8":[7],"85":[6],"86":[6],"87":[6],"88":[6],"89":[6],"90":[6],"91":[6],"92":[6],"93":[6],"11":[10,6],"94":[6],"95":[6],"96":[6],"97":[6],"16":[10,6],"98":[6],"99":[4],"100":[4],"5":[4],"101":[4],"102":[1],"103":[1]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Camera","UnityEngine.AudioListener","UnityEngine.EventSystems.UIBehaviour","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.RectTransform","UnityEngine.Canvas","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UnityEngine.CanvasRenderer","UnityEngine.UI.RawImage","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.Image","UnityEngine.Sprite","UnityEngine.Material","UnityEngine.UI.Text","UnityEngine.Font","UnityEngine.UI.Button","UnityEngine.MonoBehaviour","BlockButtonPress","UnityEngine.Texture2D","BlockTapGuide","GameController","LunaController","UnityEngine.AudioSource","LayoutController","UnityEngine.GameObject","UnityEngine.AudioClip","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.CharacterJoint","UnityEngine.Rigidbody","UnityEngine.ConfigurableJoint","UnityEngine.ConstantForce","UnityEngine.FixedJoint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.MeshRenderer","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","UnityEngine.U2D.Animation.SpriteSkin","UnityEngine.SpriteRenderer","UnityEngine.U2D.PixelPerfectCamera","UnityEngine.U2D.SpriteShapeController","UnityEngine.U2D.SpriteShapeRenderer","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TextMeshProUGUI","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","Unity.VisualScripting.ScriptMachine","Unity.VisualScripting.StateMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.ContentSizeFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.Mask","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RectMask2D","UnityEngine.UI.ScrollRect","UnityEngine.UI.Scrollbar","UnityEngine.UI.Slider","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "6000.0.78f1";

Deserializers.productName = "PCL_V03";

Deserializers.lunaInitializationTime = "12/09/2026 10:50:35";

Deserializers.lunaDaysRunning = "1.0";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "C1_2612_TamNTM_PCL_V03_HoaiTT";

Deserializers.lunaAppID = "42554";

Deserializers.projectId = "c45caedec7e2b7843af0cfd5b13a5a16";

Deserializers.packagesInfo = "com.unity.timeline: 1.8.12\ncom.unity.ugui: 2.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "True";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1788";

Deserializers.runtimeAnalysisExcludedMethodsCount = "3301";

Deserializers.runtimeAnalysisExcludedModules = "physics3d, physics2d, particle-system, reflection, mecanim-wasm";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "False";

Deserializers.isLunaCompilerV2Used = "False";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "Android";

Deserializers.applicationIdentifier = "com.DefaultCompany.PCL_V03";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = false;

Deserializers.buildID = "0b92b6e1-2a31-4939-ae60-5609506e0541";

Deserializers.runtimeInitializeOnLoadInfos = [[["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["UnityEngine","U2D","Animation","GpuDeformationSystem","CreateFallbackBuffer"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

