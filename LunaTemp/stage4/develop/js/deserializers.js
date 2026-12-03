var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i860 = root || request.c( 'UnityEngine.JointSpring' )
  var i861 = data
  i860.spring = i861[0]
  i860.damper = i861[1]
  i860.targetPosition = i861[2]
  return i860
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i862 = root || request.c( 'UnityEngine.JointMotor' )
  var i863 = data
  i862.m_TargetVelocity = i863[0]
  i862.m_Force = i863[1]
  i862.m_FreeSpin = i863[2]
  return i862
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i864 = root || request.c( 'UnityEngine.JointLimits' )
  var i865 = data
  i864.m_Min = i865[0]
  i864.m_Max = i865[1]
  i864.m_Bounciness = i865[2]
  i864.m_BounceMinVelocity = i865[3]
  i864.m_ContactDistance = i865[4]
  i864.minBounce = i865[5]
  i864.maxBounce = i865[6]
  return i864
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i866 = root || request.c( 'UnityEngine.JointDrive' )
  var i867 = data
  i866.m_PositionSpring = i867[0]
  i866.m_PositionDamper = i867[1]
  i866.m_MaximumForce = i867[2]
  i866.m_UseAcceleration = i867[3]
  return i866
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i868 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i869 = data
  i868.m_Spring = i869[0]
  i868.m_Damper = i869[1]
  return i868
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i870 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i871 = data
  i870.m_Limit = i871[0]
  i870.m_Bounciness = i871[1]
  i870.m_ContactDistance = i871[2]
  return i870
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i872 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i873 = data
  i872.m_ExtremumSlip = i873[0]
  i872.m_ExtremumValue = i873[1]
  i872.m_AsymptoteSlip = i873[2]
  i872.m_AsymptoteValue = i873[3]
  i872.m_Stiffness = i873[4]
  return i872
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i874 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i875 = data
  i874.m_LowerAngle = i875[0]
  i874.m_UpperAngle = i875[1]
  return i874
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i876 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i877 = data
  i876.m_MotorSpeed = i877[0]
  i876.m_MaximumMotorTorque = i877[1]
  return i876
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i878 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i879 = data
  i878.m_DampingRatio = i879[0]
  i878.m_Frequency = i879[1]
  i878.m_Angle = i879[2]
  return i878
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i880 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i881 = data
  i880.m_LowerTranslation = i881[0]
  i880.m_UpperTranslation = i881[1]
  return i880
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i882 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i883 = data
  i882.name = i883[0]
  i882.width = i883[1]
  i882.height = i883[2]
  i882.mipmapCount = i883[3]
  i882.anisoLevel = i883[4]
  i882.filterMode = i883[5]
  i882.hdr = !!i883[6]
  i882.format = i883[7]
  i882.wrapMode = i883[8]
  i882.alphaIsTransparency = !!i883[9]
  i882.alphaSource = i883[10]
  i882.graphicsFormat = i883[11]
  i882.sRGBTexture = !!i883[12]
  i882.desiredColorSpace = i883[13]
  i882.wrapU = i883[14]
  i882.wrapV = i883[15]
  return i882
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i884 = root || new pc.UnityMaterial()
  var i885 = data
  i884.name = i885[0]
  request.r(i885[1], i885[2], 0, i884, 'shader')
  i884.renderQueue = i885[3]
  i884.enableInstancing = !!i885[4]
  var i887 = i885[5]
  var i886 = []
  for(var i = 0; i < i887.length; i += 1) {
    i886.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i887[i + 0]) );
  }
  i884.floatParameters = i886
  var i889 = i885[6]
  var i888 = []
  for(var i = 0; i < i889.length; i += 1) {
    i888.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i889[i + 0]) );
  }
  i884.colorParameters = i888
  var i891 = i885[7]
  var i890 = []
  for(var i = 0; i < i891.length; i += 1) {
    i890.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i891[i + 0]) );
  }
  i884.vectorParameters = i890
  var i893 = i885[8]
  var i892 = []
  for(var i = 0; i < i893.length; i += 1) {
    i892.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i893[i + 0]) );
  }
  i884.textureParameters = i892
  var i895 = i885[9]
  var i894 = []
  for(var i = 0; i < i895.length; i += 1) {
    i894.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i895[i + 0]) );
  }
  i884.materialFlags = i894
  return i884
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i898 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i899 = data
  i898.name = i899[0]
  i898.value = i899[1]
  return i898
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i903 = data
  i902.name = i903[0]
  i902.value = new pc.Color(i903[1], i903[2], i903[3], i903[4])
  return i902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i906 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i907 = data
  i906.name = i907[0]
  i906.value = new pc.Vec4( i907[1], i907[2], i907[3], i907[4] )
  return i906
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i910 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i911 = data
  i910.name = i911[0]
  request.r(i911[1], i911[2], 0, i910, 'value')
  return i910
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i914 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i915 = data
  i914.name = i915[0]
  i914.enabled = !!i915[1]
  return i914
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i916 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i917 = data
  i916.position = new pc.Vec3( i917[0], i917[1], i917[2] )
  i916.scale = new pc.Vec3( i917[3], i917[4], i917[5] )
  i916.rotation = new pc.Quat(i917[6], i917[7], i917[8], i917[9])
  return i916
}

Deserializers["Saeeh.EggHud"] = function (request, data, root) {
  var i918 = root || request.c( 'Saeeh.EggHud' )
  var i919 = data
  var i921 = i919[0]
  var i920 = []
  for(var i = 0; i < i921.length; i += 2) {
  request.r(i921[i + 0], i921[i + 1], 2, i920, '')
  }
  i918.pocketIcons = i920
  request.r(i919[1], i919[2], 0, i918, 'speed')
  request.r(i919[3], i919[4], 0, i918, 'sun')
  request.r(i919[5], i919[6], 0, i918, 'firstPocketIcon')
  request.r(i919[7], i919[8], 0, i918, 'dropControl')
  request.r(i919[9], i919[10], 0, i918, 'guideBanner')
  request.r(i919[11], i919[12], 0, i918, 'tutorialRunBar')
  request.r(i919[13], i919[14], 0, i918, 'dailyBadge')
  request.r(i919[15], i919[16], 0, i918, 'phaseFrame')
  request.r(i919[17], i919[18], 0, i918, 'moveHand')
  request.r(i919[19], i919[20], 0, i918, 'holdHand')
  request.r(i919[21], i919[22], 0, i918, 'dropHand')
  request.r(i919[23], i919[24], 0, i918, 'tapHand')
  request.r(i919[25], i919[26], 0, i918, 'bagPanel')
  request.r(i919[27], i919[28], 0, i918, 'blockPanel')
  var i923 = i919[29]
  var i922 = []
  for(var i = 0; i < i923.length; i += 2) {
  request.r(i923[i + 0], i923[i + 1], 2, i922, '')
  }
  i918.tabFaces = i922
  var i925 = i919[30]
  var i924 = []
  for(var i = 0; i < i925.length; i += 2) {
  request.r(i925[i + 0], i925[i + 1], 2, i924, '')
  }
  i918.tabLabels = i924
  var i927 = i919[31]
  var i926 = []
  for(var i = 0; i < i927.length; i += 2) {
  request.r(i927[i + 0], i927[i + 1], 2, i926, '')
  }
  i918.slotDragEvents = i926
  request.r(i919[32], i919[33], 0, i918, 'cardPrefab')
  request.r(i919[34], i919[35], 0, i918, 'bagScroll')
  request.r(i919[36], i919[37], 0, i918, 'dragPreview')
  request.r(i919[38], i919[39], 0, i918, 'endWallLogo')
  request.r(i919[40], i919[41], 0, i918, 'endWallTitle')
  request.r(i919[42], i919[43], 0, i918, 'popupOpenClip')
  request.r(i919[44], i919[45], 0, i918, 'popupAudio')
  var i929 = i919[46]
  var i928 = []
  for(var i = 0; i < i929.length; i += 1) {
    i928.push( request.d('Saeeh.EggHud+PopupBinding', i929[i + 0]) );
  }
  i918.popupBindings = i928
  request.r(i919[47], i919[48], 0, i918, 'playworks')
  request.r(i919[49], i919[50], 0, i918, 'root')
  request.r(i919[51], i919[52], 0, i918, 'stats')
  request.r(i919[53], i919[54], 0, i918, 'phase')
  request.r(i919[55], i919[56], 0, i918, 'notice')
  request.r(i919[57], i919[58], 0, i918, 'guide')
  request.r(i919[59], i919[60], 0, i918, 'holdBar')
  var i931 = i919[61]
  var i930 = []
  for(var i = 0; i < i931.length; i += 2) {
  request.r(i931[i + 0], i931[i + 1], 2, i930, '')
  }
  i918.hudButtons = i930
  request.r(i919[62], i919[63], 0, i918, 'stick')
  request.r(i919[64], i919[65], 0, i918, 'interact')
  request.r(i919[66], i919[67], 0, i918, 'hatchIcon')
  request.r(i919[68], i919[69], 0, i918, 'interactIcon')
  request.r(i919[70], i919[71], 0, i918, 'lookArea')
  request.r(i919[72], i919[73], 0, i918, 'chaseWarning')
  request.r(i919[74], i919[75], 0, i918, 'chaseVignette')
  request.r(i919[76], i919[77], 0, i918, 'runTitleFill')
  request.r(i919[78], i919[79], 0, i918, 'chaseMusic')
  var i933 = i919[80]
  var i932 = []
  for(var i = 0; i < i933.length; i += 2) {
  request.r(i933[i + 0], i933[i + 1], 2, i932, '')
  }
  i918.bagTabs = i932
  return i918
}

Deserializers["Saeeh.EggHud+PopupBinding"] = function (request, data, root) {
  var i942 = root || request.c( 'Saeeh.EggHud+PopupBinding' )
  var i943 = data
  i942.key = i943[0]
  request.r(i943[1], i943[2], 0, i942, 'panel')
  request.r(i943[3], i943[4], 0, i942, 'background')
  request.r(i943[5], i943[6], 0, i942, 'close')
  return i942
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i946 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i947 = data
  request.r(i947[0], i947[1], 0, i946, 'clip')
  request.r(i947[2], i947[3], 0, i946, 'outputAudioMixerGroup')
  i946.playOnAwake = !!i947[4]
  i946.loop = !!i947[5]
  i946.time = i947[6]
  i946.volume = i947[7]
  i946.pitch = i947[8]
  i946.enabled = !!i947[9]
  return i946
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i948 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i949 = data
  i948.pivot = new pc.Vec2( i949[0], i949[1] )
  i948.anchorMin = new pc.Vec2( i949[2], i949[3] )
  i948.anchorMax = new pc.Vec2( i949[4], i949[5] )
  i948.sizeDelta = new pc.Vec2( i949[6], i949[7] )
  i948.anchoredPosition3D = new pc.Vec3( i949[8], i949[9], i949[10] )
  i948.rotation = new pc.Quat(i949[11], i949[12], i949[13], i949[14])
  i948.scale = new pc.Vec3( i949[15], i949[16], i949[17] )
  return i948
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i950 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i951 = data
  i950.planeDistance = i951[0]
  i950.referencePixelsPerUnit = i951[1]
  i950.isFallbackOverlay = !!i951[2]
  i950.renderMode = i951[3]
  i950.renderOrder = i951[4]
  i950.sortingLayerName = i951[5]
  i950.sortingOrder = i951[6]
  i950.scaleFactor = i951[7]
  request.r(i951[8], i951[9], 0, i950, 'worldCamera')
  i950.overrideSorting = !!i951[10]
  i950.pixelPerfect = !!i951[11]
  i950.targetDisplay = i951[12]
  i950.overridePixelPerfect = !!i951[13]
  i950.enabled = !!i951[14]
  return i950
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i952 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i953 = data
  i952.m_UiScaleMode = i953[0]
  i952.m_ReferencePixelsPerUnit = i953[1]
  i952.m_ScaleFactor = i953[2]
  i952.m_ReferenceResolution = new pc.Vec2( i953[3], i953[4] )
  i952.m_ScreenMatchMode = i953[5]
  i952.m_MatchWidthOrHeight = i953[6]
  i952.m_PhysicalUnit = i953[7]
  i952.m_FallbackScreenDPI = i953[8]
  i952.m_DefaultSpriteDPI = i953[9]
  i952.m_DynamicPixelsPerUnit = i953[10]
  i952.m_PresetInfoIsWorld = !!i953[11]
  return i952
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i954 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i955 = data
  i954.m_IgnoreReversedGraphics = !!i955[0]
  i954.m_BlockingObjects = i955[1]
  i954.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i955[2] )
  return i954
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i956 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i957 = data
  i956.cullTransparentMesh = !!i957[0]
  return i956
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i958 = root || request.c( 'UnityEngine.UI.Image' )
  var i959 = data
  request.r(i959[0], i959[1], 0, i958, 'm_Sprite')
  i958.m_Type = i959[2]
  i958.m_PreserveAspect = !!i959[3]
  i958.m_FillCenter = !!i959[4]
  i958.m_FillMethod = i959[5]
  i958.m_FillAmount = i959[6]
  i958.m_FillClockwise = !!i959[7]
  i958.m_FillOrigin = i959[8]
  i958.m_UseSpriteMesh = !!i959[9]
  i958.m_PixelsPerUnitMultiplier = i959[10]
  request.r(i959[11], i959[12], 0, i958, 'm_Material')
  i958.m_Maskable = !!i959[13]
  i958.m_Color = new pc.Color(i959[14], i959[15], i959[16], i959[17])
  i958.m_RaycastTarget = !!i959[18]
  i958.m_RaycastPadding = new pc.Vec4( i959[19], i959[20], i959[21], i959[22] )
  return i958
}

Deserializers["PortableLookArea"] = function (request, data, root) {
  var i960 = root || request.c( 'PortableLookArea' )
  var i961 = data
  i960.sensitivity = i961[0]
  i960.rightHalfOnly = !!i961[1]
  return i960
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i962 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i963 = data
  i962.name = i963[0]
  i962.tagId = i963[1]
  i962.enabled = !!i963[2]
  i962.isStatic = !!i963[3]
  i962.layer = i963[4]
  return i962
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i964 = root || request.c( 'UnityEngine.UI.Button' )
  var i965 = data
  i964.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i965[0], i964.m_OnClick)
  i964.m_Navigation = request.d('UnityEngine.UI.Navigation', i965[1], i964.m_Navigation)
  i964.m_Transition = i965[2]
  i964.m_Colors = request.d('UnityEngine.UI.ColorBlock', i965[3], i964.m_Colors)
  i964.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i965[4], i964.m_SpriteState)
  i964.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i965[5], i964.m_AnimationTriggers)
  i964.m_Interactable = !!i965[6]
  request.r(i965[7], i965[8], 0, i964, 'm_TargetGraphic')
  return i964
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i966 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i967 = data
  i966.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i967[0], i966.m_PersistentCalls)
  return i966
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i968 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i969 = data
  var i971 = i969[0]
  var i970 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i971.length; i += 1) {
    i970.add(request.d('UnityEngine.Events.PersistentCall', i971[i + 0]));
  }
  i968.m_Calls = i970
  return i968
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i974 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i975 = data
  request.r(i975[0], i975[1], 0, i974, 'm_Target')
  i974.m_TargetAssemblyTypeName = i975[2]
  i974.m_MethodName = i975[3]
  i974.m_Mode = i975[4]
  i974.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i975[5], i974.m_Arguments)
  i974.m_CallState = i975[6]
  return i974
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i976 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i977 = data
  i976.m_Mode = i977[0]
  i976.m_WrapAround = !!i977[1]
  request.r(i977[2], i977[3], 0, i976, 'm_SelectOnUp')
  request.r(i977[4], i977[5], 0, i976, 'm_SelectOnDown')
  request.r(i977[6], i977[7], 0, i976, 'm_SelectOnLeft')
  request.r(i977[8], i977[9], 0, i976, 'm_SelectOnRight')
  return i976
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i978 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i979 = data
  i978.m_NormalColor = new pc.Color(i979[0], i979[1], i979[2], i979[3])
  i978.m_HighlightedColor = new pc.Color(i979[4], i979[5], i979[6], i979[7])
  i978.m_PressedColor = new pc.Color(i979[8], i979[9], i979[10], i979[11])
  i978.m_SelectedColor = new pc.Color(i979[12], i979[13], i979[14], i979[15])
  i978.m_DisabledColor = new pc.Color(i979[16], i979[17], i979[18], i979[19])
  i978.m_ColorMultiplier = i979[20]
  i978.m_FadeDuration = i979[21]
  return i978
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i980 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i981 = data
  request.r(i981[0], i981[1], 0, i980, 'm_HighlightedSprite')
  request.r(i981[2], i981[3], 0, i980, 'm_PressedSprite')
  request.r(i981[4], i981[5], 0, i980, 'm_SelectedSprite')
  request.r(i981[6], i981[7], 0, i980, 'm_DisabledSprite')
  return i980
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i982 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i983 = data
  i982.m_NormalTrigger = i983[0]
  i982.m_HighlightedTrigger = i983[1]
  i982.m_PressedTrigger = i983[2]
  i982.m_SelectedTrigger = i983[3]
  i982.m_DisabledTrigger = i983[4]
  return i982
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i984 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i985 = data
  i984.m_hasFontAssetChanged = !!i985[0]
  request.r(i985[1], i985[2], 0, i984, 'm_baseMaterial')
  i984.m_maskOffset = new pc.Vec4( i985[3], i985[4], i985[5], i985[6] )
  i984.m_text = i985[7]
  i984.m_isRightToLeft = !!i985[8]
  request.r(i985[9], i985[10], 0, i984, 'm_fontAsset')
  request.r(i985[11], i985[12], 0, i984, 'm_sharedMaterial')
  var i987 = i985[13]
  var i986 = []
  for(var i = 0; i < i987.length; i += 2) {
  request.r(i987[i + 0], i987[i + 1], 2, i986, '')
  }
  i984.m_fontSharedMaterials = i986
  request.r(i985[14], i985[15], 0, i984, 'm_fontMaterial')
  var i989 = i985[16]
  var i988 = []
  for(var i = 0; i < i989.length; i += 2) {
  request.r(i989[i + 0], i989[i + 1], 2, i988, '')
  }
  i984.m_fontMaterials = i988
  i984.m_fontColor32 = UnityEngine.Color32.ConstructColor(i985[17], i985[18], i985[19], i985[20])
  i984.m_fontColor = new pc.Color(i985[21], i985[22], i985[23], i985[24])
  i984.m_enableVertexGradient = !!i985[25]
  i984.m_colorMode = i985[26]
  i984.m_fontColorGradient = request.d('TMPro.VertexGradient', i985[27], i984.m_fontColorGradient)
  request.r(i985[28], i985[29], 0, i984, 'm_fontColorGradientPreset')
  request.r(i985[30], i985[31], 0, i984, 'm_spriteAsset')
  i984.m_tintAllSprites = !!i985[32]
  request.r(i985[33], i985[34], 0, i984, 'm_StyleSheet')
  i984.m_TextStyleHashCode = i985[35]
  i984.m_overrideHtmlColors = !!i985[36]
  i984.m_faceColor = UnityEngine.Color32.ConstructColor(i985[37], i985[38], i985[39], i985[40])
  i984.m_fontSize = i985[41]
  i984.m_fontSizeBase = i985[42]
  i984.m_fontWeight = i985[43]
  i984.m_enableAutoSizing = !!i985[44]
  i984.m_fontSizeMin = i985[45]
  i984.m_fontSizeMax = i985[46]
  i984.m_fontStyle = i985[47]
  i984.m_HorizontalAlignment = i985[48]
  i984.m_VerticalAlignment = i985[49]
  i984.m_textAlignment = i985[50]
  i984.m_characterSpacing = i985[51]
  i984.m_characterHorizontalScale = i985[52]
  i984.m_wordSpacing = i985[53]
  i984.m_lineSpacing = i985[54]
  i984.m_lineSpacingMax = i985[55]
  i984.m_paragraphSpacing = i985[56]
  i984.m_charWidthMaxAdj = i985[57]
  i984.m_TextWrappingMode = i985[58]
  i984.m_wordWrappingRatios = i985[59]
  i984.m_overflowMode = i985[60]
  request.r(i985[61], i985[62], 0, i984, 'm_linkedTextComponent')
  request.r(i985[63], i985[64], 0, i984, 'parentLinkedComponent')
  i984.m_enableKerning = !!i985[65]
  var i991 = i985[66]
  var i990 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i991.length; i += 1) {
    i990.add(i991[i + 0]);
  }
  i984.m_ActiveFontFeatures = i990
  i984.m_enableExtraPadding = !!i985[67]
  i984.checkPaddingRequired = !!i985[68]
  i984.m_isRichText = !!i985[69]
  i984.m_parseCtrlCharacters = !!i985[70]
  i984.m_isOrthographic = !!i985[71]
  i984.m_isCullingEnabled = !!i985[72]
  i984.m_horizontalMapping = i985[73]
  i984.m_verticalMapping = i985[74]
  i984.m_uvLineOffset = i985[75]
  i984.m_geometrySortingOrder = i985[76]
  i984.m_IsTextObjectScaleStatic = !!i985[77]
  i984.m_VertexBufferAutoSizeReduction = !!i985[78]
  i984.m_useMaxVisibleDescender = !!i985[79]
  i984.m_pageToDisplay = i985[80]
  i984.m_margin = new pc.Vec4( i985[81], i985[82], i985[83], i985[84] )
  i984.m_isUsingLegacyAnimationComponent = !!i985[85]
  i984.m_isVolumetricText = !!i985[86]
  request.r(i985[87], i985[88], 0, i984, 'm_Material')
  i984.m_EmojiFallbackSupport = !!i985[89]
  i984.m_Maskable = !!i985[90]
  i984.m_Color = new pc.Color(i985[91], i985[92], i985[93], i985[94])
  i984.m_RaycastTarget = !!i985[95]
  i984.m_RaycastPadding = new pc.Vec4( i985[96], i985[97], i985[98], i985[99] )
  return i984
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i994 = root || request.c( 'TMPro.VertexGradient' )
  var i995 = data
  i994.topLeft = new pc.Color(i995[0], i995[1], i995[2], i995[3])
  i994.topRight = new pc.Color(i995[4], i995[5], i995[6], i995[7])
  i994.bottomLeft = new pc.Color(i995[8], i995[9], i995[10], i995[11])
  i994.bottomRight = new pc.Color(i995[12], i995[13], i995[14], i995[15])
  return i994
}

Deserializers["Saeeh.VirtualStick"] = function (request, data, root) {
  var i998 = root || request.c( 'Saeeh.VirtualStick' )
  var i999 = data
  request.r(i999[0], i999[1], 0, i998, 'knob')
  request.r(i999[2], i999[3], 0, i998, 'moveGuide')
  return i998
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animation"] = function (request, data, root) {
  var i1000 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animation' )
  var i1001 = data
  i1000.playAutomatically = !!i1001[0]
  request.r(i1001[1], i1001[2], 0, i1000, 'clip')
  var i1003 = i1001[3]
  var i1002 = []
  for(var i = 0; i < i1003.length; i += 2) {
  request.r(i1003[i + 0], i1003[i + 1], 2, i1002, '')
  }
  i1000.clips = i1002
  i1000.wrapMode = i1001[4]
  i1000.enabled = !!i1001[5]
  return i1000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i1006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i1007 = data
  i1006.m_Alpha = i1007[0]
  i1006.m_Interactable = !!i1007[1]
  i1006.m_BlocksRaycasts = !!i1007[2]
  i1006.m_IgnoreParentGroups = !!i1007[3]
  i1006.enabled = !!i1007[4]
  return i1006
}

Deserializers["HandTutMoveJoyStick"] = function (request, data, root) {
  var i1008 = root || request.c( 'HandTutMoveJoyStick' )
  var i1009 = data
  request.r(i1009[0], i1009[1], 0, i1008, 'hand')
  request.r(i1009[2], i1009[3], 0, i1008, 'handGroup')
  request.r(i1009[4], i1009[5], 0, i1008, 'handAnim')
  request.r(i1009[6], i1009[7], 0, i1008, 'demoKnob')
  i1008.radius = i1009[8]
  i1008.startAngle = i1009[9]
  i1008.dragDuration = i1009[10]
  i1008.circleDuration = i1009[11]
  i1008.fadeDuration = i1009[12]
  i1008.loopDelay = i1009[13]
  return i1008
}

Deserializers["LookAreaPassthrough"] = function (request, data, root) {
  var i1010 = root || request.c( 'LookAreaPassthrough' )
  var i1011 = data
  request.r(i1011[0], i1011[1], 0, i1010, 'lookArea')
  return i1010
}

Deserializers["Saeeh.HoldButton"] = function (request, data, root) {
  var i1012 = root || request.c( 'Saeeh.HoldButton' )
  var i1013 = data
  i1012.Held = !!i1013[0]
  return i1012
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i1014 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i1015 = data
  request.r(i1015[0], i1015[1], 0, i1014, 'm_Texture')
  i1014.m_UVRect = UnityEngine.Rect.MinMaxRect(i1015[2], i1015[3], i1015[4], i1015[5])
  request.r(i1015[6], i1015[7], 0, i1014, 'm_Material')
  i1014.m_Maskable = !!i1015[8]
  i1014.m_Color = new pc.Color(i1015[9], i1015[10], i1015[11], i1015[12])
  i1014.m_RaycastTarget = !!i1015[13]
  i1014.m_RaycastPadding = new pc.Vec4( i1015[14], i1015[15], i1015[16], i1015[17] )
  return i1014
}

Deserializers["Saeeh.InventoryTabButton"] = function (request, data, root) {
  var i1016 = root || request.c( 'Saeeh.InventoryTabButton' )
  var i1017 = data
  request.r(i1017[0], i1017[1], 0, i1016, 'highlight')
  i1016.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i1017[2], i1016.m_OnClick)
  i1016.m_Navigation = request.d('UnityEngine.UI.Navigation', i1017[3], i1016.m_Navigation)
  i1016.m_Transition = i1017[4]
  i1016.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1017[5], i1016.m_Colors)
  i1016.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1017[6], i1016.m_SpriteState)
  i1016.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1017[7], i1016.m_AnimationTriggers)
  i1016.m_Interactable = !!i1017[8]
  request.r(i1017[9], i1017[10], 0, i1016, 'm_TargetGraphic')
  return i1016
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i1018 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i1019 = data
  request.r(i1019[0], i1019[1], 0, i1018, 'm_Content')
  i1018.m_Horizontal = !!i1019[2]
  i1018.m_Vertical = !!i1019[3]
  i1018.m_MovementType = i1019[4]
  i1018.m_Elasticity = i1019[5]
  i1018.m_Inertia = !!i1019[6]
  i1018.m_DecelerationRate = i1019[7]
  i1018.m_ScrollSensitivity = i1019[8]
  request.r(i1019[9], i1019[10], 0, i1018, 'm_Viewport')
  request.r(i1019[11], i1019[12], 0, i1018, 'm_HorizontalScrollbar')
  request.r(i1019[13], i1019[14], 0, i1018, 'm_VerticalScrollbar')
  i1018.m_HorizontalScrollbarVisibility = i1019[15]
  i1018.m_VerticalScrollbarVisibility = i1019[16]
  i1018.m_HorizontalScrollbarSpacing = i1019[17]
  i1018.m_VerticalScrollbarSpacing = i1019[18]
  i1018.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i1019[19], i1018.m_OnValueChanged)
  return i1018
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i1020 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i1021 = data
  i1020.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1021[0], i1020.m_PersistentCalls)
  return i1020
}

Deserializers["UnityEngine.UI.RectMask2D"] = function (request, data, root) {
  var i1022 = root || request.c( 'UnityEngine.UI.RectMask2D' )
  var i1023 = data
  i1022.m_Padding = new pc.Vec4( i1023[0], i1023[1], i1023[2], i1023[3] )
  i1022.m_Softness = new pc.Vec2( i1023[4], i1023[5] )
  return i1022
}

Deserializers["UnityEngine.UI.GridLayoutGroup"] = function (request, data, root) {
  var i1024 = root || request.c( 'UnityEngine.UI.GridLayoutGroup' )
  var i1025 = data
  i1024.m_StartCorner = i1025[0]
  i1024.m_StartAxis = i1025[1]
  i1024.m_CellSize = new pc.Vec2( i1025[2], i1025[3] )
  i1024.m_Spacing = new pc.Vec2( i1025[4], i1025[5] )
  i1024.m_Constraint = i1025[6]
  i1024.m_ConstraintCount = i1025[7]
  i1024.m_Padding = UnityEngine.RectOffset.FromPaddings(i1025[8], i1025[9], i1025[10], i1025[11])
  i1024.m_ChildAlignment = i1025[12]
  return i1024
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i1026 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i1027 = data
  i1026.m_HorizontalFit = i1027[0]
  i1026.m_VerticalFit = i1027[1]
  return i1026
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i1028 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i1029 = data
  request.r(i1029[0], i1029[1], 0, i1028, 'm_HandleRect')
  i1028.m_Direction = i1029[2]
  i1028.m_Value = i1029[3]
  i1028.m_Size = i1029[4]
  i1028.m_NumberOfSteps = i1029[5]
  i1028.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i1029[6], i1028.m_OnValueChanged)
  i1028.m_Navigation = request.d('UnityEngine.UI.Navigation', i1029[7], i1028.m_Navigation)
  i1028.m_Transition = i1029[8]
  i1028.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1029[9], i1028.m_Colors)
  i1028.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1029[10], i1028.m_SpriteState)
  i1028.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1029[11], i1028.m_AnimationTriggers)
  i1028.m_Interactable = !!i1029[12]
  request.r(i1029[13], i1029[14], 0, i1028, 'm_TargetGraphic')
  return i1028
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i1030 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i1031 = data
  i1030.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1031[0], i1030.m_PersistentCalls)
  return i1030
}

Deserializers["UnityEngine.EventSystems.EventTrigger"] = function (request, data, root) {
  var i1032 = root || request.c( 'UnityEngine.EventSystems.EventTrigger' )
  var i1033 = data
  var i1035 = i1033[0]
  var i1034 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.EventSystems.EventTrigger+Entry')))
  for(var i = 0; i < i1035.length; i += 1) {
    i1034.add(request.d('UnityEngine.EventSystems.EventTrigger+Entry', i1035[i + 0]));
  }
  i1032.m_Delegates = i1034
  return i1032
}

Deserializers["UnityEngine.EventSystems.EventTrigger+Entry"] = function (request, data, root) {
  var i1038 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+Entry' )
  var i1039 = data
  i1038.eventID = i1039[0]
  i1038.callback = request.d('UnityEngine.EventSystems.EventTrigger+TriggerEvent', i1039[1], i1038.callback)
  return i1038
}

Deserializers["Saeeh.PlayNowPulse"] = function (request, data, root) {
  var i1040 = root || request.c( 'Saeeh.PlayNowPulse' )
  var i1041 = data
  return i1040
}

Deserializers["UnityEngine.UI.Slider"] = function (request, data, root) {
  var i1042 = root || request.c( 'UnityEngine.UI.Slider' )
  var i1043 = data
  request.r(i1043[0], i1043[1], 0, i1042, 'm_FillRect')
  request.r(i1043[2], i1043[3], 0, i1042, 'm_HandleRect')
  i1042.m_Direction = i1043[4]
  i1042.m_MinValue = i1043[5]
  i1042.m_MaxValue = i1043[6]
  i1042.m_WholeNumbers = !!i1043[7]
  i1042.m_Value = i1043[8]
  i1042.m_OnValueChanged = request.d('UnityEngine.UI.Slider+SliderEvent', i1043[9], i1042.m_OnValueChanged)
  i1042.m_Navigation = request.d('UnityEngine.UI.Navigation', i1043[10], i1042.m_Navigation)
  i1042.m_Transition = i1043[11]
  i1042.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1043[12], i1042.m_Colors)
  i1042.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1043[13], i1042.m_SpriteState)
  i1042.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1043[14], i1042.m_AnimationTriggers)
  i1042.m_Interactable = !!i1043[15]
  request.r(i1043[16], i1043[17], 0, i1042, 'm_TargetGraphic')
  return i1042
}

Deserializers["UnityEngine.UI.Slider+SliderEvent"] = function (request, data, root) {
  var i1044 = root || request.c( 'UnityEngine.UI.Slider+SliderEvent' )
  var i1045 = data
  i1044.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1045[0], i1044.m_PersistentCalls)
  return i1044
}

Deserializers["Saeeh.BagCardView"] = function (request, data, root) {
  var i1046 = root || request.c( 'Saeeh.BagCardView' )
  var i1047 = data
  request.r(i1047[0], i1047[1], 0, i1046, 'icon')
  request.r(i1047[2], i1047[3], 0, i1046, 'itemName')
  request.r(i1047[4], i1047[5], 0, i1046, 'weight')
  request.r(i1047[6], i1047[7], 0, i1046, 'button')
  request.r(i1047[8], i1047[9], 0, i1046, 'dragEvents')
  return i1046
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i1048 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i1049 = data
  i1048.name = i1049[0]
  i1048.halfPrecision = !!i1049[1]
  i1048.useSimplification = !!i1049[2]
  i1048.useUInt32IndexFormat = !!i1049[3]
  i1048.vertexCount = i1049[4]
  i1048.aabb = i1049[5]
  var i1051 = i1049[6]
  var i1050 = []
  for(var i = 0; i < i1051.length; i += 1) {
    i1050.push( !!i1051[i + 0] );
  }
  i1048.streams = i1050
  i1048.vertices = i1049[7]
  var i1053 = i1049[8]
  var i1052 = []
  for(var i = 0; i < i1053.length; i += 1) {
    i1052.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i1053[i + 0]) );
  }
  i1048.subMeshes = i1052
  var i1055 = i1049[9]
  var i1054 = []
  for(var i = 0; i < i1055.length; i += 16) {
    i1054.push( new pc.Mat4().setData(i1055[i + 0], i1055[i + 1], i1055[i + 2], i1055[i + 3],  i1055[i + 4], i1055[i + 5], i1055[i + 6], i1055[i + 7],  i1055[i + 8], i1055[i + 9], i1055[i + 10], i1055[i + 11],  i1055[i + 12], i1055[i + 13], i1055[i + 14], i1055[i + 15]) );
  }
  i1048.bindposes = i1054
  var i1057 = i1049[10]
  var i1056 = []
  for(var i = 0; i < i1057.length; i += 1) {
    i1056.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i1057[i + 0]) );
  }
  i1048.blendShapes = i1056
  return i1048
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i1062 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i1063 = data
  i1062.triangles = i1063[0]
  return i1062
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i1068 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i1069 = data
  i1068.name = i1069[0]
  var i1071 = i1069[1]
  var i1070 = []
  for(var i = 0; i < i1071.length; i += 1) {
    i1070.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i1071[i + 0]) );
  }
  i1068.frames = i1070
  return i1068
}

Deserializers["Saeeh.ModelView"] = function (request, data, root) {
  var i1072 = root || request.c( 'Saeeh.ModelView' )
  var i1073 = data
  var i1075 = i1073[0]
  var i1074 = []
  for(var i = 0; i < i1075.length; i += 2) {
  request.r(i1075[i + 0], i1075[i + 1], 2, i1074, '')
  }
  i1072.meshes = i1074
  var i1077 = i1073[1]
  var i1076 = []
  for(var i = 0; i < i1077.length; i += 2) {
  request.r(i1077[i + 0], i1077[i + 1], 2, i1076, '')
  }
  i1072.colliders = i1076
  var i1079 = i1073[2]
  var i1078 = []
  for(var i = 0; i < i1079.length; i += 2) {
  request.r(i1079[i + 0], i1079[i + 1], 2, i1078, '')
  }
  i1072.bodies = i1078
  request.r(i1073[3], i1073[4], 0, i1072, 'animator')
  request.r(i1073[5], i1073[6], 0, i1072, 'weaponHand')
  request.r(i1073[7], i1073[8], 0, i1072, 'leftHand')
  var i1081 = i1073[9]
  var i1080 = []
  for(var i = 0; i < i1081.length; i += 2) {
  request.r(i1081[i + 0], i1081[i + 1], 2, i1080, '')
  }
  i1072.trails = i1080
  request.r(i1073[10], i1073[11], 0, i1072, 'knockdownRecording')
  var i1083 = i1073[12]
  var i1082 = []
  for(var i = 0; i < i1083.length; i += 2) {
  request.r(i1083[i + 0], i1083[i + 1], 2, i1082, '')
  }
  i1072.knockdownBones = i1082
  return i1072
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i1094 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i1095 = data
  request.r(i1095[0], i1095[1], 0, i1094, 'animatorController')
  request.r(i1095[2], i1095[3], 0, i1094, 'avatar')
  i1094.updateMode = i1095[4]
  i1094.hasTransformHierarchy = !!i1095[5]
  i1094.applyRootMotion = !!i1095[6]
  var i1097 = i1095[7]
  var i1096 = []
  for(var i = 0; i < i1097.length; i += 2) {
  request.r(i1097[i + 0], i1097[i + 1], 2, i1096, '')
  }
  i1094.humanBones = i1096
  i1094.enabled = !!i1095[8]
  return i1094
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i1098 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i1099 = data
  request.r(i1099[0], i1099[1], 0, i1098, 'sharedMesh')
  var i1101 = i1099[2]
  var i1100 = []
  for(var i = 0; i < i1101.length; i += 2) {
  request.r(i1101[i + 0], i1101[i + 1], 2, i1100, '')
  }
  i1098.bones = i1100
  i1098.updateWhenOffscreen = !!i1099[3]
  i1098.localBounds = i1099[4]
  request.r(i1099[5], i1099[6], 0, i1098, 'rootBone')
  var i1103 = i1099[7]
  var i1102 = []
  for(var i = 0; i < i1103.length; i += 1) {
    i1102.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i1103[i + 0]) );
  }
  i1098.blendShapesWeights = i1102
  i1098.enabled = !!i1099[8]
  request.r(i1099[9], i1099[10], 0, i1098, 'sharedMaterial')
  var i1105 = i1099[11]
  var i1104 = []
  for(var i = 0; i < i1105.length; i += 2) {
  request.r(i1105[i + 0], i1105[i + 1], 2, i1104, '')
  }
  i1098.sharedMaterials = i1104
  i1098.receiveShadows = !!i1099[12]
  i1098.shadowCastingMode = i1099[13]
  i1098.sortingLayerID = i1099[14]
  i1098.sortingOrder = i1099[15]
  i1098.lightmapIndex = i1099[16]
  i1098.lightmapSceneIndex = i1099[17]
  i1098.lightmapScaleOffset = new pc.Vec4( i1099[18], i1099[19], i1099[20], i1099[21] )
  i1098.lightProbeUsage = i1099[22]
  i1098.reflectionProbeUsage = i1099[23]
  return i1098
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i1108 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i1109 = data
  i1108.weight = i1109[0]
  return i1108
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i1110 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i1111 = data
  request.r(i1111[0], i1111[1], 0, i1110, 'sharedMesh')
  return i1110
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i1112 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i1113 = data
  request.r(i1113[0], i1113[1], 0, i1112, 'additionalVertexStreams')
  i1112.enabled = !!i1113[2]
  request.r(i1113[3], i1113[4], 0, i1112, 'sharedMaterial')
  var i1115 = i1113[5]
  var i1114 = []
  for(var i = 0; i < i1115.length; i += 2) {
  request.r(i1115[i + 0], i1115[i + 1], 2, i1114, '')
  }
  i1112.sharedMaterials = i1114
  i1112.receiveShadows = !!i1113[6]
  i1112.shadowCastingMode = i1113[7]
  i1112.sortingLayerID = i1113[8]
  i1112.sortingOrder = i1113[9]
  i1112.lightmapIndex = i1113[10]
  i1112.lightmapSceneIndex = i1113[11]
  i1112.lightmapScaleOffset = new pc.Vec4( i1113[12], i1113[13], i1113[14], i1113[15] )
  i1112.lightProbeUsage = i1113[16]
  i1112.reflectionProbeUsage = i1113[17]
  return i1112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.TrailRenderer"] = function (request, data, root) {
  var i1116 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.TrailRenderer' )
  var i1117 = data
  var i1119 = i1117[0]
  var i1118 = []
  for(var i = 0; i < i1119.length; i += 3) {
    i1118.push( new pc.Vec3( i1119[i + 0], i1119[i + 1], i1119[i + 2] ) );
  }
  i1116.positions = i1118
  i1116.positionCount = i1117[1]
  i1116.time = i1117[2]
  i1116.startWidth = i1117[3]
  i1116.endWidth = i1117[4]
  i1116.widthMultiplier = i1117[5]
  i1116.autodestruct = !!i1117[6]
  i1116.emitting = !!i1117[7]
  i1116.numCornerVertices = i1117[8]
  i1116.numCapVertices = i1117[9]
  i1116.minVertexDistance = i1117[10]
  i1116.colorGradient = i1117[11] ? new pc.ColorGradient(i1117[11][0], i1117[11][1], i1117[11][2]) : null
  i1116.startColor = new pc.Color(i1117[12], i1117[13], i1117[14], i1117[15])
  i1116.endColor = new pc.Color(i1117[16], i1117[17], i1117[18], i1117[19])
  i1116.generateLightingData = !!i1117[20]
  i1116.textureMode = i1117[21]
  i1116.alignment = i1117[22]
  i1116.widthCurve = new pc.AnimationCurve( { keys_flow: i1117[23] } )
  i1116.enabled = !!i1117[24]
  request.r(i1117[25], i1117[26], 0, i1116, 'sharedMaterial')
  var i1121 = i1117[27]
  var i1120 = []
  for(var i = 0; i < i1121.length; i += 2) {
  request.r(i1121[i + 0], i1121[i + 1], 2, i1120, '')
  }
  i1116.sharedMaterials = i1120
  i1116.receiveShadows = !!i1117[28]
  i1116.shadowCastingMode = i1117[29]
  i1116.sortingLayerID = i1117[30]
  i1116.sortingOrder = i1117[31]
  i1116.lightmapIndex = i1117[32]
  i1116.lightmapSceneIndex = i1117[33]
  i1116.lightmapScaleOffset = new pc.Vec4( i1117[34], i1117[35], i1117[36], i1117[37] )
  i1116.lightProbeUsage = i1117[38]
  i1116.reflectionProbeUsage = i1117[39]
  return i1116
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i1124 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i1125 = data
  i1124.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i1125[0], i1124.main)
  i1124.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i1125[1], i1124.colorBySpeed)
  i1124.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i1125[2], i1124.colorOverLifetime)
  i1124.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i1125[3], i1124.emission)
  i1124.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i1125[4], i1124.rotationBySpeed)
  i1124.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i1125[5], i1124.rotationOverLifetime)
  i1124.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i1125[6], i1124.shape)
  i1124.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i1125[7], i1124.sizeBySpeed)
  i1124.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i1125[8], i1124.sizeOverLifetime)
  i1124.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i1125[9], i1124.textureSheetAnimation)
  i1124.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i1125[10], i1124.velocityOverLifetime)
  i1124.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i1125[11], i1124.noise)
  i1124.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i1125[12], i1124.inheritVelocity)
  i1124.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i1125[13], i1124.forceOverLifetime)
  i1124.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i1125[14], i1124.limitVelocityOverLifetime)
  i1124.useAutoRandomSeed = !!i1125[15]
  i1124.randomSeed = i1125[16]
  return i1124
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i1126 = root || new pc.ParticleSystemMain()
  var i1127 = data
  i1126.duration = i1127[0]
  i1126.loop = !!i1127[1]
  i1126.prewarm = !!i1127[2]
  i1126.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[3], i1126.startDelay)
  i1126.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[4], i1126.startLifetime)
  i1126.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[5], i1126.startSpeed)
  i1126.startSize3D = !!i1127[6]
  i1126.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[7], i1126.startSizeX)
  i1126.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[8], i1126.startSizeY)
  i1126.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[9], i1126.startSizeZ)
  i1126.startRotation3D = !!i1127[10]
  i1126.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[11], i1126.startRotationX)
  i1126.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[12], i1126.startRotationY)
  i1126.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[13], i1126.startRotationZ)
  i1126.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1127[14], i1126.startColor)
  i1126.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1127[15], i1126.gravityModifier)
  i1126.simulationSpace = i1127[16]
  request.r(i1127[17], i1127[18], 0, i1126, 'customSimulationSpace')
  i1126.simulationSpeed = i1127[19]
  i1126.useUnscaledTime = !!i1127[20]
  i1126.scalingMode = i1127[21]
  i1126.playOnAwake = !!i1127[22]
  i1126.maxParticles = i1127[23]
  i1126.emitterVelocityMode = i1127[24]
  i1126.stopAction = i1127[25]
  return i1126
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i1128 = root || new pc.MinMaxCurve()
  var i1129 = data
  i1128.mode = i1129[0]
  i1128.curveMin = new pc.AnimationCurve( { keys_flow: i1129[1] } )
  i1128.curveMax = new pc.AnimationCurve( { keys_flow: i1129[2] } )
  i1128.curveMultiplier = i1129[3]
  i1128.constantMin = i1129[4]
  i1128.constantMax = i1129[5]
  return i1128
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i1130 = root || new pc.MinMaxGradient()
  var i1131 = data
  i1130.mode = i1131[0]
  i1130.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1131[1], i1130.gradientMin)
  i1130.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1131[2], i1130.gradientMax)
  i1130.colorMin = new pc.Color(i1131[3], i1131[4], i1131[5], i1131[6])
  i1130.colorMax = new pc.Color(i1131[7], i1131[8], i1131[9], i1131[10])
  return i1130
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i1132 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i1133 = data
  i1132.mode = i1133[0]
  var i1135 = i1133[1]
  var i1134 = []
  for(var i = 0; i < i1135.length; i += 1) {
    i1134.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i1135[i + 0]) );
  }
  i1132.colorKeys = i1134
  var i1137 = i1133[2]
  var i1136 = []
  for(var i = 0; i < i1137.length; i += 1) {
    i1136.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i1137[i + 0]) );
  }
  i1132.alphaKeys = i1136
  return i1132
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i1138 = root || new pc.ParticleSystemColorBySpeed()
  var i1139 = data
  i1138.enabled = !!i1139[0]
  i1138.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1139[1], i1138.color)
  i1138.range = new pc.Vec2( i1139[2], i1139[3] )
  return i1138
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i1142 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i1143 = data
  i1142.color = new pc.Color(i1143[0], i1143[1], i1143[2], i1143[3])
  i1142.time = i1143[4]
  return i1142
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i1146 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i1147 = data
  i1146.alpha = i1147[0]
  i1146.time = i1147[1]
  return i1146
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i1148 = root || new pc.ParticleSystemColorOverLifetime()
  var i1149 = data
  i1148.enabled = !!i1149[0]
  i1148.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1149[1], i1148.color)
  return i1148
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i1150 = root || new pc.ParticleSystemEmitter()
  var i1151 = data
  i1150.enabled = !!i1151[0]
  i1150.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1151[1], i1150.rateOverTime)
  i1150.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1151[2], i1150.rateOverDistance)
  var i1153 = i1151[3]
  var i1152 = []
  for(var i = 0; i < i1153.length; i += 1) {
    i1152.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i1153[i + 0]) );
  }
  i1150.bursts = i1152
  return i1150
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i1156 = root || new pc.ParticleSystemBurst()
  var i1157 = data
  i1156.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1157[0], i1156.count)
  i1156.cycleCount = i1157[1]
  i1156.minCount = i1157[2]
  i1156.maxCount = i1157[3]
  i1156.repeatInterval = i1157[4]
  i1156.time = i1157[5]
  return i1156
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i1158 = root || new pc.ParticleSystemRotationBySpeed()
  var i1159 = data
  i1158.enabled = !!i1159[0]
  i1158.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1159[1], i1158.x)
  i1158.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1159[2], i1158.y)
  i1158.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1159[3], i1158.z)
  i1158.separateAxes = !!i1159[4]
  i1158.range = new pc.Vec2( i1159[5], i1159[6] )
  return i1158
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i1160 = root || new pc.ParticleSystemRotationOverLifetime()
  var i1161 = data
  i1160.enabled = !!i1161[0]
  i1160.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1161[1], i1160.x)
  i1160.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1161[2], i1160.y)
  i1160.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1161[3], i1160.z)
  i1160.separateAxes = !!i1161[4]
  return i1160
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i1162 = root || new pc.ParticleSystemShape()
  var i1163 = data
  i1162.enabled = !!i1163[0]
  i1162.shapeType = i1163[1]
  i1162.randomDirectionAmount = i1163[2]
  i1162.sphericalDirectionAmount = i1163[3]
  i1162.randomPositionAmount = i1163[4]
  i1162.alignToDirection = !!i1163[5]
  i1162.radius = i1163[6]
  i1162.radiusMode = i1163[7]
  i1162.radiusSpread = i1163[8]
  i1162.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1163[9], i1162.radiusSpeed)
  i1162.radiusThickness = i1163[10]
  i1162.angle = i1163[11]
  i1162.length = i1163[12]
  i1162.boxThickness = new pc.Vec3( i1163[13], i1163[14], i1163[15] )
  i1162.meshShapeType = i1163[16]
  request.r(i1163[17], i1163[18], 0, i1162, 'mesh')
  request.r(i1163[19], i1163[20], 0, i1162, 'meshRenderer')
  request.r(i1163[21], i1163[22], 0, i1162, 'skinnedMeshRenderer')
  i1162.useMeshMaterialIndex = !!i1163[23]
  i1162.meshMaterialIndex = i1163[24]
  i1162.useMeshColors = !!i1163[25]
  i1162.normalOffset = i1163[26]
  i1162.arc = i1163[27]
  i1162.arcMode = i1163[28]
  i1162.arcSpread = i1163[29]
  i1162.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1163[30], i1162.arcSpeed)
  i1162.donutRadius = i1163[31]
  i1162.position = new pc.Vec3( i1163[32], i1163[33], i1163[34] )
  i1162.rotation = new pc.Vec3( i1163[35], i1163[36], i1163[37] )
  i1162.scale = new pc.Vec3( i1163[38], i1163[39], i1163[40] )
  return i1162
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i1164 = root || new pc.ParticleSystemSizeBySpeed()
  var i1165 = data
  i1164.enabled = !!i1165[0]
  i1164.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1165[1], i1164.x)
  i1164.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1165[2], i1164.y)
  i1164.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1165[3], i1164.z)
  i1164.separateAxes = !!i1165[4]
  i1164.range = new pc.Vec2( i1165[5], i1165[6] )
  return i1164
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i1166 = root || new pc.ParticleSystemSizeOverLifetime()
  var i1167 = data
  i1166.enabled = !!i1167[0]
  i1166.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1167[1], i1166.x)
  i1166.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1167[2], i1166.y)
  i1166.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1167[3], i1166.z)
  i1166.separateAxes = !!i1167[4]
  return i1166
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i1168 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i1169 = data
  i1168.enabled = !!i1169[0]
  i1168.mode = i1169[1]
  i1168.animation = i1169[2]
  i1168.numTilesX = i1169[3]
  i1168.numTilesY = i1169[4]
  i1168.useRandomRow = !!i1169[5]
  i1168.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1169[6], i1168.frameOverTime)
  i1168.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1169[7], i1168.startFrame)
  i1168.cycleCount = i1169[8]
  i1168.rowIndex = i1169[9]
  i1168.flipU = i1169[10]
  i1168.flipV = i1169[11]
  i1168.spriteCount = i1169[12]
  var i1171 = i1169[13]
  var i1170 = []
  for(var i = 0; i < i1171.length; i += 2) {
  request.r(i1171[i + 0], i1171[i + 1], 2, i1170, '')
  }
  i1168.sprites = i1170
  return i1168
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i1174 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i1175 = data
  i1174.enabled = !!i1175[0]
  i1174.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[1], i1174.x)
  i1174.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[2], i1174.y)
  i1174.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[3], i1174.z)
  i1174.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[4], i1174.radial)
  i1174.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[5], i1174.speedModifier)
  i1174.space = i1175[6]
  i1174.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[7], i1174.orbitalX)
  i1174.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[8], i1174.orbitalY)
  i1174.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[9], i1174.orbitalZ)
  i1174.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[10], i1174.orbitalOffsetX)
  i1174.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[11], i1174.orbitalOffsetY)
  i1174.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1175[12], i1174.orbitalOffsetZ)
  return i1174
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i1176 = root || new pc.ParticleSystemNoise()
  var i1177 = data
  i1176.enabled = !!i1177[0]
  i1176.separateAxes = !!i1177[1]
  i1176.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[2], i1176.strengthX)
  i1176.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[3], i1176.strengthY)
  i1176.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[4], i1176.strengthZ)
  i1176.frequency = i1177[5]
  i1176.damping = !!i1177[6]
  i1176.octaveCount = i1177[7]
  i1176.octaveMultiplier = i1177[8]
  i1176.octaveScale = i1177[9]
  i1176.quality = i1177[10]
  i1176.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[11], i1176.scrollSpeed)
  i1176.scrollSpeedMultiplier = i1177[12]
  i1176.remapEnabled = !!i1177[13]
  i1176.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[14], i1176.remapX)
  i1176.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[15], i1176.remapY)
  i1176.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[16], i1176.remapZ)
  i1176.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[17], i1176.positionAmount)
  i1176.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[18], i1176.rotationAmount)
  i1176.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1177[19], i1176.sizeAmount)
  return i1176
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i1178 = root || new pc.ParticleSystemInheritVelocity()
  var i1179 = data
  i1178.enabled = !!i1179[0]
  i1178.mode = i1179[1]
  i1178.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1179[2], i1178.curve)
  return i1178
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i1180 = root || new pc.ParticleSystemForceOverLifetime()
  var i1181 = data
  i1180.enabled = !!i1181[0]
  i1180.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1181[1], i1180.x)
  i1180.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1181[2], i1180.y)
  i1180.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1181[3], i1180.z)
  i1180.space = i1181[4]
  i1180.randomized = !!i1181[5]
  return i1180
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i1182 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i1183 = data
  i1182.enabled = !!i1183[0]
  i1182.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1183[1], i1182.limit)
  i1182.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1183[2], i1182.limitX)
  i1182.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1183[3], i1182.limitY)
  i1182.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1183[4], i1182.limitZ)
  i1182.dampen = i1183[5]
  i1182.separateAxes = !!i1183[6]
  i1182.space = i1183[7]
  i1182.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1183[8], i1182.drag)
  i1182.multiplyDragByParticleSize = !!i1183[9]
  i1182.multiplyDragByParticleVelocity = !!i1183[10]
  return i1182
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i1184 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i1185 = data
  request.r(i1185[0], i1185[1], 0, i1184, 'mesh')
  i1184.meshCount = i1185[2]
  i1184.activeVertexStreamsCount = i1185[3]
  i1184.alignment = i1185[4]
  i1184.renderMode = i1185[5]
  i1184.sortMode = i1185[6]
  i1184.lengthScale = i1185[7]
  i1184.velocityScale = i1185[8]
  i1184.cameraVelocityScale = i1185[9]
  i1184.normalDirection = i1185[10]
  i1184.sortingFudge = i1185[11]
  i1184.minParticleSize = i1185[12]
  i1184.maxParticleSize = i1185[13]
  i1184.pivot = new pc.Vec3( i1185[14], i1185[15], i1185[16] )
  request.r(i1185[17], i1185[18], 0, i1184, 'trailMaterial')
  i1184.applyActiveColorSpace = !!i1185[19]
  i1184.enabled = !!i1185[20]
  request.r(i1185[21], i1185[22], 0, i1184, 'sharedMaterial')
  var i1187 = i1185[23]
  var i1186 = []
  for(var i = 0; i < i1187.length; i += 2) {
  request.r(i1187[i + 0], i1187[i + 1], 2, i1186, '')
  }
  i1184.sharedMaterials = i1186
  i1184.receiveShadows = !!i1185[24]
  i1184.shadowCastingMode = i1185[25]
  i1184.sortingLayerID = i1185[26]
  i1184.sortingOrder = i1185[27]
  i1184.lightmapIndex = i1185[28]
  i1184.lightmapSceneIndex = i1185[29]
  i1184.lightmapScaleOffset = new pc.Vec4( i1185[30], i1185[31], i1185[32], i1185[33] )
  i1184.lightProbeUsage = i1185[34]
  i1184.reflectionProbeUsage = i1185[35]
  return i1184
}

Deserializers["TrailUVScroll"] = function (request, data, root) {
  var i1188 = root || request.c( 'TrailUVScroll' )
  var i1189 = data
  request.r(i1189[0], i1189[1], 0, i1188, 'targetRenderer')
  i1188.materialId = i1189[2]
  i1188.scrollSpeedX = i1189[3]
  i1188.scrollSpeedY = i1189[4]
  return i1188
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i1190 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i1191 = data
  i1190.center = new pc.Vec3( i1191[0], i1191[1], i1191[2] )
  i1190.size = new pc.Vec3( i1191[3], i1191[4], i1191[5] )
  i1190.enabled = !!i1191[6]
  i1190.isTrigger = !!i1191[7]
  request.r(i1191[8], i1191[9], 0, i1190, 'material')
  return i1190
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SphereCollider"] = function (request, data, root) {
  var i1192 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SphereCollider' )
  var i1193 = data
  i1192.center = new pc.Vec3( i1193[0], i1193[1], i1193[2] )
  i1192.radius = i1193[3]
  i1192.enabled = !!i1193[4]
  i1192.isTrigger = !!i1193[5]
  request.r(i1193[6], i1193[7], 0, i1192, 'material')
  return i1192
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i1194 = root || request.c( 'TMPro.TextMeshPro' )
  var i1195 = data
  i1194._SortingLayer = i1195[0]
  i1194._SortingLayerID = i1195[1]
  i1194._SortingOrder = i1195[2]
  i1194.m_hasFontAssetChanged = !!i1195[3]
  request.r(i1195[4], i1195[5], 0, i1194, 'm_renderer')
  i1194.m_maskType = i1195[6]
  i1194.m_text = i1195[7]
  i1194.m_isRightToLeft = !!i1195[8]
  request.r(i1195[9], i1195[10], 0, i1194, 'm_fontAsset')
  request.r(i1195[11], i1195[12], 0, i1194, 'm_sharedMaterial')
  var i1197 = i1195[13]
  var i1196 = []
  for(var i = 0; i < i1197.length; i += 2) {
  request.r(i1197[i + 0], i1197[i + 1], 2, i1196, '')
  }
  i1194.m_fontSharedMaterials = i1196
  request.r(i1195[14], i1195[15], 0, i1194, 'm_fontMaterial')
  var i1199 = i1195[16]
  var i1198 = []
  for(var i = 0; i < i1199.length; i += 2) {
  request.r(i1199[i + 0], i1199[i + 1], 2, i1198, '')
  }
  i1194.m_fontMaterials = i1198
  i1194.m_fontColor32 = UnityEngine.Color32.ConstructColor(i1195[17], i1195[18], i1195[19], i1195[20])
  i1194.m_fontColor = new pc.Color(i1195[21], i1195[22], i1195[23], i1195[24])
  i1194.m_enableVertexGradient = !!i1195[25]
  i1194.m_colorMode = i1195[26]
  i1194.m_fontColorGradient = request.d('TMPro.VertexGradient', i1195[27], i1194.m_fontColorGradient)
  request.r(i1195[28], i1195[29], 0, i1194, 'm_fontColorGradientPreset')
  request.r(i1195[30], i1195[31], 0, i1194, 'm_spriteAsset')
  i1194.m_tintAllSprites = !!i1195[32]
  request.r(i1195[33], i1195[34], 0, i1194, 'm_StyleSheet')
  i1194.m_TextStyleHashCode = i1195[35]
  i1194.m_overrideHtmlColors = !!i1195[36]
  i1194.m_faceColor = UnityEngine.Color32.ConstructColor(i1195[37], i1195[38], i1195[39], i1195[40])
  i1194.m_fontSize = i1195[41]
  i1194.m_fontSizeBase = i1195[42]
  i1194.m_fontWeight = i1195[43]
  i1194.m_enableAutoSizing = !!i1195[44]
  i1194.m_fontSizeMin = i1195[45]
  i1194.m_fontSizeMax = i1195[46]
  i1194.m_fontStyle = i1195[47]
  i1194.m_HorizontalAlignment = i1195[48]
  i1194.m_VerticalAlignment = i1195[49]
  i1194.m_textAlignment = i1195[50]
  i1194.m_characterSpacing = i1195[51]
  i1194.m_characterHorizontalScale = i1195[52]
  i1194.m_wordSpacing = i1195[53]
  i1194.m_lineSpacing = i1195[54]
  i1194.m_lineSpacingMax = i1195[55]
  i1194.m_paragraphSpacing = i1195[56]
  i1194.m_charWidthMaxAdj = i1195[57]
  i1194.m_TextWrappingMode = i1195[58]
  i1194.m_wordWrappingRatios = i1195[59]
  i1194.m_overflowMode = i1195[60]
  request.r(i1195[61], i1195[62], 0, i1194, 'm_linkedTextComponent')
  request.r(i1195[63], i1195[64], 0, i1194, 'parentLinkedComponent')
  i1194.m_enableKerning = !!i1195[65]
  var i1201 = i1195[66]
  var i1200 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i1201.length; i += 1) {
    i1200.add(i1201[i + 0]);
  }
  i1194.m_ActiveFontFeatures = i1200
  i1194.m_enableExtraPadding = !!i1195[67]
  i1194.checkPaddingRequired = !!i1195[68]
  i1194.m_isRichText = !!i1195[69]
  i1194.m_parseCtrlCharacters = !!i1195[70]
  i1194.m_isOrthographic = !!i1195[71]
  i1194.m_isCullingEnabled = !!i1195[72]
  i1194.m_horizontalMapping = i1195[73]
  i1194.m_verticalMapping = i1195[74]
  i1194.m_uvLineOffset = i1195[75]
  i1194.m_geometrySortingOrder = i1195[76]
  i1194.m_IsTextObjectScaleStatic = !!i1195[77]
  i1194.m_VertexBufferAutoSizeReduction = !!i1195[78]
  i1194.m_useMaxVisibleDescender = !!i1195[79]
  i1194.m_pageToDisplay = i1195[80]
  i1194.m_margin = new pc.Vec4( i1195[81], i1195[82], i1195[83], i1195[84] )
  i1194.m_isUsingLegacyAnimationComponent = !!i1195[85]
  i1194.m_isVolumetricText = !!i1195[86]
  request.r(i1195[87], i1195[88], 0, i1194, 'm_Material')
  i1194.m_EmojiFallbackSupport = !!i1195[89]
  i1194.m_Maskable = !!i1195[90]
  i1194.m_Color = new pc.Color(i1195[91], i1195[92], i1195[93], i1195[94])
  i1194.m_RaycastTarget = !!i1195[95]
  i1194.m_RaycastPadding = new pc.Vec4( i1195[96], i1195[97], i1195[98], i1195[99] )
  return i1194
}

Deserializers["TreadmillSpeedBurstItem"] = function (request, data, root) {
  var i1202 = root || request.c( 'TreadmillSpeedBurstItem' )
  var i1203 = data
  request.r(i1203[0], i1203[1], 0, i1202, 'iconRenderer')
  request.r(i1203[2], i1203[3], 0, i1202, 'valueText')
  return i1202
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i1204 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i1205 = data
  i1204.color = new pc.Color(i1205[0], i1205[1], i1205[2], i1205[3])
  request.r(i1205[4], i1205[5], 0, i1204, 'sprite')
  i1204.flipX = !!i1205[6]
  i1204.flipY = !!i1205[7]
  i1204.drawMode = i1205[8]
  i1204.size = new pc.Vec2( i1205[9], i1205[10] )
  i1204.tileMode = i1205[11]
  i1204.adaptiveModeThreshold = i1205[12]
  i1204.maskInteraction = i1205[13]
  i1204.spriteSortPoint = i1205[14]
  i1204.enabled = !!i1205[15]
  request.r(i1205[16], i1205[17], 0, i1204, 'sharedMaterial')
  var i1207 = i1205[18]
  var i1206 = []
  for(var i = 0; i < i1207.length; i += 2) {
  request.r(i1207[i + 0], i1207[i + 1], 2, i1206, '')
  }
  i1204.sharedMaterials = i1206
  i1204.receiveShadows = !!i1205[19]
  i1204.shadowCastingMode = i1205[20]
  i1204.sortingLayerID = i1205[21]
  i1204.sortingOrder = i1205[22]
  i1204.lightmapIndex = i1205[23]
  i1204.lightmapSceneIndex = i1205[24]
  i1204.lightmapScaleOffset = new pc.Vec4( i1205[25], i1205[26], i1205[27], i1205[28] )
  i1204.lightProbeUsage = i1205[29]
  i1204.reflectionProbeUsage = i1205[30]
  return i1204
}

Deserializers["Saeeh.WorldBillboard"] = function (request, data, root) {
  var i1208 = root || request.c( 'Saeeh.WorldBillboard' )
  var i1209 = data
  request.r(i1209[0], i1209[1], 0, i1208, 'text')
  request.r(i1209[2], i1209[3], 0, i1208, 'star')
  request.r(i1209[4], i1209[5], 0, i1208, 'labelRenderer')
  return i1208
}

Deserializers["EggWorldInfo"] = function (request, data, root) {
  var i1210 = root || request.c( 'EggWorldInfo' )
  var i1211 = data
  request.r(i1211[0], i1211[1], 0, i1210, 'titleText')
  request.r(i1211[2], i1211[3], 0, i1210, 'cooldownText')
  var i1213 = i1211[4]
  var i1212 = []
  for(var i = 0; i < i1213.length; i += 4) {
    i1212.push( new pc.Color(i1213[i + 0], i1213[i + 1], i1213[i + 2], i1213[i + 3]) );
  }
  i1210.rarityColors = i1212
  i1210.saturationBoost = i1211[5]
  i1210.tint = i1211[6]
  i1210.hueShift = i1211[7]
  return i1210
}

Deserializers["PetIncomePopup"] = function (request, data, root) {
  var i1216 = root || request.c( 'PetIncomePopup' )
  var i1217 = data
  request.r(i1217[0], i1217[1], 0, i1216, 'valueText')
  i1216.lifetime = i1217[2]
  i1216.riseDistance = i1217[3]
  i1216.fontSize = i1217[4]
  i1216.textColor = new pc.Color(i1217[5], i1217[6], i1217[7], i1217[8])
  return i1216
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i1218 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i1219 = data
  i1218.name = i1219[0]
  i1218.atlasId = i1219[1]
  i1218.mipmapCount = i1219[2]
  i1218.hdr = !!i1219[3]
  i1218.size = i1219[4]
  i1218.anisoLevel = i1219[5]
  i1218.filterMode = i1219[6]
  var i1221 = i1219[7]
  var i1220 = []
  for(var i = 0; i < i1221.length; i += 4) {
    i1220.push( UnityEngine.Rect.MinMaxRect(i1221[i + 0], i1221[i + 1], i1221[i + 2], i1221[i + 3]) );
  }
  i1218.rects = i1220
  i1218.wrapU = i1219[8]
  i1218.wrapV = i1219[9]
  return i1218
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i1224 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i1225 = data
  i1224.name = i1225[0]
  i1224.index = i1225[1]
  i1224.startup = !!i1225[2]
  return i1224
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i1226 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i1227 = data
  i1226.aspect = i1227[0]
  i1226.orthographic = !!i1227[1]
  i1226.orthographicSize = i1227[2]
  i1226.backgroundColor = new pc.Color(i1227[3], i1227[4], i1227[5], i1227[6])
  i1226.nearClipPlane = i1227[7]
  i1226.farClipPlane = i1227[8]
  i1226.fieldOfView = i1227[9]
  i1226.depth = i1227[10]
  i1226.clearFlags = i1227[11]
  i1226.cullingMask = i1227[12]
  i1226.rect = i1227[13]
  request.r(i1227[14], i1227[15], 0, i1226, 'targetTexture')
  i1226.usePhysicalProperties = !!i1227[16]
  i1226.focalLength = i1227[17]
  i1226.sensorSize = new pc.Vec2( i1227[18], i1227[19] )
  i1226.lensShift = new pc.Vec2( i1227[20], i1227[21] )
  i1226.gateFit = i1227[22]
  i1226.commandBufferCount = i1227[23]
  i1226.cameraType = i1227[24]
  i1226.enabled = !!i1227[25]
  return i1226
}

Deserializers["Saeeh.EggCamera"] = function (request, data, root) {
  var i1228 = root || request.c( 'Saeeh.EggCamera' )
  var i1229 = data
  request.r(i1229[0], i1229[1], 0, i1228, 'target')
  i1228.distance = i1229[2]
  i1228.pitch = i1229[3]
  i1228.yaw = i1229[4]
  request.r(i1229[5], i1229[6], 0, i1228, 'hud')
  request.r(i1229[7], i1229[8], 0, i1228, 'sceneCamera')
  request.r(i1229[9], i1229[10], 0, i1228, 'obstacles')
  i1228.safeArea = UnityEngine.Rect.MinMaxRect(i1229[11], i1229[12], i1229[13], i1229[14])
  i1228.mapArea = UnityEngine.Rect.MinMaxRect(i1229[15], i1229[16], i1229[17], i1229[18])
  return i1228
}

Deserializers["CameraObstacleAvoider"] = function (request, data, root) {
  var i1230 = root || request.c( 'CameraObstacleAvoider' )
  var i1231 = data
  i1230.obstacleMask = UnityEngine.LayerMask.FromIntegerValue( i1231[0] )
  i1230.obstacleTag = i1231[1]
  i1230.cameraRadius = i1231[2]
  i1230.obstaclePadding = i1231[3]
  i1230.minimumDistance = i1231[4]
  i1230.returnSharpness = i1231[5]
  return i1230
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i1232 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i1233 = data
  i1232.type = i1233[0]
  i1232.color = new pc.Color(i1233[1], i1233[2], i1233[3], i1233[4])
  i1232.cullingMask = i1233[5]
  i1232.intensity = i1233[6]
  i1232.range = i1233[7]
  i1232.spotAngle = i1233[8]
  i1232.shadows = i1233[9]
  i1232.shadowNormalBias = i1233[10]
  i1232.shadowBias = i1233[11]
  i1232.shadowStrength = i1233[12]
  i1232.shadowResolution = i1233[13]
  i1232.lightmapBakeType = i1233[14]
  i1232.renderMode = i1233[15]
  request.r(i1233[16], i1233[17], 0, i1232, 'cookie')
  i1232.cookieSize = i1233[18]
  i1232.shadowNearPlane = i1233[19]
  i1232.occlusionMaskChannel = i1233[20]
  i1232.isBaked = !!i1233[21]
  i1232.mixedLightingMode = i1233[22]
  i1232.enabled = !!i1233[23]
  return i1232
}

Deserializers["SkyCycle"] = function (request, data, root) {
  var i1234 = root || request.c( 'SkyCycle' )
  var i1235 = data
  i1234.timeOfDay = i1235[0]
  i1234.dayStartHour = i1235[1]
  i1234.dayEndHour = i1235[2]
  i1234.nightHour = i1235[3]
  i1234.duskSeconds = i1235[4]
  request.r(i1235[5], i1235[6], 0, i1234, 'sunLight')
  request.r(i1235[7], i1235[8], 0, i1234, 'skyboxMaterial')
  request.r(i1235[9], i1235[10], 0, i1234, 'petMaterial')
  i1234.sunYaw = i1235[11]
  i1234.orbitTilt = i1235[12]
  i1234.sunIntensity = i1235[13]
  i1234.moonIntensity = i1235[14]
  i1234.moonColor = new pc.Color(i1235[15], i1235[16], i1235[17], i1235[18])
  i1234.sunSizeDegrees = i1235[19]
  i1234.moonSizeDegrees = i1235[20]
  i1234.sunColor = i1235[21] ? new pc.ColorGradient(i1235[21][0], i1235[21][1], i1235[21][2]) : null
  i1234.skyTop = i1235[22] ? new pc.ColorGradient(i1235[22][0], i1235[22][1], i1235[22][2]) : null
  i1234.skyHorizon = i1235[23] ? new pc.ColorGradient(i1235[23][0], i1235[23][1], i1235[23][2]) : null
  i1234.skyBottom = i1235[24] ? new pc.ColorGradient(i1235[24][0], i1235[24][1], i1235[24][2]) : null
  i1234.ambientSky = i1235[25] ? new pc.ColorGradient(i1235[25][0], i1235[25][1], i1235[25][2]) : null
  i1234.ambientEquator = i1235[26] ? new pc.ColorGradient(i1235[26][0], i1235[26][1], i1235[26][2]) : null
  i1234.ambientGround = i1235[27] ? new pc.ColorGradient(i1235[27][0], i1235[27][1], i1235[27][2]) : null
  i1234.fogFollowsHorizon = !!i1235[28]
  i1234.petEmissionDay = i1235[29]
  i1234.petEmissionNight = i1235[30]
  i1234.cloudCover = i1235[31]
  i1234.cloudOpacity = i1235[32]
  i1234.cloudScale = i1235[33]
  i1234.cloudWind = new pc.Vec2( i1235[34], i1235[35] )
  i1234.cloudColor = i1235[36] ? new pc.ColorGradient(i1235[36][0], i1235[36][1], i1235[36][2]) : null
  return i1234
}

Deserializers["Saeeh.GameController"] = function (request, data, root) {
  var i1236 = root || request.c( 'Saeeh.GameController' )
  var i1237 = data
  request.r(i1237[0], i1237[1], 0, i1236, 'catalog')
  request.r(i1237[2], i1237[3], 0, i1236, 'world')
  request.r(i1237[4], i1237[5], 0, i1236, 'player')
  request.r(i1237[6], i1237[7], 0, i1236, 'hud')
  request.r(i1237[8], i1237[9], 0, i1236, 'sky')
  request.r(i1237[10], i1237[11], 0, i1236, 'treadmillBurst')
  request.r(i1237[12], i1237[13], 0, i1236, 'treadmillTrigger')
  request.r(i1237[14], i1237[15], 0, i1236, 'footsteps')
  request.r(i1237[16], i1237[17], 0, i1236, 'jumpSound')
  request.r(i1237[18], i1237[19], 0, i1236, 'attackSound')
  request.r(i1237[20], i1237[21], 0, i1236, 'warningSound')
  i1236.daySeconds = i1237[22]
  i1236.nightSeconds = i1237[23]
  i1236.nightHatchMultiplier = i1237[24]
  request.r(i1237[25], i1237[26], 0, i1236, 'gameplayCamera')
  request.r(i1237[27], i1237[28], 0, i1236, 'tutorialCamera')
  request.r(i1237[29], i1237[30], 0, i1236, 'nightWallTimer')
  request.r(i1237[31], i1237[32], 0, i1236, 'comeHome')
  request.r(i1237[33], i1237[34], 0, i1236, 'placeEgg')
  request.r(i1237[35], i1237[36], 0, i1236, 'hatchEgg')
  request.r(i1237[37], i1237[38], 0, i1236, 'upgradeSuccess')
  request.r(i1237[39], i1237[40], 0, i1236, 'upgradeFail')
  request.r(i1237[41], i1237[42], 0, i1236, 'crackEgg')
  request.r(i1237[43], i1237[44], 0, i1236, 'dayMusic')
  request.r(i1237[45], i1237[46], 0, i1236, 'nightMusic')
  request.r(i1237[47], i1237[48], 0, i1236, 'runMusic')
  request.r(i1237[49], i1237[50], 0, i1236, 'monsterSleep')
  request.r(i1237[51], i1237[52], 0, i1236, 'countdown')
  request.r(i1237[53], i1237[54], 0, i1236, 'countdownDone')
  request.r(i1237[55], i1237[56], 0, i1236, 'collectCoin')
  return i1236
}

Deserializers["Saeeh.EggWorld"] = function (request, data, root) {
  var i1238 = root || request.c( 'Saeeh.EggWorld' )
  var i1239 = data
  request.r(i1239[0], i1239[1], 0, i1238, 'catalog')
  var i1241 = i1239[2]
  var i1240 = []
  for(var i = 0; i < i1241.length; i += 2) {
  request.r(i1241[i + 0], i1241[i + 1], 2, i1240, '')
  }
  i1238.rivalPens = i1240
  request.r(i1239[3], i1239[4], 0, i1238, 'environmentRoot')
  request.r(i1239[5], i1239[6], 0, i1238, 'dynamicRoot')
  request.r(i1239[7], i1239[8], 0, i1238, 'penRoot')
  i1238.treadmillPosition = new pc.Vec3( i1239[9], i1239[10], i1239[11] )
  i1238.penPosition = new pc.Vec3( i1239[12], i1239[13], i1239[14] )
  i1238.playerSpawn = new pc.Vec3( i1239[15], i1239[16], i1239[17] )
  i1238.safeBoundaryZ = i1239[18]
  var i1243 = i1239[19]
  var i1242 = []
  for(var i = 0; i < i1243.length; i += 1) {
    i1242.push( request.d('Saeeh.EggZoneLayout', i1243[i + 0]) );
  }
  i1238.originalZones = i1242
  request.r(i1239[20], i1239[21], 0, i1238, 'nightWall')
  var i1245 = i1239[22]
  var i1244 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.WorldEgg')))
  for(var i = 0; i < i1245.length; i += 2) {
  request.r(i1245[i + 0], i1245[i + 1], 1, i1244, '')
  }
  i1238.eggs = i1244
  var i1247 = i1239[23]
  var i1246 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggActor')))
  for(var i = 0; i < i1247.length; i += 2) {
  request.r(i1247[i + 0], i1247[i + 1], 1, i1246, '')
  }
  i1238.actors = i1246
  var i1249 = i1239[24]
  var i1248 = new (System.Collections.Generic.List$1(Bridge.ns('Saeeh.EggGuardian')))
  for(var i = 0; i < i1249.length; i += 2) {
  request.r(i1249[i + 0], i1249[i + 1], 1, i1248, '')
  }
  i1238.guardians = i1248
  request.r(i1239[25], i1239[26], 0, i1238, 'labelPrefab')
  request.r(i1239[27], i1239[28], 0, i1238, 'eggInfoPrefab')
  request.r(i1239[29], i1239[30], 0, i1238, 'incomePopupPrefab')
  i1238.penSurfaceY = i1239[31]
  request.r(i1239[32], i1239[33], 0, i1238, 'penPetInfo')
  request.r(i1239[34], i1239[35], 0, i1238, 'labelView')
  request.r(i1239[36], i1239[37], 0, i1238, 'penInfoView')
  request.r(i1239[38], i1239[39], 0, i1238, 'mapBindings')
  request.r(i1239[40], i1239[41], 0, i1238, 'tutorialDirection')
  request.r(i1239[42], i1239[43], 0, i1238, 'tutorialMarker')
  i1238.tutorialSafePoint = new pc.Vec3( i1239[44], i1239[45], i1239[46] )
  var i1251 = i1239[47]
  var i1250 = []
  for(var i = 0; i < i1251.length; i += 2) {
  request.r(i1251[i + 0], i1251[i + 1], 2, i1250, '')
  }
  i1238.rivalActors = i1250
  var i1253 = i1239[48]
  var i1252 = []
  for(var i = 0; i < i1253.length; i += 2) {
  request.r(i1253[i + 0], i1253[i + 1], 2, i1252, '')
  }
  i1238.residentViews = i1252
  var i1255 = i1239[49]
  var i1254 = []
  for(var i = 0; i < i1255.length; i += 2) {
  request.r(i1255[i + 0], i1255[i + 1], 2, i1254, '')
  }
  i1238.residentPets = i1254
  return i1238
}

Deserializers["Saeeh.EggZoneLayout"] = function (request, data, root) {
  var i1258 = root || request.c( 'Saeeh.EggZoneLayout' )
  var i1259 = data
  i1258.center = new pc.Vec3( i1259[0], i1259[1], i1259[2] )
  i1258.guardianHome = new pc.Vec3( i1259[3], i1259[4], i1259[5] )
  var i1261 = i1259[6]
  var i1260 = []
  for(var i = 0; i < i1261.length; i += 3) {
    i1260.push( new pc.Vec3( i1261[i + 0], i1261[i + 1], i1261[i + 2] ) );
  }
  i1258.nests = i1260
  var i1263 = i1259[7]
  var i1262 = []
  for(var i = 0; i < i1263.length; i += 2) {
  request.r(i1263[i + 0], i1263[i + 1], 2, i1262, '')
  }
  i1258.spawnPoints = i1262
  request.r(i1259[8], i1259[9], 0, i1258, 'guardian')
  request.r(i1259[10], i1259[11], 0, i1258, 'volume')
  request.r(i1259[12], i1259[13], 0, i1258, 'sleepEffect')
  request.r(i1259[14], i1259[15], 0, i1258, 'warningEffect')
  request.r(i1259[16], i1259[17], 0, i1258, 'warningBody')
  request.r(i1259[18], i1259[19], 0, i1258, 'recommendedSpeed')
  request.r(i1259[20], i1259[21], 0, i1258, 'recommendedCaption')
  request.r(i1259[22], i1259[23], 0, i1258, 'animator')
  return i1258
}

Deserializers["Saeeh.OriginalMapBindings"] = function (request, data, root) {
  var i1274 = root || request.c( 'Saeeh.OriginalMapBindings' )
  var i1275 = data
  request.r(i1275[0], i1275[1], 0, i1274, 'shops')
  request.r(i1275[2], i1275[3], 0, i1274, 'machine')
  request.r(i1275[4], i1275[5], 0, i1274, 'penUpgrade')
  request.r(i1275[6], i1275[7], 0, i1274, 'treadmillUpgrade')
  request.r(i1275[8], i1275[9], 0, i1274, 'treadmillBoardMesh')
  request.r(i1275[10], i1275[11], 0, i1274, 'treadmillNotification')
  var i1277 = i1275[12]
  var i1276 = []
  for(var i = 0; i < i1277.length; i += 2) {
  request.r(i1277[i + 0], i1277[i + 1], 2, i1276, '')
  }
  i1274.shopPoints = i1276
  var i1279 = i1275[13]
  var i1278 = []
  for(var i = 0; i < i1279.length; i += 2) {
  request.r(i1279[i + 0], i1279[i + 1], 2, i1278, '')
  }
  i1274.upgradeButtons = i1278
  var i1281 = i1275[14]
  var i1280 = []
  for(var i = 0; i < i1281.length; i += 2) {
  request.r(i1281[i + 0], i1281[i + 1], 2, i1280, '')
  }
  i1274.worldCanvases = i1280
  request.r(i1275[15], i1275[16], 0, i1274, 'speedBillboard')
  request.r(i1275[17], i1275[18], 0, i1274, 'fenceMesh')
  request.r(i1275[19], i1275[20], 0, i1274, 'fenceRenderer')
  request.r(i1275[21], i1275[22], 0, i1274, 'speedText')
  request.r(i1275[23], i1275[24], 0, i1274, 'treadmillLevel')
  request.r(i1275[25], i1275[26], 0, i1274, 'treadmillPrice')
  request.r(i1275[27], i1275[28], 0, i1274, 'penLevel')
  request.r(i1275[29], i1275[30], 0, i1274, 'penDetail')
  request.r(i1275[31], i1275[32], 0, i1274, 'penPrice')
  request.r(i1275[33], i1275[34], 0, i1274, 'treadmillModel')
  return i1274
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Rigidbody"] = function (request, data, root) {
  var i1284 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Rigidbody' )
  var i1285 = data
  i1284.mass = i1285[0]
  i1284.drag = i1285[1]
  i1284.angularDrag = i1285[2]
  i1284.useGravity = !!i1285[3]
  i1284.isKinematic = !!i1285[4]
  i1284.constraints = i1285[5]
  i1284.maxAngularVelocity = i1285[6]
  i1284.collisionDetectionMode = i1285[7]
  i1284.interpolation = i1285[8]
  return i1284
}

Deserializers["Saeeh.EndWallRing"] = function (request, data, root) {
  var i1286 = root || request.c( 'Saeeh.EndWallRing' )
  var i1287 = data
  request.r(i1287[0], i1287[1], 0, i1286, 'player')
  request.r(i1287[2], i1287[3], 0, i1286, 'hud')
  return i1286
}

Deserializers["TreadmillSpeedBurstEffect"] = function (request, data, root) {
  var i1288 = root || request.c( 'TreadmillSpeedBurstEffect' )
  var i1289 = data
  request.r(i1289[0], i1289[1], 0, i1288, 'iconMaterial')
  request.r(i1289[2], i1289[3], 0, i1288, 'burstItemPrefab')
  i1288.poolCapacity = i1289[4]
  i1288.playerOffset = new pc.Vec3( i1289[5], i1289[6], i1289[7] )
  i1288.coneAngle = i1289[8]
  i1288.minimumSpreadDistance = i1289[9]
  i1288.maximumSpreadDistance = i1289[10]
  i1288.spreadDuration = i1289[11]
  i1288.holdDuration = i1289[12]
  i1288.attractDuration = i1289[13]
  i1288.attractFadeStart = i1289[14]
  i1288.attractEndScale = i1289[15]
  request.r(i1289[16], i1289[17], 0, i1288, 'viewCamera')
  return i1288
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterController"] = function (request, data, root) {
  var i1290 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterController' )
  var i1291 = data
  i1290.enabled = !!i1291[0]
  i1290.center = new pc.Vec3( i1291[1], i1291[2], i1291[3] )
  i1290.radius = i1291[4]
  i1290.height = i1291[5]
  i1290.minMoveDistance = i1291[6]
  i1290.skinWidth = i1291[7]
  i1290.enableOverlapRecovery = !!i1291[8]
  return i1290
}

Deserializers["Saeeh.EggActor"] = function (request, data, root) {
  var i1292 = root || request.c( 'Saeeh.EggActor' )
  var i1293 = data
  i1292.isBot = !!i1293[0]
  i1292.botIndex = i1293[1]
  request.r(i1293[2], i1293[3], 0, i1292, 'motor')
  request.r(i1293[4], i1293[5], 0, i1292, 'footstepDust')
  request.r(i1293[6], i1293[7], 0, i1292, 'landingDust')
  return i1292
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i1294 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i1295 = data
  request.r(i1295[0], i1295[1], 0, i1294, 'm_FirstSelected')
  i1294.m_sendNavigationEvents = !!i1295[2]
  i1294.m_DragThreshold = i1295[3]
  return i1294
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i1296 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i1297 = data
  i1296.m_HorizontalAxis = i1297[0]
  i1296.m_VerticalAxis = i1297[1]
  i1296.m_SubmitButton = i1297[2]
  i1296.m_CancelButton = i1297[3]
  i1296.m_InputActionsPerSecond = i1297[4]
  i1296.m_RepeatDelay = i1297[5]
  i1296.m_ForceModuleActive = !!i1297[6]
  i1296.m_SendPointerHoverToParent = !!i1297[7]
  return i1296
}

Deserializers["LunaController"] = function (request, data, root) {
  var i1298 = root || request.c( 'LunaController' )
  var i1299 = data
  request.r(i1299[0], i1299[1], 0, i1298, 'AppLogo')
  i1298.AppName = i1299[2]
  i1298.LimitTimePlay = !!i1299[3]
  i1298.TimePlay = i1299[4]
  i1298.CTAOnTutorialCompletion = !!i1299[5]
  i1298.CTAOnStealTap = !!i1299[6]
  i1298.CTAOnIncubateTap = !!i1299[7]
  i1298.CTAOnHatchTap = !!i1299[8]
  i1298.CTAOnEggHatch = !!i1299[9]
  i1298.CTAOnTutorialTreadmillRun = !!i1299[10]
  i1298.CTAOnMovement = !!i1299[11]
  i1298.MovementSeconds = i1299[12]
  var i1301 = i1299[13]
  var i1300 = []
  for(var i = 0; i < i1301.length; i += 2) {
  request.r(i1301[i + 0], i1301[i + 1], 2, i1300, '')
  }
  i1298.CTA = i1300
  request.r(i1299[14], i1299[15], 0, i1298, 'interactionButton')
  request.r(i1299[16], i1299[17], 0, i1298, 'endCard')
  return i1298
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i1302 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i1303 = data
  i1302.ambientIntensity = i1303[0]
  i1302.reflectionIntensity = i1303[1]
  i1302.ambientMode = i1303[2]
  i1302.ambientLight = new pc.Color(i1303[3], i1303[4], i1303[5], i1303[6])
  i1302.ambientSkyColor = new pc.Color(i1303[7], i1303[8], i1303[9], i1303[10])
  i1302.ambientGroundColor = new pc.Color(i1303[11], i1303[12], i1303[13], i1303[14])
  i1302.ambientEquatorColor = new pc.Color(i1303[15], i1303[16], i1303[17], i1303[18])
  i1302.fogColor = new pc.Color(i1303[19], i1303[20], i1303[21], i1303[22])
  i1302.fogEndDistance = i1303[23]
  i1302.fogStartDistance = i1303[24]
  i1302.fogDensity = i1303[25]
  i1302.fog = !!i1303[26]
  request.r(i1303[27], i1303[28], 0, i1302, 'skybox')
  i1302.fogMode = i1303[29]
  var i1305 = i1303[30]
  var i1304 = []
  for(var i = 0; i < i1305.length; i += 1) {
    i1304.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i1305[i + 0]) );
  }
  i1302.lightmaps = i1304
  i1302.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i1303[31], i1302.lightProbes)
  i1302.lightmapsMode = i1303[32]
  i1302.mixedBakeMode = i1303[33]
  i1302.environmentLightingMode = i1303[34]
  i1302.ambientProbe = new pc.SphericalHarmonicsL2(i1303[35])
  request.r(i1303[36], i1303[37], 0, i1302, 'customReflection')
  request.r(i1303[38], i1303[39], 0, i1302, 'defaultReflection')
  i1302.defaultReflectionMode = i1303[40]
  i1302.defaultReflectionResolution = i1303[41]
  i1302.sunLightObjectId = i1303[42]
  i1302.pixelLightCount = i1303[43]
  i1302.defaultReflectionHDR = !!i1303[44]
  i1302.hasLightDataAsset = !!i1303[45]
  i1302.hasManualGenerate = !!i1303[46]
  return i1302
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i1308 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i1309 = data
  request.r(i1309[0], i1309[1], 0, i1308, 'lightmapColor')
  request.r(i1309[2], i1309[3], 0, i1308, 'lightmapDirection')
  request.r(i1309[4], i1309[5], 0, i1308, 'shadowMask')
  return i1308
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i1310 = root || new UnityEngine.LightProbes()
  var i1311 = data
  return i1310
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i1316 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i1317 = data
  var i1319 = i1317[0]
  var i1318 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i1319.length; i += 1) {
    i1318.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i1319[i + 0]));
  }
  i1316.ShaderCompilationErrors = i1318
  i1316.name = i1317[1]
  i1316.guid = i1317[2]
  var i1321 = i1317[3]
  var i1320 = []
  for(var i = 0; i < i1321.length; i += 1) {
    i1320.push( i1321[i + 0] );
  }
  i1316.shaderDefinedKeywords = i1320
  var i1323 = i1317[4]
  var i1322 = []
  for(var i = 0; i < i1323.length; i += 1) {
    i1322.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i1323[i + 0]) );
  }
  i1316.passes = i1322
  var i1325 = i1317[5]
  var i1324 = []
  for(var i = 0; i < i1325.length; i += 1) {
    i1324.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i1325[i + 0]) );
  }
  i1316.usePasses = i1324
  var i1327 = i1317[6]
  var i1326 = []
  for(var i = 0; i < i1327.length; i += 1) {
    i1326.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i1327[i + 0]) );
  }
  i1316.defaultParameterValues = i1326
  request.r(i1317[7], i1317[8], 0, i1316, 'unityFallbackShader')
  i1316.readDepth = !!i1317[9]
  i1316.hasDepthOnlyPass = !!i1317[10]
  i1316.isCreatedByShaderGraph = !!i1317[11]
  i1316.disableBatching = !!i1317[12]
  i1316.compiled = !!i1317[13]
  return i1316
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i1330 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i1331 = data
  i1330.shaderName = i1331[0]
  i1330.errorMessage = i1331[1]
  return i1330
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i1336 = root || new pc.UnityShaderPass()
  var i1337 = data
  i1336.id = i1337[0]
  i1336.subShaderIndex = i1337[1]
  i1336.name = i1337[2]
  i1336.passType = i1337[3]
  i1336.grabPassTextureName = i1337[4]
  i1336.usePass = !!i1337[5]
  i1336.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[6], i1336.zTest)
  i1336.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[7], i1336.zWrite)
  i1336.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[8], i1336.culling)
  i1336.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1337[9], i1336.blending)
  i1336.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1337[10], i1336.alphaBlending)
  i1336.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[11], i1336.colorWriteMask)
  i1336.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[12], i1336.offsetUnits)
  i1336.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[13], i1336.offsetFactor)
  i1336.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[14], i1336.stencilRef)
  i1336.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[15], i1336.stencilReadMask)
  i1336.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1337[16], i1336.stencilWriteMask)
  i1336.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1337[17], i1336.stencilOp)
  i1336.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1337[18], i1336.stencilOpFront)
  i1336.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1337[19], i1336.stencilOpBack)
  var i1339 = i1337[20]
  var i1338 = []
  for(var i = 0; i < i1339.length; i += 1) {
    i1338.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i1339[i + 0]) );
  }
  i1336.tags = i1338
  var i1341 = i1337[21]
  var i1340 = []
  for(var i = 0; i < i1341.length; i += 1) {
    i1340.push( i1341[i + 0] );
  }
  i1336.passDefinedKeywords = i1340
  var i1343 = i1337[22]
  var i1342 = []
  for(var i = 0; i < i1343.length; i += 1) {
    i1342.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i1343[i + 0]) );
  }
  i1336.passDefinedKeywordGroups = i1342
  var i1345 = i1337[23]
  var i1344 = []
  for(var i = 0; i < i1345.length; i += 1) {
    i1344.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1345[i + 0]) );
  }
  i1336.variants = i1344
  var i1347 = i1337[24]
  var i1346 = []
  for(var i = 0; i < i1347.length; i += 1) {
    i1346.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1347[i + 0]) );
  }
  i1336.excludedVariants = i1346
  i1336.hasDepthReader = !!i1337[25]
  return i1336
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i1348 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i1349 = data
  i1348.val = i1349[0]
  i1348.name = i1349[1]
  return i1348
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i1350 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i1351 = data
  i1350.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1351[0], i1350.src)
  i1350.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1351[1], i1350.dst)
  i1350.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1351[2], i1350.op)
  return i1350
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i1352 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i1353 = data
  i1352.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1353[0], i1352.pass)
  i1352.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1353[1], i1352.fail)
  i1352.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1353[2], i1352.zFail)
  i1352.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1353[3], i1352.comp)
  return i1352
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i1356 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i1357 = data
  i1356.name = i1357[0]
  i1356.value = i1357[1]
  return i1356
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i1360 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i1361 = data
  var i1363 = i1361[0]
  var i1362 = []
  for(var i = 0; i < i1363.length; i += 1) {
    i1362.push( i1363[i + 0] );
  }
  i1360.keywords = i1362
  i1360.hasDiscard = !!i1361[1]
  return i1360
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i1366 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i1367 = data
  i1366.passId = i1367[0]
  i1366.subShaderIndex = i1367[1]
  var i1369 = i1367[2]
  var i1368 = []
  for(var i = 0; i < i1369.length; i += 1) {
    i1368.push( i1369[i + 0] );
  }
  i1366.keywords = i1368
  i1366.vertexProgram = i1367[3]
  i1366.fragmentProgram = i1367[4]
  i1366.exportedForWebGl2 = !!i1367[5]
  i1366.readDepth = !!i1367[6]
  return i1366
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i1372 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i1373 = data
  request.r(i1373[0], i1373[1], 0, i1372, 'shader')
  i1372.pass = i1373[2]
  return i1372
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i1376 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i1377 = data
  i1376.name = i1377[0]
  i1376.type = i1377[1]
  i1376.value = new pc.Vec4( i1377[2], i1377[3], i1377[4], i1377[5] )
  i1376.textureValue = i1377[6]
  i1376.shaderPropertyFlag = i1377[7]
  return i1376
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i1378 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i1379 = data
  i1378.name = i1379[0]
  request.r(i1379[1], i1379[2], 0, i1378, 'texture')
  i1378.aabb = i1379[3]
  i1378.vertices = i1379[4]
  i1378.triangles = i1379[5]
  i1378.textureRect = UnityEngine.Rect.MinMaxRect(i1379[6], i1379[7], i1379[8], i1379[9])
  i1378.packedRect = UnityEngine.Rect.MinMaxRect(i1379[10], i1379[11], i1379[12], i1379[13])
  i1378.border = new pc.Vec4( i1379[14], i1379[15], i1379[16], i1379[17] )
  i1378.transparency = i1379[18]
  i1378.bounds = i1379[19]
  i1378.pixelsPerUnit = i1379[20]
  i1378.textureWidth = i1379[21]
  i1378.textureHeight = i1379[22]
  i1378.nativeSize = new pc.Vec2( i1379[23], i1379[24] )
  i1378.pivot = new pc.Vec2( i1379[25], i1379[26] )
  i1378.textureRectOffset = new pc.Vec2( i1379[27], i1379[28] )
  return i1378
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i1380 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i1381 = data
  i1380.name = i1381[0]
  return i1380
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i1382 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i1383 = data
  i1382.name = i1383[0]
  i1382.wrapMode = i1383[1]
  i1382.isLooping = !!i1383[2]
  i1382.length = i1383[3]
  var i1385 = i1383[4]
  var i1384 = []
  for(var i = 0; i < i1385.length; i += 1) {
    i1384.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i1385[i + 0]) );
  }
  i1382.curves = i1384
  var i1387 = i1383[5]
  var i1386 = []
  for(var i = 0; i < i1387.length; i += 1) {
    i1386.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i1387[i + 0]) );
  }
  i1382.events = i1386
  i1382.halfPrecision = !!i1383[6]
  i1382._frameRate = i1383[7]
  i1382.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i1383[8], i1382.localBounds)
  i1382.hasMuscleCurves = !!i1383[9]
  var i1389 = i1383[10]
  var i1388 = []
  for(var i = 0; i < i1389.length; i += 1) {
    i1388.push( i1389[i + 0] );
  }
  i1382.clipMuscleConstant = i1388
  i1382.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i1383[11], i1382.clipBindingConstant)
  return i1382
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i1392 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i1393 = data
  i1392.path = i1393[0]
  i1392.hash = i1393[1]
  i1392.componentType = i1393[2]
  i1392.property = i1393[3]
  i1392.keys = i1393[4]
  var i1395 = i1393[5]
  var i1394 = []
  for(var i = 0; i < i1395.length; i += 1) {
    i1394.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i1395[i + 0]) );
  }
  i1392.objectReferenceKeys = i1394
  return i1392
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i1398 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i1399 = data
  i1398.time = i1399[0]
  request.r(i1399[1], i1399[2], 0, i1398, 'value')
  return i1398
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i1402 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i1403 = data
  i1402.functionName = i1403[0]
  i1402.floatParameter = i1403[1]
  i1402.intParameter = i1403[2]
  i1402.stringParameter = i1403[3]
  request.r(i1403[4], i1403[5], 0, i1402, 'objectReferenceParameter')
  i1402.time = i1403[6]
  return i1402
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i1404 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i1405 = data
  i1404.center = new pc.Vec3( i1405[0], i1405[1], i1405[2] )
  i1404.extends = new pc.Vec3( i1405[3], i1405[4], i1405[5] )
  return i1404
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i1408 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i1409 = data
  var i1411 = i1409[0]
  var i1410 = []
  for(var i = 0; i < i1411.length; i += 1) {
    i1410.push( i1411[i + 0] );
  }
  i1408.genericBindings = i1410
  var i1413 = i1409[1]
  var i1412 = []
  for(var i = 0; i < i1413.length; i += 1) {
    i1412.push( i1413[i + 0] );
  }
  i1408.pptrCurveMapping = i1412
  return i1408
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i1414 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i1415 = data
  i1414.name = i1415[0]
  var i1417 = i1415[1]
  var i1416 = []
  for(var i = 0; i < i1417.length; i += 1) {
    i1416.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i1417[i + 0]) );
  }
  i1414.layers = i1416
  var i1419 = i1415[2]
  var i1418 = []
  for(var i = 0; i < i1419.length; i += 1) {
    i1418.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i1419[i + 0]) );
  }
  i1414.parameters = i1418
  i1414.animationClips = i1415[3]
  i1414.avatarUnsupported = i1415[4]
  return i1414
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i1422 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i1423 = data
  i1422.name = i1423[0]
  i1422.defaultWeight = i1423[1]
  i1422.blendingMode = i1423[2]
  i1422.avatarMask = i1423[3]
  i1422.syncedLayerIndex = i1423[4]
  i1422.syncedLayerAffectsTiming = !!i1423[5]
  i1422.syncedLayers = i1423[6]
  i1422.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i1423[7], i1422.stateMachine)
  return i1422
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i1424 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i1425 = data
  i1424.id = i1425[0]
  i1424.name = i1425[1]
  i1424.path = i1425[2]
  var i1427 = i1425[3]
  var i1426 = []
  for(var i = 0; i < i1427.length; i += 1) {
    i1426.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i1427[i + 0]) );
  }
  i1424.states = i1426
  var i1429 = i1425[4]
  var i1428 = []
  for(var i = 0; i < i1429.length; i += 1) {
    i1428.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i1429[i + 0]) );
  }
  i1424.machines = i1428
  var i1431 = i1425[5]
  var i1430 = []
  for(var i = 0; i < i1431.length; i += 1) {
    i1430.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i1431[i + 0]) );
  }
  i1424.entryStateTransitions = i1430
  var i1433 = i1425[6]
  var i1432 = []
  for(var i = 0; i < i1433.length; i += 1) {
    i1432.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i1433[i + 0]) );
  }
  i1424.exitStateTransitions = i1432
  var i1435 = i1425[7]
  var i1434 = []
  for(var i = 0; i < i1435.length; i += 1) {
    i1434.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i1435[i + 0]) );
  }
  i1424.anyStateTransitions = i1434
  i1424.defaultStateId = i1425[8]
  return i1424
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i1438 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i1439 = data
  i1438.id = i1439[0]
  i1438.name = i1439[1]
  i1438.cycleOffset = i1439[2]
  i1438.cycleOffsetParameter = i1439[3]
  i1438.cycleOffsetParameterActive = !!i1439[4]
  i1438.mirror = !!i1439[5]
  i1438.mirrorParameter = i1439[6]
  i1438.mirrorParameterActive = !!i1439[7]
  i1438.motionId = i1439[8]
  i1438.nameHash = i1439[9]
  i1438.fullPathHash = i1439[10]
  i1438.speed = i1439[11]
  i1438.speedParameter = i1439[12]
  i1438.speedParameterActive = !!i1439[13]
  i1438.tag = i1439[14]
  i1438.tagHash = i1439[15]
  i1438.writeDefaultValues = !!i1439[16]
  var i1441 = i1439[17]
  var i1440 = []
  for(var i = 0; i < i1441.length; i += 2) {
  request.r(i1441[i + 0], i1441[i + 1], 2, i1440, '')
  }
  i1438.behaviours = i1440
  var i1443 = i1439[18]
  var i1442 = []
  for(var i = 0; i < i1443.length; i += 1) {
    i1442.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i1443[i + 0]) );
  }
  i1438.transitions = i1442
  return i1438
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i1448 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i1449 = data
  i1448.fullPath = i1449[0]
  i1448.canTransitionToSelf = !!i1449[1]
  i1448.duration = i1449[2]
  i1448.exitTime = i1449[3]
  i1448.hasExitTime = !!i1449[4]
  i1448.hasFixedDuration = !!i1449[5]
  i1448.interruptionSource = i1449[6]
  i1448.offset = i1449[7]
  i1448.orderedInterruption = !!i1449[8]
  i1448.destinationStateId = i1449[9]
  i1448.isExit = !!i1449[10]
  i1448.mute = !!i1449[11]
  i1448.solo = !!i1449[12]
  var i1451 = i1449[13]
  var i1450 = []
  for(var i = 0; i < i1451.length; i += 1) {
    i1450.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i1451[i + 0]) );
  }
  i1448.conditions = i1450
  return i1448
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i1454 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i1455 = data
  i1454.mode = i1455[0]
  i1454.parameter = i1455[1]
  i1454.threshold = i1455[2]
  return i1454
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i1460 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i1461 = data
  i1460.destinationStateId = i1461[0]
  i1460.isExit = !!i1461[1]
  i1460.mute = !!i1461[2]
  i1460.solo = !!i1461[3]
  var i1463 = i1461[4]
  var i1462 = []
  for(var i = 0; i < i1463.length; i += 1) {
    i1462.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i1463[i + 0]) );
  }
  i1460.conditions = i1462
  return i1460
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i1466 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i1467 = data
  i1466.defaultBool = !!i1467[0]
  i1466.defaultFloat = i1467[1]
  i1466.defaultInt = i1467[2]
  i1466.name = i1467[3]
  i1466.nameHash = i1467[4]
  i1466.type = i1467[5]
  return i1466
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i1468 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i1469 = data
  i1468.name = i1469[0]
  i1468.bytes64 = i1469[1]
  i1468.data = i1469[2]
  return i1468
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i1470 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i1471 = data
  i1470.normalStyle = i1471[0]
  i1470.normalSpacingOffset = i1471[1]
  i1470.boldStyle = i1471[2]
  i1470.boldSpacing = i1471[3]
  i1470.italicStyle = i1471[4]
  i1470.tabSize = i1471[5]
  request.r(i1471[6], i1471[7], 0, i1470, 'atlas')
  i1470.m_SourceFontFileGUID = i1471[8]
  i1470.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i1471[9], i1470.m_CreationSettings)
  request.r(i1471[10], i1471[11], 0, i1470, 'm_SourceFontFile')
  i1470.m_SourceFontFilePath = i1471[12]
  i1470.m_AtlasPopulationMode = i1471[13]
  i1470.InternalDynamicOS = !!i1471[14]
  var i1473 = i1471[15]
  var i1472 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i1473.length; i += 1) {
    i1472.add(request.d('UnityEngine.TextCore.Glyph', i1473[i + 0]));
  }
  i1470.m_GlyphTable = i1472
  var i1475 = i1471[16]
  var i1474 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i1475.length; i += 1) {
    i1474.add(request.d('TMPro.TMP_Character', i1475[i + 0]));
  }
  i1470.m_CharacterTable = i1474
  var i1477 = i1471[17]
  var i1476 = []
  for(var i = 0; i < i1477.length; i += 2) {
  request.r(i1477[i + 0], i1477[i + 1], 2, i1476, '')
  }
  i1470.m_AtlasTextures = i1476
  i1470.m_AtlasTextureIndex = i1471[18]
  i1470.m_IsMultiAtlasTexturesEnabled = !!i1471[19]
  i1470.m_GetFontFeatures = !!i1471[20]
  i1470.m_ClearDynamicDataOnBuild = !!i1471[21]
  i1470.m_AtlasWidth = i1471[22]
  i1470.m_AtlasHeight = i1471[23]
  i1470.m_AtlasPadding = i1471[24]
  i1470.m_AtlasRenderMode = i1471[25]
  var i1479 = i1471[26]
  var i1478 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i1479.length; i += 1) {
    i1478.add(request.d('UnityEngine.TextCore.GlyphRect', i1479[i + 0]));
  }
  i1470.m_UsedGlyphRects = i1478
  var i1481 = i1471[27]
  var i1480 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i1481.length; i += 1) {
    i1480.add(request.d('UnityEngine.TextCore.GlyphRect', i1481[i + 0]));
  }
  i1470.m_FreeGlyphRects = i1480
  i1470.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i1471[28], i1470.m_FontFeatureTable)
  i1470.m_ShouldReimportFontFeatures = !!i1471[29]
  var i1483 = i1471[30]
  var i1482 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1483.length; i += 2) {
  request.r(i1483[i + 0], i1483[i + 1], 1, i1482, '')
  }
  i1470.m_FallbackFontAssetTable = i1482
  var i1485 = i1471[31]
  var i1484 = []
  for(var i = 0; i < i1485.length; i += 1) {
    i1484.push( request.d('TMPro.TMP_FontWeightPair', i1485[i + 0]) );
  }
  i1470.m_FontWeightTable = i1484
  var i1487 = i1471[32]
  var i1486 = []
  for(var i = 0; i < i1487.length; i += 1) {
    i1486.push( request.d('TMPro.TMP_FontWeightPair', i1487[i + 0]) );
  }
  i1470.fontWeights = i1486
  i1470.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i1471[33], i1470.m_fontInfo)
  var i1489 = i1471[34]
  var i1488 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i1489.length; i += 1) {
    i1488.add(request.d('TMPro.TMP_Glyph', i1489[i + 0]));
  }
  i1470.m_glyphInfoList = i1488
  i1470.m_KerningTable = request.d('TMPro.KerningTable', i1471[35], i1470.m_KerningTable)
  var i1491 = i1471[36]
  var i1490 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1491.length; i += 2) {
  request.r(i1491[i + 0], i1491[i + 1], 1, i1490, '')
  }
  i1470.fallbackFontAssets = i1490
  i1470.m_Version = i1471[37]
  i1470.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i1471[38], i1470.m_FaceInfo)
  request.r(i1471[39], i1471[40], 0, i1470, 'm_Material')
  return i1470
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i1492 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i1493 = data
  i1492.sourceFontFileName = i1493[0]
  i1492.sourceFontFileGUID = i1493[1]
  i1492.faceIndex = i1493[2]
  i1492.pointSizeSamplingMode = i1493[3]
  i1492.pointSize = i1493[4]
  i1492.padding = i1493[5]
  i1492.paddingMode = i1493[6]
  i1492.packingMode = i1493[7]
  i1492.atlasWidth = i1493[8]
  i1492.atlasHeight = i1493[9]
  i1492.characterSetSelectionMode = i1493[10]
  i1492.characterSequence = i1493[11]
  i1492.referencedFontAssetGUID = i1493[12]
  i1492.referencedTextAssetGUID = i1493[13]
  i1492.fontStyle = i1493[14]
  i1492.fontStyleModifier = i1493[15]
  i1492.renderMode = i1493[16]
  i1492.includeFontFeatures = !!i1493[17]
  return i1492
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i1496 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i1497 = data
  i1496.m_Index = i1497[0]
  i1496.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i1497[1], i1496.m_Metrics)
  i1496.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i1497[2], i1496.m_GlyphRect)
  i1496.m_Scale = i1497[3]
  i1496.m_AtlasIndex = i1497[4]
  i1496.m_ClassDefinitionType = i1497[5]
  return i1496
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i1498 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i1499 = data
  i1498.m_Width = i1499[0]
  i1498.m_Height = i1499[1]
  i1498.m_HorizontalBearingX = i1499[2]
  i1498.m_HorizontalBearingY = i1499[3]
  i1498.m_HorizontalAdvance = i1499[4]
  return i1498
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i1500 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i1501 = data
  i1500.m_X = i1501[0]
  i1500.m_Y = i1501[1]
  i1500.m_Width = i1501[2]
  i1500.m_Height = i1501[3]
  return i1500
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i1504 = root || request.c( 'TMPro.TMP_Character' )
  var i1505 = data
  i1504.m_ElementType = i1505[0]
  i1504.m_Unicode = i1505[1]
  i1504.m_GlyphIndex = i1505[2]
  i1504.m_Scale = i1505[3]
  return i1504
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i1510 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i1511 = data
  var i1513 = i1511[0]
  var i1512 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MultipleSubstitutionRecord')))
  for(var i = 0; i < i1513.length; i += 1) {
    i1512.add(request.d('TMPro.MultipleSubstitutionRecord', i1513[i + 0]));
  }
  i1510.m_MultipleSubstitutionRecords = i1512
  var i1515 = i1511[1]
  var i1514 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.LigatureSubstitutionRecord')))
  for(var i = 0; i < i1515.length; i += 1) {
    i1514.add(request.d('TMPro.LigatureSubstitutionRecord', i1515[i + 0]));
  }
  i1510.m_LigatureSubstitutionRecords = i1514
  var i1517 = i1511[2]
  var i1516 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i1517.length; i += 1) {
    i1516.add(request.d('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord', i1517[i + 0]));
  }
  i1510.m_GlyphPairAdjustmentRecords = i1516
  var i1519 = i1511[3]
  var i1518 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToBaseAdjustmentRecord')))
  for(var i = 0; i < i1519.length; i += 1) {
    i1518.add(request.d('TMPro.MarkToBaseAdjustmentRecord', i1519[i + 0]));
  }
  i1510.m_MarkToBaseAdjustmentRecords = i1518
  var i1521 = i1511[4]
  var i1520 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToMarkAdjustmentRecord')))
  for(var i = 0; i < i1521.length; i += 1) {
    i1520.add(request.d('TMPro.MarkToMarkAdjustmentRecord', i1521[i + 0]));
  }
  i1510.m_MarkToMarkAdjustmentRecords = i1520
  return i1510
}

Deserializers["TMPro.MultipleSubstitutionRecord"] = function (request, data, root) {
  var i1524 = root || request.c( 'TMPro.MultipleSubstitutionRecord' )
  var i1525 = data
  i1524.m_TargetGlyphID = i1525[0]
  i1524.m_SubstituteGlyphIDs = i1525[1]
  return i1524
}

Deserializers["TMPro.LigatureSubstitutionRecord"] = function (request, data, root) {
  var i1528 = root || request.c( 'TMPro.LigatureSubstitutionRecord' )
  var i1529 = data
  i1528.m_ComponentGlyphIDs = i1529[0]
  i1528.m_LigatureGlyphID = i1529[1]
  return i1528
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i1532 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord' )
  var i1533 = data
  i1532.m_FirstAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i1533[0], i1532.m_FirstAdjustmentRecord)
  i1532.m_SecondAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i1533[1], i1532.m_SecondAdjustmentRecord)
  i1532.m_FeatureLookupFlags = i1533[2]
  return i1532
}

Deserializers["TMPro.MarkToBaseAdjustmentRecord"] = function (request, data, root) {
  var i1536 = root || request.c( 'TMPro.MarkToBaseAdjustmentRecord' )
  var i1537 = data
  i1536.m_BaseGlyphID = i1537[0]
  i1536.m_BaseGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i1537[1], i1536.m_BaseGlyphAnchorPoint)
  i1536.m_MarkGlyphID = i1537[2]
  i1536.m_MarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i1537[3], i1536.m_MarkPositionAdjustment)
  return i1536
}

Deserializers["TMPro.MarkToMarkAdjustmentRecord"] = function (request, data, root) {
  var i1540 = root || request.c( 'TMPro.MarkToMarkAdjustmentRecord' )
  var i1541 = data
  i1540.m_BaseMarkGlyphID = i1541[0]
  i1540.m_BaseMarkGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i1541[1], i1540.m_BaseMarkGlyphAnchorPoint)
  i1540.m_CombiningMarkGlyphID = i1541[2]
  i1540.m_CombiningMarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i1541[3], i1540.m_CombiningMarkPositionAdjustment)
  return i1540
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i1546 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i1547 = data
  request.r(i1547[0], i1547[1], 0, i1546, 'regularTypeface')
  request.r(i1547[2], i1547[3], 0, i1546, 'italicTypeface')
  return i1546
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i1548 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i1549 = data
  i1548.Name = i1549[0]
  i1548.PointSize = i1549[1]
  i1548.Scale = i1549[2]
  i1548.CharacterCount = i1549[3]
  i1548.LineHeight = i1549[4]
  i1548.Baseline = i1549[5]
  i1548.Ascender = i1549[6]
  i1548.CapHeight = i1549[7]
  i1548.Descender = i1549[8]
  i1548.CenterLine = i1549[9]
  i1548.SuperscriptOffset = i1549[10]
  i1548.SubscriptOffset = i1549[11]
  i1548.SubSize = i1549[12]
  i1548.Underline = i1549[13]
  i1548.UnderlineThickness = i1549[14]
  i1548.strikethrough = i1549[15]
  i1548.strikethroughThickness = i1549[16]
  i1548.TabWidth = i1549[17]
  i1548.Padding = i1549[18]
  i1548.AtlasWidth = i1549[19]
  i1548.AtlasHeight = i1549[20]
  return i1548
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i1552 = root || request.c( 'TMPro.TMP_Glyph' )
  var i1553 = data
  i1552.id = i1553[0]
  i1552.x = i1553[1]
  i1552.y = i1553[2]
  i1552.width = i1553[3]
  i1552.height = i1553[4]
  i1552.xOffset = i1553[5]
  i1552.yOffset = i1553[6]
  i1552.xAdvance = i1553[7]
  i1552.scale = i1553[8]
  return i1552
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i1554 = root || request.c( 'TMPro.KerningTable' )
  var i1555 = data
  var i1557 = i1555[0]
  var i1556 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i1557.length; i += 1) {
    i1556.add(request.d('TMPro.KerningPair', i1557[i + 0]));
  }
  i1554.kerningPairs = i1556
  return i1554
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i1560 = root || request.c( 'TMPro.KerningPair' )
  var i1561 = data
  i1560.xOffset = i1561[0]
  i1560.m_FirstGlyph = i1561[1]
  i1560.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i1561[2], i1560.m_FirstGlyphAdjustments)
  i1560.m_SecondGlyph = i1561[3]
  i1560.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i1561[4], i1560.m_SecondGlyphAdjustments)
  i1560.m_IgnoreSpacingAdjustments = !!i1561[5]
  return i1560
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i1562 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i1563 = data
  i1562.m_FaceIndex = i1563[0]
  i1562.m_FamilyName = i1563[1]
  i1562.m_StyleName = i1563[2]
  i1562.m_PointSize = i1563[3]
  i1562.m_Scale = i1563[4]
  i1562.m_UnitsPerEM = i1563[5]
  i1562.m_LineHeight = i1563[6]
  i1562.m_AscentLine = i1563[7]
  i1562.m_CapLine = i1563[8]
  i1562.m_MeanLine = i1563[9]
  i1562.m_Baseline = i1563[10]
  i1562.m_DescentLine = i1563[11]
  i1562.m_SuperscriptOffset = i1563[12]
  i1562.m_SuperscriptSize = i1563[13]
  i1562.m_SubscriptOffset = i1563[14]
  i1562.m_SubscriptSize = i1563[15]
  i1562.m_UnderlineOffset = i1563[16]
  i1562.m_UnderlineThickness = i1563[17]
  i1562.m_StrikethroughOffset = i1563[18]
  i1562.m_StrikethroughThickness = i1563[19]
  i1562.m_TabWidth = i1563[20]
  return i1562
}

Deserializers["Saeeh.EggGameData"] = function (request, data, root) {
  var i1564 = root || request.c( 'Saeeh.EggGameData' )
  var i1565 = data
  var i1567 = i1565[0]
  var i1566 = []
  for(var i = 0; i < i1567.length; i += 2) {
  request.r(i1567[i + 0], i1567[i + 1], 2, i1566, '')
  }
  i1564.hudSprites = i1566
  var i1569 = i1565[1]
  var i1568 = []
  for(var i = 0; i < i1569.length; i += 2) {
  request.r(i1569[i + 0], i1569[i + 1], 2, i1568, '')
  }
  i1564.fenceMeshes = i1568
  var i1571 = i1565[2]
  var i1570 = []
  for(var i = 0; i < i1571.length; i += 2) {
  request.r(i1571[i + 0], i1571[i + 1], 2, i1570, '')
  }
  i1564.fenceMaterials = i1570
  request.r(i1565[3], i1565[4], 0, i1564, 'balanceJson')
  var i1573 = i1565[5]
  var i1572 = []
  for(var i = 0; i < i1573.length; i += 1) {
    i1572.push( request.d('Saeeh.PetArt', i1573[i + 0]) );
  }
  i1564.art = i1572
  var i1575 = i1565[6]
  var i1574 = []
  for(var i = 0; i < i1575.length; i += 1) {
    i1574.push( request.d('Saeeh.ItemArt', i1575[i + 0]) );
  }
  i1564.itemArt = i1574
  request.r(i1565[7], i1565[8], 0, i1564, 'playerModel')
  request.r(i1565[9], i1565[10], 0, i1564, 'treadmillModel')
  request.r(i1565[11], i1565[12], 0, i1564, 'nestModel')
  request.r(i1565[13], i1565[14], 0, i1564, 'labelFont')
  request.r(i1565[15], i1565[16], 0, i1564, 'rareEggEffect')
  request.r(i1565[17], i1565[18], 0, i1564, 'playerView')
  request.r(i1565[19], i1565[20], 0, i1564, 'treadmillView')
  request.r(i1565[21], i1565[22], 0, i1564, 'nestView')
  request.r(i1565[23], i1565[24], 0, i1564, 'sphere')
  request.r(i1565[25], i1565[26], 0, i1564, 'cube')
  request.r(i1565[27], i1565[28], 0, i1564, 'firstHatchFireworks')
  return i1564
}

Deserializers["Saeeh.PetArt"] = function (request, data, root) {
  var i1580 = root || request.c( 'Saeeh.PetArt' )
  var i1581 = data
  i1580.id = i1581[0]
  request.r(i1581[1], i1581[2], 0, i1580, 'pet')
  request.r(i1581[3], i1581[4], 0, i1580, 'egg')
  request.r(i1581[5], i1581[6], 0, i1580, 'petIcon')
  request.r(i1581[7], i1581[8], 0, i1580, 'eggIcon')
  i1580.verticalExtent = new pc.Vec2( i1581[9], i1581[10] )
  request.r(i1581[11], i1581[12], 0, i1580, 'petView')
  request.r(i1581[13], i1581[14], 0, i1580, 'eggView')
  return i1580
}

Deserializers["Saeeh.ItemArt"] = function (request, data, root) {
  var i1584 = root || request.c( 'Saeeh.ItemArt' )
  var i1585 = data
  i1584.id = i1585[0]
  request.r(i1585[1], i1585[2], 0, i1584, 'prefab')
  request.r(i1585[3], i1585[4], 0, i1584, 'view')
  return i1584
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i1586 = root || request.c( 'TMPro.TMP_Settings' )
  var i1587 = data
  i1586.assetVersion = i1587[0]
  i1586.m_TextWrappingMode = i1587[1]
  i1586.m_enableKerning = !!i1587[2]
  var i1589 = i1587[3]
  var i1588 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i1589.length; i += 1) {
    i1588.add(i1589[i + 0]);
  }
  i1586.m_ActiveFontFeatures = i1588
  i1586.m_enableExtraPadding = !!i1587[4]
  i1586.m_enableTintAllSprites = !!i1587[5]
  i1586.m_enableParseEscapeCharacters = !!i1587[6]
  i1586.m_EnableRaycastTarget = !!i1587[7]
  i1586.m_GetFontFeaturesAtRuntime = !!i1587[8]
  i1586.m_missingGlyphCharacter = i1587[9]
  i1586.m_ClearDynamicDataOnBuild = !!i1587[10]
  i1586.m_warningsDisabled = !!i1587[11]
  request.r(i1587[12], i1587[13], 0, i1586, 'm_defaultFontAsset')
  i1586.m_defaultFontAssetPath = i1587[14]
  i1586.m_defaultFontSize = i1587[15]
  i1586.m_defaultAutoSizeMinRatio = i1587[16]
  i1586.m_defaultAutoSizeMaxRatio = i1587[17]
  i1586.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i1587[18], i1587[19] )
  i1586.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i1587[20], i1587[21] )
  i1586.m_autoSizeTextContainer = !!i1587[22]
  i1586.m_IsTextObjectScaleStatic = !!i1587[23]
  var i1591 = i1587[24]
  var i1590 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1591.length; i += 2) {
  request.r(i1591[i + 0], i1591[i + 1], 1, i1590, '')
  }
  i1586.m_fallbackFontAssets = i1590
  i1586.m_matchMaterialPreset = !!i1587[25]
  i1586.m_HideSubTextObjects = !!i1587[26]
  request.r(i1587[27], i1587[28], 0, i1586, 'm_defaultSpriteAsset')
  i1586.m_defaultSpriteAssetPath = i1587[29]
  i1586.m_enableEmojiSupport = !!i1587[30]
  i1586.m_MissingCharacterSpriteUnicode = i1587[31]
  var i1593 = i1587[32]
  var i1592 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Asset')))
  for(var i = 0; i < i1593.length; i += 2) {
  request.r(i1593[i + 0], i1593[i + 1], 1, i1592, '')
  }
  i1586.m_EmojiFallbackTextAssets = i1592
  i1586.m_defaultColorGradientPresetsPath = i1587[33]
  request.r(i1587[34], i1587[35], 0, i1586, 'm_defaultStyleSheet')
  i1586.m_StyleSheetsResourcePath = i1587[36]
  request.r(i1587[37], i1587[38], 0, i1586, 'm_leadingCharacters')
  request.r(i1587[39], i1587[40], 0, i1586, 'm_followingCharacters')
  i1586.m_UseModernHangulLineBreakingRules = !!i1587[41]
  return i1586
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i1596 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i1597 = data
  request.r(i1597[0], i1597[1], 0, i1596, 'spriteSheet')
  var i1599 = i1597[2]
  var i1598 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i1599.length; i += 1) {
    i1598.add(request.d('TMPro.TMP_Sprite', i1599[i + 0]));
  }
  i1596.spriteInfoList = i1598
  var i1601 = i1597[3]
  var i1600 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i1601.length; i += 2) {
  request.r(i1601[i + 0], i1601[i + 1], 1, i1600, '')
  }
  i1596.fallbackSpriteAssets = i1600
  var i1603 = i1597[4]
  var i1602 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i1603.length; i += 1) {
    i1602.add(request.d('TMPro.TMP_SpriteCharacter', i1603[i + 0]));
  }
  i1596.m_SpriteCharacterTable = i1602
  var i1605 = i1597[5]
  var i1604 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i1605.length; i += 1) {
    i1604.add(request.d('TMPro.TMP_SpriteGlyph', i1605[i + 0]));
  }
  i1596.m_GlyphTable = i1604
  i1596.m_Version = i1597[6]
  i1596.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i1597[7], i1596.m_FaceInfo)
  request.r(i1597[8], i1597[9], 0, i1596, 'm_Material')
  return i1596
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i1608 = root || request.c( 'TMPro.TMP_Sprite' )
  var i1609 = data
  i1608.name = i1609[0]
  i1608.hashCode = i1609[1]
  i1608.unicode = i1609[2]
  i1608.pivot = new pc.Vec2( i1609[3], i1609[4] )
  request.r(i1609[5], i1609[6], 0, i1608, 'sprite')
  i1608.id = i1609[7]
  i1608.x = i1609[8]
  i1608.y = i1609[9]
  i1608.width = i1609[10]
  i1608.height = i1609[11]
  i1608.xOffset = i1609[12]
  i1608.yOffset = i1609[13]
  i1608.xAdvance = i1609[14]
  i1608.scale = i1609[15]
  return i1608
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i1614 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i1615 = data
  i1614.m_Name = i1615[0]
  i1614.m_ElementType = i1615[1]
  i1614.m_Unicode = i1615[2]
  i1614.m_GlyphIndex = i1615[3]
  i1614.m_Scale = i1615[4]
  return i1614
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i1618 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i1619 = data
  request.r(i1619[0], i1619[1], 0, i1618, 'sprite')
  i1618.m_Index = i1619[2]
  i1618.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i1619[3], i1618.m_Metrics)
  i1618.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i1619[4], i1618.m_GlyphRect)
  i1618.m_Scale = i1619[5]
  i1618.m_AtlasIndex = i1619[6]
  i1618.m_ClassDefinitionType = i1619[7]
  return i1618
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i1620 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i1621 = data
  var i1623 = i1621[0]
  var i1622 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i1623.length; i += 1) {
    i1622.add(request.d('TMPro.TMP_Style', i1623[i + 0]));
  }
  i1620.m_StyleList = i1622
  return i1620
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i1626 = root || request.c( 'TMPro.TMP_Style' )
  var i1627 = data
  i1626.m_Name = i1627[0]
  i1626.m_HashCode = i1627[1]
  i1626.m_OpeningDefinition = i1627[2]
  i1626.m_ClosingDefinition = i1627[3]
  i1626.m_OpeningTagArray = i1627[4]
  i1626.m_ClosingTagArray = i1627[5]
  return i1626
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i1628 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i1629 = data
  var i1631 = i1629[0]
  var i1630 = []
  for(var i = 0; i < i1631.length; i += 1) {
    i1630.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i1631[i + 0]) );
  }
  i1628.files = i1630
  i1628.componentToPrefabIds = i1629[1]
  return i1628
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i1634 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i1635 = data
  i1634.path = i1635[0]
  request.r(i1635[1], i1635[2], 0, i1634, 'unityObject')
  return i1634
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i1636 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i1637 = data
  var i1639 = i1637[0]
  var i1638 = []
  for(var i = 0; i < i1639.length; i += 1) {
    i1638.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i1639[i + 0]) );
  }
  i1636.scriptsExecutionOrder = i1638
  var i1641 = i1637[1]
  var i1640 = []
  for(var i = 0; i < i1641.length; i += 1) {
    i1640.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i1641[i + 0]) );
  }
  i1636.sortingLayers = i1640
  var i1643 = i1637[2]
  var i1642 = []
  for(var i = 0; i < i1643.length; i += 1) {
    i1642.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i1643[i + 0]) );
  }
  i1636.cullingLayers = i1642
  i1636.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i1637[3], i1636.timeSettings)
  i1636.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i1637[4], i1636.physicsSettings)
  i1636.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i1637[5], i1636.physics2DSettings)
  i1636.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1637[6], i1636.qualitySettings)
  i1636.enableRealtimeShadows = !!i1637[7]
  i1636.enableAutoInstancing = !!i1637[8]
  i1636.enableStaticBatching = !!i1637[9]
  i1636.enableDynamicBatching = !!i1637[10]
  i1636.usePreservativeDynamicBatching = !!i1637[11]
  i1636.lightmapEncodingQuality = i1637[12]
  i1636.desiredColorSpace = i1637[13]
  var i1645 = i1637[14]
  var i1644 = []
  for(var i = 0; i < i1645.length; i += 1) {
    i1644.push( i1645[i + 0] );
  }
  i1636.allTags = i1644
  return i1636
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i1648 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i1649 = data
  i1648.name = i1649[0]
  i1648.value = i1649[1]
  return i1648
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i1652 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i1653 = data
  i1652.id = i1653[0]
  i1652.name = i1653[1]
  i1652.value = i1653[2]
  return i1652
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i1656 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i1657 = data
  i1656.id = i1657[0]
  i1656.name = i1657[1]
  return i1656
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i1658 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i1659 = data
  i1658.fixedDeltaTime = i1659[0]
  i1658.maximumDeltaTime = i1659[1]
  i1658.timeScale = i1659[2]
  i1658.maximumParticleTimestep = i1659[3]
  return i1658
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i1660 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i1661 = data
  i1660.gravity = new pc.Vec3( i1661[0], i1661[1], i1661[2] )
  i1660.defaultSolverIterations = i1661[3]
  i1660.bounceThreshold = i1661[4]
  i1660.autoSyncTransforms = !!i1661[5]
  i1660.autoSimulation = !!i1661[6]
  var i1663 = i1661[7]
  var i1662 = []
  for(var i = 0; i < i1663.length; i += 1) {
    i1662.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i1663[i + 0]) );
  }
  i1660.collisionMatrix = i1662
  return i1660
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i1666 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i1667 = data
  i1666.enabled = !!i1667[0]
  i1666.layerId = i1667[1]
  i1666.otherLayerId = i1667[2]
  return i1666
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i1668 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i1669 = data
  request.r(i1669[0], i1669[1], 0, i1668, 'material')
  i1668.gravity = new pc.Vec2( i1669[2], i1669[3] )
  i1668.positionIterations = i1669[4]
  i1668.velocityIterations = i1669[5]
  i1668.velocityThreshold = i1669[6]
  i1668.maxLinearCorrection = i1669[7]
  i1668.maxAngularCorrection = i1669[8]
  i1668.maxTranslationSpeed = i1669[9]
  i1668.maxRotationSpeed = i1669[10]
  i1668.baumgarteScale = i1669[11]
  i1668.baumgarteTOIScale = i1669[12]
  i1668.timeToSleep = i1669[13]
  i1668.linearSleepTolerance = i1669[14]
  i1668.angularSleepTolerance = i1669[15]
  i1668.defaultContactOffset = i1669[16]
  i1668.autoSimulation = !!i1669[17]
  i1668.queriesHitTriggers = !!i1669[18]
  i1668.queriesStartInColliders = !!i1669[19]
  i1668.callbacksOnDisable = !!i1669[20]
  i1668.reuseCollisionCallbacks = !!i1669[21]
  i1668.autoSyncTransforms = !!i1669[22]
  var i1671 = i1669[23]
  var i1670 = []
  for(var i = 0; i < i1671.length; i += 1) {
    i1670.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i1671[i + 0]) );
  }
  i1668.collisionMatrix = i1670
  return i1668
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i1674 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i1675 = data
  i1674.enabled = !!i1675[0]
  i1674.layerId = i1675[1]
  i1674.otherLayerId = i1675[2]
  return i1674
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i1676 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i1677 = data
  var i1679 = i1677[0]
  var i1678 = []
  for(var i = 0; i < i1679.length; i += 1) {
    i1678.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1679[i + 0]) );
  }
  i1676.qualityLevels = i1678
  var i1681 = i1677[1]
  var i1680 = []
  for(var i = 0; i < i1681.length; i += 1) {
    i1680.push( i1681[i + 0] );
  }
  i1676.names = i1680
  i1676.shadows = i1677[2]
  i1676.anisotropicFiltering = i1677[3]
  i1676.antiAliasing = i1677[4]
  i1676.lodBias = i1677[5]
  i1676.shadowCascades = i1677[6]
  i1676.shadowDistance = i1677[7]
  i1676.shadowmaskMode = i1677[8]
  i1676.shadowProjection = i1677[9]
  i1676.shadowResolution = i1677[10]
  i1676.softParticles = !!i1677[11]
  i1676.softVegetation = !!i1677[12]
  i1676.activeColorSpace = i1677[13]
  i1676.desiredColorSpace = i1677[14]
  i1676.masterTextureLimit = i1677[15]
  i1676.maxQueuedFrames = i1677[16]
  i1676.particleRaycastBudget = i1677[17]
  i1676.pixelLightCount = i1677[18]
  i1676.realtimeReflectionProbes = !!i1677[19]
  i1676.shadowCascade2Split = i1677[20]
  i1676.shadowCascade4Split = new pc.Vec3( i1677[21], i1677[22], i1677[23] )
  i1676.streamingMipmapsActive = !!i1677[24]
  i1676.vSyncCount = i1677[25]
  i1676.asyncUploadBufferSize = i1677[26]
  i1676.asyncUploadTimeSlice = i1677[27]
  i1676.billboardsFaceCameraPosition = !!i1677[28]
  i1676.shadowNearPlaneOffset = i1677[29]
  i1676.streamingMipmapsMemoryBudget = i1677[30]
  i1676.maximumLODLevel = i1677[31]
  i1676.streamingMipmapsAddAllCameras = !!i1677[32]
  i1676.streamingMipmapsMaxLevelReduction = i1677[33]
  i1676.streamingMipmapsRenderersPerFrame = i1677[34]
  i1676.resolutionScalingFixedDPIFactor = i1677[35]
  i1676.streamingMipmapsMaxFileIORequests = i1677[36]
  i1676.currentQualityLevel = i1677[37]
  return i1676
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i1684 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i1685 = data
  i1684.name = i1685[0]
  var i1687 = i1685[1]
  var i1686 = []
  for(var i = 0; i < i1687.length; i += 1) {
    i1686.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i1687[i + 0]) );
  }
  i1684.tos = i1686
  var i1689 = i1685[2]
  var i1688 = []
  for(var i = 0; i < i1689.length; i += 1) {
    i1688.push( i1689[i + 0] );
  }
  i1684.constant = i1688
  i1684.isValid = !!i1685[3]
  i1684.isHuman = !!i1685[4]
  i1684.hasRootMotion = !!i1685[5]
  return i1684
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i1692 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i1693 = data
  i1692.hash = i1693[0]
  i1692.path = i1693[1]
  return i1692
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask"] = function (request, data, root) {
  var i1694 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AvatarMask' )
  var i1695 = data
  i1694.name = i1695[0]
  var i1697 = i1695[1]
  var i1696 = []
  for(var i = 0; i < i1697.length; i += 1) {
    i1696.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement', i1697[i + 0]) );
  }
  i1694.elements = i1696
  i1694.mask = i1695[2]
  return i1694
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement"] = function (request, data, root) {
  var i1700 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.TransformMaskElement' )
  var i1701 = data
  i1700.path = i1701[0]
  i1700.weight = i1701[1]
  i1700.hash = i1701[2]
  return i1700
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i1702 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i1703 = data
  request.r(i1703[0], i1703[1], 0, i1702, 'm_ObjectArgument')
  i1702.m_ObjectArgumentAssemblyTypeName = i1703[2]
  i1702.m_IntArgument = i1703[3]
  i1702.m_FloatArgument = i1703[4]
  i1702.m_StringArgument = i1703[5]
  i1702.m_BoolArgument = !!i1703[6]
  return i1702
}

Deserializers["UnityEngine.EventSystems.EventTrigger+TriggerEvent"] = function (request, data, root) {
  var i1704 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+TriggerEvent' )
  var i1705 = data
  i1704.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1705[0], i1704.m_PersistentCalls)
  return i1704
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i1708 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i1709 = data
  i1708.weight = i1709[0]
  i1708.vertices = i1709[1]
  i1708.normals = i1709[2]
  i1708.tangents = i1709[3]
  return i1708
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord"] = function (request, data, root) {
  var i1710 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord' )
  var i1711 = data
  i1710.m_GlyphIndex = i1711[0]
  i1710.m_GlyphValueRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphValueRecord', i1711[1], i1710.m_GlyphValueRecord)
  return i1710
}

Deserializers["TMPro.GlyphAnchorPoint"] = function (request, data, root) {
  var i1712 = root || request.c( 'TMPro.GlyphAnchorPoint' )
  var i1713 = data
  i1712.m_XCoordinate = i1713[0]
  i1712.m_YCoordinate = i1713[1]
  return i1712
}

Deserializers["TMPro.MarkPositionAdjustment"] = function (request, data, root) {
  var i1714 = root || request.c( 'TMPro.MarkPositionAdjustment' )
  var i1715 = data
  i1714.m_XPositionAdjustment = i1715[0]
  i1714.m_YPositionAdjustment = i1715[1]
  return i1714
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i1716 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i1717 = data
  i1716.xPlacement = i1717[0]
  i1716.yPlacement = i1717[1]
  i1716.xAdvance = i1717[2]
  i1716.yAdvance = i1717[3]
  return i1716
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphValueRecord"] = function (request, data, root) {
  var i1718 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphValueRecord' )
  var i1719 = data
  i1718.m_XPlacement = i1719[0]
  i1718.m_YPlacement = i1719[1]
  i1718.m_XAdvance = i1719[2]
  i1718.m_YAdvance = i1719[3]
  return i1718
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

Deserializers.buildID = "c626c7d2-f77b-4350-bbb8-006b210909ea";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

