var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i4290 = root || request.c( 'UnityEngine.JointSpring' )
  var i4291 = data
  i4290.spring = i4291[0]
  i4290.damper = i4291[1]
  i4290.targetPosition = i4291[2]
  return i4290
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i4292 = root || request.c( 'UnityEngine.JointMotor' )
  var i4293 = data
  i4292.m_TargetVelocity = i4293[0]
  i4292.m_Force = i4293[1]
  i4292.m_FreeSpin = i4293[2]
  return i4292
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i4294 = root || request.c( 'UnityEngine.JointLimits' )
  var i4295 = data
  i4294.m_Min = i4295[0]
  i4294.m_Max = i4295[1]
  i4294.m_Bounciness = i4295[2]
  i4294.m_BounceMinVelocity = i4295[3]
  i4294.m_ContactDistance = i4295[4]
  i4294.minBounce = i4295[5]
  i4294.maxBounce = i4295[6]
  return i4294
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i4296 = root || request.c( 'UnityEngine.JointDrive' )
  var i4297 = data
  i4296.m_PositionSpring = i4297[0]
  i4296.m_PositionDamper = i4297[1]
  i4296.m_MaximumForce = i4297[2]
  i4296.m_UseAcceleration = i4297[3]
  return i4296
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i4298 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i4299 = data
  i4298.m_Spring = i4299[0]
  i4298.m_Damper = i4299[1]
  return i4298
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i4300 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i4301 = data
  i4300.m_Limit = i4301[0]
  i4300.m_Bounciness = i4301[1]
  i4300.m_ContactDistance = i4301[2]
  return i4300
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i4302 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i4303 = data
  i4302.m_ExtremumSlip = i4303[0]
  i4302.m_ExtremumValue = i4303[1]
  i4302.m_AsymptoteSlip = i4303[2]
  i4302.m_AsymptoteValue = i4303[3]
  i4302.m_Stiffness = i4303[4]
  return i4302
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i4304 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i4305 = data
  i4304.m_LowerAngle = i4305[0]
  i4304.m_UpperAngle = i4305[1]
  return i4304
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i4306 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i4307 = data
  i4306.m_MotorSpeed = i4307[0]
  i4306.m_MaximumMotorTorque = i4307[1]
  return i4306
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i4308 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i4309 = data
  i4308.m_DampingRatio = i4309[0]
  i4308.m_Frequency = i4309[1]
  i4308.m_Angle = i4309[2]
  return i4308
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i4310 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i4311 = data
  i4310.m_LowerTranslation = i4311[0]
  i4310.m_UpperTranslation = i4311[1]
  return i4310
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i4312 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i4313 = data
  i4312.name = i4313[0]
  i4312.width = i4313[1]
  i4312.height = i4313[2]
  i4312.mipmapCount = i4313[3]
  i4312.anisoLevel = i4313[4]
  i4312.filterMode = i4313[5]
  i4312.hdr = !!i4313[6]
  i4312.format = i4313[7]
  i4312.wrapMode = i4313[8]
  i4312.alphaIsTransparency = !!i4313[9]
  i4312.alphaSource = i4313[10]
  i4312.graphicsFormat = i4313[11]
  i4312.sRGBTexture = !!i4313[12]
  i4312.desiredColorSpace = i4313[13]
  i4312.wrapU = i4313[14]
  i4312.wrapV = i4313[15]
  return i4312
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i4314 = root || new pc.UnityMaterial()
  var i4315 = data
  i4314.name = i4315[0]
  request.r(i4315[1], i4315[2], 0, i4314, 'shader')
  i4314.renderQueue = i4315[3]
  i4314.enableInstancing = !!i4315[4]
  var i4317 = i4315[5]
  var i4316 = []
  for(var i = 0; i < i4317.length; i += 1) {
    i4316.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i4317[i + 0]) );
  }
  i4314.floatParameters = i4316
  var i4319 = i4315[6]
  var i4318 = []
  for(var i = 0; i < i4319.length; i += 1) {
    i4318.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i4319[i + 0]) );
  }
  i4314.colorParameters = i4318
  var i4321 = i4315[7]
  var i4320 = []
  for(var i = 0; i < i4321.length; i += 1) {
    i4320.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i4321[i + 0]) );
  }
  i4314.vectorParameters = i4320
  var i4323 = i4315[8]
  var i4322 = []
  for(var i = 0; i < i4323.length; i += 1) {
    i4322.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i4323[i + 0]) );
  }
  i4314.textureParameters = i4322
  var i4325 = i4315[9]
  var i4324 = []
  for(var i = 0; i < i4325.length; i += 1) {
    i4324.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i4325[i + 0]) );
  }
  i4314.materialFlags = i4324
  return i4314
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i4328 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i4329 = data
  i4328.name = i4329[0]
  i4328.value = i4329[1]
  return i4328
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i4332 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i4333 = data
  i4332.name = i4333[0]
  i4332.value = new pc.Color(i4333[1], i4333[2], i4333[3], i4333[4])
  return i4332
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i4336 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i4337 = data
  i4336.name = i4337[0]
  i4336.value = new pc.Vec4( i4337[1], i4337[2], i4337[3], i4337[4] )
  return i4336
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i4340 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i4341 = data
  i4340.name = i4341[0]
  request.r(i4341[1], i4341[2], 0, i4340, 'value')
  return i4340
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i4344 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i4345 = data
  i4344.name = i4345[0]
  i4344.enabled = !!i4345[1]
  return i4344
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i4346 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i4347 = data
  i4346.position = new pc.Vec3( i4347[0], i4347[1], i4347[2] )
  i4346.scale = new pc.Vec3( i4347[3], i4347[4], i4347[5] )
  i4346.rotation = new pc.Quat(i4347[6], i4347[7], i4347[8], i4347[9])
  return i4346
}

Deserializers["Saeeh.EggHud"] = function (request, data, root) {
  var i4348 = root || request.c( 'Saeeh.EggHud' )
  var i4349 = data
  var i4351 = i4349[0]
  var i4350 = []
  for(var i = 0; i < i4351.length; i += 2) {
  request.r(i4351[i + 0], i4351[i + 1], 2, i4350, '')
  }
  i4348.pocketIcons = i4350
  request.r(i4349[1], i4349[2], 0, i4348, 'speed')
  request.r(i4349[3], i4349[4], 0, i4348, 'sun')
  request.r(i4349[5], i4349[6], 0, i4348, 'firstPocketIcon')
  request.r(i4349[7], i4349[8], 0, i4348, 'dropControl')
  request.r(i4349[9], i4349[10], 0, i4348, 'guideBanner')
  request.r(i4349[11], i4349[12], 0, i4348, 'tutorialRunBar')
  request.r(i4349[13], i4349[14], 0, i4348, 'dailyBadge')
  request.r(i4349[15], i4349[16], 0, i4348, 'phaseFrame')
  request.r(i4349[17], i4349[18], 0, i4348, 'tutorialHand')
  request.r(i4349[19], i4349[20], 0, i4348, 'bagPanel')
  request.r(i4349[21], i4349[22], 0, i4348, 'blockPanel')
  var i4353 = i4349[23]
  var i4352 = []
  for(var i = 0; i < i4353.length; i += 2) {
  request.r(i4353[i + 0], i4353[i + 1], 2, i4352, '')
  }
  i4348.tabFaces = i4352
  var i4355 = i4349[24]
  var i4354 = []
  for(var i = 0; i < i4355.length; i += 2) {
  request.r(i4355[i + 0], i4355[i + 1], 2, i4354, '')
  }
  i4348.tabLabels = i4354
  var i4357 = i4349[25]
  var i4356 = []
  for(var i = 0; i < i4357.length; i += 2) {
  request.r(i4357[i + 0], i4357[i + 1], 2, i4356, '')
  }
  i4348.slotDragEvents = i4356
  request.r(i4349[26], i4349[27], 0, i4348, 'cardPrefab')
  request.r(i4349[28], i4349[29], 0, i4348, 'bagScroll')
  request.r(i4349[30], i4349[31], 0, i4348, 'dragPreview')
  request.r(i4349[32], i4349[33], 0, i4348, 'endWallLogo')
  request.r(i4349[34], i4349[35], 0, i4348, 'endWallTitle')
  request.r(i4349[36], i4349[37], 0, i4348, 'popupOpenClip')
  request.r(i4349[38], i4349[39], 0, i4348, 'popupAudio')
  var i4359 = i4349[40]
  var i4358 = []
  for(var i = 0; i < i4359.length; i += 1) {
    i4358.push( request.d('Saeeh.EggHud+PopupBinding', i4359[i + 0]) );
  }
  i4348.popupBindings = i4358
  request.r(i4349[41], i4349[42], 0, i4348, 'playworks')
  request.r(i4349[43], i4349[44], 0, i4348, 'root')
  request.r(i4349[45], i4349[46], 0, i4348, 'stats')
  request.r(i4349[47], i4349[48], 0, i4348, 'phase')
  request.r(i4349[49], i4349[50], 0, i4348, 'notice')
  request.r(i4349[51], i4349[52], 0, i4348, 'guide')
  request.r(i4349[53], i4349[54], 0, i4348, 'holdBar')
  var i4361 = i4349[55]
  var i4360 = []
  for(var i = 0; i < i4361.length; i += 2) {
  request.r(i4361[i + 0], i4361[i + 1], 2, i4360, '')
  }
  i4348.hudButtons = i4360
  request.r(i4349[56], i4349[57], 0, i4348, 'stick')
  request.r(i4349[58], i4349[59], 0, i4348, 'interact')
  request.r(i4349[60], i4349[61], 0, i4348, 'lookArea')
  request.r(i4349[62], i4349[63], 0, i4348, 'chaseWarning')
  request.r(i4349[64], i4349[65], 0, i4348, 'chaseVignette')
  request.r(i4349[66], i4349[67], 0, i4348, 'runTitleFill')
  request.r(i4349[68], i4349[69], 0, i4348, 'chaseMusic')
  var i4363 = i4349[70]
  var i4362 = []
  for(var i = 0; i < i4363.length; i += 2) {
  request.r(i4363[i + 0], i4363[i + 1], 2, i4362, '')
  }
  i4348.bagTabs = i4362
  return i4348
}

Deserializers["Saeeh.EggHud+PopupBinding"] = function (request, data, root) {
  var i4372 = root || request.c( 'Saeeh.EggHud+PopupBinding' )
  var i4373 = data
  i4372.key = i4373[0]
  request.r(i4373[1], i4373[2], 0, i4372, 'panel')
  request.r(i4373[3], i4373[4], 0, i4372, 'background')
  request.r(i4373[5], i4373[6], 0, i4372, 'close')
  return i4372
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i4376 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i4377 = data
  request.r(i4377[0], i4377[1], 0, i4376, 'clip')
  request.r(i4377[2], i4377[3], 0, i4376, 'outputAudioMixerGroup')
  i4376.playOnAwake = !!i4377[4]
  i4376.loop = !!i4377[5]
  i4376.time = i4377[6]
  i4376.volume = i4377[7]
  i4376.pitch = i4377[8]
  i4376.enabled = !!i4377[9]
  return i4376
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i4378 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i4379 = data
  i4378.pivot = new pc.Vec2( i4379[0], i4379[1] )
  i4378.anchorMin = new pc.Vec2( i4379[2], i4379[3] )
  i4378.anchorMax = new pc.Vec2( i4379[4], i4379[5] )
  i4378.sizeDelta = new pc.Vec2( i4379[6], i4379[7] )
  i4378.anchoredPosition3D = new pc.Vec3( i4379[8], i4379[9], i4379[10] )
  i4378.rotation = new pc.Quat(i4379[11], i4379[12], i4379[13], i4379[14])
  i4378.scale = new pc.Vec3( i4379[15], i4379[16], i4379[17] )
  return i4378
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i4380 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i4381 = data
  i4380.planeDistance = i4381[0]
  i4380.referencePixelsPerUnit = i4381[1]
  i4380.isFallbackOverlay = !!i4381[2]
  i4380.renderMode = i4381[3]
  i4380.renderOrder = i4381[4]
  i4380.sortingLayerName = i4381[5]
  i4380.sortingOrder = i4381[6]
  i4380.scaleFactor = i4381[7]
  request.r(i4381[8], i4381[9], 0, i4380, 'worldCamera')
  i4380.overrideSorting = !!i4381[10]
  i4380.pixelPerfect = !!i4381[11]
  i4380.targetDisplay = i4381[12]
  i4380.overridePixelPerfect = !!i4381[13]
  i4380.enabled = !!i4381[14]
  return i4380
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i4382 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i4383 = data
  i4382.m_UiScaleMode = i4383[0]
  i4382.m_ReferencePixelsPerUnit = i4383[1]
  i4382.m_ScaleFactor = i4383[2]
  i4382.m_ReferenceResolution = new pc.Vec2( i4383[3], i4383[4] )
  i4382.m_ScreenMatchMode = i4383[5]
  i4382.m_MatchWidthOrHeight = i4383[6]
  i4382.m_PhysicalUnit = i4383[7]
  i4382.m_FallbackScreenDPI = i4383[8]
  i4382.m_DefaultSpriteDPI = i4383[9]
  i4382.m_DynamicPixelsPerUnit = i4383[10]
  i4382.m_PresetInfoIsWorld = !!i4383[11]
  return i4382
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i4384 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i4385 = data
  i4384.m_IgnoreReversedGraphics = !!i4385[0]
  i4384.m_BlockingObjects = i4385[1]
  i4384.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i4385[2] )
  return i4384
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i4386 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i4387 = data
  i4386.cullTransparentMesh = !!i4387[0]
  return i4386
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i4388 = root || request.c( 'UnityEngine.UI.Image' )
  var i4389 = data
  request.r(i4389[0], i4389[1], 0, i4388, 'm_Sprite')
  i4388.m_Type = i4389[2]
  i4388.m_PreserveAspect = !!i4389[3]
  i4388.m_FillCenter = !!i4389[4]
  i4388.m_FillMethod = i4389[5]
  i4388.m_FillAmount = i4389[6]
  i4388.m_FillClockwise = !!i4389[7]
  i4388.m_FillOrigin = i4389[8]
  i4388.m_UseSpriteMesh = !!i4389[9]
  i4388.m_PixelsPerUnitMultiplier = i4389[10]
  request.r(i4389[11], i4389[12], 0, i4388, 'm_Material')
  i4388.m_Maskable = !!i4389[13]
  i4388.m_Color = new pc.Color(i4389[14], i4389[15], i4389[16], i4389[17])
  i4388.m_RaycastTarget = !!i4389[18]
  i4388.m_RaycastPadding = new pc.Vec4( i4389[19], i4389[20], i4389[21], i4389[22] )
  return i4388
}

Deserializers["PortableLookArea"] = function (request, data, root) {
  var i4390 = root || request.c( 'PortableLookArea' )
  var i4391 = data
  i4390.sensitivity = i4391[0]
  i4390.rightHalfOnly = !!i4391[1]
  return i4390
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i4392 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i4393 = data
  i4392.name = i4393[0]
  i4392.tagId = i4393[1]
  i4392.enabled = !!i4393[2]
  i4392.isStatic = !!i4393[3]
  i4392.layer = i4393[4]
  return i4392
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i4394 = root || request.c( 'UnityEngine.UI.Button' )
  var i4395 = data
  i4394.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i4395[0], i4394.m_OnClick)
  i4394.m_Navigation = request.d('UnityEngine.UI.Navigation', i4395[1], i4394.m_Navigation)
  i4394.m_Transition = i4395[2]
  i4394.m_Colors = request.d('UnityEngine.UI.ColorBlock', i4395[3], i4394.m_Colors)
  i4394.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i4395[4], i4394.m_SpriteState)
  i4394.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i4395[5], i4394.m_AnimationTriggers)
  i4394.m_Interactable = !!i4395[6]
  request.r(i4395[7], i4395[8], 0, i4394, 'm_TargetGraphic')
  return i4394
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i4396 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i4397 = data
  i4396.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4397[0], i4396.m_PersistentCalls)
  return i4396
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i4398 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i4399 = data
  var i4401 = i4399[0]
  var i4400 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i4401.length; i += 1) {
    i4400.add(request.d('UnityEngine.Events.PersistentCall', i4401[i + 0]));
  }
  i4398.m_Calls = i4400
  return i4398
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i4404 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i4405 = data
  request.r(i4405[0], i4405[1], 0, i4404, 'm_Target')
  i4404.m_TargetAssemblyTypeName = i4405[2]
  i4404.m_MethodName = i4405[3]
  i4404.m_Mode = i4405[4]
  i4404.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i4405[5], i4404.m_Arguments)
  i4404.m_CallState = i4405[6]
  return i4404
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i4406 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i4407 = data
  i4406.m_Mode = i4407[0]
  i4406.m_WrapAround = !!i4407[1]
  request.r(i4407[2], i4407[3], 0, i4406, 'm_SelectOnUp')
  request.r(i4407[4], i4407[5], 0, i4406, 'm_SelectOnDown')
  request.r(i4407[6], i4407[7], 0, i4406, 'm_SelectOnLeft')
  request.r(i4407[8], i4407[9], 0, i4406, 'm_SelectOnRight')
  return i4406
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i4408 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i4409 = data
  i4408.m_NormalColor = new pc.Color(i4409[0], i4409[1], i4409[2], i4409[3])
  i4408.m_HighlightedColor = new pc.Color(i4409[4], i4409[5], i4409[6], i4409[7])
  i4408.m_PressedColor = new pc.Color(i4409[8], i4409[9], i4409[10], i4409[11])
  i4408.m_SelectedColor = new pc.Color(i4409[12], i4409[13], i4409[14], i4409[15])
  i4408.m_DisabledColor = new pc.Color(i4409[16], i4409[17], i4409[18], i4409[19])
  i4408.m_ColorMultiplier = i4409[20]
  i4408.m_FadeDuration = i4409[21]
  return i4408
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i4410 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i4411 = data
  request.r(i4411[0], i4411[1], 0, i4410, 'm_HighlightedSprite')
  request.r(i4411[2], i4411[3], 0, i4410, 'm_PressedSprite')
  request.r(i4411[4], i4411[5], 0, i4410, 'm_SelectedSprite')
  request.r(i4411[6], i4411[7], 0, i4410, 'm_DisabledSprite')
  return i4410
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i4412 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i4413 = data
  i4412.m_NormalTrigger = i4413[0]
  i4412.m_HighlightedTrigger = i4413[1]
  i4412.m_PressedTrigger = i4413[2]
  i4412.m_SelectedTrigger = i4413[3]
  i4412.m_DisabledTrigger = i4413[4]
  return i4412
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i4414 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i4415 = data
  i4414.m_hasFontAssetChanged = !!i4415[0]
  request.r(i4415[1], i4415[2], 0, i4414, 'm_baseMaterial')
  i4414.m_maskOffset = new pc.Vec4( i4415[3], i4415[4], i4415[5], i4415[6] )
  i4414.m_text = i4415[7]
  i4414.m_isRightToLeft = !!i4415[8]
  request.r(i4415[9], i4415[10], 0, i4414, 'm_fontAsset')
  request.r(i4415[11], i4415[12], 0, i4414, 'm_sharedMaterial')
  var i4417 = i4415[13]
  var i4416 = []
  for(var i = 0; i < i4417.length; i += 2) {
  request.r(i4417[i + 0], i4417[i + 1], 2, i4416, '')
  }
  i4414.m_fontSharedMaterials = i4416
  request.r(i4415[14], i4415[15], 0, i4414, 'm_fontMaterial')
  var i4419 = i4415[16]
  var i4418 = []
  for(var i = 0; i < i4419.length; i += 2) {
  request.r(i4419[i + 0], i4419[i + 1], 2, i4418, '')
  }
  i4414.m_fontMaterials = i4418
  i4414.m_fontColor32 = UnityEngine.Color32.ConstructColor(i4415[17], i4415[18], i4415[19], i4415[20])
  i4414.m_fontColor = new pc.Color(i4415[21], i4415[22], i4415[23], i4415[24])
  i4414.m_enableVertexGradient = !!i4415[25]
  i4414.m_colorMode = i4415[26]
  i4414.m_fontColorGradient = request.d('TMPro.VertexGradient', i4415[27], i4414.m_fontColorGradient)
  request.r(i4415[28], i4415[29], 0, i4414, 'm_fontColorGradientPreset')
  request.r(i4415[30], i4415[31], 0, i4414, 'm_spriteAsset')
  i4414.m_tintAllSprites = !!i4415[32]
  request.r(i4415[33], i4415[34], 0, i4414, 'm_StyleSheet')
  i4414.m_TextStyleHashCode = i4415[35]
  i4414.m_overrideHtmlColors = !!i4415[36]
  i4414.m_faceColor = UnityEngine.Color32.ConstructColor(i4415[37], i4415[38], i4415[39], i4415[40])
  i4414.m_fontSize = i4415[41]
  i4414.m_fontSizeBase = i4415[42]
  i4414.m_fontWeight = i4415[43]
  i4414.m_enableAutoSizing = !!i4415[44]
  i4414.m_fontSizeMin = i4415[45]
  i4414.m_fontSizeMax = i4415[46]
  i4414.m_fontStyle = i4415[47]
  i4414.m_HorizontalAlignment = i4415[48]
  i4414.m_VerticalAlignment = i4415[49]
  i4414.m_textAlignment = i4415[50]
  i4414.m_characterSpacing = i4415[51]
  i4414.m_characterHorizontalScale = i4415[52]
  i4414.m_wordSpacing = i4415[53]
  i4414.m_lineSpacing = i4415[54]
  i4414.m_lineSpacingMax = i4415[55]
  i4414.m_paragraphSpacing = i4415[56]
  i4414.m_charWidthMaxAdj = i4415[57]
  i4414.m_TextWrappingMode = i4415[58]
  i4414.m_wordWrappingRatios = i4415[59]
  i4414.m_overflowMode = i4415[60]
  request.r(i4415[61], i4415[62], 0, i4414, 'm_linkedTextComponent')
  request.r(i4415[63], i4415[64], 0, i4414, 'parentLinkedComponent')
  i4414.m_enableKerning = !!i4415[65]
  var i4421 = i4415[66]
  var i4420 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i4421.length; i += 1) {
    i4420.add(i4421[i + 0]);
  }
  i4414.m_ActiveFontFeatures = i4420
  i4414.m_enableExtraPadding = !!i4415[67]
  i4414.checkPaddingRequired = !!i4415[68]
  i4414.m_isRichText = !!i4415[69]
  i4414.m_parseCtrlCharacters = !!i4415[70]
  i4414.m_isOrthographic = !!i4415[71]
  i4414.m_isCullingEnabled = !!i4415[72]
  i4414.m_horizontalMapping = i4415[73]
  i4414.m_verticalMapping = i4415[74]
  i4414.m_uvLineOffset = i4415[75]
  i4414.m_geometrySortingOrder = i4415[76]
  i4414.m_IsTextObjectScaleStatic = !!i4415[77]
  i4414.m_VertexBufferAutoSizeReduction = !!i4415[78]
  i4414.m_useMaxVisibleDescender = !!i4415[79]
  i4414.m_pageToDisplay = i4415[80]
  i4414.m_margin = new pc.Vec4( i4415[81], i4415[82], i4415[83], i4415[84] )
  i4414.m_isUsingLegacyAnimationComponent = !!i4415[85]
  i4414.m_isVolumetricText = !!i4415[86]
  request.r(i4415[87], i4415[88], 0, i4414, 'm_Material')
  i4414.m_EmojiFallbackSupport = !!i4415[89]
  i4414.m_Maskable = !!i4415[90]
  i4414.m_Color = new pc.Color(i4415[91], i4415[92], i4415[93], i4415[94])
  i4414.m_RaycastTarget = !!i4415[95]
  i4414.m_RaycastPadding = new pc.Vec4( i4415[96], i4415[97], i4415[98], i4415[99] )
  return i4414
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i4424 = root || request.c( 'TMPro.VertexGradient' )
  var i4425 = data
  i4424.topLeft = new pc.Color(i4425[0], i4425[1], i4425[2], i4425[3])
  i4424.topRight = new pc.Color(i4425[4], i4425[5], i4425[6], i4425[7])
  i4424.bottomLeft = new pc.Color(i4425[8], i4425[9], i4425[10], i4425[11])
  i4424.bottomRight = new pc.Color(i4425[12], i4425[13], i4425[14], i4425[15])
  return i4424
}

Deserializers["Saeeh.VirtualStick"] = function (request, data, root) {
  var i4428 = root || request.c( 'Saeeh.VirtualStick' )
  var i4429 = data
  request.r(i4429[0], i4429[1], 0, i4428, 'knob')
  return i4428
}

Deserializers["LookAreaPassthrough"] = function (request, data, root) {
  var i4430 = root || request.c( 'LookAreaPassthrough' )
  var i4431 = data
  request.r(i4431[0], i4431[1], 0, i4430, 'lookArea')
  return i4430
}

Deserializers["Saeeh.HoldButton"] = function (request, data, root) {
  var i4432 = root || request.c( 'Saeeh.HoldButton' )
  var i4433 = data
  i4432.Held = !!i4433[0]
  return i4432
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i4434 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i4435 = data
  request.r(i4435[0], i4435[1], 0, i4434, 'm_Texture')
  i4434.m_UVRect = UnityEngine.Rect.MinMaxRect(i4435[2], i4435[3], i4435[4], i4435[5])
  request.r(i4435[6], i4435[7], 0, i4434, 'm_Material')
  i4434.m_Maskable = !!i4435[8]
  i4434.m_Color = new pc.Color(i4435[9], i4435[10], i4435[11], i4435[12])
  i4434.m_RaycastTarget = !!i4435[13]
  i4434.m_RaycastPadding = new pc.Vec4( i4435[14], i4435[15], i4435[16], i4435[17] )
  return i4434
}

Deserializers["Saeeh.InventoryTabButton"] = function (request, data, root) {
  var i4436 = root || request.c( 'Saeeh.InventoryTabButton' )
  var i4437 = data
  request.r(i4437[0], i4437[1], 0, i4436, 'highlight')
  i4436.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i4437[2], i4436.m_OnClick)
  i4436.m_Navigation = request.d('UnityEngine.UI.Navigation', i4437[3], i4436.m_Navigation)
  i4436.m_Transition = i4437[4]
  i4436.m_Colors = request.d('UnityEngine.UI.ColorBlock', i4437[5], i4436.m_Colors)
  i4436.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i4437[6], i4436.m_SpriteState)
  i4436.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i4437[7], i4436.m_AnimationTriggers)
  i4436.m_Interactable = !!i4437[8]
  request.r(i4437[9], i4437[10], 0, i4436, 'm_TargetGraphic')
  return i4436
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i4438 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i4439 = data
  request.r(i4439[0], i4439[1], 0, i4438, 'm_Content')
  i4438.m_Horizontal = !!i4439[2]
  i4438.m_Vertical = !!i4439[3]
  i4438.m_MovementType = i4439[4]
  i4438.m_Elasticity = i4439[5]
  i4438.m_Inertia = !!i4439[6]
  i4438.m_DecelerationRate = i4439[7]
  i4438.m_ScrollSensitivity = i4439[8]
  request.r(i4439[9], i4439[10], 0, i4438, 'm_Viewport')
  request.r(i4439[11], i4439[12], 0, i4438, 'm_HorizontalScrollbar')
  request.r(i4439[13], i4439[14], 0, i4438, 'm_VerticalScrollbar')
  i4438.m_HorizontalScrollbarVisibility = i4439[15]
  i4438.m_VerticalScrollbarVisibility = i4439[16]
  i4438.m_HorizontalScrollbarSpacing = i4439[17]
  i4438.m_VerticalScrollbarSpacing = i4439[18]
  i4438.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i4439[19], i4438.m_OnValueChanged)
  return i4438
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i4440 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i4441 = data
  i4440.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4441[0], i4440.m_PersistentCalls)
  return i4440
}

Deserializers["UnityEngine.UI.RectMask2D"] = function (request, data, root) {
  var i4442 = root || request.c( 'UnityEngine.UI.RectMask2D' )
  var i4443 = data
  i4442.m_Padding = new pc.Vec4( i4443[0], i4443[1], i4443[2], i4443[3] )
  i4442.m_Softness = new pc.Vec2( i4443[4], i4443[5] )
  return i4442
}

Deserializers["UnityEngine.UI.GridLayoutGroup"] = function (request, data, root) {
  var i4444 = root || request.c( 'UnityEngine.UI.GridLayoutGroup' )
  var i4445 = data
  i4444.m_StartCorner = i4445[0]
  i4444.m_StartAxis = i4445[1]
  i4444.m_CellSize = new pc.Vec2( i4445[2], i4445[3] )
  i4444.m_Spacing = new pc.Vec2( i4445[4], i4445[5] )
  i4444.m_Constraint = i4445[6]
  i4444.m_ConstraintCount = i4445[7]
  i4444.m_Padding = UnityEngine.RectOffset.FromPaddings(i4445[8], i4445[9], i4445[10], i4445[11])
  i4444.m_ChildAlignment = i4445[12]
  return i4444
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i4446 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i4447 = data
  i4446.m_HorizontalFit = i4447[0]
  i4446.m_VerticalFit = i4447[1]
  return i4446
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i4448 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i4449 = data
  request.r(i4449[0], i4449[1], 0, i4448, 'm_HandleRect')
  i4448.m_Direction = i4449[2]
  i4448.m_Value = i4449[3]
  i4448.m_Size = i4449[4]
  i4448.m_NumberOfSteps = i4449[5]
  i4448.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i4449[6], i4448.m_OnValueChanged)
  i4448.m_Navigation = request.d('UnityEngine.UI.Navigation', i4449[7], i4448.m_Navigation)
  i4448.m_Transition = i4449[8]
  i4448.m_Colors = request.d('UnityEngine.UI.ColorBlock', i4449[9], i4448.m_Colors)
  i4448.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i4449[10], i4448.m_SpriteState)
  i4448.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i4449[11], i4448.m_AnimationTriggers)
  i4448.m_Interactable = !!i4449[12]
  request.r(i4449[13], i4449[14], 0, i4448, 'm_TargetGraphic')
  return i4448
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i4450 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i4451 = data
  i4450.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4451[0], i4450.m_PersistentCalls)
  return i4450
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i4452 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i4453 = data
  i4452.m_Alpha = i4453[0]
  i4452.m_Interactable = !!i4453[1]
  i4452.m_BlocksRaycasts = !!i4453[2]
  i4452.m_IgnoreParentGroups = !!i4453[3]
  i4452.enabled = !!i4453[4]
  return i4452
}

Deserializers["UnityEngine.EventSystems.EventTrigger"] = function (request, data, root) {
  var i4454 = root || request.c( 'UnityEngine.EventSystems.EventTrigger' )
  var i4455 = data
  var i4457 = i4455[0]
  var i4456 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.EventSystems.EventTrigger+Entry')))
  for(var i = 0; i < i4457.length; i += 1) {
    i4456.add(request.d('UnityEngine.EventSystems.EventTrigger+Entry', i4457[i + 0]));
  }
  i4454.m_Delegates = i4456
  return i4454
}

Deserializers["UnityEngine.EventSystems.EventTrigger+Entry"] = function (request, data, root) {
  var i4460 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+Entry' )
  var i4461 = data
  i4460.eventID = i4461[0]
  i4460.callback = request.d('UnityEngine.EventSystems.EventTrigger+TriggerEvent', i4461[1], i4460.callback)
  return i4460
}

Deserializers["Saeeh.PlayNowPulse"] = function (request, data, root) {
  var i4462 = root || request.c( 'Saeeh.PlayNowPulse' )
  var i4463 = data
  return i4462
}

Deserializers["UnityEngine.UI.Slider"] = function (request, data, root) {
  var i4464 = root || request.c( 'UnityEngine.UI.Slider' )
  var i4465 = data
  request.r(i4465[0], i4465[1], 0, i4464, 'm_FillRect')
  request.r(i4465[2], i4465[3], 0, i4464, 'm_HandleRect')
  i4464.m_Direction = i4465[4]
  i4464.m_MinValue = i4465[5]
  i4464.m_MaxValue = i4465[6]
  i4464.m_WholeNumbers = !!i4465[7]
  i4464.m_Value = i4465[8]
  i4464.m_OnValueChanged = request.d('UnityEngine.UI.Slider+SliderEvent', i4465[9], i4464.m_OnValueChanged)
  i4464.m_Navigation = request.d('UnityEngine.UI.Navigation', i4465[10], i4464.m_Navigation)
  i4464.m_Transition = i4465[11]
  i4464.m_Colors = request.d('UnityEngine.UI.ColorBlock', i4465[12], i4464.m_Colors)
  i4464.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i4465[13], i4464.m_SpriteState)
  i4464.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i4465[14], i4464.m_AnimationTriggers)
  i4464.m_Interactable = !!i4465[15]
  request.r(i4465[16], i4465[17], 0, i4464, 'm_TargetGraphic')
  return i4464
}

Deserializers["UnityEngine.UI.Slider+SliderEvent"] = function (request, data, root) {
  var i4466 = root || request.c( 'UnityEngine.UI.Slider+SliderEvent' )
  var i4467 = data
  i4466.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4467[0], i4466.m_PersistentCalls)
  return i4466
}

Deserializers["Saeeh.BagCardView"] = function (request, data, root) {
  var i4468 = root || request.c( 'Saeeh.BagCardView' )
  var i4469 = data
  request.r(i4469[0], i4469[1], 0, i4468, 'icon')
  request.r(i4469[2], i4469[3], 0, i4468, 'itemName')
  request.r(i4469[4], i4469[5], 0, i4468, 'weight')
  request.r(i4469[6], i4469[7], 0, i4468, 'button')
  request.r(i4469[8], i4469[9], 0, i4468, 'dragEvents')
  return i4468
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i4470 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i4471 = data
  i4470.name = i4471[0]
  i4470.halfPrecision = !!i4471[1]
  i4470.useSimplification = !!i4471[2]
  i4470.useUInt32IndexFormat = !!i4471[3]
  i4470.vertexCount = i4471[4]
  i4470.aabb = i4471[5]
  var i4473 = i4471[6]
  var i4472 = []
  for(var i = 0; i < i4473.length; i += 1) {
    i4472.push( !!i4473[i + 0] );
  }
  i4470.streams = i4472
  i4470.vertices = i4471[7]
  var i4475 = i4471[8]
  var i4474 = []
  for(var i = 0; i < i4475.length; i += 1) {
    i4474.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i4475[i + 0]) );
  }
  i4470.subMeshes = i4474
  var i4477 = i4471[9]
  var i4476 = []
  for(var i = 0; i < i4477.length; i += 16) {
    i4476.push( new pc.Mat4().setData(i4477[i + 0], i4477[i + 1], i4477[i + 2], i4477[i + 3],  i4477[i + 4], i4477[i + 5], i4477[i + 6], i4477[i + 7],  i4477[i + 8], i4477[i + 9], i4477[i + 10], i4477[i + 11],  i4477[i + 12], i4477[i + 13], i4477[i + 14], i4477[i + 15]) );
  }
  i4470.bindposes = i4476
  var i4479 = i4471[10]
  var i4478 = []
  for(var i = 0; i < i4479.length; i += 1) {
    i4478.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i4479[i + 0]) );
  }
  i4470.blendShapes = i4478
  return i4470
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i4484 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i4485 = data
  i4484.triangles = i4485[0]
  return i4484
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i4490 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i4491 = data
  i4490.name = i4491[0]
  var i4493 = i4491[1]
  var i4492 = []
  for(var i = 0; i < i4493.length; i += 1) {
    i4492.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i4493[i + 0]) );
  }
  i4490.frames = i4492
  return i4490
}

Deserializers["Saeeh.ModelView"] = function (request, data, root) {
  var i4494 = root || request.c( 'Saeeh.ModelView' )
  var i4495 = data
  var i4497 = i4495[0]
  var i4496 = []
  for(var i = 0; i < i4497.length; i += 2) {
  request.r(i4497[i + 0], i4497[i + 1], 2, i4496, '')
  }
  i4494.meshes = i4496
  var i4499 = i4495[1]
  var i4498 = []
  for(var i = 0; i < i4499.length; i += 2) {
  request.r(i4499[i + 0], i4499[i + 1], 2, i4498, '')
  }
  i4494.colliders = i4498
  var i4501 = i4495[2]
  var i4500 = []
  for(var i = 0; i < i4501.length; i += 2) {
  request.r(i4501[i + 0], i4501[i + 1], 2, i4500, '')
  }
  i4494.bodies = i4500
  request.r(i4495[3], i4495[4], 0, i4494, 'animator')
  request.r(i4495[5], i4495[6], 0, i4494, 'weaponHand')
  request.r(i4495[7], i4495[8], 0, i4494, 'leftHand')
  var i4503 = i4495[9]
  var i4502 = []
  for(var i = 0; i < i4503.length; i += 2) {
  request.r(i4503[i + 0], i4503[i + 1], 2, i4502, '')
  }
  i4494.trails = i4502
  request.r(i4495[10], i4495[11], 0, i4494, 'knockdownRecording')
  var i4505 = i4495[12]
  var i4504 = []
  for(var i = 0; i < i4505.length; i += 2) {
  request.r(i4505[i + 0], i4505[i + 1], 2, i4504, '')
  }
  i4494.knockdownBones = i4504
  return i4494
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i4516 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i4517 = data
  request.r(i4517[0], i4517[1], 0, i4516, 'animatorController')
  request.r(i4517[2], i4517[3], 0, i4516, 'avatar')
  i4516.updateMode = i4517[4]
  i4516.hasTransformHierarchy = !!i4517[5]
  i4516.applyRootMotion = !!i4517[6]
  var i4519 = i4517[7]
  var i4518 = []
  for(var i = 0; i < i4519.length; i += 2) {
  request.r(i4519[i + 0], i4519[i + 1], 2, i4518, '')
  }
  i4516.humanBones = i4518
  i4516.enabled = !!i4517[8]
  return i4516
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i4520 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i4521 = data
  request.r(i4521[0], i4521[1], 0, i4520, 'sharedMesh')
  var i4523 = i4521[2]
  var i4522 = []
  for(var i = 0; i < i4523.length; i += 2) {
  request.r(i4523[i + 0], i4523[i + 1], 2, i4522, '')
  }
  i4520.bones = i4522
  i4520.updateWhenOffscreen = !!i4521[3]
  i4520.localBounds = i4521[4]
  request.r(i4521[5], i4521[6], 0, i4520, 'rootBone')
  var i4525 = i4521[7]
  var i4524 = []
  for(var i = 0; i < i4525.length; i += 1) {
    i4524.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i4525[i + 0]) );
  }
  i4520.blendShapesWeights = i4524
  i4520.enabled = !!i4521[8]
  request.r(i4521[9], i4521[10], 0, i4520, 'sharedMaterial')
  var i4527 = i4521[11]
  var i4526 = []
  for(var i = 0; i < i4527.length; i += 2) {
  request.r(i4527[i + 0], i4527[i + 1], 2, i4526, '')
  }
  i4520.sharedMaterials = i4526
  i4520.receiveShadows = !!i4521[12]
  i4520.shadowCastingMode = i4521[13]
  i4520.sortingLayerID = i4521[14]
  i4520.sortingOrder = i4521[15]
  i4520.lightmapIndex = i4521[16]
  i4520.lightmapSceneIndex = i4521[17]
  i4520.lightmapScaleOffset = new pc.Vec4( i4521[18], i4521[19], i4521[20], i4521[21] )
  i4520.lightProbeUsage = i4521[22]
  i4520.reflectionProbeUsage = i4521[23]
  return i4520
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i4530 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i4531 = data
  i4530.weight = i4531[0]
  return i4530
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i4532 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i4533 = data
  request.r(i4533[0], i4533[1], 0, i4532, 'sharedMesh')
  return i4532
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i4534 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i4535 = data
  request.r(i4535[0], i4535[1], 0, i4534, 'additionalVertexStreams')
  i4534.enabled = !!i4535[2]
  request.r(i4535[3], i4535[4], 0, i4534, 'sharedMaterial')
  var i4537 = i4535[5]
  var i4536 = []
  for(var i = 0; i < i4537.length; i += 2) {
  request.r(i4537[i + 0], i4537[i + 1], 2, i4536, '')
  }
  i4534.sharedMaterials = i4536
  i4534.receiveShadows = !!i4535[6]
  i4534.shadowCastingMode = i4535[7]
  i4534.sortingLayerID = i4535[8]
  i4534.sortingOrder = i4535[9]
  i4534.lightmapIndex = i4535[10]
  i4534.lightmapSceneIndex = i4535[11]
  i4534.lightmapScaleOffset = new pc.Vec4( i4535[12], i4535[13], i4535[14], i4535[15] )
  i4534.lightProbeUsage = i4535[16]
  i4534.reflectionProbeUsage = i4535[17]
  return i4534
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.TrailRenderer"] = function (request, data, root) {
  var i4538 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.TrailRenderer' )
  var i4539 = data
  var i4541 = i4539[0]
  var i4540 = []
  for(var i = 0; i < i4541.length; i += 3) {
    i4540.push( new pc.Vec3( i4541[i + 0], i4541[i + 1], i4541[i + 2] ) );
  }
  i4538.positions = i4540
  i4538.positionCount = i4539[1]
  i4538.time = i4539[2]
  i4538.startWidth = i4539[3]
  i4538.endWidth = i4539[4]
  i4538.widthMultiplier = i4539[5]
  i4538.autodestruct = !!i4539[6]
  i4538.emitting = !!i4539[7]
  i4538.numCornerVertices = i4539[8]
  i4538.numCapVertices = i4539[9]
  i4538.minVertexDistance = i4539[10]
  i4538.colorGradient = i4539[11] ? new pc.ColorGradient(i4539[11][0], i4539[11][1], i4539[11][2]) : null
  i4538.startColor = new pc.Color(i4539[12], i4539[13], i4539[14], i4539[15])
  i4538.endColor = new pc.Color(i4539[16], i4539[17], i4539[18], i4539[19])
  i4538.generateLightingData = !!i4539[20]
  i4538.textureMode = i4539[21]
  i4538.alignment = i4539[22]
  i4538.widthCurve = new pc.AnimationCurve( { keys_flow: i4539[23] } )
  i4538.enabled = !!i4539[24]
  request.r(i4539[25], i4539[26], 0, i4538, 'sharedMaterial')
  var i4543 = i4539[27]
  var i4542 = []
  for(var i = 0; i < i4543.length; i += 2) {
  request.r(i4543[i + 0], i4543[i + 1], 2, i4542, '')
  }
  i4538.sharedMaterials = i4542
  i4538.receiveShadows = !!i4539[28]
  i4538.shadowCastingMode = i4539[29]
  i4538.sortingLayerID = i4539[30]
  i4538.sortingOrder = i4539[31]
  i4538.lightmapIndex = i4539[32]
  i4538.lightmapSceneIndex = i4539[33]
  i4538.lightmapScaleOffset = new pc.Vec4( i4539[34], i4539[35], i4539[36], i4539[37] )
  i4538.lightProbeUsage = i4539[38]
  i4538.reflectionProbeUsage = i4539[39]
  return i4538
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i4546 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i4547 = data
  i4546.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i4547[0], i4546.main)
  i4546.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i4547[1], i4546.colorBySpeed)
  i4546.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i4547[2], i4546.colorOverLifetime)
  i4546.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i4547[3], i4546.emission)
  i4546.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i4547[4], i4546.rotationBySpeed)
  i4546.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i4547[5], i4546.rotationOverLifetime)
  i4546.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i4547[6], i4546.shape)
  i4546.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i4547[7], i4546.sizeBySpeed)
  i4546.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i4547[8], i4546.sizeOverLifetime)
  i4546.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i4547[9], i4546.textureSheetAnimation)
  i4546.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i4547[10], i4546.velocityOverLifetime)
  i4546.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i4547[11], i4546.noise)
  i4546.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i4547[12], i4546.inheritVelocity)
  i4546.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i4547[13], i4546.forceOverLifetime)
  i4546.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i4547[14], i4546.limitVelocityOverLifetime)
  i4546.useAutoRandomSeed = !!i4547[15]
  i4546.randomSeed = i4547[16]
  return i4546
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i4548 = root || new pc.ParticleSystemMain()
  var i4549 = data
  i4548.duration = i4549[0]
  i4548.loop = !!i4549[1]
  i4548.prewarm = !!i4549[2]
  i4548.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[3], i4548.startDelay)
  i4548.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[4], i4548.startLifetime)
  i4548.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[5], i4548.startSpeed)
  i4548.startSize3D = !!i4549[6]
  i4548.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[7], i4548.startSizeX)
  i4548.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[8], i4548.startSizeY)
  i4548.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[9], i4548.startSizeZ)
  i4548.startRotation3D = !!i4549[10]
  i4548.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[11], i4548.startRotationX)
  i4548.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[12], i4548.startRotationY)
  i4548.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[13], i4548.startRotationZ)
  i4548.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i4549[14], i4548.startColor)
  i4548.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4549[15], i4548.gravityModifier)
  i4548.simulationSpace = i4549[16]
  request.r(i4549[17], i4549[18], 0, i4548, 'customSimulationSpace')
  i4548.simulationSpeed = i4549[19]
  i4548.useUnscaledTime = !!i4549[20]
  i4548.scalingMode = i4549[21]
  i4548.playOnAwake = !!i4549[22]
  i4548.maxParticles = i4549[23]
  i4548.emitterVelocityMode = i4549[24]
  i4548.stopAction = i4549[25]
  return i4548
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i4550 = root || new pc.MinMaxCurve()
  var i4551 = data
  i4550.mode = i4551[0]
  i4550.curveMin = new pc.AnimationCurve( { keys_flow: i4551[1] } )
  i4550.curveMax = new pc.AnimationCurve( { keys_flow: i4551[2] } )
  i4550.curveMultiplier = i4551[3]
  i4550.constantMin = i4551[4]
  i4550.constantMax = i4551[5]
  return i4550
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i4552 = root || new pc.MinMaxGradient()
  var i4553 = data
  i4552.mode = i4553[0]
  i4552.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i4553[1], i4552.gradientMin)
  i4552.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i4553[2], i4552.gradientMax)
  i4552.colorMin = new pc.Color(i4553[3], i4553[4], i4553[5], i4553[6])
  i4552.colorMax = new pc.Color(i4553[7], i4553[8], i4553[9], i4553[10])
  return i4552
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i4554 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i4555 = data
  i4554.mode = i4555[0]
  var i4557 = i4555[1]
  var i4556 = []
  for(var i = 0; i < i4557.length; i += 1) {
    i4556.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i4557[i + 0]) );
  }
  i4554.colorKeys = i4556
  var i4559 = i4555[2]
  var i4558 = []
  for(var i = 0; i < i4559.length; i += 1) {
    i4558.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i4559[i + 0]) );
  }
  i4554.alphaKeys = i4558
  return i4554
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i4560 = root || new pc.ParticleSystemColorBySpeed()
  var i4561 = data
  i4560.enabled = !!i4561[0]
  i4560.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i4561[1], i4560.color)
  i4560.range = new pc.Vec2( i4561[2], i4561[3] )
  return i4560
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i4564 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i4565 = data
  i4564.color = new pc.Color(i4565[0], i4565[1], i4565[2], i4565[3])
  i4564.time = i4565[4]
  return i4564
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i4568 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i4569 = data
  i4568.alpha = i4569[0]
  i4568.time = i4569[1]
  return i4568
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i4570 = root || new pc.ParticleSystemColorOverLifetime()
  var i4571 = data
  i4570.enabled = !!i4571[0]
  i4570.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i4571[1], i4570.color)
  return i4570
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i4572 = root || new pc.ParticleSystemEmitter()
  var i4573 = data
  i4572.enabled = !!i4573[0]
  i4572.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4573[1], i4572.rateOverTime)
  i4572.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4573[2], i4572.rateOverDistance)
  var i4575 = i4573[3]
  var i4574 = []
  for(var i = 0; i < i4575.length; i += 1) {
    i4574.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i4575[i + 0]) );
  }
  i4572.bursts = i4574
  return i4572
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i4578 = root || new pc.ParticleSystemBurst()
  var i4579 = data
  i4578.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4579[0], i4578.count)
  i4578.cycleCount = i4579[1]
  i4578.minCount = i4579[2]
  i4578.maxCount = i4579[3]
  i4578.repeatInterval = i4579[4]
  i4578.time = i4579[5]
  return i4578
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i4580 = root || new pc.ParticleSystemRotationBySpeed()
  var i4581 = data
  i4580.enabled = !!i4581[0]
  i4580.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4581[1], i4580.x)
  i4580.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4581[2], i4580.y)
  i4580.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4581[3], i4580.z)
  i4580.separateAxes = !!i4581[4]
  i4580.range = new pc.Vec2( i4581[5], i4581[6] )
  return i4580
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i4582 = root || new pc.ParticleSystemRotationOverLifetime()
  var i4583 = data
  i4582.enabled = !!i4583[0]
  i4582.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4583[1], i4582.x)
  i4582.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4583[2], i4582.y)
  i4582.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4583[3], i4582.z)
  i4582.separateAxes = !!i4583[4]
  return i4582
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i4584 = root || new pc.ParticleSystemShape()
  var i4585 = data
  i4584.enabled = !!i4585[0]
  i4584.shapeType = i4585[1]
  i4584.randomDirectionAmount = i4585[2]
  i4584.sphericalDirectionAmount = i4585[3]
  i4584.randomPositionAmount = i4585[4]
  i4584.alignToDirection = !!i4585[5]
  i4584.radius = i4585[6]
  i4584.radiusMode = i4585[7]
  i4584.radiusSpread = i4585[8]
  i4584.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4585[9], i4584.radiusSpeed)
  i4584.radiusThickness = i4585[10]
  i4584.angle = i4585[11]
  i4584.length = i4585[12]
  i4584.boxThickness = new pc.Vec3( i4585[13], i4585[14], i4585[15] )
  i4584.meshShapeType = i4585[16]
  request.r(i4585[17], i4585[18], 0, i4584, 'mesh')
  request.r(i4585[19], i4585[20], 0, i4584, 'meshRenderer')
  request.r(i4585[21], i4585[22], 0, i4584, 'skinnedMeshRenderer')
  i4584.useMeshMaterialIndex = !!i4585[23]
  i4584.meshMaterialIndex = i4585[24]
  i4584.useMeshColors = !!i4585[25]
  i4584.normalOffset = i4585[26]
  i4584.arc = i4585[27]
  i4584.arcMode = i4585[28]
  i4584.arcSpread = i4585[29]
  i4584.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4585[30], i4584.arcSpeed)
  i4584.donutRadius = i4585[31]
  i4584.position = new pc.Vec3( i4585[32], i4585[33], i4585[34] )
  i4584.rotation = new pc.Vec3( i4585[35], i4585[36], i4585[37] )
  i4584.scale = new pc.Vec3( i4585[38], i4585[39], i4585[40] )
  return i4584
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i4586 = root || new pc.ParticleSystemSizeBySpeed()
  var i4587 = data
  i4586.enabled = !!i4587[0]
  i4586.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4587[1], i4586.x)
  i4586.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4587[2], i4586.y)
  i4586.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4587[3], i4586.z)
  i4586.separateAxes = !!i4587[4]
  i4586.range = new pc.Vec2( i4587[5], i4587[6] )
  return i4586
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i4588 = root || new pc.ParticleSystemSizeOverLifetime()
  var i4589 = data
  i4588.enabled = !!i4589[0]
  i4588.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4589[1], i4588.x)
  i4588.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4589[2], i4588.y)
  i4588.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4589[3], i4588.z)
  i4588.separateAxes = !!i4589[4]
  return i4588
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i4590 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i4591 = data
  i4590.enabled = !!i4591[0]
  i4590.mode = i4591[1]
  i4590.animation = i4591[2]
  i4590.numTilesX = i4591[3]
  i4590.numTilesY = i4591[4]
  i4590.useRandomRow = !!i4591[5]
  i4590.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4591[6], i4590.frameOverTime)
  i4590.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4591[7], i4590.startFrame)
  i4590.cycleCount = i4591[8]
  i4590.rowIndex = i4591[9]
  i4590.flipU = i4591[10]
  i4590.flipV = i4591[11]
  i4590.spriteCount = i4591[12]
  var i4593 = i4591[13]
  var i4592 = []
  for(var i = 0; i < i4593.length; i += 2) {
  request.r(i4593[i + 0], i4593[i + 1], 2, i4592, '')
  }
  i4590.sprites = i4592
  return i4590
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i4596 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i4597 = data
  i4596.enabled = !!i4597[0]
  i4596.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[1], i4596.x)
  i4596.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[2], i4596.y)
  i4596.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[3], i4596.z)
  i4596.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[4], i4596.radial)
  i4596.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[5], i4596.speedModifier)
  i4596.space = i4597[6]
  i4596.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[7], i4596.orbitalX)
  i4596.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[8], i4596.orbitalY)
  i4596.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[9], i4596.orbitalZ)
  i4596.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[10], i4596.orbitalOffsetX)
  i4596.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[11], i4596.orbitalOffsetY)
  i4596.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4597[12], i4596.orbitalOffsetZ)
  return i4596
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i4598 = root || new pc.ParticleSystemNoise()
  var i4599 = data
  i4598.enabled = !!i4599[0]
  i4598.separateAxes = !!i4599[1]
  i4598.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[2], i4598.strengthX)
  i4598.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[3], i4598.strengthY)
  i4598.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[4], i4598.strengthZ)
  i4598.frequency = i4599[5]
  i4598.damping = !!i4599[6]
  i4598.octaveCount = i4599[7]
  i4598.octaveMultiplier = i4599[8]
  i4598.octaveScale = i4599[9]
  i4598.quality = i4599[10]
  i4598.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[11], i4598.scrollSpeed)
  i4598.scrollSpeedMultiplier = i4599[12]
  i4598.remapEnabled = !!i4599[13]
  i4598.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[14], i4598.remapX)
  i4598.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[15], i4598.remapY)
  i4598.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[16], i4598.remapZ)
  i4598.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[17], i4598.positionAmount)
  i4598.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[18], i4598.rotationAmount)
  i4598.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4599[19], i4598.sizeAmount)
  return i4598
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i4600 = root || new pc.ParticleSystemInheritVelocity()
  var i4601 = data
  i4600.enabled = !!i4601[0]
  i4600.mode = i4601[1]
  i4600.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4601[2], i4600.curve)
  return i4600
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i4602 = root || new pc.ParticleSystemForceOverLifetime()
  var i4603 = data
  i4602.enabled = !!i4603[0]
  i4602.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4603[1], i4602.x)
  i4602.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4603[2], i4602.y)
  i4602.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4603[3], i4602.z)
  i4602.space = i4603[4]
  i4602.randomized = !!i4603[5]
  return i4602
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i4604 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i4605 = data
  i4604.enabled = !!i4605[0]
  i4604.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4605[1], i4604.limit)
  i4604.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4605[2], i4604.limitX)
  i4604.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4605[3], i4604.limitY)
  i4604.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4605[4], i4604.limitZ)
  i4604.dampen = i4605[5]
  i4604.separateAxes = !!i4605[6]
  i4604.space = i4605[7]
  i4604.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4605[8], i4604.drag)
  i4604.multiplyDragByParticleSize = !!i4605[9]
  i4604.multiplyDragByParticleVelocity = !!i4605[10]
  return i4604
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i4606 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i4607 = data
  request.r(i4607[0], i4607[1], 0, i4606, 'mesh')
  i4606.meshCount = i4607[2]
  i4606.activeVertexStreamsCount = i4607[3]
  i4606.alignment = i4607[4]
  i4606.renderMode = i4607[5]
  i4606.sortMode = i4607[6]
  i4606.lengthScale = i4607[7]
  i4606.velocityScale = i4607[8]
  i4606.cameraVelocityScale = i4607[9]
  i4606.normalDirection = i4607[10]
  i4606.sortingFudge = i4607[11]
  i4606.minParticleSize = i4607[12]
  i4606.maxParticleSize = i4607[13]
  i4606.pivot = new pc.Vec3( i4607[14], i4607[15], i4607[16] )
  request.r(i4607[17], i4607[18], 0, i4606, 'trailMaterial')
  i4606.applyActiveColorSpace = !!i4607[19]
  i4606.enabled = !!i4607[20]
  request.r(i4607[21], i4607[22], 0, i4606, 'sharedMaterial')
  var i4609 = i4607[23]
  var i4608 = []
  for(var i = 0; i < i4609.length; i += 2) {
  request.r(i4609[i + 0], i4609[i + 1], 2, i4608, '')
  }
  i4606.sharedMaterials = i4608
  i4606.receiveShadows = !!i4607[24]
  i4606.shadowCastingMode = i4607[25]
  i4606.sortingLayerID = i4607[26]
  i4606.sortingOrder = i4607[27]
  i4606.lightmapIndex = i4607[28]
  i4606.lightmapSceneIndex = i4607[29]
  i4606.lightmapScaleOffset = new pc.Vec4( i4607[30], i4607[31], i4607[32], i4607[33] )
  i4606.lightProbeUsage = i4607[34]
  i4606.reflectionProbeUsage = i4607[35]
  return i4606
}

Deserializers["TrailUVScroll"] = function (request, data, root) {
  var i4610 = root || request.c( 'TrailUVScroll' )
  var i4611 = data
  request.r(i4611[0], i4611[1], 0, i4610, 'targetRenderer')
  i4610.materialId = i4611[2]
  i4610.scrollSpeedX = i4611[3]
  i4610.scrollSpeedY = i4611[4]
  return i4610
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i4612 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i4613 = data
  i4612.center = new pc.Vec3( i4613[0], i4613[1], i4613[2] )
  i4612.size = new pc.Vec3( i4613[3], i4613[4], i4613[5] )
  i4612.enabled = !!i4613[6]
  i4612.isTrigger = !!i4613[7]
  request.r(i4613[8], i4613[9], 0, i4612, 'material')
  return i4612
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SphereCollider"] = function (request, data, root) {
  var i4614 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SphereCollider' )
  var i4615 = data
  i4614.center = new pc.Vec3( i4615[0], i4615[1], i4615[2] )
  i4614.radius = i4615[3]
  i4614.enabled = !!i4615[4]
  i4614.isTrigger = !!i4615[5]
  request.r(i4615[6], i4615[7], 0, i4614, 'material')
  return i4614
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i4616 = root || request.c( 'TMPro.TextMeshPro' )
  var i4617 = data
  i4616._SortingLayer = i4617[0]
  i4616._SortingLayerID = i4617[1]
  i4616._SortingOrder = i4617[2]
  i4616.m_hasFontAssetChanged = !!i4617[3]
  request.r(i4617[4], i4617[5], 0, i4616, 'm_renderer')
  i4616.m_maskType = i4617[6]
  i4616.m_text = i4617[7]
  i4616.m_isRightToLeft = !!i4617[8]
  request.r(i4617[9], i4617[10], 0, i4616, 'm_fontAsset')
  request.r(i4617[11], i4617[12], 0, i4616, 'm_sharedMaterial')
  var i4619 = i4617[13]
  var i4618 = []
  for(var i = 0; i < i4619.length; i += 2) {
  request.r(i4619[i + 0], i4619[i + 1], 2, i4618, '')
  }
  i4616.m_fontSharedMaterials = i4618
  request.r(i4617[14], i4617[15], 0, i4616, 'm_fontMaterial')
  var i4621 = i4617[16]
  var i4620 = []
  for(var i = 0; i < i4621.length; i += 2) {
  request.r(i4621[i + 0], i4621[i + 1], 2, i4620, '')
  }
  i4616.m_fontMaterials = i4620
  i4616.m_fontColor32 = UnityEngine.Color32.ConstructColor(i4617[17], i4617[18], i4617[19], i4617[20])
  i4616.m_fontColor = new pc.Color(i4617[21], i4617[22], i4617[23], i4617[24])
  i4616.m_enableVertexGradient = !!i4617[25]
  i4616.m_colorMode = i4617[26]
  i4616.m_fontColorGradient = request.d('TMPro.VertexGradient', i4617[27], i4616.m_fontColorGradient)
  request.r(i4617[28], i4617[29], 0, i4616, 'm_fontColorGradientPreset')
  request.r(i4617[30], i4617[31], 0, i4616, 'm_spriteAsset')
  i4616.m_tintAllSprites = !!i4617[32]
  request.r(i4617[33], i4617[34], 0, i4616, 'm_StyleSheet')
  i4616.m_TextStyleHashCode = i4617[35]
  i4616.m_overrideHtmlColors = !!i4617[36]
  i4616.m_faceColor = UnityEngine.Color32.ConstructColor(i4617[37], i4617[38], i4617[39], i4617[40])
  i4616.m_fontSize = i4617[41]
  i4616.m_fontSizeBase = i4617[42]
  i4616.m_fontWeight = i4617[43]
  i4616.m_enableAutoSizing = !!i4617[44]
  i4616.m_fontSizeMin = i4617[45]
  i4616.m_fontSizeMax = i4617[46]
  i4616.m_fontStyle = i4617[47]
  i4616.m_HorizontalAlignment = i4617[48]
  i4616.m_VerticalAlignment = i4617[49]
  i4616.m_textAlignment = i4617[50]
  i4616.m_characterSpacing = i4617[51]
  i4616.m_characterHorizontalScale = i4617[52]
  i4616.m_wordSpacing = i4617[53]
  i4616.m_lineSpacing = i4617[54]
  i4616.m_lineSpacingMax = i4617[55]
  i4616.m_paragraphSpacing = i4617[56]
  i4616.m_charWidthMaxAdj = i4617[57]
  i4616.m_TextWrappingMode = i4617[58]
  i4616.m_wordWrappingRatios = i4617[59]
  i4616.m_overflowMode = i4617[60]
  request.r(i4617[61], i4617[62], 0, i4616, 'm_linkedTextComponent')
  request.r(i4617[63], i4617[64], 0, i4616, 'parentLinkedComponent')
  i4616.m_enableKerning = !!i4617[65]
  var i4623 = i4617[66]
  var i4622 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i4623.length; i += 1) {
    i4622.add(i4623[i + 0]);
  }
  i4616.m_ActiveFontFeatures = i4622
  i4616.m_enableExtraPadding = !!i4617[67]
  i4616.checkPaddingRequired = !!i4617[68]
  i4616.m_isRichText = !!i4617[69]
  i4616.m_parseCtrlCharacters = !!i4617[70]
  i4616.m_isOrthographic = !!i4617[71]
  i4616.m_isCullingEnabled = !!i4617[72]
  i4616.m_horizontalMapping = i4617[73]
  i4616.m_verticalMapping = i4617[74]
  i4616.m_uvLineOffset = i4617[75]
  i4616.m_geometrySortingOrder = i4617[76]
  i4616.m_IsTextObjectScaleStatic = !!i4617[77]
  i4616.m_VertexBufferAutoSizeReduction = !!i4617[78]
  i4616.m_useMaxVisibleDescender = !!i4617[79]
  i4616.m_pageToDisplay = i4617[80]
  i4616.m_margin = new pc.Vec4( i4617[81], i4617[82], i4617[83], i4617[84] )
  i4616.m_isUsingLegacyAnimationComponent = !!i4617[85]
  i4616.m_isVolumetricText = !!i4617[86]
  request.r(i4617[87], i4617[88], 0, i4616, 'm_Material')
  i4616.m_EmojiFallbackSupport = !!i4617[89]
  i4616.m_Maskable = !!i4617[90]
  i4616.m_Color = new pc.Color(i4617[91], i4617[92], i4617[93], i4617[94])
  i4616.m_RaycastTarget = !!i4617[95]
  i4616.m_RaycastPadding = new pc.Vec4( i4617[96], i4617[97], i4617[98], i4617[99] )
  return i4616
}

Deserializers["TreadmillSpeedBurstItem"] = function (request, data, root) {
  var i4624 = root || request.c( 'TreadmillSpeedBurstItem' )
  var i4625 = data
  request.r(i4625[0], i4625[1], 0, i4624, 'iconRenderer')
  request.r(i4625[2], i4625[3], 0, i4624, 'valueText')
  return i4624
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i4626 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i4627 = data
  i4626.color = new pc.Color(i4627[0], i4627[1], i4627[2], i4627[3])
  request.r(i4627[4], i4627[5], 0, i4626, 'sprite')
  i4626.flipX = !!i4627[6]
  i4626.flipY = !!i4627[7]
  i4626.drawMode = i4627[8]
  i4626.size = new pc.Vec2( i4627[9], i4627[10] )
  i4626.tileMode = i4627[11]
  i4626.adaptiveModeThreshold = i4627[12]
  i4626.maskInteraction = i4627[13]
  i4626.spriteSortPoint = i4627[14]
  i4626.enabled = !!i4627[15]
  request.r(i4627[16], i4627[17], 0, i4626, 'sharedMaterial')
  var i4629 = i4627[18]
  var i4628 = []
  for(var i = 0; i < i4629.length; i += 2) {
  request.r(i4629[i + 0], i4629[i + 1], 2, i4628, '')
  }
  i4626.sharedMaterials = i4628
  i4626.receiveShadows = !!i4627[19]
  i4626.shadowCastingMode = i4627[20]
  i4626.sortingLayerID = i4627[21]
  i4626.sortingOrder = i4627[22]
  i4626.lightmapIndex = i4627[23]
  i4626.lightmapSceneIndex = i4627[24]
  i4626.lightmapScaleOffset = new pc.Vec4( i4627[25], i4627[26], i4627[27], i4627[28] )
  i4626.lightProbeUsage = i4627[29]
  i4626.reflectionProbeUsage = i4627[30]
  return i4626
}

Deserializers["Saeeh.WorldBillboard"] = function (request, data, root) {
  var i4630 = root || request.c( 'Saeeh.WorldBillboard' )
  var i4631 = data
  request.r(i4631[0], i4631[1], 0, i4630, 'text')
  request.r(i4631[2], i4631[3], 0, i4630, 'star')
  request.r(i4631[4], i4631[5], 0, i4630, 'labelRenderer')
  return i4630
}

Deserializers["EggWorldInfo"] = function (request, data, root) {
  var i4632 = root || request.c( 'EggWorldInfo' )
  var i4633 = data
  request.r(i4633[0], i4633[1], 0, i4632, 'titleText')
  request.r(i4633[2], i4633[3], 0, i4632, 'cooldownText')
  var i4635 = i4633[4]
  var i4634 = []
  for(var i = 0; i < i4635.length; i += 4) {
    i4634.push( new pc.Color(i4635[i + 0], i4635[i + 1], i4635[i + 2], i4635[i + 3]) );
  }
  i4632.rarityColors = i4634
  i4632.saturationBoost = i4633[5]
  i4632.tint = i4633[6]
  i4632.hueShift = i4633[7]
  return i4632
}

Deserializers["PetIncomePopup"] = function (request, data, root) {
  var i4638 = root || request.c( 'PetIncomePopup' )
  var i4639 = data
  request.r(i4639[0], i4639[1], 0, i4638, 'valueText')
  i4638.lifetime = i4639[2]
  i4638.riseDistance = i4639[3]
  i4638.fontSize = i4639[4]
  i4638.textColor = new pc.Color(i4639[5], i4639[6], i4639[7], i4639[8])
  return i4638
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i4640 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i4641 = data
  i4640.name = i4641[0]
  i4640.atlasId = i4641[1]
  i4640.mipmapCount = i4641[2]
  i4640.hdr = !!i4641[3]
  i4640.size = i4641[4]
  i4640.anisoLevel = i4641[5]
  i4640.filterMode = i4641[6]
  var i4643 = i4641[7]
  var i4642 = []
  for(var i = 0; i < i4643.length; i += 4) {
    i4642.push( UnityEngine.Rect.MinMaxRect(i4643[i + 0], i4643[i + 1], i4643[i + 2], i4643[i + 3]) );
  }
  i4640.rects = i4642
  i4640.wrapU = i4641[8]
  i4640.wrapV = i4641[9]
  return i4640
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i4646 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i4647 = data
  i4646.name = i4647[0]
  i4646.index = i4647[1]
  i4646.startup = !!i4647[2]
  return i4646
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i4648 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i4649 = data
  i4648.aspect = i4649[0]
  i4648.orthographic = !!i4649[1]
  i4648.orthographicSize = i4649[2]
  i4648.backgroundColor = new pc.Color(i4649[3], i4649[4], i4649[5], i4649[6])
  i4648.nearClipPlane = i4649[7]
  i4648.farClipPlane = i4649[8]
  i4648.fieldOfView = i4649[9]
  i4648.depth = i4649[10]
  i4648.clearFlags = i4649[11]
  i4648.cullingMask = i4649[12]
  i4648.rect = i4649[13]
  request.r(i4649[14], i4649[15], 0, i4648, 'targetTexture')
  i4648.usePhysicalProperties = !!i4649[16]
  i4648.focalLength = i4649[17]
  i4648.sensorSize = new pc.Vec2( i4649[18], i4649[19] )
  i4648.lensShift = new pc.Vec2( i4649[20], i4649[21] )
  i4648.gateFit = i4649[22]
  i4648.commandBufferCount = i4649[23]
  i4648.cameraType = i4649[24]
  i4648.enabled = !!i4649[25]
  return i4648
}

Deserializers["Saeeh.EggCamera"] = function (request, data, root) {
  var i4650 = root || request.c( 'Saeeh.EggCamera' )
  var i4651 = data
  request.r(i4651[0], i4651[1], 0, i4650, 'target')
  i4650.distance = i4651[2]
  i4650.pitch = i4651[3]
  i4650.yaw = i4651[4]
  request.r(i4651[5], i4651[6], 0, i4650, 'hud')
  request.r(i4651[7], i4651[8], 0, i4650, 'sceneCamera')
  request.r(i4651[9], i4651[10], 0, i4650, 'obstacles')
  i4650.safeArea = UnityEngine.Rect.MinMaxRect(i4651[11], i4651[12], i4651[13], i4651[14])
  i4650.mapArea = UnityEngine.Rect.MinMaxRect(i4651[15], i4651[16], i4651[17], i4651[18])
  return i4650
}

Deserializers["CameraObstacleAvoider"] = function (request, data, root) {
  var i4652 = root || request.c( 'CameraObstacleAvoider' )
  var i4653 = data
  i4652.obstacleMask = UnityEngine.LayerMask.FromIntegerValue( i4653[0] )
  i4652.obstacleTag = i4653[1]
  i4652.cameraRadius = i4653[2]
  i4652.obstaclePadding = i4653[3]
  i4652.minimumDistance = i4653[4]
  i4652.returnSharpness = i4653[5]
  return i4652
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i4654 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i4655 = data
  i4654.type = i4655[0]
  i4654.color = new pc.Color(i4655[1], i4655[2], i4655[3], i4655[4])
  i4654.cullingMask = i4655[5]
  i4654.intensity = i4655[6]
  i4654.range = i4655[7]
  i4654.spotAngle = i4655[8]
  i4654.shadows = i4655[9]
  i4654.shadowNormalBias = i4655[10]
  i4654.shadowBias = i4655[11]
  i4654.shadowStrength = i4655[12]
  i4654.shadowResolution = i4655[13]
  i4654.lightmapBakeType = i4655[14]
  i4654.renderMode = i4655[15]
  request.r(i4655[16], i4655[17], 0, i4654, 'cookie')
  i4654.cookieSize = i4655[18]
  i4654.shadowNearPlane = i4655[19]
  i4654.occlusionMaskChannel = i4655[20]
  i4654.isBaked = !!i4655[21]
  i4654.mixedLightingMode = i4655[22]
  i4654.enabled = !!i4655[23]
  return i4654
}

Deserializers["SkyCycle"] = function (request, data, root) {
  var i4656 = root || request.c( 'SkyCycle' )
  var i4657 = data
  i4656.timeOfDay = i4657[0]
  i4656.dayStartHour = i4657[1]
  i4656.dayEndHour = i4657[2]
  i4656.nightHour = i4657[3]
  i4656.duskSeconds = i4657[4]
  request.r(i4657[5], i4657[6], 0, i4656, 'sunLight')
  request.r(i4657[7], i4657[8], 0, i4656, 'skyboxMaterial')
  request.r(i4657[9], i4657[10], 0, i4656, 'petMaterial')
  i4656.sunYaw = i4657[11]
  i4656.orbitTilt = i4657[12]
  i4656.sunIntensity = i4657[13]
  i4656.moonIntensity = i4657[14]
  i4656.moonColor = new pc.Color(i4657[15], i4657[16], i4657[17], i4657[18])
  i4656.sunSizeDegrees = i4657[19]
  i4656.moonSizeDegrees = i4657[20]
  i4656.sunColor = i4657[21] ? new pc.ColorGradient(i4657[21][0], i4657[21][1], i4657[21][2]) : null
  i4656.skyTop = i4657[22] ? new pc.ColorGradient(i4657[22][0], i4657[22][1], i4657[22][2]) : null
  i4656.skyHorizon = i4657[23] ? new pc.ColorGradient(i4657[23][0], i4657[23][1], i4657[23][2]) : null
  i4656.skyBottom = i4657[24] ? new pc.ColorGradient(i4657[24][0], i4657[24][1], i4657[24][2]) : null
  i4656.ambientSky = i4657[25] ? new pc.ColorGradient(i4657[25][0], i4657[25][1], i4657[25][2]) : null
  i4656.ambientEquator = i4657[26] ? new pc.ColorGradient(i4657[26][0], i4657[26][1], i4657[26][2]) : null
  i4656.ambientGround = i4657[27] ? new pc.ColorGradient(i4657[27][0], i4657[27][1], i4657[27][2]) : null
  i4656.fogFollowsHorizon = !!i4657[28]
  i4656.petEmissionDay = i4657[29]
  i4656.petEmissionNight = i4657[30]
  i4656.cloudCover = i4657[31]
  i4656.cloudOpacity = i4657[32]
  i4656.cloudScale = i4657[33]
  i4656.cloudWind = new pc.Vec2( i4657[34], i4657[35] )
  i4656.cloudColor = i4657[36] ? new pc.ColorGradient(i4657[36][0], i4657[36][1], i4657[36][2]) : null
  return i4656
}

Deserializers["Saeeh.GameController"] = function (request, data, root) {
  var i4658 = root || request.c( 'Saeeh.GameController' )
  var i4659 = data
  request.r(i4659[0], i4659[1], 0, i4658, 'catalog')
  request.r(i4659[2], i4659[3], 0, i4658, 'world')
  request.r(i4659[4], i4659[5], 0, i4658, 'player')
  request.r(i4659[6], i4659[7], 0, i4658, 'hud')
  request.r(i4659[8], i4659[9], 0, i4658, 'sky')
  request.r(i4659[10], i4659[11], 0, i4658, 'treadmillBurst')
  request.r(i4659[12], i4659[13], 0, i4658, 'treadmillTrigger')
  request.r(i4659[14], i4659[15], 0, i4658, 'footsteps')
  request.r(i4659[16], i4659[17], 0, i4658, 'jumpSound')
  request.r(i4659[18], i4659[19], 0, i4658, 'attackSound')
  request.r(i4659[20], i4659[21], 0, i4658, 'warningSound')
  i4658.daySeconds = i4659[22]
  i4658.nightSeconds = i4659[23]
  i4658.nightHatchMultiplier = i4659[24]
  request.r(i4659[25], i4659[26], 0, i4658, 'gameplayCamera')
  request.r(i4659[27], i4659[28], 0, i4658, 'nightWallTimer')
  request.r(i4659[29], i4659[30], 0, i4658, 'comeHome')
  request.r(i4659[31], i4659[32], 0, i4658, 'placeEgg')
  request.r(i4659[33], i4659[34], 0, i4658, 'hatchEgg')
  request.r(i4659[35], i4659[36], 0, i4658, 'upgradeSuccess')
  request.r(i4659[37], i4659[38], 0, i4658, 'upgradeFail')
  request.r(i4659[39], i4659[40], 0, i4658, 'crackEgg')
  request.r(i4659[41], i4659[42], 0, i4658, 'dayMusic')
  request.r(i4659[43], i4659[44], 0, i4658, 'nightMusic')
  request.r(i4659[45], i4659[46], 0, i4658, 'runMusic')
  request.r(i4659[47], i4659[48], 0, i4658, 'monsterSleep')
  request.r(i4659[49], i4659[50], 0, i4658, 'countdown')
  request.r(i4659[51], i4659[52], 0, i4658, 'countdownDone')
  request.r(i4659[53], i4659[54], 0, i4658, 'collectCoin')
  return i4658
}

Deserializers["Saeeh.EggWorld"] = function (request, data, root) {
  var i4660 = root || request.c( 'Saeeh.EggWorld' )
  var i4661 = data
  request.r(i4661[0], i4661[1], 0, i4660, 'catalog')
  var i4663 = i4661[2]
  var i4662 = []
  for(var i = 0; i < i4663.length; i += 2) {
  request.r(i4663[i + 0], i4663[i + 1], 2, i4662, '')
  }
  i4660.rivalPens = i4662
  request.r(i4661[3], i4661[4], 0, i4660, 'environmentRoot')
  request.r(i4661[5], i4661[6], 0, i4660, 'dynamicRoot')
  request.r(i4661[7], i4661[8], 0, i4660, 'penRoot')
  i4660.treadmillPosition = new pc.Vec3( i4661[9], i4661[10], i4661[11] )
  i4660.penPosition = new pc.Vec3( i4661[12], i4661[13], i4661[14] )
  i4660.playerSpawn = new pc.Vec3( i4661[15], i4661[16], i4661[17] )
  i4660.safeBoundaryZ = i4661[18]
  var i4665 = i4661[19]
  var i4664 = []
  for(var i = 0; i < i4665.length; i += 1) {
    i4664.push( request.d('Saeeh.EggZoneLayout', i4665[i + 0]) );
  }
  i4660.originalZones = i4664
  request.r(i4661[20], i4661[21], 0, i4660, 'nightWall')
  var i4667 = i4661[22]
  var i4666 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.WorldEgg')))
  for(var i = 0; i < i4667.length; i += 2) {
  request.r(i4667[i + 0], i4667[i + 1], 1, i4666, '')
  }
  i4660.eggs = i4666
  var i4669 = i4661[23]
  var i4668 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggActor')))
  for(var i = 0; i < i4669.length; i += 2) {
  request.r(i4669[i + 0], i4669[i + 1], 1, i4668, '')
  }
  i4660.actors = i4668
  var i4671 = i4661[24]
  var i4670 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggGuardian')))
  for(var i = 0; i < i4671.length; i += 2) {
  request.r(i4671[i + 0], i4671[i + 1], 1, i4670, '')
  }
  i4660.guardians = i4670
  request.r(i4661[25], i4661[26], 0, i4660, 'labelPrefab')
  request.r(i4661[27], i4661[28], 0, i4660, 'eggInfoPrefab')
  request.r(i4661[29], i4661[30], 0, i4660, 'incomePopupPrefab')
  i4660.penSurfaceY = i4661[31]
  request.r(i4661[32], i4661[33], 0, i4660, 'penPetInfo')
  request.r(i4661[34], i4661[35], 0, i4660, 'labelView')
  request.r(i4661[36], i4661[37], 0, i4660, 'penInfoView')
  request.r(i4661[38], i4661[39], 0, i4660, 'mapBindings')
  request.r(i4661[40], i4661[41], 0, i4660, 'tutorialDirection')
  request.r(i4661[42], i4661[43], 0, i4660, 'tutorialMarker')
  var i4673 = i4661[44]
  var i4672 = []
  for(var i = 0; i < i4673.length; i += 2) {
  request.r(i4673[i + 0], i4673[i + 1], 2, i4672, '')
  }
  i4660.rivalActors = i4672
  var i4675 = i4661[45]
  var i4674 = []
  for(var i = 0; i < i4675.length; i += 2) {
  request.r(i4675[i + 0], i4675[i + 1], 2, i4674, '')
  }
  i4660.residentViews = i4674
  var i4677 = i4661[46]
  var i4676 = []
  for(var i = 0; i < i4677.length; i += 2) {
  request.r(i4677[i + 0], i4677[i + 1], 2, i4676, '')
  }
  i4660.residentPets = i4676
  return i4660
}

Deserializers["Saeeh.EggZoneLayout"] = function (request, data, root) {
  var i4680 = root || request.c( 'Saeeh.EggZoneLayout' )
  var i4681 = data
  i4680.center = new pc.Vec3( i4681[0], i4681[1], i4681[2] )
  i4680.guardianHome = new pc.Vec3( i4681[3], i4681[4], i4681[5] )
  var i4683 = i4681[6]
  var i4682 = []
  for(var i = 0; i < i4683.length; i += 3) {
    i4682.push( new pc.Vec3( i4683[i + 0], i4683[i + 1], i4683[i + 2] ) );
  }
  i4680.nests = i4682
  var i4685 = i4681[7]
  var i4684 = []
  for(var i = 0; i < i4685.length; i += 2) {
  request.r(i4685[i + 0], i4685[i + 1], 2, i4684, '')
  }
  i4680.spawnPoints = i4684
  request.r(i4681[8], i4681[9], 0, i4680, 'guardian')
  request.r(i4681[10], i4681[11], 0, i4680, 'volume')
  request.r(i4681[12], i4681[13], 0, i4680, 'sleepEffect')
  request.r(i4681[14], i4681[15], 0, i4680, 'warningEffect')
  request.r(i4681[16], i4681[17], 0, i4680, 'warningBody')
  request.r(i4681[18], i4681[19], 0, i4680, 'recommendedSpeed')
  request.r(i4681[20], i4681[21], 0, i4680, 'recommendedCaption')
  request.r(i4681[22], i4681[23], 0, i4680, 'animator')
  return i4680
}

Deserializers["Saeeh.OriginalMapBindings"] = function (request, data, root) {
  var i4696 = root || request.c( 'Saeeh.OriginalMapBindings' )
  var i4697 = data
  request.r(i4697[0], i4697[1], 0, i4696, 'shops')
  request.r(i4697[2], i4697[3], 0, i4696, 'machine')
  request.r(i4697[4], i4697[5], 0, i4696, 'penUpgrade')
  request.r(i4697[6], i4697[7], 0, i4696, 'treadmillUpgrade')
  var i4699 = i4697[8]
  var i4698 = []
  for(var i = 0; i < i4699.length; i += 2) {
  request.r(i4699[i + 0], i4699[i + 1], 2, i4698, '')
  }
  i4696.shopPoints = i4698
  var i4701 = i4697[9]
  var i4700 = []
  for(var i = 0; i < i4701.length; i += 2) {
  request.r(i4701[i + 0], i4701[i + 1], 2, i4700, '')
  }
  i4696.upgradeButtons = i4700
  var i4703 = i4697[10]
  var i4702 = []
  for(var i = 0; i < i4703.length; i += 2) {
  request.r(i4703[i + 0], i4703[i + 1], 2, i4702, '')
  }
  i4696.worldCanvases = i4702
  request.r(i4697[11], i4697[12], 0, i4696, 'speedBillboard')
  request.r(i4697[13], i4697[14], 0, i4696, 'fenceMesh')
  request.r(i4697[15], i4697[16], 0, i4696, 'fenceRenderer')
  request.r(i4697[17], i4697[18], 0, i4696, 'speedText')
  request.r(i4697[19], i4697[20], 0, i4696, 'treadmillLevel')
  request.r(i4697[21], i4697[22], 0, i4696, 'treadmillPrice')
  request.r(i4697[23], i4697[24], 0, i4696, 'penLevel')
  request.r(i4697[25], i4697[26], 0, i4696, 'penDetail')
  request.r(i4697[27], i4697[28], 0, i4696, 'penPrice')
  request.r(i4697[29], i4697[30], 0, i4696, 'treadmillModel')
  return i4696
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.LineRenderer"] = function (request, data, root) {
  var i4706 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.LineRenderer' )
  var i4707 = data
  i4706.textureMode = i4707[0]
  i4706.alignment = i4707[1]
  i4706.widthCurve = new pc.AnimationCurve( { keys_flow: i4707[2] } )
  i4706.colorGradient = i4707[3] ? new pc.ColorGradient(i4707[3][0], i4707[3][1], i4707[3][2]) : null
  var i4709 = i4707[4]
  var i4708 = []
  for(var i = 0; i < i4709.length; i += 3) {
    i4708.push( new pc.Vec3( i4709[i + 0], i4709[i + 1], i4709[i + 2] ) );
  }
  i4706.positions = i4708
  i4706.positionCount = i4707[5]
  i4706.widthMultiplier = i4707[6]
  i4706.startWidth = i4707[7]
  i4706.endWidth = i4707[8]
  i4706.numCornerVertices = i4707[9]
  i4706.numCapVertices = i4707[10]
  i4706.useWorldSpace = !!i4707[11]
  i4706.loop = !!i4707[12]
  i4706.startColor = new pc.Color(i4707[13], i4707[14], i4707[15], i4707[16])
  i4706.endColor = new pc.Color(i4707[17], i4707[18], i4707[19], i4707[20])
  i4706.generateLightingData = !!i4707[21]
  i4706.enabled = !!i4707[22]
  request.r(i4707[23], i4707[24], 0, i4706, 'sharedMaterial')
  var i4711 = i4707[25]
  var i4710 = []
  for(var i = 0; i < i4711.length; i += 2) {
  request.r(i4711[i + 0], i4711[i + 1], 2, i4710, '')
  }
  i4706.sharedMaterials = i4710
  i4706.receiveShadows = !!i4707[26]
  i4706.shadowCastingMode = i4707[27]
  i4706.sortingLayerID = i4707[28]
  i4706.sortingOrder = i4707[29]
  i4706.lightmapIndex = i4707[30]
  i4706.lightmapSceneIndex = i4707[31]
  i4706.lightmapScaleOffset = new pc.Vec4( i4707[32], i4707[33], i4707[34], i4707[35] )
  i4706.lightProbeUsage = i4707[36]
  i4706.reflectionProbeUsage = i4707[37]
  return i4706
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Rigidbody"] = function (request, data, root) {
  var i4712 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Rigidbody' )
  var i4713 = data
  i4712.mass = i4713[0]
  i4712.drag = i4713[1]
  i4712.angularDrag = i4713[2]
  i4712.useGravity = !!i4713[3]
  i4712.isKinematic = !!i4713[4]
  i4712.constraints = i4713[5]
  i4712.maxAngularVelocity = i4713[6]
  i4712.collisionDetectionMode = i4713[7]
  i4712.interpolation = i4713[8]
  return i4712
}

Deserializers["Saeeh.EndWallRing"] = function (request, data, root) {
  var i4714 = root || request.c( 'Saeeh.EndWallRing' )
  var i4715 = data
  request.r(i4715[0], i4715[1], 0, i4714, 'player')
  request.r(i4715[2], i4715[3], 0, i4714, 'hud')
  return i4714
}

Deserializers["TreadmillSpeedBurstEffect"] = function (request, data, root) {
  var i4716 = root || request.c( 'TreadmillSpeedBurstEffect' )
  var i4717 = data
  request.r(i4717[0], i4717[1], 0, i4716, 'iconMaterial')
  request.r(i4717[2], i4717[3], 0, i4716, 'burstItemPrefab')
  i4716.poolCapacity = i4717[4]
  i4716.playerOffset = new pc.Vec3( i4717[5], i4717[6], i4717[7] )
  i4716.coneAngle = i4717[8]
  i4716.minimumSpreadDistance = i4717[9]
  i4716.maximumSpreadDistance = i4717[10]
  i4716.spreadDuration = i4717[11]
  i4716.holdDuration = i4717[12]
  i4716.attractDuration = i4717[13]
  i4716.attractFadeStart = i4717[14]
  i4716.attractEndScale = i4717[15]
  request.r(i4717[16], i4717[17], 0, i4716, 'viewCamera')
  return i4716
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterController"] = function (request, data, root) {
  var i4718 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterController' )
  var i4719 = data
  i4718.enabled = !!i4719[0]
  i4718.center = new pc.Vec3( i4719[1], i4719[2], i4719[3] )
  i4718.radius = i4719[4]
  i4718.height = i4719[5]
  i4718.minMoveDistance = i4719[6]
  i4718.skinWidth = i4719[7]
  i4718.enableOverlapRecovery = !!i4719[8]
  return i4718
}

Deserializers["Saeeh.EggActor"] = function (request, data, root) {
  var i4720 = root || request.c( 'Saeeh.EggActor' )
  var i4721 = data
  i4720.isBot = !!i4721[0]
  i4720.botIndex = i4721[1]
  request.r(i4721[2], i4721[3], 0, i4720, 'motor')
  request.r(i4721[4], i4721[5], 0, i4720, 'footstepDust')
  request.r(i4721[6], i4721[7], 0, i4720, 'landingDust')
  return i4720
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i4722 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i4723 = data
  request.r(i4723[0], i4723[1], 0, i4722, 'm_FirstSelected')
  i4722.m_sendNavigationEvents = !!i4723[2]
  i4722.m_DragThreshold = i4723[3]
  return i4722
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i4724 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i4725 = data
  i4724.m_HorizontalAxis = i4725[0]
  i4724.m_VerticalAxis = i4725[1]
  i4724.m_SubmitButton = i4725[2]
  i4724.m_CancelButton = i4725[3]
  i4724.m_InputActionsPerSecond = i4725[4]
  i4724.m_RepeatDelay = i4725[5]
  i4724.m_ForceModuleActive = !!i4725[6]
  i4724.m_SendPointerHoverToParent = !!i4725[7]
  return i4724
}

Deserializers["LunaController"] = function (request, data, root) {
  var i4726 = root || request.c( 'LunaController' )
  var i4727 = data
  request.r(i4727[0], i4727[1], 0, i4726, 'AppLogo')
  i4726.AppName = i4727[2]
  i4726.LimitTimePlay = !!i4727[3]
  i4726.TimePlay = i4727[4]
  i4726.CTAOnTutorialCompletion = !!i4727[5]
  i4726.CTAOnStealTap = !!i4727[6]
  i4726.CTAOnIncubateTap = !!i4727[7]
  i4726.CTAOnHatchTap = !!i4727[8]
  i4726.CTAOnEggHatch = !!i4727[9]
  i4726.CTAOnTutorialTreadmillRun = !!i4727[10]
  i4726.CTAOnMovement = !!i4727[11]
  i4726.MovementSeconds = i4727[12]
  var i4729 = i4727[13]
  var i4728 = []
  for(var i = 0; i < i4729.length; i += 2) {
  request.r(i4729[i + 0], i4729[i + 1], 2, i4728, '')
  }
  i4726.CTA = i4728
  request.r(i4727[14], i4727[15], 0, i4726, 'interactionButton')
  request.r(i4727[16], i4727[17], 0, i4726, 'endCard')
  return i4726
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i4730 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i4731 = data
  i4730.ambientIntensity = i4731[0]
  i4730.reflectionIntensity = i4731[1]
  i4730.ambientMode = i4731[2]
  i4730.ambientLight = new pc.Color(i4731[3], i4731[4], i4731[5], i4731[6])
  i4730.ambientSkyColor = new pc.Color(i4731[7], i4731[8], i4731[9], i4731[10])
  i4730.ambientGroundColor = new pc.Color(i4731[11], i4731[12], i4731[13], i4731[14])
  i4730.ambientEquatorColor = new pc.Color(i4731[15], i4731[16], i4731[17], i4731[18])
  i4730.fogColor = new pc.Color(i4731[19], i4731[20], i4731[21], i4731[22])
  i4730.fogEndDistance = i4731[23]
  i4730.fogStartDistance = i4731[24]
  i4730.fogDensity = i4731[25]
  i4730.fog = !!i4731[26]
  request.r(i4731[27], i4731[28], 0, i4730, 'skybox')
  i4730.fogMode = i4731[29]
  var i4733 = i4731[30]
  var i4732 = []
  for(var i = 0; i < i4733.length; i += 1) {
    i4732.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i4733[i + 0]) );
  }
  i4730.lightmaps = i4732
  i4730.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i4731[31], i4730.lightProbes)
  i4730.lightmapsMode = i4731[32]
  i4730.mixedBakeMode = i4731[33]
  i4730.environmentLightingMode = i4731[34]
  i4730.ambientProbe = new pc.SphericalHarmonicsL2(i4731[35])
  request.r(i4731[36], i4731[37], 0, i4730, 'customReflection')
  request.r(i4731[38], i4731[39], 0, i4730, 'defaultReflection')
  i4730.defaultReflectionMode = i4731[40]
  i4730.defaultReflectionResolution = i4731[41]
  i4730.sunLightObjectId = i4731[42]
  i4730.pixelLightCount = i4731[43]
  i4730.defaultReflectionHDR = !!i4731[44]
  i4730.hasLightDataAsset = !!i4731[45]
  i4730.hasManualGenerate = !!i4731[46]
  return i4730
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i4736 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i4737 = data
  request.r(i4737[0], i4737[1], 0, i4736, 'lightmapColor')
  request.r(i4737[2], i4737[3], 0, i4736, 'lightmapDirection')
  request.r(i4737[4], i4737[5], 0, i4736, 'shadowMask')
  return i4736
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i4738 = root || new UnityEngine.LightProbes()
  var i4739 = data
  return i4738
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i4744 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i4745 = data
  var i4747 = i4745[0]
  var i4746 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i4747.length; i += 1) {
    i4746.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i4747[i + 0]));
  }
  i4744.ShaderCompilationErrors = i4746
  i4744.name = i4745[1]
  i4744.guid = i4745[2]
  var i4749 = i4745[3]
  var i4748 = []
  for(var i = 0; i < i4749.length; i += 1) {
    i4748.push( i4749[i + 0] );
  }
  i4744.shaderDefinedKeywords = i4748
  var i4751 = i4745[4]
  var i4750 = []
  for(var i = 0; i < i4751.length; i += 1) {
    i4750.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i4751[i + 0]) );
  }
  i4744.passes = i4750
  var i4753 = i4745[5]
  var i4752 = []
  for(var i = 0; i < i4753.length; i += 1) {
    i4752.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i4753[i + 0]) );
  }
  i4744.usePasses = i4752
  var i4755 = i4745[6]
  var i4754 = []
  for(var i = 0; i < i4755.length; i += 1) {
    i4754.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i4755[i + 0]) );
  }
  i4744.defaultParameterValues = i4754
  request.r(i4745[7], i4745[8], 0, i4744, 'unityFallbackShader')
  i4744.readDepth = !!i4745[9]
  i4744.hasDepthOnlyPass = !!i4745[10]
  i4744.isCreatedByShaderGraph = !!i4745[11]
  i4744.disableBatching = !!i4745[12]
  i4744.compiled = !!i4745[13]
  return i4744
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i4758 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i4759 = data
  i4758.shaderName = i4759[0]
  i4758.errorMessage = i4759[1]
  return i4758
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i4764 = root || new pc.UnityShaderPass()
  var i4765 = data
  i4764.id = i4765[0]
  i4764.subShaderIndex = i4765[1]
  i4764.name = i4765[2]
  i4764.passType = i4765[3]
  i4764.grabPassTextureName = i4765[4]
  i4764.usePass = !!i4765[5]
  i4764.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[6], i4764.zTest)
  i4764.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[7], i4764.zWrite)
  i4764.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[8], i4764.culling)
  i4764.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i4765[9], i4764.blending)
  i4764.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i4765[10], i4764.alphaBlending)
  i4764.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[11], i4764.colorWriteMask)
  i4764.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[12], i4764.offsetUnits)
  i4764.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[13], i4764.offsetFactor)
  i4764.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[14], i4764.stencilRef)
  i4764.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[15], i4764.stencilReadMask)
  i4764.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4765[16], i4764.stencilWriteMask)
  i4764.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i4765[17], i4764.stencilOp)
  i4764.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i4765[18], i4764.stencilOpFront)
  i4764.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i4765[19], i4764.stencilOpBack)
  var i4767 = i4765[20]
  var i4766 = []
  for(var i = 0; i < i4767.length; i += 1) {
    i4766.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i4767[i + 0]) );
  }
  i4764.tags = i4766
  var i4769 = i4765[21]
  var i4768 = []
  for(var i = 0; i < i4769.length; i += 1) {
    i4768.push( i4769[i + 0] );
  }
  i4764.passDefinedKeywords = i4768
  var i4771 = i4765[22]
  var i4770 = []
  for(var i = 0; i < i4771.length; i += 1) {
    i4770.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i4771[i + 0]) );
  }
  i4764.passDefinedKeywordGroups = i4770
  var i4773 = i4765[23]
  var i4772 = []
  for(var i = 0; i < i4773.length; i += 1) {
    i4772.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i4773[i + 0]) );
  }
  i4764.variants = i4772
  var i4775 = i4765[24]
  var i4774 = []
  for(var i = 0; i < i4775.length; i += 1) {
    i4774.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i4775[i + 0]) );
  }
  i4764.excludedVariants = i4774
  i4764.hasDepthReader = !!i4765[25]
  return i4764
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i4776 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i4777 = data
  i4776.val = i4777[0]
  i4776.name = i4777[1]
  return i4776
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i4778 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i4779 = data
  i4778.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4779[0], i4778.src)
  i4778.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4779[1], i4778.dst)
  i4778.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4779[2], i4778.op)
  return i4778
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i4780 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i4781 = data
  i4780.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4781[0], i4780.pass)
  i4780.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4781[1], i4780.fail)
  i4780.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4781[2], i4780.zFail)
  i4780.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4781[3], i4780.comp)
  return i4780
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i4784 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i4785 = data
  i4784.name = i4785[0]
  i4784.value = i4785[1]
  return i4784
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i4788 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i4789 = data
  var i4791 = i4789[0]
  var i4790 = []
  for(var i = 0; i < i4791.length; i += 1) {
    i4790.push( i4791[i + 0] );
  }
  i4788.keywords = i4790
  i4788.hasDiscard = !!i4789[1]
  return i4788
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i4794 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i4795 = data
  i4794.passId = i4795[0]
  i4794.subShaderIndex = i4795[1]
  var i4797 = i4795[2]
  var i4796 = []
  for(var i = 0; i < i4797.length; i += 1) {
    i4796.push( i4797[i + 0] );
  }
  i4794.keywords = i4796
  i4794.vertexProgram = i4795[3]
  i4794.fragmentProgram = i4795[4]
  i4794.exportedForWebGl2 = !!i4795[5]
  i4794.readDepth = !!i4795[6]
  return i4794
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i4800 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i4801 = data
  request.r(i4801[0], i4801[1], 0, i4800, 'shader')
  i4800.pass = i4801[2]
  return i4800
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i4804 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i4805 = data
  i4804.name = i4805[0]
  i4804.type = i4805[1]
  i4804.value = new pc.Vec4( i4805[2], i4805[3], i4805[4], i4805[5] )
  i4804.textureValue = i4805[6]
  i4804.shaderPropertyFlag = i4805[7]
  return i4804
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i4806 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i4807 = data
  i4806.name = i4807[0]
  request.r(i4807[1], i4807[2], 0, i4806, 'texture')
  i4806.aabb = i4807[3]
  i4806.vertices = i4807[4]
  i4806.triangles = i4807[5]
  i4806.textureRect = UnityEngine.Rect.MinMaxRect(i4807[6], i4807[7], i4807[8], i4807[9])
  i4806.packedRect = UnityEngine.Rect.MinMaxRect(i4807[10], i4807[11], i4807[12], i4807[13])
  i4806.border = new pc.Vec4( i4807[14], i4807[15], i4807[16], i4807[17] )
  i4806.transparency = i4807[18]
  i4806.bounds = i4807[19]
  i4806.pixelsPerUnit = i4807[20]
  i4806.textureWidth = i4807[21]
  i4806.textureHeight = i4807[22]
  i4806.nativeSize = new pc.Vec2( i4807[23], i4807[24] )
  i4806.pivot = new pc.Vec2( i4807[25], i4807[26] )
  i4806.textureRectOffset = new pc.Vec2( i4807[27], i4807[28] )
  return i4806
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i4808 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i4809 = data
  i4808.name = i4809[0]
  return i4808
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i4810 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i4811 = data
  i4810.name = i4811[0]
  i4810.wrapMode = i4811[1]
  i4810.isLooping = !!i4811[2]
  i4810.length = i4811[3]
  var i4813 = i4811[4]
  var i4812 = []
  for(var i = 0; i < i4813.length; i += 1) {
    i4812.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i4813[i + 0]) );
  }
  i4810.curves = i4812
  var i4815 = i4811[5]
  var i4814 = []
  for(var i = 0; i < i4815.length; i += 1) {
    i4814.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i4815[i + 0]) );
  }
  i4810.events = i4814
  i4810.halfPrecision = !!i4811[6]
  i4810._frameRate = i4811[7]
  i4810.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i4811[8], i4810.localBounds)
  i4810.hasMuscleCurves = !!i4811[9]
  var i4817 = i4811[10]
  var i4816 = []
  for(var i = 0; i < i4817.length; i += 1) {
    i4816.push( i4817[i + 0] );
  }
  i4810.clipMuscleConstant = i4816
  i4810.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i4811[11], i4810.clipBindingConstant)
  return i4810
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i4820 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i4821 = data
  i4820.path = i4821[0]
  i4820.hash = i4821[1]
  i4820.componentType = i4821[2]
  i4820.property = i4821[3]
  i4820.keys = i4821[4]
  var i4823 = i4821[5]
  var i4822 = []
  for(var i = 0; i < i4823.length; i += 1) {
    i4822.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i4823[i + 0]) );
  }
  i4820.objectReferenceKeys = i4822
  return i4820
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i4826 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i4827 = data
  i4826.time = i4827[0]
  request.r(i4827[1], i4827[2], 0, i4826, 'value')
  return i4826
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i4830 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i4831 = data
  i4830.functionName = i4831[0]
  i4830.floatParameter = i4831[1]
  i4830.intParameter = i4831[2]
  i4830.stringParameter = i4831[3]
  request.r(i4831[4], i4831[5], 0, i4830, 'objectReferenceParameter')
  i4830.time = i4831[6]
  return i4830
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i4832 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i4833 = data
  i4832.center = new pc.Vec3( i4833[0], i4833[1], i4833[2] )
  i4832.extends = new pc.Vec3( i4833[3], i4833[4], i4833[5] )
  return i4832
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i4836 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i4837 = data
  var i4839 = i4837[0]
  var i4838 = []
  for(var i = 0; i < i4839.length; i += 1) {
    i4838.push( i4839[i + 0] );
  }
  i4836.genericBindings = i4838
  var i4841 = i4837[1]
  var i4840 = []
  for(var i = 0; i < i4841.length; i += 1) {
    i4840.push( i4841[i + 0] );
  }
  i4836.pptrCurveMapping = i4840
  return i4836
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i4842 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i4843 = data
  i4842.name = i4843[0]
  var i4845 = i4843[1]
  var i4844 = []
  for(var i = 0; i < i4845.length; i += 1) {
    i4844.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i4845[i + 0]) );
  }
  i4842.layers = i4844
  var i4847 = i4843[2]
  var i4846 = []
  for(var i = 0; i < i4847.length; i += 1) {
    i4846.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i4847[i + 0]) );
  }
  i4842.parameters = i4846
  i4842.animationClips = i4843[3]
  i4842.avatarUnsupported = i4843[4]
  return i4842
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i4850 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i4851 = data
  i4850.name = i4851[0]
  i4850.defaultWeight = i4851[1]
  i4850.blendingMode = i4851[2]
  i4850.avatarMask = i4851[3]
  i4850.syncedLayerIndex = i4851[4]
  i4850.syncedLayerAffectsTiming = !!i4851[5]
  i4850.syncedLayers = i4851[6]
  i4850.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i4851[7], i4850.stateMachine)
  return i4850
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i4852 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i4853 = data
  i4852.id = i4853[0]
  i4852.name = i4853[1]
  i4852.path = i4853[2]
  var i4855 = i4853[3]
  var i4854 = []
  for(var i = 0; i < i4855.length; i += 1) {
    i4854.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i4855[i + 0]) );
  }
  i4852.states = i4854
  var i4857 = i4853[4]
  var i4856 = []
  for(var i = 0; i < i4857.length; i += 1) {
    i4856.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i4857[i + 0]) );
  }
  i4852.machines = i4856
  var i4859 = i4853[5]
  var i4858 = []
  for(var i = 0; i < i4859.length; i += 1) {
    i4858.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i4859[i + 0]) );
  }
  i4852.entryStateTransitions = i4858
  var i4861 = i4853[6]
  var i4860 = []
  for(var i = 0; i < i4861.length; i += 1) {
    i4860.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i4861[i + 0]) );
  }
  i4852.exitStateTransitions = i4860
  var i4863 = i4853[7]
  var i4862 = []
  for(var i = 0; i < i4863.length; i += 1) {
    i4862.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i4863[i + 0]) );
  }
  i4852.anyStateTransitions = i4862
  i4852.defaultStateId = i4853[8]
  return i4852
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i4866 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i4867 = data
  i4866.id = i4867[0]
  i4866.name = i4867[1]
  i4866.cycleOffset = i4867[2]
  i4866.cycleOffsetParameter = i4867[3]
  i4866.cycleOffsetParameterActive = !!i4867[4]
  i4866.mirror = !!i4867[5]
  i4866.mirrorParameter = i4867[6]
  i4866.mirrorParameterActive = !!i4867[7]
  i4866.motionId = i4867[8]
  i4866.nameHash = i4867[9]
  i4866.fullPathHash = i4867[10]
  i4866.speed = i4867[11]
  i4866.speedParameter = i4867[12]
  i4866.speedParameterActive = !!i4867[13]
  i4866.tag = i4867[14]
  i4866.tagHash = i4867[15]
  i4866.writeDefaultValues = !!i4867[16]
  var i4869 = i4867[17]
  var i4868 = []
  for(var i = 0; i < i4869.length; i += 2) {
  request.r(i4869[i + 0], i4869[i + 1], 2, i4868, '')
  }
  i4866.behaviours = i4868
  var i4871 = i4867[18]
  var i4870 = []
  for(var i = 0; i < i4871.length; i += 1) {
    i4870.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i4871[i + 0]) );
  }
  i4866.transitions = i4870
  return i4866
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i4876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i4877 = data
  i4876.fullPath = i4877[0]
  i4876.canTransitionToSelf = !!i4877[1]
  i4876.duration = i4877[2]
  i4876.exitTime = i4877[3]
  i4876.hasExitTime = !!i4877[4]
  i4876.hasFixedDuration = !!i4877[5]
  i4876.interruptionSource = i4877[6]
  i4876.offset = i4877[7]
  i4876.orderedInterruption = !!i4877[8]
  i4876.destinationStateId = i4877[9]
  i4876.isExit = !!i4877[10]
  i4876.mute = !!i4877[11]
  i4876.solo = !!i4877[12]
  var i4879 = i4877[13]
  var i4878 = []
  for(var i = 0; i < i4879.length; i += 1) {
    i4878.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i4879[i + 0]) );
  }
  i4876.conditions = i4878
  return i4876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i4882 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i4883 = data
  i4882.mode = i4883[0]
  i4882.parameter = i4883[1]
  i4882.threshold = i4883[2]
  return i4882
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i4888 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i4889 = data
  i4888.destinationStateId = i4889[0]
  i4888.isExit = !!i4889[1]
  i4888.mute = !!i4889[2]
  i4888.solo = !!i4889[3]
  var i4891 = i4889[4]
  var i4890 = []
  for(var i = 0; i < i4891.length; i += 1) {
    i4890.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i4891[i + 0]) );
  }
  i4888.conditions = i4890
  return i4888
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i4894 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i4895 = data
  i4894.defaultBool = !!i4895[0]
  i4894.defaultFloat = i4895[1]
  i4894.defaultInt = i4895[2]
  i4894.name = i4895[3]
  i4894.nameHash = i4895[4]
  i4894.type = i4895[5]
  return i4894
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i4896 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i4897 = data
  i4896.name = i4897[0]
  i4896.bytes64 = i4897[1]
  i4896.data = i4897[2]
  return i4896
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i4898 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i4899 = data
  i4898.normalStyle = i4899[0]
  i4898.normalSpacingOffset = i4899[1]
  i4898.boldStyle = i4899[2]
  i4898.boldSpacing = i4899[3]
  i4898.italicStyle = i4899[4]
  i4898.tabSize = i4899[5]
  request.r(i4899[6], i4899[7], 0, i4898, 'atlas')
  i4898.m_SourceFontFileGUID = i4899[8]
  i4898.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i4899[9], i4898.m_CreationSettings)
  request.r(i4899[10], i4899[11], 0, i4898, 'm_SourceFontFile')
  i4898.m_SourceFontFilePath = i4899[12]
  i4898.m_AtlasPopulationMode = i4899[13]
  i4898.InternalDynamicOS = !!i4899[14]
  var i4901 = i4899[15]
  var i4900 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i4901.length; i += 1) {
    i4900.add(request.d('UnityEngine.TextCore.Glyph', i4901[i + 0]));
  }
  i4898.m_GlyphTable = i4900
  var i4903 = i4899[16]
  var i4902 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i4903.length; i += 1) {
    i4902.add(request.d('TMPro.TMP_Character', i4903[i + 0]));
  }
  i4898.m_CharacterTable = i4902
  var i4905 = i4899[17]
  var i4904 = []
  for(var i = 0; i < i4905.length; i += 2) {
  request.r(i4905[i + 0], i4905[i + 1], 2, i4904, '')
  }
  i4898.m_AtlasTextures = i4904
  i4898.m_AtlasTextureIndex = i4899[18]
  i4898.m_IsMultiAtlasTexturesEnabled = !!i4899[19]
  i4898.m_GetFontFeatures = !!i4899[20]
  i4898.m_ClearDynamicDataOnBuild = !!i4899[21]
  i4898.m_AtlasWidth = i4899[22]
  i4898.m_AtlasHeight = i4899[23]
  i4898.m_AtlasPadding = i4899[24]
  i4898.m_AtlasRenderMode = i4899[25]
  var i4907 = i4899[26]
  var i4906 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i4907.length; i += 1) {
    i4906.add(request.d('UnityEngine.TextCore.GlyphRect', i4907[i + 0]));
  }
  i4898.m_UsedGlyphRects = i4906
  var i4909 = i4899[27]
  var i4908 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i4909.length; i += 1) {
    i4908.add(request.d('UnityEngine.TextCore.GlyphRect', i4909[i + 0]));
  }
  i4898.m_FreeGlyphRects = i4908
  i4898.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i4899[28], i4898.m_FontFeatureTable)
  i4898.m_ShouldReimportFontFeatures = !!i4899[29]
  var i4911 = i4899[30]
  var i4910 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i4911.length; i += 2) {
  request.r(i4911[i + 0], i4911[i + 1], 1, i4910, '')
  }
  i4898.m_FallbackFontAssetTable = i4910
  var i4913 = i4899[31]
  var i4912 = []
  for(var i = 0; i < i4913.length; i += 1) {
    i4912.push( request.d('TMPro.TMP_FontWeightPair', i4913[i + 0]) );
  }
  i4898.m_FontWeightTable = i4912
  var i4915 = i4899[32]
  var i4914 = []
  for(var i = 0; i < i4915.length; i += 1) {
    i4914.push( request.d('TMPro.TMP_FontWeightPair', i4915[i + 0]) );
  }
  i4898.fontWeights = i4914
  i4898.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i4899[33], i4898.m_fontInfo)
  var i4917 = i4899[34]
  var i4916 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i4917.length; i += 1) {
    i4916.add(request.d('TMPro.TMP_Glyph', i4917[i + 0]));
  }
  i4898.m_glyphInfoList = i4916
  i4898.m_KerningTable = request.d('TMPro.KerningTable', i4899[35], i4898.m_KerningTable)
  var i4919 = i4899[36]
  var i4918 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i4919.length; i += 2) {
  request.r(i4919[i + 0], i4919[i + 1], 1, i4918, '')
  }
  i4898.fallbackFontAssets = i4918
  i4898.m_Version = i4899[37]
  i4898.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i4899[38], i4898.m_FaceInfo)
  request.r(i4899[39], i4899[40], 0, i4898, 'm_Material')
  return i4898
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i4920 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i4921 = data
  i4920.sourceFontFileName = i4921[0]
  i4920.sourceFontFileGUID = i4921[1]
  i4920.faceIndex = i4921[2]
  i4920.pointSizeSamplingMode = i4921[3]
  i4920.pointSize = i4921[4]
  i4920.padding = i4921[5]
  i4920.paddingMode = i4921[6]
  i4920.packingMode = i4921[7]
  i4920.atlasWidth = i4921[8]
  i4920.atlasHeight = i4921[9]
  i4920.characterSetSelectionMode = i4921[10]
  i4920.characterSequence = i4921[11]
  i4920.referencedFontAssetGUID = i4921[12]
  i4920.referencedTextAssetGUID = i4921[13]
  i4920.fontStyle = i4921[14]
  i4920.fontStyleModifier = i4921[15]
  i4920.renderMode = i4921[16]
  i4920.includeFontFeatures = !!i4921[17]
  return i4920
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i4924 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i4925 = data
  i4924.m_Index = i4925[0]
  i4924.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i4925[1], i4924.m_Metrics)
  i4924.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i4925[2], i4924.m_GlyphRect)
  i4924.m_Scale = i4925[3]
  i4924.m_AtlasIndex = i4925[4]
  i4924.m_ClassDefinitionType = i4925[5]
  return i4924
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i4926 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i4927 = data
  i4926.m_Width = i4927[0]
  i4926.m_Height = i4927[1]
  i4926.m_HorizontalBearingX = i4927[2]
  i4926.m_HorizontalBearingY = i4927[3]
  i4926.m_HorizontalAdvance = i4927[4]
  return i4926
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i4928 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i4929 = data
  i4928.m_X = i4929[0]
  i4928.m_Y = i4929[1]
  i4928.m_Width = i4929[2]
  i4928.m_Height = i4929[3]
  return i4928
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i4932 = root || request.c( 'TMPro.TMP_Character' )
  var i4933 = data
  i4932.m_ElementType = i4933[0]
  i4932.m_Unicode = i4933[1]
  i4932.m_GlyphIndex = i4933[2]
  i4932.m_Scale = i4933[3]
  return i4932
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i4938 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i4939 = data
  var i4941 = i4939[0]
  var i4940 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MultipleSubstitutionRecord')))
  for(var i = 0; i < i4941.length; i += 1) {
    i4940.add(request.d('TMPro.MultipleSubstitutionRecord', i4941[i + 0]));
  }
  i4938.m_MultipleSubstitutionRecords = i4940
  var i4943 = i4939[1]
  var i4942 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.LigatureSubstitutionRecord')))
  for(var i = 0; i < i4943.length; i += 1) {
    i4942.add(request.d('TMPro.LigatureSubstitutionRecord', i4943[i + 0]));
  }
  i4938.m_LigatureSubstitutionRecords = i4942
  var i4945 = i4939[2]
  var i4944 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i4945.length; i += 1) {
    i4944.add(request.d('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord', i4945[i + 0]));
  }
  i4938.m_GlyphPairAdjustmentRecords = i4944
  var i4947 = i4939[3]
  var i4946 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToBaseAdjustmentRecord')))
  for(var i = 0; i < i4947.length; i += 1) {
    i4946.add(request.d('TMPro.MarkToBaseAdjustmentRecord', i4947[i + 0]));
  }
  i4938.m_MarkToBaseAdjustmentRecords = i4946
  var i4949 = i4939[4]
  var i4948 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToMarkAdjustmentRecord')))
  for(var i = 0; i < i4949.length; i += 1) {
    i4948.add(request.d('TMPro.MarkToMarkAdjustmentRecord', i4949[i + 0]));
  }
  i4938.m_MarkToMarkAdjustmentRecords = i4948
  return i4938
}

Deserializers["TMPro.MultipleSubstitutionRecord"] = function (request, data, root) {
  var i4952 = root || request.c( 'TMPro.MultipleSubstitutionRecord' )
  var i4953 = data
  i4952.m_TargetGlyphID = i4953[0]
  i4952.m_SubstituteGlyphIDs = i4953[1]
  return i4952
}

Deserializers["TMPro.LigatureSubstitutionRecord"] = function (request, data, root) {
  var i4956 = root || request.c( 'TMPro.LigatureSubstitutionRecord' )
  var i4957 = data
  i4956.m_ComponentGlyphIDs = i4957[0]
  i4956.m_LigatureGlyphID = i4957[1]
  return i4956
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i4960 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord' )
  var i4961 = data
  i4960.m_FirstAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i4961[0], i4960.m_FirstAdjustmentRecord)
  i4960.m_SecondAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i4961[1], i4960.m_SecondAdjustmentRecord)
  i4960.m_FeatureLookupFlags = i4961[2]
  return i4960
}

Deserializers["TMPro.MarkToBaseAdjustmentRecord"] = function (request, data, root) {
  var i4964 = root || request.c( 'TMPro.MarkToBaseAdjustmentRecord' )
  var i4965 = data
  i4964.m_BaseGlyphID = i4965[0]
  i4964.m_BaseGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i4965[1], i4964.m_BaseGlyphAnchorPoint)
  i4964.m_MarkGlyphID = i4965[2]
  i4964.m_MarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i4965[3], i4964.m_MarkPositionAdjustment)
  return i4964
}

Deserializers["TMPro.MarkToMarkAdjustmentRecord"] = function (request, data, root) {
  var i4968 = root || request.c( 'TMPro.MarkToMarkAdjustmentRecord' )
  var i4969 = data
  i4968.m_BaseMarkGlyphID = i4969[0]
  i4968.m_BaseMarkGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i4969[1], i4968.m_BaseMarkGlyphAnchorPoint)
  i4968.m_CombiningMarkGlyphID = i4969[2]
  i4968.m_CombiningMarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i4969[3], i4968.m_CombiningMarkPositionAdjustment)
  return i4968
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i4974 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i4975 = data
  request.r(i4975[0], i4975[1], 0, i4974, 'regularTypeface')
  request.r(i4975[2], i4975[3], 0, i4974, 'italicTypeface')
  return i4974
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i4976 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i4977 = data
  i4976.Name = i4977[0]
  i4976.PointSize = i4977[1]
  i4976.Scale = i4977[2]
  i4976.CharacterCount = i4977[3]
  i4976.LineHeight = i4977[4]
  i4976.Baseline = i4977[5]
  i4976.Ascender = i4977[6]
  i4976.CapHeight = i4977[7]
  i4976.Descender = i4977[8]
  i4976.CenterLine = i4977[9]
  i4976.SuperscriptOffset = i4977[10]
  i4976.SubscriptOffset = i4977[11]
  i4976.SubSize = i4977[12]
  i4976.Underline = i4977[13]
  i4976.UnderlineThickness = i4977[14]
  i4976.strikethrough = i4977[15]
  i4976.strikethroughThickness = i4977[16]
  i4976.TabWidth = i4977[17]
  i4976.Padding = i4977[18]
  i4976.AtlasWidth = i4977[19]
  i4976.AtlasHeight = i4977[20]
  return i4976
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i4980 = root || request.c( 'TMPro.TMP_Glyph' )
  var i4981 = data
  i4980.id = i4981[0]
  i4980.x = i4981[1]
  i4980.y = i4981[2]
  i4980.width = i4981[3]
  i4980.height = i4981[4]
  i4980.xOffset = i4981[5]
  i4980.yOffset = i4981[6]
  i4980.xAdvance = i4981[7]
  i4980.scale = i4981[8]
  return i4980
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i4982 = root || request.c( 'TMPro.KerningTable' )
  var i4983 = data
  var i4985 = i4983[0]
  var i4984 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i4985.length; i += 1) {
    i4984.add(request.d('TMPro.KerningPair', i4985[i + 0]));
  }
  i4982.kerningPairs = i4984
  return i4982
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i4988 = root || request.c( 'TMPro.KerningPair' )
  var i4989 = data
  i4988.xOffset = i4989[0]
  i4988.m_FirstGlyph = i4989[1]
  i4988.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i4989[2], i4988.m_FirstGlyphAdjustments)
  i4988.m_SecondGlyph = i4989[3]
  i4988.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i4989[4], i4988.m_SecondGlyphAdjustments)
  i4988.m_IgnoreSpacingAdjustments = !!i4989[5]
  return i4988
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i4990 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i4991 = data
  i4990.m_FaceIndex = i4991[0]
  i4990.m_FamilyName = i4991[1]
  i4990.m_StyleName = i4991[2]
  i4990.m_PointSize = i4991[3]
  i4990.m_Scale = i4991[4]
  i4990.m_UnitsPerEM = i4991[5]
  i4990.m_LineHeight = i4991[6]
  i4990.m_AscentLine = i4991[7]
  i4990.m_CapLine = i4991[8]
  i4990.m_MeanLine = i4991[9]
  i4990.m_Baseline = i4991[10]
  i4990.m_DescentLine = i4991[11]
  i4990.m_SuperscriptOffset = i4991[12]
  i4990.m_SuperscriptSize = i4991[13]
  i4990.m_SubscriptOffset = i4991[14]
  i4990.m_SubscriptSize = i4991[15]
  i4990.m_UnderlineOffset = i4991[16]
  i4990.m_UnderlineThickness = i4991[17]
  i4990.m_StrikethroughOffset = i4991[18]
  i4990.m_StrikethroughThickness = i4991[19]
  i4990.m_TabWidth = i4991[20]
  return i4990
}

Deserializers["Saeeh.EggGameData"] = function (request, data, root) {
  var i4992 = root || request.c( 'Saeeh.EggGameData' )
  var i4993 = data
  var i4995 = i4993[0]
  var i4994 = []
  for(var i = 0; i < i4995.length; i += 2) {
  request.r(i4995[i + 0], i4995[i + 1], 2, i4994, '')
  }
  i4992.hudSprites = i4994
  var i4997 = i4993[1]
  var i4996 = []
  for(var i = 0; i < i4997.length; i += 2) {
  request.r(i4997[i + 0], i4997[i + 1], 2, i4996, '')
  }
  i4992.fenceMeshes = i4996
  var i4999 = i4993[2]
  var i4998 = []
  for(var i = 0; i < i4999.length; i += 2) {
  request.r(i4999[i + 0], i4999[i + 1], 2, i4998, '')
  }
  i4992.fenceMaterials = i4998
  request.r(i4993[3], i4993[4], 0, i4992, 'balanceJson')
  var i5001 = i4993[5]
  var i5000 = []
  for(var i = 0; i < i5001.length; i += 1) {
    i5000.push( request.d('Saeeh.PetArt', i5001[i + 0]) );
  }
  i4992.art = i5000
  var i5003 = i4993[6]
  var i5002 = []
  for(var i = 0; i < i5003.length; i += 1) {
    i5002.push( request.d('Saeeh.ItemArt', i5003[i + 0]) );
  }
  i4992.itemArt = i5002
  request.r(i4993[7], i4993[8], 0, i4992, 'playerModel')
  request.r(i4993[9], i4993[10], 0, i4992, 'treadmillModel')
  request.r(i4993[11], i4993[12], 0, i4992, 'nestModel')
  request.r(i4993[13], i4993[14], 0, i4992, 'labelFont')
  request.r(i4993[15], i4993[16], 0, i4992, 'rareEggEffect')
  request.r(i4993[17], i4993[18], 0, i4992, 'playerView')
  request.r(i4993[19], i4993[20], 0, i4992, 'treadmillView')
  request.r(i4993[21], i4993[22], 0, i4992, 'nestView')
  request.r(i4993[23], i4993[24], 0, i4992, 'sphere')
  request.r(i4993[25], i4993[26], 0, i4992, 'cube')
  request.r(i4993[27], i4993[28], 0, i4992, 'firstHatchFireworks')
  return i4992
}

Deserializers["Saeeh.PetArt"] = function (request, data, root) {
  var i5008 = root || request.c( 'Saeeh.PetArt' )
  var i5009 = data
  i5008.id = i5009[0]
  request.r(i5009[1], i5009[2], 0, i5008, 'pet')
  request.r(i5009[3], i5009[4], 0, i5008, 'egg')
  request.r(i5009[5], i5009[6], 0, i5008, 'petIcon')
  request.r(i5009[7], i5009[8], 0, i5008, 'eggIcon')
  i5008.verticalExtent = new pc.Vec2( i5009[9], i5009[10] )
  request.r(i5009[11], i5009[12], 0, i5008, 'petView')
  request.r(i5009[13], i5009[14], 0, i5008, 'eggView')
  return i5008
}

Deserializers["Saeeh.ItemArt"] = function (request, data, root) {
  var i5012 = root || request.c( 'Saeeh.ItemArt' )
  var i5013 = data
  i5012.id = i5013[0]
  request.r(i5013[1], i5013[2], 0, i5012, 'prefab')
  request.r(i5013[3], i5013[4], 0, i5012, 'view')
  return i5012
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i5014 = root || request.c( 'TMPro.TMP_Settings' )
  var i5015 = data
  i5014.assetVersion = i5015[0]
  i5014.m_TextWrappingMode = i5015[1]
  i5014.m_enableKerning = !!i5015[2]
  var i5017 = i5015[3]
  var i5016 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i5017.length; i += 1) {
    i5016.add(i5017[i + 0]);
  }
  i5014.m_ActiveFontFeatures = i5016
  i5014.m_enableExtraPadding = !!i5015[4]
  i5014.m_enableTintAllSprites = !!i5015[5]
  i5014.m_enableParseEscapeCharacters = !!i5015[6]
  i5014.m_EnableRaycastTarget = !!i5015[7]
  i5014.m_GetFontFeaturesAtRuntime = !!i5015[8]
  i5014.m_missingGlyphCharacter = i5015[9]
  i5014.m_ClearDynamicDataOnBuild = !!i5015[10]
  i5014.m_warningsDisabled = !!i5015[11]
  request.r(i5015[12], i5015[13], 0, i5014, 'm_defaultFontAsset')
  i5014.m_defaultFontAssetPath = i5015[14]
  i5014.m_defaultFontSize = i5015[15]
  i5014.m_defaultAutoSizeMinRatio = i5015[16]
  i5014.m_defaultAutoSizeMaxRatio = i5015[17]
  i5014.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i5015[18], i5015[19] )
  i5014.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i5015[20], i5015[21] )
  i5014.m_autoSizeTextContainer = !!i5015[22]
  i5014.m_IsTextObjectScaleStatic = !!i5015[23]
  var i5019 = i5015[24]
  var i5018 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i5019.length; i += 2) {
  request.r(i5019[i + 0], i5019[i + 1], 1, i5018, '')
  }
  i5014.m_fallbackFontAssets = i5018
  i5014.m_matchMaterialPreset = !!i5015[25]
  i5014.m_HideSubTextObjects = !!i5015[26]
  request.r(i5015[27], i5015[28], 0, i5014, 'm_defaultSpriteAsset')
  i5014.m_defaultSpriteAssetPath = i5015[29]
  i5014.m_enableEmojiSupport = !!i5015[30]
  i5014.m_MissingCharacterSpriteUnicode = i5015[31]
  var i5021 = i5015[32]
  var i5020 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Asset')))
  for(var i = 0; i < i5021.length; i += 2) {
  request.r(i5021[i + 0], i5021[i + 1], 1, i5020, '')
  }
  i5014.m_EmojiFallbackTextAssets = i5020
  i5014.m_defaultColorGradientPresetsPath = i5015[33]
  request.r(i5015[34], i5015[35], 0, i5014, 'm_defaultStyleSheet')
  i5014.m_StyleSheetsResourcePath = i5015[36]
  request.r(i5015[37], i5015[38], 0, i5014, 'm_leadingCharacters')
  request.r(i5015[39], i5015[40], 0, i5014, 'm_followingCharacters')
  i5014.m_UseModernHangulLineBreakingRules = !!i5015[41]
  return i5014
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i5024 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i5025 = data
  request.r(i5025[0], i5025[1], 0, i5024, 'spriteSheet')
  var i5027 = i5025[2]
  var i5026 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i5027.length; i += 1) {
    i5026.add(request.d('TMPro.TMP_Sprite', i5027[i + 0]));
  }
  i5024.spriteInfoList = i5026
  var i5029 = i5025[3]
  var i5028 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i5029.length; i += 2) {
  request.r(i5029[i + 0], i5029[i + 1], 1, i5028, '')
  }
  i5024.fallbackSpriteAssets = i5028
  var i5031 = i5025[4]
  var i5030 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i5031.length; i += 1) {
    i5030.add(request.d('TMPro.TMP_SpriteCharacter', i5031[i + 0]));
  }
  i5024.m_SpriteCharacterTable = i5030
  var i5033 = i5025[5]
  var i5032 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i5033.length; i += 1) {
    i5032.add(request.d('TMPro.TMP_SpriteGlyph', i5033[i + 0]));
  }
  i5024.m_GlyphTable = i5032
  i5024.m_Version = i5025[6]
  i5024.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i5025[7], i5024.m_FaceInfo)
  request.r(i5025[8], i5025[9], 0, i5024, 'm_Material')
  return i5024
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i5036 = root || request.c( 'TMPro.TMP_Sprite' )
  var i5037 = data
  i5036.name = i5037[0]
  i5036.hashCode = i5037[1]
  i5036.unicode = i5037[2]
  i5036.pivot = new pc.Vec2( i5037[3], i5037[4] )
  request.r(i5037[5], i5037[6], 0, i5036, 'sprite')
  i5036.id = i5037[7]
  i5036.x = i5037[8]
  i5036.y = i5037[9]
  i5036.width = i5037[10]
  i5036.height = i5037[11]
  i5036.xOffset = i5037[12]
  i5036.yOffset = i5037[13]
  i5036.xAdvance = i5037[14]
  i5036.scale = i5037[15]
  return i5036
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i5042 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i5043 = data
  i5042.m_Name = i5043[0]
  i5042.m_ElementType = i5043[1]
  i5042.m_Unicode = i5043[2]
  i5042.m_GlyphIndex = i5043[3]
  i5042.m_Scale = i5043[4]
  return i5042
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i5046 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i5047 = data
  request.r(i5047[0], i5047[1], 0, i5046, 'sprite')
  i5046.m_Index = i5047[2]
  i5046.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i5047[3], i5046.m_Metrics)
  i5046.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i5047[4], i5046.m_GlyphRect)
  i5046.m_Scale = i5047[5]
  i5046.m_AtlasIndex = i5047[6]
  i5046.m_ClassDefinitionType = i5047[7]
  return i5046
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i5048 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i5049 = data
  var i5051 = i5049[0]
  var i5050 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i5051.length; i += 1) {
    i5050.add(request.d('TMPro.TMP_Style', i5051[i + 0]));
  }
  i5048.m_StyleList = i5050
  return i5048
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i5054 = root || request.c( 'TMPro.TMP_Style' )
  var i5055 = data
  i5054.m_Name = i5055[0]
  i5054.m_HashCode = i5055[1]
  i5054.m_OpeningDefinition = i5055[2]
  i5054.m_ClosingDefinition = i5055[3]
  i5054.m_OpeningTagArray = i5055[4]
  i5054.m_ClosingTagArray = i5055[5]
  return i5054
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i5056 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i5057 = data
  var i5059 = i5057[0]
  var i5058 = []
  for(var i = 0; i < i5059.length; i += 1) {
    i5058.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i5059[i + 0]) );
  }
  i5056.files = i5058
  i5056.componentToPrefabIds = i5057[1]
  return i5056
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i5062 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i5063 = data
  i5062.path = i5063[0]
  request.r(i5063[1], i5063[2], 0, i5062, 'unityObject')
  return i5062
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i5064 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i5065 = data
  var i5067 = i5065[0]
  var i5066 = []
  for(var i = 0; i < i5067.length; i += 1) {
    i5066.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i5067[i + 0]) );
  }
  i5064.scriptsExecutionOrder = i5066
  var i5069 = i5065[1]
  var i5068 = []
  for(var i = 0; i < i5069.length; i += 1) {
    i5068.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i5069[i + 0]) );
  }
  i5064.sortingLayers = i5068
  var i5071 = i5065[2]
  var i5070 = []
  for(var i = 0; i < i5071.length; i += 1) {
    i5070.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i5071[i + 0]) );
  }
  i5064.cullingLayers = i5070
  i5064.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i5065[3], i5064.timeSettings)
  i5064.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i5065[4], i5064.physicsSettings)
  i5064.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i5065[5], i5064.physics2DSettings)
  i5064.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i5065[6], i5064.qualitySettings)
  i5064.enableRealtimeShadows = !!i5065[7]
  i5064.enableAutoInstancing = !!i5065[8]
  i5064.enableStaticBatching = !!i5065[9]
  i5064.enableDynamicBatching = !!i5065[10]
  i5064.usePreservativeDynamicBatching = !!i5065[11]
  i5064.lightmapEncodingQuality = i5065[12]
  i5064.desiredColorSpace = i5065[13]
  var i5073 = i5065[14]
  var i5072 = []
  for(var i = 0; i < i5073.length; i += 1) {
    i5072.push( i5073[i + 0] );
  }
  i5064.allTags = i5072
  return i5064
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i5076 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i5077 = data
  i5076.name = i5077[0]
  i5076.value = i5077[1]
  return i5076
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i5080 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i5081 = data
  i5080.id = i5081[0]
  i5080.name = i5081[1]
  i5080.value = i5081[2]
  return i5080
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i5084 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i5085 = data
  i5084.id = i5085[0]
  i5084.name = i5085[1]
  return i5084
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i5086 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i5087 = data
  i5086.fixedDeltaTime = i5087[0]
  i5086.maximumDeltaTime = i5087[1]
  i5086.timeScale = i5087[2]
  i5086.maximumParticleTimestep = i5087[3]
  return i5086
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i5088 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i5089 = data
  i5088.gravity = new pc.Vec3( i5089[0], i5089[1], i5089[2] )
  i5088.defaultSolverIterations = i5089[3]
  i5088.bounceThreshold = i5089[4]
  i5088.autoSyncTransforms = !!i5089[5]
  i5088.autoSimulation = !!i5089[6]
  var i5091 = i5089[7]
  var i5090 = []
  for(var i = 0; i < i5091.length; i += 1) {
    i5090.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i5091[i + 0]) );
  }
  i5088.collisionMatrix = i5090
  return i5088
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i5094 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i5095 = data
  i5094.enabled = !!i5095[0]
  i5094.layerId = i5095[1]
  i5094.otherLayerId = i5095[2]
  return i5094
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i5096 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i5097 = data
  request.r(i5097[0], i5097[1], 0, i5096, 'material')
  i5096.gravity = new pc.Vec2( i5097[2], i5097[3] )
  i5096.positionIterations = i5097[4]
  i5096.velocityIterations = i5097[5]
  i5096.velocityThreshold = i5097[6]
  i5096.maxLinearCorrection = i5097[7]
  i5096.maxAngularCorrection = i5097[8]
  i5096.maxTranslationSpeed = i5097[9]
  i5096.maxRotationSpeed = i5097[10]
  i5096.baumgarteScale = i5097[11]
  i5096.baumgarteTOIScale = i5097[12]
  i5096.timeToSleep = i5097[13]
  i5096.linearSleepTolerance = i5097[14]
  i5096.angularSleepTolerance = i5097[15]
  i5096.defaultContactOffset = i5097[16]
  i5096.autoSimulation = !!i5097[17]
  i5096.queriesHitTriggers = !!i5097[18]
  i5096.queriesStartInColliders = !!i5097[19]
  i5096.callbacksOnDisable = !!i5097[20]
  i5096.reuseCollisionCallbacks = !!i5097[21]
  i5096.autoSyncTransforms = !!i5097[22]
  var i5099 = i5097[23]
  var i5098 = []
  for(var i = 0; i < i5099.length; i += 1) {
    i5098.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i5099[i + 0]) );
  }
  i5096.collisionMatrix = i5098
  return i5096
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i5102 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i5103 = data
  i5102.enabled = !!i5103[0]
  i5102.layerId = i5103[1]
  i5102.otherLayerId = i5103[2]
  return i5102
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i5104 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i5105 = data
  var i5107 = i5105[0]
  var i5106 = []
  for(var i = 0; i < i5107.length; i += 1) {
    i5106.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i5107[i + 0]) );
  }
  i5104.qualityLevels = i5106
  var i5109 = i5105[1]
  var i5108 = []
  for(var i = 0; i < i5109.length; i += 1) {
    i5108.push( i5109[i + 0] );
  }
  i5104.names = i5108
  i5104.shadows = i5105[2]
  i5104.anisotropicFiltering = i5105[3]
  i5104.antiAliasing = i5105[4]
  i5104.lodBias = i5105[5]
  i5104.shadowCascades = i5105[6]
  i5104.shadowDistance = i5105[7]
  i5104.shadowmaskMode = i5105[8]
  i5104.shadowProjection = i5105[9]
  i5104.shadowResolution = i5105[10]
  i5104.softParticles = !!i5105[11]
  i5104.softVegetation = !!i5105[12]
  i5104.activeColorSpace = i5105[13]
  i5104.desiredColorSpace = i5105[14]
  i5104.masterTextureLimit = i5105[15]
  i5104.maxQueuedFrames = i5105[16]
  i5104.particleRaycastBudget = i5105[17]
  i5104.pixelLightCount = i5105[18]
  i5104.realtimeReflectionProbes = !!i5105[19]
  i5104.shadowCascade2Split = i5105[20]
  i5104.shadowCascade4Split = new pc.Vec3( i5105[21], i5105[22], i5105[23] )
  i5104.streamingMipmapsActive = !!i5105[24]
  i5104.vSyncCount = i5105[25]
  i5104.asyncUploadBufferSize = i5105[26]
  i5104.asyncUploadTimeSlice = i5105[27]
  i5104.billboardsFaceCameraPosition = !!i5105[28]
  i5104.shadowNearPlaneOffset = i5105[29]
  i5104.streamingMipmapsMemoryBudget = i5105[30]
  i5104.maximumLODLevel = i5105[31]
  i5104.streamingMipmapsAddAllCameras = !!i5105[32]
  i5104.streamingMipmapsMaxLevelReduction = i5105[33]
  i5104.streamingMipmapsRenderersPerFrame = i5105[34]
  i5104.resolutionScalingFixedDPIFactor = i5105[35]
  i5104.streamingMipmapsMaxFileIORequests = i5105[36]
  i5104.currentQualityLevel = i5105[37]
  return i5104
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i5112 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i5113 = data
  i5112.name = i5113[0]
  var i5115 = i5113[1]
  var i5114 = []
  for(var i = 0; i < i5115.length; i += 1) {
    i5114.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i5115[i + 0]) );
  }
  i5112.tos = i5114
  var i5117 = i5113[2]
  var i5116 = []
  for(var i = 0; i < i5117.length; i += 1) {
    i5116.push( i5117[i + 0] );
  }
  i5112.constant = i5116
  i5112.isValid = !!i5113[3]
  i5112.isHuman = !!i5113[4]
  i5112.hasRootMotion = !!i5113[5]
  return i5112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i5120 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i5121 = data
  i5120.hash = i5121[0]
  i5120.path = i5121[1]
  return i5120
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask"] = function (request, data, root) {
  var i5122 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask' )
  var i5123 = data
  i5122.name = i5123[0]
  var i5125 = i5123[1]
  var i5124 = []
  for(var i = 0; i < i5125.length; i += 1) {
    i5124.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement', i5125[i + 0]) );
  }
  i5122.elements = i5124
  i5122.mask = i5123[2]
  return i5122
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement"] = function (request, data, root) {
  var i5128 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement' )
  var i5129 = data
  i5128.path = i5129[0]
  i5128.weight = i5129[1]
  i5128.hash = i5129[2]
  return i5128
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i5130 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i5131 = data
  request.r(i5131[0], i5131[1], 0, i5130, 'm_ObjectArgument')
  i5130.m_ObjectArgumentAssemblyTypeName = i5131[2]
  i5130.m_IntArgument = i5131[3]
  i5130.m_FloatArgument = i5131[4]
  i5130.m_StringArgument = i5131[5]
  i5130.m_BoolArgument = !!i5131[6]
  return i5130
}

Deserializers["UnityEngine.EventSystems.EventTrigger+TriggerEvent"] = function (request, data, root) {
  var i5132 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+TriggerEvent' )
  var i5133 = data
  i5132.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i5133[0], i5132.m_PersistentCalls)
  return i5132
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i5136 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i5137 = data
  i5136.weight = i5137[0]
  i5136.vertices = i5137[1]
  i5136.normals = i5137[2]
  i5136.tangents = i5137[3]
  return i5136
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord"] = function (request, data, root) {
  var i5138 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord' )
  var i5139 = data
  i5138.m_GlyphIndex = i5139[0]
  i5138.m_GlyphValueRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphValueRecord', i5139[1], i5138.m_GlyphValueRecord)
  return i5138
}

Deserializers["TMPro.GlyphAnchorPoint"] = function (request, data, root) {
  var i5140 = root || request.c( 'TMPro.GlyphAnchorPoint' )
  var i5141 = data
  i5140.m_XCoordinate = i5141[0]
  i5140.m_YCoordinate = i5141[1]
  return i5140
}

Deserializers["TMPro.MarkPositionAdjustment"] = function (request, data, root) {
  var i5142 = root || request.c( 'TMPro.MarkPositionAdjustment' )
  var i5143 = data
  i5142.m_XPositionAdjustment = i5143[0]
  i5142.m_YPositionAdjustment = i5143[1]
  return i5142
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i5144 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i5145 = data
  i5144.xPlacement = i5145[0]
  i5144.yPlacement = i5145[1]
  i5144.xAdvance = i5145[2]
  i5144.yAdvance = i5145[3]
  return i5144
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphValueRecord"] = function (request, data, root) {
  var i5146 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphValueRecord' )
  var i5147 = data
  i5146.m_XPlacement = i5147[0]
  i5146.m_YPlacement = i5147[1]
  i5146.m_XAdvance = i5147[2]
  i5146.m_YAdvance = i5147[3]
  return i5146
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

Deserializers.buildID = "ef8d4fbb-2e54-42dd-8abc-0a7ec357a960";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

