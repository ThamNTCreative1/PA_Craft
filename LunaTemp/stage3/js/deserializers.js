var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i2520 = root || request.c( 'UnityEngine.JointSpring' )
  var i2521 = data
  i2520.spring = i2521[0]
  i2520.damper = i2521[1]
  i2520.targetPosition = i2521[2]
  return i2520
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i2522 = root || request.c( 'UnityEngine.JointMotor' )
  var i2523 = data
  i2522.m_TargetVelocity = i2523[0]
  i2522.m_Force = i2523[1]
  i2522.m_FreeSpin = i2523[2]
  return i2522
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i2524 = root || request.c( 'UnityEngine.JointLimits' )
  var i2525 = data
  i2524.m_Min = i2525[0]
  i2524.m_Max = i2525[1]
  i2524.m_Bounciness = i2525[2]
  i2524.m_BounceMinVelocity = i2525[3]
  i2524.m_ContactDistance = i2525[4]
  i2524.minBounce = i2525[5]
  i2524.maxBounce = i2525[6]
  return i2524
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i2526 = root || request.c( 'UnityEngine.JointDrive' )
  var i2527 = data
  i2526.m_PositionSpring = i2527[0]
  i2526.m_PositionDamper = i2527[1]
  i2526.m_MaximumForce = i2527[2]
  i2526.m_UseAcceleration = i2527[3]
  return i2526
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i2528 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i2529 = data
  i2528.m_Spring = i2529[0]
  i2528.m_Damper = i2529[1]
  return i2528
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i2530 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i2531 = data
  i2530.m_Limit = i2531[0]
  i2530.m_Bounciness = i2531[1]
  i2530.m_ContactDistance = i2531[2]
  return i2530
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i2532 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i2533 = data
  i2532.m_ExtremumSlip = i2533[0]
  i2532.m_ExtremumValue = i2533[1]
  i2532.m_AsymptoteSlip = i2533[2]
  i2532.m_AsymptoteValue = i2533[3]
  i2532.m_Stiffness = i2533[4]
  return i2532
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i2534 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i2535 = data
  i2534.m_LowerAngle = i2535[0]
  i2534.m_UpperAngle = i2535[1]
  return i2534
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i2536 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i2537 = data
  i2536.m_MotorSpeed = i2537[0]
  i2536.m_MaximumMotorTorque = i2537[1]
  return i2536
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i2538 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i2539 = data
  i2538.m_DampingRatio = i2539[0]
  i2538.m_Frequency = i2539[1]
  i2538.m_Angle = i2539[2]
  return i2538
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i2540 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i2541 = data
  i2540.m_LowerTranslation = i2541[0]
  i2540.m_UpperTranslation = i2541[1]
  return i2540
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i2542 = root || new pc.UnityMaterial()
  var i2543 = data
  i2542.name = i2543[0]
  request.r(i2543[1], i2543[2], 0, i2542, 'shader')
  i2542.renderQueue = i2543[3]
  i2542.enableInstancing = !!i2543[4]
  var i2545 = i2543[5]
  var i2544 = []
  for(var i = 0; i < i2545.length; i += 1) {
    i2544.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i2545[i + 0]) );
  }
  i2542.floatParameters = i2544
  var i2547 = i2543[6]
  var i2546 = []
  for(var i = 0; i < i2547.length; i += 1) {
    i2546.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i2547[i + 0]) );
  }
  i2542.colorParameters = i2546
  var i2549 = i2543[7]
  var i2548 = []
  for(var i = 0; i < i2549.length; i += 1) {
    i2548.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i2549[i + 0]) );
  }
  i2542.vectorParameters = i2548
  var i2551 = i2543[8]
  var i2550 = []
  for(var i = 0; i < i2551.length; i += 1) {
    i2550.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i2551[i + 0]) );
  }
  i2542.textureParameters = i2550
  var i2553 = i2543[9]
  var i2552 = []
  for(var i = 0; i < i2553.length; i += 1) {
    i2552.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i2553[i + 0]) );
  }
  i2542.materialFlags = i2552
  return i2542
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i2556 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i2557 = data
  i2556.name = i2557[0]
  i2556.value = i2557[1]
  return i2556
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i2560 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i2561 = data
  i2560.name = i2561[0]
  i2560.value = new pc.Color(i2561[1], i2561[2], i2561[3], i2561[4])
  return i2560
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i2564 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i2565 = data
  i2564.name = i2565[0]
  i2564.value = new pc.Vec4( i2565[1], i2565[2], i2565[3], i2565[4] )
  return i2564
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i2568 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i2569 = data
  i2568.name = i2569[0]
  request.r(i2569[1], i2569[2], 0, i2568, 'value')
  return i2568
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i2572 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i2573 = data
  i2572.name = i2573[0]
  i2572.enabled = !!i2573[1]
  return i2572
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i2574 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i2575 = data
  i2574.name = i2575[0]
  i2574.width = i2575[1]
  i2574.height = i2575[2]
  i2574.mipmapCount = i2575[3]
  i2574.anisoLevel = i2575[4]
  i2574.filterMode = i2575[5]
  i2574.hdr = !!i2575[6]
  i2574.format = i2575[7]
  i2574.wrapMode = i2575[8]
  i2574.alphaIsTransparency = !!i2575[9]
  i2574.alphaSource = i2575[10]
  i2574.graphicsFormat = i2575[11]
  i2574.sRGBTexture = !!i2575[12]
  i2574.desiredColorSpace = i2575[13]
  i2574.wrapU = i2575[14]
  i2574.wrapV = i2575[15]
  return i2574
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i2576 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i2577 = data
  i2576.position = new pc.Vec3( i2577[0], i2577[1], i2577[2] )
  i2576.scale = new pc.Vec3( i2577[3], i2577[4], i2577[5] )
  i2576.rotation = new pc.Quat(i2577[6], i2577[7], i2577[8], i2577[9])
  return i2576
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i2578 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i2579 = data
  request.r(i2579[0], i2579[1], 0, i2578, 'sharedMesh')
  return i2578
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i2580 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i2581 = data
  request.r(i2581[0], i2581[1], 0, i2580, 'additionalVertexStreams')
  i2580.enabled = !!i2581[2]
  request.r(i2581[3], i2581[4], 0, i2580, 'sharedMaterial')
  var i2583 = i2581[5]
  var i2582 = []
  for(var i = 0; i < i2583.length; i += 2) {
  request.r(i2583[i + 0], i2583[i + 1], 2, i2582, '')
  }
  i2580.sharedMaterials = i2582
  i2580.receiveShadows = !!i2581[6]
  i2580.shadowCastingMode = i2581[7]
  i2580.sortingLayerID = i2581[8]
  i2580.sortingOrder = i2581[9]
  i2580.lightmapIndex = i2581[10]
  i2580.lightmapSceneIndex = i2581[11]
  i2580.lightmapScaleOffset = new pc.Vec4( i2581[12], i2581[13], i2581[14], i2581[15] )
  i2580.lightProbeUsage = i2581[16]
  i2580.reflectionProbeUsage = i2581[17]
  return i2580
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i2586 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i2587 = data
  i2586.name = i2587[0]
  i2586.tagId = i2587[1]
  i2586.enabled = !!i2587[2]
  i2586.isStatic = !!i2587[3]
  i2586.layer = i2587[4]
  return i2586
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshCollider"] = function (request, data, root) {
  var i2588 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshCollider' )
  var i2589 = data
  request.r(i2589[0], i2589[1], 0, i2588, 'sharedMesh')
  i2588.convex = !!i2589[2]
  i2588.enabled = !!i2589[3]
  i2588.isTrigger = !!i2589[4]
  request.r(i2589[5], i2589[6], 0, i2588, 'material')
  return i2588
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i2590 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i2591 = data
  i2590.center = new pc.Vec3( i2591[0], i2591[1], i2591[2] )
  i2590.size = new pc.Vec3( i2591[3], i2591[4], i2591[5] )
  i2590.enabled = !!i2591[6]
  i2590.isTrigger = !!i2591[7]
  request.r(i2591[8], i2591[9], 0, i2590, 'material')
  return i2590
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i2592 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i2593 = data
  i2592.name = i2593[0]
  i2592.halfPrecision = !!i2593[1]
  i2592.useSimplification = !!i2593[2]
  i2592.useUInt32IndexFormat = !!i2593[3]
  i2592.vertexCount = i2593[4]
  i2592.aabb = i2593[5]
  var i2595 = i2593[6]
  var i2594 = []
  for(var i = 0; i < i2595.length; i += 1) {
    i2594.push( !!i2595[i + 0] );
  }
  i2592.streams = i2594
  i2592.vertices = i2593[7]
  var i2597 = i2593[8]
  var i2596 = []
  for(var i = 0; i < i2597.length; i += 1) {
    i2596.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i2597[i + 0]) );
  }
  i2592.subMeshes = i2596
  var i2599 = i2593[9]
  var i2598 = []
  for(var i = 0; i < i2599.length; i += 16) {
    i2598.push( new pc.Mat4().setData(i2599[i + 0], i2599[i + 1], i2599[i + 2], i2599[i + 3],  i2599[i + 4], i2599[i + 5], i2599[i + 6], i2599[i + 7],  i2599[i + 8], i2599[i + 9], i2599[i + 10], i2599[i + 11],  i2599[i + 12], i2599[i + 13], i2599[i + 14], i2599[i + 15]) );
  }
  i2592.bindposes = i2598
  var i2601 = i2593[10]
  var i2600 = []
  for(var i = 0; i < i2601.length; i += 1) {
    i2600.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i2601[i + 0]) );
  }
  i2592.blendShapes = i2600
  return i2592
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i2606 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i2607 = data
  i2606.triangles = i2607[0]
  return i2606
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i2612 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i2613 = data
  i2612.name = i2613[0]
  var i2615 = i2613[1]
  var i2614 = []
  for(var i = 0; i < i2615.length; i += 1) {
    i2614.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i2615[i + 0]) );
  }
  i2612.frames = i2614
  return i2612
}

Deserializers["CharacterWalker"] = function (request, data, root) {
  var i2616 = root || request.c( 'CharacterWalker' )
  var i2617 = data
  i2616.speed = i2617[0]
  i2616.speedMultiplier = i2617[1]
  i2616.turnSpeed = i2617[2]
  i2616.swingAngle = i2617[3]
  i2616.swingFreq = i2617[4]
  i2616.bobBody = !!i2617[5]
  i2616.externalControl = !!i2617[6]
  i2616.externalMoving = !!i2617[7]
  return i2616
}

Deserializers["HeroMover"] = function (request, data, root) {
  var i2618 = root || request.c( 'HeroMover' )
  var i2619 = data
  request.r(i2619[0], i2619[1], 0, i2618, 'walker')
  request.r(i2619[2], i2619[3], 0, i2618, 'joystick')
  request.r(i2619[4], i2619[5], 0, i2618, 'cam')
  request.r(i2619[6], i2619[7], 0, i2618, 'builder')
  i2618.speed = i2619[8]
  i2618.turnSpeed = i2619[9]
  i2618.jumpHeight = i2619[10]
  i2618.jumpTime = i2619[11]
  i2618.minXZ = new pc.Vec2( i2619[12], i2619[13] )
  i2618.maxXZ = new pc.Vec2( i2619[14], i2619[15] )
  return i2618
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i2620 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i2621 = data
  i2620.name = i2621[0]
  i2620.atlasId = i2621[1]
  i2620.mipmapCount = i2621[2]
  i2620.hdr = !!i2621[3]
  i2620.size = i2621[4]
  i2620.anisoLevel = i2621[5]
  i2620.filterMode = i2621[6]
  var i2623 = i2621[7]
  var i2622 = []
  for(var i = 0; i < i2623.length; i += 4) {
    i2622.push( UnityEngine.Rect.MinMaxRect(i2623[i + 0], i2623[i + 1], i2623[i + 2], i2623[i + 3]) );
  }
  i2620.rects = i2622
  i2620.wrapU = i2621[8]
  i2620.wrapV = i2621[9]
  return i2620
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i2626 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i2627 = data
  i2626.name = i2627[0]
  i2626.index = i2627[1]
  i2626.startup = !!i2627[2]
  return i2626
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i2628 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i2629 = data
  i2628.aspect = i2629[0]
  i2628.orthographic = !!i2629[1]
  i2628.orthographicSize = i2629[2]
  i2628.backgroundColor = new pc.Color(i2629[3], i2629[4], i2629[5], i2629[6])
  i2628.nearClipPlane = i2629[7]
  i2628.farClipPlane = i2629[8]
  i2628.fieldOfView = i2629[9]
  i2628.depth = i2629[10]
  i2628.clearFlags = i2629[11]
  i2628.cullingMask = i2629[12]
  i2628.rect = i2629[13]
  request.r(i2629[14], i2629[15], 0, i2628, 'targetTexture')
  i2628.usePhysicalProperties = !!i2629[16]
  i2628.focalLength = i2629[17]
  i2628.sensorSize = new pc.Vec2( i2629[18], i2629[19] )
  i2628.lensShift = new pc.Vec2( i2629[20], i2629[21] )
  i2628.gateFit = i2629[22]
  i2628.commandBufferCount = i2629[23]
  i2628.cameraType = i2629[24]
  i2628.enabled = !!i2629[25]
  return i2628
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i2630 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i2631 = data
  i2630.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i2631[0], i2630.main)
  i2630.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i2631[1], i2630.colorBySpeed)
  i2630.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i2631[2], i2630.colorOverLifetime)
  i2630.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i2631[3], i2630.emission)
  i2630.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i2631[4], i2630.rotationBySpeed)
  i2630.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i2631[5], i2630.rotationOverLifetime)
  i2630.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i2631[6], i2630.shape)
  i2630.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i2631[7], i2630.sizeBySpeed)
  i2630.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i2631[8], i2630.sizeOverLifetime)
  i2630.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i2631[9], i2630.textureSheetAnimation)
  i2630.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i2631[10], i2630.velocityOverLifetime)
  i2630.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i2631[11], i2630.noise)
  i2630.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i2631[12], i2630.inheritVelocity)
  i2630.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i2631[13], i2630.forceOverLifetime)
  i2630.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i2631[14], i2630.limitVelocityOverLifetime)
  i2630.useAutoRandomSeed = !!i2631[15]
  i2630.randomSeed = i2631[16]
  return i2630
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i2632 = root || new pc.ParticleSystemMain()
  var i2633 = data
  i2632.duration = i2633[0]
  i2632.loop = !!i2633[1]
  i2632.prewarm = !!i2633[2]
  i2632.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[3], i2632.startDelay)
  i2632.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[4], i2632.startLifetime)
  i2632.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[5], i2632.startSpeed)
  i2632.startSize3D = !!i2633[6]
  i2632.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[7], i2632.startSizeX)
  i2632.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[8], i2632.startSizeY)
  i2632.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[9], i2632.startSizeZ)
  i2632.startRotation3D = !!i2633[10]
  i2632.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[11], i2632.startRotationX)
  i2632.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[12], i2632.startRotationY)
  i2632.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[13], i2632.startRotationZ)
  i2632.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2633[14], i2632.startColor)
  i2632.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2633[15], i2632.gravityModifier)
  i2632.simulationSpace = i2633[16]
  request.r(i2633[17], i2633[18], 0, i2632, 'customSimulationSpace')
  i2632.simulationSpeed = i2633[19]
  i2632.useUnscaledTime = !!i2633[20]
  i2632.scalingMode = i2633[21]
  i2632.playOnAwake = !!i2633[22]
  i2632.maxParticles = i2633[23]
  i2632.emitterVelocityMode = i2633[24]
  i2632.stopAction = i2633[25]
  return i2632
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i2634 = root || new pc.MinMaxCurve()
  var i2635 = data
  i2634.mode = i2635[0]
  i2634.curveMin = new pc.AnimationCurve( { keys_flow: i2635[1] } )
  i2634.curveMax = new pc.AnimationCurve( { keys_flow: i2635[2] } )
  i2634.curveMultiplier = i2635[3]
  i2634.constantMin = i2635[4]
  i2634.constantMax = i2635[5]
  return i2634
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i2636 = root || new pc.MinMaxGradient()
  var i2637 = data
  i2636.mode = i2637[0]
  i2636.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2637[1], i2636.gradientMin)
  i2636.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2637[2], i2636.gradientMax)
  i2636.colorMin = new pc.Color(i2637[3], i2637[4], i2637[5], i2637[6])
  i2636.colorMax = new pc.Color(i2637[7], i2637[8], i2637[9], i2637[10])
  return i2636
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i2638 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i2639 = data
  i2638.mode = i2639[0]
  var i2641 = i2639[1]
  var i2640 = []
  for(var i = 0; i < i2641.length; i += 1) {
    i2640.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i2641[i + 0]) );
  }
  i2638.colorKeys = i2640
  var i2643 = i2639[2]
  var i2642 = []
  for(var i = 0; i < i2643.length; i += 1) {
    i2642.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i2643[i + 0]) );
  }
  i2638.alphaKeys = i2642
  return i2638
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i2644 = root || new pc.ParticleSystemColorBySpeed()
  var i2645 = data
  i2644.enabled = !!i2645[0]
  i2644.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2645[1], i2644.color)
  i2644.range = new pc.Vec2( i2645[2], i2645[3] )
  return i2644
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i2648 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i2649 = data
  i2648.color = new pc.Color(i2649[0], i2649[1], i2649[2], i2649[3])
  i2648.time = i2649[4]
  return i2648
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i2652 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i2653 = data
  i2652.alpha = i2653[0]
  i2652.time = i2653[1]
  return i2652
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i2654 = root || new pc.ParticleSystemColorOverLifetime()
  var i2655 = data
  i2654.enabled = !!i2655[0]
  i2654.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2655[1], i2654.color)
  return i2654
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i2656 = root || new pc.ParticleSystemEmitter()
  var i2657 = data
  i2656.enabled = !!i2657[0]
  i2656.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2657[1], i2656.rateOverTime)
  i2656.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2657[2], i2656.rateOverDistance)
  var i2659 = i2657[3]
  var i2658 = []
  for(var i = 0; i < i2659.length; i += 1) {
    i2658.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i2659[i + 0]) );
  }
  i2656.bursts = i2658
  return i2656
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i2662 = root || new pc.ParticleSystemBurst()
  var i2663 = data
  i2662.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2663[0], i2662.count)
  i2662.cycleCount = i2663[1]
  i2662.minCount = i2663[2]
  i2662.maxCount = i2663[3]
  i2662.repeatInterval = i2663[4]
  i2662.time = i2663[5]
  return i2662
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i2664 = root || new pc.ParticleSystemRotationBySpeed()
  var i2665 = data
  i2664.enabled = !!i2665[0]
  i2664.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2665[1], i2664.x)
  i2664.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2665[2], i2664.y)
  i2664.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2665[3], i2664.z)
  i2664.separateAxes = !!i2665[4]
  i2664.range = new pc.Vec2( i2665[5], i2665[6] )
  return i2664
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i2666 = root || new pc.ParticleSystemRotationOverLifetime()
  var i2667 = data
  i2666.enabled = !!i2667[0]
  i2666.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2667[1], i2666.x)
  i2666.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2667[2], i2666.y)
  i2666.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2667[3], i2666.z)
  i2666.separateAxes = !!i2667[4]
  return i2666
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i2668 = root || new pc.ParticleSystemShape()
  var i2669 = data
  i2668.enabled = !!i2669[0]
  i2668.shapeType = i2669[1]
  i2668.randomDirectionAmount = i2669[2]
  i2668.sphericalDirectionAmount = i2669[3]
  i2668.randomPositionAmount = i2669[4]
  i2668.alignToDirection = !!i2669[5]
  i2668.radius = i2669[6]
  i2668.radiusMode = i2669[7]
  i2668.radiusSpread = i2669[8]
  i2668.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2669[9], i2668.radiusSpeed)
  i2668.radiusThickness = i2669[10]
  i2668.angle = i2669[11]
  i2668.length = i2669[12]
  i2668.boxThickness = new pc.Vec3( i2669[13], i2669[14], i2669[15] )
  i2668.meshShapeType = i2669[16]
  request.r(i2669[17], i2669[18], 0, i2668, 'mesh')
  request.r(i2669[19], i2669[20], 0, i2668, 'meshRenderer')
  request.r(i2669[21], i2669[22], 0, i2668, 'skinnedMeshRenderer')
  i2668.useMeshMaterialIndex = !!i2669[23]
  i2668.meshMaterialIndex = i2669[24]
  i2668.useMeshColors = !!i2669[25]
  i2668.normalOffset = i2669[26]
  i2668.arc = i2669[27]
  i2668.arcMode = i2669[28]
  i2668.arcSpread = i2669[29]
  i2668.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2669[30], i2668.arcSpeed)
  i2668.donutRadius = i2669[31]
  i2668.position = new pc.Vec3( i2669[32], i2669[33], i2669[34] )
  i2668.rotation = new pc.Vec3( i2669[35], i2669[36], i2669[37] )
  i2668.scale = new pc.Vec3( i2669[38], i2669[39], i2669[40] )
  return i2668
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i2670 = root || new pc.ParticleSystemSizeBySpeed()
  var i2671 = data
  i2670.enabled = !!i2671[0]
  i2670.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2671[1], i2670.x)
  i2670.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2671[2], i2670.y)
  i2670.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2671[3], i2670.z)
  i2670.separateAxes = !!i2671[4]
  i2670.range = new pc.Vec2( i2671[5], i2671[6] )
  return i2670
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i2672 = root || new pc.ParticleSystemSizeOverLifetime()
  var i2673 = data
  i2672.enabled = !!i2673[0]
  i2672.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2673[1], i2672.x)
  i2672.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2673[2], i2672.y)
  i2672.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2673[3], i2672.z)
  i2672.separateAxes = !!i2673[4]
  return i2672
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i2674 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i2675 = data
  i2674.enabled = !!i2675[0]
  i2674.mode = i2675[1]
  i2674.animation = i2675[2]
  i2674.numTilesX = i2675[3]
  i2674.numTilesY = i2675[4]
  i2674.useRandomRow = !!i2675[5]
  i2674.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2675[6], i2674.frameOverTime)
  i2674.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2675[7], i2674.startFrame)
  i2674.cycleCount = i2675[8]
  i2674.rowIndex = i2675[9]
  i2674.flipU = i2675[10]
  i2674.flipV = i2675[11]
  i2674.spriteCount = i2675[12]
  var i2677 = i2675[13]
  var i2676 = []
  for(var i = 0; i < i2677.length; i += 2) {
  request.r(i2677[i + 0], i2677[i + 1], 2, i2676, '')
  }
  i2674.sprites = i2676
  return i2674
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i2680 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i2681 = data
  i2680.enabled = !!i2681[0]
  i2680.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[1], i2680.x)
  i2680.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[2], i2680.y)
  i2680.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[3], i2680.z)
  i2680.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[4], i2680.radial)
  i2680.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[5], i2680.speedModifier)
  i2680.space = i2681[6]
  i2680.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[7], i2680.orbitalX)
  i2680.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[8], i2680.orbitalY)
  i2680.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[9], i2680.orbitalZ)
  i2680.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[10], i2680.orbitalOffsetX)
  i2680.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[11], i2680.orbitalOffsetY)
  i2680.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2681[12], i2680.orbitalOffsetZ)
  return i2680
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i2682 = root || new pc.ParticleSystemNoise()
  var i2683 = data
  i2682.enabled = !!i2683[0]
  i2682.separateAxes = !!i2683[1]
  i2682.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[2], i2682.strengthX)
  i2682.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[3], i2682.strengthY)
  i2682.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[4], i2682.strengthZ)
  i2682.frequency = i2683[5]
  i2682.damping = !!i2683[6]
  i2682.octaveCount = i2683[7]
  i2682.octaveMultiplier = i2683[8]
  i2682.octaveScale = i2683[9]
  i2682.quality = i2683[10]
  i2682.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[11], i2682.scrollSpeed)
  i2682.scrollSpeedMultiplier = i2683[12]
  i2682.remapEnabled = !!i2683[13]
  i2682.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[14], i2682.remapX)
  i2682.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[15], i2682.remapY)
  i2682.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[16], i2682.remapZ)
  i2682.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[17], i2682.positionAmount)
  i2682.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[18], i2682.rotationAmount)
  i2682.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2683[19], i2682.sizeAmount)
  return i2682
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i2684 = root || new pc.ParticleSystemInheritVelocity()
  var i2685 = data
  i2684.enabled = !!i2685[0]
  i2684.mode = i2685[1]
  i2684.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2685[2], i2684.curve)
  return i2684
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i2686 = root || new pc.ParticleSystemForceOverLifetime()
  var i2687 = data
  i2686.enabled = !!i2687[0]
  i2686.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2687[1], i2686.x)
  i2686.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2687[2], i2686.y)
  i2686.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2687[3], i2686.z)
  i2686.space = i2687[4]
  i2686.randomized = !!i2687[5]
  return i2686
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i2688 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i2689 = data
  i2688.enabled = !!i2689[0]
  i2688.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2689[1], i2688.limit)
  i2688.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2689[2], i2688.limitX)
  i2688.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2689[3], i2688.limitY)
  i2688.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2689[4], i2688.limitZ)
  i2688.dampen = i2689[5]
  i2688.separateAxes = !!i2689[6]
  i2688.space = i2689[7]
  i2688.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2689[8], i2688.drag)
  i2688.multiplyDragByParticleSize = !!i2689[9]
  i2688.multiplyDragByParticleVelocity = !!i2689[10]
  return i2688
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i2690 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i2691 = data
  request.r(i2691[0], i2691[1], 0, i2690, 'mesh')
  i2690.meshCount = i2691[2]
  i2690.activeVertexStreamsCount = i2691[3]
  i2690.alignment = i2691[4]
  i2690.renderMode = i2691[5]
  i2690.sortMode = i2691[6]
  i2690.lengthScale = i2691[7]
  i2690.velocityScale = i2691[8]
  i2690.cameraVelocityScale = i2691[9]
  i2690.normalDirection = i2691[10]
  i2690.sortingFudge = i2691[11]
  i2690.minParticleSize = i2691[12]
  i2690.maxParticleSize = i2691[13]
  i2690.pivot = new pc.Vec3( i2691[14], i2691[15], i2691[16] )
  request.r(i2691[17], i2691[18], 0, i2690, 'trailMaterial')
  i2690.applyActiveColorSpace = !!i2691[19]
  i2690.enabled = !!i2691[20]
  request.r(i2691[21], i2691[22], 0, i2690, 'sharedMaterial')
  var i2693 = i2691[23]
  var i2692 = []
  for(var i = 0; i < i2693.length; i += 2) {
  request.r(i2693[i + 0], i2693[i + 1], 2, i2692, '')
  }
  i2690.sharedMaterials = i2692
  i2690.receiveShadows = !!i2691[24]
  i2690.shadowCastingMode = i2691[25]
  i2690.sortingLayerID = i2691[26]
  i2690.sortingOrder = i2691[27]
  i2690.lightmapIndex = i2691[28]
  i2690.lightmapSceneIndex = i2691[29]
  i2690.lightmapScaleOffset = new pc.Vec4( i2691[30], i2691[31], i2691[32], i2691[33] )
  i2690.lightProbeUsage = i2691[34]
  i2690.reflectionProbeUsage = i2691[35]
  return i2690
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i2694 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i2695 = data
  i2694.type = i2695[0]
  i2694.color = new pc.Color(i2695[1], i2695[2], i2695[3], i2695[4])
  i2694.cullingMask = i2695[5]
  i2694.intensity = i2695[6]
  i2694.range = i2695[7]
  i2694.spotAngle = i2695[8]
  i2694.shadows = i2695[9]
  i2694.shadowNormalBias = i2695[10]
  i2694.shadowBias = i2695[11]
  i2694.shadowStrength = i2695[12]
  i2694.shadowResolution = i2695[13]
  i2694.lightmapBakeType = i2695[14]
  i2694.renderMode = i2695[15]
  request.r(i2695[16], i2695[17], 0, i2694, 'cookie')
  i2694.cookieSize = i2695[18]
  i2694.shadowNearPlane = i2695[19]
  i2694.occlusionMaskChannel = i2695[20]
  i2694.isBaked = !!i2695[21]
  i2694.mixedLightingMode = i2695[22]
  i2694.enabled = !!i2695[23]
  return i2694
}

Deserializers["UnityEngine.Rendering.Universal.UniversalAdditionalLightData"] = function (request, data, root) {
  var i2696 = root || request.c( 'UnityEngine.Rendering.Universal.UniversalAdditionalLightData' )
  var i2697 = data
  i2696.m_Version = i2697[0]
  i2696.m_UsePipelineSettings = !!i2697[1]
  i2696.m_AdditionalLightsShadowResolutionTier = i2697[2]
  i2696.m_LightLayerMask = i2697[3]
  i2696.m_RenderingLayers = i2697[4]
  i2696.m_CustomShadowLayers = !!i2697[5]
  i2696.m_ShadowLayerMask = i2697[6]
  i2696.m_ShadowRenderingLayers = i2697[7]
  i2696.m_LightCookieSize = new pc.Vec2( i2697[8], i2697[9] )
  i2696.m_LightCookieOffset = new pc.Vec2( i2697[10], i2697[11] )
  i2696.m_SoftShadowQuality = i2697[12]
  return i2696
}

Deserializers["PlayableConfig"] = function (request, data, root) {
  var i2698 = root || request.c( 'PlayableConfig' )
  var i2699 = data
  i2698.chooseText = i2699[0]
  i2698.moveHintText = i2699[1]
  i2698.lookHintText = i2699[2]
  i2698.selectHintText = i2699[3]
  i2698.placeHintText = i2699[4]
  i2698.endText = i2699[5]
  i2698.ctaText = i2699[6]
  i2698.moveText = i2699[7]
  i2698.hideHintAfter = i2699[8]
  i2698.introDuration = i2699[9]
  i2698.placeCountToEnd = i2699[10]
  i2698.timeToStore = i2699[11]
  i2698.autoStoreOnEnd = !!i2699[12]
  i2698.brightness = i2699[13]
  i2698.bgmOn = !!i2699[14]
  i2698.bgmVolume = i2699[15]
  i2698.sfxOn = !!i2699[16]
  i2698.sfxVolume = i2699[17]
  request.r(i2699[18], i2699[19], 0, i2698, 'bgmClip')
  i2698.npcCount = i2699[20]
  i2698.npcMinRadius = i2699[21]
  i2698.npcMaxRadius = i2699[22]
  i2698.npcSpeed = i2699[23]
  return i2698
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i2700 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i2701 = data
  request.r(i2701[0], i2701[1], 0, i2700, 'clip')
  request.r(i2701[2], i2701[3], 0, i2700, 'outputAudioMixerGroup')
  i2700.playOnAwake = !!i2701[4]
  i2700.loop = !!i2701[5]
  i2700.time = i2701[6]
  i2700.volume = i2701[7]
  i2700.pitch = i2701[8]
  i2700.enabled = !!i2701[9]
  return i2700
}

Deserializers["TutorialBuildConfig"] = function (request, data, root) {
  var i2702 = root || request.c( 'TutorialBuildConfig' )
  var i2703 = data
  i2702.openText = i2703[0]
  i2702.pickText = i2703[1]
  i2702.placeText = i2703[2]
  i2702.whiteText = i2703[3]
  i2702.freeText = i2703[4]
  i2702.endText = i2703[5]
  i2702.buttonText = i2703[6]
  i2702.freeBlocks = i2703[7]
  i2702.timeToEnd = i2703[8]
  request.r(i2703[9], i2703[10], 0, i2702, 'bgm')
  return i2702
}

Deserializers["TutorialBuildFlow"] = function (request, data, root) {
  var i2704 = root || request.c( 'TutorialBuildFlow' )
  var i2705 = data
  i2704.step = i2705[0]
  request.r(i2705[1], i2705[2], 0, i2704, 'config')
  request.r(i2705[3], i2705[4], 0, i2704, 'cam')
  request.r(i2705[5], i2705[6], 0, i2704, 'catCamera')
  request.r(i2705[7], i2705[8], 0, i2704, 'hero')
  request.r(i2705[9], i2705[10], 0, i2704, 'heroWalker')
  var i2707 = i2705[11]
  var i2706 = []
  for(var i = 0; i < i2707.length; i += 2) {
  request.r(i2707[i + 0], i2707[i + 1], 2, i2706, '')
  }
  i2704.npcs = i2706
  request.r(i2705[12], i2705[13], 0, i2704, 'builder')
  var i2709 = i2705[14]
  var i2708 = []
  for(var i = 0; i < i2709.length; i += 2) {
  request.r(i2709[i + 0], i2709[i + 1], 2, i2708, '')
  }
  i2704.spots = i2708
  i2704.pinkTutorialCount = i2705[15]
  request.r(i2705[16], i2705[17], 0, i2704, 'ghostMaterial')
  request.r(i2705[18], i2705[19], 0, i2704, 'placeFx')
  request.r(i2705[20], i2705[21], 0, i2704, 'finishFx')
  request.r(i2705[22], i2705[23], 0, i2704, 'bgm')
  request.r(i2705[24], i2705[25], 0, i2704, 'uiLayer')
  request.r(i2705[26], i2705[27], 0, i2704, 'hud')
  request.r(i2705[28], i2705[29], 0, i2704, 'tapCatcher')
  request.r(i2705[30], i2705[31], 0, i2704, 'jumpButton')
  request.r(i2705[32], i2705[33], 0, i2704, 'dim')
  request.r(i2705[34], i2705[35], 0, i2704, 'dotsButton')
  var i2711 = i2705[36]
  var i2710 = []
  for(var i = 0; i < i2711.length; i += 2) {
  request.r(i2711[i + 0], i2711[i + 1], 2, i2710, '')
  }
  i2704.slotButtons = i2710
  var i2713 = i2705[37]
  var i2712 = []
  for(var i = 0; i < i2713.length; i += 2) {
  request.r(i2713[i + 0], i2713[i + 1], 2, i2712, '')
  }
  i2704.slotIcons = i2712
  var i2715 = i2705[38]
  var i2714 = []
  for(var i = 0; i < i2715.length; i += 2) {
  request.r(i2715[i + 0], i2715[i + 1], 2, i2714, '')
  }
  i2704.slotCounts = i2714
  request.r(i2705[39], i2705[40], 0, i2704, 'selectFrame')
  request.r(i2705[41], i2705[42], 0, i2704, 'panel')
  request.r(i2705[43], i2705[44], 0, i2704, 'hand')
  request.r(i2705[45], i2705[46], 0, i2704, 'arrow')
  request.r(i2705[47], i2705[48], 0, i2704, 'flyIcon')
  request.r(i2705[49], i2705[50], 0, i2704, 'hint')
  request.r(i2705[51], i2705[52], 0, i2704, 'endCard')
  request.r(i2705[53], i2705[54], 0, i2704, 'endTitle')
  request.r(i2705[55], i2705[56], 0, i2704, 'endButtonText')
  request.r(i2705[57], i2705[58], 0, i2704, 'endButton')
  request.r(i2705[59], i2705[60], 0, i2704, 'cta')
  i2704.introHold = i2705[61]
  i2704.cameraMove = i2705[62]
  i2704.idleHint = i2705[63]
  return i2704
}

Deserializers["CatCamera"] = function (request, data, root) {
  var i2726 = root || request.c( 'CatCamera' )
  var i2727 = data
  request.r(i2727[0], i2727[1], 0, i2726, 'cam')
  request.r(i2727[2], i2727[3], 0, i2726, 'hero')
  request.r(i2727[4], i2727[5], 0, i2726, 'builder')
  i2726.followPivot = new pc.Vec3( i2727[6], i2727[7], i2727[8] )
  i2726.followDistance = i2727[9]
  i2726.followDistancePortrait = i2727[10]
  i2726.followPitch = i2727[11]
  i2726.guidePitch = i2727[12]
  i2726.guideYaw = i2727[13]
  i2726.lookSpeed = i2727[14]
  i2726.target = new pc.Vec3( i2727[15], i2727[16], i2727[17] )
  i2726.sideOffset = i2727[18]
  i2726.minDistance = i2727[19]
  i2726.fitHalfWidth = i2727[20]
  i2726.introOffset = new pc.Vec3( i2727[21], i2727[22], i2727[23] )
  i2726.introLook = new pc.Vec3( i2727[24], i2727[25], i2727[26] )
  return i2726
}

Deserializers["FreeBuilder"] = function (request, data, root) {
  var i2728 = root || request.c( 'FreeBuilder' )
  var i2729 = data
  i2728.origin = new pc.Vec3( i2729[0], i2729[1], i2729[2] )
  i2728.cell = i2729[3]
  i2728.builtCells = i2729[4]
  i2728.houseLow = new pc.Vec3( i2729[5], i2729[6], i2729[7] )
  i2728.houseHigh = new pc.Vec3( i2729[8], i2729[9], i2729[10] )
  var i2731 = i2729[11]
  var i2730 = []
  for(var i = 0; i < i2731.length; i += 2) {
  request.r(i2731[i + 0], i2731[i + 1], 2, i2730, '')
  }
  i2728.templates = i2730
  i2728.softCells = i2729[12]
  i2728.doorType = i2729[13]
  i2728.plantType = i2729[14]
  i2728.fenceType = i2729[15]
  i2728.mapMask = UnityEngine.LayerMask.FromIntegerValue( i2729[16] )
  i2728.maxDistance = i2729[17]
  return i2728
}

Deserializers["Sfx"] = function (request, data, root) {
  var i2734 = root || request.c( 'Sfx' )
  var i2735 = data
  request.r(i2735[0], i2735[1], 0, i2734, 'source')
  request.r(i2735[2], i2735[3], 0, i2734, 'click')
  var i2737 = i2735[4]
  var i2736 = []
  for(var i = 0; i < i2737.length; i += 2) {
  request.r(i2737[i + 0], i2737[i + 1], 2, i2736, '')
  }
  i2734.place = i2736
  request.r(i2735[5], i2735[6], 0, i2734, 'extra')
  return i2734
}

Deserializers["NpcWander"] = function (request, data, root) {
  var i2740 = root || request.c( 'NpcWander' )
  var i2741 = data
  request.r(i2741[0], i2741[1], 0, i2740, 'player')
  request.r(i2741[2], i2741[3], 0, i2740, 'view')
  i2740.minRadius = i2741[4]
  i2740.maxRadius = i2741[5]
  i2740.coneAngle = i2741[6]
  i2740.minPlayerDist = i2741[7]
  i2740.minNpcDist = i2741[8]
  i2740.catchUpDist = i2741[9]
  i2740.waitMin = i2741[10]
  i2740.waitMax = i2741[11]
  i2740.groundY = i2741[12]
  i2740.groundMask = UnityEngine.LayerMask.FromIntegerValue( i2741[13] )
  return i2740
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animation"] = function (request, data, root) {
  var i2742 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animation' )
  var i2743 = data
  i2742.playAutomatically = !!i2743[0]
  request.r(i2743[1], i2743[2], 0, i2742, 'clip')
  var i2745 = i2743[3]
  var i2744 = []
  for(var i = 0; i < i2745.length; i += 2) {
  request.r(i2745[i + 0], i2745[i + 1], 2, i2744, '')
  }
  i2742.clips = i2744
  i2742.wrapMode = i2743[4]
  i2742.enabled = !!i2743[5]
  return i2742
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i2748 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i2749 = data
  i2748.pivot = new pc.Vec2( i2749[0], i2749[1] )
  i2748.anchorMin = new pc.Vec2( i2749[2], i2749[3] )
  i2748.anchorMax = new pc.Vec2( i2749[4], i2749[5] )
  i2748.sizeDelta = new pc.Vec2( i2749[6], i2749[7] )
  i2748.anchoredPosition3D = new pc.Vec3( i2749[8], i2749[9], i2749[10] )
  i2748.rotation = new pc.Quat(i2749[11], i2749[12], i2749[13], i2749[14])
  i2748.scale = new pc.Vec3( i2749[15], i2749[16], i2749[17] )
  return i2748
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i2750 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i2751 = data
  i2750.planeDistance = i2751[0]
  i2750.referencePixelsPerUnit = i2751[1]
  i2750.isFallbackOverlay = !!i2751[2]
  i2750.renderMode = i2751[3]
  i2750.renderOrder = i2751[4]
  i2750.sortingLayerName = i2751[5]
  i2750.sortingOrder = i2751[6]
  i2750.scaleFactor = i2751[7]
  request.r(i2751[8], i2751[9], 0, i2750, 'worldCamera')
  i2750.overrideSorting = !!i2751[10]
  i2750.pixelPerfect = !!i2751[11]
  i2750.targetDisplay = i2751[12]
  i2750.overridePixelPerfect = !!i2751[13]
  i2750.enabled = !!i2751[14]
  return i2750
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i2752 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i2753 = data
  i2752.m_UiScaleMode = i2753[0]
  i2752.m_ReferencePixelsPerUnit = i2753[1]
  i2752.m_ScaleFactor = i2753[2]
  i2752.m_ReferenceResolution = new pc.Vec2( i2753[3], i2753[4] )
  i2752.m_ScreenMatchMode = i2753[5]
  i2752.m_MatchWidthOrHeight = i2753[6]
  i2752.m_PhysicalUnit = i2753[7]
  i2752.m_FallbackScreenDPI = i2753[8]
  i2752.m_DefaultSpriteDPI = i2753[9]
  i2752.m_DynamicPixelsPerUnit = i2753[10]
  i2752.m_PresetInfoIsWorld = !!i2753[11]
  return i2752
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i2754 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i2755 = data
  i2754.m_IgnoreReversedGraphics = !!i2755[0]
  i2754.m_BlockingObjects = i2755[1]
  i2754.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i2755[2] )
  return i2754
}

Deserializers["OrientationLayout"] = function (request, data, root) {
  var i2756 = root || request.c( 'OrientationLayout' )
  var i2757 = data
  var i2759 = i2757[0]
  var i2758 = []
  for(var i = 0; i < i2759.length; i += 1) {
    i2758.push( request.d('OrientationLayout+Entry', i2759[i + 0]) );
  }
  i2756.entries = i2758
  return i2756
}

Deserializers["OrientationLayout+Entry"] = function (request, data, root) {
  var i2762 = root || request.c( 'OrientationLayout+Entry' )
  var i2763 = data
  request.r(i2763[0], i2763[1], 0, i2762, 'target')
  i2762.portraitPos = new pc.Vec2( i2763[2], i2763[3] )
  i2762.landscapePos = new pc.Vec2( i2763[4], i2763[5] )
  i2762.portraitScale = i2763[6]
  i2762.landscapeScale = i2763[7]
  return i2762
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i2764 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i2765 = data
  i2764.cullTransparentMesh = !!i2765[0]
  return i2764
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i2766 = root || request.c( 'UnityEngine.UI.Image' )
  var i2767 = data
  request.r(i2767[0], i2767[1], 0, i2766, 'm_Sprite')
  i2766.m_Type = i2767[2]
  i2766.m_PreserveAspect = !!i2767[3]
  i2766.m_FillCenter = !!i2767[4]
  i2766.m_FillMethod = i2767[5]
  i2766.m_FillAmount = i2767[6]
  i2766.m_FillClockwise = !!i2767[7]
  i2766.m_FillOrigin = i2767[8]
  i2766.m_UseSpriteMesh = !!i2767[9]
  i2766.m_PixelsPerUnitMultiplier = i2767[10]
  request.r(i2767[11], i2767[12], 0, i2766, 'm_Material')
  i2766.m_Maskable = !!i2767[13]
  i2766.m_Color = new pc.Color(i2767[14], i2767[15], i2767[16], i2767[17])
  i2766.m_RaycastTarget = !!i2767[18]
  i2766.m_RaycastPadding = new pc.Vec4( i2767[19], i2767[20], i2767[21], i2767[22] )
  return i2766
}

Deserializers["TapCatcher"] = function (request, data, root) {
  var i2768 = root || request.c( 'TapCatcher' )
  var i2769 = data
  i2768.dragThreshold = i2769[0]
  return i2768
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i2770 = root || request.c( 'UnityEngine.UI.Text' )
  var i2771 = data
  i2770.m_FontData = request.d('UnityEngine.UI.FontData', i2771[0], i2770.m_FontData)
  i2770.m_Text = i2771[1]
  request.r(i2771[2], i2771[3], 0, i2770, 'm_Material')
  i2770.m_Maskable = !!i2771[4]
  i2770.m_Color = new pc.Color(i2771[5], i2771[6], i2771[7], i2771[8])
  i2770.m_RaycastTarget = !!i2771[9]
  i2770.m_RaycastPadding = new pc.Vec4( i2771[10], i2771[11], i2771[12], i2771[13] )
  return i2770
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i2772 = root || request.c( 'UnityEngine.UI.FontData' )
  var i2773 = data
  request.r(i2773[0], i2773[1], 0, i2772, 'm_Font')
  i2772.m_FontSize = i2773[2]
  i2772.m_FontStyle = i2773[3]
  i2772.m_BestFit = !!i2773[4]
  i2772.m_MinSize = i2773[5]
  i2772.m_MaxSize = i2773[6]
  i2772.m_Alignment = i2773[7]
  i2772.m_AlignByGeometry = !!i2773[8]
  i2772.m_RichText = !!i2773[9]
  i2772.m_HorizontalOverflow = i2773[10]
  i2772.m_VerticalOverflow = i2773[11]
  i2772.m_LineSpacing = i2773[12]
  return i2772
}

Deserializers["TextBorder"] = function (request, data, root) {
  var i2774 = root || request.c( 'TextBorder' )
  var i2775 = data
  i2774.color = new pc.Color(i2775[0], i2775[1], i2775[2], i2775[3])
  i2774.size = i2775[4]
  i2774.eightDirections = !!i2775[5]
  return i2774
}

Deserializers["VirtualJoystick"] = function (request, data, root) {
  var i2776 = root || request.c( 'VirtualJoystick' )
  var i2777 = data
  request.r(i2777[0], i2777[1], 0, i2776, 'background')
  request.r(i2777[2], i2777[3], 0, i2776, 'knob')
  i2776.radius = i2777[4]
  return i2776
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i2778 = root || request.c( 'UnityEngine.UI.Button' )
  var i2779 = data
  i2778.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2779[0], i2778.m_OnClick)
  i2778.m_Navigation = request.d('UnityEngine.UI.Navigation', i2779[1], i2778.m_Navigation)
  i2778.m_Transition = i2779[2]
  i2778.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2779[3], i2778.m_Colors)
  i2778.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2779[4], i2778.m_SpriteState)
  i2778.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2779[5], i2778.m_AnimationTriggers)
  i2778.m_Interactable = !!i2779[6]
  request.r(i2779[7], i2779[8], 0, i2778, 'm_TargetGraphic')
  return i2778
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i2780 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i2781 = data
  i2780.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2781[0], i2780.m_PersistentCalls)
  return i2780
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i2782 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i2783 = data
  var i2785 = i2783[0]
  var i2784 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i2785.length; i += 1) {
    i2784.add(request.d('UnityEngine.Events.PersistentCall', i2785[i + 0]));
  }
  i2782.m_Calls = i2784
  return i2782
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i2788 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i2789 = data
  request.r(i2789[0], i2789[1], 0, i2788, 'm_Target')
  i2788.m_TargetAssemblyTypeName = i2789[2]
  i2788.m_MethodName = i2789[3]
  i2788.m_Mode = i2789[4]
  i2788.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i2789[5], i2788.m_Arguments)
  i2788.m_CallState = i2789[6]
  return i2788
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i2790 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i2791 = data
  i2790.m_Mode = i2791[0]
  i2790.m_WrapAround = !!i2791[1]
  request.r(i2791[2], i2791[3], 0, i2790, 'm_SelectOnUp')
  request.r(i2791[4], i2791[5], 0, i2790, 'm_SelectOnDown')
  request.r(i2791[6], i2791[7], 0, i2790, 'm_SelectOnLeft')
  request.r(i2791[8], i2791[9], 0, i2790, 'm_SelectOnRight')
  return i2790
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i2792 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i2793 = data
  i2792.m_NormalColor = new pc.Color(i2793[0], i2793[1], i2793[2], i2793[3])
  i2792.m_HighlightedColor = new pc.Color(i2793[4], i2793[5], i2793[6], i2793[7])
  i2792.m_PressedColor = new pc.Color(i2793[8], i2793[9], i2793[10], i2793[11])
  i2792.m_SelectedColor = new pc.Color(i2793[12], i2793[13], i2793[14], i2793[15])
  i2792.m_DisabledColor = new pc.Color(i2793[16], i2793[17], i2793[18], i2793[19])
  i2792.m_ColorMultiplier = i2793[20]
  i2792.m_FadeDuration = i2793[21]
  return i2792
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i2794 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i2795 = data
  request.r(i2795[0], i2795[1], 0, i2794, 'm_HighlightedSprite')
  request.r(i2795[2], i2795[3], 0, i2794, 'm_PressedSprite')
  request.r(i2795[4], i2795[5], 0, i2794, 'm_SelectedSprite')
  request.r(i2795[6], i2795[7], 0, i2794, 'm_DisabledSprite')
  return i2794
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i2796 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i2797 = data
  i2796.m_NormalTrigger = i2797[0]
  i2796.m_HighlightedTrigger = i2797[1]
  i2796.m_PressedTrigger = i2797[2]
  i2796.m_SelectedTrigger = i2797[3]
  i2796.m_DisabledTrigger = i2797[4]
  return i2796
}

Deserializers["InventoryPanel"] = function (request, data, root) {
  var i2798 = root || request.c( 'InventoryPanel' )
  var i2799 = data
  request.r(i2799[0], i2799[1], 0, i2798, 'window')
  request.r(i2799[2], i2799[3], 0, i2798, 'scroll')
  request.r(i2799[4], i2799[5], 0, i2798, 'viewport')
  request.r(i2799[6], i2799[7], 0, i2798, 'content')
  request.r(i2799[8], i2799[9], 0, i2798, 'closeButton')
  var i2801 = i2799[10]
  var i2800 = []
  for(var i = 0; i < i2801.length; i += 2) {
  request.r(i2801[i + 0], i2801[i + 1], 2, i2800, '')
  }
  i2798.cells = i2800
  request.r(i2799[11], i2799[12], 0, i2798, 'pinkFrame')
  i2798.pinkIndex = i2799[13]
  i2798.autoScrollAfter = i2799[14]
  return i2798
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i2802 = root || request.c( 'UnityEngine.UI.Mask' )
  var i2803 = data
  i2802.m_ShowMaskGraphic = !!i2803[0]
  return i2802
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i2804 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i2805 = data
  request.r(i2805[0], i2805[1], 0, i2804, 'm_Content')
  i2804.m_Horizontal = !!i2805[2]
  i2804.m_Vertical = !!i2805[3]
  i2804.m_MovementType = i2805[4]
  i2804.m_Elasticity = i2805[5]
  i2804.m_Inertia = !!i2805[6]
  i2804.m_DecelerationRate = i2805[7]
  i2804.m_ScrollSensitivity = i2805[8]
  request.r(i2805[9], i2805[10], 0, i2804, 'm_Viewport')
  request.r(i2805[11], i2805[12], 0, i2804, 'm_HorizontalScrollbar')
  request.r(i2805[13], i2805[14], 0, i2804, 'm_VerticalScrollbar')
  i2804.m_HorizontalScrollbarVisibility = i2805[15]
  i2804.m_VerticalScrollbarVisibility = i2805[16]
  i2804.m_HorizontalScrollbarSpacing = i2805[17]
  i2804.m_VerticalScrollbarSpacing = i2805[18]
  i2804.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i2805[19], i2804.m_OnValueChanged)
  return i2804
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i2806 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i2807 = data
  i2806.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2807[0], i2806.m_PersistentCalls)
  return i2806
}

Deserializers["CtaOverlay"] = function (request, data, root) {
  var i2808 = root || request.c( 'CtaOverlay' )
  var i2809 = data
  request.r(i2809[0], i2809[1], 0, i2808, 'button')
  return i2808
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i2810 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i2811 = data
  request.r(i2811[0], i2811[1], 0, i2810, 'm_FirstSelected')
  i2810.m_sendNavigationEvents = !!i2811[2]
  i2810.m_DragThreshold = i2811[3]
  return i2810
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i2812 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i2813 = data
  i2812.m_HorizontalAxis = i2813[0]
  i2812.m_VerticalAxis = i2813[1]
  i2812.m_SubmitButton = i2813[2]
  i2812.m_CancelButton = i2813[3]
  i2812.m_InputActionsPerSecond = i2813[4]
  i2812.m_RepeatDelay = i2813[5]
  i2812.m_ForceModuleActive = !!i2813[6]
  i2812.m_SendPointerHoverToParent = !!i2813[7]
  return i2812
}

Deserializers["BuildSpot"] = function (request, data, root) {
  var i2814 = root || request.c( 'BuildSpot' )
  var i2815 = data
  i2814.type = i2815[0]
  i2814.cellPos = new pc.Vec3( i2815[1], i2815[2], i2815[3] )
  i2814.auto = !!i2815[4]
  i2814.popTime = i2815[5]
  return i2814
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i2816 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i2817 = data
  i2816.ambientIntensity = i2817[0]
  i2816.reflectionIntensity = i2817[1]
  i2816.ambientMode = i2817[2]
  i2816.ambientLight = new pc.Color(i2817[3], i2817[4], i2817[5], i2817[6])
  i2816.ambientSkyColor = new pc.Color(i2817[7], i2817[8], i2817[9], i2817[10])
  i2816.ambientGroundColor = new pc.Color(i2817[11], i2817[12], i2817[13], i2817[14])
  i2816.ambientEquatorColor = new pc.Color(i2817[15], i2817[16], i2817[17], i2817[18])
  i2816.fogColor = new pc.Color(i2817[19], i2817[20], i2817[21], i2817[22])
  i2816.fogEndDistance = i2817[23]
  i2816.fogStartDistance = i2817[24]
  i2816.fogDensity = i2817[25]
  i2816.fog = !!i2817[26]
  request.r(i2817[27], i2817[28], 0, i2816, 'skybox')
  i2816.fogMode = i2817[29]
  var i2819 = i2817[30]
  var i2818 = []
  for(var i = 0; i < i2819.length; i += 1) {
    i2818.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i2819[i + 0]) );
  }
  i2816.lightmaps = i2818
  i2816.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i2817[31], i2816.lightProbes)
  i2816.lightmapsMode = i2817[32]
  i2816.mixedBakeMode = i2817[33]
  i2816.environmentLightingMode = i2817[34]
  i2816.ambientProbe = new pc.SphericalHarmonicsL2(i2817[35])
  request.r(i2817[36], i2817[37], 0, i2816, 'customReflection')
  request.r(i2817[38], i2817[39], 0, i2816, 'defaultReflection')
  i2816.defaultReflectionMode = i2817[40]
  i2816.defaultReflectionResolution = i2817[41]
  i2816.sunLightObjectId = i2817[42]
  i2816.pixelLightCount = i2817[43]
  i2816.defaultReflectionHDR = !!i2817[44]
  i2816.hasLightDataAsset = !!i2817[45]
  i2816.hasManualGenerate = !!i2817[46]
  return i2816
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i2822 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i2823 = data
  request.r(i2823[0], i2823[1], 0, i2822, 'lightmapColor')
  request.r(i2823[2], i2823[3], 0, i2822, 'lightmapDirection')
  request.r(i2823[4], i2823[5], 0, i2822, 'shadowMask')
  return i2822
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i2824 = root || new UnityEngine.LightProbes()
  var i2825 = data
  return i2824
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset"] = function (request, data, root) {
  var i2832 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset' )
  var i2833 = data
  i2832.AdditionalLightsRenderingMode = i2833[0]
  i2832.LightRenderingMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode', i2833[1], i2832.LightRenderingMode)
  i2832.MainLightRenderingModeValue = i2833[2]
  i2832.SupportsMainLightShadows = !!i2833[3]
  i2832.MixedLightingSupported = !!i2833[4]
  i2832.MainLightShadowmapResolutionValue = i2833[5]
  i2832.SupportsSoftShadows = !!i2833[6]
  i2832.SoftShadowQualityValue = i2833[7]
  i2832.ShadowDistance = i2833[8]
  i2832.ShadowCascadeCount = i2833[9]
  i2832.Cascade2Split = i2833[10]
  i2832.Cascade3Split = new pc.Vec2( i2833[11], i2833[12] )
  i2832.Cascade4Split = new pc.Vec3( i2833[13], i2833[14], i2833[15] )
  i2832.CascadeBorder = i2833[16]
  i2832.ShadowDepthBias = i2833[17]
  i2832.ShadowNormalBias = i2833[18]
  i2832.RequireDepthTexture = !!i2833[19]
  i2832.RequireOpaqueTexture = !!i2833[20]
  i2832.scriptableRendererData = request.d('Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData', i2833[21], i2832.scriptableRendererData)
  return i2832
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode"] = function (request, data, root) {
  var i2834 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode' )
  var i2835 = data
  i2834.Disabled = i2835[0]
  i2834.PerVertex = i2835[1]
  i2834.PerPixel = i2835[2]
  return i2834
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData"] = function (request, data, root) {
  var i2836 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData' )
  var i2837 = data
  i2836.opaqueLayerMask = i2837[0]
  i2836.transparentLayerMask = i2837[1]
  var i2839 = i2837[2]
  var i2838 = []
  for(var i = 0; i < i2839.length; i += 1) {
    i2838.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects', i2839[i + 0]) );
  }
  i2836.RenderObjectsFeatures = i2838
  i2836.name = i2837[3]
  return i2836
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects"] = function (request, data, root) {
  var i2842 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects' )
  var i2843 = data
  i2842.settings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings', i2843[0], i2842.settings)
  i2842.name = i2843[1]
  i2842.typeName = i2843[2]
  return i2842
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i2844 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i2845 = data
  var i2847 = i2845[0]
  var i2846 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i2847.length; i += 1) {
    i2846.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i2847[i + 0]));
  }
  i2844.ShaderCompilationErrors = i2846
  i2844.name = i2845[1]
  i2844.guid = i2845[2]
  var i2849 = i2845[3]
  var i2848 = []
  for(var i = 0; i < i2849.length; i += 1) {
    i2848.push( i2849[i + 0] );
  }
  i2844.shaderDefinedKeywords = i2848
  var i2851 = i2845[4]
  var i2850 = []
  for(var i = 0; i < i2851.length; i += 1) {
    i2850.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i2851[i + 0]) );
  }
  i2844.passes = i2850
  var i2853 = i2845[5]
  var i2852 = []
  for(var i = 0; i < i2853.length; i += 1) {
    i2852.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i2853[i + 0]) );
  }
  i2844.usePasses = i2852
  var i2855 = i2845[6]
  var i2854 = []
  for(var i = 0; i < i2855.length; i += 1) {
    i2854.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i2855[i + 0]) );
  }
  i2844.defaultParameterValues = i2854
  request.r(i2845[7], i2845[8], 0, i2844, 'unityFallbackShader')
  i2844.readDepth = !!i2845[9]
  i2844.hasDepthOnlyPass = !!i2845[10]
  i2844.isCreatedByShaderGraph = !!i2845[11]
  i2844.disableBatching = !!i2845[12]
  i2844.compiled = !!i2845[13]
  return i2844
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i2858 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i2859 = data
  i2858.shaderName = i2859[0]
  i2858.errorMessage = i2859[1]
  return i2858
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i2864 = root || new pc.UnityShaderPass()
  var i2865 = data
  i2864.id = i2865[0]
  i2864.subShaderIndex = i2865[1]
  i2864.name = i2865[2]
  i2864.passType = i2865[3]
  i2864.grabPassTextureName = i2865[4]
  i2864.usePass = !!i2865[5]
  i2864.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[6], i2864.zTest)
  i2864.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[7], i2864.zWrite)
  i2864.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[8], i2864.culling)
  i2864.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2865[9], i2864.blending)
  i2864.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2865[10], i2864.alphaBlending)
  i2864.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[11], i2864.colorWriteMask)
  i2864.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[12], i2864.offsetUnits)
  i2864.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[13], i2864.offsetFactor)
  i2864.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[14], i2864.stencilRef)
  i2864.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[15], i2864.stencilReadMask)
  i2864.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2865[16], i2864.stencilWriteMask)
  i2864.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2865[17], i2864.stencilOp)
  i2864.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2865[18], i2864.stencilOpFront)
  i2864.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2865[19], i2864.stencilOpBack)
  var i2867 = i2865[20]
  var i2866 = []
  for(var i = 0; i < i2867.length; i += 1) {
    i2866.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i2867[i + 0]) );
  }
  i2864.tags = i2866
  var i2869 = i2865[21]
  var i2868 = []
  for(var i = 0; i < i2869.length; i += 1) {
    i2868.push( i2869[i + 0] );
  }
  i2864.passDefinedKeywords = i2868
  var i2871 = i2865[22]
  var i2870 = []
  for(var i = 0; i < i2871.length; i += 1) {
    i2870.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i2871[i + 0]) );
  }
  i2864.passDefinedKeywordGroups = i2870
  var i2873 = i2865[23]
  var i2872 = []
  for(var i = 0; i < i2873.length; i += 1) {
    i2872.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2873[i + 0]) );
  }
  i2864.variants = i2872
  var i2875 = i2865[24]
  var i2874 = []
  for(var i = 0; i < i2875.length; i += 1) {
    i2874.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2875[i + 0]) );
  }
  i2864.excludedVariants = i2874
  i2864.hasDepthReader = !!i2865[25]
  return i2864
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i2876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i2877 = data
  i2876.val = i2877[0]
  i2876.name = i2877[1]
  return i2876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i2878 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i2879 = data
  i2878.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2879[0], i2878.src)
  i2878.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2879[1], i2878.dst)
  i2878.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2879[2], i2878.op)
  return i2878
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i2880 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i2881 = data
  i2880.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2881[0], i2880.pass)
  i2880.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2881[1], i2880.fail)
  i2880.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2881[2], i2880.zFail)
  i2880.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2881[3], i2880.comp)
  return i2880
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i2884 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i2885 = data
  i2884.name = i2885[0]
  i2884.value = i2885[1]
  return i2884
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i2888 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i2889 = data
  var i2891 = i2889[0]
  var i2890 = []
  for(var i = 0; i < i2891.length; i += 1) {
    i2890.push( i2891[i + 0] );
  }
  i2888.keywords = i2890
  i2888.hasDiscard = !!i2889[1]
  return i2888
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i2894 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i2895 = data
  i2894.passId = i2895[0]
  i2894.subShaderIndex = i2895[1]
  var i2897 = i2895[2]
  var i2896 = []
  for(var i = 0; i < i2897.length; i += 1) {
    i2896.push( i2897[i + 0] );
  }
  i2894.keywords = i2896
  i2894.vertexProgram = i2895[3]
  i2894.fragmentProgram = i2895[4]
  i2894.exportedForWebGl2 = !!i2895[5]
  i2894.readDepth = !!i2895[6]
  return i2894
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i2900 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i2901 = data
  request.r(i2901[0], i2901[1], 0, i2900, 'shader')
  i2900.pass = i2901[2]
  return i2900
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i2904 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i2905 = data
  i2904.name = i2905[0]
  i2904.type = i2905[1]
  i2904.value = new pc.Vec4( i2905[2], i2905[3], i2905[4], i2905[5] )
  i2904.textureValue = i2905[6]
  i2904.shaderPropertyFlag = i2905[7]
  return i2904
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i2906 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i2907 = data
  i2906.name = i2907[0]
  request.r(i2907[1], i2907[2], 0, i2906, 'texture')
  i2906.aabb = i2907[3]
  i2906.vertices = i2907[4]
  i2906.triangles = i2907[5]
  i2906.textureRect = UnityEngine.Rect.MinMaxRect(i2907[6], i2907[7], i2907[8], i2907[9])
  i2906.packedRect = UnityEngine.Rect.MinMaxRect(i2907[10], i2907[11], i2907[12], i2907[13])
  i2906.border = new pc.Vec4( i2907[14], i2907[15], i2907[16], i2907[17] )
  i2906.transparency = i2907[18]
  i2906.bounds = i2907[19]
  i2906.pixelsPerUnit = i2907[20]
  i2906.textureWidth = i2907[21]
  i2906.textureHeight = i2907[22]
  i2906.nativeSize = new pc.Vec2( i2907[23], i2907[24] )
  i2906.pivot = new pc.Vec2( i2907[25], i2907[26] )
  i2906.textureRectOffset = new pc.Vec2( i2907[27], i2907[28] )
  return i2906
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i2908 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i2909 = data
  i2908.name = i2909[0]
  return i2908
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i2910 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i2911 = data
  i2910.name = i2911[0]
  i2910.wrapMode = i2911[1]
  i2910.isLooping = !!i2911[2]
  i2910.length = i2911[3]
  var i2913 = i2911[4]
  var i2912 = []
  for(var i = 0; i < i2913.length; i += 1) {
    i2912.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i2913[i + 0]) );
  }
  i2910.curves = i2912
  var i2915 = i2911[5]
  var i2914 = []
  for(var i = 0; i < i2915.length; i += 1) {
    i2914.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i2915[i + 0]) );
  }
  i2910.events = i2914
  i2910.halfPrecision = !!i2911[6]
  i2910._frameRate = i2911[7]
  i2910.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i2911[8], i2910.localBounds)
  i2910.hasMuscleCurves = !!i2911[9]
  var i2917 = i2911[10]
  var i2916 = []
  for(var i = 0; i < i2917.length; i += 1) {
    i2916.push( i2917[i + 0] );
  }
  i2910.clipMuscleConstant = i2916
  i2910.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i2911[11], i2910.clipBindingConstant)
  return i2910
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i2920 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i2921 = data
  i2920.path = i2921[0]
  i2920.hash = i2921[1]
  i2920.componentType = i2921[2]
  i2920.property = i2921[3]
  i2920.keys = i2921[4]
  var i2923 = i2921[5]
  var i2922 = []
  for(var i = 0; i < i2923.length; i += 1) {
    i2922.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i2923[i + 0]) );
  }
  i2920.objectReferenceKeys = i2922
  return i2920
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i2926 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i2927 = data
  i2926.time = i2927[0]
  request.r(i2927[1], i2927[2], 0, i2926, 'value')
  return i2926
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i2930 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i2931 = data
  i2930.functionName = i2931[0]
  i2930.floatParameter = i2931[1]
  i2930.intParameter = i2931[2]
  i2930.stringParameter = i2931[3]
  request.r(i2931[4], i2931[5], 0, i2930, 'objectReferenceParameter')
  i2930.time = i2931[6]
  return i2930
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i2932 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i2933 = data
  i2932.center = new pc.Vec3( i2933[0], i2933[1], i2933[2] )
  i2932.extends = new pc.Vec3( i2933[3], i2933[4], i2933[5] )
  return i2932
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i2936 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i2937 = data
  var i2939 = i2937[0]
  var i2938 = []
  for(var i = 0; i < i2939.length; i += 1) {
    i2938.push( i2939[i + 0] );
  }
  i2936.genericBindings = i2938
  var i2941 = i2937[1]
  var i2940 = []
  for(var i = 0; i < i2941.length; i += 1) {
    i2940.push( i2941[i + 0] );
  }
  i2936.pptrCurveMapping = i2940
  return i2936
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i2942 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i2943 = data
  i2942.name = i2943[0]
  i2942.ascent = i2943[1]
  i2942.originalLineHeight = i2943[2]
  i2942.fontSize = i2943[3]
  var i2945 = i2943[4]
  var i2944 = []
  for(var i = 0; i < i2945.length; i += 1) {
    i2944.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i2945[i + 0]) );
  }
  i2942.characterInfo = i2944
  request.r(i2943[5], i2943[6], 0, i2942, 'texture')
  i2942.originalFontSize = i2943[7]
  return i2942
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i2948 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i2949 = data
  i2948.index = i2949[0]
  i2948.advance = i2949[1]
  i2948.bearing = i2949[2]
  i2948.glyphWidth = i2949[3]
  i2948.glyphHeight = i2949[4]
  i2948.minX = i2949[5]
  i2948.maxX = i2949[6]
  i2948.minY = i2949[7]
  i2948.maxY = i2949[8]
  i2948.uvBottomLeftX = i2949[9]
  i2948.uvBottomLeftY = i2949[10]
  i2948.uvBottomRightX = i2949[11]
  i2948.uvBottomRightY = i2949[12]
  i2948.uvTopLeftX = i2949[13]
  i2948.uvTopLeftY = i2949[14]
  i2948.uvTopRightX = i2949[15]
  i2948.uvTopRightY = i2949[16]
  return i2948
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i2950 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i2951 = data
  var i2953 = i2951[0]
  var i2952 = []
  for(var i = 0; i < i2953.length; i += 1) {
    i2952.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i2953[i + 0]) );
  }
  i2950.files = i2952
  i2950.componentToPrefabIds = i2951[1]
  return i2950
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i2956 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i2957 = data
  i2956.path = i2957[0]
  request.r(i2957[1], i2957[2], 0, i2956, 'unityObject')
  return i2956
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i2958 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i2959 = data
  var i2961 = i2959[0]
  var i2960 = []
  for(var i = 0; i < i2961.length; i += 1) {
    i2960.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i2961[i + 0]) );
  }
  i2958.scriptsExecutionOrder = i2960
  var i2963 = i2959[1]
  var i2962 = []
  for(var i = 0; i < i2963.length; i += 1) {
    i2962.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i2963[i + 0]) );
  }
  i2958.sortingLayers = i2962
  var i2965 = i2959[2]
  var i2964 = []
  for(var i = 0; i < i2965.length; i += 1) {
    i2964.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i2965[i + 0]) );
  }
  i2958.cullingLayers = i2964
  i2958.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i2959[3], i2958.timeSettings)
  i2958.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i2959[4], i2958.physicsSettings)
  i2958.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i2959[5], i2958.physics2DSettings)
  i2958.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i2959[6], i2958.qualitySettings)
  i2958.enableRealtimeShadows = !!i2959[7]
  i2958.enableAutoInstancing = !!i2959[8]
  i2958.enableStaticBatching = !!i2959[9]
  i2958.enableDynamicBatching = !!i2959[10]
  i2958.usePreservativeDynamicBatching = !!i2959[11]
  i2958.lightmapEncodingQuality = i2959[12]
  i2958.desiredColorSpace = i2959[13]
  var i2967 = i2959[14]
  var i2966 = []
  for(var i = 0; i < i2967.length; i += 1) {
    i2966.push( i2967[i + 0] );
  }
  i2958.allTags = i2966
  return i2958
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i2970 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i2971 = data
  i2970.name = i2971[0]
  i2970.value = i2971[1]
  return i2970
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i2974 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i2975 = data
  i2974.id = i2975[0]
  i2974.name = i2975[1]
  i2974.value = i2975[2]
  return i2974
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i2978 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i2979 = data
  i2978.id = i2979[0]
  i2978.name = i2979[1]
  return i2978
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i2980 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i2981 = data
  i2980.fixedDeltaTime = i2981[0]
  i2980.maximumDeltaTime = i2981[1]
  i2980.timeScale = i2981[2]
  i2980.maximumParticleTimestep = i2981[3]
  return i2980
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i2982 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i2983 = data
  i2982.gravity = new pc.Vec3( i2983[0], i2983[1], i2983[2] )
  i2982.defaultSolverIterations = i2983[3]
  i2982.bounceThreshold = i2983[4]
  i2982.autoSyncTransforms = !!i2983[5]
  i2982.autoSimulation = !!i2983[6]
  var i2985 = i2983[7]
  var i2984 = []
  for(var i = 0; i < i2985.length; i += 1) {
    i2984.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i2985[i + 0]) );
  }
  i2982.collisionMatrix = i2984
  return i2982
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i2988 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i2989 = data
  i2988.enabled = !!i2989[0]
  i2988.layerId = i2989[1]
  i2988.otherLayerId = i2989[2]
  return i2988
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i2990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i2991 = data
  request.r(i2991[0], i2991[1], 0, i2990, 'material')
  i2990.gravity = new pc.Vec2( i2991[2], i2991[3] )
  i2990.positionIterations = i2991[4]
  i2990.velocityIterations = i2991[5]
  i2990.velocityThreshold = i2991[6]
  i2990.maxLinearCorrection = i2991[7]
  i2990.maxAngularCorrection = i2991[8]
  i2990.maxTranslationSpeed = i2991[9]
  i2990.maxRotationSpeed = i2991[10]
  i2990.baumgarteScale = i2991[11]
  i2990.baumgarteTOIScale = i2991[12]
  i2990.timeToSleep = i2991[13]
  i2990.linearSleepTolerance = i2991[14]
  i2990.angularSleepTolerance = i2991[15]
  i2990.defaultContactOffset = i2991[16]
  i2990.autoSimulation = !!i2991[17]
  i2990.queriesHitTriggers = !!i2991[18]
  i2990.queriesStartInColliders = !!i2991[19]
  i2990.callbacksOnDisable = !!i2991[20]
  i2990.reuseCollisionCallbacks = !!i2991[21]
  i2990.autoSyncTransforms = !!i2991[22]
  var i2993 = i2991[23]
  var i2992 = []
  for(var i = 0; i < i2993.length; i += 1) {
    i2992.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i2993[i + 0]) );
  }
  i2990.collisionMatrix = i2992
  return i2990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i2996 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i2997 = data
  i2996.enabled = !!i2997[0]
  i2996.layerId = i2997[1]
  i2996.otherLayerId = i2997[2]
  return i2996
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i2998 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i2999 = data
  var i3001 = i2999[0]
  var i3000 = []
  for(var i = 0; i < i3001.length; i += 1) {
    i3000.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3001[i + 0]) );
  }
  i2998.qualityLevels = i3000
  var i3003 = i2999[1]
  var i3002 = []
  for(var i = 0; i < i3003.length; i += 1) {
    i3002.push( i3003[i + 0] );
  }
  i2998.names = i3002
  i2998.shadows = i2999[2]
  i2998.anisotropicFiltering = i2999[3]
  i2998.antiAliasing = i2999[4]
  i2998.lodBias = i2999[5]
  i2998.shadowCascades = i2999[6]
  i2998.shadowDistance = i2999[7]
  i2998.shadowmaskMode = i2999[8]
  i2998.shadowProjection = i2999[9]
  i2998.shadowResolution = i2999[10]
  i2998.softParticles = !!i2999[11]
  i2998.softVegetation = !!i2999[12]
  i2998.activeColorSpace = i2999[13]
  i2998.desiredColorSpace = i2999[14]
  i2998.masterTextureLimit = i2999[15]
  i2998.maxQueuedFrames = i2999[16]
  i2998.particleRaycastBudget = i2999[17]
  i2998.pixelLightCount = i2999[18]
  i2998.realtimeReflectionProbes = !!i2999[19]
  i2998.shadowCascade2Split = i2999[20]
  i2998.shadowCascade4Split = new pc.Vec3( i2999[21], i2999[22], i2999[23] )
  i2998.streamingMipmapsActive = !!i2999[24]
  i2998.vSyncCount = i2999[25]
  i2998.asyncUploadBufferSize = i2999[26]
  i2998.asyncUploadTimeSlice = i2999[27]
  i2998.billboardsFaceCameraPosition = !!i2999[28]
  i2998.shadowNearPlaneOffset = i2999[29]
  i2998.streamingMipmapsMemoryBudget = i2999[30]
  i2998.maximumLODLevel = i2999[31]
  i2998.streamingMipmapsAddAllCameras = !!i2999[32]
  i2998.streamingMipmapsMaxLevelReduction = i2999[33]
  i2998.streamingMipmapsRenderersPerFrame = i2999[34]
  i2998.resolutionScalingFixedDPIFactor = i2999[35]
  i2998.streamingMipmapsMaxFileIORequests = i2999[36]
  i2998.currentQualityLevel = i2999[37]
  return i2998
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i3008 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i3009 = data
  i3008.weight = i3009[0]
  i3008.vertices = i3009[1]
  i3008.normals = i3009[2]
  i3008.tangents = i3009[3]
  return i3008
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i3010 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i3011 = data
  request.r(i3011[0], i3011[1], 0, i3010, 'm_ObjectArgument')
  i3010.m_ObjectArgumentAssemblyTypeName = i3011[2]
  i3010.m_IntArgument = i3011[3]
  i3010.m_FloatArgument = i3011[4]
  i3010.m_StringArgument = i3011[5]
  i3010.m_BoolArgument = !!i3011[6]
  return i3010
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings"] = function (request, data, root) {
  var i3012 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings' )
  var i3013 = data
  i3012.Event = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3013[0], i3012.Event)
  i3012.filterSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings', i3013[1], i3012.filterSettings)
  i3012.overrideMaterialId = i3013[2]
  i3012.overrideMaterialPassIndex = i3013[3]
  i3012.overrideShaderId = i3013[4]
  i3012.overrideShaderPassIndex = i3013[5]
  i3012.overrideMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3013[6], i3012.overrideMode)
  i3012.overrideDepthState = !!i3013[7]
  i3012.depthCompareFunction = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3013[8], i3012.depthCompareFunction)
  i3012.enableWrite = !!i3013[9]
  i3012.stencilSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.StencilStateData', i3013[10], i3012.stencilSettings)
  i3012.cameraSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings', i3013[11], i3012.cameraSettings)
  return i3012
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.EnumDescription"] = function (request, data, root) {
  var i3014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.EnumDescription' )
  var i3015 = data
  i3014.Value = i3015[0]
  return i3014
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings"] = function (request, data, root) {
  var i3016 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings' )
  var i3017 = data
  i3016.RenderQueueType = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3017[0], i3016.RenderQueueType)
  i3016.LayerMask = i3017[1]
  var i3019 = i3017[2]
  var i3018 = []
  for(var i = 0; i < i3019.length; i += 1) {
    i3018.push( i3019[i + 0] );
  }
  i3016.PassNames = i3018
  return i3016
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.StencilStateData"] = function (request, data, root) {
  var i3020 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.StencilStateData' )
  var i3021 = data
  i3020.overrideStencilState = !!i3021[0]
  i3020.stencilReference = i3021[1]
  i3020.stencilCompareFunctionValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3021[2], i3020.stencilCompareFunctionValue)
  i3020.passOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3021[3], i3020.passOperationValue)
  i3020.failOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3021[4], i3020.failOperationValue)
  i3020.zFailOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i3021[5], i3020.zFailOperationValue)
  return i3020
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings"] = function (request, data, root) {
  var i3022 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings' )
  var i3023 = data
  i3022.overrideCamera = !!i3023[0]
  i3022.restoreCamera = !!i3023[1]
  i3022.offset = new pc.Vec4( i3023[2], i3023[3], i3023[4], i3023[5] )
  i3022.cameraFieldOfView = i3023[6]
  return i3022
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.MeshCollider":{"sharedMesh":0,"convex":2,"enabled":3,"isTrigger":4,"material":5},"Luna.Unity.DTO.UnityEngine.Components.BoxCollider":{"center":0,"size":3,"enabled":6,"isTrigger":7,"material":8},"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Textures.Cubemap":{"name":0,"atlasId":1,"mipmapCount":2,"hdr":3,"size":4,"anisoLevel":5,"filterMode":6,"rects":7,"wrapU":8,"wrapV":9},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"isBaked":21,"mixedLightingMode":22,"enabled":23},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Components.Animation":{"playAutomatically":0,"clip":1,"clips":3,"wrapMode":4,"enabled":5},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset":{"AdditionalLightsRenderingMode":0,"LightRenderingMode":1,"MainLightRenderingModeValue":2,"SupportsMainLightShadows":3,"MixedLightingSupported":4,"MainLightShadowmapResolutionValue":5,"SupportsSoftShadows":6,"SoftShadowQualityValue":7,"ShadowDistance":8,"ShadowCascadeCount":9,"Cascade2Split":10,"Cascade3Split":11,"Cascade4Split":13,"CascadeBorder":16,"ShadowDepthBias":17,"ShadowNormalBias":18,"RequireDepthTexture":19,"RequireOpaqueTexture":20,"scriptableRendererData":21},"Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode":{"Disabled":0,"PerVertex":1,"PerPixel":2},"Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData":{"opaqueLayerMask":0,"transparentLayerMask":1,"RenderObjectsFeatures":2,"name":3},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects":{"settings":0,"name":1,"typeName":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip":{"name":0,"wrapMode":1,"isLooping":2,"length":3,"curves":4,"events":5,"halfPrecision":6,"_frameRate":7,"localBounds":8,"hasMuscleCurves":9,"clipMuscleConstant":10,"clipBindingConstant":11},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve":{"path":0,"hash":1,"componentType":2,"property":3,"keys":4,"objectReferenceKeys":5},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey":{"time":0,"value":1},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent":{"functionName":0,"floatParameter":1,"intParameter":2,"stringParameter":3,"objectReferenceParameter":4,"time":6},"Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds":{"center":0,"extends":3},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant":{"genericBindings":0,"pptrCurveMapping":1},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings":{"Event":0,"filterSettings":1,"overrideMaterialId":2,"overrideMaterialPassIndex":3,"overrideShaderId":4,"overrideShaderPassIndex":5,"overrideMode":6,"overrideDepthState":7,"depthCompareFunction":8,"enableWrite":9,"stencilSettings":10,"cameraSettings":11},"Luna.Unity.DTO.UnityEngine.Assets.EnumDescription":{"Value":0},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings":{"RenderQueueType":0,"LayerMask":1,"PassNames":2},"Luna.Unity.DTO.UnityEngine.Assets.StencilStateData":{"overrideStencilState":0,"stencilReference":1,"stencilCompareFunctionValue":2,"passOperationValue":3,"failOperationValue":4,"zFailOperationValue":5},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings":{"overrideCamera":0,"restoreCamera":1,"offset":2,"cameraFieldOfView":6}}

Deserializers.requiredComponents = {"53":[54],"55":[54],"56":[54],"57":[54],"58":[54],"59":[54],"60":[61],"62":[13],"63":[64],"65":[64],"66":[64],"67":[64],"68":[64],"69":[64],"70":[71],"72":[71],"73":[71],"74":[71],"75":[71],"76":[71],"77":[71],"78":[71],"79":[71],"80":[71],"81":[71],"82":[71],"83":[71],"84":[13],"85":[5],"86":[87],"88":[87],"40":[29],"89":[21],"27":[10],"48":[34],"90":[10],"91":[29],"92":[13],"93":[13],"20":[19],"94":[29],"95":[45,29],"96":[5],"97":[45,29],"98":[29],"99":[29],"100":[5,29],"101":[29,45],"102":[103],"104":[103],"105":[103],"106":[32],"107":[29],"108":[29],"43":[40],"33":[45,29],"109":[29],"42":[40],"110":[29],"111":[29],"112":[29],"113":[29],"114":[29],"115":[29],"116":[29],"50":[29],"117":[29],"118":[45,29],"119":[29],"49":[29],"120":[29],"121":[29],"34":[45,29],"122":[29],"123":[51],"124":[51],"52":[51],"125":[51],"126":[13],"127":[13]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Transform","UnityEngine.MeshFilter","UnityEngine.Mesh","UnityEngine.MeshRenderer","UnityEngine.Material","UnityEngine.MeshCollider","UnityEngine.BoxCollider","UnityEngine.MonoBehaviour","CharacterWalker","HeroMover","VirtualJoystick","UnityEngine.Camera","FreeBuilder","UnityEngine.Cubemap","UnityEngine.AudioListener","UnityEngine.ParticleSystem","UnityEngine.ParticleSystemRenderer","UnityEngine.Light","UnityEngine.Rendering.Universal.UniversalAdditionalLightData","PlayableConfig","UnityEngine.AudioClip","UnityEngine.AudioSource","TutorialBuildConfig","TutorialBuildFlow","CatCamera","NpcWander","BuildSpot","UnityEngine.RectTransform","UnityEngine.GameObject","TapCatcher","UnityEngine.UI.Button","UnityEngine.UI.Image","UnityEngine.UI.Text","InventoryPanel","CtaOverlay","Sfx","UnityEngine.Animation","UnityEngine.AnimationClip","UnityEngine.Canvas","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","OrientationLayout","UnityEngine.CanvasRenderer","UnityEngine.Sprite","UnityEngine.Font","TextBorder","UnityEngine.UI.ScrollRect","UnityEngine.UI.Mask","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.CharacterJoint","UnityEngine.Rigidbody","UnityEngine.ConfigurableJoint","UnityEngine.ConstantForce","UnityEngine.FixedJoint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","LunaController","ThirdPersonController","UnityEngine.Rendering.UI.UIFoldout","UnityEngine.Rendering.Universal.PixelPerfectCamera","UnityEngine.Rendering.Universal.UniversalAdditionalCameraData","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TextMeshProUGUI","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","Unity.VisualScripting.ScriptMachine","Unity.VisualScripting.StateMachine","UnityEngine.Purchasing.IAPButton","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.ContentSizeFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RawImage","UnityEngine.UI.RectMask2D","UnityEngine.UI.Scrollbar","UnityEngine.UI.Slider","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "6000.0.78f1";

Deserializers.productName = "CBBW2_V28";

Deserializers.lunaInitializationTime = "12/07/2026 10:03:34";

Deserializers.lunaDaysRunning = "17.7";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "C1_2610_DatDV_CBBW2_V29_YenTTH";

Deserializers.lunaAppID = "39768";

Deserializers.projectId = "3c72c65a16f0acb438eed22b8b16c24a";

Deserializers.packagesInfo = "com.unity.render-pipelines.universal: 17.0.4\ncom.unity.timeline: 1.8.12\ncom.unity.ugui: 2.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "True";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1746";

Deserializers.runtimeAnalysisExcludedMethodsCount = "3530";

Deserializers.runtimeAnalysisExcludedModules = "physics2d, reflection, mecanim-wasm";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "False";

Deserializers.isLunaCompilerV2Used = "False";

Deserializers.companyName = "Unity Technologies";

Deserializers.buildPlatform = "Android";

Deserializers.applicationIdentifier = "com.UnityTechnologies.com.unity.template.urpblank";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = false;

Deserializers.buildID = "c430cbe0-b850-423c-a152-52d9333352d5";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Purchasing","CodelessIAPStoreListener","InitializeCodelessPurchasingOnLoad"],["Unity","Services","Core","Internal","UnityServicesInitializer","EnableServicesInitializationAsync"],["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["Unity","Burst","BurstCompiler","ResetStaticsOnLoad"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["UnityEngine","Purchasing","Registration","IapCoreInitializeCallback","Register"],["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["Unity","Services","Core","Registration","CorePackageInitializer","InitializeOnLoad"],["Unity","Services","Core","Internal","TaskAsyncOperation","SetScheduler"],["Unity","Services","Core","Environments","Client","Scheduler","EngineStateHelper","Init"],["Unity","Services","Core","Environments","Client","Scheduler","ThreadHelper","Init"],["Unity","Services","Core","Editor","StatusInitializer","InitializeOnLoad"],["Ua2CoreInitializeCallback","Register"],["Unity","AI","Navigation","NavMeshModifierVolume","ClearNavMeshModifiers"],["Unity","AI","Navigation","NavMeshLink","ClearTrackedList"],["Unity","AI","Navigation","NavMeshSurface","ClearNavMeshSurfaces"],["Unity","AI","Navigation","NavMeshModifier","ClearNavMeshModifiers"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["Unity","Services","Core","Internal","UnityServicesInitializer","CreateStaticInstance"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[["Unity","Services","Core","Environments","Client","Http","JsonHelpers","RegisterTypesForAOT"],["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","Services","Core","UnityThreadUtils","CaptureUnityThreadInfo"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"],["GLTFast","Export","ImageExport","ResetStaticsOnLoad"],["GLTFast","Export","MaterialExport","ResetStaticsOnLoad"],["GLTFast","Export","NormalImageExport","ResetStaticsOnLoad"],["GLTFast","Export","MetaMaterialExportBuiltIn","ResetStaticsOnLoad"],["GLTFast","Export","OrmImageExport","ResetStaticsOnLoad"],["GLTFast","RenderPipelineUtils","ResetStaticsOnLoad"],["GLTFast","Jobs","CachedFunction","ResetStaticsOnLoad"],["GLTFast","GltfImport","ResetStaticsOnLoad"],["GLTFast","Materials","MaterialGenerator","ResetStaticsOnLoad"],["GLTFast","Materials","UniversalRPMaterialGenerator","ResetStaticsOnLoad"],["GLTFast","Addons","ImportAddonRegistry","ResetStaticsOnLoad"],["GLTFast","Materials","ShaderGraphMaterialGenerator","ResetStaticsOnLoad"],["GLTFast","GltfImportBase","ResetStaticsOnLoad"],["GLTFast","Materials","BuiltInMaterialGenerator","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

