var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i4200 = root || request.c( 'UnityEngine.JointSpring' )
  var i4201 = data
  i4200.spring = i4201[0]
  i4200.damper = i4201[1]
  i4200.targetPosition = i4201[2]
  return i4200
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i4202 = root || request.c( 'UnityEngine.JointMotor' )
  var i4203 = data
  i4202.m_TargetVelocity = i4203[0]
  i4202.m_Force = i4203[1]
  i4202.m_FreeSpin = i4203[2]
  return i4202
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i4204 = root || request.c( 'UnityEngine.JointLimits' )
  var i4205 = data
  i4204.m_Min = i4205[0]
  i4204.m_Max = i4205[1]
  i4204.m_Bounciness = i4205[2]
  i4204.m_BounceMinVelocity = i4205[3]
  i4204.m_ContactDistance = i4205[4]
  i4204.minBounce = i4205[5]
  i4204.maxBounce = i4205[6]
  return i4204
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i4206 = root || request.c( 'UnityEngine.JointDrive' )
  var i4207 = data
  i4206.m_PositionSpring = i4207[0]
  i4206.m_PositionDamper = i4207[1]
  i4206.m_MaximumForce = i4207[2]
  i4206.m_UseAcceleration = i4207[3]
  return i4206
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i4208 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i4209 = data
  i4208.m_Spring = i4209[0]
  i4208.m_Damper = i4209[1]
  return i4208
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i4210 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i4211 = data
  i4210.m_Limit = i4211[0]
  i4210.m_Bounciness = i4211[1]
  i4210.m_ContactDistance = i4211[2]
  return i4210
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i4212 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i4213 = data
  i4212.m_ExtremumSlip = i4213[0]
  i4212.m_ExtremumValue = i4213[1]
  i4212.m_AsymptoteSlip = i4213[2]
  i4212.m_AsymptoteValue = i4213[3]
  i4212.m_Stiffness = i4213[4]
  return i4212
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i4214 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i4215 = data
  i4214.m_LowerAngle = i4215[0]
  i4214.m_UpperAngle = i4215[1]
  return i4214
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i4216 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i4217 = data
  i4216.m_MotorSpeed = i4217[0]
  i4216.m_MaximumMotorTorque = i4217[1]
  return i4216
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i4218 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i4219 = data
  i4218.m_DampingRatio = i4219[0]
  i4218.m_Frequency = i4219[1]
  i4218.m_Angle = i4219[2]
  return i4218
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i4220 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i4221 = data
  i4220.m_LowerTranslation = i4221[0]
  i4220.m_UpperTranslation = i4221[1]
  return i4220
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i4222 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i4223 = data
  i4222.name = i4223[0]
  i4222.halfPrecision = !!i4223[1]
  i4222.useSimplification = !!i4223[2]
  i4222.useUInt32IndexFormat = !!i4223[3]
  i4222.vertexCount = i4223[4]
  i4222.aabb = i4223[5]
  var i4225 = i4223[6]
  var i4224 = []
  for(var i = 0; i < i4225.length; i += 1) {
    i4224.push( !!i4225[i + 0] );
  }
  i4222.streams = i4224
  i4222.vertices = i4223[7]
  var i4227 = i4223[8]
  var i4226 = []
  for(var i = 0; i < i4227.length; i += 1) {
    i4226.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i4227[i + 0]) );
  }
  i4222.subMeshes = i4226
  var i4229 = i4223[9]
  var i4228 = []
  for(var i = 0; i < i4229.length; i += 16) {
    i4228.push( new pc.Mat4().setData(i4229[i + 0], i4229[i + 1], i4229[i + 2], i4229[i + 3],  i4229[i + 4], i4229[i + 5], i4229[i + 6], i4229[i + 7],  i4229[i + 8], i4229[i + 9], i4229[i + 10], i4229[i + 11],  i4229[i + 12], i4229[i + 13], i4229[i + 14], i4229[i + 15]) );
  }
  i4222.bindposes = i4228
  var i4231 = i4223[10]
  var i4230 = []
  for(var i = 0; i < i4231.length; i += 1) {
    i4230.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i4231[i + 0]) );
  }
  i4222.blendShapes = i4230
  return i4222
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i4236 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i4237 = data
  i4236.triangles = i4237[0]
  return i4236
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i4242 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i4243 = data
  i4242.name = i4243[0]
  var i4245 = i4243[1]
  var i4244 = []
  for(var i = 0; i < i4245.length; i += 1) {
    i4244.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i4245[i + 0]) );
  }
  i4242.frames = i4244
  return i4242
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i4246 = root || new pc.UnityMaterial()
  var i4247 = data
  i4246.name = i4247[0]
  request.r(i4247[1], i4247[2], 0, i4246, 'shader')
  i4246.renderQueue = i4247[3]
  i4246.enableInstancing = !!i4247[4]
  var i4249 = i4247[5]
  var i4248 = []
  for(var i = 0; i < i4249.length; i += 1) {
    i4248.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i4249[i + 0]) );
  }
  i4246.floatParameters = i4248
  var i4251 = i4247[6]
  var i4250 = []
  for(var i = 0; i < i4251.length; i += 1) {
    i4250.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i4251[i + 0]) );
  }
  i4246.colorParameters = i4250
  var i4253 = i4247[7]
  var i4252 = []
  for(var i = 0; i < i4253.length; i += 1) {
    i4252.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i4253[i + 0]) );
  }
  i4246.vectorParameters = i4252
  var i4255 = i4247[8]
  var i4254 = []
  for(var i = 0; i < i4255.length; i += 1) {
    i4254.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i4255[i + 0]) );
  }
  i4246.textureParameters = i4254
  var i4257 = i4247[9]
  var i4256 = []
  for(var i = 0; i < i4257.length; i += 1) {
    i4256.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i4257[i + 0]) );
  }
  i4246.materialFlags = i4256
  return i4246
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i4260 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i4261 = data
  i4260.name = i4261[0]
  i4260.value = i4261[1]
  return i4260
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i4264 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i4265 = data
  i4264.name = i4265[0]
  i4264.value = new pc.Color(i4265[1], i4265[2], i4265[3], i4265[4])
  return i4264
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i4268 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i4269 = data
  i4268.name = i4269[0]
  i4268.value = new pc.Vec4( i4269[1], i4269[2], i4269[3], i4269[4] )
  return i4268
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i4272 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i4273 = data
  i4272.name = i4273[0]
  request.r(i4273[1], i4273[2], 0, i4272, 'value')
  return i4272
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i4276 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i4277 = data
  i4276.name = i4277[0]
  i4276.enabled = !!i4277[1]
  return i4276
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i4278 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i4279 = data
  i4278.name = i4279[0]
  i4278.width = i4279[1]
  i4278.height = i4279[2]
  i4278.mipmapCount = i4279[3]
  i4278.anisoLevel = i4279[4]
  i4278.filterMode = i4279[5]
  i4278.hdr = !!i4279[6]
  i4278.format = i4279[7]
  i4278.wrapMode = i4279[8]
  i4278.alphaIsTransparency = !!i4279[9]
  i4278.alphaSource = i4279[10]
  i4278.graphicsFormat = i4279[11]
  i4278.sRGBTexture = !!i4279[12]
  i4278.desiredColorSpace = i4279[13]
  i4278.wrapU = i4279[14]
  i4278.wrapV = i4279[15]
  return i4278
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i4280 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i4281 = data
  i4280.position = new pc.Vec3( i4281[0], i4281[1], i4281[2] )
  i4280.scale = new pc.Vec3( i4281[3], i4281[4], i4281[5] )
  i4280.rotation = new pc.Quat(i4281[6], i4281[7], i4281[8], i4281[9])
  return i4280
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Rigidbody"] = function (request, data, root) {
  var i4282 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Rigidbody' )
  var i4283 = data
  i4282.mass = i4283[0]
  i4282.drag = i4283[1]
  i4282.angularDrag = i4283[2]
  i4282.useGravity = !!i4283[3]
  i4282.isKinematic = !!i4283[4]
  i4282.constraints = i4283[5]
  i4282.maxAngularVelocity = i4283[6]
  i4282.collisionDetectionMode = i4283[7]
  i4282.interpolation = i4283[8]
  return i4282
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CapsuleCollider"] = function (request, data, root) {
  var i4284 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CapsuleCollider' )
  var i4285 = data
  i4284.center = new pc.Vec3( i4285[0], i4285[1], i4285[2] )
  i4284.radius = i4285[3]
  i4284.height = i4285[4]
  i4284.direction = i4285[5]
  i4284.enabled = !!i4285[6]
  i4284.isTrigger = !!i4285[7]
  request.r(i4285[8], i4285[9], 0, i4284, 'material')
  return i4284
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i4286 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i4287 = data
  request.r(i4287[0], i4287[1], 0, i4286, 'animatorController')
  request.r(i4287[2], i4287[3], 0, i4286, 'avatar')
  i4286.updateMode = i4287[4]
  i4286.hasTransformHierarchy = !!i4287[5]
  i4286.applyRootMotion = !!i4287[6]
  var i4289 = i4287[7]
  var i4288 = []
  for(var i = 0; i < i4289.length; i += 2) {
  request.r(i4289[i + 0], i4289[i + 1], 2, i4288, '')
  }
  i4286.humanBones = i4288
  i4286.enabled = !!i4287[8]
  return i4286
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i4292 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i4293 = data
  i4292.name = i4293[0]
  i4292.tagId = i4293[1]
  i4292.enabled = !!i4293[2]
  i4292.isStatic = !!i4293[3]
  i4292.layer = i4293[4]
  return i4292
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i4294 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i4295 = data
  request.r(i4295[0], i4295[1], 0, i4294, 'sharedMesh')
  var i4297 = i4295[2]
  var i4296 = []
  for(var i = 0; i < i4297.length; i += 2) {
  request.r(i4297[i + 0], i4297[i + 1], 2, i4296, '')
  }
  i4294.bones = i4296
  i4294.updateWhenOffscreen = !!i4295[3]
  i4294.localBounds = i4295[4]
  request.r(i4295[5], i4295[6], 0, i4294, 'rootBone')
  var i4299 = i4295[7]
  var i4298 = []
  for(var i = 0; i < i4299.length; i += 1) {
    i4298.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i4299[i + 0]) );
  }
  i4294.blendShapesWeights = i4298
  i4294.enabled = !!i4295[8]
  request.r(i4295[9], i4295[10], 0, i4294, 'sharedMaterial')
  var i4301 = i4295[11]
  var i4300 = []
  for(var i = 0; i < i4301.length; i += 2) {
  request.r(i4301[i + 0], i4301[i + 1], 2, i4300, '')
  }
  i4294.sharedMaterials = i4300
  i4294.receiveShadows = !!i4295[12]
  i4294.shadowCastingMode = i4295[13]
  i4294.sortingLayerID = i4295[14]
  i4294.sortingOrder = i4295[15]
  i4294.lightmapIndex = i4295[16]
  i4294.lightmapSceneIndex = i4295[17]
  i4294.lightmapScaleOffset = new pc.Vec4( i4295[18], i4295[19], i4295[20], i4295[21] )
  i4294.lightProbeUsage = i4295[22]
  i4294.reflectionProbeUsage = i4295[23]
  return i4294
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i4304 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i4305 = data
  i4304.weight = i4305[0]
  return i4304
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i4308 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i4309 = data
  i4308.pivot = new pc.Vec2( i4309[0], i4309[1] )
  i4308.anchorMin = new pc.Vec2( i4309[2], i4309[3] )
  i4308.anchorMax = new pc.Vec2( i4309[4], i4309[5] )
  i4308.sizeDelta = new pc.Vec2( i4309[6], i4309[7] )
  i4308.anchoredPosition3D = new pc.Vec3( i4309[8], i4309[9], i4309[10] )
  i4308.rotation = new pc.Quat(i4309[11], i4309[12], i4309[13], i4309[14])
  i4308.scale = new pc.Vec3( i4309[15], i4309[16], i4309[17] )
  return i4308
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i4310 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i4311 = data
  request.r(i4311[0], i4311[1], 0, i4310, 'additionalVertexStreams')
  i4310.enabled = !!i4311[2]
  request.r(i4311[3], i4311[4], 0, i4310, 'sharedMaterial')
  var i4313 = i4311[5]
  var i4312 = []
  for(var i = 0; i < i4313.length; i += 2) {
  request.r(i4313[i + 0], i4313[i + 1], 2, i4312, '')
  }
  i4310.sharedMaterials = i4312
  i4310.receiveShadows = !!i4311[6]
  i4310.shadowCastingMode = i4311[7]
  i4310.sortingLayerID = i4311[8]
  i4310.sortingOrder = i4311[9]
  i4310.lightmapIndex = i4311[10]
  i4310.lightmapSceneIndex = i4311[11]
  i4310.lightmapScaleOffset = new pc.Vec4( i4311[12], i4311[13], i4311[14], i4311[15] )
  i4310.lightProbeUsage = i4311[16]
  i4310.reflectionProbeUsage = i4311[17]
  return i4310
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i4314 = root || request.c( 'TMPro.TextMeshPro' )
  var i4315 = data
  i4314._SortingLayer = i4315[0]
  i4314._SortingLayerID = i4315[1]
  i4314._SortingOrder = i4315[2]
  i4314.m_hasFontAssetChanged = !!i4315[3]
  request.r(i4315[4], i4315[5], 0, i4314, 'm_renderer')
  i4314.m_maskType = i4315[6]
  i4314.m_text = i4315[7]
  i4314.m_isRightToLeft = !!i4315[8]
  request.r(i4315[9], i4315[10], 0, i4314, 'm_fontAsset')
  request.r(i4315[11], i4315[12], 0, i4314, 'm_sharedMaterial')
  var i4317 = i4315[13]
  var i4316 = []
  for(var i = 0; i < i4317.length; i += 2) {
  request.r(i4317[i + 0], i4317[i + 1], 2, i4316, '')
  }
  i4314.m_fontSharedMaterials = i4316
  request.r(i4315[14], i4315[15], 0, i4314, 'm_fontMaterial')
  var i4319 = i4315[16]
  var i4318 = []
  for(var i = 0; i < i4319.length; i += 2) {
  request.r(i4319[i + 0], i4319[i + 1], 2, i4318, '')
  }
  i4314.m_fontMaterials = i4318
  i4314.m_fontColor32 = UnityEngine.Color32.ConstructColor(i4315[17], i4315[18], i4315[19], i4315[20])
  i4314.m_fontColor = new pc.Color(i4315[21], i4315[22], i4315[23], i4315[24])
  i4314.m_enableVertexGradient = !!i4315[25]
  i4314.m_colorMode = i4315[26]
  i4314.m_fontColorGradient = request.d('TMPro.VertexGradient', i4315[27], i4314.m_fontColorGradient)
  request.r(i4315[28], i4315[29], 0, i4314, 'm_fontColorGradientPreset')
  request.r(i4315[30], i4315[31], 0, i4314, 'm_spriteAsset')
  i4314.m_tintAllSprites = !!i4315[32]
  request.r(i4315[33], i4315[34], 0, i4314, 'm_StyleSheet')
  i4314.m_TextStyleHashCode = i4315[35]
  i4314.m_overrideHtmlColors = !!i4315[36]
  i4314.m_faceColor = UnityEngine.Color32.ConstructColor(i4315[37], i4315[38], i4315[39], i4315[40])
  i4314.m_fontSize = i4315[41]
  i4314.m_fontSizeBase = i4315[42]
  i4314.m_fontWeight = i4315[43]
  i4314.m_enableAutoSizing = !!i4315[44]
  i4314.m_fontSizeMin = i4315[45]
  i4314.m_fontSizeMax = i4315[46]
  i4314.m_fontStyle = i4315[47]
  i4314.m_HorizontalAlignment = i4315[48]
  i4314.m_VerticalAlignment = i4315[49]
  i4314.m_textAlignment = i4315[50]
  i4314.m_characterSpacing = i4315[51]
  i4314.m_characterHorizontalScale = i4315[52]
  i4314.m_wordSpacing = i4315[53]
  i4314.m_lineSpacing = i4315[54]
  i4314.m_lineSpacingMax = i4315[55]
  i4314.m_paragraphSpacing = i4315[56]
  i4314.m_charWidthMaxAdj = i4315[57]
  i4314.m_TextWrappingMode = i4315[58]
  i4314.m_wordWrappingRatios = i4315[59]
  i4314.m_overflowMode = i4315[60]
  request.r(i4315[61], i4315[62], 0, i4314, 'm_linkedTextComponent')
  request.r(i4315[63], i4315[64], 0, i4314, 'parentLinkedComponent')
  i4314.m_enableKerning = !!i4315[65]
  var i4321 = i4315[66]
  var i4320 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i4321.length; i += 1) {
    i4320.add(i4321[i + 0]);
  }
  i4314.m_ActiveFontFeatures = i4320
  i4314.m_enableExtraPadding = !!i4315[67]
  i4314.checkPaddingRequired = !!i4315[68]
  i4314.m_isRichText = !!i4315[69]
  i4314.m_parseCtrlCharacters = !!i4315[70]
  i4314.m_isOrthographic = !!i4315[71]
  i4314.m_isCullingEnabled = !!i4315[72]
  i4314.m_horizontalMapping = i4315[73]
  i4314.m_verticalMapping = i4315[74]
  i4314.m_uvLineOffset = i4315[75]
  i4314.m_geometrySortingOrder = i4315[76]
  i4314.m_IsTextObjectScaleStatic = !!i4315[77]
  i4314.m_VertexBufferAutoSizeReduction = !!i4315[78]
  i4314.m_useMaxVisibleDescender = !!i4315[79]
  i4314.m_pageToDisplay = i4315[80]
  i4314.m_margin = new pc.Vec4( i4315[81], i4315[82], i4315[83], i4315[84] )
  i4314.m_isUsingLegacyAnimationComponent = !!i4315[85]
  i4314.m_isVolumetricText = !!i4315[86]
  request.r(i4315[87], i4315[88], 0, i4314, 'm_Material')
  i4314.m_EmojiFallbackSupport = !!i4315[89]
  i4314.m_Maskable = !!i4315[90]
  i4314.m_Color = new pc.Color(i4315[91], i4315[92], i4315[93], i4315[94])
  i4314.m_RaycastTarget = !!i4315[95]
  i4314.m_RaycastPadding = new pc.Vec4( i4315[96], i4315[97], i4315[98], i4315[99] )
  return i4314
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i4322 = root || request.c( 'TMPro.VertexGradient' )
  var i4323 = data
  i4322.topLeft = new pc.Color(i4323[0], i4323[1], i4323[2], i4323[3])
  i4322.topRight = new pc.Color(i4323[4], i4323[5], i4323[6], i4323[7])
  i4322.bottomLeft = new pc.Color(i4323[8], i4323[9], i4323[10], i4323[11])
  i4322.bottomRight = new pc.Color(i4323[12], i4323[13], i4323[14], i4323[15])
  return i4322
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.TrailRenderer"] = function (request, data, root) {
  var i4326 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.TrailRenderer' )
  var i4327 = data
  var i4329 = i4327[0]
  var i4328 = []
  for(var i = 0; i < i4329.length; i += 3) {
    i4328.push( new pc.Vec3( i4329[i + 0], i4329[i + 1], i4329[i + 2] ) );
  }
  i4326.positions = i4328
  i4326.positionCount = i4327[1]
  i4326.time = i4327[2]
  i4326.startWidth = i4327[3]
  i4326.endWidth = i4327[4]
  i4326.widthMultiplier = i4327[5]
  i4326.autodestruct = !!i4327[6]
  i4326.emitting = !!i4327[7]
  i4326.numCornerVertices = i4327[8]
  i4326.numCapVertices = i4327[9]
  i4326.minVertexDistance = i4327[10]
  i4326.colorGradient = i4327[11] ? new pc.ColorGradient(i4327[11][0], i4327[11][1], i4327[11][2]) : null
  i4326.startColor = new pc.Color(i4327[12], i4327[13], i4327[14], i4327[15])
  i4326.endColor = new pc.Color(i4327[16], i4327[17], i4327[18], i4327[19])
  i4326.generateLightingData = !!i4327[20]
  i4326.textureMode = i4327[21]
  i4326.alignment = i4327[22]
  i4326.widthCurve = new pc.AnimationCurve( { keys_flow: i4327[23] } )
  i4326.enabled = !!i4327[24]
  request.r(i4327[25], i4327[26], 0, i4326, 'sharedMaterial')
  var i4331 = i4327[27]
  var i4330 = []
  for(var i = 0; i < i4331.length; i += 2) {
  request.r(i4331[i + 0], i4331[i + 1], 2, i4330, '')
  }
  i4326.sharedMaterials = i4330
  i4326.receiveShadows = !!i4327[28]
  i4326.shadowCastingMode = i4327[29]
  i4326.sortingLayerID = i4327[30]
  i4326.sortingOrder = i4327[31]
  i4326.lightmapIndex = i4327[32]
  i4326.lightmapSceneIndex = i4327[33]
  i4326.lightmapScaleOffset = new pc.Vec4( i4327[34], i4327[35], i4327[36], i4327[37] )
  i4326.lightProbeUsage = i4327[38]
  i4326.reflectionProbeUsage = i4327[39]
  return i4326
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i4334 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i4335 = data
  i4334.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i4335[0], i4334.main)
  i4334.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i4335[1], i4334.colorBySpeed)
  i4334.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i4335[2], i4334.colorOverLifetime)
  i4334.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i4335[3], i4334.emission)
  i4334.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i4335[4], i4334.rotationBySpeed)
  i4334.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i4335[5], i4334.rotationOverLifetime)
  i4334.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i4335[6], i4334.shape)
  i4334.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i4335[7], i4334.sizeBySpeed)
  i4334.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i4335[8], i4334.sizeOverLifetime)
  i4334.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i4335[9], i4334.textureSheetAnimation)
  i4334.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i4335[10], i4334.velocityOverLifetime)
  i4334.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i4335[11], i4334.noise)
  i4334.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i4335[12], i4334.inheritVelocity)
  i4334.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i4335[13], i4334.forceOverLifetime)
  i4334.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i4335[14], i4334.limitVelocityOverLifetime)
  i4334.useAutoRandomSeed = !!i4335[15]
  i4334.randomSeed = i4335[16]
  return i4334
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i4336 = root || new pc.ParticleSystemMain()
  var i4337 = data
  i4336.duration = i4337[0]
  i4336.loop = !!i4337[1]
  i4336.prewarm = !!i4337[2]
  i4336.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[3], i4336.startDelay)
  i4336.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[4], i4336.startLifetime)
  i4336.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[5], i4336.startSpeed)
  i4336.startSize3D = !!i4337[6]
  i4336.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[7], i4336.startSizeX)
  i4336.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[8], i4336.startSizeY)
  i4336.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[9], i4336.startSizeZ)
  i4336.startRotation3D = !!i4337[10]
  i4336.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[11], i4336.startRotationX)
  i4336.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[12], i4336.startRotationY)
  i4336.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[13], i4336.startRotationZ)
  i4336.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i4337[14], i4336.startColor)
  i4336.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4337[15], i4336.gravityModifier)
  i4336.simulationSpace = i4337[16]
  request.r(i4337[17], i4337[18], 0, i4336, 'customSimulationSpace')
  i4336.simulationSpeed = i4337[19]
  i4336.useUnscaledTime = !!i4337[20]
  i4336.scalingMode = i4337[21]
  i4336.playOnAwake = !!i4337[22]
  i4336.maxParticles = i4337[23]
  i4336.emitterVelocityMode = i4337[24]
  i4336.stopAction = i4337[25]
  return i4336
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i4338 = root || new pc.MinMaxCurve()
  var i4339 = data
  i4338.mode = i4339[0]
  i4338.curveMin = new pc.AnimationCurve( { keys_flow: i4339[1] } )
  i4338.curveMax = new pc.AnimationCurve( { keys_flow: i4339[2] } )
  i4338.curveMultiplier = i4339[3]
  i4338.constantMin = i4339[4]
  i4338.constantMax = i4339[5]
  return i4338
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i4340 = root || new pc.MinMaxGradient()
  var i4341 = data
  i4340.mode = i4341[0]
  i4340.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i4341[1], i4340.gradientMin)
  i4340.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i4341[2], i4340.gradientMax)
  i4340.colorMin = new pc.Color(i4341[3], i4341[4], i4341[5], i4341[6])
  i4340.colorMax = new pc.Color(i4341[7], i4341[8], i4341[9], i4341[10])
  return i4340
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i4342 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i4343 = data
  i4342.mode = i4343[0]
  var i4345 = i4343[1]
  var i4344 = []
  for(var i = 0; i < i4345.length; i += 1) {
    i4344.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i4345[i + 0]) );
  }
  i4342.colorKeys = i4344
  var i4347 = i4343[2]
  var i4346 = []
  for(var i = 0; i < i4347.length; i += 1) {
    i4346.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i4347[i + 0]) );
  }
  i4342.alphaKeys = i4346
  return i4342
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i4348 = root || new pc.ParticleSystemColorBySpeed()
  var i4349 = data
  i4348.enabled = !!i4349[0]
  i4348.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i4349[1], i4348.color)
  i4348.range = new pc.Vec2( i4349[2], i4349[3] )
  return i4348
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i4352 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i4353 = data
  i4352.color = new pc.Color(i4353[0], i4353[1], i4353[2], i4353[3])
  i4352.time = i4353[4]
  return i4352
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i4356 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i4357 = data
  i4356.alpha = i4357[0]
  i4356.time = i4357[1]
  return i4356
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i4358 = root || new pc.ParticleSystemColorOverLifetime()
  var i4359 = data
  i4358.enabled = !!i4359[0]
  i4358.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i4359[1], i4358.color)
  return i4358
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i4360 = root || new pc.ParticleSystemEmitter()
  var i4361 = data
  i4360.enabled = !!i4361[0]
  i4360.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4361[1], i4360.rateOverTime)
  i4360.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4361[2], i4360.rateOverDistance)
  var i4363 = i4361[3]
  var i4362 = []
  for(var i = 0; i < i4363.length; i += 1) {
    i4362.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i4363[i + 0]) );
  }
  i4360.bursts = i4362
  return i4360
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i4366 = root || new pc.ParticleSystemBurst()
  var i4367 = data
  i4366.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4367[0], i4366.count)
  i4366.cycleCount = i4367[1]
  i4366.minCount = i4367[2]
  i4366.maxCount = i4367[3]
  i4366.repeatInterval = i4367[4]
  i4366.time = i4367[5]
  return i4366
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i4368 = root || new pc.ParticleSystemRotationBySpeed()
  var i4369 = data
  i4368.enabled = !!i4369[0]
  i4368.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4369[1], i4368.x)
  i4368.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4369[2], i4368.y)
  i4368.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4369[3], i4368.z)
  i4368.separateAxes = !!i4369[4]
  i4368.range = new pc.Vec2( i4369[5], i4369[6] )
  return i4368
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i4370 = root || new pc.ParticleSystemRotationOverLifetime()
  var i4371 = data
  i4370.enabled = !!i4371[0]
  i4370.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4371[1], i4370.x)
  i4370.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4371[2], i4370.y)
  i4370.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4371[3], i4370.z)
  i4370.separateAxes = !!i4371[4]
  return i4370
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i4372 = root || new pc.ParticleSystemShape()
  var i4373 = data
  i4372.enabled = !!i4373[0]
  i4372.shapeType = i4373[1]
  i4372.randomDirectionAmount = i4373[2]
  i4372.sphericalDirectionAmount = i4373[3]
  i4372.randomPositionAmount = i4373[4]
  i4372.alignToDirection = !!i4373[5]
  i4372.radius = i4373[6]
  i4372.radiusMode = i4373[7]
  i4372.radiusSpread = i4373[8]
  i4372.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4373[9], i4372.radiusSpeed)
  i4372.radiusThickness = i4373[10]
  i4372.angle = i4373[11]
  i4372.length = i4373[12]
  i4372.boxThickness = new pc.Vec3( i4373[13], i4373[14], i4373[15] )
  i4372.meshShapeType = i4373[16]
  request.r(i4373[17], i4373[18], 0, i4372, 'mesh')
  request.r(i4373[19], i4373[20], 0, i4372, 'meshRenderer')
  request.r(i4373[21], i4373[22], 0, i4372, 'skinnedMeshRenderer')
  i4372.useMeshMaterialIndex = !!i4373[23]
  i4372.meshMaterialIndex = i4373[24]
  i4372.useMeshColors = !!i4373[25]
  i4372.normalOffset = i4373[26]
  i4372.arc = i4373[27]
  i4372.arcMode = i4373[28]
  i4372.arcSpread = i4373[29]
  i4372.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4373[30], i4372.arcSpeed)
  i4372.donutRadius = i4373[31]
  i4372.position = new pc.Vec3( i4373[32], i4373[33], i4373[34] )
  i4372.rotation = new pc.Vec3( i4373[35], i4373[36], i4373[37] )
  i4372.scale = new pc.Vec3( i4373[38], i4373[39], i4373[40] )
  return i4372
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i4374 = root || new pc.ParticleSystemSizeBySpeed()
  var i4375 = data
  i4374.enabled = !!i4375[0]
  i4374.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4375[1], i4374.x)
  i4374.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4375[2], i4374.y)
  i4374.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4375[3], i4374.z)
  i4374.separateAxes = !!i4375[4]
  i4374.range = new pc.Vec2( i4375[5], i4375[6] )
  return i4374
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i4376 = root || new pc.ParticleSystemSizeOverLifetime()
  var i4377 = data
  i4376.enabled = !!i4377[0]
  i4376.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4377[1], i4376.x)
  i4376.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4377[2], i4376.y)
  i4376.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4377[3], i4376.z)
  i4376.separateAxes = !!i4377[4]
  return i4376
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i4378 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i4379 = data
  i4378.enabled = !!i4379[0]
  i4378.mode = i4379[1]
  i4378.animation = i4379[2]
  i4378.numTilesX = i4379[3]
  i4378.numTilesY = i4379[4]
  i4378.useRandomRow = !!i4379[5]
  i4378.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4379[6], i4378.frameOverTime)
  i4378.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4379[7], i4378.startFrame)
  i4378.cycleCount = i4379[8]
  i4378.rowIndex = i4379[9]
  i4378.flipU = i4379[10]
  i4378.flipV = i4379[11]
  i4378.spriteCount = i4379[12]
  var i4381 = i4379[13]
  var i4380 = []
  for(var i = 0; i < i4381.length; i += 2) {
  request.r(i4381[i + 0], i4381[i + 1], 2, i4380, '')
  }
  i4378.sprites = i4380
  return i4378
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i4384 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i4385 = data
  i4384.enabled = !!i4385[0]
  i4384.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[1], i4384.x)
  i4384.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[2], i4384.y)
  i4384.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[3], i4384.z)
  i4384.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[4], i4384.radial)
  i4384.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[5], i4384.speedModifier)
  i4384.space = i4385[6]
  i4384.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[7], i4384.orbitalX)
  i4384.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[8], i4384.orbitalY)
  i4384.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[9], i4384.orbitalZ)
  i4384.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[10], i4384.orbitalOffsetX)
  i4384.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[11], i4384.orbitalOffsetY)
  i4384.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4385[12], i4384.orbitalOffsetZ)
  return i4384
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i4386 = root || new pc.ParticleSystemNoise()
  var i4387 = data
  i4386.enabled = !!i4387[0]
  i4386.separateAxes = !!i4387[1]
  i4386.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[2], i4386.strengthX)
  i4386.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[3], i4386.strengthY)
  i4386.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[4], i4386.strengthZ)
  i4386.frequency = i4387[5]
  i4386.damping = !!i4387[6]
  i4386.octaveCount = i4387[7]
  i4386.octaveMultiplier = i4387[8]
  i4386.octaveScale = i4387[9]
  i4386.quality = i4387[10]
  i4386.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[11], i4386.scrollSpeed)
  i4386.scrollSpeedMultiplier = i4387[12]
  i4386.remapEnabled = !!i4387[13]
  i4386.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[14], i4386.remapX)
  i4386.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[15], i4386.remapY)
  i4386.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[16], i4386.remapZ)
  i4386.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[17], i4386.positionAmount)
  i4386.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[18], i4386.rotationAmount)
  i4386.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4387[19], i4386.sizeAmount)
  return i4386
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i4388 = root || new pc.ParticleSystemInheritVelocity()
  var i4389 = data
  i4388.enabled = !!i4389[0]
  i4388.mode = i4389[1]
  i4388.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4389[2], i4388.curve)
  return i4388
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i4390 = root || new pc.ParticleSystemForceOverLifetime()
  var i4391 = data
  i4390.enabled = !!i4391[0]
  i4390.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4391[1], i4390.x)
  i4390.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4391[2], i4390.y)
  i4390.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4391[3], i4390.z)
  i4390.space = i4391[4]
  i4390.randomized = !!i4391[5]
  return i4390
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i4392 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i4393 = data
  i4392.enabled = !!i4393[0]
  i4392.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4393[1], i4392.limit)
  i4392.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4393[2], i4392.limitX)
  i4392.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4393[3], i4392.limitY)
  i4392.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4393[4], i4392.limitZ)
  i4392.dampen = i4393[5]
  i4392.separateAxes = !!i4393[6]
  i4392.space = i4393[7]
  i4392.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i4393[8], i4392.drag)
  i4392.multiplyDragByParticleSize = !!i4393[9]
  i4392.multiplyDragByParticleVelocity = !!i4393[10]
  return i4392
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i4394 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i4395 = data
  request.r(i4395[0], i4395[1], 0, i4394, 'mesh')
  i4394.meshCount = i4395[2]
  i4394.activeVertexStreamsCount = i4395[3]
  i4394.alignment = i4395[4]
  i4394.renderMode = i4395[5]
  i4394.sortMode = i4395[6]
  i4394.lengthScale = i4395[7]
  i4394.velocityScale = i4395[8]
  i4394.cameraVelocityScale = i4395[9]
  i4394.normalDirection = i4395[10]
  i4394.sortingFudge = i4395[11]
  i4394.minParticleSize = i4395[12]
  i4394.maxParticleSize = i4395[13]
  i4394.pivot = new pc.Vec3( i4395[14], i4395[15], i4395[16] )
  request.r(i4395[17], i4395[18], 0, i4394, 'trailMaterial')
  i4394.applyActiveColorSpace = !!i4395[19]
  i4394.enabled = !!i4395[20]
  request.r(i4395[21], i4395[22], 0, i4394, 'sharedMaterial')
  var i4397 = i4395[23]
  var i4396 = []
  for(var i = 0; i < i4397.length; i += 2) {
  request.r(i4397[i + 0], i4397[i + 1], 2, i4396, '')
  }
  i4394.sharedMaterials = i4396
  i4394.receiveShadows = !!i4395[24]
  i4394.shadowCastingMode = i4395[25]
  i4394.sortingLayerID = i4395[26]
  i4394.sortingOrder = i4395[27]
  i4394.lightmapIndex = i4395[28]
  i4394.lightmapSceneIndex = i4395[29]
  i4394.lightmapScaleOffset = new pc.Vec4( i4395[30], i4395[31], i4395[32], i4395[33] )
  i4394.lightProbeUsage = i4395[34]
  i4394.reflectionProbeUsage = i4395[35]
  return i4394
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i4398 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i4399 = data
  request.r(i4399[0], i4399[1], 0, i4398, 'sharedMesh')
  return i4398
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i4400 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i4401 = data
  i4400.center = new pc.Vec3( i4401[0], i4401[1], i4401[2] )
  i4400.size = new pc.Vec3( i4401[3], i4401[4], i4401[5] )
  i4400.enabled = !!i4401[6]
  i4400.isTrigger = !!i4401[7]
  request.r(i4401[8], i4401[9], 0, i4400, 'material')
  return i4400
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SphereCollider"] = function (request, data, root) {
  var i4402 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SphereCollider' )
  var i4403 = data
  i4402.center = new pc.Vec3( i4403[0], i4403[1], i4403[2] )
  i4402.radius = i4403[3]
  i4402.enabled = !!i4403[4]
  i4402.isTrigger = !!i4403[5]
  request.r(i4403[6], i4403[7], 0, i4402, 'material')
  return i4402
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i4404 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i4405 = data
  i4404.planeDistance = i4405[0]
  i4404.referencePixelsPerUnit = i4405[1]
  i4404.isFallbackOverlay = !!i4405[2]
  i4404.renderMode = i4405[3]
  i4404.renderOrder = i4405[4]
  i4404.sortingLayerName = i4405[5]
  i4404.sortingOrder = i4405[6]
  i4404.scaleFactor = i4405[7]
  request.r(i4405[8], i4405[9], 0, i4404, 'worldCamera')
  i4404.overrideSorting = !!i4405[10]
  i4404.pixelPerfect = !!i4405[11]
  i4404.targetDisplay = i4405[12]
  i4404.overridePixelPerfect = !!i4405[13]
  i4404.enabled = !!i4405[14]
  return i4404
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i4406 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i4407 = data
  i4406.m_UiScaleMode = i4407[0]
  i4406.m_ReferencePixelsPerUnit = i4407[1]
  i4406.m_ScaleFactor = i4407[2]
  i4406.m_ReferenceResolution = new pc.Vec2( i4407[3], i4407[4] )
  i4406.m_ScreenMatchMode = i4407[5]
  i4406.m_MatchWidthOrHeight = i4407[6]
  i4406.m_PhysicalUnit = i4407[7]
  i4406.m_FallbackScreenDPI = i4407[8]
  i4406.m_DefaultSpriteDPI = i4407[9]
  i4406.m_DynamicPixelsPerUnit = i4407[10]
  i4406.m_PresetInfoIsWorld = !!i4407[11]
  return i4406
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i4408 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i4409 = data
  i4408.m_IgnoreReversedGraphics = !!i4409[0]
  i4408.m_BlockingObjects = i4409[1]
  i4408.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i4409[2] )
  return i4408
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i4410 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i4411 = data
  i4410.cullTransparentMesh = !!i4411[0]
  return i4410
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i4412 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i4413 = data
  i4412.m_hasFontAssetChanged = !!i4413[0]
  request.r(i4413[1], i4413[2], 0, i4412, 'm_baseMaterial')
  i4412.m_maskOffset = new pc.Vec4( i4413[3], i4413[4], i4413[5], i4413[6] )
  i4412.m_text = i4413[7]
  i4412.m_isRightToLeft = !!i4413[8]
  request.r(i4413[9], i4413[10], 0, i4412, 'm_fontAsset')
  request.r(i4413[11], i4413[12], 0, i4412, 'm_sharedMaterial')
  var i4415 = i4413[13]
  var i4414 = []
  for(var i = 0; i < i4415.length; i += 2) {
  request.r(i4415[i + 0], i4415[i + 1], 2, i4414, '')
  }
  i4412.m_fontSharedMaterials = i4414
  request.r(i4413[14], i4413[15], 0, i4412, 'm_fontMaterial')
  var i4417 = i4413[16]
  var i4416 = []
  for(var i = 0; i < i4417.length; i += 2) {
  request.r(i4417[i + 0], i4417[i + 1], 2, i4416, '')
  }
  i4412.m_fontMaterials = i4416
  i4412.m_fontColor32 = UnityEngine.Color32.ConstructColor(i4413[17], i4413[18], i4413[19], i4413[20])
  i4412.m_fontColor = new pc.Color(i4413[21], i4413[22], i4413[23], i4413[24])
  i4412.m_enableVertexGradient = !!i4413[25]
  i4412.m_colorMode = i4413[26]
  i4412.m_fontColorGradient = request.d('TMPro.VertexGradient', i4413[27], i4412.m_fontColorGradient)
  request.r(i4413[28], i4413[29], 0, i4412, 'm_fontColorGradientPreset')
  request.r(i4413[30], i4413[31], 0, i4412, 'm_spriteAsset')
  i4412.m_tintAllSprites = !!i4413[32]
  request.r(i4413[33], i4413[34], 0, i4412, 'm_StyleSheet')
  i4412.m_TextStyleHashCode = i4413[35]
  i4412.m_overrideHtmlColors = !!i4413[36]
  i4412.m_faceColor = UnityEngine.Color32.ConstructColor(i4413[37], i4413[38], i4413[39], i4413[40])
  i4412.m_fontSize = i4413[41]
  i4412.m_fontSizeBase = i4413[42]
  i4412.m_fontWeight = i4413[43]
  i4412.m_enableAutoSizing = !!i4413[44]
  i4412.m_fontSizeMin = i4413[45]
  i4412.m_fontSizeMax = i4413[46]
  i4412.m_fontStyle = i4413[47]
  i4412.m_HorizontalAlignment = i4413[48]
  i4412.m_VerticalAlignment = i4413[49]
  i4412.m_textAlignment = i4413[50]
  i4412.m_characterSpacing = i4413[51]
  i4412.m_characterHorizontalScale = i4413[52]
  i4412.m_wordSpacing = i4413[53]
  i4412.m_lineSpacing = i4413[54]
  i4412.m_lineSpacingMax = i4413[55]
  i4412.m_paragraphSpacing = i4413[56]
  i4412.m_charWidthMaxAdj = i4413[57]
  i4412.m_TextWrappingMode = i4413[58]
  i4412.m_wordWrappingRatios = i4413[59]
  i4412.m_overflowMode = i4413[60]
  request.r(i4413[61], i4413[62], 0, i4412, 'm_linkedTextComponent')
  request.r(i4413[63], i4413[64], 0, i4412, 'parentLinkedComponent')
  i4412.m_enableKerning = !!i4413[65]
  var i4419 = i4413[66]
  var i4418 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i4419.length; i += 1) {
    i4418.add(i4419[i + 0]);
  }
  i4412.m_ActiveFontFeatures = i4418
  i4412.m_enableExtraPadding = !!i4413[67]
  i4412.checkPaddingRequired = !!i4413[68]
  i4412.m_isRichText = !!i4413[69]
  i4412.m_parseCtrlCharacters = !!i4413[70]
  i4412.m_isOrthographic = !!i4413[71]
  i4412.m_isCullingEnabled = !!i4413[72]
  i4412.m_horizontalMapping = i4413[73]
  i4412.m_verticalMapping = i4413[74]
  i4412.m_uvLineOffset = i4413[75]
  i4412.m_geometrySortingOrder = i4413[76]
  i4412.m_IsTextObjectScaleStatic = !!i4413[77]
  i4412.m_VertexBufferAutoSizeReduction = !!i4413[78]
  i4412.m_useMaxVisibleDescender = !!i4413[79]
  i4412.m_pageToDisplay = i4413[80]
  i4412.m_margin = new pc.Vec4( i4413[81], i4413[82], i4413[83], i4413[84] )
  i4412.m_isUsingLegacyAnimationComponent = !!i4413[85]
  i4412.m_isVolumetricText = !!i4413[86]
  request.r(i4413[87], i4413[88], 0, i4412, 'm_Material')
  i4412.m_EmojiFallbackSupport = !!i4413[89]
  i4412.m_Maskable = !!i4413[90]
  i4412.m_Color = new pc.Color(i4413[91], i4413[92], i4413[93], i4413[94])
  i4412.m_RaycastTarget = !!i4413[95]
  i4412.m_RaycastPadding = new pc.Vec4( i4413[96], i4413[97], i4413[98], i4413[99] )
  return i4412
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i4420 = root || request.c( 'UnityEngine.UI.Image' )
  var i4421 = data
  request.r(i4421[0], i4421[1], 0, i4420, 'm_Sprite')
  i4420.m_Type = i4421[2]
  i4420.m_PreserveAspect = !!i4421[3]
  i4420.m_FillCenter = !!i4421[4]
  i4420.m_FillMethod = i4421[5]
  i4420.m_FillAmount = i4421[6]
  i4420.m_FillClockwise = !!i4421[7]
  i4420.m_FillOrigin = i4421[8]
  i4420.m_UseSpriteMesh = !!i4421[9]
  i4420.m_PixelsPerUnitMultiplier = i4421[10]
  request.r(i4421[11], i4421[12], 0, i4420, 'm_Material')
  i4420.m_Maskable = !!i4421[13]
  i4420.m_Color = new pc.Color(i4421[14], i4421[15], i4421[16], i4421[17])
  i4420.m_RaycastTarget = !!i4421[18]
  i4420.m_RaycastPadding = new pc.Vec4( i4421[19], i4421[20], i4421[21], i4421[22] )
  return i4420
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i4422 = root || request.c( 'UnityEngine.UI.Button' )
  var i4423 = data
  i4422.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i4423[0], i4422.m_OnClick)
  i4422.m_Navigation = request.d('UnityEngine.UI.Navigation', i4423[1], i4422.m_Navigation)
  i4422.m_Transition = i4423[2]
  i4422.m_Colors = request.d('UnityEngine.UI.ColorBlock', i4423[3], i4422.m_Colors)
  i4422.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i4423[4], i4422.m_SpriteState)
  i4422.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i4423[5], i4422.m_AnimationTriggers)
  i4422.m_Interactable = !!i4423[6]
  request.r(i4423[7], i4423[8], 0, i4422, 'm_TargetGraphic')
  return i4422
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i4424 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i4425 = data
  i4424.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4425[0], i4424.m_PersistentCalls)
  return i4424
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i4426 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i4427 = data
  var i4429 = i4427[0]
  var i4428 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i4429.length; i += 1) {
    i4428.add(request.d('UnityEngine.Events.PersistentCall', i4429[i + 0]));
  }
  i4426.m_Calls = i4428
  return i4426
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i4432 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i4433 = data
  request.r(i4433[0], i4433[1], 0, i4432, 'm_Target')
  i4432.m_TargetAssemblyTypeName = i4433[2]
  i4432.m_MethodName = i4433[3]
  i4432.m_Mode = i4433[4]
  i4432.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i4433[5], i4432.m_Arguments)
  i4432.m_CallState = i4433[6]
  return i4432
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i4434 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i4435 = data
  i4434.m_Mode = i4435[0]
  i4434.m_WrapAround = !!i4435[1]
  request.r(i4435[2], i4435[3], 0, i4434, 'm_SelectOnUp')
  request.r(i4435[4], i4435[5], 0, i4434, 'm_SelectOnDown')
  request.r(i4435[6], i4435[7], 0, i4434, 'm_SelectOnLeft')
  request.r(i4435[8], i4435[9], 0, i4434, 'm_SelectOnRight')
  return i4434
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i4436 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i4437 = data
  i4436.m_NormalColor = new pc.Color(i4437[0], i4437[1], i4437[2], i4437[3])
  i4436.m_HighlightedColor = new pc.Color(i4437[4], i4437[5], i4437[6], i4437[7])
  i4436.m_PressedColor = new pc.Color(i4437[8], i4437[9], i4437[10], i4437[11])
  i4436.m_SelectedColor = new pc.Color(i4437[12], i4437[13], i4437[14], i4437[15])
  i4436.m_DisabledColor = new pc.Color(i4437[16], i4437[17], i4437[18], i4437[19])
  i4436.m_ColorMultiplier = i4437[20]
  i4436.m_FadeDuration = i4437[21]
  return i4436
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i4438 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i4439 = data
  request.r(i4439[0], i4439[1], 0, i4438, 'm_HighlightedSprite')
  request.r(i4439[2], i4439[3], 0, i4438, 'm_PressedSprite')
  request.r(i4439[4], i4439[5], 0, i4438, 'm_SelectedSprite')
  request.r(i4439[6], i4439[7], 0, i4438, 'm_DisabledSprite')
  return i4438
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i4440 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i4441 = data
  i4440.m_NormalTrigger = i4441[0]
  i4440.m_HighlightedTrigger = i4441[1]
  i4440.m_PressedTrigger = i4441[2]
  i4440.m_SelectedTrigger = i4441[3]
  i4440.m_DisabledTrigger = i4441[4]
  return i4440
}

Deserializers["UnityEngine.UI.GridLayoutGroup"] = function (request, data, root) {
  var i4442 = root || request.c( 'UnityEngine.UI.GridLayoutGroup' )
  var i4443 = data
  i4442.m_StartCorner = i4443[0]
  i4442.m_StartAxis = i4443[1]
  i4442.m_CellSize = new pc.Vec2( i4443[2], i4443[3] )
  i4442.m_Spacing = new pc.Vec2( i4443[4], i4443[5] )
  i4442.m_Constraint = i4443[6]
  i4442.m_ConstraintCount = i4443[7]
  i4442.m_Padding = UnityEngine.RectOffset.FromPaddings(i4443[8], i4443[9], i4443[10], i4443[11])
  i4442.m_ChildAlignment = i4443[12]
  return i4442
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i4444 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i4445 = data
  i4444.m_Spacing = i4445[0]
  i4444.m_ChildForceExpandWidth = !!i4445[1]
  i4444.m_ChildForceExpandHeight = !!i4445[2]
  i4444.m_ChildControlWidth = !!i4445[3]
  i4444.m_ChildControlHeight = !!i4445[4]
  i4444.m_ChildScaleWidth = !!i4445[5]
  i4444.m_ChildScaleHeight = !!i4445[6]
  i4444.m_ReverseArrangement = !!i4445[7]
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

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i4448 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i4449 = data
  request.r(i4449[0], i4449[1], 0, i4448, 'm_Content')
  i4448.m_Horizontal = !!i4449[2]
  i4448.m_Vertical = !!i4449[3]
  i4448.m_MovementType = i4449[4]
  i4448.m_Elasticity = i4449[5]
  i4448.m_Inertia = !!i4449[6]
  i4448.m_DecelerationRate = i4449[7]
  i4448.m_ScrollSensitivity = i4449[8]
  request.r(i4449[9], i4449[10], 0, i4448, 'm_Viewport')
  request.r(i4449[11], i4449[12], 0, i4448, 'm_HorizontalScrollbar')
  request.r(i4449[13], i4449[14], 0, i4448, 'm_VerticalScrollbar')
  i4448.m_HorizontalScrollbarVisibility = i4449[15]
  i4448.m_VerticalScrollbarVisibility = i4449[16]
  i4448.m_HorizontalScrollbarSpacing = i4449[17]
  i4448.m_VerticalScrollbarSpacing = i4449[18]
  i4448.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i4449[19], i4448.m_OnValueChanged)
  return i4448
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i4450 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i4451 = data
  i4450.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4451[0], i4450.m_PersistentCalls)
  return i4450
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i4452 = root || request.c( 'UnityEngine.UI.Mask' )
  var i4453 = data
  i4452.m_ShowMaskGraphic = !!i4453[0]
  return i4452
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i4454 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i4455 = data
  request.r(i4455[0], i4455[1], 0, i4454, 'm_HandleRect')
  i4454.m_Direction = i4455[2]
  i4454.m_Value = i4455[3]
  i4454.m_Size = i4455[4]
  i4454.m_NumberOfSteps = i4455[5]
  i4454.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i4455[6], i4454.m_OnValueChanged)
  i4454.m_Navigation = request.d('UnityEngine.UI.Navigation', i4455[7], i4454.m_Navigation)
  i4454.m_Transition = i4455[8]
  i4454.m_Colors = request.d('UnityEngine.UI.ColorBlock', i4455[9], i4454.m_Colors)
  i4454.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i4455[10], i4454.m_SpriteState)
  i4454.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i4455[11], i4454.m_AnimationTriggers)
  i4454.m_Interactable = !!i4455[12]
  request.r(i4455[13], i4455[14], 0, i4454, 'm_TargetGraphic')
  return i4454
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i4456 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i4457 = data
  i4456.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i4457[0], i4456.m_PersistentCalls)
  return i4456
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i4458 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i4459 = data
  i4458.m_Alpha = i4459[0]
  i4458.m_Interactable = !!i4459[1]
  i4458.m_BlocksRaycasts = !!i4459[2]
  i4458.m_IgnoreParentGroups = !!i4459[3]
  i4458.enabled = !!i4459[4]
  return i4458
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i4460 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i4461 = data
  i4460.name = i4461[0]
  i4460.index = i4461[1]
  i4460.startup = !!i4461[2]
  return i4460
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i4462 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i4463 = data
  i4462.type = i4463[0]
  i4462.color = new pc.Color(i4463[1], i4463[2], i4463[3], i4463[4])
  i4462.cullingMask = i4463[5]
  i4462.intensity = i4463[6]
  i4462.range = i4463[7]
  i4462.spotAngle = i4463[8]
  i4462.shadows = i4463[9]
  i4462.shadowNormalBias = i4463[10]
  i4462.shadowBias = i4463[11]
  i4462.shadowStrength = i4463[12]
  i4462.shadowResolution = i4463[13]
  i4462.lightmapBakeType = i4463[14]
  i4462.renderMode = i4463[15]
  request.r(i4463[16], i4463[17], 0, i4462, 'cookie')
  i4462.cookieSize = i4463[18]
  i4462.shadowNearPlane = i4463[19]
  i4462.occlusionMaskChannel = i4463[20]
  i4462.isBaked = !!i4463[21]
  i4462.mixedLightingMode = i4463[22]
  i4462.enabled = !!i4463[23]
  return i4462
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i4464 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i4465 = data
  request.r(i4465[0], i4465[1], 0, i4464, 'clip')
  request.r(i4465[2], i4465[3], 0, i4464, 'outputAudioMixerGroup')
  i4464.playOnAwake = !!i4465[4]
  i4464.loop = !!i4465[5]
  i4464.time = i4465[6]
  i4464.volume = i4465[7]
  i4464.pitch = i4465[8]
  i4464.enabled = !!i4465[9]
  return i4464
}

Deserializers["PlayableSpatialAudio"] = function (request, data, root) {
  var i4466 = root || request.c( 'PlayableSpatialAudio' )
  var i4467 = data
  request.r(i4467[0], i4467[1], 0, i4466, 'listener')
  request.r(i4467[2], i4467[3], 0, i4466, 'source')
  i4466.volume = i4467[4]
  i4466.minDistance = i4467[5]
  i4466.maxDistance = i4467[6]
  i4466.linear = !!i4467[7]
  return i4466
}

Deserializers["StealEggGame"] = function (request, data, root) {
  var i4468 = root || request.c( 'StealEggGame' )
  var i4469 = data
  var i4471 = i4469[0]
  var i4470 = []
  for(var i = 0; i < i4471.length; i += 1) {
    i4470.push( request.d('StealEggGame+PetInfo', i4471[i + 0]) );
  }
  i4468.petCatalog = i4470
  var i4473 = i4469[1]
  var i4472 = []
  for(var i = 0; i < i4473.length; i += 1) {
    i4472.push( request.d('StealEggGame+TrailInfo', i4473[i + 0]) );
  }
  i4468.trails = i4472
  var i4475 = i4469[2]
  var i4474 = []
  for(var i = 0; i < i4475.length; i += 1) {
    i4474.push( request.d('StealEggGame+BoostInfo', i4475[i + 0]) );
  }
  i4468.luckyEggRewards = i4474
  request.r(i4469[3], i4469[4], 0, i4468, 'playerHair')
  var i4477 = i4469[5]
  var i4476 = []
  for(var i = 0; i < i4477.length; i += 2) {
  request.r(i4477[i + 0], i4477[i + 1], 2, i4476, '')
  }
  i4468.outfitHairs = i4476
  var i4479 = i4469[6]
  var i4478 = []
  for(var i = 0; i < i4479.length; i += 2) {
  request.r(i4479[i + 0], i4479[i + 1], 2, i4478, '')
  }
  i4468.outfitFaces = i4478
  var i4481 = i4469[7]
  var i4480 = []
  for(var i = 0; i < i4481.length; i += 2) {
  request.r(i4481[i + 0], i4481[i + 1], 2, i4480, '')
  }
  i4468.outfitShirts = i4480
  var i4483 = i4469[8]
  var i4482 = []
  for(var i = 0; i < i4483.length; i += 2) {
  request.r(i4483[i + 0], i4483[i + 1], 2, i4482, '')
  }
  i4468.outfitPants = i4482
  var i4485 = i4469[9]
  var i4484 = []
  for(var i = 0; i < i4485.length; i += 2) {
  request.r(i4485[i + 0], i4485[i + 1], 2, i4484, '')
  }
  i4468.rarityMaterials = i4484
  var i4487 = i4469[10]
  var i4486 = []
  for(var i = 0; i < i4487.length; i += 2) {
  request.r(i4487[i + 0], i4487[i + 1], 2, i4486, '')
  }
  i4468.rarityWorldMaterials = i4486
  request.r(i4469[11], i4469[12], 0, i4468, 'rarityFont')
  var i4489 = i4469[13]
  var i4488 = []
  for(var i = 0; i < i4489.length; i += 2) {
  request.r(i4489[i + 0], i4489[i + 1], 2, i4488, '')
  }
  i4468.rarityFrames = i4488
  request.r(i4469[14], i4469[15], 0, i4468, 'batIcon')
  request.r(i4469[16], i4469[17], 0, i4468, 'nightIcon')
  request.r(i4469[18], i4469[19], 0, i4468, 'dayIcon')
  request.r(i4469[20], i4469[21], 0, i4468, 'trainBoostIcon')
  request.r(i4469[22], i4469[23], 0, i4468, 'incubateBoostIcon')
  request.r(i4469[24], i4469[25], 0, i4468, 'batPrefab')
  request.r(i4469[26], i4469[27], 0, i4468, 'luckyEggPrefab')
  request.r(i4469[28], i4469[29], 0, i4468, 'incubateTimerPrefab')
  request.r(i4469[30], i4469[31], 0, i4468, 'floatingTextPrefab')
  request.r(i4469[32], i4469[33], 0, i4468, 'npcTemplate')
  request.r(i4469[34], i4469[35], 0, i4468, 'footstepSound')
  request.r(i4469[36], i4469[37], 0, i4468, 'clickSound')
  request.r(i4469[38], i4469[39], 0, i4468, 'closeSound')
  request.r(i4469[40], i4469[41], 0, i4468, 'rewardSound')
  request.r(i4469[42], i4469[43], 0, i4468, 'upgradeSound')
  request.r(i4469[44], i4469[45], 0, i4468, 'trainSound')
  request.r(i4469[46], i4469[47], 0, i4468, 'equipSound')
  request.r(i4469[48], i4469[49], 0, i4468, 'fuseSound')
  request.r(i4469[50], i4469[51], 0, i4468, 'frogSound')
  request.r(i4469[52], i4469[53], 0, i4468, 'progressSound')
  request.r(i4469[54], i4469[55], 0, i4468, 'warningSound')
  request.r(i4469[56], i4469[57], 0, i4468, 'crackSound')
  request.r(i4469[58], i4469[59], 0, i4468, 'popupSound')
  i4468.coopPrices = i4469[60]
  i4468.coopModelByLevel = i4469[61]
  i4468.coopBaseSlots = i4469[62]
  i4468.treadmillPrices = i4469[63]
  i4468.treadmillTrainValues = i4469[64]
  i4468.priceMultiplier = i4469[65]
  i4468.dayDuration = i4469[66]
  i4468.nightDuration = i4469[67]
  i4468.nightIncubateMultiplier = i4469[68]
  i4468.dayLightIntensity = i4469[69]
  i4468.lightTransition = i4469[70]
  i4468.incomeMultiplierBySize = i4469[71]
  i4468.sellPriceMultiplier = i4469[72]
  i4468.luckyFrogFeedMultiplier = i4469[73]
  i4468.trainTick = i4469[74]
  i4468.hatchDuration = i4469[75]
  i4468.luckyEggOpenDuration = i4469[76]
  i4468.fuseDuration = i4469[77]
  i4468.npcCount = i4469[78]
  i4468.npcCoopSmallPets = i4469[79]
  i4468.npcCoopBigPetSize = i4469[80]
  i4468.npcMinSpeed = i4469[81]
  i4468.npcMaxSpeed = i4469[82]
  i4468.batCooldown = i4469[83]
  i4468.batForce = i4469[84]
  var i4491 = i4469[85]
  var i4490 = []
  for(var i = 0; i < i4491.length; i += 1) {
    i4490.push( request.d('StealEggGame+House', i4491[i + 0]) );
  }
  i4468.houses = i4490
  request.r(i4469[86], i4469[87], 0, i4468, 'fuseMachine')
  request.r(i4469[88], i4469[89], 0, i4468, 'exchangeShop')
  request.r(i4469[90], i4469[91], 0, i4468, 'luckyFrog')
  request.r(i4469[92], i4469[93], 0, i4468, 'luckyEggSpawn')
  request.r(i4469[94], i4469[95], 0, i4468, 'luckyEggTarget')
  request.r(i4469[96], i4469[97], 0, i4468, 'teleportPoint')
  request.r(i4469[98], i4469[99], 0, i4468, 'lobbyCenter')
  request.r(i4469[100], i4469[101], 0, i4468, 'originalUI')
  i4468.lobbySize = new pc.Vec3( i4469[102], i4469[103], i4469[104] )
  request.r(i4469[105], i4469[106], 0, i4468, 'combatArea')
  request.r(i4469[107], i4469[108], 0, i4468, 'nightGraphic')
  request.r(i4469[109], i4469[110], 0, i4468, 'nightText')
  request.r(i4469[111], i4469[112], 0, i4468, 'sun')
  var i4493 = i4469[113]
  var i4492 = []
  for(var i = 0; i < i4493.length; i += 2) {
  request.r(i4493[i + 0], i4493[i + 1], 2, i4492, '')
  }
  i4468.npcModels = i4492
  var i4495 = i4469[114]
  var i4494 = []
  for(var i = 0; i < i4495.length; i += 1) {
    i4494.push( request.d('StealEggGame+Zone', i4495[i + 0]) );
  }
  i4468.zones = i4494
  request.r(i4469[115], i4469[116], 0, i4468, 'player')
  request.r(i4469[117], i4469[118], 0, i4468, 'home')
  request.r(i4469[119], i4469[120], 0, i4468, 'safePoint')
  request.r(i4469[121], i4469[122], 0, i4468, 'rightHandSlot')
  request.r(i4469[123], i4469[124], 0, i4468, 'playerCoopArea')
  request.r(i4469[125], i4469[126], 0, i4468, 'trainingPoint')
  request.r(i4469[127], i4469[128], 0, i4468, 'gameCamera')
  request.r(i4469[129], i4469[130], 0, i4468, 'playerAnimator')
  request.r(i4469[131], i4469[132], 0, i4468, 'ragdoll')
  request.r(i4469[133], i4469[134], 0, i4468, 'uiFont')
  request.r(i4469[135], i4469[136], 0, i4468, 'guideMaterial')
  request.r(i4469[137], i4469[138], 0, i4468, 'roundedSprite')
  request.r(i4469[139], i4469[140], 0, i4468, 'circleSprite')
  request.r(i4469[141], i4469[142], 0, i4468, 'moneyIcon')
  request.r(i4469[143], i4469[144], 0, i4468, 'speedIcon')
  request.r(i4469[145], i4469[146], 0, i4468, 'stealSound')
  request.r(i4469[147], i4469[148], 0, i4468, 'deliverSound')
  request.r(i4469[149], i4469[150], 0, i4468, 'hatchSound')
  request.r(i4469[151], i4469[152], 0, i4468, 'caughtSound')
  request.r(i4469[153], i4469[154], 0, i4468, 'eggBreakEffect')
  request.r(i4469[155], i4469[156], 0, i4468, 'sourceHud')
  i4468.capturesForEndCard = i4469[157]
  i4468.moveSpeed = i4469[158]
  i4468.incubationSeconds = i4469[159]
  i4468.jumpHeight = i4469[160]
  i4468.gravity = i4469[161]
  i4468.baseMoveSpeed = i4469[162]
  i4468.speedPowerMultiplier = i4469[163]
  i4468.trainingPowerPerTick = i4469[164]
  i4468.startingMoney = i4469[165]
  i4468.slowMode = !!i4469[166]
  i4468.hitWindup = i4469[167]
  i4468.knockdownDuration = i4469[168]
  i4468.getUpDuration = i4469[169]
  request.r(i4469[170], i4469[171], 0, i4468, 'guide')
  i4468.hudUI = request.d('StealEggGame+HudUI', i4469[172], i4468.hudUI)
  i4468.petsUI = request.d('StealEggGame+PetsPopupUI', i4469[173], i4468.petsUI)
  i4468.incubateUI = request.d('StealEggGame+IncubatePopupUI', i4469[174], i4468.incubateUI)
  i4468.inventoryUI = request.d('StealEggGame+InventoryUI', i4469[175], i4468.inventoryUI)
  i4468.rewardUI = request.d('StealEggGame+RewardUI', i4469[176], i4468.rewardUI)
  i4468.dialogUI = request.d('StealEggGame+DialogUI', i4469[177], i4468.dialogUI)
  request.r(i4469[178], i4469[179], 0, i4468, 'warningPanel')
  i4468.treadmillUI = request.d('StealEggGame+TreadmillPanelUI', i4469[180], i4468.treadmillUI)
  i4468.indexUI = request.d('StealEggGame+IndexUI', i4469[181], i4468.indexUI)
  i4468.settingsUI = request.d('StealEggGame+LockedPanelUI', i4469[182], i4468.settingsUI)
  i4468.coopUI = request.d('StealEggGame+LockedPanelUI', i4469[183], i4468.coopUI)
  i4468.fuseUI = request.d('StealEggGame+LockedPanelUI', i4469[184], i4468.fuseUI)
  i4468.frogUI = request.d('StealEggGame+LockedPanelUI', i4469[185], i4468.frogUI)
  i4468.shopUI = request.d('StealEggGame+LockedPanelUI', i4469[186], i4468.shopUI)
  i4468.trailUI = request.d('StealEggGame+LockedPanelUI', i4469[187], i4468.trailUI)
  var i4497 = i4469[188]
  var i4496 = []
  for(var i = 0; i < i4497.length; i += 2) {
  request.r(i4497[i + 0], i4497[i + 1], 2, i4496, '')
  }
  i4468.bossModels = i4496
  request.r(i4469[189], i4469[190], 0, i4468, 'leftEggGrip')
  request.r(i4469[191], i4469[192], 0, i4468, 'rightEggGrip')
  request.r(i4469[193], i4469[194], 0, i4468, 'jumpButton')
  request.r(i4469[195], i4469[196], 0, i4468, 'safeUI')
  request.r(i4469[197], i4469[198], 0, i4468, 'hintHand')
  request.r(i4469[199], i4469[200], 0, i4468, 'cameraHint')
  request.r(i4469[201], i4469[202], 0, i4468, 'jumpHint')
  request.r(i4469[203], i4469[204], 0, i4468, 'tutorialText')
  request.r(i4469[205], i4469[206], 0, i4468, 'joystick')
  return i4468
}

Deserializers["StealEggGame+PetInfo"] = function (request, data, root) {
  var i4500 = root || request.c( 'StealEggGame+PetInfo' )
  var i4501 = data
  i4500.name = i4501[0]
  i4500.rarity = i4501[1]
  i4500.zone = i4501[2]
  i4500.income = i4501[3]
  request.r(i4501[4], i4501[5], 0, i4500, 'thumbnail')
  request.r(i4501[6], i4501[7], 0, i4500, 'prefab')
  return i4500
}

Deserializers["StealEggGame+TrailInfo"] = function (request, data, root) {
  var i4504 = root || request.c( 'StealEggGame+TrailInfo' )
  var i4505 = data
  i4504.name = i4505[0]
  i4504.rarity = i4505[1]
  i4504.multiplier = i4505[2]
  i4504.price = i4505[3]
  request.r(i4505[4], i4505[5], 0, i4504, 'thumbnail')
  request.r(i4505[6], i4505[7], 0, i4504, 'frame')
  request.r(i4505[8], i4505[9], 0, i4504, 'prefab')
  return i4504
}

Deserializers["StealEggGame+BoostInfo"] = function (request, data, root) {
  var i4508 = root || request.c( 'StealEggGame+BoostInfo' )
  var i4509 = data
  i4508.name = i4509[0]
  i4508.type = i4509[1]
  i4508.value = i4509[2]
  i4508.duration = i4509[3]
  i4508.weight = i4509[4]
  request.r(i4509[5], i4509[6], 0, i4508, 'icon')
  return i4508
}

Deserializers["StealEggGame+House"] = function (request, data, root) {
  var i4514 = root || request.c( 'StealEggGame+House' )
  var i4515 = data
  request.r(i4515[0], i4515[1], 0, i4514, 'root')
  request.r(i4515[2], i4515[3], 0, i4514, 'coopPad')
  request.r(i4515[4], i4515[5], 0, i4514, 'treadmillPad')
  request.r(i4515[6], i4515[7], 0, i4514, 'petContainer')
  var i4517 = i4515[8]
  var i4516 = []
  for(var i = 0; i < i4517.length; i += 2) {
  request.r(i4517[i + 0], i4517[i + 1], 2, i4516, '')
  }
  i4514.coopModels = i4516
  var i4519 = i4515[9]
  var i4518 = []
  for(var i = 0; i < i4519.length; i += 2) {
  request.r(i4519[i + 0], i4519[i + 1], 2, i4518, '')
  }
  i4514.treadmills = i4518
  return i4514
}

Deserializers["StealEggGame+Zone"] = function (request, data, root) {
  var i4524 = root || request.c( 'StealEggGame+Zone' )
  var i4525 = data
  i4524.name = i4525[0]
  request.r(i4525[1], i4525[2], 0, i4524, 'root')
  request.r(i4525[3], i4525[4], 0, i4524, 'guardian')
  request.r(i4525[5], i4525[6], 0, i4524, 'bossVisual')
  var i4527 = i4525[7]
  var i4526 = []
  for(var i = 0; i < i4527.length; i += 2) {
  request.r(i4527[i + 0], i4527[i + 1], 2, i4526, '')
  }
  i4524.nests = i4526
  var i4529 = i4525[8]
  var i4528 = []
  for(var i = 0; i < i4529.length; i += 2) {
  request.r(i4529[i + 0], i4529[i + 1], 2, i4528, '')
  }
  i4524.eggPrefabs = i4528
  var i4531 = i4525[9]
  var i4530 = []
  for(var i = 0; i < i4531.length; i += 2) {
  request.r(i4531[i + 0], i4531[i + 1], 2, i4530, '')
  }
  i4524.petPrefabs = i4530
  var i4533 = i4525[10]
  var i4532 = []
  for(var i = 0; i < i4533.length; i += 1) {
    i4532.push( request.d('PlayableEggRules', i4533[i + 0]) );
  }
  i4524.eggRules = i4532
  request.r(i4525[11], i4525[12], 0, i4524, 'bounds')
  request.r(i4525[13], i4525[14], 0, i4524, 'thumbnail')
  i4524.attackDistance = i4525[15]
  i4524.guardianSpeed = i4525[16]
  request.r(i4525[17], i4525[18], 0, i4524, 'sleepSound')
  request.r(i4525[19], i4525[20], 0, i4524, 'runSound')
  request.r(i4525[21], i4525[22], 0, i4524, 'catchSound')
  return i4524
}

Deserializers["PlayableEggRules"] = function (request, data, root) {
  var i4536 = root || request.c( 'PlayableEggRules' )
  var i4537 = data
  i4536.name = i4537[0]
  request.r(i4537[1], i4537[2], 0, i4536, 'thumbnail')
  i4536.petIds = i4537[3]
  i4536.spawnWeight = i4537[4]
  i4536.incubationTime = i4537[5]
  var i4539 = i4537[6]
  var i4538 = []
  for(var i = 0; i < i4539.length; i += 2) {
    i4538.push( new pc.Vec2( i4539[i + 0], i4539[i + 1] ) );
  }
  i4536.sizeRanges = i4538
  i4536.sizeWeights = i4537[7]
  var i4541 = i4537[8]
  var i4540 = []
  for(var i = 0; i < i4541.length; i += 2) {
  request.r(i4541[i + 0], i4541[i + 1], 2, i4540, '')
  }
  i4536.pets = i4540
  i4536.petWeights = i4537[9]
  i4536.petIncome = i4537[10]
  return i4536
}

Deserializers["StealEggGame+HudUI"] = function (request, data, root) {
  var i4544 = root || request.c( 'StealEggGame+HudUI' )
  var i4545 = data
  request.r(i4545[0], i4545[1], 0, i4544, 'functions')
  var i4547 = i4545[2]
  var i4546 = []
  for(var i = 0; i < i4547.length; i += 2) {
  request.r(i4547[i + 0], i4547[i + 1], 2, i4546, '')
  }
  i4544.actionButtons = i4546
  request.r(i4545[3], i4545[4], 0, i4544, 'incubateTapHint')
  request.r(i4545[5], i4545[6], 0, i4544, 'hatchTapHint')
  request.r(i4545[7], i4545[8], 0, i4544, 'equipTapHint')
  request.r(i4545[9], i4545[10], 0, i4544, 'trainTapHint')
  request.r(i4545[11], i4545[12], 0, i4544, 'attack')
  request.r(i4545[13], i4545[14], 0, i4544, 'settings')
  request.r(i4545[15], i4545[16], 0, i4544, 'trailShop')
  request.r(i4545[17], i4545[18], 0, i4544, 'index')
  request.r(i4545[19], i4545[20], 0, i4544, 'speedMode')
  request.r(i4545[21], i4545[22], 0, i4544, 'speedOn')
  request.r(i4545[23], i4545[24], 0, i4544, 'speedOff')
  request.r(i4545[25], i4545[26], 0, i4544, 'money')
  request.r(i4545[27], i4545[28], 0, i4544, 'speed')
  request.r(i4545[29], i4545[30], 0, i4544, 'time')
  request.r(i4545[31], i4545[32], 0, i4544, 'moneyIcon')
  request.r(i4545[33], i4545[34], 0, i4544, 'speedIcon')
  request.r(i4545[35], i4545[36], 0, i4544, 'timeIcon')
  request.r(i4545[37], i4545[38], 0, i4544, 'indexHighlight')
  request.r(i4545[39], i4545[40], 0, i4544, 'incubateHighlight')
  request.r(i4545[41], i4545[42], 0, i4544, 'right')
  request.r(i4545[43], i4545[44], 0, i4544, 'equipMonster')
  request.r(i4545[45], i4545[46], 0, i4544, 'incubateEgg')
  request.r(i4545[47], i4545[48], 0, i4544, 'boostContainer')
  request.r(i4545[49], i4545[50], 0, i4544, 'boostTemplate')
  request.r(i4545[51], i4545[52], 0, i4544, 'zoneBanner')
  request.r(i4545[53], i4545[54], 0, i4544, 'zoneFrame')
  request.r(i4545[55], i4545[56], 0, i4544, 'zoneName')
  request.r(i4545[57], i4545[58], 0, i4544, 'incomeTemplate')
  return i4544
}

Deserializers["StealEggGame+PetsPopupUI"] = function (request, data, root) {
  var i4548 = root || request.c( 'StealEggGame+PetsPopupUI' )
  var i4549 = data
  request.r(i4549[0], i4549[1], 0, i4548, 'root')
  request.r(i4549[2], i4549[3], 0, i4548, 'content')
  request.r(i4549[4], i4549[5], 0, i4548, 'template')
  request.r(i4549[6], i4549[7], 0, i4548, 'close')
  request.r(i4549[8], i4549[9], 0, i4548, 'equipBest')
  request.r(i4549[10], i4549[11], 0, i4548, 'upgradeSlot')
  request.r(i4549[12], i4549[13], 0, i4548, 'slots')
  request.r(i4549[14], i4549[15], 0, i4548, 'upgradePrice')
  request.r(i4549[16], i4549[17], 0, i4548, 'upgradeUnavailable')
  return i4548
}

Deserializers["StealEggGame+IncubatePopupUI"] = function (request, data, root) {
  var i4550 = root || request.c( 'StealEggGame+IncubatePopupUI' )
  var i4551 = data
  request.r(i4551[0], i4551[1], 0, i4550, 'root')
  request.r(i4551[2], i4551[3], 0, i4550, 'content')
  request.r(i4551[4], i4551[5], 0, i4550, 'template')
  request.r(i4551[6], i4551[7], 0, i4550, 'close')
  return i4550
}

Deserializers["StealEggGame+InventoryUI"] = function (request, data, root) {
  var i4552 = root || request.c( 'StealEggGame+InventoryUI' )
  var i4553 = data
  var i4555 = i4553[0]
  var i4554 = []
  for(var i = 0; i < i4555.length; i += 2) {
  request.r(i4555[i + 0], i4555[i + 1], 2, i4554, '')
  }
  i4552.quickSlots = i4554
  request.r(i4553[1], i4553[2], 0, i4552, 'bag')
  request.r(i4553[3], i4553[4], 0, i4552, 'bagClose')
  request.r(i4553[5], i4553[6], 0, i4552, 'bagPopup')
  request.r(i4553[7], i4553[8], 0, i4552, 'bagContent')
  request.r(i4553[9], i4553[10], 0, i4552, 'bagTemplate')
  request.r(i4553[11], i4553[12], 0, i4552, 'petInfo')
  request.r(i4553[13], i4553[14], 0, i4552, 'petThumbnail')
  request.r(i4553[15], i4553[16], 0, i4552, 'petName')
  request.r(i4553[17], i4553[18], 0, i4552, 'petIncome')
  request.r(i4553[19], i4553[20], 0, i4552, 'petRarity')
  request.r(i4553[21], i4553[22], 0, i4552, 'petEquip')
  request.r(i4553[23], i4553[24], 0, i4552, 'petDrop')
  request.r(i4553[25], i4553[26], 0, i4552, 'eggInfo')
  request.r(i4553[27], i4553[28], 0, i4552, 'eggThumbnail')
  request.r(i4553[29], i4553[30], 0, i4552, 'eggName')
  request.r(i4553[31], i4553[32], 0, i4552, 'eggWeight')
  request.r(i4553[33], i4553[34], 0, i4552, 'eggIncubate')
  request.r(i4553[35], i4553[36], 0, i4552, 'eggDrop')
  return i4552
}

Deserializers["StealEggGame+RewardUI"] = function (request, data, root) {
  var i4558 = root || request.c( 'StealEggGame+RewardUI' )
  var i4559 = data
  request.r(i4559[0], i4559[1], 0, i4558, 'root')
  request.r(i4559[2], i4559[3], 0, i4558, 'title')
  request.r(i4559[4], i4559[5], 0, i4558, 'content')
  request.r(i4559[6], i4559[7], 0, i4558, 'template')
  request.r(i4559[8], i4559[9], 0, i4558, 'close')
  request.r(i4559[10], i4559[11], 0, i4558, 'tapToClose')
  return i4558
}

Deserializers["StealEggGame+DialogUI"] = function (request, data, root) {
  var i4560 = root || request.c( 'StealEggGame+DialogUI' )
  var i4561 = data
  request.r(i4561[0], i4561[1], 0, i4560, 'root')
  request.r(i4561[2], i4561[3], 0, i4560, 'message')
  return i4560
}

Deserializers["StealEggGame+TreadmillPanelUI"] = function (request, data, root) {
  var i4562 = root || request.c( 'StealEggGame+TreadmillPanelUI' )
  var i4563 = data
  request.r(i4563[0], i4563[1], 0, i4562, 'root')
  request.r(i4563[2], i4563[3], 0, i4562, 'close')
  request.r(i4563[4], i4563[5], 0, i4562, 'upgrade')
  request.r(i4563[6], i4563[7], 0, i4562, 'level')
  request.r(i4563[8], i4563[9], 0, i4562, 'train')
  request.r(i4563[10], i4563[11], 0, i4562, 'price')
  request.r(i4563[12], i4563[13], 0, i4562, 'max')
  return i4562
}

Deserializers["StealEggGame+IndexUI"] = function (request, data, root) {
  var i4564 = root || request.c( 'StealEggGame+IndexUI' )
  var i4565 = data
  request.r(i4565[0], i4565[1], 0, i4564, 'root')
  request.r(i4565[2], i4565[3], 0, i4564, 'close')
  request.r(i4565[4], i4565[5], 0, i4564, 'claim')
  request.r(i4565[6], i4565[7], 0, i4564, 'zones')
  request.r(i4565[8], i4565[9], 0, i4564, 'zoneTemplate')
  request.r(i4565[10], i4565[11], 0, i4564, 'lockedZone')
  request.r(i4565[12], i4565[13], 0, i4564, 'progressFill')
  request.r(i4565[14], i4565[15], 0, i4564, 'progress')
  request.r(i4565[16], i4565[17], 0, i4564, 'information')
  request.r(i4565[18], i4565[19], 0, i4564, 'rewardFrame')
  request.r(i4565[20], i4565[21], 0, i4564, 'claimed')
  request.r(i4565[22], i4565[23], 0, i4564, 'infoImage')
  request.r(i4565[24], i4565[25], 0, i4564, 'infoName')
  request.r(i4565[26], i4565[27], 0, i4564, 'infoIncome')
  request.r(i4565[28], i4565[29], 0, i4564, 'infoRarity')
  request.r(i4565[30], i4565[31], 0, i4564, 'rewardContent')
  request.r(i4565[32], i4565[33], 0, i4564, 'rewardTemplate')
  return i4564
}

Deserializers["StealEggGame+LockedPanelUI"] = function (request, data, root) {
  var i4566 = root || request.c( 'StealEggGame+LockedPanelUI' )
  var i4567 = data
  request.r(i4567[0], i4567[1], 0, i4566, 'root')
  request.r(i4567[2], i4567[3], 0, i4566, 'close')
  return i4566
}

Deserializers["PlayableRagdoll"] = function (request, data, root) {
  var i4568 = root || request.c( 'PlayableRagdoll' )
  var i4569 = data
  request.r(i4569[0], i4569[1], 0, i4568, 'player')
  request.r(i4569[2], i4569[3], 0, i4568, 'animator')
  request.r(i4569[4], i4569[5], 0, i4568, 'hips')
  var i4571 = i4569[6]
  var i4570 = []
  for(var i = 0; i < i4571.length; i += 2) {
  request.r(i4571[i + 0], i4571[i + 1], 2, i4570, '')
  }
  i4568.bodies = i4570
  var i4573 = i4569[7]
  var i4572 = []
  for(var i = 0; i < i4573.length; i += 2) {
  request.r(i4573[i + 0], i4573[i + 1], 2, i4572, '')
  }
  i4568.bodyColliders = i4572
  return i4568
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.LineRenderer"] = function (request, data, root) {
  var i4578 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.LineRenderer' )
  var i4579 = data
  i4578.textureMode = i4579[0]
  i4578.alignment = i4579[1]
  i4578.widthCurve = new pc.AnimationCurve( { keys_flow: i4579[2] } )
  i4578.colorGradient = i4579[3] ? new pc.ColorGradient(i4579[3][0], i4579[3][1], i4579[3][2]) : null
  var i4581 = i4579[4]
  var i4580 = []
  for(var i = 0; i < i4581.length; i += 3) {
    i4580.push( new pc.Vec3( i4581[i + 0], i4581[i + 1], i4581[i + 2] ) );
  }
  i4578.positions = i4580
  i4578.positionCount = i4579[5]
  i4578.widthMultiplier = i4579[6]
  i4578.startWidth = i4579[7]
  i4578.endWidth = i4579[8]
  i4578.numCornerVertices = i4579[9]
  i4578.numCapVertices = i4579[10]
  i4578.useWorldSpace = !!i4579[11]
  i4578.loop = !!i4579[12]
  i4578.startColor = new pc.Color(i4579[13], i4579[14], i4579[15], i4579[16])
  i4578.endColor = new pc.Color(i4579[17], i4579[18], i4579[19], i4579[20])
  i4578.generateLightingData = !!i4579[21]
  i4578.enabled = !!i4579[22]
  request.r(i4579[23], i4579[24], 0, i4578, 'sharedMaterial')
  var i4583 = i4579[25]
  var i4582 = []
  for(var i = 0; i < i4583.length; i += 2) {
  request.r(i4583[i + 0], i4583[i + 1], 2, i4582, '')
  }
  i4578.sharedMaterials = i4582
  i4578.receiveShadows = !!i4579[26]
  i4578.shadowCastingMode = i4579[27]
  i4578.sortingLayerID = i4579[28]
  i4578.sortingOrder = i4579[29]
  i4578.lightmapIndex = i4579[30]
  i4578.lightmapSceneIndex = i4579[31]
  i4578.lightmapScaleOffset = new pc.Vec4( i4579[32], i4579[33], i4579[34], i4579[35] )
  i4578.lightProbeUsage = i4579[36]
  i4578.reflectionProbeUsage = i4579[37]
  return i4578
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterController"] = function (request, data, root) {
  var i4584 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterController' )
  var i4585 = data
  i4584.enabled = !!i4585[0]
  i4584.center = new pc.Vec3( i4585[1], i4585[2], i4585[3] )
  i4584.radius = i4585[4]
  i4584.height = i4585[5]
  i4584.minMoveDistance = i4585[6]
  i4584.skinWidth = i4585[7]
  i4584.enableOverlapRecovery = !!i4585[8]
  return i4584
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CharacterJoint"] = function (request, data, root) {
  var i4586 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CharacterJoint' )
  var i4587 = data
  i4586.swingAxis = new pc.Vec3( i4587[0], i4587[1], i4587[2] )
  i4586.twistLimitSpring = request.d('UnityEngine.SoftJointLimitSpring', i4587[3], i4586.twistLimitSpring)
  i4586.swingLimitSpring = request.d('UnityEngine.SoftJointLimitSpring', i4587[4], i4586.swingLimitSpring)
  i4586.lowTwistLimit = request.d('UnityEngine.SoftJointLimit', i4587[5], i4586.lowTwistLimit)
  i4586.highTwistLimit = request.d('UnityEngine.SoftJointLimit', i4587[6], i4586.highTwistLimit)
  i4586.swing1Limit = request.d('UnityEngine.SoftJointLimit', i4587[7], i4586.swing1Limit)
  i4586.swing2Limit = request.d('UnityEngine.SoftJointLimit', i4587[8], i4586.swing2Limit)
  request.r(i4587[9], i4587[10], 0, i4586, 'connectedBody')
  i4586.axis = new pc.Vec3( i4587[11], i4587[12], i4587[13] )
  i4586.anchor = new pc.Vec3( i4587[14], i4587[15], i4587[16] )
  i4586.connectedAnchor = new pc.Vec3( i4587[17], i4587[18], i4587[19] )
  i4586.autoConfigureConnectedAnchor = !!i4587[20]
  i4586.massScale = i4587[21]
  i4586.connectedMassScale = i4587[22]
  i4586.enableCollision = !!i4587[23]
  i4586.breakForce = i4587[24]
  i4586.breakTorque = i4587[25]
  return i4586
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i4588 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i4589 = data
  request.r(i4589[0], i4589[1], 0, i4588, 'm_FirstSelected')
  i4588.m_sendNavigationEvents = !!i4589[2]
  i4588.m_DragThreshold = i4589[3]
  return i4588
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i4590 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i4591 = data
  i4590.m_HorizontalAxis = i4591[0]
  i4590.m_VerticalAxis = i4591[1]
  i4590.m_SubmitButton = i4591[2]
  i4590.m_CancelButton = i4591[3]
  i4590.m_InputActionsPerSecond = i4591[4]
  i4590.m_RepeatDelay = i4591[5]
  i4590.m_ForceModuleActive = !!i4591[6]
  i4590.m_SendPointerHoverToParent = !!i4591[7]
  return i4590
}

Deserializers["PlayableCameraDrag"] = function (request, data, root) {
  var i4592 = root || request.c( 'PlayableCameraDrag' )
  var i4593 = data
  request.r(i4593[0], i4593[1], 0, i4592, 'cameraController')
  return i4592
}

Deserializers["PlayableJoystick"] = function (request, data, root) {
  var i4594 = root || request.c( 'PlayableJoystick' )
  var i4595 = data
  request.r(i4595[0], i4595[1], 0, i4594, 'knob')
  return i4594
}

Deserializers["UnityEngine.UI.Outline"] = function (request, data, root) {
  var i4596 = root || request.c( 'UnityEngine.UI.Outline' )
  var i4597 = data
  i4596.m_EffectColor = new pc.Color(i4597[0], i4597[1], i4597[2], i4597[3])
  i4596.m_EffectDistance = new pc.Vec2( i4597[4], i4597[5] )
  i4596.m_UseGraphicAlpha = !!i4597[6]
  return i4596
}

Deserializers["TapHintView"] = function (request, data, root) {
  var i4598 = root || request.c( 'TapHintView' )
  var i4599 = data
  request.r(i4599[0], i4599[1], 0, i4598, 'hand')
  request.r(i4599[2], i4599[3], 0, i4598, 'shine')
  request.r(i4599[4], i4599[5], 0, i4598, 'shineGraphic')
  return i4598
}

Deserializers["LunaController"] = function (request, data, root) {
  var i4600 = root || request.c( 'LunaController' )
  var i4601 = data
  i4600.LimitTimePlay = !!i4601[0]
  i4600.TimePlay = i4601[1]
  request.r(i4601[2], i4601[3], 0, i4600, 'BGM')
  i4600.Level1Boss = i4601[4]
  i4600.Level2Boss = i4601[5]
  i4600.Level3Boss = i4601[6]
  i4600.LimitCountClick = !!i4601[7]
  i4600.MaxCountClick = i4601[8]
  i4600.LimitCountSteal = !!i4601[9]
  i4600.MaxCountSteal = i4601[10]
  i4600.LimitCountIncubate = !!i4601[11]
  i4600.MaxCountIncubate = i4601[12]
  i4600.LimitCountHatch = !!i4601[13]
  i4600.MaxCountHatch = i4601[14]
  request.r(i4601[15], i4601[16], 0, i4600, 'musicSource')
  var i4603 = i4601[17]
  var i4602 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.Button')))
  for(var i = 0; i < i4603.length; i += 2) {
  request.r(i4603[i + 0], i4603[i + 1], 1, i4602, '')
  }
  i4600.CTA = i4602
  request.r(i4601[18], i4601[19], 0, i4600, 'endCard')
  return i4600
}

Deserializers["IconAmountView"] = function (request, data, root) {
  var i4606 = root || request.c( 'IconAmountView' )
  var i4607 = data
  request.r(i4607[0], i4607[1], 0, i4606, 'icon')
  request.r(i4607[2], i4607[3], 0, i4606, 'amount')
  return i4606
}

Deserializers["PlayableHoldButton"] = function (request, data, root) {
  var i4608 = root || request.c( 'PlayableHoldButton' )
  var i4609 = data
  i4608.duration = i4609[0]
  request.r(i4609[1], i4609[2], 0, i4608, 'fill')
  i4608.onHold = request.d('System.Action', i4609[3], i4608.onHold)
  return i4608
}

Deserializers["System.Action"] = function (request, data, root) {
  var i4610 = root || request.c( 'System.Action' )
  var i4611 = data
  return i4610
}

Deserializers["PetRowView"] = function (request, data, root) {
  var i4612 = root || request.c( 'PetRowView' )
  var i4613 = data
  request.r(i4613[0], i4613[1], 0, i4612, 'content')
  request.r(i4613[2], i4613[3], 0, i4612, 'thumbnail')
  request.r(i4613[4], i4613[5], 0, i4612, 'unequip')
  return i4612
}

Deserializers["IncubateRowView"] = function (request, data, root) {
  var i4614 = root || request.c( 'IncubateRowView' )
  var i4615 = data
  request.r(i4615[0], i4615[1], 0, i4614, 'thumbnail')
  request.r(i4615[2], i4615[3], 0, i4614, 'progressFill')
  request.r(i4615[4], i4615[5], 0, i4614, 'content')
  request.r(i4615[6], i4615[7], 0, i4614, 'open')
  request.r(i4615[8], i4615[9], 0, i4614, 'opening')
  return i4614
}

Deserializers["BagCellView"] = function (request, data, root) {
  var i4616 = root || request.c( 'BagCellView' )
  var i4617 = data
  request.r(i4617[0], i4617[1], 0, i4616, 'button')
  request.r(i4617[2], i4617[3], 0, i4616, 'thumbnail')
  request.r(i4617[4], i4617[5], 0, i4616, 'highlight')
  request.r(i4617[6], i4617[7], 0, i4616, 'exposeMark')
  request.r(i4617[8], i4617[9], 0, i4616, 'amount')
  return i4616
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i4618 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i4619 = data
  i4618.m_Spacing = i4619[0]
  i4618.m_ChildForceExpandWidth = !!i4619[1]
  i4618.m_ChildForceExpandHeight = !!i4619[2]
  i4618.m_ChildControlWidth = !!i4619[3]
  i4618.m_ChildControlHeight = !!i4619[4]
  i4618.m_ChildScaleWidth = !!i4619[5]
  i4618.m_ChildScaleHeight = !!i4619[6]
  i4618.m_ReverseArrangement = !!i4619[7]
  i4618.m_Padding = UnityEngine.RectOffset.FromPaddings(i4619[8], i4619[9], i4619[10], i4619[11])
  i4618.m_ChildAlignment = i4619[12]
  return i4618
}

Deserializers["QuickSlotView"] = function (request, data, root) {
  var i4620 = root || request.c( 'QuickSlotView' )
  var i4621 = data
  request.r(i4621[0], i4621[1], 0, i4620, 'button')
  request.r(i4621[2], i4621[3], 0, i4620, 'thumbnail')
  request.r(i4621[4], i4621[5], 0, i4620, 'highlight')
  request.r(i4621[6], i4621[7], 0, i4620, 'content')
  return i4620
}

Deserializers["IndexZoneView"] = function (request, data, root) {
  var i4622 = root || request.c( 'IndexZoneView' )
  var i4623 = data
  request.r(i4623[0], i4623[1], 0, i4622, 'zoneName')
  request.r(i4623[2], i4623[3], 0, i4622, 'progress')
  request.r(i4623[4], i4623[5], 0, i4622, 'thumbnail')
  request.r(i4623[6], i4623[7], 0, i4622, 'progressFill')
  request.r(i4623[8], i4623[9], 0, i4622, 'petContent')
  request.r(i4623[10], i4623[11], 0, i4622, 'petTemplate')
  return i4622
}

Deserializers["IndexPetCellView"] = function (request, data, root) {
  var i4624 = root || request.c( 'IndexPetCellView' )
  var i4625 = data
  request.r(i4625[0], i4625[1], 0, i4624, 'button')
  request.r(i4625[2], i4625[3], 0, i4624, 'frame')
  request.r(i4625[4], i4625[5], 0, i4624, 'thumbnail')
  request.r(i4625[6], i4625[7], 0, i4624, 'petName')
  request.r(i4625[8], i4625[9], 0, i4624, 'selected')
  request.r(i4625[10], i4625[11], 0, i4624, 'mark')
  return i4624
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i4626 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i4627 = data
  i4626.aspect = i4627[0]
  i4626.orthographic = !!i4627[1]
  i4626.orthographicSize = i4627[2]
  i4626.backgroundColor = new pc.Color(i4627[3], i4627[4], i4627[5], i4627[6])
  i4626.nearClipPlane = i4627[7]
  i4626.farClipPlane = i4627[8]
  i4626.fieldOfView = i4627[9]
  i4626.depth = i4627[10]
  i4626.clearFlags = i4627[11]
  i4626.cullingMask = i4627[12]
  i4626.rect = i4627[13]
  request.r(i4627[14], i4627[15], 0, i4626, 'targetTexture')
  i4626.usePhysicalProperties = !!i4627[16]
  i4626.focalLength = i4627[17]
  i4626.sensorSize = new pc.Vec2( i4627[18], i4627[19] )
  i4626.lensShift = new pc.Vec2( i4627[20], i4627[21] )
  i4626.gateFit = i4627[22]
  i4626.commandBufferCount = i4627[23]
  i4626.cameraType = i4627[24]
  i4626.enabled = !!i4627[25]
  return i4626
}

Deserializers["CameraController"] = function (request, data, root) {
  var i4628 = root || request.c( 'CameraController' )
  var i4629 = data
  request.r(i4629[0], i4629[1], 0, i4628, 'target')
  request.r(i4629[2], i4629[3], 0, i4628, 'controlledCamera')
  request.r(i4629[4], i4629[5], 0, i4628, 'cameraManager')
  request.r(i4629[6], i4629[7], 0, i4628, 'game')
  i4628.distance = i4629[8]
  i4628.initialVerticalAngle = i4629[9]
  i4628.initialHorizontalAngle = i4629[10]
  return i4628
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i4630 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i4631 = data
  i4630.ambientIntensity = i4631[0]
  i4630.reflectionIntensity = i4631[1]
  i4630.ambientMode = i4631[2]
  i4630.ambientLight = new pc.Color(i4631[3], i4631[4], i4631[5], i4631[6])
  i4630.ambientSkyColor = new pc.Color(i4631[7], i4631[8], i4631[9], i4631[10])
  i4630.ambientGroundColor = new pc.Color(i4631[11], i4631[12], i4631[13], i4631[14])
  i4630.ambientEquatorColor = new pc.Color(i4631[15], i4631[16], i4631[17], i4631[18])
  i4630.fogColor = new pc.Color(i4631[19], i4631[20], i4631[21], i4631[22])
  i4630.fogEndDistance = i4631[23]
  i4630.fogStartDistance = i4631[24]
  i4630.fogDensity = i4631[25]
  i4630.fog = !!i4631[26]
  request.r(i4631[27], i4631[28], 0, i4630, 'skybox')
  i4630.fogMode = i4631[29]
  var i4633 = i4631[30]
  var i4632 = []
  for(var i = 0; i < i4633.length; i += 1) {
    i4632.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i4633[i + 0]) );
  }
  i4630.lightmaps = i4632
  i4630.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i4631[31], i4630.lightProbes)
  i4630.lightmapsMode = i4631[32]
  i4630.mixedBakeMode = i4631[33]
  i4630.environmentLightingMode = i4631[34]
  i4630.ambientProbe = new pc.SphericalHarmonicsL2(i4631[35])
  request.r(i4631[36], i4631[37], 0, i4630, 'customReflection')
  request.r(i4631[38], i4631[39], 0, i4630, 'defaultReflection')
  i4630.defaultReflectionMode = i4631[40]
  i4630.defaultReflectionResolution = i4631[41]
  i4630.sunLightObjectId = i4631[42]
  i4630.pixelLightCount = i4631[43]
  i4630.defaultReflectionHDR = !!i4631[44]
  i4630.hasLightDataAsset = !!i4631[45]
  i4630.hasManualGenerate = !!i4631[46]
  return i4630
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i4636 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i4637 = data
  request.r(i4637[0], i4637[1], 0, i4636, 'lightmapColor')
  request.r(i4637[2], i4637[3], 0, i4636, 'lightmapDirection')
  request.r(i4637[4], i4637[5], 0, i4636, 'shadowMask')
  return i4636
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i4638 = root || new UnityEngine.LightProbes()
  var i4639 = data
  return i4638
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i4644 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i4645 = data
  var i4647 = i4645[0]
  var i4646 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i4647.length; i += 1) {
    i4646.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i4647[i + 0]));
  }
  i4644.ShaderCompilationErrors = i4646
  i4644.name = i4645[1]
  i4644.guid = i4645[2]
  var i4649 = i4645[3]
  var i4648 = []
  for(var i = 0; i < i4649.length; i += 1) {
    i4648.push( i4649[i + 0] );
  }
  i4644.shaderDefinedKeywords = i4648
  var i4651 = i4645[4]
  var i4650 = []
  for(var i = 0; i < i4651.length; i += 1) {
    i4650.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i4651[i + 0]) );
  }
  i4644.passes = i4650
  var i4653 = i4645[5]
  var i4652 = []
  for(var i = 0; i < i4653.length; i += 1) {
    i4652.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i4653[i + 0]) );
  }
  i4644.usePasses = i4652
  var i4655 = i4645[6]
  var i4654 = []
  for(var i = 0; i < i4655.length; i += 1) {
    i4654.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i4655[i + 0]) );
  }
  i4644.defaultParameterValues = i4654
  request.r(i4645[7], i4645[8], 0, i4644, 'unityFallbackShader')
  i4644.readDepth = !!i4645[9]
  i4644.hasDepthOnlyPass = !!i4645[10]
  i4644.isCreatedByShaderGraph = !!i4645[11]
  i4644.disableBatching = !!i4645[12]
  i4644.compiled = !!i4645[13]
  return i4644
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i4658 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i4659 = data
  i4658.shaderName = i4659[0]
  i4658.errorMessage = i4659[1]
  return i4658
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i4664 = root || new pc.UnityShaderPass()
  var i4665 = data
  i4664.id = i4665[0]
  i4664.subShaderIndex = i4665[1]
  i4664.name = i4665[2]
  i4664.passType = i4665[3]
  i4664.grabPassTextureName = i4665[4]
  i4664.usePass = !!i4665[5]
  i4664.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[6], i4664.zTest)
  i4664.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[7], i4664.zWrite)
  i4664.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[8], i4664.culling)
  i4664.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i4665[9], i4664.blending)
  i4664.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i4665[10], i4664.alphaBlending)
  i4664.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[11], i4664.colorWriteMask)
  i4664.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[12], i4664.offsetUnits)
  i4664.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[13], i4664.offsetFactor)
  i4664.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[14], i4664.stencilRef)
  i4664.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[15], i4664.stencilReadMask)
  i4664.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4665[16], i4664.stencilWriteMask)
  i4664.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i4665[17], i4664.stencilOp)
  i4664.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i4665[18], i4664.stencilOpFront)
  i4664.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i4665[19], i4664.stencilOpBack)
  var i4667 = i4665[20]
  var i4666 = []
  for(var i = 0; i < i4667.length; i += 1) {
    i4666.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i4667[i + 0]) );
  }
  i4664.tags = i4666
  var i4669 = i4665[21]
  var i4668 = []
  for(var i = 0; i < i4669.length; i += 1) {
    i4668.push( i4669[i + 0] );
  }
  i4664.passDefinedKeywords = i4668
  var i4671 = i4665[22]
  var i4670 = []
  for(var i = 0; i < i4671.length; i += 1) {
    i4670.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i4671[i + 0]) );
  }
  i4664.passDefinedKeywordGroups = i4670
  var i4673 = i4665[23]
  var i4672 = []
  for(var i = 0; i < i4673.length; i += 1) {
    i4672.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i4673[i + 0]) );
  }
  i4664.variants = i4672
  var i4675 = i4665[24]
  var i4674 = []
  for(var i = 0; i < i4675.length; i += 1) {
    i4674.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i4675[i + 0]) );
  }
  i4664.excludedVariants = i4674
  i4664.hasDepthReader = !!i4665[25]
  return i4664
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i4676 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i4677 = data
  i4676.val = i4677[0]
  i4676.name = i4677[1]
  return i4676
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i4678 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i4679 = data
  i4678.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4679[0], i4678.src)
  i4678.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4679[1], i4678.dst)
  i4678.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4679[2], i4678.op)
  return i4678
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i4680 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i4681 = data
  i4680.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4681[0], i4680.pass)
  i4680.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4681[1], i4680.fail)
  i4680.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4681[2], i4680.zFail)
  i4680.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i4681[3], i4680.comp)
  return i4680
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i4684 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i4685 = data
  i4684.name = i4685[0]
  i4684.value = i4685[1]
  return i4684
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i4688 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i4689 = data
  var i4691 = i4689[0]
  var i4690 = []
  for(var i = 0; i < i4691.length; i += 1) {
    i4690.push( i4691[i + 0] );
  }
  i4688.keywords = i4690
  i4688.hasDiscard = !!i4689[1]
  return i4688
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i4694 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i4695 = data
  i4694.passId = i4695[0]
  i4694.subShaderIndex = i4695[1]
  var i4697 = i4695[2]
  var i4696 = []
  for(var i = 0; i < i4697.length; i += 1) {
    i4696.push( i4697[i + 0] );
  }
  i4694.keywords = i4696
  i4694.vertexProgram = i4695[3]
  i4694.fragmentProgram = i4695[4]
  i4694.exportedForWebGl2 = !!i4695[5]
  i4694.readDepth = !!i4695[6]
  return i4694
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i4700 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i4701 = data
  request.r(i4701[0], i4701[1], 0, i4700, 'shader')
  i4700.pass = i4701[2]
  return i4700
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i4704 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i4705 = data
  i4704.name = i4705[0]
  i4704.type = i4705[1]
  i4704.value = new pc.Vec4( i4705[2], i4705[3], i4705[4], i4705[5] )
  i4704.textureValue = i4705[6]
  i4704.shaderPropertyFlag = i4705[7]
  return i4704
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i4706 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i4707 = data
  i4706.name = i4707[0]
  request.r(i4707[1], i4707[2], 0, i4706, 'texture')
  i4706.aabb = i4707[3]
  i4706.vertices = i4707[4]
  i4706.triangles = i4707[5]
  i4706.textureRect = UnityEngine.Rect.MinMaxRect(i4707[6], i4707[7], i4707[8], i4707[9])
  i4706.packedRect = UnityEngine.Rect.MinMaxRect(i4707[10], i4707[11], i4707[12], i4707[13])
  i4706.border = new pc.Vec4( i4707[14], i4707[15], i4707[16], i4707[17] )
  i4706.transparency = i4707[18]
  i4706.bounds = i4707[19]
  i4706.pixelsPerUnit = i4707[20]
  i4706.textureWidth = i4707[21]
  i4706.textureHeight = i4707[22]
  i4706.nativeSize = new pc.Vec2( i4707[23], i4707[24] )
  i4706.pivot = new pc.Vec2( i4707[25], i4707[26] )
  i4706.textureRectOffset = new pc.Vec2( i4707[27], i4707[28] )
  return i4706
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i4708 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i4709 = data
  i4708.name = i4709[0]
  return i4708
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i4710 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i4711 = data
  i4710.name = i4711[0]
  i4710.wrapMode = i4711[1]
  i4710.isLooping = !!i4711[2]
  i4710.length = i4711[3]
  var i4713 = i4711[4]
  var i4712 = []
  for(var i = 0; i < i4713.length; i += 1) {
    i4712.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i4713[i + 0]) );
  }
  i4710.curves = i4712
  var i4715 = i4711[5]
  var i4714 = []
  for(var i = 0; i < i4715.length; i += 1) {
    i4714.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i4715[i + 0]) );
  }
  i4710.events = i4714
  i4710.halfPrecision = !!i4711[6]
  i4710._frameRate = i4711[7]
  i4710.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i4711[8], i4710.localBounds)
  i4710.hasMuscleCurves = !!i4711[9]
  var i4717 = i4711[10]
  var i4716 = []
  for(var i = 0; i < i4717.length; i += 1) {
    i4716.push( i4717[i + 0] );
  }
  i4710.clipMuscleConstant = i4716
  i4710.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i4711[11], i4710.clipBindingConstant)
  return i4710
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i4720 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i4721 = data
  i4720.path = i4721[0]
  i4720.hash = i4721[1]
  i4720.componentType = i4721[2]
  i4720.property = i4721[3]
  i4720.keys = i4721[4]
  var i4723 = i4721[5]
  var i4722 = []
  for(var i = 0; i < i4723.length; i += 1) {
    i4722.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i4723[i + 0]) );
  }
  i4720.objectReferenceKeys = i4722
  return i4720
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i4726 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i4727 = data
  i4726.time = i4727[0]
  request.r(i4727[1], i4727[2], 0, i4726, 'value')
  return i4726
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i4730 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i4731 = data
  i4730.functionName = i4731[0]
  i4730.floatParameter = i4731[1]
  i4730.intParameter = i4731[2]
  i4730.stringParameter = i4731[3]
  request.r(i4731[4], i4731[5], 0, i4730, 'objectReferenceParameter')
  i4730.time = i4731[6]
  return i4730
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i4732 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i4733 = data
  i4732.center = new pc.Vec3( i4733[0], i4733[1], i4733[2] )
  i4732.extends = new pc.Vec3( i4733[3], i4733[4], i4733[5] )
  return i4732
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i4736 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i4737 = data
  var i4739 = i4737[0]
  var i4738 = []
  for(var i = 0; i < i4739.length; i += 1) {
    i4738.push( i4739[i + 0] );
  }
  i4736.genericBindings = i4738
  var i4741 = i4737[1]
  var i4740 = []
  for(var i = 0; i < i4741.length; i += 1) {
    i4740.push( i4741[i + 0] );
  }
  i4736.pptrCurveMapping = i4740
  return i4736
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i4742 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i4743 = data
  i4742.name = i4743[0]
  i4742.ascent = i4743[1]
  i4742.originalLineHeight = i4743[2]
  i4742.fontSize = i4743[3]
  var i4745 = i4743[4]
  var i4744 = []
  for(var i = 0; i < i4745.length; i += 1) {
    i4744.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i4745[i + 0]) );
  }
  i4742.characterInfo = i4744
  request.r(i4743[5], i4743[6], 0, i4742, 'texture')
  i4742.originalFontSize = i4743[7]
  return i4742
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i4748 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i4749 = data
  i4748.index = i4749[0]
  i4748.advance = i4749[1]
  i4748.bearing = i4749[2]
  i4748.glyphWidth = i4749[3]
  i4748.glyphHeight = i4749[4]
  i4748.minX = i4749[5]
  i4748.maxX = i4749[6]
  i4748.minY = i4749[7]
  i4748.maxY = i4749[8]
  i4748.uvBottomLeftX = i4749[9]
  i4748.uvBottomLeftY = i4749[10]
  i4748.uvBottomRightX = i4749[11]
  i4748.uvBottomRightY = i4749[12]
  i4748.uvTopLeftX = i4749[13]
  i4748.uvTopLeftY = i4749[14]
  i4748.uvTopRightX = i4749[15]
  i4748.uvTopRightY = i4749[16]
  return i4748
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i4750 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i4751 = data
  i4750.name = i4751[0]
  var i4753 = i4751[1]
  var i4752 = []
  for(var i = 0; i < i4753.length; i += 1) {
    i4752.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i4753[i + 0]) );
  }
  i4750.layers = i4752
  var i4755 = i4751[2]
  var i4754 = []
  for(var i = 0; i < i4755.length; i += 1) {
    i4754.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i4755[i + 0]) );
  }
  i4750.parameters = i4754
  i4750.animationClips = i4751[3]
  i4750.avatarUnsupported = i4751[4]
  return i4750
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i4758 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i4759 = data
  i4758.name = i4759[0]
  i4758.defaultWeight = i4759[1]
  i4758.blendingMode = i4759[2]
  i4758.avatarMask = i4759[3]
  i4758.syncedLayerIndex = i4759[4]
  i4758.syncedLayerAffectsTiming = !!i4759[5]
  i4758.syncedLayers = i4759[6]
  i4758.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i4759[7], i4758.stateMachine)
  return i4758
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i4760 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i4761 = data
  i4760.id = i4761[0]
  i4760.name = i4761[1]
  i4760.path = i4761[2]
  var i4763 = i4761[3]
  var i4762 = []
  for(var i = 0; i < i4763.length; i += 1) {
    i4762.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i4763[i + 0]) );
  }
  i4760.states = i4762
  var i4765 = i4761[4]
  var i4764 = []
  for(var i = 0; i < i4765.length; i += 1) {
    i4764.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i4765[i + 0]) );
  }
  i4760.machines = i4764
  var i4767 = i4761[5]
  var i4766 = []
  for(var i = 0; i < i4767.length; i += 1) {
    i4766.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i4767[i + 0]) );
  }
  i4760.entryStateTransitions = i4766
  var i4769 = i4761[6]
  var i4768 = []
  for(var i = 0; i < i4769.length; i += 1) {
    i4768.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i4769[i + 0]) );
  }
  i4760.exitStateTransitions = i4768
  var i4771 = i4761[7]
  var i4770 = []
  for(var i = 0; i < i4771.length; i += 1) {
    i4770.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i4771[i + 0]) );
  }
  i4760.anyStateTransitions = i4770
  i4760.defaultStateId = i4761[8]
  return i4760
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i4774 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i4775 = data
  i4774.id = i4775[0]
  i4774.name = i4775[1]
  i4774.cycleOffset = i4775[2]
  i4774.cycleOffsetParameter = i4775[3]
  i4774.cycleOffsetParameterActive = !!i4775[4]
  i4774.mirror = !!i4775[5]
  i4774.mirrorParameter = i4775[6]
  i4774.mirrorParameterActive = !!i4775[7]
  i4774.motionId = i4775[8]
  i4774.nameHash = i4775[9]
  i4774.fullPathHash = i4775[10]
  i4774.speed = i4775[11]
  i4774.speedParameter = i4775[12]
  i4774.speedParameterActive = !!i4775[13]
  i4774.tag = i4775[14]
  i4774.tagHash = i4775[15]
  i4774.writeDefaultValues = !!i4775[16]
  var i4777 = i4775[17]
  var i4776 = []
  for(var i = 0; i < i4777.length; i += 2) {
  request.r(i4777[i + 0], i4777[i + 1], 2, i4776, '')
  }
  i4774.behaviours = i4776
  var i4779 = i4775[18]
  var i4778 = []
  for(var i = 0; i < i4779.length; i += 1) {
    i4778.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i4779[i + 0]) );
  }
  i4774.transitions = i4778
  return i4774
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i4784 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i4785 = data
  i4784.fullPath = i4785[0]
  i4784.canTransitionToSelf = !!i4785[1]
  i4784.duration = i4785[2]
  i4784.exitTime = i4785[3]
  i4784.hasExitTime = !!i4785[4]
  i4784.hasFixedDuration = !!i4785[5]
  i4784.interruptionSource = i4785[6]
  i4784.offset = i4785[7]
  i4784.orderedInterruption = !!i4785[8]
  i4784.destinationStateId = i4785[9]
  i4784.isExit = !!i4785[10]
  i4784.mute = !!i4785[11]
  i4784.solo = !!i4785[12]
  var i4787 = i4785[13]
  var i4786 = []
  for(var i = 0; i < i4787.length; i += 1) {
    i4786.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i4787[i + 0]) );
  }
  i4784.conditions = i4786
  return i4784
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i4790 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i4791 = data
  i4790.mode = i4791[0]
  i4790.parameter = i4791[1]
  i4790.threshold = i4791[2]
  return i4790
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i4796 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i4797 = data
  i4796.destinationStateId = i4797[0]
  i4796.isExit = !!i4797[1]
  i4796.mute = !!i4797[2]
  i4796.solo = !!i4797[3]
  var i4799 = i4797[4]
  var i4798 = []
  for(var i = 0; i < i4799.length; i += 1) {
    i4798.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i4799[i + 0]) );
  }
  i4796.conditions = i4798
  return i4796
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i4802 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i4803 = data
  i4802.defaultBool = !!i4803[0]
  i4802.defaultFloat = i4803[1]
  i4802.defaultInt = i4803[2]
  i4802.name = i4803[3]
  i4802.nameHash = i4803[4]
  i4802.type = i4803[5]
  return i4802
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorOverrideController"] = function (request, data, root) {
  var i4804 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorOverrideController' )
  var i4805 = data
  i4804.name = i4805[0]
  request.r(i4805[1], i4805[2], 0, i4804, '_runtimeAnimatorController')
  var i4807 = i4805[3]
  var i4806 = []
  for(var i = 0; i < i4807.length; i += 2) {
  request.r(i4807[i + 0], i4807[i + 1], 2, i4806, '')
  }
  i4804._originalAnimationClips = i4806
  var i4809 = i4805[4]
  var i4808 = []
  for(var i = 0; i < i4809.length; i += 2) {
  request.r(i4809[i + 0], i4809[i + 1], 2, i4808, '')
  }
  i4804._overrideAnimationClips = i4808
  var i4811 = i4805[5]
  var i4810 = []
  for(var i = 0; i < i4811.length; i += 2) {
  request.r(i4811[i + 0], i4811[i + 1], 2, i4810, '')
  }
  i4804._animationClips = i4810
  var i4813 = i4805[6]
  var i4812 = []
  for(var i = 0; i < i4813.length; i += 1) {
    i4812.push( request.d('UnityEngine.AnimationClipPair', i4813[i + 0]) );
  }
  i4804._animationClipPairs = i4812
  return i4804
}

Deserializers["UnityEngine.AnimationClipPair"] = function (request, data, root) {
  var i4818 = root || request.c( 'UnityEngine.AnimationClipPair' )
  var i4819 = data
  request.r(i4819[0], i4819[1], 0, i4818, 'originalClip')
  request.r(i4819[2], i4819[3], 0, i4818, 'overrideClip')
  return i4818
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i4820 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i4821 = data
  i4820.name = i4821[0]
  i4820.bytes64 = i4821[1]
  i4820.data = i4821[2]
  return i4820
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i4822 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i4823 = data
  i4822.normalStyle = i4823[0]
  i4822.normalSpacingOffset = i4823[1]
  i4822.boldStyle = i4823[2]
  i4822.boldSpacing = i4823[3]
  i4822.italicStyle = i4823[4]
  i4822.tabSize = i4823[5]
  request.r(i4823[6], i4823[7], 0, i4822, 'atlas')
  i4822.m_SourceFontFileGUID = i4823[8]
  i4822.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i4823[9], i4822.m_CreationSettings)
  request.r(i4823[10], i4823[11], 0, i4822, 'm_SourceFontFile')
  i4822.m_SourceFontFilePath = i4823[12]
  i4822.m_AtlasPopulationMode = i4823[13]
  i4822.InternalDynamicOS = !!i4823[14]
  var i4825 = i4823[15]
  var i4824 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i4825.length; i += 1) {
    i4824.add(request.d('UnityEngine.TextCore.Glyph', i4825[i + 0]));
  }
  i4822.m_GlyphTable = i4824
  var i4827 = i4823[16]
  var i4826 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i4827.length; i += 1) {
    i4826.add(request.d('TMPro.TMP_Character', i4827[i + 0]));
  }
  i4822.m_CharacterTable = i4826
  var i4829 = i4823[17]
  var i4828 = []
  for(var i = 0; i < i4829.length; i += 2) {
  request.r(i4829[i + 0], i4829[i + 1], 2, i4828, '')
  }
  i4822.m_AtlasTextures = i4828
  i4822.m_AtlasTextureIndex = i4823[18]
  i4822.m_IsMultiAtlasTexturesEnabled = !!i4823[19]
  i4822.m_GetFontFeatures = !!i4823[20]
  i4822.m_ClearDynamicDataOnBuild = !!i4823[21]
  i4822.m_AtlasWidth = i4823[22]
  i4822.m_AtlasHeight = i4823[23]
  i4822.m_AtlasPadding = i4823[24]
  i4822.m_AtlasRenderMode = i4823[25]
  var i4831 = i4823[26]
  var i4830 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i4831.length; i += 1) {
    i4830.add(request.d('UnityEngine.TextCore.GlyphRect', i4831[i + 0]));
  }
  i4822.m_UsedGlyphRects = i4830
  var i4833 = i4823[27]
  var i4832 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i4833.length; i += 1) {
    i4832.add(request.d('UnityEngine.TextCore.GlyphRect', i4833[i + 0]));
  }
  i4822.m_FreeGlyphRects = i4832
  i4822.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i4823[28], i4822.m_FontFeatureTable)
  i4822.m_ShouldReimportFontFeatures = !!i4823[29]
  var i4835 = i4823[30]
  var i4834 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i4835.length; i += 2) {
  request.r(i4835[i + 0], i4835[i + 1], 1, i4834, '')
  }
  i4822.m_FallbackFontAssetTable = i4834
  var i4837 = i4823[31]
  var i4836 = []
  for(var i = 0; i < i4837.length; i += 1) {
    i4836.push( request.d('TMPro.TMP_FontWeightPair', i4837[i + 0]) );
  }
  i4822.m_FontWeightTable = i4836
  var i4839 = i4823[32]
  var i4838 = []
  for(var i = 0; i < i4839.length; i += 1) {
    i4838.push( request.d('TMPro.TMP_FontWeightPair', i4839[i + 0]) );
  }
  i4822.fontWeights = i4838
  i4822.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i4823[33], i4822.m_fontInfo)
  var i4841 = i4823[34]
  var i4840 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i4841.length; i += 1) {
    i4840.add(request.d('TMPro.TMP_Glyph', i4841[i + 0]));
  }
  i4822.m_glyphInfoList = i4840
  i4822.m_KerningTable = request.d('TMPro.KerningTable', i4823[35], i4822.m_KerningTable)
  var i4843 = i4823[36]
  var i4842 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i4843.length; i += 2) {
  request.r(i4843[i + 0], i4843[i + 1], 1, i4842, '')
  }
  i4822.fallbackFontAssets = i4842
  i4822.m_Version = i4823[37]
  i4822.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i4823[38], i4822.m_FaceInfo)
  request.r(i4823[39], i4823[40], 0, i4822, 'm_Material')
  return i4822
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i4844 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i4845 = data
  i4844.sourceFontFileName = i4845[0]
  i4844.sourceFontFileGUID = i4845[1]
  i4844.faceIndex = i4845[2]
  i4844.pointSizeSamplingMode = i4845[3]
  i4844.pointSize = i4845[4]
  i4844.padding = i4845[5]
  i4844.paddingMode = i4845[6]
  i4844.packingMode = i4845[7]
  i4844.atlasWidth = i4845[8]
  i4844.atlasHeight = i4845[9]
  i4844.characterSetSelectionMode = i4845[10]
  i4844.characterSequence = i4845[11]
  i4844.referencedFontAssetGUID = i4845[12]
  i4844.referencedTextAssetGUID = i4845[13]
  i4844.fontStyle = i4845[14]
  i4844.fontStyleModifier = i4845[15]
  i4844.renderMode = i4845[16]
  i4844.includeFontFeatures = !!i4845[17]
  return i4844
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i4848 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i4849 = data
  i4848.m_Index = i4849[0]
  i4848.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i4849[1], i4848.m_Metrics)
  i4848.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i4849[2], i4848.m_GlyphRect)
  i4848.m_Scale = i4849[3]
  i4848.m_AtlasIndex = i4849[4]
  i4848.m_ClassDefinitionType = i4849[5]
  return i4848
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i4850 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i4851 = data
  i4850.m_Width = i4851[0]
  i4850.m_Height = i4851[1]
  i4850.m_HorizontalBearingX = i4851[2]
  i4850.m_HorizontalBearingY = i4851[3]
  i4850.m_HorizontalAdvance = i4851[4]
  return i4850
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i4852 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i4853 = data
  i4852.m_X = i4853[0]
  i4852.m_Y = i4853[1]
  i4852.m_Width = i4853[2]
  i4852.m_Height = i4853[3]
  return i4852
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i4856 = root || request.c( 'TMPro.TMP_Character' )
  var i4857 = data
  i4856.m_ElementType = i4857[0]
  i4856.m_Unicode = i4857[1]
  i4856.m_GlyphIndex = i4857[2]
  i4856.m_Scale = i4857[3]
  return i4856
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i4862 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i4863 = data
  var i4865 = i4863[0]
  var i4864 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MultipleSubstitutionRecord')))
  for(var i = 0; i < i4865.length; i += 1) {
    i4864.add(request.d('TMPro.MultipleSubstitutionRecord', i4865[i + 0]));
  }
  i4862.m_MultipleSubstitutionRecords = i4864
  var i4867 = i4863[1]
  var i4866 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.LigatureSubstitutionRecord')))
  for(var i = 0; i < i4867.length; i += 1) {
    i4866.add(request.d('TMPro.LigatureSubstitutionRecord', i4867[i + 0]));
  }
  i4862.m_LigatureSubstitutionRecords = i4866
  var i4869 = i4863[2]
  var i4868 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i4869.length; i += 1) {
    i4868.add(request.d('UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord', i4869[i + 0]));
  }
  i4862.m_GlyphPairAdjustmentRecords = i4868
  var i4871 = i4863[3]
  var i4870 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToBaseAdjustmentRecord')))
  for(var i = 0; i < i4871.length; i += 1) {
    i4870.add(request.d('TMPro.MarkToBaseAdjustmentRecord', i4871[i + 0]));
  }
  i4862.m_MarkToBaseAdjustmentRecords = i4870
  var i4873 = i4863[4]
  var i4872 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.MarkToMarkAdjustmentRecord')))
  for(var i = 0; i < i4873.length; i += 1) {
    i4872.add(request.d('TMPro.MarkToMarkAdjustmentRecord', i4873[i + 0]));
  }
  i4862.m_MarkToMarkAdjustmentRecords = i4872
  return i4862
}

Deserializers["TMPro.MultipleSubstitutionRecord"] = function (request, data, root) {
  var i4876 = root || request.c( 'TMPro.MultipleSubstitutionRecord' )
  var i4877 = data
  i4876.m_TargetGlyphID = i4877[0]
  i4876.m_SubstituteGlyphIDs = i4877[1]
  return i4876
}

Deserializers["TMPro.LigatureSubstitutionRecord"] = function (request, data, root) {
  var i4880 = root || request.c( 'TMPro.LigatureSubstitutionRecord' )
  var i4881 = data
  i4880.m_ComponentGlyphIDs = i4881[0]
  i4880.m_LigatureGlyphID = i4881[1]
  return i4880
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i4884 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord' )
  var i4885 = data
  i4884.m_FirstAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i4885[0], i4884.m_FirstAdjustmentRecord)
  i4884.m_SecondAdjustmentRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord', i4885[1], i4884.m_SecondAdjustmentRecord)
  i4884.m_FeatureLookupFlags = i4885[2]
  return i4884
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord"] = function (request, data, root) {
  var i4886 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord' )
  var i4887 = data
  i4886.m_GlyphIndex = i4887[0]
  i4886.m_GlyphValueRecord = request.d('UnityEngine.TextCore.LowLevel.GlyphValueRecord', i4887[1], i4886.m_GlyphValueRecord)
  return i4886
}

Deserializers["UnityEngine.TextCore.LowLevel.GlyphValueRecord"] = function (request, data, root) {
  var i4888 = root || request.c( 'UnityEngine.TextCore.LowLevel.GlyphValueRecord' )
  var i4889 = data
  i4888.m_XPlacement = i4889[0]
  i4888.m_YPlacement = i4889[1]
  i4888.m_XAdvance = i4889[2]
  i4888.m_YAdvance = i4889[3]
  return i4888
}

Deserializers["TMPro.MarkToBaseAdjustmentRecord"] = function (request, data, root) {
  var i4892 = root || request.c( 'TMPro.MarkToBaseAdjustmentRecord' )
  var i4893 = data
  i4892.m_BaseGlyphID = i4893[0]
  i4892.m_BaseGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i4893[1], i4892.m_BaseGlyphAnchorPoint)
  i4892.m_MarkGlyphID = i4893[2]
  i4892.m_MarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i4893[3], i4892.m_MarkPositionAdjustment)
  return i4892
}

Deserializers["TMPro.GlyphAnchorPoint"] = function (request, data, root) {
  var i4894 = root || request.c( 'TMPro.GlyphAnchorPoint' )
  var i4895 = data
  i4894.m_XCoordinate = i4895[0]
  i4894.m_YCoordinate = i4895[1]
  return i4894
}

Deserializers["TMPro.MarkPositionAdjustment"] = function (request, data, root) {
  var i4896 = root || request.c( 'TMPro.MarkPositionAdjustment' )
  var i4897 = data
  i4896.m_XPositionAdjustment = i4897[0]
  i4896.m_YPositionAdjustment = i4897[1]
  return i4896
}

Deserializers["TMPro.MarkToMarkAdjustmentRecord"] = function (request, data, root) {
  var i4900 = root || request.c( 'TMPro.MarkToMarkAdjustmentRecord' )
  var i4901 = data
  i4900.m_BaseMarkGlyphID = i4901[0]
  i4900.m_BaseMarkGlyphAnchorPoint = request.d('TMPro.GlyphAnchorPoint', i4901[1], i4900.m_BaseMarkGlyphAnchorPoint)
  i4900.m_CombiningMarkGlyphID = i4901[2]
  i4900.m_CombiningMarkPositionAdjustment = request.d('TMPro.MarkPositionAdjustment', i4901[3], i4900.m_CombiningMarkPositionAdjustment)
  return i4900
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i4906 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i4907 = data
  request.r(i4907[0], i4907[1], 0, i4906, 'regularTypeface')
  request.r(i4907[2], i4907[3], 0, i4906, 'italicTypeface')
  return i4906
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i4908 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i4909 = data
  i4908.Name = i4909[0]
  i4908.PointSize = i4909[1]
  i4908.Scale = i4909[2]
  i4908.CharacterCount = i4909[3]
  i4908.LineHeight = i4909[4]
  i4908.Baseline = i4909[5]
  i4908.Ascender = i4909[6]
  i4908.CapHeight = i4909[7]
  i4908.Descender = i4909[8]
  i4908.CenterLine = i4909[9]
  i4908.SuperscriptOffset = i4909[10]
  i4908.SubscriptOffset = i4909[11]
  i4908.SubSize = i4909[12]
  i4908.Underline = i4909[13]
  i4908.UnderlineThickness = i4909[14]
  i4908.strikethrough = i4909[15]
  i4908.strikethroughThickness = i4909[16]
  i4908.TabWidth = i4909[17]
  i4908.Padding = i4909[18]
  i4908.AtlasWidth = i4909[19]
  i4908.AtlasHeight = i4909[20]
  return i4908
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i4912 = root || request.c( 'TMPro.TMP_Glyph' )
  var i4913 = data
  i4912.id = i4913[0]
  i4912.x = i4913[1]
  i4912.y = i4913[2]
  i4912.width = i4913[3]
  i4912.height = i4913[4]
  i4912.xOffset = i4913[5]
  i4912.yOffset = i4913[6]
  i4912.xAdvance = i4913[7]
  i4912.scale = i4913[8]
  return i4912
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i4914 = root || request.c( 'TMPro.KerningTable' )
  var i4915 = data
  var i4917 = i4915[0]
  var i4916 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i4917.length; i += 1) {
    i4916.add(request.d('TMPro.KerningPair', i4917[i + 0]));
  }
  i4914.kerningPairs = i4916
  return i4914
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i4920 = root || request.c( 'TMPro.KerningPair' )
  var i4921 = data
  i4920.xOffset = i4921[0]
  i4920.m_FirstGlyph = i4921[1]
  i4920.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i4921[2], i4920.m_FirstGlyphAdjustments)
  i4920.m_SecondGlyph = i4921[3]
  i4920.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i4921[4], i4920.m_SecondGlyphAdjustments)
  i4920.m_IgnoreSpacingAdjustments = !!i4921[5]
  return i4920
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i4922 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i4923 = data
  i4922.m_FaceIndex = i4923[0]
  i4922.m_FamilyName = i4923[1]
  i4922.m_StyleName = i4923[2]
  i4922.m_PointSize = i4923[3]
  i4922.m_Scale = i4923[4]
  i4922.m_UnitsPerEM = i4923[5]
  i4922.m_LineHeight = i4923[6]
  i4922.m_AscentLine = i4923[7]
  i4922.m_CapLine = i4923[8]
  i4922.m_MeanLine = i4923[9]
  i4922.m_Baseline = i4923[10]
  i4922.m_DescentLine = i4923[11]
  i4922.m_SuperscriptOffset = i4923[12]
  i4922.m_SuperscriptSize = i4923[13]
  i4922.m_SubscriptOffset = i4923[14]
  i4922.m_SubscriptSize = i4923[15]
  i4922.m_UnderlineOffset = i4923[16]
  i4922.m_UnderlineThickness = i4923[17]
  i4922.m_StrikethroughOffset = i4923[18]
  i4922.m_StrikethroughThickness = i4923[19]
  i4922.m_TabWidth = i4923[20]
  return i4922
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i4924 = root || request.c( 'TMPro.TMP_Settings' )
  var i4925 = data
  i4924.assetVersion = i4925[0]
  i4924.m_TextWrappingMode = i4925[1]
  i4924.m_enableKerning = !!i4925[2]
  var i4927 = i4925[3]
  var i4926 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.OTL_FeatureTag')))
  for(var i = 0; i < i4927.length; i += 1) {
    i4926.add(i4927[i + 0]);
  }
  i4924.m_ActiveFontFeatures = i4926
  i4924.m_enableExtraPadding = !!i4925[4]
  i4924.m_enableTintAllSprites = !!i4925[5]
  i4924.m_enableParseEscapeCharacters = !!i4925[6]
  i4924.m_EnableRaycastTarget = !!i4925[7]
  i4924.m_GetFontFeaturesAtRuntime = !!i4925[8]
  i4924.m_missingGlyphCharacter = i4925[9]
  i4924.m_ClearDynamicDataOnBuild = !!i4925[10]
  i4924.m_warningsDisabled = !!i4925[11]
  request.r(i4925[12], i4925[13], 0, i4924, 'm_defaultFontAsset')
  i4924.m_defaultFontAssetPath = i4925[14]
  i4924.m_defaultFontSize = i4925[15]
  i4924.m_defaultAutoSizeMinRatio = i4925[16]
  i4924.m_defaultAutoSizeMaxRatio = i4925[17]
  i4924.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i4925[18], i4925[19] )
  i4924.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i4925[20], i4925[21] )
  i4924.m_autoSizeTextContainer = !!i4925[22]
  i4924.m_IsTextObjectScaleStatic = !!i4925[23]
  var i4929 = i4925[24]
  var i4928 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i4929.length; i += 2) {
  request.r(i4929[i + 0], i4929[i + 1], 1, i4928, '')
  }
  i4924.m_fallbackFontAssets = i4928
  i4924.m_matchMaterialPreset = !!i4925[25]
  i4924.m_HideSubTextObjects = !!i4925[26]
  request.r(i4925[27], i4925[28], 0, i4924, 'm_defaultSpriteAsset')
  i4924.m_defaultSpriteAssetPath = i4925[29]
  i4924.m_enableEmojiSupport = !!i4925[30]
  i4924.m_MissingCharacterSpriteUnicode = i4925[31]
  var i4931 = i4925[32]
  var i4930 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Asset')))
  for(var i = 0; i < i4931.length; i += 2) {
  request.r(i4931[i + 0], i4931[i + 1], 1, i4930, '')
  }
  i4924.m_EmojiFallbackTextAssets = i4930
  i4924.m_defaultColorGradientPresetsPath = i4925[33]
  request.r(i4925[34], i4925[35], 0, i4924, 'm_defaultStyleSheet')
  i4924.m_StyleSheetsResourcePath = i4925[36]
  request.r(i4925[37], i4925[38], 0, i4924, 'm_leadingCharacters')
  request.r(i4925[39], i4925[40], 0, i4924, 'm_followingCharacters')
  i4924.m_UseModernHangulLineBreakingRules = !!i4925[41]
  return i4924
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i4934 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i4935 = data
  request.r(i4935[0], i4935[1], 0, i4934, 'spriteSheet')
  var i4937 = i4935[2]
  var i4936 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i4937.length; i += 1) {
    i4936.add(request.d('TMPro.TMP_Sprite', i4937[i + 0]));
  }
  i4934.spriteInfoList = i4936
  var i4939 = i4935[3]
  var i4938 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i4939.length; i += 2) {
  request.r(i4939[i + 0], i4939[i + 1], 1, i4938, '')
  }
  i4934.fallbackSpriteAssets = i4938
  var i4941 = i4935[4]
  var i4940 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i4941.length; i += 1) {
    i4940.add(request.d('TMPro.TMP_SpriteCharacter', i4941[i + 0]));
  }
  i4934.m_SpriteCharacterTable = i4940
  var i4943 = i4935[5]
  var i4942 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i4943.length; i += 1) {
    i4942.add(request.d('TMPro.TMP_SpriteGlyph', i4943[i + 0]));
  }
  i4934.m_GlyphTable = i4942
  i4934.m_Version = i4935[6]
  i4934.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i4935[7], i4934.m_FaceInfo)
  request.r(i4935[8], i4935[9], 0, i4934, 'm_Material')
  return i4934
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i4946 = root || request.c( 'TMPro.TMP_Sprite' )
  var i4947 = data
  i4946.name = i4947[0]
  i4946.hashCode = i4947[1]
  i4946.unicode = i4947[2]
  i4946.pivot = new pc.Vec2( i4947[3], i4947[4] )
  request.r(i4947[5], i4947[6], 0, i4946, 'sprite')
  i4946.id = i4947[7]
  i4946.x = i4947[8]
  i4946.y = i4947[9]
  i4946.width = i4947[10]
  i4946.height = i4947[11]
  i4946.xOffset = i4947[12]
  i4946.yOffset = i4947[13]
  i4946.xAdvance = i4947[14]
  i4946.scale = i4947[15]
  return i4946
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i4952 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i4953 = data
  i4952.m_Name = i4953[0]
  i4952.m_ElementType = i4953[1]
  i4952.m_Unicode = i4953[2]
  i4952.m_GlyphIndex = i4953[3]
  i4952.m_Scale = i4953[4]
  return i4952
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i4956 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i4957 = data
  request.r(i4957[0], i4957[1], 0, i4956, 'sprite')
  i4956.m_Index = i4957[2]
  i4956.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i4957[3], i4956.m_Metrics)
  i4956.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i4957[4], i4956.m_GlyphRect)
  i4956.m_Scale = i4957[5]
  i4956.m_AtlasIndex = i4957[6]
  i4956.m_ClassDefinitionType = i4957[7]
  return i4956
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i4958 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i4959 = data
  var i4961 = i4959[0]
  var i4960 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i4961.length; i += 1) {
    i4960.add(request.d('TMPro.TMP_Style', i4961[i + 0]));
  }
  i4958.m_StyleList = i4960
  return i4958
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i4964 = root || request.c( 'TMPro.TMP_Style' )
  var i4965 = data
  i4964.m_Name = i4965[0]
  i4964.m_HashCode = i4965[1]
  i4964.m_OpeningDefinition = i4965[2]
  i4964.m_ClosingDefinition = i4965[3]
  i4964.m_OpeningTagArray = i4965[4]
  i4964.m_ClosingTagArray = i4965[5]
  return i4964
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i4966 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i4967 = data
  var i4969 = i4967[0]
  var i4968 = []
  for(var i = 0; i < i4969.length; i += 1) {
    i4968.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i4969[i + 0]) );
  }
  i4966.files = i4968
  i4966.componentToPrefabIds = i4967[1]
  return i4966
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i4972 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i4973 = data
  i4972.path = i4973[0]
  request.r(i4973[1], i4973[2], 0, i4972, 'unityObject')
  return i4972
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i4974 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i4975 = data
  var i4977 = i4975[0]
  var i4976 = []
  for(var i = 0; i < i4977.length; i += 1) {
    i4976.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i4977[i + 0]) );
  }
  i4974.scriptsExecutionOrder = i4976
  var i4979 = i4975[1]
  var i4978 = []
  for(var i = 0; i < i4979.length; i += 1) {
    i4978.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i4979[i + 0]) );
  }
  i4974.sortingLayers = i4978
  var i4981 = i4975[2]
  var i4980 = []
  for(var i = 0; i < i4981.length; i += 1) {
    i4980.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i4981[i + 0]) );
  }
  i4974.cullingLayers = i4980
  i4974.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i4975[3], i4974.timeSettings)
  i4974.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i4975[4], i4974.physicsSettings)
  i4974.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i4975[5], i4974.physics2DSettings)
  i4974.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i4975[6], i4974.qualitySettings)
  i4974.enableRealtimeShadows = !!i4975[7]
  i4974.enableAutoInstancing = !!i4975[8]
  i4974.enableStaticBatching = !!i4975[9]
  i4974.enableDynamicBatching = !!i4975[10]
  i4974.usePreservativeDynamicBatching = !!i4975[11]
  i4974.lightmapEncodingQuality = i4975[12]
  i4974.desiredColorSpace = i4975[13]
  var i4983 = i4975[14]
  var i4982 = []
  for(var i = 0; i < i4983.length; i += 1) {
    i4982.push( i4983[i + 0] );
  }
  i4974.allTags = i4982
  return i4974
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i4986 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i4987 = data
  i4986.name = i4987[0]
  i4986.value = i4987[1]
  return i4986
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i4990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i4991 = data
  i4990.id = i4991[0]
  i4990.name = i4991[1]
  i4990.value = i4991[2]
  return i4990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i4994 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i4995 = data
  i4994.id = i4995[0]
  i4994.name = i4995[1]
  return i4994
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i4996 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i4997 = data
  i4996.fixedDeltaTime = i4997[0]
  i4996.maximumDeltaTime = i4997[1]
  i4996.timeScale = i4997[2]
  i4996.maximumParticleTimestep = i4997[3]
  return i4996
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i4998 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i4999 = data
  i4998.gravity = new pc.Vec3( i4999[0], i4999[1], i4999[2] )
  i4998.defaultSolverIterations = i4999[3]
  i4998.bounceThreshold = i4999[4]
  i4998.autoSyncTransforms = !!i4999[5]
  i4998.autoSimulation = !!i4999[6]
  var i5001 = i4999[7]
  var i5000 = []
  for(var i = 0; i < i5001.length; i += 1) {
    i5000.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i5001[i + 0]) );
  }
  i4998.collisionMatrix = i5000
  return i4998
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i5004 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i5005 = data
  i5004.enabled = !!i5005[0]
  i5004.layerId = i5005[1]
  i5004.otherLayerId = i5005[2]
  return i5004
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i5006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i5007 = data
  request.r(i5007[0], i5007[1], 0, i5006, 'material')
  i5006.gravity = new pc.Vec2( i5007[2], i5007[3] )
  i5006.positionIterations = i5007[4]
  i5006.velocityIterations = i5007[5]
  i5006.velocityThreshold = i5007[6]
  i5006.maxLinearCorrection = i5007[7]
  i5006.maxAngularCorrection = i5007[8]
  i5006.maxTranslationSpeed = i5007[9]
  i5006.maxRotationSpeed = i5007[10]
  i5006.baumgarteScale = i5007[11]
  i5006.baumgarteTOIScale = i5007[12]
  i5006.timeToSleep = i5007[13]
  i5006.linearSleepTolerance = i5007[14]
  i5006.angularSleepTolerance = i5007[15]
  i5006.defaultContactOffset = i5007[16]
  i5006.autoSimulation = !!i5007[17]
  i5006.queriesHitTriggers = !!i5007[18]
  i5006.queriesStartInColliders = !!i5007[19]
  i5006.callbacksOnDisable = !!i5007[20]
  i5006.reuseCollisionCallbacks = !!i5007[21]
  i5006.autoSyncTransforms = !!i5007[22]
  var i5009 = i5007[23]
  var i5008 = []
  for(var i = 0; i < i5009.length; i += 1) {
    i5008.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i5009[i + 0]) );
  }
  i5006.collisionMatrix = i5008
  return i5006
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i5012 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i5013 = data
  i5012.enabled = !!i5013[0]
  i5012.layerId = i5013[1]
  i5012.otherLayerId = i5013[2]
  return i5012
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i5014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i5015 = data
  var i5017 = i5015[0]
  var i5016 = []
  for(var i = 0; i < i5017.length; i += 1) {
    i5016.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i5017[i + 0]) );
  }
  i5014.qualityLevels = i5016
  var i5019 = i5015[1]
  var i5018 = []
  for(var i = 0; i < i5019.length; i += 1) {
    i5018.push( i5019[i + 0] );
  }
  i5014.names = i5018
  i5014.shadows = i5015[2]
  i5014.anisotropicFiltering = i5015[3]
  i5014.antiAliasing = i5015[4]
  i5014.lodBias = i5015[5]
  i5014.shadowCascades = i5015[6]
  i5014.shadowDistance = i5015[7]
  i5014.shadowmaskMode = i5015[8]
  i5014.shadowProjection = i5015[9]
  i5014.shadowResolution = i5015[10]
  i5014.softParticles = !!i5015[11]
  i5014.softVegetation = !!i5015[12]
  i5014.activeColorSpace = i5015[13]
  i5014.desiredColorSpace = i5015[14]
  i5014.masterTextureLimit = i5015[15]
  i5014.maxQueuedFrames = i5015[16]
  i5014.particleRaycastBudget = i5015[17]
  i5014.pixelLightCount = i5015[18]
  i5014.realtimeReflectionProbes = !!i5015[19]
  i5014.shadowCascade2Split = i5015[20]
  i5014.shadowCascade4Split = new pc.Vec3( i5015[21], i5015[22], i5015[23] )
  i5014.streamingMipmapsActive = !!i5015[24]
  i5014.vSyncCount = i5015[25]
  i5014.asyncUploadBufferSize = i5015[26]
  i5014.asyncUploadTimeSlice = i5015[27]
  i5014.billboardsFaceCameraPosition = !!i5015[28]
  i5014.shadowNearPlaneOffset = i5015[29]
  i5014.streamingMipmapsMemoryBudget = i5015[30]
  i5014.maximumLODLevel = i5015[31]
  i5014.streamingMipmapsAddAllCameras = !!i5015[32]
  i5014.streamingMipmapsMaxLevelReduction = i5015[33]
  i5014.streamingMipmapsRenderersPerFrame = i5015[34]
  i5014.resolutionScalingFixedDPIFactor = i5015[35]
  i5014.streamingMipmapsMaxFileIORequests = i5015[36]
  i5014.currentQualityLevel = i5015[37]
  return i5014
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i5022 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i5023 = data
  i5022.name = i5023[0]
  var i5025 = i5023[1]
  var i5024 = []
  for(var i = 0; i < i5025.length; i += 1) {
    i5024.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i5025[i + 0]) );
  }
  i5022.tos = i5024
  var i5027 = i5023[2]
  var i5026 = []
  for(var i = 0; i < i5027.length; i += 1) {
    i5026.push( i5027[i + 0] );
  }
  i5022.constant = i5026
  i5022.isValid = !!i5023[3]
  i5022.isHuman = !!i5023[4]
  i5022.hasRootMotion = !!i5023[5]
  return i5022
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i5030 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i5031 = data
  i5030.hash = i5031[0]
  i5030.path = i5031[1]
  return i5030
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i5034 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i5035 = data
  i5034.weight = i5035[0]
  i5034.vertices = i5035[1]
  i5034.normals = i5035[2]
  i5034.tangents = i5035[3]
  return i5034
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i5036 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i5037 = data
  request.r(i5037[0], i5037[1], 0, i5036, 'm_ObjectArgument')
  i5036.m_ObjectArgumentAssemblyTypeName = i5037[2]
  i5036.m_IntArgument = i5037[3]
  i5036.m_FloatArgument = i5037[4]
  i5036.m_StringArgument = i5037[5]
  i5036.m_BoolArgument = !!i5037[6]
  return i5036
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i5038 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i5039 = data
  i5038.xPlacement = i5039[0]
  i5038.yPlacement = i5039[1]
  i5038.xAdvance = i5039[2]
  i5038.yAdvance = i5039[3]
  return i5038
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

Deserializers.creativeName = "C1_2611_TamNTM_TE_V07_DungNV";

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

Deserializers.buildID = "325e3393-6e51-425e-8bd0-3cf320ec1638";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["Unity","AI","Navigation","NavMeshModifierVolume","ClearNavMeshModifiers"],["Unity","AI","Navigation","NavMeshLink","ClearTrackedList"],["Unity","AI","Navigation","NavMeshSurface","ClearNavMeshSurfaces"],["Unity","AI","Navigation","NavMeshModifier","ClearNavMeshModifiers"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[],[],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

