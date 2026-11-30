var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i5880 = root || request.c( 'UnityEngine.JointSpring' )
  var i5881 = data
  i5880.spring = i5881[0]
  i5880.damper = i5881[1]
  i5880.targetPosition = i5881[2]
  return i5880
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i5882 = root || request.c( 'UnityEngine.JointMotor' )
  var i5883 = data
  i5882.m_TargetVelocity = i5883[0]
  i5882.m_Force = i5883[1]
  i5882.m_FreeSpin = i5883[2]
  return i5882
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i5884 = root || request.c( 'UnityEngine.JointLimits' )
  var i5885 = data
  i5884.m_Min = i5885[0]
  i5884.m_Max = i5885[1]
  i5884.m_Bounciness = i5885[2]
  i5884.m_BounceMinVelocity = i5885[3]
  i5884.m_ContactDistance = i5885[4]
  i5884.minBounce = i5885[5]
  i5884.maxBounce = i5885[6]
  return i5884
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i5886 = root || request.c( 'UnityEngine.JointDrive' )
  var i5887 = data
  i5886.m_PositionSpring = i5887[0]
  i5886.m_PositionDamper = i5887[1]
  i5886.m_MaximumForce = i5887[2]
  i5886.m_UseAcceleration = i5887[3]
  return i5886
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i5888 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i5889 = data
  i5888.m_Spring = i5889[0]
  i5888.m_Damper = i5889[1]
  return i5888
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i5890 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i5891 = data
  i5890.m_Limit = i5891[0]
  i5890.m_Bounciness = i5891[1]
  i5890.m_ContactDistance = i5891[2]
  return i5890
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i5892 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i5893 = data
  i5892.m_ExtremumSlip = i5893[0]
  i5892.m_ExtremumValue = i5893[1]
  i5892.m_AsymptoteSlip = i5893[2]
  i5892.m_AsymptoteValue = i5893[3]
  i5892.m_Stiffness = i5893[4]
  return i5892
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i5894 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i5895 = data
  i5894.m_LowerAngle = i5895[0]
  i5894.m_UpperAngle = i5895[1]
  return i5894
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i5896 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i5897 = data
  i5896.m_MotorSpeed = i5897[0]
  i5896.m_MaximumMotorTorque = i5897[1]
  return i5896
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i5898 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i5899 = data
  i5898.m_DampingRatio = i5899[0]
  i5898.m_Frequency = i5899[1]
  i5898.m_Angle = i5899[2]
  return i5898
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i5900 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i5901 = data
  i5900.m_LowerTranslation = i5901[0]
  i5900.m_UpperTranslation = i5901[1]
  return i5900
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i5902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i5903 = data
  i5902.name = i5903[0]
  i5902.halfPrecision = !!i5903[1]
  i5902.useSimplification = !!i5903[2]
  i5902.useUInt32IndexFormat = !!i5903[3]
  i5902.vertexCount = i5903[4]
  i5902.aabb = i5903[5]
  var i5905 = i5903[6]
  var i5904 = []
  for(var i = 0; i < i5905.length; i += 1) {
    i5904.push( !!i5905[i + 0] );
  }
  i5902.streams = i5904
  i5902.vertices = i5903[7]
  var i5907 = i5903[8]
  var i5906 = []
  for(var i = 0; i < i5907.length; i += 1) {
    i5906.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i5907[i + 0]) );
  }
  i5902.subMeshes = i5906
  var i5909 = i5903[9]
  var i5908 = []
  for(var i = 0; i < i5909.length; i += 16) {
    i5908.push( new pc.Mat4().setData(i5909[i + 0], i5909[i + 1], i5909[i + 2], i5909[i + 3],  i5909[i + 4], i5909[i + 5], i5909[i + 6], i5909[i + 7],  i5909[i + 8], i5909[i + 9], i5909[i + 10], i5909[i + 11],  i5909[i + 12], i5909[i + 13], i5909[i + 14], i5909[i + 15]) );
  }
  i5902.bindposes = i5908
  var i5911 = i5903[10]
  var i5910 = []
  for(var i = 0; i < i5911.length; i += 1) {
    i5910.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i5911[i + 0]) );
  }
  i5902.blendShapes = i5910
  return i5902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i5916 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i5917 = data
  i5916.triangles = i5917[0]
  return i5916
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i5922 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i5923 = data
  i5922.name = i5923[0]
  var i5925 = i5923[1]
  var i5924 = []
  for(var i = 0; i < i5925.length; i += 1) {
    i5924.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i5925[i + 0]) );
  }
  i5922.frames = i5924
  return i5922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i5926 = root || new pc.UnityMaterial()
  var i5927 = data
  i5926.name = i5927[0]
  request.r(i5927[1], i5927[2], 0, i5926, 'shader')
  i5926.renderQueue = i5927[3]
  i5926.enableInstancing = !!i5927[4]
  var i5929 = i5927[5]
  var i5928 = []
  for(var i = 0; i < i5929.length; i += 1) {
    i5928.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i5929[i + 0]) );
  }
  i5926.floatParameters = i5928
  var i5931 = i5927[6]
  var i5930 = []
  for(var i = 0; i < i5931.length; i += 1) {
    i5930.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i5931[i + 0]) );
  }
  i5926.colorParameters = i5930
  var i5933 = i5927[7]
  var i5932 = []
  for(var i = 0; i < i5933.length; i += 1) {
    i5932.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i5933[i + 0]) );
  }
  i5926.vectorParameters = i5932
  var i5935 = i5927[8]
  var i5934 = []
  for(var i = 0; i < i5935.length; i += 1) {
    i5934.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i5935[i + 0]) );
  }
  i5926.textureParameters = i5934
  var i5937 = i5927[9]
  var i5936 = []
  for(var i = 0; i < i5937.length; i += 1) {
    i5936.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i5937[i + 0]) );
  }
  i5926.materialFlags = i5936
  return i5926
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i5940 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i5941 = data
  i5940.name = i5941[0]
  i5940.value = i5941[1]
  return i5940
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i5944 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i5945 = data
  i5944.name = i5945[0]
  i5944.value = new pc.Color(i5945[1], i5945[2], i5945[3], i5945[4])
  return i5944
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i5948 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i5949 = data
  i5948.name = i5949[0]
  i5948.value = new pc.Vec4( i5949[1], i5949[2], i5949[3], i5949[4] )
  return i5948
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i5952 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i5953 = data
  i5952.name = i5953[0]
  request.r(i5953[1], i5953[2], 0, i5952, 'value')
  return i5952
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i5956 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i5957 = data
  i5956.name = i5957[0]
  i5956.enabled = !!i5957[1]
  return i5956
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i5958 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i5959 = data
  i5958.name = i5959[0]
  i5958.width = i5959[1]
  i5958.height = i5959[2]
  i5958.mipmapCount = i5959[3]
  i5958.anisoLevel = i5959[4]
  i5958.filterMode = i5959[5]
  i5958.hdr = !!i5959[6]
  i5958.format = i5959[7]
  i5958.wrapMode = i5959[8]
  i5958.alphaIsTransparency = !!i5959[9]
  i5958.alphaSource = i5959[10]
  i5958.graphicsFormat = i5959[11]
  i5958.sRGBTexture = !!i5959[12]
  i5958.desiredColorSpace = i5959[13]
  i5958.wrapU = i5959[14]
  i5958.wrapV = i5959[15]
  return i5958
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i5960 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i5961 = data
  i5960.position = new pc.Vec3( i5961[0], i5961[1], i5961[2] )
  i5960.scale = new pc.Vec3( i5961[3], i5961[4], i5961[5] )
  i5960.rotation = new pc.Quat(i5961[6], i5961[7], i5961[8], i5961[9])
  return i5960
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Rigidbody"] = function (request, data, root) {
  var i5962 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Rigidbody' )
  var i5963 = data
  i5962.mass = i5963[0]
  i5962.drag = i5963[1]
  i5962.angularDrag = i5963[2]
  i5962.useGravity = !!i5963[3]
  i5962.isKinematic = !!i5963[4]
  i5962.constraints = i5963[5]
  i5962.maxAngularVelocity = i5963[6]
  i5962.collisionDetectionMode = i5963[7]
  i5962.interpolation = i5963[8]
  return i5962
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CapsuleCollider"] = function (request, data, root) {
  var i5964 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CapsuleCollider' )
  var i5965 = data
  i5964.center = new pc.Vec3( i5965[0], i5965[1], i5965[2] )
  i5964.radius = i5965[3]
  i5964.height = i5965[4]
  i5964.direction = i5965[5]
  i5964.enabled = !!i5965[6]
  i5964.isTrigger = !!i5965[7]
  request.r(i5965[8], i5965[9], 0, i5964, 'material')
  return i5964
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i5966 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i5967 = data
  request.r(i5967[0], i5967[1], 0, i5966, 'animatorController')
  request.r(i5967[2], i5967[3], 0, i5966, 'avatar')
  i5966.updateMode = i5967[4]
  i5966.hasTransformHierarchy = !!i5967[5]
  i5966.applyRootMotion = !!i5967[6]
  var i5969 = i5967[7]
  var i5968 = []
  for(var i = 0; i < i5969.length; i += 2) {
  request.r(i5969[i + 0], i5969[i + 1], 2, i5968, '')
  }
  i5966.humanBones = i5968
  i5966.enabled = !!i5967[8]
  return i5966
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i5972 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i5973 = data
  i5972.name = i5973[0]
  i5972.tagId = i5973[1]
  i5972.enabled = !!i5973[2]
  i5972.isStatic = !!i5973[3]
  i5972.layer = i5973[4]
  return i5972
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i5974 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i5975 = data
  request.r(i5975[0], i5975[1], 0, i5974, 'sharedMesh')
  var i5977 = i5975[2]
  var i5976 = []
  for(var i = 0; i < i5977.length; i += 2) {
  request.r(i5977[i + 0], i5977[i + 1], 2, i5976, '')
  }
  i5974.bones = i5976
  i5974.updateWhenOffscreen = !!i5975[3]
  i5974.localBounds = i5975[4]
  request.r(i5975[5], i5975[6], 0, i5974, 'rootBone')
  var i5979 = i5975[7]
  var i5978 = []
  for(var i = 0; i < i5979.length; i += 1) {
    i5978.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i5979[i + 0]) );
  }
  i5974.blendShapesWeights = i5978
  i5974.enabled = !!i5975[8]
  request.r(i5975[9], i5975[10], 0, i5974, 'sharedMaterial')
  var i5981 = i5975[11]
  var i5980 = []
  for(var i = 0; i < i5981.length; i += 2) {
  request.r(i5981[i + 0], i5981[i + 1], 2, i5980, '')
  }
  i5974.sharedMaterials = i5980
  i5974.receiveShadows = !!i5975[12]
  i5974.shadowCastingMode = i5975[13]
  i5974.sortingLayerID = i5975[14]
  i5974.sortingOrder = i5975[15]
  i5974.lightmapIndex = i5975[16]
  i5974.lightmapSceneIndex = i5975[17]
  i5974.lightmapScaleOffset = new pc.Vec4( i5975[18], i5975[19], i5975[20], i5975[21] )
  i5974.lightProbeUsage = i5975[22]
  i5974.reflectionProbeUsage = i5975[23]
  return i5974
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i5984 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i5985 = data
  i5984.weight = i5985[0]
  return i5984
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i5988 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i5989 = data
  i5988.pivot = new pc.Vec2( i5989[0], i5989[1] )
  i5988.anchorMin = new pc.Vec2( i5989[2], i5989[3] )
  i5988.anchorMax = new pc.Vec2( i5989[4], i5989[5] )
  i5988.sizeDelta = new pc.Vec2( i5989[6], i5989[7] )
  i5988.anchoredPosition3D = new pc.Vec3( i5989[8], i5989[9], i5989[10] )
  i5988.rotation = new pc.Quat(i5989[11], i5989[12], i5989[13], i5989[14])
  i5988.scale = new pc.Vec3( i5989[15], i5989[16], i5989[17] )
  return i5988
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i5990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i5991 = data
  request.r(i5991[0], i5991[1], 0, i5990, 'additionalVertexStreams')
  i5990.enabled = !!i5991[2]
  request.r(i5991[3], i5991[4], 0, i5990, 'sharedMaterial')
  var i5993 = i5991[5]
  var i5992 = []
  for(var i = 0; i < i5993.length; i += 2) {
  request.r(i5993[i + 0], i5993[i + 1], 2, i5992, '')
  }
  i5990.sharedMaterials = i5992
  i5990.receiveShadows = !!i5991[6]
  i5990.shadowCastingMode = i5991[7]
  i5990.sortingLayerID = i5991[8]
  i5990.sortingOrder = i5991[9]
  i5990.lightmapIndex = i5991[10]
  i5990.lightmapSceneIndex = i5991[11]
  i5990.lightmapScaleOffset = new pc.Vec4( i5991[12], i5991[13], i5991[14], i5991[15] )
  i5990.lightProbeUsage = i5991[16]
  i5990.reflectionProbeUsage = i5991[17]
  return i5990
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i5994 = root || request.c( 'TMPro.TextMeshPro' )
  var i5995 = data
  i5994._SortingLayer = i5995[0]
  i5994._SortingLayerID = i5995[1]
  i5994._SortingOrder = i5995[2]
  i5994.m_hasFontAssetChanged = !!i5995[3]
  request.r(i5995[4], i5995[5], 0, i5994, 'm_renderer')
  i5994.m_maskType = i5995[6]
  i5994.m_text = i5995[7]
  i5994.m_isRightToLeft = !!i5995[8]
  request.r(i5995[9], i5995[10], 0, i5994, 'm_fontAsset')
  request.r(i5995[11], i5995[12], 0, i5994, 'm_sharedMaterial')
  var i5997 = i5995[13]
  var i5996 = []
  for(var i = 0; i < i5997.length; i += 2) {
  request.r(i5997[i + 0], i5997[i + 1], 2, i5996, '')
  }
  i5994.m_fontSharedMaterials = i5996
  request.r(i5995[14], i5995[15], 0, i5994, 'm_fontMaterial')
  var i5999 = i5995[16]
  var i5998 = []
  for(var i = 0; i < i5999.length; i += 2) {
  request.r(i5999[i + 0], i5999[i + 1], 2, i5998, '')
  }
  i5994.m_fontMaterials = i5998
  i5994.m_fontColor32 = UnityEngine.Color32.ConstructColor(i5995[17], i5995[18], i5995[19], i5995[20])
  i5994.m_fontColor = new pc.Color(i5995[21], i5995[22], i5995[23], i5995[24])
  i5994.m_enableVertexGradient = !!i5995[25]
  i5994.m_colorMode = i5995[26]
  i5994.m_fontColorGradient = request.d('TMPro.VertexGradient', i5995[27], i5994.m_fontColorGradient)
  request.r(i5995[28], i5995[29], 0, i5994, 'm_fontColorGradientPreset')
  request.r(i5995[30], i5995[31], 0, i5994, 'm_spriteAsset')
  i5994.m_tintAllSprites = !!i5995[32]
  request.r(i5995[33], i5995[34], 0, i5994, 'm_StyleSheet')
  i5994.m_TextStyleHashCode = i5995[35]
  i5994.m_overrideHtmlColors = !!i5995[36]
  i5994.m_faceColor = UnityEngine.Color32.ConstructColor(i5995[37], i5995[38], i5995[39], i5995[40])
  i5994.m_fontSize = i5995[41]
  i5994.m_fontSizeBase = i5995[42]
  i5994.m_fontWeight = i5995[43]
  i5994.m_enableAutoSizing = !!i5995[44]
  i5994.m_fontSizeMin = i5995[45]
  i5994.m_fontSizeMax = i5995[46]
  i5994.m_fontStyle = i5995[47]
  i5994.m_HorizontalAlignment = i5995[48]
  i5994.m_VerticalAlignment = i5995[49]
  i5994.m_textAlignment = i5995[50]
  i5994.m_characterSpacing = i5995[51]
  i5994.m_characterHorizontalScale = i5995[52]
  i5994.m_wordSpacing = i5995[53]
  i5994.m_lineSpacing = i5995[54]
  i5994.m_lineSpacingMax = i5995[55]
  i5994.m_paragraphSpacing = i5995[56]
  i5994.m_charWidthMaxAdj = i5995[57]
  i5994.m_TextWrappingMode = i5995[58]
  i5994.m_wordWrappingRatios = i5995[59]
  i5994.m_overflowMode = i5995[60]
  request.r(i5995[61], i5995[62], 0, i5994, 'm_linkedTextComponent')
  request.r(i5995[63], i5995[64], 0, i5994, 'parentLinkedComponent')
  i5994.m_enableKerning = !!i5995[65]
  var i6001 = i5995[66]
  var i6000 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i6001.length; i += 1) {
    i6000.add(i6001[i + 0]);
  }
  i5994.m_ActiveFontFeatures = i6000
  i5994.m_enableExtraPadding = !!i5995[67]
  i5994.checkPaddingRequired = !!i5995[68]
  i5994.m_isRichText = !!i5995[69]
  i5994.m_parseCtrlCharacters = !!i5995[70]
  i5994.m_isOrthographic = !!i5995[71]
  i5994.m_isCullingEnabled = !!i5995[72]
  i5994.m_horizontalMapping = i5995[73]
  i5994.m_verticalMapping = i5995[74]
  i5994.m_uvLineOffset = i5995[75]
  i5994.m_geometrySortingOrder = i5995[76]
  i5994.m_IsTextObjectScaleStatic = !!i5995[77]
  i5994.m_VertexBufferAutoSizeReduction = !!i5995[78]
  i5994.m_useMaxVisibleDescender = !!i5995[79]
  i5994.m_pageToDisplay = i5995[80]
  i5994.m_margin = new pc.Vec4( i5995[81], i5995[82], i5995[83], i5995[84] )
  i5994.m_isUsingLegacyAnimationComponent = !!i5995[85]
  i5994.m_isVolumetricText = !!i5995[86]
  request.r(i5995[87], i5995[88], 0, i5994, 'm_Material')
  i5994.m_EmojiFallbackSupport = !!i5995[89]
  i5994.m_Maskable = !!i5995[90]
  i5994.m_Color = new pc.Color(i5995[91], i5995[92], i5995[93], i5995[94])
  i5994.m_RaycastTarget = !!i5995[95]
  i5994.m_RaycastPadding = new pc.Vec4( i5995[96], i5995[97], i5995[98], i5995[99] )
  return i5994
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i6002 = root || request.c( 'TMPro.VertexGradient' )
  var i6003 = data
  i6002.topLeft = new pc.Color(i6003[0], i6003[1], i6003[2], i6003[3])
  i6002.topRight = new pc.Color(i6003[4], i6003[5], i6003[6], i6003[7])
  i6002.bottomLeft = new pc.Color(i6003[8], i6003[9], i6003[10], i6003[11])
  i6002.bottomRight = new pc.Color(i6003[12], i6003[13], i6003[14], i6003[15])
  return i6002
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.TrailRenderer"] = function (request, data, root) {
  var i6006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.TrailRenderer' )
  var i6007 = data
  var i6009 = i6007[0]
  var i6008 = []
  for(var i = 0; i < i6009.length; i += 3) {
    i6008.push( new pc.Vec3( i6009[i + 0], i6009[i + 1], i6009[i + 2] ) );
  }
  i6006.positions = i6008
  i6006.positionCount = i6007[1]
  i6006.time = i6007[2]
  i6006.startWidth = i6007[3]
  i6006.endWidth = i6007[4]
  i6006.widthMultiplier = i6007[5]
  i6006.autodestruct = !!i6007[6]
  i6006.emitting = !!i6007[7]
  i6006.numCornerVertices = i6007[8]
  i6006.numCapVertices = i6007[9]
  i6006.minVertexDistance = i6007[10]
  i6006.colorGradient = i6007[11] ? new pc.ColorGradient(i6007[11][0], i6007[11][1], i6007[11][2]) : null
  i6006.startColor = new pc.Color(i6007[12], i6007[13], i6007[14], i6007[15])
  i6006.endColor = new pc.Color(i6007[16], i6007[17], i6007[18], i6007[19])
  i6006.generateLightingData = !!i6007[20]
  i6006.textureMode = i6007[21]
  i6006.alignment = i6007[22]
  i6006.widthCurve = new pc.AnimationCurve( { keys_flow: i6007[23] } )
  i6006.enabled = !!i6007[24]
  request.r(i6007[25], i6007[26], 0, i6006, 'sharedMaterial')
  var i6011 = i6007[27]
  var i6010 = []
  for(var i = 0; i < i6011.length; i += 2) {
  request.r(i6011[i + 0], i6011[i + 1], 2, i6010, '')
  }
  i6006.sharedMaterials = i6010
  i6006.receiveShadows = !!i6007[28]
  i6006.shadowCastingMode = i6007[29]
  i6006.sortingLayerID = i6007[30]
  i6006.sortingOrder = i6007[31]
  i6006.lightmapIndex = i6007[32]
  i6006.lightmapSceneIndex = i6007[33]
  i6006.lightmapScaleOffset = new pc.Vec4( i6007[34], i6007[35], i6007[36], i6007[37] )
  i6006.lightProbeUsage = i6007[38]
  i6006.reflectionProbeUsage = i6007[39]
  return i6006
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i6014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i6015 = data
  i6014.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i6015[0], i6014.main)
  i6014.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i6015[1], i6014.colorBySpeed)
  i6014.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i6015[2], i6014.colorOverLifetime)
  i6014.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i6015[3], i6014.emission)
  i6014.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i6015[4], i6014.rotationBySpeed)
  i6014.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i6015[5], i6014.rotationOverLifetime)
  i6014.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i6015[6], i6014.shape)
  i6014.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i6015[7], i6014.sizeBySpeed)
  i6014.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i6015[8], i6014.sizeOverLifetime)
  i6014.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i6015[9], i6014.textureSheetAnimation)
  i6014.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i6015[10], i6014.velocityOverLifetime)
  i6014.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i6015[11], i6014.noise)
  i6014.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i6015[12], i6014.inheritVelocity)
  i6014.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i6015[13], i6014.forceOverLifetime)
  i6014.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i6015[14], i6014.limitVelocityOverLifetime)
  i6014.useAutoRandomSeed = !!i6015[15]
  i6014.randomSeed = i6015[16]
  return i6014
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i6016 = root || new pc.ParticleSystemMain()
  var i6017 = data
  i6016.duration = i6017[0]
  i6016.loop = !!i6017[1]
  i6016.prewarm = !!i6017[2]
  i6016.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[3], i6016.startDelay)
  i6016.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[4], i6016.startLifetime)
  i6016.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[5], i6016.startSpeed)
  i6016.startSize3D = !!i6017[6]
  i6016.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[7], i6016.startSizeX)
  i6016.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[8], i6016.startSizeY)
  i6016.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[9], i6016.startSizeZ)
  i6016.startRotation3D = !!i6017[10]
  i6016.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[11], i6016.startRotationX)
  i6016.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[12], i6016.startRotationY)
  i6016.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[13], i6016.startRotationZ)
  i6016.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i6017[14], i6016.startColor)
  i6016.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6017[15], i6016.gravityModifier)
  i6016.simulationSpace = i6017[16]
  request.r(i6017[17], i6017[18], 0, i6016, 'customSimulationSpace')
  i6016.simulationSpeed = i6017[19]
  i6016.useUnscaledTime = !!i6017[20]
  i6016.scalingMode = i6017[21]
  i6016.playOnAwake = !!i6017[22]
  i6016.maxParticles = i6017[23]
  i6016.emitterVelocityMode = i6017[24]
  i6016.stopAction = i6017[25]
  return i6016
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i6018 = root || new pc.MinMaxCurve()
  var i6019 = data
  i6018.mode = i6019[0]
  i6018.curveMin = new pc.AnimationCurve( { keys_flow: i6019[1] } )
  i6018.curveMax = new pc.AnimationCurve( { keys_flow: i6019[2] } )
  i6018.curveMultiplier = i6019[3]
  i6018.constantMin = i6019[4]
  i6018.constantMax = i6019[5]
  return i6018
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i6020 = root || new pc.MinMaxGradient()
  var i6021 = data
  i6020.mode = i6021[0]
  i6020.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i6021[1], i6020.gradientMin)
  i6020.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i6021[2], i6020.gradientMax)
  i6020.colorMin = new pc.Color(i6021[3], i6021[4], i6021[5], i6021[6])
  i6020.colorMax = new pc.Color(i6021[7], i6021[8], i6021[9], i6021[10])
  return i6020
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i6022 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i6023 = data
  i6022.mode = i6023[0]
  var i6025 = i6023[1]
  var i6024 = []
  for(var i = 0; i < i6025.length; i += 1) {
    i6024.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i6025[i + 0]) );
  }
  i6022.colorKeys = i6024
  var i6027 = i6023[2]
  var i6026 = []
  for(var i = 0; i < i6027.length; i += 1) {
    i6026.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i6027[i + 0]) );
  }
  i6022.alphaKeys = i6026
  return i6022
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i6028 = root || new pc.ParticleSystemColorBySpeed()
  var i6029 = data
  i6028.enabled = !!i6029[0]
  i6028.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i6029[1], i6028.color)
  i6028.range = new pc.Vec2( i6029[2], i6029[3] )
  return i6028
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i6032 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i6033 = data
  i6032.color = new pc.Color(i6033[0], i6033[1], i6033[2], i6033[3])
  i6032.time = i6033[4]
  return i6032
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i6036 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i6037 = data
  i6036.alpha = i6037[0]
  i6036.time = i6037[1]
  return i6036
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i6038 = root || new pc.ParticleSystemColorOverLifetime()
  var i6039 = data
  i6038.enabled = !!i6039[0]
  i6038.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i6039[1], i6038.color)
  return i6038
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i6040 = root || new pc.ParticleSystemEmitter()
  var i6041 = data
  i6040.enabled = !!i6041[0]
  i6040.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6041[1], i6040.rateOverTime)
  i6040.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6041[2], i6040.rateOverDistance)
  var i6043 = i6041[3]
  var i6042 = []
  for(var i = 0; i < i6043.length; i += 1) {
    i6042.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i6043[i + 0]) );
  }
  i6040.bursts = i6042
  return i6040
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i6046 = root || new pc.ParticleSystemBurst()
  var i6047 = data
  i6046.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6047[0], i6046.count)
  i6046.cycleCount = i6047[1]
  i6046.minCount = i6047[2]
  i6046.maxCount = i6047[3]
  i6046.repeatInterval = i6047[4]
  i6046.time = i6047[5]
  return i6046
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i6048 = root || new pc.ParticleSystemRotationBySpeed()
  var i6049 = data
  i6048.enabled = !!i6049[0]
  i6048.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6049[1], i6048.x)
  i6048.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6049[2], i6048.y)
  i6048.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6049[3], i6048.z)
  i6048.separateAxes = !!i6049[4]
  i6048.range = new pc.Vec2( i6049[5], i6049[6] )
  return i6048
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i6050 = root || new pc.ParticleSystemRotationOverLifetime()
  var i6051 = data
  i6050.enabled = !!i6051[0]
  i6050.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6051[1], i6050.x)
  i6050.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6051[2], i6050.y)
  i6050.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6051[3], i6050.z)
  i6050.separateAxes = !!i6051[4]
  return i6050
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i6052 = root || new pc.ParticleSystemShape()
  var i6053 = data
  i6052.enabled = !!i6053[0]
  i6052.shapeType = i6053[1]
  i6052.randomDirectionAmount = i6053[2]
  i6052.sphericalDirectionAmount = i6053[3]
  i6052.randomPositionAmount = i6053[4]
  i6052.alignToDirection = !!i6053[5]
  i6052.radius = i6053[6]
  i6052.radiusMode = i6053[7]
  i6052.radiusSpread = i6053[8]
  i6052.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6053[9], i6052.radiusSpeed)
  i6052.radiusThickness = i6053[10]
  i6052.angle = i6053[11]
  i6052.length = i6053[12]
  i6052.boxThickness = new pc.Vec3( i6053[13], i6053[14], i6053[15] )
  i6052.meshShapeType = i6053[16]
  request.r(i6053[17], i6053[18], 0, i6052, 'mesh')
  request.r(i6053[19], i6053[20], 0, i6052, 'meshRenderer')
  request.r(i6053[21], i6053[22], 0, i6052, 'skinnedMeshRenderer')
  i6052.useMeshMaterialIndex = !!i6053[23]
  i6052.meshMaterialIndex = i6053[24]
  i6052.useMeshColors = !!i6053[25]
  i6052.normalOffset = i6053[26]
  i6052.arc = i6053[27]
  i6052.arcMode = i6053[28]
  i6052.arcSpread = i6053[29]
  i6052.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6053[30], i6052.arcSpeed)
  i6052.donutRadius = i6053[31]
  i6052.position = new pc.Vec3( i6053[32], i6053[33], i6053[34] )
  i6052.rotation = new pc.Vec3( i6053[35], i6053[36], i6053[37] )
  i6052.scale = new pc.Vec3( i6053[38], i6053[39], i6053[40] )
  return i6052
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i6054 = root || new pc.ParticleSystemSizeBySpeed()
  var i6055 = data
  i6054.enabled = !!i6055[0]
  i6054.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6055[1], i6054.x)
  i6054.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6055[2], i6054.y)
  i6054.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6055[3], i6054.z)
  i6054.separateAxes = !!i6055[4]
  i6054.range = new pc.Vec2( i6055[5], i6055[6] )
  return i6054
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i6056 = root || new pc.ParticleSystemSizeOverLifetime()
  var i6057 = data
  i6056.enabled = !!i6057[0]
  i6056.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6057[1], i6056.x)
  i6056.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6057[2], i6056.y)
  i6056.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6057[3], i6056.z)
  i6056.separateAxes = !!i6057[4]
  return i6056
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i6058 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i6059 = data
  i6058.enabled = !!i6059[0]
  i6058.mode = i6059[1]
  i6058.animation = i6059[2]
  i6058.numTilesX = i6059[3]
  i6058.numTilesY = i6059[4]
  i6058.useRandomRow = !!i6059[5]
  i6058.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6059[6], i6058.frameOverTime)
  i6058.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6059[7], i6058.startFrame)
  i6058.cycleCount = i6059[8]
  i6058.rowIndex = i6059[9]
  i6058.flipU = i6059[10]
  i6058.flipV = i6059[11]
  i6058.spriteCount = i6059[12]
  var i6061 = i6059[13]
  var i6060 = []
  for(var i = 0; i < i6061.length; i += 2) {
  request.r(i6061[i + 0], i6061[i + 1], 2, i6060, '')
  }
  i6058.sprites = i6060
  return i6058
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i6064 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i6065 = data
  i6064.enabled = !!i6065[0]
  i6064.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[1], i6064.x)
  i6064.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[2], i6064.y)
  i6064.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[3], i6064.z)
  i6064.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[4], i6064.radial)
  i6064.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[5], i6064.speedModifier)
  i6064.space = i6065[6]
  i6064.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[7], i6064.orbitalX)
  i6064.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[8], i6064.orbitalY)
  i6064.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[9], i6064.orbitalZ)
  i6064.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[10], i6064.orbitalOffsetX)
  i6064.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[11], i6064.orbitalOffsetY)
  i6064.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6065[12], i6064.orbitalOffsetZ)
  return i6064
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i6066 = root || new pc.ParticleSystemNoise()
  var i6067 = data
  i6066.enabled = !!i6067[0]
  i6066.separateAxes = !!i6067[1]
  i6066.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[2], i6066.strengthX)
  i6066.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[3], i6066.strengthY)
  i6066.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[4], i6066.strengthZ)
  i6066.frequency = i6067[5]
  i6066.damping = !!i6067[6]
  i6066.octaveCount = i6067[7]
  i6066.octaveMultiplier = i6067[8]
  i6066.octaveScale = i6067[9]
  i6066.quality = i6067[10]
  i6066.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[11], i6066.scrollSpeed)
  i6066.scrollSpeedMultiplier = i6067[12]
  i6066.remapEnabled = !!i6067[13]
  i6066.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[14], i6066.remapX)
  i6066.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[15], i6066.remapY)
  i6066.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[16], i6066.remapZ)
  i6066.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[17], i6066.positionAmount)
  i6066.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[18], i6066.rotationAmount)
  i6066.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6067[19], i6066.sizeAmount)
  return i6066
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i6068 = root || new pc.ParticleSystemInheritVelocity()
  var i6069 = data
  i6068.enabled = !!i6069[0]
  i6068.mode = i6069[1]
  i6068.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6069[2], i6068.curve)
  return i6068
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i6070 = root || new pc.ParticleSystemForceOverLifetime()
  var i6071 = data
  i6070.enabled = !!i6071[0]
  i6070.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6071[1], i6070.x)
  i6070.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6071[2], i6070.y)
  i6070.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6071[3], i6070.z)
  i6070.space = i6071[4]
  i6070.randomized = !!i6071[5]
  return i6070
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i6072 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i6073 = data
  i6072.enabled = !!i6073[0]
  i6072.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6073[1], i6072.limit)
  i6072.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6073[2], i6072.limitX)
  i6072.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6073[3], i6072.limitY)
  i6072.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6073[4], i6072.limitZ)
  i6072.dampen = i6073[5]
  i6072.separateAxes = !!i6073[6]
  i6072.space = i6073[7]
  i6072.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i6073[8], i6072.drag)
  i6072.multiplyDragByParticleSize = !!i6073[9]
  i6072.multiplyDragByParticleVelocity = !!i6073[10]
  return i6072
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i6074 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i6075 = data
  request.r(i6075[0], i6075[1], 0, i6074, 'mesh')
  i6074.meshCount = i6075[2]
  i6074.activeVertexStreamsCount = i6075[3]
  i6074.alignment = i6075[4]
  i6074.renderMode = i6075[5]
  i6074.sortMode = i6075[6]
  i6074.lengthScale = i6075[7]
  i6074.velocityScale = i6075[8]
  i6074.cameraVelocityScale = i6075[9]
  i6074.normalDirection = i6075[10]
  i6074.sortingFudge = i6075[11]
  i6074.minParticleSize = i6075[12]
  i6074.maxParticleSize = i6075[13]
  i6074.pivot = new pc.Vec3( i6075[14], i6075[15], i6075[16] )
  request.r(i6075[17], i6075[18], 0, i6074, 'trailMaterial')
  i6074.applyActiveColorSpace = !!i6075[19]
  i6074.enabled = !!i6075[20]
  request.r(i6075[21], i6075[22], 0, i6074, 'sharedMaterial')
  var i6077 = i6075[23]
  var i6076 = []
  for(var i = 0; i < i6077.length; i += 2) {
  request.r(i6077[i + 0], i6077[i + 1], 2, i6076, '')
  }
  i6074.sharedMaterials = i6076
  i6074.receiveShadows = !!i6075[24]
  i6074.shadowCastingMode = i6075[25]
  i6074.sortingLayerID = i6075[26]
  i6074.sortingOrder = i6075[27]
  i6074.lightmapIndex = i6075[28]
  i6074.lightmapSceneIndex = i6075[29]
  i6074.lightmapScaleOffset = new pc.Vec4( i6075[30], i6075[31], i6075[32], i6075[33] )
  i6074.lightProbeUsage = i6075[34]
  i6074.reflectionProbeUsage = i6075[35]
  return i6074
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i6078 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i6079 = data
  request.r(i6079[0], i6079[1], 0, i6078, 'sharedMesh')
  return i6078
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i6080 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i6081 = data
  i6080.center = new pc.Vec3( i6081[0], i6081[1], i6081[2] )
  i6080.size = new pc.Vec3( i6081[3], i6081[4], i6081[5] )
  i6080.enabled = !!i6081[6]
  i6080.isTrigger = !!i6081[7]
  request.r(i6081[8], i6081[9], 0, i6080, 'material')
  return i6080
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SphereCollider"] = function (request, data, root) {
  var i6082 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SphereCollider' )
  var i6083 = data
  i6082.center = new pc.Vec3( i6083[0], i6083[1], i6083[2] )
  i6082.radius = i6083[3]
  i6082.enabled = !!i6083[4]
  i6082.isTrigger = !!i6083[5]
  request.r(i6083[6], i6083[7], 0, i6082, 'material')
  return i6082
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i6084 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i6085 = data
  i6084.planeDistance = i6085[0]
  i6084.referencePixelsPerUnit = i6085[1]
  i6084.isFallbackOverlay = !!i6085[2]
  i6084.renderMode = i6085[3]
  i6084.renderOrder = i6085[4]
  i6084.sortingLayerName = i6085[5]
  i6084.sortingOrder = i6085[6]
  i6084.scaleFactor = i6085[7]
  request.r(i6085[8], i6085[9], 0, i6084, 'worldCamera')
  i6084.overrideSorting = !!i6085[10]
  i6084.pixelPerfect = !!i6085[11]
  i6084.targetDisplay = i6085[12]
  i6084.overridePixelPerfect = !!i6085[13]
  i6084.enabled = !!i6085[14]
  return i6084
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i6086 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i6087 = data
  i6086.m_UiScaleMode = i6087[0]
  i6086.m_ReferencePixelsPerUnit = i6087[1]
  i6086.m_ScaleFactor = i6087[2]
  i6086.m_ReferenceResolution = new pc.Vec2( i6087[3], i6087[4] )
  i6086.m_ScreenMatchMode = i6087[5]
  i6086.m_MatchWidthOrHeight = i6087[6]
  i6086.m_PhysicalUnit = i6087[7]
  i6086.m_FallbackScreenDPI = i6087[8]
  i6086.m_DefaultSpriteDPI = i6087[9]
  i6086.m_DynamicPixelsPerUnit = i6087[10]
  i6086.m_PresetInfoIsWorld = !!i6087[11]
  return i6086
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i6088 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i6089 = data
  i6088.m_IgnoreReversedGraphics = !!i6089[0]
  i6088.m_BlockingObjects = i6089[1]
  i6088.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i6089[2] )
  return i6088
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i6090 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i6091 = data
  i6090.cullTransparentMesh = !!i6091[0]
  return i6090
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i6092 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i6093 = data
  i6092.m_hasFontAssetChanged = !!i6093[0]
  request.r(i6093[1], i6093[2], 0, i6092, 'm_baseMaterial')
  i6092.m_maskOffset = new pc.Vec4( i6093[3], i6093[4], i6093[5], i6093[6] )
  i6092.m_text = i6093[7]
  i6092.m_isRightToLeft = !!i6093[8]
  request.r(i6093[9], i6093[10], 0, i6092, 'm_fontAsset')
  request.r(i6093[11], i6093[12], 0, i6092, 'm_sharedMaterial')
  var i6095 = i6093[13]
  var i6094 = []
  for(var i = 0; i < i6095.length; i += 2) {
  request.r(i6095[i + 0], i6095[i + 1], 2, i6094, '')
  }
  i6092.m_fontSharedMaterials = i6094
  request.r(i6093[14], i6093[15], 0, i6092, 'm_fontMaterial')
  var i6097 = i6093[16]
  var i6096 = []
  for(var i = 0; i < i6097.length; i += 2) {
  request.r(i6097[i + 0], i6097[i + 1], 2, i6096, '')
  }
  i6092.m_fontMaterials = i6096
  i6092.m_fontColor32 = UnityEngine.Color32.ConstructColor(i6093[17], i6093[18], i6093[19], i6093[20])
  i6092.m_fontColor = new pc.Color(i6093[21], i6093[22], i6093[23], i6093[24])
  i6092.m_enableVertexGradient = !!i6093[25]
  i6092.m_colorMode = i6093[26]
  i6092.m_fontColorGradient = request.d('TMPro.VertexGradient', i6093[27], i6092.m_fontColorGradient)
  request.r(i6093[28], i6093[29], 0, i6092, 'm_fontColorGradientPreset')
  request.r(i6093[30], i6093[31], 0, i6092, 'm_spriteAsset')
  i6092.m_tintAllSprites = !!i6093[32]
  request.r(i6093[33], i6093[34], 0, i6092, 'm_StyleSheet')
  i6092.m_TextStyleHashCode = i6093[35]
  i6092.m_overrideHtmlColors = !!i6093[36]
  i6092.m_faceColor = UnityEngine.Color32.ConstructColor(i6093[37], i6093[38], i6093[39], i6093[40])
  i6092.m_fontSize = i6093[41]
  i6092.m_fontSizeBase = i6093[42]
  i6092.m_fontWeight = i6093[43]
  i6092.m_enableAutoSizing = !!i6093[44]
  i6092.m_fontSizeMin = i6093[45]
  i6092.m_fontSizeMax = i6093[46]
  i6092.m_fontStyle = i6093[47]
  i6092.m_HorizontalAlignment = i6093[48]
  i6092.m_VerticalAlignment = i6093[49]
  i6092.m_textAlignment = i6093[50]
  i6092.m_characterSpacing = i6093[51]
  i6092.m_characterHorizontalScale = i6093[52]
  i6092.m_wordSpacing = i6093[53]
  i6092.m_lineSpacing = i6093[54]
  i6092.m_lineSpacingMax = i6093[55]
  i6092.m_paragraphSpacing = i6093[56]
  i6092.m_charWidthMaxAdj = i6093[57]
  i6092.m_TextWrappingMode = i6093[58]
  i6092.m_wordWrappingRatios = i6093[59]
  i6092.m_overflowMode = i6093[60]
  request.r(i6093[61], i6093[62], 0, i6092, 'm_linkedTextComponent')
  request.r(i6093[63], i6093[64], 0, i6092, 'parentLinkedComponent')
  i6092.m_enableKerning = !!i6093[65]
  var i6099 = i6093[66]
  var i6098 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i6099.length; i += 1) {
    i6098.add(i6099[i + 0]);
  }
  i6092.m_ActiveFontFeatures = i6098
  i6092.m_enableExtraPadding = !!i6093[67]
  i6092.checkPaddingRequired = !!i6093[68]
  i6092.m_isRichText = !!i6093[69]
  i6092.m_parseCtrlCharacters = !!i6093[70]
  i6092.m_isOrthographic = !!i6093[71]
  i6092.m_isCullingEnabled = !!i6093[72]
  i6092.m_horizontalMapping = i6093[73]
  i6092.m_verticalMapping = i6093[74]
  i6092.m_uvLineOffset = i6093[75]
  i6092.m_geometrySortingOrder = i6093[76]
  i6092.m_IsTextObjectScaleStatic = !!i6093[77]
  i6092.m_VertexBufferAutoSizeReduction = !!i6093[78]
  i6092.m_useMaxVisibleDescender = !!i6093[79]
  i6092.m_pageToDisplay = i6093[80]
  i6092.m_margin = new pc.Vec4( i6093[81], i6093[82], i6093[83], i6093[84] )
  i6092.m_isUsingLegacyAnimationComponent = !!i6093[85]
  i6092.m_isVolumetricText = !!i6093[86]
  request.r(i6093[87], i6093[88], 0, i6092, 'm_Material')
  i6092.m_EmojiFallbackSupport = !!i6093[89]
  i6092.m_Maskable = !!i6093[90]
  i6092.m_Color = new pc.Color(i6093[91], i6093[92], i6093[93], i6093[94])
  i6092.m_RaycastTarget = !!i6093[95]
  i6092.m_RaycastPadding = new pc.Vec4( i6093[96], i6093[97], i6093[98], i6093[99] )
  return i6092
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i6100 = root || request.c( 'UnityEngine.UI.Image' )
  var i6101 = data
  request.r(i6101[0], i6101[1], 0, i6100, 'm_Sprite')
  i6100.m_Type = i6101[2]
  i6100.m_PreserveAspect = !!i6101[3]
  i6100.m_FillCenter = !!i6101[4]
  i6100.m_FillMethod = i6101[5]
  i6100.m_FillAmount = i6101[6]
  i6100.m_FillClockwise = !!i6101[7]
  i6100.m_FillOrigin = i6101[8]
  i6100.m_UseSpriteMesh = !!i6101[9]
  i6100.m_PixelsPerUnitMultiplier = i6101[10]
  request.r(i6101[11], i6101[12], 0, i6100, 'm_Material')
  i6100.m_Maskable = !!i6101[13]
  i6100.m_Color = new pc.Color(i6101[14], i6101[15], i6101[16], i6101[17])
  i6100.m_RaycastTarget = !!i6101[18]
  i6100.m_RaycastPadding = new pc.Vec4( i6101[19], i6101[20], i6101[21], i6101[22] )
  return i6100
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i6102 = root || request.c( 'UnityEngine.UI.Button' )
  var i6103 = data
  i6102.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i6103[0], i6102.m_OnClick)
  i6102.m_Navigation = request.d('UnityEngine.UI.Navigation', i6103[1], i6102.m_Navigation)
  i6102.m_Transition = i6103[2]
  i6102.m_Colors = request.d('UnityEngine.UI.ColorBlock', i6103[3], i6102.m_Colors)
  i6102.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i6103[4], i6102.m_SpriteState)
  i6102.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i6103[5], i6102.m_AnimationTriggers)
  i6102.m_Interactable = !!i6103[6]
  request.r(i6103[7], i6103[8], 0, i6102, 'm_TargetGraphic')
  return i6102
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i6104 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i6105 = data
  i6104.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i6105[0], i6104.m_PersistentCalls)
  return i6104
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i6106 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i6107 = data
  var i6109 = i6107[0]
  var i6108 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i6109.length; i += 1) {
    i6108.add(request.d('UnityEngine.Events.PersistentCall', i6109[i + 0]));
  }
  i6106.m_Calls = i6108
  return i6106
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i6112 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i6113 = data
  request.r(i6113[0], i6113[1], 0, i6112, 'm_Target')
  i6112.m_TargetAssemblyTypeName = i6113[2]
  i6112.m_MethodName = i6113[3]
  i6112.m_Mode = i6113[4]
  i6112.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i6113[5], i6112.m_Arguments)
  i6112.m_CallState = i6113[6]
  return i6112
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i6114 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i6115 = data
  i6114.m_Mode = i6115[0]
  i6114.m_WrapAround = !!i6115[1]
  request.r(i6115[2], i6115[3], 0, i6114, 'm_SelectOnUp')
  request.r(i6115[4], i6115[5], 0, i6114, 'm_SelectOnDown')
  request.r(i6115[6], i6115[7], 0, i6114, 'm_SelectOnLeft')
  request.r(i6115[8], i6115[9], 0, i6114, 'm_SelectOnRight')
  return i6114
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i6116 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i6117 = data
  i6116.m_NormalColor = new pc.Color(i6117[0], i6117[1], i6117[2], i6117[3])
  i6116.m_HighlightedColor = new pc.Color(i6117[4], i6117[5], i6117[6], i6117[7])
  i6116.m_PressedColor = new pc.Color(i6117[8], i6117[9], i6117[10], i6117[11])
  i6116.m_SelectedColor = new pc.Color(i6117[12], i6117[13], i6117[14], i6117[15])
  i6116.m_DisabledColor = new pc.Color(i6117[16], i6117[17], i6117[18], i6117[19])
  i6116.m_ColorMultiplier = i6117[20]
  i6116.m_FadeDuration = i6117[21]
  return i6116
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i6118 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i6119 = data
  request.r(i6119[0], i6119[1], 0, i6118, 'm_HighlightedSprite')
  request.r(i6119[2], i6119[3], 0, i6118, 'm_PressedSprite')
  request.r(i6119[4], i6119[5], 0, i6118, 'm_SelectedSprite')
  request.r(i6119[6], i6119[7], 0, i6118, 'm_DisabledSprite')
  return i6118
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i6120 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i6121 = data
  i6120.m_NormalTrigger = i6121[0]
  i6120.m_HighlightedTrigger = i6121[1]
  i6120.m_PressedTrigger = i6121[2]
  i6120.m_SelectedTrigger = i6121[3]
  i6120.m_DisabledTrigger = i6121[4]
  return i6120
}

Deserializers["UnityEngine.UI.GridLayoutGroup"] = function (request, data, root) {
  var i6122 = root || request.c( 'UnityEngine.UI.GridLayoutGroup' )
  var i6123 = data
  i6122.m_StartCorner = i6123[0]
  i6122.m_StartAxis = i6123[1]
  i6122.m_CellSize = new pc.Vec2( i6123[2], i6123[3] )
  i6122.m_Spacing = new pc.Vec2( i6123[4], i6123[5] )
  i6122.m_Constraint = i6123[6]
  i6122.m_ConstraintCount = i6123[7]
  i6122.m_Padding = UnityEngine.RectOffset.FromPaddings(i6123[8], i6123[9], i6123[10], i6123[11])
  i6122.m_ChildAlignment = i6123[12]
  return i6122
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i6124 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i6125 = data
  i6124.m_Spacing = i6125[0]
  i6124.m_ChildForceExpandWidth = !!i6125[1]
  i6124.m_ChildForceExpandHeight = !!i6125[2]
  i6124.m_ChildControlWidth = !!i6125[3]
  i6124.m_ChildControlHeight = !!i6125[4]
  i6124.m_ChildScaleWidth = !!i6125[5]
  i6124.m_ChildScaleHeight = !!i6125[6]
  i6124.m_ReverseArrangement = !!i6125[7]
  i6124.m_Padding = UnityEngine.RectOffset.FromPaddings(i6125[8], i6125[9], i6125[10], i6125[11])
  i6124.m_ChildAlignment = i6125[12]
  return i6124
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i6126 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i6127 = data
  i6126.m_HorizontalFit = i6127[0]
  i6126.m_VerticalFit = i6127[1]
  return i6126
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i6128 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i6129 = data
  request.r(i6129[0], i6129[1], 0, i6128, 'm_Content')
  i6128.m_Horizontal = !!i6129[2]
  i6128.m_Vertical = !!i6129[3]
  i6128.m_MovementType = i6129[4]
  i6128.m_Elasticity = i6129[5]
  i6128.m_Inertia = !!i6129[6]
  i6128.m_DecelerationRate = i6129[7]
  i6128.m_ScrollSensitivity = i6129[8]
  request.r(i6129[9], i6129[10], 0, i6128, 'm_Viewport')
  request.r(i6129[11], i6129[12], 0, i6128, 'm_HorizontalScrollbar')
  request.r(i6129[13], i6129[14], 0, i6128, 'm_VerticalScrollbar')
  i6128.m_HorizontalScrollbarVisibility = i6129[15]
  i6128.m_VerticalScrollbarVisibility = i6129[16]
  i6128.m_HorizontalScrollbarSpacing = i6129[17]
  i6128.m_VerticalScrollbarSpacing = i6129[18]
  i6128.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i6129[19], i6128.m_OnValueChanged)
  return i6128
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i6130 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i6131 = data
  i6130.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i6131[0], i6130.m_PersistentCalls)
  return i6130
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i6132 = root || request.c( 'UnityEngine.UI.Mask' )
  var i6133 = data
  i6132.m_ShowMaskGraphic = !!i6133[0]
  return i6132
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i6134 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i6135 = data
  request.r(i6135[0], i6135[1], 0, i6134, 'm_HandleRect')
  i6134.m_Direction = i6135[2]
  i6134.m_Value = i6135[3]
  i6134.m_Size = i6135[4]
  i6134.m_NumberOfSteps = i6135[5]
  i6134.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i6135[6], i6134.m_OnValueChanged)
  i6134.m_Navigation = request.d('UnityEngine.UI.Navigation', i6135[7], i6134.m_Navigation)
  i6134.m_Transition = i6135[8]
  i6134.m_Colors = request.d('UnityEngine.UI.ColorBlock', i6135[9], i6134.m_Colors)
  i6134.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i6135[10], i6134.m_SpriteState)
  i6134.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i6135[11], i6134.m_AnimationTriggers)
  i6134.m_Interactable = !!i6135[12]
  request.r(i6135[13], i6135[14], 0, i6134, 'm_TargetGraphic')
  return i6134
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i6136 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i6137 = data
  i6136.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i6137[0], i6136.m_PersistentCalls)
  return i6136
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i6138 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i6139 = data
  i6138.m_Alpha = i6139[0]
  i6138.m_Interactable = !!i6139[1]
  i6138.m_BlocksRaycasts = !!i6139[2]
  i6138.m_IgnoreParentGroups = !!i6139[3]
  i6138.enabled = !!i6139[4]
  return i6138
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i6140 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i6141 = data
  i6140.name = i6141[0]
  i6140.index = i6141[1]
  i6140.startup = !!i6141[2]
  return i6140
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i6142 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i6143 = data
  i6142.type = i6143[0]
  i6142.color = new pc.Color(i6143[1], i6143[2], i6143[3], i6143[4])
  i6142.cullingMask = i6143[5]
  i6142.intensity = i6143[6]
  i6142.range = i6143[7]
  i6142.spotAngle = i6143[8]
  i6142.shadows = i6143[9]
  i6142.shadowNormalBias = i6143[10]
  i6142.shadowBias = i6143[11]
  i6142.shadowStrength = i6143[12]
  i6142.shadowResolution = i6143[13]
  i6142.lightmapBakeType = i6143[14]
  i6142.renderMode = i6143[15]
  request.r(i6143[16], i6143[17], 0, i6142, 'cookie')
  i6142.cookieSize = i6143[18]
  i6142.shadowNearPlane = i6143[19]
  i6142.occlusionMaskChannel = i6143[20]
  i6142.isBaked = !!i6143[21]
  i6142.mixedLightingMode = i6143[22]
  i6142.enabled = !!i6143[23]
  return i6142
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i6144 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i6145 = data
  request.r(i6145[0], i6145[1], 0, i6144, 'clip')
  request.r(i6145[2], i6145[3], 0, i6144, 'outputAudioMixerGroup')
  i6144.playOnAwake = !!i6145[4]
  i6144.loop = !!i6145[5]
  i6144.time = i6145[6]
  i6144.volume = i6145[7]
  i6144.pitch = i6145[8]
  i6144.enabled = !!i6145[9]
  return i6144
}

Deserializers["PlayableSpatialAudio"] = function (request, data, root) {
  var i6146 = root || request.c( 'PlayableSpatialAudio' )
  var i6147 = data
  request.r(i6147[0], i6147[1], 0, i6146, 'listener')
  request.r(i6147[2], i6147[3], 0, i6146, 'source')
  i6146.volume = i6147[4]
  i6146.minDistance = i6147[5]
  i6146.maxDistance = i6147[6]
  i6146.linear = !!i6147[7]
  return i6146
}

Deserializers["StealEggGame"] = function (request, data, root) {
  var i6148 = root || request.c( 'StealEggGame' )
  var i6149 = data
  var i6151 = i6149[0]
  var i6150 = []
  for(var i = 0; i < i6151.length; i += 1) {
    i6150.push( request.d('StealEggGame+PetInfo', i6151[i + 0]) );
  }
  i6148.petCatalog = i6150
  var i6153 = i6149[1]
  var i6152 = []
  for(var i = 0; i < i6153.length; i += 1) {
    i6152.push( request.d('StealEggGame+TrailInfo', i6153[i + 0]) );
  }
  i6148.trails = i6152
  var i6155 = i6149[2]
  var i6154 = []
  for(var i = 0; i < i6155.length; i += 1) {
    i6154.push( request.d('StealEggGame+BoostInfo', i6155[i + 0]) );
  }
  i6148.luckyEggRewards = i6154
  request.r(i6149[3], i6149[4], 0, i6148, 'playerHair')
  var i6157 = i6149[5]
  var i6156 = []
  for(var i = 0; i < i6157.length; i += 2) {
  request.r(i6157[i + 0], i6157[i + 1], 2, i6156, '')
  }
  i6148.outfitHairs = i6156
  var i6159 = i6149[6]
  var i6158 = []
  for(var i = 0; i < i6159.length; i += 2) {
  request.r(i6159[i + 0], i6159[i + 1], 2, i6158, '')
  }
  i6148.outfitFaces = i6158
  var i6161 = i6149[7]
  var i6160 = []
  for(var i = 0; i < i6161.length; i += 2) {
  request.r(i6161[i + 0], i6161[i + 1], 2, i6160, '')
  }
  i6148.outfitShirts = i6160
  var i6163 = i6149[8]
  var i6162 = []
  for(var i = 0; i < i6163.length; i += 2) {
  request.r(i6163[i + 0], i6163[i + 1], 2, i6162, '')
  }
  i6148.outfitPants = i6162
  var i6165 = i6149[9]
  var i6164 = []
  for(var i = 0; i < i6165.length; i += 2) {
  request.r(i6165[i + 0], i6165[i + 1], 2, i6164, '')
  }
  i6148.rarityMaterials = i6164
  var i6167 = i6149[10]
  var i6166 = []
  for(var i = 0; i < i6167.length; i += 2) {
  request.r(i6167[i + 0], i6167[i + 1], 2, i6166, '')
  }
  i6148.rarityWorldMaterials = i6166
  request.r(i6149[11], i6149[12], 0, i6148, 'rarityFont')
  var i6169 = i6149[13]
  var i6168 = []
  for(var i = 0; i < i6169.length; i += 2) {
  request.r(i6169[i + 0], i6169[i + 1], 2, i6168, '')
  }
  i6148.rarityFrames = i6168
  request.r(i6149[14], i6149[15], 0, i6148, 'batIcon')
  request.r(i6149[16], i6149[17], 0, i6148, 'nightIcon')
  request.r(i6149[18], i6149[19], 0, i6148, 'dayIcon')
  request.r(i6149[20], i6149[21], 0, i6148, 'trainBoostIcon')
  request.r(i6149[22], i6149[23], 0, i6148, 'incubateBoostIcon')
  request.r(i6149[24], i6149[25], 0, i6148, 'batPrefab')
  request.r(i6149[26], i6149[27], 0, i6148, 'luckyEggPrefab')
  request.r(i6149[28], i6149[29], 0, i6148, 'incubateTimerPrefab')
  request.r(i6149[30], i6149[31], 0, i6148, 'floatingTextPrefab')
  request.r(i6149[32], i6149[33], 0, i6148, 'npcTemplate')
  request.r(i6149[34], i6149[35], 0, i6148, 'footstepSound')
  request.r(i6149[36], i6149[37], 0, i6148, 'clickSound')
  request.r(i6149[38], i6149[39], 0, i6148, 'closeSound')
  request.r(i6149[40], i6149[41], 0, i6148, 'rewardSound')
  request.r(i6149[42], i6149[43], 0, i6148, 'upgradeSound')
  request.r(i6149[44], i6149[45], 0, i6148, 'trainSound')
  request.r(i6149[46], i6149[47], 0, i6148, 'equipSound')
  request.r(i6149[48], i6149[49], 0, i6148, 'fuseSound')
  request.r(i6149[50], i6149[51], 0, i6148, 'frogSound')
  request.r(i6149[52], i6149[53], 0, i6148, 'progressSound')
  request.r(i6149[54], i6149[55], 0, i6148, 'warningSound')
  request.r(i6149[56], i6149[57], 0, i6148, 'crackSound')
  request.r(i6149[58], i6149[59], 0, i6148, 'popupSound')
  i6148.coopPrices = i6149[60]
  i6148.coopModelByLevel = i6149[61]
  i6148.coopBaseSlots = i6149[62]
  i6148.treadmillPrices = i6149[63]
  i6148.treadmillTrainValues = i6149[64]
  i6148.priceMultiplier = i6149[65]
  i6148.dayDuration = i6149[66]
  i6148.nightDuration = i6149[67]
  i6148.nightIncubateMultiplier = i6149[68]
  i6148.dayLightIntensity = i6149[69]
  i6148.lightTransition = i6149[70]
  i6148.incomeMultiplierBySize = i6149[71]
  i6148.sellPriceMultiplier = i6149[72]
  i6148.luckyFrogFeedMultiplier = i6149[73]
  i6148.trainTick = i6149[74]
  i6148.hatchDuration = i6149[75]
  i6148.luckyEggOpenDuration = i6149[76]
  i6148.fuseDuration = i6149[77]
  i6148.npcCount = i6149[78]
  i6148.npcCoopSmallPets = i6149[79]
  i6148.npcCoopBigPetSize = i6149[80]
  i6148.npcMinSpeed = i6149[81]
  i6148.npcMaxSpeed = i6149[82]
  i6148.batCooldown = i6149[83]
  i6148.batForce = i6149[84]
  var i6171 = i6149[85]
  var i6170 = []
  for(var i = 0; i < i6171.length; i += 1) {
    i6170.push( request.d('StealEggGame+House', i6171[i + 0]) );
  }
  i6148.houses = i6170
  request.r(i6149[86], i6149[87], 0, i6148, 'fuseMachine')
  request.r(i6149[88], i6149[89], 0, i6148, 'exchangeShop')
  request.r(i6149[90], i6149[91], 0, i6148, 'luckyFrog')
  request.r(i6149[92], i6149[93], 0, i6148, 'luckyEggSpawn')
  request.r(i6149[94], i6149[95], 0, i6148, 'luckyEggTarget')
  request.r(i6149[96], i6149[97], 0, i6148, 'teleportPoint')
  request.r(i6149[98], i6149[99], 0, i6148, 'lobbyCenter')
  request.r(i6149[100], i6149[101], 0, i6148, 'originalUI')
  i6148.lobbySize = new pc.Vec3( i6149[102], i6149[103], i6149[104] )
  request.r(i6149[105], i6149[106], 0, i6148, 'combatArea')
  request.r(i6149[107], i6149[108], 0, i6148, 'nightGraphic')
  request.r(i6149[109], i6149[110], 0, i6148, 'nightText')
  request.r(i6149[111], i6149[112], 0, i6148, 'sun')
  var i6173 = i6149[113]
  var i6172 = []
  for(var i = 0; i < i6173.length; i += 2) {
  request.r(i6173[i + 0], i6173[i + 1], 2, i6172, '')
  }
  i6148.npcModels = i6172
  var i6175 = i6149[114]
  var i6174 = []
  for(var i = 0; i < i6175.length; i += 1) {
    i6174.push( request.d('StealEggGame+Zone', i6175[i + 0]) );
  }
  i6148.zones = i6174
  request.r(i6149[115], i6149[116], 0, i6148, 'player')
  request.r(i6149[117], i6149[118], 0, i6148, 'home')
  request.r(i6149[119], i6149[120], 0, i6148, 'safePoint')
  request.r(i6149[121], i6149[122], 0, i6148, 'rightHandSlot')
  request.r(i6149[123], i6149[124], 0, i6148, 'playerCoopArea')
  request.r(i6149[125], i6149[126], 0, i6148, 'trainingPoint')
  request.r(i6149[127], i6149[128], 0, i6148, 'gameCamera')
  request.r(i6149[129], i6149[130], 0, i6148, 'playerAnimator')
  request.r(i6149[131], i6149[132], 0, i6148, 'ragdoll')
  request.r(i6149[133], i6149[134], 0, i6148, 'uiFont')
  request.r(i6149[135], i6149[136], 0, i6148, 'guideMaterial')
  request.r(i6149[137], i6149[138], 0, i6148, 'roundedSprite')
  request.r(i6149[139], i6149[140], 0, i6148, 'circleSprite')
  request.r(i6149[141], i6149[142], 0, i6148, 'moneyIcon')
  request.r(i6149[143], i6149[144], 0, i6148, 'speedIcon')
  request.r(i6149[145], i6149[146], 0, i6148, 'stealSound')
  request.r(i6149[147], i6149[148], 0, i6148, 'deliverSound')
  request.r(i6149[149], i6149[150], 0, i6148, 'hatchSound')
  request.r(i6149[151], i6149[152], 0, i6148, 'caughtSound')
  request.r(i6149[153], i6149[154], 0, i6148, 'eggBreakEffect')
  request.r(i6149[155], i6149[156], 0, i6148, 'sourceHud')
  i6148.capturesForEndCard = i6149[157]
  i6148.moveSpeed = i6149[158]
  i6148.incubationSeconds = i6149[159]
  i6148.jumpHeight = i6149[160]
  i6148.gravity = i6149[161]
  i6148.baseMoveSpeed = i6149[162]
  i6148.speedPowerMultiplier = i6149[163]
  i6148.trainingPowerPerTick = i6149[164]
  i6148.startingMoney = i6149[165]
  i6148.slowMode = !!i6149[166]
  i6148.hitWindup = i6149[167]
  i6148.knockdownDuration = i6149[168]
  i6148.getUpDuration = i6149[169]
  request.r(i6149[170], i6149[171], 0, i6148, 'guide')
  i6148.hudUI = request.d('StealEggGame+HudUI', i6149[172], i6148.hudUI)
  i6148.petsUI = request.d('StealEggGame+PetsPopupUI', i6149[173], i6148.petsUI)
  i6148.incubateUI = request.d('StealEggGame+IncubatePopupUI', i6149[174], i6148.incubateUI)
  i6148.inventoryUI = request.d('StealEggGame+InventoryUI', i6149[175], i6148.inventoryUI)
  i6148.rewardUI = request.d('StealEggGame+RewardUI', i6149[176], i6148.rewardUI)
  i6148.dialogUI = request.d('StealEggGame+DialogUI', i6149[177], i6148.dialogUI)
  request.r(i6149[178], i6149[179], 0, i6148, 'warningPanel')
  i6148.treadmillUI = request.d('StealEggGame+TreadmillPanelUI', i6149[180], i6148.treadmillUI)
  i6148.indexUI = request.d('StealEggGame+IndexUI', i6149[181], i6148.indexUI)
  i6148.settingsUI = request.d('StealEggGame+LockedPanelUI', i6149[182], i6148.settingsUI)
  i6148.coopUI = request.d('StealEggGame+LockedPanelUI', i6149[183], i6148.coopUI)
  i6148.fuseUI = request.d('StealEggGame+LockedPanelUI', i6149[184], i6148.fuseUI)
  i6148.frogUI = request.d('StealEggGame+LockedPanelUI', i6149[185], i6148.frogUI)
  i6148.shopUI = request.d('StealEggGame+LockedPanelUI', i6149[186], i6148.shopUI)
  i6148.trailUI = request.d('StealEggGame+LockedPanelUI', i6149[187], i6148.trailUI)
  var i6177 = i6149[188]
  var i6176 = []
  for(var i = 0; i < i6177.length; i += 2) {
  request.r(i6177[i + 0], i6177[i + 1], 2, i6176, '')
  }
  i6148.bossModels = i6176
  request.r(i6149[189], i6149[190], 0, i6148, 'leftEggGrip')
  request.r(i6149[191], i6149[192], 0, i6148, 'rightEggGrip')
  request.r(i6149[193], i6149[194], 0, i6148, 'jumpButton')
  request.r(i6149[195], i6149[196], 0, i6148, 'safeUI')
  request.r(i6149[197], i6149[198], 0, i6148, 'hintHand')
  request.r(i6149[199], i6149[200], 0, i6148, 'cameraHint')
  request.r(i6149[201], i6149[202], 0, i6148, 'jumpHint')
  request.r(i6149[203], i6149[204], 0, i6148, 'tutorialText')
  request.r(i6149[205], i6149[206], 0, i6148, 'joystick')
  return i6148
}

Deserializers["StealEggGame+PetInfo"] = function (request, data, root) {
  var i6180 = root || request.c( 'StealEggGame+PetInfo' )
  var i6181 = data
  i6180.name = i6181[0]
  i6180.rarity = i6181[1]
  i6180.zone = i6181[2]
  i6180.income = i6181[3]
  request.r(i6181[4], i6181[5], 0, i6180, 'thumbnail')
  request.r(i6181[6], i6181[7], 0, i6180, 'prefab')
  return i6180
}

Deserializers["StealEggGame+TrailInfo"] = function (request, data, root) {
  var i6184 = root || request.c( 'StealEggGame+TrailInfo' )
  var i6185 = data
  i6184.name = i6185[0]
  i6184.rarity = i6185[1]
  i6184.multiplier = i6185[2]
  i6184.price = i6185[3]
  request.r(i6185[4], i6185[5], 0, i6184, 'thumbnail')
  request.r(i6185[6], i6185[7], 0, i6184, 'frame')
  request.r(i6185[8], i6185[9], 0, i6184, 'prefab')
  return i6184
}

Deserializers["StealEggGame+BoostInfo"] = function (request, data, root) {
  var i6188 = root || request.c( 'StealEggGame+BoostInfo' )
  var i6189 = data
  i6188.name = i6189[0]
  i6188.type = i6189[1]
  i6188.value = i6189[2]
  i6188.duration = i6189[3]
  i6188.weight = i6189[4]
  request.r(i6189[5], i6189[6], 0, i6188, 'icon')
  return i6188
}

Deserializers["StealEggGame+House"] = function (request, data, root) {
  var i6194 = root || request.c( 'StealEggGame+House' )
  var i6195 = data
  request.r(i6195[0], i6195[1], 0, i6194, 'root')
  request.r(i6195[2], i6195[3], 0, i6194, 'coopPad')
  request.r(i6195[4], i6195[5], 0, i6194, 'treadmillPad')
  request.r(i6195[6], i6195[7], 0, i6194, 'petContainer')
  var i6197 = i6195[8]
  var i6196 = []
  for(var i = 0; i < i6197.length; i += 2) {
  request.r(i6197[i + 0], i6197[i + 1], 2, i6196, '')
  }
  i6194.coopModels = i6196
  var i6199 = i6195[9]
  var i6198 = []
  for(var i = 0; i < i6199.length; i += 2) {
  request.r(i6199[i + 0], i6199[i + 1], 2, i6198, '')
  }
  i6194.treadmills = i6198
  return i6194
}

Deserializers["StealEggGame+Zone"] = function (request, data, root) {
  var i6204 = root || request.c( 'StealEggGame+Zone' )
  var i6205 = data
  i6204.name = i6205[0]
  request.r(i6205[1], i6205[2], 0, i6204, 'root')
  request.r(i6205[3], i6205[4], 0, i6204, 'guardian')
  request.r(i6205[5], i6205[6], 0, i6204, 'bossVisual')
  var i6207 = i6205[7]
  var i6206 = []
  for(var i = 0; i < i6207.length; i += 2) {
  request.r(i6207[i + 0], i6207[i + 1], 2, i6206, '')
  }
  i6204.nests = i6206
  var i6209 = i6205[8]
  var i6208 = []
  for(var i = 0; i < i6209.length; i += 2) {
  request.r(i6209[i + 0], i6209[i + 1], 2, i6208, '')
  }
  i6204.eggPrefabs = i6208
  var i6211 = i6205[9]
  var i6210 = []
  for(var i = 0; i < i6211.length; i += 2) {
  request.r(i6211[i + 0], i6211[i + 1], 2, i6210, '')
  }
  i6204.petPrefabs = i6210
  var i6213 = i6205[10]
  var i6212 = []
  for(var i = 0; i < i6213.length; i += 1) {
    i6212.push( request.d('PlayableEggRules', i6213[i + 0]) );
  }
  i6204.eggRules = i6212
  request.r(i6205[11], i6205[12], 0, i6204, 'bounds')
  request.r(i6205[13], i6205[14], 0, i6204, 'thumbnail')
  i6204.attackDistance = i6205[15]
  i6204.guardianSpeed = i6205[16]
  request.r(i6205[17], i6205[18], 0, i6204, 'sleepSound')
  request.r(i6205[19], i6205[20], 0, i6204, 'runSound')
  request.r(i6205[21], i6205[22], 0, i6204, 'catchSound')
  return i6204
}

Deserializers["PlayableEggRules"] = function (request, data, root) {
  var i6216 = root || request.c( 'PlayableEggRules' )
  var i6217 = data
  i6216.name = i6217[0]
  request.r(i6217[1], i6217[2], 0, i6216, 'thumbnail')
  i6216.petIds = i6217[3]
  i6216.spawnWeight = i6217[4]
  i6216.incubationTime = i6217[5]
  var i6219 = i6217[6]
  var i6218 = []
  for(var i = 0; i < i6219.length; i += 2) {
    i6218.push( new pc.Vec2( i6219[i + 0], i6219[i + 1] ) );
  }
  i6216.sizeRanges = i6218
  i6216.sizeWeights = i6217[7]
  var i6221 = i6217[8]
  var i6220 = []
  for(var i = 0; i < i6221.length; i += 2) {
  request.r(i6221[i + 0], i6221[i + 1], 2, i6220, '')
  }
  i6216.pets = i6220
  i6216.petWeights = i6217[9]
  i6216.petIncome = i6217[10]
  return i6216
}

Deserializers["StealEggGame+HudUI"] = function (request, data, root) {
  var i6224 = root || request.c( 'StealEggGame+HudUI' )
  var i6225 = data
  request.r(i6225[0], i6225[1], 0, i6224, 'functions')
  var i6227 = i6225[2]
  var i6226 = []
  for(var i = 0; i < i6227.length; i += 2) {
  request.r(i6227[i + 0], i6227[i + 1], 2, i6226, '')
  }
  i6224.actionButtons = i6226
  request.r(i6225[3], i6225[4], 0, i6224, 'incubateTapHint')
  request.r(i6225[5], i6225[6], 0, i6224, 'hatchTapHint')
  request.r(i6225[7], i6225[8], 0, i6224, 'equipTapHint')
  request.r(i6225[9], i6225[10], 0, i6224, 'trainTapHint')
  request.r(i6225[11], i6225[12], 0, i6224, 'attack')
  request.r(i6225[13], i6225[14], 0, i6224, 'settings')
  request.r(i6225[15], i6225[16], 0, i6224, 'trailShop')
  request.r(i6225[17], i6225[18], 0, i6224, 'index')
  request.r(i6225[19], i6225[20], 0, i6224, 'speedMode')
  request.r(i6225[21], i6225[22], 0, i6224, 'speedOn')
  request.r(i6225[23], i6225[24], 0, i6224, 'speedOff')
  request.r(i6225[25], i6225[26], 0, i6224, 'money')
  request.r(i6225[27], i6225[28], 0, i6224, 'speed')
  request.r(i6225[29], i6225[30], 0, i6224, 'time')
  request.r(i6225[31], i6225[32], 0, i6224, 'moneyIcon')
  request.r(i6225[33], i6225[34], 0, i6224, 'speedIcon')
  request.r(i6225[35], i6225[36], 0, i6224, 'timeIcon')
  request.r(i6225[37], i6225[38], 0, i6224, 'indexHighlight')
  request.r(i6225[39], i6225[40], 0, i6224, 'incubateHighlight')
  request.r(i6225[41], i6225[42], 0, i6224, 'right')
  request.r(i6225[43], i6225[44], 0, i6224, 'equipMonster')
  request.r(i6225[45], i6225[46], 0, i6224, 'incubateEgg')
  request.r(i6225[47], i6225[48], 0, i6224, 'boostContainer')
  request.r(i6225[49], i6225[50], 0, i6224, 'boostTemplate')
  request.r(i6225[51], i6225[52], 0, i6224, 'zoneBanner')
  request.r(i6225[53], i6225[54], 0, i6224, 'zoneFrame')
  request.r(i6225[55], i6225[56], 0, i6224, 'zoneName')
  request.r(i6225[57], i6225[58], 0, i6224, 'incomeTemplate')
  return i6224
}

Deserializers["StealEggGame+PetsPopupUI"] = function (request, data, root) {
  var i6228 = root || request.c( 'StealEggGame+PetsPopupUI' )
  var i6229 = data
  request.r(i6229[0], i6229[1], 0, i6228, 'root')
  request.r(i6229[2], i6229[3], 0, i6228, 'content')
  request.r(i6229[4], i6229[5], 0, i6228, 'template')
  request.r(i6229[6], i6229[7], 0, i6228, 'close')
  request.r(i6229[8], i6229[9], 0, i6228, 'equipBest')
  request.r(i6229[10], i6229[11], 0, i6228, 'upgradeSlot')
  request.r(i6229[12], i6229[13], 0, i6228, 'slots')
  request.r(i6229[14], i6229[15], 0, i6228, 'upgradePrice')
  request.r(i6229[16], i6229[17], 0, i6228, 'upgradeUnavailable')
  return i6228
}

Deserializers["StealEggGame+IncubatePopupUI"] = function (request, data, root) {
  var i6230 = root || request.c( 'StealEggGame+IncubatePopupUI' )
  var i6231 = data
  request.r(i6231[0], i6231[1], 0, i6230, 'root')
  request.r(i6231[2], i6231[3], 0, i6230, 'content')
  request.r(i6231[4], i6231[5], 0, i6230, 'template')
  request.r(i6231[6], i6231[7], 0, i6230, 'close')
  return i6230
}

Deserializers["StealEggGame+InventoryUI"] = function (request, data, root) {
  var i6232 = root || request.c( 'StealEggGame+InventoryUI' )
  var i6233 = data
  var i6235 = i6233[0]
  var i6234 = []
  for(var i = 0; i < i6235.length; i += 2) {
  request.r(i6235[i + 0], i6235[i + 1], 2, i6234, '')
  }
  i6232.quickSlots = i6234
  request.r(i6233[1], i6233[2], 0, i6232, 'bag')
  request.r(i6233[3], i6233[4], 0, i6232, 'bagClose')
  request.r(i6233[5], i6233[6], 0, i6232, 'bagPopup')
  request.r(i6233[7], i6233[8], 0, i6232, 'bagContent')
  request.r(i6233[9], i6233[10], 0, i6232, 'bagTemplate')
  request.r(i6233[11], i6233[12], 0, i6232, 'petInfo')
  request.r(i6233[13], i6233[14], 0, i6232, 'petThumbnail')
  request.r(i6233[15], i6233[16], 0, i6232, 'petName')
  request.r(i6233[17], i6233[18], 0, i6232, 'petIncome')
  request.r(i6233[19], i6233[20], 0, i6232, 'petRarity')
  request.r(i6233[21], i6233[22], 0, i6232, 'petEquip')
  request.r(i6233[23], i6233[24], 0, i6232, 'petDrop')
  request.r(i6233[25], i6233[26], 0, i6232, 'eggInfo')
  request.r(i6233[27], i6233[28], 0, i6232, 'eggThumbnail')
  request.r(i6233[29], i6233[30], 0, i6232, 'eggName')
  request.r(i6233[31], i6233[32], 0, i6232, 'eggWeight')
  request.r(i6233[33], i6233[34], 0, i6232, 'eggIncubate')
  request.r(i6233[35], i6233[36], 0, i6232, 'eggDrop')
  return i6232
}

Deserializers["StealEggGame+RewardUI"] = function (request, data, root) {
  var i6238 = root || request.c( 'StealEggGame+RewardUI' )
  var i6239 = data
  request.r(i6239[0], i6239[1], 0, i6238, 'root')
  request.r(i6239[2], i6239[3], 0, i6238, 'title')
  request.r(i6239[4], i6239[5], 0, i6238, 'content')
  request.r(i6239[6], i6239[7], 0, i6238, 'template')
  request.r(i6239[8], i6239[9], 0, i6238, 'close')
  request.r(i6239[10], i6239[11], 0, i6238, 'tapToClose')
  return i6238
}

Deserializers["StealEggGame+DialogUI"] = function (request, data, root) {
  var i6240 = root || request.c( 'StealEggGame+DialogUI' )
  var i6241 = data
  request.r(i6241[0], i6241[1], 0, i6240, 'root')
  request.r(i6241[2], i6241[3], 0, i6240, 'message')
  return i6240
}

Deserializers["StealEggGame+TreadmillPanelUI"] = function (request, data, root) {
  var i6242 = root || request.c( 'StealEggGame+TreadmillPanelUI' )
  var i6243 = data
  request.r(i6243[0], i6243[1], 0, i6242, 'root')
  request.r(i6243[2], i6243[3], 0, i6242, 'close')
  request.r(i6243[4], i6243[5], 0, i6242, 'upgrade')
  request.r(i6243[6], i6243[7], 0, i6242, 'level')
  request.r(i6243[8], i6243[9], 0, i6242, 'train')
  request.r(i6243[10], i6243[11], 0, i6242, 'price')
  request.r(i6243[12], i6243[13], 0, i6242, 'max')
  return i6242
}

Deserializers["StealEggGame+IndexUI"] = function (request, data, root) {
  var i6244 = root || request.c( 'StealEggGame+IndexUI' )
  var i6245 = data
  request.r(i6245[0], i6245[1], 0, i6244, 'root')
  request.r(i6245[2], i6245[3], 0, i6244, 'close')
  request.r(i6245[4], i6245[5], 0, i6244, 'claim')
  request.r(i6245[6], i6245[7], 0, i6244, 'zones')
  request.r(i6245[8], i6245[9], 0, i6244, 'zoneTemplate')
  request.r(i6245[10], i6245[11], 0, i6244, 'lockedZone')
  request.r(i6245[12], i6245[13], 0, i6244, 'progressFill')
  request.r(i6245[14], i6245[15], 0, i6244, 'progress')
  request.r(i6245[16], i6245[17], 0, i6244, 'information')
  request.r(i6245[18], i6245[19], 0, i6244, 'rewardFrame')
  request.r(i6245[20], i6245[21], 0, i6244, 'claimed')
  request.r(i6245[22], i6245[23], 0, i6244, 'infoImage')
  request.r(i6245[24], i6245[25], 0, i6244, 'infoName')
  request.r(i6245[26], i6245[27], 0, i6244, 'infoIncome')
  request.r(i6245[28], i6245[29], 0, i6244, 'infoRarity')
  request.r(i6245[30], i6245[31], 0, i6244, 'rewardContent')
  request.r(i6245[32], i6245[33], 0, i6244, 'rewardTemplate')
  return i6244
}

Deserializers["StealEggGame+LockedPanelUI"] = function (request, data, root) {
  var i6246 = root || request.c( 'StealEggGame+LockedPanelUI' )
  var i6247 = data
  request.r(i6247[0], i6247[1], 0, i6246, 'root')
  request.r(i6247[2], i6247[3], 0, i6246, 'close')
  return i6246
}

Deserializers["PlayableRagdoll"] = function (request, data, root) {
  var i6248 = root || request.c( 'PlayableRagdoll' )
  var i6249 = data
  request.r(i6249[0], i6249[1], 0, i6248, 'player')
  request.r(i6249[2], i6249[3], 0, i6248, 'animator')
  request.r(i6249[4], i6249[5], 0, i6248, 'hips')
  var i6251 = i6249[6]
  var i6250 = []
  for(var i = 0; i < i6251.length; i += 2) {
  request.r(i6251[i + 0], i6251[i + 1], 2, i6250, '')
  }
  i6248.bodies = i6250
  var i6253 = i6249[7]
  var i6252 = []
  for(var i = 0; i < i6253.length; i += 2) {
  request.r(i6253[i + 0], i6253[i + 1], 2, i6252, '')
  }
  i6248.bodyColliders = i6252
  return i6248
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.LineRenderer"] = function (request, data, root) {
  var i6258 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.LineRenderer' )
  var i6259 = data
  i6258.textureMode = i6259[0]
  i6258.alignment = i6259[1]
  i6258.widthCurve = new pc.AnimationCurve( { keys_flow: i6259[2] } )
  i6258.colorGradient = i6259[3] ? new pc.ColorGradient(i6259[3][0], i6259[3][1], i6259[3][2]) : null
  var i6261 = i6259[4]
  var i6260 = []
  for(var i = 0; i < i6261.length; i += 3) {
    i6260.push( new pc.Vec3( i6261[i + 0], i6261[i + 1], i6261[i + 2] ) );
  }
  i6258.positions = i6260
  i6258.positionCount = i6259[5]
  i6258.widthMultiplier = i6259[6]
  i6258.startWidth = i6259[7]
  i6258.endWidth = i6259[8]
  i6258.numCornerVertices = i6259[9]
  i6258.numCapVertices = i6259[10]
  i6258.useWorldSpace = !!i6259[11]
  i6258.loop = !!i6259[12]
  i6258.startColor = new pc.Color(i6259[13], i6259[14], i6259[15], i6259[16])
  i6258.endColor = new pc.Color(i6259[17], i6259[18], i6259[19], i6259[20])
  i6258.generateLightingData = !!i6259[21]
  i6258.enabled = !!i6259[22]
  request.r(i6259[23], i6259[24], 0, i6258, 'sharedMaterial')
  var i6263 = i6259[25]
  var i6262 = []
  for(var i = 0; i < i6263.length; i += 2) {
  request.r(i6263[i + 0], i6263[i + 1], 2, i6262, '')
  }
  i6258.sharedMaterials = i6262
  i6258.receiveShadows = !!i6259[26]
  i6258.shadowCastingMode = i6259[27]
  i6258.sortingLayerID = i6259[28]
  i6258.sortingOrder = i6259[29]
  i6258.lightmapIndex = i6259[30]
  i6258.lightmapSceneIndex = i6259[31]
  i6258.lightmapScaleOffset = new pc.Vec4( i6259[32], i6259[33], i6259[34], i6259[35] )
  i6258.lightProbeUsage = i6259[36]
  i6258.reflectionProbeUsage = i6259[37]
  return i6258
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterController"] = function (request, data, root) {
  var i6264 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterController' )
  var i6265 = data
  i6264.enabled = !!i6265[0]
  i6264.center = new pc.Vec3( i6265[1], i6265[2], i6265[3] )
  i6264.radius = i6265[4]
  i6264.height = i6265[5]
  i6264.minMoveDistance = i6265[6]
  i6264.skinWidth = i6265[7]
  i6264.enableOverlapRecovery = !!i6265[8]
  return i6264
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterJoint"] = function (request, data, root) {
  var i6266 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterJoint' )
  var i6267 = data
  i6266.swingAxis = new pc.Vec3( i6267[0], i6267[1], i6267[2] )
  i6266.twistLimitSpring = request.d('UnityEngine.SoftJointLimitSpring', i6267[3], i6266.twistLimitSpring)
  i6266.swingLimitSpring = request.d('UnityEngine.SoftJointLimitSpring', i6267[4], i6266.swingLimitSpring)
  i6266.lowTwistLimit = request.d('UnityEngine.SoftJointLimit', i6267[5], i6266.lowTwistLimit)
  i6266.highTwistLimit = request.d('UnityEngine.SoftJointLimit', i6267[6], i6266.highTwistLimit)
  i6266.swing1Limit = request.d('UnityEngine.SoftJointLimit', i6267[7], i6266.swing1Limit)
  i6266.swing2Limit = request.d('UnityEngine.SoftJointLimit', i6267[8], i6266.swing2Limit)
  request.r(i6267[9], i6267[10], 0, i6266, 'connectedBody')
  i6266.axis = new pc.Vec3( i6267[11], i6267[12], i6267[13] )
  i6266.anchor = new pc.Vec3( i6267[14], i6267[15], i6267[16] )
  i6266.connectedAnchor = new pc.Vec3( i6267[17], i6267[18], i6267[19] )
  i6266.autoConfigureConnectedAnchor = !!i6267[20]
  i6266.massScale = i6267[21]
  i6266.connectedMassScale = i6267[22]
  i6266.enableCollision = !!i6267[23]
  i6266.breakForce = i6267[24]
  i6266.breakTorque = i6267[25]
  return i6266
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i6268 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i6269 = data
  request.r(i6269[0], i6269[1], 0, i6268, 'm_FirstSelected')
  i6268.m_sendNavigationEvents = !!i6269[2]
  i6268.m_DragThreshold = i6269[3]
  return i6268
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i6270 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i6271 = data
  i6270.m_HorizontalAxis = i6271[0]
  i6270.m_VerticalAxis = i6271[1]
  i6270.m_SubmitButton = i6271[2]
  i6270.m_CancelButton = i6271[3]
  i6270.m_InputActionsPerSecond = i6271[4]
  i6270.m_RepeatDelay = i6271[5]
  i6270.m_ForceModuleActive = !!i6271[6]
  i6270.m_SendPointerHoverToParent = !!i6271[7]
  return i6270
}

Deserializers["PlayableCameraDrag"] = function (request, data, root) {
  var i6272 = root || request.c( 'PlayableCameraDrag' )
  var i6273 = data
  request.r(i6273[0], i6273[1], 0, i6272, 'cameraController')
  return i6272
}

Deserializers["PlayableJoystick"] = function (request, data, root) {
  var i6274 = root || request.c( 'PlayableJoystick' )
  var i6275 = data
  request.r(i6275[0], i6275[1], 0, i6274, 'knob')
  return i6274
}

Deserializers["UnityEngine.UI.Outline"] = function (request, data, root) {
  var i6276 = root || request.c( 'UnityEngine.UI.Outline' )
  var i6277 = data
  i6276.m_EffectColor = new pc.Color(i6277[0], i6277[1], i6277[2], i6277[3])
  i6276.m_EffectDistance = new pc.Vec2( i6277[4], i6277[5] )
  i6276.m_UseGraphicAlpha = !!i6277[6]
  return i6276
}

Deserializers["TapHintView"] = function (request, data, root) {
  var i6278 = root || request.c( 'TapHintView' )
  var i6279 = data
  request.r(i6279[0], i6279[1], 0, i6278, 'hand')
  request.r(i6279[2], i6279[3], 0, i6278, 'shine')
  request.r(i6279[4], i6279[5], 0, i6278, 'shineGraphic')
  return i6278
}

Deserializers["LunaController"] = function (request, data, root) {
  var i6280 = root || request.c( 'LunaController' )
  var i6281 = data
  i6280.LimitTimePlay = !!i6281[0]
  i6280.TimePlay = i6281[1]
  request.r(i6281[2], i6281[3], 0, i6280, 'BGM')
  i6280.Level1Boss = i6281[4]
  i6280.Level2Boss = i6281[5]
  i6280.Level3Boss = i6281[6]
  i6280.LimitCountClick = !!i6281[7]
  i6280.MaxCountClick = i6281[8]
  i6280.LimitCountSteal = !!i6281[9]
  i6280.MaxCountSteal = i6281[10]
  i6280.LimitCountIncubate = !!i6281[11]
  i6280.MaxCountIncubate = i6281[12]
  i6280.LimitCountHatch = !!i6281[13]
  i6280.MaxCountHatch = i6281[14]
  request.r(i6281[15], i6281[16], 0, i6280, 'musicSource')
  var i6283 = i6281[17]
  var i6282 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.Button')))
  for(var i = 0; i < i6283.length; i += 2) {
  request.r(i6283[i + 0], i6283[i + 1], 1, i6282, '')
  }
  i6280.CTA = i6282
  request.r(i6281[18], i6281[19], 0, i6280, 'endCard')
  return i6280
}

Deserializers["IconAmountView"] = function (request, data, root) {
  var i6286 = root || request.c( 'IconAmountView' )
  var i6287 = data
  request.r(i6287[0], i6287[1], 0, i6286, 'icon')
  request.r(i6287[2], i6287[3], 0, i6286, 'amount')
  return i6286
}

Deserializers["PlayableHoldButton"] = function (request, data, root) {
  var i6288 = root || request.c( 'PlayableHoldButton' )
  var i6289 = data
  i6288.duration = i6289[0]
  request.r(i6289[1], i6289[2], 0, i6288, 'fill')
  i6288.onHold = request.d('System.Action', i6289[3], i6288.onHold)
  return i6288
}

Deserializers["System.Action"] = function (request, data, root) {
  var i6290 = root || request.c( 'System.Action' )
  var i6291 = data
  return i6290
}

Deserializers["PetRowView"] = function (request, data, root) {
  var i6292 = root || request.c( 'PetRowView' )
  var i6293 = data
  request.r(i6293[0], i6293[1], 0, i6292, 'content')
  request.r(i6293[2], i6293[3], 0, i6292, 'thumbnail')
  request.r(i6293[4], i6293[5], 0, i6292, 'unequip')
  return i6292
}

Deserializers["IncubateRowView"] = function (request, data, root) {
  var i6294 = root || request.c( 'IncubateRowView' )
  var i6295 = data
  request.r(i6295[0], i6295[1], 0, i6294, 'thumbnail')
  request.r(i6295[2], i6295[3], 0, i6294, 'progressFill')
  request.r(i6295[4], i6295[5], 0, i6294, 'content')
  request.r(i6295[6], i6295[7], 0, i6294, 'open')
  request.r(i6295[8], i6295[9], 0, i6294, 'opening')
  return i6294
}

Deserializers["BagCellView"] = function (request, data, root) {
  var i6296 = root || request.c( 'BagCellView' )
  var i6297 = data
  request.r(i6297[0], i6297[1], 0, i6296, 'button')
  request.r(i6297[2], i6297[3], 0, i6296, 'thumbnail')
  request.r(i6297[4], i6297[5], 0, i6296, 'highlight')
  request.r(i6297[6], i6297[7], 0, i6296, 'exposeMark')
  request.r(i6297[8], i6297[9], 0, i6296, 'amount')
  return i6296
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i6298 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i6299 = data
  i6298.m_Spacing = i6299[0]
  i6298.m_ChildForceExpandWidth = !!i6299[1]
  i6298.m_ChildForceExpandHeight = !!i6299[2]
  i6298.m_ChildControlWidth = !!i6299[3]
  i6298.m_ChildControlHeight = !!i6299[4]
  i6298.m_ChildScaleWidth = !!i6299[5]
  i6298.m_ChildScaleHeight = !!i6299[6]
  i6298.m_ReverseArrangement = !!i6299[7]
  i6298.m_Padding = UnityEngine.RectOffset.FromPaddings(i6299[8], i6299[9], i6299[10], i6299[11])
  i6298.m_ChildAlignment = i6299[12]
  return i6298
}

Deserializers["QuickSlotView"] = function (request, data, root) {
  var i6300 = root || request.c( 'QuickSlotView' )
  var i6301 = data
  request.r(i6301[0], i6301[1], 0, i6300, 'button')
  request.r(i6301[2], i6301[3], 0, i6300, 'thumbnail')
  request.r(i6301[4], i6301[5], 0, i6300, 'highlight')
  request.r(i6301[6], i6301[7], 0, i6300, 'content')
  return i6300
}

Deserializers["IndexZoneView"] = function (request, data, root) {
  var i6302 = root || request.c( 'IndexZoneView' )
  var i6303 = data
  request.r(i6303[0], i6303[1], 0, i6302, 'zoneName')
  request.r(i6303[2], i6303[3], 0, i6302, 'progress')
  request.r(i6303[4], i6303[5], 0, i6302, 'thumbnail')
  request.r(i6303[6], i6303[7], 0, i6302, 'progressFill')
  request.r(i6303[8], i6303[9], 0, i6302, 'petContent')
  request.r(i6303[10], i6303[11], 0, i6302, 'petTemplate')
  return i6302
}

Deserializers["IndexPetCellView"] = function (request, data, root) {
  var i6304 = root || request.c( 'IndexPetCellView' )
  var i6305 = data
  request.r(i6305[0], i6305[1], 0, i6304, 'button')
  request.r(i6305[2], i6305[3], 0, i6304, 'frame')
  request.r(i6305[4], i6305[5], 0, i6304, 'thumbnail')
  request.r(i6305[6], i6305[7], 0, i6304, 'petName')
  request.r(i6305[8], i6305[9], 0, i6304, 'selected')
  request.r(i6305[10], i6305[11], 0, i6304, 'mark')
  return i6304
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i6306 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i6307 = data
  i6306.aspect = i6307[0]
  i6306.orthographic = !!i6307[1]
  i6306.orthographicSize = i6307[2]
  i6306.backgroundColor = new pc.Color(i6307[3], i6307[4], i6307[5], i6307[6])
  i6306.nearClipPlane = i6307[7]
  i6306.farClipPlane = i6307[8]
  i6306.fieldOfView = i6307[9]
  i6306.depth = i6307[10]
  i6306.clearFlags = i6307[11]
  i6306.cullingMask = i6307[12]
  i6306.rect = i6307[13]
  request.r(i6307[14], i6307[15], 0, i6306, 'targetTexture')
  i6306.usePhysicalProperties = !!i6307[16]
  i6306.focalLength = i6307[17]
  i6306.sensorSize = new pc.Vec2( i6307[18], i6307[19] )
  i6306.lensShift = new pc.Vec2( i6307[20], i6307[21] )
  i6306.gateFit = i6307[22]
  i6306.commandBufferCount = i6307[23]
  i6306.cameraType = i6307[24]
  i6306.enabled = !!i6307[25]
  return i6306
}

Deserializers["CameraController"] = function (request, data, root) {
  var i6308 = root || request.c( 'CameraController' )
  var i6309 = data
  request.r(i6309[0], i6309[1], 0, i6308, 'target')
  request.r(i6309[2], i6309[3], 0, i6308, 'controlledCamera')
  request.r(i6309[4], i6309[5], 0, i6308, 'cameraManager')
  request.r(i6309[6], i6309[7], 0, i6308, 'game')
  i6308.distance = i6309[8]
  i6308.initialVerticalAngle = i6309[9]
  i6308.initialHorizontalAngle = i6309[10]
  return i6308
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i6310 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i6311 = data
  i6310.ambientIntensity = i6311[0]
  i6310.reflectionIntensity = i6311[1]
  i6310.ambientMode = i6311[2]
  i6310.ambientLight = new pc.Color(i6311[3], i6311[4], i6311[5], i6311[6])
  i6310.ambientSkyColor = new pc.Color(i6311[7], i6311[8], i6311[9], i6311[10])
  i6310.ambientGroundColor = new pc.Color(i6311[11], i6311[12], i6311[13], i6311[14])
  i6310.ambientEquatorColor = new pc.Color(i6311[15], i6311[16], i6311[17], i6311[18])
  i6310.fogColor = new pc.Color(i6311[19], i6311[20], i6311[21], i6311[22])
  i6310.fogEndDistance = i6311[23]
  i6310.fogStartDistance = i6311[24]
  i6310.fogDensity = i6311[25]
  i6310.fog = !!i6311[26]
  request.r(i6311[27], i6311[28], 0, i6310, 'skybox')
  i6310.fogMode = i6311[29]
  var i6313 = i6311[30]
  var i6312 = []
  for(var i = 0; i < i6313.length; i += 1) {
    i6312.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i6313[i + 0]) );
  }
  i6310.lightmaps = i6312
  i6310.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i6311[31], i6310.lightProbes)
  i6310.lightmapsMode = i6311[32]
  i6310.mixedBakeMode = i6311[33]
  i6310.environmentLightingMode = i6311[34]
  i6310.ambientProbe = new pc.SphericalHarmonicsL2(i6311[35])
  request.r(i6311[36], i6311[37], 0, i6310, 'customReflection')
  request.r(i6311[38], i6311[39], 0, i6310, 'defaultReflection')
  i6310.defaultReflectionMode = i6311[40]
  i6310.defaultReflectionResolution = i6311[41]
  i6310.sunLightObjectId = i6311[42]
  i6310.pixelLightCount = i6311[43]
  i6310.defaultReflectionHDR = !!i6311[44]
  i6310.hasLightDataAsset = !!i6311[45]
  i6310.hasManualGenerate = !!i6311[46]
  return i6310
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i6316 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i6317 = data
  request.r(i6317[0], i6317[1], 0, i6316, 'lightmapColor')
  request.r(i6317[2], i6317[3], 0, i6316, 'lightmapDirection')
  request.r(i6317[4], i6317[5], 0, i6316, 'shadowMask')
  return i6316
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i6318 = root || new UnityEngine.LightProbes()
  var i6319 = data
  return i6318
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i6324 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i6325 = data
  var i6327 = i6325[0]
  var i6326 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i6327.length; i += 1) {
    i6326.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i6327[i + 0]));
  }
  i6324.ShaderCompilationErrors = i6326
  i6324.name = i6325[1]
  i6324.guid = i6325[2]
  var i6329 = i6325[3]
  var i6328 = []
  for(var i = 0; i < i6329.length; i += 1) {
    i6328.push( i6329[i + 0] );
  }
  i6324.shaderDefinedKeywords = i6328
  var i6331 = i6325[4]
  var i6330 = []
  for(var i = 0; i < i6331.length; i += 1) {
    i6330.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i6331[i + 0]) );
  }
  i6324.passes = i6330
  var i6333 = i6325[5]
  var i6332 = []
  for(var i = 0; i < i6333.length; i += 1) {
    i6332.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i6333[i + 0]) );
  }
  i6324.usePasses = i6332
  var i6335 = i6325[6]
  var i6334 = []
  for(var i = 0; i < i6335.length; i += 1) {
    i6334.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i6335[i + 0]) );
  }
  i6324.defaultParameterValues = i6334
  request.r(i6325[7], i6325[8], 0, i6324, 'unityFallbackShader')
  i6324.readDepth = !!i6325[9]
  i6324.hasDepthOnlyPass = !!i6325[10]
  i6324.isCreatedByShaderGraph = !!i6325[11]
  i6324.disableBatching = !!i6325[12]
  i6324.compiled = !!i6325[13]
  return i6324
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i6338 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i6339 = data
  i6338.shaderName = i6339[0]
  i6338.errorMessage = i6339[1]
  return i6338
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i6344 = root || new pc.UnityShaderPass()
  var i6345 = data
  i6344.id = i6345[0]
  i6344.subShaderIndex = i6345[1]
  i6344.name = i6345[2]
  i6344.passType = i6345[3]
  i6344.grabPassTextureName = i6345[4]
  i6344.usePass = !!i6345[5]
  i6344.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[6], i6344.zTest)
  i6344.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[7], i6344.zWrite)
  i6344.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[8], i6344.culling)
  i6344.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i6345[9], i6344.blending)
  i6344.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i6345[10], i6344.alphaBlending)
  i6344.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[11], i6344.colorWriteMask)
  i6344.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[12], i6344.offsetUnits)
  i6344.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[13], i6344.offsetFactor)
  i6344.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[14], i6344.stencilRef)
  i6344.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[15], i6344.stencilReadMask)
  i6344.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6345[16], i6344.stencilWriteMask)
  i6344.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i6345[17], i6344.stencilOp)
  i6344.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i6345[18], i6344.stencilOpFront)
  i6344.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i6345[19], i6344.stencilOpBack)
  var i6347 = i6345[20]
  var i6346 = []
  for(var i = 0; i < i6347.length; i += 1) {
    i6346.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i6347[i + 0]) );
  }
  i6344.tags = i6346
  var i6349 = i6345[21]
  var i6348 = []
  for(var i = 0; i < i6349.length; i += 1) {
    i6348.push( i6349[i + 0] );
  }
  i6344.passDefinedKeywords = i6348
  var i6351 = i6345[22]
  var i6350 = []
  for(var i = 0; i < i6351.length; i += 1) {
    i6350.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i6351[i + 0]) );
  }
  i6344.passDefinedKeywordGroups = i6350
  var i6353 = i6345[23]
  var i6352 = []
  for(var i = 0; i < i6353.length; i += 1) {
    i6352.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i6353[i + 0]) );
  }
  i6344.variants = i6352
  var i6355 = i6345[24]
  var i6354 = []
  for(var i = 0; i < i6355.length; i += 1) {
    i6354.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i6355[i + 0]) );
  }
  i6344.excludedVariants = i6354
  i6344.hasDepthReader = !!i6345[25]
  return i6344
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i6356 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i6357 = data
  i6356.val = i6357[0]
  i6356.name = i6357[1]
  return i6356
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i6358 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i6359 = data
  i6358.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6359[0], i6358.src)
  i6358.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6359[1], i6358.dst)
  i6358.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6359[2], i6358.op)
  return i6358
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i6360 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i6361 = data
  i6360.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6361[0], i6360.pass)
  i6360.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6361[1], i6360.fail)
  i6360.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6361[2], i6360.zFail)
  i6360.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i6361[3], i6360.comp)
  return i6360
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i6364 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i6365 = data
  i6364.name = i6365[0]
  i6364.value = i6365[1]
  return i6364
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i6368 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i6369 = data
  var i6371 = i6369[0]
  var i6370 = []
  for(var i = 0; i < i6371.length; i += 1) {
    i6370.push( i6371[i + 0] );
  }
  i6368.keywords = i6370
  i6368.hasDiscard = !!i6369[1]
  return i6368
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i6374 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i6375 = data
  i6374.passId = i6375[0]
  i6374.subShaderIndex = i6375[1]
  var i6377 = i6375[2]
  var i6376 = []
  for(var i = 0; i < i6377.length; i += 1) {
    i6376.push( i6377[i + 0] );
  }
  i6374.keywords = i6376
  i6374.vertexProgram = i6375[3]
  i6374.fragmentProgram = i6375[4]
  i6374.exportedForWebGl2 = !!i6375[5]
  i6374.readDepth = !!i6375[6]
  return i6374
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i6380 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i6381 = data
  request.r(i6381[0], i6381[1], 0, i6380, 'shader')
  i6380.pass = i6381[2]
  return i6380
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i6384 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i6385 = data
  i6384.name = i6385[0]
  i6384.type = i6385[1]
  i6384.value = new pc.Vec4( i6385[2], i6385[3], i6385[4], i6385[5] )
  i6384.textureValue = i6385[6]
  i6384.shaderPropertyFlag = i6385[7]
  return i6384
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i6386 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i6387 = data
  i6386.name = i6387[0]
  request.r(i6387[1], i6387[2], 0, i6386, 'texture')
  i6386.aabb = i6387[3]
  i6386.vertices = i6387[4]
  i6386.triangles = i6387[5]
  i6386.textureRect = UnityEngine.Rect.MinMaxRect(i6387[6], i6387[7], i6387[8], i6387[9])
  i6386.packedRect = UnityEngine.Rect.MinMaxRect(i6387[10], i6387[11], i6387[12], i6387[13])
  i6386.border = new pc.Vec4( i6387[14], i6387[15], i6387[16], i6387[17] )
  i6386.transparency = i6387[18]
  i6386.bounds = i6387[19]
  i6386.pixelsPerUnit = i6387[20]
  i6386.textureWidth = i6387[21]
  i6386.textureHeight = i6387[22]
  i6386.nativeSize = new pc.Vec2( i6387[23], i6387[24] )
  i6386.pivot = new pc.Vec2( i6387[25], i6387[26] )
  i6386.textureRectOffset = new pc.Vec2( i6387[27], i6387[28] )
  return i6386
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i6388 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i6389 = data
  i6388.name = i6389[0]
  return i6388
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i6390 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i6391 = data
  i6390.name = i6391[0]
  i6390.wrapMode = i6391[1]
  i6390.isLooping = !!i6391[2]
  i6390.length = i6391[3]
  var i6393 = i6391[4]
  var i6392 = []
  for(var i = 0; i < i6393.length; i += 1) {
    i6392.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i6393[i + 0]) );
  }
  i6390.curves = i6392
  var i6395 = i6391[5]
  var i6394 = []
  for(var i = 0; i < i6395.length; i += 1) {
    i6394.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i6395[i + 0]) );
  }
  i6390.events = i6394
  i6390.halfPrecision = !!i6391[6]
  i6390._frameRate = i6391[7]
  i6390.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i6391[8], i6390.localBounds)
  i6390.hasMuscleCurves = !!i6391[9]
  var i6397 = i6391[10]
  var i6396 = []
  for(var i = 0; i < i6397.length; i += 1) {
    i6396.push( i6397[i + 0] );
  }
  i6390.clipMuscleConstant = i6396
  i6390.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i6391[11], i6390.clipBindingConstant)
  return i6390
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i6400 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i6401 = data
  i6400.path = i6401[0]
  i6400.hash = i6401[1]
  i6400.componentType = i6401[2]
  i6400.property = i6401[3]
  i6400.keys = i6401[4]
  var i6403 = i6401[5]
  var i6402 = []
  for(var i = 0; i < i6403.length; i += 1) {
    i6402.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i6403[i + 0]) );
  }
  i6400.objectReferenceKeys = i6402
  return i6400
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i6406 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i6407 = data
  i6406.time = i6407[0]
  request.r(i6407[1], i6407[2], 0, i6406, 'value')
  return i6406
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i6410 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i6411 = data
  i6410.functionName = i6411[0]
  i6410.floatParameter = i6411[1]
  i6410.intParameter = i6411[2]
  i6410.stringParameter = i6411[3]
  request.r(i6411[4], i6411[5], 0, i6410, 'objectReferenceParameter')
  i6410.time = i6411[6]
  return i6410
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i6412 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i6413 = data
  i6412.center = new pc.Vec3( i6413[0], i6413[1], i6413[2] )
  i6412.extends = new pc.Vec3( i6413[3], i6413[4], i6413[5] )
  return i6412
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i6416 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i6417 = data
  var i6419 = i6417[0]
  var i6418 = []
  for(var i = 0; i < i6419.length; i += 1) {
    i6418.push( i6419[i + 0] );
  }
  i6416.genericBindings = i6418
  var i6421 = i6417[1]
  var i6420 = []
  for(var i = 0; i < i6421.length; i += 1) {
    i6420.push( i6421[i + 0] );
  }
  i6416.pptrCurveMapping = i6420
  return i6416
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i6422 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i6423 = data
  i6422.name = i6423[0]
  i6422.ascent = i6423[1]
  i6422.originalLineHeight = i6423[2]
  i6422.fontSize = i6423[3]
  var i6425 = i6423[4]
  var i6424 = []
  for(var i = 0; i < i6425.length; i += 1) {
    i6424.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i6425[i + 0]) );
  }
  i6422.characterInfo = i6424
  request.r(i6423[5], i6423[6], 0, i6422, 'texture')
  i6422.originalFontSize = i6423[7]
  return i6422
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i6428 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i6429 = data
  i6428.index = i6429[0]
  i6428.advance = i6429[1]
  i6428.bearing = i6429[2]
  i6428.glyphWidth = i6429[3]
  i6428.glyphHeight = i6429[4]
  i6428.minX = i6429[5]
  i6428.maxX = i6429[6]
  i6428.minY = i6429[7]
  i6428.maxY = i6429[8]
  i6428.uvBottomLeftX = i6429[9]
  i6428.uvBottomLeftY = i6429[10]
  i6428.uvBottomRightX = i6429[11]
  i6428.uvBottomRightY = i6429[12]
  i6428.uvTopLeftX = i6429[13]
  i6428.uvTopLeftY = i6429[14]
  i6428.uvTopRightX = i6429[15]
  i6428.uvTopRightY = i6429[16]
  return i6428
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i6430 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i6431 = data
  i6430.name = i6431[0]
  var i6433 = i6431[1]
  var i6432 = []
  for(var i = 0; i < i6433.length; i += 1) {
    i6432.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i6433[i + 0]) );
  }
  i6430.layers = i6432
  var i6435 = i6431[2]
  var i6434 = []
  for(var i = 0; i < i6435.length; i += 1) {
    i6434.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i6435[i + 0]) );
  }
  i6430.parameters = i6434
  i6430.animationClips = i6431[3]
  i6430.avatarUnsupported = i6431[4]
  return i6430
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i6438 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i6439 = data
  i6438.name = i6439[0]
  i6438.defaultWeight = i6439[1]
  i6438.blendingMode = i6439[2]
  i6438.avatarMask = i6439[3]
  i6438.syncedLayerIndex = i6439[4]
  i6438.syncedLayerAffectsTiming = !!i6439[5]
  i6438.syncedLayers = i6439[6]
  i6438.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i6439[7], i6438.stateMachine)
  return i6438
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i6440 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i6441 = data
  i6440.id = i6441[0]
  i6440.name = i6441[1]
  i6440.path = i6441[2]
  var i6443 = i6441[3]
  var i6442 = []
  for(var i = 0; i < i6443.length; i += 1) {
    i6442.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i6443[i + 0]) );
  }
  i6440.states = i6442
  var i6445 = i6441[4]
  var i6444 = []
  for(var i = 0; i < i6445.length; i += 1) {
    i6444.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i6445[i + 0]) );
  }
  i6440.machines = i6444
  var i6447 = i6441[5]
  var i6446 = []
  for(var i = 0; i < i6447.length; i += 1) {
    i6446.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i6447[i + 0]) );
  }
  i6440.entryStateTransitions = i6446
  var i6449 = i6441[6]
  var i6448 = []
  for(var i = 0; i < i6449.length; i += 1) {
    i6448.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i6449[i + 0]) );
  }
  i6440.exitStateTransitions = i6448
  var i6451 = i6441[7]
  var i6450 = []
  for(var i = 0; i < i6451.length; i += 1) {
    i6450.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i6451[i + 0]) );
  }
  i6440.anyStateTransitions = i6450
  i6440.defaultStateId = i6441[8]
  return i6440
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i6454 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i6455 = data
  i6454.id = i6455[0]
  i6454.name = i6455[1]
  i6454.cycleOffset = i6455[2]
  i6454.cycleOffsetParameter = i6455[3]
  i6454.cycleOffsetParameterActive = !!i6455[4]
  i6454.mirror = !!i6455[5]
  i6454.mirrorParameter = i6455[6]
  i6454.mirrorParameterActive = !!i6455[7]
  i6454.motionId = i6455[8]
  i6454.nameHash = i6455[9]
  i6454.fullPathHash = i6455[10]
  i6454.speed = i6455[11]
  i6454.speedParameter = i6455[12]
  i6454.speedParameterActive = !!i6455[13]
  i6454.tag = i6455[14]
  i6454.tagHash = i6455[15]
  i6454.writeDefaultValues = !!i6455[16]
  var i6457 = i6455[17]
  var i6456 = []
  for(var i = 0; i < i6457.length; i += 2) {
  request.r(i6457[i + 0], i6457[i + 1], 2, i6456, '')
  }
  i6454.behaviours = i6456
  var i6459 = i6455[18]
  var i6458 = []
  for(var i = 0; i < i6459.length; i += 1) {
    i6458.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i6459[i + 0]) );
  }
  i6454.transitions = i6458
  return i6454
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i6464 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i6465 = data
  i6464.fullPath = i6465[0]
  i6464.canTransitionToSelf = !!i6465[1]
  i6464.duration = i6465[2]
  i6464.exitTime = i6465[3]
  i6464.hasExitTime = !!i6465[4]
  i6464.hasFixedDuration = !!i6465[5]
  i6464.interruptionSource = i6465[6]
  i6464.offset = i6465[7]
  i6464.orderedInterruption = !!i6465[8]
  i6464.destinationStateId = i6465[9]
  i6464.isExit = !!i6465[10]
  i6464.mute = !!i6465[11]
  i6464.solo = !!i6465[12]
  var i6467 = i6465[13]
  var i6466 = []
  for(var i = 0; i < i6467.length; i += 1) {
    i6466.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i6467[i + 0]) );
  }
  i6464.conditions = i6466
  return i6464
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i6470 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i6471 = data
  i6470.mode = i6471[0]
  i6470.parameter = i6471[1]
  i6470.threshold = i6471[2]
  return i6470
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i6476 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i6477 = data
  i6476.destinationStateId = i6477[0]
  i6476.isExit = !!i6477[1]
  i6476.mute = !!i6477[2]
  i6476.solo = !!i6477[3]
  var i6479 = i6477[4]
  var i6478 = []
  for(var i = 0; i < i6479.length; i += 1) {
    i6478.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i6479[i + 0]) );
  }
  i6476.conditions = i6478
  return i6476
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i6482 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i6483 = data
  i6482.defaultBool = !!i6483[0]
  i6482.defaultFloat = i6483[1]
  i6482.defaultInt = i6483[2]
  i6482.name = i6483[3]
  i6482.nameHash = i6483[4]
  i6482.type = i6483[5]
  return i6482
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorOverrideController"] = function (request, data, root) {
  var i6484 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorOverrideController' )
  var i6485 = data
  i6484.name = i6485[0]
  request.r(i6485[1], i6485[2], 0, i6484, '_runtimeAnimatorController')
  var i6487 = i6485[3]
  var i6486 = []
  for(var i = 0; i < i6487.length; i += 2) {
  request.r(i6487[i + 0], i6487[i + 1], 2, i6486, '')
  }
  i6484._originalAnimationClips = i6486
  var i6489 = i6485[4]
  var i6488 = []
  for(var i = 0; i < i6489.length; i += 2) {
  request.r(i6489[i + 0], i6489[i + 1], 2, i6488, '')
  }
  i6484._overrideAnimationClips = i6488
  var i6491 = i6485[5]
  var i6490 = []
  for(var i = 0; i < i6491.length; i += 2) {
  request.r(i6491[i + 0], i6491[i + 1], 2, i6490, '')
  }
  i6484._animationClips = i6490
  var i6493 = i6485[6]
  var i6492 = []
  for(var i = 0; i < i6493.length; i += 1) {
    i6492.push( request.d('UnityEngine.AnimationClipPair', i6493[i + 0]) );
  }
  i6484._animationClipPairs = i6492
  return i6484
}

Deserializers["UnityEngine.AnimationClipPair"] = function (request, data, root) {
  var i6498 = root || request.c( 'UnityEngine.AnimationClipPair' )
  var i6499 = data
  request.r(i6499[0], i6499[1], 0, i6498, 'originalClip')
  request.r(i6499[2], i6499[3], 0, i6498, 'overrideClip')
  return i6498
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i6500 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i6501 = data
  i6500.name = i6501[0]
  i6500.bytes64 = i6501[1]
  i6500.data = i6501[2]
  return i6500
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i6502 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i6503 = data
  i6502.normalStyle = i6503[0]
  i6502.normalSpacingOffset = i6503[1]
  i6502.boldStyle = i6503[2]
  i6502.boldSpacing = i6503[3]
  i6502.italicStyle = i6503[4]
  i6502.tabSize = i6503[5]
  request.r(i6503[6], i6503[7], 0, i6502, 'atlas')
  i6502.m_SourceFontFileGUID = i6503[8]
  i6502.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i6503[9], i6502.m_CreationSettings)
  request.r(i6503[10], i6503[11], 0, i6502, 'm_SourceFontFile')
  i6502.m_SourceFontFilePath = i6503[12]
  i6502.m_AtlasPopulationMode = i6503[13]
  i6502.InternalDynamicOS = !!i6503[14]
  var i6505 = i6503[15]
  var i6504 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i6505.length; i += 1) {
    i6504.add(request.d('UnityEngine.TextCore.Glyph', i6505[i + 0]));
  }
  i6502.m_GlyphTable = i6504
  var i6507 = i6503[16]
  var i6506 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i6507.length; i += 1) {
    i6506.add(request.d('TMPro.TMP_Character', i6507[i + 0]));
  }
  i6502.m_CharacterTable = i6506
  var i6509 = i6503[17]
  var i6508 = []
  for(var i = 0; i < i6509.length; i += 2) {
  request.r(i6509[i + 0], i6509[i + 1], 2, i6508, '')
  }
  i6502.m_AtlasTextures = i6508
  i6502.m_AtlasTextureIndex = i6503[18]
  i6502.m_IsMultiAtlasTexturesEnabled = !!i6503[19]
  i6502.m_GetFontFeatures = !!i6503[20]
  i6502.m_ClearDynamicDataOnBuild = !!i6503[21]
  i6502.m_AtlasWidth = i6503[22]
  i6502.m_AtlasHeight = i6503[23]
  i6502.m_AtlasPadding = i6503[24]
  i6502.m_AtlasRenderMode = i6503[25]
  var i6511 = i6503[26]
  var i6510 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i6511.length; i += 1) {
    i6510.add(request.d('UnityEngine.TextCore.GlyphRect', i6511[i + 0]));
  }
  i6502.m_UsedGlyphRects = i6510
  var i6513 = i6503[27]
  var i6512 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i6513.length; i += 1) {
    i6512.add(request.d('UnityEngine.TextCore.GlyphRect', i6513[i + 0]));
  }
  i6502.m_FreeGlyphRects = i6512
  i6502.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i6503[28], i6502.m_FontFeatureTable)
  i6502.m_ShouldReimportFontFeatures = !!i6503[29]
  var i6515 = i6503[30]
  var i6514 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i6515.length; i += 2) {
  request.r(i6515[i + 0], i6515[i + 1], 1, i6514, '')
  }
  i6502.m_FallbackFontAssetTable = i6514
  var i6517 = i6503[31]
  var i6516 = []
  for(var i = 0; i < i6517.length; i += 1) {
    i6516.push( request.d('TMPro.TMP_FontWeightPair', i6517[i + 0]) );
  }
  i6502.m_FontWeightTable = i6516
  var i6519 = i6503[32]
  var i6518 = []
  for(var i = 0; i < i6519.length; i += 1) {
    i6518.push( request.d('TMPro.TMP_FontWeightPair', i6519[i + 0]) );
  }
  i6502.fontWeights = i6518
  i6502.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i6503[33], i6502.m_fontInfo)
  var i6521 = i6503[34]
  var i6520 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i6521.length; i += 1) {
    i6520.add(request.d('TMPro.TMP_Glyph', i6521[i + 0]));
  }
  i6502.m_glyphInfoList = i6520
  i6502.m_KerningTable = request.d('TMPro.KerningTable', i6503[35], i6502.m_KerningTable)
  var i6523 = i6503[36]
  var i6522 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i6523.length; i += 2) {
  request.r(i6523[i + 0], i6523[i + 1], 1, i6522, '')
  }
  i6502.fallbackFontAssets = i6522
  i6502.m_Version = i6503[37]
  i6502.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i6503[38], i6502.m_FaceInfo)
  request.r(i6503[39], i6503[40], 0, i6502, 'm_Material')
  return i6502
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i6524 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i6525 = data
  i6524.sourceFontFileName = i6525[0]
  i6524.sourceFontFileGUID = i6525[1]
  i6524.faceIndex = i6525[2]
  i6524.pointSizeSamplingMode = i6525[3]
  i6524.pointSize = i6525[4]
  i6524.padding = i6525[5]
  i6524.paddingMode = i6525[6]
  i6524.packingMode = i6525[7]
  i6524.atlasWidth = i6525[8]
  i6524.atlasHeight = i6525[9]
  i6524.characterSetSelectionMode = i6525[10]
  i6524.characterSequence = i6525[11]
  i6524.referencedFontAssetGUID = i6525[12]
  i6524.referencedTextAssetGUID = i6525[13]
  i6524.fontStyle = i6525[14]
  i6524.fontStyleModifier = i6525[15]
  i6524.renderMode = i6525[16]
  i6524.includeFontFeatures = !!i6525[17]
  return i6524
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i6528 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i6529 = data
  i6528.m_Index = i6529[0]
  i6528.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i6529[1], i6528.m_Metrics)
  i6528.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i6529[2], i6528.m_GlyphRect)
  i6528.m_Scale = i6529[3]
  i6528.m_AtlasIndex = i6529[4]
  i6528.m_ClassDefinitionType = i6529[5]
  return i6528
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i6530 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i6531 = data
  i6530.m_Width = i6531[0]
  i6530.m_Height = i6531[1]
  i6530.m_HorizontalBearingX = i6531[2]
  i6530.m_HorizontalBearingY = i6531[3]
  i6530.m_HorizontalAdvance = i6531[4]
  return i6530
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i6532 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i6533 = data
  i6532.m_X = i6533[0]
  i6532.m_Y = i6533[1]
  i6532.m_Width = i6533[2]
  i6532.m_Height = i6533[3]
  return i6532
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i6536 = root || request.c( 'TMPro.TMP_Character' )
  var i6537 = data
  i6536.m_ElementType = i6537[0]
  i6536.m_Unicode = i6537[1]
  i6536.m_GlyphIndex = i6537[2]
  i6536.m_Scale = i6537[3]
  return i6536
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i6542 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i6543 = data
  var i6545 = i6543[0]
  var i6544 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MultipleSubstitutionRecord')))
  for(var i = 0; i < i6545.length; i += 1) {
    i6544.add(request.d('TMPro.MultipleSubstitutionRecord', i6545[i + 0]));
  }
  i6542.m_MultipleSubstitutionRecords = i6544
  var i6547 = i6543[1]
  var i6546 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.LigatureSubstitutionRecord')))
  for(var i = 0; i < i6547.length; i += 1) {
    i6546.add(request.d('TMPro.LigatureSubstitutionRecord', i6547[i + 0]));
  }
  i6542.m_LigatureSubstitutionRecords = i6546
  var i6549 = i6543[2]
  var i6548 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i6549.length; i += 1) {
    i6548.add(request.d('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord', i6549[i + 0]));
  }
  i6542.m_GlyphPairAdjustmentRecords = i6548
  var i6551 = i6543[3]
  var i6550 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToBaseAdjustmentRecord')))
  for(var i = 0; i < i6551.length; i += 1) {
    i6550.add(request.d('TMPro.MarkToBaseAdjustmentRecord', i6551[i + 0]));
  }
  i6542.m_MarkToBaseAdjustmentRecords = i6550
  var i6553 = i6543[4]
  var i6552 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToMarkAdjustmentRecord')))
  for(var i = 0; i < i6553.length; i += 1) {
    i6552.add(request.d('TMPro.MarkToMarkAdjustmentRecord', i6553[i + 0]));
  }
  i6542.m_MarkToMarkAdjustmentRecords = i6552
  return i6542
}

Deserializers["TMPro.MultipleSubstitutionRecord"] = function (request, data, root) {
  var i6556 = root || request.c( 'TMPro.MultipleSubstitutionRecord' )
  var i6557 = data
  i6556.m_TargetGlyphID = i6557[0]
  i6556.m_SubstituteGlyphIDs = i6557[1]
  return i6556
}

Deserializers["TMPro.LigatureSubstitutionRecord"] = function (request, data, root) {
  var i6560 = root || request.c( 'TMPro.LigatureSubstitutionRecord' )
  var i6561 = data
  i6560.m_ComponentGlyphIDs = i6561[0]
  i6560.m_LigatureGlyphID = i6561[1]
  return i6560
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i6564 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord' )
  var i6565 = data
  i6564.m_FirstAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i6565[0], i6564.m_FirstAdjustmentRecord)
  i6564.m_SecondAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i6565[1], i6564.m_SecondAdjustmentRecord)
  i6564.m_FeatureLookupFlags = i6565[2]
  return i6564
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord"] = function (request, data, root) {
  var i6566 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord' )
  var i6567 = data
  i6566.m_GlyphIndex = i6567[0]
  i6566.m_GlyphValueRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphValueRecord', i6567[1], i6566.m_GlyphValueRecord)
  return i6566
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphValueRecord"] = function (request, data, root) {
  var i6568 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphValueRecord' )
  var i6569 = data
  i6568.m_XPlacement = i6569[0]
  i6568.m_YPlacement = i6569[1]
  i6568.m_XAdvance = i6569[2]
  i6568.m_YAdvance = i6569[3]
  return i6568
}

Deserializers["TMPro.MarkToBaseAdjustmentRecord"] = function (request, data, root) {
  var i6572 = root || request.c( 'TMPro.MarkToBaseAdjustmentRecord' )
  var i6573 = data
  i6572.m_BaseGlyphID = i6573[0]
  i6572.m_BaseGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i6573[1], i6572.m_BaseGlyphAnchorPoint)
  i6572.m_MarkGlyphID = i6573[2]
  i6572.m_MarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i6573[3], i6572.m_MarkPositionAdjustment)
  return i6572
}

Deserializers["TMPro.GlyphAnchorPoint"] = function (request, data, root) {
  var i6574 = root || request.c( 'TMPro.GlyphAnchorPoint' )
  var i6575 = data
  i6574.m_XCoordinate = i6575[0]
  i6574.m_YCoordinate = i6575[1]
  return i6574
}

Deserializers["TMPro.MarkPositionAdjustment"] = function (request, data, root) {
  var i6576 = root || request.c( 'TMPro.MarkPositionAdjustment' )
  var i6577 = data
  i6576.m_XPositionAdjustment = i6577[0]
  i6576.m_YPositionAdjustment = i6577[1]
  return i6576
}

Deserializers["TMPro.MarkToMarkAdjustmentRecord"] = function (request, data, root) {
  var i6580 = root || request.c( 'TMPro.MarkToMarkAdjustmentRecord' )
  var i6581 = data
  i6580.m_BaseMarkGlyphID = i6581[0]
  i6580.m_BaseMarkGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i6581[1], i6580.m_BaseMarkGlyphAnchorPoint)
  i6580.m_CombiningMarkGlyphID = i6581[2]
  i6580.m_CombiningMarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i6581[3], i6580.m_CombiningMarkPositionAdjustment)
  return i6580
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i6586 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i6587 = data
  request.r(i6587[0], i6587[1], 0, i6586, 'regularTypeface')
  request.r(i6587[2], i6587[3], 0, i6586, 'italicTypeface')
  return i6586
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i6588 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i6589 = data
  i6588.Name = i6589[0]
  i6588.PointSize = i6589[1]
  i6588.Scale = i6589[2]
  i6588.CharacterCount = i6589[3]
  i6588.LineHeight = i6589[4]
  i6588.Baseline = i6589[5]
  i6588.Ascender = i6589[6]
  i6588.CapHeight = i6589[7]
  i6588.Descender = i6589[8]
  i6588.CenterLine = i6589[9]
  i6588.SuperscriptOffset = i6589[10]
  i6588.SubscriptOffset = i6589[11]
  i6588.SubSize = i6589[12]
  i6588.Underline = i6589[13]
  i6588.UnderlineThickness = i6589[14]
  i6588.strikethrough = i6589[15]
  i6588.strikethroughThickness = i6589[16]
  i6588.TabWidth = i6589[17]
  i6588.Padding = i6589[18]
  i6588.AtlasWidth = i6589[19]
  i6588.AtlasHeight = i6589[20]
  return i6588
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i6592 = root || request.c( 'TMPro.TMP_Glyph' )
  var i6593 = data
  i6592.id = i6593[0]
  i6592.x = i6593[1]
  i6592.y = i6593[2]
  i6592.width = i6593[3]
  i6592.height = i6593[4]
  i6592.xOffset = i6593[5]
  i6592.yOffset = i6593[6]
  i6592.xAdvance = i6593[7]
  i6592.scale = i6593[8]
  return i6592
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i6594 = root || request.c( 'TMPro.KerningTable' )
  var i6595 = data
  var i6597 = i6595[0]
  var i6596 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i6597.length; i += 1) {
    i6596.add(request.d('TMPro.KerningPair', i6597[i + 0]));
  }
  i6594.kerningPairs = i6596
  return i6594
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i6600 = root || request.c( 'TMPro.KerningPair' )
  var i6601 = data
  i6600.xOffset = i6601[0]
  i6600.m_FirstGlyph = i6601[1]
  i6600.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i6601[2], i6600.m_FirstGlyphAdjustments)
  i6600.m_SecondGlyph = i6601[3]
  i6600.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i6601[4], i6600.m_SecondGlyphAdjustments)
  i6600.m_IgnoreSpacingAdjustments = !!i6601[5]
  return i6600
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i6602 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i6603 = data
  i6602.m_FaceIndex = i6603[0]
  i6602.m_FamilyName = i6603[1]
  i6602.m_StyleName = i6603[2]
  i6602.m_PointSize = i6603[3]
  i6602.m_Scale = i6603[4]
  i6602.m_UnitsPerEM = i6603[5]
  i6602.m_LineHeight = i6603[6]
  i6602.m_AscentLine = i6603[7]
  i6602.m_CapLine = i6603[8]
  i6602.m_MeanLine = i6603[9]
  i6602.m_Baseline = i6603[10]
  i6602.m_DescentLine = i6603[11]
  i6602.m_SuperscriptOffset = i6603[12]
  i6602.m_SuperscriptSize = i6603[13]
  i6602.m_SubscriptOffset = i6603[14]
  i6602.m_SubscriptSize = i6603[15]
  i6602.m_UnderlineOffset = i6603[16]
  i6602.m_UnderlineThickness = i6603[17]
  i6602.m_StrikethroughOffset = i6603[18]
  i6602.m_StrikethroughThickness = i6603[19]
  i6602.m_TabWidth = i6603[20]
  return i6602
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i6604 = root || request.c( 'TMPro.TMP_Settings' )
  var i6605 = data
  i6604.assetVersion = i6605[0]
  i6604.m_TextWrappingMode = i6605[1]
  i6604.m_enableKerning = !!i6605[2]
  var i6607 = i6605[3]
  var i6606 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i6607.length; i += 1) {
    i6606.add(i6607[i + 0]);
  }
  i6604.m_ActiveFontFeatures = i6606
  i6604.m_enableExtraPadding = !!i6605[4]
  i6604.m_enableTintAllSprites = !!i6605[5]
  i6604.m_enableParseEscapeCharacters = !!i6605[6]
  i6604.m_EnableRaycastTarget = !!i6605[7]
  i6604.m_GetFontFeaturesAtRuntime = !!i6605[8]
  i6604.m_missingGlyphCharacter = i6605[9]
  i6604.m_ClearDynamicDataOnBuild = !!i6605[10]
  i6604.m_warningsDisabled = !!i6605[11]
  request.r(i6605[12], i6605[13], 0, i6604, 'm_defaultFontAsset')
  i6604.m_defaultFontAssetPath = i6605[14]
  i6604.m_defaultFontSize = i6605[15]
  i6604.m_defaultAutoSizeMinRatio = i6605[16]
  i6604.m_defaultAutoSizeMaxRatio = i6605[17]
  i6604.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i6605[18], i6605[19] )
  i6604.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i6605[20], i6605[21] )
  i6604.m_autoSizeTextContainer = !!i6605[22]
  i6604.m_IsTextObjectScaleStatic = !!i6605[23]
  var i6609 = i6605[24]
  var i6608 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i6609.length; i += 2) {
  request.r(i6609[i + 0], i6609[i + 1], 1, i6608, '')
  }
  i6604.m_fallbackFontAssets = i6608
  i6604.m_matchMaterialPreset = !!i6605[25]
  i6604.m_HideSubTextObjects = !!i6605[26]
  request.r(i6605[27], i6605[28], 0, i6604, 'm_defaultSpriteAsset')
  i6604.m_defaultSpriteAssetPath = i6605[29]
  i6604.m_enableEmojiSupport = !!i6605[30]
  i6604.m_MissingCharacterSpriteUnicode = i6605[31]
  var i6611 = i6605[32]
  var i6610 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Asset')))
  for(var i = 0; i < i6611.length; i += 2) {
  request.r(i6611[i + 0], i6611[i + 1], 1, i6610, '')
  }
  i6604.m_EmojiFallbackTextAssets = i6610
  i6604.m_defaultColorGradientPresetsPath = i6605[33]
  request.r(i6605[34], i6605[35], 0, i6604, 'm_defaultStyleSheet')
  i6604.m_StyleSheetsResourcePath = i6605[36]
  request.r(i6605[37], i6605[38], 0, i6604, 'm_leadingCharacters')
  request.r(i6605[39], i6605[40], 0, i6604, 'm_followingCharacters')
  i6604.m_UseModernHangulLineBreakingRules = !!i6605[41]
  return i6604
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i6614 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i6615 = data
  request.r(i6615[0], i6615[1], 0, i6614, 'spriteSheet')
  var i6617 = i6615[2]
  var i6616 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i6617.length; i += 1) {
    i6616.add(request.d('TMPro.TMP_Sprite', i6617[i + 0]));
  }
  i6614.spriteInfoList = i6616
  var i6619 = i6615[3]
  var i6618 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i6619.length; i += 2) {
  request.r(i6619[i + 0], i6619[i + 1], 1, i6618, '')
  }
  i6614.fallbackSpriteAssets = i6618
  var i6621 = i6615[4]
  var i6620 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i6621.length; i += 1) {
    i6620.add(request.d('TMPro.TMP_SpriteCharacter', i6621[i + 0]));
  }
  i6614.m_SpriteCharacterTable = i6620
  var i6623 = i6615[5]
  var i6622 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i6623.length; i += 1) {
    i6622.add(request.d('TMPro.TMP_SpriteGlyph', i6623[i + 0]));
  }
  i6614.m_GlyphTable = i6622
  i6614.m_Version = i6615[6]
  i6614.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i6615[7], i6614.m_FaceInfo)
  request.r(i6615[8], i6615[9], 0, i6614, 'm_Material')
  return i6614
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i6626 = root || request.c( 'TMPro.TMP_Sprite' )
  var i6627 = data
  i6626.name = i6627[0]
  i6626.hashCode = i6627[1]
  i6626.unicode = i6627[2]
  i6626.pivot = new pc.Vec2( i6627[3], i6627[4] )
  request.r(i6627[5], i6627[6], 0, i6626, 'sprite')
  i6626.id = i6627[7]
  i6626.x = i6627[8]
  i6626.y = i6627[9]
  i6626.width = i6627[10]
  i6626.height = i6627[11]
  i6626.xOffset = i6627[12]
  i6626.yOffset = i6627[13]
  i6626.xAdvance = i6627[14]
  i6626.scale = i6627[15]
  return i6626
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i6632 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i6633 = data
  i6632.m_Name = i6633[0]
  i6632.m_ElementType = i6633[1]
  i6632.m_Unicode = i6633[2]
  i6632.m_GlyphIndex = i6633[3]
  i6632.m_Scale = i6633[4]
  return i6632
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i6636 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i6637 = data
  request.r(i6637[0], i6637[1], 0, i6636, 'sprite')
  i6636.m_Index = i6637[2]
  i6636.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i6637[3], i6636.m_Metrics)
  i6636.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i6637[4], i6636.m_GlyphRect)
  i6636.m_Scale = i6637[5]
  i6636.m_AtlasIndex = i6637[6]
  i6636.m_ClassDefinitionType = i6637[7]
  return i6636
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i6638 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i6639 = data
  var i6641 = i6639[0]
  var i6640 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i6641.length; i += 1) {
    i6640.add(request.d('TMPro.TMP_Style', i6641[i + 0]));
  }
  i6638.m_StyleList = i6640
  return i6638
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i6644 = root || request.c( 'TMPro.TMP_Style' )
  var i6645 = data
  i6644.m_Name = i6645[0]
  i6644.m_HashCode = i6645[1]
  i6644.m_OpeningDefinition = i6645[2]
  i6644.m_ClosingDefinition = i6645[3]
  i6644.m_OpeningTagArray = i6645[4]
  i6644.m_ClosingTagArray = i6645[5]
  return i6644
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i6646 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i6647 = data
  var i6649 = i6647[0]
  var i6648 = []
  for(var i = 0; i < i6649.length; i += 1) {
    i6648.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i6649[i + 0]) );
  }
  i6646.files = i6648
  i6646.componentToPrefabIds = i6647[1]
  return i6646
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i6652 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i6653 = data
  i6652.path = i6653[0]
  request.r(i6653[1], i6653[2], 0, i6652, 'unityObject')
  return i6652
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i6654 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i6655 = data
  var i6657 = i6655[0]
  var i6656 = []
  for(var i = 0; i < i6657.length; i += 1) {
    i6656.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i6657[i + 0]) );
  }
  i6654.scriptsExecutionOrder = i6656
  var i6659 = i6655[1]
  var i6658 = []
  for(var i = 0; i < i6659.length; i += 1) {
    i6658.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i6659[i + 0]) );
  }
  i6654.sortingLayers = i6658
  var i6661 = i6655[2]
  var i6660 = []
  for(var i = 0; i < i6661.length; i += 1) {
    i6660.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i6661[i + 0]) );
  }
  i6654.cullingLayers = i6660
  i6654.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i6655[3], i6654.timeSettings)
  i6654.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i6655[4], i6654.physicsSettings)
  i6654.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i6655[5], i6654.physics2DSettings)
  i6654.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i6655[6], i6654.qualitySettings)
  i6654.enableRealtimeShadows = !!i6655[7]
  i6654.enableAutoInstancing = !!i6655[8]
  i6654.enableStaticBatching = !!i6655[9]
  i6654.enableDynamicBatching = !!i6655[10]
  i6654.usePreservativeDynamicBatching = !!i6655[11]
  i6654.lightmapEncodingQuality = i6655[12]
  i6654.desiredColorSpace = i6655[13]
  var i6663 = i6655[14]
  var i6662 = []
  for(var i = 0; i < i6663.length; i += 1) {
    i6662.push( i6663[i + 0] );
  }
  i6654.allTags = i6662
  return i6654
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i6666 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i6667 = data
  i6666.name = i6667[0]
  i6666.value = i6667[1]
  return i6666
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i6670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i6671 = data
  i6670.id = i6671[0]
  i6670.name = i6671[1]
  i6670.value = i6671[2]
  return i6670
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i6674 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i6675 = data
  i6674.id = i6675[0]
  i6674.name = i6675[1]
  return i6674
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i6676 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i6677 = data
  i6676.fixedDeltaTime = i6677[0]
  i6676.maximumDeltaTime = i6677[1]
  i6676.timeScale = i6677[2]
  i6676.maximumParticleTimestep = i6677[3]
  return i6676
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i6678 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i6679 = data
  i6678.gravity = new pc.Vec3( i6679[0], i6679[1], i6679[2] )
  i6678.defaultSolverIterations = i6679[3]
  i6678.bounceThreshold = i6679[4]
  i6678.autoSyncTransforms = !!i6679[5]
  i6678.autoSimulation = !!i6679[6]
  var i6681 = i6679[7]
  var i6680 = []
  for(var i = 0; i < i6681.length; i += 1) {
    i6680.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i6681[i + 0]) );
  }
  i6678.collisionMatrix = i6680
  return i6678
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i6684 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i6685 = data
  i6684.enabled = !!i6685[0]
  i6684.layerId = i6685[1]
  i6684.otherLayerId = i6685[2]
  return i6684
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i6686 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i6687 = data
  request.r(i6687[0], i6687[1], 0, i6686, 'material')
  i6686.gravity = new pc.Vec2( i6687[2], i6687[3] )
  i6686.positionIterations = i6687[4]
  i6686.velocityIterations = i6687[5]
  i6686.velocityThreshold = i6687[6]
  i6686.maxLinearCorrection = i6687[7]
  i6686.maxAngularCorrection = i6687[8]
  i6686.maxTranslationSpeed = i6687[9]
  i6686.maxRotationSpeed = i6687[10]
  i6686.baumgarteScale = i6687[11]
  i6686.baumgarteTOIScale = i6687[12]
  i6686.timeToSleep = i6687[13]
  i6686.linearSleepTolerance = i6687[14]
  i6686.angularSleepTolerance = i6687[15]
  i6686.defaultContactOffset = i6687[16]
  i6686.autoSimulation = !!i6687[17]
  i6686.queriesHitTriggers = !!i6687[18]
  i6686.queriesStartInColliders = !!i6687[19]
  i6686.callbacksOnDisable = !!i6687[20]
  i6686.reuseCollisionCallbacks = !!i6687[21]
  i6686.autoSyncTransforms = !!i6687[22]
  var i6689 = i6687[23]
  var i6688 = []
  for(var i = 0; i < i6689.length; i += 1) {
    i6688.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i6689[i + 0]) );
  }
  i6686.collisionMatrix = i6688
  return i6686
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i6692 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i6693 = data
  i6692.enabled = !!i6693[0]
  i6692.layerId = i6693[1]
  i6692.otherLayerId = i6693[2]
  return i6692
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i6694 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i6695 = data
  var i6697 = i6695[0]
  var i6696 = []
  for(var i = 0; i < i6697.length; i += 1) {
    i6696.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i6697[i + 0]) );
  }
  i6694.qualityLevels = i6696
  var i6699 = i6695[1]
  var i6698 = []
  for(var i = 0; i < i6699.length; i += 1) {
    i6698.push( i6699[i + 0] );
  }
  i6694.names = i6698
  i6694.shadows = i6695[2]
  i6694.anisotropicFiltering = i6695[3]
  i6694.antiAliasing = i6695[4]
  i6694.lodBias = i6695[5]
  i6694.shadowCascades = i6695[6]
  i6694.shadowDistance = i6695[7]
  i6694.shadowmaskMode = i6695[8]
  i6694.shadowProjection = i6695[9]
  i6694.shadowResolution = i6695[10]
  i6694.softParticles = !!i6695[11]
  i6694.softVegetation = !!i6695[12]
  i6694.activeColorSpace = i6695[13]
  i6694.desiredColorSpace = i6695[14]
  i6694.masterTextureLimit = i6695[15]
  i6694.maxQueuedFrames = i6695[16]
  i6694.particleRaycastBudget = i6695[17]
  i6694.pixelLightCount = i6695[18]
  i6694.realtimeReflectionProbes = !!i6695[19]
  i6694.shadowCascade2Split = i6695[20]
  i6694.shadowCascade4Split = new pc.Vec3( i6695[21], i6695[22], i6695[23] )
  i6694.streamingMipmapsActive = !!i6695[24]
  i6694.vSyncCount = i6695[25]
  i6694.asyncUploadBufferSize = i6695[26]
  i6694.asyncUploadTimeSlice = i6695[27]
  i6694.billboardsFaceCameraPosition = !!i6695[28]
  i6694.shadowNearPlaneOffset = i6695[29]
  i6694.streamingMipmapsMemoryBudget = i6695[30]
  i6694.maximumLODLevel = i6695[31]
  i6694.streamingMipmapsAddAllCameras = !!i6695[32]
  i6694.streamingMipmapsMaxLevelReduction = i6695[33]
  i6694.streamingMipmapsRenderersPerFrame = i6695[34]
  i6694.resolutionScalingFixedDPIFactor = i6695[35]
  i6694.streamingMipmapsMaxFileIORequests = i6695[36]
  i6694.currentQualityLevel = i6695[37]
  return i6694
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i6702 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i6703 = data
  i6702.name = i6703[0]
  var i6705 = i6703[1]
  var i6704 = []
  for(var i = 0; i < i6705.length; i += 1) {
    i6704.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i6705[i + 0]) );
  }
  i6702.tos = i6704
  var i6707 = i6703[2]
  var i6706 = []
  for(var i = 0; i < i6707.length; i += 1) {
    i6706.push( i6707[i + 0] );
  }
  i6702.constant = i6706
  i6702.isValid = !!i6703[3]
  i6702.isHuman = !!i6703[4]
  i6702.hasRootMotion = !!i6703[5]
  return i6702
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i6710 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i6711 = data
  i6710.hash = i6711[0]
  i6710.path = i6711[1]
  return i6710
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i6714 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i6715 = data
  i6714.weight = i6715[0]
  i6714.vertices = i6715[1]
  i6714.normals = i6715[2]
  i6714.tangents = i6715[3]
  return i6714
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i6716 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i6717 = data
  request.r(i6717[0], i6717[1], 0, i6716, 'm_ObjectArgument')
  i6716.m_ObjectArgumentAssemblyTypeName = i6717[2]
  i6716.m_IntArgument = i6717[3]
  i6716.m_FloatArgument = i6717[4]
  i6716.m_StringArgument = i6717[5]
  i6716.m_BoolArgument = !!i6717[6]
  return i6716
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i6718 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i6719 = data
  i6718.xPlacement = i6719[0]
  i6718.yPlacement = i6719[1]
  i6718.xAdvance = i6719[2]
  i6718.yAdvance = i6719[3]
  return i6718
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.Rigidbody":{"mass":0,"drag":1,"angularDrag":2,"useGravity":3,"isKinematic":4,"constraints":5,"maxAngularVelocity":6,"collisionDetectionMode":7,"interpolation":8},"Luna.Unity.DTO.UnityEngine.Components.CapsuleCollider":{"center":0,"radius":3,"height":4,"direction":5,"enabled":6,"isTrigger":7,"material":8},"Luna.Unity.DTO.UnityEngine.Components.Animator":{"animatorController":0,"avatar":2,"updateMode":4,"hasTransformHierarchy":5,"applyRootMotion":6,"humanBones":7,"enabled":8},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer":{"sharedMesh":0,"bones":2,"updateWhenOffscreen":3,"localBounds":4,"rootBone":5,"blendShapesWeights":7,"enabled":8,"sharedMaterial":9,"sharedMaterials":11,"receiveShadows":12,"shadowCastingMode":13,"sortingLayerID":14,"sortingOrder":15,"lightmapIndex":16,"lightmapSceneIndex":17,"lightmapScaleOffset":18,"lightProbeUsage":22,"reflectionProbeUsage":23},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight":{"weight":0},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Components.TrailRenderer":{"positions":0,"positionCount":1,"time":2,"startWidth":3,"endWidth":4,"widthMultiplier":5,"autodestruct":6,"emitting":7,"numCornerVertices":8,"numCapVertices":9,"minVertexDistance":10,"colorGradient":11,"startColor":12,"endColor":16,"generateLightingData":20,"textureMode":21,"alignment":22,"widthCurve":23,"enabled":24,"sharedMaterial":25,"sharedMaterials":27,"receiveShadows":28,"shadowCastingMode":29,"sortingLayerID":30,"sortingOrder":31,"lightmapIndex":32,"lightmapSceneIndex":33,"lightmapScaleOffset":34,"lightProbeUsage":38,"reflectionProbeUsage":39},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.BoxCollider":{"center":0,"size":3,"enabled":6,"isTrigger":7,"material":8},"Luna.Unity.DTO.UnityEngine.Components.SphereCollider":{"center":0,"radius":3,"enabled":4,"isTrigger":5,"material":6},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"isBaked":21,"mixedLightingMode":22,"enabled":23},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Components.LineRenderer":{"textureMode":0,"alignment":1,"widthCurve":2,"colorGradient":3,"positions":4,"positionCount":5,"widthMultiplier":6,"startWidth":7,"endWidth":8,"numCornerVertices":9,"numCapVertices":10,"useWorldSpace":11,"loop":12,"startColor":13,"endColor":17,"generateLightingData":21,"enabled":22,"sharedMaterial":23,"sharedMaterials":25,"receiveShadows":26,"shadowCastingMode":27,"sortingLayerID":28,"sortingOrder":29,"lightmapIndex":30,"lightmapSceneIndex":31,"lightmapScaleOffset":32,"lightProbeUsage":36,"reflectionProbeUsage":37},"Luna.Unity.DTO.UnityEngine.Components.CharacterController":{"enabled":0,"center":1,"radius":4,"height":5,"minMoveDistance":6,"skinWidth":7,"enableOverlapRecovery":8},"Luna.Unity.DTO.UnityEngine.Components.CharacterJoint":{"swingAxis":0,"twistLimitSpring":3,"swingLimitSpring":4,"lowTwistLimit":5,"highTwistLimit":6,"swing1Limit":7,"swing2Limit":8,"connectedBody":9,"axis":11,"anchor":14,"connectedAnchor":17,"autoConfigureConnectedAnchor":20,"massScale":21,"connectedMassScale":22,"enableCollision":23,"breakForce":24,"breakTorque":25},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip":{"name":0,"wrapMode":1,"isLooping":2,"length":3,"curves":4,"events":5,"halfPrecision":6,"_frameRate":7,"localBounds":8,"hasMuscleCurves":9,"clipMuscleConstant":10,"clipBindingConstant":11},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve":{"path":0,"hash":1,"componentType":2,"property":3,"keys":4,"objectReferenceKeys":5},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey":{"time":0,"value":1},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent":{"functionName":0,"floatParameter":1,"intParameter":2,"stringParameter":3,"objectReferenceParameter":4,"time":6},"Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds":{"center":0,"extends":3},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant":{"genericBindings":0,"pptrCurveMapping":1},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController":{"name":0,"layers":1,"parameters":2,"animationClips":3,"avatarUnsupported":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer":{"name":0,"defaultWeight":1,"blendingMode":2,"avatarMask":3,"syncedLayerIndex":4,"syncedLayerAffectsTiming":5,"syncedLayers":6,"stateMachine":7},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine":{"id":0,"name":1,"path":2,"states":3,"machines":4,"entryStateTransitions":5,"exitStateTransitions":6,"anyStateTransitions":7,"defaultStateId":8},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState":{"id":0,"name":1,"cycleOffset":2,"cycleOffsetParameter":3,"cycleOffsetParameterActive":4,"mirror":5,"mirrorParameter":6,"mirrorParameterActive":7,"motionId":8,"nameHash":9,"fullPathHash":10,"speed":11,"speedParameter":12,"speedParameterActive":13,"tag":14,"tagHash":15,"writeDefaultValues":16,"behaviours":17,"transitions":18},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition":{"fullPath":0,"canTransitionToSelf":1,"duration":2,"exitTime":3,"hasExitTime":4,"hasFixedDuration":5,"interruptionSource":6,"offset":7,"orderedInterruption":8,"destinationStateId":9,"isExit":10,"mute":11,"solo":12,"conditions":13},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition":{"mode":0,"parameter":1,"threshold":2},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition":{"destinationStateId":0,"isExit":1,"mute":2,"solo":3,"conditions":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter":{"defaultBool":0,"defaultFloat":1,"defaultInt":2,"name":3,"nameHash":4,"type":5},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorOverrideController":{"name":0,"_runtimeAnimatorController":1,"_originalAnimationClips":3,"_overrideAnimationClips":4,"_animationClips":5,"_animationClipPairs":6},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar":{"name":0,"tos":1,"constant":2,"isValid":3,"isHuman":4,"hasRootMotion":5},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair":{"hash":0,"path":1},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"75":[76],"77":[76],"78":[76],"79":[76],"80":[76],"81":[76],"82":[7],"83":[46],"59":[3],"84":[3],"85":[3],"86":[3],"87":[3],"88":[3],"89":[90],"91":[90],"92":[90],"93":[90],"94":[90],"95":[90],"96":[90],"97":[90],"98":[90],"99":[90],"100":[90],"101":[90],"102":[90],"103":[46],"104":[11],"105":[106],"107":[106],"21":[10],"41":[38],"108":[10],"109":[24,10],"110":[11],"111":[24,10],"112":[10],"113":[10],"13":[11,10],"25":[10,24],"114":[115],"116":[115],"117":[115],"118":[10],"119":[10],"23":[21],"26":[24,10],"120":[10],"22":[21],"32":[10],"30":[10],"67":[10],"121":[10],"122":[10],"123":[10],"31":[10],"35":[10],"124":[10],"125":[24,10],"126":[10],"33":[10],"34":[10],"127":[10],"128":[24,10],"129":[10],"130":[60],"131":[60],"61":[60],"132":[60],"133":[46],"134":[46]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Transform","UnityEngine.Rigidbody","UnityEngine.CapsuleCollider","UnityEngine.Animator","UnityEngine.AnimatorOverrideController","UnityEngine.SkinnedMeshRenderer","UnityEngine.Mesh","UnityEngine.Material","UnityEngine.RectTransform","UnityEngine.MeshRenderer","UnityEngine.EventSystems.UIBehaviour","TMPro.TextMeshPro","TMPro.TMP_FontAsset","UnityEngine.TrailRenderer","UnityEngine.ParticleSystem","UnityEngine.ParticleSystemRenderer","UnityEngine.MeshFilter","UnityEngine.BoxCollider","UnityEngine.SphereCollider","UnityEngine.Canvas","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UnityEngine.CanvasRenderer","TMPro.TextMeshProUGUI","UnityEngine.UI.Image","UnityEngine.Sprite","UnityEditor.Animations.AnimatorController","UnityEngine.UI.Button","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.ContentSizeFitter","UnityEngine.UI.ScrollRect","UnityEngine.UI.Scrollbar","UnityEngine.UI.Mask","UnityEngine.CanvasGroup","UnityEngine.Light","UnityEngine.AudioSource","UnityEngine.AudioClip","UnityEngine.MonoBehaviour","PlayableSpatialAudio","UnityEngine.AI.NavMeshObstacle","UnityEngine.Avatar","StealEggGame","UnityEngine.GameObject","UnityEngine.Camera","PlayableRagdoll","UnityEngine.Font","UnityEngine.LineRenderer","TapHintView","IconAmountView","PetRowView","IncubateRowView","QuickSlotView","BagCellView","IndexZoneView","PlayableJoystick","UnityEngine.CharacterController","UnityEngine.CharacterJoint","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","PlayableCameraDrag","CameraController","UnityEngine.UI.Outline","LunaController","PlayableHoldButton","UnityEngine.UI.HorizontalLayoutGroup","IndexPetCellView","UnityEngine.AudioListener","UnityEngine.AnimationClip","TMPro.TMP_Settings","TMPro.TMP_SpriteAsset","TMPro.TMP_StyleSheet","UnityEngine.TextAsset","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.FlareLayer","UnityEngine.ConfigurableJoint","UnityEngine.ConstantForce","UnityEngine.FixedJoint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","TMPro.TextContainer","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","Unity.VisualScripting.ScriptMachine","Unity.VisualScripting.StateMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RawImage","UnityEngine.UI.RectMask2D","UnityEngine.UI.Slider","UnityEngine.UI.Text","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "6000.0.78f1";

Deserializers.productName = "TE_V06";

Deserializers.lunaInitializationTime = "11/25/2026 03:50:50";

Deserializers.lunaDaysRunning = "1.3";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "C1_2611_TamNTM_TE_V08_DungNV";

Deserializers.lunaAppID = "38041";

Deserializers.projectId = "7c3548a0f00f61f48bf437794041aba1";

Deserializers.packagesInfo = "com.unity.timeline: 1.8.12\ncom.unity.ugui: 2.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "True";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1572";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4288";

Deserializers.runtimeAnalysisExcludedModules = "physics2d, reflection";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "True";

Deserializers.isLunaCompilerV2Used = "False";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "StandaloneWindows64";

Deserializers.applicationIdentifier = "com.Unity-Technologies.com.unity.template.urp-blank";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = true;

Deserializers.buildID = "e027aef8-5fb4-464a-ba68-208cf275af07";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["Unity","AI","Navigation","NavMeshModifierVolume","ClearNavMeshModifiers"],["Unity","AI","Navigation","NavMeshLink","ClearTrackedList"],["Unity","AI","Navigation","NavMeshSurface","ClearNavMeshSurfaces"],["Unity","AI","Navigation","NavMeshModifier","ClearNavMeshModifiers"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[],[],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

