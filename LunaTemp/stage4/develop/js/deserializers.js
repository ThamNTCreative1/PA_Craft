var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i1512 = root || request.c( 'UnityEngine.JointSpring' )
  var i1513 = data
  i1512.spring = i1513[0]
  i1512.damper = i1513[1]
  i1512.targetPosition = i1513[2]
  return i1512
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i1514 = root || request.c( 'UnityEngine.JointMotor' )
  var i1515 = data
  i1514.m_TargetVelocity = i1515[0]
  i1514.m_Force = i1515[1]
  i1514.m_FreeSpin = i1515[2]
  return i1514
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i1516 = root || request.c( 'UnityEngine.JointLimits' )
  var i1517 = data
  i1516.m_Min = i1517[0]
  i1516.m_Max = i1517[1]
  i1516.m_Bounciness = i1517[2]
  i1516.m_BounceMinVelocity = i1517[3]
  i1516.m_ContactDistance = i1517[4]
  i1516.minBounce = i1517[5]
  i1516.maxBounce = i1517[6]
  return i1516
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i1518 = root || request.c( 'UnityEngine.JointDrive' )
  var i1519 = data
  i1518.m_PositionSpring = i1519[0]
  i1518.m_PositionDamper = i1519[1]
  i1518.m_MaximumForce = i1519[2]
  i1518.m_UseAcceleration = i1519[3]
  return i1518
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i1520 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i1521 = data
  i1520.m_Spring = i1521[0]
  i1520.m_Damper = i1521[1]
  return i1520
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i1522 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i1523 = data
  i1522.m_Limit = i1523[0]
  i1522.m_Bounciness = i1523[1]
  i1522.m_ContactDistance = i1523[2]
  return i1522
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i1524 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i1525 = data
  i1524.m_ExtremumSlip = i1525[0]
  i1524.m_ExtremumValue = i1525[1]
  i1524.m_AsymptoteSlip = i1525[2]
  i1524.m_AsymptoteValue = i1525[3]
  i1524.m_Stiffness = i1525[4]
  return i1524
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i1526 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i1527 = data
  i1526.m_LowerAngle = i1527[0]
  i1526.m_UpperAngle = i1527[1]
  return i1526
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i1528 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i1529 = data
  i1528.m_MotorSpeed = i1529[0]
  i1528.m_MaximumMotorTorque = i1529[1]
  return i1528
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i1530 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i1531 = data
  i1530.m_DampingRatio = i1531[0]
  i1530.m_Frequency = i1531[1]
  i1530.m_Angle = i1531[2]
  return i1530
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i1532 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i1533 = data
  i1532.m_LowerTranslation = i1533[0]
  i1532.m_UpperTranslation = i1533[1]
  return i1532
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i1534 = root || new pc.UnityMaterial()
  var i1535 = data
  i1534.name = i1535[0]
  request.r(i1535[1], i1535[2], 0, i1534, 'shader')
  i1534.renderQueue = i1535[3]
  i1534.enableInstancing = !!i1535[4]
  var i1537 = i1535[5]
  var i1536 = []
  for(var i = 0; i < i1537.length; i += 1) {
    i1536.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i1537[i + 0]) );
  }
  i1534.floatParameters = i1536
  var i1539 = i1535[6]
  var i1538 = []
  for(var i = 0; i < i1539.length; i += 1) {
    i1538.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i1539[i + 0]) );
  }
  i1534.colorParameters = i1538
  var i1541 = i1535[7]
  var i1540 = []
  for(var i = 0; i < i1541.length; i += 1) {
    i1540.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i1541[i + 0]) );
  }
  i1534.vectorParameters = i1540
  var i1543 = i1535[8]
  var i1542 = []
  for(var i = 0; i < i1543.length; i += 1) {
    i1542.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i1543[i + 0]) );
  }
  i1534.textureParameters = i1542
  var i1545 = i1535[9]
  var i1544 = []
  for(var i = 0; i < i1545.length; i += 1) {
    i1544.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i1545[i + 0]) );
  }
  i1534.materialFlags = i1544
  return i1534
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i1548 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i1549 = data
  i1548.name = i1549[0]
  i1548.value = i1549[1]
  return i1548
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i1552 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i1553 = data
  i1552.name = i1553[0]
  i1552.value = new pc.Color(i1553[1], i1553[2], i1553[3], i1553[4])
  return i1552
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i1556 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i1557 = data
  i1556.name = i1557[0]
  i1556.value = new pc.Vec4( i1557[1], i1557[2], i1557[3], i1557[4] )
  return i1556
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i1560 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i1561 = data
  i1560.name = i1561[0]
  request.r(i1561[1], i1561[2], 0, i1560, 'value')
  return i1560
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i1564 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i1565 = data
  i1564.name = i1565[0]
  i1564.enabled = !!i1565[1]
  return i1564
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i1566 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i1567 = data
  i1566.name = i1567[0]
  i1566.width = i1567[1]
  i1566.height = i1567[2]
  i1566.mipmapCount = i1567[3]
  i1566.anisoLevel = i1567[4]
  i1566.filterMode = i1567[5]
  i1566.hdr = !!i1567[6]
  i1566.format = i1567[7]
  i1566.wrapMode = i1567[8]
  i1566.alphaIsTransparency = !!i1567[9]
  i1566.alphaSource = i1567[10]
  i1566.graphicsFormat = i1567[11]
  i1566.sRGBTexture = !!i1567[12]
  i1566.desiredColorSpace = i1567[13]
  i1566.wrapU = i1567[14]
  i1566.wrapV = i1567[15]
  return i1566
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i1568 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i1569 = data
  i1568.position = new pc.Vec3( i1569[0], i1569[1], i1569[2] )
  i1568.scale = new pc.Vec3( i1569[3], i1569[4], i1569[5] )
  i1568.rotation = new pc.Quat(i1569[6], i1569[7], i1569[8], i1569[9])
  return i1568
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i1570 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i1571 = data
  request.r(i1571[0], i1571[1], 0, i1570, 'sharedMesh')
  return i1570
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i1572 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i1573 = data
  request.r(i1573[0], i1573[1], 0, i1572, 'additionalVertexStreams')
  i1572.enabled = !!i1573[2]
  request.r(i1573[3], i1573[4], 0, i1572, 'sharedMaterial')
  var i1575 = i1573[5]
  var i1574 = []
  for(var i = 0; i < i1575.length; i += 2) {
  request.r(i1575[i + 0], i1575[i + 1], 2, i1574, '')
  }
  i1572.sharedMaterials = i1574
  i1572.receiveShadows = !!i1573[6]
  i1572.shadowCastingMode = i1573[7]
  i1572.sortingLayerID = i1573[8]
  i1572.sortingOrder = i1573[9]
  i1572.lightmapIndex = i1573[10]
  i1572.lightmapSceneIndex = i1573[11]
  i1572.lightmapScaleOffset = new pc.Vec4( i1573[12], i1573[13], i1573[14], i1573[15] )
  i1572.lightProbeUsage = i1573[16]
  i1572.reflectionProbeUsage = i1573[17]
  return i1572
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i1578 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i1579 = data
  i1578.name = i1579[0]
  i1578.tagId = i1579[1]
  i1578.enabled = !!i1579[2]
  i1578.isStatic = !!i1579[3]
  i1578.layer = i1579[4]
  return i1578
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshCollider"] = function (request, data, root) {
  var i1580 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshCollider' )
  var i1581 = data
  request.r(i1581[0], i1581[1], 0, i1580, 'sharedMesh')
  i1580.convex = !!i1581[2]
  i1580.enabled = !!i1581[3]
  i1580.isTrigger = !!i1581[4]
  request.r(i1581[5], i1581[6], 0, i1580, 'material')
  return i1580
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.BoxCollider"] = function (request, data, root) {
  var i1582 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.BoxCollider' )
  var i1583 = data
  i1582.center = new pc.Vec3( i1583[0], i1583[1], i1583[2] )
  i1582.size = new pc.Vec3( i1583[3], i1583[4], i1583[5] )
  i1582.enabled = !!i1583[6]
  i1582.isTrigger = !!i1583[7]
  request.r(i1583[8], i1583[9], 0, i1582, 'material')
  return i1582
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i1584 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i1585 = data
  i1584.name = i1585[0]
  i1584.halfPrecision = !!i1585[1]
  i1584.useSimplification = !!i1585[2]
  i1584.useUInt32IndexFormat = !!i1585[3]
  i1584.vertexCount = i1585[4]
  i1584.aabb = i1585[5]
  var i1587 = i1585[6]
  var i1586 = []
  for(var i = 0; i < i1587.length; i += 1) {
    i1586.push( !!i1587[i + 0] );
  }
  i1584.streams = i1586
  i1584.vertices = i1585[7]
  var i1589 = i1585[8]
  var i1588 = []
  for(var i = 0; i < i1589.length; i += 1) {
    i1588.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i1589[i + 0]) );
  }
  i1584.subMeshes = i1588
  var i1591 = i1585[9]
  var i1590 = []
  for(var i = 0; i < i1591.length; i += 16) {
    i1590.push( new pc.Mat4().setData(i1591[i + 0], i1591[i + 1], i1591[i + 2], i1591[i + 3],  i1591[i + 4], i1591[i + 5], i1591[i + 6], i1591[i + 7],  i1591[i + 8], i1591[i + 9], i1591[i + 10], i1591[i + 11],  i1591[i + 12], i1591[i + 13], i1591[i + 14], i1591[i + 15]) );
  }
  i1584.bindposes = i1590
  var i1593 = i1585[10]
  var i1592 = []
  for(var i = 0; i < i1593.length; i += 1) {
    i1592.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i1593[i + 0]) );
  }
  i1584.blendShapes = i1592
  return i1584
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i1598 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i1599 = data
  i1598.triangles = i1599[0]
  return i1598
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i1604 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i1605 = data
  i1604.name = i1605[0]
  var i1607 = i1605[1]
  var i1606 = []
  for(var i = 0; i < i1607.length; i += 1) {
    i1606.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i1607[i + 0]) );
  }
  i1604.frames = i1606
  return i1604
}

Deserializers["CharacterWalker"] = function (request, data, root) {
  var i1608 = root || request.c( 'CharacterWalker' )
  var i1609 = data
  i1608.speed = i1609[0]
  i1608.speedMultiplier = i1609[1]
  i1608.turnSpeed = i1609[2]
  i1608.swingAngle = i1609[3]
  i1608.swingFreq = i1609[4]
  i1608.bobBody = !!i1609[5]
  i1608.externalControl = !!i1609[6]
  i1608.externalMoving = !!i1609[7]
  return i1608
}

Deserializers["HeroMover"] = function (request, data, root) {
  var i1610 = root || request.c( 'HeroMover' )
  var i1611 = data
  request.r(i1611[0], i1611[1], 0, i1610, 'walker')
  request.r(i1611[2], i1611[3], 0, i1610, 'joystick')
  request.r(i1611[4], i1611[5], 0, i1610, 'cam')
  request.r(i1611[6], i1611[7], 0, i1610, 'builder')
  i1610.speed = i1611[8]
  i1610.turnSpeed = i1611[9]
  i1610.jumpHeight = i1611[10]
  i1610.jumpTime = i1611[11]
  i1610.minXZ = new pc.Vec2( i1611[12], i1611[13] )
  i1610.maxXZ = new pc.Vec2( i1611[14], i1611[15] )
  return i1610
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i1612 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i1613 = data
  i1612.name = i1613[0]
  i1612.atlasId = i1613[1]
  i1612.mipmapCount = i1613[2]
  i1612.hdr = !!i1613[3]
  i1612.size = i1613[4]
  i1612.anisoLevel = i1613[5]
  i1612.filterMode = i1613[6]
  var i1615 = i1613[7]
  var i1614 = []
  for(var i = 0; i < i1615.length; i += 4) {
    i1614.push( UnityEngine.Rect.MinMaxRect(i1615[i + 0], i1615[i + 1], i1615[i + 2], i1615[i + 3]) );
  }
  i1612.rects = i1614
  i1612.wrapU = i1613[8]
  i1612.wrapV = i1613[9]
  return i1612
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i1618 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i1619 = data
  i1618.name = i1619[0]
  i1618.index = i1619[1]
  i1618.startup = !!i1619[2]
  return i1618
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i1620 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i1621 = data
  i1620.aspect = i1621[0]
  i1620.orthographic = !!i1621[1]
  i1620.orthographicSize = i1621[2]
  i1620.backgroundColor = new pc.Color(i1621[3], i1621[4], i1621[5], i1621[6])
  i1620.nearClipPlane = i1621[7]
  i1620.farClipPlane = i1621[8]
  i1620.fieldOfView = i1621[9]
  i1620.depth = i1621[10]
  i1620.clearFlags = i1621[11]
  i1620.cullingMask = i1621[12]
  i1620.rect = i1621[13]
  request.r(i1621[14], i1621[15], 0, i1620, 'targetTexture')
  i1620.usePhysicalProperties = !!i1621[16]
  i1620.focalLength = i1621[17]
  i1620.sensorSize = new pc.Vec2( i1621[18], i1621[19] )
  i1620.lensShift = new pc.Vec2( i1621[20], i1621[21] )
  i1620.gateFit = i1621[22]
  i1620.commandBufferCount = i1621[23]
  i1620.cameraType = i1621[24]
  i1620.enabled = !!i1621[25]
  return i1620
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i1622 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i1623 = data
  i1622.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i1623[0], i1622.main)
  i1622.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i1623[1], i1622.colorBySpeed)
  i1622.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i1623[2], i1622.colorOverLifetime)
  i1622.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i1623[3], i1622.emission)
  i1622.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i1623[4], i1622.rotationBySpeed)
  i1622.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i1623[5], i1622.rotationOverLifetime)
  i1622.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i1623[6], i1622.shape)
  i1622.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i1623[7], i1622.sizeBySpeed)
  i1622.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i1623[8], i1622.sizeOverLifetime)
  i1622.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i1623[9], i1622.textureSheetAnimation)
  i1622.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i1623[10], i1622.velocityOverLifetime)
  i1622.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i1623[11], i1622.noise)
  i1622.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i1623[12], i1622.inheritVelocity)
  i1622.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i1623[13], i1622.forceOverLifetime)
  i1622.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i1623[14], i1622.limitVelocityOverLifetime)
  i1622.useAutoRandomSeed = !!i1623[15]
  i1622.randomSeed = i1623[16]
  return i1622
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i1624 = root || new pc.ParticleSystemMain()
  var i1625 = data
  i1624.duration = i1625[0]
  i1624.loop = !!i1625[1]
  i1624.prewarm = !!i1625[2]
  i1624.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[3], i1624.startDelay)
  i1624.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[4], i1624.startLifetime)
  i1624.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[5], i1624.startSpeed)
  i1624.startSize3D = !!i1625[6]
  i1624.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[7], i1624.startSizeX)
  i1624.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[8], i1624.startSizeY)
  i1624.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[9], i1624.startSizeZ)
  i1624.startRotation3D = !!i1625[10]
  i1624.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[11], i1624.startRotationX)
  i1624.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[12], i1624.startRotationY)
  i1624.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[13], i1624.startRotationZ)
  i1624.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1625[14], i1624.startColor)
  i1624.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1625[15], i1624.gravityModifier)
  i1624.simulationSpace = i1625[16]
  request.r(i1625[17], i1625[18], 0, i1624, 'customSimulationSpace')
  i1624.simulationSpeed = i1625[19]
  i1624.useUnscaledTime = !!i1625[20]
  i1624.scalingMode = i1625[21]
  i1624.playOnAwake = !!i1625[22]
  i1624.maxParticles = i1625[23]
  i1624.emitterVelocityMode = i1625[24]
  i1624.stopAction = i1625[25]
  return i1624
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i1626 = root || new pc.MinMaxCurve()
  var i1627 = data
  i1626.mode = i1627[0]
  i1626.curveMin = new pc.AnimationCurve( { keys_flow: i1627[1] } )
  i1626.curveMax = new pc.AnimationCurve( { keys_flow: i1627[2] } )
  i1626.curveMultiplier = i1627[3]
  i1626.constantMin = i1627[4]
  i1626.constantMax = i1627[5]
  return i1626
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i1628 = root || new pc.MinMaxGradient()
  var i1629 = data
  i1628.mode = i1629[0]
  i1628.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1629[1], i1628.gradientMin)
  i1628.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1629[2], i1628.gradientMax)
  i1628.colorMin = new pc.Color(i1629[3], i1629[4], i1629[5], i1629[6])
  i1628.colorMax = new pc.Color(i1629[7], i1629[8], i1629[9], i1629[10])
  return i1628
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i1630 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i1631 = data
  i1630.mode = i1631[0]
  var i1633 = i1631[1]
  var i1632 = []
  for(var i = 0; i < i1633.length; i += 1) {
    i1632.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i1633[i + 0]) );
  }
  i1630.colorKeys = i1632
  var i1635 = i1631[2]
  var i1634 = []
  for(var i = 0; i < i1635.length; i += 1) {
    i1634.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i1635[i + 0]) );
  }
  i1630.alphaKeys = i1634
  return i1630
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i1636 = root || new pc.ParticleSystemColorBySpeed()
  var i1637 = data
  i1636.enabled = !!i1637[0]
  i1636.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1637[1], i1636.color)
  i1636.range = new pc.Vec2( i1637[2], i1637[3] )
  return i1636
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i1640 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i1641 = data
  i1640.color = new pc.Color(i1641[0], i1641[1], i1641[2], i1641[3])
  i1640.time = i1641[4]
  return i1640
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i1644 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i1645 = data
  i1644.alpha = i1645[0]
  i1644.time = i1645[1]
  return i1644
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i1646 = root || new pc.ParticleSystemColorOverLifetime()
  var i1647 = data
  i1646.enabled = !!i1647[0]
  i1646.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1647[1], i1646.color)
  return i1646
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i1648 = root || new pc.ParticleSystemEmitter()
  var i1649 = data
  i1648.enabled = !!i1649[0]
  i1648.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1649[1], i1648.rateOverTime)
  i1648.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1649[2], i1648.rateOverDistance)
  var i1651 = i1649[3]
  var i1650 = []
  for(var i = 0; i < i1651.length; i += 1) {
    i1650.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i1651[i + 0]) );
  }
  i1648.bursts = i1650
  return i1648
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i1654 = root || new pc.ParticleSystemBurst()
  var i1655 = data
  i1654.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1655[0], i1654.count)
  i1654.cycleCount = i1655[1]
  i1654.minCount = i1655[2]
  i1654.maxCount = i1655[3]
  i1654.repeatInterval = i1655[4]
  i1654.time = i1655[5]
  return i1654
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i1656 = root || new pc.ParticleSystemRotationBySpeed()
  var i1657 = data
  i1656.enabled = !!i1657[0]
  i1656.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1657[1], i1656.x)
  i1656.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1657[2], i1656.y)
  i1656.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1657[3], i1656.z)
  i1656.separateAxes = !!i1657[4]
  i1656.range = new pc.Vec2( i1657[5], i1657[6] )
  return i1656
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i1658 = root || new pc.ParticleSystemRotationOverLifetime()
  var i1659 = data
  i1658.enabled = !!i1659[0]
  i1658.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1659[1], i1658.x)
  i1658.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1659[2], i1658.y)
  i1658.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1659[3], i1658.z)
  i1658.separateAxes = !!i1659[4]
  return i1658
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i1660 = root || new pc.ParticleSystemShape()
  var i1661 = data
  i1660.enabled = !!i1661[0]
  i1660.shapeType = i1661[1]
  i1660.randomDirectionAmount = i1661[2]
  i1660.sphericalDirectionAmount = i1661[3]
  i1660.randomPositionAmount = i1661[4]
  i1660.alignToDirection = !!i1661[5]
  i1660.radius = i1661[6]
  i1660.radiusMode = i1661[7]
  i1660.radiusSpread = i1661[8]
  i1660.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1661[9], i1660.radiusSpeed)
  i1660.radiusThickness = i1661[10]
  i1660.angle = i1661[11]
  i1660.length = i1661[12]
  i1660.boxThickness = new pc.Vec3( i1661[13], i1661[14], i1661[15] )
  i1660.meshShapeType = i1661[16]
  request.r(i1661[17], i1661[18], 0, i1660, 'mesh')
  request.r(i1661[19], i1661[20], 0, i1660, 'meshRenderer')
  request.r(i1661[21], i1661[22], 0, i1660, 'skinnedMeshRenderer')
  i1660.useMeshMaterialIndex = !!i1661[23]
  i1660.meshMaterialIndex = i1661[24]
  i1660.useMeshColors = !!i1661[25]
  i1660.normalOffset = i1661[26]
  i1660.arc = i1661[27]
  i1660.arcMode = i1661[28]
  i1660.arcSpread = i1661[29]
  i1660.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1661[30], i1660.arcSpeed)
  i1660.donutRadius = i1661[31]
  i1660.position = new pc.Vec3( i1661[32], i1661[33], i1661[34] )
  i1660.rotation = new pc.Vec3( i1661[35], i1661[36], i1661[37] )
  i1660.scale = new pc.Vec3( i1661[38], i1661[39], i1661[40] )
  return i1660
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i1662 = root || new pc.ParticleSystemSizeBySpeed()
  var i1663 = data
  i1662.enabled = !!i1663[0]
  i1662.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1663[1], i1662.x)
  i1662.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1663[2], i1662.y)
  i1662.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1663[3], i1662.z)
  i1662.separateAxes = !!i1663[4]
  i1662.range = new pc.Vec2( i1663[5], i1663[6] )
  return i1662
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i1664 = root || new pc.ParticleSystemSizeOverLifetime()
  var i1665 = data
  i1664.enabled = !!i1665[0]
  i1664.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1665[1], i1664.x)
  i1664.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1665[2], i1664.y)
  i1664.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1665[3], i1664.z)
  i1664.separateAxes = !!i1665[4]
  return i1664
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i1666 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i1667 = data
  i1666.enabled = !!i1667[0]
  i1666.mode = i1667[1]
  i1666.animation = i1667[2]
  i1666.numTilesX = i1667[3]
  i1666.numTilesY = i1667[4]
  i1666.useRandomRow = !!i1667[5]
  i1666.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1667[6], i1666.frameOverTime)
  i1666.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1667[7], i1666.startFrame)
  i1666.cycleCount = i1667[8]
  i1666.rowIndex = i1667[9]
  i1666.flipU = i1667[10]
  i1666.flipV = i1667[11]
  i1666.spriteCount = i1667[12]
  var i1669 = i1667[13]
  var i1668 = []
  for(var i = 0; i < i1669.length; i += 2) {
  request.r(i1669[i + 0], i1669[i + 1], 2, i1668, '')
  }
  i1666.sprites = i1668
  return i1666
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i1672 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i1673 = data
  i1672.enabled = !!i1673[0]
  i1672.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[1], i1672.x)
  i1672.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[2], i1672.y)
  i1672.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[3], i1672.z)
  i1672.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[4], i1672.radial)
  i1672.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[5], i1672.speedModifier)
  i1672.space = i1673[6]
  i1672.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[7], i1672.orbitalX)
  i1672.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[8], i1672.orbitalY)
  i1672.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[9], i1672.orbitalZ)
  i1672.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[10], i1672.orbitalOffsetX)
  i1672.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[11], i1672.orbitalOffsetY)
  i1672.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1673[12], i1672.orbitalOffsetZ)
  return i1672
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i1674 = root || new pc.ParticleSystemNoise()
  var i1675 = data
  i1674.enabled = !!i1675[0]
  i1674.separateAxes = !!i1675[1]
  i1674.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[2], i1674.strengthX)
  i1674.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[3], i1674.strengthY)
  i1674.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[4], i1674.strengthZ)
  i1674.frequency = i1675[5]
  i1674.damping = !!i1675[6]
  i1674.octaveCount = i1675[7]
  i1674.octaveMultiplier = i1675[8]
  i1674.octaveScale = i1675[9]
  i1674.quality = i1675[10]
  i1674.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[11], i1674.scrollSpeed)
  i1674.scrollSpeedMultiplier = i1675[12]
  i1674.remapEnabled = !!i1675[13]
  i1674.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[14], i1674.remapX)
  i1674.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[15], i1674.remapY)
  i1674.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[16], i1674.remapZ)
  i1674.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[17], i1674.positionAmount)
  i1674.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[18], i1674.rotationAmount)
  i1674.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1675[19], i1674.sizeAmount)
  return i1674
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i1676 = root || new pc.ParticleSystemInheritVelocity()
  var i1677 = data
  i1676.enabled = !!i1677[0]
  i1676.mode = i1677[1]
  i1676.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1677[2], i1676.curve)
  return i1676
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i1678 = root || new pc.ParticleSystemForceOverLifetime()
  var i1679 = data
  i1678.enabled = !!i1679[0]
  i1678.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1679[1], i1678.x)
  i1678.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1679[2], i1678.y)
  i1678.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1679[3], i1678.z)
  i1678.space = i1679[4]
  i1678.randomized = !!i1679[5]
  return i1678
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i1680 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i1681 = data
  i1680.enabled = !!i1681[0]
  i1680.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1681[1], i1680.limit)
  i1680.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1681[2], i1680.limitX)
  i1680.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1681[3], i1680.limitY)
  i1680.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1681[4], i1680.limitZ)
  i1680.dampen = i1681[5]
  i1680.separateAxes = !!i1681[6]
  i1680.space = i1681[7]
  i1680.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1681[8], i1680.drag)
  i1680.multiplyDragByParticleSize = !!i1681[9]
  i1680.multiplyDragByParticleVelocity = !!i1681[10]
  return i1680
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i1682 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i1683 = data
  request.r(i1683[0], i1683[1], 0, i1682, 'mesh')
  i1682.meshCount = i1683[2]
  i1682.activeVertexStreamsCount = i1683[3]
  i1682.alignment = i1683[4]
  i1682.renderMode = i1683[5]
  i1682.sortMode = i1683[6]
  i1682.lengthScale = i1683[7]
  i1682.velocityScale = i1683[8]
  i1682.cameraVelocityScale = i1683[9]
  i1682.normalDirection = i1683[10]
  i1682.sortingFudge = i1683[11]
  i1682.minParticleSize = i1683[12]
  i1682.maxParticleSize = i1683[13]
  i1682.pivot = new pc.Vec3( i1683[14], i1683[15], i1683[16] )
  request.r(i1683[17], i1683[18], 0, i1682, 'trailMaterial')
  i1682.applyActiveColorSpace = !!i1683[19]
  i1682.enabled = !!i1683[20]
  request.r(i1683[21], i1683[22], 0, i1682, 'sharedMaterial')
  var i1685 = i1683[23]
  var i1684 = []
  for(var i = 0; i < i1685.length; i += 2) {
  request.r(i1685[i + 0], i1685[i + 1], 2, i1684, '')
  }
  i1682.sharedMaterials = i1684
  i1682.receiveShadows = !!i1683[24]
  i1682.shadowCastingMode = i1683[25]
  i1682.sortingLayerID = i1683[26]
  i1682.sortingOrder = i1683[27]
  i1682.lightmapIndex = i1683[28]
  i1682.lightmapSceneIndex = i1683[29]
  i1682.lightmapScaleOffset = new pc.Vec4( i1683[30], i1683[31], i1683[32], i1683[33] )
  i1682.lightProbeUsage = i1683[34]
  i1682.reflectionProbeUsage = i1683[35]
  return i1682
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i1686 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i1687 = data
  i1686.type = i1687[0]
  i1686.color = new pc.Color(i1687[1], i1687[2], i1687[3], i1687[4])
  i1686.cullingMask = i1687[5]
  i1686.intensity = i1687[6]
  i1686.range = i1687[7]
  i1686.spotAngle = i1687[8]
  i1686.shadows = i1687[9]
  i1686.shadowNormalBias = i1687[10]
  i1686.shadowBias = i1687[11]
  i1686.shadowStrength = i1687[12]
  i1686.shadowResolution = i1687[13]
  i1686.lightmapBakeType = i1687[14]
  i1686.renderMode = i1687[15]
  request.r(i1687[16], i1687[17], 0, i1686, 'cookie')
  i1686.cookieSize = i1687[18]
  i1686.shadowNearPlane = i1687[19]
  i1686.occlusionMaskChannel = i1687[20]
  i1686.isBaked = !!i1687[21]
  i1686.mixedLightingMode = i1687[22]
  i1686.enabled = !!i1687[23]
  return i1686
}

Deserializers["UnityEngine.Rendering.Universal.UniversalAdditionalLightData"] = function (request, data, root) {
  var i1688 = root || request.c( 'UnityEngine.Rendering.Universal.UniversalAdditionalLightData' )
  var i1689 = data
  i1688.m_Version = i1689[0]
  i1688.m_UsePipelineSettings = !!i1689[1]
  i1688.m_AdditionalLightsShadowResolutionTier = i1689[2]
  i1688.m_LightLayerMask = i1689[3]
  i1688.m_RenderingLayers = i1689[4]
  i1688.m_CustomShadowLayers = !!i1689[5]
  i1688.m_ShadowLayerMask = i1689[6]
  i1688.m_ShadowRenderingLayers = i1689[7]
  i1688.m_LightCookieSize = new pc.Vec2( i1689[8], i1689[9] )
  i1688.m_LightCookieOffset = new pc.Vec2( i1689[10], i1689[11] )
  i1688.m_SoftShadowQuality = i1689[12]
  return i1688
}

Deserializers["PlayableConfig"] = function (request, data, root) {
  var i1690 = root || request.c( 'PlayableConfig' )
  var i1691 = data
  i1690.chooseText = i1691[0]
  i1690.moveHintText = i1691[1]
  i1690.lookHintText = i1691[2]
  i1690.selectHintText = i1691[3]
  i1690.placeHintText = i1691[4]
  i1690.endText = i1691[5]
  i1690.ctaText = i1691[6]
  i1690.moveText = i1691[7]
  i1690.hideHintAfter = i1691[8]
  i1690.introDuration = i1691[9]
  i1690.placeCountToEnd = i1691[10]
  i1690.timeToStore = i1691[11]
  i1690.autoStoreOnEnd = !!i1691[12]
  i1690.brightness = i1691[13]
  i1690.bgmOn = !!i1691[14]
  i1690.bgmVolume = i1691[15]
  i1690.sfxOn = !!i1691[16]
  i1690.sfxVolume = i1691[17]
  request.r(i1691[18], i1691[19], 0, i1690, 'bgmClip')
  i1690.npcCount = i1691[20]
  i1690.npcMinRadius = i1691[21]
  i1690.npcMaxRadius = i1691[22]
  i1690.npcSpeed = i1691[23]
  return i1690
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i1692 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i1693 = data
  request.r(i1693[0], i1693[1], 0, i1692, 'clip')
  request.r(i1693[2], i1693[3], 0, i1692, 'outputAudioMixerGroup')
  i1692.playOnAwake = !!i1693[4]
  i1692.loop = !!i1693[5]
  i1692.time = i1693[6]
  i1692.volume = i1693[7]
  i1692.pitch = i1693[8]
  i1692.enabled = !!i1693[9]
  return i1692
}

Deserializers["TutorialBuildConfig"] = function (request, data, root) {
  var i1694 = root || request.c( 'TutorialBuildConfig' )
  var i1695 = data
  i1694.openText = i1695[0]
  i1694.pickText = i1695[1]
  i1694.placeText = i1695[2]
  i1694.whiteText = i1695[3]
  i1694.freeText = i1695[4]
  i1694.endText = i1695[5]
  i1694.buttonText = i1695[6]
  i1694.freeBlocks = i1695[7]
  i1694.timeToEnd = i1695[8]
  request.r(i1695[9], i1695[10], 0, i1694, 'bgm')
  return i1694
}

Deserializers["TutorialBuildFlow"] = function (request, data, root) {
  var i1696 = root || request.c( 'TutorialBuildFlow' )
  var i1697 = data
  i1696.step = i1697[0]
  request.r(i1697[1], i1697[2], 0, i1696, 'config')
  request.r(i1697[3], i1697[4], 0, i1696, 'cam')
  request.r(i1697[5], i1697[6], 0, i1696, 'catCamera')
  request.r(i1697[7], i1697[8], 0, i1696, 'hero')
  request.r(i1697[9], i1697[10], 0, i1696, 'heroWalker')
  var i1699 = i1697[11]
  var i1698 = []
  for(var i = 0; i < i1699.length; i += 2) {
  request.r(i1699[i + 0], i1699[i + 1], 2, i1698, '')
  }
  i1696.npcs = i1698
  request.r(i1697[12], i1697[13], 0, i1696, 'builder')
  var i1701 = i1697[14]
  var i1700 = []
  for(var i = 0; i < i1701.length; i += 2) {
  request.r(i1701[i + 0], i1701[i + 1], 2, i1700, '')
  }
  i1696.spots = i1700
  i1696.pinkTutorialCount = i1697[15]
  request.r(i1697[16], i1697[17], 0, i1696, 'ghostMaterial')
  request.r(i1697[18], i1697[19], 0, i1696, 'placeFx')
  request.r(i1697[20], i1697[21], 0, i1696, 'finishFx')
  request.r(i1697[22], i1697[23], 0, i1696, 'bgm')
  request.r(i1697[24], i1697[25], 0, i1696, 'uiLayer')
  request.r(i1697[26], i1697[27], 0, i1696, 'hud')
  request.r(i1697[28], i1697[29], 0, i1696, 'tapCatcher')
  request.r(i1697[30], i1697[31], 0, i1696, 'jumpButton')
  request.r(i1697[32], i1697[33], 0, i1696, 'dim')
  request.r(i1697[34], i1697[35], 0, i1696, 'dotsButton')
  var i1703 = i1697[36]
  var i1702 = []
  for(var i = 0; i < i1703.length; i += 2) {
  request.r(i1703[i + 0], i1703[i + 1], 2, i1702, '')
  }
  i1696.slotButtons = i1702
  var i1705 = i1697[37]
  var i1704 = []
  for(var i = 0; i < i1705.length; i += 2) {
  request.r(i1705[i + 0], i1705[i + 1], 2, i1704, '')
  }
  i1696.slotIcons = i1704
  var i1707 = i1697[38]
  var i1706 = []
  for(var i = 0; i < i1707.length; i += 2) {
  request.r(i1707[i + 0], i1707[i + 1], 2, i1706, '')
  }
  i1696.slotCounts = i1706
  request.r(i1697[39], i1697[40], 0, i1696, 'selectFrame')
  request.r(i1697[41], i1697[42], 0, i1696, 'panel')
  request.r(i1697[43], i1697[44], 0, i1696, 'hand')
  request.r(i1697[45], i1697[46], 0, i1696, 'arrow')
  request.r(i1697[47], i1697[48], 0, i1696, 'flyIcon')
  request.r(i1697[49], i1697[50], 0, i1696, 'hint')
  request.r(i1697[51], i1697[52], 0, i1696, 'endCard')
  request.r(i1697[53], i1697[54], 0, i1696, 'endTitle')
  request.r(i1697[55], i1697[56], 0, i1696, 'endButtonText')
  request.r(i1697[57], i1697[58], 0, i1696, 'endButton')
  request.r(i1697[59], i1697[60], 0, i1696, 'cta')
  i1696.introHold = i1697[61]
  i1696.cameraMove = i1697[62]
  i1696.idleHint = i1697[63]
  return i1696
}

Deserializers["CatCamera"] = function (request, data, root) {
  var i1718 = root || request.c( 'CatCamera' )
  var i1719 = data
  request.r(i1719[0], i1719[1], 0, i1718, 'cam')
  request.r(i1719[2], i1719[3], 0, i1718, 'hero')
  request.r(i1719[4], i1719[5], 0, i1718, 'builder')
  i1718.followPivot = new pc.Vec3( i1719[6], i1719[7], i1719[8] )
  i1718.houseToHero = i1719[9]
  i1718.lookSpeed = i1719[10]
  i1718.target = new pc.Vec3( i1719[11], i1719[12], i1719[13] )
  i1718.sideOffset = i1719[14]
  i1718.minDistance = i1719[15]
  i1718.fitHalfWidth = i1719[16]
  i1718.introOffset = new pc.Vec3( i1719[17], i1719[18], i1719[19] )
  i1718.introLook = new pc.Vec3( i1719[20], i1719[21], i1719[22] )
  return i1718
}

Deserializers["FreeBuilder"] = function (request, data, root) {
  var i1720 = root || request.c( 'FreeBuilder' )
  var i1721 = data
  i1720.origin = new pc.Vec3( i1721[0], i1721[1], i1721[2] )
  i1720.cell = i1721[3]
  i1720.builtCells = i1721[4]
  i1720.houseLow = new pc.Vec3( i1721[5], i1721[6], i1721[7] )
  i1720.houseHigh = new pc.Vec3( i1721[8], i1721[9], i1721[10] )
  var i1723 = i1721[11]
  var i1722 = []
  for(var i = 0; i < i1723.length; i += 2) {
  request.r(i1723[i + 0], i1723[i + 1], 2, i1722, '')
  }
  i1720.templates = i1722
  i1720.softCells = i1721[12]
  i1720.doorType = i1721[13]
  i1720.plantType = i1721[14]
  i1720.fenceType = i1721[15]
  i1720.mapMask = UnityEngine.LayerMask.FromIntegerValue( i1721[16] )
  i1720.maxDistance = i1721[17]
  return i1720
}

Deserializers["Sfx"] = function (request, data, root) {
  var i1726 = root || request.c( 'Sfx' )
  var i1727 = data
  request.r(i1727[0], i1727[1], 0, i1726, 'source')
  request.r(i1727[2], i1727[3], 0, i1726, 'click')
  var i1729 = i1727[4]
  var i1728 = []
  for(var i = 0; i < i1729.length; i += 2) {
  request.r(i1729[i + 0], i1729[i + 1], 2, i1728, '')
  }
  i1726.place = i1728
  request.r(i1727[5], i1727[6], 0, i1726, 'extra')
  return i1726
}

Deserializers["NpcWander"] = function (request, data, root) {
  var i1732 = root || request.c( 'NpcWander' )
  var i1733 = data
  request.r(i1733[0], i1733[1], 0, i1732, 'player')
  request.r(i1733[2], i1733[3], 0, i1732, 'view')
  i1732.minRadius = i1733[4]
  i1732.maxRadius = i1733[5]
  i1732.coneAngle = i1733[6]
  i1732.minPlayerDist = i1733[7]
  i1732.minNpcDist = i1733[8]
  i1732.catchUpDist = i1733[9]
  i1732.waitMin = i1733[10]
  i1732.waitMax = i1733[11]
  i1732.groundY = i1733[12]
  i1732.groundMask = UnityEngine.LayerMask.FromIntegerValue( i1733[13] )
  return i1732
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animation"] = function (request, data, root) {
  var i1734 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animation' )
  var i1735 = data
  i1734.playAutomatically = !!i1735[0]
  request.r(i1735[1], i1735[2], 0, i1734, 'clip')
  var i1737 = i1735[3]
  var i1736 = []
  for(var i = 0; i < i1737.length; i += 2) {
  request.r(i1737[i + 0], i1737[i + 1], 2, i1736, '')
  }
  i1734.clips = i1736
  i1734.wrapMode = i1735[4]
  i1734.enabled = !!i1735[5]
  return i1734
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i1740 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i1741 = data
  i1740.pivot = new pc.Vec2( i1741[0], i1741[1] )
  i1740.anchorMin = new pc.Vec2( i1741[2], i1741[3] )
  i1740.anchorMax = new pc.Vec2( i1741[4], i1741[5] )
  i1740.sizeDelta = new pc.Vec2( i1741[6], i1741[7] )
  i1740.anchoredPosition3D = new pc.Vec3( i1741[8], i1741[9], i1741[10] )
  i1740.rotation = new pc.Quat(i1741[11], i1741[12], i1741[13], i1741[14])
  i1740.scale = new pc.Vec3( i1741[15], i1741[16], i1741[17] )
  return i1740
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i1742 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i1743 = data
  i1742.planeDistance = i1743[0]
  i1742.referencePixelsPerUnit = i1743[1]
  i1742.isFallbackOverlay = !!i1743[2]
  i1742.renderMode = i1743[3]
  i1742.renderOrder = i1743[4]
  i1742.sortingLayerName = i1743[5]
  i1742.sortingOrder = i1743[6]
  i1742.scaleFactor = i1743[7]
  request.r(i1743[8], i1743[9], 0, i1742, 'worldCamera')
  i1742.overrideSorting = !!i1743[10]
  i1742.pixelPerfect = !!i1743[11]
  i1742.targetDisplay = i1743[12]
  i1742.overridePixelPerfect = !!i1743[13]
  i1742.enabled = !!i1743[14]
  return i1742
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i1744 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i1745 = data
  i1744.m_UiScaleMode = i1745[0]
  i1744.m_ReferencePixelsPerUnit = i1745[1]
  i1744.m_ScaleFactor = i1745[2]
  i1744.m_ReferenceResolution = new pc.Vec2( i1745[3], i1745[4] )
  i1744.m_ScreenMatchMode = i1745[5]
  i1744.m_MatchWidthOrHeight = i1745[6]
  i1744.m_PhysicalUnit = i1745[7]
  i1744.m_FallbackScreenDPI = i1745[8]
  i1744.m_DefaultSpriteDPI = i1745[9]
  i1744.m_DynamicPixelsPerUnit = i1745[10]
  i1744.m_PresetInfoIsWorld = !!i1745[11]
  return i1744
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i1746 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i1747 = data
  i1746.m_IgnoreReversedGraphics = !!i1747[0]
  i1746.m_BlockingObjects = i1747[1]
  i1746.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i1747[2] )
  return i1746
}

Deserializers["OrientationLayout"] = function (request, data, root) {
  var i1748 = root || request.c( 'OrientationLayout' )
  var i1749 = data
  var i1751 = i1749[0]
  var i1750 = []
  for(var i = 0; i < i1751.length; i += 1) {
    i1750.push( request.d('OrientationLayout+Entry', i1751[i + 0]) );
  }
  i1748.entries = i1750
  return i1748
}

Deserializers["OrientationLayout+Entry"] = function (request, data, root) {
  var i1754 = root || request.c( 'OrientationLayout+Entry' )
  var i1755 = data
  request.r(i1755[0], i1755[1], 0, i1754, 'target')
  i1754.portraitPos = new pc.Vec2( i1755[2], i1755[3] )
  i1754.landscapePos = new pc.Vec2( i1755[4], i1755[5] )
  i1754.portraitScale = i1755[6]
  i1754.landscapeScale = i1755[7]
  return i1754
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i1756 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i1757 = data
  i1756.cullTransparentMesh = !!i1757[0]
  return i1756
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i1758 = root || request.c( 'UnityEngine.UI.Image' )
  var i1759 = data
  request.r(i1759[0], i1759[1], 0, i1758, 'm_Sprite')
  i1758.m_Type = i1759[2]
  i1758.m_PreserveAspect = !!i1759[3]
  i1758.m_FillCenter = !!i1759[4]
  i1758.m_FillMethod = i1759[5]
  i1758.m_FillAmount = i1759[6]
  i1758.m_FillClockwise = !!i1759[7]
  i1758.m_FillOrigin = i1759[8]
  i1758.m_UseSpriteMesh = !!i1759[9]
  i1758.m_PixelsPerUnitMultiplier = i1759[10]
  request.r(i1759[11], i1759[12], 0, i1758, 'm_Material')
  i1758.m_Maskable = !!i1759[13]
  i1758.m_Color = new pc.Color(i1759[14], i1759[15], i1759[16], i1759[17])
  i1758.m_RaycastTarget = !!i1759[18]
  i1758.m_RaycastPadding = new pc.Vec4( i1759[19], i1759[20], i1759[21], i1759[22] )
  return i1758
}

Deserializers["TapCatcher"] = function (request, data, root) {
  var i1760 = root || request.c( 'TapCatcher' )
  var i1761 = data
  i1760.dragThreshold = i1761[0]
  return i1760
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i1762 = root || request.c( 'UnityEngine.UI.Text' )
  var i1763 = data
  i1762.m_FontData = request.d('UnityEngine.UI.FontData', i1763[0], i1762.m_FontData)
  i1762.m_Text = i1763[1]
  request.r(i1763[2], i1763[3], 0, i1762, 'm_Material')
  i1762.m_Maskable = !!i1763[4]
  i1762.m_Color = new pc.Color(i1763[5], i1763[6], i1763[7], i1763[8])
  i1762.m_RaycastTarget = !!i1763[9]
  i1762.m_RaycastPadding = new pc.Vec4( i1763[10], i1763[11], i1763[12], i1763[13] )
  return i1762
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i1764 = root || request.c( 'UnityEngine.UI.FontData' )
  var i1765 = data
  request.r(i1765[0], i1765[1], 0, i1764, 'm_Font')
  i1764.m_FontSize = i1765[2]
  i1764.m_FontStyle = i1765[3]
  i1764.m_BestFit = !!i1765[4]
  i1764.m_MinSize = i1765[5]
  i1764.m_MaxSize = i1765[6]
  i1764.m_Alignment = i1765[7]
  i1764.m_AlignByGeometry = !!i1765[8]
  i1764.m_RichText = !!i1765[9]
  i1764.m_HorizontalOverflow = i1765[10]
  i1764.m_VerticalOverflow = i1765[11]
  i1764.m_LineSpacing = i1765[12]
  return i1764
}

Deserializers["TextBorder"] = function (request, data, root) {
  var i1766 = root || request.c( 'TextBorder' )
  var i1767 = data
  i1766.color = new pc.Color(i1767[0], i1767[1], i1767[2], i1767[3])
  i1766.size = i1767[4]
  i1766.eightDirections = !!i1767[5]
  return i1766
}

Deserializers["VirtualJoystick"] = function (request, data, root) {
  var i1768 = root || request.c( 'VirtualJoystick' )
  var i1769 = data
  request.r(i1769[0], i1769[1], 0, i1768, 'background')
  request.r(i1769[2], i1769[3], 0, i1768, 'knob')
  i1768.radius = i1769[4]
  return i1768
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i1770 = root || request.c( 'UnityEngine.UI.Button' )
  var i1771 = data
  i1770.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i1771[0], i1770.m_OnClick)
  i1770.m_Navigation = request.d('UnityEngine.UI.Navigation', i1771[1], i1770.m_Navigation)
  i1770.m_Transition = i1771[2]
  i1770.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1771[3], i1770.m_Colors)
  i1770.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1771[4], i1770.m_SpriteState)
  i1770.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1771[5], i1770.m_AnimationTriggers)
  i1770.m_Interactable = !!i1771[6]
  request.r(i1771[7], i1771[8], 0, i1770, 'm_TargetGraphic')
  return i1770
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i1772 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i1773 = data
  i1772.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1773[0], i1772.m_PersistentCalls)
  return i1772
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i1774 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i1775 = data
  var i1777 = i1775[0]
  var i1776 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i1777.length; i += 1) {
    i1776.add(request.d('UnityEngine.Events.PersistentCall', i1777[i + 0]));
  }
  i1774.m_Calls = i1776
  return i1774
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i1780 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i1781 = data
  request.r(i1781[0], i1781[1], 0, i1780, 'm_Target')
  i1780.m_TargetAssemblyTypeName = i1781[2]
  i1780.m_MethodName = i1781[3]
  i1780.m_Mode = i1781[4]
  i1780.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i1781[5], i1780.m_Arguments)
  i1780.m_CallState = i1781[6]
  return i1780
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i1782 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i1783 = data
  i1782.m_Mode = i1783[0]
  i1782.m_WrapAround = !!i1783[1]
  request.r(i1783[2], i1783[3], 0, i1782, 'm_SelectOnUp')
  request.r(i1783[4], i1783[5], 0, i1782, 'm_SelectOnDown')
  request.r(i1783[6], i1783[7], 0, i1782, 'm_SelectOnLeft')
  request.r(i1783[8], i1783[9], 0, i1782, 'm_SelectOnRight')
  return i1782
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i1784 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i1785 = data
  i1784.m_NormalColor = new pc.Color(i1785[0], i1785[1], i1785[2], i1785[3])
  i1784.m_HighlightedColor = new pc.Color(i1785[4], i1785[5], i1785[6], i1785[7])
  i1784.m_PressedColor = new pc.Color(i1785[8], i1785[9], i1785[10], i1785[11])
  i1784.m_SelectedColor = new pc.Color(i1785[12], i1785[13], i1785[14], i1785[15])
  i1784.m_DisabledColor = new pc.Color(i1785[16], i1785[17], i1785[18], i1785[19])
  i1784.m_ColorMultiplier = i1785[20]
  i1784.m_FadeDuration = i1785[21]
  return i1784
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i1786 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i1787 = data
  request.r(i1787[0], i1787[1], 0, i1786, 'm_HighlightedSprite')
  request.r(i1787[2], i1787[3], 0, i1786, 'm_PressedSprite')
  request.r(i1787[4], i1787[5], 0, i1786, 'm_SelectedSprite')
  request.r(i1787[6], i1787[7], 0, i1786, 'm_DisabledSprite')
  return i1786
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i1788 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i1789 = data
  i1788.m_NormalTrigger = i1789[0]
  i1788.m_HighlightedTrigger = i1789[1]
  i1788.m_PressedTrigger = i1789[2]
  i1788.m_SelectedTrigger = i1789[3]
  i1788.m_DisabledTrigger = i1789[4]
  return i1788
}

Deserializers["InventoryPanel"] = function (request, data, root) {
  var i1790 = root || request.c( 'InventoryPanel' )
  var i1791 = data
  request.r(i1791[0], i1791[1], 0, i1790, 'window')
  request.r(i1791[2], i1791[3], 0, i1790, 'scroll')
  request.r(i1791[4], i1791[5], 0, i1790, 'viewport')
  request.r(i1791[6], i1791[7], 0, i1790, 'content')
  request.r(i1791[8], i1791[9], 0, i1790, 'closeButton')
  var i1793 = i1791[10]
  var i1792 = []
  for(var i = 0; i < i1793.length; i += 2) {
  request.r(i1793[i + 0], i1793[i + 1], 2, i1792, '')
  }
  i1790.cells = i1792
  request.r(i1791[11], i1791[12], 0, i1790, 'pinkFrame')
  i1790.pinkIndex = i1791[13]
  i1790.autoScrollAfter = i1791[14]
  return i1790
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i1794 = root || request.c( 'UnityEngine.UI.Mask' )
  var i1795 = data
  i1794.m_ShowMaskGraphic = !!i1795[0]
  return i1794
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i1796 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i1797 = data
  request.r(i1797[0], i1797[1], 0, i1796, 'm_Content')
  i1796.m_Horizontal = !!i1797[2]
  i1796.m_Vertical = !!i1797[3]
  i1796.m_MovementType = i1797[4]
  i1796.m_Elasticity = i1797[5]
  i1796.m_Inertia = !!i1797[6]
  i1796.m_DecelerationRate = i1797[7]
  i1796.m_ScrollSensitivity = i1797[8]
  request.r(i1797[9], i1797[10], 0, i1796, 'm_Viewport')
  request.r(i1797[11], i1797[12], 0, i1796, 'm_HorizontalScrollbar')
  request.r(i1797[13], i1797[14], 0, i1796, 'm_VerticalScrollbar')
  i1796.m_HorizontalScrollbarVisibility = i1797[15]
  i1796.m_VerticalScrollbarVisibility = i1797[16]
  i1796.m_HorizontalScrollbarSpacing = i1797[17]
  i1796.m_VerticalScrollbarSpacing = i1797[18]
  i1796.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i1797[19], i1796.m_OnValueChanged)
  return i1796
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i1798 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i1799 = data
  i1798.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1799[0], i1798.m_PersistentCalls)
  return i1798
}

Deserializers["CtaOverlay"] = function (request, data, root) {
  var i1800 = root || request.c( 'CtaOverlay' )
  var i1801 = data
  request.r(i1801[0], i1801[1], 0, i1800, 'button')
  return i1800
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i1802 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i1803 = data
  request.r(i1803[0], i1803[1], 0, i1802, 'm_FirstSelected')
  i1802.m_sendNavigationEvents = !!i1803[2]
  i1802.m_DragThreshold = i1803[3]
  return i1802
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i1804 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i1805 = data
  i1804.m_HorizontalAxis = i1805[0]
  i1804.m_VerticalAxis = i1805[1]
  i1804.m_SubmitButton = i1805[2]
  i1804.m_CancelButton = i1805[3]
  i1804.m_InputActionsPerSecond = i1805[4]
  i1804.m_RepeatDelay = i1805[5]
  i1804.m_ForceModuleActive = !!i1805[6]
  i1804.m_SendPointerHoverToParent = !!i1805[7]
  return i1804
}

Deserializers["BuildSpot"] = function (request, data, root) {
  var i1806 = root || request.c( 'BuildSpot' )
  var i1807 = data
  i1806.type = i1807[0]
  i1806.cellPos = new pc.Vec3( i1807[1], i1807[2], i1807[3] )
  i1806.auto = !!i1807[4]
  i1806.popTime = i1807[5]
  return i1806
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i1808 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i1809 = data
  i1808.ambientIntensity = i1809[0]
  i1808.reflectionIntensity = i1809[1]
  i1808.ambientMode = i1809[2]
  i1808.ambientLight = new pc.Color(i1809[3], i1809[4], i1809[5], i1809[6])
  i1808.ambientSkyColor = new pc.Color(i1809[7], i1809[8], i1809[9], i1809[10])
  i1808.ambientGroundColor = new pc.Color(i1809[11], i1809[12], i1809[13], i1809[14])
  i1808.ambientEquatorColor = new pc.Color(i1809[15], i1809[16], i1809[17], i1809[18])
  i1808.fogColor = new pc.Color(i1809[19], i1809[20], i1809[21], i1809[22])
  i1808.fogEndDistance = i1809[23]
  i1808.fogStartDistance = i1809[24]
  i1808.fogDensity = i1809[25]
  i1808.fog = !!i1809[26]
  request.r(i1809[27], i1809[28], 0, i1808, 'skybox')
  i1808.fogMode = i1809[29]
  var i1811 = i1809[30]
  var i1810 = []
  for(var i = 0; i < i1811.length; i += 1) {
    i1810.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i1811[i + 0]) );
  }
  i1808.lightmaps = i1810
  i1808.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i1809[31], i1808.lightProbes)
  i1808.lightmapsMode = i1809[32]
  i1808.mixedBakeMode = i1809[33]
  i1808.environmentLightingMode = i1809[34]
  i1808.ambientProbe = new pc.SphericalHarmonicsL2(i1809[35])
  request.r(i1809[36], i1809[37], 0, i1808, 'customReflection')
  request.r(i1809[38], i1809[39], 0, i1808, 'defaultReflection')
  i1808.defaultReflectionMode = i1809[40]
  i1808.defaultReflectionResolution = i1809[41]
  i1808.sunLightObjectId = i1809[42]
  i1808.pixelLightCount = i1809[43]
  i1808.defaultReflectionHDR = !!i1809[44]
  i1808.hasLightDataAsset = !!i1809[45]
  i1808.hasManualGenerate = !!i1809[46]
  return i1808
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i1814 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i1815 = data
  request.r(i1815[0], i1815[1], 0, i1814, 'lightmapColor')
  request.r(i1815[2], i1815[3], 0, i1814, 'lightmapDirection')
  request.r(i1815[4], i1815[5], 0, i1814, 'shadowMask')
  return i1814
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i1816 = root || new UnityEngine.LightProbes()
  var i1817 = data
  return i1816
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset"] = function (request, data, root) {
  var i1824 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset' )
  var i1825 = data
  i1824.AdditionalLightsRenderingMode = i1825[0]
  i1824.LightRenderingMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode', i1825[1], i1824.LightRenderingMode)
  i1824.MainLightRenderingModeValue = i1825[2]
  i1824.SupportsMainLightShadows = !!i1825[3]
  i1824.MixedLightingSupported = !!i1825[4]
  i1824.MainLightShadowmapResolutionValue = i1825[5]
  i1824.SupportsSoftShadows = !!i1825[6]
  i1824.SoftShadowQualityValue = i1825[7]
  i1824.ShadowDistance = i1825[8]
  i1824.ShadowCascadeCount = i1825[9]
  i1824.Cascade2Split = i1825[10]
  i1824.Cascade3Split = new pc.Vec2( i1825[11], i1825[12] )
  i1824.Cascade4Split = new pc.Vec3( i1825[13], i1825[14], i1825[15] )
  i1824.CascadeBorder = i1825[16]
  i1824.ShadowDepthBias = i1825[17]
  i1824.ShadowNormalBias = i1825[18]
  i1824.RequireDepthTexture = !!i1825[19]
  i1824.RequireOpaqueTexture = !!i1825[20]
  i1824.scriptableRendererData = request.d('Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData', i1825[21], i1824.scriptableRendererData)
  return i1824
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode"] = function (request, data, root) {
  var i1826 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode' )
  var i1827 = data
  i1826.Disabled = i1827[0]
  i1826.PerVertex = i1827[1]
  i1826.PerPixel = i1827[2]
  return i1826
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData"] = function (request, data, root) {
  var i1828 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData' )
  var i1829 = data
  i1828.opaqueLayerMask = i1829[0]
  i1828.transparentLayerMask = i1829[1]
  var i1831 = i1829[2]
  var i1830 = []
  for(var i = 0; i < i1831.length; i += 1) {
    i1830.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects', i1831[i + 0]) );
  }
  i1828.RenderObjectsFeatures = i1830
  i1828.name = i1829[3]
  return i1828
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects"] = function (request, data, root) {
  var i1834 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects' )
  var i1835 = data
  i1834.settings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings', i1835[0], i1834.settings)
  i1834.name = i1835[1]
  i1834.typeName = i1835[2]
  return i1834
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i1836 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i1837 = data
  var i1839 = i1837[0]
  var i1838 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i1839.length; i += 1) {
    i1838.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i1839[i + 0]));
  }
  i1836.ShaderCompilationErrors = i1838
  i1836.name = i1837[1]
  i1836.guid = i1837[2]
  var i1841 = i1837[3]
  var i1840 = []
  for(var i = 0; i < i1841.length; i += 1) {
    i1840.push( i1841[i + 0] );
  }
  i1836.shaderDefinedKeywords = i1840
  var i1843 = i1837[4]
  var i1842 = []
  for(var i = 0; i < i1843.length; i += 1) {
    i1842.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i1843[i + 0]) );
  }
  i1836.passes = i1842
  var i1845 = i1837[5]
  var i1844 = []
  for(var i = 0; i < i1845.length; i += 1) {
    i1844.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i1845[i + 0]) );
  }
  i1836.usePasses = i1844
  var i1847 = i1837[6]
  var i1846 = []
  for(var i = 0; i < i1847.length; i += 1) {
    i1846.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i1847[i + 0]) );
  }
  i1836.defaultParameterValues = i1846
  request.r(i1837[7], i1837[8], 0, i1836, 'unityFallbackShader')
  i1836.readDepth = !!i1837[9]
  i1836.hasDepthOnlyPass = !!i1837[10]
  i1836.isCreatedByShaderGraph = !!i1837[11]
  i1836.disableBatching = !!i1837[12]
  i1836.compiled = !!i1837[13]
  return i1836
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i1850 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i1851 = data
  i1850.shaderName = i1851[0]
  i1850.errorMessage = i1851[1]
  return i1850
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i1856 = root || new pc.UnityShaderPass()
  var i1857 = data
  i1856.id = i1857[0]
  i1856.subShaderIndex = i1857[1]
  i1856.name = i1857[2]
  i1856.passType = i1857[3]
  i1856.grabPassTextureName = i1857[4]
  i1856.usePass = !!i1857[5]
  i1856.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[6], i1856.zTest)
  i1856.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[7], i1856.zWrite)
  i1856.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[8], i1856.culling)
  i1856.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1857[9], i1856.blending)
  i1856.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1857[10], i1856.alphaBlending)
  i1856.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[11], i1856.colorWriteMask)
  i1856.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[12], i1856.offsetUnits)
  i1856.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[13], i1856.offsetFactor)
  i1856.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[14], i1856.stencilRef)
  i1856.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[15], i1856.stencilReadMask)
  i1856.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1857[16], i1856.stencilWriteMask)
  i1856.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1857[17], i1856.stencilOp)
  i1856.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1857[18], i1856.stencilOpFront)
  i1856.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1857[19], i1856.stencilOpBack)
  var i1859 = i1857[20]
  var i1858 = []
  for(var i = 0; i < i1859.length; i += 1) {
    i1858.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i1859[i + 0]) );
  }
  i1856.tags = i1858
  var i1861 = i1857[21]
  var i1860 = []
  for(var i = 0; i < i1861.length; i += 1) {
    i1860.push( i1861[i + 0] );
  }
  i1856.passDefinedKeywords = i1860
  var i1863 = i1857[22]
  var i1862 = []
  for(var i = 0; i < i1863.length; i += 1) {
    i1862.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i1863[i + 0]) );
  }
  i1856.passDefinedKeywordGroups = i1862
  var i1865 = i1857[23]
  var i1864 = []
  for(var i = 0; i < i1865.length; i += 1) {
    i1864.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1865[i + 0]) );
  }
  i1856.variants = i1864
  var i1867 = i1857[24]
  var i1866 = []
  for(var i = 0; i < i1867.length; i += 1) {
    i1866.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1867[i + 0]) );
  }
  i1856.excludedVariants = i1866
  i1856.hasDepthReader = !!i1857[25]
  return i1856
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i1868 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i1869 = data
  i1868.val = i1869[0]
  i1868.name = i1869[1]
  return i1868
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i1870 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i1871 = data
  i1870.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1871[0], i1870.src)
  i1870.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1871[1], i1870.dst)
  i1870.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1871[2], i1870.op)
  return i1870
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i1872 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i1873 = data
  i1872.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1873[0], i1872.pass)
  i1872.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1873[1], i1872.fail)
  i1872.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1873[2], i1872.zFail)
  i1872.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1873[3], i1872.comp)
  return i1872
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i1876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i1877 = data
  i1876.name = i1877[0]
  i1876.value = i1877[1]
  return i1876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i1880 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i1881 = data
  var i1883 = i1881[0]
  var i1882 = []
  for(var i = 0; i < i1883.length; i += 1) {
    i1882.push( i1883[i + 0] );
  }
  i1880.keywords = i1882
  i1880.hasDiscard = !!i1881[1]
  return i1880
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i1886 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i1887 = data
  i1886.passId = i1887[0]
  i1886.subShaderIndex = i1887[1]
  var i1889 = i1887[2]
  var i1888 = []
  for(var i = 0; i < i1889.length; i += 1) {
    i1888.push( i1889[i + 0] );
  }
  i1886.keywords = i1888
  i1886.vertexProgram = i1887[3]
  i1886.fragmentProgram = i1887[4]
  i1886.exportedForWebGl2 = !!i1887[5]
  i1886.readDepth = !!i1887[6]
  return i1886
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i1892 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i1893 = data
  request.r(i1893[0], i1893[1], 0, i1892, 'shader')
  i1892.pass = i1893[2]
  return i1892
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i1896 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i1897 = data
  i1896.name = i1897[0]
  i1896.type = i1897[1]
  i1896.value = new pc.Vec4( i1897[2], i1897[3], i1897[4], i1897[5] )
  i1896.textureValue = i1897[6]
  i1896.shaderPropertyFlag = i1897[7]
  return i1896
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i1898 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i1899 = data
  i1898.name = i1899[0]
  request.r(i1899[1], i1899[2], 0, i1898, 'texture')
  i1898.aabb = i1899[3]
  i1898.vertices = i1899[4]
  i1898.triangles = i1899[5]
  i1898.textureRect = UnityEngine.Rect.MinMaxRect(i1899[6], i1899[7], i1899[8], i1899[9])
  i1898.packedRect = UnityEngine.Rect.MinMaxRect(i1899[10], i1899[11], i1899[12], i1899[13])
  i1898.border = new pc.Vec4( i1899[14], i1899[15], i1899[16], i1899[17] )
  i1898.transparency = i1899[18]
  i1898.bounds = i1899[19]
  i1898.pixelsPerUnit = i1899[20]
  i1898.textureWidth = i1899[21]
  i1898.textureHeight = i1899[22]
  i1898.nativeSize = new pc.Vec2( i1899[23], i1899[24] )
  i1898.pivot = new pc.Vec2( i1899[25], i1899[26] )
  i1898.textureRectOffset = new pc.Vec2( i1899[27], i1899[28] )
  return i1898
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i1900 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i1901 = data
  i1900.name = i1901[0]
  return i1900
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i1902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i1903 = data
  i1902.name = i1903[0]
  i1902.wrapMode = i1903[1]
  i1902.isLooping = !!i1903[2]
  i1902.length = i1903[3]
  var i1905 = i1903[4]
  var i1904 = []
  for(var i = 0; i < i1905.length; i += 1) {
    i1904.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i1905[i + 0]) );
  }
  i1902.curves = i1904
  var i1907 = i1903[5]
  var i1906 = []
  for(var i = 0; i < i1907.length; i += 1) {
    i1906.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i1907[i + 0]) );
  }
  i1902.events = i1906
  i1902.halfPrecision = !!i1903[6]
  i1902._frameRate = i1903[7]
  i1902.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i1903[8], i1902.localBounds)
  i1902.hasMuscleCurves = !!i1903[9]
  var i1909 = i1903[10]
  var i1908 = []
  for(var i = 0; i < i1909.length; i += 1) {
    i1908.push( i1909[i + 0] );
  }
  i1902.clipMuscleConstant = i1908
  i1902.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i1903[11], i1902.clipBindingConstant)
  return i1902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i1912 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i1913 = data
  i1912.path = i1913[0]
  i1912.hash = i1913[1]
  i1912.componentType = i1913[2]
  i1912.property = i1913[3]
  i1912.keys = i1913[4]
  var i1915 = i1913[5]
  var i1914 = []
  for(var i = 0; i < i1915.length; i += 1) {
    i1914.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i1915[i + 0]) );
  }
  i1912.objectReferenceKeys = i1914
  return i1912
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i1918 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i1919 = data
  i1918.time = i1919[0]
  request.r(i1919[1], i1919[2], 0, i1918, 'value')
  return i1918
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i1922 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i1923 = data
  i1922.functionName = i1923[0]
  i1922.floatParameter = i1923[1]
  i1922.intParameter = i1923[2]
  i1922.stringParameter = i1923[3]
  request.r(i1923[4], i1923[5], 0, i1922, 'objectReferenceParameter')
  i1922.time = i1923[6]
  return i1922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i1924 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i1925 = data
  i1924.center = new pc.Vec3( i1925[0], i1925[1], i1925[2] )
  i1924.extends = new pc.Vec3( i1925[3], i1925[4], i1925[5] )
  return i1924
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i1928 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i1929 = data
  var i1931 = i1929[0]
  var i1930 = []
  for(var i = 0; i < i1931.length; i += 1) {
    i1930.push( i1931[i + 0] );
  }
  i1928.genericBindings = i1930
  var i1933 = i1929[1]
  var i1932 = []
  for(var i = 0; i < i1933.length; i += 1) {
    i1932.push( i1933[i + 0] );
  }
  i1928.pptrCurveMapping = i1932
  return i1928
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i1934 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i1935 = data
  i1934.name = i1935[0]
  i1934.ascent = i1935[1]
  i1934.originalLineHeight = i1935[2]
  i1934.fontSize = i1935[3]
  var i1937 = i1935[4]
  var i1936 = []
  for(var i = 0; i < i1937.length; i += 1) {
    i1936.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i1937[i + 0]) );
  }
  i1934.characterInfo = i1936
  request.r(i1935[5], i1935[6], 0, i1934, 'texture')
  i1934.originalFontSize = i1935[7]
  return i1934
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i1940 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i1941 = data
  i1940.index = i1941[0]
  i1940.advance = i1941[1]
  i1940.bearing = i1941[2]
  i1940.glyphWidth = i1941[3]
  i1940.glyphHeight = i1941[4]
  i1940.minX = i1941[5]
  i1940.maxX = i1941[6]
  i1940.minY = i1941[7]
  i1940.maxY = i1941[8]
  i1940.uvBottomLeftX = i1941[9]
  i1940.uvBottomLeftY = i1941[10]
  i1940.uvBottomRightX = i1941[11]
  i1940.uvBottomRightY = i1941[12]
  i1940.uvTopLeftX = i1941[13]
  i1940.uvTopLeftY = i1941[14]
  i1940.uvTopRightX = i1941[15]
  i1940.uvTopRightY = i1941[16]
  return i1940
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i1942 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i1943 = data
  var i1945 = i1943[0]
  var i1944 = []
  for(var i = 0; i < i1945.length; i += 1) {
    i1944.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i1945[i + 0]) );
  }
  i1942.files = i1944
  i1942.componentToPrefabIds = i1943[1]
  return i1942
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i1948 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i1949 = data
  i1948.path = i1949[0]
  request.r(i1949[1], i1949[2], 0, i1948, 'unityObject')
  return i1948
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i1950 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i1951 = data
  var i1953 = i1951[0]
  var i1952 = []
  for(var i = 0; i < i1953.length; i += 1) {
    i1952.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i1953[i + 0]) );
  }
  i1950.scriptsExecutionOrder = i1952
  var i1955 = i1951[1]
  var i1954 = []
  for(var i = 0; i < i1955.length; i += 1) {
    i1954.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i1955[i + 0]) );
  }
  i1950.sortingLayers = i1954
  var i1957 = i1951[2]
  var i1956 = []
  for(var i = 0; i < i1957.length; i += 1) {
    i1956.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i1957[i + 0]) );
  }
  i1950.cullingLayers = i1956
  i1950.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i1951[3], i1950.timeSettings)
  i1950.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i1951[4], i1950.physicsSettings)
  i1950.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i1951[5], i1950.physics2DSettings)
  i1950.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1951[6], i1950.qualitySettings)
  i1950.enableRealtimeShadows = !!i1951[7]
  i1950.enableAutoInstancing = !!i1951[8]
  i1950.enableStaticBatching = !!i1951[9]
  i1950.enableDynamicBatching = !!i1951[10]
  i1950.usePreservativeDynamicBatching = !!i1951[11]
  i1950.lightmapEncodingQuality = i1951[12]
  i1950.desiredColorSpace = i1951[13]
  var i1959 = i1951[14]
  var i1958 = []
  for(var i = 0; i < i1959.length; i += 1) {
    i1958.push( i1959[i + 0] );
  }
  i1950.allTags = i1958
  return i1950
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i1962 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i1963 = data
  i1962.name = i1963[0]
  i1962.value = i1963[1]
  return i1962
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i1966 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i1967 = data
  i1966.id = i1967[0]
  i1966.name = i1967[1]
  i1966.value = i1967[2]
  return i1966
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i1970 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i1971 = data
  i1970.id = i1971[0]
  i1970.name = i1971[1]
  return i1970
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i1972 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i1973 = data
  i1972.fixedDeltaTime = i1973[0]
  i1972.maximumDeltaTime = i1973[1]
  i1972.timeScale = i1973[2]
  i1972.maximumParticleTimestep = i1973[3]
  return i1972
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i1974 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i1975 = data
  i1974.gravity = new pc.Vec3( i1975[0], i1975[1], i1975[2] )
  i1974.defaultSolverIterations = i1975[3]
  i1974.bounceThreshold = i1975[4]
  i1974.autoSyncTransforms = !!i1975[5]
  i1974.autoSimulation = !!i1975[6]
  var i1977 = i1975[7]
  var i1976 = []
  for(var i = 0; i < i1977.length; i += 1) {
    i1976.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i1977[i + 0]) );
  }
  i1974.collisionMatrix = i1976
  return i1974
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i1980 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i1981 = data
  i1980.enabled = !!i1981[0]
  i1980.layerId = i1981[1]
  i1980.otherLayerId = i1981[2]
  return i1980
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i1982 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i1983 = data
  request.r(i1983[0], i1983[1], 0, i1982, 'material')
  i1982.gravity = new pc.Vec2( i1983[2], i1983[3] )
  i1982.positionIterations = i1983[4]
  i1982.velocityIterations = i1983[5]
  i1982.velocityThreshold = i1983[6]
  i1982.maxLinearCorrection = i1983[7]
  i1982.maxAngularCorrection = i1983[8]
  i1982.maxTranslationSpeed = i1983[9]
  i1982.maxRotationSpeed = i1983[10]
  i1982.baumgarteScale = i1983[11]
  i1982.baumgarteTOIScale = i1983[12]
  i1982.timeToSleep = i1983[13]
  i1982.linearSleepTolerance = i1983[14]
  i1982.angularSleepTolerance = i1983[15]
  i1982.defaultContactOffset = i1983[16]
  i1982.autoSimulation = !!i1983[17]
  i1982.queriesHitTriggers = !!i1983[18]
  i1982.queriesStartInColliders = !!i1983[19]
  i1982.callbacksOnDisable = !!i1983[20]
  i1982.reuseCollisionCallbacks = !!i1983[21]
  i1982.autoSyncTransforms = !!i1983[22]
  var i1985 = i1983[23]
  var i1984 = []
  for(var i = 0; i < i1985.length; i += 1) {
    i1984.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i1985[i + 0]) );
  }
  i1982.collisionMatrix = i1984
  return i1982
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i1988 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i1989 = data
  i1988.enabled = !!i1989[0]
  i1988.layerId = i1989[1]
  i1988.otherLayerId = i1989[2]
  return i1988
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i1990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i1991 = data
  var i1993 = i1991[0]
  var i1992 = []
  for(var i = 0; i < i1993.length; i += 1) {
    i1992.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1993[i + 0]) );
  }
  i1990.qualityLevels = i1992
  var i1995 = i1991[1]
  var i1994 = []
  for(var i = 0; i < i1995.length; i += 1) {
    i1994.push( i1995[i + 0] );
  }
  i1990.names = i1994
  i1990.shadows = i1991[2]
  i1990.anisotropicFiltering = i1991[3]
  i1990.antiAliasing = i1991[4]
  i1990.lodBias = i1991[5]
  i1990.shadowCascades = i1991[6]
  i1990.shadowDistance = i1991[7]
  i1990.shadowmaskMode = i1991[8]
  i1990.shadowProjection = i1991[9]
  i1990.shadowResolution = i1991[10]
  i1990.softParticles = !!i1991[11]
  i1990.softVegetation = !!i1991[12]
  i1990.activeColorSpace = i1991[13]
  i1990.desiredColorSpace = i1991[14]
  i1990.masterTextureLimit = i1991[15]
  i1990.maxQueuedFrames = i1991[16]
  i1990.particleRaycastBudget = i1991[17]
  i1990.pixelLightCount = i1991[18]
  i1990.realtimeReflectionProbes = !!i1991[19]
  i1990.shadowCascade2Split = i1991[20]
  i1990.shadowCascade4Split = new pc.Vec3( i1991[21], i1991[22], i1991[23] )
  i1990.streamingMipmapsActive = !!i1991[24]
  i1990.vSyncCount = i1991[25]
  i1990.asyncUploadBufferSize = i1991[26]
  i1990.asyncUploadTimeSlice = i1991[27]
  i1990.billboardsFaceCameraPosition = !!i1991[28]
  i1990.shadowNearPlaneOffset = i1991[29]
  i1990.streamingMipmapsMemoryBudget = i1991[30]
  i1990.maximumLODLevel = i1991[31]
  i1990.streamingMipmapsAddAllCameras = !!i1991[32]
  i1990.streamingMipmapsMaxLevelReduction = i1991[33]
  i1990.streamingMipmapsRenderersPerFrame = i1991[34]
  i1990.resolutionScalingFixedDPIFactor = i1991[35]
  i1990.streamingMipmapsMaxFileIORequests = i1991[36]
  i1990.currentQualityLevel = i1991[37]
  return i1990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i2000 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i2001 = data
  i2000.weight = i2001[0]
  i2000.vertices = i2001[1]
  i2000.normals = i2001[2]
  i2000.tangents = i2001[3]
  return i2000
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i2002 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i2003 = data
  request.r(i2003[0], i2003[1], 0, i2002, 'm_ObjectArgument')
  i2002.m_ObjectArgumentAssemblyTypeName = i2003[2]
  i2002.m_IntArgument = i2003[3]
  i2002.m_FloatArgument = i2003[4]
  i2002.m_StringArgument = i2003[5]
  i2002.m_BoolArgument = !!i2003[6]
  return i2002
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings"] = function (request, data, root) {
  var i2004 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings' )
  var i2005 = data
  i2004.Event = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2005[0], i2004.Event)
  i2004.filterSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings', i2005[1], i2004.filterSettings)
  i2004.overrideMaterialId = i2005[2]
  i2004.overrideMaterialPassIndex = i2005[3]
  i2004.overrideShaderId = i2005[4]
  i2004.overrideShaderPassIndex = i2005[5]
  i2004.overrideMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2005[6], i2004.overrideMode)
  i2004.overrideDepthState = !!i2005[7]
  i2004.depthCompareFunction = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2005[8], i2004.depthCompareFunction)
  i2004.enableWrite = !!i2005[9]
  i2004.stencilSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.StencilStateData', i2005[10], i2004.stencilSettings)
  i2004.cameraSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings', i2005[11], i2004.cameraSettings)
  return i2004
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.EnumDescription"] = function (request, data, root) {
  var i2006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.EnumDescription' )
  var i2007 = data
  i2006.Value = i2007[0]
  return i2006
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings"] = function (request, data, root) {
  var i2008 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings' )
  var i2009 = data
  i2008.RenderQueueType = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2009[0], i2008.RenderQueueType)
  i2008.LayerMask = i2009[1]
  var i2011 = i2009[2]
  var i2010 = []
  for(var i = 0; i < i2011.length; i += 1) {
    i2010.push( i2011[i + 0] );
  }
  i2008.PassNames = i2010
  return i2008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.StencilStateData"] = function (request, data, root) {
  var i2012 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.StencilStateData' )
  var i2013 = data
  i2012.overrideStencilState = !!i2013[0]
  i2012.stencilReference = i2013[1]
  i2012.stencilCompareFunctionValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2013[2], i2012.stencilCompareFunctionValue)
  i2012.passOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2013[3], i2012.passOperationValue)
  i2012.failOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2013[4], i2012.failOperationValue)
  i2012.zFailOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2013[5], i2012.zFailOperationValue)
  return i2012
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings"] = function (request, data, root) {
  var i2014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings' )
  var i2015 = data
  i2014.overrideCamera = !!i2015[0]
  i2014.restoreCamera = !!i2015[1]
  i2014.offset = new pc.Vec4( i2015[2], i2015[3], i2015[4], i2015[5] )
  i2014.cameraFieldOfView = i2015[6]
  return i2014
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

Deserializers.buildID = "b6e002ac-49c2-483c-b1e8-9377ae414660";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Purchasing","CodelessIAPStoreListener","InitializeCodelessPurchasingOnLoad"],["Unity","Services","Core","Internal","UnityServicesInitializer","EnableServicesInitializationAsync"],["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["Unity","PerformanceTesting","PerformanceTest","ResetStaticsOnLoad"],["Unity","Burst","BurstCompiler","ResetStaticsOnLoad"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["UnityEngine","Purchasing","Registration","IapCoreInitializeCallback","Register"],["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["Unity","Services","Core","Registration","CorePackageInitializer","InitializeOnLoad"],["Unity","Services","Core","Internal","TaskAsyncOperation","SetScheduler"],["Unity","Services","Core","Environments","Client","Scheduler","EngineStateHelper","Init"],["Unity","Services","Core","Environments","Client","Scheduler","ThreadHelper","Init"],["Unity","Services","Core","Editor","StatusInitializer","InitializeOnLoad"],["Ua2CoreInitializeCallback","Register"],["Unity","AI","Navigation","NavMeshModifierVolume","ClearNavMeshModifiers"],["Unity","AI","Navigation","NavMeshLink","ClearTrackedList"],["Unity","AI","Navigation","NavMeshSurface","ClearNavMeshSurfaces"],["Unity","AI","Navigation","NavMeshModifier","ClearNavMeshModifiers"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[["Unity","Services","Core","Internal","UnityServicesInitializer","CreateStaticInstance"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[["Unity","Services","Core","Environments","Client","Http","JsonHelpers","RegisterTypesForAOT"],["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"],["Unity","Services","Core","UnityThreadUtils","CaptureUnityThreadInfo"],["Unity","PerformanceTesting","Data","RunSettings","ResetStaticsOnLoad"],["Unity","PerformanceTesting","PlayerCallbacks","ResetStaticsOnLoad"],["GLTFast","Export","ImageExport","ResetStaticsOnLoad"],["GLTFast","Export","MaterialExport","ResetStaticsOnLoad"],["GLTFast","Export","NormalImageExport","ResetStaticsOnLoad"],["GLTFast","Export","MetaMaterialExportBuiltIn","ResetStaticsOnLoad"],["GLTFast","Export","OrmImageExport","ResetStaticsOnLoad"],["GLTFast","RenderPipelineUtils","ResetStaticsOnLoad"],["GLTFast","Jobs","CachedFunction","ResetStaticsOnLoad"],["GLTFast","GltfImport","ResetStaticsOnLoad"],["GLTFast","Materials","MaterialGenerator","ResetStaticsOnLoad"],["GLTFast","Materials","UniversalRPMaterialGenerator","ResetStaticsOnLoad"],["GLTFast","Addons","ImportAddonRegistry","ResetStaticsOnLoad"],["GLTFast","Materials","ShaderGraphMaterialGenerator","ResetStaticsOnLoad"],["GLTFast","GltfImportBase","ResetStaticsOnLoad"],["GLTFast","Materials","BuiltInMaterialGenerator","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

